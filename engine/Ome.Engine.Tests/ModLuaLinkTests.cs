using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Ome.Mods.Linking;
using Ome.Mods.Manifest;
using Ome.Mods.Packages;
using Ome.Mods.Tools;
using Ome.Script.Abi;
using Ome.Script.Patch;
using Ome.Scripting.Lua;

/// <summary>
/// The Lua scripting spec's gate 3 (the link refuses what does not link, naming the mods, before any mod code runs)
/// and gate 4 (a Lua handler on <c>himegari.experience.after_calculation</c> does what the guide's OMS patch does).
/// The synthetic cases link against a base with one script and one patch point; the cases that patch or run the real
/// <c>ADDEXP.BIN</c> need the install.
/// </summary>
public sealed class ModLuaLinkTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ome-lua-link-" + Guid.NewGuid().ToString("N"));
    private readonly List<ModPackage> _opened = new();
    private readonly LazyModRuntime _runtime = LuaModRuntime.Lazy();

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static readonly OpcodeTable HimegariTable = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422");
    private static readonly OpcodeContracts Contracts = OpcodeContracts.Load(Paths.OpcodesJson);
    private const string Installed = "sha256:1111111111111111111111111111111111111111111111111111111111111111";
    private const string AddExp = "ADDEXP.BIN";
    private const string AddExpFingerprint = "sha256:b4f38c43f2c500012be48517ce773d3c9e81c12deeb4d712cab4b99749661e1c";
    private const string ExperiencePoint = "himegari.experience.after_calculation";
    private static readonly byte[] SyntheticAddExp = Encoding.ASCII.GetBytes("base ADDEXP.BIN");
    // The shipped base mods call ADDITEM (their [lua] calls), so a stack that mounts one needs a wait-free ADDITEM.BIN.
    private static readonly byte[] SyntheticAddItem = ScriptAssembler.AssembleBytes(new List<(int, Operand[])> { (0x5, []) }, [], "SYS4422");

    public void Dispose()
    {
        foreach (ModPackage mod in _opened) mod.Dispose();
        _runtime.Dispose();
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    /// <summary>A base with ADDEXP.BIN and the experience point at 0x9a of its one revision, and a wait-free ADDITEM.BIN.</summary>
    private ModLinkBase SyntheticBase(bool lua = true) => new()
    {
        Profile = "himegari",
        CatalogFingerprint = Installed,
        ReadScript = name => name.Equals(AddExp, StringComparison.OrdinalIgnoreCase) ? SyntheticAddExp
                             : name.Equals("ADDITEM.BIN", StringComparison.OrdinalIgnoreCase) ? SyntheticAddItem : null,
        Table = Table,
        Contracts = Contracts,
        Intrinsics = new IntrinsicCatalog(Table, Contracts),
        PatchPoints = new OmsPatchPoints([new OmsPatchPoint(ExperiencePoint, AddExp, null,
            [new OmsPatchPointSite(OmsPatchPlan.FingerprintOf(SyntheticAddExp), 0x9a)])]),
        Lua = lua ? _runtime : null,
    };

    private ModLinkBase InstalledBase()
    {
        var catalog = Sys4AssetCatalog.Load(Paths.Sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, Paths.GameDir, Paths.GameDir);
        return ModLinkBase.ForInstall("himegari", TestEngine.Of("himegari"), Paths.Sys4Ini, catalog, store, HimegariTable, Contracts,
            Ome.Mods.Linking.GameToolchain.Shipped("himegari")) with
        {
            Lua = _runtime,
        };
    }

    /// <summary>A version 3 package: <paramref name="tables"/> after <c>[lua]</c> (hooks, requires), and its files.
    /// Without <paramref name="game"/> it is a library.</summary>
    private ModPackage Mod(string id, string tables = "", Dictionary<string, string>? files = null,
                           string lua = "api = 1\ncapabilities = [\"vm\"]", bool game = true, string profile = "himegari")
    {
        string folder = Path.Combine(_root, id + "-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(folder);
        string gameTable = game ? $"[game]\nprofile = \"{profile}\"\ntarget = \"extended\"\n\n" : "";
        File.WriteAllText(Path.Combine(folder, "manifest.toml"),
            $"omp = 3\nid = \"{id}\"\nname = \"{id}\"\nversion = \"1.0.0\"\n\n{gameTable}[lua]\n{lua}\n\n{tables}\n");
        foreach (var (path, text) in files ?? new Dictionary<string, string>())
        {
            string file = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
        }
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    private static string PointHook(string handler = "hooks.lua:on_award", string point = ExperiencePoint, string extra = "")
        => $"[[hooks]]\npoint = \"{point}\"\nhandler = \"{handler}\"\n{extra}";

    private static Dictionary<string, string> Hooks(string text) => new() { ["lua/hooks.lua"] = text };

    private const string Doubles = "function on_award(ctx) maid.vm.l[0x1] = maid.vm.l[0x1] * 2 end";

    private static IEnumerable<ModReportLine> Stopping(ModLinkResult result) => result.Report.Lines.Where(line => line.Stops);

    private static ModReportLine Stop(ModLinkResult result, string contains)
    {
        Assert.False(result.Succeeded);
        return Assert.Single(Stopping(result), line => line.Message.Contains(contains, StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------------------------------- gate 3: a clean link

    [Fact]
    public void APointHookLinksToItsSiteWithOneHandlerIdPerFunctionAndRunsNoModCode()
    {
        // The file raises an error at its top level: the link only parses it.
        ModPackage mod = Mod("double-exp", PointHook() + "\n" + PointHook(extra: "priority = 5") + "\n"
                                           + "[[hooks]]\nengine = \"ome.session.start\"\nhandler = \"hooks.lua:on_start\"\n"
                                           + "[[hooks]]\nengine = \"ome.session.resumed\"\nhandler = \"hooks.lua:on_start\"\n"
                                           + "[[hooks]]\nengine = \"ome.save.writing\"\nhandler = \"hooks.lua:on_start\"\n",
            Hooks("error('never at link')\n" + Doubles + "\nfunction on_start(e) end"));
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [mod], []);

        Assert.True(result.Succeeded, result.Report.Render());
        ModRuntimeMod linked = Assert.Single(result.Lua.Stack.Mods);
        Assert.Equal(("double-exp", "1.0.0", false, true), (linked.Id, linked.Version, linked.Library, linked.Vm));
        Assert.Equal("double-exp", linked.Name);   // the manifest's name, which a save's mark shows (mod stages spec §4.2)
        Assert.Equal(["hooks.lua"], linked.Files.Select(file => file.Path));
        Assert.Equal([new ModRuntimeHandler("double-exp", "hooks.lua", "on_award"),
                      new ModRuntimeHandler("double-exp", "hooks.lua", "on_start")], result.Lua.Stack.Handlers);
        PlannedSite site = Assert.Single(result.Lua.Plan.Sites["ADDEXP"]);
        Assert.Equal((0x9a, 0x9a, ExperiencePoint), (site.Offset, site.Site, site.Point));
        // One handler at two priorities: ascending priority, one id.
        Assert.Equal([(0, 0), (0, 5)], site.Handlers.Select(handler => (handler.Handler.Index, handler.Priority)));
        // The three engine events this engine raises (spec §7.7), each bound to its one handler id.
        foreach (string engineEvent in new[] { "ome.session.start", "ome.session.resumed", "ome.save.writing" })
            Assert.Equal(1, Assert.Single(result.Lua.Plan.HandlersOf(engineEvent)).Handler.Index);
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
                                                     && line.Message.Contains("handlers run in this order", StringComparison.Ordinal));
        // Spec §15: the report says which mods may change any game state.
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.Note && line.Mods.SequenceEqual(["double-exp"])
                                                     && line.Message.Contains("has the vm capability", StringComparison.Ordinal));
    }

    [Fact]
    public void ALibraryLinksWithoutAGameAndAModWithoutLuaLinksWithoutARuntime()
    {
        ModPackage library = Mod("names-lib", files: new() { ["lua/init.lua"] = "return { name = 'x' }" },
                                 lua: "api = 1", game: false);
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [library], []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.True(Assert.Single(result.Lua.Stack.Mods).Library);

        // A build without a runtime fails only a stack that ships Lua.
        Assert.Contains("this build has no Lua runtime", Stop(ModLinker.Link(SyntheticBase(lua: false), [library], []),
                                                              "no Lua runtime").Message);
        Assert.False(_runtime.Created && ModLinker.Link(SyntheticBase(lua: false), [], []).Lua.Stack.HasLua);
    }

    // ------------------------------------------------------------------------------------------- gate 3: refusals

    [Fact]
    public void ASyntaxErrorStopsTheLinkWithItsPositionAndTheMod()
    {
        ModPackage mod = Mod("broken", PointHook(), Hooks("function on_award(ctx)\n  local x = = 1\nend"));
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [mod], []), "lua/hooks.lua: line 2");
        Assert.Equal(["broken"], line.Mods);
        // The report gives the position once: not the library's own CHUNK:LINE: and name besides.
        Assert.DoesNotContain("hooks.lua:2", line.Message);
        Assert.DoesNotContain("Lua-CSharp", line.Message);

        // A wrong point does not depend on the file, so a broken file does not hide it.
        ModPackage both = Mod("both", PointHook(point: "himegari.nowhere"), Hooks("function on_award(ctx)\n  local x = = 1\nend"));
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [both], []);
        Assert.Contains(Stopping(result), stop => stop.Message.Contains("lua/hooks.lua: line 2", StringComparison.Ordinal));
        Assert.Contains(Stopping(result), stop => stop.Message.Contains("'himegari.nowhere' is not a named patch point", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("function other(ctx) end", "declares no top-level function on_award")]
    [InlineData("local function on_award(ctx) end", "declares no top-level function on_award")]
    [InlineData("M = {} function M.on_award(ctx) end", "declares no top-level function on_award")]
    [InlineData("on_award = function(ctx) end", "declares no top-level function on_award")]
    public void AHandlerMustBeATopLevelFunctionOfItsFile(string source, string message)
        => Assert.Equal(["m"], Stop(ModLinker.Link(SyntheticBase(), [Mod("m", PointHook(), Hooks(source))], []), message).Mods);

    [Fact]
    public void APointHookNeedsTheVmCapabilityAndAKnownPoint()
    {
        ModPackage noVm = Mod("no-vm", PointHook(), Hooks(Doubles), lua: "api = 1");
        Stop(ModLinker.Link(SyntheticBase(), [noVm], []), "needs the vm capability");
        ModPackage unknown = Mod("unknown", PointHook(point: "himegari.nowhere"), Hooks(Doubles));
        Stop(ModLinker.Link(SyntheticBase(), [unknown], []), "'himegari.nowhere' is not a named patch point");
    }

    [Fact]
    public void APointWhoseRevisionTheRegistryDoesNotListIsAWrongFingerprint()
    {
        ModLinkBase other = SyntheticBase() with { ReadScript = name => Encoding.ASCII.GetBytes("another revision") };
        ModPackage mod = Mod("m", PointHook(), Hooks(Doubles));
        Assert.Contains(OmsPatchPlan.FingerprintOf(SyntheticAddExp),
                        Stop(ModLinker.Link(other, [mod], []), "has no site for ADDEXP.BIN").Message);
    }

    [Theory]
    [InlineData("[[hooks]]\nengine = \"ome.text.present\"\nhandler = \"hooks.lua:on_award\"", "is reserved for the localization filter")]
    [InlineData("[[hooks]]\nengine = \"ome.nothing.here\"\nhandler = \"hooks.lua:on_award\"", "is not an engine event")]
    public void TheLinkRefusesByNameWhatThisEngineDoesNotBuild(string hook, string message)
        => Assert.Equal(["m"], Stop(ModLinker.Link(SyntheticBase(), [Mod("m", hook, Hooks(Doubles))], []), message).Mods);

    [Fact]
    public void AWriteListWithoutABaseModIsRefused()
        => Stop(ModLinker.Link(SyntheticBase(), [Mod("m", files: Hooks(Doubles), lua: "api = 1\nwrites = [\"stage_turn_limit\"]")], []),
                "names cells of a base mod, and the mod requires none");

    [Fact]
    public void AModuleNamedLikeARequiredModIsAnError()
    {
        ModPackage library = Mod("names", files: new() { ["lua/init.lua"] = "return {}" }, lua: "api = 1", game: false);
        ModPackage user = Mod("user", "[[requires]]\nid = \"names\"\nversion = \">=1\"",
                              new() { ["lua/names.lua"] = "return 1" });
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [library, user], []), "also the id of a mod it requires");
        Assert.Equal(["user"], line.Mods);
    }

    [Fact]
    public void AHookOnAScriptAnotherModReplacesNamesTheReplacingMod()
    {
        ModPackage replacer = Mod("replacer", files: new() { ["replace/ADDEXP.BIN"] = "replacement" }, lua: "api = 1");
        ModPackage hooker = Mod("hooker", PointHook(), Hooks(Doubles));
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [replacer, hooker], []), "replacer replaces ADDEXP.BIN");
        Assert.Equal(ModReportClass.HardConflict, line.Class);
        Assert.Equal(["hooker", "replacer"], line.Mods.Order(StringComparer.Ordinal));
    }

    // ------------------------------------------------------------------------------------------- site hooks (§6.3, §7.1)

    /// <summary>A real ADDEXP.BIN for the site hooks: a mov at 0x0, a call at 0x5, the ADV wait at 0x8, the copy at 0xb
    /// (the experience point of <see cref="SiteBase"/>) and the exit at 0x10; past it, unreached, a jump at 0x11 and a
    /// save at 0x14.</summary>
    private static readonly byte[] SiteAddExp = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
    {
        (0x55, [new Operand(3, 0x100), new Operand(0, 5)]),
        (0x3, [new Operand(0, 1)]),
        (0x72, [new Operand(0, 0)]),
        (0x55, [new Operand(3, 0x101), new Operand(3, 0x100)]),
        (0x2, []),
        (0x8c, [new Operand(0, 0)]),
        (0x19e, [new Operand(3, 0x20), new Operand(0, 1)]),
    }, [], "SYS4422");

    private static readonly string SiteFingerprint = OmsPatchPlan.FingerprintOf(SiteAddExp);

    /// <summary>A base whose ADDEXP.BIN is <see cref="SiteAddExp"/>, with the experience point at its copy.</summary>
    private ModLinkBase SiteBase() => SyntheticBase() with
    {
        ReadScript = name => name.Equals(AddExp, StringComparison.OrdinalIgnoreCase) ? SiteAddExp : null,
        PatchPoints = new OmsPatchPoints([new OmsPatchPoint(ExperiencePoint, AddExp, null,
            [new OmsPatchPointSite(SiteFingerprint, 0xb)])]),
    };

    private static string SiteHook(int site, string when, string handler = "hooks.lua:on_award", string extra = "",
                                   string script = AddExp, string? fingerprint = null)
        => $"[[hooks]]\nscript = \"{script}\"\nfingerprint = \"{fingerprint ?? SiteFingerprint}\"\nsite = 0x{site:x}\n"
           + $"when = \"{when}\"\nhandler = \"{handler}\"\n{extra}";

    [Fact]
    public void ASiteHookBindsItsOriginalOffsetAndItsAfterHooksTakeTheirOwnList()
    {
        // At the point's instruction: the point hook and a site hook before it, two after it in the merged order.
        ModPackage first = Mod("first", PointHook() + "\n" + SiteHook(0xb, "before", extra: "priority = 1") + "\n"
                                        + SiteHook(0xb, "after", extra: "priority = 1"), Hooks(Doubles));
        ModPackage second = Mod("second", SiteHook(0xb, "after") + "\n" + SiteHook(0x0, "after"), Hooks(Doubles));
        ModLinkResult result = ModLinker.Link(SiteBase(), [first, second], []);

        Assert.True(result.Succeeded, result.Report.Render());
        IReadOnlyList<PlannedSite> sites = result.Lua.Plan.Sites["ADDEXP"];
        Assert.Equal([0x0, 0xb], sites.Select(site => site.Offset));
        Assert.Equal((0x0, null, 0), (sites[0].Site, sites[0].Point, sites[0].Handlers.Count));
        PlannedSite point = sites[1];
        Assert.Equal((0xb, ExperiencePoint), (point.Site, point.Point));
        Assert.Equal([(0, 0, false), (0, 1, true)], point.Handlers.Select(h => (h.LoadOrder, h.Priority, h.Site)));
        Assert.Equal([(1, 0, true), (0, 1, true)], point.AfterList.Select(h => (h.LoadOrder, h.Priority, h.Site)));
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
            && line.Message == $"0xb ({ExperiencePoint}): after it, handlers run in this order: second hooks.lua:on_award "
                               + "(priority 0), first hooks.lua:on_award (priority 1)");
        Assert.Contains("hook ADDEXP 0x0: after: second hooks.lua:on_award (priority 0)", result.Report.Lua);
        Assert.Contains($"hook ADDEXP 0xb ({ExperiencePoint}): first hooks.lua:on_award (priority 0), first hooks.lua:on_award "
                        + "(priority 1); after: second hooks.lua:on_award (priority 0), first hooks.lua:on_award (priority 1)",
                        result.Report.Lua);

        // The cache keeps both lists and which handlers are a site's.
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SiteBase(), result);
        PlannedSite cached = ModLinkCache.TryOpen(cache, "key")!.HookPlan.Sites["ADDEXP"][1];
        Assert.Equal(point.Handlers, cached.Handlers);
        Assert.Equal(point.AfterList, cached.AfterList);
    }

    /// <summary>A runnable ADDEXP.BIN: L[1] = 3 at 0x0, G[0x100] = L[1] at 0x5 (the experience point of the test
    /// below), the exit at 0xa.</summary>
    private static readonly byte[] RunAddExp = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
    {
        (0x55, [new Operand(9, 1), new Operand(0, 3)]),
        (0x55, [new Operand(3, 0x100), new Operand(9, 1)]),
        (0x2, []),
    }, [], "SYS4422");

    [Fact]
    public void AnEventAPointHookAndASiteHookOnOneInstructionRunInTheOrderTheReportGives()
    {
        // Spec §7.4, gate 5: one list at the instruction, by priority. Each handler changes L[1] (the event's amount)
        // so that only the reported order leaves 20 in G[0x100].
        string fingerprint = OmsPatchPlan.FingerprintOf(RunAddExp);
        ModLinkBase linkBase = SyntheticBase() with
        {
            ReadScript = name => name.Equals(AddExp, StringComparison.OrdinalIgnoreCase) ? RunAddExp : null,
            PatchPoints = new OmsPatchPoints([new OmsPatchPoint(ExperiencePoint, AddExp, null,
                [new OmsPatchPointSite(fingerprint, 0x5)])]),
        };
        ModPackage pointer = Mod("pointer", PointHook(extra: "priority = 2"),
            Hooks("function on_award(ctx) maid.log.info(\"point\"); maid.vm.l[1] = maid.vm.l[1] * 2 end"));
        ModPackage sited = Mod("sited", SiteHook(0x5, "before", fingerprint: fingerprint),
            Hooks("function on_award(ctx) maid.log.info(\"site\"); maid.vm.l[1] = maid.vm.l[1] * 3 end"));
        ModPackage subscriber = Mod("subscriber", RequiresBase + EventHook("test.award", 1),
            Hooks("function on_award(ctx) maid.log.info(\"event\"); ctx.amount = ctx.amount + 1 end"), lua: "api = 1");
        ModLinkResult result = ModLinker.Link(linkBase, [pointer, EventBase(), subscriber, sited], []);
        Assert.True(result.Succeeded, result.Report.Render());

        ModReportLine order = Assert.Single(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction);
        Assert.EndsWith("handlers run in this order: sited hooks.lua:on_award (priority 0), subscriber hooks.lua:on_award on "
                        + "test.award (priority 1), pointer hooks.lua:on_award (priority 2)", order.Message);
        Assert.Contains($"hook ADDEXP 0x5 ({ExperiencePoint}): sited hooks.lua:on_award (priority 0), subscriber "
                        + "hooks.lua:on_award on test.award (priority 1), pointer hooks.lua:on_award (priority 2)", result.Report.Lua);

        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = result.Lua.Stack, Plan = result.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        var vm = new VirtualMachine(Sys4Loader.Parse(RunAddExp, HimegariTable, AddExp), HimegariTable, new HeadlessWaits(),
                                    scripting: scripting);
        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(20, vm.Globals[0x100]);   // (3 × 3 + 1) × 2
        Assert.Equal(["site", "event", "point"], scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                                          .Where(text => text is "site" or "event" or "point"));
    }

    [Theory]
    [InlineData(0xb, "api = 1", null, "a site hook hands its handler the frame and operands, which needs the vm capability")]
    [InlineData(0xb, null, "sha256:2222222222222222222222222222222222222222222222222222222222222222",
                "the hook was written for ADDEXP.BIN sha256:2222")]
    [InlineData(0x6, null, null, "0x6 is not the start of an instruction of ADDEXP.BIN")]
    public void ASiteHookNeedsVmItsRevisionAndAnInstructionsStart(int site, string? lua, string? fingerprint, string message)
    {
        ModPackage mod = lua == null
            ? Mod("m", SiteHook(site, "before", fingerprint: fingerprint), Hooks(Doubles))
            : Mod("m", SiteHook(site, "before", fingerprint: fingerprint), Hooks(Doubles), lua: lua);
        Assert.Equal(["m"], Stop(ModLinker.Link(SiteBase(), [mod], []), message).Mods);
    }

    [Fact]
    public void ASiteHookOnAScriptTheCatalogLacksIsAnError()
        => Stop(ModLinker.Link(SiteBase(), [Mod("m", SiteHook(0x0, "before", script: "NONE.BIN"), Hooks(Doubles))], []),
                "the base catalog has no NONE.BIN");

    // ------------------------------------------------------------------------------------------- script calls (§10)

    /// <summary>Scripts for the calls' check: CALLEE (id 5) calls SUB2 (id 6) and a script from a cell, sleeps and runs
    /// op 0xae; SUB2 saves, calls CALLEE back and returns; SAFE (id 7) only writes a cell.</summary>
    private static readonly Dictionary<string, byte[]> CallScripts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["CALLEE.BIN"] = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
        {
            (0x55, [new Operand(3, 0x100), new Operand(0, 5)]),
            (0x3, [new Operand(0, 6)]),
            (0x3, [new Operand(3, 0x50)]),
            (0xc8, [new Operand(0, 10)]),
            (0xae, []),
            (0x5, []),
        }, [], "SYS4422"),
        ["SUB2.BIN"] = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
        {
            (0x19e, [new Operand(3, 0x20), new Operand(0, 1)]),
            (0x3, [new Operand(0, 5)]),
            (0x5, []),
        }, [], "SYS4422"),
        ["SAFE.BIN"] = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
        {
            (0x55, [new Operand(3, 0x100), new Operand(0, 5)]),
            (0x5, []),
        }, [], "SYS4422"),
    };

    private ModLinkBase CallBase() => SyntheticBase() with
    {
        ReadScript = name => CallScripts.GetValueOrDefault(name),
        Modules = [Ome.Script.Modules.GameModule.Scripts("himegari", [("CALLEE.BIN", 5), ("SUB2.BIN", 6), ("SAFE.BIN", 7)])],
    };

    private const string CallingHook = "[[hooks]]\nengine = \"ome.session.resumed\"\nhandler = \"hooks.lua:on_award\"\n";

    [Fact]
    public void TheScriptsAModCallsAreWalkedThroughTheirCallsAndAWaitASaveOrAMissingScriptIsReportedFirst()
    {
        // Gate 9: omp check reports what would refuse a call before any of it runs.
        ModPackage mod = Mod("m", CallingHook, Hooks(Doubles),
                             lua: "api = 1\ncapabilities = [\"vm\"]\ncalls = [\"CALLEE\", \"safe.bin\", \"MISSING\"]");
        ModLinkResult result = ModLinker.Link(CallBase(), [mod], []);

        Assert.False(result.Succeeded);
        Assert.Equal(
        [
            "lua.calls: CALLEE calls SUB2: SUB2.BIN at 0x0 (op 0x19e save-numbered-slot) saves, and a called script cannot save",
            "lua.calls: neither the catalog nor the mod's [scripts] has MISSING",
        ], Stopping(result).Select(line => line.Message).Order(StringComparer.Ordinal));
        string[] notes = result.Report.Lines.Where(line => line.Class == ModReportClass.Note && line.Message.StartsWith("lua.calls", StringComparison.Ordinal))
            .Select(line => line.Message).ToArray();
        Assert.Equal(
        [
            "lua.calls: CALLEE: CALLEE.BIN at 0x8 (op 0x3 call-script) calls a script whose id comes from a cell, which the check "
            + "cannot follow",
            "lua.calls: CALLEE: CALLEE.BIN at 0xb (op 0xc8 sleep) may wait, and the call fails if it does",
            "lua.calls: CALLEE: CALLEE.BIN at 0xe (op 0xae continue-save-load-stack-restore) continues a load's restore, so the "
            + "call fails while a restore is pending",
        ], notes.Order(StringComparer.Ordinal));
        // SUB2 calls CALLEE back: each script is walked once.
        Assert.Single(result.Report.Lines, line => line.Message.Contains("op 0xc8", StringComparison.Ordinal));

        // SAFE alone links; the runtime enforces the list by catalog name, the report shows it, and the cache keeps it.
        ModPackage safe = Mod("m", CallingHook, Hooks(Doubles), lua: "api = 1\ncapabilities = [\"vm\"]\ncalls = [\"safe.bin\"]");
        ModLinkResult linked = ModLinker.Link(CallBase(), [safe], []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.Equal(["SAFE"], Assert.Single(linked.Lua.Stack.Mods).CallList);
        Assert.Contains("mod m 1.0.0: capabilities vm (opaque); writes no name, and any cell by address; calls SAFE",
                        linked.Report.Lua);
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", CallBase(), linked);
        Assert.Equal(["SAFE"], Assert.Single(ModLinkCache.TryOpen(cache, "key")!.LuaStack.Mods).CallList);
    }

    /// <summary>Ver 2.0 of 冥色の隷姫: its ADDUNIT, which the base mod calls, runs a script of the game's own append.</summary>
    [Fact]
    public void ACalledScriptsCallIntoTheInstallsAppendIsFollowedAndRecorded()
    {
        byte[] outer = ScriptAssembler.AssembleBytes(new List<(int, Operand[])> { (0x3, [new Operand(0, 8)]), (0x5, []) }, [], "SYS4422");
        ModLinkBase Base(byte[]? extra) => CallBase() with
        {
            ReadScript = name => name.Equals("OUTER.BIN", StringComparison.OrdinalIgnoreCase) ? outer : null,
            ReadAppendScript = name => name.Equals("$1$EXTRA.BIN", StringComparison.OrdinalIgnoreCase) ? extra : null,
            Modules = [Ome.Script.Modules.GameModule.Scripts("himegari", [("OUTER.BIN", 5), ("$1$EXTRA.BIN", 8), ("CALLEE.BIN", 6)])],
        };
        ModPackage mod = Mod("m", CallingHook, Hooks(Doubles), lua: "api = 1\ncapabilities = [\"vm\"]\ncalls = [\"OUTER\"]");

        ModLinkResult missing = ModLinker.Link(Base(null), [mod], []);
        Assert.Equal(["lua.calls: OUTER calls $1$EXTRA: the catalog has no $1$EXTRA.BIN"], Stopping(missing).Select(line => line.Message));
        ModLinkResult saves = ModLinker.Link(Base(CallScripts["SUB2.BIN"]), [mod], []);
        Assert.Contains("lua.calls: OUTER calls $1$EXTRA: $1$EXTRA.BIN at 0x0 (op 0x19e save-numbered-slot) saves, and a called script "
                        + "cannot save", Stopping(saves).Select(line => line.Message));

        // The link's cache entry names the append's script too, and is a miss once the install has another.
        string mods = Path.Combine(_root, "append-mods");
        ModStackResult first = ModStack.Prepare(Base(CallScripts["SAFE.BIN"]), [mod], ["m"], mods);
        Assert.True(first.Succeeded, first.Report.Render());
        Assert.Equal(OmsPatchPlan.FingerprintOf(CallScripts["SAFE.BIN"]), first.Layer!.Manifest.ScriptsRead["$1$EXTRA.BIN"]);
        Assert.True(ModStack.Prepare(Base(CallScripts["SAFE.BIN"]), [mod], ["m"], mods).FromCache);
        ModStackResult again = ModStack.Prepare(Base(CallScripts["SUB2.BIN"]), [mod], ["m"], mods);
        Assert.False(again.Succeeded);
        Assert.False(again.FromCache);
    }

    private static string Oms(string name, string body)
        => $"oms 1\nscript \"{name}\"\n\n{string.Join("\n", body.Split('\n').Select(line => "    " + line))}\n";

    [Fact]
    public void AModsOwnScriptOnItsCallsIsItsCatalogRecordAndIsWalkedLikeAGameScript()
    {
        // The mod's WAITER shadows the game's: the list names the mod's record, by its catalog name.
        ModLinkBase linkBase = CallBase() with
        {
            // A compiled script's header carries the table's ABI, so the mod's WAITER needs Himegari's table.
            Table = HimegariTable,
            Intrinsics = new IntrinsicCatalog(HimegariTable, Contracts),
            InstallSelectors = new HashSet<int> { 1 },
            ReadScript = name => name.Equals("WAITER.BIN", StringComparison.OrdinalIgnoreCase) ? CallScripts["SAFE.BIN"]
                                 : CallScripts.GetValueOrDefault(name),
        };
        var files = Hooks(Doubles);
        files["scripts/WAITER.oms"] = Oms("WAITER", "G[0x400] = 1\nsleep(0xa)\nexit");
        ModPackage mod = Mod("m", CallingHook + "\n[scripts]\nnames = [\"WAITER\"]\n", files,
                             lua: "api = 1\ncapabilities = [\"vm\"]\ncalls = [\"waiter\", \"SAFE\"]");
        ModLinkResult result = ModLinker.Link(linkBase, [mod], []);

        Assert.True(result.Succeeded, result.Report.Render());
        ModRuntimeMod linked = Assert.Single(result.Lua.Stack.Mods);
        Assert.Equal(["$2$WAITER", "SAFE"], linked.CallList);
        Assert.Equal([("WAITER", "$2$WAITER")], linked.OwnScripts!.Select(pair => (pair.Key, pair.Value)));
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.Note
            && line.Message.StartsWith("lua.calls: WAITER: $2$WAITER.BIN at 0x", StringComparison.Ordinal)
            && line.Message.EndsWith("(op 0xc8 sleep) may wait, and the call fails if it does", StringComparison.Ordinal));
        Assert.Contains("calls WAITER ($2$WAITER), SAFE", Assert.Single(result.Report.Lua, line => line.StartsWith("mod m ", StringComparison.Ordinal)));

        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", linkBase, result);
        ModRuntimeMod cached = Assert.Single(ModLinkCache.TryOpen(cache, "key")!.LuaStack.Mods);
        Assert.Equal(linked.CallList, cached.CallList);
        Assert.Equal([("WAITER", "$2$WAITER")], cached.OwnScripts!.Select(pair => (pair.Key, pair.Value)));
        Assert.Equal(("m", "m"), (linked.Name, cached.Name));   // the manifest's name comes back from the cache
    }

    [Fact]
    public void AModThatListsCallsNeedsVm()
        => Assert.Equal(["m"], Stop(ModLinker.Link(CallBase(), [Mod("m", CallingHook, Hooks("function on_award(e) end"),
                                                                    lua: "api = 1\ncalls = [\"SAFE\"]")], []),
                                    "lua.calls: maid.vm.call is raw access, so a mod that lists calls needs the vm capability").Mods);

    private static string ScriptHook(string when, string extra = "", string script = AddExp)
        => $"[[hooks]]\nscript = \"{script}\"\nwhen = \"{when}\"\nhandler = \"hooks.lua:on_award\"\n{extra}";

    [Fact]
    public void AScriptHookBindsItsScriptWithEnterAndExitListsAndTheCacheKeepsThem()
    {
        ModPackage first = Mod("first", ScriptHook("enter") + "\n" + ScriptHook("exit"), Hooks(Doubles));
        ModPackage second = Mod("second", ScriptHook("enter", "priority = -1"), Hooks(Doubles));
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [first, second], []);

        Assert.True(result.Succeeded, result.Report.Render());
        PlannedScript planned = result.Lua.Plan.Scripts["ADDEXP"];
        Assert.Equal([(1, -1), (0, 0)], planned.Enter.Select(h => (h.LoadOrder, h.Priority)));
        Assert.Equal([0], planned.Exit.Select(h => h.LoadOrder));
        Assert.Empty(result.Lua.Plan.Sites);
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
            && line.Message == "enter: handlers run in this order: second hooks.lua:on_award (priority -1), first hooks.lua:on_award (priority 0)");
        Assert.Contains("hook ADDEXP enter: second hooks.lua:on_award (priority -1), first hooks.lua:on_award (priority 0)",
                        result.Report.Lua);
        Assert.Contains("hook ADDEXP exit: first hooks.lua:on_award (priority 0)", result.Report.Lua);

        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SyntheticBase(), result);
        PlannedScript cached = ModLinkCache.TryOpen(cache, "key")!.HookPlan.Scripts["ADDEXP"];
        Assert.Equal(planned.Enter, cached.Enter);
        Assert.Equal(planned.Exit, cached.Exit);
    }

    [Fact]
    public void AScriptHookNeedsVmAScriptOfTheCatalogAndOneNoModReplaces()
    {
        Stop(ModLinker.Link(SyntheticBase(), [Mod("m", ScriptHook("enter"), Hooks(Doubles), lua: "api = 1")], []),
             "a script hook hands its handler the frame, which needs the vm capability");
        Stop(ModLinker.Link(SyntheticBase(), [Mod("m", ScriptHook("exit", script: "NONE.BIN"), Hooks(Doubles))], []),
             "the base catalog has no NONE.BIN");
        ModPackage replacer = Mod("replacer", files: new() { ["replace/ADDEXP.BIN"] = "replacement" }, lua: "api = 1");
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [replacer, Mod("hooker", ScriptHook("enter"), Hooks(Doubles))], []),
                                  "replacer replaces ADDEXP.BIN, and the hook names the original's entry and exit");
        Assert.Equal(ModReportClass.HardConflict, line.Class);
    }

    [Theory]
    [InlineData("site", 0x0, null)]
    [InlineData("point", 0xb, null)]
    [InlineData("site", 0x5, "(op 0x3 call-script), which calls a script and ends its frame, the scene or the run; only")]
    [InlineData("site", 0x8, "(op 0x72 wait-for-input), which may wait, calls a script and ends its frame, the scene or the run")]
    [InlineData("site", 0x10, "(op 0x2 exit), which ends its frame, the scene or the run")]
    [InlineData("site", 0x11, "(op 0x8c jmp), which jumps; only")]
    [InlineData("site", 0x14, "(op 0x19e save-numbered-slot), which saves; only")]
    public void SkipIsRefusedOnAnInstructionThatDoesNotGoOnToTheNextOne(string form, int site, string? refusal)
    {
        // Spec §7.1, from the instruction's facts in the base script.
        string hook = form == "point" ? PointHook(extra: "skip = true") : SiteHook(site, "before", extra: "skip = true");
        ModLinkResult result = ModLinker.Link(SiteBase(), [Mod("m", hook, Hooks(Doubles))], []);
        if (refusal == null)
        {
            Assert.True(result.Succeeded, result.Report.Render());
            Assert.True(Assert.Single(Assert.Single(result.Lua.Plan.Sites["ADDEXP"]).Handlers).Skip);
            Assert.Contains(result.Report.Lua, line => line.EndsWith("m hooks.lua:on_award (priority 0, may skip)", StringComparison.Ordinal));
        }
        else
            Assert.Contains($"skip = true on the instruction at 0x{site:x} {refusal}", Stop(result, "skip = true").Message);
    }

    [Fact]
    public void AnAfterHookAcrossACallOrAWaitAndOneOnAnExitGetNotes()
    {
        // Spec §7.1: across a call or a wait a save can come between, and an exit never finishes. A mov, and a before
        // hook on the wait, get none.
        ModPackage mod = Mod("m", SiteHook(0x5, "after") + "\n" + SiteHook(0x8, "after") + "\n" + SiteHook(0x10, "after")
                                  + "\n" + SiteHook(0x0, "after") + "\n" + SiteHook(0x8, "before"), Hooks(Doubles));
        ModLinkResult result = ModLinker.Link(SiteBase(), [mod], []);

        Assert.True(result.Succeeded, result.Report.Render());
        string[] notes = result.Report.Lines.Where(line => line.Class == ModReportClass.Note && line.Script == AddExp)
            .Select(line => line.Message).ToArray();
        Assert.Equal(3, notes.Length);
        Assert.StartsWith("hooks[0] site ADDEXP.BIN: the instruction at 0x5 (op 0x3 call-script) calls a script, so the after "
                          + "hook fires only once it has finished; a save made before then", notes[0]);
        Assert.StartsWith("hooks[1] site ADDEXP.BIN: the instruction at 0x8 (op 0x72 wait-for-input) may wait and calls a script",
                          notes[1]);
        Assert.Equal("hooks[2] site ADDEXP.BIN: the instruction at 0x10 (op 0x2 exit) ends its frame, the scene or the run, so the "
                     + "after hook never fires; a script exit hook sees a frame's return", notes[2]);
    }

    // ------------------------------------------------------------------------------------------- gate 3 on the install

    private static string Patch(string body)
        => $"oms 1\npatch \"{AddExp}\" fingerprint \"{AddExpFingerprint}\"\nuse himegari.globals\n\nlocal int exp @ 0x1\n\n{body}\n";

    private ModPackage OmsMod(string id, string body) => OmsMod(id, "himegari", Patch(body));

    /// <summary>A version 1 package of <paramref name="profile"/> with one fragment, <paramref name="patch"/>.</summary>
    private ModPackage OmsMod(string id, string profile, string patch)
    {
        string folder = Path.Combine(_root, id + "-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(Path.Combine(folder, "patches"));
        File.WriteAllText(Path.Combine(folder, "manifest.toml"), $"""
            omp = 1
            id = "{id}"
            name = "{id}"
            version = "1.0.0"

            [game]
            profile = "{profile}"
            target = "native"
            """);
        File.WriteAllText(Path.Combine(folder, "patches", "addexp.oms"), patch);
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void AHookOnAnInstructionAPatchReplacedNamesBothModsAndAPatchBeforeItMovesTheHook()
    {
        ModLinkBase linkBase = InstalledBase();
        ModPackage hooker = Mod("hooker", PointHook(), Hooks(Doubles));

        ModPackage replacing = OmsMod("replacing", "replace site 0x9a through 0x9a {\n    exp = exp\n}");
        ModReportLine line = Stop(ModLinker.Link(linkBase, [replacing, hooker], []), "replaced the instruction at 0x9a");
        Assert.Equal(ModReportClass.HardConflict, line.Class);
        Assert.Equal(["hooker", "replacing"], line.Mods.Order(StringComparer.Ordinal));

        // The guide's patch inserts before the point: the hook binds to the original instruction, which moved.
        ModPackage inserting = OmsMod("inserting", $"before site {ExperiencePoint} {{\n    exp = exp * 2\n}}");
        ModLinkResult result = ModLinker.Link(linkBase, [inserting, hooker], []);
        Assert.True(result.Succeeded, result.Report.Render());
        PlannedSite site = Assert.Single(result.Lua.Plan.Sites["ADDEXP"]);
        Assert.Equal(0x9a, site.Site);
        Assert.True(site.Offset > 0x9a);
        Assert.Equal(site.Offset, result.Scripts[AddExp].Offsets!.Map(0x9a));
        ModPackage siteHooker = Mod("site-hooker", SiteHook(0x9a, "after", fingerprint: AddExpFingerprint), Hooks(Doubles));
        ModLinkResult bySite = ModLinker.Link(linkBase, [inserting, siteHooker], []);
        Assert.True(bySite.Succeeded, bySite.Report.Render());
        Assert.Equal((site.Offset, 0x9a, 1), (bySite.Lua.Plan.Sites["ADDEXP"][0].Offset, bySite.Lua.Plan.Sites["ADDEXP"][0].Site,
                                              bySite.Lua.Plan.Sites["ADDEXP"][0].AfterList.Count));

        // The cache keeps the sources and the plan, and the layer maps the linked offset back.
        string cache = Path.Combine(_root, "cache");
        MountedModLayer layer = ModLinkCache.Write(cache, "key", linkBase, result);
        MountedModLayer reopened = ModLinkCache.TryOpen(cache, "key")!;
        Assert.NotNull(reopened);
        Assert.Equal(result.Lua.Stack.Handlers, reopened.LuaStack.Handlers);
        Assert.Equal(Doubles, Assert.Single(Assert.Single(reopened.LuaStack.Mods).Files).Text);
        PlannedSite cached = Assert.Single(reopened.HookPlan.Sites["ADDEXP"]);
        Assert.Equal((site.Offset, site.Site, site.Point), (cached.Offset, cached.Site, cached.Point));
        Assert.Equal(0x9a, reopened.ScriptSites.Site(AddExp, site.Offset));
        Assert.Null(reopened.ScriptSites.Site(AddExp, 0x9a));   // the inserted instruction: no original
        Assert.Equal(["inserting"], reopened.ScriptSites.ChangedBy(AddExp));
        Assert.Equal(0x10, reopened.ScriptSites.Site("SC0000", 0x10));
        Assert.Equal(layer.Manifest.Lua!.Runtime, LuaModRuntime.RuntimeIdentity);

        // A missing source makes the entry incomplete.
        File.Delete(Path.Combine(reopened.Directory, LinkedLuaEntry.PathOf("hooker", "hooks.lua")));
        Assert.Null(ModLinkCache.TryOpen(cache, "key"));
    }

    // ------------------------------------------------------------------------------- base mods and write lists (§9.3)

    private const string BaseLayout = """
        {"layout": 1, "profile": "himegari", "globals": [
        {"name": "stage_turn_limit", "bank": "G", "address": "0x11", "dims": [], "aliases": ["turn_limit"]},
        {"name": "unit_current_levels", "bank": "G", "address": "0x100", "dims": [4]}
        ]}
        """;

    private ModPackage BaseMod() => Mod("test-base", files: new() { ["layout/globals.json"] = BaseLayout });

    private ModPackage Writer(string writes)
        => Mod("writer", "[[requires]]\nid = \"test-base\"\nversion = \">=1, <2\"",
               new() { ["lua/init.lua"] = "return {}" }, lua: $"api = 1\nwrites = [{writes}]");

    [Fact]
    public void ABaseModJoinsTheStackWithItsLayoutAndAWriteListBecomesGlobalNames()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [Writer("\"turn_limit\", \"unit_current_levels\", \"stage_turn_limit\""),
                                                                BaseMod()], []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.Equal(["test-base", "writer"], result.Lua.Stack.Mods.Select(mod => mod.Id));
        ModRuntimeMod baseMod = result.Lua.Stack.Mods[0], writer = result.Lua.Stack.Mods[1];
        Assert.Empty(baseMod.Files);
        Assert.Equal(["stage_turn_limit", "unit_current_levels"], baseMod.Layout!.Globals.Select(global => global.Name));
        Assert.Null(writer.Layout);
        Assert.Equal(["stage_turn_limit", "unit_current_levels"], writer.WriteList);

        // The cache keeps the layout and the list.
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SyntheticBase(), result);
        MountedModLayer reopened = ModLinkCache.TryOpen(cache, "key")!;
        Assert.Equal(BaseLayout, reopened.LuaStack.Mods[0].Layout!.Json);
        Assert.Equal(writer.WriteList, reopened.LuaStack.Mods[1].WriteList);
        File.Delete(Path.Combine(reopened.Directory, LinkedLuaEntry.LayoutPathOf("test-base")));
        Assert.Null(ModLinkCache.TryOpen(cache, "key"));
    }

    [Fact]
    public void AListedNameTheBaseModDoesNotExportIsALinkError()
    {
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [BaseMod(), Writer("\"stage_turn_limit\", \"no_such_name\"")], []),
                                  "lua.writes: 'no_such_name' is not a name test-base exports");
        Assert.Equal(["writer"], line.Mods);
    }

    [Fact]
    public void TheShippedBaseModIsMountedForAModThatRequiresItAndItsListIsCheckedAgainstIt()
    {
        ModPackage user = Mod("user", "[[requires]]\nid = \"himegari-base\"\nversion = \">=1, <2\"",
                              new() { ["lua/init.lua"] = "return {}" }, lua: "api = 1\nwrites = [\"stage_turn_limit\"]");
        var report = new ModLinkReport();
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], report);
        _opened.AddRange(shipped);
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [user, .. shipped], []);
        Assert.True(result.Succeeded, result.Report.Render());
        // The base mod requires ome-records, which the engine ships and mounts first.
        Assert.Equal(["ome-records", "himegari-base", "user"], result.Lua.Stack.Mods.Select(mod => mod.Id));
        Assert.True(result.Lua.Stack.Mods[0].Library);
        Assert.True(result.Lua.Stack.Mods[1].Layout!.TryGet("unit_current_levels", out _));
    }

    // ------------------------------------------------------------------------------------------- watches (§7.3)

    private const string WatchLayout = """
        {"layout": 1, "profile": "himegari", "globals": [
        {"name": "speed", "bank": "GF", "address": "0x10", "dims": []},
        {"name": "stage_turn_limit", "bank": "G", "address": "0x11", "dims": [], "aliases": ["turn_limit"]},
        {"name": "hero_name", "bank": "GS", "address": "0x20", "dims": []},
        {"name": "unit_current_levels", "bank": "G", "address": "0x100", "dims": [4]},
        {"name": "unit_grid", "bank": "G", "address": "0x200", "dims": [2, 3]},
        {"name": "open_table", "bank": "G", "address": "0x300", "dims": [null]}
        ]}
        """;

    private ModPackage WatchBase() => Mod("test-base", files: new() { ["layout/globals.json"] = WatchLayout });

    private static string Watch(string target, string extra = "")
        => $"[[hooks]]\nwatch = \"{target}\"\nhandler = \"hooks.lua:on_write\"\n{extra}\n";

    private const string Requires = "[[requires]]\nid = \"test-base\"\nversion = \">=1, <2\"\n\n";
    private const string OnWrite = "function on_write(ctx) end";

    /// <summary>A mod without vm that requires the base mod and has <paramref name="hooks"/>.</summary>
    private ModPackage Watcher(string hooks, string id = "watcher")
        => Mod(id, Requires + hooks, Hooks(OnWrite), lua: "api = 1");

    [Fact]
    public void AWatchOnANameBindsThroughTheBaseModWithoutVmAndOneCellIsOneWatchInTheMergedOrder()
    {
        ModPackage watcher = Watcher(Watch("turn_limit") + Watch("unit_grid[*]") + Watch("hero_name"));
        ModPackage raw = Mod("raw", Watch("G[0x11]", "priority = -1"), Hooks(OnWrite));
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [WatchBase(), watcher, raw], []);

        Assert.True(result.Succeeded, result.Report.Render());
        IReadOnlyList<PlannedWatch> watches = result.Lua.Plan.Watches;
        Assert.Equal([("stage_turn_limit", CellKind.Integer, 0x11, 1), ("unit_grid[*]", CellKind.Integer, 0x200, 6),
                      ("hero_name", CellKind.String, 0x20, 1)],
                     watches.Select(watch => (watch.Watch, watch.Kind, watch.Address, watch.Count)));
        Assert.Equal([("raw", -1), ("watcher", 0)],
                     watches[0].Handlers.Select(handler => (result.Lua.Stack[handler.Handler].ModId, handler.Priority)));
        Assert.Equal(("unit_grid", 2, 3), (watches[1].Global, watches[1].Dimensions, watches[1].RowWidth));
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
            && line.Message == "watch stage_turn_limit: handlers run in this order: raw hooks.lua:on_write (priority -1), "
                               + "watcher hooks.lua:on_write (priority 0)");
        Assert.Contains("watch unit_grid[*] (G[0x200..0x205]): watcher hooks.lua:on_write (priority 0)", result.Report.Lua);
        Assert.Contains("watch hero_name (GS[0x20]): watcher hooks.lua:on_write (priority 0)", result.Report.Lua);

        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SyntheticBase(), result);
        IReadOnlyList<PlannedWatch> cached = ModLinkCache.TryOpen(cache, "key")!.HookPlan.Watches;
        static object Cells(PlannedWatch watch)
            => (watch.Watch, watch.Kind, watch.Address, watch.Count, watch.Global, watch.Dimensions, watch.RowWidth);
        Assert.Equal(watches.Select(Cells), cached.Select(Cells));
        Assert.Equal(watches.SelectMany(watch => watch.Handlers), cached.SelectMany(watch => watch.Handlers));
    }

    [Fact]
    public void TwoWatchesThatShareCellsAreAnOrderedInteraction()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(),
            [WatchBase(), Watcher(Watch("unit_current_levels[*]")), Mod("raw", Watch("G[0x102]", "priority = -1"), Hooks(OnWrite))], []);

        Assert.True(result.Succeeded, result.Report.Render());
        Assert.Equal(2, result.Lua.Plan.Watches.Count);
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
            && line.Message == "watches unit_current_levels[*] and G[0x102] share cells; on one of them the handlers run in "
                               + "this order: raw hooks.lua:on_write (priority -1), watcher hooks.lua:on_write (priority 0)");
    }

    [Theory]
    [InlineData("G[0x11]", "a watch on an address names a cell by number, which needs the vm capability")]
    [InlineData("no_such_name", "'no_such_name' is not a name test-base exports")]
    [InlineData("speed", "speed is a float global; version 1 watches integer and string globals")]
    [InlineData("turn_limit[*]", "stage_turn_limit is no table; watch \"stage_turn_limit\"")]
    [InlineData("unit_grid", "unit_grid is a table; watch \"unit_grid[*]\" for its cells")]
    [InlineData("open_table[*]", "open_table's row count is not known, so a watch on the table has no end")]
    public void AWatchTheBaseModCannotGiveIsALinkError(string target, string message)
        => Assert.Equal(["watcher"], Stop(ModLinker.Link(SyntheticBase(), [WatchBase(), Watcher(Watch(target))], []),
                                         $"hooks[0] watch {target}: {message}").Mods);

    [Fact]
    public void AWatchOnANameNeedsABaseMod()
        => Stop(ModLinker.Link(SyntheticBase(), [Mod("m", Watch("stage_turn_limit"), Hooks(OnWrite))], []),
                "a watch on a name resolves through a base mod, and the mod requires none");

    [Theory]
    [InlineData("GF[0x10]", "version 1 watches integer and string cells (G[0x…], GS[0x…]); 'GF[0x10]' is a float cell")]
    [InlineData("G[16]", "'G[16]' is not a global's name, name[*] for a whole table, or G[0x…] or GS[0x…] for a cell")]
    [InlineData("G[0x100000000]", "is not a global's name")]
    [InlineData("levels[0]", "is not a global's name")]
    public void TheReaderRefusesAWatchThatNamesNoCell(string target, string message)
    {
        string text = "omp = 3\nid = \"m\"\nname = \"m\"\nversion = \"1.0.0\"\n\n[game]\nprofile = \"himegari\"\n"
                      + "target = \"extended\"\n\n[lua]\napi = 1\n\n" + Watch(target);
        var error = Assert.Throws<ModManifestException>(() => ManifestReader.Parse(text));
        Assert.Contains(error.Problems, problem => problem.Contains(message, StringComparison.Ordinal));
    }

    [Fact]
    public void TheCacheKeyNamesTheRuntimeOnlyForAStackWithLua()
    {
        ModPackage lua = Mod("m", PointHook(), Hooks(Doubles));
        ModPackage plain = Mod("plain", lua: "api = 1");   // a [lua] table takes part in the Lua link
        ModLinkBase withRuntime = SyntheticBase(), other = SyntheticBase() with { Lua = new LazyModRuntime("other", () => null!) };
        Assert.NotEqual(ModLinkCache.ComputeKey(withRuntime, [lua], ""), ModLinkCache.ComputeKey(other, [lua], ""));
        Assert.Equal(ModLinkCache.ComputeKey(withRuntime, [], ""), ModLinkCache.ComputeKey(other, [], ""));
        Assert.True(ModLuaLinker.ShipsLua(plain));
    }

    // ------------------------------------------------------------------------------- the write scan and --lua-dev (§9.3)

    private const string Writes = """
        local game = require("test-base")
        game.g.turn_limit = 1
        game.g.stage_turn_limit = 2
        game.table("unit_current_levels")[1] = 3
        game.g.no_such = 4
        """;

    private ModPackage ScannedWriter(string writes = "\"turn_limit\"", string id = "writer")
        => Mod(id, RequiresBase, new() { ["lua/init.lua"] = Writes }, lua: $"api = 1\nwrites = [{writes}]");

    [Fact]
    public void TheWriteScanReportsANameTheListLacksWithTheListAsItShouldRead()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [BaseMod(), ScannedWriter()], []);
        Assert.True(result.Succeeded, result.Report.Render());
        // An alias in the source is its global; the list already names it.
        ModUndeclaredWrite write = Assert.Single(result.Lua.Undeclared);
        Assert.Equal(new ModUndeclaredWrite("writer", "init.lua", "unit_current_levels"), write);
        ModReportLine note = Assert.Single(result.Report.Lines, line => line.Message.StartsWith("the source writes names", StringComparison.Ordinal));
        Assert.Equal((ModReportClass.Note, "writer"), (note.Class, note.Mods.Single()));
        Assert.Equal("the source writes names its [lua] writes list lacks: unit_current_levels (lua/init.lua); each write fails "
                     + "when it runs, and omp build refuses the mod. The list should read writes = [\"stage_turn_limit\", "
                     + "\"unit_current_levels\"]", note.Message);
        Assert.Contains(result.Report.Lines, line => line.Message == "lua/init.lua writes no_such by name, which test-base does not "
                                                                     + "export; that write fails when it runs");
        Assert.DoesNotContain(result.Report.Lines, line => line.Message.Contains("milestone 3", StringComparison.Ordinal));

        // A base mod's own names have no list, and a mod that requires no base mod names no game cells.
        ModPackage baseWithLua = Mod("test-base", files: new() { ["layout/globals.json"] = BaseLayout,
                                                                ["lua/init.lua"] = "maid.names.g.stage_turn_limit = 1 return {}" });
        ModPackage plain = Mod("plain", files: new() { ["lua/init.lua"] = "local t = { g = {} } t.g.anything = 1" }, lua: "api = 1");
        ModLinkResult quiet = ModLinker.Link(SyntheticBase(), [baseWithLua, plain], []);
        Assert.True(quiet.Succeeded, quiet.Report.Render());
        Assert.Empty(quiet.Lua.Undeclared);
        Assert.DoesNotContain(quiet.Report.Lines, line => line.Message.Contains("by name", StringComparison.Ordinal)
                                                          || line.Message.Contains("the source writes", StringComparison.Ordinal));
    }

    [Fact]
    public void OmpBuildRefusesAModWhoseSourceWritesANameItsListLacks()
    {
        string baseFolder = BaseMod().Location;
        var console = new StringWriter();
        Assert.Equal(1, OmpCommands.Build(SyntheticBase(), ScannedWriter().Location, Path.Combine(_root, "refused.omp"),
                                          [baseFolder], console));
        Assert.Contains("omp build: writer writes names its [lua] writes list lacks: unit_current_levels (lua/init.lua)",
                        console.ToString());
        Assert.False(File.Exists(Path.Combine(_root, "refused.omp")));

        console = new StringWriter();
        int built = OmpCommands.Build(SyntheticBase(), ScannedWriter("\"turn_limit\", \"unit_current_levels\"").Location,
                                      Path.Combine(_root, "out", "built.omp"), [baseFolder], console);
        Assert.True(built == 0, console.ToString());
        Assert.True(File.Exists(Path.Combine(_root, "out", "built.omp")));   // the output's folder is made
    }

    [Fact]
    public void LuaDevLetsAnUnpackedModsUndeclaredWriteThroughAndKeepsAPackedModsList()
    {
        Assert.True(Ome.Mods.Launch.ModLaunchOptions.Resolve(["--lua-dev"], _root).LuaDev);
        Assert.False(Ome.Mods.Launch.ModLaunchOptions.Resolve([], _root).LuaDev);
        ModLinkBase dev = SyntheticBase() with { LuaDev = true };

        ModLinkResult result = ModLinker.Link(dev, [BaseMod(), ScannedWriter()], []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.True(result.Lua.Stack.Mods.Single(mod => mod.Id == "writer").LuaDev);
        Assert.False(result.Lua.Stack.Mods.Single(mod => mod.Id == "test-base").LuaDev);
        Assert.Contains(result.Report.Lines, line => line.Message.StartsWith("runs under --lua-dev", StringComparison.Ordinal));
        Assert.Contains(result.Report.Lines, line => line.Message.Contains("--lua-dev lets them through", StringComparison.Ordinal));
        // The cache keeps the mark, and the flag is part of the key.
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", dev, result);
        Assert.True(ModLinkCache.TryOpen(cache, "key")!.LuaStack.Mods.Single(mod => mod.Id == "writer").LuaDev);
        IReadOnlyList<ModPackage> stack = [BaseMod(), ScannedWriter()];
        Assert.NotEqual(ModLinkCache.ComputeKey(dev, stack, ""), ModLinkCache.ComputeKey(SyntheticBase(), stack, ""));

        // A packed mod's list is enforced.
        string packed = Path.Combine(_root, "writer-packed.omp");
        Assert.Equal(0, OmpCommands.Build(SyntheticBase(), ScannedWriter("\"turn_limit\", \"unit_current_levels\"", "writer").Location,
                                          packed, [BaseMod().Location], new StringWriter()));
        ModPackage omp = ModPackage.Open(packed);
        _opened.Add(omp);
        ModLinkResult packedResult = ModLinker.Link(dev, [BaseMod(), omp], []);
        Assert.True(packedResult.Succeeded, packedResult.Report.Render());
        Assert.False(packedResult.Lua.Stack.Mods.Single(mod => mod.Id == "writer").LuaDev);
        Assert.Contains(packedResult.Report.Lines, line => line.Message == "is packed, so --lua-dev does not apply: its [lua] writes list is enforced");
    }

    // ------------------------------------------------------------------------------------------- events (§9.2, gate 5)

    private const string Events = """
        [[event]]
        name = "test.award"
        point = "himegari.experience.after_calculation"

        [[event.field]]
        name = "amount"
        at = "L[0x1]"
        type = "int"
        access = "rw"

        [[event.field]]
        name = "limit"
        at = "turn_limit"
        type = "int"

        [[event]]
        name = "test.computed"
        raised_by = "lua"

        [[event.field]]
        name = "amount"
        type = "int"
        access = "rw"
        """;

    private ModPackage EventBase(string events = Events, string? points = null)
    {
        var files = new Dictionary<string, string> { ["layout/globals.json"] = BaseLayout, ["events/award.toml"] = events };
        if (points != null) files["layout/points.json"] = points;
        return Mod("test-base", files: files);
    }

    private const string RequiresBase = "[[requires]]\nid = \"test-base\"\nversion = \">=1, <2\"\n";

    private static string EventHook(string name, int priority = 0, string handler = "hooks.lua:on_award")
        => $"[[hooks]]\nevent = \"{name}\"\nhandler = \"{handler}\"\npriority = {priority}\n";

    private const string Subscribes = "function on_award(ctx) ctx.amount = ctx.amount * 2 end";

    /// <summary>A mod without vm that subscribes to the events it is given.</summary>
    private ModPackage Subscriber(string id, string hooks, bool requires = true)
        => Mod(id, (requires ? RequiresBase : "") + hooks, Hooks(Subscribes), lua: "api = 1");

    [Fact]
    public void AnEventAtAPointJoinsItsInstructionsListInTheMergedOrderAndTheCacheKeepsIt()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(),
            [EventBase(), Subscriber("first", EventHook("test.award")), Subscriber("last", EventHook("test.award", 10)),
             Mod("hooker", PointHook(extra: "priority = 5"), Hooks(Doubles))], []);
        Assert.True(result.Succeeded, result.Report.Render());

        Assert.Equal(["test.award", "test.computed"], result.Lua.Stack.EventList.Select(gameEvent => gameEvent.Name));
        GameEvent award = result.Lua.Stack.Event("test.award")!;
        Assert.Equal(("test-base", ExperiencePoint), (award.Owner, string.Join(",", award.Points)));
        Assert.Equal([new GameEventField("amount", EventFieldType.Int, true, "L[0x1]", new FieldLocation.Local(CellKind.Integer, 1)),
                      new GameEventField("limit", EventFieldType.Int, false, "turn_limit",
                                         new FieldLocation.Global(CellKind.Integer, 0x11, "stage_turn_limit"))], award.Fields);

        // One instruction, one list: the subscribers and the point hook by priority, each subscriber naming its event.
        PlannedSite site = Assert.Single(result.Lua.Plan.Sites["ADDEXP"]);
        Assert.Equal((0x9a, ExperiencePoint), (site.Offset, site.Point));
        Assert.Equal([("first", "test.award"), ("hooker", null), ("last", "test.award")],
                     site.Handlers.Select(handler => (result.Lua.Stack[handler.Handler].ModId, handler.GameEvent)));
        ModReportLine order = Assert.Single(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction);
        Assert.EndsWith("handlers run in this order: first hooks.lua:on_award on test.award (priority 0), hooker hooks.lua:on_award "
                        + "(priority 5), last hooks.lua:on_award on test.award (priority 10)", order.Message);

        // The cache keeps the events and which handlers subscribe.
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SyntheticBase(), result);
        MountedModLayer reopened = ModLinkCache.TryOpen(cache, "key")!;
        Assert.Equal(result.Lua.Stack.EventList.Select(gameEvent => (gameEvent.Name, gameEvent.Owner, string.Join(",", gameEvent.Points))),
                     reopened.LuaStack.EventList.Select(gameEvent => (gameEvent.Name, gameEvent.Owner, string.Join(",", gameEvent.Points))));
        Assert.Equal(result.Lua.Stack.EventList.SelectMany(gameEvent => gameEvent.Fields),
                     reopened.LuaStack.EventList.SelectMany(gameEvent => gameEvent.Fields));
        Assert.Equal(site.Handlers, Assert.Single(reopened.HookPlan.Sites["ADDEXP"]).Handlers);
    }

    /// <summary>A base whose ADDEXP.BIN is <see cref="RunAddExp"/>, with <c>test.first</c> at its 0x0 and
    /// <c>test.second</c> at its 0x5 (and <paramref name="second"/> moves the second point).</summary>
    private ModLinkBase TwoPointBase(int second = 0x5)
    {
        string fingerprint = OmsPatchPlan.FingerprintOf(RunAddExp);
        return SyntheticBase() with
        {
            ReadScript = name => name.Equals(AddExp, StringComparison.OrdinalIgnoreCase) ? RunAddExp : null,
            PatchPoints = new OmsPatchPoints([
                new OmsPatchPoint("test.first", AddExp, null, [new OmsPatchPointSite(fingerprint, 0x0)]),
                new OmsPatchPoint("test.second", AddExp, null, [new OmsPatchPointSite(fingerprint, second)])]),
        };
    }

    private const string TwoPointEvent = """
        [[event]]
        name = "test.award"
        point = ["test.first", "test.second"]

        [[event.field]]
        name = "amount"
        at = "L[0x1]"
        type = "int"
        """;

    [Fact]
    public void AnEventAtTwoPointsIsRaisedAtEachAndTheCacheKeepsBoth()
    {
        ModPackage subscriber = Mod("subscriber", RequiresBase + EventHook("test.award"),
            Hooks("function on_award(ctx) maid.log.info(\"amount \" .. ctx.amount) end"), lua: "api = 1");
        ModLinkResult result = ModLinker.Link(TwoPointBase(), [EventBase(TwoPointEvent), subscriber], []);
        Assert.True(result.Succeeded, result.Report.Render());

        Assert.Equal(["test.first", "test.second"], result.Lua.Stack.Event("test.award")!.Points);
        Assert.Equal([(0x0, "test.first", "test.award"), (0x5, "test.second", "test.award")],
                     result.Lua.Plan.Sites["ADDEXP"].Select(site => (site.Offset, site.Point,
                                                                     Assert.Single(site.Handlers).GameEvent)));
        Assert.Contains("event test.award (test-base, at test.first, ADDEXP 0x0 and test.second, ADDEXP 0x5): fields amount "
                        + "int r; subscribers subscriber hooks.lua:on_award (priority 0)", result.Report.Lua);

        // The handler runs before each instruction: L[1] is 0 before 0x0 sets it, and 3 at 0x5.
        using (var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
               {
                   Runtime = _runtime, Stack = result.Lua.Stack, Plan = result.Lua.Plan, Errors = LuaErrorPolicy.Halt,
               }))
        {
            var vm = new VirtualMachine(Sys4Loader.Parse(RunAddExp, HimegariTable, AddExp), HimegariTable, new HeadlessWaits(),
                                        scripting: scripting);
            vm.Run();
            Assert.Equal("exit", vm.HaltReason);
            Assert.Equal(["amount 0", "amount 3"], scripting.RecentLog
                .Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                .Where(text => text.StartsWith("amount ", StringComparison.Ordinal)));
        }

        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", TwoPointBase(), result);
        MountedModLayer reopened = ModLinkCache.TryOpen(cache, "key")!;
        Assert.Equal(["test.first", "test.second"], reopened.LuaStack.Event("test.award")!.Points);
        Assert.Equal(result.Lua.Plan.Sites["ADDEXP"].Select(site => site.Handlers),
                     reopened.HookPlan.Sites["ADDEXP"].Select(site => site.Handlers));
    }

    [Fact]
    public void TwoPointsOfOneEventOnOneInstructionAreALinkError()
        => Assert.Equal(["test-base"], Stop(ModLinker.Link(TwoPointBase(second: 0x0),
                [EventBase(TwoPointEvent), Subscriber("m", EventHook("test.award"))], []),
            "test.award: test.first and test.second name one instruction (ADDEXP 0x0), so the event would be raised twice there").Mods);

    [Fact]
    public void AnEventRaisedFromLuaHasItsSubscribersInTheirOwnOrder()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(),
            [EventBase(), Subscriber("late", EventHook("test.computed", 3)), Subscriber("early", EventHook("test.computed", 1))], []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.Empty(result.Lua.Plan.Sites);
        Assert.Equal(["early", "late"], result.Lua.Plan.SubscribersOf("test.computed")
                                           .Select(handler => result.Lua.Stack[handler.Handler].ModId));
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.OrderedInteraction
                                                     && line.Message.StartsWith("test.computed: subscribers run in this order: ",
                                                                                StringComparison.Ordinal));
        string cache = Path.Combine(_root, "cache");
        ModLinkCache.Write(cache, "key", SyntheticBase(), result);
        Assert.Equal(result.Lua.Plan.SubscribersOf("test.computed"),
                     ModLinkCache.TryOpen(cache, "key")!.HookPlan.SubscribersOf("test.computed"));
    }

    [Fact]
    public void TheReportListsEachModsWritesEachHookInOrderAndEachEventWithItsSubscribers()
    {
        // Spec §12, gate 15: each mod's capabilities and writes, the hooks and the events; two mods on one name.
        ModPackage first = Mod("first", RequiresBase + EventHook("test.award"), Hooks(Subscribes),
                               lua: "api = 1\nwrites = [\"turn_limit\", \"unit_current_levels\"]");
        ModPackage second = Mod("second", RequiresBase + EventHook("test.computed", 2), Hooks(Subscribes),
                                lua: "api = 1\nwrites = [\"stage_turn_limit\"]");
        ModPackage hooker = Mod("hooker", PointHook(extra: "priority = 5")
                                          + "\n[[hooks]]\nengine = \"ome.session.start\"\nhandler = \"hooks.lua:on_start\"\n",
                                Hooks(Doubles + "\nfunction on_start(e) end"));
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [EventBase(), first, second, hooker], []);
        Assert.True(result.Succeeded, result.Report.Render());

        ModReportLine shared = Assert.Single(result.Report.Lines, line => line.Message.StartsWith("stage_turn_limit ", StringComparison.Ordinal));
        Assert.Equal(ModReportClass.OrderedInteraction, shared.Class);
        Assert.Equal(["first", "second"], shared.Mods);
        Assert.Equal("stage_turn_limit is written by first, then second (load order); the trace shows each write (--lua-trace)",
                     shared.Message);
        Assert.Contains(result.Report.Lines, line => line.Mods.SequenceEqual(["hooker"])
                                                     && line.Message.StartsWith("has the vm capability, so it is opaque",
                                                                                StringComparison.Ordinal));
        // The mods in load order: hooker requires nothing, so it may load first. Compared as text, so a difference shows
        // where it is.
        Assert.Equal(string.Join("\n", (string[])[
            "mod hooker 1.0.0: capabilities vm (opaque); writes no name, and any cell by address",
            "mod test-base 1.0.0: base mod of 2 globals; capabilities vm (opaque); writes its own names, with no list",
            "mod first 1.0.0: capabilities none; writes stage_turn_limit, unit_current_levels through test-base",
            "mod second 1.0.0: capabilities none; writes stage_turn_limit through test-base",
            $"hook ADDEXP 0x9a ({ExperiencePoint}): first hooks.lua:on_award on test.award (priority 0), "
            + "hooker hooks.lua:on_award (priority 5)",
            "hook ome.session.start: hooker hooks.lua:on_start (priority 0)",
            $"event test.award (test-base, at {ExperiencePoint}, ADDEXP 0x9a): fields amount int rw, limit int r; "
            + "subscribers first hooks.lua:on_award (priority 0)",
            "event test.computed (test-base, raised from Lua): fields amount int rw; subscribers second hooks.lua:on_award (priority 2)",
        ]), string.Join("\n", result.Report.Lua));
        // The section follows the findings, one line each, indented.
        string[] rendered = result.Report.Render().Split(Environment.NewLine);
        int section = Array.IndexOf(rendered, "lua:");
        Assert.True(section > 0 && rendered[1..section].All(line => !line.StartsWith("  ", StringComparison.Ordinal)));
        Assert.Equal(result.Report.Lua.Select(line => "  " + line), rendered[(section + 1)..^1]);
        Assert.Equal("", rendered[^1]);
        // Under --lua-dev a folder mod is opaque too.
        ModLinkResult dev = ModLinker.Link(SyntheticBase() with { LuaDev = true }, [EventBase(), first], []);
        Assert.Contains("mod first 1.0.0: capabilities none; writes stage_turn_limit, unit_current_levels through test-base, and "
                        + "under --lua-dev (opaque) any exported name its list lacks", dev.Report.Lua);
        Assert.Contains(dev.Report.Lines, line => line.Message.StartsWith("runs under --lua-dev, so it is opaque", StringComparison.Ordinal));
        // A stack without Lua has no section.
        Assert.Empty(ModLinker.Link(SyntheticBase(), [], []).Report.Lua);
    }

    [Fact]
    public void TheStartupReportKeepsTheLuaSectionWhenItLinksAndWhenItReusesTheCache()
    {
        string profile = Path.Combine(_root, "profile");
        string diagnostics = Path.Combine(profile, "diagnostics");
        ModPackage hooker = Mod("hooker", PointHook(), Hooks(Doubles));
        var options = Ome.Mods.Launch.ModLaunchOptions.Resolve(["--mod", hooker.Location], _root);
        foreach (bool cached in new[] { false, true })
        {
            Ome.Mods.Launch.ModLaunchResult launched = Ome.Mods.Launch.ModLaunch.Run(SyntheticBase(), profile, diagnostics, options);
            Assert.False(launched.Failed, launched.Report.Render());
            Assert.Equal(cached, launched.FromCache);
            string text = File.ReadAllText(Path.Combine(diagnostics, Ome.Mods.Launch.ModLaunch.ReportFile));
            Assert.Contains("  mod hooker 1.0.0: capabilities vm (opaque); writes no name, and any cell by address", text);
        }
    }

    [Fact]
    public void OmpLuaStubsDescribesTheStackAndTheProfilesBaseModWhenNoModMountsIt()
    {
        // Spec §13: with no mods, the shipped himegari-base and its experience award, for a mod not yet written.
        string output = Path.Combine(_root, "stubs");
        var console = new StringWriter();
        Assert.True(OmpCommands.LuaStubs(SyntheticBase(), null, [], output, console) == 0, console.ToString());
        Assert.Equal(["events.lua", "himegari-base.lua", "himegari.tables.schema.json", "maid.lua"],
                     Directory.GetFiles(output).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        string names = File.ReadAllText(Path.Combine(output, "himegari-base.lua"));
        Assert.StartsWith("---@meta himegari-base\n", names);
        Assert.Contains("---@class himegari_base.g\n", names);
        // Its helpers, from its lua/init.lua, with their annotations.
        Assert.Contains("-- The helpers himegari-base's lua/init.lua returns.\n", names);
        Assert.Contains("---@param item integer an item id, 1 to 999\n", names);
        Assert.EndsWith("function M.give_item(item, count) end\n\nreturn M\n", names);
        Assert.DoesNotContain("\r", names);
        Assert.Contains("---@class himegari.experience.award\n", File.ReadAllText(Path.Combine(output, "events.lua")));
        Assert.Contains("omp lua-stubs: 3 files (himegari-base; 1 events) and the shape of himegari.tables", console.ToString());
        Assert.Contains("\"workspace.library\"", console.ToString());
        // Data patches plan §6.2: the shipped base mod's shape, as the package holds it, and the line for a data file.
        using (ModPackage shipped = ShippedPackages.Open("himegari-base")!)
            Assert.Equal(shipped.ReadText(Assert.Single(shipped.Layout.Shapes).File),
                         File.ReadAllText(Path.Combine(output, "himegari.tables.schema.json")));
        Assert.Contains("omp lua-stubs: to check a data file of himegari.tables in an editor that reads JSON Schema, make its "
                        + $"first line #:schema {new Uri(Path.Combine(Path.GetFullPath(output), "himegari.tables.schema.json")).AbsoluteUri}",
                        console.ToString());

        // A stack's own base mod and events come first; the profile's is added beside them.
        string withStack = Path.Combine(_root, "stubs-stack");
        console = new StringWriter();
        Assert.True(OmpCommands.LuaStubs(SyntheticBase(), null, [EventBase().Location], withStack, console) == 0, console.ToString());
        Assert.Equal(["events.lua", "himegari-base.lua", "himegari.tables.schema.json", "maid.lua", "test-base.lua"],
                     Directory.GetFiles(withStack).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        string events = File.ReadAllText(Path.Combine(withStack, "events.lua"));
        Assert.Contains("---@class test.award\n", events);
        Assert.Contains("---@class himegari.experience.award\n", events);

        // A stack that does not link writes nothing.
        string broken = Path.Combine(_root, "stubs-broken");
        console = new StringWriter();
        Assert.Equal(1, OmpCommands.LuaStubs(SyntheticBase(), null, [Mod("broken", PointHook("hooks.lua:missing"), Hooks(Doubles)).Location],
                                             broken, console));
        Assert.Contains("omp lua-stubs: the stack does not link", console.ToString());
        Assert.False(Directory.Exists(broken));
    }

    [Fact]
    public void AnUndeclaredEventAndASubscriberThatDoesNotRequireItsOwnerAreLinkErrors()
    {
        ModReportLine line = Stop(ModLinker.Link(SyntheticBase(), [EventBase(), Subscriber("m", EventHook("test.none"))], []),
                                  "no mod of the stack declares the event 'test.none' (it declares test.award, test.computed)");
        Assert.Equal(["m"], line.Mods);
        Stop(ModLinker.Link(SyntheticBase(), [Subscriber("m", EventHook("test.none"), requires: false)], []),
             "no mod of the stack declares the event 'test.none'");
        line = Stop(ModLinker.Link(SyntheticBase(), [EventBase(), Subscriber("m", EventHook("test.award"), requires: false)], []),
                    "test-base declares test.award, and the mod does not require it");
        Assert.Equal(["m"], line.Mods);
    }

    [Fact]
    public void TwoModsThatDeclareOneEventAreAHardConflictAndItsSubscribersReportNothingMore()
    {
        ModPackage other = Mod("other", RequiresBase, new() { ["events/mine.toml"] =
            "[[event]]\nname = \"test.computed\"\nraised_by = \"lua\"\n", ["lua/init.lua"] = "return {}" }, lua: "api = 1");
        ModLinkResult result = ModLinker.Link(SyntheticBase(), [EventBase(), other, Subscriber("m", EventHook("test.computed"))], []);
        ModReportLine line = Stop(result, "test-base and other both declare the event test.computed");
        Assert.Equal(ModReportClass.HardConflict, line.Class);
        Assert.Equal(["other", "test-base"], line.Mods.Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("[[event]]\nname = \"test.award\"\npoint = \"" + ExperiencePoint + "\"\n[[event.field]]\nname = \"limit\"\nat = \"no_such\"\ntype = \"int\"",
                "events/award.toml: test.award: field limit: 'no_such': the layout names no global 'no_such'")]
    [InlineData("[[event]]\nname = \"test.award\"\nraised_by = \"lua\"\n[[event.field]]\nname = \"x\"\nat = \"L[1]\"\ntype = \"int\"",
                "events/award.toml: test.award: field x: an event raised from Lua has no locations")]
    [InlineData("[[event]\n", "events/award.toml: not valid TOML")]
    public void ADeclarationThatDoesNotLinkStopsTheLinkNamingItsFile(string events, string message)
        => Assert.Equal(["test-base"], Stop(ModLinker.Link(SyntheticBase(), [EventBase(events), Subscriber("m", EventHook("test.award"))], []),
                                            message).Mods);

    [Fact]
    public void AnEventWhosePointDoesNotBindIsANoteAndOnlyItsSubscribersDoNotLink()
    {
        const string nowhere = "[[event]]\nname = \"test.award\"\npoint = \"himegari.nowhere\"";
        // Declared and not subscribed: the stack links, and the report says why the event is not raised.
        ModLinkResult quiet = ModLinker.Link(SyntheticBase(), [EventBase(nowhere)], []);
        Assert.True(quiet.Succeeded, quiet.Report.Render());
        Assert.Contains(quiet.Report.Lines, line => line.Class == ModReportClass.Note && line.Message
            == "events/award.toml: test.award: not raised in this install, so a mod that subscribes to it does not link: "
               + "'himegari.nowhere' is not a named patch point of himegari");
        Assert.Empty(quiet.Lua.Stack.EventList);

        // A subscriber does not link, naming the declaring mod and the reason.
        ModLinkResult subscribed = ModLinker.Link(SyntheticBase(), [EventBase(nowhere), Subscriber("m", EventHook("test.award"))], []);
        Assert.Equal(["m"], Stop(subscribed, "test-base declares test.award, which is not raised in this install: "
                                             + "'himegari.nowhere' is not a named patch point of himegari").Mods);

        // Two mods that declare it are still a conflict.
        ModPackage again = Mod("again", RequiresBase, new() { ["events/again.toml"] = nowhere, ["lua/init.lua"] = "return {}" });
        Assert.Equal(ModReportClass.HardConflict,
                     Stop(ModLinker.Link(SyntheticBase(), [EventBase(nowhere), again], []), "both declare the event test.award").Class);
    }

    [Fact]
    public void AnEventAtAPointNeedsTheVmCapabilityInItsDeclaringMod()
    {
        ModPackage declarer = Mod("declarer", files: new() { ["events/x.toml"] =
            "[[event]]\nname = \"test.award\"\npoint = \"" + ExperiencePoint + "\"\n[[event.field]]\nname = \"amount\"\nat = \"L[1]\"\ntype = \"int\"\n" },
            lua: "api = 1");
        Assert.Equal(["declarer"], Stop(ModLinker.Link(SyntheticBase(), [declarer], []),
                                        "an event at a point reads the frame's cells, which needs the vm capability").Mods);
    }

    [Fact]
    public void APointLinksThroughTheBaseModsCopyWhenTheProfileHasNoPatchPoints()
    {
        string points = $$"""
            {"profile": "himegari", "points": [{"name": "{{ExperiencePoint}}", "script": "ADDEXP.BIN",
             "at": [{"fingerprint": "{{OmsPatchPlan.FingerprintOf(SyntheticAddExp)}}", "site": 154}]}]}
            """;
        ModLinkBase noPoints = SyntheticBase() with { PatchPoints = null };
        ModLinkResult result = ModLinker.Link(noPoints,
            [EventBase(points: points), Subscriber("m", EventHook("test.award")), Mod("hooker", PointHook(), Hooks(Doubles))], []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.Equal(2, Assert.Single(result.Lua.Plan.Sites["ADDEXP"]).Handlers.Count);

        Stop(ModLinker.Link(noPoints, [EventBase(), Subscriber("m", EventHook("test.award"))], []),
             "'" + ExperiencePoint + "' is not a named patch point of himegari");
    }

    /// <summary>The shipped example that doubles each award without vm (spec §9.4), and the base mod it requires.</summary>
    private IReadOnlyList<ModPackage> ShippedAward()
    {
        ModPackage user = ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.double-exp-event"));
        _opened.Add(user);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        return [user, .. shipped];
    }

    [Fact]
    public void TheShippedBaseModDeclaresTheExperienceAwardAtItsPoint()
    {
        ModLinkResult result = ModLinker.Link(SyntheticBase(), ShippedAward(), []);
        Assert.True(result.Succeeded, result.Report.Render());
        GameEvent award = Assert.Single(result.Lua.Stack.EventList);
        Assert.Equal(("himegari.experience.award", "himegari-base", ExperiencePoint), (award.Name, award.Owner, string.Join(",", award.Points)));
        Assert.Equal(["amount", "unit", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x66715, "current_unit_id"), award.Field("unit")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal(("unit_current_levels", 0x6930), (level.Table.Name, level.Table.Address));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void ASubscriberOfTheExperienceAwardDoesWhatTheGuidesPatchDoesWithoutVm()
    {
        ModLinkBase linkBase = InstalledBase();
        ModLinkResult patched = ModLinker.Link(linkBase,
            [OmsMod("double-exp-oms", $"before site {ExperiencePoint} {{\n    exp = exp * 2\n}}")], []);
        Assert.True(patched.Succeeded, patched.Report.Render());
        string withPatch = Award(Sys4Loader.Parse(patched.Scripts[AddExp].Bytes, HimegariTable, AddExp), 7).ToJson();

        ModLinkResult linked = ModLinker.Link(linkBase, ShippedAward(), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        string withEvent = Award(Sys4Loader.Parse(linkBase.ReadScript(AddExp)!, HimegariTable, AddExp), 7, scripting).ToJson();
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        Assert.Equal(14, GameSession.FromJson(withEvent).Globals[0x6994 + 1]);
        Assert.Equal(withPatch, withEvent);
    }

    // ------------------------------------------------------------------------------------------- gate 4

    /// <summary>ADDEXP awarding <paramref name="amount"/> to the first unit, with no multiplier, from a session whose
    /// banks the award reads.</summary>
    private static GameSession Award(Script addExp, long amount, Scripting? scripting = null, IScriptProvider? provider = null,
                                     Action<GameSession>? seed = null)
    {
        var session = new GameSession();
        session.Seed(0x62ccb, amount);      // the award
        session.Seed(0x3302, 0);            // the multiplier bits: none
        session.Seed(0x152616, 0);          // current_entity_index 0: ADDEXP takes current_unit_id as it is
        session.Seed(0x66715, 1);           // current_unit_id
        session.Seed(0x6930 + 1, 1);        // unit_current_levels[1]: level 1
        session.Seed(0x7a766 + 1, 99);      // unit_level_cap[1]: below the cap, so the award applies
        session.Seed(0x6994 + 1, 0);        // unit_experience_progress[1]: 100 is a level, which the award stays under
        seed?.Invoke(session);
        SceneResult result = session.RunScene(addExp, HimegariTable, new HeadlessWaits(), provider: provider, scripting: scripting);
        Assert.True(result.Halt is null or "exit" or "end", result.Halt);
        return session;
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void ALuaHandlerOnTheExperiencePointDoesWhatTheGuidesPatchDoes()
    {
        ModLinkBase linkBase = InstalledBase();
        byte[] baseBytes = linkBase.ReadScript(AddExp)!;
        Assert.Equal(AddExpFingerprint, OmsPatchPlan.FingerprintOf(baseBytes));

        // The guide's OMS patch (docs/modding/games/himegari.md, "Patch points").
        ModLinkResult patched = ModLinker.Link(linkBase,
            [OmsMod("double-exp-oms", $"before site {ExperiencePoint} {{\n    exp = exp * 2\n}}")], []);
        Assert.True(patched.Succeeded, patched.Report.Render());
        string withPatch = Award(Sys4Loader.Parse(patched.Scripts[AddExp].Bytes, HimegariTable, AddExp), 7).ToJson();

        // The same award with a Lua handler at the point, on the base script: the shipped example mod.
        ModPackage example = ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.double-exp-lua"));
        _opened.Add(example);
        ModLinkResult linked = ModLinker.Link(linkBase, [example], []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        Script baseScript = Sys4Loader.Parse(baseBytes, HimegariTable, AddExp);
        string withLua = Award(baseScript, 7, scripting).ToJson();
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));

        GameSession unmodded = Award(baseScript, 7);
        Assert.Equal(7, unmodded.Globals[0x6994 + 1]);
        Assert.Equal(14, GameSession.FromJson(withPatch).Globals[0x6994 + 1]);
        Assert.Equal(withPatch, withLua);
    }

    // ------------------------------------------------------------------------------- the base mods' helpers (§9.3, §10)

    /// <summary>A mod without vm that requires <paramref name="profile"/>'s shipped base mod, subscribes to its award
    /// and runs <paramref name="body"/> there with <c>game</c> the base mod; and the base mod.</summary>
    private IReadOnlyList<ModPackage> Giver(string profile, string body)
    {
        ModPackage user = Mod("giver", $"[[requires]]\nid = \"{profile}-base\"\nversion = \">=1.0, <2\"\n\n"
                                       + $"[[hooks]]\nevent = \"{profile}.experience.award\"\nhandler = \"hooks.lua:on_award\"\n",
                              Hooks($"local game = require(\"{profile}-base\")\nfunction on_award(e)\n{body}\nend\n"),
                              lua: "api = 1", profile: profile);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        return [user, .. shipped];
    }

    /// <summary>A stand-in for Himegari's ADDITEM at its cells: it notes current_item_id in G[0x400], adds
    /// current_item_count_change to item_inventory_counts[5], and clears both arguments, as a script may.</summary>
    private static readonly byte[] HimegariAddItem = ScriptAssembler.AssembleBytes(new List<(int, Operand[])>
    {
        (0x55, [new Operand(OperandTypes.GlobalInteger, 0x400), new Operand(OperandTypes.GlobalInteger, 0x8c877)]),
        (0x50, [new Operand(OperandTypes.GlobalInteger, 0x3306 + 5), new Operand(OperandTypes.GlobalInteger, 0x3306 + 5),
                new Operand(OperandTypes.GlobalInteger, 0x8c878)]),
        (0x55, [new Operand(OperandTypes.GlobalInteger, 0x8c877), new Operand(OperandTypes.Immediate, 0)]),
        (0x55, [new Operand(OperandTypes.GlobalInteger, 0x8c878), new Operand(OperandTypes.Immediate, 0)]),
        (0x5, []),
    }, [], "SYS4422");

    [Fact]
    public void TheBaseModsGiveItemCallsAddItemForTheModThatCalledItAndPutsItsArgumentsBack()
    {
        // Spec §9.3: where the game has a script for a change, the helper calls it. A mod without vm and without a
        // write list changes an item's count through it; the trace names the mod and the base mod that called.
        string fingerprint = OmsPatchPlan.FingerprintOf(RunAddExp);
        ModLinkBase linkBase = SyntheticBase() with
        {
            ReadScript = name => name.Equals(AddExp, StringComparison.OrdinalIgnoreCase) ? RunAddExp
                                 : name.Equals("ADDITEM.BIN", StringComparison.OrdinalIgnoreCase) ? HimegariAddItem : null,
            PatchPoints = new OmsPatchPoints([new OmsPatchPoint(ExperiencePoint, AddExp, null,
                [new OmsPatchPointSite(fingerprint, 0x5)])]),
        };
        ModLinkResult result = ModLinker.Link(linkBase, Giver("himegari", """
            maid.log.info("count " .. game.give_item(5, 3))
            for _, args in ipairs({ { 1000 }, { 5, 1.5 }, { 5, -100 }, { "5" } }) do
                local ok, err = pcall(game.give_item, args[1], args[2])
                maid.log.info(tostring(err))
            end
            """), []);
        Assert.True(result.Succeeded, result.Report.Render());
        Assert.Contains(result.Report.Lua, line => line.StartsWith("mod himegari-base 1.3.1: ", StringComparison.Ordinal)
                                                   && line.EndsWith("; calls ADDITEM", StringComparison.Ordinal));

        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = result.Lua.Stack, Plan = result.Lua.Plan, Errors = LuaErrorPolicy.Halt, Trace = true,
        });
        var provider = new MapProvider(new(), new(StringComparer.OrdinalIgnoreCase)
        {
            ["ADDITEM.BIN"] = Sys4Loader.Parse(HimegariAddItem, HimegariTable, "ADDITEM.BIN"),
        });
        var vm = new VirtualMachine(Sys4Loader.Parse(RunAddExp, HimegariTable, AddExp), HimegariTable, new HeadlessWaits(),
                                    null, provider, scripting: scripting);
        vm.SeedGlobal(0x8c877, 7);          // current_item_id as the hooked script left it
        vm.SeedGlobal(0x8c878, -2);         // current_item_count_change
        vm.SeedGlobal(0x3306 + 5, 10);      // item_inventory_counts[5]
        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((5, 13), (vm.Globals[0x400], vm.Globals[0x3306 + 5]));
        Assert.Equal((7, -2), (vm.Globals[0x8c877], vm.Globals[0x8c878]));
        string[] lines = scripting.RecentLog.Where(line => line.Contains(" giver: ", StringComparison.Ordinal))
            .Select(line => line[(line.IndexOf(" giver: ", StringComparison.Ordinal) + 8)..]).ToArray();
        Assert.Equal(
        [
            "count 13",
            "bad argument #1 to 'give_item' (an integer from 1 to 999 expected, got 1000)",
            "bad argument #2 to 'give_item' (an integer from -99 to 99 expected, got 1.5)",
            "bad argument #2 to 'give_item' (an integer from -99 to 99 expected, got -100)",
            "bad argument #1 to 'give_item' (an integer from 1 to 999 expected, got 5)",
        ], lines);
        string traced = Assert.Single(scripting.RecentTrace, line => line.Contains("\"mod\":\"giver\"", StringComparison.Ordinal));
        Assert.Contains("\"calls\":[{\"script\":\"ADDITEM.BIN\",\"through\":\"himegari-base\",\"result\":\"ok\"}]", traced);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void HimegarisGiveItemRunsTheGamesAddItemWhichKeepsTheCountUnder100()
    {
        ModLinkBase linkBase = InstalledBase();
        ModLinkResult linked = ModLinker.Link(linkBase, Giver("himegari", """
            maid.log.info("count " .. game.give_item(5, 60) .. " " .. game.give_item(5, 60) .. " " .. game.give_item(5, -99))
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        var catalog = Sys4AssetCatalog.Load(Paths.Sys4Ini, NewFiles.AppendCatalogs);
        var scripts = new Sys4ScriptProvider(HimegariTable, catalog, new Sys4AssetStore(catalog, Paths.GameDir, Paths.GameDir));
        GameSession session = Award(Sys4Loader.Parse(linkBase.ReadScript(AddExp)!, HimegariTable, AddExp), 7, scripting, scripts,
                                    seed: s => s.Seed(0x8c877, 4));
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        Assert.Contains(scripting.RecentLog, line => line.EndsWith(": count 60 99 0", StringComparison.Ordinal));
        Assert.Equal((0, 4), (session.Globals[0x3306 + 5], session.Globals[0x8c877]));
        Assert.Equal(1, session.Globals[0x36ee + 5]);   // a gained item is marked
        Assert.Equal(7, session.Globals[0x6994 + 1]);   // the award goes on as before
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void KamidorisGiveItemPutsBackTheLoopIndexAndScratchValueTheGamesAddItemUses()
    {
        // Kamidori's ADDITEM loops over an item's granted skills with the loop index 365 scripts share, inside the
        // award, whose ADDEXP has the index and the scratch value in use.
        var (linkBase, scripts) = KamidoriBase(Paths.KamidoriDir);
        ModLinkResult linked = ModLinker.Link(linkBase, Giver("kamidori", """
            local names = { "current_item_id", "current_item_count_change", "shared_loop_index", "shared_scratch_value" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            maid.log.info("count " .. game.give_item(3, 2))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        GameSession session = KamidoriAward(Sys4Loader.Parse(linkBase.ReadScript(AddExp)!, KamidoriTable, AddExp), scripts, 7,
                                            scripting, seed: s => s.Seed(0x304cf8 + 3, 9));   // item 3 grants skill 9
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        Assert.Contains(scripting.RecentLog, line => line.EndsWith(": count 2", StringComparison.Ordinal));
        Assert.Equal(2, session.Globals[0x7ea4f + 3]);
        Assert.Equal(1, session.Globals[0xf6483 + 9]);  // ADDITEM learned the skill the item grants
        Assert.Equal(8, session.Globals[0x64391 + 1]);  // the award goes on as before: 7 with the gem's 25%
    }

    // ------------------------------------------------------------------------------------------ gate 13: a second game

    private const string KamidoriPoint = "kamidori.experience.after_calculation";
    private const string KamidoriAddExp = "sha256:606b83e952a3ce45ee406a2383710734f1ea707288f5751b5614be50e3edd7b6";
    private const string KamidoriTranslatedAddExp = "sha256:23bb6ac1e1aa83ef248bbacba4cadd71801fa07188aed3938c4768034f52b40b";
    private static readonly OpcodeTable KamidoriTable = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4433");

    /// <summary>Kamidori's install at <paramref name="gameRoot"/> (its loose files first in
    /// <paramref name="looseRoots"/>), with the script provider ADDEXP's calls resolve through.</summary>
    private (ModLinkBase Base, Sys4ScriptProvider Scripts) KamidoriBase(string gameRoot, params string[] looseRoots)
    {
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"Kamidori install not found at {gameRoot}");
        var catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, looseRoots.Length > 0 ? looseRoots : [gameRoot]);
        ModLinkBase linkBase = ModLinkBase.ForInstall("kamidori", TestEngine.Of("kamidori"), sys4Ini, catalog, store, KamidoriTable, Contracts,
            Ome.Mods.Linking.GameToolchain.Shipped("kamidori")) with
        {
            Lua = _runtime,
        };
        return (linkBase, new Sys4ScriptProvider(KamidoriTable, catalog, store));
    }

    /// <summary>Kamidori's ADDEXP awarding <paramref name="amount"/> to character 1, who wears a costume with one
    /// experience gem (0x118, +25%), from a session that seeds the cells the award reads and stays under a level.</summary>
    private static GameSession KamidoriAward(Script addExp, IScriptProvider scripts, long amount, Scripting? scripting = null,
                                             Action<GameSession>? seed = null)
    {
        var session = new GameSession();
        session.Seed(0xfec0c, amount);          // the amount the caller passes
        session.Seed(0xfec0d, 0);               // no weapon experience
        session.Seed(0x2a9b89, 0);              // current_battle_slot 0
        session.Seed(0x53bb2 + 0, 1);           // battle_unit_unit_ids[0]: unit 1
        session.Seed(0x2b6a94 + 1, 1);          // unit_canonical_character_id[1]: character 1
        session.Seed(0x642c9 + 1, 3);           // character_costume_item_id[1]: costume item 3
        session.Seed(0xefed0 + 3 * 4, 0x118);   // item_costume_gem_sockets[3][0]: the experience gem
        session.Seed(0x6432d + 1, 1);           // character_levels[1]: level 1
        session.Seed(0x2bdfc4 + 1, 99);         // unit_level_cap[1]: below the cap, so the award applies
        session.Seed(0x64391 + 1, 0);           // character_experience[1]: 100 is a level, which the award stays under
        seed?.Invoke(session);
        SceneResult result = session.RunScene(addExp, KamidoriTable, new HeadlessWaits(), provider: scripts,
                                              build: EngineBuilds.Age433G, scripting: scripting);
        Assert.True(result.Halt is null or "exit" or "end", result.Halt);
        return session;
    }

    /// <summary>The shipped Kamidori example that doubles each award without vm, and the base mod it requires.</summary>
    private IReadOnlyList<ModPackage> ShippedKamidoriAward()
    {
        ModPackage user = ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.kamidori-double-exp-event"));
        _opened.Add(user);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        return [user, .. shipped];
    }

    /// <summary>The OMS patch that doubles L[0x1] at the Kamidori point of the script <paramref name="fingerprint"/>
    /// names (docs/modding/games/kamidori.md, "Patch points").</summary>
    private ModPackage KamidoriPatch(string fingerprint) => OmsMod("kamidori-double-exp-oms", "kamidori",
        $"oms 1\npatch \"{AddExp}\" fingerprint \"{fingerprint}\"\nuse kamidori.globals\n\nlocal int exp @ 0x1\n\n"
        + $"before site {KamidoriPoint} {{\n    exp = exp * 2\n}}\n");

    /// <summary>Links the shipped example on <paramref name="linkBase"/> and runs the award with it, then with the OMS
    /// patch for <paramref name="fingerprint"/>, and returns both sessions' state and the unmodded award's.</summary>
    private (string WithEvent, string WithPatch, GameSession Unmodded, ModLinkResult Linked) KamidoriAwards(
        ModLinkBase linkBase, Sys4ScriptProvider scripts, string fingerprint, long amount)
    {
        byte[] baseBytes = linkBase.ReadScript(AddExp)!;
        Assert.Equal(fingerprint, OmsPatchPlan.FingerprintOf(baseBytes));
        Script baseScript = Sys4Loader.Parse(baseBytes, KamidoriTable, AddExp);

        ModLinkResult patched = ModLinker.Link(linkBase, [KamidoriPatch(fingerprint)], []);
        Assert.True(patched.Succeeded, patched.Report.Render());
        string withPatch = KamidoriAward(Sys4Loader.Parse(patched.Scripts[AddExp].Bytes, KamidoriTable, AddExp), scripts, amount).ToJson();

        ModLinkResult linked = ModLinker.Link(linkBase, ShippedKamidoriAward(), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        string withEvent = KamidoriAward(baseScript, scripts, amount, scripting).ToJson();
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        return (withEvent, withPatch, KamidoriAward(baseScript, scripts, amount), linked);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void KamidorisBaseModRaisesItsExperienceAwardAndASubscriberDoesWhatThePatchDoes()
    {
        // Spec gate 13: the Kamidori base mod's event at the Kamidori point, with no engine change.
        var (linkBase, scripts) = KamidoriBase(Paths.KamidoriDir);
        var (withEvent, withPatch, unmodded, linked) = KamidoriAwards(linkBase, scripts, KamidoriAddExp, 7);

        GameEvent award = linked.Lua.Stack.Event("kamidori.experience.award")!;
        Assert.Equal(("kamidori.experience.award", "kamidori-base", KamidoriPoint), (award.Name, award.Owner, string.Join(",", award.Points)));
        Assert.Equal(["amount", "unit", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x2d2845, "current_character_id"), award.Field("character")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal(("character_levels", 0x6432d), (level.Table.Name, level.Table.Address));
        Assert.Equal((0x88, KamidoriPoint), (Assert.Single(linked.Lua.Plan.Sites["ADDEXP"]).Offset, Assert.Single(linked.Lua.Plan.Sites["ADDEXP"]).Point));

        // 7 with the gem's 25% is 8 (875 / 100), which the subscriber doubles: 16, not the 17 a doubling before
        // the bonus would give.
        Assert.Equal(8, unmodded.Globals[0x64391 + 1]);
        Assert.Equal(16, GameSession.FromJson(withEvent).Globals[0x64391 + 1]);
        Assert.Equal(withPatch, withEvent);
    }

    // ------------------------------------------------------------------------------- the boot and stage events

    /// <summary>The base mod's stage events: Kamidori's stage list raises one of its own (data patches plan §12.6).</summary>
    private static string[] StageEvents(string profile)
        => profile == "kamidori" ? ["stage.loaded", "stage.previewed", "stage.ready", "stage.round", "stage.close"]
                                 : ["stage.loaded", "stage.ready", "stage.round", "stage.close"];

    /// <summary>A mod of <paramref name="profile"/> that subscribes to its base mod's boot and stage events, with the
    /// base mods it requires: on_layered and on_ready log the class-change chain's second slot, which only the append
    /// writes.</summary>
    private IReadOnlyList<ModPackage> StageSubscriber(string profile)
    {
        string hooks = $"[[requires]]\nid = \"{profile}-base\"\nversion = \">=1.1, <2\"\n"
                       + $"[[hooks]]\nevent = \"{profile}.data.layered\"\nhandler = \"hooks.lua:on_layered\"\n"
                       + $"[[hooks]]\nevent = \"{profile}.data.ready\"\nhandler = \"hooks.lua:on_ready\"\n"
                       + string.Concat(StageEvents(profile).Select(name
                           => $"[[hooks]]\nevent = \"{profile}.{name}\"\nhandler = \"hooks.lua:on_stage\"\n"));
        ModPackage user = Mod("stage-user", hooks, Hooks($$"""
            local function chain(e)
              local game = require("{{profile}}-base")
              return tostring(game.table("class_change_rule_script_ids")[1])
                  .. (maid.session.restoring and " restoring" or "")
            end
            function on_layered(e) maid.log.info("layered " .. chain(e)) end
            function on_ready(e) maid.log.info("ready " .. chain(e)) end
            function on_stage(e) maid.log.info(e.event .. " " .. e.stage) end
            """), lua: "api = 1", profile: profile);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        return [user, .. shipped];
    }

    private static IEnumerable<int> Offsets(ModLinkResult result, string script)
        => result.Lua.Plan.Sites[script].Select(site => site.Offset);

    [Fact]
    [Trait("Category", "Workspace")]
    public void HimegarisBaseModRaisesItsBootAndStageEventsAtTheInstalledScripts()
    {
        ModLinkResult linked = ModLinker.Link(InstalledBase(), StageSubscriber("himegari"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x180, 0x183], Offsets(linked, "INIT2"));
        Assert.Equal([0x20a, 0xa27, 0x764a, 0xbaa1, 0xbabd], Offsets(linked, "FIELD"));
        Assert.Equal(["himegari.stage.after_close_handlers_won", "himegari.stage.after_close_handlers_lost"],
                     linked.Lua.Stack.Event("himegari.stage.close")!.Points);
        Assert.Equal(["stage", "result", "turn"], linked.Lua.Stack.Event("himegari.stage.close")!.Fields.Select(field => field.Name));

        // At boot each event comes once, after the append's AUTORUN: the class-change chain's slot 1 is $1$CCINIT.
        var catalog = Sys4AssetCatalog.Load(Paths.Sys4Ini, NewFiles.AppendCatalogs);
        var scripts = new Sys4ScriptProvider(HimegariTable, catalog, new Sys4AssetStore(catalog, Paths.GameDir, Paths.GameDir));
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        SceneResult result = new GameSession().RunScene(scripts.RequireByName("INIT2.BIN"), HimegariTable, new HeadlessWaits(),
                                                        provider: scripts, scripting: scripting);
        Assert.True(result.Halt is null or "exit" or "end", result.Halt);
        Assert.Equal([$"layered {0x1000017}", $"ready {0x1000017}"], scripting.RecentLog
            .Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
            .Where(text => text.StartsWith("layered ", StringComparison.Ordinal) || text.StartsWith("ready ", StringComparison.Ordinal)));
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    [InlineData(false)]
    [InlineData(true)]
    public void KamidorisBaseModRaisesItsBootAndStageEventsOnBothInstalls(bool translated)
    {
        var (linkBase, _) = translated
            ? KamidoriBase(Paths.KamidoriTranslatedDir, Path.Combine(Paths.KamidoriTranslatedDir, "patch"), Paths.KamidoriTranslatedDir)
            : KamidoriBase(Paths.KamidoriDir);
        ModLinkResult linked = ModLinker.Link(linkBase, StageSubscriber("kamidori"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x20d, 0x2cf], Offsets(linked, "INIT2"));
        Assert.Equal([0x527, 0xd58, 0x933d, 0xc785], Offsets(linked, "FIELD"));
        // kamidori.stage.loaded is raised where INFO's third tab runs a floor's loaders again, too (data patches plan
        // §5.2): one revision of INFO3 serves both installs.
        Assert.Equal([0xd20], Offsets(linked, "INFO3"));
        Assert.Equal(["kamidori.stage.after_loader", "kamidori.stage.after_info_reload"],
                     linked.Lua.Stack.Event("kamidori.stage.loaded")!.Points);
        // The stage list runs the loaders of the stage under its cursor for its preview (plan §11), and raises
        // kamidori.stage.previewed there, not stage.loaded (plan §12.6, the owner's decision of 2026-11-19): the two
        // installs' SELSTAGE revisions have the loop at the same offsets.
        var preview = Assert.Single(linked.Lua.Plan.Sites["SELSTAGE"]);
        Assert.Equal((0x1408, "kamidori.stage.after_list_preview"), (preview.Offset, preview.Point));
        GameEvent previewed = linked.Lua.Stack.Event("kamidori.stage.previewed")!;
        Assert.Equal(["kamidori.stage.after_list_preview"], previewed.Points);
        Assert.Equal(["stage"], previewed.Fields.Select(field => field.Name));
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    [InlineData(false)]
    [InlineData(true)]
    public void KamidorisBaseModRaisesItsLayeredEventsAtEveryRunOfTheLoadersOnBothInstalls(bool translated)
    {
        // Mod stages design (2026-12-02), §2: one event after the stage loaders wherever the game runs them, one after
        // the map loaders where it runs those, and one at the stage list's opening. Each names a point in every script
        // that runs the loaders, and both installs' revisions put each at the same site.
        var (linkBase, _) = translated
            ? KamidoriBase(Paths.KamidoriTranslatedDir, Path.Combine(Paths.KamidoriTranslatedDir, "patch"), Paths.KamidoriTranslatedDir)
            : KamidoriBase(Paths.KamidoriDir);
        const string Manifest = """
            [[requires]]
            id = "kamidori-base"
            version = ">=1.4, <2"
            [[hooks]]
            event = "kamidori.stage.layered"
            handler = "hooks.lua:on_stage"
            [[hooks]]
            event = "kamidori.map.layered"
            handler = "hooks.lua:on_map"
            [[hooks]]
            event = "kamidori.stage.list_opened"
            handler = "hooks.lua:on_list"
            """;
        ModPackage user = Mod("layered-user", Manifest + Environment.NewLine, Hooks("""
            function on_stage(e) maid.log.info(e.event .. " " .. e.stage) end
            function on_map(e) maid.log.info(e.event .. " " .. e.stage .. " " .. e.labyrinth .. " " .. e.floor) end
            function on_list(e) maid.log.info(e.event) end
            """), lua: "api = 1", profile: "kamidori");
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [user, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The mod has no vm: it only subscribes.
        Assert.DoesNotContain(linked.Lua.Stack.Mods, mod => mod.Id == "layered-user" && mod.Vm);

        Assert.Equal(["kamidori.stage.after_loader", "kamidori.stage.after_party_screen_loader",
                      "kamidori.stage.after_list_preview", "kamidori.stage.after_info_search_loader",
                      "kamidori.stage.after_info_reload", "kamidori.stage.after_arena_loader",
                      "kamidori.stage.after_restore_loader"],
                     linked.Lua.Stack.Event("kamidori.stage.layered")!.Points);
        Assert.Equal(["stage"], linked.Lua.Stack.Event("kamidori.stage.layered")!.Fields.Select(field => field.Name));
        Assert.Equal(["kamidori.stage.after_loader", "kamidori.stage.after_party_screen_loader"],
                     linked.Lua.Stack.Event("kamidori.map.layered")!.Points);
        Assert.Equal(["stage", "labyrinth", "floor"],
                     linked.Lua.Stack.Event("kamidori.map.layered")!.Fields.Select(field => field.Name));
        Assert.Equal(["kamidori.stage.list_opening"], linked.Lua.Stack.Event("kamidori.stage.list_opened")!.Points);
        Assert.Empty(linked.Lua.Stack.Event("kamidori.stage.list_opened")!.Fields);

        // FIELD and the party screen run both chains; the stage list, INFO, the arena and INIT2's rebuild at a load run
        // the stage loaders alone. The list's first instruction is its opening.
        Assert.Equal([0x527], Offsets(linked, "FIELD"));
        Assert.Equal([0xa96], Offsets(linked, "ORGANIZE"));
        Assert.Equal([0x0, 0x1408], Offsets(linked, "SELSTAGE"));
        Assert.Equal([0xc18, 0xd20], Offsets(linked, "INFO3"));
        Assert.Equal([0x14f5], Offsets(linked, "ARENA"));
        Assert.Equal([0x2b3], Offsets(linked, "INIT2"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void TheKamidoriPointHasTheTranslatedInstallsAddExpToo()
    {
        // The translation's patch/ADDEXP.BIN differs from the base in two strings: the point lists its revision, so
        // the same mods link on the translated install.
        string gameRoot = Paths.KamidoriTranslatedDir;
        var (linkBase, scripts) = KamidoriBase(gameRoot, Path.Combine(gameRoot, "patch"), gameRoot);
        var (withEvent, withPatch, _, linked) = KamidoriAwards(linkBase, scripts, KamidoriTranslatedAddExp, 7);
        Assert.Equal(0x88, Assert.Single(linked.Lua.Plan.Sites["ADDEXP"]).Offset);
        Assert.Equal(16, GameSession.FromJson(withEvent).Globals[0x64391 + 1]);
        Assert.Equal(withPatch, withEvent);
    }

    // ------------------------------------------------------------------------------- the later games: Arterial, Verita

    /// <summary>A game whose install the tests below link against: its profile, its opcode table, its engine build and
    /// its catalog file.</summary>
    private sealed record InstalledGame(string Id, OpcodeTable Table, EngineBuild Build, string CatalogFile = "SYS4INI.BIN");

    private static readonly InstalledGame Arterial =
        new("arterial", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4438"), EngineBuilds.Age438D);
    private static readonly InstalledGame Verita =
        new("verita", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4424"), EngineBuilds.Age424N);
    private static readonly InstalledGame Zero =
        new("bg0", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4415"), EngineBuilds.Age415D);
    private static readonly InstalledGame Soukai =
        new("soukai", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4413"), EngineBuilds.Age414A);
    private static readonly InstalledGame Soukaiv =
        new("soukaiv", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422"), EngineBuilds.Age424J);
    private static readonly InstalledGame Koukaku =
        new("koukaku", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4443"), EngineBuilds.Age443B);
    private static readonly InstalledGame Bg2 =
        new("bg2", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288"), EngineBuilds.Age337C, "SYS3INI.BIN");

    private static readonly InstalledGame Pg2 =
        new("pg2", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3309"), EngineBuilds.Age309H, "SYS3INI.BIN");
    private static readonly InstalledGame Kuutei =
        new("kuutei", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3321"), EngineBuilds.Age321F, "SYS3INI.BIN");
    private static readonly InstalledGame Reiki =
        new("reiki", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3324"), EngineBuilds.Age330D, "SYS3INI.BIN");
    private static readonly InstalledGame Tayuuta =
        new("tayuuta", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3324"), EngineBuilds.Age332I, "SYS3INI.BIN");
    private static readonly InstalledGame Mahosuku =
        new("mahosuku", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3324"), EngineBuilds.Age332A, "SYS3INI.BIN");
    private static readonly InstalledGame Kozukuri =
        new("kozukuri", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3335"), EngineBuilds.Age335E, "SYS3INI.BIN");
    private static readonly InstalledGame MaidInBunny =
        new("maidinbunny", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087"), EngineBuilds.Age087D, "SYS3INI.BIN");

    /// <summary>The game's install, the one docs/modding/games/&lt;game&gt;.md lists, with the script provider its
    /// scripts' calls resolve through. Without <paramref name="looseFiles"/> the archives serve every script, as on an
    /// install that has no update's loose files.</summary>
    private (ModLinkBase Base, Sys4ScriptProvider Scripts) InstallBase(InstalledGame game, bool looseFiles = true)
    {
        string gameRoot = Paths.GameInstall(game.Id);
        string sys4Ini = Path.Combine(gameRoot, game.CatalogFile);
        Assert.True(File.Exists(sys4Ini), $"{game.Id} install not found at {gameRoot}");
        var catalog = Sys4AssetCatalog.Load(sys4Ini, game.Build.NewFiles);
        var store = new Sys4AssetStore(catalog, gameRoot, looseFiles ? [gameRoot] : []);
        ModLinkBase linkBase = ModLinkBase.ForInstall(game.Id, TestEngine.Of(game.Id), sys4Ini, catalog, store, game.Table, Contracts,
            Ome.Mods.Linking.GameToolchain.Shipped(game.Id)) with
        {
            Lua = _runtime,
        };
        return (linkBase, new Sys4ScriptProvider(game.Table, catalog, store));
    }

    /// <summary>A mod of the game's that subscribes to <paramref name="events"/> with <paramref name="body"/> as the
    /// handler, which has the base mod as <c>game</c>, and the shipped packages it requires. <paramref name="writes"/>
    /// names the cells it writes itself.</summary>
    private IReadOnlyList<ModPackage> Subscriber(InstalledGame game, string[] events, string body, params string[] writes)
    {
        string hooks = $"[[requires]]\nid = \"{game.Id}-base\"\nversion = \">=1.0, <2\"\n"
                       + string.Concat(events.Select(name => $"[[hooks]]\nevent = \"{game.Id}.{name}\"\nhandler = \"hooks.lua:on_event\"\n"));
        ModPackage user = Mod($"{game.Id}-user", hooks,
                              Hooks($"local game = require(\"{game.Id}-base\")\nfunction on_event(e)\n{body}\nend\n"),
                              lua: $"api = 1\nwrites = [{string.Join(", ", writes.Select(name => $"\"{name}\""))}]", profile: game.Id);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([user], new ModLinkReport());
        _opened.AddRange(shipped);
        return [user, .. shipped];
    }

    /// <summary>Runs the game's INIT2 with <paramref name="linked"/>'s Lua and returns its session and its log's texts.</summary>
    private (GameSession Session, string[] Log) RunInit2(InstalledGame game, ModLinkResult linked, Sys4ScriptProvider scripts)
    {
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        var session = new GameSession();
        SceneResult result = session.RunScene(scripts.RequireByName("INIT2.BIN"), game.Table, new HeadlessWaits(),
                                              provider: scripts, build: game.Build, scripting: scripting);
        Assert.True(result.Halt is null or "exit" or "end", result.Halt);
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        return (session, scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..]).ToArray());
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "arterial")]
    public void ArterialsBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Arterial);
        string[] events = ["data.layered", "data.ready", "area.loaded", "area.ready", "battle.start", "battle.close", "experience.award"];
        // The scene dispatch chain's slot 1 is $1$SCJUMP's id, which only the first append's AUTORUN writes.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Arterial, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"scjump_chain_script_ids\")[1]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x17f, 0x3a4], Offsets(linked, "INIT2"));
        Assert.Equal([0xc1], Offsets(linked, "SETMAPDATA"));
        Assert.Equal([0x0], Offsets(linked, "READYEND"));
        Assert.Equal([0x51e, 0x521], Offsets(linked, "BTL"));
        Assert.Equal([0xb00], Offsets(linked, "RESULT"));

        // The award's amount is the add's third operand, a pointer into RESULT's own array; the battle's result a
        // saved cell.
        GameEvent award = linked.Lua.Stack.Event("arterial.experience.award")!;
        Assert.Equal(["amount", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Operand(2), award.Field("amount")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal(("party_member_levels", 0x3ba8), (level.Table.Name, level.Table.Address));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x3d467, "battle_result"),
                     linked.Lua.Stack.Event("arterial.battle.close")!.Field("result")!.Location);
        Assert.Equal(["area"], linked.Lua.Stack.Event("arterial.area.loaded")!.Fields.Select(field => field.Name));

        // At boot each data event comes once, after the appends' AUTORUNs; a boot without a save sets no area up.
        var (_, log) = RunInit2(Arterial, linked, scripts);
        Assert.Equal([$"arterial.data.layered {0x10001df}", $"arterial.data.ready {0x10001df}"],
                     log.Where(text => text.StartsWith("arterial.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "arterial")]
    public void ArterialsHelpersRunTheGamesAddItemAndAddCardAndPutTheirCellsBack()
    {
        // 青粒片 (item 301) is a material that sells for 20: two gifts of 60 keep 99, and the 21 past it are paid out.
        var (linkBase, scripts) = InstallBase(Arterial);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Arterial, ["data.ready"], """
            local names = { "item_arg_id", "item_arg_count", "card_arg_row", "card_arg_slot", "card_arg_count", "shared_loop_index" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local money = game.g.money
            local first, second = game.give_item(301, 60), game.give_item(301, 60)
            maid.log.info("counts " .. first .. " " .. second .. " " .. game.give_card(31, 2) .. " money " .. (game.g.money - money))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Arterial, linked, scripts);
        Assert.Contains("counts 60 99 2 money 420", log);
        Assert.Equal(1, session.Globals[0x4760 + 301]);   // item_obtained_flags: the item is marked obtained
        Assert.Equal(1, session.Globals[0x66a0 + 31]);    // card_obtained_flags: so is the card
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "verita")]
    public void VeritasBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Verita);
        string[] events = ["data.layered", "data.ready", "map.loaded", "experience.award"];
        // The block loaders' chain's slot 1 is $1$RMINIT's id, which only the first append's AUTORUN writes.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Verita, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"rminit_chain_script_ids\")[1]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x17d, 0x26e], Offsets(linked, "INIT2"));
        Assert.Equal([0xad], Offsets(linked, "FIELD"));
        Assert.Equal([0x38], Offsets(linked, "ADDEXP"));

        // The award's amount is the shared number ADDEXP reads, which its caller sets.
        GameEvent award = linked.Lua.Stack.Event("verita.experience.award")!;
        Assert.Equal(["amount", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x269b2c, "shared_number"), award.Field("amount")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal(("character_levels", 0x1196e2), (level.Table.Name, level.Table.Address));
        Assert.Equal(["map"], linked.Lua.Stack.Event("verita.map.loaded")!.Fields.Select(field => field.Name));

        // At boot each data event comes once, after the appends' AUTORUNs; a boot without a save sets no map up.
        var (_, log) = RunInit2(Verita, linked, scripts);
        Assert.Equal([$"verita.data.layered {0x10000d8}", $"verita.data.ready {0x10000d8}"],
                     log.Where(text => text.StartsWith("verita.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "verita")]
    public void VeritasHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 1001 is a weapon: two gifts of 600 keep 999. ADDITEM marks it obtained.
        var (linkBase, scripts) = InstallBase(Verita);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Verita, ["data.ready"], """
            local names = { "current_item", "item_count_change" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_item(1001, 600), game.give_item(1001, 600)
            local taken = game.give_item(1001, -999)
            maid.log.info("counts " .. first .. " " .. second .. " " .. taken)
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Verita, linked, scripts);
        Assert.Contains("counts 600 999 0", log);
        Assert.Equal(1, session.Globals[0x10f227 + 1001]);   // item_obtained_flags: the item is marked obtained
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg0")]
    public void ZerosBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Zero);
        string[] events = ["data.layered", "data.ready", "world.loaded", "town.loaded", "map.loaded", "experience.award"];
        // Item 1011, 断罪の投石紐, is one only $1$ITINIT writes, which the append's AUTORUN runs after the base tables.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Zero, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"item_names\")[1011]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x4c, 0xf1], Offsets(linked, "INIT2"));
        Assert.Equal([0x6a], Offsets(linked, "ALLMAP"));
        Assert.Equal([0x1c], Offsets(linked, "SHOWALLMAP"));
        Assert.Equal([0x6d], Offsets(linked, "TOWN"));
        Assert.Equal([0x8b], Offsets(linked, "FIELD"));
        Assert.Equal([0x16], Offsets(linked, "ADDEXP"));

        // The award's amount is the argument cell ADDEXP reads, which its caller sets.
        GameEvent award = linked.Lua.Stack.Event("bg0.experience.award")!;
        Assert.Equal(["amount", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x91865, "script_arg_1"), award.Field("amount")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal(("character_levels", 0x8b2fe), (level.Table.Name, level.Table.Address));
        GameEvent world = linked.Lua.Stack.Event("bg0.world.loaded")!;
        Assert.Equal(["bg0.world.after_area_loaders", "bg0.world.after_shown_area_loaders"], world.Points);
        Assert.Equal(["world"], world.Fields.Select(field => field.Name));
        Assert.Equal(["town"], linked.Lua.Stack.Event("bg0.town.loaded")!.Fields.Select(field => field.Name));
        Assert.Equal(["map"], linked.Lua.Stack.Event("bg0.map.loaded")!.Fields.Select(field => field.Name));

        // At boot each data event comes once, after the append's AUTORUN.
        var (_, log) = RunInit2(Zero, linked, scripts);
        Assert.Equal(["bg0.data.layered 断罪の投石紐", "bg0.data.ready 断罪の投石紐"],
                     log.Where(text => text.StartsWith("bg0.", StringComparison.Ordinal)));
    }

    /// <summary>A data file of the game's kind, <c>data/edit.toml</c> holding <paramref name="document"/>, in a package
    /// that requires the base mod.</summary>
    private ModPackage DataFile(InstalledGame game, string document)
    {
        string folder = Path.Combine(_root, $"{game.Id}-data-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(Path.Combine(folder, "data"));
        File.WriteAllText(Path.Combine(folder, "manifest.toml"),
            $"omp = 4\nid = \"{game.Id}-data\"\nname = \"{game.Id}-data\"\nversion = \"1.0.0\"\n\n"
            + $"[game]\nprofile = \"{game.Id}\"\ntarget = \"extended\"\n\n"
            + $"[[requires]]\nid = \"{game.Id}-base\"\nversion = \">=1.0, <2\"\n\n"
            + $"[[data]]\nkind = \"{game.Id}.tables\"\nfile = \"edit.toml\"\n");
        File.WriteAllText(Path.Combine(folder, "data", "edit.toml"), document);
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg0")]
    public void ZerosWorldAndTownPartsAreWrittenAfterTheirLoaders()
    {
        // A data file's world map and town parts. Area 1 of the first world, 廃都ノヒア (AMINIT@0x1e3), and site 1 of
        // town 50, 街を出る (SIINIT@0x3b), are records the loaders write, so the edit holds only if it comes after them.
        // ALLMAP and TOWN run SCJUMP first, which plays the first scene whose story flag is not set: after the boot every
        // flag is set, so no scene is due, and each script runs its loader and stops in its menu at the step budget.
        // SHOWALLMAP, which a scene calls to show a world map, runs AMINIT for the world in script_arg_1 and raises
        // world.loaded too; it ends at once, the headless waits answering its click.
        var (linkBase, scripts) = InstallBase(Zero);
        ModPackage file = DataFile(Zero, "[world.1.area.1]\nname = \"[MOD] area\"\n\n[town.50.site.1]\nname = \"[MOD] site\"\n");
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Zero, ["world.loaded", "town.loaded"],
            "maid.log.info(e.event .. \" \" .. tostring(e.event == \"bg0.world.loaded\" and e.world or e.town))")], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        void Run(string name, int maxSteps)
        {
            using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
            {
                Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
            });
            session.RunScene(scripts.RequireByName(name), Zero.Table, new HeadlessWaits(), new VmOptions(MaxSteps: maxSteps),
                             provider: scripts, build: Zero.Build, scripting: scripting);
            Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
            log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                            .Where(text => text.StartsWith("bg0.", StringComparison.Ordinal)));
        }

        Run("INIT2.BIN", 5_000_000);
        for (int flag = 0; flag < 10000; flag++) session.Globals[0x470 + flag] = 1;   // story_flags
        session.Globals[0x30b0] = 1;                                                    // story_part: the first world
        session.Globals[0x0] = 2;                                                       // system_mode: the world map
        Run("ALLMAP.BIN", 2_000_000);
        Assert.Equal("[MOD] area", session.GlobalStrings[0x199e + 1]);                  // area_names[1]
        Assert.Equal("マクルの街", session.GlobalStrings[0x199e + 50]);                  // AMINIT's own, unchanged

        session.Globals[0x30b2] = 50;                                                   // current_place_id
        session.Globals[0x0] = 5;                                                       // system_mode: a town
        Run("TOWN.BIN", 2_000_000);
        Assert.Equal("[MOD] site", session.GlobalStrings[0x1a02 + 1]);                  // town_site_names[1]
        Assert.Equal("大聖堂", session.GlobalStrings[0x1a02 + 2]);                       // SIINIT's own, unchanged

        session.GlobalStrings[0x199e + 1] = "";
        session.Globals[0x91865] = 1;                                                   // script_arg_1: the world
        session.Globals[0x91866] = 1;                                                   // script_arg_2: the area
        Run("SHOWALLMAP.BIN", 2_000_000);
        Assert.Equal("[MOD] area", session.GlobalStrings[0x199e + 1]);
        Assert.Equal(50, session.Globals[0x30b2]);                                      // put back as it was
        Assert.Equal(["bg0.world.loaded 1", "bg0.town.loaded 50", "bg0.world.loaded 1"], log);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg0")]
    public void ZerosHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 101, 治癒の水・小: two gifts of 600 keep 999, and taking 999 leaves none. Item 14, 攻撃陣形の書, is a key
        // item (item_classes 1): holding it sets its story flag, story_flags[1900 + 14], and teaches formation 2, bit 2
        // of formation_learned_mask (INIT2 sets formation 1's itself, at a game with none).
        var (linkBase, scripts) = InstallBase(Zero);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Zero, ["data.ready"], """
            local names = { "current_item", "item_count_change" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_item(101, 600), game.give_item(101, 600)
            local taken = game.give_item(101, -999)
            maid.log.info("counts " .. first .. " " .. second .. " " .. taken .. " key " .. game.give_item(14))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Zero, linked, scripts);
        Assert.Contains("counts 600 999 0 key 1", log);
        Assert.Equal(1, session.Globals[0x88a3a + 101]);     // item_obtained_flags: the item is marked obtained
        Assert.Equal(1, session.Globals[0x470 + 1900 + 14]); // item_key_held_flags[14]
        Assert.Equal(0b110, session.Globals[0x8b226]);       // formation_learned_mask: formations 1 and 2
    }

    // ------------------------------------------------------------------------------------------------------ 戦女神2

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    [InlineData(true)]
    [InlineData(false)]
    public void IkusaMegami2sBaseModRaisesEachOfItsEventsAtEitherRevisionOfItsScripts(bool looseFiles)
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, whose loose scripts an
        // update put there, and on the archives' own revisions, which an install without that update runs.
        var (linkBase, _) = InstallBase(Bg2, looseFiles);
        string[] events = ["data.layered", "start.written", "game.started", "map.loaded", "encounter.loaded", "encounter.drawn",
                           "battle.enemies_chosen", "battle.loaded", "battle.award", "shop.loaded", "fusion.loaded"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Bg2, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([looseFiles ? 0x1fb : 0x1f8], Offsets(linked, "SYSTEM3"));
        Assert.Equal([0x1a0], Offsets(linked, "INIT"));
        Assert.Equal([looseFiles ? 0xd66 : 0xc45], Offsets(linked, "SC2990"));
        Assert.Equal([0x30f], Offsets(linked, "FIELD"));
        Assert.Equal([0x11cdf], Offsets(linked, "EEINIT"));
        Assert.Equal([0x45], Offsets(linked, "SETENPTY"));
        Assert.Equal([0x49a, 0x4a0], Offsets(linked, "BTL"));
        Assert.Equal([0x0], Offsets(linked, "BTLRES"));
        Assert.Equal([0xb47], Offsets(linked, "SHINIT"));
        Assert.Equal([0x1720], Offsets(linked, "CIINIT"));

        GameEvent award = linked.Lua.Stack.Event("bg2.battle.award")!;
        Assert.Equal(["ex", "money"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x733a0, "battle_ex_won"), award.Field("ex")!.Location);
        Assert.Equal(["map", "set", "roll"], linked.Lua.Stack.Event("bg2.encounter.drawn")!.Fields.Select(field => field.Name));
        Assert.Equal(["kind", "place"], linked.Lua.Stack.Event("bg2.shop.loaded")!.Fields.Select(field => field.Name));
    }

    /// <summary>Runs one of a SYS3 game's scripts in <paramref name="session"/> with <paramref name="linked"/>'s Lua, up to
    /// its end or <paramref name="maxSteps"/>, and returns its log's texts.</summary>
    private string[] RunInstalled(InstalledGame game, GameSession session, ModLinkResult linked, Sys4ScriptProvider scripts,
                                  string name, int maxSteps = 5_000_000)
    {
        using var scripting = new Scripting(new ScriptMemory(characters: game.Build.Rules.Text.Characters), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        session.RunScene(scripts.RequireByName(name), game.Table, new HeadlessWaits(), new VmOptions(MaxSteps: maxSteps),
                         provider: scripts, build: game.Build, scripting: scripting);
        Assert.True(!scripting.RecentLog.Any(line => line.Contains(" error ", StringComparison.Ordinal)),
                    string.Join("\n", scripting.RecentLog));
        return scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..]).ToArray();
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2sShopAndFusionPartsAreWrittenAfterTheirLoaders()
    {
        // The records are ones SHINIT and CIINIT write, so an edit holds only if it comes after them, and only for its
        // own shop and crystal. The general store (kind 0) of place 1 has item 126 in its first row (SHINIT@0x45); crystal
        // 211 makes 127 of item 126 (CIINIT@0x5b), and nothing of item 101.
        var (linkBase, scripts) = InstallBase(Bg2);
        ModPackage file = DataFile(Bg2, """
            [shop.1.page.0]
            items.7 = 188
            [shop.1.row.0]
            story_flag = 0
            [shop.101.page.0]
            items.0 = 189
            [crystal.211.fusion.101]
            result = 188
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Bg2, ["shop.loaded", "fusion.loaded"], """
            if e.event == "bg2.shop.loaded" then
                local items = game.table("shop_items")
                maid.log.info("shop " .. e.kind .. " " .. e.place .. " sells " .. items[0][0] .. " " .. items[0][7] .. " " ..
                              game.table("shop_item_story_flags")[0])
            else
                local results = game.table("fusion_results")
                maid.log.info("crystal " .. e.crystal .. " makes " .. results[101] .. " " .. results[126])
            end
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] Shop(int kind, int place)
        {
            session.Globals[0x863a1] = kind;                                            // shop_kind
            session.Globals[0x1f507] = place;                                           // current_place_id
            return RunInstalled(Bg2, session, linked, scripts, "SHINIT.BIN");
        }
        string[] Crystal(int id)
        {
            session.Globals[0x87297] = id;                                              // fusion_crystal_id
            return RunInstalled(Bg2, session, linked, scripts, "CIINIT.BIN");
        }
        Assert.Contains("shop 0 1 sells 126 188 0", Shop(0, 1));
        Assert.Contains($"shop 0 8 sells 127 {0x96} {0xb79}", Shop(0, 8));                   // SHINIT's own
        Assert.Contains(Shop(1, 1), text => text.StartsWith("shop 1 1 sells 189 ", StringComparison.Ordinal));
        Assert.Contains("crystal 211 makes 188 127", Crystal(211));
        Assert.Contains("crystal 210 makes 0 0", Crystal(210));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2sBootAndMapPartsAreWrittenAfterTheTablesAndTheMapsScript()
    {
        // SYSTEM3 runs the five table scripts and stops in the title at the step budget. FIELD then runs the script of
        // the map FINIT names, map 0, whose kinds of chip and object the file's part edits, and not map 1's.
        var (linkBase, scripts) = InstallBase(Bg2);
        ModPackage file = DataFile(Bg2, """
            [item.100]
            name = "[MOD] water"
            heal_hp = 1
            [field.0.chip.1]
            flags = 77
            [field.0.object.1]
            next_kind = 78
            [field.1.chip.2]
            flags = 79
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Bg2, ["data.layered", "start.written", "map.loaded"], """
            if e.event == "bg2.map.loaded" then
                local flags = game.table("chip_flags")
                maid.log.info("map " .. e.map .. " has " .. flags[1] .. " " .. tostring(flags[2] == 79) .. " " ..
                              game.table("map_object_next_kinds")[1])
            else
                maid.log.info(e.event .. " " .. game.table("item_names")[100] .. " " .. game.table("item_heal_hp")[100])
            end
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Bg2, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["bg2.data.layered [MOD] water 1", "bg2.start.written [MOD] water 1"],
                     boot.Where(text => text.StartsWith("bg2.", StringComparison.Ordinal)));
        Assert.Equal(0x2b, session.Globals[0xeba]);                                     // map_script_id, by FINIT
        Assert.Contains("map 0 has 77 false 78", RunInstalled(Bg2, session, linked, scripts, "FIELD.BIN", 2_000_000));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2sHelpersRunTheGamesScriptsAndPutTheirCellsBack()
    {
        // At a new game's start セリカ is alone with the party and has the three things he wears in his bag of 32. Forty of
        // item 100 fill it and leave 11 for the common store, which holds 99: of the next 99 it takes 88. The party's own
        // bag starts with four key items; the 29th more finds no room, which the game does not check. A parameter counts
        // in the values worked out from it once CALCBATP has run.
        var (linkBase, scripts) = InstallBase(Bg2);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Bg2, ["shop.loaded"], """
            game.g.item_arg_id, game.g.character_arg_id = 7, 8
            local bags, held = game.table("character_bag_counts"), game.table("item_counts")
            local first, bag, stored = game.give_item(100, 40), bags[0], held[100]
            local second = game.give_item(100, 99)
            maid.log.info("items " .. first .. " " .. bag .. " " .. stored .. " " .. second .. " " .. held[100])
            maid.log.info("key " .. game.give_item(305, 40) .. " " .. game.give_item(305) .. " " .. game.g.team_item_count)
            local parameters, attacks = game.table("character_parameters"), game.table("character_attacks")
            local before = attacks[0]
            parameters[0][0] = parameters[0][0] + 100
            game.recalculate(0)
            maid.log.info("attack " .. (attacks[0] - before))
            maid.log.info("cells " .. game.g.item_arg_id .. " " .. game.g.character_arg_id)
            """, "item_arg_id", "character_arg_id", "character_parameters"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Bg2, session, linked, scripts, "SYSTEM3.BIN");                                // the tables and the start values
        string[] log = RunInstalled(Bg2, session, linked, scripts, "SHINIT.BIN");
        Assert.Contains("items 40 32 11 88 99", log);
        Assert.Contains("key 28 0 32", log);
        Assert.Contains("attack 5000", log);                                            // half of 100, in hundredths
        Assert.Contains("cells 7 8", log);
        Assert.Equal(1, session.Globals[0x27269 + 100]);                                // item_found_flags
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2sExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The four base mod examples on the install, their fragments of ITMES and TITLE included. The new item has its
        // record at the boot, the general store of place 1 sells it, and crystal 211 makes it of item 101; the event log
        // has a line for each event. tools/drive/scenarios/port/bg2-base-events.steps and bg2-map-battle.steps play them.
        var (linkBase, scripts) = InstallBase(Bg2);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.bg2-test-start", "example.bg2-new-item", "example.bg2-map-battle", "example.bg2-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Bg2, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["bg2.data.layered", "bg2.start.written"], boot.Where(text => text.StartsWith("bg2.", StringComparison.Ordinal)));
        Assert.Equal("治癒の水・極上", session.GlobalStrings[LayoutAddress(Bg2, "item_names") + 188]);
        session.Globals[LayoutAddress(Bg2, "shop_kind")] = 0;
        session.Globals[LayoutAddress(Bg2, "current_place_id")] = 1;
        Assert.Contains("bg2.shop.loaded kind=0 place=1", RunInstalled(Bg2, session, linked, scripts, "SHINIT.BIN"));
        Assert.Equal(188, session.Globals[LayoutAddress(Bg2, "shop_items") + 7]);
        session.Globals[LayoutAddress(Bg2, "fusion_crystal_id")] = 211;
        Assert.Contains("bg2.fusion.loaded crystal=211", RunInstalled(Bg2, session, linked, scripts, "CIINIT.BIN"));
        Assert.Equal(188, session.Globals[LayoutAddress(Bg2, "fusion_results") + 101]);
        Assert.Contains("bg2.map.loaded map=0", RunInstalled(Bg2, session, linked, scripts, "FIELD.BIN", 2_000_000));
        Assert.Equal(64, session.Globals[LayoutAddress(Bg2, "map_object_source_x") + 1]);
    }

    // ---------------------------------------------------------------------------------------------- 幻燐の姫将軍2

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    [InlineData(true)]
    [InlineData(false)]
    public void GenrinNoKishougun2sBaseModRaisesEachOfItsEventsAtEitherRevisionOfItsScripts(bool looseFiles)
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, whose loose scripts an
        // update put there, and on the archives' own revisions, which an install without that update runs.
        var (linkBase, _) = InstallBase(Pg2, looseFiles);
        string[] events = ["data.layered", "characters.written", "start.written", "game.started", "map.loaded", "unit.built",
                           "round.started", "map.won", "attack.prepared", "attack.done", "week.passed", "shop.loaded", "fusion.loaded"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Pg2, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x1c7], Offsets(linked, "SYSTEM3"));
        Assert.Equal([looseFiles ? 0x376f : 0x3722], Offsets(linked, "CHINIT"));
        Assert.Equal([0x44], Offsets(linked, "INIT"));
        Assert.Equal([looseFiles ? 0x294c : 0x2e0d], Offsets(linked, "SC000"));
        Assert.Equal([0x32d], Offsets(linked, "FIELD"));
        Assert.Equal([looseFiles ? 0xc4f : 0x9c9], Offsets(linked, "SETENPSUB"));
        Assert.Equal([0x2e3], Offsets(linked, "NEXTROUND"));
        Assert.Equal([0x0], Offsets(linked, "STAGECLEAR"));
        Assert.Equal([looseFiles ? 0x1540 : 0x1551], Offsets(linked, "SETBTL"));
        Assert.Equal([0x0], Offsets(linked, "CALCEXP"));
        Assert.Equal([looseFiles ? 0x552 : 0x4fe], Offsets(linked, "NEXTWEEK"));
        Assert.Equal([looseFiles ? 0x1291 : 0x128c], Offsets(linked, "SHOP"));
        Assert.Equal([0x7cd], Offsets(linked, "SHOPA"));

        GameEvent prepared = linked.Lua.Stack.Event("pg2.attack.prepared")!;
        Assert.Equal(["attacker", "defender", "hit", "answer_hit", "critical", "answer_critical"], prepared.Fields.Select(field => field.Name));
        Assert.Equal(["unit", "enemy"], linked.Lua.Stack.Event("pg2.unit.built")!.Fields.Select(field => field.Name));
        Assert.Equal(["week", "money"], linked.Lua.Stack.Event("pg2.week.passed")!.Fields.Select(field => field.Name));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2sShopPartsAreWrittenAfterTheShopsLoader()
    {
        // The records are ones SHINIT writes, so an edit holds only if it comes after them, and only for its own shop.
        // ラギールの店 (kind 0) has item 100 in its first row, which waits for story flag 120 (SHINIT@0x29), and the
        // eleventh row of its fourth page is empty. 秘密の店 (kind 1) starts with item 102.
        var (linkBase, scripts) = InstallBase(Pg2);
        ModPackage file = DataFile(Pg2, """
            [shop.0.page.0]
            story_flags.0 = 0
            [shop.0.page.3]
            items.10 = 196
            [shop.1.page.0]
            items.0 = 197
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Pg2, ["shop.loaded"], """
            local items, flags = game.table("shop_items"), game.table("shop_item_story_flags")
            maid.log.info("shop " .. e.shop .. " sells " .. items[0][0] .. " " .. flags[0][0] .. " " .. items[3][10])
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] Shop(int kind)
        {
            session.Globals[LayoutAddress(Pg2, "shop_kind")] = kind;
            return RunInstalled(Pg2, session, linked, scripts, "SHOP.BIN", 2_000_000);
        }
        Assert.Contains("shop 0 sells 100 0 196", Shop(0));
        Assert.Contains(Shop(1), text => text.StartsWith("shop 1 sells 197 ", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2sBootAndMapPartsAreWrittenAfterTheTablesAndTheMapsScript()
    {
        // SYSTEM3 runs INIT2 with its nine table scripts and stops in the title at the step budget. FIELD then runs the
        // script of map 0 (MP00), whose unit 33 the file's part makes another enemy, before SETENPSUB builds the unit from
        // that enemy's record; the part for map 1 is not written.
        var (linkBase, scripts) = InstallBase(Pg2);
        ModPackage file = DataFile(Pg2, """
            [item.100]
            name = "[MOD] water"
            heal_hp = 1
            [enemy.188]
            max_hp = 41
            level = 50
            [field.0.unit.33]
            record = 188
            [field.1.unit.32]
            record = 188
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Pg2,
            ["data.layered", "characters.written", "start.written", "map.loaded", "unit.built"], """
            if e.event == "pg2.map.loaded" then
                local records = game.table("unit_records")
                maid.log.info("map " .. e.map .. " has " .. records[32] .. " " .. records[33])
            elseif e.event == "pg2.unit.built" then
                maid.log.info("unit " .. e.unit .. " is " .. e.enemy .. " " .. game.table("unit_names")[e.unit])
            else
                maid.log.info(e.event .. " " .. game.table("item_names")[100] .. " " .. game.table("item_heal_hp")[100])
            end
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Pg2, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["pg2.data.layered [MOD] water 1", "pg2.characters.written [MOD] water 1", "pg2.start.written [MOD] water 1"],
                     boot.Where(text => text.StartsWith("pg2.", StringComparison.Ordinal)));
        session.Globals[LayoutAddress(Pg2, "map_script_id")] = 0x1ed;                   // MP00
        string[] field = RunInstalled(Pg2, session, linked, scripts, "FIELD.BIN", 2_000_000);
        Assert.Contains("map 0 has 186 188", field);
        Assert.Contains("unit 32 is 186 アースマン", field);
        Assert.Contains("unit 33 is 188 水精", field);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2sHelpersRunTheGamesScriptsAndPutTheirCellsBack()
    {
        // The common store takes 99 of a kind: after three of item 100, 96 more. リウイ's (character 0) second ability is at
        // its first level, 0, his fourth not learned yet, -1, and none goes past 4. A character with no ability in a slot
        // gets none.
        var (linkBase, scripts) = InstallBase(Pg2);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Pg2, ["shop.loaded"], """
            game.g.item_arg_id, game.g.ability_gain_character, game.g.ability_gain_slot = 7, 8, 9
            local store, levels = game.table("store_counts"), game.table("character_ability_levels")
            maid.log.info("items " .. game.give_item(100, 3) .. " " .. store[100] .. " " .. game.give_item(100, 99) .. " " ..
                          store[100] .. " " .. game.give_item(100))
            maid.log.info("learned " .. levels[0][3] .. " " .. tostring(game.raise_ability(0, 4)) .. " " .. levels[0][3])
            local raised = 0
            while game.raise_ability(0, 2) do raised = raised + 1 end
            maid.log.info("raised " .. raised .. " " .. levels[0][1] .. " " .. tostring(game.raise_ability(99, 1)))
            maid.log.info("cells " .. game.g.item_arg_id .. " " .. game.g.ability_gain_character .. " " .. game.g.ability_gain_slot)
            """, "item_arg_id", "ability_gain_character", "ability_gain_slot"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Pg2, session, linked, scripts, "SYSTEM3.BIN");                     // the tables and the start values
        string[] log = RunInstalled(Pg2, session, linked, scripts, "SHOP.BIN", 2_000_000);
        Assert.Contains("items 3 3 96 99 0", log);
        Assert.Contains("learned -1 true 0", log);
        Assert.Contains("raised 4 4 false", log);
        Assert.Contains("cells 7 8 9", log);
        Assert.Equal(1, session.Globals[LayoutAddress(Pg2, "item_found_flags") + 100]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2sExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The four base mod examples on the install, their fragments of MAPANIME and TITLE included. The new item has its
        // record at the boot and ラギールの店 sells it; the first map has another enemy at half its HP; the event log has a
        // line for each event. tools/drive/scenarios/port/pg2-base-events.steps and pg2-map-units.steps play them.
        var (linkBase, scripts) = InstallBase(Pg2);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.pg2-test-start", "example.pg2-new-item", "example.pg2-map-units", "example.pg2-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Pg2, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["pg2.data.layered", "pg2.characters.written", "pg2.start.written"],
                     boot.Where(text => text.StartsWith("pg2.", StringComparison.Ordinal)));
        Assert.Equal("治癒の水・極上", session.GlobalStrings[LayoutAddress(Pg2, "item_names") + 196]);
        session.Globals[LayoutAddress(Pg2, "map_script_id")] = 0x1ed;                   // MP00
        string[] field = RunInstalled(Pg2, session, linked, scripts, "FIELD.BIN", 2_000_000);
        Assert.Contains("pg2.map.loaded map=0", field);
        Assert.Contains("pg2.unit.built unit=33 enemy=188", field);
        int hp = LayoutAddress(Pg2, "unit_hp") + 33, most = LayoutAddress(Pg2, "unit_max_hp") + 33;
        Assert.InRange(session.Globals[hp], 1, session.Globals[most] / 2);
        session.Globals[LayoutAddress(Pg2, "shop_kind")] = 0;
        Assert.Contains("pg2.shop.loaded shop=0", RunInstalled(Pg2, session, linked, scripts, "SHOP.BIN", 2_000_000));
        Assert.Equal(196, session.Globals[LayoutAddress(Pg2, "shop_items") + 3 * 16 + 10]);
    }

    // ---------------------------------------------------------------------------------------------- 空帝戦騎

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    [InlineData(true)]
    [InlineData(false)]
    public void KuuteiSenkisBaseModRaisesEachOfItsEventsAtEitherRevisionOfItsScripts(bool looseFiles)
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, whose loose scripts an
        // update put there, and on the archives' own revisions, which an install without that update runs.
        var (linkBase, _) = InstallBase(Kuutei, looseFiles);
        string[] events = ["data.layered", "start.written", "game.started", "map.loaded", "ships.built", "round.started",
                           "turn.started", "card.used", "battle.prepared", "battle.done", "map.won", "world_map.entered", "shop.opened"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Kuutei, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x26b], Offsets(linked, "SYSTEM3"));
        Assert.Equal([0x3], Offsets(linked, "INIT"));
        Assert.Equal([looseFiles ? 0xee0 : 0xe2b], Offsets(linked, "GAMESTART"));
        Assert.Equal(looseFiles ? [0x3cf, 0x20c0, 0x2ada, 0x3b48] : [0x3cf, 0x203d, 0x2a57, 0x3ac5], Offsets(linked, "FIELD").Order());
        Assert.Equal([looseFiles ? 0xa9a : 0x862], Offsets(linked, "SETENP"));
        Assert.Equal([0x0], Offsets(linked, "USECARD"));
        Assert.Equal([0x0], Offsets(linked, "CALCBTL"));
        Assert.Equal([0x0], Offsets(linked, "STAGECLEAR"));
        Assert.Equal([0xa], Offsets(linked, "ALLMAP"));
        Assert.Equal([0x0], Offsets(linked, "SHOP"));

        string[] Fields(string name) => [.. linked.Lua.Stack.Event($"kuutei.{name}")!.Fields.Select(field => field.Name)];
        Assert.Equal(["captain", "difficulty", "arena"], Fields("game.started"));
        Assert.Equal(["round", "ship"], Fields("turn.started"));
        Assert.Equal(["card", "ship", "target"], Fields("card.used"));
        Assert.Equal(["attacker", "defender"], Fields("battle.prepared"));
        Assert.Equal([("map", EventFieldType.String, false), ("rank", EventFieldType.Int, true)],
                     linked.Lua.Stack.Event("kuutei.map.won")!.Fields.Select(field => (field.Name, field.Type, field.Writable)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkisBootAndMapPartsAreWrittenAfterTheTablesAndTheMapsScripts()
    {
        // SYSTEM3 runs INIT2 with its seven table scripts and stops in the title at the step budget. FIELD then runs map 05's
        // scripts (MP05, EIINIT, EPINIT), whose ship 3 the file's part gives another level, before SETENP works the ships'
        // values out. A map is named by its code times ten and its letter (docs/kuutei-data-tables.md): the parts for 09A and
        // for map 06 are not written.
        var (linkBase, scripts) = InstallBase(Kuutei);
        ModPackage file = DataFile(Kuutei, """
            [card.301]
            name = "[MOD] cannon"
            price = 1
            [field.50.ship.3]
            name = "[MOD] ship"
            level = 9
            [field.60.ship.4]
            level = 9
            [field.91.ship.4]
            level = 9
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Kuutei, ["data.layered", "start.written", "map.loaded", "ships.built"], """
            if e.map then
                local names, levels, hp = game.table("ship_names"), game.table("ship_levels"), game.table("ship_max_hp")
                maid.log.info(e.event .. " " .. e.map .. " " .. names[3] .. " " .. levels[3] .. " " .. levels[4] .. " " .. tostring(hp[3] > hp[4]))
            else
                maid.log.info(e.event .. " " .. game.table("card_names")[301] .. " " .. game.table("card_prices")[301])
            end
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Kuutei, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["kuutei.data.layered [MOD] cannon 1", "kuutei.start.written [MOD] cannon 1"],
                     boot.Where(text => text.StartsWith("kuutei.", StringComparison.Ordinal)));
        session.Globals[LayoutAddress(Kuutei, "map_script_id")] = 0x2a1d;               // MP05
        string[] field = RunInstalled(Kuutei, session, linked, scripts, "FIELD.BIN", 2_000_000);
        Assert.Contains("kuutei.map.loaded 05 [MOD] ship 9 1 false", field);
        Assert.Contains("kuutei.ships.built 05 [MOD] ship 9 1 true", field);
    }

    [Theory]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    [InlineData(0x2a1d, 50)]                                                            // MP05
    [InlineData(0x2c8a, 91)]                                                            // MP09A
    [InlineData(0x2c91, 92)]                                                            // MP09B
    [InlineData(0x338b, 194)]                                                           // MP19D
    [InlineData(0x3426, 250)]                                                           // MP25
    public void KuuteiSenkisMapIdsFollowTheMapsCode(int script, int id)
    {
        var (linkBase, scripts) = InstallBase(Kuutei);
        ModPackage file = DataFile(Kuutei, $"""
            [field.{id}.ship.2]
            level = 17
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Kuutei, ["ships.built"], """
            maid.log.info("level " .. game.table("ship_levels")[2])
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Kuutei, session, linked, scripts, "SYSTEM3.BIN");
        session.Globals[LayoutAddress(Kuutei, "map_script_id")] = script;
        Assert.Contains("level 17", RunInstalled(Kuutei, session, linked, scripts, "FIELD.BIN", 2_000_000));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkisHelpersGiveCardsAsTheGameDoes()
    {
        // The storage takes 99 of a card, lists crew, battle and event cards alone, and marks a card as had. On a map
        // GETCARDSUB puts a card into a ship's first free slot; where no slot is free it would write over a card, so the
        // helper refuses. Ship 2 of map 05 has ten battle cards.
        var (linkBase, scripts) = InstallBase(Kuutei);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Kuutei, ["shop.opened", "ships.built"], """
            if e.event == "kuutei.shop.opened" then
                local storage, owned = game.table("captain_storage")[0], game.table("captain_cards_owned")[0]
                maid.log.info("storage " .. game.store_card(402, 3) .. " " .. storage[402] .. " " .. game.store_card(402, 99) .. " " ..
                              storage[402] .. " " .. game.store_card(402) .. " " .. owned[402] .. " " .. owned[403])
                maid.log.info("refused " .. tostring(pcall(game.store_card, 201)) .. " " .. tostring(pcall(game.store_card, 904)) .. " " ..
                              tostring(pcall(game.store_card, 430)) .. " " .. tostring(pcall(game.store_card, 301, 0)))
            else
                game.g.card_user, game.g.cards_given_count = 7, 8
                game.table("cards_given")[0] = 9
                local cards, slots = game.table("ship_battle_cards")[2], game.table("ship_battle_slots")
                maid.log.info("before " .. cards[9] .. " " .. cards[10])
                maid.log.info("given " .. tostring(game.give_ship_card(2, 402)) .. " " .. cards[10] .. " " .. cards[11])
                local more = 0
                while game.give_ship_card(2, 402) do more = more + 1 end
                maid.log.info("full " .. tostring(more == slots[2] - 11) .. " " .. cards[0] .. " " .. cards[slots[2] - 1])
                maid.log.info("event " .. tostring(game.give_ship_card(1, 512)) .. " crew " .. tostring(game.give_ship_card(2, 52)) .. " " ..
                              tostring(pcall(game.give_ship_card, 1, 52)))
                maid.log.info("cells " .. game.g.card_user .. " " .. game.g.cards_given_count .. " " .. game.table("cards_given")[0])
            end
            """, "card_user", "cards_given_count", "cards_given"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Kuutei, session, linked, scripts, "SYSTEM3.BIN");                  // the tables and the start values
        string[] shop = RunInstalled(Kuutei, session, linked, scripts, "SHOP.BIN", 200_000);
        Assert.Contains("storage 3 3 96 99 0 1 0", shop);
        Assert.Contains(shop, text => text.StartsWith("refused false", StringComparison.Ordinal) && !text.Contains("true", StringComparison.Ordinal));
        session.Globals[LayoutAddress(Kuutei, "map_script_id")] = 0x2a1d;               // MP05
        string[] field = RunInstalled(Kuutei, session, linked, scripts, "FIELD.BIN", 2_000_000);
        Assert.Contains("before 409 0", field);
        Assert.Contains("given true 402 0", field);
        Assert.Contains("full true 301 402", field);
        Assert.Contains(field, text => text.StartsWith("event true crew true false", StringComparison.Ordinal));
        Assert.Contains("cells 7 8 9", field);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkisExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The four base mod examples on the install, the fragment of TITLE included. The new card has its record at the boot
        // and the first captain starts with one; the first map has another ship at half its HP; the event log has a line for
        // each event. tools/drive/scenarios/port/kuutei-base-events.steps and kuutei-map-ships.steps play them.
        var (linkBase, scripts) = InstallBase(Kuutei);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.kuutei-test-start", "example.kuutei-new-card", "example.kuutei-map-ships", "example.kuutei-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Kuutei, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["kuutei.data.layered", "kuutei.start.written"], boot.Where(text => text.StartsWith("kuutei.", StringComparison.Ordinal)));
        Assert.Equal("試作鉄球砲", session.GlobalStrings[LayoutAddress(Kuutei, "card_names") + 429]);
        int hold = LayoutAddress(Kuutei, "captain_battle_cards");
        Assert.Equal((0x1a8, 429), (session.Globals[hold + 20], session.Globals[hold + 21]));
        session.Globals[LayoutAddress(Kuutei, "map_script_id")] = 0x2a1d;               // MP05
        string[] field = RunInstalled(Kuutei, session, linked, scripts, "FIELD.BIN", 2_000_000);
        Assert.Contains("kuutei.map.loaded map=05", field);
        Assert.Contains("kuutei.ships.built map=05", field);
        Assert.Equal("巡視艇", session.GlobalStrings[LayoutAddress(Kuutei, "ship_names") + 3]);
        int hp = LayoutAddress(Kuutei, "ship_hp"), most = LayoutAddress(Kuutei, "ship_max_hp");
        Assert.Equal(session.Globals[most + 1], session.Globals[hp + 1]);
        Assert.InRange(session.Globals[hp + 3], 1, session.Globals[most + 3] / 2);
    }

    // ---------------------------------------------------------------------------------------------- 冥色の隷姫

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikisBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, the game's first version.
        var (linkBase, _) = InstallBase(Reiki);
        string[] events = ["data.layered", "start.written", "game.started", "week.began", "frame.passed", "country.acts",
                           "legion.organized", "plot.begins", "plot.done", "battle.began", "battle.skills_chosen", "damage.calculated",
                           "battle.done", "base.taken", "country.fallen", "units.decided", "week.affairs_decided", "week.settled",
                           "shop.stocked"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Reiki, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x1c5], Offsets(linked, "INIT2"));
        Assert.Equal([0xef], Offsets(linked, "INIT"));
        Assert.Equal([0x17fe], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x46ef], Offsets(linked, "DECIDESUMMON"));
        Assert.Equal([0x142, 0x1f7, 0x1e60], Offsets(linked, "AFFAIR").Order());
        Assert.Equal([0x1037, 0x3015], Offsets(linked, "ALLMAP").Order());
        Assert.Equal([0x0], Offsets(linked, "CNRTN"));
        Assert.Equal([0x101f], Offsets(linked, "ORGANIZE"));
        Assert.Equal([0x0, 0x2892], Offsets(linked, "PLOT").Order());
        Assert.Equal([0xbc6, 0x8169], Offsets(linked, "BTL").Order());
        Assert.Equal([0xfd], Offsets(linked, "CALCBTL"));
        Assert.Equal([0x2919], Offsets(linked, "CALCDMG"));
        Assert.Equal([0x1cb], Offsets(linked, "REMOVECN"));
        Assert.Equal([0x76], Offsets(linked, "SHOP"));

        string[] Fields(string name) => [.. linked.Lua.Stack.Event($"reiki.{name}")!.Fields.Select(field => field.Name)];
        Assert.Equal(["start_kind", "extra", "difficulty"], Fields("game.started"));
        Assert.Equal(["legion", "country", "template"], Fields("legion.organized"));
        Assert.Equal(["attacker", "defender", "place", "kind"], Fields("battle.began"));
        Assert.Equal(["place", "country", "loser"], Fields("base.taken"));
        Assert.Equal(["damage", "hit_chance"],
                     linked.Lua.Stack.Event("reiki.damage.calculated")!.Fields.Where(field => field.Writable).Select(field => field.Name));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikisTablesAreWrittenAtTheBootAndAtALoad()
    {
        // SYSTEM3 runs INIT2 with its table scripts, and INIT with the values of a new game, and stops in the title at the
        // step budget. A load leaves SYSTEM3 before INIT2: CALLBACK_LOAD, which the engine runs first, runs INIT2 again. So
        // the boot's part is written there too, and before INIT2 fits the save's legions to the units' table: a slot of 300
        // keeps 200 people, and its most hit points are 200 times 5. What a new game starts with is not written at a load.
        var (linkBase, scripts) = InstallBase(Reiki);
        ModPackage file = DataFile(Reiki, """
            [unit.11]
            name = "[MOD] troop"
            people_max = 200
            durability = 5
            [base.2]
            level = 7
            [country_relation.1]
            relations.3 = 3
            [country_start.1]
            money = 12345
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Reiki, ["data.layered", "start.written"], """
            local t = game.table
            maid.log.info(e.event .. " " .. t("unit_names")[11] .. " " .. t("map_levels")[2] .. " " .. t("country_relations")[1][3] ..
                          " " .. t("country_relations")[3][1] .. " " .. t("start_money")[1])
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Reiki, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["reiki.data.layered [MOD] troop 0 0 0 0", "reiki.start.written [MOD] troop 7 3 4 12345"],
                     boot.Where(text => text.StartsWith("reiki.", StringComparison.Ordinal)));

        int unit = LayoutAddress(Reiki, "legion_units") + 4, people = LayoutAddress(Reiki, "legion_unit_people") + 4;
        session.Globals[LayoutAddress(Reiki, "legion_states") + 1] = 1;
        session.Globals[unit] = 11;
        session.Globals[people] = 300;
        session.Globals[LayoutAddress(Reiki, "map_levels") + 2] = 4;                    // as the save has it
        session.GlobalStrings[LayoutAddress(Reiki, "unit_names") + 11] = "";
        string[] load = RunInstalled(Reiki, session, linked, scripts, "CALLBACK_LOAD.BIN");
        Assert.Equal(["reiki.data.layered [MOD] troop 4 3 4 12345"], load.Where(text => text.StartsWith("reiki.", StringComparison.Ordinal)));
        Assert.Equal((200, 1000), (session.Globals[people], session.Globals[LayoutAddress(Reiki, "legion_unit_max_hp") + 4]));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikisHelpersGiveItemsUnitsAndLegionsAsTheGameDoes()
    {
        // CNRTN's first instruction is an event, so a handler there can call the helpers once the tables stand. A country
        // holds 0 to 9999 of an item. ADDUNIT gives a country only units with a weight for it (unit 11 has one for the
        // player's country alone). ORGANIZE makes a legion of template 1 in the first free one of the country's ten.
        var (linkBase, scripts) = InstallBase(Reiki);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Reiki, ["country.acts"], """
            local t = game.table
            local items, units = t("country_items"), t("country_units")
            maid.log.info("items " .. game.give_item(1, 3) .. " " .. items[1][1] .. " " .. t("item_had")[1] .. " " ..
                          game.give_item(1, -5) .. " " .. game.give_item(2, 9999, 4) .. " " .. game.give_item(2, 1, 4) .. " " .. t("item_had")[2])
            maid.log.info("units " .. game.give_unit(11, 50) .. " " .. units[1][11] .. " " .. game.give_unit(11, 50, 2) .. " " .. units[2][11])
            game.g.legion_arg, game.g.acting_country = 77, 5
            local first, second = game.raise_legion(1, 1), game.raise_legion(1, 1, 2)
            maid.log.info("legions " .. first .. " " .. second .. " " .. t("legion_countries")[2] .. " " .. t("legion_templates")[2] .. " " ..
                          t("legion_places")[2] .. " " .. tostring(t("legion_unit_people")[2][0] > 0) .. " " .. game.g.legion_arg .. " " .. game.g.acting_country)
            while game.raise_legion(1, 1) do end
            maid.log.info("full " .. t("legion_states")[10] .. " " .. t("legion_states")[11] .. " " .. tostring(game.raise_legion(2, 499)))
            maid.log.info("refused " .. tostring(pcall(game.give_item, 91)) .. " " .. tostring(pcall(game.give_unit, 11, 0)) .. " " ..
                          tostring(pcall(game.give_unit, 11, 1, 13)) .. " " .. tostring(pcall(game.raise_legion, 1, 1, 29)))
            """, "legion_arg", "acting_country"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Reiki, session, linked, scripts, "SYSTEM3.BIN");                   // the tables
        session.Globals[LayoutAddress(Reiki, "player_country")] = 1;
        string[] log = RunInstalled(Reiki, session, linked, scripts, "CNRTN.BIN");
        Assert.Contains("items 3 3 1 0 9999 9999 0", log);
        Assert.Contains("units 50 50 0 0", log);
        Assert.Contains("legions 1 2 1 1 2 true 77 5", log);
        Assert.Contains("full 1 0 nil", log);
        Assert.Contains(log, text => text.StartsWith("refused false", StringComparison.Ordinal) && !text.Contains("true", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikisExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The four base mod examples on the install, the fragments of TITLE and GAMESTART included: the new unit and its
        // template have their records at the boot, and a play starts with other values. The rest is played by
        // tools/drive/scenarios/port/reiki-base-events.steps.
        var (linkBase, scripts) = InstallBase(Reiki);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.reiki-test-start", "example.reiki-new-unit", "example.reiki-new-start", "example.reiki-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Reiki, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["reiki.data.layered", "reiki.start.written"], boot.Where(text => text.StartsWith("reiki.", StringComparison.Ordinal)));
        Assert.Equal("重装ゴブリン隊", session.GlobalStrings[LayoutAddress(Reiki, "unit_names") + 124]);
        int template = LayoutAddress(Reiki, "template_units") + 450 * 4;
        Assert.Equal([17, 124, 124], Enumerable.Range(template, 3).Select(cell => session.Globals[cell]));
        Assert.Equal((30000, 3), (session.Globals[LayoutAddress(Reiki, "start_money") + 1], session.Globals[LayoutAddress(Reiki, "map_levels") + 2]));
    }

    // ------------------------------------------------------------------------------------------- 峰深き瀬にたゆたう唄

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtasBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, the disc's version.
        var (linkBase, _) = InstallBase(Tayuuta);
        string[] events = ["data.layered", "start.written", "game.started", "scene.chosen", "encounters.filled", "loot.filled",
                           "floor.entered", "enemy.made", "screen.entered", "battle.began", "battle.round_done", "enemy.decided",
                           "damage.calculated", "enemy.defeated", "battle.done", "animation.filled", "item.added", "time.passed",
                           "day.passed", "shop.stocked"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Tayuuta, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x163], Offsets(linked, "SYSTEM3"));
        Assert.Equal([0x27], Offsets(linked, "INIT"));
        Assert.Equal([0xf4b], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x250c3], Offsets(linked, "SCJUMP"));
        Assert.Equal([0x5689], Offsets(linked, "ENINIT"));
        Assert.Equal([0x48b7], Offsets(linked, "TRINIT"));
        Assert.Equal([0x2881c], Offsets(linked, "BTANINIT"));
        Assert.Equal([0xed3], Offsets(linked, "FLOOR"));
        Assert.Equal([0x97c], Offsets(linked, "SETENP"));
        Assert.Equal([0xb44], Offsets(linked, "ENCOUNT"));
        Assert.Equal([0x8bc, 0x2ffa, 0x3f5d, 0x630e], Offsets(linked, "BTL").Order());
        Assert.Equal([0x19c], Offsets(linked, "BTRTN"));
        Assert.Equal([0x1649], Offsets(linked, "CALCDMG"));
        Assert.Equal([0x24a], Offsets(linked, "ADDITEM"));
        Assert.Equal([0x11a], Offsets(linked, "FORWARDTIME"));
        Assert.Equal([0x246], Offsets(linked, "FORWARDDAY"));
        Assert.Equal([0x1dcb], Offsets(linked, "SHINIT"));

        string[] Fields(string name) => [.. linked.Lua.Stack.Event($"tayuuta.{name}")!.Fields.Select(field => field.Name)];
        string[] Writable(string name) => [.. linked.Lua.Stack.Event($"tayuuta.{name}")!.Fields.Where(field => field.Writable)
                                                    .Select(field => field.Name)];
        Assert.Equal(["moment", "place", "section", "mode", "leaves"], Fields("scene.chosen"));
        Assert.Equal(["section", "mode", "leaves"], Writable("scene.chosen"));
        Assert.Equal(["floor", "screen_x", "screen_y", "since"], Fields("screen.entered"));
        Assert.Equal(["action", "value", "skill_slot"], Writable("enemy.decided"));
        Assert.Equal(["damage", "result"], Writable("damage.calculated"));
        Assert.Equal(["money"], Writable("day.passed"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtasTablesAreWrittenWhenTheGameFillsThem()
    {
        // SYSTEM3 runs INIT2 with its table scripts, and INIT with the values of a new game, and stops in the title at the
        // step budget. A load restarts SYSTEM3, so what the boot writes comes back the same way. ENINIT fills the list of
        // the floor, TRINIT that of loot_table and BTANINIT the clips of motion_animation, each when the game asks for it: a
        // file's part for another list, or another animation, stays out.
        var (linkBase, scripts) = InstallBase(Tayuuta);
        ModPackage file = DataFile(Tayuuta, """
            [unit.121]
            name = "[MOD] mouse"
            experience = 77
            [item.1]
            price.1 = 9
            [member.1]
            attacks.0 = 1230
            [encounter_table.1.group.11]
            weights.0 = 30
            units.0 = 121
            [encounter_table.2.group.11]
            weights.0 = 40
            [loot_list.1.entry.5]
            weights.0 = 10
            value = 40
            [animation_shown.901.clip.0]
            length = 99
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Tayuuta,
            ["data.layered", "start.written", "encounters.filled", "loot.filled", "animation.filled"], """
            local t = game.table
            maid.log.info(table.concat({ e.event, t("unit_names")[121], t("unit_experience")[121], t("item_prices")[1][1],
                          t("member_attacks")[1][0] == 1230 and "mod" or "game", t("encounter_weights")[11][0], t("encounter_units")[11][0],
                          t("loot_weights")[5][0], t("loot_values")[5], t("clip_lengths")[0] == 99 and "mod" or "game" }, " "))
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] Events(string[] log) => [.. log.Where(text => text.StartsWith("tayuuta.", StringComparison.Ordinal))];
        Assert.Equal(["tayuuta.data.layered [MOD] mouse 77 9 game 0 0 0 0 game", "tayuuta.start.written [MOD] mouse 77 9 mod 0 0 0 0 game"],
                     Events(RunInstalled(Tayuuta, session, linked, scripts, "SYSTEM3.BIN")));
        session.Globals[LayoutAddress(Tayuuta, "current_floor")] = 1;                   // whose lists are 1 and 1
        session.Globals[LayoutAddress(Tayuuta, "loot_table")] = 1;
        session.Globals[LayoutAddress(Tayuuta, "motion_animation")] = 901;
        Assert.Equal(["tayuuta.encounters.filled [MOD] mouse 77 9 mod 30 121 0 0 game"],
                     Events(RunInstalled(Tayuuta, session, linked, scripts, "ENINIT.BIN")));
        Assert.Equal(["tayuuta.loot.filled [MOD] mouse 77 9 mod 30 121 10 40 game"],
                     Events(RunInstalled(Tayuuta, session, linked, scripts, "TRINIT.BIN")));
        Assert.Equal(["tayuuta.animation.filled [MOD] mouse 77 9 mod 30 121 10 40 mod"],
                     Events(RunInstalled(Tayuuta, session, linked, scripts, "BTANINIT.BIN")));
        session.Globals[LayoutAddress(Tayuuta, "loot_table")] = 2;
        string list = Assert.Single(Events(RunInstalled(Tayuuta, session, linked, scripts, "TRINIT.BIN")));
        Assert.DoesNotContain(" 10 40 ", list, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtasHelpersGiveItemsValuesAndSkillsAsTheGameDoes()
    {
        // ENCOUNT ends at once with encounters_off, and its end is an event, so a handler there can call the helpers once
        // the tables stand. フィーノ alone carries 30 units of weight, and a 鉄くず (item 81) weighs 3: nine go beside the one
        // thing in the bag. What a member wears stays there. The members' values are kept in tenths.
        var (linkBase, scripts) = InstallBase(Tayuuta);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Tayuuta, ["screen.entered"], """
            local t = game.table
            local bag, ranks = t("bag_items"), t("bag_ranks")
            maid.log.info("bag " .. game.give_item(1, 2, 3) .. " " .. bag[1] .. "/" .. ranks[3] .. "/" .. t("bag_uses")[3] .. " " .. game.g.bag_count ..
                          " " .. t("items_met")[1][2] .. " " .. game.give_item(1, 1, -1) .. " " .. game.give_item(1, 2, -1) .. " " .. game.g.bag_count)
            t("member_weapon_slots")[1] = 2
            maid.log.info("worn " .. game.give_item(1, 2, -5) .. " " .. bag[2] .. " " .. bag[3])
            maid.log.info("full " .. game.g.party_carry_limit .. " " .. game.give_item(81, 1, 100) .. " " .. game.g.bag_weight .. " " .. game.give_item(999))
            maid.log.info("store " .. game.store_item(1, 1, 3) .. " " .. t("store_items")[2] .. " " .. game.store_item(1, 1, -5) .. " " ..
                          game.store_item(47, nil, 500) .. " " .. game.store_item(1))
            game.g.argument_1, game.g.argument_2 = 77, 78
            local hp, attack = t("member_max_hp")[1], t("member_attacks")[1][0]
            game.raise_value(1, 1, 50) game.raise_value(1, 6, 3)
            maid.log.info("values " .. (t("member_max_hp")[1] - hp) .. " " .. (t("member_attacks")[1][0] - attack) .. " " .. game.g.argument_1 ..
                          " " .. game.g.argument_2)
            game.learn_skill(6)
            maid.log.info("skill " .. t("member_skills")[2][1] .. " " .. t("skill_learned")[6])
            game.g.shop_goods_count = 0
            maid.log.info("shop " .. tostring(game.sell_item(1, 2)) .. " " .. tostring(game.sell_item(1, 2)) .. " " .. t("shop_goods")[0] .. " " ..
                          game.g.shop_goods_count)
            maid.log.info("refused " .. tostring(pcall(game.give_item, 1, 6)) .. " " .. tostring(pcall(game.store_item, 0)) .. " " ..
                          tostring(pcall(game.raise_value, 6, 1, 1)) .. " " .. tostring(pcall(game.learn_skill, 29)) .. " " .. tostring(pcall(game.sell_item, 1000)))
            """, "argument_1", "argument_2", "member_weapon_slots", "shop_goods_count"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Tayuuta, session, linked, scripts, "SYSTEM3.BIN");                 // the tables and the members
        session.Globals[LayoutAddress(Tayuuta, "member_flags") + 1] = 3;
        session.Globals[LayoutAddress(Tayuuta, "encounters_off")] = 1;
        string[] log = RunInstalled(Tayuuta, session, linked, scripts, "ENCOUNT.BIN");
        Assert.Contains("bag 3 1/2/1 3 1 0 1 2", log);
        Assert.Contains("worn 1 1 0", log);
        Assert.Contains("full 30 9 28 0", log);
        Assert.Contains("store 3 1 3 500 0", log);
        Assert.Contains("values 500 30 77 78", log);
        Assert.Contains("skill 6 1", log);
        Assert.Contains("shop true false 12 1", log);
        Assert.Contains(log, text => text.StartsWith("refused false", StringComparison.Ordinal) && !text.Contains("true", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtasExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The three base mod examples on the install, the fragments of TITLE and GAMESTART included: the new enemy and its
        // medicine have their records at the boot, and the first floor's lists their lines. The rest is played by
        // tools/drive/scenarios/port/tayuuta-base-events.steps.
        var (linkBase, scripts) = InstallBase(Tayuuta);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.tayuuta-test-start", "example.tayuuta-new-enemy", "example.tayuuta-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Tayuuta, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["tayuuta.data.layered", "tayuuta.start.written"], boot.Where(text => text.StartsWith("tayuuta.", StringComparison.Ordinal)));
        Assert.Equal("苔むした鉱泉ねずみ", session.GlobalStrings[LayoutAddress(Tayuuta, "unit_names") + 137]);
        Assert.Equal("苔の薬水", session.GlobalStrings[LayoutAddress(Tayuuta, "item_names") + 40 * 6 + 5]);
        session.Globals[LayoutAddress(Tayuuta, "current_floor")] = 1;
        RunInstalled(Tayuuta, session, linked, scripts, "ENINIT.BIN");
        Assert.Equal((30, 137), (session.Globals[LayoutAddress(Tayuuta, "encounter_weights") + 11 * 2],
                                 session.Globals[LayoutAddress(Tayuuta, "encounter_units") + 11 * 8]));
    }

    // ------------------------------------------------------------------------------------------- みんな大好き子づくりばんちょう

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchousBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, with update 1.01 and the appends.
        var (linkBase, _) = InstallBase(Kozukuri);
        string[] events = ["data.layered", "game.started", "game.cleared", "section.entered", "section.searched", "section.checked",
                           "place.chosen", "unit.state_set", "home.trained", "home.affection_raised", "battle.fighters_chosen",
                           "battle.field_read", "battle.began", "fighter.made", "item.taken", "skill.used", "fighter.fell",
                           "battle.done", "points.counted", "battle.section_chosen"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Kozukuri, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x154, 0x444], Offsets(linked, "SYSTEM3").Order());
        Assert.Equal([0xb3c], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x40e], Offsets(linked, "GAMECLEAR"));
        Assert.Equal([0x59fc], Offsets(linked, "SCJUMP"));
        Assert.Equal([0x26d], Offsets(linked, "CHECKSCCOND"));
        Assert.Equal([0xa6c], Offsets(linked, "ALLMAP"));
        Assert.Equal([0x133], Offsets(linked, "SETCHSTATE"));
        Assert.Equal([0x187d, 0x1adc], Offsets(linked, "HOME").Order());
        Assert.Equal([0x22a, 0x2d6, 0x9f7, 0x2e51, 0x45a6, 0x6279, 0x65ae, 0x8bc0, 0x8cee], Offsets(linked, "BTL").Order());
        Assert.Equal([0x92], Offsets(linked, "RESULT"));

        string[] Writable(string name) => [.. linked.Lua.Stack.Event($"kozukuri.{name}")!.Fields.Where(field => field.Writable)
                                                    .Select(field => field.Name)];
        Assert.Equal(["mode", "section", "label"], Writable("section.searched"));
        Assert.Equal(["allowed"], Writable("section.checked"));
        Assert.Equal(["guts", "gain", "brake", "speed", "weight", "skill"], Writable("fighter.made"));
        Assert.Equal(["item"], Writable("item.taken"));
        Assert.Equal(["result", "points"], Writable("battle.done"));
        Assert.Equal(["points"], Writable("points.counted"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchousHelpersChangeWhatThePlayerHasAsTheGameDoes()
    {
        // SETCHSTATE ends at once, and its end is an event, so a handler there can call the helpers once the tables stand. Here
        // it makes unit 8 join; 金城　椿 (3) costs 460 points up to an affection of 100 and trains 気合 ten steps, 速度 five.
        var (linkBase, scripts) = InstallBase(Kozukuri);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Kozukuri, ["unit.state_set"], """
            local g, states = game.g, game.table("unit_states")
            maid.log.info("event " .. e.unit .. " " .. e.bit .. " " .. e.value .. " " .. g.allies .. " " .. g.children)
            states[3] = 65536
            game.set_joined(3) game.set_joined(50) game.set_joined(51) game.set_joined(61)
            maid.log.info("joined " .. states[3] .. " " .. g.allies .. " " .. g.children)
            game.set_joined(3, false)
            maid.log.info("left " .. states[3] .. " " .. g.allies .. " " .. g.children)
            maid.log.info("points " .. game.give_points(990) .. " " .. game.give_points(20) .. " " .. game.give_points(-999))
            maid.log.info("affection " .. game.raise_affection(3, 46) .. " " .. game.raise_affection(3, 999) .. " " .. game.raise_affection(1, 50))
            maid.log.info("train " .. game.train(3, "gain") .. " " .. game.train(3, "gain", 10) .. " " .. game.train(3, "speed", 9))
            game.play_section(44)
            maid.log.info("section " .. g.system_mode .. " " .. g.scene_entry_label .. " " .. g.story_section)
            local units, guts, gauges = game.table("fighter_units"), game.table("fighter_guts"), game.table("fighter_gauges")
            units[2], guts[2], guts[3] = 101, 320, 7
            game.fill_gauge(2) game.fill_gauge(3)
            maid.log.info("gauge " .. gauges[2] .. " " .. gauges[3])
            maid.log.info("refused " .. tostring(pcall(game.give_points, 1000)) .. " " .. tostring(pcall(game.set_joined, 0)) .. " " ..
                          tostring(pcall(game.raise_affection, 50, 1)) .. " " .. tostring(pcall(game.train, 3, "guts")) .. " " ..
                          tostring(pcall(game.play_section, 2000)) .. " " .. tostring(pcall(game.fill_gauge, -1)))
            """, "unit_states", "fighter_units", "fighter_guts"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Kozukuri, session, linked, scripts, "SYSTEM3.BIN");                // the tables
        int arguments = LayoutAddress(Kozukuri, "call_arguments");
        (session.Globals[arguments], session.Globals[arguments + 1], session.Globals[arguments + 2]) = (8, 1, 1);
        string[] log = RunInstalled(Kozukuri, session, linked, scripts, "SETCHSTATE.BIN");
        Assert.Contains("event 8 1 1 1 0", log);
        Assert.Contains("joined 3 2 1", log);                       // units 50 and 61 do not count
        Assert.Contains("left 1 1 1", log);
        Assert.Contains("points 990 999 0", log);
        Assert.Contains("affection 10 100 0", log);
        Assert.Contains("train 1 10 5", log);
        Assert.Contains("section 1 0 44", log);
        Assert.Contains("gauge 320 0", log);
        Assert.Contains("refused false false false false false false", log.Select(text => string.Join(' ', text.Split(' ').Where(word => word is "refused" or "true" or "false"))));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchousExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The three base mod examples on the install, the fragment of TITLE included. The boot writes the new enemy and the new
        // item and puts them into the first battle. The rest is played by tools/drive/scenarios/port/kozukuri-base-events.steps.
        var (linkBase, scripts) = InstallBase(Kozukuri);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.kozukuri-test-start", "example.kozukuri-new-enemy", "example.kozukuri-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Kozukuri, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["kozukuri.data.layered"], boot.Where(text => text.StartsWith("kozukuri.", StringComparison.Ordinal)));
        long Int(string name, int cell) => session.Globals[LayoutAddress(Kozukuri, name) + cell];
        Assert.Equal("月影の番長", session.GlobalStrings[LayoutAddress(Kozukuri, "unit_names") + 300]);
        Assert.Equal("月の雫！", session.GlobalStrings[LayoutAddress(Kozukuri, "item_names") + 49]);
        Assert.Equal((4, 4, 5), (Int("enemy_set_counts", 3), Int("enemy_set_counts", 4), Int("enemy_set_counts", 5)));
        Assert.Equal((103, 300, 103), (Int("enemy_set_units", 23), Int("enemy_set_units", 24), Int("enemy_set_units", 25)));
        Assert.Equal((34, 49), (Int("item_set_items", 33), Int("item_set_items", 34)));
    }

    // ------------------------------------------------------------------------------------------- 魔法が世界を救います！

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasusBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists, with update 1.01.
        var (linkBase, _) = InstallBase(Mahosuku);
        string[] events = ["data.layered", "start.written", "game.started", "game.cleared", "section.chosen", "item.added",
                           "stars.counted", "battle.chosen", "battle.began", "enemy.decided", "attack.reckoned",
                           "battle.item_used", "battle.done", "animation.filled", "training.began", "training.level_gained",
                           "training.done"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Mahosuku, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0xf9], Offsets(linked, "SYSTEM3"));
        Assert.Equal([0x5e], Offsets(linked, "INIT"));
        Assert.Equal([0x2da], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x2b8], Offsets(linked, "GAMECLEAR"));
        Assert.Equal([0x4b], Offsets(linked, "SCSELECT"));
        Assert.Equal([0x79], Offsets(linked, "ADDITEM"));
        Assert.Equal([0x1dd], Offsets(linked, "SETSTAR"));
        Assert.Equal([0x0, 0x17f], Offsets(linked, "SETENP").Order());
        Assert.Equal([0x1e5], Offsets(linked, "RTN"));
        Assert.Equal([0xb7d, 0x1065, 0x3c4e], Offsets(linked, "BTL").Order());
        Assert.Equal([0xc421], Offsets(linked, "BTANINIT"));
        Assert.Equal([0x13, 0xce7, 0x190a], Offsets(linked, "TRAIN").Order());

        string[] Fields(string name) => [.. linked.Lua.Stack.Event($"mahosuku.{name}")!.Fields.Select(field => field.Name)];
        string[] Writable(string name) => [.. linked.Lua.Stack.Event($"mahosuku.{name}")!.Fields.Where(field => field.Writable)
                                                    .Select(field => field.Name)];
        Assert.Equal(["section"], Writable("section.chosen"));
        Assert.Equal(["enemy"], Writable("battle.chosen"));
        Assert.Equal(["enemy", "routine", "special", "item", "attack"], Fields("enemy.decided"));
        Assert.Equal(["special", "item", "attack"], Writable("enemy.decided"));
        Assert.Equal(["attacker", "damage"], Fields("attack.reckoned"));
        Assert.Equal(["side", "item", "damage"], Fields("battle.item_used"));
        Assert.Equal(["damage"], Writable("battle.item_used"));
        Assert.Equal(["next"], Writable("battle.done"));
        Assert.Equal(["days"], Writable("training.began"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasusTablesAreWrittenWhenTheGameFillsThem()
    {
        // SYSTEM3 runs the table scripts, and INIT with the values of a new game out of フローラ's own record, and stops in
        // the title at the step budget. A load restarts SYSTEM3, so what the boot writes comes back the same way. BTANINIT
        // fills the clips of battle_animation, when a battle asks for them: a file's part for another animation stays out.
        var (linkBase, scripts) = InstallBase(Mahosuku);
        ModPackage file = DataFile(Mahosuku, """
            [combatant.1]
            levels.0 = 6
            items.1 = 6
            [combatant.3]
            routine = 21
            [routine.21]
            actions.0 = 23
            values_a.0 = 25
            [item.25]
            name = "[MOD] drop"
            [animation_shown.901.clip.0]
            length = 99
            [animation_shown.902.clip.0]
            length = 98
            """);
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Mahosuku,
            ["data.layered", "start.written", "animation.filled"], """
            local t = game.table
            maid.log.info(table.concat({ e.event, t("combatant_routines")[3], t("routine_actions")[21][0], t("item_names")[25],
                          t("levels")[0], t("item_counts")[1], t("item_counts")[6], t("clip_lengths")[0] }, " "))
            """)], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] Events(string[] log) => [.. log.Where(text => text.StartsWith("mahosuku.", StringComparison.Ordinal))];
        Assert.Equal(["mahosuku.data.layered 21 23 [MOD] drop 0 0 0 0", "mahosuku.start.written 21 23 [MOD] drop 6 1 1 0"],
                     Events(RunInstalled(Mahosuku, session, linked, scripts, "SYSTEM3.BIN")));
        session.Globals[LayoutAddress(Mahosuku, "battle_animation")] = 901;
        Assert.Equal(["mahosuku.animation.filled 21 23 [MOD] drop 6 1 1 99"],
                     Events(RunInstalled(Mahosuku, session, linked, scripts, "BTANINIT.BIN")));
        session.Globals[LayoutAddress(Mahosuku, "battle_animation")] = 902;
        Assert.Equal(["mahosuku.animation.filled 21 23 [MOD] drop 6 1 1 98"],
                     Events(RunInstalled(Mahosuku, session, linked, scripts, "BTANINIT.BIN")));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasusHelpersChangeWhatFloraHasAsTheGameDoes()
    {
        // SETSTAR ends at once, and its end is an event, so a handler there can call the helpers once the tables stand.
        // フローラ begins with one ガブキチ召喚, which she can have one of, like each accessory, and level 3 in each colour.
        var (linkBase, scripts) = InstallBase(Mahosuku);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Mahosuku, ["stars.counted"], """
            local t = game.table
            local held, levels, stars, most = t("item_counts"), t("levels"), t("battle_stars"), t("battle_max_stars")
            maid.log.info("items " .. game.give_item(1) .. " " .. game.give_item(7, 9) .. " " .. game.give_item(7) .. " " .. held[7] .. " " ..
                          t("item_seen")[7] .. " " .. game.give_item(7, -4) .. " " .. held[7] .. " " .. game.give_item(25, 3) .. " " .. held[25])
            game.give_item(17, 2)
            game.g.accessory = 17
            maid.log.info("accessory " .. held[17] .. " " .. game.give_item(17, -5) .. " " .. held[17] .. " " .. game.g.accessory)
            maid.log.info("levels " .. game.raise_level(0) .. " " .. game.raise_level(1, 19) .. " " .. game.raise_level(2, -19) .. " " .. levels[1])
            maid.log.info("affection " .. game.raise_affection(4) .. " " .. game.raise_affection(4, 40) .. " " .. game.raise_affection(4, -100))
            stars[1][0], stars[1][1], most[1][0], most[1][1] = 2, 5, 5, 4
            maid.log.info("stars " .. game.restore_stars(1, 0, 2) .. " " .. game.restore_stars(1, 0, 9) .. " " .. stars[1][0] .. " " ..
                          game.restore_stars(1, 1, 1) .. " " .. stars[1][1])
            maid.log.info("refused " .. tostring(pcall(game.give_item, 100)) .. " " .. tostring(pcall(game.raise_level, 3)) .. " " ..
                          tostring(pcall(game.raise_affection, 1)) .. " " .. tostring(pcall(game.restore_stars, 2, 0, 1)) .. " " ..
                          tostring(pcall(game.restore_stars, 0, 0, 0)))
            """, "accessory", "battle_stars", "battle_max_stars"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Mahosuku, session, linked, scripts, "SYSTEM3.BIN");                // the tables and a new game's values
        string[] log = RunInstalled(Mahosuku, session, linked, scripts, "SETSTAR.BIN");
        Assert.Contains("items 0 9 0 9 1 4 5 3 3", log);
        Assert.Contains("accessory 1 1 0 0", log);
        Assert.Contains("levels 4 20 1 20", log);
        Assert.Contains("affection 5 45 0", log);
        Assert.Contains("stars 2 1 5 0 5", log);
        Assert.Contains("refused false false false false false", log.Select(text => string.Join(' ', text.Split(' ').Where(word => word is "refused" or "true" or "false"))));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasusExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The three base mod examples on the install, the fragments of TITLE and BTL included: the new enemy, its routine
        // and its item have their records at the boot, and SETENP has フローラ meet it where the story names 猛悪なる牙. The
        // rest is played by tools/drive/scenarios/port/mahosuku-base-events.steps.
        var (linkBase, scripts) = InstallBase(Mahosuku);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.mahosuku-test-start", "example.mahosuku-new-enemy", "example.mahosuku-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Mahosuku, session, linked, scripts, "SYSTEM3.BIN");
        Assert.Equal(["mahosuku.data.layered", "mahosuku.item.added item=1 count=1 held=1", "mahosuku.start.written"],
                     boot.Where(text => text.StartsWith("mahosuku.", StringComparison.Ordinal)));
        Assert.Equal("月影の牙", session.GlobalStrings[LayoutAddress(Mahosuku, "combatant_names") + 22]);
        Assert.Equal("月の雫", session.GlobalStrings[LayoutAddress(Mahosuku, "item_names") + 25]);
        session.Globals[LayoutAddress(Mahosuku, "battle_enemy")] = 3;
        RunInstalled(Mahosuku, session, linked, scripts, "SETENP.BIN");
        Assert.Equal((22, 2, 8), (session.Globals[LayoutAddress(Mahosuku, "battle_combatants") + 1],
                                  session.Globals[LayoutAddress(Mahosuku, "battle_stars") + 3],
                                  session.Globals[LayoutAddress(Mahosuku, "battle_stars") + 5]));
    }

    // ------------------------------------------------------------------------------------------------ めいどいんばに～

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "maidinbunny")]
    public void MaidInBunnysBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, _) = InstallBase(MaidInBunny);
        string[] events = ["game.started", "game.loaded", "room.ready", "entrance.taken", "object.beaten", "field.frame"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(MaidInBunny, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x2c1], Offsets(linked, "INIT2"));
        Assert.Equal([0x495], Offsets(linked, "TITLE"));
        Assert.Equal([0x126], Offsets(linked, "CHECKEN"));
        Assert.Equal([0x0], Offsets(linked, "FIELDEVS"));
        Assert.Equal([0x4e7, 0x85f], Offsets(linked, "FIELD"));

        GameEvent entrance = linked.Lua.Stack.Event("maidinbunny.entrance.taken")!;
        Assert.Equal(["room", "x", "y"], entrance.Fields.Select(field => field.Name));
        var x = Assert.IsType<FieldLocation.Element>(entrance.Field("x")!.Location);
        Assert.Equal(("object_x", 0x2d5), (x.Table.Name, x.Table.Address));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x4ca, "object_count"),
                     linked.Lua.Stack.Event("maidinbunny.room.ready")!.Field("objects")!.Location);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "maidinbunny")]
    public void MaidInBunnysHelpersGiveWhatElenaCanCarry()
    {
        // room.ready is raised in CHECKEN, which every way into a room runs. The bag holds 4, 8 or 16 bombs by its level, and
        // the bucket 10, 20 or 50 rags; without a bucket Elena has none (docs/maidinbunny-data-tables.md, "Items").
        var (linkBase, scripts) = InstallBase(MaidInBunny);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(MaidInBunny, ["room.ready"], """
            local g = game
            maid.log.info(table.concat({ g.give_item(10, 3), g.give_item(10, 3), g.give_item(11, 5), g.give_item(15, 2),
                                         g.give_item(11, 30), g.give_item(5), g.give_item(5), g.heal(1), g.heal(9) }, " "))
            maid.log.info(tostring(pcall(g.give_item, 29)) .. " " .. tostring(pcall(g.heal, 0)))
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        var session = new GameSession();
        int items = LayoutAddress(MaidInBunny, "item_levels"), points = LayoutAddress(MaidInBunny, "object_hit_points");
        session.Globals[items + 10] = session.Globals[items + 11] = -1;        // INIT2's: neither a bomb nor a rag
        session.Globals[points] = 2;
        session.Globals[LayoutAddress(MaidInBunny, "max_hit_points")] = 6;
        session.RunScene(scripts.RequireByName("CHECKEN.BIN"), MaidInBunny.Table, new HeadlessWaits(), provider: scripts,
                         build: MaidInBunny.Build, scripting: scripting);
        Assert.Equal(["3 4 0 2 20 1 1 3 6", "false false"],
                     scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..]));
        Assert.Equal((4L, 20L, 6L), (session.Globals[items + 10], session.Globals[items + 11], session.Globals[points]));
    }

    // ---------------------------------------------------------------------------------------------------- 蒼海の皇女たち

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukai")]
    public void SoukaisBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, _) = InstallBase(Soukai);
        string[] events = ["data.layered", "game.started", "story.searched", "scene.entered", "patrol.begun", "patrol.ended",
                           "choice.answered", "battle.step_begun", "battle.branch_chosen", "battle.effects_applied",
                           "battle.command_given"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Soukai, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x75], Offsets(linked, "INIT2"));
        Assert.Equal([0x8], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x44bf], Offsets(linked, "SCJUMP"));
        Assert.Equal([0x2b5, 0x7c2], Offsets(linked, "SYSTEM4").Order());
        Assert.Equal([0x0, 0x5d, 0x2a0], Offsets(linked, "PATROL").Order());
        Assert.Equal([0x10a5], Offsets(linked, "BUNKI"));
        Assert.Equal([0x0], Offsets(linked, "BTL"));
        Assert.Equal([0x5e2ad], Offsets(linked, "BTJUMP"));
        Assert.Equal([0x64c], Offsets(linked, "BBUNKI"));

        string[] Writable(string name) => [.. linked.Lua.Stack.Event($"soukai.{name}")!.Fields.Where(field => field.Writable)
                                                    .Select(field => field.Name)];
        Assert.Equal(["scene"], Writable("story.searched"));
        Assert.Equal(["rounds"], Writable("patrol.begun"));
        Assert.Equal(["result"], Writable("choice.answered"));
        Assert.Equal(["turn", "success", "alert", "depth", "range", "damage"], Writable("battle.effects_applied"));
        Assert.Equal(["command", "elapsed"], Writable("battle.command_given"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukai")]
    public void SoukaisHelpersChangeTheStoryAsTheGameDoes()
    {
        // GAMESTART finds scene 100 and ends, and its end is an event. A handler shows another scene in its place, then begins a
        // battle, whose first step BTL judges: battle 110's own first branch, scene 1200.
        var (linkBase, scripts) = InstallBase(Soukai);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Soukai, ["game.started", "battle.branch_chosen"], """
            local g = game.g
            if e.event == "soukai.battle.branch_chosen" then
                maid.log.info("branch " .. e.battle .. " " .. e.step .. " " .. e.mode .. " " .. e.scene)
                return
            end
            maid.log.info("first " .. e.scene .. " " .. g.system_mode .. " " .. tostring(g.scene_script_id == game.table("scene_scripts")[100]))
            game.play_scene(101)
            maid.log.info("scene " .. g.scene_id .. " " .. g.scene_place .. " " .. tostring(g.scene_script_id == game.table("scene_scripts")[101]))
            maid.log.info("affection " .. game.raise_affection("stia", 5) .. " " .. game.raise_affection("stia", 99) .. " " ..
                          game.raise_affection("stia", -40) .. " " .. game.raise_affection("ulrike", -1))
            maid.log.info("refused " .. tostring(pcall(game.play_scene, 0)) .. " " .. tostring(pcall(game.play_scene, 999)) .. " " ..
                          tostring(pcall(game.begin_battle, 0)) .. " " .. tostring(pcall(game.raise_affection, "nobody", 1)))
            game.table("battle_flags")[501], g.battle_turn, game.table("battle_situation")[4] = 1, 7, 3
            game.begin_battle(110)
            maid.log.info("battle " .. g.system_mode .. " " .. g.battle_running .. " " .. g.battle_turn .. " " ..
                          game.table("battle_flags")[501] .. " " .. game.table("battle_situation")[4] .. " " .. g.battle_clock_speed)
            """, "battle_flags", "battle_turn", "battle_situation"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Soukai, session, linked, scripts, "INIT2.BIN");                    // the tables
        string[] log = RunInstalled(Soukai, session, linked, scripts, "GAMESTART.BIN");
        Assert.Contains("first 100 1 true", log);
        Assert.Contains("scene 101 艦長室 true", log);
        Assert.Contains("affection 5 99 59 0", log);
        Assert.Contains("refused false false false false", log.Select(text => string.Join(' ', text.Split(' ').Where(word => word is "refused" or "true" or "false"))));
        Assert.Contains("battle 4 1 0 0 0 10", log);
        log = RunInstalled(Soukai, session, linked, scripts, "BTL.BIN");
        Assert.Equal(["branch 110 10 4 101", "branch 110 11 1 1200"], log.Where(text => text.StartsWith("branch ", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukai")]
    public void SoukaisExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The base mod examples on the install, the fragment of TITLE included. The rest is played by
        // tools/drive/scenarios/port/soukai-base-events.steps.
        var (linkBase, scripts) = InstallBase(Soukai);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.soukai-debug-menu", "example.soukai-speaker-names", "example.soukai-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Soukai, session, linked, scripts, "INIT2.BIN");
        Assert.Equal(["soukai.data.layered"], boot.Where(text => text.StartsWith("soukai.", StringComparison.Ordinal)));
        Assert.Equal("[MOD] サフィーヌ", session.GlobalStrings[LayoutAddress(Soukai, "speaker_names") + 6]);
        Assert.Equal("リノ", session.GlobalStrings[LayoutAddress(Soukai, "speaker_names") + 3]);
        Assert.Equal("[MOD] Somewhere", session.GlobalStrings[LayoutAddress(Soukai, "scene_places") + 101]);
    }

    // ------------------------------------------------------------------------------------------------ 蒼海のヴァルキュリア

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukaiv")]
    public void SoukaivsBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, _) = InstallBase(Soukaiv);
        string[] events = ["data.layered", "game.started", "story.searched", "scene.entered", "choice.answered"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Soukaiv, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x56], Offsets(linked, "INIT2"));
        Assert.Equal([0x8], Offsets(linked, "GAMESTART"));
        Assert.Equal([0x1106], Offsets(linked, "SCJUMP"));
        Assert.Equal([0x2a7], Offsets(linked, "SYSTEM4"));
        Assert.Equal([0x10cb], Offsets(linked, "BUNKI"));
        Assert.Equal(["result"], linked.Lua.Stack.Event("soukaiv.choice.answered")!.Fields.Where(field => field.Writable).Select(field => field.Name));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukaiv")]
    public void SoukaivsHelpersChangeTheStoryAsTheGameDoes()
    {
        // GAMESTART finds scene 0 and ends, and its end is an event. A handler shows another scene in its place. Marked as
        // shown, the scenes up to 1 lead SCJUMP on to 100.
        var (linkBase, scripts) = InstallBase(Soukaiv);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Soukaiv, ["game.started", "story.searched"], """
            local g = game.g
            if e.event == "soukaiv.story.searched" then
                maid.log.info("found " .. e.scene .. " " .. tostring(e.script == game.table("scene_scripts")[e.scene]))
                return
            end
            game.play_scene(1)
            maid.log.info("scene " .. g.scene_id .. " " .. g.system_mode .. " " .. g.scene_place .. " " .. tostring(g.scene_script_id == game.table("scene_scripts")[1]))
            maid.log.info("weight " .. game.lean_to_mission(2) .. " " .. game.lean_to_mission(-3))
            for name, call in pairs { missing = { game.play_scene, 700 }, below = { game.play_scene, -1 }, half = { game.lean_to_mission, 0.5 } } do
                maid.log.info("refused " .. name .. " " .. tostring((pcall(call[1], call[2]))))
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        RunInstalled(Soukaiv, session, linked, scripts, "INIT2.BIN");                   // the tables
        string[] log = RunInstalled(Soukaiv, session, linked, scripts, "GAMESTART.BIN");
        Assert.Contains("found 0 true", log);
        Assert.Contains("scene 1 1 哨区３３ true", log);
        Assert.Contains("weight 2 -1", log);
        Assert.Contains("refused missing false", log);
        Assert.Contains("refused below false", log);
        Assert.Contains("refused half false", log);
        int flags = LayoutAddress(Soukaiv, "story_flags");
        session.Globals[flags] = session.Globals[flags + 1] = 1;
        Assert.Contains("found 100 true", RunInstalled(Soukaiv, session, linked, scripts, "SCJUMP.BIN"));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "soukaiv")]
    public void SoukaivsExamplesLinkTogetherAndChangeTheirRecords()
    {
        // The rest is played by tools/drive/scenarios/port/soukaiv-base-events.steps.
        var (linkBase, scripts) = InstallBase(Soukaiv);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [.. new[] { "example.soukaiv-names", "example.soukaiv-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [.. mods, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        string[] boot = RunInstalled(Soukaiv, session, linked, scripts, "INIT2.BIN");
        Assert.Equal(["soukaiv.data.layered"], boot.Where(text => text.StartsWith("soukaiv.", StringComparison.Ordinal)));
        Assert.Equal("[MOD] ルツィア", session.GlobalStrings[LayoutAddress(Soukaiv, "speaker_names") + 1]);
        Assert.Equal("ヴィーデ", session.GlobalStrings[LayoutAddress(Soukaiv, "speaker_names") + 5]);
        Assert.Equal("[MOD] Somewhere", session.GlobalStrings[LayoutAddress(Soukaiv, "scene_places") + 1]);
    }

    // ------------------------------------------------------------------------------------------------------ 魔導巧殻

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "koukaku")]
    public void KoukakusBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Koukaku);
        string[] events = ["data.layered", "data.ready", "battlefield.loaded", "turn.week_ends", "experience.award"];
        // Item 34, 配合大全　特集, is one only $1$ITINIT writes, which the append's AUTORUN runs after the base tables.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Koukaku, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"item_names\")[34]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x33b, 0x3ee], Offsets(linked, "INIT2"));
        // The six walkers of the MPINIT chain, each after its walk's loop.
        Assert.Equal([0x843], Offsets(linked, "FIELD"));
        Assert.Equal([0x182], Offsets(linked, "REIGN"));
        Assert.Equal([0x62], Offsets(linked, "PALACE"));
        Assert.Equal([0xe1], Offsets(linked, "CHECKREG"));
        Assert.Equal([0x1d0], Offsets(linked, "OCCUPY"));
        Assert.Equal([0xd7], Offsets(linked, "DELCN"));
        Assert.Equal([0x248f], Offsets(linked, "ALLMAP"));
        Assert.Equal([0xbb6], Offsets(linked, "RESULT"));

        GameEvent battlefield = linked.Lua.Stack.Event("koukaku.battlefield.loaded")!;
        Assert.Equal(6, battlefield.Points.Count);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x8f01e2, "battlefield_map_id"), battlefield.Field("map")!.Location);
        Assert.Equal(["week", "player"], linked.Lua.Stack.Event("koukaku.turn.week_ends")!.Fields.Select(field => field.Name));
        // The award's amount is the add's third operand, the battle's count for the character; the character is
        // RESULT's local.
        GameEvent award = linked.Lua.Stack.Event("koukaku.experience.award")!;
        Assert.Equal(["amount", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Operand(2), award.Field("amount")!.Location);
        Assert.Equal(new FieldLocation.Local(CellKind.Integer, 0x275), award.Field("character")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal("character_levels", level.Table.Name);

        // At boot each data event comes once, after the append's AUTORUN.
        var (_, log) = RunInit2(Koukaku, linked, scripts);
        Assert.Equal(["koukaku.data.layered 配合大全　特集", "koukaku.data.ready 配合大全　特集"],
                     log.Where(text => text.StartsWith("koukaku.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "koukaku")]
    public void KoukakusBattlefieldPartIsWrittenAfterTheMapsLoaders()
    {
        // A data file's battlefield part. PALACE loads map 1 as it starts (PALACE@0x25..0x5f) and copies its size; its
        // menu then waits, and the run stops at the step budget. The edit holds only if it comes after MPINIT has
        // written the map.
        var (linkBase, scripts) = InstallBase(Koukaku);
        ModPackage file = DataFile(Koukaku, "[battlefield.1.cell.21]\nland = 5\n");
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(Koukaku, ["battlefield.loaded"],
            "maid.log.info(e.event .. \" \" .. e.map)")], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        void Run(string name, int maxSteps)
        {
            using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
            {
                Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
            });
            session.RunScene(scripts.RequireByName(name), Koukaku.Table, new HeadlessWaits(), new VmOptions(MaxSteps: maxSteps),
                             provider: scripts, build: Koukaku.Build, scripting: scripting);
            Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
            log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                            .Where(text => text.StartsWith("koukaku.", StringComparison.Ordinal)));
        }

        Run("INIT2.BIN", 5_000_000);
        int land = LayoutAddress(Koukaku, "battlefield_map_land");
        Run("PALACE.BIN", 200_000);
        Assert.Equal(1, session.Globals[0x8f01e2]);                  // battlefield_map_id
        Assert.Equal(5, session.Globals[land + 21]);                 // battlefield_map_land[21]: row 1, column 1
        Assert.Equal(1, session.Globals[land + 22]);                 // MPINIT's own, unchanged: map 1 is all land 1
        // PALACE's menu loop may load the map again; every load is map 1's.
        Assert.NotEmpty(log);
        Assert.All(log, text => Assert.Equal("koukaku.battlefield.loaded 1", text));
    }

    /// <summary>The address of <paramref name="name"/> in the game's base mod layout.</summary>
    private static int LayoutAddress(InstalledGame game, string name)
    {
        using ModPackage shipped = ShippedPackages.Open($"{game.Id}-base")!;
        Assert.True(shipped.BaseLayout!.TryGet(name, out LayoutGlobal global));
        return global.Address;
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "koukaku")]
    public void KoukakusHelpersRunTheGamesAddItemAndAddPartAndPutTheirCellsBack()
    {
        // Item 101, 転移の石, sells for 80: two gifts of 600 keep 999 and sell the other 201 into the nation's money,
        // and taking 999 leaves none. Item 34, 配合大全　特集, is a key item (kind 1): ADDITEM sets its story flag, 9001 +
        // 34. Part 101, 頭具フェイド, stocks to 999. A bare INIT2 leaves nation_player 0, so the items go to nation 0.
        var (linkBase, scripts) = InstallBase(Koukaku);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Koukaku, ["data.ready"], """
            local names = { "current_item", "item_count_change", "nation_arg_id", "current_part", "part_count_change" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_item(101, 600), game.give_item(101, 600)
            local taken = game.give_item(101, -999)
            local parts = game.give_part(101, 600) .. " " .. game.give_part(101, 600)
            maid.log.info("counts " .. first .. " " .. second .. " " .. taken .. " key " .. game.give_item(34)
                          .. " parts " .. parts)
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Koukaku, linked, scripts);
        Assert.Contains("counts 600 999 0 key 1 parts 600 999", log);
        int funds = LayoutAddress(Koukaku, "nation_funds");
        Assert.Equal(201 * 80, session.Globals[funds]);                // nation_funds[0]: the excess, sold
        Assert.Equal(1, session.Globals[0x1a0fea + 101]);              // item_obtained_flags: the item is marked obtained
        Assert.Equal(1, session.Globals[0xc71 + 9000 + 34]);           // story flag 9001 + 34
        Assert.Equal(1, session.Globals[0x1a17ba + 101]);              // part_obtained_flags
    }

    // ------------------------------------------------------------------------------------------------- 天秤のLa DEA。

    private static readonly InstalledGame LaDea =
        new("ladea", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4445"), EngineBuilds.Age445D);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "ladea")]
    public void LaDeasBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(LaDea);
        string[] events = ["data.layered", "data.ready", "floor.loaded", "town.place_loaded", "experience.award"];
        // Item 31, 魂浄の宝珠, is one only $2$ITINIT writes, which the second append's AUTORUN runs after the first's.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(LaDea, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"item_names\")[31]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x23e, 0x34b], Offsets(linked, "INIT2"));
        // After the walks of the FLINIT and ORINIT chains, and at the add every experience award goes through.
        Assert.Equal([0x3b4], Offsets(linked, "FIELD"));
        Assert.Equal([0xd2], Offsets(linked, "SETORNDATA"));
        Assert.Equal([0x96], Offsets(linked, "ADDEXP"));

        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xb8463, "current_floor_id"),
                     linked.Lua.Stack.Event("ladea.floor.loaded")!.Field("floor")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x4d590, "town_current_place_id"),
                     linked.Lua.Stack.Event("ladea.town.place_loaded")!.Field("place")!.Location);
        // The award's amount is the add's third operand, the work cell the caller set; the character is ADDEXP's
        // argument cell.
        GameEvent award = linked.Lua.Stack.Event("ladea.experience.award")!;
        Assert.Equal(["amount", "character", "level"], award.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Operand(2), award.Field("amount")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x158dd1, "character_arg_id"), award.Field("character")!.Location);
        var level = Assert.IsType<FieldLocation.Element>(award.Field("level")!.Location);
        Assert.Equal("character_levels", level.Table.Name);

        // At boot each data event comes once, after both appends' AUTORUNs.
        var (_, log) = RunInit2(LaDea, linked, scripts);
        Assert.Equal(["ladea.data.layered 魂浄の宝珠", "ladea.data.ready 魂浄の宝珠"],
                     log.Where(text => text.StartsWith("ladea.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "ladea")]
    public void LaDeasBootAndPlacePartsAreWrittenAfterTheirLoaders()
    {
        // A data file with a boot part and a town place's part. INIT2 builds the tables, then SETORNDATA builds place 1,
        // whose first spot ORINIT puts at x 5, y 10 (ORINIT@0x22, @0x27). The place edit holds only if it comes after
        // ORINIT has written the spot, since SETORNDATA zeroes the spots first.
        var (linkBase, scripts) = InstallBase(LaDea);
        ModPackage file = DataFile(LaDea, "[item.201]\nhp_change = 77\n\n[place.1.spot.1]\nx = 7\n");
        ModLinkResult linked = ModLinker.Link(linkBase, [file, .. Subscriber(LaDea, ["town.place_loaded"],
            "maid.log.info(e.event .. \" \" .. e.place)")], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        void Run(string name)
        {
            using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
            {
                Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
            });
            SceneResult result = session.RunScene(scripts.RequireByName(name), LaDea.Table, new HeadlessWaits(),
                                                  provider: scripts, build: LaDea.Build, scripting: scripting);
            Assert.True(result.Halt is null or "exit" or "end", result.Halt);
            Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
            log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                            .Where(text => text.StartsWith("ladea.", StringComparison.Ordinal)));
        }

        Run("INIT2.BIN");
        Assert.Equal(77, session.Globals[LayoutAddress(LaDea, "item_hp_changes") + 201]);
        session.Globals[0x4d590] = 1;                                   // town_current_place_id
        Run("SETORNDATA.BIN");
        Assert.Equal(7, session.Globals[LayoutAddress(LaDea, "town_spot_x") + 1]);
        Assert.Equal(10, session.Globals[LayoutAddress(LaDea, "town_spot_y") + 1]);   // ORINIT's own, unchanged
        Assert.Equal(["ladea.town.place_loaded 1"], log);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "ladea")]
    public void LaDeasHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 201, 治癒の水・小, stocks to 999. Item 3, 昇降機の鍵, is a key item (kind 1): ADDITEM sets its story flag,
        // 9001 + 3. Stone 1001, 睡魔の喚石, comes once: of a first gift of 3 ADDITEM keeps one and adds two of its
        // crystal, 611, and a second gift comes as the crystal.
        var (linkBase, scripts) = InstallBase(LaDea);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(LaDea, ["data.ready"], """
            local names = { "current_item", "item_count_change" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_item(201, 600), game.give_item(201, 600)
            local taken = game.give_item(201, -999)
            local stone, added = game.give_item(1001, 3)
            local again, crystal = game.give_item(1001)
            maid.log.info("counts " .. first .. " " .. second .. " " .. taken .. " key " .. game.give_item(3)
                          .. " stone " .. stone .. " " .. added .. " again " .. again .. " " .. crystal)
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(LaDea, linked, scripts);
        Assert.Contains("counts 600 999 0 key 1 stone 1 611 again 1 611", log);
        int counts = LayoutAddress(LaDea, "item_counts");
        Assert.Equal(3, session.Globals[counts + 611]);                 // the crystals: two from the first gift, one from the second
        Assert.Equal(1, session.Globals[0x1134a + 201]);                // item_obtained_flags: the item is marked obtained
        Assert.Equal(1, session.Globals[0xee7 + 9000 + 3]);             // story flag 9001 + 3
    }

    // ----------------------------------------------------------------------------------------------- 神のラプソディ

    private static readonly InstalledGame Rhapsody =
        new("rhapsody", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4446"), EngineBuilds.Age446E);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "rhapsody")]
    public void RhapsodysBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Rhapsody);
        string[] events = ["data.layered", "data.ready", "stage.loaded", "stage.close"];
        // Skill 421, 戦妃の柄杓, is one only $1$SKINIT writes, which the append's AUTORUN runs after the base tables.
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Rhapsody, events,
            "maid.log.info(e.event .. \" \" .. tostring(game.table(\"skill_names\")[421]))"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points, and the `ret` after INIT2's walk of the map chains on a load under a scene.
        Assert.Equal([0x26e, 0x394, 0x46d], Offsets(linked, "INIT2"));
        // The `ret`s after FIELD's and BRIEF's walks, and RESULT before CHECKCONTRACT.
        Assert.Equal([0x15922], Offsets(linked, "FIELD"));
        Assert.Equal([0xd92], Offsets(linked, "BRIEF"));
        Assert.Equal([0x4b4], Offsets(linked, "RESULT"));

        GameEvent loaded = linked.Lua.Stack.Event("rhapsody.stage.loaded")!;
        Assert.Equal(["stage", "map", "deployment"], loaded.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x5efc, "current_stage"), loaded.Field("stage")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x66fd, "field_map"), loaded.Field("map")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xb24c3, "deployment_set"), loaded.Field("deployment")!.Location);
        GameEvent close = linked.Lua.Stack.Event("rhapsody.stage.close")!;
        Assert.Equal(["stage", "result", "turn"], close.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x96942, "battle_result"), close.Field("result")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x96943, "battle_turn"), close.Field("turn")!.Location);

        // At boot each data event comes once, after the append's AUTORUN; a boot outside a scene walks no map chain.
        var (_, log) = RunInit2(Rhapsody, linked, scripts);
        Assert.Equal(["rhapsody.data.layered 戦妃の柄杓", "rhapsody.data.ready 戦妃の柄杓"],
                     log.Where(text => text.StartsWith("rhapsody.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "rhapsody")]
    public void RhapsodysBootAndStagePartsAreWrittenAfterTheirLoaders()
    {
        // INIT2 as a load inside a scene over stage 11 runs it: scene_over_map and G[0x66fc] set, the stage's map 11 and
        // deployment set 1 saved. INIT2 then walks the MPINIT and USINIT chains for them after the boot's layers
        // (INIT2@0x2d5..0x2e3). A first run with no data file gives MPINIT's own cells; the stage part holds only if it
        // comes after MPINIT, which writes each cell of the map's rectangle.
        var (linkBase, scripts) = InstallBase(Rhapsody);
        int lands = LayoutAddress(Rhapsody, "battle_map_lands"), textures = LayoutAddress(Rhapsody, "battle_map_tile_textures");
        int costs = LayoutAddress(Rhapsody, "skill_costs");
        const int cell = 22 * 2 + 2;                                    // row 2, column 2: land 21, texture 400 in MPINIT

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
            {
                Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
            });
            var session = new GameSession();
            session.Globals[0x46d7] = 1;                                // scene_over_map
            session.Globals[0x66fc] = 1;                                // on the stage
            session.Globals[0x5efc] = 11;                               // current_stage
            session.Globals[0x66fd] = 11;                               // field_map
            session.Globals[0xb24c3] = 1;                               // deployment_set
            SceneResult result = session.RunScene(scripts.RequireByName("INIT2.BIN"), Rhapsody.Table, new HeadlessWaits(),
                                                  provider: scripts, build: Rhapsody.Build, scripting: scripting);
            Assert.True(result.Halt is null or "exit" or "end", result.Halt);
            Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
            log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                            .Where(text => text.StartsWith("rhapsody.", StringComparison.Ordinal)));
            return session;
        }

        GameSession control = Run(Subscriber(Rhapsody, ["stage.loaded"], "maid.log.info(e.event .. \" \" .. e.stage)"), []);
        // A cell the game never wrote reads 0.
        long land = control.Globals.GetValueOrDefault(lands + cell), texture = control.Globals.GetValueOrDefault(textures + cell),
             cost = control.Globals.GetValueOrDefault(costs + 421);
        Assert.NotEqual(0, texture);                                    // MPINIT wrote the cell

        List<string> log = [];
        ModPackage file = DataFile(Rhapsody, $"[skill.421]\ncost = {cost + 1}\n\n[battle.11.cell.{cell}]\nland = {land + 1}\n");
        GameSession edited = Run([file, .. Subscriber(Rhapsody, ["stage.loaded"], "maid.log.info(e.event .. \" \" .. e.stage)")], log);
        Assert.Equal(cost + 1, edited.Globals[costs + 421]);
        Assert.Equal(land + 1, edited.Globals[lands + cell]);
        Assert.Equal(texture, edited.Globals[textures + cell]);          // MPINIT's own, unchanged
        Assert.Equal(["rhapsody.stage.loaded 11"], log);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "rhapsody")]
    public void RhapsodysHelperRunsTheGamesAddMedalAndPutsItsCellsBack()
    {
        // Skill 901, 薙ぎ払い, stocks to 99. Skill 421, 戦妃の柄杓, is held once (skill_unique_flags). Skill 2201,
        // 成長期ニック召喚, names character 5, ニック, whose link (character_link_kinds 1, to character 1) makes ADDMEDAL
        // have him join, at the higher of his base level, 3, and character 1's, 0 at boot.
        var (linkBase, scripts) = InstallBase(Rhapsody);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Rhapsody, ["data.ready"], """
            local names = { "current_skill", "skill_count_change" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_skill(901, 60), game.give_skill(901, 60)
            local unique = game.give_skill(421, 3)
            maid.log.info("stocks " .. first .. " " .. second .. " unique " .. unique .. " summon " .. game.give_skill(2201))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Rhapsody, linked, scripts);
        Assert.Contains("stocks 60 99 unique 1 summon 1", log);
        Assert.Equal(1, session.Globals[LayoutAddress(Rhapsody, "skill_obtained_flags") + 901]);
        Assert.Equal(1, session.Globals[LayoutAddress(Rhapsody, "skill_book_entries") + 901]);
        Assert.Equal(0x10003, session.Globals[LayoutAddress(Rhapsody, "character_flags") + 5] & 0x30007);   // joined, in the party
        Assert.Equal(3, session.Globals[LayoutAddress(Rhapsody, "character_levels") + 5]);
        Assert.Equal(1, session.Globals[LayoutAddress(Rhapsody, "character_recruited_flags") + 5]);
    }

    // ----------------------------------------------------------------------------------------------- 珊海王の円環

    private static readonly InstalledGame Sankai =
        new("sankai", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4448"), EngineBuilds.Age448I);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "sankai")]
    public void SankaisBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Sankai);
        string[] events = ["data.layered", "data.ready", "world.loaded", "field.loaded", "battle.close", "experience.award"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Sankai, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points; the `ret`s after SETWORLD's two walks of the world's chains, a new world's and a load's.
        Assert.Equal([0x2a2, 0x326], Offsets(linked, "INIT2"));
        Assert.Equal([0x4e5, 0x563], Offsets(linked, "SETWORLD"));
        // The other walks of a world chain: the sea map's prompt for another world, and two debug screens'.
        Assert.Equal([0x153], Offsets(linked, "DEBUGMAP"));
        Assert.Equal([0x7a], Offsets(linked, "DEBUGFIELD"));
        // After the field chains' walks: the battle's, the briefing's, and the sea map's (with its world prompt's).
        Assert.Equal([0x72e], Offsets(linked, "FIELD"));
        Assert.Equal([0x1e79], Offsets(linked, "BRIEF"));
        Assert.Equal([0x12ff0, 0x16d9f], Offsets(linked, "MAP").Order());
        // AFTERMATH as it starts, and before it adds a unit's experience.
        Assert.Equal([0x0, 0x9a], Offsets(linked, "AFTERMATH"));

        GameEvent world = linked.Lua.Stack.Event("sankai.world.loaded")!;
        Assert.Equal(["world"], world.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x107f7, "current_world"), world.Field("world")!.Location);
        GameEvent field = linked.Lua.Stack.Event("sankai.field.loaded")!;
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x10805, "field_id"), Assert.Single(field.Fields).Location);
        GameEvent close = linked.Lua.Stack.Event("sankai.battle.close")!;
        Assert.Equal(["winner", "mode", "field", "first_force", "second_force"], close.Fields.Select(item => item.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x346160, "battle_winner"), close.Field("winner")!.Location);
        Assert.Equal(["amount", "legion", "slot", "class", "level", "experience"],
                     linked.Lua.Stack.Event("sankai.experience.award")!.Fields.Select(item => item.Name));

        // At a fresh boot each data event comes once, and no world is built: current_world is 0 when INIT2 calls SETWORLD.
        var (_, log) = RunInit2(Sankai, linked, scripts);
        Assert.Equal(["sankai.data.layered", "sankai.data.ready"],
                     log.Where(text => text.StartsWith("sankai.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "sankai")]
    public void SankaisWorldPartIsWrittenAfterTheWorldsLoadersOnALoad()
    {
        // INIT2 as a load of a save made in world 1: current_world is the save's, so INIT2's SETWORLD (mode 1) clears the
        // world's arrays and walks the WRINIT, ZOINIT and MOINIT chains for it (SETWORLD@0x4e6..0x563). A first run with
        // no data file gives the loaders' own cells; the world part holds only if it comes after them. world_map is a
        // table of one record whose globals are the record itself: a scalar name and a row of tiles.
        var (linkBase, scripts) = InstallBase(Sankai);
        int zones = LayoutAddress(Sankai, "zone_names"), name = LayoutAddress(Sankai, "world_map_name");
        int tiles = LayoutAddress(Sankai, "world_map_tiles");

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
            {
                Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
            });
            var session = new GameSession();
            session.Globals[0x107f7] = 1;                               // current_world
            SceneResult result = session.RunScene(scripts.RequireByName("INIT2.BIN"), Sankai.Table, new HeadlessWaits(),
                                                  provider: scripts, build: Sankai.Build, scripting: scripting);
            Assert.True(result.Halt is null or "exit" or "end", result.Halt);
            Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
            log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                            .Where(text => text.StartsWith("sankai.", StringComparison.Ordinal)));
            return session;
        }

        string[] events = ["data.layered", "data.ready", "world.loaded"];
        const string body = "maid.log.info(e.event .. (e.event == \"sankai.world.loaded\" and \" \" .. e.world or \"\"))";
        GameSession control = Run(Subscriber(Sankai, events, body), []);
        Assert.Equal("水の谷３", control.GlobalStrings[zones + 75]);       // ZOINIT wrote the zone's name
        string world = control.GlobalStrings[name];
        Assert.NotEmpty(world);                                         // WRINIT wrote the world's
        long first = control.Globals.GetValueOrDefault(tiles), second = control.Globals.GetValueOrDefault(tiles + 1);

        List<string> log = [];
        ModPackage file = DataFile(Sankai, "[world.1.zone.75]\nname = \"[MOD] zone\"\n\n[world.1.world_map.0]\n"
                                           + $"name = \"[MOD] world\"\n\n[world.1.world_map.0.tiles]\n1 = {second + 1}\n");
        GameSession edited = Run([file, .. Subscriber(Sankai, events, body)], log);
        Assert.Equal(["sankai.data.layered", "sankai.world.loaded 1", "sankai.data.ready"], log);
        Assert.Equal("[MOD] zone", edited.GlobalStrings[zones + 75]);
        Assert.Equal("[MOD] world", edited.GlobalStrings[name]);
        Assert.Equal(second + 1, edited.Globals[tiles + 1]);
        Assert.Equal(first, edited.Globals.GetValueOrDefault(tiles));   // WRINIT's own, unchanged
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "sankai")]
    public void SankaisHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 101, 水神の鉾, is equipment (kind 2): two gifts of 600 keep 999. Item 1, a ring, is held by one force:
        // giving it to force 3 takes it from force 2, and each force's ring count follows. Item 1001, a material (kind 5),
        // adds twice its yields to the force's resources and stocks nothing. No force is in play at boot, so no flag is set.
        var (linkBase, scripts) = InstallBase(Sankai);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Sankai, ["data.ready"], """
            local names = { "item_in_work", "item_count_in_work", "item_force_in_work" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local first, second = game.give_item(101, 600, 1), game.give_item(101, 600, 1)
            local ring, again = game.give_item(1, 1, 2), game.give_item(1, 1, 3)
            maid.log.info("stocks " .. first .. " " .. second .. " ring " .. ring .. " " .. again
                          .. " material " .. game.give_item(1001, 2, 1))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Sankai, linked, scripts);
        Assert.Contains("stocks 600 999 ring 1 1 material 0", log);
        int stocks = LayoutAddress(Sankai, "force_item_stocks"), rings = LayoutAddress(Sankai, "force_ring_counts");
        Assert.Equal(0, session.Globals.GetValueOrDefault(stocks + 2 * 1000 + 1));   // force 2 lost the ring
        Assert.Equal(1, session.Globals[stocks + 3 * 1000 + 1]);
        Assert.Equal(0, session.Globals.GetValueOrDefault(rings + 2));
        Assert.Equal(1, session.Globals[rings + 3]);
        int yields = LayoutAddress(Sankai, "item_resource_yields"), resources = LayoutAddress(Sankai, "force_resources");
        long[] gained = Enumerable.Range(0, 7).Select(k => session.Globals.GetValueOrDefault(resources + 7 + k)).ToArray();
        long[] expected = Enumerable.Range(0, 7).Select(k => 2 * session.Globals.GetValueOrDefault(yields + 1001 * 7 + k)).ToArray();
        Assert.Contains(expected, value => value != 0);                 // the material yields something
        Assert.Equal(expected, gained);
    }

    // ------------------------------------------------------------------------------------- 天結いキャッスルマイスター

    private static readonly InstalledGame Amayui =
        new("amayui", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4450"), EngineBuilds.Age460B);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "amayui")]
    public void AmayuisBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Amayui);
        string[] events = ["data.layered", "data.ready", "stage.loaded", "stage.ready", "stage.round", "stage.close",
                           "shop.loaded", "drill.loaded", "experience.award"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Amayui, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points; the exits after SETSTAGE's walk of the STINIT chain and SETDRILL's of the DRINIT chain.
        Assert.Equal([0x24f, 0x2f5], Offsets(linked, "INIT2"));
        Assert.Equal([0x184], Offsets(linked, "SETSTAGE"));
        Assert.Equal([0x78], Offsets(linked, "SETDRILL"));
        // After the floor's ready, round and close handlers; after the shop's walk of the SHINIT chain; ADDEXP before it
        // applies the award.
        Assert.Equal([0xe01, 0xb776, 0x10abf], Offsets(linked, "FIELD").Order());
        Assert.Equal([0x1dc], Offsets(linked, "SHOP"));
        Assert.Equal([0xe9], Offsets(linked, "ADDEXP"));

        GameEvent close = linked.Lua.Stack.Event("amayui.stage.close")!;
        Assert.Equal(["stage", "result", "turn"], close.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xb222, "current_stage_id"), close.Field("stage")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x51004c, "stage_result"), close.Field("result")!.Location);
        Assert.Equal(["stage", "turn"], linked.Lua.Stack.Event("amayui.stage.round")!.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x6c60e9, "shop_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("amayui.shop.loaded")!.Fields).Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xf8c44, "character_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("amayui.drill.loaded")!.Fields).Location);
        GameEvent award = linked.Lua.Stack.Event("amayui.experience.award")!;
        Assert.Equal(["amount", "slot", "unit", "character", "level", "experience", "mode", "skill"],
                     award.Fields.Select(item => item.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x0, "system_mode"), award.Field("mode")!.Location);

        // At a fresh boot each data event comes once, and no stage is rebuilt: INIT2 runs SETSTAGE only on a load made
        // inside a stage.
        var (_, log) = RunInit2(Amayui, linked, scripts);
        Assert.Equal(["amayui.data.layered", "amayui.data.ready"],
                     log.Where(text => text.StartsWith("amayui.", StringComparison.Ordinal)));
    }

    /// <summary>Runs amayui's <paramref name="name"/> in <paramref name="session"/> with <paramref name="linked"/>'s Lua, up
    /// to <paramref name="maxSteps"/> steps (a menu that waits stops there), and adds its log's texts that start
    /// "amayui." to <paramref name="log"/>.</summary>
    private void RunAmayuiScene(ModLinkResult linked, Sys4ScriptProvider scripts, GameSession session, string name,
                                int maxSteps, List<string> log)
    {
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        session.RunScene(scripts.RequireByName(name), Amayui.Table, new HeadlessWaits(), new VmOptions(MaxSteps: maxSteps),
                         provider: scripts, build: Amayui.Build, scripting: scripting);
        Assert.DoesNotContain(scripting.RecentLog, line => line.Contains(" error ", StringComparison.Ordinal));
        log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                        .Where(text => text.StartsWith("amayui.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "amayui")]
    public void AmayuisStageShopAndDrillPartsAreWrittenAfterTheirLoaders()
    {
        // A data file's three scoped parts, each written after its loaders: SETSTAGE for stage 1 (the STINIT chain),
        // SHOP for shop 1 (the SHINIT chain, as SHOP starts; its menu then waits and the run stops at the step budget),
        // and SETDRILL for pupil 50 (the DRINIT chain). A first run with no data file gives the loaders' own cells.
        var (linkBase, scripts) = InstallBase(Amayui);
        int stage = LayoutAddress(Amayui, "current_stage_id"), tileX = LayoutAddress(Amayui, "stage_object_tile_x");
        int shop = LayoutAddress(Amayui, "shop_in_play"), offers = LayoutAddress(Amayui, "shop_offer_items");
        int pupil = LayoutAddress(Amayui, "character_in_play"), skills = LayoutAddress(Amayui, "drill_skills");

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            var session = new GameSession();
            void Scene(string name, int maxSteps) => RunAmayuiScene(linked, scripts, session, name, maxSteps, log);
            Scene("INIT2.BIN", 5_000_000);
            session.Globals[stage] = 1;
            Scene("SETSTAGE.BIN", 200_000);
            session.Globals[shop] = 1;
            Scene("SHOP.BIN", 200_000);
            session.Globals[pupil] = 50;
            Scene("SETDRILL.BIN", 200_000);
            return session;
        }

        string[] events = ["stage.loaded", "shop.loaded", "drill.loaded"];
        const string body = "maid.log.info(e.event .. \" \" .. (e.stage or e.shop or e.character))";
        GameSession control = Run(Subscriber(Amayui, events, body), []);
        Assert.Equal(3, control.Globals[tileX + 1]);                    // STINIT: stage 1's object 1 is at column 3
        Assert.Equal(0, control.Globals.GetValueOrDefault(offers + 2)); // SHINIT offers item 205 from degree 6 on
        Assert.Equal(0x14d, control.Globals[skills + 1]);               // DRINIT: pupil 50's first drill

        List<string> log = [];
        ModPackage file = DataFile(Amayui, "[stage.1.object.1]\ntile_x = 5\n\n[shop.1.offer.2]\nitem = 205\n\n"
                                           + "[drill_trainee.50.drill.1]\nskill = 334\n");
        GameSession edited = Run([file, .. Subscriber(Amayui, events, body)], log);
        Assert.Equal(5, edited.Globals[tileX + 1]);
        Assert.Equal(205, edited.Globals[offers + 2]);
        Assert.Equal(334, edited.Globals[skills + 1]);
        Assert.Equal(control.Globals[tileX + 3], edited.Globals[tileX + 3]);   // STINIT's own, unchanged
        Assert.Equal(control.Globals[offers + 1], edited.Globals[offers + 1]);
        Assert.Equal(["amayui.stage.loaded 1", "amayui.shop.loaded 1", "amayui.drill.loaded 50"], log.Distinct());
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "amayui")]
    public void AmayuisHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 205, 治癒の水・大, is a consumable (category 2) that sells for 60: two gifts of 60 keep 99 and sell the
        // other 21 into the money. Item 1, 青銅の導鍵, is a key item (category 1): the stock keeps 1, and ADDITEM sets
        // its story flag, cell 9001 of scene_played_flags. No floor is in play at boot, so CHECKMISSION does not run.
        var (linkBase, scripts) = InstallBase(Amayui);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Amayui, ["data.ready"], """
            local names = { "item_in_work", "item_count_in_work" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local money = game.g.money
            local first, second = game.give_item(205, 60), game.give_item(205, 60)
            local key, again = game.give_item(1), game.give_item(1, 2)
            maid.log.info("stocks " .. first .. " " .. second .. " key " .. key .. " " .. again
                          .. " money " .. (game.g.money - money))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Amayui, linked, scripts);
        long price = session.Globals.GetValueOrDefault(LayoutAddress(Amayui, "item_prices") + 1 * 3 + 1);
        Assert.Contains($"stocks 60 99 key 1 1 money {21 * 60 + 2 * price}", log);
        Assert.Equal(1, session.Globals[LayoutAddress(Amayui, "item_known_flags") + 205]);
        Assert.Equal(1, session.Globals[LayoutAddress(Amayui, "scene_played_flags") + 9001]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "amayui")]
    public void AmayuisExamplesNameAndOfferTheItemAndLogTheEvents()
    {
        // The two base mod examples together, as tools/drive/scenarios/port/amayui-base-events.steps runs them:
        // example.amayui-shop-edits names item 205 at the boot and offers it in shop 1 at the visit, and
        // example.amayui-event-log logs each event and gives one of the item at amayui.data.ready.
        var (linkBase, scripts) = InstallBase(Amayui);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage edits = ModPackage.Open(Path.Combine(examples, "example.amayui-shop-edits"));
        ModPackage events = ModPackage.Open(Path.Combine(examples, "example.amayui-event-log"));
        _opened.AddRange([edits, events]);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([edits, events], new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [edits, events, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        RunAmayuiScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["amayui.data.layered", "amayui.data.ready item205=1"], log);
        Assert.Equal("[MOD] 治癒の水・大", session.GlobalStrings[LayoutAddress(Amayui, "item_names") + 205]);
        Assert.Equal(1, session.Globals[LayoutAddress(Amayui, "item_stock") + 205]);
        session.Globals[LayoutAddress(Amayui, "shop_in_play")] = 1;
        RunAmayuiScene(linked, scripts, session, "SHOP.BIN", 200_000, log);
        Assert.Equal(205, session.Globals[LayoutAddress(Amayui, "shop_offer_items") + 2]);
        Assert.Equal("amayui.shop.loaded shop=1", log[2]);
    }

    // ------------------------------------------------------------------------------------------- 封緘のグラセスタ

    private static readonly InstalledGame Fuukan =
        new("fuukan", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4472"), EngineBuilds.Age472);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void FuukansBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Fuukan);
        string[] events = ["data.layered", "data.ready", "floor.loaded", "encounter.loaded", "party.loaded",
                           "shop.loaded", "experience.award"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Fuukan, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points; the walks of the FLINIT, ENINIT, ESINIT and SHINIT chains; ADDEXP before it adds.
        Assert.Equal([0x2ce, 0x5a4], Offsets(linked, "INIT2"));
        Assert.Equal([0x61], Offsets(linked, "SETFLOOROBJ"));
        Assert.Equal([0x68], Offsets(linked, "SETENC"));
        Assert.Equal([0x90], Offsets(linked, "SETPARTY"));
        Assert.Equal([0x9b], Offsets(linked, "SETSALE"));
        Assert.Equal([0x3f], Offsets(linked, "ADDEXP"));

        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xa9963, "field_current_place"),
                     Assert.Single(linked.Lua.Stack.Event("fuukan.floor.loaded")!.Fields).Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x2ffb7b, "encounter_group_selector"),
                     Assert.Single(linked.Lua.Stack.Event("fuukan.encounter.loaded")!.Fields).Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x2ffe79, "party_formation_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("fuukan.party.loaded")!.Fields).Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x8f196a, "studio_shop_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("fuukan.shop.loaded")!.Fields).Location);
        GameEvent award = linked.Lua.Stack.Event("fuukan.experience.award")!;
        Assert.Equal(["amount", "character", "level", "experience"], award.Fields.Select(item => item.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x185444, "script_argument"), award.Field("amount")!.Location);

        // At a fresh boot each data event comes once, and no floor is rebuilt: INIT2 runs SETMAPDATA only on a load made
        // inside a labyrinth.
        var (_, log) = RunInit2(Fuukan, linked, scripts);
        Assert.Equal(["fuukan.data.layered", "fuukan.data.ready"],
                     log.Where(text => text.StartsWith("fuukan.", StringComparison.Ordinal)));
    }

    /// <summary>Runs fuukan's <paramref name="name"/> in <paramref name="session"/> with <paramref name="linked"/>'s Lua, up
    /// to <paramref name="maxSteps"/> steps, and adds its log's texts that start "fuukan." to <paramref name="log"/>.</summary>
    private void RunFuukanScene(ModLinkResult linked, Sys4ScriptProvider scripts, GameSession session, string name,
                                int maxSteps, List<string> log)
    {
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        session.RunScene(scripts.RequireByName(name), Fuukan.Table, new HeadlessWaits(), new VmOptions(MaxSteps: maxSteps),
                         provider: scripts, build: Fuukan.Build, scripting: scripting);
        string[] errors = scripting.RecentLog.Where(line => line.Contains(" error ", StringComparison.Ordinal)).ToArray();
        Assert.True(errors.Length == 0, string.Join("\n", errors));
        log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                        .Where(text => text.StartsWith("fuukan.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void FuukansFloorEncounterPartyAndShopPartsAreWrittenAfterTheirLoaders()
    {
        // A data file's four scoped parts, each written after its loaders: SETFLOOROBJ for place 1 (the FLINIT chain),
        // SETENC for encounter group 1 (ENINIT), SETPARTY for enemy formation 101 (ESINIT) and SETSALE for the studio's
        // shop 1 (SHINIT). A first run with no data file gives the loaders' own cells.
        var (linkBase, scripts) = InstallBase(Fuukan);
        int place = LayoutAddress(Fuukan, "field_current_place"), kinds = LayoutAddress(Fuukan, "floor_object_kinds");
        int group = LayoutAddress(Fuukan, "encounter_group_selector"), weights = LayoutAddress(Fuukan, "encounter_weights");
        int formation = LayoutAddress(Fuukan, "party_formation_in_play"), units = LayoutAddress(Fuukan, "party_slot_units");
        int shop = LayoutAddress(Fuukan, "studio_shop_in_play"), stocks = LayoutAddress(Fuukan, "studio_ware_stocks");

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            var session = new GameSession();
            void Scene(string name, int maxSteps) => RunFuukanScene(linked, scripts, session, name, maxSteps, log);
            Scene("INIT2.BIN", 5_000_000);
            session.Globals[place] = 1;
            Scene("SETFLOOROBJ.BIN", 200_000);
            session.Globals[group] = 1;
            Scene("SETENC.BIN", 200_000);
            session.Globals[formation] = 101;
            Scene("SETPARTY.BIN", 200_000);
            session.Globals[shop] = 1;
            Scene("SETSALE.BIN", 200_000);
            return session;
        }

        string[] events = ["floor.loaded", "encounter.loaded", "party.loaded", "shop.loaded"];
        const string body = "maid.log.info(e.event .. \" \" .. (e.place or e.group or e.formation or e.shop))";
        GameSession control = Run(Subscriber(Fuukan, events, body), []);
        Assert.Equal(0x1a, control.Globals[kinds + 1]);                 // FLINIT: place 1's object 1 is kind 26
        Assert.Equal(100, control.Globals[weights + 0]);                // ENINIT: group 1's pattern 0
        Assert.Equal(0x43, control.Globals[units + 0]);                 // ESINIT: formation 101's slot 0 is unit 67
        Assert.Equal(1, control.Globals[stocks + 2]);                   // SHINIT: shop 1's ware 2, ブラウザガ改

        List<string> log = [];
        ModPackage file = DataFile(Fuukan, "[floor.1.object.1]\nkind = 27\n\n[encounter.1.pattern.0]\nweight = 50\n\n"
                                           + "[party_formation.101.slot.0]\nunit = 68\n\n[studio_shop.1.ware.2]\nstock = 3\n");
        GameSession edited = Run([file, .. Subscriber(Fuukan, events, body)], log);
        Assert.Equal(27, edited.Globals[kinds + 1]);
        Assert.Equal(50, edited.Globals[weights + 0]);
        Assert.Equal(68, edited.Globals[units + 0]);
        Assert.Equal(3, edited.Globals[stocks + 2]);
        Assert.Equal(control.Globals[kinds + 3], edited.Globals[kinds + 3]);   // FLINIT's own, unchanged
        Assert.Equal(control.Globals[units + 1], edited.Globals[units + 1]);
        Assert.Equal(["fuukan.floor.loaded 1", "fuukan.encounter.loaded 1", "fuukan.party.loaded 101", "fuukan.shop.loaded 1"],
                     log.Distinct());
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void FuukansHelperRunsTheGamesAddExpAndPutsItsCellsBack()
    {
        // Character 1 at level 1 (as a save of a new game has him): 60 experience, doubled by an award handler to 120,
        // makes level 2, which needs (1² / 2 + 1) × 120 = 120; then 500 makes level 3, which needs (2² / 2 + 1) × 120 =
        // 360, and leaves 140 of the 600 level 4 needs. A character who has not joined is refused.
        var (linkBase, scripts) = InstallBase(Fuukan);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Fuukan, ["data.ready", "experience.award"], """
            if e.event == "fuukan.experience.award" then
                maid.log.info(e.event .. " " .. e.character .. " " .. e.level .. " " .. e.experience .. " " .. e.amount)
                if e.amount == 60 then e.amount = 120 end
                return
            end
            local cells = game.g.current_character_id .. " " .. game.g.script_argument
            local first, first_exp = game.give_experience(1, 60)
            local second, second_exp = game.give_experience(1, 500)
            local ok = pcall(game.give_experience, 2, 100)
            maid.log.info("fuukan.levels " .. first .. "/" .. first_exp .. " " .. second .. "/" .. second_exp
                          .. " refused=" .. tostring(not ok) .. " cells " .. cells .. " -> "
                          .. game.g.current_character_id .. " " .. game.g.script_argument)
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        session.Globals[LayoutAddress(Fuukan, "character_levels") + 1] = 1;
        session.Globals[LayoutAddress(Fuukan, "current_character_id")] = 7;
        session.Globals[LayoutAddress(Fuukan, "script_argument")] = 9;
        List<string> log = [];
        RunFuukanScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["fuukan.experience.award 1 1 0 60", "fuukan.experience.award 1 2 0 500",
                      "fuukan.levels 2/0 3/140 refused=true cells 7 9 -> 7 9"], log);
        Assert.Equal(3, session.Globals[LayoutAddress(Fuukan, "character_levels") + 1]);
        Assert.Equal(140, session.Globals[LayoutAddress(Fuukan, "character_exp") + 1]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "fuukan")]
    public void FuukansExamplesNameTheItemStockTheShopAndLogTheEvents()
    {
        // The two base mod examples together, as tools/drive/scenarios/port/fuukan-base-events.steps runs them:
        // example.fuukan-shop-edits names item 81 at the boot and stocks three of shop 1's ware 2 at the visit, and
        // example.fuukan-event-log logs each event and, once ジェダル has joined, gives him 100 experience at
        // fuukan.data.ready. A fresh boot has him not joined; a second boot with him at level 1 (a load) gives it.
        var (linkBase, scripts) = InstallBase(Fuukan);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage edits = ModPackage.Open(Path.Combine(examples, "example.fuukan-shop-edits"));
        ModPackage events = ModPackage.Open(Path.Combine(examples, "example.fuukan-event-log"));
        _opened.AddRange([edits, events]);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([edits, events], new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [edits, events, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        RunFuukanScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["fuukan.data.layered", "fuukan.data.ready"], log);
        Assert.Equal("[MOD] 攻撃陣の秘伝書", session.GlobalStrings[LayoutAddress(Fuukan, "item_names") + 81]);
        session.Globals[LayoutAddress(Fuukan, "studio_shop_in_play")] = 1;
        RunFuukanScene(linked, scripts, session, "SETSALE.BIN", 200_000, log);
        Assert.Equal(3, session.Globals[LayoutAddress(Fuukan, "studio_ware_stocks") + 2]);
        Assert.Equal("fuukan.shop.loaded shop=1", log[2]);

        var loaded = new GameSession();
        loaded.Globals[LayoutAddress(Fuukan, "character_levels") + 1] = 1;
        List<string> second = [];
        RunFuukanScene(linked, scripts, loaded, "INIT2.BIN", 5_000_000, second);
        Assert.Equal(["fuukan.data.layered", "fuukan.experience.award character=1 level=1 experience=0 amount=100",
                      "fuukan.data.ready jedal=1/100"], second);
    }

    // ------------------------------------------------------------------------------------------- 天冥のコンキスタ

    private static readonly InstalledGame Tenmei =
        new("tenmei", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482"), EngineBuilds.Age482J);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    public void TenmeisBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Tenmei);
        string[] events = ["data.layered", "data.ready", "map.loaded", "stage.won", "class_look.loaded",
                           "experience.award"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Tenmei, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points; the walks of the MPINIT and USINIT chains and of the CPINIT chain; FIELD's victory;
        // ADDEXP before it adds.
        Assert.Equal([0x281, 0x6c5], Offsets(linked, "INIT2"));
        Assert.Equal([0xed], Offsets(linked, "SETMAPDATA"));
        Assert.Equal([0x51], Offsets(linked, "SETCP"));
        Assert.Equal([0x11b0b], Offsets(linked, "FIELD"));
        Assert.Equal([0xba], Offsets(linked, "ADDEXP"));

        GameEvent map = linked.Lua.Stack.Event("tenmei.map.loaded")!;
        Assert.Equal(["map", "variant", "stage"], map.Fields.Select(item => item.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x14e25, "current_map_id"), map.Field("map")!.Location);
        Assert.Equal(["stage", "turn"], linked.Lua.Stack.Event("tenmei.stage.won")!.Fields.Select(item => item.Name));
        Assert.Equal(["class", "unit"],
                     linked.Lua.Stack.Event("tenmei.class_look.loaded")!.Fields.Select(item => item.Name));
        GameEvent award = linked.Lua.Stack.Event("tenmei.experience.award")!;
        Assert.Equal(["amount", "slot", "roster", "unit", "class", "level", "experience"],
                     award.Fields.Select(item => item.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x12278b, "experience_award"), award.Field("amount")!.Location);

        // At a fresh boot each data event comes once, and no map is built: INIT2 runs SETMAPDATA only on a load of a
        // save made in a scene played over the field.
        var (_, log) = RunInit2(Tenmei, linked, scripts);
        Assert.Equal(["tenmei.data.layered", "tenmei.data.ready"],
                     log.Where(text => text.StartsWith("tenmei.", StringComparison.Ordinal)));
    }

    /// <summary>Runs tenmei's <paramref name="name"/> in <paramref name="session"/> with <paramref name="linked"/>'s Lua, up
    /// to <paramref name="maxSteps"/> steps, and adds its log's texts that start "tenmei." to <paramref name="log"/>.</summary>
    private void RunTenmeiScene(ModLinkResult linked, Sys4ScriptProvider scripts, GameSession session, string name,
                                int maxSteps, List<string> log)
    {
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        SceneResult result = session.RunScene(scripts.RequireByName(name), Tenmei.Table, new HeadlessWaits(),
                                              new VmOptions(MaxSteps: maxSteps), provider: scripts, build: Tenmei.Build,
                                              scripting: scripting);
        Assert.True(result.Halt is null or "exit" or "end", result.Halt);
        string[] errors = scripting.RecentLog.Where(line => line.Contains(" error ", StringComparison.Ordinal)).ToArray();
        Assert.True(errors.Length == 0, string.Join("\n", errors));
        log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                        .Where(text => text.StartsWith("tenmei.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    public void TenmeisMapAndClassLookPartsAreWrittenAfterTheirLoaders()
    {
        // A data file's two scoped parts, each written after its loaders: SETMAPDATA for map 1 with setup variant 1 (the
        // MPINIT and USINIT chains) and SETCP for class 11 (CPINIT). The map's part comes before SETMAPDATA places the
        // setup's slots, so slot 1 given slot 2's marker is placed on slot 2's cell. A first run with no data file gives
        // the loaders' own cells.
        var (linkBase, scripts) = InstallBase(Tenmei);
        int map = LayoutAddress(Tenmei, "current_map_id"), variant = LayoutAddress(Tenmei, "current_unit_setup_variant");
        int units = LayoutAddress(Tenmei, "unit_setup_units"), columns = LayoutAddress(Tenmei, "unit_setup_columns");
        int rows = LayoutAddress(Tenmei, "unit_setup_rows"), width = LayoutAddress(Tenmei, "map_width");
        int lookClass = LayoutAddress(Tenmei, "current_class_id"), scale = LayoutAddress(Tenmei, "class_look_scale");

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            var session = new GameSession();
            void Scene(string name, int maxSteps) => RunTenmeiScene(linked, scripts, session, name, maxSteps, log);
            Scene("INIT2.BIN", 5_000_000);
            session.Globals[map] = 1;
            session.Globals[variant] = 1;
            Scene("SETMAPDATA.BIN", 1_000_000);
            session.Globals[lookClass] = 11;
            Scene("SETCP.BIN", 200_000);
            return session;
        }

        string[] events = ["map.loaded", "class_look.loaded"];
        const string body = "maid.log.info(e.event .. \" \" .. (e.map or e.class))";
        GameSession control = Run(Subscriber(Tenmei, events, body), []);
        Assert.Equal(5, control.Globals[width]);                        // MPINIT: map 1 is 5 cells wide
        Assert.Equal(2, control.Globals[units + 2]);                    // USINIT: slot 2 is ヘルミィナ
        Assert.NotEqual((control.Globals[columns + 1], control.Globals[rows + 1]),
                        (control.Globals[columns + 2], control.Globals[rows + 2]));
        Assert.Equal(50, control.Globals[scale]);                       // CPINIT: class 11's scale

        List<string> log = [];
        ModPackage file = DataFile(Tenmei, "[map.1.setting.0]\nwidth = 6\n\n[map.1.units.1]\nmarker = 2\n\n"
                                           + "[map.1.units.2]\nunit = 3\n\n[look_class.11.look.0]\nscale = 40\n");
        GameSession edited = Run([file, .. Subscriber(Tenmei, events, body)], log);
        Assert.Equal(6, edited.Globals[width]);
        Assert.Equal(3, edited.Globals[units + 2]);
        Assert.Equal((edited.Globals[columns + 2], edited.Globals[rows + 2]),
                     (edited.Globals[columns + 1], edited.Globals[rows + 1]));
        Assert.Equal(40, edited.Globals[scale]);
        Assert.Equal(control.Globals[units + 1], edited.Globals[units + 1]);   // USINIT's own, unchanged
        Assert.Equal(["tenmei.map.loaded 1", "tenmei.class_look.loaded 11"], log.Distinct());
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    public void TenmeisHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 101, 治癒の水・小 (class 1, kind 2): two gifts of 600 keep 999, and taking 999 leaves none. Item 1 has no
        // class or kind, so it is refused, and so is a count of 0.
        var (linkBase, scripts) = InstallBase(Tenmei);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Tenmei, ["data.ready"], """
            local cells = game.g.item_in_work .. " " .. game.g.item_count_in_work
            local first = game.give_item(101, 600)
            local second = game.give_item(101, 600)
            local third = game.give_item(101, -999)
            local none = pcall(game.give_item, 1, 1)
            local zero = pcall(game.give_item, 101, 0)
            maid.log.info("tenmei.items " .. first .. " " .. second .. " " .. third .. " refused="
                          .. tostring(not none and not zero) .. " cells " .. cells .. " -> "
                          .. game.g.item_in_work .. " " .. game.g.item_count_in_work)
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var session = new GameSession();
        session.Globals[LayoutAddress(Tenmei, "item_in_work")] = 7;
        session.Globals[LayoutAddress(Tenmei, "item_count_in_work")] = 9;
        List<string> log = [];
        RunTenmeiScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["tenmei.items 600 999 0 refused=true cells 7 9 -> 7 9"], log);
        Assert.Equal(0, session.Globals.GetValueOrDefault(LayoutAddress(Tenmei, "item_counts") + 101));
        Assert.Equal(1, session.Globals[LayoutAddress(Tenmei, "item_obtained_flags") + 101]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    public void TenmeisExamplesNameTheItemRaiseTheEnemyAndLogTheEvents()
    {
        // The two base mod examples together, as tools/drive/scenarios/port/tenmei-base-events.steps runs them:
        // example.tenmei-map-edits names item 101 at the boot, gives map 1's slot 11 three levels at SETMAPDATA and gives
        // class 11, クラウス's, ヘルミィナ's sprite sheets at SETCP, and example.tenmei-event-log logs each event and gives
        // one of item 101 at each tenmei.data.ready.
        var (linkBase, scripts) = InstallBase(Tenmei);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage edits = ModPackage.Open(Path.Combine(examples, "example.tenmei-map-edits"));
        ModPackage events = ModPackage.Open(Path.Combine(examples, "example.tenmei-event-log"));
        _opened.AddRange([edits, events]);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([edits, events], new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [edits, events, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        RunTenmeiScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["tenmei.data.layered", "tenmei.data.ready potions=1"], log);
        Assert.Equal("[MOD] 治癒の水・小", session.GlobalStrings[LayoutAddress(Tenmei, "item_names") + 101]);
        session.Globals[LayoutAddress(Tenmei, "current_map_id")] = 1;
        session.Globals[LayoutAddress(Tenmei, "current_unit_setup_variant")] = 1;
        session.Globals[LayoutAddress(Tenmei, "current_stage_id")] = 1;
        RunTenmeiScene(linked, scripts, session, "SETMAPDATA.BIN", 1_000_000, log);
        Assert.Equal(3, session.Globals[LayoutAddress(Tenmei, "unit_setup_level_bonuses") + 11]);
        Assert.Equal(0, session.Globals.GetValueOrDefault(LayoutAddress(Tenmei, "unit_setup_level_bonuses") + 12));
        Assert.Equal("tenmei.map.loaded map=1 variant=1 stage=1", log[2]);
        session.Globals[LayoutAddress(Tenmei, "current_class_id")] = 11;
        RunTenmeiScene(linked, scripts, session, "SETCP.BIN", 200_000, log);
        int pictures = LayoutAddress(Tenmei, "class_look_pictures");
        Assert.Equal([7189, 7190, 7191], [session.Globals[pictures], session.Globals[pictures + 1], session.Globals[pictures + 2]]);
        Assert.Equal(50, session.Globals[LayoutAddress(Tenmei, "class_look_scale")]);   // CPINIT's own, unchanged
        Assert.StartsWith("tenmei.class_look.loaded class=11", log[3], StringComparison.Ordinal);

        // A second boot, as a load's, gives one more to the count the session holds.
        List<string> second = [];
        RunTenmeiScene(linked, scripts, session, "INIT2.BIN", 5_000_000, second);
        Assert.Equal(["tenmei.data.layered", "tenmei.data.ready potions=2"], second);
    }

    // ------------------------------------------------------------------------------------------- 天結いラビリンスマイスター

    private static readonly InstalledGame Labyrinth =
        new("labyrinth", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4485"), EngineBuilds.Age485Q);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthsBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, scripts) = InstallBase(Labyrinth);
        string[] events = ["data.layered", "data.ready", "stage.loaded", "stage.ready", "stage.round", "stage.close",
                           "town.loaded", "shop.loaded", "experience.award"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Labyrinth, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        // The boot's two points; the exits of SETSTAGE's walk of the STINIT chain, TOWN's of the SIINIT chain and
        // MART's of the SHINIT chain; after the floor's ready, round and close handlers; ADDEXP before it applies an
        // award.
        Assert.Equal([0x281, 0x78d], Offsets(linked, "INIT2"));
        Assert.Equal([0x185], Offsets(linked, "SETSTAGE"));
        Assert.Equal([0xcf3, 0xc843, 0x11a89], Offsets(linked, "FIELD").Order());
        Assert.Equal([0x2a5], Offsets(linked, "TOWN"));
        Assert.Equal([0xab0], Offsets(linked, "MART"));
        Assert.Equal([0x26a], Offsets(linked, "ADDEXP"));

        GameEvent close = linked.Lua.Stack.Event("labyrinth.stage.close")!;
        Assert.Equal(["stage", "result", "turn"], close.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xf07e, "current_stage_id"), close.Field("stage")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x3b1a9b, "stage_result"), close.Field("result")!.Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xf092, "field_turn_number"), close.Field("turn")!.Location);
        Assert.Equal(["stage", "turn"], linked.Lua.Stack.Event("labyrinth.stage.round")!.Fields.Select(field => field.Name));
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0xe3fc8, "world_area_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("labyrinth.town.loaded")!.Fields).Location);
        Assert.Equal(new FieldLocation.Global(CellKind.Integer, 0x637b19, "shop_in_play"),
                     Assert.Single(linked.Lua.Stack.Event("labyrinth.shop.loaded")!.Fields).Location);
        GameEvent award = linked.Lua.Stack.Event("labyrinth.experience.award")!;
        Assert.Equal(["amount", "member", "slot", "unit", "character", "level", "experience", "mode"],
                     award.Fields.Select(item => item.Name));
        // The member's amount is the cell its index in ADDEXP's frame picks.
        var amount = Assert.IsType<FieldLocation.Element>(award.Field("amount")!.Location);
        Assert.Equal(("experience_award_amounts", 0x13ac99), (amount.Table.Name, amount.Table.Address));
        Assert.Equal(new FieldLocation.Local(CellKind.Integer, 0x5), amount.Row);
        Assert.Equal(new FieldLocation.Local(CellKind.Integer, 0x10), award.Field("slot")!.Location);

        // At a fresh boot each data event comes once, and no stage is rebuilt: INIT2 runs SETSTAGE only on a load made
        // inside a stage.
        var (_, log) = RunInit2(Labyrinth, linked, scripts);
        Assert.Equal(["labyrinth.data.layered", "labyrinth.data.ready"],
                     log.Where(text => text.StartsWith("labyrinth.", StringComparison.Ordinal)));
    }

    /// <summary>Runs labyrinth's <paramref name="name"/> in <paramref name="session"/> with <paramref name="linked"/>'s
    /// Lua, up to <paramref name="maxSteps"/> steps (a screen that waits stops there), and adds its log's texts that
    /// start "labyrinth." to <paramref name="log"/>.</summary>
    private void RunLabyrinthScene(ModLinkResult linked, Sys4ScriptProvider scripts, GameSession session, string name,
                                   int maxSteps, List<string> log)
    {
        using var scripting = new Scripting(new ScriptMemory(), new ScriptingSetup
        {
            Runtime = _runtime, Stack = linked.Lua.Stack, Plan = linked.Lua.Plan, Errors = LuaErrorPolicy.Halt,
        });
        session.RunScene(scripts.RequireByName(name), Labyrinth.Table, new HeadlessWaits(),
                         new VmOptions(MaxSteps: maxSteps), provider: scripts, build: Labyrinth.Build, scripting: scripting);
        string[] errors = scripting.RecentLog.Where(line => line.Contains(" error ", StringComparison.Ordinal)).ToArray();
        Assert.True(errors.Length == 0, string.Join("\n", errors));
        log.AddRange(scripting.RecentLog.Select(line => line[(line.LastIndexOf(": ", StringComparison.Ordinal) + 2)..])
                                        .Where(text => text.StartsWith("labyrinth.", StringComparison.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthsStageTownAndShopPartsAreWrittenAfterTheirLoaders()
    {
        // A data file's three scoped parts, each written after its loaders: SETSTAGE for stage 11, the first
        // labyrinth's first floor (the STINIT chain), TOWN for world area 2 (the SIINIT chain; with a floor left in
        // progress, floor_resume_state 1, TOWN goes straight to it, and its screen then waits and the run stops at the
        // step budget) and MART for shop 1 (the SHINIT chain, as MART starts; its list then waits). A first run with no
        // data file gives the loaders' own cells.
        var (linkBase, scripts) = InstallBase(Labyrinth);
        int stage = LayoutAddress(Labyrinth, "current_stage_id"), tileX = LayoutAddress(Labyrinth, "stage_object_tile_x");
        int area = LayoutAddress(Labyrinth, "world_area_in_play"), siteX = LayoutAddress(Labyrinth, "town_site_x");
        int resume = LayoutAddress(Labyrinth, "floor_resume_state");
        int shop = LayoutAddress(Labyrinth, "shop_in_play"), prices = LayoutAddress(Labyrinth, "shop_offer_prices");

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            var session = new GameSession();
            void Scene(string name, int maxSteps) => RunLabyrinthScene(linked, scripts, session, name, maxSteps, log);
            Scene("INIT2.BIN", 5_000_000);
            session.Globals[stage] = 11;
            Scene("SETSTAGE.BIN", 200_000);
            session.Globals[area] = 2;
            session.Globals[resume] = 1;
            Scene("TOWN.BIN", 300_000);
            session.Globals[shop] = 1;
            Scene("MART.BIN", 300_000);
            return session;
        }

        string[] events = ["stage.loaded", "town.loaded", "shop.loaded"];
        const string body = "maid.log.info(e.event .. \" \" .. (e.stage or e.area or e.shop))";
        GameSession control = Run(Subscriber(Labyrinth, events, body), []);
        Assert.Equal(6, control.Globals[tileX + 1]);                    // STINIT: stage 11's object 1 is at column 6
        Assert.Equal(456, control.Globals[siteX + 4]);                  // SIINIT: site 4, 雑貨屋, is at x 456
        Assert.Equal(360, control.Globals[prices + 1]);                 // SHINIT: offer 1 costs 360

        List<string> log = [];
        ModPackage file = DataFile(Labyrinth, "[stage.11.object.1]\ntile_x = 5\n\n[town.2.site.4]\nx = 400\n\n"
                                              + "[shop.1.offer.1]\nprice = 7\n");
        GameSession edited = Run([file, .. Subscriber(Labyrinth, events, body)], log);
        Assert.Equal(5, edited.Globals[tileX + 1]);
        Assert.Equal(400, edited.Globals[siteX + 4]);
        Assert.Equal(7, edited.Globals[prices + 1]);
        Assert.Equal(control.Globals[tileX + 2], edited.Globals[tileX + 2]);   // STINIT's own, unchanged
        Assert.Equal(control.Globals[siteX + 3], edited.Globals[siteX + 3]);
        Assert.Equal(control.Globals[prices + 2], edited.Globals[prices + 2]);
        Assert.Equal(["labyrinth.stage.loaded 11", "labyrinth.town.loaded 2", "labyrinth.shop.loaded 1"], log.Distinct());
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthsHelperRunsTheGamesAddItemAndPutsItsCellsBack()
    {
        // Item 201 is a consumable (category 2): two gifts of 60 keep 99 and sell the other 21 at its selling price
        // (item_prices column 1) into the money. Item 1 is a key item (category 1): the stock keeps 1, the second
        // gift's two are sold, and ADDITEM sets its story flag, cell 9001 of scene_played_flags. Item 3001, 素手, is of
        // category 0, of which ADDITEM gives nothing.
        var (linkBase, scripts) = InstallBase(Labyrinth);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Labyrinth, ["data.ready"], """
            local names = { "item_in_work", "item_count_in_work" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            local money = game.g.money
            local first, second = game.give_item(201, 60), game.give_item(201, 60)
            local key, again = game.give_item(1), game.give_item(1, 2)
            local bare = game.give_item(3001)
            local refused = not pcall(game.give_item, 201, 0) and not pcall(game.give_item, 5000)
            maid.log.info("labyrinth.items " .. first .. " " .. second .. " key " .. key .. " " .. again .. " bare "
                          .. bare .. " money " .. (game.g.money - money) .. " refused=" .. tostring(refused))
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        var (session, log) = RunInit2(Labyrinth, linked, scripts);
        int prices = LayoutAddress(Labyrinth, "item_prices");
        long consumable = session.Globals.GetValueOrDefault(prices + 201 * 3 + 1);
        long key = session.Globals.GetValueOrDefault(prices + 1 * 3 + 1);
        Assert.Contains($"labyrinth.items 60 99 key 1 1 bare 0 money {21 * consumable + 2 * key} refused=true", log);
        Assert.Equal(1, session.Globals[LayoutAddress(Labyrinth, "item_obtained_flags") + 201]);
        Assert.Equal(1, session.Globals[LayoutAddress(Labyrinth, "item_known_flags") + 201]);
        Assert.Equal(1, session.Globals[LayoutAddress(Labyrinth, "scene_played_flags") + 9001]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthsExamplesNameAndOfferTheItemAndLogTheEvents()
    {
        // The two base mod examples together, as tools/drive/scenarios/port/labyrinth-base-events.steps runs them at
        // the title: example.labyrinth-shop-edits names item 201 at the boot, moves the town's 雑貨屋 at TOWN and offers
        // item 201 in the shop's second offer at MART, and example.labyrinth-event-log logs each event and gives one of
        // item 201 at each labyrinth.data.ready.
        var (linkBase, scripts) = InstallBase(Labyrinth);
        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage edits = ModPackage.Open(Path.Combine(examples, "example.labyrinth-shop-edits"));
        ModPackage events = ModPackage.Open(Path.Combine(examples, "example.labyrinth-event-log"));
        _opened.AddRange([edits, events]);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required([edits, events], new ModLinkReport());
        _opened.AddRange(shipped);
        ModLinkResult linked = ModLinker.Link(linkBase, [edits, events, .. shipped], []);
        Assert.True(linked.Succeeded, linked.Report.Render());

        var session = new GameSession();
        List<string> log = [];
        RunLabyrinthScene(linked, scripts, session, "INIT2.BIN", 5_000_000, log);
        Assert.Equal(["labyrinth.data.layered", "labyrinth.data.ready item201=1"], log);
        Assert.Equal("[MOD] 水色の木の実", session.GlobalStrings[LayoutAddress(Labyrinth, "item_names") + 201]);
        Assert.Equal(1, session.Globals[LayoutAddress(Labyrinth, "item_stock") + 201]);
        session.Globals[LayoutAddress(Labyrinth, "world_area_in_play")] = 2;
        session.Globals[LayoutAddress(Labyrinth, "floor_resume_state")] = 1;
        RunLabyrinthScene(linked, scripts, session, "TOWN.BIN", 300_000, log);
        Assert.Equal(400, session.Globals[LayoutAddress(Labyrinth, "town_site_x") + 4]);
        session.Globals[LayoutAddress(Labyrinth, "shop_in_play")] = 1;
        RunLabyrinthScene(linked, scripts, session, "MART.BIN", 300_000, log);
        Assert.Equal((201, 100), (session.Globals[LayoutAddress(Labyrinth, "shop_offer_items") + 2],
                                  session.Globals[LayoutAddress(Labyrinth, "shop_offer_prices") + 2]));
        Assert.Equal(["labyrinth.town.loaded area=2", "labyrinth.shop.loaded shop=1"], log[2..]);

        // A second boot, as a load's, gives one more to the stock the session holds.
        List<string> second = [];
        RunLabyrinthScene(linked, scripts, session, "INIT2.BIN", 5_000_000, second);
        Assert.Equal(["labyrinth.data.layered", "labyrinth.data.ready item201=2"], second);
    }

    // ------------------------------------------------------------------------------------------- 百千の定にかわたれし剋

    private static readonly InstalledGame Hyakusen =
        new("hyakusen", OpcodeTableJson.Load(Paths.OpcodesJson, "SYS5502"), EngineBuilds.Age502, "SYS5INI.BIN");

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "hyakusen")]
    public void HyakusensBaseModRaisesEachOfItsEventsAtTheInstalledScripts()
    {
        // The M3 gate (docs/adding-a-game.md): each event binds on the install the guide lists.
        var (linkBase, _) = InstallBase(Hyakusen);
        string[] events = ["data.layered", "data.ready", "play.started", "map.loaded", "floor.loaded", "encounter.loaded",
                           "party.loaded", "town.loaded", "shop.loaded", "growth.loaded", "battle.ready", "battle.over"];
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Hyakusen, events, "maid.log.info(e.event)"), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        Assert.DoesNotContain(linked.Report.Lines, line => line.Message.Contains("not raised in this install", StringComparison.Ordinal));
        Assert.Equal([0x316, 0x840], Offsets(linked, "INIT2"));
        Assert.Equal([0x18d2], Offsets(linked, "GAMESTART"));
        Assert.Equal([0xcc], Offsets(linked, "SETMAPDATA"));
        Assert.Equal([0x61], Offsets(linked, "SETFLOOROBJ"));
        Assert.Equal([0x72], Offsets(linked, "SETENC"));
        Assert.Equal([0x90], Offsets(linked, "SETPARTY"));
        Assert.Equal([0xc9], Offsets(linked, "SETSITE"));
        Assert.Equal([0x106], Offsets(linked, "SETSALE"));
        Assert.Equal([0x61], Offsets(linked, "SETABI"));
        Assert.Equal([0x17a, 0x2c5], Offsets(linked, "BTL"));
        Assert.Equal(["formation", "background", "bgm", "enemy_level"],
                     linked.Lua.Stack.Event("hyakusen.battle.ready")!.Fields.Where(field => field.Writable).Select(field => field.Name));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "hyakusen")]
    public void HyakusensHelpersRunTheGamesScriptsAndPutTheirCellsBack()
    {
        // Item 104 (治癒の水・小) is a consumable: two gifts of 60 keep 99. ADDSKILL keeps the higher of two levels.
        var (linkBase, scripts) = InstallBase(Hyakusen);
        ModLinkResult linked = ModLinker.Link(linkBase, Subscriber(Hyakusen, ["data.ready"], """
            local names = { "item_in_work", "item_count_in_work", "unit_script_argument", "skill_id_in_work", "skill_level_in_work" }
            local before = {}
            for i, name in ipairs(names) do before[i] = game.g[name] end
            maid.log.info("items " .. game.give_item(104, 60) .. " " .. game.give_item(104, 60))
            maid.log.info("skill " .. game.teach_skill(1, 20, 3) .. " " .. game.teach_skill(1, 20, 2))
            game.recover_party()
            for name, call in pairs { count = { game.give_item, 104, 0 }, item = { game.give_item, 5000 }, member = { game.teach_skill, 100, 1 } } do
                maid.log.info("refused " .. name .. " " .. tostring((pcall(call[1], call[2], call[3]))))
            end
            for i, name in ipairs(names) do
                if game.g[name] ~= before[i] then error(name .. " changed") end
            end
            """), []);
        Assert.True(linked.Succeeded, linked.Report.Render());
        string[] log = RunInstalled(Hyakusen, new GameSession(), linked, scripts, "INIT2.BIN", 20_000_000);
        Assert.Contains("items 60 99", log);
        Assert.Contains("skill 3 3", log);
        Assert.Contains("refused count false", log);
        Assert.Contains("refused item false", log);
        Assert.Contains("refused member false", log);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "hyakusen")]
    public void HyakusensDataFilePartsAreWrittenAfterTheirLoaders()
    {
        // The parts of a data file for what the game reads when it needs it, each by the script that asks for it, with the two
        // examples that tools/drive/scenarios/port/hyakusen-base-events.steps plays. A first run with neither gives the game's
        // own values.
        var (linkBase, scripts) = InstallBase(Hyakusen);
        (string Script, string Asks, int Number, string Cell, int Offset, long Own, long Written)[] parts =
        [
            ("SETSITE.BIN", "town_in_play", 1, "town_site_x", 2, 398, 480),
            ("SETSALE.BIN", "shop_in_play", 1, "shop_ware_prices", 1, 100, 10),
            ("SETFLOOROBJ.BIN", "field_current_floor", 1, "floor_object_params", 2 * 3, 1701, 104),
            ("SETENC.BIN", "encounter_group", 37, "encounter_weights", 50, 0, 9),
            ("SETPARTY.BIN", "enemy_formation", 54, "party_slot_units", 9, 0, 101),
            ("SETABI.BIN", "growth_unit_id", 1, "growth_skill_levels", 1, 0, 2),
        ];
        const string file = "[encounter.37.party.50]\nweight = 9\n\n[party_formation.54.slot.9]\nunit = 101\n\n"
                            + "[growth.1.level.1]\nskill_level = 2\n\n[speaker.450]\nfull_name = \"Zoë\"\n";

        GameSession Run(IReadOnlyList<ModPackage> packages, List<string> log)
        {
            ModLinkResult linked = ModLinker.Link(linkBase, packages, []);
            Assert.True(linked.Succeeded, linked.Report.Render());
            var session = new GameSession();
            log.AddRange(RunInstalled(Hyakusen, session, linked, scripts, "INIT2.BIN", 20_000_000));
            foreach (var part in parts)
            {
                session.Globals[LayoutAddress(Hyakusen, part.Asks)] = part.Number;
                log.AddRange(RunInstalled(Hyakusen, session, linked, scripts, part.Script));
            }
            return session;
        }
        long Value(GameSession session, string cell, int offset) => session.Globals.GetValueOrDefault(LayoutAddress(Hyakusen, cell) + offset);

        GameSession own = Run([], []);
        foreach (var part in parts) Assert.Equal((part.Cell, part.Own), (part.Cell, Value(own, part.Cell, part.Offset)));

        string examples = Path.Combine(Paths.Repo, "oms", "examples", "mods");
        ModPackage[] mods = [DataFile(Hyakusen, file), .. new[] { "example.hyakusen-shop-edits", "example.hyakusen-event-log" }
                                .Select(id => ModPackage.Open(Path.Combine(examples, id)))];
        _opened.AddRange(mods);
        IReadOnlyList<ModPackage> shipped = ShippedPackages.Required(mods, new ModLinkReport());
        _opened.AddRange(shipped);
        List<string> log = [];
        GameSession edited = Run([.. mods, .. shipped], log);
        foreach (var part in parts) Assert.Equal((part.Cell, part.Written), (part.Cell, Value(edited, part.Cell, part.Offset)));
        Assert.Equal("[MOD] 治癒の水・小", edited.GlobalStrings[LayoutAddress(Hyakusen, "item_names") + 104]);
        Assert.Equal("Zoë", edited.GlobalStrings[LayoutAddress(Hyakusen, "speaker_full_names") + 450]);
        Assert.Equal(["hyakusen.town.loaded town=1", "hyakusen.shop.loaded shop=1", "hyakusen.floor.loaded floor=1 objects=10",
                      "hyakusen.encounter.loaded group=37", "hyakusen.party.loaded formation=54", "hyakusen.growth.loaded unit=1"],
                     log.Where(text => text.StartsWith("hyakusen.", StringComparison.Ordinal)).TakeLast(6));
    }
}
