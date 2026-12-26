using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;

/// <summary>
/// The text of AGE 3.37C (docs/engine-re.md, "Text in 3.37C"): the SYS4 builds' layouts and records, whose glyphs are
/// blended into the layout's opaque surface and copied from there to the screen cell by cell, op 0x82's redraw and the
/// wait indicator among it. The glyphs are squares of the font's size, so a picture of the screen tells which cells are
/// on it.
/// </summary>
public class Age337CTextTests
{
    private const int Exit = 0x2, Return = 0x5, Copy = 0x11, Fill = 0x20, Create = 0xd, Mov = 0x55,
                      Show = 0x6e, EndLine = 0x6f, Define = 0x70, Reset = 0x71, Wait = 0x72, Indicator = 0x73, Delay = 0x74,
                      Size = 0x75, Colour = 0x76, EffectColour = 0x77, Mode = 0x78, ResetCursor = 0x79, Cursor = 0x7a,
                      Handlers = 0x7b, EndHandler = 0x7c, Redraw = 0x82, Integer = 0x8a, Hotspot = 0x90, ArmHotspots = 0x94,
                      EffectOffset = 0x1a4;
    private const int Key = 0x00ff00, Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff, Grey = 0x505050,
                      Ground = 0x102030, Window = 0x304050;
    private const int Width = 40, Height = 30;

    // The layout every script here writes in: 30 by 22 pixels at (4, 6) of the screen, its text from its corner on.
    private const int Layout = 1, LayoutSurface = 21, LayoutX = 4, LayoutY = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288");

    private static Operand I(long value) => new(0, value);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());
    private static (int, Operand[]) Text(int text) => (Show, [I(Layout), new Operand(2, text)]);

    private static int At(Graphics graphics, int surface, int x, int y)
    {
        RgbaImage image = graphics.SurfacePixels(surface)!;
        int at = (y * image.Width + x) * 4;
        Assert.Equal(255, image.Pixels[at + 3]);
        return image.Pixels[at] << 16 | image.Pixels[at + 1] << 8 | image.Pixels[at + 2];
    }

    /// <summary>A player at the text waits, whose clock moves only where a test moves it.</summary>
    private sealed class Player : RecordingWaits, IInputAndWaits
    {
        public VirtualMachine Vm = null!;
        public TextManager Text = null!;
        public Graphics Graphics = null!;
        public readonly FrameClock Time = new();
        public Action<Player, Func<bool>>? AtWait;
        public readonly List<string> Reveal = [];

        public int Screen(int x, int y) => At(Graphics, 0, x, y);

        /// <summary>The top left pixels of the first cells of a line of 4-pixel text on the screen.</summary>
        public int[] Cells(int count = 3, int top = 0)
            => Enumerable.Range(0, count).Select(n => Screen(LayoutX + n * 4, LayoutY + top)).ToArray();

        /// <summary>Time passes, then a frame turn.</summary>
        public void Turn(int milliseconds)
        {
            Time.Advance(milliseconds / 1000.0);
            Text.UpdateWaitIndicators(Graphics.State);
        }

        public override void WaitForInput(Func<bool> serviceInputCallback)
        {
            Waits++;
            AtWait?.Invoke(this, serviceInputCallback);
        }

        void IInputAndWaits.WaitForTextReveal(GfxState gfx, TextManager text)
        {
            string Shown() => string.Concat(Cells().Select(cell => cell == Ground ? '.' : '#'));
            Reveal.Add(Shown());
            while (text.ServiceReveal(gfx) != null)
            {
                Reveal.Add(Shown());
                Time.Advance(0.011);
            }
            Reveal.Add(Shown());
        }
    }

    // The screen in the ground's colour, and the layout's surface in its window's.
    private static readonly (int, Operand[])[] Opening =
    [
        Op(Fill, 0, 0, 0, Width, Height, Ground), Op(Size, 4), Op(Mode, 0), Op(Delay, 0), Op(Colour, Red),
        Op(Define, Layout, 30, 22, LayoutX, LayoutY), Op(Fill, LayoutSurface, 0, 0, 30, 22, Window),
        Op(ResetCursor, Layout, 0, 0), Op(Reset, Layout),
    ];

    private static Player Play(Player player, string[] texts, params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "TEXT", [.. Opening, .. ops, (Exit, [])], texts);
        SkipAndAuto skip = SkipAndAuto.WithSystemClock();
        EngineRules rules = EngineBuilds.Age337C.Rules;
        player.Graphics = new Graphics(HeadlessNativesTests.EmptyResources(), player.Time,
                                       new Sys4LogicalCanvas(Width, Height), pictures: rules.Gfx.Pictures);
        TextDevices devices = TestText.Glyphs(TestText.Square()) with { CoverageAlpha = rules.Text.GlyphCoverage };
        player.Text = new TextManager(player.Graphics, skip, player.Time, devices, RubyLayoutRules.FixedOffsets,
                                      fontSizes: rules.Text.FontSizes, copiesGlyphCells: rules.Text.CopiesGlyphCells,
                                      redrawKeepsRecords: rules.Text.RedrawKeepsRecords);
        player.Vm = new VirtualMachine(script, Table, player, build: EngineBuilds.Age337C, skipAndAuto: skip,
                                       graphics: player.Graphics, text: player.Text);
        player.Vm.Run();
        Assert.Equal("exit", player.Vm.HaltReason);
        return player;
    }

    // Where the instruction after the opening and these stands.
    private static int Offset(params (int, Operand[])[] ops) => Opening.Concat(ops).Sum(op => 1 + 2 * op.Item2.Length);

    // ---- a glyph ----

    [Theory]
    [InlineData(0, 100, 50, 200)]
    [InlineData(1, 100, 46, 203)]       // (50 * 239 + 0 * 17) >> 8 and (200 * 239 + 255 * 17) >> 8
    [InlineData(8, 100, 24, 227)]
    [InlineData(15, 100, 2, 251)]
    [InlineData(16, 100, 0, 255)]
    public void AGlyphIsBlendedWhereItLies(byte coverage, int red, int green, int blue)
    {
        // 0x43ec10: (under * (255 - 16c) + colour * (1 + 16c)) >> 8, and the colour itself at full coverage.
        var surface = new RgbaImage(1, 1, [100, 50, 200, 255]);
        AgeGlyphMaskCompositor.DrawGlyph(surface, Mask(1, coverage), 0, 0, 1, Style(0, text: 0x6400ff),
                                         coverageAlpha: GlyphCoverageAlpha.OpaqueBlend);
        Assert.Equal(new[] { red, green, blue, 255 }, surface.Pixels.Select(value => (int)value));
    }

    [Theory]
    [InlineData(0, "....", ".#..", "....", "....")]
    [InlineData(1, "....", ".#..", "..e.", "....")]
    [InlineData(2, "....", ".#..", "..e.", "....")]     // the second pass covers the first, being full
    [InlineData(3, "e.e.", ".#..", "e.e.", "....")]     // four corners, where 4.24J draws a ring
    public void EveryModeButNoneDrawsTheEffectAtItsOffsets(int mode, params string[] rows)
    {
        var surface = new RgbaImage(4, 4, Enumerable.Repeat(new byte[] { 0, 0, 0, 255 }, 16).SelectMany(p => p).ToArray());
        AgeGlyphMaskCompositor.DrawGlyph(surface, Mask(1, 16), 1, 1, 1, Style(mode, Red, Blue, 1, 1),
                                         coverageAlpha: GlyphCoverageAlpha.OpaqueBlend);
        Assert.Equal(rows, Enumerable.Range(0, 4).Select(y => string.Concat(Enumerable.Range(0, 4).Select(x =>
            surface.Pixels[(y * 4 + x) * 4] != 0 ? '#' : surface.Pixels[(y * 4 + x) * 4 + 2] != 0 ? 'e' : '.'))));
    }

    [Fact]
    public void ModeTwoDrawsTheTextAgainAtAQuarterOfItsCoverage()
    {
        var surface = new RgbaImage(1, 1, [0, 0, 0, 255]);
        AgeGlyphMaskCompositor.DrawGlyph(surface, Mask(1, 8), 0, 0, 1, Style(2, White, White, 9, 9),
                                         coverageAlpha: GlyphCoverageAlpha.OpaqueBlend);
        // 255 * 129 >> 8 = 128, then coverage 2: (128 * 223 + 255 * 33) >> 8 = 144.
        Assert.Equal(144, surface.Pixels[0]);
    }

    [Theory]
    [InlineData(2, 2, false, true)]
    [InlineData(3, 2, false, false)]
    [InlineData(2, 3, false, false)]
    [InlineData(-1, 0, false, false)]
    [InlineData(3, 2, true, true)]       // TextOutA cuts at the edge
    public void ASmoothedGlyphThatCrossesTheSurfacesEdgeIsLeftOut(int x, int y, bool aliased, bool drawn)
    {
        var surface = new RgbaImage(4, 4, new byte[64]);
        AgeGlyphMaskCompositor.DrawGlyph(surface, Mask(2, 16, aliased), x, y, 2, Style(0, Red),
                                         coverageAlpha: GlyphCoverageAlpha.OpaqueBlend);
        Assert.Equal(drawn, surface.Pixels.Any(value => value != 0));
    }

    [Theory]
    [InlineData(GlyphCoverageAlpha.Sixteenths, 4)]
    [InlineData(GlyphCoverageAlpha.OpaqueBlend, 2)]
    public void AnAliasedStringWithAnEffectStartsAtThePen(GlyphCoverageAlpha coverage, int left)
    {
        // 0x439400 draws the effect at the offsets and the text at the pen; 4.24J's drawer starts both past the offsets.
        var surface = new RgbaImage(16, 16, new byte[16 * 16 * 4]);
        var engine = new RetainedGlyphLayoutEngine(new OneGlyph(Mask(2, 16, aliased: true)), coverageAlpha: coverage);
        engine.Render(surface, new GlyphTextLayoutOptions(2, 2, 2, 16, 16, true, Style(1, Red, Blue, 2, 0)),
                      [new GlyphRasterRequest("face", 2, -1, 400, 0x3042, 0x82a0, GlyphRasterPolicy.NativeCp932Gray4, false)]);
        Assert.Equal(left, Enumerable.Range(0, 16).First(x => surface.Pixels[(2 * 16 + x) * 4] == 255));
    }

    private static GlyphMask Mask(int size, byte coverage, bool aliased = false)
        => new(size, size, size, 0, size, size, 0, size, size, Enumerable.Repeat(coverage, size * size).ToArray(),
               ascent: size, monochrome: aliased);

    private static AdvTextStyle Style(int mode, int text = White, int effect = 0, int offsetX = 0, int offsetY = 0)
        => AdvTextStyle.Default with
        {
            RenderMode = mode, TextColor = text, EffectColor = effect, EffectOffsetX = offsetX, EffectOffsetY = offsetY,
        };

    private sealed class OneGlyph(GlyphMask mask) : IGlyphMaskRasterizer
    {
        public GlyphMask Rasterize(GlyphRasterRequest request) => mask;
    }

    // ---- a run ----

    [Fact]
    public void ARunIsBlendedOverTheLayoutsPictureAndItsCellsAreCopied()
    {
        Player played = Play(new Player(), ["あい"], Op(EffectColour, Grey), Op(EffectOffset, 1, 1), Op(Mode, 1), Text(0));
        // The surface lies at layout + 20 in the layout's size; op 0x71 left the script's picture in it.
        Assert.Equal((30, 22, 0), played.Graphics.QueryPictureSurface(LayoutSurface));
        Assert.Equal((Red, Grey, Window), (At(played.Graphics, LayoutSurface, 0, 0), At(played.Graphics, LayoutSurface, 8, 4),
                                           At(played.Graphics, LayoutSurface, 9, 0)));
        // The screen has the two cells of 4 by 4 pixels, and nothing of the effect outside them.
        Assert.Equal([Red, Red, Ground], played.Cells());
        Assert.Equal(Ground, played.Screen(LayoutX + 1, LayoutY + 4));
    }

    [Fact]
    public void ACellIsCopiedWithoutTheKeyColour()
    {
        Player played = Play(new Player(), ["　あ"], Op(Fill, LayoutSurface, 0, 0, 2, 22, Key), Text(0));
        // The blank's cell brings the window's picture, but for the two columns in the key colour.
        Assert.Equal((Ground, Window), (played.Screen(LayoutX + 1, LayoutY), played.Screen(LayoutX + 2, LayoutY)));
        Assert.Equal([Ground, Red, Ground], played.Cells());
    }

    [Fact]
    public void ARunIsRevealedACellAPeriod()
    {
        Player played = Play(new Player(), ["あいう"], Op(Delay, 10), Text(0));
        Assert.Equal(["...", "...", "#..", "##.", "###"], played.Reveal);
    }

    // ---- op 0x8a ----

    [Theory]
    [InlineData(0x10001, "##########")]                                // half-width, "00042"
    [InlineData(0x10000, "......####")]                                // "42" at the right of five cells of 2 pixels
    [InlineData(0x10002, "...####...")]                                // in their middle
    [InlineData(0x10004, "####......")]
    public void AnIntegerIsDrawnInItsField(int flags, string row)
    {
        Player played = Play(new Player(), [], Op(Integer, 0, 2, 0, 42, 5, flags));
        Assert.Equal(row, string.Concat(Enumerable.Range(2, 10).Select(x => played.Screen(x, 0) == Ground ? '.' : '#')));
        Assert.Empty(played.Warnings);
    }

    [Fact]
    public void AFullWidthIntegerTakesTheFontsWholeSize()
    {
        Player played = Play(new Player(), [], Op(Integer, 0, 2, 0, 42, 3, 0));
        Assert.Equal((Ground, Red, Red, Ground),
                     (played.Screen(5, 0), played.Screen(6, 0), played.Screen(13, 3), played.Screen(14, 0)));
    }

    // ---- op 0x82 ----

    // A line in red, a second in blue on the next line, the first in mode 1; then the window's picture over both and the
    // ground over the screen, as a script does before it has the page drawn again.
    private static Player PlayRedraw(params long[] redraw)
        => Play(new Player(), ["あ", "い"], Op(EffectColour, Grey), Op(EffectOffset, 1, 0), Op(Mode, 1), Text(0),
                Op(EndLine, Layout), Op(Mode, 0), Op(Colour, Blue), Text(1), Op(Colour, White),
                Op(Fill, LayoutSurface, 0, 0, 30, 22, Window), Op(Fill, 0, 0, 0, Width, Height, Ground),
                Op(Redraw, [Layout, 0, .. redraw]));

    private static int[] Lines(Player played, int surface)
        => surface == 0 ? [played.Screen(LayoutX, LayoutY), SecondLine(played, 0)]
            : [At(played.Graphics, surface, 0, 0), SecondLine(played, surface)];

    private static int SecondLine(Player played, int surface)
    {
        int top = played.Vm.TextHistory.Records.Last(record => record.Text == "い").Rect.Top;
        return surface == 0 ? played.Screen(LayoutX, LayoutY + top) : At(played.Graphics, surface, 0, top);
    }

    [Fact]
    public void ARedrawUsesTheCurrentColourAndTheRecordsMode()
    {
        Player played = PlayRedraw(0, 0, 0);
        Assert.Equal([White, White], Lines(played, 0));
        // The first record's mode is 1, though the current one is 0: its effect lies right of it in the surface alone.
        Assert.Equal((Grey, Ground), (At(played.Graphics, LayoutSurface, 4, 0), played.Screen(LayoutX + 4, LayoutY)));
        Assert.Equal(Window, At(played.Graphics, LayoutSurface, 5, 0));
    }

    [Fact]
    public void ARedrawInGivenColoursKeepsAColourThatChanges()
    {
        // Flag 2 with the colours the backlog uses: the first record's red is not the current white, the second's blue is
        // not the first's red, so both keep their own.
        Assert.Equal([Red, Blue], Lines(PlayRedraw(2, Key + 1, 0), 0));
        // Records in the current colour take the given one.
        Player plain = Play(new Player(), ["あ"], Text(0), Op(Redraw, Layout, 0, 2, Blue, 0));
        Assert.Equal(Blue, plain.Screen(LayoutX, LayoutY));
    }

    [Fact]
    public void ARedrawCanStayInTheLayoutsSurface()
    {
        Player played = PlayRedraw(4, 0, 0);
        Assert.Equal([White, White], Lines(played, LayoutSurface));
        Assert.Equal([Ground, Ground], Lines(played, 0));
    }

    // ---- the wait indicator ----

    // Three pictures of 2 by 2 pixels in surface 12, the second with a column in the key colour, 3 pixels right of and 2
    // below the layout's corner, 16 ms each.
    private const int MarkX = LayoutX + 3, MarkY = LayoutY + 2;
    private static readonly (int, Operand[])[] Marked =
    [
        Op(Create, 12, 8, 4, 0), Op(Fill, 12, 2, 1, 2, 2, Red), Op(Fill, 12, 4, 1, 1, 2, Key), Op(Fill, 12, 5, 1, 1, 2, Blue),
        Op(Fill, 12, 6, 1, 2, 2, White), Op(Indicator, Layout, 3, 2, 12, 2, 1, 2, 2, 3, 16),
    ];

    private static int[] Mark(Player player) => [player.Screen(MarkX, MarkY), player.Screen(MarkX + 1, MarkY)];

    [Fact]
    public void TheIndicatorTurnsAPictureAPeriodAndGivesBackWhatItCovers()
    {
        var pictures = new List<int[]>();
        Player played = Play(new Player
        {
            AtWait = (player, _) =>
            {
                foreach (int time in new[] { 0, 16, 1, 16, 16, 40, 16 })    // a late turn still moves one picture on
                {
                    player.Turn(time);
                    pictures.Add(Mark(player));
                }
            },
        }, [], [.. Marked, Op(Fill, 0, MarkX, MarkY, 1, 2, Grey), Op(Wait, Layout)]);
        Assert.Equal([
            [Grey, Ground], [Grey, Ground],     // the first is due a period after the wait began
            [Red, Red], [Grey, Blue], [White, White], [Red, Red], [Grey, Blue],
        ], pictures);
        Assert.Equal([Grey, Ground], Mark(played));
        Assert.Equal((4, 2, 0), played.Graphics.QueryPictureSurface(TextManager.IndicatorSurface));
    }

    [Fact]
    public void TheIndicatorComesOffForACallbackAndStartsAgainAfterIt()
    {
        var pictures = new List<int[]>();
        int atCallback = 0;
        // The callback copies the pixel under the indicator to the screen's corner and paints the indicator's place.
        (int, Operand[])[] page =
        [
            .. Marked, Op(Hotspot, 20, 20, 5, 5, 0, 0, 0), Op(ArmHotspots), Op(Wait, Layout), (Exit, []),
        ];
        int callback = Offset(page);
        page[Marked.Length] = Op(Hotspot, 20, 20, 5, 5, callback, 0, 0);
        Player played = Play(new Player
        {
            AtWait = (player, service) =>
            {
                player.Turn(17);
                player.Turn(17);
                pictures.Add(Mark(player));
                player.Vm.UpdatePointer(21, 21);
                while (service()) { }
                player.Text.RestoreWaitIndicator(true);
                atCallback = player.Screen(0, 0);
                player.Turn(16);
                pictures.Add(Mark(player));
                player.Turn(1);
                pictures.Add(Mark(player));
            },
        }, [], [.. page, Op(Copy, 0, MarkX, MarkY, 1, 1, 0, 0, 0, 1), Op(Fill, 0, MarkX, MarkY, 2, 2, Grey), (Return, [])]);
        Assert.Equal(Ground, atCallback);
        Assert.Equal([[Ground, Blue], [Grey, Grey], [Red, Red]], pictures);
        Assert.Equal([Grey, Grey], Mark(played));
    }

    [Fact]
    public void AHiddenPageHoldsTheIndicatorsPictureStill()
    {
        var pictures = new List<int[]>();
        Play(new Player
        {
            AtWait = (player, _) =>
            {
                player.Turn(17);
                player.Text.SetAdvPagePresentationSuspended(player.Graphics.State, true);
                player.Turn(50);
                pictures.Add(Mark(player));
                player.Text.SetAdvPagePresentationSuspended(player.Graphics.State, false);
                player.Turn(1);
                pictures.Add(Mark(player));
            },
        }, [], [.. Marked, Op(Wait, Layout)]);
        Assert.Equal([[Red, Red], [Ground, Blue]], pictures);
    }
}
