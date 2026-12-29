using System.Buffers.Binary;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>A decoded Windows cursor image and its native hotspot.</summary>
public sealed record CursorImage(RgbaImage Image, int HotspotX, int HotspotY);

/// <summary>Decoder for the games' Windows .CUR resources: 1-bit and 4-bit with a palette, and 32-bit with its own alpha
/// (百千の定にかわたれし剋's CURSOR11.CUR). One that is not 32x32 is scaled to it, as AGE's LoadCursorFromFile does at
/// Windows' standard cursor size.</summary>
public static class CurDecoder
{
    private const int StandardSize = 32;

    public static CursorImage Decode(ReadOnlySpan<byte> file, string name = "CUR")
    {
        if (file.Length < 22 || U16(file, 0) != 0 || U16(file, 2) != 2 || U16(file, 4) < 1)
            throw new InvalidDataException($"{name}: expected a Windows cursor directory");

        int width = file[6] == 0 ? 256 : file[6];
        int height = file[7] == 0 ? 256 : file[7];
        int hotspotX = U16(file, 10);
        int hotspotY = U16(file, 12);
        int imageSize = I32(file, 14);
        int imageOffset = I32(file, 18);
        if (imageSize <= 0 || imageOffset < 22 || imageOffset > file.Length - imageSize)
            throw new InvalidDataException($"{name}: cursor image range is invalid");

        int headerSize = I32(file, imageOffset);
        if (headerSize < 40 || imageOffset > file.Length - headerSize)
            throw new InvalidDataException($"{name}: unsupported bitmap header");
        int dibWidth = I32(file, imageOffset + 4);
        int dibHeight = I32(file, imageOffset + 8);
        int planes = U16(file, imageOffset + 12);
        int bitsPerPixel = U16(file, imageOffset + 14);
        int compression = I32(file, imageOffset + 16);
        if (dibWidth != width || System.Math.Abs(dibHeight) != height * 2 || planes != 1
            || bitsPerPixel is not (1 or 4 or 32) || compression != 0)
            throw new InvalidDataException(
                $"{name}: expected an uncompressed 1-bit, 4-bit or 32-bit {width}x{height} cursor");

        int paletteOffset = checked(imageOffset + headerSize);
        int colorsUsed = I32(file, imageOffset + 32);
        bool direct = bitsPerPixel == 32;
        int maximumPaletteEntries = direct ? 0 : 1 << bitsPerPixel;
        int paletteEntries = colorsUsed == 0 ? maximumPaletteEntries : colorsUsed;
        if (paletteEntries < (direct ? 0 : 1) || paletteEntries > maximumPaletteEntries)
            throw new InvalidDataException($"{name}: cursor palette size is invalid");
        int paletteBytes = checked(paletteEntries * 4);
        if (paletteOffset > file.Length - paletteBytes)
            throw new InvalidDataException($"{name}: palette is truncated");

        int xorStride = checked(((width * bitsPerPixel + 31) / 32) * 4);
        int andStride = checked(((width + 31) / 32) * 4);
        int xorBytes = checked(xorStride * height);
        int andBytes = checked(andStride * height);
        int xorOffset = checked(paletteOffset + paletteBytes);
        int andOffset = checked(xorOffset + xorBytes);
        if (andOffset > file.Length - andBytes)
            throw new InvalidDataException($"{name}: cursor masks are truncated");

        var rgba = new byte[checked(width * height * 4)];
        bool bottomUp = dibHeight > 0;
        for (int y = 0; y < height; y++)
        {
            int sourceY = bottomUp ? height - 1 - y : y;
            int xorRow = xorOffset + sourceY * xorStride;
            int andRow = andOffset + sourceY * andStride;
            for (int x = 0; x < width; x++)
            {
                int dst = (y * width + x) * 4;
                if (direct)
                {
                    int pixel = xorRow + x * 4;
                    (rgba[dst], rgba[dst + 1], rgba[dst + 2], rgba[dst + 3]) =
                        (file[pixel + 2], file[pixel + 1], file[pixel], file[pixel + 3]);
                    continue;
                }
                int paletteIndex = bitsPerPixel == 1
                    ? (file[xorRow + (x >> 3)] >> (7 - (x & 7))) & 1
                    : (file[xorRow + (x >> 1)] >> ((1 - (x & 1)) * 4)) & 0xf;
                int maskShift = 7 - (x & 7);
                bool transparent = ((file[andRow + (x >> 3)] >> maskShift) & 1) != 0
                                   && paletteIndex == 0;
                int palette = paletteOffset + paletteIndex * 4;
                rgba[dst] = file[palette + 2];
                rgba[dst + 1] = file[palette + 1];
                rgba[dst + 2] = file[palette];
                rgba[dst + 3] = transparent ? (byte)0 : (byte)255;
            }
        }

        if (width == StandardSize && height == StandardSize)
            return new CursorImage(new RgbaImage(width, height, rgba), hotspotX, hotspotY);
        return new CursorImage(new RgbaImage(StandardSize, StandardSize, ScaleToStandard(rgba, width, height)),
                               ScaleHotspot(hotspotX, width), ScaleHotspot(hotspotY, height));
    }

    // Windows makes 6 of 40 a 5.
    private static int ScaleHotspot(int at, int size) => (at * StandardSize + size / 2) / size;

    // Bilinear between pixel centres, the colours weighted by their alpha: against LoadCursorFromFileW's 32x32 of
    // CURSOR11.CUR a channel is 1.1 levels off on average, 23 at most.
    private static byte[] ScaleToStandard(byte[] source, int width, int height)
    {
        var scaled = new byte[StandardSize * StandardSize * 4];
        Span<double> sum = stackalloc double[4];
        for (int y = 0; y < StandardSize; y++)
        {
            (int y0, int y1, double fy) = Between(y, height);
            for (int x = 0; x < StandardSize; x++)
            {
                (int x0, int x1, double fx) = Between(x, width);
                sum.Clear();
                Add(sum, source, (y0 * width + x0) * 4, (1 - fx) * (1 - fy));
                Add(sum, source, (y0 * width + x1) * 4, fx * (1 - fy));
                Add(sum, source, (y1 * width + x0) * 4, (1 - fx) * fy);
                Add(sum, source, (y1 * width + x1) * 4, fx * fy);
                if (sum[3] <= 0) continue;
                int dst = (y * StandardSize + x) * 4;
                for (int c = 0; c < 3; c++) scaled[dst + c] = (byte)System.Math.Round(sum[c] / sum[3]);
                scaled[dst + 3] = (byte)System.Math.Round(sum[3]);
            }
        }
        return scaled;

        static (int, int, double) Between(int to, int size)
        {
            double at = System.Math.Clamp((to + 0.5) * size / StandardSize - 0.5, 0, size - 1);
            int first = (int)at;
            return (first, System.Math.Min(first + 1, size - 1), at - first);
        }

        static void Add(Span<double> sum, byte[] source, int at, double weight)
        {
            double alpha = source[at + 3] * weight;
            for (int c = 0; c < 3; c++) sum[c] += source[at + c] * alpha;
            sum[3] += alpha;
        }
    }

    private static int U16(ReadOnlySpan<byte> data, int offset)
    {
        if ((uint)offset > (uint)(data.Length - 2)) throw new InvalidDataException("CUR: truncated field");
        return BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);
    }

    private static int I32(ReadOnlySpan<byte> data, int offset)
    {
        if ((uint)offset > (uint)(data.Length - 4)) throw new InvalidDataException("CUR: truncated field");
        return BinaryPrimitives.ReadInt32LittleEndian(data[offset..]);
    }
}
