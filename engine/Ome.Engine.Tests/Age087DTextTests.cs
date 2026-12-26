using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;

/// <summary>
/// The text of a build that draws it into surfaces (AGE 0.87D's ops 0x6e to 0x7c, 0x8d, 0x8e and 0xfa) and what its main
/// loop does between them (docs/engine-re.md, "The text of 0.87D" and "The waits of 0.87D"). The glyphs are squares of
/// the font's size, so a picture of the screen tells which cells are on it, and the clock moves only with the waits.
/// </summary>
public class Age087DTextTests
{
    private const int Exit = 0x2, CallScript = 0x3, Mov = 0x55, Add = 0x50, Fill = 0x20,
                      Show = 0x6e, EndLine = 0x6f, Define = 0x70, Reset = 0x71, Wait = 0x72, Indicator = 0x73, Delay = 0x74,
                      Size = 0x75, Colour = 0x76, ShadowColour = 0x77, Shadow = 0x78, ResetPosition = 0x79, Position = 0x7a,
                      Handlers = 0x7b, EndHandler = 0x7c, AddChoice = 0x8d, TakeChoice = 0x8e, Sleep = 0xc8,
                      Mark = 0xd1, SleepSinceMark = 0xd2, Poll = 0xfa, EndSkip = 0x101;
    private const int SkipKey = 0x08;     // Backspace, action 6 until op 0xfd says otherwise
    private const int Key = 0x00ff00, Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff, Grey = 0x505050, Ground = 0x102030;
    private const int Width = 40, Height = 30;

    // The layout every script here writes in: 30 by 22 pixels at (4, 6) of the screen, whose text starts at its corner.
    private const int Layout = 1, LayoutX = 4, LayoutY = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087");

    private static Operand I(long value) => new(0, value);
    private static Operand S(int text) => new(2, text);
    private static Operand G(int address) => new(3, address);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());
    private static (int, Operand[]) Text(int text) => (Show, [I(Layout), S(text)]);

    /// <summary>A clock that moves with the waits, and what a player does at a time of it.</summary>
    private sealed class Player : RecordingWaits, IInputAndWaits
    {
        private readonly Queue<(long At, Action<Player> Does)> _acts = new();
        public VirtualMachine Vm = null!;
        public long Now { get; private set; }
        public readonly List<(SurfaceTextWait Wait, long At, bool NewPage)> Begun = [];
        public readonly List<long> Ended = [];

        public Player At(long time, Action<Player> does)
        {
            _acts.Enqueue((time, does));
            return this;
        }

        public Player Press(long time, int action) => At(time, player => player.Vm.HoldTriggers(1 << action));
        public Player Hold(long time, bool down = true) => At(time, player => player.HoldSkip(down));
        public Player Click(long time, int button, bool pressed = true)
            => At(time, player => player.Vm.TryRouteWaitMouseButton(button, pressed));

        public void HoldSkip(bool down) => Vm.UpdateKeyboardVirtualKeyState(SkipKey, down);

        // Moves the clock to a time, through everything that happens before it. False when nothing more happens and the
        // time is none.
        private bool MoveTo(long time)
        {
            if (_acts.Count > 0 && _acts.Peek().At <= time)
            {
                (long at, Action<Player> does) = _acts.Dequeue();
                Now = Math.Max(Now, at);
                does(this);
                return true;
            }
            if (time == long.MaxValue) return false;
            Now = Math.Max(Now, time);
            return true;
        }

        bool IInputAndWaits.WaitForSurfaceText(SurfaceTextWait wait, Func<long, long?> service, bool newPage)
        {
            Begun.Add((wait, Now, newPage));
            while (service(Now) is long due)
                if (!MoveTo(_acts.Count == 0 && wait != SurfaceTextWait.Reveal ? long.MaxValue : due)) return false;
            Ended.Add(Now);
            return true;
        }

        public override void WaitForServiceTrigger(Func<bool> triggered)
        {
            ServiceTriggerWaits++;
            while (!triggered() && MoveTo(long.MaxValue)) { }
        }

        public override long InputClockMilliseconds => Now;

        public override void Sleep(long duration)
        {
            SleptDurations.Add(duration);
            long until = Now + duration;
            while (Now < until) MoveTo(until);
        }

        public override void WaitForTimedCallbackDeadline(long duration)
        {
            TimedCallbackWaitDurations.Add(duration);
            long until = Now + duration;
            while (Now < until) MoveTo(until);
        }
    }

    private sealed record Played(VirtualMachine Vm, Player Host, Graphics Graphics)
    {
        /// <summary>The colour of a pixel of a surface, 0 being the screen.</summary>
        public int At(int x, int y, int surface = 0)
        {
            RgbaImage image = Graphics.SurfacePixels(surface)!;
            int at = (y * image.Width + x) * 4;
            Assert.Equal(255, image.Pixels[at + 3]);
            return image.Pixels[at] << 16 | image.Pixels[at + 1] << 8 | image.Pixels[at + 2];
        }

        /// <summary>The top left pixels of the first cells of a line of 4-pixel text, as the screen has them.</summary>
        public int[] Cells(int count = 3, int top = 0)
            => Enumerable.Range(0, count).Select(n => At(LayoutX + n * 4, LayoutY + top)).ToArray();
    }

    private static readonly (int, Operand[])[] Opening =
    [
        Op(Fill, 0, 0, 0, Width, Height, Ground), Op(Size, 4), Op(Shadow, 0),
        Op(Define, Layout, 30, 22, LayoutX, LayoutY), Op(ResetPosition, Layout, 0, 0), Op(Reset, Layout),
    ];

    private static Played Play(Player player, string[] texts, IScriptProvider? scripts, SavesAndSettings? saves,
                               params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "TEXT", [.. Opening, .. ops, (Exit, [])], texts);
        var clock = new FrameClock();
        SkipAndAuto skip = SkipAndAuto.WithSystemClock();
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), clock, new Sys4LogicalCanvas(Width, Height),
                                    pictures: EngineBuilds.Age087D.Rules.Gfx.Pictures);
        TextRules rules = EngineBuilds.Age087D.Rules.Text;
        var text = new TextManager(graphics, skip, clock, TestText.Glyphs(TestText.Square()), RubyLayoutRules.FixedOffsets,
                                   settings: saves?.Settings, fontSizes: rules.FontSizes,
                                   drawsIntoSurfaces: rules.DrawsIntoSurfaces);
        var vm = new VirtualMachine(script, Table, player, new VmOptions(EmitCap: int.MaxValue), scripts, build: EngineBuilds.Age087D, saves: saves,
                                    skipAndAuto: skip, graphics: graphics, text: text);
        player.Vm = vm;
        var played = new Played(vm, player, graphics);
        _playing = played;
        vm.Run();
        return played;
    }

    // What an act of a player looks at while the run is under way.
    [ThreadStatic] private static Played? _playing;

    private static Played Play(Player player, string[] texts, params (int, Operand[])[] ops)
        => Play(player, texts, null, null, ops);

    // Where the instruction after the opening and count more of ops starts.
    private static int Offset(params (int, Operand[])[] ops) => Opening.Concat(ops).Sum(op => 1 + 2 * op.Item2.Length);

    // ---- the layouts and the runs ----

    [Fact]
    public void ALayoutIsASurfaceOfItsOwnWhoseTextGoesOverThePicture()
    {
        Played played = Play(new Player(), ["あい"], Op(Delay, 0), Op(Colour, Red), Op(ShadowColour, Grey), Op(Shadow, 1),
                             Text(0));
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal((30, 22, 0), played.Graphics.QueryPictureSurface(20 + Layout));
        // The run is one cell of 8 by 4 pixels, the shadow two pixels right and down and cut at its edge.
        Assert.Equal(Red, played.At(0, 0, 20 + Layout));
        Assert.Equal(Grey, played.At(9, 5, 20 + Layout));
        Assert.Equal(Key, played.At(0, 4, 20 + Layout));
        Assert.Equal([Red, Red, Ground], played.Cells());
        Assert.Equal(Ground, played.At(LayoutX + 9, LayoutY + 5));      // the shadow past the cell stays in the layout
        Assert.Equal((0, "あい"), (played.Host.Begun.Count, Assert.Single(played.Host.Lines).Text));
    }

    [Fact]
    public void TheKeyColourBetweenTheGlyphsLeavesThePictureAsItIs()
    {
        Played played = Play(new Player(), ["　あ"], Op(Delay, 0), Text(0));
        Assert.Equal([Ground, White, Ground], played.Cells());
    }

    [Fact]
    public void AResetTakesTheTextOffTheLayoutAndLeavesTheScreen()
    {
        Played played = Play(new Player(), ["あ"], Op(Delay, 0), Text(0), Op(Reset, Layout));
        Assert.Equal(Key, played.At(0, 0, 20 + Layout));
        Assert.Equal(White, played.Cells()[0]);
    }

    [Fact]
    public void ALineEndMeasuresFromTheLastCellSoASecondOneMovesNothing()
    {
        // Lines are the size and a quarter apart; op 0x7a puts the next cell where it says, and the line end after it goes
        // by the last cell all the same.
        Played played = Play(new Player(), ["あ"], Op(Delay, 0), Text(0), Op(EndLine, Layout), Op(EndLine, Layout), Text(0),
                             Op(Position, Layout, 12, 1), Op(EndLine, Layout), Text(0));
        Assert.Equal(White, played.At(0, 5, 20 + Layout));
        Assert.Equal([Key, White], new[] { played.At(0, 4, 20 + Layout), played.At(0, 10, 20 + Layout) });
        Assert.Equal(Key, played.At(12, 1, 20 + Layout));
    }

    [Fact]
    public void AnEmptyLayoutsLineEndIsAQuarterUnderTheResetPosition()
    {
        Played played = Play(new Player(), ["あ"], Op(Delay, 0), Op(ResetPosition, Layout, 8, 3), Op(Reset, Layout),
                             Op(EndLine, Layout), Text(0));
        Assert.Equal([Key, White], new[] { played.At(8, 3, 20 + Layout), played.At(8, 4, 20 + Layout) });
    }

    [Fact]
    public void ATextWiderThanItsLayoutIsCutThere()
    {
        Played played = Play(new Player(), ["あいうえおかきくけ"], Op(Delay, 0), Text(0));
        Assert.Equal(White, played.At(LayoutX + 29, LayoutY));
        Assert.Equal(Ground, played.At(LayoutX + 30, LayoutY));
        Assert.Equal(Ground, played.At(LayoutX, LayoutY + 5));          // and nothing wraps
    }

    [Fact]
    public void AnIntegerIsWrittenInFullWidthDigits()
    {
        Played played = Play(new Player(), [], Op(Delay, 0), (Mov, [G(5), I(-120)]), (Show, [I(Layout), G(5)]));
        Assert.Equal("－１２０", Assert.Single(played.Host.Lines).Text);
    }

    // ---- the reveal ----

    [Fact]
    public void ARunShowsACellEachDelay()
    {
        var seen = new List<int[]>();
        var player = new Player();
        foreach (long time in new[] { 4, 6, 9, 11 }) player.At(time, _ => seen.Add(_playing!.Cells()));
        Played played = Play(player, ["あいう"], Op(Delay, 5), Text(0));
        Assert.Equal([[Ground, Ground, Ground], [White, Ground, Ground], [White, Ground, Ground], [White, White, Ground]], seen);
        Assert.Equal([White, White, White], played.Cells());
        Assert.Equal([(SurfaceTextWait.Reveal, 0L, true)], played.Host.Begun);
        Assert.Equal([15L], played.Host.Ended);
    }

    [Fact]
    public void TheMenusSpeedTakesEffectWithTheNextCell()
    {
        var player = new Player();
        var seen = new List<int[]>();
        player.At(6, p => p.Vm.Shell.RequestMessageSpeed(30));   // the first cell came at 5, the second is due at 10
        foreach (long time in new[] { 11, 39 }) player.At(time, _ => seen.Add(_playing!.Cells()));
        Played played = Play(player, ["ＡＢＣ"], Text(0));
        Assert.Equal([[White, White, Ground], [White, White, Ground]], seen);
        Assert.Equal([White, White, White], played.Cells());
        Assert.Equal([40L], played.Host.Ended);

        // ﾉｰｳｴｲﾄ shows the rest at once.
        player = new Player().At(6, p => p.Vm.Shell.RequestMessageSpeed(0));
        played = Play(player, ["ＡＢＣ"], Text(0));
        Assert.Equal([White, White, White], played.Cells());
        Assert.Equal([10L], played.Host.Ended);
    }

    [Fact]
    public void AMenusCommandActsWhileAPageWaits()
    {
        bool music = true;
        var player = new Player().At(40, p => p.Vm.Shell.RequestMusic(false)).At(50, p => music = p.Vm.MenuState.Music)
                                 .Press(60, 4);
        Play(player, ["ＡＢＣ"], Text(0), Op(Wait, Layout));
        Assert.False(music);
    }

    [Fact]
    public void TwoSingleByteCharactersAreOneCell()
    {
        Played played = Play(new Player(), ["abc"], Op(Delay, 5), Text(0));
        Assert.Equal([10L], played.Host.Ended);
        Assert.Equal([White, White], new[] { played.At(LayoutX + 5, LayoutY), played.At(LayoutX, LayoutY + 3) });
        Assert.Equal(Ground, played.At(LayoutX + 6, LayoutY));
    }

    [Fact]
    public void NeitherAClickNorAConfirmKeyHastensAReveal()
    {
        Player player = new Player().Click(2, 0).Click(3, 1).Press(4, 4);
        Played played = Play(player, ["あいう"], Op(Delay, 5), Text(0), Op(Wait, Layout));
        Assert.Equal(15, played.Host.Ended[0]);
        // The page's wait starts without what was pressed before it.
        Assert.Equal(SurfaceTextWait.Page, played.Host.Begun[1].Wait);
        Assert.Single(played.Host.Ended);
    }

    [Fact]
    public void HoldingSkipShowsTheRestOfTheRunAndPassesThePages()
    {
        Player player = new Player().Hold(7);
        Played played = Play(player, ["あいう", "え"], Op(Delay, 5), Text(0), Op(Wait, Layout), Op(Sleep, 500),
                             Op(EndLine, Layout), Text(1), Op(Wait, Layout));
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal([White, White, White], played.Cells());
        Assert.Equal(White, played.Cells(1, top: 5)[0]);
        Assert.Equal(7, played.Host.Now);
        // The second run is drawn whole and no wait runs for it; a page is counted all the same.
        Assert.Equal([SurfaceTextWait.Reveal, SurfaceTextWait.Page, SurfaceTextWait.Page],
                     played.Host.Begun.Select(wait => wait.Wait));
    }

    [Fact]
    public void AfterOp101AHeldSkipKeyStartsNothingUntilItIsLetGo()
    {
        // The skip starts in the first run; op 0x101 ends it, and the key that is still down does not start it again.
        Player player = new Player().Hold(2).Hold(20, down: false).Hold(27);
        Played played = Play(player, ["あい", "うえおか"], Op(Delay, 5), Text(0), Op(EndSkip), Text(1), Text(0));
        Assert.Equal([2L, 2 + 4 * 5, 27], played.Host.Ended);
    }

    // ---- the page's wait ----

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    public void APageWaitsForTheConfirmOrTheSkipAction(int action)
    {
        Player player = new Player().Press(100, 5).Press(200, 0).Press(300, action);
        Played played = Play(player, ["あ"], Op(Delay, 0), Text(0), Op(Wait, Layout), (Mov, [G(1), I(1)]));
        Assert.Equal(1, played.Vm.Globals[1]);
        Assert.Equal([300L], played.Host.Ended);
    }

    [Fact]
    public void AClickEndsAPageAndTheRightButtonDoesNot()
    {
        Player player = new Player().Click(100, 1).Click(110, 1, pressed: false).Click(200, 0);
        Played played = Play(player, [], Op(Wait, Layout));
        Assert.Equal([200L], played.Host.Ended);
    }

    [Fact]
    public void AClickBetweenTheWaitsIsLost()
    {
        Player player = new Player().Click(50, 0).Press(300, 4);
        Played played = Play(player, [], Op(Sleep, 100), Op(Poll));
        Assert.Equal([300L], played.Host.Ended);
    }

    /// <summary>With message:RMouseEvent 1 the right button skips for as long as it is held.</summary>
    [Fact]
    public void TheRightButtonHoldsTheSkipWhenTheSettingSaysSo()
    {
        var saves = new SavesAndSettings();
        saves.WriteSetting("message", "RMouseEvent", 1);
        // The skip passes the second page and the sleep; the sequence stands still until the button is let go.
        (int, Operand[])[] ops = [Op(Wait, Layout), Op(Wait, Layout), Op(Sleep, 50), (0xd3, []), Op(0xd4, 100, 2, 0, 0),
                                  Op(0xd5, -1), Op(Wait, Layout), (Exit, [])];
        int entry = Offset(ops);
        ops[4] = Op(0xd4, 100, 2, entry, entry);
        Player player = new Player().Click(100, 1).Click(300, 1, pressed: false).Press(900, 4);
        Played played = Play(player, [], null, saves, [.. ops, (Add, [G(1), G(1), I(1)]), (0x5, [])]);
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal([100L, 100, 900], played.Host.Ended);
        Assert.Empty(played.Host.SleptDurations);
        Assert.InRange(played.Host.Begun[2].At, 400, 420);
    }

    // S_001's handlers: the first one puts the picture without its windows on the screen, any press goes on to the second,
    // which brings them back.
    private static (int, Operand[])[] WithHandlers(params (int, Operand[])[] body)
    {
        int a = Offset([Op(Handlers, 0, 0), .. body, (Exit, [])]);
        (int, Operand[])[] first = [Op(Fill, 0, 0, 0, Width, Height, Blue), (EndHandler, [])];
        int b = a + first.Sum(op => 1 + 2 * op.Item2.Length);
        return [Op(Handlers, a, b), .. body, (Exit, []), .. first,
                (Add, [G(2), G(2), I(1)]), Op(Fill, 0, 0, 0, Width, Height, Red), (EndHandler, [])];
    }

    [Fact]
    public void TheCancelActionShowsThePictureUntilAnyPressAndThePageWaitsOn()
    {
        var seen = new List<int>();
        Player player = new Player().Press(100, 5).At(150, _ => seen.Add(_playing!.At(0, 0))).Press(200, 0)
            .At(250, _ => seen.Add(_playing!.At(0, 0))).Press(300, 4);
        Played played = Play(player, [], WithHandlers(Op(Wait, Layout), (Mov, [G(1), I(1)])));
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal([Blue, Red], seen);
        Assert.Equal([1, 1], new[] { played.Vm.Globals[1], played.Vm.Globals[2] });
        Assert.Equal([(SurfaceTextWait.Page, 0L, true), (SurfaceTextWait.Page, 200, false)], played.Host.Begun);
        Assert.Equal([100L, 300], played.Host.Ended);
    }

    [Fact]
    public void TheMouseReachesTheHiddenWait()
    {
        Player player = new Player().Click(100, 1).Click(200, 0).Click(300, 0);
        Played played = Play(player, [], WithHandlers(Op(Wait, Layout), (Mov, [G(1), I(1)])));
        Assert.Equal([1, 1], new[] { played.Vm.Globals[1], played.Vm.Globals[2] });
        Assert.Equal(300, played.Host.Now);
    }

    [Fact]
    public void EndHandlerWithNothingToGoBackToEndsTheProgram()
    {
        Played played = Play(new Player(), [], (EndHandler, []), (Mov, [G(1), I(1)]));
        Assert.Contains("不正な位置でEndHWLが呼び出されました。\nCOMMAND=124 DEPTH=0", Assert.Single(played.Host.Diagnostics).Text);
        Assert.False(played.Vm.Globals.ContainsKey(1));
    }

    // ---- the picture that turns ----

    [Fact]
    public void ThePictureTurnsAtAPageAndWhatItCoveredComesBack()
    {
        var seen = new List<int>();
        var player = new Player();
        foreach (long time in new[] { 90, 110, 210, 310 }) player.At(time, _ => seen.Add(_playing!.At(LayoutX + 20, LayoutY + 10)));
        player.Press(320, 4);
        // Two pictures of 3 by 3 pixels beside each other in surface 16, 100 ms each.
        Played played = Play(player, [], Op(0xd, 16, 6, 3, 0), Op(Fill, 16, 0, 0, 3, 3, Red), Op(Fill, 16, 3, 0, 3, 3, Blue),
                             Op(Indicator, Layout, 20, 10, 16, 0, 0, 3, 3, 2, 100), Op(Wait, Layout));
        Assert.Equal([Ground, Red, Blue, Red], seen);
        Assert.Equal(Ground, played.At(LayoutX + 20, LayoutY + 10));
    }

    // ---- op 0xfa ----

    [Fact]
    public void ThePollIsNoPage()
    {
        Player player = new Player().Press(30, 4);
        Played played = Play(player, [], Op(Poll), (Mov, [G(1), I(1)]));
        Assert.Equal((SurfaceTextWait.Poll, 0L, true), Assert.Single(played.Host.Begun));
        Assert.Equal(1, played.Vm.Globals[1]);
        Assert.Equal(30, played.Host.Now);
    }

    [Fact]
    public void APollUnderSkipWaitsForTheSkipToEnd()
    {
        // The poll arms and the script goes on, through op 0xd5's sequence here; the wait comes once the key is up, in
        // front of whatever instruction is next.
        Player player = new Player().Hold(2).Hold(40, down: false).Press(90, 4);
        int entry = Offset(Op(Delay, 5), Text(0), Op(Poll), (Mov, [G(1), I(1)]), (0xd3, []), Op(0xd4, 10, 2, 0, 0),
                           Op(0xd5, -1), (Exit, []));
        Played played = Play(player, ["あい"], Op(Delay, 5), Text(0), Op(Poll), (Mov, [G(1), I(1)]), (0xd3, []),
                             Op(0xd4, 10, 2, entry, entry), Op(0xd5, -1), (Exit, []), (Mov, [G(2), I(1)]), (Exit, []));
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal(1, played.Vm.Globals[1]);
        Assert.Contains(played.Host.Begun, wait => wait.Wait == SurfaceTextWait.Poll && wait.At >= 40);
        Assert.Equal(90, played.Host.Ended[^1]);
    }

    // ---- the choices ----

    private static (int, Operand[])[] Choices(int count, params (int, Operand[])[] before)
    {
        (int, Operand[])[] start = [Op(Delay, 0), Op(Reset, Layout), .. before];
        int table = Offset([.. start, .. Enumerable.Repeat((AddChoice, new[] { S(0), I(0) }), count), Op(TakeChoice, Layout),
                            (Exit, [])]);
        // Each choice leads to its own three instructions.
        int Length((int, Operand[])[] ops) => ops.Sum(op => 1 + 2 * op.Item2.Length);
        (int, Operand[])[] Target(int n) => [(Mov, [G(1), I(10 + n)]), (Exit, [])];
        return [.. start, .. Enumerable.Range(0, count).Select(n => (AddChoice, new[] { S(n), I(table + n * Length(Target(n))) })),
                Op(TakeChoice, Layout), (Exit, []), .. Enumerable.Range(0, count).SelectMany(Target)];
    }

    // The choices lie one size in from the left, each on a line of its own.
    private static bool Highlighted(Played played, int choice) => played.At(LayoutX + 4, LayoutY + choice * 5) != White;

    [Fact]
    public void TheKeysMoveTheHighlightAndTheConfirmTakesIt()
    {
        var seen = new List<string>();
        void Look(Player _) => seen.Add(string.Concat(Enumerable.Range(0, 3).Select(n => Highlighted(_playing!, n) ? 'x' : '-')));
        Player player = new Player().At(5, Look).Press(10, 4).At(15, Look).Press(20, 2).At(25, Look).Press(30, 2)
            .At(35, Look).Press(40, 2).Press(50, 2).At(55, Look).Press(60, 0).At(65, Look).Press(70, 4);
        Played played = Play(player, ["あ", "い", "う"], Choices(3));
        // Nothing is highlighted at first, and the confirm action then takes nothing.
        Assert.Equal(["---", "---", "x--", "-x-", "--x", "-x-"], seen);
        Assert.Equal((11L, 70L), (played.Vm.Globals[1], played.Host.Now));
        // Level 6 of 16 toward blue, over the white text and over the picture around it.
        Assert.Equal(0, played.Vm.Text.Surface!.ChoiceCount);
        Assert.Equal(-1, played.Vm.Text.Surface.HighlightedChoice);
    }

    [Fact]
    public void TheHighlightIsAPartOfThePictureTowardBlue()
    {
        int seen = 0, around = 0;
        Player player = new Player().Press(10, 0).At(15, _ =>
        {
            seen = _playing!.At(LayoutX + 4, LayoutY);
            around = _playing!.At(LayoutX + 8, LayoutY);
        });
        Played played = Play(player, ["あ　い"], Choices(1));
        int Part(int from, int to) => (from * 10 + to * 6) / 16;
        Assert.InRange((seen >> 16) - Part(0xff, 0), -1, 1);
        Assert.Equal(0xff, seen & 0xff);
        Assert.InRange((around >> 16) - Part(0x10, 0), -1, 1);
        Assert.InRange((around & 0xff) - Part(0x30, 0xff), -1, 1);
        Assert.Equal("text-choice", played.Vm.HaltReason);      // nobody took one
    }

    [Fact]
    public void ThePointerHighlightsTheChoiceUnderItAndTheClickTakesIt()
    {
        var seen = new List<int>();
        void Look(Player _) => seen.Add(_playing!.Vm.Text.Surface!.HighlightedChoice);
        // The cell of the second choice is 4 by 4 pixels at (4, 5) of the layout, its edges included.
        Player player = new Player()
            .At(10, p => p.Vm.UpdatePointer(LayoutX + 8, LayoutY + 9)).At(15, Look)
            .At(20, p => p.Vm.UpdatePointer(LayoutX + 9, LayoutY + 9)).At(25, Look)
            .Click(30, 0).At(35, Look)
            .Press(40, 2).At(45, Look)
            .At(50, p => p.Vm.UpdatePointer(LayoutX + 9, LayoutY + 9)).At(55, Look)     // no move: the key's choice stays
            .At(60, p => p.Vm.UpdatePointer(LayoutX + 4, LayoutY + 5)).At(65, Look)
            .Click(70, 0);
        Played played = Play(player, ["あ", "い", "う"], Choices(3));
        Assert.Equal([1, -1, -1, 0, 0, 1], seen);
        Assert.Equal((11L, 70L), (played.Vm.Globals[1], played.Host.Now));
    }

    [Fact]
    public void ChoicesUnderATextLeaveHalfALine()
    {
        Player player = new Player().Press(10, 0).Press(20, 4);
        Played played = Play(player, ["あ"], Choices(1, before: [Text(0), Op(EndLine, Layout)]));
        Assert.Equal(10, played.Vm.Globals[1]);
        Assert.Equal([Key, White], new[] { played.At(4, 6, 20 + Layout), played.At(4, 7, 20 + Layout) });
    }

    [Fact]
    public void AChoiceEndsTheSkip()
    {
        Player player = new Player().Hold(2).Press(10, 0).Press(20, 4);
        Played played = Play(player, ["あい"], Choices(1, before: [Op(Delay, 5), Text(0)]));
        Assert.Equal(10, played.Vm.Globals[1]);
        Assert.Equal([(SurfaceTextWait.Reveal, 0L, true), (SurfaceTextWait.Choice, 2, true)], played.Host.Begun);
        Assert.False(played.Host.MessageSkip);
    }

    [Fact]
    public void TheTwentyFirstChoiceEndsTheProgram()
    {
        Played played = Play(new Player(), ["あ"], [.. Enumerable.Repeat((AddChoice, new[] { S(0), I(0) }), 21),
                                                   (Mov, [G(1), I(1)])]);
        Assert.Contains("選択肢が多すぎます。\n選択肢は最大20までです。\nDEPTH=0", Assert.Single(played.Host.Diagnostics).Text);
        Assert.False(played.Vm.Globals.ContainsKey(1));
        Assert.Equal(20, played.Vm.Text.Surface!.ChoiceCount);
    }

    [Fact]
    public void TheHandlersOfAChoiceBringItBackWithoutItsHighlight()
    {
        var seen = new List<int>();
        void Look(Player _) => seen.Add(_playing!.Vm.Text.Surface!.HighlightedChoice);
        Player player = new Player().Press(10, 2).At(15, Look).Press(20, 5).Press(30, 5).At(35, Look).Press(40, 4)
            .At(45, Look).Press(50, 2).Press(60, 4);
        // The choice leads to the handlers' own code here: only that it runs matters.
        Played played = Play(player, ["あ"], WithHandlers(Op(Delay, 0), (AddChoice, [S(0), I(0)]), Op(TakeChoice, Layout)));
        Assert.Equal([0, -1, -1], seen);
        Assert.Equal(1, played.Vm.Globals[2]);
        Assert.True(played.Host.Now >= 60);
    }

    // ---- the stretch of time ----

    [Fact]
    public void ASleepCountsFromTheMarkAndMovesIt()
    {
        Played played = Play(new Player(), [], Op(Mark), Op(Sleep, 30), Op(SleepSinceMark, 100), Op(SleepSinceMark, 50),
                             Op(Sleep, 80), Op(SleepSinceMark, 50), Op(SleepSinceMark, 50));
        // 70 of the first 100 are left; 50 more; then 80 passed, so the third does nothing but move the mark.
        Assert.Equal([30L, 70, 50, 80, 50], played.Host.SleptDurations);
    }

    [Fact]
    public void ASequenceStandsStillUnderSkip()
    {
        // Op 0xd5 starts its clock when the skip ends: not even the held key, which ends a sequence, is asked for.
        int entry = Offset(Op(Delay, 5), Text(0), (0xd3, []), Op(0xd4, 100, 2, 0, 0), Op(0xd5, -1), (Exit, []));
        Player player = new Player().Hold(2).Hold(300, down: false);
        Played played = Play(player, ["あい"], Op(Delay, 5), Text(0), (0xd3, []), Op(0xd4, 100, 2, entry, entry),
                             Op(0xd5, -1), (Exit, []), (Add, [G(1), G(1), I(1)]), (0x5, []));
        Assert.Equal("exit", played.Vm.HaltReason);
        Assert.Equal(1, played.Vm.Globals[1]);
        Assert.InRange(played.Host.Now, 400, 420);
    }
}
