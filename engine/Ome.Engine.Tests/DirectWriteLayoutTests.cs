using System.Linq;
using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Text;
using Xunit;

/// <summary>
/// The port's layout of AGE 4.82J's DirectWrite text layouts (docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md
/// §3.3), with a rasterizer whose every glyph advances 10 pixels: Japanese wrapping at the width with its prohibitions,
/// Latin text at spaces, an overlong word, line feeds, each alignment, and the two line spacings.
/// </summary>
public class DirectWriteLayoutTests
{
    // Each glyph a 10 × 10 cell advancing 10, its mask's top 8 above the baseline; the font's height 12, its ascent 9.
    internal sealed class FixedAdvanceRasterizer : IGlyphMaskRasterizer
    {
        public GlyphMask Rasterize(GlyphRasterRequest request)
        {
            bool space = request.UnicodeScalar == ' ';
            return new GlyphMask(space ? 0 : 10, space ? 0 : 10, space ? 0 : 10, 0, 8, 10, 0, 10, 12,
                                 space ? [] : Enumerable.Repeat((byte)16, 100).ToArray(), ascent: 9);
        }
    }

    private static GfxState.D2DTextFormat Format(float? lineHeight = null, float? baseline = null, int text = 0,
                                                 int paragraph = 0)
        => new("游ゴシック", 10, 400, 5, 0, lineHeight, baseline) { TextAlignment = text, ParagraphAlignment = paragraph };

    private static D2DLaidOutText Lay(string text, float maxWidth, GfxState.D2DTextFormat? format = null,
                                      float maxHeight = 100)
        => DirectWriteLayout.Lay(new GfxState.D2DTextLayout(text, format ?? Format(), maxWidth, maxHeight, 0),
                                 new FixedAdvanceRasterizer());

    // The rows the layout drew, joined by |, its hanging spaces left out.
    private static string Rows(D2DLaidOutText laid)
    {
        var rows = new StringBuilder();
        float? baseline = null;
        foreach (D2DPlacedGlyph glyph in laid.Glyphs)
        {
            if (baseline != null && glyph.Baseline != baseline) rows.Append('|');
            baseline = glyph.Baseline;
            rows.Append(char.ConvertFromUtf32(glyph.Scalar));
        }
        return rows.ToString();
    }

    [Fact]
    public void JapaneseWrapsAtTheWidthButNeverBeforeClosingPunctuation()
    {
        // お would end the first row at the width, but 、 may not start one, so お moves down with it.
        D2DLaidOutText laid = Lay("あいうえお、かきくけこ", 50);
        Assert.Equal("あいうえ|お、かきく|けこ", Rows(laid));
        Assert.Equal(3, laid.LineCount);
    }

    [Fact]
    public void LatinWrapsAtSpacesWhichHang()
    {
        D2DLaidOutText laid = Lay("the quick brown", 100, Format(text: 1));
        Assert.Equal("the quick|brown", Rows(laid));
        // Trailing alignment ignores the space at the wrap: the first row's last glyph ends at the width.
        D2DPlacedGlyph lastOfFirstRow = laid.Glyphs.Last(glyph => glyph.Baseline == laid.Glyphs[0].Baseline);
        Assert.Equal(90f, lastOfFirstRow.X);
    }

    [Fact]
    public void AWordWiderThanTheLineBreaksInside()
        => Assert.Equal("abcde|fghij|kl", Rows(Lay("abcdefghijkl", 50)));

    [Fact]
    public void EveryLineFeedBreaksAndAnEmptyLineKeepsItsHeight()
    {
        D2DLaidOutText laid = Lay("a\r\nb\n\nc", 100, Format(lineHeight: 30, baseline: 24));
        Assert.Equal("a|b|c", Rows(laid));
        Assert.Equal(4, laid.LineCount);
        Assert.Equal([24f, 54f, 114f], laid.Glyphs.Select(glyph => glyph.Baseline));
    }

    [Theory]
    [InlineData(0, 0f)]
    [InlineData(1, 80f)]
    [InlineData(2, 40f)]
    [InlineData(3, 0f)]       // justified is laid out as leading
    public void EachLineAlignsWithinTheWidth(int alignment, float firstPen)
        => Assert.Equal(firstPen, Lay("ab", 100, Format(text: alignment)).Glyphs[0].X);

    [Theory]
    [InlineData(0, 24f)]
    [InlineData(1, 94f)]      // the block's bottom on the box's: 100 − 30 + 24
    [InlineData(2, 59f)]
    public void TheBlockAlignsWithinTheHeight(int alignment, float baseline)
        => Assert.Equal(baseline, Lay("ab", 100, Format(30, 24, paragraph: alignment)).Glyphs[0].Baseline);

    [Fact]
    public void WithoutUniformSpacingLinesTakeTheFontsHeightAndAscent()
    {
        D2DLaidOutText laid = Lay("a\nb", 100);
        Assert.Equal([9f, 21f], laid.Glyphs.Select(glyph => glyph.Baseline));
        Assert.Equal(12f, laid.LineHeight);
    }
}
