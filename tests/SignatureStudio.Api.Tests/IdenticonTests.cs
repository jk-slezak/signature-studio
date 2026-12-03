using System.Buffers.Binary;
using SignatureStudio.Api.Photos;

namespace SignatureStudio.Api.Tests;

public class IdenticonTests
{
    private const int IhdrWidthOffset = 16;
    private const int IhdrHeightOffset = 20;

    [Fact]
    public void Creates_square_png_of_the_declared_size()
    {
        var png = Identicon.CreatePng("anna-kowalska");

        Assert.Equal(Identicon.SizeInPixels, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(IhdrWidthOffset)));
        Assert.Equal(Identicon.SizeInPixels, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(IhdrHeightOffset)));
    }

    [Fact]
    public void Is_deterministic_for_the_same_seed()
    {
        Assert.Equal(Identicon.CreatePng("anna-kowalska"), Identicon.CreatePng("anna-kowalska"));
    }

    [Fact]
    public void Differs_between_seeds()
    {
        Assert.NotEqual(Identicon.CreatePng("anna-kowalska"), Identicon.CreatePng("marek-nowicki"));
    }
}
