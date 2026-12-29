using Ome.Engine.Model;
using Ome.Engine.Text;
using Ome.Engine.Text.Windows;

/// <summary>AGE 5.02 asks for each glyph by its Unicode character where the builds before it use a cp932 code
/// (docs/engine-re.md, "Glyphs in 5.02").</summary>
public sealed class Age502GlyphTests
{
    private const TextCharacters Units = TextCharacters.Utf16Units;
    private const GlyphRasterPolicy Policy = GlyphRasterPolicy.NativeCp932Gray4;

    /// <summary>One-pixel glyphs whose cell is the font's height, half that for a half-width character. The reference face
    /// has a cell of its own, so an advance shows which font it came from.</summary>
    private sealed class CellRasterizer : IGlyphMaskRasterizer
    {
        public List<GlyphRasterRequest> Requests { get; } = [];

        public GlyphMask Rasterize(GlyphRasterRequest request)
        {
            Requests.Add(request);
            int cell = request.FontFace == AspectFontRealization.ReferenceFace ? 14 : request.PixelHeight;
            if (request.Code is { } code && CharacterCells.HalfCells(code) == 1) cell /= 2;
            return new GlyphMask(1, 1, 1, 0, 1, cell, 0, cell, request.PixelHeight, [16], ascent: 12);
        }
    }

    private static RgbaImage Image(int width, int height) => new(width, height, new byte[width * height * 4]);

    private static AdvTextStyle Style(int size = 16, int renderMode = 0, int aspectMode = 0) => AdvTextStyle.Default with
    {
        PrimaryFontSize = size, RubyFontSize = 8, FontFace = "メイリオ", RenderMode = renderMode, AspectMode = aspectMode,
        TextColor = 0xffffff,
    };

    [Fact]
    public void AGlyphIsAskedForByItsCharacterAndASurrogatePairIsOne()
    {
        IReadOnlyList<GlyphRasterRequest> requests =
            ImmediateSurfaceTextRenderer.CreateRequests("Aあ𠮷\ue001", Style(), Policy, characters: Units);

        Assert.Equal([0x41, 0x3042, 0x20bb7, 0xe001], requests.Select(request => request.Code!.Value.Value));
        Assert.All(requests, request => Assert.True(request.Code!.Value.IsUnicode));
        Assert.All(requests, request => Assert.Null(request.Cp932Code));
    }

    [Theory]
    [InlineData(0x41, 1)]       // A
    [InlineData(0xff71, 1)]     // half-width ｱ
    [InlineData(0x3042, 2)]     // あ
    [InlineData(0xe001, 2)]     // the user-defined area
    [InlineData(0x20bb7, 2)]    // a surrogate pair
    public void ACharacterTakesTheHalfCellsWindowsSays(int scalar, int cells)
        => Assert.Equal(cells, CharacterCells.HalfCells(scalar, Units));

    /// <summary>Only the two spaces are blanks. The builds before it also skip a control character.</summary>
    [Fact]
    public void OnlyTheTwoSpacesAreBlanks()
    {
        var rasterizer = new CellRasterizer();
        var renderer = new ImmediateSurfaceTextRenderer(rasterizer, characters: Units);

        ImmediateSurfaceTextResult result = renderer.Render(Image(120, 24), 0, 0, "\u0001 \u3000あ", Style());

        Assert.Equal([0x01, 0x3042], rasterizer.Requests.Select(request => request.Code!.Value.Value));
        // Windows does not call the control character half-width, so it takes a whole cell.
        Assert.Equal(16 + 8 + 16 + 16, result.CursorX);

        var before = new CellRasterizer();
        new ImmediateSurfaceTextRenderer(before).Render(Image(120, 24), 0, 0, "\u0001 \u3000あ", Style());
        Assert.Equal([0x82a0], before.Requests.Select(request => request.Code!.Value.Value));
    }

    [Theory]
    [InlineData(0xdfff, false)]
    [InlineData(0xe000, true)]
    [InlineData(0xe11f, true)]
    [InlineData(0xe120, false)]
    [InlineData(0xf042, false)]     // 4.85Q's number for the dash is another character here
    public void TheExtendedFaceDrawsTheFirst288CharactersOfTheUserDefinedArea(int value, bool extended)
        => Assert.Equal(extended, ExtendedFaceGlyphRasterizer.IsExtended(new GlyphCode(value, IsUnicode: true)));

    [Fact]
    public void TheTwoDashesAreTheAreasThirdAndFourthCharacters()
    {
        Assert.False(ExtendedDashJoin.Applies(GlyphCode.Unicode(0xe001)));
        Assert.True(ExtendedDashJoin.Applies(GlyphCode.Unicode(0xe002)));
        Assert.True(ExtendedDashJoin.Applies(GlyphCode.Unicode(0xe003)));
        Assert.False(ExtendedDashJoin.Applies(GlyphCode.Unicode(0xf042)));

        // Ink at 10 to 15; the pen goes on to 24. Both copy the strip to the left, and U+E002 to the right as well.
        foreach ((int scalar, bool right) in new[] { (0xe002, true), (0xe003, false) })
        {
            RgbaImage surface = Image(40, 8);
            for (int x = 10; x < 16; x++) surface.Pixels[(3 * 40 + x) * 4 + 3] = 255;
            ExtendedDashJoin.Apply(surface, GlyphCode.Unicode(scalar), 10, 0, 24, 6, 8, 0, 0);
            Assert.Equal(255, surface.Pixels[(3 * 40 + 8) * 4 + 3]);
            Assert.Equal(right ? 255 : 0, surface.Pixels[(3 * 40 + 22) * 4 + 3]);
        }
    }

    [Fact]
    public void ALineEndCharacterIsComparedAsAWholeCharacter()
    {
        LineEndCharacters characters = LineEndCharacters.Of(["、", "』", "ab", "𠮷", ""], Units);

        Assert.True(characters.Contains(GlyphCode.Unicode('、')));
        Assert.True(characters.Contains(GlyphCode.Unicode(0x20bb7)));
        Assert.False(characters.Contains(GlyphCode.Unicode('a')));
        Assert.Equal(3, characters.Codes.Count);
        Assert.False(characters.Contains((ushort)0x8141));
    }

    /// <summary>4.85Q keeps a closing bracket at the pen and puts an opening one at the right; 5.02 centres both.</summary>
    [Theory]
    [InlineData('」', 0x8176)]
    [InlineData('「', 0x8175)]
    public void ABracketIsCentredInItsCell(char bracket, int cp932)
    {
        var glyph = new GlyphMask(4, 10, 4, 1, 9, 20, 0, 20, 20, new byte[40]);
        int Offset(GlyphCode code) => AspectGlyphPlacement.OffsetX(glyph, 18, 20, code, aspectMode: 1, fullWidth: true);

        Assert.Equal(10 - 2 - 1, Offset(GlyphCode.Unicode(bracket)));
        Assert.Equal(bracket == '」' ? 0 : 18 - 1 - 4, Offset((ushort)cp932));
    }

    /// <summary>A ruby is shared out over a wrapped base by characters. In cp932 the count is of bytes, which differs only
    /// where a half-width character is among them.</summary>
    [Fact]
    public void AWrappedBaseSharesItsRubyByCharacters()
    {
        AdvTextRow[] rows = [new(0, 3, 0, 0, 72, 24, true), new(3, 1, 0, 30, 24, 54, false)];
        // 3 of 4 characters take 6 * 3 / 4 = 4.5, rounded to the even 4.
        Assert.Equal(["いちにさ", "んし"], RubyTextLayout.SplitAcrossRows("一二三四", rows, "いちにさんし", Units));
        // Half-width characters count as one each: 3 of 4 again, where cp932 has 3 of 5 bytes.
        Assert.Equal(["いちにさ", "んし"], RubyTextLayout.SplitAcrossRows("abc四", rows, "いちにさんし", Units));
    }

    [Fact]
    public void ARubysGapsAreCountedByCharacters()
    {
        // abき is 7 + 7 + 14 pixels over a base of 48: 20 / ((2 * 3 + 3) >> 1) = 5, and half of it after a and b.
        // cp932 has 4 bytes: 20 / ((4 + 3) >> 1) = 6.
        int[] Lefts(TextCharacters characters) => RubyTextLayout.Draw(
            Image(200, 80), new CellRasterizer(), 10, 40, 48, "abき", Style(24), Policy, true,
            RubyLayoutRules.ShiftModes(rubyShiftMode: 1, drawMode: 1), characters: characters)
            .Select(record => record.Left).ToArray();

        Assert.Equal([15, 24, 33], Lefts(Units));
        Assert.Equal([16, 26, 36], Lefts(TextCharacters.Cp932Bytes));
    }

    [Fact]
    public void TheWideRasterizerDrawsACharacterCp932Lacks()
    {
        if (!WindowsGdiGlyphMaskRasterizer.TryGetAvailability(wide: true, out _)) return;
        using var wide = new WindowsGdiGlyphMaskRasterizer(wide: true);
        GlyphMask Draw(int scalar) => wide.Rasterize(new GlyphRasterRequest(
            "ＭＳ ゴシック", 24, -12, 400, scalar, GlyphCode.Unicode(scalar), Policy));

        Assert.Equal(12, Draw('A').CellAdvanceX);
        Assert.Equal(24, Draw('あ').CellAdvanceX);
        Assert.NotEqual(0, Draw(0x20bb7).CellAdvanceX);

        // The same font and character through either form is the same glyph.
        if (!WindowsGdiGlyphMaskRasterizer.TryGetAvailability(out _)) return;
        using var narrow = new WindowsGdiGlyphMaskRasterizer();
        GlyphMask before = narrow.Rasterize(new GlyphRasterRequest("ＭＳ ゴシック", 24, -12, 400, 'あ', (ushort)0x82a0, Policy));
        GlyphMask now = Draw('あ');
        Assert.Equal((before.Width, before.Height, before.OriginX, before.OriginY, before.CellAdvanceX),
                     (now.Width, now.Height, now.OriginX, now.OriginY, now.CellAdvanceX));
        Assert.True(before.Coverage.ToArray().SequenceEqual(now.Coverage.ToArray()));
    }
}
