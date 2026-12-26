using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Ome.Mods.Linking;
using Ome.Mods.Packages;
using Ome.Script.Abi;
using Ome.Script.Compile;
using Ome.Script.Ir;
using Ome.Script.Patch;
using Ome.Script.Syntax;
using Ome.Scripting.Lua;

/// <summary>Mods for the games of a generation before SYS4 (docs/superpowers/specs/2026-12-26-sys3-mods-design.md): one
/// toolchain, which differs in how the game's engine build takes new files, and what each build refuses.</summary>
public sealed class Sys3ModsTests : IDisposable
{
    private const string Installed = "sha256:1111111111111111111111111111111111111111111111111111111111111111";
    private static readonly OpcodeContracts Contracts = OpcodeContracts.Load(Paths.OpcodesJson);

    private readonly string _root = Directory.CreateTempSubdirectory("ome-sys3-mods-").FullName;
    private readonly List<ModPackage> _opened = new();
    private readonly LazyModRuntime _lua = LuaModRuntime.Lazy();

    public void Dispose()
    {
        foreach (ModPackage mod in _opened) mod.Dispose();
        _lua.Dispose();
        Directory.Delete(_root, recursive: true);
    }

    /// <summary>A game of <paramref name="game"/>'s engine build, with no script of its own but those given.</summary>
    private ModLinkBase Base(string game, params (string Name, byte[] Bytes)[] scripts)
    {
        EngineModding engine = TestEngine.Of(game);
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, engine.AbiId);
        return new ModLinkBase
        {
            Profile = game, CatalogFingerprint = Installed, Engine = engine, Table = table, Contracts = Contracts,
            Intrinsics = new IntrinsicCatalog(table, Contracts), Lua = _lua,
            ReadScript = name => scripts.FirstOrDefault(script => script.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Bytes,
            InstalledScripts = scripts.Select(script => (script.Name, (Func<byte[]>)(() => script.Bytes))).ToList(),
            AppendMagic = "S3AC" + engine.AbiId[4..] + " ", CatalogTitle = "Synthetic",
        };
    }

    private ModPackage Mod(string id, string manifest, params (string Path, string Text)[] files)
    {
        string folder = Path.Combine(_root, id);
        foreach (var (path, text) in files.Prepend(("manifest.toml", $"omp = 3\nid = \"{id}\"\nname = \"{id}\"\nversion = \"1.0.0\"\n\n{manifest}\n")))
        {
            string file = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text, new UTF8Encoding(false));
        }
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    private static string Game(string profile, string target = "native") => $"[game]\nprofile = \"{profile}\"\ntarget = \"{target}\"\n";

    private static ModReportLine Stop(ModLinkResult result, string contains)
    {
        Assert.False(result.Succeeded);
        return Assert.Single(result.Report.Lines, line => line.Stops && line.Message.Contains(contains, StringComparison.Ordinal));
    }

    private ModPackage NewScripts(string profile) => Mod("two.scripts", Game(profile) + "\n[scripts]\nnames = [\"AUTO\", \"HELLO\"]",
        ("scripts/AUTO.oms", "oms 1\nscript \"AUTO.BIN\"\n\nG[0x100] = 7\nrun HELLO\nexit\n"),
        ("scripts/HELLO.oms", "oms 1\nscript \"HELLO.BIN\"\n\nG[0x101] = 8\nexit\n"));

    // ------------------------------------------------------------------------------------------- new files

    /// <summary>AGE 3.37C mounts append catalogs as SYS4 does, so a mod's new scripts go into one of its own mark, are
    /// scripts of its ABI, and call each other by their numbers.</summary>
    [Fact]
    public void AnEngineWithAppendCatalogsGetsAModsScriptsInOneOfItsGeneration()
    {
        ModLinkBase linkBase = Base("bg2");
        ModLinkResult linked = ModLinker.Link(linkBase, [NewScripts("bg2")], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        string game = Directory.CreateDirectory(Path.Combine(_root, "game")).FullName;
        string ini = Path.Combine(game, "SYS3INI.BIN");
        File.WriteAllBytes(ini, SyntheticCatalog.Build(["TEST.BIN"], "S3IC288 "));
        string mounted = Directory.CreateDirectory(Path.Combine(_root, "mounted")).FullName;
        foreach (WrittenCatalogFile file in ModCatalogBuilder.Write(linked.Catalogs, linkBase))
            File.WriteAllBytes(Path.Combine(mounted, file.Name), file.Bytes);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(ini, linkBase.Engine.NewFiles, [mounted]);
        var (selector, append) = Assert.Single(catalog.AppendPacks);
        Assert.Equal("S3AC288", append.Magic.TrimEnd());

        var provider = new Sys4ScriptProvider(linkBase.Table, catalog, new Sys4AssetStore(catalog, game, game));
        Assert.Equal("SYS3288", provider.GetById((long)selector << 24)!.EngineRevision);
        Script root = ScriptAssembler.Assemble(linkBase.Table, "ROOT.BIN",
            [(0x3, [new Operand(0, (long)selector << 24)]), (0x2, [])], []);
        var vm = new VirtualMachine(root, linkBase.Table, new RecordingWaits(), provider: provider);
        vm.Run();
        Assert.Equal((7L, 8L, "exit"), (vm.Globals[0x100], vm.Globals[0x101], vm.HaltReason));
    }

    /// <summary>AGE 0.87D takes no file its list does not have: such a mod is refused by name, its problems besides are still
    /// reported, and <c>--skip-failed-mods</c> goes on without it. A mod that changes a script links.</summary>
    [Fact]
    public void AnEngineThatTakesNoNewFilesRefusesAModThatAddsSome()
    {
        ModLinkBase linkBase = Base("maidinbunny", ("T.BIN", [1]));
        ModPackage adds = NewScripts("maidinbunny");
        ModPackage changes = Mod("changes", Game("maidinbunny"), ("replace/T.BIN", "other"));

        ModReportLine line = Stop(ModLinker.Link(linkBase, [adds, changes], []), "adds new files (AUTO, HELLO)");
        Assert.Equal(["two.scripts"], line.Mods);
        Assert.Contains("this game's engine (AGE 0.87D) cannot load", line.Message);

        ModLinkResult skipped = ModLinker.Link(linkBase, [adds, changes], [], skipFailedMods: true);
        Assert.True(skipped.Succeeded, skipped.Report.Render());
        Assert.Equal(["two.scripts"], skipped.Report.Dropped);
        Assert.Equal("other", Encoding.ASCII.GetString(skipped.Scripts["T.BIN"].Bytes));
        Assert.Empty(skipped.Catalogs);
    }

    // ------------------------------------------------------------------------------------------- startup scripts

    private const string StartPoint = "bg2.boot.start";

    /// <summary>A game whose boot script runs no append's script, and says with a patch point where the link may: at the op
    /// 0xae that G[0x10] = 1 is before and G[0x11] after.</summary>
    private (ModLinkBase Base, byte[] Boot, int Site) BootBase()
    {
        ModLinkBase linkBase = Base("bg2");
        byte[] boot = Compiled(linkBase, """
            oms 1
            script "BOOT.BIN"

                G[0x10] = 1
                continue_save_load_stack_restore()
                G[0x11] = G[0x100]
                exit

            """);
        int site = IrDecoder.Decode(boot, linkBase.Table, Contracts, "BOOT.BIN").Code
            .TakeWhile(instruction => instruction.Opcode != 0xae).Sum(instruction => instruction.SizeInDwords);
        return (Base("bg2", ("BOOT.BIN", boot)) with { PatchPoints = Points(OmsPatchPlan.FingerprintOf(boot), site) }, boot, site);
    }

    private static byte[] Compiled(ModLinkBase linkBase, string source)
        => IrEncoder.Encode(OmsCompiler.Compile(Parser.ParseScript(source, "t.oms"), linkBase.Table.AbiId, linkBase.Table, null,
                                                linkBase.Intrinsics));

    private static OmsPatchPoints Points(string fingerprint, int site) => new([
        new OmsPatchPoint(StartPoint, "BOOT.BIN", null, [new OmsPatchPointSite(fingerprint, site)])
        {
            Role = OmsPatchPoint.StartupScriptsRole,
        },
    ]);

    /// <summary>A mod's first script runs at the place the game names, before what another mod inserts there; the link's
    /// own call is no mod's patch.</summary>
    [Fact]
    public void AGameThatRunsNoAppendsScriptsGetsTheCallThatRunsAModsStartupScript()
    {
        var (linkBase, boot, _) = BootBase();
        ModPackage patches = Mod("patches", Game("bg2"), ("patches/boot.oms",
            $"oms 1\npatch \"BOOT.BIN\" fingerprint \"{OmsPatchPlan.FingerprintOf(boot)}\"\n\n"
            + $"before site {StartPoint} {{\n    G[0x12] = G[0x101] + 1\n}}\n"));
        ModStackResult prepared = ModStack.Prepare(linkBase, [patches, NewScripts("bg2")], [], Path.Combine(_root, "mods"));
        Assert.True(prepared.Succeeded, prepared.Report.Render());
        MountedModLayer layer = prepared.Layer!;
        Assert.Contains(prepared.Report.Lines, line => line.Class == ModReportClass.Note && line.Mods.SequenceEqual(["two.scripts"])
            && line.Message.Contains("adds the call that runs their startup scripts", StringComparison.Ordinal));
        Assert.Equal($"script from patches (base, patched by patches, with {ModLinker.StartupCallLabel})", layer.Explain("BOOT.BIN"));

        string game = Directory.CreateDirectory(Path.Combine(_root, "game")).FullName;
        string ini = Path.Combine(game, "SYS3INI.BIN");
        File.WriteAllBytes(ini, SyntheticCatalog.Build(["BOOT.BIN"], "S3IC288 "));
        File.WriteAllBytes(Path.Combine(game, "BOOT.BIN"), boot);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(ini, linkBase.Engine.NewFiles, [layer.CatalogDirectory]);
        var provider = new Sys4ScriptProvider(linkBase.Table, catalog, new Sys4AssetStore(catalog, game, layer.LooseRoot, game));
        var vm = new VirtualMachine(provider.GetById(0)!, linkBase.Table, new RecordingWaits(), provider: provider);
        vm.Run();
        // AUTO wrote 7 and ran HELLO, which wrote 8; the fragment then read HELLO's, and the script's own code AUTO's.
        Assert.Equal((1L, 7L, 9L, "exit"), (vm.Globals[0x10], vm.Globals[0x11], vm.Globals[0x12], vm.HaltReason));
    }

    [Fact]
    public void WithNoStartupScriptInTheStackTheBootScriptStaysAsItIs()
    {
        ModPackage asset = Mod("asset", Game("bg2") + "\n[assets]\nnames = [\"NEW.TXT\"]", ("assets/NEW.TXT", "x"));
        ModLinkResult linked = ModLinker.Link(BootBase().Base, [asset], []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.Empty(linked.Scripts);
        Assert.Single(linked.Catalogs);

        ModLinkResult started = ModLinker.Link(BootBase().Base, [NewScripts("bg2")], []);
        LinkedScript script = Assert.Single(started.Scripts.Values);
        Assert.Equal(("BOOT.BIN", null, 0), (script.Name, script.ReplacedBy, script.PatchedBy.Count));
        Assert.Equal([ModLinker.StartupCallLabel], script.Plans);
    }

    /// <summary>A mod that changes the place names itself alone, so a link that skips the failed mods goes on without it;
    /// one that inserts there is in nobody's way.</summary>
    [Fact]
    public void AModThatTakesThePlaceOfTheStartupCallIsRefusedAlone()
    {
        var (linkBase, boot, site) = BootBase();
        string patch = $"oms 1\npatch \"BOOT.BIN\" fingerprint \"{OmsPatchPlan.FingerprintOf(boot)}\"\n\n";
        ModPackage replaces = Mod("replaces", Game("bg2"), ("replace/BOOT.BIN", "another"));
        ModPackage region = Mod("region", Game("bg2"), ("patches/boot.oms", patch + $"replace site 0x0 through 0x{site:x} {{\n    G[0x12] = 1\n}}\n"));
        ModPackage starts = NewScripts("bg2");

        Assert.Equal(["replaces"], Stop(ModLinker.Link(linkBase, [replaces, starts], []), "leaves no known place to run").Mods);
        Assert.Equal(["region"], Stop(ModLinker.Link(linkBase, [region, starts], []), $"replaces the instruction at 0x{site:x} ({StartPoint})").Mods);
        foreach (ModPackage inTheWay in new[] { replaces, region })
        {
            ModLinkResult skipped = ModLinker.Link(linkBase, [inTheWay, starts], [], skipFailedMods: true);
            Assert.True(skipped.Succeeded, skipped.Report.Render());
            Assert.Equal([inTheWay.Id], skipped.Report.Dropped);
            // Without a startup script in the stack, there is no call to be in the way of.
            Assert.True(ModLinker.Link(linkBase, [inTheWay], []).Succeeded);
        }
    }

    [Fact]
    public void AnInstallWhoseBootScriptThePointDoesNotKnowStopsTheLinkAndNamesNoMod()
    {
        var (linkBase, boot, site) = BootBase();
        ModLinkResult linked = ModLinker.Link(linkBase with { PatchPoints = Points(Installed, site) }, [NewScripts("bg2")], [], skipFailedMods: true);
        ModReportLine line = Stop(linked, $"this install's is {OmsPatchPlan.FingerprintOf(boot)}");
        Assert.Empty(line.Mods);
        Assert.Contains("the startup scripts of two.scripts would not run", line.Message);
    }

    // ------------------------------------------------------------------------------------------- saves and text

    [Theory]
    [InlineData("ome.save.writing")]
    [InlineData("ome.session.resumed")]
    public void AnEngineWhoseSavesHoldNoSceneRefusesTheirEvents(string engineEvent)
    {
        ModPackage Hooked(string game) => Mod(game, Game(game, "extended")
            + $"\n[lua]\napi = 1\n\n[[hooks]]\nengine = \"{engineEvent}\"\nhandler = \"hooks.lua:on_event\"\n",
            ("lua/hooks.lua", "function on_event(e) end"));
        Assert.Contains("AGE 0.87D", Stop(ModLinker.Link(Base("maidinbunny"), [Hooked("maidinbunny")], []),
                                          $"{engineEvent} is never raised in this game").Message);
        ModLinkResult bg2 = ModLinker.Link(Base("bg2"), [Hooked("bg2")], []);
        Assert.True(bg2.Succeeded, bg2.Report.Render());
    }

    /// <summary>Text that the game's scripts draw is translated by changing them. The port's own text is not the game's, so a
    /// language package translates it for every game.</summary>
    [Fact]
    public void AGameWhoseScriptsDrawTheTextTakesNoCatalogOfItButTheEnginesOwn()
    {
        const string language = "[[language]]\ntag = \"de\"\nname = \"Deutsch\"\n";
        (string, string) game = ("text/de/a.toml", "[[text]]\nsource = \"はい\"\ntext = \"Ja\"\n");
        (string, string) shell = ("text/de/shell.toml", "[[engine]]\nkey = \"exit.title\"\ntext = \"Beenden\"\n");

        ModPackage translation = Mod("translation", Game("maidinbunny") + language, game, shell);
        Assert.Equal(["translation"], Stop(ModLinker.Link(Base("maidinbunny"), [translation], []),
                                           "translates text that this game's scripts draw themselves").Mods);

        ModLinkResult engineText = ModLinker.Link(Base("maidinbunny"), [Mod("shell", language, shell)], []);
        Assert.True(engineText.Succeeded, engineText.Report.Render());
        ModLinkResult bg2 = ModLinker.Link(Base("bg2"), [Mod("bg2.translation", Game("bg2") + language, game, shell)], []);
        Assert.True(bg2.Succeeded, bg2.Report.Render());
    }
}
