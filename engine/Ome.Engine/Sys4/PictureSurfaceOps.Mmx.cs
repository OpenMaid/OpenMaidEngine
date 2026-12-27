using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

// AGE 3.37C's blends at 32 bits a pixel (docs/engine-re.md, "AGE 3.37C"). The engine has a table worker and an MMX one for
// each, and takes the MMX one where system:UseMMX is on (it is by default) and the processor has it, so these are the
// MMX ones: the products are summed whole and rounded once, where the table rounds each part.
//
// Two channels of a pixel are worked at once: a channel times a level of 256 fits 16 bits.
public static partial class PictureSurfaceOps
{
    private const uint Lanes = 0x00ff00ff;

    // The pixel's four channels, (first * share + second * (256 - share)) >> 8. Alpha is 255 in both and stays it.
    private static uint Mix(uint first, uint second, uint share)
    {
        uint rest = FullLevel - share;
        return (((first & Lanes) * share + (second & Lanes) * rest) >> 8 & Lanes)
               | ((first >> 8 & Lanes) * share + (second >> 8 & Lanes) * rest & ~Lanes);
    }

    private static readonly uint OpaqueBlack = Pixel(0), BlueChannel = Pixel(0x0000ff) & ~Pixel(0);

    private static ReadOnlySpan<uint> Line(RgbaImage image, int x, int y, int width)
        => Read(image).Slice(y * image.Width + x, width);

    private static Span<uint> WriteLine(RgbaImage image, int x, int y, int width)
        => Write(image).Slice(y * image.Width + x, width);

    /// <summary>
    /// Op 0x1e and the fades (0x431dd0): <paramref name="level"/> of 0xRRGGBB and the rest of the source. A pixel of the
    /// key colour changes the destination's blue channel to 0 and nothing else, native's own slip: the table worker
    /// copies it. The source may be the destination, at the same place.
    /// </summary>
    public static void BlendColourMmx(RgbaImage source, RgbaImage destination, int x, int y, int width, int height,
                                      int destinationX, int destinationY, int level, int rgb)
    {
        uint rest = (uint)(FullLevel - level);
        uint colour = Pixel((rgb >> 16 & 255) * level >> 8 << 16 | (rgb >> 8 & 255) * level >> 8 << 8
                            | (rgb & 255) * level >> 8) & ~OpaqueBlack;
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<uint> from = Line(source, x, y + row, width);
            Span<uint> to = WriteLine(destination, destinationX, destinationY + row, width);
            for (int column = 0; column < to.Length; column++)
            {
                uint pixel = from[column];
                to[column] = pixel == KeyPixel
                    ? to[column] & ~BlueChannel
                    : (((pixel & ~OpaqueBlack & Lanes) * rest >> 8 & Lanes)
                       | ((pixel & ~OpaqueBlack) >> 8 & Lanes) * rest & ~Lanes) + colour | OpaqueBlack;
            }
        }
    }

    /// <summary>Op 0x1f and the crossfade (0x432930): <paramref name="level"/> of the second image and the rest of the
    /// first, whose key colour's pixels show the second alone. Any two may be one image.</summary>
    public static void BlendTwoMmx(RgbaImage first, RgbaImage second, RgbaImage destination, int firstX, int firstY,
                                   int secondX, int secondY, int width, int height, int x, int y, int level)
    {
        uint share = (uint)(FullLevel - level);
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<uint> a = Line(first, firstX, firstY + row, width), b = Line(second, secondX, secondY + row, width);
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++)
                to[column] = a[column] == KeyPixel ? b[column] : Mix(a[column], b[column], share);
        }
    }

    /// <summary>
    /// The first image by an alpha of its own over the second (0x42d6f0, and 0x42e460 with a level): a pixel's share is
    /// its alpha times <paramref name="share"/> over 256, and at 0 and at 255 the pixel is the second's or the first's.
    /// The key colour is not looked for. Op 0x11 copies a picture that brought an alpha this way at the whole share, and
    /// op 0x1f blends one.
    /// </summary>
    /// <param name="alpha">The image whose alpha channel holds the first's, at the first's size.</param>
    public static void BlendByAlpha(RgbaImage alpha, RgbaImage first, RgbaImage second, RgbaImage destination, int firstX,
                                    int firstY, int secondX, int secondY, int width, int height, int x, int y, int share)
    {
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<byte> alphas = alpha.Pixels.AsSpan(((firstY + row) * alpha.Width + firstX) * 4, width * 4);
            ReadOnlySpan<uint> a = Line(first, firstX, firstY + row, width), b = Line(second, secondX, secondY + row, width);
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++)
            {
                uint own = (uint)(alphas[column * 4 + 3] * share >> 8);
                to[column] = own == 0 ? b[column] : own == 255 ? a[column] : Mix(a[column], b[column], own);
            }
        }
    }

    /// <summary>Op 0x34 (0x42f5d0): <paramref name="level"/> of the first image added to the whole second one. The first's
    /// key colour adds nothing.</summary>
    public static void AddMmx(RgbaImage first, RgbaImage second, RgbaImage destination, int firstX, int firstY, int secondX,
                              int secondY, int width, int height, int x, int y, int level)
    {
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<uint> a = Line(first, firstX, firstY + row, width), b = Line(second, secondX, secondY + row, width);
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++)
            {
                uint one = a[column], two = b[column];
                if (one == KeyPixel || level == 0)
                {
                    to[column] = two;
                    continue;
                }
                uint sum = 0;
                for (int shift = 0; shift < 32; shift += 8)
                    sum |= Math.Min(255, (two >> shift & 255) + ((one >> shift & 255) * (uint)level >> 8)) << shift;
                to[column] = sum | OpaqueBlack;
            }
        }
    }

    /// <summary>Op 0x33 (0x42e5e0): the rectangle in grey, at the same place in both images. A pixel's grey is its length
    /// as a colour over the square root of three, rounded down (the table of 0x431280); the key colour's pixels are
    /// copied.</summary>
    public static void Grey(RgbaImage source, RgbaImage destination, int x, int y, int width, int height)
    {
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<byte> from = source.Pixels.AsSpan(((y + row) * source.Width + x) * 4, width * 4);
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++)
            {
                byte red = from[column * 4], green = from[column * 4 + 1], blue = from[column * 4 + 2];
                if ((red, green, blue) == (0, 255, 0))
                {
                    to[column] = KeyPixel;
                    continue;
                }
                byte grey = Greys[red * red + green * green + blue * blue];
                to[column] = Pixel(grey, grey, grey);
            }
        }
    }

    private static readonly byte[] Greys = BuildGreys();

    // Native's constant (0x4802a8) falls short of the root in its fifteenth digit, so a pixel that is grey already
    // comes out one darker: white gives 254.
    private static byte[] BuildGreys()
    {
        var greys = new byte[3 * 255 * 255 + 1];
        for (int square = 0; square < greys.Length; square++)
            greys[square] = (byte)(Math.Sqrt(square) * 0.5773502691896248);
        return greys;
    }

    /// <summary>
    /// Op 0x32 (0x42fae0): a scaled copy that takes sixteen samples for each pixel, four each way on a grid of quarter
    /// pixels, and averages them, rounded down. The grid's steps are native's: the source's extent less a quarter over
    /// the destination's, by whole sums. The key colour is a colour like any other here. The two images differ.
    /// </summary>
    public static void ScaleAveraged(RgbaImage source, RgbaImage destination, int sourceX, int sourceY, int sourceWidth,
                                     int sourceHeight, int x, int y, int width, int height)
    {
        int[] columns = SampleGrid(sourceWidth, width), rows = SampleGrid(sourceHeight, height);
        var sums = new int[width * 3];
        for (int row = 0; row < height; row++)
        {
            Array.Clear(sums);
            for (int sample = 0; sample < 4; sample++)
            {
                ReadOnlySpan<byte> line = source.Pixels.AsSpan(
                    ((sourceY + rows[row * 4 + sample]) * source.Width + sourceX) * 4, sourceWidth * 4);
                for (int column = 0; column < columns.Length; column++)
                {
                    int at = columns[column] * 4, sum = column / 4 * 3;
                    sums[sum] += line[at];
                    sums[sum + 1] += line[at + 1];
                    sums[sum + 2] += line[at + 2];
                }
            }
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++)
                to[column] = Pixel((byte)(sums[column * 3] >> 4), (byte)(sums[column * 3 + 1] >> 4),
                                   (byte)(sums[column * 3 + 2] >> 4));
        }
    }

    // The source pixel of each quarter-pixel sample: native's line drawing sums over (4 * length - 1) and
    // (4 * sourceLength - 1) quarters.
    private static int[] SampleGrid(int sourceLength, int length)
    {
        var grid = new int[length * 4];
        int last = grid.Length - 1, quarters = 0;
        long error = -last;
        for (int sample = 0; sample < grid.Length; sample++)
        {
            grid[sample] = Math.Min(quarters >> 2, sourceLength - 1);
            error += 2L * (4L * sourceLength - 1);
            for (; error >= 0; error -= 2L * last) quarters++;
        }
        return grid;
    }

    /// <summary>Op 0x35 (0x42ffa0): the rectangle in squares of <paramref name="dot"/> pixels, each of its first pixel's
    /// colour. The two images differ.</summary>
    public static void Mosaic(RgbaImage source, RgbaImage destination, int sourceX, int sourceY, int x, int y, int width,
                              int height, int dot)
    {
        for (int row = 0; row < height; row++)
        {
            ReadOnlySpan<uint> from = Line(source, sourceX, sourceY + row - row % dot, width);
            Span<uint> to = WriteLine(destination, x, y + row, width);
            for (int column = 0; column < to.Length; column++) to[column] = from[column - column % dot];
        }
    }

    /// <summary>
    /// Op 0x37 (3.09H's 0x438da0): the rectangle blurred along its rows. With n = 2^<paramref name="shift"/>, a pixel is
    /// the mean of the n samples at -n, -n + 2 and so on to 0 and at 4, 6 and so on to n; native steps over the one at 2.
    /// A sample before the rectangle is the row's first pixel, and one more than a surface's width behind that pixel is the
    /// last one within it, so near the right edge the next row's pixels come in. What the division drops is carried into
    /// the pixels that follow, through the whole rectangle. The two images differ.
    /// </summary>
    public static void BlurAcross(RgbaImage source, RgbaImage destination, int sourceX, int sourceY, int x, int y,
                                  int width, int height, int shift)
    {
        int count = 1 << shift, rest = count - 1;
        ReadOnlySpan<byte> from = source.Pixels;
        int last = from.Length / 4 - 1, corner = sourceY * source.Width + sourceX;
        int carriedRed = 0, carriedGreen = 0, carriedBlue = 0;
        for (int row = 0; row < height; row++)
        {
            int first = corner + row * source.Width;
            // Native moves this end by the destination's width from row to row.
            int end = Math.Min(corner + source.Width - 1 + row * destination.Width, last);
            Span<byte> to = destination.Pixels.AsSpan(((y + row) * destination.Width + x) * 4, width * 4);
            for (int column = 0; column < width; column++)
            {
                int red = 0, green = 0, blue = 0;
                for (int offset = -count; offset <= count; offset += 2)
                {
                    if (offset == 2) continue;
                    int at = first + column + offset;
                    at = 4 * (at < first ? first : Math.Min(at, end));
                    red += from[at];
                    green += from[at + 1];
                    blue += from[at + 2];
                }
                to[column * 4] = Mean(red, ref carriedRed);
                to[column * 4 + 1] = Mean(green, ref carriedGreen);
                to[column * 4 + 2] = Mean(blue, ref carriedBlue);
                to[column * 4 + 3] = 255;
            }
        }

        byte Mean(int sum, ref int carried)
        {
            carried += sum & rest;
            int mean = (sum >> shift) + (carried >> shift);
            carried &= rest;
            return (byte)Math.Min(mean, 255);
        }
    }
}
