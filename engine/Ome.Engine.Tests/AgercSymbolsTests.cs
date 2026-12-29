using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// AGE 4.72's AGERC map (docs/engine-re.md, "AGE 4.72's AGERC map"): its bigger tables, its SSE arithmetic, and the
/// field symbols' exports, <c>_CalcSymParams</c> and its setters. The expected cells were worked out from the DLL's
/// code (agerc472_* in /fuukan/4.72/AGERC.DLL), each case by a model of it.
/// </summary>
public sealed class AgercSymbolsTests
{
    private const int Immediate = 0, InlineString = 2, GlobalInt = 3;
    private static readonly AgercMapRules Symbols = AgercMapRules.Symbols;

    private static int Done(AgercCallResult result)
    {
        Assert.True(result.Status == AgercCallStatus.Done, result.Detail);
        return result.Value;
    }

    private static void Call(AgercMap map, string export, int[] cells) => Done(map.Call(export, cells, Symbols));

    private static int[] Table(int length, params (int Index, int Value)[] values)
    {
        var cells = new int[length];
        foreach ((int index, int value) in values) cells[index] = value;
        return cells;
    }

    /// <summary>The step's 16 cells: fps, the origin, the leader, the radius, the symbol, its hint, flags, position
    /// times 100, facing, target and wait; cell 15 is the step's output.</summary>
    private static int[] Step(int fps = 60, int originX = 0, int originY = 0, int playerX = 0, int playerY = 0,
                              int radius = 10, int symbol = 0, int hint = 0, int flags = 1, int x = 0, int y = 0,
                              int facing = 0, int targetX = 0, int targetY = 0, int wait = 0)
        => [fps, originX, originY, playerX, playerY, radius, symbol, hint, flags, x, y, facing, targetX, targetY, wait, 0];

    /// <summary>One step, and its cells 7 to 15: hint, flags, x and y times 100, facing, target, wait, started chase.
    /// </summary>
    private static int[] Out(AgercMap map, int[] cells)
    {
        Assert.Equal(0, Done(map.Call("_CalcSymParams@20", cells, Symbols)));
        return cells[7..16];
    }

    // ---- the exports and the tables ----

    [Fact]
    public void OnlyAge472sDllExportsTheFieldSymbolsFunctions()
    {
        Assert.Equal(19, AgercMap.SymbolExportNames.Count());
        foreach (string name in AgercMap.SymbolExportNames)
        {
            Assert.False(AgercMap.HasExport(name));
            Assert.False(AgercMap.HasExport(name, map: AgercMapRules.Classic));
            Assert.True(AgercMap.HasExport(name, map: Symbols));
        }
        Assert.Throws<ArgumentException>(() => new AgercMap().Call("_CalcSymParams@20", new int[16]));
        Assert.Same(Symbols, EngineBuilds.Age472.Rules.Shell.Map);
        Assert.Null(EngineBuilds.Age460B.Rules.Shell.Map);
    }

    [Theory]
    [InlineData("_SetMapWallPX@20", 100_000)]
    [InlineData("_SetMapWallPY@20", 100_000)]
    [InlineData("_SetMapWallPN@20", 1_000)]
    [InlineData("_SetMapWallCr@20", 1_000)]
    [InlineData("_SetMapLandPX@20", 10_000)]
    [InlineData("_SetMapLandPN@20", 100)]
    [InlineData("_SetMapEvPX@20", 20_000)]
    [InlineData("_SetMapEvPN@20", 200)]
    [InlineData("_SetScoutSight@20", 200)]
    [InlineData("_SetScoutType@20", 100)]
    [InlineData("_SetScoutOption@20", 100)]
    [InlineData("_SetScoutTrackWait@20", 100)]
    [InlineData("_SetScoutMv@20", 100)]
    [InlineData("_SetScoutMvType@20", 100)]
    [InlineData("_SetScoutMvWait@20", 100)]
    [InlineData("_SetScoutWallThrough@20", 100)]
    [InlineData("_SetMapHntPX@20", 10_000)]
    [InlineData("_SetMapHntPY@20", 10_000)]
    [InlineData("_SetMapHntPN@20", 100)]
    [InlineData("_SetLandEnMvLimit@20", 1_000)]
    [InlineData("_SetMapWallThrough@20", 200)]
    [InlineData("_SetSymHnt@20", 10)]
    [InlineData("_SetSymScout@20", 10)]
    [InlineData("_SetSymBase@20", 10)]
    [InlineData("_SetSymStX@20", 10)]
    [InlineData("_SetSymStY@20", 10)]
    public void EachSetterCopiesItsTablesWholeSize(string export, int cells)
    {
        AgercCallResult short_ = new AgercMap().Call(export, new int[cells - 1], Symbols);
        Assert.Equal(AgercCallStatus.CellsTooShort, short_.Status);
        Assert.Equal(0, Done(new AgercMap().Call(export, new int[cells], Symbols)));
    }

    [Fact]
    public void TheOlderDllsWallTablesHoldAHundredPolygons()
    {
        Assert.Equal(AgercCallStatus.CellsTooShort, new AgercMap().Call("_SetMapWallPX@20", new int[99_999], Symbols).Status);
        Assert.Equal(0, Done(new AgercMap().Call("_SetMapWallPX@20", new int[10_000])));
    }

    [Fact]
    public void Age472HoldsTwoHundredEventsAndAThousandWalls()
    {
        static void Square(AgercMap map, AgercMapRules rules)
        {
            var x = new int[20_000];
            var y = new int[20_000];
            (int X, int Y)[] points = [(0, 0), (10, 0), (10, 10), (0, 10)];
            for (int k = 0; k < points.Length; k++) (x[15_000 + k], y[15_000 + k]) = points[k];
            Done(map.Call("_SetMapEvPX@20", x, rules));
            Done(map.Call("_SetMapEvPY@20", y, rules));
            Done(map.Call("_SetMapEvPN@20", Table(200, (150, 4)), rules));
            Done(map.Call("_SetMapParams@20", [0, 0, 151], rules));
        }

        var map = new AgercMap();
        Square(map, Symbols);
        Call(map, "_InitRect@20", []);
        Assert.Equal(150, Done(map.Call("_GetEv@20", [5, 5], Symbols)));

        var older = new AgercMap();
        Square(older, AgercMapRules.Classic);
        Assert.Equal(AgercCallStatus.OutsideTable, older.Call("_InitRect@20", []).Status);

        var walls = new AgercMap();
        Call(walls, "_SetMapParams@20", [1000, 0, 0]);
        Call(walls, "_InitRect@20", []);
        Assert.Equal(AgercCallStatus.OutsideTable, MapWithWalls(1000, AgercMapRules.Classic).Status);

        static AgercCallResult MapWithWalls(int count, AgercMapRules rules)
        {
            var map = new AgercMap();
            Done(map.Call("_SetMapParams@20", [count, 0, 0], rules));
            return map.Call("_InitRect@20", [], rules);
        }
    }

    /// <summary>An edge from (2^24 + 1, 0) to (2^24 + 2, 1) and a move ending at (2^24 + 2, 0) give r = -0.5: SSE rounds
    /// 2^24 + 1 to a float before the arithmetic, and the x87 loads it exact.</summary>
    [Fact]
    public void FindClashsNearestPointRoundsItsIntegersToFloatsUnderSse()
    {
        static int[] Clash(AgercMapRules rules)
        {
            var map = new AgercMap();
            Done(map.Call("_SetMapWallPX@20", Table(100_000, (0, 16777217), (1, 16777218)), rules));
            Done(map.Call("_SetMapWallPY@20", Table(100_000, (1, 1)), rules));
            Done(map.Call("_SetMapWallPN@20", Table(1_000, (0, 2)), rules));
            Done(map.Call("_SetMapWallCr@20", Table(1_000, (0, 1)), rules));
            Done(map.Call("_SetMapParams@20", [1, 0, 0], rules));
            Done(map.Call("_InitRect@20", [], rules));
            Done(map.Call("_SetChParams@20", [16777218, -10, 16777218, 0, 2], rules));
            var cells = new int[8];
            Assert.Equal(1, Done(map.Call("_FindClash@20", cells, rules)));
            return cells[..7];
        }

        Assert.Equal([0, 0, 16777216, 0, 16777218, 0, 0], Clash(Symbols));
        Assert.Equal([0, 0, 16777218, 0, 16777218, 0, 0], Clash(AgercMapRules.Classic));
    }

    [Fact]
    public void TheStepNeedsSixteenCellsATableSymbolAndAFrameRate()
    {
        AgercCallResult short_ = new AgercMap().Call("_CalcSymParams@20", Step()[..15], Symbols);
        Assert.Equal(AgercCallStatus.CellsTooShort, short_.Status);
        Assert.Contains("cell 15", short_.Detail);
        Assert.Equal(AgercCallStatus.OutsideTable, new AgercMap().Call("_CalcSymParams@20", Step(symbol: 10), Symbols).Status);
        Assert.Equal(AgercCallStatus.DivideFault, new AgercMap().Call("_CalcSymParams@20", Step(fps: 0), Symbols).Status);
    }

    // ---- the idle wait and the routes ----

    [Theory]
    [InlineData(60, 84)]
    [InlineData(30, 67)]
    public void AnIdleSymbolsWaitCountsDownAFrameEachCall(int fps, int wait)
        => Assert.Equal([0, 1, 0, 0, 0, 0, 0, wait, 0], Out(new AgercMap(), Step(fps: fps, wait: 100)));

    /// <summary>Kind 0 walks route 0 of three hints (10, 0), (20, 0), (30, 0) by its move type, waiting 500 ms at each;
    /// symbol 0 starts at (105, 55), and the map's origin is (100, 50).</summary>
    private static AgercMap Route(int moveType, params (int X, int Y)[] hints)
    {
        if (hints.Length == 0) hints = [(10, 0), (20, 0), (30, 0)];
        var map = new AgercMap();
        Call(map, "_SetScoutMvType@20", Table(100, (0, moveType)));
        Call(map, "_SetScoutMvWait@20", Table(100, (0, 500)));
        Call(map, "_SetMapHntPN@20", Table(100, (0, hints.Length)));
        Call(map, "_SetMapHntPX@20", Table(10_000, hints.Select((h, i) => (i, h.X)).ToArray()));
        Call(map, "_SetMapHntPY@20", Table(10_000, hints.Select((h, i) => (i, h.Y)).ToArray()));
        Call(map, "_SetSymStX@20", Table(10, (0, 105)));
        Call(map, "_SetSymStY@20", Table(10, (0, 55)));
        return map;
    }

    private static int[] OnRoute(int hint = 0, int x = 11000, int flags = 1, int targetX = 0, int targetY = 0)
        => Step(fps: 30, originX: 100, originY: 50, x: x, y: 5000, hint: hint, flags: flags, targetX: targetX,
                targetY: targetY, wait: -1);

    [Fact]
    public void ALoopStepsToItsNextHintAndWaitsThere()
    {
        AgercMap map = Route(1);
        int[] cells = OnRoute();
        // A step of (60 / 30) * 4 toward hint 1, (120, 50).
        Assert.Equal([1, 21, 11800, 5000, 5, 120, 50, -1, 0], Out(map, cells));
        Assert.Equal([1, 1, 12000, 5000, 5, 120, 50, 500, 0], Out(map, cells));
    }

    [Fact]
    public void TheRoutesMoveTypesTurnWarpStayOrWaitForATrigger()
    {
        // Back and forth turns at the last hint (bit 5).
        Assert.Equal([1, 53, 12200, 5000, 1, 120, 50, -1, 0], Out(Route(2), OnRoute(hint: 2, x: 13000)));
        // A loop with a warp puts the symbol at its start at the route's end.
        Assert.Equal([0, 1, 10500, 5500, 0, 105, 55, -1, 0],
                     Out(Route(4), OnRoute(hint: 2, x: 13000, targetX: 130, targetY: 50)));
        // One way stays at the route's end.
        Assert.Equal([2, 1, 13000, 5000, 0, 130, 50, -1, 0],
                     Out(Route(6), OnRoute(hint: 2, x: 13000, targetX: 130, targetY: 50)));
        // Move type 5 walks only once triggered (bit 15).
        Assert.Equal([0, 1, 11000, 5000, 0, 0, 0, -1, 0], Out(Route(5), OnRoute()));
        Assert.Equal([1, 32789, 11800, 5000, 5, 120, 50, -1, 0], Out(Route(5), OnRoute(flags: 1 | 0x8000)));
    }

    [Fact]
    public void AnotherMoveTypeTakesARandomOtherHintFromTheDllsOwnRand()
    {
        AgercMap map = Route(3, (10, 0), (20, 0), (30, 0), (40, 0));
        // UCRT's rand from seed 1: 41 % 3 = 2, then 18467 % 3 = 2, a step of 3 each time.
        Assert.Equal([3, 21, 11800, 5000, 5, 140, 50, -1, 0], Out(map, OnRoute()));
        Assert.Equal([3, 21, 11800, 5000, 5, 140, 50, -1, 0], Out(map, OnRoute()));
    }

    [Fact]
    public void OffARouteOptionTwoLooksAroundAtRandom()
    {
        var map = new AgercMap();
        Call(map, "_SetScoutOption@20", Table(100, (0, 4)));
        // 41 % 7 = 6, 18467 % 7 = 1, 6334 % 7 = 6: from facing 1, 0, 3 and 0.
        Assert.Equal([0, 1, 0, 0, 0, 0, 0, 3000, 0], Out(map, Step(facing: 1)));
        Assert.Equal([0, 1, 0, 0, 3, 0, 0, 3000, 0], Out(map, Step(facing: 1)));
        Assert.Equal([0, 1, 0, 0, 0, 0, 0, 3000, 0], Out(map, Step(facing: 1)));
    }

    // ---- sight and the chase ----

    /// <summary>Kind 0 sees 100 and loses at 200, is of type 1 and steps 3; symbol 0 starts at (-20, 0).</summary>
    private static AgercMap Chaser(int type = 1, int option = 0, int moveType = 0, int trackWait = 0,
                                   int startX = -20, int sight = 100, int lose = 200)
    {
        var map = new AgercMap();
        Call(map, "_SetScoutSight@20", Table(200, (0, sight), (1, lose)));
        Call(map, "_SetScoutType@20", Table(100, (0, type)));
        Call(map, "_SetScoutOption@20", Table(100, (0, option)));
        Call(map, "_SetScoutMvType@20", Table(100, (0, moveType)));
        Call(map, "_SetScoutTrackWait@20", Table(100, (0, trackWait)));
        Call(map, "_SetScoutMv@20", Table(100, (0, 3)));
        Call(map, "_SetSymStX@20", Table(10, (0, startX)));
        return map;
    }

    [Fact]
    public void ASymbolSeesTheLeaderInTheHalfPlaneItFacesWithinItsSight()
    {
        Assert.Equal([0, 15, 300, 0, 5, 50, 0, 0, 1], Out(Chaser(), Step(playerX: 50, facing: 5)));
        Assert.Equal([0, 1, 0, 0, 1, 0, 0, -16, 0], Out(Chaser(), Step(playerX: 50, facing: 1)));
        Assert.Equal([0, 15, 300, 0, 5, 50, 0, 0, 1], Out(Chaser(option: 2), Step(playerX: 50, facing: 1)));
        Assert.Equal([0, 1, 0, 0, 5, 0, 0, -16, 0], Out(Chaser(), Step(playerX: 150, facing: 5)));
        Assert.Equal([0, 32769, 0, 0, 5, 0, 0, -16, 0], Out(Chaser(moveType: 5), Step(playerX: 50, facing: 5)));
    }

    [Fact]
    public void ALostLeaderSendsTheSymbolBackOrHoldsItForItsTrackWait()
    {
        Assert.Equal([0, 5, -300, 0, 1, -20, 0, 0, 0], Out(Chaser(), Step(playerX: 300, facing: 5, flags: 15)));
        Assert.Equal([0, 5, 297, 37, 6, 40, 5, 700, 0],
                     Out(Chaser(trackWait: 700), Step(playerX: 300, facing: 5, flags: 15, targetX: 40, targetY: 5)));
    }

    [Fact]
    public void TypeTwoMeasuresTheLoseDistanceFromItsStartPoint()
    {
        Assert.Equal([0, 13, 3700, 0, 1, 0, 0, 0, 0],
                     Out(Chaser(type: 2, startX: 0), Step(playerX: 250, x: 4000, facing: 5, flags: 15)));
        Assert.Equal([0, 3, 4300, 0, 5, 0, 0, 0, 0],
                     Out(Chaser(type: 2, startX: 0), Step(playerX: 150, x: 4000, facing: 5, flags: 3)));
    }

    [Fact]
    public void ADiagonalStepFacesItsDirection()
        => Assert.Equal([0, 5, 327, 229, 6, 10, 7, 0, 0], Out(new AgercMap(), Step(flags: 1 | 4, targetX: 10, targetY: 7)));

    // ---- the land limits and the walls' wall-through kinds, one block ----

    /// <summary>Land 0 is the square (0, 0) to (100, 100) with land index 250, whose limit is the wall-through kinds'
    /// entry 50; kind 0 loops a route of (50, 50) and (-50, 50).</summary>
    private static AgercMap Land(int throughFifty, int trackWait = 0)
    {
        AgercMap map = Route(1, (50, 50), (-50, 50));
        Call(map, "_SetScoutTrackWait@20", Table(100, (0, trackWait)));
        Call(map, "_SetMapLandPX@20", Table(10_000, (1, 100), (2, 100)));
        Call(map, "_SetMapLandPY@20", Table(10_000, (2, 100), (3, 100)));
        Call(map, "_SetMapLandPN@20", Table(100, (0, 4)));
        Call(map, "_SetMapLandIdx@20", Table(100, (0, 250)));
        Call(map, "_SetMapParams@20", [0, 1, 0]);
        Call(map, "_InitRect@20", []);
        Call(map, "_SetLandEnMvLimit@20", new int[1000]);
        Call(map, "_SetMapWallThrough@20", Table(200, (50, throughFifty)));
        return map;
    }

    [Fact]
    public void ALandIndexPastTheLimitsReadsAWallsWallThroughKind()
    {
        int[] Cells() => Step(fps: 30, x: -500, y: 5000, hint: 1, wait: -1);
        Assert.Equal([0, 21, -500, 5000, 5, 50, 50, -1, 0], Out(Land(1), Cells()));
        Assert.Equal([0, 21, 300, 5000, 5, 50, 50, -1, 0], Out(Land(0), Cells()));
        Assert.Equal([0, 17, -500, 5000, 5, 50, 50, 1000, 0], Out(Land(1, trackWait: 1000), Cells()));
    }

    /// <summary>Wall 0 from (20, -10) to (20, 10) stands between a chasing symbol at (0, 0) and the leader at (50, 0).
    /// </summary>
    private static AgercMap Walled(int scoutThrough)
    {
        AgercMap map = Chaser(sight: 0, lose: 0);
        Call(map, "_SetMapWallPX@20", Table(100_000, (0, 20), (1, 20)));
        Call(map, "_SetMapWallPY@20", Table(100_000, (0, -10), (1, 10)));
        Call(map, "_SetMapWallPN@20", Table(1_000, (0, 2)));
        Call(map, "_SetMapWallCr@20", Table(1_000, (0, 1)));
        Call(map, "_SetMapParams@20", [1, 0, 0]);
        Call(map, "_InitRect@20", []);
        Call(map, "_SetScoutWallThrough@20", Table(100, (0, scoutThrough)));
        return map;
    }

    private static int[] Chasing() => Step(playerX: 50, flags: 15, facing: 5, radius: 5);

    [Fact]
    public void AWallStopsAChaseUnlessItsKindIsTheScouts()
    {
        AgercMap passes = Walled(3);
        Call(passes, "_SetMapWallThrough@20", Table(200, (0, 3)));
        Assert.Equal([0, 15, 300, 0, 5, 0, 0, 0, 0], Out(passes, Chasing()));

        AgercMap other = Walled(4);
        Call(other, "_SetMapWallThrough@20", Table(200, (0, 3)));
        Assert.Equal([0, 15, 0, 0, 5, 0, 0, 0, 0], Out(other, Chasing()));

        // A kind of 0 never passes.
        Assert.Equal([0, 15, 0, 0, 5, 0, 0, 0, 0], Out(Walled(0), Chasing()));
    }

    [Fact]
    public void TheLandLimitsSetterWritesTheWallsKindsUntilTheirOwnSetterRuns()
    {
        AgercMap map = Walled(3);
        Call(map, "_SetMapWallThrough@20", new int[200]);
        Call(map, "_SetLandEnMvLimit@20", Table(1000, (200, 3)));
        Assert.Equal([0, 15, 300, 0, 5, 0, 0, 0, 0], Out(map, Chasing()));
        Call(map, "_SetMapWallThrough@20", new int[200]);
        Assert.Equal([0, 15, 0, 0, 5, 0, 0, 0, 0], Out(map, Chasing()));
    }

    // ---- AGE 5.02's ----

    private static readonly AgercMapRules WallEvents = AgercMapRules.WallEventSymbols;

    [Fact]
    public void OnlyAge502sDllGivesWallsAnEvent()
    {
        Assert.Same(WallEvents, EngineBuilds.Age502.Rules.Shell.Map);
        Assert.Same(Symbols, EngineBuilds.Age485Q.Rules.Shell.Map);
        Assert.True(AgercMap.HasExport("_SetMapWallEv@20", map: WallEvents));
        Assert.False(AgercMap.HasExport("_SetMapWallEv@20", map: Symbols));
        Assert.All(AgercMap.MapExportNames.Concat(AgercMap.SymbolExportNames),
                   name => Assert.True(AgercMap.HasExport(name, map: WallEvents)));
        Assert.Equal(AgercCallStatus.CellsTooShort, new AgercMap().Call("_SetMapWallEv@20", new int[999], WallEvents).Status);
        Assert.Equal(AgercCallStatus.CellsTooShort,
                     new AgercMap().Call("_SetMapWallThrough@20", new int[999], WallEvents).Status);
    }

    /// <summary>A move from (0, 0) to (50, 0) past three walls: 0 at x 40, 1 at x 20 and 2 at x 30. The clash's cells.
    /// </summary>
    private static int[] Clash(AgercMapRules rules, int first, params (int Index, int Value)[] events)
    {
        var map = new AgercMap();
        void Run(string export, int[] cells) => Done(map.Call(export, cells, rules));
        Run("_SetMapWallPX@20", Table(100_000, (0, 40), (1, 40), (100, 20), (101, 20), (200, 30), (201, 30)));
        Run("_SetMapWallPY@20", Table(100_000, (0, -10), (1, 10), (100, -10), (101, 10), (200, -10), (201, 10)));
        Run("_SetMapWallPN@20", Table(1_000, (0, 2), (1, 2), (2, 2)));
        Run("_SetMapWallCr@20", Table(1_000, (0, 1), (1, 1), (2, 1)));
        if (rules.WallEvents) Run("_SetMapWallEv@20", Table(1_000, events));
        Run("_SetMapParams@20", [3, 0, 0]);
        Run("_InitRect@20", []);
        Run("_SetChParams@20", [0, 0, 50, 0, 1]);
        int[] cells = Table(8, (0, first));
        Assert.Equal(1, Done(map.Call("_FindClash@20", cells, rules)));
        return cells;
    }

    [Fact]
    public void AMoveMeetsTheWallsWithAnEventFirst()
    {
        Assert.Equal([0, 0, 40, 0, 40, 0, 0, 0], Clash(Symbols, 0));
        Assert.Equal([0, 0, 40, 0, 40, 0, 0, 0], Clash(WallEvents, 0));
        Assert.Equal([2, 0, 30, 0, 30, 0, 0, 0], Clash(WallEvents, 0, (2, 7)));
        Assert.Equal([1, 0, 20, 0, 20, 0, 0, 0], Clash(WallEvents, 0, (1, 1), (2, 7)));
        // A number below 1 is none, and the first wall the cells name holds for both groups.
        Assert.Equal([0, 0, 40, 0, 40, 0, 0, 0], Clash(WallEvents, 0, (2, -1)));
        Assert.Equal([1, 0, 20, 0, 20, 0, 0, 0], Clash(WallEvents, 1, (0, 5)));
    }

    [Fact]
    public void ALandWithoutAnIndexHidesNoLandBehindIt()
    {
        static int Land(AgercMapRules rules, int firstIndex)
        {
            var map = new AgercMap();
            void Run(string export, int[] cells) => Done(map.Call(export, cells, rules));
            Run("_SetMapLandPX@20", Table(10_000, (1, 10), (2, 10), (101, 10), (102, 10)));
            Run("_SetMapLandPY@20", Table(10_000, (2, 10), (3, 10), (102, 10), (103, 10)));
            Run("_SetMapLandPN@20", Table(100, (0, 4), (1, 4)));
            Run("_SetMapLandIdx@20", Table(100, (0, firstIndex), (1, 9)));
            Run("_SetMapParams@20", [0, 2, 0]);
            Run("_InitRect@20", []);
            return Done(map.Call("_GetLand@20", [5, 5], rules));
        }

        Assert.Equal((0, -3, 4), (Land(Symbols, 0), Land(Symbols, -3), Land(Symbols, 4)));
        Assert.Equal((9, 9, 4), (Land(WallEvents, 0), Land(WallEvents, -3), Land(WallEvents, 4)));
    }

    [Fact]
    public void Age502sWallKindsLieApartFromTheLandLimits()
    {
        // As TheLandLimitsSetterWritesTheWallsKindsUntilTheirOwnSetterRuns: the wall's kind 3 lets scout kind 3 through.
        static int[] Chase(Action<AgercMap> kinds)
        {
            var map = new AgercMap();
            void Run(string export, int[] cells) => Done(map.Call(export, cells, WallEvents));
            Run("_SetScoutSight@20", new int[200]);
            Run("_SetMapWallPX@20", Table(100_000, (0, 20), (1, 20)));
            Run("_SetMapWallPY@20", Table(100_000, (0, -10), (1, 10)));
            Run("_SetMapWallPN@20", Table(1_000, (0, 2)));
            Run("_SetMapWallCr@20", Table(1_000, (0, 1)));
            Run("_SetMapParams@20", [1, 0, 0]);
            Run("_InitRect@20", []);
            Run("_SetScoutWallThrough@20", Table(100, (0, 3)));
            kinds(map);
            int[] cells = Chasing();
            Assert.Equal(0, Done(map.Call("_CalcSymParams@20", cells, WallEvents)));
            return cells[9..10];
        }

        int[] stopped = Chase(_ => { });
        Assert.Equal(stopped, Chase(map => Done(map.Call("_SetLandEnMvLimit@20", Table(1000, (200, 3)), WallEvents))));
        Assert.NotEqual(stopped, Chase(map => Done(map.Call("_SetMapWallThrough@20", Table(1000, (0, 3)), WallEvents))));
    }

    // ---- ops 0x14c and 0x14d ----

    private sealed class Catalog(IReadOnlyDictionary<long, string> names) : IScriptProvider
    {
        public Script? GetById(long id) => null;
        public string? EntryName(long id) => names.GetValueOrDefault(id);
    }

    private static (VirtualMachine Vm, RecordingWaits Host) Run(EngineBuild build, string abi)
    {
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, abi);
        int mov = table.ByLabel("mov")!.Value;
        List<(int, Operand[])> code =
        [
            // FIELD@0x0's load, @0x3's binding and @0x451b's call, with the frame rate in cell 0.
            (mov, [new(GlobalInt, 0x8000), new(Immediate, 60)]),
            (0x14b, [new(Immediate, 5)]),
            (0x14c, [new(Immediate, 1), new(InlineString, 0)]),
            (0x14d, [new(Immediate, 1), new(GlobalInt, 0x9000), new(GlobalInt, 0x8000), new(Immediate, 16),
                     new(GlobalInt, 0x8000), new(Immediate, 0)]),
            (0x2, []),
        ];
        Script script = ScriptAssembler.Assemble(table, "AGERC", code, ["_CalcSymParams@20"]);
        var host = new RecordingWaits();
        host.ScriptErrorAnswers.Enqueue(ScriptErrorChoice.Ignore);
        var vm = new VirtualMachine(script, table, host, provider: new Catalog(new Dictionary<long, string> { [5] = "AGERC.DLL" }),
                                    build: build);
        vm.Run();
        return (vm, host);
    }

    [Fact]
    public void FourSeventyTwosOpsBindAndCallTheStepWhereFourSixtyBHasNoSuchExport()
    {
        (VirtualMachine vm, RecordingWaits host) = Run(EngineBuilds.Age472, "SYS4472");
        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        Assert.Equal(-16, vm.Globals[0x8000 + 14]);   // an idle symbol's wait, one frame at 60

        (vm, host) = Run(EngineBuilds.Age460B, "SYS4450");
        Assert.Contains("_CalcSymParams@20のアドレス取得に失敗しました．", Assert.Single(host.Diagnostics).Text);
        Assert.StartsWith("agerc-export-unbound: ", vm.HaltReason);
    }

    // ---- 封緘のグラセスタ's FIELD.BIN ----

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void FuukansFieldBindsTheThirtySixExportsAndPassesEachTheCellsItReads()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("fuukan");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("fuukan")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(Path.Combine(gameRoot, "SYS4INI.BIN"), NewFiles.AppendCatalogs);
        var scripts = new Sys4ScriptProvider(table, catalog, new Sys4AssetStore(catalog, gameRoot, [gameRoot]));
        Script field = scripts.GetByName("FIELD.BIN")!;

        // FIELD@0x0 loads AGERC.DLL, and FIELD@0x3 to @0xb2 bind slots 1 to 0x24: the 17, then the symbols' 19.
        Instruction load = field.Instructions[0];
        Assert.Equal(0x14b, load.Opcode);
        Assert.Equal(ShellServices.AgercModuleName, scripts.EntryName(load.Args[0].Value));
        Dictionary<long, string> slots = field.Instructions.Where(ins => ins.Opcode == 0x14c)
            .ToDictionary(ins => ins.Args[0].Value, ins => field.GetString((int)ins.Args[1].Value));
        Assert.Equal(Enumerable.Range(1, 0x24).Select(slot => (long)slot), slots.Keys.Order());
        Assert.Equal(AgercMap.MapExportNames.Concat(AgercMap.SymbolExportNames).Order(), slots.Values.Order());
        Assert.All(slots.Values, name => Assert.True(
            AgercMap.HasExport(name, EngineBuilds.Age472.Rules.Shell.NameLengthExport, EngineBuilds.Age472.Rules.Shell.Map)));

        // Each call names a bound slot and passes at least the cells its export reads; the step's frame rate is 30 or
        // 60 in the game.
        List<Instruction> calls = field.Instructions.Where(ins => ins.Opcode == 0x14d).ToList();
        Assert.NotEmpty(calls);
        foreach (Instruction call in calls)
        {
            string export = slots[call.Args[0].Value];
            Assert.Equal(Immediate, call.Args[3].Type);
            var cells = new int[call.Args[3].Value];
            if (export == "_CalcSymParams@20") cells[0] = 60;
            AgercCallResult result = new AgercMap().Call(export, cells, Symbols);
            Assert.True(result.Status == AgercCallStatus.Done, $"FIELD@0x{call.Offset:x} {export}: {result.Detail}");
        }
    }
}
