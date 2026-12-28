using Ome.Engine.Frontend;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// Where AGE 3.35E, a build of 2007, goes its own way (docs/engine-re.md, "AGE 3.35E"): the wheel, the menu's rules, the
/// local time, the music that stays down under a voice, and the functions of a battle's land in its AGERC.DLL.
/// </summary>
public class Age335ERulesTests
{
    private const int Exit = 0x2, LocalTime = 0xda, Out = 0x200;
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3335");

    [Fact]
    public void TheBuildIs337CsWithAWheelAnother332IMenuAndItsOwnLand()
    {
        EngineRules rules = EngineBuilds.Age335E.Rules;
        Assert.Equal(EngineBuilds.Age337C.Rules.Input with { ReadsWheel = true }, rules.Input);
        Assert.Equal(EngineBuilds.Age332I.Rules.Shell with { Map = AgercMapRules.Lands }, rules.Shell);
        Assert.Same(EngineBuilds.Age337C.Rules.Auto, rules.Auto);
        Assert.Same(EngineBuilds.Age337C.Rules.Text, rules.Text);
        Assert.Same(EngineBuilds.Age337C.Rules.Gfx, rules.Gfx);
        Assert.Equal("335E", rules.Saves.VersionStamp);
    }

    [Fact]
    public void TheLocalTimeGoesIntoSixCellsWithoutTheDayOfTheWeek()
    {
        var ops = new List<(int, Operand[])>
        {
            (LocalTime, Enumerable.Range(0, 6).Select(cell => new Operand(3, Out + cell)).ToArray()), (Exit, []),
        };
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "CLOCK", ops, []), Table, new RecordingWaits(),
                                    o: new VmOptions { LocalTime = () => new DateTime(2007, 4, 27, 21, 5, 59) },
                                    build: EngineBuilds.Age335E);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([2007L, 4, 27, 21, 5, 59],
                     Enumerable.Range(0, 6).Select(cell => vm.Globals.GetValueOrDefault(Out + cell)));
    }

    // ---- set:KeepMusicVolume ----

    [Theory]
    [InlineData(null, false)]
    [InlineData("0", false)]
    [InlineData("1", true)]
    [InlineData("2", false)]    // the handler compares with 1
    public void KeepMusicVolumeIsOffWithoutTheKeyAndTheVmTakesIt(string? value, bool expected)
    {
        var settings = Sys4StartupSettings.FromPairs(
            value == null ? [] : [new KeyValuePair<string, string>("KEEPMUSICVOLUME", value)]);
        Assert.Equal(expected, settings.KeepMusicVolume);
        Assert.Equal(expected, GodotVmOptions.Create(selftest: false, ignoreExitRequests: false, settings).KeepMusicVolume);
    }

    private static string Volume(int basisPoints)
        => $"volume 11 {RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(basisPoints))}";

    /// <summary>Op 0xbf (0x417da0) while a voice has the music down: the new track starts at full and goes to the level
    /// under a voice at once. Once op 0x1bf has armed the release it does not.</summary>
    [Theory]
    [InlineData(true, false, 5000)]
    [InlineData(true, true, 10000)]
    [InlineData(false, false, 10000)]
    public void ATrackThatStartsUnderAVoiceKeepsTheMusicDown(bool keeps, bool released, int level)
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5, keepsVoiceLevel: keeps);
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));     // no voice yet: the track plays at full
        rig.Audio.PlayVoice(1, 0);
        Assert.Equal(Volume(5000), rig.Device.CommandsStartingWith("volume 11")[^1]);
        if (released) rig.Audio.ArmVoiceBgmDuckRelease();
        rig.Device.Commands.Clear();

        rig.Audio.PlayBgm(6, keepsVoiceLevel: keeps);

        string[] after = rig.Device.CommandsStartingWith("volume 11").ToArray();
        Assert.Equal(level == 10000 ? [] : [Volume(level)], after);
    }

    // ---- the battle's land (/kozukuri/3.35E/AGERC.DLL) ----

    private static int Done(AgercCallResult result)
    {
        Assert.Equal(AgercCallStatus.Done, result.Status);
        return result.Value;
    }

    private static AgercCallResult Call(AgercMap map, string name, params int[] cells)
        => map.Call($"_{name}@20", cells, AgercMapRules.Lands);

    private static AgercMap MapOf(params (int Collides, int Index, (int X, int Y)[] Points)[] lands)
    {
        var map = new AgercMap();
        const int each = AgercMap.PointsPerPolygon;
        int[] x = new int[AgercMap.Polygons * each], y = new int[AgercMap.Polygons * each];
        int[] counts = new int[AgercMap.Polygons], collides = new int[AgercMap.Polygons], indices = new int[AgercMap.Polygons];
        for (int land = 0; land < lands.Length; land++)
        {
            (collides[land], indices[land], var points) = lands[land];
            counts[land] = points.Length;
            for (int k = 0; k < points.Length; k++) (x[land * each + k], y[land * each + k]) = points[k];
        }
        Done(Call(map, "SetMapLandCr", collides));
        Done(Call(map, "SetMapLandPX", x));
        Done(Call(map, "SetMapLandPY", y));
        Done(Call(map, "SetMapLandPN", counts));
        Done(Call(map, "SetMapLandIdx", indices));
        Done(Call(map, "SetMapParams", lands.Length, 200, 100));
        Done(Call(map, "InitMapLandRect"));
        return map;
    }

    private static readonly (int X, int Y)[] Square = [(20, 20), (60, 20), (60, 60), (20, 60)];

    [Theory]
    [InlineData(40, 50, 1)]      // in the hole
    [InlineData(100, 50, 0)]     // on the ground
    [InlineData(200, 100, 0)]    // the far corner is on the map
    [InlineData(201, 50, 1)]     // off the map: it falls, whatever is there
    [InlineData(50, -1, 1)]
    public void APointFallsInAHoleAndOffTheMap(int x, int y, int falls)
        => Assert.Equal(falls, Done(Call(MapOf((0, 1, Square)), "IsFall", x, y)));

    [Fact]
    public void ALineIsNoAreaAndAnAreasIndexIsTheAnswer()
    {
        Assert.Equal(0, Done(Call(MapOf((1, 1, Square)), "IsFall", 40, 50)));
        Assert.Equal(7, Done(Call(MapOf((1, 1, Square), (0, 7, Square)), "IsFall", 40, 50)));
    }

    /// <summary>A move from the left into the square's left side, its closing edge. A line leaves that edge out, and the
    /// move meets the opposite one only when it goes that far; a hole has it, but only with 1 in cell 7.</summary>
    [Theory]
    [InlineData(1, 1, 1, 0)]
    [InlineData(0, 1, 1, 1)]
    [InlineData(0, 1, 0, 0)]
    [InlineData(0, 2, 1, 0)]     // an area of another index does not stop a move
    public void OnlyAHolesClosingEdgeStopsAMoveAndOnlyWhenAsked(int collides, int index, int holesStop, int clashes)
    {
        AgercMap map = MapOf((collides, index, Square));
        Done(Call(map, "SetEnParams", 0, 40, 40, 40, 0));
        int[] cells = [0, 0, 0, 0, 0, 0, 0, holesStop];
        Assert.Equal(clashes, Done(Call(map, "FindClash", cells)));
        if (clashes == 1) Assert.Equal([0, 3, 20, 40, 20, 40, 0, 1], cells);
    }

    [Fact]
    public void ALinesFlagIsAnyNumberButZero()
    {
        AgercMap map = MapOf((3, 0, Square));
        Done(Call(map, "SetEnParams", 40, 40, 100, 40, 0));
        int[] cells = [0, 0, 0, 0, 0, 0, 0];        // a line does not read cell 7
        Assert.Equal(1, Done(Call(map, "FindClash", cells)));
        Assert.Equal([0, 1, 60, 40, 60, 40, 0], cells);
    }

    [Fact]
    public void AHoleReadsTheEighthCell()
    {
        AgercMap map = MapOf((0, 1, Square));
        Done(Call(map, "SetEnParams", 0, 40, 40, 40, 0));
        Assert.Equal(AgercCallStatus.CellsTooShort, Call(map, "FindClash", 0, 0, 0, 0, 0, 0, 0).Status);
    }

    /// <summary>The nearest point of an edge to the move's end: every step is a double, where the later DLLs' are floats.
    /// The two differ where a product comes within a float's rounding of a whole number.</summary>
    [Fact]
    public void TheNearestPointIsComputedInDoubles()
    {
        // Search the small edges for one whose nearest point the two precisions put on different pixels, then ask the map.
        for (int dx = 1; dx < 400; dx++)
            for (int along = 1; along < dx; along++)
            {
                const int x1 = 0;    // a larger number would round the difference away
                float t = -along * dx, squared = dx * dx;
                int inFloats = (int)(float)(x1 - (float)(dx * (float)(t / squared)));
                int inDoubles = (int)(x1 - dx * ((double)t / squared));
                if (inFloats == inDoubles) continue;
                AgercMap map = MapOf((1, 0, [(x1, 0), (x1 + dx, 0)]));
                Done(Call(map, "SetEnParams", x1 + along, 9, x1 + along, 3, 5));
                int[] cells = new int[8];
                Assert.Equal(1, Done(Call(map, "FindClash", cells)));
                Assert.Equal(inDoubles, cells[2]);
                return;
            }
        Assert.Fail("no edge tells the precisions apart");
    }

    [Fact]
    public void TheDllHasTheTenFunctionsOfTheLandAndNoneOfTheLaterMaps()
    {
        Assert.Equal(10, AgercMap.LandExportNames.Count());
        foreach (string name in AgercMap.LandExportNames) Assert.True(AgercMap.HasExport(name, map: AgercMapRules.Lands));
        Assert.False(AgercMap.HasExport("_GetLand@20", map: AgercMapRules.Lands));
        Assert.False(AgercMap.HasExport("_IsFall@20"));
        Assert.False(AgercMap.HasExport("_SetEnParams@20", map: AgercMapRules.Symbols));
    }
}
