using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;

/// <summary>
/// Plays a script of a SYS3 build that copies its text to the screen (3.37C, 3.09H), with glyphs that are squares of the
/// font's size: a player at the text waits, whose clock moves only where a test moves it.
/// </summary>
internal sealed class Sys3TextPlayer : RecordingWaits, IInputAndWaits
{
    /// <summary>The layout the tests' scripts write in: 30 by 22 pixels at (4, 6) of the screen, its text from its corner
    /// on.</summary>
    public const int Layout = 1, LayoutSurface = 21, LayoutX = 4, LayoutY = 6;

    /// <summary>The screen's colour before the text, which <see cref="Reveal"/> tells it by.</summary>
    public const int Ground = 0x102030;

    public static int At(Graphics graphics, int surface, int x, int y)
    {
        RgbaImage image = graphics.SurfacePixels(surface)!;
        int at = (y * image.Width + x) * 4;
        Assert.Equal(255, image.Pixels[at + 3]);
        return image.Pixels[at] << 16 | image.Pixels[at + 1] << 8 | image.Pixels[at + 2];
    }

    public VirtualMachine Vm = null!;
    public TextManager Text = null!;
    public Graphics Graphics = null!;
    public readonly FrameClock Time = new();
    public Action<Sys3TextPlayer, Func<bool>>? AtWait;
    public readonly Queue<Action<Sys3TextPlayer>> InTextView = [];      // one for each time the text view waits
    public Action<Sys3TextPlayer, long>? AtSleep;
    public readonly List<string> Reveal = [];
    public bool KeepsIndicatorForCallbacks;     // the catalog's CONTROLDISIBLECURSOR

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

    public override void WaitForServiceTrigger(Func<bool> triggered)
    {
        InTextView.Dequeue()(this);
        Assert.True(triggered());
    }

    public override void Sleep(long duration) => AtSleep?.Invoke(this, duration);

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

    public Sys3TextPlayer Play(EngineBuild build, OpcodeTable table, int width, int height, (int, Operand[])[] ops,
                               string[] texts, int textVersion = 2)
    {
        Script script = ScriptAssembler.Assemble(table, "TEXT", ops, texts);
        SkipAndAuto skip = SkipAndAuto.WithSystemClock();
        TextRules rules = build.Rules.Text;
        Graphics = new Graphics(HeadlessNativesTests.EmptyResources(), Time, new Sys4LogicalCanvas(width, height),
                                pictures: build.Rules.Gfx.Pictures);
        TextDevices devices = TestText.Glyphs(TestText.Square()) with { CoverageAlpha = rules.GlyphCoverage };
        Text = new TextManager(Graphics, skip, Time, devices, rules.Ruby.For(rubyShiftMode: 0, drawMode: 0),
                               lineEnd: rules.LineEnd.For(Sys4StartupSettings.Empty), fontSizes: rules.FontSizes,
                               copiesGlyphCells: rules.CopiesGlyphCells, redraw: rules.Redraw,
                               recordsLineBreaks: rules.RecordsLineBreaks,
                               rubyRecordsKeepMode: rules.RubyRecordsKeepMode, textVersion: textVersion,
                               keepsIndicatorForCallbacks: KeepsIndicatorForCallbacks);
        Vm = new VirtualMachine(script, table, this, build: build, skipAndAuto: skip, graphics: Graphics, text: Text);
        Vm.Run();
        Assert.Equal("exit", Vm.HaltReason);
        return this;
    }
}
