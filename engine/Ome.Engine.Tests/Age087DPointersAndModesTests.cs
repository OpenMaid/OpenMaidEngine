using System.Text;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// AGE 0.87D's comparisons of two cells' addresses (ops 0x66 to 0x6b), the global pointers its scripts bind to their own
/// locals, and the modes of the sound effects and the music (ops 0xbb to 0xbe) with the settings that hold them
/// (docs/engine-re.md, "ARCGameEngine 0.87D").
/// </summary>
public sealed class Age087DPointersAndModesTests : IDisposable
{
    private const int Exit = 0x2, CallScript = 0x3, Mov = 0x55, Add = 0x50, Lookup = 0x61, TakeAddress = 0x63, Jcc = 0xa0,
                      Equal = 0x66, NotEqual = 0x67, Before = 0x68, BeforeOrEqual = 0x69, After = 0x6a, AfterOrEqual = 0x6b,
                      ExchangeBanks = 0x6d, SetSoundMode = 0xbb, SetMusicMode = 0xbc, GetSoundMode = 0xbd,
                      GetMusicMode = 0xbe, LoadSound = 0xb4, StartSound = 0xb5, PlayMusicOnce = 0xb9,
                      GetDelay = 0x7f;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087");
    private static readonly AudioRules Rules = EngineBuilds.Age087D.Rules.Audio;

    private readonly string _folder = Directory.CreateTempSubdirectory("ome-087d-modes-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static Operand I(long value) => new(0, value);
    private static Operand G(int address) => new(3, address);
    private static Operand GP(int address) => new(6, address);
    private static Operand GSP(int address) => new(8, address);
    private static Operand L(int address) => new(9, address);
    private static Operand LS(int address) => new(11, address);
    private static Operand LP(int address) => new(12, address);

    private static Script Assemble(string name, params (int, Operand[])[] ops) => ScriptAssembler.Assemble(Table, name, ops, []);

    private sealed class Scripts(params Script[] scripts) : IScriptProvider
    {
        public Script? GetById(long id) => id >= 0 && id < scripts.Length ? scripts[id] : null;
    }

    // Three of the comparisons are in no script of the game, so its table lacks them: those cases run on the catalog's.
    private static VirtualMachine RunCompare(params (int, Operand[])[] ops)
    {
        OpcodeTable catalog = OpcodeTableJson.Load(Paths.OpcodesJson);
        var vm = new VirtualMachine(ScriptAssembler.Assemble(catalog, "ROOT", ops, []), catalog, new RecordingWaits());
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return vm;
    }

    private static VirtualMachine Run(params Script[] scripts)
    {
        var vm = new VirtualMachine(scripts[0], Table, new RecordingWaits(), provider: new Scripts(scripts),
                                    build: EngineBuilds.Age087D);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return vm;
    }

    // ---- pointers ----

    [Fact]
    public void AGlobalPointerNamesALocalForEveryScript()
    {
        // FIELD.BIN hands the scripts it calls an int of its own in global-ptr 0x11; their own local 1 is another cell.
        VirtualMachine vm = Run(
            Assemble("ROOT", (Mov, [L(1), I(7)]), (TakeAddress, [GP(0), L(1)]), (CallScript, [I(1)]), (Mov, [G(20), L(1)]),
                     (Exit, [])),
            Assemble("CALLED", (Mov, [L(1), I(99)]), (Mov, [G(21), GP(0)]), (Mov, [GP(0), I(8)]), (Mov, [G(22), L(1)]),
                     (TakeAddress, [LP(0), GP(0)]), (Add, [LP(0), LP(0), I(5)]), (Equal, [G(23), LP(0), GP(0)]),
                     (Equal, [G(24), LP(0), L(1)]), (Exit, [])));
        Assert.Equal([13, 7, 99, 1, 0], Enumerable.Range(20, 5).Select(address => vm.Globals[address]));
        // Cell 1 of the global bank, which an address without its bank would name, is untouched.
        Assert.False(vm.Globals.ContainsKey(1));
    }

    [Fact]
    public void APointerBoundToAGlobalCellAgainForgetsTheLocal()
    {
        VirtualMachine vm = Run(Assemble("ROOT",
            (Mov, [G(5), I(50)]), (Mov, [L(5), I(51)]), (TakeAddress, [GP(0), L(5)]), (Mov, [G(20), GP(0)]),
            (TakeAddress, [GP(0), G(5)]), (Mov, [G(21), GP(0)]), (Exit, [])));
        Assert.Equal((51, 50), (vm.Globals[20], vm.Globals[21]));
    }

    [Fact]
    public void AGlobalStringPointerNamesALocalString()
    {
        Script root = ScriptAssembler.Assemble(Table, "ROOT",
        [
            (Mov, [LS(2), new Operand(2, 0)]), (TakeAddress, [GSP(0), LS(2)]), (CallScript, [I(1)]),
            (Mov, [new Operand(5, 31), LS(2)]), (Exit, []),
        ], ["海"]);
        Script called = ScriptAssembler.Assemble(Table, "CALLED",
            [(Mov, [new Operand(5, 30), GSP(0)]), (Mov, [GSP(0), new Operand(2, 0)]), (Exit, [])], ["山"]);
        VirtualMachine vm = Run(root, called);
        Assert.Equal(("海", "山"), (vm.GlobalStrings[30], vm.GlobalStrings[31]));
    }

    [Fact]
    public void ThePointersToLocalsGoWithTheirBanks()
    {
        VirtualMachine vm = Run(Assemble("ROOT",
            (Mov, [L(5), I(51)]), (TakeAddress, [GP(0), L(5)]), (ExchangeBanks, []), (Mov, [L(6), GP(0)]), (ExchangeBanks, []),
            (Mov, [G(20), GP(0)]), (Mov, [G(21), L(6)]), (Exit, [])));
        Assert.Equal((51, 0), (vm.Globals[20], vm.Globals[21]));
    }

    [Fact]
    public void AWalkThroughLocalsEndsPastTheLastCell()
    {
        // FIELDEVL.BIN's loop: a global pointer over the locals 2 to 5, until it has passed 5.
        VirtualMachine vm = Run(ScriptAssembler.Assemble(Table, "WALK",
        [
            (Mov, [L(2), I(1)]), (Mov, [L(3), I(2)]), (Mov, [L(4), I(3)]), (Mov, [L(5), I(4)]),
            (TakeAddress, [GP(0), L(2)]),
            (Add, [G(20), G(20), GP(0)]),                 // offset 25: again
            (Lookup, [GP(0), GP(0), I(1)]),
            (Before, [G(21), L(5), GP(0)]),
            (Jcc, [G(21), I(0xffffffff), I(20 + 5)]),
            (Exit, []),
        ], []));
        Assert.Equal((10, 1), (vm.Globals[20], vm.Globals[21]));
    }

    [Theory]
    [InlineData(Equal, 0, 1, 0)]
    [InlineData(NotEqual, 1, 0, 1)]
    [InlineData(Before, 1, 0, 0)]
    [InlineData(BeforeOrEqual, 1, 1, 0)]
    [InlineData(After, 0, 0, 1)]
    [InlineData(AfterOrEqual, 0, 1, 1)]
    public void TheCellsAreComparedAndNotWhatTheyHold(int opcode, int before, int same, int after)
    {
        VirtualMachine vm = RunCompare(
            (Mov, [G(4), I(9)]), (Mov, [G(5), I(1)]), (TakeAddress, [GP(0x12), G(5)]),
            (opcode, [L(0), G(4), GP(0x12)]), (Mov, [G(20), L(0)]),
            (opcode, [L(0), G(5), GP(0x12)]), (Mov, [G(21), L(0)]),
            (opcode, [L(0), G(6), GP(0x12)]), (Mov, [G(22), L(0)]), (Exit, []));
        Assert.Equal([before, same, after], Enumerable.Range(20, 3).Select(address => vm.Globals[address]));
    }

    [Fact]
    public void ALocalIsNoGlobalOfTheSameIndex()
    {
        VirtualMachine vm = RunCompare(
            (TakeAddress, [GP(0), L(5)]), (Equal, [G(20), G(5), GP(0)]), (NotEqual, [G(21), G(5), GP(0)]), (Exit, []));
        Assert.Equal((0, 1), (vm.Globals[20], vm.Globals[21]));
    }

    // ---- the modes ----

    private static (VirtualMachine Vm, AudioRig Rig, RecordingWaits Host) RunModes(params (int, Operand[])[] ops)
    {
        var rig = new AudioRig(rules: Rules);
        var host = new RecordingWaits();
        VirtualMachine vm = rig.Vm(Assemble("ROOT", [.. ops, (Exit, [])]), Table, host);
        vm.Run();
        return (vm, rig, host);
    }

    [Fact]
    public void TheModesReadBackAsTheyWereSet()
    {
        (VirtualMachine vm, _, _) = RunModes(
            (GetSoundMode, [G(20)]), (GetMusicMode, [G(21)]),
            (SetSoundMode, [I(0)]), (SetMusicMode, [I(0)]), (GetSoundMode, [G(22)]), (GetMusicMode, [G(23)]),
            (SetSoundMode, [I(2)]), (SetMusicMode, [I(1)]), (GetSoundMode, [G(24)]), (GetMusicMode, [G(25)]),
            (SetSoundMode, [I(1)]), (SetSoundMode, [I(7)]), (GetSoundMode, [G(26)]));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([1, 1, 0, 0, 2, 1, 1], Enumerable.Range(20, 7).Select(address => vm.Globals[address]));
    }

    [Fact]
    public void AnySoundModeStopsTheEffectsAndKeepsTheirSounds()
    {
        (_, AudioRig rig, _) = RunModes(
            (LoadSound, [I(40), I(3)]), (StartSound, [I(3)]), (SetSoundMode, [I(1)]));
        Assert.Equal("stop 3", rig.Device.CommandsStartingWith("stop 3").Single());
        Assert.False(rig.Audio.IsChannelPlaying(3));
        Assert.True(rig.Audio.ChannelHoldsSound(3));

        // Off, a channel takes a sound and does not start; on again, it still does not start by itself.
        (_, rig, _) = RunModes(
            (SetSoundMode, [I(0)]), (LoadSound, [I(41), I(3)]), (StartSound, [I(3)]), (SetSoundMode, [I(1)]));
        Assert.Empty(rig.Device.PlayedOn(3));
        Assert.True(rig.Audio.ChannelHoldsSound(3));
    }

    [Fact]
    public void AnyMusicModeButOffStartsTheTrackAgainAsALoop()
    {
        (_, AudioRig rig, _) = RunModes((PlayMusicOnce, [I(5)]), (SetMusicMode, [I(1)]));
        Assert.Equal([$"play 11 disc:5 once {RecordingAudioDevice.Db(0)}", $"play 11 disc:5 loop {RecordingAudioDevice.Db(0)}"],
                     rig.Device.CommandsStartingWith("play 11"));

        (_, rig, _) = RunModes((PlayMusicOnce, [I(5)]), (SetMusicMode, [I(0)]));
        Assert.False(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
        Assert.Equal(5, rig.Audio.CurrentBgmTrack);   // kept, for the switch to start
    }

    [Fact]
    public void TheMidiModeSaysThereIsNoneAndKeepsTheMusic()
    {
        (VirtualMachine vm, AudioRig rig, RecordingWaits host) = RunModes(
            (PlayMusicOnce, [I(5)]), (SetMusicMode, [I(2)]), (GetMusicMode, [G(20)]));
        Assert.Contains("MIDI情報が存在しません。", Assert.Single(host.Diagnostics).Text);
        Assert.Equal(1, vm.Globals[20]);
        Assert.Single(rig.Device.CommandsStartingWith("play 11"));
    }

    [Fact]
    public void AMusicModeNativeHangsOnHaltsTheRun()
    {
        (VirtualMachine vm, _, _) = RunModes((SetMusicMode, [I(3)]));
        Assert.Equal("music-mode:3", vm.HaltReason);
    }

    // ---- the menu's settings ----

    [Fact]
    public void TheMenusSettingsActAsTheOpsDoAndLaunchNoCallbackScript()
    {
        var rig = new AudioRig(rules: Rules);
        var callback = Assemble("CALLBACK_SETTING", (0x55, [G(40), I(1)]), (Exit, []));
        VirtualMachine vm = rig.Vm(
            Assemble("ROOT", (PlayMusicOnce, [I(5)]), (LoadSound, [I(40), I(3)]), (StartSound, [I(3)]),
                     (GetSoundMode, [G(20)]), (GetMusicMode, [G(21)]), (GetDelay, [G(22)]), (Exit, [])),
            Table, new RecordingWaits(), provider: new Scripts(callback));
        ShellServices shell = vm.Shell;
        Assert.Equal((5, true, true), (vm.MenuState.MessageSpeed, vm.MenuState.Music, vm.MenuState.SoundEffects));

        shell.RequestMessageSpeed(30);
        shell.RequestMusic(false);
        shell.RequestSoundEffects(false);
        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((0, 0, 30), (vm.Globals[20], vm.Globals[21], vm.Globals[22]));
        Assert.False(vm.Globals.ContainsKey(40));   // no CALLBACK_SETTING.BIN ran
        Assert.Equal((30, false, false), (vm.MenuState.MessageSpeed, vm.MenuState.Music, vm.MenuState.SoundEffects));
        Assert.False(rig.Audio.IsChannelPlaying(3));

        // A later menu's command launches it.
        Assert.True(new ShellMenuRequest(ShellMenuRequestKind.MessageSettings).LaunchesCallback);
    }

    [Fact]
    public void ALaterBuildLeavesASwitchThatIsWhereItWas()
    {
        var rig = new AudioRig();
        rig.Audio.RestartBgm(5, 0);
        rig.Device.Commands.Clear();
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, true));
        Assert.Empty(rig.Device.Commands);
    }

    // ---- the settings ----

    [Fact]
    public void TheSwitchesAreItsOwnTwoKeysAndNothingItDoesNotKnowIsWritten()
    {
        string path = Path.Combine(_folder, "settings.ini");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        File.WriteAllText(path, "[sound]\r\nMusic=-1\r\nSound=0\r\n", Encoding.GetEncoding(932));
        SettingsRules rules = EngineBuilds.Age087D.Rules.Settings;
        var store = new Sys4RegIniStore(path, 0, settingsRules: rules);
        AudioMixerSettings mixer = store.Load();
        mixer.Changed += store.Save;
        Assert.True(mixer.TryGetRouteEnabled((int)AudioMixerCategory.Music, out bool music));
        Assert.True(mixer.TryGetRouteEnabled((int)AudioMixerCategory.SoundEffect, out bool effects));
        Assert.Equal((false, false), (music, effects));

        mixer.TrySetRouteEnabled((int)AudioMixerCategory.Music, true, out _);
        mixer.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, true, out _);
        store.SaveMessageInt(Sys4RegIniStore.AutoMessageTime0Key, 700);
        store.SaveReadTextSkip(true);
        Assert.False(store.LoadReadTextSkip());
        string text = File.ReadAllText(path, Encoding.GetEncoding(932));
        Assert.Contains("[sound]\r\nMusic=0\r\nSound=1\r\nUseDirectSound=1\r\n", text);
        foreach (string unknown in new[] { "SE=", "Voice=", "Movie=", "Volume", "AutoMessage", "ReadTextSkip" })
            Assert.DoesNotContain(unknown, text);

        mixer.TrySetRouteEnabled((int)AudioMixerCategory.Music, false, out _);
        text = File.ReadAllText(path, Encoding.GetEncoding(932));
        Assert.Contains("Music=-1\r\n", text);
        // The registry's order goes back and forth between the sections; the file has each once.
        Assert.Equal(["[system]", "[sound]", "[message]", "[display]"], text.Split("\r\n").Where(l => l.StartsWith('[')));
    }
}
