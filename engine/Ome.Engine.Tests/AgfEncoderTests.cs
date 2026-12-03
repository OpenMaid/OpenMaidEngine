using System.Buffers.Binary;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Tests;

public class AgfEncoderTests
{
    [Fact]
    public void AnOpaqueTruecolourImageIsTypeOneAtTwentyFourBitsAndDecodesBack()
    {
        // Width 23: a 24-bit row of 69 bytes pads to 72; 276 pixels of distinct colours need more than a palette.
        RgbaImage image = Gradient(23, 12, alpha: (_, _) => 255, colours: 300);
        byte[] agf = AgfEncoder.Encode(image);

        Assert.Equal("ACGF"u8.ToArray(), agf[..4]);
        Assert.Equal(1, I32(agf, 4));
        Assert.Equal(24, InfoBitsPerPixel(agf));
        Assert.Equal(image.Pixels, AgfDecoder.Decode(agf).Pixels);
    }

    [Fact]
    public void ATranslucentTruecolourImageCarriesAnAcifPlane()
    {
        RgbaImage image = Gradient(19, 15, alpha: (x, y) => (byte)(x * 13 + y), colours: 300);
        byte[] agf = AgfEncoder.Encode(image);

        Assert.Equal(2, I32(agf, 4));
        Assert.Equal(24, InfoBitsPerPixel(agf));
        Assert.Contains("ACIF", System.Text.Encoding.ASCII.GetString(agf));
        RgbaImage decoded = AgfDecoder.Decode(agf);
        Assert.Equal((image.Width, image.Height), (decoded.Width, decoded.Height));
        Assert.Equal(image.Pixels, decoded.Pixels);
    }

    [Fact]
    public void FewColoursAreWrittenWithAPaletteAtEightBits()
    {
        // Width 5: an 8-bit row of 5 bytes pads to 8.
        RgbaImage image = Gradient(5, 3, alpha: (x, _) => x == 0 ? (byte)0 : (byte)255, colours: 4);
        byte[] agf = AgfEncoder.Encode(image);

        Assert.Equal(8, InfoBitsPerPixel(agf));
        Assert.Equal(image.Pixels, AgfDecoder.Decode(agf).Pixels);
    }

    [Fact]
    public void TwoHundredFiftySixColoursStillTakeAPaletteAndOneMoreDoesNot()
    {
        Assert.Equal(8, InfoBitsPerPixel(AgfEncoder.Encode(Gradient(16, 16, (_, _) => 255, colours: 256))));
        RgbaImage many = Gradient(17, 16, (_, _) => 255, colours: 257);
        byte[] agf = AgfEncoder.Encode(many);
        Assert.Equal(24, InfoBitsPerPixel(agf));
        Assert.Equal(many.Pixels, AgfDecoder.Decode(agf).Pixels);
    }

    [Fact]
    public void ARepetitiveImageIsCompressedAndStillDecodes()
    {
        var pixels = new byte[64 * 64 * 4];
        for (int i = 0; i < pixels.Length; i += 4) { pixels[i] = 200; pixels[i + 1] = 100; pixels[i + 2] = 50; pixels[i + 3] = 255; }
        var image = new RgbaImage(64, 64, pixels);
        byte[] agf = AgfEncoder.Encode(image);

        Assert.True(agf.Length < 64 * 64, $"{agf.Length} bytes is not compressed");
        Assert.Equal(pixels, AgfDecoder.Decode(agf).Pixels);
    }

    [Fact]
    public void ThePixelsMustMatchTheSize()
    {
        Assert.Throws<ArgumentException>(() => AgfEncoder.Encode(new RgbaImage(2, 2, new byte[12])));
        Assert.Throws<ArgumentException>(() => AgfEncoder.Encode(new RgbaImage(0, 2, [])));
    }

    /// <summary>An image whose pixel k has colour k mod <paramref name="colours"/>, each colour distinct.</summary>
    private static RgbaImage Gradient(int width, int height, Func<int, int, byte> alpha, int colours)
    {
        var pixels = new byte[width * height * 4];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int k = (y * width + x) % colours, at = (y * width + x) * 4;
                pixels[at] = (byte)(k * 7);
                pixels[at + 1] = (byte)(k / 37);
                pixels[at + 2] = (byte)(255 - k % 256);
                pixels[at + 3] = alpha(x, y);
            }
        return new RgbaImage(width, height, pixels);
    }

    private static int InfoBitsPerPixel(byte[] agf)
    {
        int expanded = I32(agf, 0x0c), stored = I32(agf, 0x14);
        byte[] section = agf.AsSpan(0x18, stored).ToArray();
        byte[] info = expanded == stored ? section : LzssDecoder.Decode(section, expanded);
        return BinaryPrimitives.ReadInt16LittleEndian(info.AsSpan(0x1e));
    }

    private static int I32(byte[] data, int at) => BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at));
}
