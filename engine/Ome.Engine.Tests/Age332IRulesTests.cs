using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// Where AGE 3.32I, a build of 2006, goes its own way or 3.37C's rather than 3.30D's (docs/engine-re.md, "AGE 3.32I"): the
/// click that cancels Skip, the fill that keeps to its surface's clip rectangle, the pages Auto turns, the menu's rules and
/// the settings file's keys.
/// </summary>
public class Age332IRulesTests
{
    private const int Exit = 0x2, Stretch = 0xb, Create = 0xd, SetClip = 0x15, BlendColour = 0x1e, Fill = 0x20, Show = 0x6e,
                      Reset = 0x71, Wait = 0x72, SetMessageSkip = 0x88, ReadMessageSkip = 0x19a, AdvEntry = 0x19c,
                      ReadFastForward = 0x1c7, SetReadSkip = 0x1ca, ReadReadSkip = 0x1cb;
    private const int Red = 0xff0000, Blue = 0x0000ff;
    private const int Width = 8, Height = 6, Probe = 0x200, Probes = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3324");

    private static (int, Operand[]) Op(int op, params long[] values)
        => (op, values.Select(value => new Operand(0, value)).ToArray());

    // ---- the click that cancels Skip ----

    private sealed class HeldButton : RecordingWaits
    {
        public VirtualMachine? Vm;
        public int PressAt, ReleaseAt;
        private int _yields;

        public override void FrameYield()
        {
            _yields++;
            if (_yields == PressAt) Vm!.UpdatePhysicalMouseButtonState(0, true);
            if (_yields == ReleaseAt) Vm!.UpdatePhysicalMouseButtonState(0, false);
        }
    }

    /// <summary>adv_skip_tick (0x409550) notes the button down, whenever it went down, and cancels once it is up. 3.37C's
    /// (0x408ce0) wants to have seen it up first, and 3.30D's (0x4062a0) cancels at once. Skip begins with the third
    /// instruction, and the release is seen before the fourth probe.</summary>
    [Theory]
    [InlineData("3.32I", 1, "111000")]      // held before Skip began
    [InlineData("3.37C", 1, "111111")]
    [InlineData("3.30D", 1, "000000")]
    [InlineData("3.32A", 1, "000000")]      // 3.30D's (0x405df0)
    [InlineData("3.32I", 5, "111000")]      // pressed while it runs
    [InlineData("3.37C", 5, "111000")]
    [InlineData("3.30D", 5, "110000")]
    [InlineData("3.32A", 5, "110000")]
    public void ReleasingTheButtonCancelsSkipHoweverLongItWasHeld(string build, int pressAt, string fastForward)
    {
        var ops = new List<(int, Operand[])> { Op(SetReadSkip, 1), Op(SetMessageSkip, 1), Op(AdvEntry) };
        for (int probe = 0; probe < Probes; probe++) ops.Add((ReadFastForward, [new Operand(3, Probe + probe)]));
        ops.AddRange([(ReadMessageSkip, [new Operand(3, Probe + Probes)]),
                      (ReadReadSkip, [new Operand(3, Probe + Probes + 1)]), (Exit, [])]);
        var host = new HeldButton { PressAt = pressAt, ReleaseAt = 6 };
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "CANCEL", ops, []), Table, host,
                                    build: EngineBuilds.Find(build)! with { AbiId = Table.AbiId },
                                    skipAndAuto: SkipAndAuto.WithSystemClock(new SkipAndAutoSettings(CancelMessageSkipOnClick: 1)));
        host.Vm = vm;
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        long Cell(int index) => vm.Globals.GetValueOrDefault(Probe + index);
        Assert.Equal(fastForward, string.Concat(Enumerable.Range(0, Probes).Select(Cell)));
        long left = fastForward[^1] - '0';      // the two settings go off with it
        Assert.Equal((left, left), (Cell(Probes), Cell(Probes + 1)));
    }

    /// <summary>The catalog's value is 2, with which a cancel launches the script.</summary>
    [Theory]
    [InlineData("3.32I", 1)]
    [InlineData("3.30D", 0)]        // which has no such launch
    [InlineData("3.32A", 0)]
    public void TheCancelLaunchesTheSettingCallback(string build, long launched)
    {
        const int Launched = 0x210;
        Script callback = ScriptAssembler.Assemble(Table, "CALLBACK_SETTING",
            [(0x55, [new Operand(3, Launched), new Operand(0, 1)]), (Exit, [])], []);
        var ops = new List<(int, Operand[])> { Op(SetMessageSkip, 1), Op(AdvEntry) };
        for (int probe = 0; probe < Probes; probe++) ops.Add((ReadFastForward, [new Operand(3, Probe + probe)]));
        var host = new HeldButton { PressAt = 4, ReleaseAt = 5 };
        var scripts = new MapProvider([], new Dictionary<string, Script>(StringComparer.OrdinalIgnoreCase)
        {
            ["CALLBACK_SETTING.BIN"] = callback,
        });
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "CANCEL", [.. ops, (Exit, [])], []), Table, host,
                                    provider: scripts, build: EngineBuilds.Find(build)! with { AbiId = Table.AbiId },
                                    skipAndAuto: SkipAndAuto.WithSystemClock(new SkipAndAutoSettings(CancelMessageSkipOnClick: 2)));
        host.Vm = vm;
        vm.Run();
        Assert.Equal((launched, 0L), (vm.Globals.GetValueOrDefault(Launched), vm.Globals.GetValueOrDefault(Probe + Probes - 1)));
    }

    // ---- drawing ----

    [Fact]
    public void AFillKeepsToTheClipRectangleAndAStretchedCopyDoesNot()
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(),
                                    new Sys4LogicalCanvas(Width, Height), pictures: EngineBuilds.Age332I.Rules.Gfx.Pictures);
        (int, Operand[])[] ops =
        [
            Op(Create, 60, 4, 4, 0), Op(Fill, 60, 0, 0, 4, 4, Red),
            Op(SetClip, 1, 2, 1, 4, 3), Op(Fill, 1, -1, 0, Width + 3, Height, Blue),
            Op(Stretch, 60, 1, 0, 0, 2, 1, 0, 5, 4, 1, 1),
            Op(BlendColour, 60, 1, 1, 0, 4, 4, 8, 0),       // crosses the source's edge
            (Exit, []),
        ];
        var host = new RecordingWaits();
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "DRAW", ops, []), Table, host, build: EngineBuilds.Age332I,
                                    graphics: graphics);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.Single(host.Warnings);
        string Row(int y) => string.Concat(Enumerable.Range(0, Width).Select(x =>
            Sys3TextPlayer.At(graphics, 1, x, y) switch { 0 => '.', Red => 'R', Blue => 'B', _ => '?' }));
        Assert.Equal(["........", "..BBBB..", "..BBBB..", "..BBBB..", "........", "RRRR...."],
                     Enumerable.Range(0, Height).Select(Row));
    }

    // ---- Auto, the menu, saves and settings ----

    private sealed class AutoTurns : RecordingWaits, IInputAndWaits
    {
        bool IInputAndWaits.AutoEndedWait => true;
    }

    /// <summary>adv_input_service_poll (0x4097c0; 3.32A's 0x4095f0) marks the page on both ways out of the wait, as 3.37C's
    /// does.</summary>
    [Theory]
    [InlineData("3.32I")]
    [InlineData("3.32A")]
    public void APageThatAutoTurnsIsMarkedAsRead(string build)
    {
        const int Layout = 1;
        Script script = ScriptAssembler.Assemble(Table, "AUTO",
            [Op(Reset, Layout), (Show, [new Operand(0, Layout), new Operand(2, 0)]), Op(Wait, Layout), Op(Reset, Layout),
             (Exit, [])], ["あ"]);
        var profile = new SharedProfile();
        var vm = new VirtualMachine(script, Table, new AutoTurns(), saves: new SavesAndSettings(profile: profile),
                                    build: EngineBuilds.Find(build));
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.True(profile.ReadText.IsMessageRead(script.PackedId, 0));
    }

    /// <summary>AGE 3.32A, three months older, which has the same opcodes (docs/engine-re.md, "AGE 3.32A"): what it does not
    /// have from this build yet is 3.30D's, and its menu takes from both.</summary>
    [Fact]
    public void TheBuildBeforeItIsBetweenTheTwo()
    {
        EngineRules older = EngineBuilds.Age330D.Rules, rules = EngineBuilds.Age332A.Rules, newer = EngineBuilds.Age332I.Rules;
        Assert.Empty(EngineBuilds.Age332A.AbsentOpcodes);
        Assert.Equal(older.Gfx, rules.Gfx);                 // a fill reads no clip rectangle
        Assert.False(rules.Gfx.Pictures!.FillKeepsToClip);
        Assert.Equal(older.Text with { CatalogKeepsIndicatorForClicks = false }, rules.Text);
        Assert.Equal(older.Input, rules.Input);
        Assert.Equal(older.Auto with { TurnMarksRead = true }, rules.Auto);
        Assert.Equal(newer.Shell with { ReadSkipCommandOnlySets = true, ScreenshotKeyShown = true }, rules.Shell);
        Assert.Equal(older.Shell with { TogglesLaunchCallback = true, HiddenWindowKeepsCommand = true }, rules.Shell);
        Assert.Equal(newer.Settings.BoundKeys, rules.Settings.BoundKeys);
        Assert.Equal(("332A", true), (rules.Saves.VersionStamp, rules.Saves.KeepsReadText));
    }

    [Fact]
    public void TheRestIsTheBuildsAroundIt()
    {
        EngineRules rules = EngineBuilds.Age332I.Rules;
        Assert.Equal(EngineBuilds.Age330D.Rules.Text with { CatalogKeepsIndicatorForClicks = false }, rules.Text);
        Assert.Equal(EngineBuilds.Age330D.Rules.Input, rules.Input);
        Assert.Equal(EngineBuilds.Age415D.Rules.Shell, rules.Shell);    // its AGERC.DLL's commands are 4.15D's
        Assert.Equal(("332I", true), (rules.Saves.VersionStamp, rules.Saves.KeepsReadText));
    }

    [Fact]
    public void TheSettingsFileHasTheMoviesWayToo()
    {
        // As the SYS3REG.INI of the install has them, but for its [debug] section, which the writer (0x445090) does not know.
        Assert.Equal(
            "display: UseDirectDrawEmuration UseWideSurface ScreenMode FullScreenBit UseIVideoWindow; "
            + "sound: Sound Music SE Voice UseDirectSound UseDirectSoundEmuration DirectSoundCooperativeLevel "
            + "Volume0 Volume1 Volume2 Volume3 MusicFadeOnVoicePlaying MusicFadeOnVoicePlayingVolume; "
            + "message: Font RMouseEvent MessageSpeed MesWinAlpha UseAntiFont AutoMessageTime0 AutoMessageTime1 ReadTextSkip; "
            + "system: SaveBMPPath UseMMX EffectSkipOnClick OutErrorLog",
            string.Join("; ", EngineBuilds.Age332I.Rules.Settings.BoundKeys.GroupBy(key => key.Section)
                .Select(section => $"{section.Key}: {string.Join(" ", section.Select(key => key.Key))}")));
    }
}
