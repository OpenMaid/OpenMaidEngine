using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using Xunit;
using Script = Ome.Engine.Model.Script;
using TextEntry = Ome.Engine.Localization.TextEntry;

/// <summary>
/// AGE 4.82J's Direct2D text layouts as a presentation site (localization spec §5.2, §6.4; direct2d drawing design §4's
/// translation, done since): op 0x389 lays out the presented text, scoped by its origin, its drawing site and its
/// script, turns the translation's backslash-n into line feeds as native turns the script's, tells the text native's
/// listeners and logs a miss at its site; the graphics native draws the drawings in a language's fonts (§7.4).
/// </summary>
public class Direct2DTextPresentationTests
{
    private const int Imm = 0, Str = 2, GlobalString = 5, LocalString = 0xb;
    private const int Exit = 0x2, TextFormat = 0x387, TextLayout = 0x389;
    private const int Cell = 5;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482");
    private static readonly int SetString = Table.ByLabel("set-string")!.Value;

    private static Operand I(long value) => new(Imm, value);
    private static Operand S(int index) => new(Str, index);
    private static Operand GS(int cell) => new(GlobalString, cell);
    private static Operand LS(int index) => new(LocalString, index);

    /// <summary>DRAWMES: format 1 in strings[0]'s family, then <paramref name="stores"/>, then op 0x389 lays
    /// <paramref name="text"/> out in layout 3. Its instructions give the sites.</summary>
    private static Script Assemble(Operand text, string[] strings, params (int, Operand[])[] stores)
    {
        var code = new List<(int, Operand[])> { (TextFormat, [I(1), S(0), I(20), I(400), I(5), I(0), I(0), I(0)]) };
        code.AddRange(stores);
        code.Add((TextLayout, [I(3), I(1), I(490), I(120), text, I(0x746c6664)]));
        code.Add((Exit, []));
        return ScriptAssembler.Assemble(Table, "DRAWMES", code, strings);
    }

    private static int OffsetOf(Script script, int opcode, int nth = 0)
        => script.Instructions.Where(instruction => instruction.Opcode == opcode).ElementAt(nth).Offset;

    private static TextPresenter Presenter(TextMissLog? misses, params TextEntry[] entries)
        => new(new TextLanguage("en", [TextCatalog.Build("en", entries)]), misses: misses);

    private static (VirtualMachine Vm, RecordingWaits Host) Run(Script script, TextPresenter? presenter)
    {
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age482J)
        {
            Text = { Presenter = presenter },
            RecordsStringStores = presenter != null,
        };
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return (vm, host);
    }

    private static string? LaidOut(VirtualMachine vm) => vm.Gfx.TryGetD2DTextLayout(3)?.Text;

    [Fact]
    public void ALayoutIsMadeFromTheTranslationAndItsListenersHearBothTexts()
    {
        Script script = Assemble(GS(Cell), ["游ゴシック", "攻撃力"], (SetString, [GS(Cell), S(1)]));

        var (vm, host) = Run(script, Presenter(null, TextEntry.Literal("攻撃力", "Attack")));

        Assert.Equal("Attack", LaidOut(vm));
        Assert.Equal([(3, "攻撃力", "Attack")], host.TextLayouts);
    }

    [Fact]
    public void WithoutALanguageTheLayoutIsTheScriptsText()
    {
        Script script = Assemble(S(1), ["游ゴシック", "一行目\\n二行目"]);

        var (vm, host) = Run(script, null);

        Assert.Equal("一行目\n二行目", LaidOut(vm));
        Assert.Equal([(3, "一行目\\n二行目", (string?)null)], host.TextLayouts);
    }

    [Fact]
    public void TheTranslationsBackslashNBecomesALineFeedAsTheScriptsDoes()
    {
        // The source is looked up as the script holds it, its backslash-n included.
        Script script = Assemble(S(1), ["游ゴシック", "一行目\\n二行目"]);

        var (vm, _) = Run(script, Presenter(null, TextEntry.Literal("一行目\\n二行目", "First line\\nsecond line")));
        Assert.Equal("First line\nsecond line", LaidOut(vm));

        (vm, _) = Run(script, Presenter(null, TextEntry.Literal("一行目\\n二行目", "First line\nsecond line")));
        Assert.Equal("First line\nsecond line", LaidOut(vm));
    }

    [Fact]
    public void ALayoutReadFromAStoredCellIsScopedByTheInstructionThatStoredIt()
    {
        Script script = Assemble(GS(Cell), ["游ゴシック", "攻撃力"], (SetString, [GS(Cell), S(1)]));
        int stored = OffsetOf(script, SetString), drawn = OffsetOf(script, TextLayout);

        var (vm, _) = Run(script, Presenter(null,
            TextEntry.Literal("攻撃力", "the table's") with { Script = "DRAWMES", At = stored },
            TextEntry.Literal("攻撃力", "the layout's") with { Script = "DRAWMES", At = drawn },
            TextEntry.Literal("攻撃力", "Attack")));

        Assert.Equal("the table's", LaidOut(vm));
    }

    [Fact]
    public void AFrameLocalCopyIsScopedByTheLayoutsOwnSite()
    {
        // 天冥のコンキスタ's scripts copy a table's cell into local-string 0 and lay that out (GAMESTART@0x2298,
        // DRAWMES@0x100): a frame local has no record (spec §5.2), so the layout's own site scopes it, then its script,
        // then global.
        Script script = Assemble(LS(0), ["游ゴシック", "攻撃力"],
                                 (SetString, [GS(Cell), S(1)]), (SetString, [LS(0), GS(Cell)]));
        int stored = OffsetOf(script, SetString), drawn = OffsetOf(script, TextLayout);
        TextEntry table = TextEntry.Literal("攻撃力", "the table's") with { Script = "DRAWMES", At = stored };

        var (vm, _) = Run(script, Presenter(null, table,
            TextEntry.Literal("攻撃力", "the layout's") with { Script = "DRAWMES", At = drawn },
            TextEntry.Literal("攻撃力", "Attack")));
        Assert.Equal("the layout's", LaidOut(vm));

        (vm, _) = Run(script, Presenter(null, table, TextEntry.Literal("攻撃力", "Attack")));
        Assert.Equal("Attack", LaidOut(vm));
    }

    [Fact]
    public void AMissIsLoggedAtTheLayoutAndTheScriptsTextIsLaidOut()
    {
        Script script = Assemble(S(1), ["游ゴシック", "防御力"]);
        var misses = new TextMissLog();

        var (vm, host) = Run(script, Presenter(misses, TextEntry.Literal("攻撃力", "Attack")));

        Assert.Equal("防御力", LaidOut(vm));
        Assert.Equal([(3, "防御力", (string?)null)], host.TextLayouts);
        Assert.Equal([("防御力", "DRAWMES", OffsetOf(script, TextLayout), 1)], misses.Misses());
    }

    [Fact]
    public void AnEmptyTextIsNotLookedUpAndMakesNoLayout()
    {
        Script script = Assemble(S(1), ["游ゴシック", ""]);
        var misses = new TextMissLog();

        var (vm, host) = Run(script, Presenter(misses, TextEntry.Literal("攻撃力", "Attack")));

        Assert.Null(LaidOut(vm));
        Assert.Empty(host.TextLayouts);
        Assert.Equal(0, misses.Count);
    }

    // ---- the language's fonts -------------------------------------------------------------------------------------

    /// <summary>A Unicode rasterizer that takes a language's fonts: it records the font each switch puts in front of
    /// the authored face, and counts the glyphs it draws.</summary>
    private sealed class LanguageFontRasterizer : ILanguageFontRasterizer
    {
        public readonly List<string?> Switches = new();
        public int Drawn;

        public void UseLanguageFonts(Func<string, IReadOnlyList<string>?>? fontsFor)
            => Switches.Add(fontsFor?.Invoke("游ゴシック")?.FirstOrDefault());

        public GlyphMask Rasterize(GlyphRasterRequest request)
        {
            Drawn++;
            return new DirectWriteLayoutTests.FixedAdvanceRasterizer().Rasterize(request);
        }
    }

    private static void Draw(Graphics graphics, FrameClock clock, string text)
    {
        GfxState state = graphics.State;
        state.SetD2DBrush(1, new GfxState.D2DSolidBrush(0xffffffff));
        var format = new GfxState.D2DTextFormat("游ゴシック", 10, 400, 5, 0, null, null);
        state.SetD2DTextFormat(1, format);
        state.SetD2DTextLayout(2, new GfxState.D2DTextLayout(text, format, 100, 100, 0));
        state.AttachD2DTextLayout(0x76c, 1, 2, 5, 7, 0);
        Assert.Single(graphics.LowerFrame(clock.NowMs).Items);
    }

    [Fact]
    public void DrawingsTakeTheLanguagesFontsAndASwitchDropsTheGlyphsMadeSoFar()
    {
        var rasterizer = new LanguageFontRasterizer();
        var clock = new FrameClock();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(64, 64)) { DrawingGlyphs = () => rasterizer };
        var english = new TextLanguage("en", []) { Fonts = [new TextFontMapping(["*"], ["Latin Sans"])] };

        // Chosen before the first drawing, the fonts reach the rasterizer when the first drawing asks for it.
        graphics.UseDrawingFonts(english);
        Assert.Empty(rasterizer.Switches);
        Draw(graphics, clock, "AB");
        Assert.Equal(["Latin Sans"], rasterizer.Switches);
        int drawn = rasterizer.Drawn;

        // The same glyphs again come from the cache.
        Draw(graphics, clock, "BA");
        Assert.Equal(drawn, rasterizer.Drawn);

        // Back to the source language: the fonts are removed and the glyphs drawn again.
        graphics.UseDrawingFonts(null);
        Assert.Equal(["Latin Sans", null], rasterizer.Switches);
        Draw(graphics, clock, "AB");
        Assert.True(rasterizer.Drawn > drawn);

        // A language without font tables changes nothing.
        graphics.UseDrawingFonts(new TextLanguage("en", []));
        Assert.Equal(["Latin Sans", null], rasterizer.Switches);
    }
}
