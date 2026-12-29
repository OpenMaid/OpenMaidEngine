using System.Text;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;

public sealed class GameProfileSelectionTests
{
    private static readonly GameCatalogIdentity HimegariIdentity =
        new("S4IC422", "姫狩りダンジョンマイスター");
    private static readonly GameCatalogIdentity KamidoriIdentity =
        new("S4IC433", "神採りアルケミーマイスター");

    [Fact]
    public void BuiltInManifestsExposeGameIdentityAndEngineAbiWithoutContentPaths()
    {
        GameProfileRegistry registry = GameProfileRegistry.BuiltIn;

        GameProfileManifest himegari = Assert.IsType<GameProfileManifest>(registry.Find("himegari"));
        Assert.Equal("SYS4", himegari.SysGenerationId);
        Assert.Equal("4.24J", himegari.EngineBuildId);
        Assert.Equal("SYS4422", himegari.EngineAbiId);
        Assert.Equal(["SYS4422"], himegari.ScriptRevisions);
        Assert.Equal("SYSTEM4.BIN", himegari.NaturalBootScript);
        Assert.Equal("himegari", himegari.PersistenceNamespace);
        Assert.True(himegari.PersistenceWritesEnabled);
        Assert.Equal(310, himegari.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal("姫狩りダンジョンマイスター", himegari.Persistence.GameId);
        Assert.Equal(["蟋ｫ迢ｩ繧翫ム繝ｳ繧ｸ繝ｧ繝ｳ繝槭う繧ｹ繧ｿ繝ｼ"], himegari.Persistence.LegacyGameIds);
        Assert.Equal([402459, 1, 789, 1, 1, 1], himegari.Persistence.BankDimensions.ToArray());
        Assert.Equal("res://config/japanese-text-rendering.json",
            himegari.MetadataReferences["portableTextRendering"]);
        DirectSceneDiagnosticPolicy himegariDiagnostics =
            Assert.IsType<DirectSceneDiagnosticPolicy>(himegari.DirectSceneDiagnostics);
        Assert.Equal(["INITCONFIG.BIN", "INIT2.BIN", "INIT.BIN"],
            himegariDiagnostics.DataBootstrapScripts);
        Assert.Equal([
            "SKINIT.BIN", "ITINIT.BIN", "EBINIT.BIN", "CGINIT.BIN", "MPINIT.BIN",
            "AFINIT.BIN", "CCINIT.BIN", "STINIT.BIN", "STINIT2.BIN",
        ], himegariDiagnostics.DataTableBootstrapScripts);
        DebugSceneLaunchPolicy debugLaunch =
            Assert.IsType<DebugSceneLaunchPolicy>(himegari.DebugSceneLaunch);
        Assert.Equal("SYSTEM4.BIN", debugLaunch.RootScript);
        Assert.Equal("TITLE.BIN", debugLaunch.CoordinatorScript);
        Assert.Equal(0x699, debugLaunch.PackedScriptIdAddress);
        Assert.Equal([new ProfileCellSeed(0x0, 1), new ProfileCellSeed(0xaba5c, -1), new ProfileCellSeed(0x62ccf, 0)],
            debugLaunch.CoordinatorWrites);   // TITLE's ＡＤＶデバッグ writes (TITLE@0x61b)
        Assert.True(himegari.Matches(HimegariIdentity));

        GameProfileManifest kamidori = Assert.IsType<GameProfileManifest>(registry.Find("kamidori"));
        Assert.Equal("SYS4", kamidori.SysGenerationId);
        Assert.Equal("4.33G", kamidori.EngineBuildId);
        Assert.Equal("SYS4433", kamidori.EngineAbiId);
        Assert.Equal(["SYS4433"], kamidori.ScriptRevisions);
        Assert.Equal("SYSTEM4.BIN", kamidori.NaturalBootScript);
        Assert.Equal("kamidori", kamidori.PersistenceNamespace);
        Assert.True(kamidori.PersistenceWritesEnabled);
        Assert.Equal(320, kamidori.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal("神採りアルケミーマイスター", kamidori.Persistence.GameId);
        Assert.Empty(kamidori.Persistence.LegacyGameIds);
        Assert.Equal([1037327, 1, 802, 1, 1, 1], kamidori.Persistence.BankDimensions.ToArray());
        Assert.Null(kamidori.Persistence.ReadOnlyReason);
        Assert.Null(kamidori.DirectSceneDiagnostics);
        Assert.Null(kamidori.DebugSceneLaunch);
        Assert.True(kamidori.Matches(KamidoriIdentity));
    }

    /// <summary>What a game's modding level leaves out is what its engine cannot do, and data files where its base mod takes
    /// none (docs/adding-a-game.md §1): a manifest that says more or less would tell a modder wrong.</summary>
    [Fact]
    public void AManifestsLimitsAreItsEnginesAndItsBaseMods()
    {
        foreach (GameProfileManifest game in GameProfileRegistry.BuiltIn.Profiles)
        {
            IReadOnlyList<string> limits = TestEngine.Of(game.Id).Limits;
            using Ome.Mods.Packages.ModPackage? baseMod = Ome.Mods.Packages.ShippedPackages.Open($"{game.Id}-base");
            if (game.Support.Modding == ModdingLevel.BaseMod && baseMod!.Manifest.Accepts.Count == 0)
                limits = [ModdingLimit.DataFiles, .. limits];
            Assert.Equal((game.Id, string.Join(", ", limits)), (game.Id, string.Join(", ", game.Support.Limits)));
        }
        Assert.Equal(["mod-state", "startup-scripts", "translation"], TestEngine.Of("maidinbunny").Limits);
        Assert.Empty(TestEngine.Of("bg2").Limits);
        Assert.Empty(TestEngine.Of("pg2").Limits);
        Assert.Empty(TestEngine.Of("kuutei").Limits);
        Assert.Empty(TestEngine.Of("reiki").Limits);
        Assert.Empty(TestEngine.Of("tayuuta").Limits);
        Assert.Empty(TestEngine.Of("mahosuku").Limits);
        Assert.Empty(TestEngine.Of("kozukuri").Limits);
    }

    /// <summary>15 of めいどいんばに～'s scripts run a cell's lower 16 bits, so a script past 65,535 would open another
    /// (docs/maidinbunny-data-tables.md).</summary>
    [Fact]
    public void TheHighestFileNumberIsWhatTheGamesScriptsLeaveOfIt()
    {
        Assert.Equal([("maidinbunny", 65535)], GameProfileRegistry.BuiltIn.Profiles.Where(game => game.HighestFileNumber != null)
            .Select(game => (game.Id, game.HighestFileNumber!.Value)));
        GameProfileManifest bunny = GameProfileRegistry.BuiltIn.Find("maidinbunny")!;
        foreach (int refused in new[] { 0, 0x1000000 })
            Assert.Throws<ArgumentException>(() => new GameProfileManifest(bunny.Id, bunny.DisplayTitle, bunny.CatalogIdentities,
                bunny.ScriptRevisions, bunny.SysGenerationId, bunny.EngineBuildId, bunny.EngineAbiId, bunny.NaturalBootScript, null,
                bunny.Persistence, highestFileNumber: refused));
    }

    /// <summary>創刻のアテリアル is at P3 and M2 (docs/adding-a-game.md): the engine names its install, reads all
    /// of it, has a handler for every opcode its scripts use and saves; its build is declared from 4.33G; script
    /// mods and text packages work for it, and its data tables are decoded and named. Its base mod is not built
    /// yet.</summary>
    [Fact]
    public void ArterialIsCompleteForPlayAndHasItsBaseMod()
    {
        GameProfileManifest arterial = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("arterial"));

        Assert.Equal(("SYS4", "4.38D", "SYS4438", "SYSTEM4.BIN"),
                     (arterial.SysGenerationId, arterial.EngineBuildId, arterial.EngineAbiId, arterial.NaturalBootScript));
        Assert.Equal(["SYS4438"], arterial.ScriptRevisions);
        Assert.True(arterial.Matches(new GameCatalogIdentity("S4IC438", "創刻のアテリアル")));
        Assert.Equal(new GameSupport(PlayLevel.Complete, ModdingLevel.BaseMod), arterial.Support);
        Assert.True(arterial.Support.IsPlayable);
        Assert.Equal(("P3", "M3"), (arterial.Support.PlayId, arterial.Support.ModdingId));
        Assert.Equal("none", new GameSupport(PlayLevel.Complete, ModdingLevel.None).ModdingId);
        // The launcher's art for it comes from the publisher's site, as the other two games' does.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu13/banner/banner_eu13_a.jpg", arterial.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu13/image/eu13_package.jpg", arterial.Launcher.Cover!.Url.ToString());
        // A game below P3 is still being added: the run says so, and the launcher does not offer it.
        Assert.False(new GameSupport(PlayLevel.Boots, ModdingLevel.None).IsPlayable);
        Assert.Equal(GameSupport.Supported, GameProfileRegistry.BuiltIn.Find("himegari")!.Support);
        Assert.Equal(GameSupport.Supported, GameProfileRegistry.BuiltIn.Find("kamidori")!.Support);
        Assert.Throws<InvalidOperationException>(() => GameSupport.Parse("P0", "none"));
        Assert.Throws<InvalidOperationException>(() => GameSupport.Parse("P3", null));
        Assert.Contains("'sound'; it takes data-files, mod-state,",
                        Assert.Throws<InvalidOperationException>(() => GameSupport.Parse("P3", "M3", ["sound"])).Message);
        Assert.Throws<InvalidOperationException>(() => GameSupport.Parse("P3", "M3", ["translation", "mod-state"]));
        // Its saves are on since a native save was read and loaded both ways (2026-11-19).
        Assert.True(arterial.PersistenceWritesEnabled);
        Assert.Null(arterial.Persistence.ReadOnlyReason);
        Assert.Equal(320, arterial.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([260993, 1, 231, 1, 1, 1], arterial.Persistence.BankDimensions.ToArray());
        Assert.Null(arterial.DirectSceneDiagnostics);
        Assert.Null(arterial.DebugSceneLaunch);
        Assert.Equal("SYS4438", Ome.Engine.Vm.EngineBuilds.ForProfile(arterial).AbiId);
    }

    /// <summary>戦女神VERITA is at P3 and M3 (docs/adding-a-game.md): every opcode has a handler, its build is declared
    /// from 4.24J, its saves load on native AGE and the port alike (tools/drive/scenarios/verita-save-load.steps), and
    /// its base mod, verita-base, names its cells, raises its events and applies its data files.</summary>
    [Fact]
    public void VeritaIsAddedFromHimegarisBuild()
    {
        GameProfileManifest verita = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("verita"));

        Assert.Equal(("SYS4", "4.24N", "SYS4424", "SYSTEM4.BIN"),
                     (verita.SysGenerationId, verita.EngineBuildId, verita.EngineAbiId, verita.NaturalBootScript));
        Assert.Equal(["SYS4424"], verita.ScriptRevisions);
        Assert.True(verita.Matches(new GameCatalogIdentity("S4IC424", "戦女神VERITA")));
        Assert.Equal(("P3", "M3"), (verita.Support.PlayId, verita.Support.ModdingId));
        Assert.True(verita.Support.IsPlayable);
        Assert.True(verita.PersistenceWritesEnabled);
        Assert.Null(verita.Persistence.ReadOnlyReason);
        Assert.Equal(310, verita.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([2525977, 1, 438, 1, 1, 1], verita.Persistence.BankDimensions.ToArray());
        Assert.Null(verita.DirectSceneDiagnostics);
        Assert.Null(verita.DebugSceneLaunch);
        // The publisher's banner and box art for the game (eu11), as for the other games.
        GameLauncherArt art = Assert.IsType<GameLauncherArt>(verita.Launcher);
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu11/banner_eu11a.jpg", art.Banner!.Url.AbsoluteUri);
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu11/eu11_package.jpg", art.Cover!.Url.AbsoluteUri);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(verita);
        Assert.Equal(("4.24N", "SYS4424"), (build.Id, build.AbiId));
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age424N, build);
    }

    /// <summary>戦女神ZERO is at P3 and M3 (docs/adding-a-game.md): the engine names its install, reads all of it, has a
    /// handler for every opcode its scripts use, boots it by its own route to SC0000's first page, and saves as native
    /// does; its scripts rebuild from Open Maid Script, its data tables are decoded and named (docs/bg0-data-tables.md),
    /// and its base mod carries their toolchain, its events and its data files' handlers. Its build is declared from
    /// 4.24J.</summary>
    [Fact]
    public void ZeroIsCompleteForPlayAndHasItsBaseMod()
    {
        GameProfileManifest zero = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("bg0"));

        Assert.Equal(("SYS4", "4.15D", "SYS4415", "SYSTEM4.BIN"),
                     (zero.SysGenerationId, zero.EngineBuildId, zero.EngineAbiId, zero.NaturalBootScript));
        Assert.Equal(["SYS4415"], zero.ScriptRevisions);
        Assert.True(zero.Matches(new GameCatalogIdentity("S4IC415", "戦女神ZERO")));
        Assert.Equal(("P3", "M3"), (zero.Support.PlayId, zero.Support.ModdingId));
        Assert.True(zero.Support.IsPlayable);
        // Each target loads the other's saves, and save-diff shows only the time (tools/drive/scenarios/bg0-save-load.steps).
        Assert.True(zero.PersistenceWritesEnabled);
        Assert.Null(zero.Persistence.ReadOnlyReason);
        Assert.Equal(300, zero.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([593923, 1, 224, 1, 1, 1], zero.Persistence.BankDimensions.ToArray());
        Assert.Null(zero.DirectSceneDiagnostics);
        Assert.Null(zero.DebugSceneLaunch);
        // The launcher's art for it comes from the publisher's site, as the other games' does.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu09/banner_eu09a.jpg", zero.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu09/package.jpg", zero.Launcher.Cover!.Url.ToString());
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(zero);
        Assert.Equal(("4.15D", "SYS4415"), (build.Id, build.AbiId));
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age415D, build);
        Assert.Equal(Ome.Engine.Vm.EngineBuilds.Age424J.Rules.Text, build.Rules.Text);
    }

    /// <summary>蒼海の皇女たち is at P3 and M3 (docs/adding-a-game.md): the engine names its install, reads all of it, has a
    /// handler for every opcode its scripts use, boots it by its own route to SC0100's first page, and saves as native
    /// does. At M3 its scripts rebuild from Open Maid Script, and its base mod raises its events and takes data files. Its
    /// build is declared from 4.15D. One of its scripts carries the next revision.</summary>
    [Fact]
    public void SoukaiIsAddedFromZerosBuild()
    {
        GameProfileManifest soukai = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("soukai"));

        Assert.Equal(("SYS4", "4.14A", "SYS4413", "SYSTEM4.BIN"),
                     (soukai.SysGenerationId, soukai.EngineBuildId, soukai.EngineAbiId, soukai.NaturalBootScript));
        Assert.Equal(["SYS4413", "SYS4414"], soukai.ScriptRevisions);
        Assert.True(soukai.Matches(new GameCatalogIdentity("S4IC413", "蒼海の皇女たち")));
        Assert.Equal(("P3", "M3"), (soukai.Support.PlayId, soukai.Support.ModdingId));
        Assert.True(soukai.Support.IsPlayable);
        // Each target loads the other's saves (tools/drive/scenarios/soukai-save-load.steps).
        Assert.True(soukai.PersistenceWritesEnabled);
        Assert.Null(soukai.Persistence.ReadOnlyReason);
        Assert.Equal(300, soukai.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([6316, 1, 211, 1, 1, 1], soukai.Persistence.BankDimensions.ToArray());
        Assert.Null(soukai.DirectSceneDiagnostics);
        Assert.Null(soukai.DebugSceneLaunch);
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/andv003.png", soukai.Launcher!.Cover!.Url.ToString());
        Assert.Null(soukai.Launcher.Banner);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(soukai);
        Assert.Equal(("4.14A", "SYS4413"), (build.Id, build.AbiId));
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age414A, build);
    }

    /// <summary>蒼海のヴァルキュリア is at P3 and M3 (docs/adding-a-game.md): the engine names its install, reads all of it, boots it
    /// by its own route and saves as native does; its scripts rebuild from Open Maid Script, and its base mod raises its events
    /// and takes data files. It runs Himegari's own engine build, though its catalog and its scripts carry 戦女神VERITA's revision, so the title and not
    /// the revision tells the installs apart.</summary>
    [Fact]
    public void SoukaivRunsOnHimegarisBuild()
    {
        GameProfileManifest soukaiv = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("soukaiv"));

        Assert.Equal(("SYS4", "4.24J", "SYS4422", "SYSTEM4.BIN"),
                     (soukaiv.SysGenerationId, soukaiv.EngineBuildId, soukaiv.EngineAbiId, soukaiv.NaturalBootScript));
        Assert.Equal(["SYS4424"], soukaiv.ScriptRevisions);
        Assert.True(soukaiv.Matches(new GameCatalogIdentity("S4IC424", "蒼海のヴァルキュリア")));
        Assert.False(soukaiv.Matches(new GameCatalogIdentity("S4IC424", "戦女神VERITA")));
        Assert.Equal(("P3", "M3"), (soukaiv.Support.PlayId, soukaiv.Support.ModdingId));
        Assert.True(soukaiv.Support.IsPlayable);
        // Each target loads the other's saves (tools/drive/scenarios/soukaiv-save-load.steps).
        Assert.True(soukaiv.PersistenceWritesEnabled);
        Assert.Null(soukaiv.Persistence.ReadOnlyReason);
        Assert.Equal(310, soukaiv.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([7318, 1, 221, 1, 1, 1], soukaiv.Persistence.BankDimensions.ToArray());
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/andv004.png", soukaiv.Launcher!.Cover!.Url.ToString());
        Assert.Null(soukaiv.Launcher.Banner);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age424J, Ome.Engine.Vm.EngineBuilds.ForProfile(soukaiv));
    }

    /// <summary>魔導巧殻 is at P3 and M1 (docs/adding-a-game.md): the engine names its install, reads all of it, has a
    /// handler for every opcode its scripts use, boots it by its own route to SC0000's first page, and saves as native
    /// does; its scripts rebuild from Open Maid Script, and its base mod carries their toolchain. Its build is declared
    /// from 4.38D.</summary>
    [Fact]
    public void KoukakuIsAddedFromArterialsBuild()
    {
        GameProfileManifest koukaku = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("koukaku"));

        Assert.Equal(("SYS4", "4.43B", "SYS4443", "SYSTEM4.BIN"),
                     (koukaku.SysGenerationId, koukaku.EngineBuildId, koukaku.EngineAbiId, koukaku.NaturalBootScript));
        Assert.Equal(["SYS4443"], koukaku.ScriptRevisions);
        Assert.True(koukaku.Matches(new GameCatalogIdentity("S4IC443", "魔導巧殻 ～闇の月女神は導国で詠う～")));
        Assert.Equal(("P3", "M3"), (koukaku.Support.PlayId, koukaku.Support.ModdingId));
        Assert.True(koukaku.Support.IsPlayable);
        // Its saves load on native AGE and the port alike (koukaku-save-load.steps, 2026-11-26).
        Assert.True(koukaku.PersistenceWritesEnabled);
        Assert.Null(koukaku.Persistence.ReadOnlyReason);
        Assert.Equal(320, koukaku.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([2169864, 88241, 433, 1, 1, 1], koukaku.Persistence.BankDimensions.ToArray());
        Assert.Null(koukaku.DirectSceneDiagnostics);
        Assert.Null(koukaku.DebugSceneLaunch);
        // The launcher's art for it comes from the publisher's site, as the other games' does.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu14/banner/banner_eu14_a.jpg",
            koukaku.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu14/image/eu14_package.jpg", koukaku.Launcher.Cover!.Url.ToString());
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(koukaku);
        Assert.Equal(("4.43B", "SYS4443"), (build.Id, build.AbiId));
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age443B, build);
        // 4.38D's text rules with 4.43B's two publisher changes (EngineBuilds.Age443B).
        Assert.Equal(Ome.Engine.Vm.EngineBuilds.Age438D.Rules.Text with
                     {
                         Ruby = Ome.Engine.Text.RubyRule.ShiftModesRaisedByTopPadding, LayoutPublishersGrowOnce = true,
                     },
                     build.Rules.Text);
    }

    /// <summary>天秤のLa DEA。 is at P3 and M3 (docs/adding-a-game.md): the engine names its install, reads all of it,
    /// has a handler for every opcode its scripts use, boots it by its own route to SC0000's first page, and saves as
    /// native does; its scripts rebuild from Open Maid Script, its data tables are decoded and named, and its base mod
    /// carries their toolchain, its events, a helper and the ladea.tables data kind. Its build is declared from
    /// 4.43B.</summary>
    [Fact]
    public void LaDeaIsAddedFromKoukakusBuild()
    {
        GameProfileManifest ladea = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("ladea"));

        Assert.Equal(("SYS4", "4.45D", "SYS4445", "SYSTEM4.BIN"),
                     (ladea.SysGenerationId, ladea.EngineBuildId, ladea.EngineAbiId, ladea.NaturalBootScript));
        Assert.Equal(["SYS4445"], ladea.ScriptRevisions);
        Assert.True(ladea.Matches(new GameCatalogIdentity("S4IC445", "天秤のLa DEA。 ～戦女神MEMORIA～")));
        Assert.Equal(("P3", "M3"), (ladea.Support.PlayId, ladea.Support.ModdingId));
        Assert.True(ladea.Support.IsPlayable);
        // Its saves load on native AGE and the port alike (ladea-save-load.steps, 2026-11-26).
        Assert.True(ladea.PersistenceWritesEnabled);
        Assert.Null(ladea.Persistence.ReadOnlyReason);
        Assert.Equal(320, ladea.Persistence.ExpectedPackedSaveVersion);
        Assert.Null(ladea.DirectSceneDiagnostics);
        Assert.Null(ladea.DebugSceneLaunch);
        // The launcher's art for it comes from the publisher's site, as the other games' does.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu15/banner/banner_eu15_a.jpg",
            ladea.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu15/image/eu15_package.jpg", ladea.Launcher.Cover!.Url.ToString());
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(ladea);
        Assert.Equal(("4.45D", "SYS4445"), (build.Id, build.AbiId));
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age445D, build);
    }

    /// <summary>神のラプソディ is being added (docs/adding-a-game.md): it runs and saves (P3), and its build is declared
    /// from 4.45D. Its catalog spells 神 with the compatibility ideograph U+FA19, as its SYS4INI.BIN header has it
    /// (cp932 0xFB7E, an IBM extension).</summary>
    [Fact]
    public void RhapsodyIsAddedFromLaDeasBuild()
    {
        GameProfileManifest rhapsody = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("rhapsody"));

        Assert.Equal(("SYS4", "4.46E", "SYS4446", "SYSTEM4.BIN"),
                     (rhapsody.SysGenerationId, rhapsody.EngineBuildId, rhapsody.EngineAbiId, rhapsody.NaturalBootScript));
        Assert.Equal(["SYS4446"], rhapsody.ScriptRevisions);
        Assert.True(rhapsody.Matches(new GameCatalogIdentity("S4IC446", "神のラプソディ")));
        Assert.False(rhapsody.Matches(new GameCatalogIdentity("S4IC446", "神のラプソディ")));
        Assert.Equal(("P3", "M3"), (rhapsody.Support.PlayId, rhapsody.Support.ModdingId));
        Assert.True(rhapsody.Support.IsPlayable);
        // Its saves load on native AGE and the port alike (rhapsody-save-load.steps, 2026-11-28).
        Assert.True(rhapsody.PersistenceWritesEnabled);
        Assert.Null(rhapsody.Persistence.ReadOnlyReason);
        Assert.Equal(320, rhapsody.Persistence.ExpectedPackedSaveVersion);
        // The launcher's art for it comes from the publisher's site; its banner is 200 × 40, La DEA's 600 × 120.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu16/banner/banner_eu16a.jpg",
            rhapsody.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu16/image/eu16_package.jpg",
            rhapsody.Launcher.Cover!.Url.ToString());
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(rhapsody);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age446E, build);
    }

    /// <summary>珊海王の円環 is being added (docs/adding-a-game.md): it is recognized (P1), reads nothing it would
    /// write, and its build is declared from 4.46E.</summary>
    [Fact]
    public void SankaiIsAddedFromRhapsodysBuild()
    {
        GameProfileManifest sankai = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("sankai"));

        Assert.Equal(("SYS4", "4.48I", "SYS4448", "SYSTEM4.BIN"),
                     (sankai.SysGenerationId, sankai.EngineBuildId, sankai.EngineAbiId, sankai.NaturalBootScript));
        Assert.Equal(["SYS4448"], sankai.ScriptRevisions);
        Assert.True(sankai.Matches(new GameCatalogIdentity("S4IC448", "珊海王の円環")));
        Assert.Equal(("P3", "M3"), (sankai.Support.PlayId, sankai.Support.ModdingId));
        Assert.True(sankai.Support.IsPlayable);
        // Its saves load on native AGE and the port alike (sankai-save-load.steps, 2026-11-28).
        Assert.True(sankai.PersistenceWritesEnabled);
        Assert.Null(sankai.Persistence.ReadOnlyReason);
        Assert.Equal(320, sankai.Persistence.ExpectedPackedSaveVersion);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(sankai);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age448I, build);
    }

    /// <summary>天結いキャッスルマイスター is complete (P3, docs/adding-a-game.md): its saves load both ways, its Live2D
    /// models draw, and its build is declared from 4.48I.</summary>
    [Fact]
    public void AmayuiIsAddedFromSankaisBuild()
    {
        GameProfileManifest amayui = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("amayui"));

        Assert.Equal(("SYS4", "4.60B", "SYS4450", "SYSTEM4.BIN"),
                     (amayui.SysGenerationId, amayui.EngineBuildId, amayui.EngineAbiId, amayui.NaturalBootScript));
        Assert.Equal(["SYS4450"], amayui.ScriptRevisions);
        Assert.True(amayui.Matches(new GameCatalogIdentity("S4IC450", "天結いキャッスルマイスター")));
        Assert.Equal(("P3", "M3"), (amayui.Support.PlayId, amayui.Support.ModdingId));
        Assert.True(amayui.Support.IsPlayable);
        Assert.True(amayui.PersistenceWritesEnabled);   // its saves match native's both ways (adding-a-game.md, step 7)
        Assert.Null(amayui.Persistence.ReadOnlyReason);
        Assert.Equal(320, amayui.Persistence.ExpectedPackedSaveVersion);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(amayui);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age460B, build);
    }

    /// <summary>封緘のグラセスタ is complete (P3, docs/adding-a-game.md): its saves load both ways, its AGERC map is
    /// 4.72's, and its build is declared from 4.60B.</summary>
    [Fact]
    public void FuukanIsAddedFromAmayuisBuild()
    {
        GameProfileManifest fuukan = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("fuukan"));

        Assert.Equal(("SYS4", "4.72", "SYS4472", "SYSTEM4.BIN"),
                     (fuukan.SysGenerationId, fuukan.EngineBuildId, fuukan.EngineAbiId, fuukan.NaturalBootScript));
        Assert.Equal(["SYS4472"], fuukan.ScriptRevisions);
        Assert.True(fuukan.Matches(new GameCatalogIdentity("S4IC472", "封緘のグラセスタ")));
        Assert.Equal(("P3", "M3"), (fuukan.Support.PlayId, fuukan.Support.ModdingId));
        Assert.True(fuukan.Support.IsPlayable);
        Assert.True(fuukan.PersistenceWritesEnabled);   // its saves match native's both ways (adding-a-game.md, step 7)
        Assert.Null(fuukan.Persistence.ReadOnlyReason);
        Assert.Equal(320, fuukan.Persistence.ExpectedPackedSaveVersion);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(fuukan);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age472, build);
        // The launcher's art for it comes from the publisher's site. Its banner, 4,141,316 bytes, is within the download
        // limit since that was raised for it.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu19/banner/banner_eu19a.jpg",
                     fuukan.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv019.png", fuukan.Launcher.Cover!.Url.ToString());
        Assert.True(4_141_316 <= Ome.Launcher.Core.ArtLimits.Defaults.DownloadBytes);
    }

    /// <summary>天結いラビリンスマイスター is supported (docs/adding-a-game.md): P3 and M3, its saves written as native
    /// writes them, and its build declared from 4.82J.</summary>
    [Fact]
    public void LabyrinthIsAddedFromTenmeisBuild()
    {
        GameProfileManifest labyrinth =
            Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("labyrinth"));

        Assert.Equal(("SYS4", "4.85Q", "SYS4485", "SYSTEM4.BIN"),
                     (labyrinth.SysGenerationId, labyrinth.EngineBuildId, labyrinth.EngineAbiId,
                      labyrinth.NaturalBootScript));
        Assert.Equal(["SYS4485"], labyrinth.ScriptRevisions);
        Assert.True(labyrinth.Matches(new GameCatalogIdentity("S4IC485", "天結いラビリンスマイスター")));
        Assert.Equal(("P3", "M3"), (labyrinth.Support.PlayId, labyrinth.Support.ModdingId));
        Assert.True(labyrinth.Support.IsPlayable);
        Assert.True(labyrinth.PersistenceWritesEnabled);   // its saves match native's both ways (adding-a-game.md, step 7)
        Assert.Null(labyrinth.Persistence.ReadOnlyReason);
        Assert.Equal(330, labyrinth.Persistence.ExpectedPackedSaveVersion);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(labyrinth);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age485Q, build);
        Assert.Equal("485Q", build.Rules.Saves.VersionStamp);
        // The launcher's art for it comes from the publisher's site, its banner and its cover, each with its logo.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu21/banner/banner_eu21a.jpg",
                     labyrinth.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv021.png", labyrinth.Launcher.Cover!.Url.ToString());
    }

    /// <summary>天冥のコンキスタ is being added (docs/adding-a-game.md): it is recognized (P1), reads nothing it would
    /// write, and its build is declared from 4.72.</summary>
    [Fact]
    public void TenmeiIsAddedFromFuukansBuild()
    {
        GameProfileManifest tenmei = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("tenmei"));

        Assert.Equal(("SYS4", "4.82J", "SYS4482", "SYSTEM4.BIN"),
                     (tenmei.SysGenerationId, tenmei.EngineBuildId, tenmei.EngineAbiId, tenmei.NaturalBootScript));
        Assert.Equal(["SYS4482"], tenmei.ScriptRevisions);
        Assert.True(tenmei.Matches(new GameCatalogIdentity("S4IC482", "天冥のコンキスタ")));
        Assert.Equal(("P3", "M3"), (tenmei.Support.PlayId, tenmei.Support.ModdingId));
        Assert.True(tenmei.Support.IsPlayable);
        Assert.True(tenmei.PersistenceWritesEnabled);   // its saves match native's both ways (adding-a-game.md, step 7)
        Assert.Null(tenmei.Persistence.ReadOnlyReason);
        Assert.Equal(330, tenmei.Persistence.ExpectedPackedSaveVersion);
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(tenmei);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age482J, build);
        // The launcher's art for it comes from the publisher's site, its banner and its cover.
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu20/banner/banner_eu20a.jpg",
                     tenmei.Launcher!.Banner!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv020.png", tenmei.Launcher.Cover!.Url.ToString());
    }

    /// <summary>めいどいんばに～, the first SYS3 game, is complete (P3, docs/adding-a-game.md): every opcode has a
    /// handler, its saves load both ways and are the banks alone, and its build has no parent. Its base mod has the script
    /// toolchain, the events and the helpers (M3) and no data kind.</summary>
    [Fact]
    public void MaidInBunnyIsAddedWithItsOwnGeneration()
    {
        GameProfileManifest bunny =
            Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("maidinbunny"));

        Assert.Equal(("SYS3", "0.87D", "SYS3087", "SYSTEM3.BIN"),
                     (bunny.SysGenerationId, bunny.EngineBuildId, bunny.EngineAbiId, bunny.NaturalBootScript));
        Assert.Equal(["SYS3087"], bunny.ScriptRevisions);
        Assert.True(bunny.Matches(new GameCatalogIdentity("S3IC087", "めいどいんばに～")));
        Assert.Equal(("P3", "M3"), (bunny.Support.PlayId, bunny.Support.ModdingId));
        Assert.Equal(["data-files", "mod-state", "startup-scripts", "translation"], bunny.Support.Limits);
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eucd002.png", bunny.Launcher!.Cover!.Url.ToString());
        Assert.Null(bunny.Launcher.Banner);
        Assert.True(bunny.Support.IsPlayable);
        Assert.True(bunny.PersistenceWritesEnabled);
        Assert.False(bunny.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(100, bunny.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([7557, 1, 1, 25, 1, 1], bunny.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age087D, Ome.Engine.Vm.EngineBuilds.ForProfile(bunny));
        Assert.All(GameProfileRegistry.BuiltIn.Profiles.Where(profile => profile.SysGenerationId == "SYS4"),
                   profile => Assert.True(profile.Persistence.CatalogStatesSaveVersion));
    }

    /// <summary>戦女神2, the second SYS3 game: every opcode has a handler and it saves (P3; docs/adding-a-game.md), its
    /// scripts rebuild from Open Maid Script, and its base mod carries their toolchain (M1). Its scripts have two
    /// revisions, and its build is 4.15D's child, of another generation.</summary>
    [Fact]
    public void IkusaMegami2IsAddedBesideMaidInBunny()
    {
        GameProfileManifest bg2 = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("bg2"));

        Assert.Equal(("SYS3", "3.37C", "SYS3288", "SYSTEM3.BIN"),
                     (bg2.SysGenerationId, bg2.EngineBuildId, bg2.EngineAbiId, bg2.NaturalBootScript));
        Assert.Equal(["SYS3288", "SYS3290"], bg2.ScriptRevisions);
        Assert.True(bg2.Matches(new GameCatalogIdentity("S3IC288", "戦女神2")));
        Assert.Equal(("P3", "M3"), (bg2.Support.PlayId, bg2.Support.ModdingId));
        Assert.True(bg2.Support.IsPlayable);
        // The publisher's site has the box art of its 2002 edition and no banner for this game.
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv004.png", bg2.Launcher!.Cover!.Url.ToString());
        Assert.Null(bg2.Launcher.Banner);
        Assert.Equal(["E5BF6040-BE4F-4E2D-B1B9-705D159241E0"], bg2.InstallerKeys);
        Assert.True(bg2.PersistenceWritesEnabled);
        Assert.Null(bg2.Persistence.ReadOnlyReason);
        Assert.True(bg2.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(200, bg2.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([163370, 1, 903, 1, 1, 1], bg2.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age337C, Ome.Engine.Vm.EngineBuilds.ForProfile(bg2));
    }

    /// <summary>幻燐の姫将軍2, the third SYS3 game (docs/adding-a-game.md): it plays, saves and loads (P3), its scripts
    /// rebuild from Open Maid Script, and its base mod carries their toolchain, events, helpers and data kind (M3). Its
    /// build is 3.37C's child, and its install is the first of SYS3 with an append.</summary>
    [Fact]
    public void GenrinNoKishougun2IsAddedBesideIkusaMegami2()
    {
        GameProfileManifest pg2 = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("pg2"));

        Assert.Equal(("SYS3", "3.09H", "SYS3309", "SYSTEM3.BIN"),
                     (pg2.SysGenerationId, pg2.EngineBuildId, pg2.EngineAbiId, pg2.NaturalBootScript));
        Assert.Equal(["SYS3309"], pg2.ScriptRevisions);
        Assert.True(pg2.Matches(new GameCatalogIdentity("S3IC309", "幻燐の姫将軍2")));
        Assert.Equal(("P3", "M3"), (pg2.Support.PlayId, pg2.Support.ModdingId));
        Assert.True(pg2.Support.IsPlayable);
        // The publisher's site has the box art of its 2003 edition and no banner for this game.
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv005.png", pg2.Launcher!.Cover!.Url.ToString());
        Assert.Null(pg2.Launcher.Banner);
        Assert.True(pg2.PersistenceWritesEnabled);
        Assert.Null(pg2.Persistence.ReadOnlyReason);
        Assert.True(pg2.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(200, pg2.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([140110, 1, 1404, 1, 1, 1], pg2.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age309H, Ome.Engine.Vm.EngineBuilds.ForProfile(pg2));
    }

    /// <summary>幻燐の姫将軍2's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    public void InstalledGenrinNoKishougun2SelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("pg2");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("pg2");
    }

    /// <summary>空帝戦騎, the fourth SYS3 game (docs/adding-a-game.md): it plays, saves and loads (P3), its scripts rebuild
    /// from Open Maid Script, and its base mod carries their toolchain, events, helpers and data kind (M3). Its build is
    /// 3.09H's child.</summary>
    [Fact]
    public void KuuteiSenkiIsAddedBesideGenrinNoKishougun2()
    {
        GameProfileManifest kuutei = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("kuutei"));

        Assert.Equal(("SYS3", "3.21F", "SYS3321", "SYSTEM3.BIN"),
                     (kuutei.SysGenerationId, kuutei.EngineBuildId, kuutei.EngineAbiId, kuutei.NaturalBootScript));
        Assert.Equal(["SYS3321"], kuutei.ScriptRevisions);
        Assert.True(kuutei.Matches(new GameCatalogIdentity("S3IC321", "空帝戦騎")));
        Assert.Equal(("P3", "M3"), (kuutei.Support.PlayId, kuutei.Support.ModdingId));
        // The publisher's site has the box art and no banner for this game.
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv006.png", kuutei.Launcher!.Cover!.Url.ToString());
        Assert.Null(kuutei.Launcher.Banner);
        Assert.True(kuutei.Support.IsPlayable);
        Assert.True(kuutei.PersistenceWritesEnabled);
        Assert.Null(kuutei.Persistence.ReadOnlyReason);
        Assert.True(kuutei.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(200, kuutei.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([42773, 1, 306, 1, 1, 1], kuutei.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age321F, Ome.Engine.Vm.EngineBuilds.ForProfile(kuutei));
    }

    /// <summary>空帝戦騎's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    public void InstalledKuuteiSenkiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("kuutei");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("kuutei");
    }

    /// <summary>冥色の隷姫, the fifth SYS3 game (docs/adding-a-game.md): it plays, saves and loads (P3), its scripts rebuild
    /// from Open Maid Script, and its base mod carries their toolchain, events, helpers and data kind (M3). Its build is
    /// 3.37C's child.</summary>
    [Fact]
    public void MeishokuNoReikiIsAddedBesideIkusaMegami2()
    {
        GameProfileManifest reiki = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("reiki"));

        Assert.Equal(("SYS3", "3.30D", "SYS3324", "SYSTEM3.BIN"),
                     (reiki.SysGenerationId, reiki.EngineBuildId, reiki.EngineAbiId, reiki.NaturalBootScript));
        Assert.Equal(["SYS3324"], reiki.ScriptRevisions);
        Assert.True(reiki.Matches(new GameCatalogIdentity("S3IC324", "冥色の隷姫")));
        Assert.Equal(("P3", "M3"), (reiki.Support.PlayId, reiki.Support.ModdingId));
        // The publisher's site has the box art and no banner for this game.
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv007.png", reiki.Launcher!.Cover!.Url.ToString());
        Assert.Null(reiki.Launcher.Banner);
        Assert.True(reiki.Support.IsPlayable);
        Assert.True(reiki.PersistenceWritesEnabled);
        Assert.Null(reiki.Persistence.ReadOnlyReason);
        Assert.True(reiki.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(210, reiki.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([158436, 1, 116, 1, 1, 1], reiki.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age330D, Ome.Engine.Vm.EngineBuilds.ForProfile(reiki));
    }

    /// <summary>冥色の隷姫's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "reiki")]
    public void InstalledMeishokuNoReikiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("reiki");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("reiki");
    }

    /// <summary>峰深き瀬にたゆたう唄, the sixth SYS3 game (docs/adding-a-game.md): it plays, saves and loads (P3), its
    /// scripts rebuild from Open Maid Script, and its base mod carries their toolchain, events, helpers and data kind
    /// (M3). Its catalog is of 冥色の隷姫's revision, so the title tells the two apart.</summary>
    [Fact]
    public void MinefukakiSeNiTayutauUtaIsAddedBesideMeishokuNoReiki()
    {
        GameProfileManifest tayuuta = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("tayuuta"));

        Assert.Equal(("SYS3", "3.32I", "SYS3324", "SYSTEM3.BIN"),
                     (tayuuta.SysGenerationId, tayuuta.EngineBuildId, tayuuta.EngineAbiId, tayuuta.NaturalBootScript));
        Assert.Equal(["SYS3324"], tayuuta.ScriptRevisions);
        Assert.True(tayuuta.Matches(new GameCatalogIdentity("S3IC324", "峰深き瀬にたゆたう唄")));
        Assert.False(tayuuta.Matches(new GameCatalogIdentity("S3IC324", "冥色の隷姫")));
        Assert.False(GameProfileRegistry.BuiltIn.Find("reiki")!.Matches(new GameCatalogIdentity("S3IC324", "峰深き瀬にたゆたう唄")));
        Assert.Equal(("P3", "M3"), (tayuuta.Support.PlayId, tayuuta.Support.ModdingId));
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv008.png", tayuuta.Launcher!.Cover!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu08/banner_eu08a.jpg", tayuuta.Launcher.Banner!.Url.ToString());
        Assert.True(tayuuta.Support.IsPlayable);
        Assert.True(tayuuta.PersistenceWritesEnabled);
        Assert.Null(tayuuta.Persistence.ReadOnlyReason);
        Assert.True(tayuuta.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(210, tayuuta.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([504510, 1, 1903, 1, 1, 1], tayuuta.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age332I, Ome.Engine.Vm.EngineBuilds.ForProfile(tayuuta));
    }

    /// <summary>峰深き瀬にたゆたう唄's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tayuuta")]
    public void InstalledMinefukakiSeNiTayutauUtaSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("tayuuta");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("tayuuta");
    }

    /// <summary>魔法が世界を救います！, the seventh SYS3 game and the first of the Anastasia brand
    /// (docs/adding-a-game.md): it plays, saves and loads (P3), its scripts rebuild from Open Maid Script, and its base
    /// mod carries their toolchain, events, helpers and data kind (M3). Two games have its catalog's revision, so the
    /// title tells the three apart.</summary>
    [Fact]
    public void MahouGaSekaiOSukuimasuIsAddedBesideTheGamesOfItsRevision()
    {
        GameProfileManifest mahosuku = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("mahosuku"));

        Assert.Equal(("SYS3", "3.32A", "SYS3324", "SYSTEM3.BIN"),
                     (mahosuku.SysGenerationId, mahosuku.EngineBuildId, mahosuku.EngineAbiId, mahosuku.NaturalBootScript));
        Assert.Equal(["SYS3324"], mahosuku.ScriptRevisions);
        var identity = new GameCatalogIdentity("S3IC324", "魔法が世界を救います！");
        Assert.Equal(["mahosuku"], GameProfileRegistry.BuiltIn.Profiles.Where(profile => profile.Matches(identity)).Select(profile => profile.Id));
        Assert.False(mahosuku.Matches(new GameCatalogIdentity("S3IC324", "峰深き瀬にたゆたう唄")));
        Assert.Equal(("P3", "M3"), (mahosuku.Support.PlayId, mahosuku.Support.ModdingId));
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/andv001.png", mahosuku.Launcher!.Cover!.Url.ToString());
        Assert.Null(mahosuku.Launcher.Banner);
        Assert.True(mahosuku.Support.IsPlayable);
        Assert.True(mahosuku.PersistenceWritesEnabled);
        Assert.Null(mahosuku.Persistence.ReadOnlyReason);
        Assert.True(mahosuku.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(210, mahosuku.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([3248, 1, 102, 1, 1, 1], mahosuku.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age332A, Ome.Engine.Vm.EngineBuilds.ForProfile(mahosuku));
    }

    /// <summary>魔法が世界を救います！'s workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "mahosuku")]
    public void InstalledMahouGaSekaiOSukuimasuSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("mahosuku");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("mahosuku");
    }

    /// <summary>みんな大好き子づくりばんちょう, the eighth SYS3 game and the second of the Anastasia brand
    /// (docs/adding-a-game.md): it plays, saves and loads (P3), its scripts rebuild from Open Maid Script, and its base
    /// mod raises its events and takes data files (M3). Its build is 3.37C's child.</summary>
    [Fact]
    public void MinnaDaisukiKozukuriBanchouIsAddedBesideIkusaMegami2()
    {
        GameProfileManifest kozukuri = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("kozukuri"));

        Assert.Equal(("SYS3", "3.35E", "SYS3335", "SYSTEM3.BIN"),
                     (kozukuri.SysGenerationId, kozukuri.EngineBuildId, kozukuri.EngineAbiId, kozukuri.NaturalBootScript));
        Assert.Equal(["SYS3335"], kozukuri.ScriptRevisions);
        Assert.True(kozukuri.Matches(new GameCatalogIdentity("S3IC335", "みんな大好き子づくりばんちょう")));
        Assert.Equal(("P3", "M3"), (kozukuri.Support.PlayId, kozukuri.Support.ModdingId));
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/andv002.png", kozukuri.Launcher!.Cover!.Url.ToString());
        Assert.Null(kozukuri.Launcher.Banner);
        Assert.True(kozukuri.Support.IsPlayable);
        Assert.True(kozukuri.PersistenceWritesEnabled);
        Assert.Null(kozukuri.Persistence.ReadOnlyReason);
        Assert.True(kozukuri.Persistence.CatalogStatesSaveVersion);
        Assert.Equal(210, kozukuri.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([9045, 1, 103, 1, 1, 1], kozukuri.Persistence.BankDimensions.ToArray());
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age335E, Ome.Engine.Vm.EngineBuilds.ForProfile(kozukuri));
    }

    /// <summary>みんな大好き子づくりばんちょう's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kozukuri")]
    public void InstalledMinnaDaisukiKozukuriBanchouSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("kozukuri");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("kozukuri");
    }

    /// <summary>百千の定にかわたれし剋, the first SYS5 game, is at P3 and M3 (docs/adding-a-game.md): its core loop and its saves
    /// are native's, and its base mod raises its events and takes data files. Its build is 4.85Q's child.</summary>
    [Fact]
    public void HyakusenIsTheFirstSys5Game()
    {
        GameProfileManifest hyakusen = Assert.IsType<GameProfileManifest>(GameProfileRegistry.BuiltIn.Find("hyakusen"));

        Assert.Equal(("SYS5", "5.02", "SYS5502", "SYSTEM5.BIN"),
                     (hyakusen.SysGenerationId, hyakusen.EngineBuildId, hyakusen.EngineAbiId, hyakusen.NaturalBootScript));
        Assert.Equal(["SYS5502"], hyakusen.ScriptRevisions);
        Assert.True(hyakusen.Matches(new GameCatalogIdentity("S5IC502", "百千の定にかわたれし剋")));
        Assert.Equal(("P3", "M3"), (hyakusen.Support.PlayId, hyakusen.Support.ModdingId));
        Assert.Equal("https://www.eukleia.co.jp/eushully/itm/eudv022.png", hyakusen.Launcher!.Cover!.Url.ToString());
        Assert.Equal("https://www.eukleia.co.jp/eushully/eu22/banner/banner_eu22a.png", hyakusen.Launcher.Banner!.Url.ToString());
        Assert.True(hyakusen.PersistenceWritesEnabled);
        Assert.Equal(NativeSaveMagic.S5SD, hyakusen.Persistence.Magic);
        Assert.Equal(330, hyakusen.Persistence.ExpectedPackedSaveVersion);
        Assert.Equal([1566473, 21, 3010, 1, 1, 1], hyakusen.Persistence.BankDimensions.ToArray());
        Ome.Engine.Vm.EngineBuild build = Ome.Engine.Vm.EngineBuilds.ForProfile(hyakusen);
        Assert.Same(Ome.Engine.Vm.EngineBuilds.Age502, build);
        Assert.Equal("502 ", build.Rules.Saves.VersionStamp);
    }

    /// <summary>百千の定にかわたれし剋's workspace gate, as the other games'.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "hyakusen")]
    public void InstalledHyakusenSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("hyakusen");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("hyakusen");
    }

    [Fact]
    public void NormalKamidoriProfileInjectsNoHimegariState()
    {
        // A natural boot takes no profile state at all; only direct-scene and debug launches have any.
        GameProfileManifest kamidori = Assert.IsType<GameProfileManifest>(
            GameProfileRegistry.BuiltIn.Find("kamidori"));

        Assert.Null(kamidori.DirectSceneDiagnostics);
        Assert.Null(kamidori.DebugSceneLaunch);
        Assert.True(kamidori.PersistenceWritesEnabled);
    }

    [Theory]
    [InlineData("S4IC422", "姫狩りダンジョンマイスター", "himegari", true)]
    [InlineData("S4IC433", "神採りアルケミーマイスター", "kamidori", true)]
    public void AutomaticSelectionRequiresOneExactIdentityMatch(
        string revision, string title, string expectedProfile, bool writesEnabled)
    {
        SelectedGameProfile selected = GameProfileSelection.Resolve(
            [], new GameCatalogIdentity(revision, title));

        Assert.Equal(expectedProfile, selected.Profile.Id);
        Assert.Equal(GameProfileSelectionSource.Automatic, selected.Source);
        Assert.True(selected.IdentityMatched);
        Assert.False(selected.ProbeMode);
        Assert.Equal(writesEnabled, selected.PersistenceWritesEnabled);
    }

    [Fact]
    public void ExplicitCrossPairContinuesWithRequestedProfileAndRecordsMismatch()
    {
        SelectedGameProfile selected = GameProfileSelection.Resolve(
            ["--game", "kamidori"], HimegariIdentity);

        Assert.Equal("kamidori", selected.Profile.Id);
        Assert.Equal(GameProfileSelectionSource.Explicit, selected.Source);
        Assert.False(selected.IdentityMatched);
        Assert.False(selected.ProbeMode);
        Assert.True(selected.IsReadOnly);
        Assert.Equal("catalog/game identity mismatch", selected.ReadOnlyReason);
        Assert.StartsWith("explicit game mismatch: requested=kamidori", selected.MismatchDiagnostic);
        Assert.Contains("detected=S4IC422 / 姫狩りダンジョンマイスター", selected.MismatchDiagnostic);
        Assert.EndsWith("continuing with the requested game read-only", selected.MismatchDiagnostic);
    }

    [Fact]
    public void ExplicitGameUsesLastValueAndMatchesIdsCaseInsensitively()
    {
        SelectedGameProfile selected = GameProfileSelection.Resolve(
            ["--game", "himegari", "--game", "KAMIDORI"], KamidoriIdentity);

        Assert.Equal("kamidori", selected.Profile.Id);
        Assert.True(selected.IdentityMatched);
        Assert.Equal(GameProfileSelectionSource.Explicit, selected.Source);
    }

    /// <summary>The last <c>--game</c> wins. <c>--profile</c> names a player profile since 2026-11-24 (modding from a
    /// release spec §6.3), so it no longer names the game.</summary>
    [Theory]
    [InlineData(new[] { "--game", "himegari", "--game", "kamidori" }, "kamidori")]
    [InlineData(new[] { "--game", "kamidori", "--mod", "x", "--game", "himegari" }, "himegari")]
    [InlineData(new[] { "--profile", "kamidori", "--game", "himegari" }, "himegari")]
    public void TheLastGameOptionWinsAndProfileIsNotOne(string[] arguments, string expected)
    {
        Assert.Equal(expected, GameProfileSelection.RequestedGameId(arguments));
        Assert.Equal(expected, GameProfileSelection.Resolve(arguments, KamidoriIdentity).Profile.Id);
    }

    [Fact]
    public void ProfileAloneRequestsNoGame()
        => Assert.Null(GameProfileSelection.RequestedGameId(["--profile", "kamidori"]));

    [Fact]
    public void NoGameOptionRequestsNothing()
        => Assert.Null(GameProfileSelection.RequestedGameId(["--data-root", "x", "--probe"]));

    [Fact]
    public void ProbeModeRequiresAnExplicitAbiAndSuppressesWrites()
    {
        var missingProfile = Assert.Throws<ArgumentException>(
            () => GameProfileSelection.Resolve(["--probe"], HimegariIdentity));
        Assert.Contains("--probe requires --game <id>", missingProfile.Message);

        SelectedGameProfile selected = GameProfileSelection.Resolve(
            ["--game", "himegari", "--probe"], HimegariIdentity);
        Assert.True(selected.IdentityMatched);
        Assert.True(selected.ProbeMode);
        Assert.True(selected.IsReadOnly);
        Assert.Equal("probe mode", selected.ReadOnlyReason);
    }

    [Fact]
    public void UnknownAutomaticIdentityFailsBeforeRuntimeConstruction()
    {
        var error = Assert.Throws<ArgumentException>(() => GameProfileSelection.Resolve(
            [], new GameCatalogIdentity("S4IC999", "Unknown Game")));

        Assert.Contains("no game matches S4IC999 / Unknown Game", error.Message);
        Assert.Contains("pass --game <id> to choose a game explicitly", error.Message);
    }

    [Fact]
    public void AmbiguousAutomaticIdentityRequiresAnExplicitChoice()
    {
        var registry = new GameProfileRegistry([
            SyntheticProfile("first", HimegariIdentity),
            SyntheticProfile("second", HimegariIdentity),
        ]);

        var error = Assert.Throws<ArgumentException>(
            () => GameProfileSelection.Resolve([], HimegariIdentity, registry));

        Assert.Contains("multiple games match", error.Message);
        Assert.Contains("first, second", error.Message);
        Assert.EndsWith("pass --game <id>", error.Message);
    }

    [Theory]
    [InlineData("--game", "--game")]
    [InlineData("--game", "--game", "--probe")]
    [InlineData("--game", "--game", "himegari", "--game")]
    public void MissingExplicitGameIdIsRejected(string option, params string[] arguments)
    {
        var error = Assert.Throws<ArgumentException>(
            () => GameProfileSelection.Resolve(arguments, HimegariIdentity));

        Assert.Equal($"{option} requires a game id", error.Message);
    }

    [Fact]
    public void UnknownExplicitProfileIdIsRejectedWithoutChangingTheRequest()
    {
        var error = Assert.Throws<ArgumentException>(() => GameProfileSelection.Resolve(
            ["--game", "not-a-game"], HimegariIdentity));

        Assert.Contains("unknown game 'not-a-game'; available games: ", error.Message);
    }

    [Fact]
    public void IdentityHeaderReaderNormalizesPaddingAndDecodesCp932Title()
    {
        string path = Path.Combine(
            Path.GetTempPath(), "ome-profile-tests", Guid.NewGuid().ToString("N"), "SYS4INI.BIN");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        try
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var header = new byte[264];
            Encoding.ASCII.GetBytes("S4IC422 ").CopyTo(header, 0);
            Encoding.GetEncoding(932).GetBytes("姫狩りダンジョンマイスター").CopyTo(header, 8);
            File.WriteAllBytes(path, header);

            Assert.Equal(HimegariIdentity, GameCatalogIdentity.ReadSys4IniHeader(path));
        }
        finally
        {
            string directory = Path.GetDirectoryName(path)!;
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [InlineData("himegari")]
    [InlineData("kamidori")]
    [InlineData("arterial")]
    [InlineData("verita")]
    [InlineData("bg0")]
    [InlineData("soukai")]
    [InlineData("soukaiv")]
    [InlineData("koukaku")]
    public void InstalledCatalogAutoSelectsExpectedProfile(string expectedProfile)
    {
        string path = InstallFileNames.CatalogPath(Paths.GameInstall(expectedProfile));
        Assert.True(File.Exists(path), $"installed-data profile gate requires {path}");

        GameCatalogIdentity identity = GameCatalogIdentity.ReadSys4IniHeader(path);
        SelectedGameProfile selected = GameProfileSelection.Resolve([], identity);

        Assert.Equal(expectedProfile, selected.Profile.Id);
        Assert.True(selected.IdentityMatched);
    }

    /// <summary>The identity of a SYS5 list is UTF-16, and its title is what precedes the NUL.</summary>
    [Fact]
    public void ASys5CatalogsIdentityReadsInItsOwnText()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(path, SyntheticCatalog.Build(["A.BIN"], "S5IC502 ", "百千の定にかわたれし剋"));
            Assert.Equal(new GameCatalogIdentity("S5IC502", "百千の定にかわたれし剋"), GameCatalogIdentity.ReadSys4IniHeader(path));
            File.WriteAllBytes(path, File.ReadAllBytes(path)[..0x1df]);
            Assert.Throws<InvalidDataException>(() => GameCatalogIdentity.ReadSys4IniHeader(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>The numbered-save bank prefix is SYS4INI header data (+0xf0..+0x104), which
    /// engine_load_sys4ini_and_mount_append_catalogs reads into ctx+0xa0bb8; the profile copy must match.</summary>
    [Theory]
    [Trait("Category", "Workspace")]
    [InlineData("himegari")]
    [InlineData("kamidori")]
    [InlineData("arterial")]
    [InlineData("verita")]
    [InlineData("bg0")]
    [InlineData("soukai")]
    [InlineData("soukaiv")]
    [InlineData("koukaku")]
    public void InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions(string game)
    {
        string path = InstallFileNames.CatalogPath(Paths.GameInstall(game));
        Assert.True(File.Exists(path), $"installed-data profile gate requires {path}");
        byte[] header = File.ReadAllBytes(path);
        CatalogHeaderLayout layout = CatalogHeaderLayout.OfList(SysGeneration.OfCatalog(header)!.Text);
        int[] savedPrefix = Enumerable.Range(0, 6)
            .Select(k => BitConverter.ToInt32(header, layout.SavedPrefixAt + 4 * k)).ToArray();
        int[] fullBanks = Enumerable.Range(0, 6)
            .Select(k => BitConverter.ToInt32(header, layout.BankSizesAt + 4 * k)).ToArray();

        SelectedGameProfile selected = GameProfileSelection.Resolve(
            [], GameCatalogIdentity.ReadSys4IniHeader(path));

        // AGE 0.87D's saves hold the banks whole, and its header's prefix counts are 0.
        if (savedPrefix.All(count => count == 0)) savedPrefix = fullBanks;
        Assert.Equal(selected.Profile.Persistence.BankDimensions.ToArray(), savedPrefix);
        Assert.All(Enumerable.Range(0, 6), k => Assert.True(fullBanks[k] >= savedPrefix[k]));
    }

    /// <summary>Verita's workspace gate runs only the tests its trait names, so it runs the two theories' cases
    /// itself.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "verita")]
    public void InstalledVeritaSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("verita");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("verita");
    }

    /// <summary>戦女神ZERO's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg0")]
    public void InstalledZeroSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("bg0");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("bg0");
    }

    /// <summary>蒼海の皇女たち's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukai")]
    public void InstalledSoukaiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("soukai");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("soukai");
    }

    /// <summary>蒼海のヴァルキュリア's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukaiv")]
    public void InstalledSoukaivSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("soukaiv");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("soukaiv");
    }

    /// <summary>魔導巧殻's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "koukaku")]
    public void InstalledKoukakuSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("koukaku");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("koukaku");
    }

    /// <summary>天秤のLa DEA。's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "ladea")]
    public void InstalledLaDeaSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("ladea");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("ladea");
    }

    /// <summary>神のラプソディ's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "rhapsody")]
    public void InstalledRhapsodySelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("rhapsody");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("rhapsody");
    }

    /// <summary>珊海王の円環's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "sankai")]
    public void InstalledSankaiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("sankai");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("sankai");
    }

    /// <summary>天結いキャッスルマイスター's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "amayui")]
    public void InstalledAmayuiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("amayui");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("amayui");
    }

    /// <summary>封緘のグラセスタ's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void InstalledFuukanSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("fuukan");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("fuukan");
    }

    /// <summary>天冥のコンキスタ's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    public void InstalledTenmeiSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("tenmei");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("tenmei");
    }

    /// <summary>天結いラビリンスマイスター's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "labyrinth")]
    public void InstalledLabyrinthSelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("labyrinth");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("labyrinth");
    }

    /// <summary>めいどいんばに～'s workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "maidinbunny")]
    public void InstalledMaidInBunnySelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("maidinbunny");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("maidinbunny");
    }

    /// <summary>戦女神2's workspace gate, likewise.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    public void InstalledIkusaMegami2SelectsItsProfileWithItsBankDimensions()
    {
        InstalledCatalogAutoSelectsExpectedProfile("bg2");
        InstalledSys4IniHeaderDeclaresProfileSaveBankDimensions("bg2");
    }

    private static GameProfileManifest SyntheticProfile(string id, GameCatalogIdentity identity)
        => new(
            id,
            id,
            [identity],
            ["SYS4000"],
            "SYS4",
            "0.00A",
            "SYS4000",
            "SYSTEM4.BIN",
            metadataReferences: null,
            new GamePersistencePolicy(
                id,
                writesEnabled: false,
                readOnlyReason: "synthetic test profile",
                NativeSaveMagic.S4SD,
                gameId: id,
                expectedPackedSaveVersion: 300,
                new NativeSaveBankDimensions(1, 1, 1, 1, 1, 1)));
}
