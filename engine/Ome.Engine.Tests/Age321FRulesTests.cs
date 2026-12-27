using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// Where AGE 3.21F, a build of 2004, goes its own way or 3.37C's rather than 3.09H's (docs/engine-re.md, "AGE 3.21F"): the
/// copy of a turned picture, the click that cancels Skip as the button goes down, Auto, and the settings file's keys.
/// </summary>
public class Age321FRulesTests
{
    private const int Exit = 0x2, Create = 0xd, SetClip = 0x15, SetKey = 0x16, Fill = 0x20, Rotate = 0x38;
    private const int SetMessageSkip = 0x88, AdvEntry = 0x19c, ReadFastForward = 0x1c7, ReadMessageSkip = 0x19a,
                      SetReadSkip = 0x1ca, ReadReadSkip = 0x1cb;
    private const int Red = 0xff0000, Green = 0x00ff00, Blue = 0x0000ff, White = 0xffffff;
    private const int Width = 8, Height = 6, Probe = 0x200;

    // The catalog's table: the game's scripts set no clip rectangle and no key colour.
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static readonly EngineBuild Build = EngineBuilds.Age321F with { AbiId = Table.AbiId };

    private static (int, Operand[]) Op(int op, params long[] values)
        => (op, values.Select(value => new Operand(0, value)).ToArray());

    private static (Graphics Graphics, RecordingWaits Host) Run(params (int, Operand[])[] ops)
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(),
                                    new Sys4LogicalCanvas(Width, Height), pictures: EngineBuilds.Age321F.Rules.Gfx.Pictures);
        Script script = ScriptAssembler.Assemble(Table, "DRAW", ops.Append((Exit, [])).ToList(), []);
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: Build, graphics: graphics);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return (graphics, host);
    }

    private static string Picture(Graphics graphics, int surface)
        => string.Join('/', Enumerable.Range(0, Height).Select(y => string.Concat(Enumerable.Range(0, Width).Select(x =>
            Sys3TextPlayer.At(graphics, surface, x, y) switch
            {
                0 => '.', Red => 'R', Green => 'G', Blue => 'B', White => 'W', _ => '?',
            }))));

    // Surface 60, three by three: R W B / R G B / R W B, with a border of white around it.
    private static readonly (int, Operand[])[] Source =
    [
        Op(Create, 60, 5, 5, 0), Op(Fill, 60, 0, 0, 5, 5, White), Op(Fill, 60, 1, 1, 1, 3, Red),
        Op(Fill, 60, 3, 1, 1, 3, Blue), Op(Fill, 60, 2, 2, 1, 1, Green),
    ];

    private static string Turned(int degrees, int opaque = 0, params (int, Operand[])[] before)
    {
        var (graphics, host) = Run([.. Source, .. before, Op(Rotate, 60, 1, 1, 1, 3, 3, 2, 2, 4, 3, degrees, opaque)]);
        Assert.Empty(host.Warnings);
        return Picture(graphics, 1);
    }

    // Worked out apart from the port, by native's sums: the sine and the cosine are floats, and what a turned pixel comes
    // to is cut off towards zero, so a right angle's row or column comes out a pixel off.
    [Theory]
    [InlineData(0, "......../......../...RWB../...RGB../...RWB../........")]
    [InlineData(45, "......../....B.../...WGB../...GGG../...RGW../........")]
    [InlineData(90, "......../...B..../...WBB../...WGW../......../........")]
    [InlineData(270, "......../......../...WR.../...WG.../..BBB.../........")]
    public void APictureIsTurnedAboutItsPivot(int degrees, string picture)
    {
        Assert.Equal(picture, Turned(degrees, opaque: 1));
        Assert.Equal(picture.Replace('G', '.'), Turned(degrees));
    }

    [Fact]
    public void ABuildThatDrawsObjectsStopsAtTheTurn()
    {
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "DRAW", [Op(Rotate, new long[12]), (Exit, [])], []), Table,
                                    new RecordingWaits(), build: EngineBuilds.Age424J with { AbiId = Table.AbiId });
        vm.Run();
        Assert.StartsWith("unsupported", vm.HaltReason);
    }

    [Fact]
    public void ATurnedPictureKeepsToTheDestinationsClipRectangleAndLeavesOutGreenAlone()
    {
        Assert.Equal("......../......../......../....GB../....WB../........",
                     Turned(0, opaque: 1, Op(SetClip, 1, 4, 3, 4, 3)));
        // Op 0x16's colour is the plain copy's.
        Assert.Equal("......../......../...RWB../...R.B../...RWB../........", Turned(0, opaque: 0, Op(SetKey, 60, Red)));
    }

    [Theory]
    [InlineData(61, 1, 3)]      // nothing to read
    [InlineData(60, 61, 3)]     // nothing to draw into
    [InlineData(60, 1, 5)]      // reads past the surface, which native does not test
    public void ATurnedPictureIsRefused(int source, int destination, int extent)
    {
        var (graphics, host) = Run([.. Source, Op(Rotate, source, destination, 1, 1, extent, extent, 2, 2, 4, 3, 0, 1)]);
        Assert.Single(host.Warnings);
        Assert.DoesNotContain('R', Picture(graphics, 1));
    }

    // adv_skip_tick@0x40a680 tests the held button and the click before each op, and has no second state.
    [Fact]
    public void APressEndsSkipBeforeTheButtonComesUp()
    {
        var ops = new List<(int, Operand[])>
        {
            Op(SetReadSkip, 1), Op(SetMessageSkip, 1), Op(AdvEntry),
        };
        for (int probe = 0; probe < 4; probe++) ops.Add((ReadFastForward, [new Operand(3, Probe + probe)]));
        ops.AddRange([(ReadMessageSkip, [new Operand(3, Probe + 4)]), (ReadReadSkip, [new Operand(3, Probe + 5)]), (Exit, [])]);
        var host = new PressingHost { PressAt = 5 };
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "CANCEL", ops, []), Table, host,
                                    build: Build,
                                    skipAndAuto: SkipAndAuto.WithSystemClock(new SkipAndAutoSettings(CancelMessageSkipOnClick: 1)));
        host.Vm = vm;
        vm.Run();
        Assert.Equal([1L, 1, 0, 0, 0, 0], Enumerable.Range(0, 6).Select(probe => vm.Globals.GetValueOrDefault(Probe + probe)));
    }

    private sealed class PressingHost : RecordingWaits
    {
        public VirtualMachine? Vm;
        public int PressAt;
        private int _yields;

        public override void FrameYield()
        {
            if (++_yields == PressAt) Vm!.UpdatePhysicalMouseButtonState(0, true);
        }
    }

    [Fact]
    public void AutoIsAsIn337CAndTheWheelAsIn309H()
    {
        AutoRules rules = EngineBuilds.Age321F.Rules.Auto;
        Assert.Equal((0L, true, SkipCancelClick.Press), (rules.ZeroDelay(0), rules.ToggleEndsWait, rules.CancelClick));
        Assert.Equal(SkipCancelClick.Release, EngineBuilds.Age337C.Rules.Auto.CancelClick);
        Assert.Equal(EngineBuilds.Age309H.Rules.Input, EngineBuilds.Age321F.Rules.Input);
    }

    [Fact]
    public void TheSettingsFileHasTheReadSkipAgain()
    {
        // As a SYS3REG.INI that native 3.21F wrote has them.
        Assert.Equal(
            "display: UseDirectDrawEmuration UseWideSurface ScreenMode FullScreenBit; "
            + "sound: Sound Music SE Voice UseDirectSound UseDirectSoundEmuration DirectSoundCooperativeLevel "
            + "Volume0 Volume1 Volume2 Volume3 MusicFadeOnVoicePlaying MusicFadeOnVoicePlayingVolume; "
            + "message: Font RMouseEvent MessageSpeed MesWinAlpha UseAntiFont AutoMessageTime0 AutoMessageTime1 ReadTextSkip; "
            + "system: SaveBMPPath UseMMX EffectSkipOnClick OutErrorLog",
            string.Join("; ", EngineBuilds.Age321F.Rules.Settings.BoundKeys.GroupBy(key => key.Section)
                .Select(section => $"{section.Key}: {string.Join(" ", section.Select(key => key.Key))}")));
        SaveRules saves = EngineBuilds.Age321F.Rules.Saves;
        Assert.Equal(("321F", true), (saves.VersionStamp, saves.KeepsReadText));
    }
}
