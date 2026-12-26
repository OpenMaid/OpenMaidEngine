using System.Buffers.Binary;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// What AGE 0.87D's boot runs besides its drawing (docs/engine-re.md, "ARCGameEngine 0.87D"): op 0x4, which puts another
/// script in the running one's place, the pointer and the keys (ops 0x7e, 0xfd and 0xff), and the saves that are the six
/// global banks (ops 0x6d and 0xaa to 0xac).
/// </summary>
public sealed class Age087DScriptsKeysAndSavesTests : IDisposable
{
    private const int Exit = 0x2, CallScript = 0x3, GoToScript = 0x4, Mov = 0x55, Add = 0x50, LessThan = 0x5c, Jcc = 0xa0,
                      ExchangeBanks = 0x6d,
                      SetCursorShown = 0x7e, SaveBanks = 0xaa, LoadBanks = 0xab, QueryBanks = 0xac, RestorePlaytime = 0xad,
                      SetActionKey = 0xfd, SetActionCount = 0xfe, Ret = 0x5, Sleep = 0xc8, RegisterCatchUp = 0xce,
                      DispatchCatchUp = 0xcf;
    private const int LocalInt = 9;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087");
    private static readonly NativeSaveBankDimensions Banks = new(16, 1, 4, 5, 1, 1);
    private static readonly NativeSaveIdentity Identity =
        new(NativeSaveMagic.S3SD, 0x44373830, "bunny", 1, 0, BankDimensions: Banks);

    private readonly string _folder = Directory.CreateTempSubdirectory("ome-087d-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static Operand I(long value) => new(0, value);
    private static Operand G(int address) => new(3, address);
    private static Operand L(int address) => new(LocalInt, address);

    private static Script Assemble(string name, params (int, Operand[])[] ops) => ScriptAssembler.Assemble(Table, name, ops, []);

    private sealed class Scripts(params Script[] scripts) : IScriptProvider
    {
        public Script? GetById(long id) => id >= 0 && id < scripts.Length ? scripts[id] : null;
    }

    private sealed class CursorWaits : RecordingWaits, IInputAndWaits
    {
        public List<bool> Shown { get; } = [];
        void IInputAndWaits.SetCursorShown(bool shown) => Shown.Add(shown);
    }

    private sealed class ClockWaits : RecordingWaits
    {
        private long _now;
        public override long InputClockMilliseconds => _now;
        public override void Sleep(long duration)
        {
            base.Sleep(duration);
            _now += duration;
        }
    }

    private static VirtualMachine Run(IScriptProvider provider, Script first, VmOptions? options = null,
                                      SavesAndSettings? saves = null, RecordingWaits? host = null)
    {
        var vm = new VirtualMachine(first, Table, host ?? new RecordingWaits(), options, provider,
                                    build: EngineBuilds.Age087D, saves: saves);
        vm.Run();
        return vm;
    }

    // ---- ops 0xce and 0xcf ----

    [Theory]
    // The field's 30 ms steps on a clock that moves 17 ms at a time: one step at 34, 68, 102 and 136 (30, 60, 90, 120),
    // and at 153 the fifth. Every second one of the 10 ms steps' passes owes two.
    [InlineData(30, 17, 9, 5, 0)]
    [InlineData(10, 17, 9, 9, 6)]
    [InlineData(20, 17, 9, 7, 0)]
    // A pass that took 95 ms runs the two steps it is late by, then the one that draws; the 5 ms are kept.
    [InlineData(30, 95, 1, 1, 2)]
    [InlineData(30, 95, 6, 6, 13)]
    public void ACatchUpKeepsTheTimeItsScriptAsksFor(int interval, int pass, int passes, int drawn, int late)
    {
        Script script = Assemble("FIELDEVD",
            (RegisterCatchUp, [I(interval), I(33), I(41)]),   // 0
            (Sleep, [I(pass)]),                               // 7
            (DispatchCatchUp, []),                            // 10
            (Add, [G(3), G(3), I(1)]),                        // 11
            (LessThan, [L(0), G(3), I(passes)]),              // 18
            (Jcc, [L(0), I(7), I(-1)]),                       // 25
            (Exit, []),                                       // 32
            (Add, [G(1), G(1), I(1)]),                        // 33: on time
            (Ret, []),                                        // 40
            (Add, [G(2), G(2), I(1)]),                        // 41: late
            (Ret, []));
        VirtualMachine vm = Run(new Scripts(script), script, host: new ClockWaits());
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([drawn, late], new[] { 1, 2 }.Select(address => vm.Globals.GetValueOrDefault(address)));
    }

    // ---- op 0x4 ----

    [Fact]
    public void AScriptTakesTheRunningOnesFrameAndItsCallerIsWhereItReturns()
    {
        Script root = Assemble("ROOT", (CallScript, [I(1)]), (Mov, [G(3), I(3)]), (Exit, []));
        Script middle = Assemble("MIDDLE", (Mov, [L(0), I(7)]), (Mov, [G(1), I(1)]), (GoToScript, [I(2)]),
                                 (Mov, [G(4), I(4)]), (Exit, []));
        Script last = Assemble("LAST", (Mov, [G(2), L(0)]), (Mov, [G(5), I(5)]), (Exit, []));
        VirtualMachine vm = Run(new Scripts(root, middle, last), root);
        Assert.Equal("exit", vm.HaltReason);
        // Nothing after op 0x4 runs, the new script's locals are its own, and the root goes on after its call.
        Assert.Equal([1, 0, 3, 5], new[] { 1, 2, 3, 5 }.Select(address => vm.Globals[address]));
        Assert.False(vm.Globals.ContainsKey(4));
    }

    [Fact]
    public void ScriptsFollowOneAnotherPastTheFortyFramesACallAllows()
    {
        // TITLE and the scenes go from one to the next for a whole game; op 0x3 would run out of frames.
        const int Rounds = 500;
        Script root = Assemble("ROOT", (CallScript, [I(1)]), (Mov, [G(2), I(1)]), (Exit, []));
        Script again = ScriptAssembler.Assemble(Table, "AGAIN",
        [
            (Add, [G(1), G(1), I(1)]),
            (LessThan, [G(3), G(1), I(Rounds)]),
            (Jcc, [G(3), I(-1), I(24)]),                        // on to op 0x4 while it is less, past it at the end
            (GoToScript, [I(1)]),
            (Exit, []),
        ], []);
        VirtualMachine vm = Run(new Scripts(root, again), root);
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((Rounds, 1L), (vm.Globals[1], vm.Globals[2]));
    }

    [Fact]
    public void AScriptThatIsNotThereStopsTheRunAndARunWithoutScriptsEndsTheFrame()
    {
        Script root = Assemble("ROOT", (GoToScript, [I(9)]), (Exit, []));
        var host = new RecordingWaits();
        Assert.Equal("script-error: ファイル番号 9 は不正な値です．", Run(new Scripts(root), root, host: host).HaltReason);
        Assert.Single(host.Diagnostics);

        var vm = new VirtualMachine(root, Table, new RecordingWaits(), build: EngineBuilds.Age087D);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
    }

    // ---- the pointer and the keys ----

    [Fact]
    public void Op0x7eShowsAndHidesThePointer()
    {
        var host = new CursorWaits();
        Script root = Assemble("ROOT", (SetCursorShown, [I(0)]), (SetCursorShown, [I(5)]), (Exit, []));
        Assert.Equal("exit", Run(new Scripts(root), root, host: host).HaltReason);
        Assert.Equal([false, true], host.Shown);
    }

    [Fact]
    public void AnActionHasOneKeyAndThePollSeesNoMouse()
    {
        Script root = Assemble("ROOT", (SetActionCount, [I(8)]),
            (SetActionKey, [I(4), I(0x2c)]), (SetActionKey, [I(5), I(0x2d)]), (SetActionKey, [I(7), I(0x2c)]), (Exit, []));
        InputBindings input = Run(new Scripts(root), root).InputBindings;
        const int Enter = 0x0d, Z = 0x5a, X = 0x58, Up = 0x26;
        void Held(int mask, params int[] keys)
        {
            foreach (int key in keys) input.UpdateKeyboardVirtualKey(key, true);
            Assert.Equal(mask, input.PollActionMask());
            foreach (int key in keys) input.UpdateKeyboardVirtualKey(key, false);
        }
        Held(1, Up);                    // the constructor's keys stay where op 0xfd put none
        Held(1 << 4 | 1 << 7, Z);       // two actions can have one key, unlike SYS4's key per virtual key
        Held(1 << 5, X);
        Held(0, Enter);                 // action 4's key before
        input.UpdateMouseButton(0, true);
        Held(0);
        Assert.Equal(4, input.KeyboardAction(Z));
        Assert.Equal(-1, input.KeyboardAction(Enter));
    }

    [Fact]
    public void ASys4ActionsNewKeyLeavesTheOldOneWithoutAnAction()
    {
        var input = new InputBindings(EngineBuilds.Age424J.Rules.Input);
        Assert.Equal(4, input.KeyboardAction(0x0d));
        Assert.True(input.SetActionKey(4, 0x2c));
        Assert.Equal((-1, 4), (input.KeyboardAction(0x0d), input.KeyboardAction(0x5a)));
        Assert.False(input.SetActionKey(32, 0x2c));
        Assert.False(input.SetActionKey(-1, 0x2c));
    }

    [Fact]
    public void AnActionPastTheLastIsAScriptError()
    {
        var host = new RecordingWaits();
        Script root = Assemble("ROOT", (SetActionKey, [I(32), I(0x2c)]), (Exit, []));
        Run(new Scripts(root), root, host: host);
        Assert.Contains("SetKey", Assert.Single(host.Diagnostics).Text);
    }

    /// <summary>A clock that runs with the waits, and something that happens during one of them.</summary>
    private sealed class SequenceWaits(int atWait, Action<VirtualMachine> happens) : RecordingWaits
    {
        private long _now;
        public VirtualMachine? Vm;
        public override long InputClockMilliseconds => _now;

        public override void WaitForTimedCallbackDeadline(long duration)
        {
            if (TimedCallbackWaitDurations.Count == atWait) happens(Vm!);
            TimedCallbackWaitDurations.Add(duration);
            _now += duration;
        }
    }

    // OP.BIN, the opening: a sequence of entries up to 3.5 s apart, which any key ends.
    private static (VirtualMachine Vm, SequenceWaits Host) RunSequence(int atWait, Action<VirtualMachine> happens,
                                                                      Action<VirtualMachine>? before = null)
    {
        Script script = Assemble("OP",
            (0xd3, []),                                         // 0
            (0xd4, [I(1000), I(3), I(14), I(14)]),              // 1: two entries and the sentinel
            (0xd5, [I(22)]),                                    // 10
            (Exit, []),                                         // 13
            (Add, [G(1), G(1), I(1)]), (0x5, []),               // 14: an entry
            (Mov, [G(2), I(1)]), (Exit, []));                   // 22: the abort target
        var host = new SequenceWaits(atWait, happens);
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age087D);
        host.Vm = vm;
        before?.Invoke(vm);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return (vm, host);
    }

    [Fact]
    public void AHeldKeyEndsATimedSequenceAtOnceAndLeavesThePresses()
    {
        var (vm, host) = RunSequence(5, vm => vm.InputBindings.UpdateKeyboardVirtualKey(0x26, true),
                                     before: vm => vm.HoldTriggers(1 << 4));
        Assert.Equal(1, vm.Globals[2]);
        Assert.False(vm.Globals.ContainsKey(1));
        Assert.Equal(6, host.TimedCallbackWaitDurations.Count);
        // It neither drops the presses that wait as it starts, as SYS4's does, nor takes one as a trigger.
        Assert.Equal(1 << 4, vm.HeldTriggers);
    }

    [Fact]
    public void AKeyHeldFromBeforeEndsATimedSequenceBeforeItsFirstWait()
    {
        var (vm, host) = RunSequence(-1, _ => { },
                                     before: vm => vm.InputBindings.UpdateKeyboardVirtualKey(0x26, true));
        Assert.Equal(1, vm.Globals[2]);
        Assert.Empty(host.TimedCallbackWaitDurations);
    }

    [Fact]
    public void ALeftClickDuringATimedSequenceEndsIt()
    {
        // The button is up again before the next poll: the window procedure kept the click.
        var (vm, host) = RunSequence(5, vm => { Click(vm, 0, true); Click(vm, 0, false); });
        Assert.Equal(1, vm.Globals[2]);
        Assert.False(vm.Globals.ContainsKey(1));
        Assert.Equal(6, host.TimedCallbackWaitDurations.Count);
        Assert.Equal(0, vm.HeldTriggers);       // and the sequence used it up
        Click(vm, 0, true);                     // the next one finds nothing that waits for it
        Assert.Equal(0, vm.HeldTriggers);
    }

    [Theory]
    [InlineData(0)]      // held from before the sequence
    [InlineData(1)]      // the right button, during it
    public void AnotherMouseButtonOrAnEarlierClickDoesNotEndATimedSequence(int button)
    {
        var (vm, _) = button == 0
            ? RunSequence(-1, _ => { }, before: vm => Click(vm, 0, true))
            : RunSequence(5, vm => Click(vm, 1, true));
        Assert.Equal(2, vm.Globals[1]);
        Assert.False(vm.Globals.ContainsKey(2));
        Click(vm, 0, true);                     // it ran to its end, so a click now is nobody's
        Assert.Equal(0, vm.HeldTriggers);
    }

    // Through the input service, which routes at once without an engine thread.
    private static void Click(VirtualMachine vm, int button, bool pressed)
    {
        using var locator = new PageLocatorState("OP", null);
        InputAndWaits input = HeadlessNativesTests.Waits(locator, new FrameClock());
        input.RouteInputTo(vm);
        input.MouseButton(button, pressed, 10, 20);
    }

    // ---- the saves ----

    private SavesAndSettings Saves(string? folder = null)
        => Saves(new DirectoryNativeDatStore(folder ?? _folder, Identity));

    private static SavesAndSettings Saves(INativeDatStore store)
        => new(store: store,
               saveFileNames: id => id switch { 42 => "SAVEX.DAT", 43 => "SAVE00.DAT", 44 => "../OUT.DAT", _ => null });

    [Fact]
    public void TheSharedSaveIsReadIntoTheSecondBanksBesideAGameInProgress()
    {
        // As TITLE.BIN does it: exchange, load the shared save, take its cells into locals, write it back, exchange.
        Script write = Assemble("WRITE", (Mov, [G(5), I(55)]), (Mov, [G(6), I(-66)]), (SaveBanks, [G(1), I(42)]), (Exit, []));
        VirtualMachine vm = Run(new Scripts(write), write, saves: Saves());
        Assert.Equal(0, vm.Globals[1]);
        Assert.True(File.Exists(Path.Combine(_folder, "SAVEX.DAT")));

        Script read = Assemble("READ",
            (Mov, [G(5), I(1)]), (Mov, [G(1), I(9)]),
            (ExchangeBanks, []),
            (Mov, [G(7), I(77)]),                                 // the second set begins empty, and the load replaces it
            (LoadBanks, [G(2), I(42)]),
            (Mov, [L(0), G(5)]), (Mov, [L(1), G(6)]), (Mov, [L(2), G(7)]), (Mov, [L(3), G(2)]),
            (Add, [G(5), G(5), I(1)]), (SaveBanks, [G(1), I(42)]),
            (ExchangeBanks, []),
            (Mov, [G(10), L(0)]), (Mov, [G(11), L(1)]), (Mov, [G(12), L(2)]), (Mov, [G(13), L(3)]), (Exit, []));
        vm = Run(new Scripts(read), read, saves: Saves());
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([1, 9], new[] { vm.Globals[5], vm.Globals[1] });       // the game's own banks came back
        Assert.Equal([55, -66, 0, 0], Enumerable.Range(10, 4).Select(address => vm.Globals[address]));

        Script again = Assemble("AGAIN", (LoadBanks, [G(2), I(42)]), (Exit, []));
        Assert.Equal(56, Run(new Scripts(again), again, saves: Saves()).Globals[5]);
    }

    [Fact]
    public void ASavesResultSaysWhatStoppedIt()
    {
        long Result(int op, int file, SavesAndSettings saves)
        {
            Operand[] operands = op == QueryBanks
                ? [G(1), I(file), .. Enumerable.Range(2, 7).Select(G)] : [G(1), I(file)];
            Script script = Assemble("ONE", (Mov, [G(5), I(5)]), (op, operands), (Exit, []));
            VirtualMachine vm = Run(new Scripts(script), script, saves: saves);
            Assert.Equal("exit", vm.HaltReason);
            if (vm.Globals[1] != 0) Assert.Equal(5, vm.Globals[5]);     // a refused load leaves the banks alone
            return vm.Globals[1];
        }

        foreach (int op in new[] { LoadBanks, QueryBanks })
        {
            Assert.Equal(1, Result(op, 43, Saves()));                   // no such file
            Assert.Equal(1, Result(op, 7, Saves()));                    // no such record
            Assert.Equal(1, Result(op, 44, Saves()));                   // a name that leaves the folder
            Assert.Equal(1, Result(op, 42, new SavesAndSettings()));    // a run without saves
        }
        Assert.Equal(1, Result(SaveBanks, 44, Saves()));
        Assert.Equal(1, Result(SaveBanks, 42, new SavesAndSettings()));
        Assert.Empty(Directory.EnumerateFiles(_folder));

        // Another game's save, and one that is cut short.
        string other = Path.Combine(_folder, "other");
        var store = new DirectoryNativeDatStore(other, Identity with { GameId = "other" });
        store.SaveNamed("SAVEX.DAT", new byte[(6 + 28) * 4], NativeSystemTime.FromLocalDateTime(DateTime.Now), 0);
        Assert.Equal(6, Result(LoadBanks, 42, Saves(other)));
        Assert.Equal(2, Result(QueryBanks, 42, Saves(other)));
        Assert.Equal(0, Result(SaveBanks, 42, Saves()));
        string save = Path.Combine(_folder, "SAVEX.DAT");
        File.WriteAllBytes(save, File.ReadAllBytes(save)[..^8]);
        Assert.Equal(6, Result(LoadBanks, 42, Saves()));
        Assert.Equal(0, Result(QueryBanks, 42, Saves()));               // the header is whole
    }

    [Fact]
    public void ASavesHeaderGivesItsTimeAndItsPlaytime()
    {
        new DirectoryNativeDatStore(_folder, Identity).SaveNamed(
            "SAVE00.DAT", NativeBanksSaveCodec.Encode(Whole()), new NativeSystemTime(2000, 12, 4, 21, 13, 5, 59, 0), 3661);
        Script query = Assemble("QUERY", (QueryBanks, [G(1), I(43), .. Enumerable.Range(2, 7).Select(G)]), (Exit, []));
        VirtualMachine vm = Run(new Scripts(query), query, saves: Saves());
        Assert.Equal([0, 2000, 12, 21, 13, 5, 59, 3661], Enumerable.Range(1, 8).Select(address => vm.Globals[address]));

        // The playtime a load leaves waiting is op 0xad's to take.
        var saves = Saves();
        Script load = Assemble("LOAD", (LoadBanks, [G(1), I(43)]), (Exit, []));
        Run(new Scripts(load), load, saves: saves);
        Assert.True(saves.AccumulatedPlaySeconds < 60);
        Script restore = Assemble("RESTORE", (LoadBanks, [G(1), I(43)]), (RestorePlaytime, []), (Exit, []));
        saves = Saves();
        Run(new Scripts(restore), restore, saves: saves);
        Assert.InRange(saves.AccumulatedPlaySeconds, 3661u, 3700u);
    }

    /// <summary>A save a mod stack is compared for is the one the game goes on from: the one op 0xab read last, once, when op
    /// 0xad commits it. A menu reads others only to show them.</summary>
    [Fact]
    public void TheStoreHearsOfASaveWhenTheGameGoesOnFromIt()
    {
        var taken = new List<string>();
        SavesAndSettings Stamped() => Saves(new SidecarNativeDatStore(new DirectoryNativeDatStore(_folder, Identity), _folder,
            ".mods.toml", "stack", (save, _) => taken.Add(save), "SAVEX.DAT"));
        Script save = Assemble("SAVE", (SaveBanks, [G(1), I(42)]), (SaveBanks, [G(1), I(43)]), (Exit, []));
        Run(new Scripts(save), save, saves: Stamped());

        Script menu = Assemble("MENU", (LoadBanks, [G(1), I(43)]), (LoadBanks, [G(1), I(42)]), (RestorePlaytime, []), (Exit, []));
        Run(new Scripts(menu), menu, saves: Stamped());
        Assert.Empty(taken);                                             // the shared save last
        Script load = Assemble("LOAD", (LoadBanks, [G(1), I(42)]), (LoadBanks, [G(1), I(43)]), (RestorePlaytime, []),
                               (RestorePlaytime, []), (Exit, []));
        Run(new Scripts(load), load, saves: Stamped());
        Assert.Equal(["SAVE00.DAT"], taken);
    }

    private static NativeBanks Whole() => new(
        Enumerable.Range(0, 16).Select(i => i * -3).ToArray(), [BitConverter.SingleToInt32Bits(1.5f)],
        ["あいう", "", "xy", ""], [0, 3, 15, 0, 1], [0], [0]);

    [Fact]
    public void ThePayloadIsSixCountsAndTheBanksAsTheyLieInMemory()
    {
        byte[] payload = NativeBanksSaveCodec.Encode(Whole());
        Assert.Equal((6 + 28) * 4, payload.Length);
        int[] dwords = Enumerable.Range(0, payload.Length / 4)
            .Select(i => BinaryPrimitives.ReadInt32LittleEndian(payload.AsSpan(i * 4))).ToArray();
        Assert.Equal([16, 1, 4, 5, 1, 1], dwords[..6]);
        Assert.Equal(Enumerable.Range(0, 16).Select(i => i * -3), dwords[6..22]);
        Assert.Equal(0x3fc00000, dwords[22]);
        // String 0 runs over the cell after its own: six bytes and a NUL, then string 2 at the third dword.
        Assert.Equal([0x82, 0xa0, 0x82, 0xa2, 0x82, 0xa4, 0, 0, (byte)'x', (byte)'y', 0, 0], payload[92..104]);
        Assert.Equal([0, 3, 15, 0, 1], dwords[27..32]);

        NativeBanks read = NativeBanksSaveCodec.Decode(payload, Banks);
        Assert.Equal(Whole().Integers, read.Integers);
        Assert.Equal(Whole().Floats, read.Floats);
        Assert.Equal(["あいう", "", "xy", ""], read.Strings);
        Assert.Equal(Whole().Pointers, read.Pointers);

        BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(4), 2);
        Assert.Throws<InvalidDataException>(() => NativeBanksSaveCodec.Decode(payload, Banks));
        Assert.Throws<InvalidDataException>(() => NativeBanksSaveCodec.Decode(payload.AsSpan(0, 40), Banks));
    }

    [Fact]
    public void APointerNativeWroteAsAnAddressIsNotTaken()
    {
        var memory = new ScriptMemory();
        memory.ReadBanks(Whole() with { Pointers = [0x1a2b3c, 3, 16, -5, 15] });
        Assert.Equal([0, 3, 0, 0, 15], memory.WriteBanks(Banks).Pointers);
        Assert.Equal(["あいう", "", "xy", ""], memory.WriteBanks(Banks).Strings);
    }

    [Fact]
    public void ABuildWhoseSavesHoldTheSceneHasNoneOfThem()
    {
        // No SYS4 game's scripts run them, so its opcode table has none; the build refuses them by itself too.
        OpcodeTable sys4 = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422");
        foreach (int op in new[] { ExchangeBanks, SaveBanks, LoadBanks, QueryBanks })
        {
            Assert.False(sys4.TryGetDefinition(op, out _));
            Assert.True(Table.TryGetDefinition(op, out OpcodeDefinition def));
            Script script = Assemble("SYS4", (op, Enumerable.Range(1, def.Argc).Select(G).ToArray()), (Exit, []));
            var vm = new VirtualMachine(script, Table, new RecordingWaits(), build: EngineBuilds.Age424J with { AbiId = Table.AbiId });
            vm.Run();
            Assert.StartsWith("unsupported", vm.HaltReason);
        }
    }
}
