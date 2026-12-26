using Ome.Engine.Model;

namespace Ome.Engine.Text;

/// <summary>How an engine build's glyph blit turns a gray-4 coverage value (0..16) into alpha
/// (<see cref="TextRules.GlyphCoverage"/>). An aliased glyph's set pixels are opaque under both.</summary>
public enum GlyphCoverageAlpha
{
    /// <summary>4.24J (Himegari; text_blit_glyph_bitmap@0x458c80): <c>c * 255 &gt;&gt; 4</c>, opaque at full
    /// coverage.</summary>
    Sixteenths,

    /// <summary>4.33G (Kamidori; text_blit_glyph_bitmap_sys4433@0x45cff0): <c>c * 255 / 17</c>, so full coverage is
    /// 240 and text never hides what lies under it. (Its GGO_GRAY8 branch, <c>c * 255 / 65</c>, needs text manager
    /// +0x35584 = 1, which nothing sets.)</summary>
    Seventeenths,

    /// <summary>3.37C (戦女神2; 0x43ec10, its MMX blit): the surfaces have no alpha, so a pixel is blended where it lies,
    /// <c>(under * (255 - 16c) + colour * (1 + 16c)) &gt;&gt; 8</c>, and is the colour at full coverage. Its effect drawer
    /// (0x43f6a0) is an older one too: every mode but 0 draws the effect glyph at the offsets, mode 3 also at the other
    /// three corners, and a glyph that would cross the surface's right or bottom edge is not drawn
    /// (<see cref="AgeGlyphMaskCompositor.DrawGlyph"/>).</summary>
    OpaqueBlend,
}

public static class GlyphCoverageAlphas
{
    /// <summary>Whether the build starts an aliased string of render mode 1 to 3 at the effect offsets, and draws the
    /// effect glyphs from there. 3.37C's TextOutA route (0x439400) starts it at the pen, as its smoothed one does.</summary>
    public static bool AliasedEffectStartsAtOffsets(this GlyphCoverageAlpha coverage)
        => coverage != GlyphCoverageAlpha.OpaqueBlend;
}

/// <summary>AGE's deterministic 32-bit glyph-mask compositor, independent of mask provenance.</summary>
public static class AgeGlyphMaskCompositor
{
    /// <summary>
    /// Distance from the cell top to the baseline. Every AGE raster caller passes the selected font's
    /// tmAscent (text manager +0x458, TEXTMETRICA at +0x454; ruby +0x490), not its pixel height.
    /// </summary>
    public static int CellTopToBaseline(GlyphMask mask, int pixelHeight)
        => (mask ?? throw new ArgumentNullException(nameof(mask))).Ascent ?? pixelHeight;

    public static void DrawGlyph(
        RgbaImage destination,
        GlyphMask mask,
        int cellX,
        int cellY,
        int topToBaseline,
        AdvTextStyle style,
        GlyphCoverageAlpha coverageAlpha = GlyphCoverageAlpha.Sixteenths)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(mask);
        ValidateDestination(destination);
        int baselineY = checked(cellY + topToBaseline);

        if (coverageAlpha == GlyphCoverageAlpha.OpaqueBlend)
        {
            DrawOpaqueGlyph(destination, mask, cellX, cellY, baselineY, style);
            return;
        }
        if (style.RenderMode == 1)
            DrawMask(destination, mask,
                checked(cellX + style.EffectOffsetX),
                checked(baselineY + style.EffectOffsetY),
                style.EffectColor, coverageAlpha: coverageAlpha);
        else if (style.RenderMode == 3)
            foreach ((int x, int y) in GetMode3OutlineOffsets(
                         style.EffectOffsetX, style.EffectOffsetY))
                DrawMask(destination, mask, checked(cellX + x), checked(baselineY + y),
                         style.EffectColor, coverageAlpha: coverageAlpha);

        DrawMask(destination, mask, cellX, baselineY, style.TextColor, coverageAlpha: coverageAlpha);
        if (style.RenderMode == 2)
        {
            if (mask.Monochrome)
                DrawMask(destination, ModeTwoBitmapPass(mask), cellX, baselineY, style.TextColor);
            else
                DrawMask(destination, mask, cellX, baselineY, style.TextColor, coverageShift: 2,
                         coverageAlpha: coverageAlpha);
        }
    }

    // 3.37C's drawers: 0x43f1f0 (mode 0) and 0x43f6a0 (the others) for a smoothed glyph, 0x439400's TextOutA calls for an
    // aliased one. The smoothed ones test the pen and the glyph's cell against the surface; GDI cuts at its edges.
    private static void DrawOpaqueGlyph(RgbaImage destination, GlyphMask mask, int cellX, int cellY, int baselineY,
                                        AdvTextStyle style)
    {
        const GlyphCoverageAlpha Blend = GlyphCoverageAlpha.OpaqueBlend;
        if (!mask.Monochrome
            && (cellX < 0 || cellY < 0 || cellX + mask.CellAdvanceX > destination.Width
                || baselineY + mask.Height - mask.OriginY > destination.Height))
            return;
        if (style.RenderMode != 0)
        {
            int x = style.EffectOffsetX, y = style.EffectOffsetY;
            DrawMask(destination, mask, cellX + x, baselineY + y, style.EffectColor, coverageAlpha: Blend);
            if (style.RenderMode == 3)
            {
                DrawMask(destination, mask, cellX - x, baselineY - y, style.EffectColor, coverageAlpha: Blend);
                DrawMask(destination, mask, cellX + x, baselineY - y, style.EffectColor, coverageAlpha: Blend);
                DrawMask(destination, mask, cellX - x, baselineY + y, style.EffectColor, coverageAlpha: Blend);
            }
        }
        DrawMask(destination, mask, cellX, baselineY, style.TextColor, coverageAlpha: Blend);
        if (style.RenderMode == 2 && !mask.Monochrome)
            DrawMask(destination, mask, cellX, baselineY, style.TextColor, coverageShift: 2, coverageAlpha: Blend);
    }

    /// <summary>
    /// The glyph mode 2's second pass draws for an aliased glyph. text_raster_string_cached@0x45b600 builds that pass's
    /// buffer as <c>(signed char)byte &gt;&gt; 2</c> over the cached glyph bytes. For gray-4 coverage that is a quarter of
    /// each value; for GGO_BITMAP's packed rows it moves each byte's eight pixels two to the right and repeats the
    /// byte's first pixel into its first two, and every set bit still draws at full coverage.
    /// </summary>
    public static GlyphMask ModeTwoBitmapPass(GlyphMask mask)
    {
        ArgumentNullException.ThrowIfNull(mask);
        if (!mask.Monochrome) throw new ArgumentException("The mask is not an aliased glyph.", nameof(mask));
        ReadOnlySpan<byte> source = mask.Coverage.Span;
        var shifted = new byte[source.Length];
        for (int row = 0; row < mask.Height; row++)
        {
            int start = row * mask.Stride;
            for (int column = 0; column < mask.Width; column++)
            {
                int bit = column & 7;
                shifted[start + column] = source[start + (bit < 2 ? column - bit : column - 2)];
            }
        }
        return new GlyphMask(mask.Width, mask.Height, mask.Stride, mask.OriginX, mask.OriginY,
            mask.CellAdvanceX, mask.CellAdvanceY, mask.CellWidth, mask.CellHeight, shifted, mask.Ascent,
            monochrome: true);
    }

    /// <summary>
    /// Draw at a GDI-style baseline. mask.OriginX moves right from the pen and mask.OriginY moves
    /// upward from the baseline. coverageShift=2 reproduces AGE's mode-2 quarter-coverage pass, whose shifted value
    /// goes through the same <paramref name="coverageAlpha"/>.
    /// </summary>
    public static bool DrawMask(
        RgbaImage destination,
        GlyphMask mask,
        int baselineX,
        int baselineY,
        long rgb,
        int coverageShift = 0,
        GlyphCoverageAlpha coverageAlpha = GlyphCoverageAlpha.Sixteenths)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(mask);
        ValidateDestination(destination);
        if (coverageShift is < 0 or > 4)
            throw new ArgumentOutOfRangeException(nameof(coverageShift));

        int red = (int)((rgb >> 16) & 0xff);
        int green = (int)((rgb >> 8) & 0xff);
        int blue = (int)(rgb & 0xff);
        int left = checked(baselineX + mask.OriginX);
        int top = checked(baselineY - mask.OriginY);
        ReadOnlySpan<byte> coverage = mask.Coverage.Span;
        bool changed = false;

        for (int row = 0; row < mask.Height; row++)
        {
            int y = checked(top + row);
            if ((uint)y >= (uint)destination.Height) continue;
            int sourceRow = row * mask.Stride;
            for (int column = 0; column < mask.Width; column++)
            {
                int x = checked(left + column);
                if ((uint)x >= (uint)destination.Width) continue;
                int level = coverage[sourceRow + column] >> coverageShift;
                if (level == 0) continue;
                if (coverageAlpha == GlyphCoverageAlpha.OpaqueBlend)
                {
                    int at = checked((y * destination.Width + x) * 4);
                    BlendOpaquePixel(destination.Pixels, at, red, green, blue, mask.Monochrome ? 16 : level);
                    changed = true;
                    continue;
                }
                int alpha = mask.Monochrome ? 255
                    : coverageAlpha == GlyphCoverageAlpha.Seventeenths ? level * 255 / 17
                    : level * 255 / 16;
                BlendTextPixel(destination.Pixels,
                    checked((y * destination.Width + x) * 4),
                    red, green, blue, alpha);
                changed = true;
            }
        }
        return changed;
    }

    /// <summary>
    /// A glyph without smoothing, as GDI's TextOutA draws one in a font that has none: each pixel is the colour or is
    /// left alone. A mask that is not monochrome comes from a rasterizer that only smooths; its pixels count from half
    /// coverage up.
    /// </summary>
    public static void DrawSolid(RgbaImage destination, GlyphMask mask, int baselineX, int baselineY, int rgb)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(mask);
        ValidateDestination(destination);
        int left = checked(baselineX + mask.OriginX), top = checked(baselineY - mask.OriginY);
        int least = mask.Monochrome ? 1 : 8;
        ReadOnlySpan<byte> coverage = mask.Coverage.Span;
        for (int row = Math.Max(0, -top); row < mask.Height && top + row < destination.Height; row++)
            for (int column = Math.Max(0, -left); column < mask.Width && left + column < destination.Width; column++)
            {
                if (coverage[row * mask.Stride + column] < least) continue;
                int at = ((top + row) * destination.Width + left + column) * 4;
                destination.Pixels[at] = (byte)(rgb >> 16);
                destination.Pixels[at + 1] = (byte)(rgb >> 8);
                destination.Pixels[at + 2] = (byte)rgb;
                destination.Pixels[at + 3] = 255;
            }
    }

    /// <summary>
    /// The effect-glyph offsets of mode 3, in AGE's draw order. text_raster_string_cached@0x45b600 steps a float angle
    /// from 0 by <c>360 / (float)((float)sqrt((float)(ry + rx)) * 8)</c> while it is below 360 (sampling at least once),
    /// and text_compute_outline_ellipse_offset@0x459860 turns each angle into <c>cos(a)*rx</c>, <c>sin(a)*ry</c> after
    /// converting it with <c>a * 180 / pi</c>, the inverse of degrees to radians, so the samples fall at scattered
    /// directions. Each value is stored as a float, moved 0.5 away from zero and truncated. For Himegari's (1,1) the
    /// twelve samples cover six neighbours: never (+1,-1) or (-1,+1).
    /// </summary>
    public static IReadOnlyList<(int X, int Y)> GetMode3OutlineOffsets(int radiusX, int radiusY)
    {
        float root = (float)Math.Sqrt((float)((double)radiusY + radiusX));
        double step = 360.0 / (float)(root * 8.0);
        var result = new List<(int X, int Y)>();
        float angle = 0f;
        do
        {
            double argument = angle * 180.0 / Math.PI;
            result.Add((
                RoundAwayFromZero((float)(Math.Cos(argument) * radiusX)),
                RoundAwayFromZero((float)(Math.Sin(argument) * radiusY))));
            angle = (float)(angle + step);
        } while (angle < 360f);
        return result;
    }

    private static int RoundAwayFromZero(float value)
        => value > 0 ? (int)(float)(value + 0.5) : value < 0 ? (int)(float)(value - 0.5) : 0;

    // 0x43ec10: (under - colour) * (255 - 16c) + colour * 256, over 256.
    private static void BlendOpaquePixel(byte[] destination, int offset, int red, int green, int blue, int level)
    {
        int keep = level >= 16 ? 0 : 255 - 16 * level, take = 256 - keep;
        destination[offset] = (byte)((destination[offset] * keep + red * take) >> 8);
        destination[offset + 1] = (byte)((destination[offset + 1] * keep + green * take) >> 8);
        destination[offset + 2] = (byte)((destination[offset + 2] * keep + blue * take) >> 8);
        destination[offset + 3] = 255;
    }

    private static void BlendTextPixel(
        byte[] destination, int offset, int red, int green, int blue, int alpha)
    {
        int destinationAlpha = destination[offset + 3];
        if (alpha == 255 || destinationAlpha == 0)
        {
            destination[offset] = (byte)red;
            destination[offset + 1] = (byte)green;
            destination[offset + 2] = (byte)blue;
            destination[offset + 3] = (byte)alpha;
            return;
        }

        int inverse = 255 - alpha;
        destination[offset] =
            (byte)((destination[offset] * inverse + red * alpha) / 255);
        destination[offset + 1] =
            (byte)((destination[offset + 1] * inverse + green * alpha) / 255);
        destination[offset + 2] =
            (byte)((destination[offset + 2] * inverse + blue * alpha) / 255);
        destination[offset + 3] = (byte)Math.Max(destinationAlpha, alpha);
    }

    private static void ValidateDestination(RgbaImage destination)
    {
        if (destination.Width <= 0 || destination.Height <= 0
            || destination.Pixels.Length != checked(destination.Width * destination.Height * 4))
            throw new ArgumentException("Destination must be a non-empty tightly packed RGBA image.",
                                        nameof(destination));
    }
}
