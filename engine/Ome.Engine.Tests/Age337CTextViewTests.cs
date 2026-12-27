using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// The text view (docs/engine-re.md, "The text view of 3.37C"): at a text wait the Left and Right keys, or a control's op
/// 0x84, page through the messages shown before, and CALLBACK_TEXT draws the one that ops 0x83 names. The scene here
/// shows three messages and is on the third; the callback notes what it was asked for.
/// </summary>
public class Age337CTextViewTests
{
    private const int Exit = 0x2, Return = 0x5, Add = 0x50, Show = 0x6e, Define = 0x70, Reset = 0x71, Wait = 0x72,
                      Redraw = 0x82, Voice = 0xc4, Query = 0x83, Step = 0x84, Hotspot = 0x90, ArmHotspots = 0x94;
    private const int Click = 1 << 4, Newer = 1 << 1, Older = 1 << 3;
    private const int Direction = 100, Layout = 101, Record = 102, Runs = 103, OlderDone = 110, NewerDone = 111, Entered = 112;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288");

    private static Operand I(long value) => new(0, value);
    private static Operand G(long address) => new(3, address);
    private static (int, Operand[]) Op(int op, params Operand[] operands) => (op, operands);
    private static (int, Operand[]) Count(long address) => (Add, [G(address), G(address), I(1)]);
    private static int Length(IEnumerable<(int, Operand[])> ops) => ops.Sum(op => 1 + 2 * op.Item2.Length);

    private sealed class Scripts(params Script[] scripts) : IScriptProvider
    {
        public Script? GetById(long id) => null;
        public Script? GetByName(string name) => scripts.FirstOrDefault(script => script.Name == name);
    }

    private static readonly Script Callback = ScriptAssembler.Assemble(Table, "CALLBACK_TEXT.BIN",
        [Op(Query, G(Direction), G(Layout), G(Record)), Count(Runs), (Exit, [])], []);

    private sealed class Player : RecordingWaits
    {
        public VirtualMachine Vm = null!;
        public readonly AdvTextHistory History = new();
        public Action<Player, Action>? AtThirdPage;   // with the wait's service, run until nothing is ready
        public readonly Queue<Action<Player>> InView = [];
        public readonly List<string> Seen = [];

        public Player Do(Action<Player, Action> atThirdPage)
        {
            AtThirdPage = atThirdPage;
            return this;
        }

        private long Cell(int address) => Vm.Globals.GetValueOrDefault(address);

        /// <summary>What the callback was asked to draw last: the direction and the message.</summary>
        public string Viewed => $"{Cell(Direction)} {History.Records[(int)Cell(Record)].Text}";
        public (long Older, long Newer) Done => (Cell(OlderDone), Cell(NewerDone));
        public long CallbackRuns => Cell(Runs);

        public override void WaitForInput(Func<bool> serviceInputCallback)
        {
            if (++Waits == 3) AtThirdPage?.Invoke(this, () => { while (serviceInputCallback()) { } });
        }

        public override void WaitForServiceTrigger(Func<bool> triggered)
        {
            Assert.False(Vm.IsAdvTextWaitPolling);
            Seen.Add(Viewed);
            if (!InView.TryDequeue(out Action<Player>? act)) return;
            act(this);
            Assert.True(triggered());
        }
    }

    private static Player Play(Player player, bool redrawOnKey = true, Script? callback = null, AudioRig? sound = null)
    {
        (int, Operand[]) Text(int text) => (Show, [I(1), new Operand(2, text)]);
        (int, Operand[])[] Voices(params int[] ids) => sound == null ? [] : [.. ids.Select(id => Op(Voice, I(id)))];
        List<(int, Operand[])> page =
        [
            Op(Define, I(1), I(300), I(60), I(0), I(0)),
            Op(Reset, I(1)), .. Voices(5, 6), Text(0), Op(Wait, I(1)),
            Op(Reset, I(1)), .. Voices(7), Text(1), Op(Wait, I(1)),
            Op(Reset, I(1)), Text(2),
        ];
        (int, Operand[])[] Controls(int older, int newer, int entered) =>
        [
            Op(Hotspot, I(10), I(10), I(5), I(5), I(-1), I(-1), I(older)),
            Op(Hotspot, I(20), I(10), I(5), I(5), I(entered), I(-1), I(newer)),
            Op(ArmHotspots), Op(Wait, I(1)), (Exit, []),
        ];
        (int, Operand[])[] olderControl = [Op(Step, I(-1)), Count(OlderDone), (Return, [])];
        (int, Operand[])[] newerControl = [Op(Step, I(1)), Count(NewerDone), (Return, [])];
        int first = Length(page) + Length(Controls(0, 0, 0));
        int second = first + Length(olderControl), third = second + Length(newerControl);
        Script script = ScriptAssembler.Assemble(Table, "SCENE.BIN",
            [.. page, .. Controls(first, second, third), .. olderControl, .. newerControl, Count(Entered), (Return, [])],
            ["one", "two", "three"]);
        player.Vm = new VirtualMachine(script, Table, player, new VmOptions(RedrawTextOnKey: redrawOnKey),
                                       new Scripts(script, callback ?? Callback), textHistory: player.History,
                                       skipAndAuto: sound?.Skip, audio: sound?.Audio, tick: sound?.Tick,
                                       build: EngineBuilds.Age337C);
        player.Vm.Run();
        Assert.Equal("exit", player.Vm.HaltReason);
        Assert.Empty(player.InView);
        return player;
    }

    private static void At(Player player, int x) => player.Vm.UpdatePointer(x, 12);

    private static Action<Player> ClickAt(int x) => player =>
    {
        At(player, x);
        player.Vm.HoldTriggers(Click);
    };

    private static Action<Player> Press(int action) => player => player.Vm.HoldTriggers(action);

    [Fact]
    public void TheKeysPageBackAndForwardAndTheNewestMessageEndsTheView()
    {
        var player = new Player();
        foreach (int action in new[] { Older, Older, Newer, Newer }) player.InView.Enqueue(Press(action));
        Play(player.Do((it, serve) =>
        {
            Assert.True(it.Vm.TryRequestTextView(Older));
            serve();
            Assert.True(it.Vm.IsAdvTextWaitPolling);
        }));
        // The second step back finds the first message; the third stays there.
        Assert.Equal(["-1 two", "-1 one", "-1 one", "1 two"], player.Seen);
        Assert.Equal("0 three", player.Viewed);
        Assert.Equal(5, player.CallbackRuns);
    }

    [Fact]
    public void AMessageShownAgainIsHeardAgainOneVoiceAfterAnother()
    {
        // The two games' callback: flags 0xa for a message from before, 9 for the newest one. Flag 8 is the voices'.
        Script callback = ScriptAssembler.Assemble(Table, "CALLBACK_TEXT.BIN",
            [Op(Query, G(Direction), G(Layout), G(Record)), Count(Runs),
             Op(Redraw, G(Layout), G(Record), I(0xa), I(0xa0a07f), I(0xa0a07f)), (Exit, [])], []);
        var sound = new AudioRig();
        List<string> heard = [];
        void Turn(Player player, int action, bool voiceEnds = false)
        {
            if (voiceEnds)
            {
                sound.Device.End(ClassicChannels.Voice);
                sound.Advance(0);
            }
            player.Vm.HoldTriggers(action);
        }
        void Heard() => heard.Add(string.Join(' ', sound.Device.Voices.Select(voice => voice.Id)));

        var player = new Player();
        player.InView.Enqueue(it => { Heard(); Turn(it, Older); });                    // two, with 7
        player.InView.Enqueue(it => { Heard(); Turn(it, 1 << 5); });                   // one: 5 plays and 6 waits
        player.InView.Enqueue(it => { Heard(); Turn(it, 1 << 5, voiceEnds: true); });
        player.InView.Enqueue(it => { Heard(); Turn(it, Older, voiceEnds: true); });   // stays on the first message
        player.InView.Enqueue(it => { Heard(); Turn(it, Newer); });                    // 6 is dropped
        player.InView.Enqueue(it => { Heard(); Turn(it, Newer, voiceEnds: true); });
        Play(player.Do((it, serve) =>
        {
            it.Vm.TryRequestTextView(Older);
            serve();
        }), callback: callback, sound: sound);
        Heard();

        Assert.Equal(["5 6 7 7", "5 6 7 7 5", "5 6 7 7 5", "5 6 7 7 5 6", "5 6 7 7 5 6 5", "5 6 7 7 5 6 5 7",
                      "5 6 7 7 5 6 5 7"], heard);
        Assert.Equal("0 three", player.Viewed);
    }

    [Fact]
    public void AClickOutsideTheControlsEndsTheViewOnTheNewestMessage()
    {
        var player = new Player();
        player.InView.Enqueue(Press(Older));
        player.InView.Enqueue(ClickAt(100));
        Play(player.Do((it, serve) =>
        {
            it.Vm.TryRequestTextView(Older);
            serve();
        }));
        Assert.Equal(["-1 two", "-1 one"], player.Seen);
        Assert.Equal("0 three", player.Viewed);
    }

    [Fact]
    public void NothingIsNewerThanTheNewestMessage()
    {
        Player player = Play(new Player().Do((it, serve) =>
        {
            Assert.True(it.Vm.TryRequestTextView(Newer));
            serve();
        }));
        Assert.Empty(player.Seen);
        Assert.Equal(0, player.CallbackRuns);
    }

    [Fact]
    public void TheKeysNeedTheSettingAndAnIndicatorThatTurns()
    {
        Play(new Player().Do((it, _) => Assert.False(it.Vm.TryRequestTextView(Older))), redrawOnKey: false);
        Player player = Play(new Player().Do((it, serve) =>
        {
            Assert.False(it.Vm.TryRequestTextView(Click));
            it.Vm.Text.SetAdvWaitIndicatorEnabled(false);
            Assert.True(it.Vm.TryRequestTextView(Older));
            serve();
        }));
        Assert.Equal(0, player.CallbackRuns);
    }

    [Fact]
    public void AControlsOpWaitsUntilTheViewIsOverAndTheOnesInsideOnlyMoveIt()
    {
        var player = new Player();
        var done = new List<(long, long)>();
        Action<Player> Noted(Action<Player> act) => it =>
        {
            done.Add(it.Done);
            act(it);
        };
        foreach (int x in new[] { 11, 11, 21, 21 }) player.InView.Enqueue(Noted(ClickAt(x)));
        Play(player.Do((it, serve) =>
        {
            At(it, 11);
            serve();
            Assert.True(it.Vm.TryActivatePointer(11, 12));
            serve();
            done.Add(it.Done);
        }));
        Assert.Equal(["-1 two", "-1 one", "-1 one", "1 two"], player.Seen);
        Assert.Equal("0 three", player.Viewed);
        // The first control's callback goes on only when the view is over, after the four inside it.
        Assert.Equal([(0, 0), (1, 0), (2, 0), (2, 1), (3, 2)], done);
    }

    [Fact]
    public void AControlUnderThePointerIsEnteredInTheView()
    {
        var player = new Player();
        player.InView.Enqueue(it => At(it, 21));
        player.InView.Enqueue(ClickAt(100));
        Play(player.Do((it, serve) =>
        {
            it.Vm.TryRequestTextView(Older);
            serve();
            Assert.Equal(1, it.Vm.Globals.GetValueOrDefault(Entered));
        }));
        Assert.Equal(["-1 two", "-1 two"], player.Seen);
    }

    [Fact]
    public void ForwardWithNoMessageViewedDoesNothingAndZeroNeverEnds()
    {
        Player player = Play(new Player().Do((it, serve) =>
        {
            At(it, 21);
            serve();
            it.Vm.TryActivatePointer(21, 12);
            serve();
        }));
        Assert.Equal((0, 1), player.Done);
        Assert.Equal(0, player.CallbackRuns);

        Script script = ScriptAssembler.Assemble(Table, "ZERO.BIN", [Op(Step, I(0)), (Exit, [])], []);
        var vm = new VirtualMachine(script, Table, new RecordingWaits(), build: EngineBuilds.Age337C);
        vm.Run();
        Assert.StartsWith("text-view: ZERO.BIN", vm.HaltReason);
    }

    [Fact]
    public void AStepPassesFilteredBoundariesAndThoseWithoutAMessage()
    {
        AdvTextHistoryRecord Text(string text, AdvTextHistoryRecordFlags flags = AdvTextHistoryRecordFlags.GroupStart)
            => new(AdvTextHistoryRecordKind.Text, flags, default!, AdvTextStyle.Default, text, 0, 0, -1);
        var history = new AdvTextHistory();
        history.RestorePersistenceSnapshot(
            [new(1, 0), new(1, 1), new(1, 1), new(1, 2), new(1, 3), new(1, 4), new(1, 4)],
            [Text("a"), Text("b"), Text("c", AdvTextHistoryRecordFlags.GroupStart | AdvTextHistoryRecordFlags.NavigationFiltered),
             Text("d")]);
        int Viewed() => history.TryGetCurrentRedrawEntry(out AdvTextHistoryEntry entry) ? entry.FirstRecordIndex : -1;
        List<(bool, int)> steps = [];
        foreach (int direction in new[] { -1, -1, -1, -1, 1, 1, 1, 1 }) steps.Add((history.StepView(direction), Viewed()));
        Assert.Equal([(true, 3), (true, 1), (true, 0), (false, 0), (true, 1), (true, 3), (false, 4), (false, 4)], steps);
        history.StepView(-1);
        history.ViewNewest();
        Assert.Equal(4, Viewed());
    }

    [Fact]
    public void ADirectionOfTheStickTriggersOnceForEachTimeItIsEntered()
    {
        var bindings = new InputBindings();
        int Move(double x, double y)
        {
            bindings.UpdateJoystickAxes(x, y);
            return bindings.TakeJoystickDirectionTriggers();
        }
        Assert.Equal([Older, 0, 1 << 0, 0, Newer], new[] { Move(-1, 0), Move(-0.9, 0), Move(-1, -1), Move(0, 0), Move(1, 0) });
    }
}
