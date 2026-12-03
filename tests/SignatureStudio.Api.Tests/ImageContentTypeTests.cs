using SignatureStudio.Api.Photos;

namespace SignatureStudio.Api.Tests;

public class ImageContentTypeTests
{
    [Fact]
    public void Detects_png_from_its_signature() =>
        Assert.Equal(ImageContentType.Png, ImageContentType.Detect(Identicon.CreatePng("ada")));

    [Fact]
    public void Detects_jpeg_from_its_signature() =>
        Assert.Equal(ImageContentType.Jpeg, ImageContentType.Detect([0xFF, 0xD8, 0xFF, 0xDB]));

    [Theory]
    [InlineData(new byte[0])]
    [InlineData(new byte[] { 0x47, 0x49, 0x46, 0x38 })]
    [InlineData(new byte[] { 0x3C, 0x73, 0x76, 0x67 })]
    public void Rejects_anything_else(byte[] content) => Assert.Null(ImageContentType.Detect(content));
}
