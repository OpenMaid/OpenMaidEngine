using System.Text;
using Ome.Engine.Localization;
using Ome.Engine.Model;

namespace Ome.Engine.Text;

/// <summary>One glyph of a laid-out Direct2D text layout: its code point, its mask, and its pen position on its baseline
/// in the layout's own space, whose origin is the layout box's top left.</summary>
public readonly record struct D2DPlacedGlyph(int Scalar, GlyphMask Mask, float X, float Baseline);

/// <summary>A Direct2D text layout laid out by <see cref="DirectWriteLayout.Lay"/>: its glyphs, its line count and the
/// height of each line.</summary>
public sealed record D2DLaidOutText(IReadOnlyList<D2DPlacedGlyph> Glyphs, int LineCount, float LineHeight);

/// <summary>
/// The port's own layout of AGE 4.82J's DirectWrite text layouts (op <c>0x389</c>; docs/superpowers/specs/
/// 2026-11-30-direct2d-drawing-design.md §2, "Text layout"). It measures with a Unicode glyph rasterizer, the format's
/// family at its size as the em height in pixels, and breaks lines at a line feed and at the maximum width where the
/// presented text's rules allow (<see cref="PresentedLineBreaks"/>, which keep Japanese's line-start and line-end
/// prohibitions); a word wider than the line breaks inside, as DirectWrite's wrapping does. The spaces at a wrap hang:
/// they take no room in the line's alignment. Each line is aligned within the maximum width (leading, trailing, centre;
/// justified as leading) and the block within the maximum height (near, far, centre). Lines are spaced by the format's
/// uniform spacing, or else by the font's own height with the baseline at its ascent.
/// </summary>
public static class DirectWriteLayout
{
    /// <summary>The face asked for when a format names none, as DirectWrite falls back to a system font.</summary>
    public const string FallbackFace = "sans-serif";

    public static D2DLaidOutText Lay(GfxState.D2DTextLayout layout, IGlyphMaskRasterizer glyphs)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(glyphs);
        GfxState.D2DTextFormat format = layout.Format;
        int pixelHeight = Math.Max(1, (int)MathF.Round(format.Size));
        int weight = Math.Clamp(format.Weight, 0, 1000);
        string face = string.IsNullOrWhiteSpace(format.Family) ? FallbackFace : format.Family;
        GlyphRasterRequest Request(int scalar)
            => new(face, pixelHeight, 0, weight, scalar, null, GlyphRasterPolicy.PortableUnicode);

        // Every paragraph separator DirectWrite knows becomes one line feed.
        string text = layout.Text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u2028', '\n')
            .Replace('\u2029', '\n').Replace('\u0085', '\n').Replace('\v', '\n');
        bool[] opportunities = PresentedLineBreaks.Opportunities(text, LineBreakMode.Words);
        var scalars = new List<int>();
        var indices = new List<int>();
        for (int i = 0; i < text.Length;)
        {
            Rune.DecodeFromUtf16(text.AsSpan(i), out Rune rune, out int length);
            scalars.Add(rune.Value);
            indices.Add(i);
            i += length;
        }
        int count = scalars.Count;
        var masks = new GlyphMask?[count];
        for (int g = 0; g < count; g++)
            if (scalars[g] != '\n') masks[g] = glyphs.Rasterize(Request(scalars[g]));

        // The rows, each a range of glyphs; a wrap at an opportunity leaves the spaces before it in the row ending there.
        var rows = new List<(int Start, int End)>();
        int rowStart = 0, lastOpportunity = -1;
        float x = 0;
        bool IsSpace(int g) => PresentedTextPlacement.IsSpace(scalars[g]);
        for (int g = 0; g < count; g++)
        {
            if (scalars[g] == '\n')
            {
                rows.Add((rowStart, g));
                rowStart = g + 1;
                x = 0;
                lastOpportunity = -1;
                continue;
            }
            if (g > rowStart && opportunities[indices[g]]) lastOpportunity = g;
            float advance = masks[g]!.CellAdvanceX;
            while (!IsSpace(g) && g > rowStart && x + advance > layout.MaxWidth)
            {
                int k = lastOpportunity > rowStart ? lastOpportunity : g;
                rows.Add((rowStart, k));
                rowStart = k;
                x = 0;
                lastOpportunity = -1;
                for (int j = k; j < g; j++)
                {
                    if (j > rowStart && opportunities[indices[j]]) lastOpportunity = j;
                    x += masks[j]!.CellAdvanceX;
                }
                if (g > rowStart && opportunities[indices[g]]) lastOpportunity = g;
            }
            x += advance;
        }
        rows.Add((rowStart, count));

        float lineHeight, baseline;
        if (format.LineHeight is { } uniform && format.Baseline is { } uniformBaseline)
            (lineHeight, baseline) = (uniform, uniformBaseline);
        else
        {
            GlyphMask reference = glyphs.Rasterize(Request(' '));
            lineHeight = Math.Max(reference.CellHeight, pixelHeight);
            baseline = reference.Ascent ?? MathF.Round(pixelHeight * 0.8f);
        }
        float blockHeight = rows.Count * lineHeight;
        float top = format.ParagraphAlignment switch
        {
            1 => layout.MaxHeight - blockHeight,
            2 => (layout.MaxHeight - blockHeight) / 2,
            _ => 0,
        };

        var placed = new List<D2DPlacedGlyph>();
        for (int row = 0; row < rows.Count; row++)
        {
            (int start, int end) = rows[row];
            int visibleEnd = end;
            while (visibleEnd > start && IsSpace(visibleEnd - 1)) visibleEnd--;
            float width = 0;
            for (int g = start; g < visibleEnd; g++) width += masks[g]!.CellAdvanceX;
            float pen = format.TextAlignment switch
            {
                1 => layout.MaxWidth - width,
                2 => (layout.MaxWidth - width) / 2,
                _ => 0,
            };
            float rowBaseline = top + row * lineHeight + baseline;
            for (int g = start; g < visibleEnd; g++)
            {
                placed.Add(new D2DPlacedGlyph(scalars[g], masks[g]!, pen, rowBaseline));
                pen += masks[g]!.CellAdvanceX;
            }
        }
        return new D2DLaidOutText(placed, rows.Count, lineHeight);
    }
}
