using System.Buffers.Binary;
using System.IO.Compression;
using System.IO.Hashing;
using System.Security.Cryptography;
using System.Text;

namespace SignatureStudio.Api.Photos;

public static class Identicon
{
    public const string ContentType = "image/png";
    public const int SizeInPixels = GridCells * CellSizeInPixels + 2 * PaddingInPixels;

    private const int GridCells = 5;
    private const int MirroredColumns = (GridCells + 1) / 2;
    private const int CellSizeInPixels = 24;
    private const int PaddingInPixels = 12;
    private const int BytesPerPixel = 3;
    private const byte PngColorTypeRgb = 2;
    private const byte PngBitDepth = 8;
    private const byte PngFilterNone = 0;

    private static readonly byte[] PngSignature = [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly Rgb Background = new(0xF0, 0xF2, 0xF5);
    private static readonly Rgb[] Palette =
    [
        new(0x1F, 0x4E, 0x8C),
        new(0x0E, 0x7C, 0x66),
        new(0xB4, 0x57, 0x0A),
        new(0x8E, 0x2C, 0x6E),
        new(0x5B, 0x3F, 0xA8),
        new(0xA3, 0x2D, 0x2D),
        new(0x2F, 0x6B, 0x2F),
        new(0x0B, 0x6A, 0x8F),
    ];

    public static byte[] CreatePng(string seed)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
        var foreground = Palette[hash[0] % Palette.Length];
        var filledCells = DecideFilledCells(hash);

        return EncodePng(SizeInPixels, (x, y) => IsFilled(filledCells, x, y) ? foreground : Background);
    }

    private static bool[,] DecideFilledCells(byte[] hash)
    {
        var cells = new bool[GridCells, GridCells];
        for (var row = 0; row < GridCells; row++)
        {
            for (var column = 0; column < MirroredColumns; column++)
            {
                var filled = hash[1 + row * MirroredColumns + column] % 2 == 0;
                cells[row, column] = filled;
                cells[row, GridCells - 1 - column] = filled;
            }
        }

        return cells;
    }

    private static bool IsFilled(bool[,] cells, int x, int y)
    {
        var column = (x - PaddingInPixels) / CellSizeInPixels;
        var row = (y - PaddingInPixels) / CellSizeInPixels;
        var insideGrid = x >= PaddingInPixels && y >= PaddingInPixels && column < GridCells && row < GridCells;

        return insideGrid && cells[row, column];
    }

    private static byte[] EncodePng(int size, Func<int, int, Rgb> colorAt)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0), size);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), size);
        header[8] = PngBitDepth;
        header[9] = PngColorTypeRgb;

        using var png = new MemoryStream();
        png.Write(PngSignature);
        WriteChunk(png, "IHDR", header);
        WriteChunk(png, "IDAT", CompressScanlines(size, colorAt));
        WriteChunk(png, "IEND", []);

        return png.ToArray();
    }

    private static byte[] CompressScanlines(int size, Func<int, int, Rgb> colorAt)
    {
        var scanline = new byte[1 + size * BytesPerPixel];
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize))
        {
            for (var y = 0; y < size; y++)
            {
                scanline[0] = PngFilterNone;
                for (var x = 0; x < size; x++)
                {
                    var (red, green, blue) = colorAt(x, y);
                    var offset = 1 + x * BytesPerPixel;
                    scanline[offset] = red;
                    scanline[offset + 1] = green;
                    scanline[offset + 2] = blue;
                }

                zlib.Write(scanline);
            }
        }

        return compressed.ToArray();
    }

    private static void WriteChunk(Stream png, string type, byte[] data)
    {
        var typeAndData = new byte[4 + data.Length];
        Encoding.ASCII.GetBytes(type, typeAndData);
        data.CopyTo(typeAndData, 4);

        Span<byte> buffer = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(buffer, data.Length);
        png.Write(buffer);
        png.Write(typeAndData);
        BinaryPrimitives.WriteUInt32BigEndian(buffer, Crc32.HashToUInt32(typeAndData));
        png.Write(buffer);
    }

    private readonly record struct Rgb(byte Red, byte Green, byte Blue);
}
