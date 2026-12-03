using System.Buffers.Binary;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>
/// Writes an <see cref="RgbaImage"/> as an Eushully AGF, the inverse of <see cref="AgfDecoder"/>. The layout is the
/// one the shipped pictures have (Kamidori's <c>$3$CS045AZA.AGF</c>, Himegari's <c>CP005AA.AGF</c>):
/// <list type="bullet">
/// <item>a 0x18-byte outer header: <c>ACGF</c>, the type, 0, the information section's expanded size twice, and its
/// stored size;</item>
/// <item>the information section: a BITMAPFILEHEADER whose <c>BM</c> is zeroed, padded to 16 bytes, a
/// BITMAPINFOHEADER and, for 8 bits a pixel, a 256-entry palette;</item>
/// <item>the pixel section: a 12-byte header (the expanded size twice and the stored size), then bottom-up BGR rows
/// padded to four bytes;</item>
/// <item>for type 2, the <c>ACIF</c> alpha plane: a 0x24-byte header (<c>ACIF</c>, 2, 0, width × height, width,
/// height, then width × height twice and the stored size) and one byte a pixel, top-down.</item>
/// </list>
/// Each section is LZSS (<see cref="LzssEncoder"/>), or stored as is when that is no smaller, which equal expanded and
/// stored sizes mark. An image with fewer than 257 colours is written at 8 bits a pixel with a palette, as the shipped
/// sprites and status pictures are; any other at 24. An image whose every pixel is opaque is type 1, with no alpha
/// plane; any other is type 2.
/// </summary>
public static class AgfEncoder
{
    private const int OuterHeaderSize = 0x18;
    private const int InfoHeaderSize = 0x38;
    private const int AlphaHeaderSize = 0x24;

    public static byte[] Encode(RgbaImage image)
    {
        ArgumentNullException.ThrowIfNull(image);
        int width = image.Width, height = image.Height;
        if (width <= 0 || height <= 0) throw new ArgumentException("an AGF needs a width and a height above 0");
        long pixelCount = (long)width * height;
        if (pixelCount > int.MaxValue / 4 || image.Pixels.Length != pixelCount * 4)
            throw new ArgumentException($"the image's pixels do not hold {width} x {height} RGBA values");

        byte[] rgba = image.Pixels;
        bool opaque = true;
        for (int i = 3; i < rgba.Length; i += 4)
            if (rgba[i] != 255) { opaque = false; break; }

        Dictionary<int, int>? paletteIndex = Palette(rgba);
        int bpp = paletteIndex is null ? 24 : 8;
        int rowBytes = width * bpp / 8;
        int stride = (rowBytes + 3) & ~3;
        int imageSize = checked(stride * height);

        byte[] info = new byte[InfoHeaderSize + (paletteIndex is null ? 0 : 256 * 4)];
        int pixelOffset = 14 + 40 + (paletteIndex is null ? 0 : 256 * 4);
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x02), checked(pixelOffset + imageSize));
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x0a), pixelOffset);
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x10), 40);
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x14), width);
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x18), height);
        BinaryPrimitives.WriteInt16LittleEndian(info.AsSpan(0x1c), 1);
        BinaryPrimitives.WriteInt16LittleEndian(info.AsSpan(0x1e), (short)bpp);
        BinaryPrimitives.WriteInt32LittleEndian(info.AsSpan(0x24), imageSize);
        if (paletteIndex is not null)
            foreach ((int rgb, int index) in paletteIndex)
            {
                int at = InfoHeaderSize + index * 4;
                info[at] = (byte)rgb;              // blue
                info[at + 1] = (byte)(rgb >> 8);   // green
                info[at + 2] = (byte)(rgb >> 16);  // red
            }

        byte[] pixels = new byte[imageSize];
        for (int y = 0; y < height; y++)
        {
            int row = (height - 1 - y) * stride;
            int src = y * width * 4;
            for (int x = 0; x < width; x++, src += 4)
            {
                if (paletteIndex is not null)
                    pixels[row + x] = (byte)paletteIndex[Rgb(rgba, src)];
                else
                {
                    int at = row + x * 3;
                    pixels[at] = rgba[src + 2];
                    pixels[at + 1] = rgba[src + 1];
                    pixels[at + 2] = rgba[src];
                }
            }
        }

        byte[] infoStored = LzssEncoder.EncodeOrVerbatim(info);
        byte[] pixelsStored = LzssEncoder.EncodeOrVerbatim(pixels);
        byte[]? alpha = null, alphaStored = null;
        if (!opaque)
        {
            alpha = new byte[pixelCount];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = rgba[i * 4 + 3];
            alphaStored = LzssEncoder.EncodeOrVerbatim(alpha);
        }

        int length = checked(OuterHeaderSize + infoStored.Length + 12 + pixelsStored.Length
                             + (alphaStored is null ? 0 : AlphaHeaderSize + alphaStored.Length));
        byte[] file = new byte[length];
        Span<byte> span = file;
        "ACGF"u8.CopyTo(span);
        BinaryPrimitives.WriteInt32LittleEndian(span[0x04..], opaque ? 1 : 2);
        BinaryPrimitives.WriteInt32LittleEndian(span[0x0c..], info.Length);
        BinaryPrimitives.WriteInt32LittleEndian(span[0x10..], info.Length);
        BinaryPrimitives.WriteInt32LittleEndian(span[0x14..], infoStored.Length);
        int at0 = OuterHeaderSize;
        infoStored.CopyTo(span[at0..]);
        at0 += infoStored.Length;
        BinaryPrimitives.WriteInt32LittleEndian(span[at0..], pixels.Length);
        BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 4)..], pixels.Length);
        BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 8)..], pixelsStored.Length);
        at0 += 12;
        pixelsStored.CopyTo(span[at0..]);
        at0 += pixelsStored.Length;
        if (alpha is not null && alphaStored is not null)
        {
            "ACIF"u8.CopyTo(span[at0..]);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x04)..], 2);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x0c)..], alpha.Length);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x10)..], width);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x14)..], height);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x18)..], alpha.Length);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x1c)..], alpha.Length);
            BinaryPrimitives.WriteInt32LittleEndian(span[(at0 + 0x20)..], alphaStored.Length);
            alphaStored.CopyTo(span[(at0 + AlphaHeaderSize)..]);
        }
        return file;
    }

    /// <summary>The image's colours, each to its palette index in first-seen order, or null when there are more than
    /// 256.</summary>
    private static Dictionary<int, int>? Palette(byte[] rgba)
    {
        var colours = new Dictionary<int, int>();
        for (int i = 0; i < rgba.Length; i += 4)
        {
            int rgb = Rgb(rgba, i);
            if (colours.ContainsKey(rgb)) continue;
            if (colours.Count == 256) return null;
            colours.Add(rgb, colours.Count);
        }
        return colours;
    }

    private static int Rgb(byte[] rgba, int at) => rgba[at] << 16 | rgba[at + 1] << 8 | rgba[at + 2];
}
