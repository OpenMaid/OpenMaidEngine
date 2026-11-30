using System.Buffers.Binary;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>
/// The reader for the DirectDraw Surface textures a <c>.CMO</c> mesh names (天冥のコンキスタ's
/// <c>_FBX_LEAF_HAPPA01.PNG.DDS</c>), which AGE 4.82J hands to DirectX Tool Kit's <c>CreateDDSTextureFromMemory</c>
/// (<c>effect_factory_create_texture_from_memory@0x5050d0</c>).
/// </summary>
/// <remarks>
/// <para>The layout is DirectX Tool Kit's <c>Src/DDS.h</c> and Microsoft's DDS_HEADER and DDS_PIXELFORMAT: the magic
/// <c>DDS </c>, a 124-byte header (its size, flags, height at +8, width at +12, then the pitch, depth and mip count),
/// whose pixel format at +72 is 32 bytes (size, flags at +4, FourCC at +8, bit count at +12, then the red, green, blue
/// and alpha masks), then the pixels from byte 128, top row first.</para>
/// <para>It reads what the catalog has: an uncompressed 32-bit RGB format with the masks <c>DDSTextureLoader</c>'s
/// <c>GetDXGIFormat</c> maps to R8G8B8A8_UNORM (red 0xff, green 0xff00, blue 0xff0000, alpha 0xff000000; the catalog's
/// file), B8G8R8A8_UNORM (red 0xff0000, blue 0xff) or B8G8R8X8_UNORM (that with no alpha mask, read as opaque). Only
/// the top mip level is read; a row is <c>width × 4</c> bytes, as the loader computes it whatever the header's pitch.
/// A FourCC format (compressed, or a DX10 header), another bit count or mask, a cube map and a volume are refused.</para>
/// </remarks>
public static class DdsDecoder
{
    private const int HeaderBytes = 4 + 124;
    private const uint FourCcFlag = 0x4, RgbFlag = 0x40;
    private const uint CubeMapFlag = 0x200, VolumeFlag = 0x200000;

    public static RgbaImage Decode(byte[] bytes, string name)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length < HeaderBytes || bytes[0] != 'D' || bytes[1] != 'D' || bytes[2] != 'S' || bytes[3] != ' ')
            throw new InvalidDataException($"{name}: not a DDS file (no 'DDS ' magic and 124-byte header)");
        ReadOnlySpan<byte> header = bytes.AsSpan(4, 124);
        uint size = UInt(header, 0), height = UInt(header, 8), width = UInt(header, 12);
        uint formatSize = UInt(header, 72), formatFlags = UInt(header, 76), bits = UInt(header, 84);
        uint red = UInt(header, 88), green = UInt(header, 92), blue = UInt(header, 96), alpha = UInt(header, 100);
        uint caps2 = UInt(header, 108);
        if (size != 124 || formatSize != 32)
            throw new InvalidDataException($"{name}: a DDS header of {size} bytes with a {formatSize}-byte pixel format");
        if ((formatFlags & FourCcFlag) != 0)
            throw new InvalidDataException($"{name}: a FourCC DDS format; the port reads uncompressed 32-bit RGB only");
        if ((caps2 & (CubeMapFlag | VolumeFlag)) != 0)
            throw new InvalidDataException($"{name}: a DDS cube map or volume; the port reads 2D textures only");
        bool redFirst = red == 0xff && green == 0xff00 && blue == 0xff0000 && alpha == 0xff000000;
        bool blueFirst = red == 0xff0000 && green == 0xff00 && blue == 0xff && alpha is 0xff000000 or 0;
        if ((formatFlags & RgbFlag) == 0 || bits != 32 || !(redFirst || blueFirst))
            throw new InvalidDataException(
                $"{name}: DDS pixels of {bits} bits with masks {red:x8} {green:x8} {blue:x8} {alpha:x8}; the port reads "
                + "R8G8B8A8, B8G8R8A8 and B8G8R8X8 only");
        if (width == 0 || height == 0 || width > 16384 || height > 16384)
            throw new InvalidDataException($"{name}: a DDS texture of {width} by {height}");
        long pixelBytes = (long)width * height * 4;
        if (bytes.Length - HeaderBytes < pixelBytes)
            throw new InvalidDataException($"{name}: the DDS file ends inside its first level");

        var pixels = new byte[pixelBytes];
        ReadOnlySpan<byte> source = bytes.AsSpan(HeaderBytes, (int)pixelBytes);
        for (int at = 0; at < pixels.Length; at += 4)
        {
            if (redFirst)
            {
                source.Slice(at, 4).CopyTo(pixels.AsSpan(at, 4));
                continue;
            }
            pixels[at] = source[at + 2];
            pixels[at + 1] = source[at + 1];
            pixels[at + 2] = source[at];
            pixels[at + 3] = alpha == 0 ? (byte)0xff : source[at + 3];
        }
        return new RgbaImage((int)width, (int)height, pixels);
    }

    private static uint UInt(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadUInt32LittleEndian(data[at..]);
}
