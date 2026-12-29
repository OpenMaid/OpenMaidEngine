using System.IO;
using System.Linq;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Xunit;

public class CurDecoderTests
{
    [Fact]
    [Trait("Category", "Workspace")]
    public void HimegariCursor_DecodesPixelsAndHotspot()
    {
        var resources = ResourceMap.Load();
        var entry = resources.ResolveCursor(0x3318);

        Assert.NotNull(entry);
        Assert.Equal("CURSOR03.CUR", entry!.Name);
        var cursor = resources.DecodeCursor(entry);

        Assert.Equal(32, cursor.Image.Width);
        Assert.Equal(32, cursor.Image.Height);
        Assert.Equal(25, cursor.HotspotX);
        Assert.Equal(25, cursor.HotspotY);
        Assert.Contains(cursor.Image.Pixels.Where((_, i) => i % 4 == 3), alpha => alpha == 0);
        Assert.Contains(cursor.Image.Pixels.Where((_, i) => i % 4 == 3), alpha => alpha == 255);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void HimegariPanCursor_DecodesFourBitPixelsAndHotspot()
    {
        var resources = ResourceMap.Load();
        var entry = resources.ResolveCursor(0x32ce);

        Assert.NotNull(entry);
        Assert.Equal("CURSOR09.CUR", entry!.Name);
        var cursor = resources.DecodeCursor(entry);

        Assert.Equal(32, cursor.Image.Width);
        Assert.Equal(32, cursor.Image.Height);
        Assert.Equal(16, cursor.HotspotX);
        Assert.Equal(14, cursor.HotspotY);
        AssertPixel(cursor.Image, 0, 0, 0, 0, 0, 0);
        AssertPixel(cursor.Image, 10, 10, 128, 128, 128, 255);
        AssertPixel(cursor.Image, 12, 24, 0, 0, 128, 255);
    }

    /// <summary>A bottom-up 32-bit cursor whose left half is opaque white and whose right half is clear.</summary>
    private static byte[] TrueColour(int size, int hotspot)
    {
        int mask = (size + 31) / 32 * 4 * size, pixels = size * size * 4;
        var file = new byte[22 + 40 + pixels + mask];
        var writer = new BinaryWriter(new MemoryStream(file));
        writer.Write((short)0); writer.Write((short)2); writer.Write((short)1);
        writer.Write((byte)size); writer.Write((byte)size); writer.Write((byte)0); writer.Write((byte)0);
        writer.Write((short)hotspot); writer.Write((short)hotspot);
        writer.Write(40 + pixels + mask);
        writer.Write(22);
        writer.Write(40);
        writer.Write(size);
        writer.Write(2 * size);
        writer.Write((short)1); writer.Write((short)32);
        writer.Seek(24, SeekOrigin.Current);
        for (int i = 0; i < size * size; i++) writer.Write(i % size < size / 2 ? 0xffffffffu : 0u);
        // One blue pixel in the picture's top row, which the file has last.
        writer.Seek(22 + 40 + (size - 1) * size * 4, SeekOrigin.Begin);
        writer.Write(0x800000ffu);
        return file;
    }

    [Fact]
    public void ATrueColourCursorKeepsItsOwnAlpha()
    {
        CursorImage cursor = CurDecoder.Decode(TrueColour(32, 6));
        Assert.Equal((32, 32, 6, 6), (cursor.Image.Width, cursor.Image.Height, cursor.HotspotX, cursor.HotspotY));
        AssertPixel(cursor.Image, 0, 0, 0, 0, 255, 128);
        AssertPixel(cursor.Image, 1, 0, 255, 255, 255, 255);
        AssertPixel(cursor.Image, 16, 0, 0, 0, 0, 0);
    }

    [Fact]
    public void ALargerCursorIsScaledToTheStandardSizeWithItsHotspot()
    {
        CursorImage cursor = CurDecoder.Decode(TrueColour(40, 6));
        Assert.Equal((32, 32, 5, 5), (cursor.Image.Width, cursor.Image.Height, cursor.HotspotX, cursor.HotspotY));
        AssertPixel(cursor.Image, 5, 20, 255, 255, 255, 255);
        AssertPixel(cursor.Image, 25, 20, 0, 0, 0, 0);
        // The edge fades in alpha alone: the clear side's black does not darken it.
        Assert.All(Enumerable.Range(0, 32).Where(x => cursor.Image.Pixels[(20 * 32 + x) * 4 + 3] != 0),
                   x => Assert.Equal(255, cursor.Image.Pixels[(20 * 32 + x) * 4]));
    }

    [Fact]
    public void TruncatedCursor_IsRejected()
        => Assert.Throws<InvalidDataException>(() => CurDecoder.Decode(new byte[21], "bad.cur"));

    private static void AssertPixel(RgbaImage image, int x, int y,
                                    byte r, byte g, byte b, byte a)
    {
        int offset = (y * image.Width + x) * 4;
        Assert.Equal(r, image.Pixels[offset]);
        Assert.Equal(g, image.Pixels[offset + 1]);
        Assert.Equal(b, image.Pixels[offset + 2]);
        Assert.Equal(a, image.Pixels[offset + 3]);
    }
}
