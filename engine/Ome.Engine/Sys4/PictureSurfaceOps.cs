using System.Runtime.InteropServices;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>Which way a stretched copy turns its source over (op 0xe's twelfth operand: DirectDraw's
/// DDBLTFX_MIRRORLEFTRIGHT and DDBLTFX_MIRRORUPDOWN).</summary>
public enum PictureMirror { None, LeftToRight, TopToBottom }

/// <summary>
/// The pixel work of the SYS3 builds' picture surfaces, on opaque images (docs/engine-re.md, "ARCGameEngine 0.87D" and
/// "AGE 3.37C"): the copies DirectDraw makes, a fill, and the blends of 0.87D, which are here, and of 3.37C
/// (PictureSurfaceOps.Mmx.cs). Every pixel stays at alpha 255, so a pixel is compared and moved whole. The caller has
/// checked the rectangles: each lies inside its image.
/// </summary>
public static partial class PictureSurfaceOps
{
    /// <summary>The blends' whole level. The scripts give sixteenths of it.</summary>
    public const int FullLevel = 256;

    /// <summary>The key colour a surface has until a script sets another: pure green.</summary>
    public const int DefaultKey = 0x00ff00;

    // A pixel as the images hold it, whatever the machine's byte order.
    private static uint Pixel(byte red, byte green, byte blue)
    {
        ReadOnlySpan<byte> bytes = [red, green, blue, 255];
        return MemoryMarshal.Read<uint>(bytes);
    }

    private static uint Pixel(int rgb) => Pixel((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    private static readonly uint KeyPixel = Pixel(DefaultKey);

    private static ReadOnlySpan<uint> Read(RgbaImage image) => MemoryMarshal.Cast<byte, uint>(image.Pixels);
    private static Span<uint> Write(RgbaImage image) => MemoryMarshal.Cast<byte, uint>(image.Pixels.AsSpan());

    /// <summary>Copies a rectangle, all of it or without the pixels of the source's key colour. The two images
    /// differ.</summary>
    public static void Copy(RgbaImage source, RgbaImage destination, int sourceX, int sourceY, int width, int height,
                            int destinationX, int destinationY, bool opaque, int keyRgb = DefaultKey)
    {
        uint key = Pixel(keyRgb);
        ReadOnlySpan<uint> from = Read(source);
        Span<uint> to = Write(destination);
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<uint> line = from.Slice((sourceY + row) * source.Width + sourceX, width);
            Span<uint> target = to.Slice((destinationY + row) * destination.Width + destinationX, width);
            if (opaque)
            {
                line.CopyTo(target);
                continue;
            }
            for (int column = 0; column < width; column++)
                if (line[column] != key) target[column] = line[column];
        }
    }

    /// <summary>Copies a rectangle into one of another size, and turned over when asked. Which source pixel each one takes
    /// is DirectDraw's own rule in system memory, where the scripts' pictures are: <see cref="Horizontal"/>,
    /// <see cref="Vertical"/> and <see cref="Mirrored"/>. The two images differ.</summary>
    public static void Stretch(RgbaImage source, RgbaImage destination, int sourceX, int sourceY, int sourceWidth,
                               int sourceHeight, int destinationX, int destinationY, int width, int height, bool opaque,
                               PictureMirror mirror, int keyRgb = DefaultKey)
    {
        uint key = Pixel(keyRgb);
        ReadOnlySpan<uint> from = Read(source);
        Span<uint> to = Write(destination);
        var columns = new int[width];
        for (int column = 0; column < width; column++)
            columns[column] = sourceX + mirror switch
            {
                PictureMirror.None => Horizontal(column, sourceWidth, width),
                PictureMirror.LeftToRight => Mirrored(width - 1 - column, sourceWidth, width),
                _ => Mirrored(column, sourceWidth, width),
            };
        for (int row = 0; row < height; row++)
        {
            int at = mirror switch
            {
                PictureMirror.None => Vertical(row, sourceHeight, height),
                PictureMirror.TopToBottom => Mirrored(height - 1 - row, sourceHeight, height),
                _ => Mirrored(row, sourceHeight, height),
            };
            ReadOnlySpan<uint> line = from.Slice((sourceY + at) * source.Width, source.Width);
            Span<uint> target = to.Slice((destinationY + row) * destination.Width + destinationX, width);
            for (int column = 0; column < width; column++)
            {
                uint pixel = line[columns[column]];
                if (opaque || pixel != key) target[column] = pixel;
            }
        }
    }

    // The source pixel for each of a stretched copy's, as native AGE 0.87D's own copies took them on Windows 10: about 1,200
    // copies of up to 240 pixels a side, every row and column of each (docs/engine-re.md, "ARCGameEngine 0.87D"). An enlarged
    // picture takes the pixel under the centre. Where the centre falls between two, a column takes the left one and a row
    // the lower one.
    private static int Horizontal(int at, int sourceLength, int length)
        => length < sourceLength ? Shrunk(at, sourceLength, length)
                                 : (int)(((2L * at + 1) * sourceLength - 1) / (2L * length));

    private static int Vertical(int at, int sourceLength, int length)
        => length < sourceLength ? Shrunk(at, sourceLength, length)
                                 : (int)((2L * at + 1) * sourceLength / (2L * length));

    // The pixel nearest to the left or upper edge, and half of the whole pixels between two further on.
    private static int Shrunk(int at, int sourceLength, int length)
        => (int)((2L * at * sourceLength + length) / (2L * length)) + sourceLength / (2 * length);

    // A copy turned over either way, on both of its axes: the pixel under the edge, counted from the turned side.
    private static int Mirrored(int at, int sourceLength, int length) => (int)((long)at * sourceLength / length);

    /// <summary>Fills a rectangle with 0xRRGGBB.</summary>
    public static void Fill(RgbaImage destination, int x, int y, int width, int height, int rgb)
    {
        uint pixel = Pixel(rgb);
        Span<uint> to = Write(destination);
        for (int row = 0; row < height; row++) to.Slice((y + row) * destination.Width + x, width).Fill(pixel);
    }

    /// <summary>
    /// Native's blend table (0.87D's 0x416df0 has a row for each sixteenth, 3.37C's 0x430fe0 one for each of the 257
    /// levels, and the shared rows are alike): what a channel's value gives at each level. A level up to the half is the
    /// value times the level, rounded down, and one past it is what the level that completes it leaves of the value, so
    /// two levels that make the whole add up to the value, but for the two halves, which lose an odd value's half.
    /// </summary>
    private static readonly byte[] Levels = BuildLevels();

    private static byte[] BuildLevels()
    {
        var table = new byte[(FullLevel + 1) * 256];
        for (int level = 0; level <= FullLevel; level++)
            for (int value = 0; value < 256; value++)
                table[level * 256 + value] = (byte)(level <= FullLevel / 2 || level == FullLevel
                    ? value * level / FullLevel
                    : value - value * (FullLevel - level) / FullLevel);
        return table;
    }

    /// <summary>One level's part of a channel.</summary>
    public static byte Share(int level, byte value) => Levels[level * 256 + value];

    /// <summary>AGE 0.87D's blend of a colour over a rectangle (0x417130): <paramref name="level"/> of 0xRRGGBB and the
    /// rest of the source. A pixel of the key colour is copied as it is. The source may be the destination, at the same
    /// place.</summary>
    public static void BlendColour(RgbaImage source, RgbaImage destination, int x, int y, int width, int height,
                                   int destinationX, int destinationY, int level, int rgb)
    {
        ReadOnlySpan<byte> rest = Levels.AsSpan((FullLevel - level) * 256, 256);
        byte red = Share(level, (byte)(rgb >> 16)), green = Share(level, (byte)(rgb >> 8)),
             blue = Share(level, (byte)rgb);
        ReadOnlySpan<byte> from = source.Pixels;
        Span<byte> to = destination.Pixels;
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<byte> line = from.Slice(((y + row) * source.Width + x) * 4, width * 4);
            Span<byte> target = to.Slice(((destinationY + row) * destination.Width + destinationX) * 4, width * 4);
            for (int at = 0; at < line.Length; at += 4)
            {
                byte r = line[at], g = line[at + 1], b = line[at + 2];
                bool key = r == 0 && g == 255 && b == 0;
                target[at] = key ? r : (byte)(rest[r] + red);
                target[at + 1] = key ? g : (byte)(rest[g] + green);
                target[at + 2] = key ? b : (byte)(rest[b] + blue);
                target[at + 3] = 255;
            }
        }
    }

    /// <summary>AGE 0.87D's blend of two images into a third (0x417880): <paramref name="level"/> of
    /// <paramref name="second"/>, read at the destination's place, and the rest of <paramref name="first"/>. Where the
    /// first's pixel is the key colour, the second's shows alone. Any two may be one image.</summary>
    public static void BlendTwo(RgbaImage first, RgbaImage second, RgbaImage destination, int firstX, int firstY,
                                int width, int height, int x, int y, int level)
    {
        ReadOnlySpan<byte> rest = Levels.AsSpan((FullLevel - level) * 256, 256);
        ReadOnlySpan<byte> share = Levels.AsSpan(level * 256, 256);
        ReadOnlySpan<byte> firstPixels = first.Pixels, secondPixels = second.Pixels;
        Span<byte> to = destination.Pixels;
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<byte> a = firstPixels.Slice(((firstY + row) * first.Width + firstX) * 4, width * 4);
            ReadOnlySpan<byte> b = secondPixels.Slice(((y + row) * second.Width + x) * 4, width * 4);
            Span<byte> target = to.Slice(((y + row) * destination.Width + x) * 4, width * 4);
            for (int at = 0; at < a.Length; at += 4)
            {
                byte red = a[at], green = a[at + 1], blue = a[at + 2];
                bool key = red == 0 && green == 255 && blue == 0;
                byte red2 = b[at], green2 = b[at + 1], blue2 = b[at + 2];
                target[at] = key ? red2 : (byte)(rest[red] + share[red2]);
                target[at + 1] = key ? green2 : (byte)(rest[green] + share[green2]);
                target[at + 2] = key ? blue2 : (byte)(rest[blue] + share[blue2]);
                target[at + 3] = 255;
            }
        }
    }
}
