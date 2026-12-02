using System.Text.Json;
using Ome.Engine.Hosting;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Ome.Mods.Linking;
using Ome.Mods.Packages;

/// <summary>
/// Milestone 2 of docs/superpowers/specs/2026-11-17-data-patches-design.md (plan §5.4, task 6), on the installed games:
/// a stage's part of a data file, delivered to the base mods' <c>tables.lua:apply_stage</c> at
/// <c>&lt;game&gt;.stage.loaded</c> while the installed FIELD runs headless from a booted session at a stage's start;
/// and a file with a stage part where that event is not raised. The stage parts' problems at boot are rows of
/// <see cref="FileProblems"/>.
/// </summary>
public sealed partial class DataPatchWorkspaceTests
{
    /// <summary>The game as <see cref="Game"/> gives it, or Kamidori's translated install.</summary>
    private static GateGame StageGame(string profile, bool translated)
    {
        GateGame game = Game(profile);
        if (!translated) return game;
        var (linkBase, scripts) = Kamidori(translated: true);
        return game with { Base = linkBase, Scripts = scripts };
    }

    /// <summary>The game's INIT2, then its FIELD at <paramref name="stage"/>'s start (the continue mode 0), headless,
    /// each run with a scripting native of its own from <paramref name="linked"/>, or with no mod. FIELD runs the stage's
    /// loaders, raises <c>stage.loaded</c> and places the units; it does not leave the field by itself, so it ends at
    /// the step limit.</summary>
    private GameSession AtStageStart(GateGame game, ModLinkResult? linked, int stage)
    {
        GameSession session = AtStageStart(game, linked, stage, out string? halt);
        Assert.Equal("STEP-LIMIT", halt);
        return session;
    }

    /// <param name="onFloor">Kamidori: start as if the party were out on the field already (<c>party_on_field</c> set),
    /// so FIELD skips the arrival scenes it would leave for first (<c>FIELD@0x1ef</c> to <c>0x304</c>), which a booted
    /// session's story state reaches at some floors.</param>
    private GameSession AtStageStart(GateGame game, ModLinkResult? linked, int stage, out string? halt, bool onFloor = false)
    {
        GameSession session = game.Boot(linked is null ? null : Native(linked, LuaErrorPolicy.Halt));
        session.Seed(Cell(game.Profile, "current_stage_id", 0), stage);
        session.Seed(Cell(game.Profile, "field_map_continue_mode", 0), 0);
        if (onFloor) session.Seed(Cell(game.Profile, "party_on_field", 0), 1);
        SceneResult field = session.RunScene(game.Scripts.RequireByName("FIELD.BIN"), game.Table, new HeadlessWaits(),
                                             provider: game.Scripts, build: game.Build,
                                             scripting: linked is null ? null : Native(linked, LuaErrorPolicy.Halt));
        halt = field.Halt;
        Assert.Equal(stage, session.Globals.GetValueOrDefault(Cell(game.Profile, "current_stage_id", 0)));
        return session;
    }

    /// <summary>Each cell of the stage's enemy table, by the shipped layout: every <c>stage_enemy_*</c> array.</summary>
    private static int[] StageEnemyCells(string profile)
    {
        using ModPackage baseMod = ShippedPackages.Open($"{profile}-base")!;
        return baseMod.BaseLayout!.Globals.Where(global => global.Name.StartsWith("stage_enemy_", StringComparison.Ordinal))
            .SelectMany(global => Enumerable.Range(global.Address, 30 * global.RowWidth)).ToArray();
    }

    /// <summary>The units FIELD has placed on the field. Himegari: every nonzero <c>entity_unit_definition_ids</c> cell.
    /// Kamidori: <c>battle_unit_unit_ids</c> of each enemy battle slot (10 to 49) whose state flags (<c>G[0x53c16]</c>,
    /// unnamed in the registry) have bit 0, which FIELD sets when it places a unit there (<c>FIELD@0xba1</c>); a slot it
    /// has not placed this floor may keep a unit from an earlier one.</summary>
    private static long[] PlacedEnemies(string profile, GameSession session)
    {
        if (profile == "himegari")
        {
            int entities = Cell(profile, "entity_unit_definition_ids", 0);
            return Enumerable.Range(entities, 50).Select(cell => session.Globals.GetValueOrDefault(cell))
                .Where(unit => unit != 0).ToArray();
        }
        const int BattleSlotStateFlags = 0x53c16;
        int units = Cell(profile, "battle_unit_unit_ids", 0);
        return Enumerable.Range(10, 40).Where(slot => (session.Globals.GetValueOrDefault(BattleSlotStateFlags + slot) & 1) != 0)
            .Select(slot => session.Globals.GetValueOrDefault(units + slot)).ToArray();
    }

    /// <summary>A stage and its slots, and another stage, for each game: the slot the file edits, the slot it edits at
    /// the other stage, and those slots' units as the stage's loaders write them.</summary>
    public static TheoryData<string, bool, int, int, int, long, long> Stages => new()
    {
        // Himegari's stage 1: slot 1 is the boss (unit 205), slots 2 and 3 are unit 200.
        { "himegari", false, 1, 2, 3, 200, 200 },
        // Kamidori's stage 51 (開けた涼風西湖畔): slots 2 and 3 are unit 402; on both installs.
        { "kamidori", false, 51, 2, 3, 402, 402 },
        { "kamidori", true, 51, 2, 3, 402, 402 },
    };

    [Theory]
    [Trait("Category", "Workspace")]
    [MemberData(nameof(Stages))]
    public void AStagePartIsAppliedAtTheInstalledFieldsLoadedEventAndAnotherStagesPartIsNot(
        string profile, bool translated, int stage, int slot, int otherSlot, long own, long otherOwn)
    {
        GateGame game = StageGame(profile, translated);
        int unit = Cell(profile, "stage_enemy_unit_id", slot), level = Cell(profile, "stage_enemy_min_level", slot);
        int other = Cell(profile, "stage_enemy_unit_id", otherSlot);
        GameSession plain = AtStageStart(game, null, stage);
        Assert.Equal((own, otherOwn), (plain.Globals.GetValueOrDefault(unit), plain.Globals.GetValueOrDefault(other)));

        // The file edits the stage's slot and, at the next stage, another slot.
        ModLinkResult linked = LinkedInOrder(game.Base, DataMod(profile, "test.stage", "stage.toml", $"""
            [stage.{stage}.enemy.{slot}]
            unit_id = 810
            min_level = 7

            [stage.{stage + 1}.enemy.{otherSlot}]
            unit_id = 834
            """));
        GameSession edited = AtStageStart(game, linked, stage);
        int[] cells = StageEnemyCells(profile);
        var before = cells.ToDictionary(cell => cell, cell => plain.Globals.GetValueOrDefault(cell));
        var after = cells.ToDictionary(cell => cell, cell => edited.Globals.GetValueOrDefault(cell));
        // The stage's part, and nothing of the other stage's: its slot keeps the stage's own unit.
        Assert.Equal(new Dictionary<int, long> { [unit] = 810, [level] = 7 }, Changed(before, after));
        Assert.Equal(otherOwn, edited.Globals.GetValueOrDefault(other));
        // FIELD placed the slot as the file left it. Kamidori's slot 2 of stage 51 is in a spawner's pool, which places
        // nothing at the floor's start; the example's test checks the placement on its slot 1.
        Assert.DoesNotContain(810, PlacedEnemies(profile, plain));
        if (profile == "himegari") Assert.Contains(810, PlacedEnemies(profile, edited));
        else Assert.DoesNotContain(810, PlacedEnemies(profile, edited));
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [InlineData("himegari", "example.stage-enemies", 1, 2, 810L, 3, 200L, 2, 834L, 202L,
                "unit.810.display_name: a string cell holds text the save can encode (code page 932); U+00E9 is not in it")]
    [InlineData("kamidori", "example.kamidori-stage-enemies", 51, 1, 761L, 3, 402L, 52, 762L, 631L,
                "unit.761.display_name: a string cell holds text the save can encode (code page 932); U+00E9 is not in it")]
    public void TheStageExamplesEditTheirSlotAndTheirMistakeTwinsAreReportedAtBoot(
        string profile, string example, int stage, int slot, long unit, int otherSlot, long otherOwn,
        int secondStage, long secondUnit, long secondOwn, string mistake)
    {
        // The example mods of oms/examples/mods/ that gate 8 drives (plan §5.3), linked and run headless here.
        GateGame game = Game(profile);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage Open(string id)
        {
            ModPackage mod = ModPackage.Open(Path.Combine(examples, id));
            _opened.Add(mod);
            return mod;
        }
        GameSession edited = AtStageStart(game, LinkedInOrder(game.Base, Open(example)), stage);
        Assert.Equal(unit, edited.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_unit_id", slot)));
        Assert.Equal(otherOwn, edited.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_unit_id", otherSlot)));
        Assert.Contains(unit, PlacedEnemies(profile, edited));

        // The example's second part, at its own stage: the other slot (3) holds the edit there, in place of the stage's
        // own unit, and FIELD places it at the stage's start (a slot whose random_selection_weight is 0).
        // In a booted session's story state Kamidori's stage 52 has scenes: an arrival scene, which the run skips by
        // starting on the floor, and one after the placement, for which FIELD leaves (G[0] 1, the mode 2) and the run ends.
        bool onFloor = profile == "kamidori";
        void Ended(GameSession session, string? halt)
        {
            if (onFloor) Assert.Equal(("exit", 1L), (halt, session.Globals.GetValueOrDefault(0)));
            else Assert.Equal("STEP-LIMIT", halt);
        }
        GameSession plainSecond = AtStageStart(game, null, secondStage, out string? plainHalt, onFloor);
        Ended(plainSecond, plainHalt);
        Assert.Equal(secondOwn, plainSecond.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_unit_id", otherSlot)));
        Assert.Equal(0, plainSecond.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_random_selection_weight", otherSlot)));
        GameSession second = AtStageStart(game, LinkedInOrder(game.Base, Open(example)), secondStage, out string? halt, onFloor);
        Ended(second, halt);
        Assert.Equal(secondUnit, second.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_unit_id", otherSlot)));
        Assert.Contains(secondUnit, PlacedEnemies(profile, second));
        Assert.DoesNotContain(secondUnit, PlacedEnemies(profile, plainSecond));

        // The twin's mistake is one no shape can say (plan §9.2), so the link takes the file and the boot refuses it.
        ModLinkResult twin = LinkedInOrder(game.Base, Open($"{example}-mistake"));
        Scripting native = Native(twin, LuaErrorPolicy.Continue);
        GameSession booted = game.Boot(native);
        string logged = Assert.Single(Logged(native, $"{example}-mistake"));
        Assert.Contains($"{example}-mistake data/stages.toml: 1 problem, so nothing of it is applied: {mistake}\n", logged,
                        StringComparison.Ordinal);
        // The port's status line shows this notice: the file once, then the problem's path.
        Assert.Equal($"Lua: {example}-mistake data/stages.toml failed: 1 problem, so nothing of it is applied: {mistake}",
                     native.LatestNotice);
        // Its stage, run as AtStageStart runs it, in a session of its own (one native serves one interpreter): there the
        // stage's delivery is the file's first, which refuses the file whole too, so the slot keeps the stage's own unit.
        // The port's run keeps one session from the boot, where the stage's delivery passes the file over
        // (tools/drive/scenarios/port/*-stage-enemies-mistake.steps).
        booted.Seed(Cell(profile, "current_stage_id", 0), stage);
        booted.Seed(Cell(profile, "field_map_continue_mode", 0), 0);
        Scripting atStage = Native(twin, LuaErrorPolicy.Continue);
        SceneResult field = booted.RunScene(game.Scripts.RequireByName("FIELD.BIN"), game.Table, new HeadlessWaits(),
                                            provider: game.Scripts, build: game.Build, scripting: atStage);
        Assert.Equal("STEP-LIMIT", field.Halt);
        Assert.Contains($"failed at {StagePartEvent(profile)}", Assert.Single(Logged(atStage, $"{example}-mistake")),
                        StringComparison.Ordinal);
        Assert.NotEqual(unit, booted.Globals.GetValueOrDefault(Cell(profile, "stage_enemy_unit_id", slot)));
        Assert.DoesNotContain(unit, PlacedEnemies(profile, booted));
    }

    /// <summary>The event a base mod applies a data file's stage part at: Kamidori's is raised wherever the game runs a
    /// stage's loaders (docs/superpowers/specs/2026-12-02-mod-stages-design.md, §2), Himegari's where the stage is
    /// played.</summary>
    private static string StagePartEvent(string profile)
        => profile == "kamidori" ? "kamidori.stage.layered" : $"{profile}.stage.loaded";

    /// <summary><paramref name="game"/>'s link base with another revision of <paramref name="script"/>, whose bytes no
    /// point names, so the events at its points are not raised in this install: FIELD's, the stage events.</summary>
    private static ModLinkBase WithAnotherRevision(GateGame game, string script = "FIELD.BIN")
    {
        Func<string, byte[]?> read = game.Base.ReadScript;
        return game.Base with
        {
            ReadScript = name =>
            {
                if (read(name) is not { } bytes || !name.Equals(script, StringComparison.OrdinalIgnoreCase)) return read(name);
                byte[] other = (byte[])bytes.Clone();
                other[^1] ^= 1;
                return other;
            },
        };
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [InlineData("himegari")]
    [InlineData("kamidori")]
    public void AFileWithAStagePartIsRefusedWholeWhereItsEventIsNotRaisedAndABootFileIsApplied(string profile)
    {
        GateGame game = Game(profile);
        GameSession plain = game.Boot(null);
        ModLinkResult linked = LinkedInOrder(WithAnotherRevision(game),
            DataMod(profile, "test.both", "both.toml", $"[unit.{game.Unit}]\nstats.max_hp = 150\n\n[stage.1.enemy.2]\nunit_id = 810\n"),
            DataMod(profile, "test.boot", "boot.toml", $"[unit.{game.Unit}]\nexperience_reward = 999\n"));
        string report = linked.Report.Render();
        // Kamidori's two events name FIELD's point among theirs, and an event is raised only where every point binds.
        string unraised = profile == "kamidori" ? "kamidori.stage.layered, kamidori.map.layered" : $"{profile}.stage.loaded";
        Assert.Contains($"kind {profile}.tables ({profile}-base), at {profile}.data.layered; not raised in this install: "
                        + unraised, report, StringComparison.Ordinal);

        Scripting native = Native(linked, LuaErrorPolicy.Continue);
        GameSession booted = game.Boot(native);
        // The boot file's value alone: nothing of the file with a stage part.
        Assert.Equal(new Dictionary<int, long> { [Cell(profile, "unit_experience_reward", game.Unit)] = 999 },
                     Changed(plain.Globals, booted.Globals));
        string logged = Assert.Single(Logged(native, "test.both"));
        Assert.StartsWith($"data/both.toml ({profile}-base tables.lua:apply_boot) failed at {profile}.data.layered at "
                          + $"{game.Layered}: test.both data/both.toml: 1 problem, so nothing of it is applied: "
                          + $"stage.1.enemy: stage_enemy is applied at {StagePartEvent(profile)}, which this install does "
                          + "not raise\nstack traceback:", logged);
    }

    // ------------------------------------------------------------------------------------- Kamidori's stage list

    /// <summary>A Lua mod of Kamidori that logs each <c>stage.loaded</c>, <c>stage.previewed</c> and
    /// <c>stage.layered</c> it is told of, by the event and its stage, and each <c>stage.list_opened</c>.</summary>
    private ModPackage StageLogger()
    {
        string folder = Path.Combine(_root, "test.stage-logger");
        Directory.CreateDirectory(Path.Combine(folder, "lua"));
        File.WriteAllText(Path.Combine(folder, "manifest.toml"), """
            omp = 3
            id = "test.stage-logger"
            name = "test.stage-logger"
            version = "1.0.0"

            [game]
            profile = "kamidori"
            target = "extended"

            [lua]
            api = 1

            [[requires]]
            id = "kamidori-base"
            version = ">=1.1, <2"

            [[hooks]]
            event = "kamidori.stage.loaded"
            handler = "logger.lua:on_stage"

            [[hooks]]
            event = "kamidori.stage.previewed"
            handler = "logger.lua:on_stage"

            [[hooks]]
            event = "kamidori.stage.layered"
            handler = "logger.lua:on_stage"

            [[hooks]]
            event = "kamidori.stage.list_opened"
            handler = "logger.lua:on_list"
            """);
        File.WriteAllText(Path.Combine(folder, "lua", "logger.lua"), """
            function on_stage(e) maid.log.info(e.event .. " " .. e.stage) end
            function on_list(e) maid.log.info(e.event) end
            """);
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    /// <summary>Kamidori's INIT2, then SELSTAGE as the world map opens it on <paramref name="stage"/>'s labyrinth,
    /// headless, each run with a scripting native of its own from <paramref name="linked"/>, or with no mod. The list
    /// holds the stages of the labyrinth that are available (<c>SELSTAGE@0x439</c>), and only
    /// <paramref name="stage"/> is marked so: the preview it opens with (<c>SELSTAGE@0x4d</c>) runs that stage's
    /// loaders. Then the list waits for input, so the run ends at the step limit.</summary>
    private GameSession AtStageList(GateGame game, ModLinkResult? linked, int stage, out Scripting? native)
    {
        const string Profile = "kamidori";
        GameSession session = game.Boot(linked is null ? null : Native(linked, LuaErrorPolicy.Halt));
        int labyrinth = (int)session.Globals.GetValueOrDefault(Cell(Profile, "stage_labyrinth_ids", stage));
        Assert.True(labyrinth > 0);
        session.Seed(Cell(Profile, "current_labyrinth_id", 0), labyrinth);
        session.Seed(Cell(Profile, "world_area_kinds", labyrinth), 1);           // a labyrinth: the list of its stages
        session.Seed(Cell(Profile, "stage_availability_flags", stage), 3);
        native = linked is null ? null : Native(linked, LuaErrorPolicy.Halt);
        SceneResult list = session.RunScene(game.Scripts.RequireByName("SELSTAGE.BIN"), game.Table, new HeadlessWaits(),
                                            provider: game.Scripts, build: game.Build, scripting: native);
        Assert.Equal("STEP-LIMIT", list.Halt);
        Assert.Equal(stage, session.Globals.GetValueOrDefault(Cell(Profile, "current_stage_id", 0)));
        return session;
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    [InlineData(false)]
    [InlineData(true)]
    public void TheStageListRaisesItsEventsAndAStagePartIsAppliedAtItsPreviewAndNoStageLoadedHandlerRuns(bool translated)
    {
        // Plan §12.6, the owner's decision of 2026-11-19: the stage list's preview is not a played stage, so it raises
        // an event of its own, kamidori.stage.previewed. The mod stages design (2026-12-02, §2) adds two: the list's
        // opening, and kamidori.stage.layered at every run of a stage's loaders, where kamidori-base applies a stage
        // part.
        GateGame game = StageGame("kamidori", translated);
        int slot = Cell("kamidori", "stage_enemy_unit_id", 1);
        GameSession plain = AtStageList(game, null, 51, out _);
        Assert.Equal(331, plain.Globals.GetValueOrDefault(slot));                 // ハルピュア

        ModLinkResult linked = LinkedInOrder(game.Base,
            DataMod("kamidori", "test.stage", "stage.toml", "[stage.51.enemy.1]\nunit_id = 761\n"), StageLogger());
        GameSession edited = AtStageList(game, linked, 51, out Scripting? native);
        Assert.Equal(761, edited.Globals.GetValueOrDefault(slot));                // 緑プテテット, in the preview
        // The list opened, then its preview's point raised stage.previewed and stage.layered; stage.loaded's handler
        // did not run.
        Assert.Equal(["kamidori.stage.list_opened", "kamidori.stage.previewed 51", "kamidori.stage.layered 51"],
                     Logged(native!, "test.stage-logger"));
        JsonElement delivery = Delivery(native!, "stage");
        Assert.Equal(("kamidori.stage.layered", "SELSTAGE.BIN@0x1408", "ok"),
                     (delivery.GetProperty("hook").GetString(), delivery.GetProperty("at").GetString(),
                      delivery.GetProperty("result").GetString()));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void TheFixedFloorExampleIsAWholeStageOnTheInstalledField()
    {
        // Mod stages design (2026-12-02), §3: example.kamidori-fixed-floor is a data file alone, and stage 40 is a
        // stage no loader of the game writes. FIELD runs the map's loaders and the stage's, kamidori-base applies the
        // file's map at kamidori.map.layered and its stage tables at kamidori.stage.layered, and FIELD goes on with
        // them: it copies the map into the live grid and places the file's enemies.
        GateGame game = Game("kamidori");
        const int Stage = 40;
        long At(GameSession session, string global, int index) => session.Globals.GetValueOrDefault(Cell("kamidori", global, index));
        GameSession plain = AtStageStart(game, null, Stage, out _);
        Assert.Equal((0L, 0L, 0L), (At(plain, "stage_enemy_unit_id", 1), At(plain, "floor_terrain_template", 2 * 53 + 2),
                                    At(plain, "current_floor_width_tiles", 0)));

        ModPackage example = ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.kamidori-fixed-floor"));
        _opened.Add(example);
        Assert.True(example.Manifest.Lua is null && example.Layout.Scripts.Count == 0 && example.Layout.Patches.Count == 0,
                    "the example is a data file alone");
        ModLinkResult linked = LinkedInOrder(game.Base, example);
        GameSession session = AtStageStart(game, linked, Stage);

        // The header, the texts, the slots and the party's tiles, as the file gives them.
        Assert.Equal((13339L, 13340L, 14L, 2L, 2L),
                     (At(session, "stage_background_texture_asset_ids", 0), At(session, "stage_background_texture_asset_ids", 1),
                      At(session, "stage_bgm_id", 0), At(session, "stage_victory_capture_object_slots", 0),
                      At(session, "stage_defeat_base_loss_mode", 0)));
        Assert.Equal("鉱脈の外れに残された、古い試掘の跡。", session.GlobalStrings.GetValueOrDefault(Cell("kamidori", "stage_description_lines", 0)));
        Assert.Equal("奥の拠点の制圧", session.GlobalStrings.GetValueOrDefault(Cell("kamidori", "stage_objective_texts", 0)));
        Assert.Equal("自軍拠点の陥落", session.GlobalStrings.GetValueOrDefault(Cell("kamidori", "stage_objective_texts", 6 + 3)));
        Assert.Equal("ステージクリア", session.GlobalStrings.GetValueOrDefault(Cell("kamidori", "stage_reward_condition_texts", 1)));
        Assert.Equal([1L, 1L, 8L, 0L], Enumerable.Range(1, 4).Select(slot => At(session, "stage_object_type_id", slot)));
        Assert.Equal([741L, 761L, 762L, 0L], Enumerable.Range(1, 4).Select(slot => At(session, "stage_enemy_unit_id", slot)));
        Assert.Equal([(2L, 1L), (1L, 1L), (3L, 1L), (2L, 2L), (1L, 2L), (3L, 2L), (0L, 0L)],
                     Enumerable.Range(1, 7).Select(slot => (At(session, "stage_ally_start_tile_x", slot), At(session, "stage_ally_start_tile_y", slot))));

        // The map: its size, and the grid's first rows in the template and in the live grid FIELD copied it into. Row 2
        // is the first row of tiles (room A's terrain 2, the door, room B's terrain 13), row 5 the door into room C.
        Assert.Equal((6L, 5L), (At(session, "current_floor_width_tiles", 0), At(session, "current_floor_height_tiles", 0)));
        foreach (string grid in new[] { "floor_terrain_template", "current_floor_terrain_grid" })
        {
            long[] Row(int row) => Enumerable.Range(1, 13).Select(column => At(session, grid, row * 53 + column)).ToArray();
            Assert.Equal([0L, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0], Row(1));
            Assert.Equal([0L, 2, 2, 2, 2, 2, 1, 13, 13, 13, 13, 13, 0], Row(2));
            Assert.Equal([0L, 2, 0, 2, 0, 2, 0, 13, 0, 13, 0, 13, 0], Row(3));
            Assert.Equal([0L, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0], Row(5));
            Assert.Equal([0L, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 0], Row(10));
            Assert.Equal([0L, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0], Row(11));
        }
        // FIELD placed the file's three enemies, none of them in a spawner's pool.
        long[] placed = PlacedEnemies("kamidori", session);
        Assert.Contains(741, placed);
        Assert.Contains(761, placed);
        Assert.Contains(762, placed);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void WhereOneRunOfTheStageLoadersIsNotKnownStageLayeredIsNotRaisedAndAStagePartIsRefusedWhole()
    {
        // An install whose SELSTAGE no point names: kamidori.stage.layered names the list's preview among its points,
        // and an event is raised only where every point binds, so it is not raised, which the report gives as it gives
        // any unraised event of a kind. A file with a stage part is refused whole, with the reason: a stage that the
        // field shows one way and the stage list another is not applied in part (mod stages design §2.3, which
        // supersedes the lenient case of data patches plan §12.6). The map's event does not name the list, and is raised.
        GateGame game = Game("kamidori");
        ModLinkResult linked = LinkedInOrder(WithAnotherRevision(game, "SELSTAGE.BIN"),
            DataMod("kamidori", "test.stage", "stage.toml", "[stage.51.enemy.2]\nunit_id = 810\n"));
        Assert.Contains("kind kamidori.tables (kamidori-base), at kamidori.data.layered and kamidori.map.layered; "
                        + "not raised in this install: kamidori.stage.layered", linked.Report.Render(), StringComparison.Ordinal);
        Assert.Contains(linked.Report.Lines, line => line.Class == ModReportClass.Note && line.Message.StartsWith(
            "kind kamidori.tables (kamidori-base): kamidori.stage.layered is not raised in this install, so its data files "
            + "are not delivered there, and each delivery lists it in contribution.unraised: ", StringComparison.Ordinal));
        foreach (string unraised in new[] { "kamidori.stage.layered", "kamidori.stage.previewed", "kamidori.stage.list_opened" })
            Assert.Contains(linked.Report.Lines, line => line.Class == ModReportClass.Note && line.Message.StartsWith(
                $"events/stage.toml: {unraised}: not raised in this install, so a mod that subscribes to it does "
                + "not link: ", StringComparison.Ordinal));

        Scripting native = Native(linked, LuaErrorPolicy.Continue);
        game.Boot(native);
        Assert.Contains("test.stage data/stage.toml: 1 problem, so nothing of it is applied: stage.51.enemy: stage_enemy is "
                        + "applied at kamidori.stage.layered, which this install does not raise",
                        Assert.Single(Logged(native, "test.stage")), StringComparison.Ordinal);
    }
}
