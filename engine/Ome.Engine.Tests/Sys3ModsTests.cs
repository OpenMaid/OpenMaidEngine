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
