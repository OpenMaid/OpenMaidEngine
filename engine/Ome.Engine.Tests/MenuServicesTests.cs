using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// The AGE:IAGEService calls behind AGERC's ﾒｯｾｰｼﾞ menu (docs/engine-re.md, "Native menu bar"): Skip
/// (adv_toggle_skip_mode@0x406c20), Auto (adv_toggle_auto_mode@0x406b70) and read-message Skip (0x406cd0). The
/// frontend queues them; the VM applies them at its next instruction boundary or text-wait service, then runs
/// CALLBACK_SETTING.BIN as AGERC's command handler does.
/// </summary>
public class MenuServicesTests
{
    private const int Probe = 0x200, SkipOut = 0x300, AutoOut = 0x301, ReadSkipBefore = 0x302, ReadSkipAfter = 0x303;
    private const int CallbackRan = 0x311;
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static Operand I(long value) => new(0, value);
    private static Operand G(long address) => new(3, address);

    /// <summary>Runs an action at chosen instruction boundaries or when the text wait starts.</summary>
    private sealed class MenuHost : RecordingWaits
    {
        public VirtualMachine? Vm;
        public readonly Dictionary<int, Action<VirtualMachine>> AtYield = new();
        public Action<VirtualMachine>? AtWait;
        public int EndedWaits;
        private int _yields;

        public override void FrameYield()
        {
            _yields++;
            if (Vm != null && AtYield.TryGetValue(_yields, out var act)) act(Vm);
        }

        public override void WaitForInput(Func<bool> serviceInputCallback)
        {
            if (Vm != null) AtWait?.Invoke(Vm);
            base.WaitForInput(serviceInputCallback);
        }

        public override void EndInputWait() => EndedWaits++;
    }

    private static Script Build(string name, params (int Op, Operand[] Operands)[] body)
    {
        var ops = new List<(int, Operand[])>(body)
        {
            (0x19a, new[] { G(SkipOut) }),
            (0x1b6, new[] { G(AutoOut) }),
            (0x2, Array.Empty<Operand>()),
        };
        return ScriptAssembler.Assemble(Table, name, ops, Array.Empty<string>());
    }

    private static (int, Operand[])[] Probes(int first, int count)
        => Enumerable.Range(first, count).Select(i => (0x1c7, new[] { G(Probe + i) })).ToArray();

    private static MapProvider SettingCallback()
    {
        Script callback = ScriptAssembler.Assemble(Table, "CALLBACK_SETTING", new List<(int, Operand[])>
        {
            (0x55, new[] { G(CallbackRan), I(1) }),
            (0x2, Array.Empty<Operand>()),
        }, Array.Empty<string>());
        return new MapProvider(new Dictionary<long, Script>(),
            new Dictionary<string, Script>(StringComparer.OrdinalIgnoreCase) { ["CALLBACK_SETTING.BIN"] = callback });
    }

    private static (VirtualMachine Vm, MenuHost Host) Start(Script script, SkipAndAutoSettings? settings = null)
    {
        var host = new MenuHost();
        var vm = new VirtualMachine(script, Table, host, new VmOptions(), SettingCallback(),
                                    skipAndAuto: SkipAndAuto.WithSystemClock(settings));
        host.Vm = vm;
        return (vm, host);
    }

    [Fact]
    public void SkipToggleStartsFastForwardClearsAutoAndRunsTheSettingCallback()
    {
        var (vm, host) = Start(Build("MENU_SKIP", [(0x1b7, new[] { I(1) }), .. Probes(0, 6)]));
        host.AtYield[3] = v => v.Shell.RequestMessageSkipToggle();

        vm.Run();

        Assert.Equal(0, vm.Globals.GetValueOrDefault(Probe));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(Probe + 5));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(SkipOut));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(AutoOut));   // set:CoexistMesSkip 0
        Assert.True(host.MessageSkip);
        Assert.Equal(1, vm.Globals.GetValueOrDefault(CallbackRan));
        Assert.True(vm.MenuState.MessageSkip);
        Assert.False(vm.MenuState.AutoMessage);
    }

    [Fact]
    public void Age337CsTogglesLaunchNoSettingCallbackAndTheDialogsOkDoes()
    {
        // Its AGERC.DLL (0x10002890) returns after the service call where 4.15D's launches CALLBACK_SETTING.BIN.
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288");
        long Run(Action<VirtualMachine> command)
        {
            Script callback = ScriptAssembler.Assemble(table, "CALLBACK_SETTING",
                [(0x55, [G(CallbackRan), I(1)]), (0x2, [])], []);
            var body = Enumerable.Range(0, 8).Select(i => (0x55, new[] { G(Probe + i), I(1) })).ToList();
            var host = new MenuHost();
            var vm = new VirtualMachine(
                ScriptAssembler.Assemble(table, "MENU_337C", [.. body, (0x19a, [G(SkipOut)]), (0x2, [])], []), table, host,
                new VmOptions(),
                new MapProvider(new Dictionary<long, Script>(), new Dictionary<string, Script> { ["CALLBACK_SETTING.BIN"] = callback }),
                build: EngineBuilds.Age337C);
            host.Vm = vm;
            host.AtYield[3] = command;
            vm.Run();
            return vm.Globals.GetValueOrDefault(CallbackRan) * 10 + vm.Globals.GetValueOrDefault(SkipOut);
        }

        Assert.Equal(1, Run(vm => vm.Shell.RequestMessageSkipToggle()));
        Assert.Equal(10, Run(vm => vm.Shell.RequestMessageSettings(new MessageSettings(20, 3, 1500, 4000))));
    }

    [Fact]
    public void CoexistMesSkipKeepsAutoOnWithSkip()
    {
        var (vm, host) = Start(Build("MENU_COEXIST", [(0x1b7, new[] { I(1) }), .. Probes(0, 4)]),
                               new SkipAndAutoSettings(CoexistMessageSkip: true));
        host.AtYield[3] = v => v.Shell.RequestMessageSkipToggle();

        vm.Run();

        Assert.Equal(1, vm.Globals.GetValueOrDefault(SkipOut));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(AutoOut));
    }

    [Fact]
    public void SkipToggleWhileTheSkipServiceIsSuspendedWaitsForTheResume()
    {
        // Op 0x19b clears ctx+0x55100: the toggle sets only the persistent Skip until op 0x19c recomputes.
        var (vm, host) = Start(Build("MENU_SUSPENDED",
            [(0x19b, Array.Empty<Operand>()), .. Probes(0, 4), (0x19c, Array.Empty<Operand>()), .. Probes(4, 1)]));
        host.AtYield[3] = v => v.Shell.RequestMessageSkipToggle();

        vm.Run();

        Assert.Equal(0, vm.Globals.GetValueOrDefault(Probe + 3));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(Probe + 4));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(SkipOut));
    }

    [Fact]
    public void SkipToggleOffKeepsFastForwardUntilThePageRecomputesIt()
    {
        // Native clears the persistent flag and ctx+0x13dc but not run-state 0x08000000; op 0xfa recomputes it.
        var (vm, host) = Start(Build("MENU_SKIP_OFF",
            [(0x88, new[] { I(1) }), (0x19c, Array.Empty<Operand>()), .. Probes(0, 4), (0xfa, Array.Empty<Operand>()),
             .. Probes(4, 1)]));
        host.AtYield[3] = v => v.Shell.RequestMessageSkipToggle();

        vm.Run();

        Assert.Equal(1, vm.Globals.GetValueOrDefault(Probe + 3));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(Probe + 4));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(SkipOut));
    }

    [Fact]
    public void AutoToggleAtATextWaitClearsSkipAndEndsTheWait()
    {
        var (vm, host) = Start(Build("MENU_AUTO", (0x88, new[] { I(1) }), (0x72, new[] { I(0) })));
        host.AtWait = v => v.Shell.RequestAutoMessageToggle();

        vm.Run();

        Assert.Equal(1, host.EndedWaits);   // run-state 0x80000000 cleared: the page goes on without input
        Assert.Equal(1, vm.Globals.GetValueOrDefault(AutoOut));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(SkipOut));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(CallbackRan));
    }

    // adv_toggle_auto_mode (4.24J 0x406b70, 3.37C 0x404a80, 3.30D 0x406150) clears the wait's run-state itself, and only
    // the poll marks a page as read.
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void APageThatTheAutoToggleEndsIsNotMarkedAsRead(bool toggles, bool marked)
    {
        // Two messages: the toggle comes at the first one's wait, and the second one's is marked again. The next message's
        // op 0x71 writes the marks.
        Script built = Build("MENU_AUTO_READ", (0x71, new[] { I(0) }), (0x72, new[] { I(0) }), (0x71, new[] { I(0) }),
                             (0x72, new[] { I(0) }), (0x71, new[] { I(0) }));
        var script = new Script
        {
            Name = built.Name, Header = built.Header, Instructions = built.Instructions, IndexByOffset = built.IndexByOffset,
            Strings = built.Strings, BodyDwords = built.BodyDwords,
            ReadMessageOffsets = [built.Instructions[0].Offset, built.Instructions[2].Offset],
        };
        var profile = new Ome.Engine.Persistence.SharedProfile();
        var host = new MenuHost();
        var vm = new VirtualMachine(script, Table, host, new VmOptions(), SettingCallback(), saves: new SavesAndSettings(profile: profile));
        host.Vm = vm;
        host.AtWait = v =>
        {
            if (toggles && host.EndedWaits == 0) v.Shell.RequestAutoMessageToggle();
        };

        vm.Run();

        Assert.Equal(toggles ? 1 : 0, host.EndedWaits);
        Assert.Equal((marked, true), (profile.ReadText.IsMessageRead(script.PackedId, 0),
                                      profile.ReadText.IsMessageRead(script.PackedId, 1)));
    }

    // AGE 3.09H's adv_toggle_auto_mode@0x409800 sets the two fields and nothing else.
    [Fact]
    public void AutoToggleOfABuildThatLeavesTheWait()
    {
        EngineBuild build = EngineBuilds.Age424J with
        {
            AbiId = Table.AbiId, Rules = EngineBuilds.Age424J.Rules with { Auto = new AutoRules(ToggleEndsWait: false) },
        };
        var host = new MenuHost();
        var vm = new VirtualMachine(Build("MENU_AUTO_LEAVES", (0x88, new[] { I(1) }), (0x72, new[] { I(0) })), Table, host,
                                    new VmOptions(), SettingCallback(), build: build);
        host.Vm = vm;
        host.AtWait = v => v.Shell.RequestAutoMessageToggle();

        vm.Run();

        Assert.Equal(0, host.EndedWaits);
        Assert.Equal(1, vm.Globals.GetValueOrDefault(AutoOut));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(SkipOut));
    }

    [Fact]
    public void AutoToggleWithTheSkipServiceSuspendedLeavesTheWait()
    {
        var (vm, host) = Start(Build("MENU_AUTO_SUSPENDED", (0x19b, Array.Empty<Operand>()), (0x72, new[] { I(0) })));
        host.AtWait = v => v.Shell.RequestAutoMessageToggle();

        vm.Run();

        Assert.Equal(0, host.EndedWaits);
        Assert.Equal(1, vm.Globals.GetValueOrDefault(AutoOut));
    }

    [Fact]
    public void AutoToggleTurnsAutoOffWithoutTouchingTheWait()
    {
        var (vm, host) = Start(Build("MENU_AUTO_OFF", (0x1b7, new[] { I(1) }), (0x72, new[] { I(0) })));
        host.AtWait = v => v.Shell.RequestAutoMessageToggle();

        vm.Run();

        Assert.Equal(0, host.EndedWaits);
        Assert.Equal(0, vm.Globals.GetValueOrDefault(AutoOut));
    }

    [Fact]
    public void ReadSkipToggleFlipsTheSetting()
    {
        var (vm, host) = Start(Build("MENU_READ_SKIP",
            [(0x1cb, new[] { G(ReadSkipBefore) }), .. Probes(0, 3), (0x1cb, new[] { G(ReadSkipAfter) })]));
        host.AtYield[2] = v => v.Shell.RequestReadMessageSkipToggle();

        vm.Run();

        Assert.NotEqual(vm.Globals.GetValueOrDefault(ReadSkipBefore), vm.Globals.GetValueOrDefault(ReadSkipAfter));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(CallbackRan));
    }

    private static Script WithMessageAtTheStart(Script source) => new()
    {
        Name = source.Name, Header = source.Header, Instructions = source.Instructions, IndexByOffset = source.IndexByOffset,
        Strings = source.Strings, BodyDwords = source.BodyDwords, ReadMessageOffsets = [0],
    };

    [Theory]
    [InlineData(false, true)]   // 4.15D's and later: the engine looks at the page that waits, which was read
    [InlineData(true, false)]   // 3.21F's: the setting alone, for the next text op
    public void ReadSkipToggleAtAReadPagesWait(bool onlySets, bool skipping)
    {
        EngineRules rules = EngineBuilds.Age424J.Rules;
        EngineBuild build = EngineBuilds.Age424J with
        {
            AbiId = Table.AbiId, Rules = rules with { Shell = rules.Shell with { ReadSkipCommandOnlySets = onlySets } },
        };
        var profile = new Ome.Engine.Persistence.SharedProfile { ReadMessageSkipEnabled = false };
        // One message, at the layout reset, and it was read.
        Script script = WithMessageAtTheStart(Build("MENU_READ_SKIP_AT_WAIT", (0x71, new[] { I(0) }), (0x72, new[] { I(0) }),
                                                    (0x1cb, new[] { G(ReadSkipAfter) })));
        profile.ReadText.Replace(new([new(script.PackedId, new uint[] { 1 })]));
        SkipAndAuto skip = SkipAndAuto.WithSystemClock(null);
        var host = new MenuHost();
        var vm = new VirtualMachine(script, Table, host, new VmOptions(), SettingCallback(), skipAndAuto: skip, build: build,
                                    saves: new SavesAndSettings(profile: profile));
        host.Vm = vm;
        host.AtWait = v => v.Shell.RequestReadMessageSkipToggle();

        vm.Run();

        Assert.Equal((skipping, 1L), (skip.ReadSkipActive, vm.Globals.GetValueOrDefault(ReadSkipAfter)));
        Assert.Equal(onlySets ? 0 : 1, vm.Globals.GetValueOrDefault(CallbackRan));   // 3.32A's, whose other toggles launch it
    }

    [Fact]
    public void ReadSkipStartsFromTheSavedSettingAndTheMenuStateFollowsTheToggle()
    {
        // The frontend seeds the shared profile from SYS4REG.INI's message:ReadTextSkip before the VM starts and
        // writes MenuState.ReadTextSkip back at shutdown (godot/Main.cs), as AGE binds the key and writes it on quit.
        var profile = new Ome.Engine.Persistence.SharedProfile { ReadMessageSkipEnabled = true };
        var host = new MenuHost();
        var vm = new VirtualMachine(Build("MENU_READ_SKIP_SAVED",
                [(0x1cb, new[] { G(ReadSkipBefore) }), .. Probes(0, 3), (0x1cb, new[] { G(ReadSkipAfter) })]),
            Table, host, new VmOptions(), SettingCallback(), saves: new SavesAndSettings(profile: profile));
        host.Vm = vm;
        host.AtYield[2] = v => v.Shell.RequestReadMessageSkipToggle();
        Assert.True(vm.MenuState.ReadTextSkip);

        vm.Run();

        Assert.Equal(1, vm.Globals.GetValueOrDefault(ReadSkipBefore));
        Assert.Equal(0, vm.Globals.GetValueOrDefault(ReadSkipAfter));
        Assert.False(vm.MenuState.ReadTextSkip);
        Assert.False(profile.ReadMessageSkipEnabled);
    }

    [Fact]
    public void WithoutAMenuCommandTheSettingCallbackDoesNotRun()
    {
        var (vm, _) = Start(Build("MENU_NONE", Probes(0, 3)));

        vm.Run();

        Assert.Equal(0, vm.Globals.GetValueOrDefault(CallbackRan));
    }

    [Fact]
    public void MessageSettingsStartAtTheNativesAndTheDialogsOkAppliesThemAtTheNextBoundary()
    {
        // The 設定 dialog reads the four values (VirtualMachine.MessageSettings) and its OK writes them back the way
        // ops 0x1b5, 0x141 and 0x1b9 do, then runs CALLBACK_SETTING.BIN. Ops 0x7f, 0x131 and 0x1b8 read them.
        (int, Operand[])[] Read(int at) =>
        [
            (0x7f, new[] { G(at) }), (0x131, new[] { G(at + 1) }), (0x1b8, new[] { I(0), G(at + 2) }),
            (0x1b8, new[] { I(1), G(at + 3) }),
        ];
        var host = new MenuHost();
        // The speed and the window alpha are the text native's (SYS4REG.INI's defaults without a store: 5 and 8); the
        // Auto delays are the skip and auto native's, which the host seeds from SYS4REG.INI.
        SkipAndAuto skipAndAuto = SkipAndAuto.WithSystemClock();
        skipAndAuto.SetAutoMessageTime(0, 700);
        skipAndAuto.SetAutoMessageTime(1, 2400);
        var vm = new VirtualMachine(Build("MENU_MESSAGE_SETTINGS", [.. Read(0x400), .. Probes(0, 3), .. Read(0x410)]),
                                    Table, host, new VmOptions(), SettingCallback(), skipAndAuto: skipAndAuto);
        host.Vm = vm;
        Assert.Equal(new MessageSettings(5, 8, 700, 2400), vm.MessageSettings);
        host.AtYield[5] = v => v.Shell.RequestMessageSettings(new MessageSettings(20, 3, 1500, 4000));   // after the reads

        vm.Run();

        Assert.Equal([5, 8, 700, 2400], Enumerable.Range(0x400, 4).Select(g => vm.Globals.GetValueOrDefault(g)));
        Assert.Equal([20, 3, 1500, 4000], Enumerable.Range(0x410, 4).Select(g => vm.Globals.GetValueOrDefault(g)));
        Assert.Equal((20, 3, 1500L, 4000L), (vm.Text.MessageGlyphDelayMilliseconds, vm.Text.MessageWindowAlphaSetting,
                                             skipAndAuto.AutoMessageTime0Ms, skipAndAuto.AutoMessageTime1Ms));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(CallbackRan));
    }

    [Fact]
    public void AutoMessageTimeOpcodeWritesTheSettingIntoTheSkipAndAutoNative()
    {
        var (vm, _) = Start(Build("AUTO_TIME_WRITE",
            (0x1b9, new[] { I(0), I(900) }), (0x1b9, new[] { I(1), I(3000) }), (0x1b9, new[] { I(2), I(1) })));

        vm.Run();

        Assert.Equal((900L, 3000L), (vm.SkipAndAuto.AutoMessageTime0Ms, vm.SkipAndAuto.AutoMessageTime1Ms));
        Assert.Equal(new MessageSettings(5, 8, 900, 3000), vm.MessageSettings);   // the text native's defaults
    }

    [Fact]
    public void MessageWindowAlphaOutsideZeroToSixteenIsSkippedWithTheGettersTrace()
    {
        // op_0x141_set_message_window_alpha@0x421f60 writes only an unsigned value below 17; any other value traces
        // the getter's name (GetMesWinA) and leaves the setting as it was.
        var (vm, host) = Start(Build("MESWINA_RANGE",
            (0x141, new[] { I(16) }), (0x141, new[] { I(17) }), (0x141, new[] { I(-1) })));

        vm.Run();

        Assert.Equal(16, vm.Text.MessageWindowAlphaSetting);
        Assert.Equal(2, host.Warnings.Count);
        Assert.All(host.Warnings, w => Assert.Contains("GetMesWinAの引数が不正です．", w));
        Assert.Contains("message window alpha 17 is outside 0..16", host.Warnings[0]);
        Assert.Contains("message window alpha -1 is outside 0..16", host.Warnings[1]);
    }

    [Fact]
    public void StartupSettingReadsCoexistMesSkip()
    {
        Assert.True(Sys4StartupSettings.FromPairs(new[]
            { new KeyValuePair<string, string>("COEXISTMESSKIP", "1") }).CoexistMessageSkip);
        Assert.False(Sys4StartupSettings.Empty.CoexistMessageSkip);
    }
}
