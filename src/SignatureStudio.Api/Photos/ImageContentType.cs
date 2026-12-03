namespace SignatureStudio.Api.Photos;

public static class ImageContentType
{
    public const string Png = "image/png";
    public const string Jpeg = "image/jpeg";

    public static ReadOnlySpan<byte> PngSignature => [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];

    private static ReadOnlySpan<byte> JpegSignature => [0xFF, 0xD8, 0xFF];

    public static string? Detect(ReadOnlySpan<byte> content) =>
        content.StartsWith(PngSignature) ? Png
        : content.StartsWith(JpegSignature) ? Jpeg
        : null;
}
