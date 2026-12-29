using System.Collections.Frozen;
using Ome.Engine.Model;

namespace Ome.Engine.Natives;

/// <summary>What a call of an AGERC.DLL export came to (<see cref="AgercMap.Call"/>).</summary>
public enum AgercCallStatus
{
    /// <summary>The export ran; <see cref="AgercCallResult.Value"/> is what it returned.</summary>
    Done,
    /// <summary>The export reads or writes a cell past the ones the script passed. Native hands it a heap copy of that
    /// many cells (none for a count of 0 or less), and the export runs past it.</summary>
    CellsTooShort,
    /// <summary>The export indexes past one of the DLL's tables, where native reads or writes the statics beside it.
    /// </summary>
    OutsideTable,
    /// <summary>An integer division by zero, or of -2^31 by -1, where native's <c>idiv</c> raises a divide error.</summary>
    DivideFault,
    /// <summary>One of the shell's exports (<c>_OperateMenu</c>, <c>_ShowDialog</c>, <c>_GetInstance</c>), which the port's
    /// menus and dialogs stand for; the port does not run one as a script's call.</summary>
    ShellExport,
}

/// <summary>A call's status, its return when it ran, and words for a halt when it did not.</summary>
public readonly record struct AgercCallResult(AgercCallStatus Status, int Value = 0, string Detail = "");

/// <summary>What one AGERC.DLL's map functions are (docs/engine-re.md, "AGE 4.72's AGERC map"): the sizes of its wall
/// and event tables, whether it exports the field symbols' functions, and how two shared exports compute.</summary>
/// <param name="WallPolygons">The wall polygons its tables hold.</param>
/// <param name="EventPolygons">The event polygons its tables hold.</param>
/// <param name="SymbolExports">Whether it exports _CalcSymParams@20 and its 18 setters: the scout kinds, the hint
/// routes, the symbols, the land limits and the walls' wall-through kinds.</param>
/// <param name="SseNearestPoint">Whether _FindClash's nearest point rounds its integers to floats before the
/// arithmetic, as SSE's cvtsi2ss does, where the x87 loads them exact.</param>
/// <param name="InitRectResetsBoxes">Whether _InitRect resets a box's maxima as well as its minimums. No query's
/// answer shows it: a box only culls before the exact tests.</param>
/// <param name="LandClashes">Whether the DLL is AGE 3.35E's: its ten exports know lands alone, which a move clashes with
/// (<see cref="AgercMap"/>'s remarks), and it has none of the 17.</param>
/// <param name="DoubleNearestPoint">Whether _FindClash's nearest point is computed at the x87's double precision: an
/// engine that draws with DirectDraw makes no Direct3D device, which would set the x87 to single precision.</param>
/// <param name="WallEvents">Whether the DLL is AGE 5.02's: _SetMapWallEv@20 gives each wall a number and a move is
/// tested against the walls that have one before the others, _GetLand passes a land whose index is not above 0, and
/// _SetMapWallThrough copies a kind for every wall, where 4.72's copies 200, into a table that no longer lies behind
/// the land limits.</param>
public sealed record AgercMapRules(int WallPolygons = 100, int EventPolygons = 100, bool SymbolExports = false,
                                   bool SseNearestPoint = false, bool InitRectResetsBoxes = false,
                                   bool LandClashes = false, bool DoubleNearestPoint = false,
                                   bool WallEvents = false)
{
    /// <summary>The map of every DLL before AGE 4.72's: 100 polygons a set, 17 functions, x87 arithmetic.</summary>
    public static AgercMapRules Classic { get; } = new();

    /// <summary>AGE 4.72's: 1000 walls, 200 events, the field symbols' functions, SSE arithmetic
    /// (agerc472_* in /fuukan/4.72/AGERC.DLL).</summary>
    public static AgercMapRules Symbols { get; } =
        new(WallPolygons: 1000, EventPolygons: 200, SymbolExports: true, SseNearestPoint: true,
            InitRectResetsBoxes: true);

    /// <summary>AGE 5.02's: 4.72's, whose walls can have an event (docs/engine-re.md, "5.02's AGERC map").</summary>
    public static AgercMapRules WallEventSymbols { get; } = Symbols with { WallEvents = true };

    /// <summary>AGE 3.35E's: a battle's lands, which stop a move or let it fall (docs/engine-re.md, "The battle's land in
    /// 3.35E").</summary>
    public static AgercMapRules Lands { get; } = new(LandClashes: true, DoubleNearestPoint: true);
}

/// <summary>
/// The map functions of AGERC.DLL, which op 0x14d calls (docs/engine-re.md, "Comparing engine builds", Verita): one map
/// in the DLL's statics, up to 100 wall, 100 land and 100 event polygons of up to 100 points each, a move with a
/// radius, and the 17 exports that set and query them. Himegari's and Verita's DLLs have the same code for them,
/// instruction for instruction. AGE 4.72's (<see cref="AgercMapRules.Symbols"/>) holds 1000 walls and 200 events and
/// adds 19 exports for the field's symbols: <c>_CalcSymParams</c> moves one, and its setters fill its scout kinds, hint
/// routes and symbols (docs/engine-re.md, "AGE 4.72's AGERC map"). AGE 5.02's (<see cref="AgercMapRules.WallEventSymbols"/>)
/// adds one more, <c>_SetMapWallEv</c>. Every table here is its native size, so an index
/// past one is native reading or writing the statics beside it, which the port refuses
/// (<see cref="AgercCallStatus.OutsideTable"/>). AGE 3.35E's (<see cref="AgercMapRules.Lands"/>) is an older form with
/// ten exports: up to 100 lands that a move clashes with, and a question whether a point falls.
/// </summary>
/// <remarks>
/// <para>AGE loads AGERC.DLL for its menus at start, so op 0x14b's FreeLibrary never unloads it: the map lives as long as
/// the program, through op 0x9's scene reset and a numbered load, and no save keeps it. Its statics start at zero, and
/// 4.72's rand state at 1.</para>
/// <para>The arithmetic is the DLL's: integers wrap at 32 bits, divisions truncate, and the float steps round as AGE's
/// x87 does at single precision (<see cref="SinglePrecision"/>), or for 4.72 as SSE's single-precision scalars do,
/// each with <c>_ftol2</c>'s or <c>cvttss2si</c>'s truncation.</para>
/// <para>A session runs one DLL: the first call's rules shape the tables (<see cref="Call"/>).</para>
/// <para>Threads: the engine thread only.</para>
/// </remarks>
public sealed class AgercMap
{
    /// <summary>The polygons each set holds.</summary>
    public const int Polygons = 100;

    /// <summary>The points of a polygon: point k of polygon p is at 100p + k in the point tables.</summary>
    public const int PointsPerPolygon = 100;

    private delegate int Export(AgercMap map, Cells cells);

    // GetProcAddress matches a name exactly.
    private static readonly FrozenDictionary<string, Export> MapExports = new Dictionary<string, Export>(StringComparer.Ordinal)
    {
        ["_FindClash@20"] = static (map, cells) => map.FindClash(cells),
        ["_GetLand@20"] = static (map, cells) => map.GetLand(cells),
        ["_GetEv@20"] = static (map, cells) => map.GetEvent(cells),
        ["_InitRect@20"] = static (map, _) => map.InitRect(),
        ["_SetMapParams@20"] = static (map, cells) => map.SetMapParams(cells),
        ["_SetMapWallPX@20"] = static (map, cells) => Copy(cells, map._walls.X),
        ["_SetMapWallPY@20"] = static (map, cells) => Copy(cells, map._walls.Y),
        ["_SetMapWallPN@20"] = static (map, cells) => Copy(cells, map._walls.PointCounts),
        ["_SetMapWallCr@20"] = static (map, cells) => Copy(cells, map._wallCollides),
        ["_SetMapLandPX@20"] = static (map, cells) => Copy(cells, map._lands.X),
        ["_SetMapLandPY@20"] = static (map, cells) => Copy(cells, map._lands.Y),
        ["_SetMapLandPN@20"] = static (map, cells) => Copy(cells, map._lands.PointCounts),
        ["_SetMapLandIdx@20"] = static (map, cells) => Copy(cells, map._landIndices),
        ["_SetMapEvPX@20"] = static (map, cells) => Copy(cells, map._events.X),
        ["_SetMapEvPY@20"] = static (map, cells) => Copy(cells, map._events.Y),
        ["_SetMapEvPN@20"] = static (map, cells) => Copy(cells, map._events.PointCounts),
        ["_SetChParams@20"] = static (map, cells) => map.SetChParams(cells),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    // AGE 4.72's field symbols' exports (agerc472_* in /fuukan/4.72/AGERC.DLL), which FIELD.BIN binds after the 17.
    private static readonly FrozenDictionary<string, Export> SymbolFunctions =
        new Dictionary<string, Export>(StringComparer.Ordinal)
        {
            ["_SetScoutSight@20"] = static (map, cells) => Copy(cells, map._scoutSights),
            ["_SetScoutType@20"] = static (map, cells) => Copy(cells, map._scoutTypes),
            ["_SetScoutOption@20"] = static (map, cells) => Copy(cells, map._scoutOptions),
            ["_SetScoutTrackWait@20"] = static (map, cells) => Copy(cells, map._scoutTrackWaits),
            ["_SetScoutMv@20"] = static (map, cells) => Copy(cells, map._scoutSpeeds),
            ["_SetScoutMvType@20"] = static (map, cells) => Copy(cells, map._scoutMoveTypes),
            ["_SetScoutMvWait@20"] = static (map, cells) => Copy(cells, map._scoutMoveWaits),
            ["_SetScoutWallThrough@20"] = static (map, cells) => Copy(cells, map._scoutWallThroughs),
            ["_SetMapHntPX@20"] = static (map, cells) => Copy(cells, map._hintX),
            ["_SetMapHntPY@20"] = static (map, cells) => Copy(cells, map._hintY),
            ["_SetMapHntPN@20"] = static (map, cells) => Copy(cells, map._hintCounts),
            ["_SetLandEnMvLimit@20"] = static (map, cells) => map.SetLandLimits(cells),
            ["_SetMapWallThrough@20"] = static (map, cells) =>
                CopyInto(cells, map._limitsAndThroughs, LandLimits, map._rules.WallEvents ? WallThroughs : WallThroughCopy),
            ["_SetSymHnt@20"] = static (map, cells) => Copy(cells, map._symbolRoutes),
            ["_SetSymScout@20"] = static (map, cells) => Copy(cells, map._symbolScouts),
            ["_SetSymBase@20"] = static (map, cells) => Copy(cells, map._symbolBases),
            ["_SetSymStX@20"] = static (map, cells) => Copy(cells, map._symbolStartX),
            ["_SetSymStY@20"] = static (map, cells) => Copy(cells, map._symbolStartY),
            ["_CalcSymParams@20"] = static (map, cells) => map.CalcSymParams(cells),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    // AGE 5.02's own (agerc502_SetMapWallEv in /hyakusen/5.02/agerc_50080000.bin), which FIELD.BIN binds after the 36.
    private const string WallEventExportName = "_SetMapWallEv@20";
    private static readonly Export WallEventFunction = static (map, cells) => Copy(cells, map._wallEvents);

    // AGE 3.35E's ten (/kozukuri/3.35E/AGERC.DLL), which BTL.BIN binds.
    private static readonly FrozenDictionary<string, Export> LandFunctions =
        new Dictionary<string, Export>(StringComparer.Ordinal)
        {
            ["_FindClash@20"] = static (map, cells) => map.FindLandClash(cells),
            ["_IsFall@20"] = static (map, cells) => map.IsFall(cells),
            ["_InitMapLandRect@20"] = static (map, _) => map.InitLandRect(),
            ["_SetMapParams@20"] = static (map, cells) => map.SetLandMapParams(cells),
            ["_SetMapLandPX@20"] = static (map, cells) => Copy(cells, map._lands.X),
            ["_SetMapLandPY@20"] = static (map, cells) => Copy(cells, map._lands.Y),
            ["_SetMapLandPN@20"] = static (map, cells) => Copy(cells, map._lands.PointCounts),
            ["_SetMapLandCr@20"] = static (map, cells) => Copy(cells, map._landCollides),
            ["_SetMapLandIdx@20"] = static (map, cells) => Copy(cells, map._landIndices),
            ["_SetEnParams@20"] = static (map, cells) => map.SetChParams(cells),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    private static readonly FrozenSet<string> ShellExports =
        new[] { "_GetInstance@0", "_OperateMenu@16", "_ShowDialog@12" }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>AGE 4.60B's AGERC export that sets the full-width characters dialog 10's comment holds
    /// (<c>ShellRules.NameLengthExport</c>): it stores its first cell in the DLL's statics and returns 0. SAVE calls it
    /// with 18, the DLL's own value.</summary>
    public const string NameLengthExportName = "_SetNameLenMax@20";

    // One polygon set's statics: its points as the setters copy them, InitRect's interleaved copy of them (x, y of
    // point k of polygon p at 2(100p + k)), and its boxes (min x, min y, max x, max y).
    private sealed class PolygonSet(int polygons)
    {
        public readonly int[] X = new int[polygons * PointsPerPolygon];
        public readonly int[] Y = new int[polygons * PointsPerPolygon];
        public readonly int[] PointCounts = new int[polygons];
        public readonly int[] Points = new int[2 * polygons * PointsPerPolygon];
        public readonly int[] Boxes = new int[4 * polygons];
        public int Count;

        public bool BoxHolds(int polygon, int x, int y)
        {
            int box = 4 * polygon;
            return Boxes[box] <= x && x <= Boxes[box + 2] && Boxes[box + 1] <= y && y <= Boxes[box + 3];
        }
    }

    private AgercMapRules _rules = AgercMapRules.Classic;
    private PolygonSet _walls = new(Polygons);
    private readonly PolygonSet _lands = new(Polygons);
    private PolygonSet _events = new(Polygons);
    private int[] _wallCollides = new int[Polygons];            // _SetMapWallCr: a wall stops a move when its entry is 1
    private int[] _wallEvents = new int[Polygons];              // _SetMapWallEv (5.02): above 0, tested before the rest
    private readonly int[] _landIndices = new int[Polygons];    // _SetMapLandIdx: what _GetLand returns for each land
    private readonly int[] _landCollides = new int[Polygons];   // _SetMapLandCr (3.35E): a line that stops a move; 0 an area
    private int _mapWidth, _mapHeight;                          // _SetMapParams (3.35E)
    private int _fromX, _fromY, _toX, _toY, _radius, _radiusSquared;   // _SetChParams

    // ---- AGE 4.72's field symbols (agerc472_* in /fuukan/4.72/AGERC.DLL) ----

    private const int ScoutKinds = 100, Routes = 100, FieldSymbols = 10;
    // _SetLandEnMvLimit's table (200, 0x10276f30) and _SetMapWallThrough's (1000, 0x10277250) lie end to end, and the
    // first's setter copies 1000: one block holds both, a land's limit at its index and a wall's kind at 200 + it.
    private const int LandLimits = 200, WallThroughs = 1000, LandLimitCopy = 1000, WallThroughCopy = 200;

    // A symbol's flags (cell 8). Bit 0, the symbol is on the field, and bits 16 and 20 are FIELD's.
    private const int Chasing = 0x2, Moving = 0x4, Tracking = 0x8, RouteStep = 0x10, RouteBack = 0x20;
    private const int Triggered = 0x8000;

    // 5.02's limits (0x502f6f90) lie before the hint counts and the hints' x (0x502f72b0, 0x502f7440) instead, and its
    // walls' kinds (0x501b7238) after the walls' events: see SetLandLimits and LandLimit.

    private readonly int[] _scoutSights = new int[2 * ScoutKinds];   // [2k] the sight, [2k + 1] the lose distance
    private readonly int[] _scoutTypes = new int[ScoutKinds];        // 2: the lose distance runs from the start point
    private readonly int[] _scoutOptions = new int[ScoutKinds];      // bit 0 walls never stop it, 1 it sees all round,
                                                                     // 2 it looks around off a route
    private readonly int[] _scoutTrackWaits = new int[ScoutKinds];
    private readonly int[] _scoutSpeeds = new int[ScoutKinds];       // Mv: a step is (60 / fps) * Mv, 4 for <= 0
    private readonly int[] _scoutMoveTypes = new int[ScoutKinds];
    private readonly int[] _scoutMoveWaits = new int[ScoutKinds];
    private readonly int[] _scoutWallThroughs = new int[ScoutKinds];
    private readonly int[] _limitsAndThroughs = new int[LandLimits + WallThroughs];
    private readonly int[] _hintX = new int[Routes * PointsPerPolygon];
    private readonly int[] _hintY = new int[Routes * PointsPerPolygon];
    private readonly int[] _hintCounts = new int[Routes];
    private readonly int[] _symbolRoutes = new int[FieldSymbols];
    private readonly int[] _symbolScouts = new int[FieldSymbols];
    private readonly int[] _symbolBases = new int[FieldSymbols];
    private readonly int[] _symbolStartX = new int[FieldSymbols];
    private readonly int[] _symbolStartY = new int[FieldSymbols];

    // The DLL's own UCRT rand on the calling thread: seed 1, and nothing calls srand (crt_rand@0x1001d0f1).
    private uint _randState = 1;

    // The tables are the DLL's, so their sizes are its rules'. A session runs one DLL, whose first call shapes them.
    private void Shape(AgercMapRules rules)
    {
        if (rules == _rules) return;
        _rules = rules;
        _walls = new PolygonSet(rules.WallPolygons);
        _wallCollides = new int[rules.WallPolygons];
        _wallEvents = new int[rules.WallPolygons];
        _events = new PolygonSet(rules.EventPolygons);
    }

    /// <summary>What <see cref="NameLengthExportName"/> last stored: the full-width characters dialog 10's comment holds,
    /// or null while the DLL holds its own value.</summary>
    public int? NameLengthMax { get; private set; }

    /// <summary>Whether AGERC.DLL exports <paramref name="name"/>, as GetProcAddress finds it: the map functions, the
    /// shell's three, in a DLL that has it (<paramref name="nameLengthExport"/>) <see cref="NameLengthExportName"/>, and
    /// in one whose <paramref name="map"/> has them the field symbols' functions.</summary>
    public static bool HasExport(string name, bool nameLengthExport = false, AgercMapRules? map = null)
        => ShellExports.Contains(name)
           || (nameLengthExport && string.Equals(name, NameLengthExportName, StringComparison.Ordinal))
           || Find(name, map ?? AgercMapRules.Classic) != null;

    // The map function a DLL of these rules exports by that name, or null.
    private static Export? Find(string name, AgercMapRules rules)
    {
        if (rules.LandClashes) return LandFunctions.GetValueOrDefault(name);
        if (rules.WallEvents && string.Equals(name, WallEventExportName, StringComparison.Ordinal)) return WallEventFunction;
        return MapExports.GetValueOrDefault(name)
               ?? (rules.SymbolExports ? SymbolFunctions.GetValueOrDefault(name) : null);
    }

    /// <summary>The map exports' names, as a script binds them (FIELD.BIN binds all 17).</summary>
    public static IEnumerable<string> MapExportNames => MapExports.Keys;

    /// <summary>The field symbols' exports of AGE 4.72's DLL, which its FIELD.BIN binds after the 17.</summary>
    public static IEnumerable<string> SymbolExportNames => SymbolFunctions.Keys;

    /// <summary>The map exports of AGE 3.35E's DLL, which its BTL.BIN binds.</summary>
    public static IEnumerable<string> LandExportNames => LandFunctions.Keys;

    /// <summary>Call an export with the script's cells, as op 0x14d does: the export reads them and may change them in
    /// place. Native also passes the owner window, the count, a cell's address and a value, which no map function reads.
    /// <paramref name="rules"/> are the DLL's (the engine build's <c>ShellRules.Map</c>; null is
    /// <see cref="AgercMapRules.Classic"/>), which shape the tables at the first call.</summary>
    public AgercCallResult Call(string export, int[] cells, AgercMapRules? rules = null)
    {
        ArgumentNullException.ThrowIfNull(cells);
        rules ??= AgercMapRules.Classic;
        if (ShellExports.Contains(export))
            return new(AgercCallStatus.ShellExport, Detail: $"{export} is the shell's, which the port's menus stand for");
        if (string.Equals(export, NameLengthExportName, StringComparison.Ordinal))
        {
            if (cells.Length < 1)
                return new(AgercCallStatus.CellsTooShort, Detail: $"{export} reads cell 0 of {cells.Length}");
            NameLengthMax = cells[0];
            return new(AgercCallStatus.Done);
        }
        if (Find(export, rules) is not { } run)
            throw new ArgumentException($"AGERC has no export {export}.", nameof(export));
        Shape(rules);
        try
        {
            return new(AgercCallStatus.Done, run(this, new Cells(cells)));
        }
        catch (CellPastEnd past)
        {
            return new(AgercCallStatus.CellsTooShort,
                       Detail: $"{export} reads cell {past.Index}, and the script passed {cells.Length}");
        }
        catch (IndexOutOfRangeException)
        {
            return new(AgercCallStatus.OutsideTable, Detail: $"{export} indexes past one of the DLL's tables");
        }
        catch (ArithmeticException)
        {
            return new(AgercCallStatus.DivideFault, Detail: $"{export} divides by zero, or -2^31 by -1");
        }
    }

    // ---- the setters ----

    // Each copies its table's whole size from the cells, whatever count the script passed, and returns 0.
    private static int Copy(Cells cells, int[] table)
    {
        if (cells.Length < table.Length) throw new CellPastEnd(cells.Length);
        for (int i = 0; i < table.Length; i++) table[i] = cells[i];
        return 0;
    }

    // A count of cells into a table from start, whatever count the script passed.
    private static int CopyInto(Cells cells, int[] table, int start, int count)
    {
        if (cells.Length < count) throw new CellPastEnd(cells.Length);
        for (int i = 0; i < count; i++) table[start + i] = cells[i];
        return 0;
    }

    // _SetLandEnMvLimit: 1000 cells into a table of 200, so the rest land in what lies behind it: 4.72's wall-through
    // kinds, and 5.02's hint counts and hints' x.
    private int SetLandLimits(Cells cells)
    {
        if (!_rules.WallEvents) return CopyInto(cells, _limitsAndThroughs, 0, LandLimitCopy);
        if (cells.Length < LandLimitCopy) throw new CellPastEnd(cells.Length);
        for (int i = 0; i < LandLimitCopy; i++)
        {
            if (i < LandLimits) _limitsAndThroughs[i] = cells[i];
            else if (i < LandLimits + Routes) _hintCounts[i - LandLimits] = cells[i];
            else _hintX[i - LandLimits - Routes] = cells[i];
        }
        return 0;
    }

    // What a scout reads as the limit of a land index above 0, past the table too.
    private int LandLimit(int land)
    {
        if (!_rules.WallEvents || land < LandLimits) return _limitsAndThroughs[land];
        return land < LandLimits + Routes ? _hintCounts[land - LandLimits] : _hintX[land - LandLimits - Routes];
    }

    // _SetMapParams: the wall, land and event polygon counts.
    private int SetMapParams(Cells cells)
    {
        _walls.Count = cells[0];
        _lands.Count = cells[1];
        _events.Count = cells[2];
        return 0;
    }

    // AGE 3.35E's _SetMapParams (0x100011f0): the land count, and the map's width and height.
    private int SetLandMapParams(Cells cells)
    {
        _lands.Count = cells[0];
        _mapWidth = cells[1];
        _mapHeight = cells[2];
        return 0;
    }

    // _SetChParams, 3.35E's _SetEnParams: the move (from x, from y, to x, to y) and the radius, whose square the DLL keeps.
    private int SetChParams(Cells cells)
    {
        SetMove(cells[0], cells[1], cells[2], cells[3], cells[4]);
        return 0;
    }

    private void SetMove(int fromX, int fromY, int toX, int toY, int radius)
    {
        _fromX = fromX;
        _fromY = fromY;
        _toX = toX;
        _toY = toY;
        _radius = radius;
        _radiusSquared = unchecked(radius * radius);
    }

    // ---- _InitRect ----

    // Every polygon's interleaved points and box, wall, land and event sets in turn. The older DLLs reset each box's
    // minimums, but its maximums start from the box's last values, so a box only grows; one with no points keeps only
    // the reset. 4.72's (agerc472_InitRect@0x10008930) resets all four, so a box with no points is empty.
    private int InitRect()
    {
        bool resetsMaxima = _rules.InitRectResetsBoxes;
        InitRects(_walls, resetsMaxima);
        InitRects(_lands, resetsMaxima);
        InitRects(_events, resetsMaxima);
        return 0;
    }

    // AGE 3.35E's _InitMapLandRect (0x10001220): the older DLLs' code for the lands alone.
    private int InitLandRect()
    {
        InitRects(_lands, resetsMaxima: false);
        return 0;
    }

    private static void InitRects(PolygonSet set, bool resetsMaxima)
    {
        for (int p = 0; p < set.Count; p++)
        {
            int count = set.PointCounts[p];
            int box = 4 * p;
            set.Boxes[box] = int.MaxValue;
            set.Boxes[box + 1] = int.MaxValue;
            if (resetsMaxima)
            {
                set.Boxes[box + 2] = int.MinValue;
                set.Boxes[box + 3] = int.MinValue;
            }
            if (count <= 0) continue;
            int minX = int.MaxValue, minY = int.MaxValue, maxX = set.Boxes[box + 2], maxY = set.Boxes[box + 3];
            for (int k = 0; k < count; k++)
            {
                int at = unchecked(PointsPerPolygon * p + k);
                int x = set.X[at], y = set.Y[at];
                set.Points[2 * at] = x;
                set.Points[2 * at + 1] = y;
                if (x < minX) minX = x;
                if (maxX < x) maxX = x;
                if (y < minY) minY = y;
                if (maxY < y) maxY = y;
            }
            set.Boxes[box] = minX;
            set.Boxes[box + 1] = minY;
            set.Boxes[box + 2] = maxX;
            set.Boxes[box + 3] = maxY;
        }
    }

    // ---- the queries ----

    // _GetLand (x, y): the land index of the first land polygon whose box and outline hold the point; 0 for none. 5.02's
    // (agerc502_GetLand@0x50088ad0) passes a land whose index is not above 0, so it hides no land after it.
    private int GetLand(Cells cells) => LandAt(cells[0], cells[1]);

    private int LandAt(int x, int y)
    {
        for (int i = 0; i < _lands.Count; i++)
        {
            if (_rules.WallEvents && _landIndices[i] <= 0) continue;
            if (_lands.BoxHolds(i, x, y) && PointInPolygon(_lands, i, x, y)) return _landIndices[i];
        }
        return 0;
    }

    // _GetEv (x, y): the number of the first event polygon whose box and outline hold the point; 0 for none, so
    // polygon 0 cannot be told from none.
    private int GetEvent(Cells cells)
    {
        int x = cells[0], y = cells[1];
        for (int i = 0; i < _events.Count; i++)
            if (_events.BoxHolds(i, x, y) && PointInPolygon(_events, i, x, y)) return i;
        return 0;
    }

    // AGE 3.35E's _IsFall (0x10001790) of (x, y): 1 outside the map, a point on its far edges being inside; else the
    // index (_SetMapLandIdx) of the first area (Cr 0) that holds the point; 0 for none.
    private int IsFall(Cells cells)
    {
        int x = cells[0], y = cells[1];
        if (x < 0 || x > _mapWidth || y < 0 || y > _mapHeight) return 1;
        for (int i = 0; i < _lands.Count; i++)
            if (_landCollides[i] == 0 && _lands.BoxHolds(i, x, y) && PointInPolygon(_lands, i, x, y))
                return _landIndices[i];
        return 0;
    }

    // Which walls a move is tested against, and how many edges each has (see FindClash below).
    private int FindClash(Cells cells)
        => FindClash(_walls, WallOrder(cells[0]), p => _wallCollides[p] == 1 ? 1 : null, cells);

    // The walls from first on, in their order; for 5.02's (agerc502_FindClash@0x50088350) those with an event, then the
    // others.
    private IEnumerable<int> WallOrder(int first)
    {
        for (int p = first; p < _walls.Count; p++)
            if (!_rules.WallEvents || _wallEvents[p] > 0) yield return p;
        if (!_rules.WallEvents) yield break;
        for (int p = first; p < _walls.Count; p++)
            if (_wallEvents[p] <= 0) yield return p;
    }

    private static IEnumerable<int> From(int first, int count)
    {
        for (int p = first; p < count; p++) yield return p;
    }

    // AGE 3.35E's _FindClash (0x10001360): the same walk over the lands. A line (Cr not 0) is open. An area (Cr 0) counts
    // only with 1 in cell 7 and the index 1, one that a point falls into, and then its closing edge is tested too.
    private int FindLandClash(Cells cells)
        => FindClash(_lands, From(cells[0], _lands.Count), p => _landCollides[p] != 0 ? 1 : cells[7] == 1 && _landIndices[p] == 1 ? 0 : null, cells);

    // _FindClash (polygon, edge; out: polygon, edge, contact x, y, move end x, y, at an end): from the polygon and the
    // edge the cells name, the first edge of a set the move crosses, or whose distance from the move's end is at most the
    // radius. A polygon is tested when `untested` gives the number of its edges, at the end, that are left out (null skips
    // it), and the move's box, grown by the radius, reaches its box. A wall is tested when its Cr entry is 1, without its
    // closing edge (last point to first). Every polygon's edges start at the cells' edge, not only the first's. A crossing moves the move's end to the contact point and writes 0 for "at an end"; a near edge writes the
    // nearest point and 1 when that is one of the edge's ends.
    private int FindClash(PolygonSet set, IEnumerable<int> polygons, Func<int, int?> untested, Cells cells)
    {
        unchecked
        {
            // The segment test reads the move as the call found it; the arithmetic reads the statics.
            int fromX = _fromX, fromY = _fromY, toX = _toX, toY = _toY;
            foreach (int p in polygons)
            {
                if (untested(p) is not { } left) continue;
                int box = 4 * p;
                int r = _radius;
                if (!((_fromX + r >= set.Boxes[box] || _toX + r >= set.Boxes[box])
                      && (_fromX - r <= set.Boxes[box + 2] || _toX - r <= set.Boxes[box + 2])
                      && (_fromY + r >= set.Boxes[box + 1] || _toY + r >= set.Boxes[box + 1])
                      && (_fromY - r <= set.Boxes[box + 3] || _toY - r <= set.Boxes[box + 3])))
                    continue;
                int count = set.PointCounts[p];
                for (int k = cells[1]; k < count - left; k++)
                {
                    int j = (k + 1) % count;
                    int first = PointsPerPolygon * p + k, second = PointsPerPolygon * p + j;
                    int x1 = set.X[first], y1 = set.Y[first], x2 = set.X[second], y2 = set.Y[second];
                    int dx = x2 - x1, dy = y2 - y1;
                    int denominator = (_toX - _fromX) * dy - (_toY - _fromY) * dx;
                    if (denominator == 0) continue;
                    if (SegmentsCross(fromX, fromY, toX, toY,
                                      set.Points[2 * first], set.Points[2 * first + 1],
                                      set.Points[2 * second], set.Points[2 * second + 1]))
                    {
                        int numerator = (_fromY - y1) * dx - (_fromX - x1) * dy;
                        int contactX = (_toX - _fromX) * numerator / denominator + _fromX;
                        int contactY = (_toY - _fromY) * numerator / denominator + _fromY;
                        _toX = contactX;
                        _toY = contactY;
                        WriteClash(cells, p, k, contactX, contactY, atEnd: 0);
                        return 1;
                    }

                    // The point of the edge nearest the move's end. The DLL keeps the squared length and the end's
                    // projection as floats, each rounded once from its integer.
                    float lengthSquared = dy * dy + dx * dx;
                    float along = (y1 - _toY) * dy + (x1 - _toX) * dx;   // minus the projection
                    float projection = -along;
                    int nearX, nearY, atEnd = 1;
                    if (projection < 0)
                    {
                        nearX = x1;
                        nearY = y1;
                    }
                    else if (lengthSquared < projection)
                    {
                        nearX = x2;
                        nearY = y2;
                    }
                    else if (_rules.SseNearestPoint)
                    {
                        // SSE (agerc472_FindClash@0x100082f0): cvtsi2ss rounds x1 and dx to floats before the product
                        // and the difference.
                        float ratio = along / lengthSquared;
                        nearX = TruncateToInt((float)x1 - (float)((float)dx * ratio));
                        nearY = TruncateToInt((float)y1 - (float)((float)dy * ratio));
                        atEnd = 0;
                    }
                    else if (_rules.DoubleNearestPoint)
                    {
                        double ratio = (double)along / lengthSquared;
                        nearX = TruncateToInt(x1 - dx * ratio);
                        nearY = TruncateToInt(y1 - ratio * dy);
                        atEnd = 0;
                    }
                    else
                    {
                        float ratio = SinglePrecision.Divide(along, lengthSquared);
                        nearX = TruncateToInt(SinglePrecision.Subtract(x1, SinglePrecision.Multiply(dx, ratio)));
                        nearY = TruncateToInt(SinglePrecision.Subtract(y1, SinglePrecision.Multiply(ratio, dy)));
                        atEnd = 0;
                    }
                    int offX = nearX - _toX, offY = nearY - _toY;
                    if (offX * offX + offY * offY <= _radiusSquared)
                    {
                        WriteClash(cells, p, k, nearX, nearY, atEnd);
                        return 1;
                    }
                }
            }
            return 0;
        }
    }

    private void WriteClash(Cells cells, int polygon, int edge, int x, int y, int atEnd)
    {
        cells[0] = polygon;
        cells[1] = edge;
        cells[2] = x;
        cells[3] = y;
        cells[4] = _toX;
        cells[5] = _toY;
        cells[6] = atEnd;
    }

    // ---- AGE 4.72's _CalcSymParams ----

    // _CalcSymParams (agerc472_CalcSymParams@0x100070b0; docs/engine-re.md, "AGE 4.72's AGERC map"): one step of a field
    // symbol, an enemy marker. In: 0 fps, 1-2 the map's origin, 3-4 the leader, 5 the radius, 6 the symbol, 7 its hint,
    // 8 its flags, 9-10 its position times 100, 11 its facing, 12-13 its target, 14 its wait. Out: 7-14, and 15, 1 when
    // it started chasing in this call. Every float operation rounds to a float, as SSE's scalars do; RyuJIT computes a
    // float expression the same way, one rounding an operation and no fused multiply-add, and the expressions keep
    // native's operand order.
    private int CalcSymParams(Cells cells)
    {
        unchecked
        {
            // Native reads the cells and the symbol's tables in this order.
            float x = (float)cells[9] / 100f, y = (float)cells[10] / 100f;
            int fps = cells[0], symbol = cells[6], flags = cells[8], originX = cells[1];
            int scout = _symbolScouts[symbol];
            int originY = cells[2], playerX = cells[3], playerY = cells[4], radius = cells[5], hint = cells[7];
            int facing = cells[11], targetX = cells[12], targetY = cells[13], wait = cells[14];
            int route = _symbolRoutes[symbol];
            int entryFlags = flags, startedChase = 0;

            // 1. Sight: within its sight distance, in the half-plane it faces (all round with option bit 1), and the
            // leader not on a land scouts may not enter. It chases (move types 5 and 7: walks its route once) unless
            // its first step toward the leader falls on a land.
            if (_scoutSights[2 * scout] > 0 && (flags & Chasing) == 0)
            {
                float dx = (float)playerX - x, dy = (float)playerY - y;
                float squared = dy * dy + dx * dx;
                float distance = (float)Math.Sqrt(squared);
                if ((float)_scoutSights[2 * scout] > distance)
                {
                    bool spotted = (_scoutOptions[scout] & 2) != 0 || facing switch
                    {
                        0 => x - y > (float)(playerX - playerY),
                        1 => x > (float)playerX,
                        2 => y + x > (float)(playerX + playerY),
                        3 => y > (float)playerY,
                        4 => (float)(playerX - playerY) > x - y,
                        5 => (float)playerX > x,
                        6 => (float)(playerX + playerY) > y + x,
                        7 => (float)playerY > y,
                        _ => false,
                    };
                    int land = LandAt(playerX - originX, playerY - originY);
                    if (land > 0 && LandLimit(land) != 0) spotted = false;
                    float step = StepLength(fps, scout);
                    float stepX = dx, stepY = dy;
                    if (distance >= step)
                    {
                        stepY = dy * step / distance;
                        stepX = dx * step / distance;
                    }
                    int stepLand = LandAt(TruncateToInt(x - (float)originX + stepX),
                                          TruncateToInt(y - (float)originY + stepY));
                    if (stepLand <= 0 && spotted)
                        flags |= _scoutMoveTypes[scout] is 5 or 7 ? Triggered : Chasing;
                }
            }

            // 2. Losing the leader: beyond the lose distance (from the start point for type 2), or a wall between them
            // that the kind does not pass (never with option bit 0). Lost, it heads back to its route or its start.
            if (_scoutSights[2 * scout + 1] > 0 && (flags & Chasing) != 0)
            {
                int fromX, fromY;
                if (_scoutTypes[scout] == 2)
                {
                    fromX = _symbolStartX[symbol];
                    fromY = _symbolStartY[symbol];
                }
                else
                {
                    fromX = TruncateToInt(x);
                    fromY = TruncateToInt(y);
                }
                float ex = (float)(playerX - fromX), ey = (float)(playerY - fromY);
                float squared = ey * ey + ex * ex;
                float reach = (float)Math.Sqrt(squared);
                bool lost;
                if (!((float)_scoutSights[2 * scout + 1] > reach)) lost = true;
                else if ((_scoutOptions[scout] & 1) != 0) lost = false;
                else lost = WallBetween(x, y, originX, originY, playerX, playerY, radius, scout);
                if (_scoutTypes[scout] == 2)
                {
                    if (lost)
                    {
                        flags &= ~Chasing;
                        if ((entryFlags & Chasing) != 0)
                        {
                            (int backX, int backY) = WayBack(symbol, route, scout, hint, originX, originY);
                            if (Clashes(x, y, originX, originY, backX, backY, radius))
                            {
                                flags |= Tracking;
                                targetX = TruncateToInt(x);
                                targetY = TruncateToInt(y);
                            }
                            else
                            {
                                flags |= Moving;
                                if (_scoutTrackWaits[scout] > 0) wait = _scoutTrackWaits[scout];
                                else (targetX, targetY) = (backX, backY);
                            }
                        }
                    }
                }
                else if (lost)
                {
                    (int backX, int backY) = WayBack(symbol, route, scout, hint, originX, originY);
                    flags &= ~Chasing;
                    if (Clashes(x, y, originX, originY, backX, backY, radius)) flags |= Moving | Tracking;
                    else
                    {
                        flags &= ~Tracking;
                        if (_scoutTrackWaits[scout] > 0) wait = _scoutTrackWaits[scout];
                        else (targetX, targetY) = (backX, backY);
                    }
                }
                else
                {
                    flags |= Moving | Tracking;
                    targetX = playerX;
                    targetY = playerY;
                }
            }

            // 3. The idle wait: it counts down 1000 / fps a call, then the symbol takes its route's next hint by its move
            // type, or off a route with option bit 2 faces a random other way for 3000 ms.
            if ((flags & (Chasing | Moving | Tracking)) == 0)
            {
                bool expired = wait < 0;
                if (!expired)
                {
                    wait += -1000 / fps;
                    expired = wait < 0;
                }
                if (expired)
                {
                    if (_symbolBases[symbol] == 0 && _hintCounts[route] > 1 && _scoutMoveTypes[scout] > 0)
                    {
                        int count = _hintCounts[route];
                        int moveType = _scoutMoveTypes[scout];
                        int step;
                        switch (moveType)
                        {
                            case 1:
                                step = 1;
                                break;
                            case 2:
                                // Back and forth: it turns at the route's last hint and at its first.
                                if ((flags & RouteBack) != 0)
                                {
                                    if (hint == 0) flags &= ~RouteBack;
                                }
                                else if (hint == count - 1) flags |= RouteBack;
                                step = (flags & RouteBack) == 0 ? 1 : -1;
                                break;
                            case 4 or 5:
                                if (moveType == 5 && (flags & Triggered) == 0) goto Done;
                                step = 1;
                                if ((hint + 1) % count == 0)
                                {
                                    // The route's end: at the start point at once.
                                    hint = 0;
                                    targetX = _symbolStartX[symbol];
                                    targetY = _symbolStartY[symbol];
                                    x = (float)targetX;
                                    y = (float)targetY;
                                    goto Done;
                                }
                                break;
                            case 6 or 7:
                                if (moveType == 7 && (flags & Triggered) == 0) goto Done;
                                step = 1;
                                if ((hint + 1) % count == 0) goto Done;   // the route's end: it stays
                                break;
                            default:
                                step = Random(count - 1) + 1;   // another hint at random
                                break;
                        }
                        hint = (hint + step) % count;
                        flags |= Moving | RouteStep;
                        targetX = _hintX[PointsPerPolygon * route + hint] + originX;
                        targetY = _hintY[PointsPerPolygon * route + hint] + originY;
                    }
                    else if ((_scoutOptions[scout] & 4) != 0)
                    {
                        facing = (facing + 1 + Random(7)) % 8;
                        wait = 3000;
                    }
                }
            }

            // 4. The move: toward the leader while chasing, else toward the target, (60 / fps) * Mv a call. A chase stops
            // at a wall the kind does not pass, and a step onto a land scouts may not enter is not taken.
            if ((flags & (Chasing | Moving)) != 0)
            {
                if ((entryFlags & Chasing) == 0) startedChase = (flags & Chasing) != 0 ? 1 : 0;
                int goalX, goalY;
                if ((flags & Chasing) != 0)
                {
                    if ((_scoutOptions[scout] & 1) == 0
                        && WallBetween(x, y, originX, originY, playerX, playerY, radius, scout))
                        goto Done;
                    goalX = playerX;
                    goalY = playerY;
                }
                else
                {
                    goalX = targetX;
                    goalY = targetY;
                }
                float vx = (float)goalX - x, vy = (float)goalY - y;
                float squared = vy * vy + vx * vx;
                float distance = (float)Math.Sqrt(squared);
                float step = StepLength(fps, scout);
                if (distance >= step)
                {
                    vy = step * vy / distance;
                    vx = step * vx / distance;
                    facing = Direction8(vx, vy);
                }
                else
                {
                    // It arrives: a route's step starts the kind's wait there.
                    if (_scoutMoveTypes[scout] is 5 or 7) flags &= ~Triggered;
                    flags &= ~Moving;
                    if ((flags & RouteStep) != 0)
                    {
                        flags &= ~RouteStep;
                        wait = _scoutMoveWaits[scout];
                    }
                }
                int land = LandAt(TruncateToInt(x - (float)originX + vx), TruncateToInt(y - (float)originY + vy));
                if (land > 0 && LandLimit(land) != 0)
                {
                    flags &= ~(Chasing | Tracking);
                    int trackWait = _scoutTrackWaits[scout];
                    if (trackWait > 0)
                    {
                        flags &= ~Moving;
                        wait = trackWait;
                    }
                    else (targetX, targetY) = WayBack(symbol, route, scout, hint, originX, originY);
                }
                else
                {
                    x = vx + x;
                    y = vy + y;
                }
            }

        Done:
            cells[7] = hint;
            cells[8] = flags;
            cells[9] = TruncateToInt(x * 100f);
            cells[10] = TruncateToInt(y * 100f);
            cells[11] = facing;
            cells[12] = targetX;
            cells[13] = targetY;
            cells[14] = wait;
            cells[15] = startedChase;
            return 0;
        }
    }

    // A step's length: (60 / fps) * Mv, Mv 4 when the kind's is 0 or less. An fps of 0 is native's divide error.
    private float StepLength(int fps, int scout)
    {
        int speed = _scoutSpeeds[scout] > 0 ? _scoutSpeeds[scout] : 4;
        return unchecked(60 / fps * speed);
    }

    // Where a symbol heads back to: its route's current hint, in field coordinates, when it walks a route; else its
    // start point.
    private (int X, int Y) WayBack(int symbol, int route, int scout, int hint, int originX, int originY)
    {
        unchecked
        {
            if (_symbolBases[symbol] == 0 && _hintCounts[route] > 1 && _scoutMoveTypes[scout] > 0)
            {
                int at = PointsPerPolygon * route + hint;
                return (_hintX[at] + originX, _hintY[at] + originY);
            }
            return (_symbolStartX[symbol], _symbolStartY[symbol]);
        }
    }

    // _SetChParams with the symbol's map position, (toX, toY)'s and the radius, then _FindClash from wall 0, edge 0, as
    // the step calls them through their exports: the move they leave is the last one's.
    private bool Clashes(float x, float y, int originX, int originY, int toX, int toY, int radius, int[]? clash = null)
    {
        unchecked
        {
            SetMove(TruncateToInt(x - (float)originX), TruncateToInt(y - (float)originY), toX - originX, toY - originY,
                    radius);
            return FindClash(new Cells(clash ?? new int[8])) > 0;
        }
    }

    // Whether a wall stops the symbol on its way to (toX, toY): _FindClash finds one, and the wall's wall-through kind is
    // 0 or not the symbol's scout kind's.
    private bool WallBetween(float x, float y, int originX, int originY, int toX, int toY, int radius, int scout)
    {
        var clash = new int[8];
        if (!Clashes(x, y, originX, originY, toX, toY, radius, clash)) return false;
        int through = _limitsAndThroughs[LandLimits + clash[0]];
        return through == 0 || through != _scoutWallThroughs[scout];
    }

    // agerc_rand_mod@0x10006f80: the DLL's UCRT rand() % modulus, its state the calling thread's.
    private int Random(int modulus)
    {
        unchecked
        {
            _randState = _randState * 214013u + 2531011u;
            return (int)((_randState >> 16) & 0x7fff) % modulus;
        }
    }

    // agerc_direction8@0x10006ff0: the facing of a step, 1 left, 3 up, 5 right, 7 down (y grows downward); 0 for none or a
    // NaN.
    private static int Direction8(float dx, float dy)
    {
        if (dx < 0)
        {
            if (dy > 0) return 0;
            if (dy == 0) return 1;
            if (dy < 0) return 2;
        }
        if (dx == 0 && dy < 0) return 3;
        if (dx > 0)
        {
            if (dy < 0) return 4;
            if (dy == 0) return 5;
            if (dy > 0) return 6;
        }
        if (dx == 0 && dy > 0) return 7;
        return 0;
    }


    // ---- the geometry helpers (0x10004530, 0x10004570, 0x10004620) ----

    // Which side of the line through (x1, y1) and (x2, y2) the point (x3, y3) is on: 1 for one side, -1 for the
    // other and for the line itself. The products wrap at 32 bits.
    private static int Side(int x1, int y1, int x2, int y2, int x3, int y3)
        => unchecked((y3 - y1) * (x2 - x1) > (y2 - y1) * (x3 - x1)) ? 1 : -1;

    // Whether the segments (x1, y1)-(x2, y2) and (x3, y3)-(x4, y4) cross: neither's ends are both on one side of the
    // other's line.
    private static bool SegmentsCross(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
        => Side(x1, y1, x2, y2, x3, y3) * Side(x1, y1, x2, y2, x4, y4) < 1
           && Side(x3, y3, x4, y4, x1, y1) * Side(x3, y3, x4, y4, x2, y2) < 1;

    // Whether the polygon's outline holds the point: the segment from the point to (-1, -1) crosses an odd number of
    // its edges, the closing one included. The point count is read as 16 bits.
    private static bool PointInPolygon(PolygonSet set, int polygon, int x, int y)
    {
        int count = unchecked((ushort)set.PointCounts[polygon]);
        int start = 2 * PointsPerPolygon * polygon;
        int at = start;
        int crossings = 0;
        for (int edge = 0; edge < count - 1; edge++, at += 2)
            if (SegmentsCross(x, y, -1, -1, set.Points[at], set.Points[at + 1], set.Points[at + 2], set.Points[at + 3]))
                crossings++;
        if (SegmentsCross(x, y, -1, -1, set.Points[at], set.Points[at + 1], set.Points[start], set.Points[start + 1]))
            crossings++;
        return (crossings & 1) != 0;
    }

    // _ftol2 on an SSE2 processor: cvttsd2si, which truncates, and gives -2^31 for a value outside the int range.
    private static int TruncateToInt(double value)
    {
        double truncated = Math.Truncate(value);
        return truncated >= int.MinValue && truncated <= int.MaxValue ? (int)truncated : int.MinValue;
    }

    // ---- the cells ----

    // The script's cells as the export sees them: a read or write past them is native's export running past its copy.
    private sealed class Cells(int[] values)
    {
        public int Length => values.Length;

        public int this[int index]
        {
            get => index < values.Length ? values[index] : throw new CellPastEnd(index);
            set
            {
                if (index >= values.Length) throw new CellPastEnd(index);
                values[index] = value;
            }
        }
    }

    private sealed class CellPastEnd(int index) : Exception
    {
        public int Index { get; } = index;
    }
}
