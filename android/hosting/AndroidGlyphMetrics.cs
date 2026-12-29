using Ome.Engine.Text;

namespace Ome.Android.Hosting;

/// <summary>
/// Puts a portable glyph that kept its font file's own vertical metrics into the cell the game counts. The games ask
/// for ＭＳ faces, whose cell is the requested height with the baseline at 220/256 of it. Noto Sans JP and the Android
/// CJK fonts declare an ascent of 1.16 em and a line of 1.448 em; drawn with those, a glyph sits about a quarter of
/// its height too low, and a text surface of the requested height cuts it off.
/// </summary>
public static class AndroidGlyphMetrics
{
    private const double MsAscent = 220.0 / 256;

    /// <summary>Whether the glyph's metrics exceed any cell of <paramref name="pixelHeight"/>. A glyph drawn by a
    /// font file's GDI rules has a cell of exactly that height.</summary>
    public static bool ExceedsCell(int? ascent, int cellHeight, int pixelHeight)
        => pixelHeight > 0 && (cellHeight > pixelHeight || ascent >= pixelHeight);

    public static int Ascent(int pixelHeight) => (int)Math.Round(pixelHeight * MsAscent);

    /// <summary>The glyph in a cell of <paramref name="pixelHeight"/>. Ink beyond the cell above or below the
    /// baseline (an accent, a Latin descender) is compressed into it; the baseline stays put.</summary>
    public static GlyphMask Fit(GlyphMask mask, int pixelHeight)
    {
        ArgumentNullException.ThrowIfNull(mask);
        if (!ExceedsCell(mask.Ascent, mask.CellHeight, pixelHeight)) return mask;

        int ascent = Ascent(pixelHeight), descent = pixelHeight - ascent;
        int above = Math.Clamp(mask.OriginY, 0, mask.Height), below = mask.Height - above;
        int fittedAbove = Math.Min(above, ascent), fittedBelow = Math.Min(below, descent);
        int originY = mask.OriginY - (above - fittedAbove);
        int height = fittedAbove + fittedBelow;
        byte[] coverage = new byte[checked(mask.Width * height)];
        ReadOnlySpan<byte> source = mask.Coverage.Span;
        CopyRows(source, mask.Stride, 0, above, coverage, mask.Width, 0, fittedAbove);
        CopyRows(source, mask.Stride, above, below, coverage, mask.Width, fittedAbove, fittedBelow);
        return new GlyphMask(mask.Width, height, mask.Width, mask.OriginX, originY, mask.CellAdvanceX,
                             mask.CellAdvanceY, mask.CellWidth, pixelHeight, coverage, ascent, mask.Monochrome);
    }

    // Keeps the strongest source row of each target row, so that thin strokes survive the compression.
    private static void CopyRows(ReadOnlySpan<byte> source, int stride, int sourceTop, int sourceRows,
                                 byte[] target, int width, int targetTop, int targetRows)
    {
        for (int row = 0; row < targetRows; row++)
        {
            int first = sourceTop + row * sourceRows / targetRows;
            int end = sourceTop + (row + 1) * sourceRows / targetRows;
            for (int from = first; from < end; from++)
            for (int column = 0; column < width; column++)
            {
                int at = (targetTop + row) * width + column;
                target[at] = Math.Max(target[at], source[from * stride + column]);
            }
        }
    }
}
