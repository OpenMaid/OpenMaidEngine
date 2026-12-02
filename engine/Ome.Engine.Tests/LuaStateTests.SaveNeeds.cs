using System.Text.Json.Nodes;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// A save that needs a mod (docs/superpowers/specs/2026-12-02-mod-stages-design.md, §4): <c>maid.save.needs_mod</c>
/// marks the save a mod's <c>ome.save.writing</c> handler is writing, the mark is kept in the mod's block of the state
/// file beside the save, and a numbered load of a marked save whose mod the stack lacks asks first. Over real saves in
/// a temporary directory.
/// </summary>
public sealed partial class LuaStateTests
{
    private const string Reason = "変幻の坑道の階にいます";
    private const string MarkedNeeds = """{"name":"Mod A","reason":"変幻の坑道の階にいます"}""";

    /// <summary>Waits that answer the question about a save's mods and keep what was asked and warned.</summary>
    private sealed class AskedWaits(bool load) : IInputAndWaits
    {
        public List<IReadOnlyList<MissingSaveMod>> Asked { get; } = new();
        public List<string> Warnings { get; } = new();
        public void WaitForInput() { }
        public void Sleep(long duration) { }
        public void FrameYield() { }
        public void ReportWarning(string message) => Warnings.Add(message);

        public bool ConfirmSaveNeeds(IReadOnlyList<MissingSaveMod> mods)
        {
            Asked.Add(mods);
            return load;
        }
    }

    private static VirtualMachine Run(Script root, Scripting native, INativeDatStore store, IScriptProvider? provider,
                                      IInputAndWaits waits)
    {
        var vm = new VirtualMachine(root, Table, waits, provider: provider, saves: new SavesAndSettings(store: store),
                                    scripting: native);
        vm.Run();
        return vm;
    }

    /// <summary>A mod that counts its saves in its state and marks each as needing it, or none.</summary>
    private static LuaStackBuilder Marking(bool mark = true, string id = "mod.a", string? name = "Mod A")
    {
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod(id, $$"""
                -- file: hooks.lua
                function on_writing(e)
                    maid.state.saves = (maid.state.saves or 0) + 1
                    if {{(mark ? "true" : "false")}} then maid.save.needs_mod("{{Reason}}") end
                end
                """)
            .Engine(Scripting.SaveWritingEvent, id, "hooks.lua:on_writing");
        return name == null ? builder : builder.Named(id, name);
    }

    private static JsonNode? Needs(string directory, string mod, int slot = 1)
        => JsonNode.Parse(File.ReadAllText(StateFile(directory, slot)))!["mods"]![mod]?["needs"];

    private static Script Title() => ScriptAssembler.Assemble(Table, "TITLE.BIN", new List<(int, Operand[])>
    {
        (Mov, [G(0x104), Imm(1)]),
        (0x2, []),
    }, []);

    [Fact]
    public void AModMarksTheSaveItsHandlerWritesBesideTheSaveAndNotInIt()
    {
        string marked = Saves("marked"), plain = Saves("plain");
        Run(Root(), Native(Marking()), Store(marked));
        Run(Root(), Native(Marking(mark: false)), Store(plain));

        // The mark sits in the mod's block, next to its version and state; a save the handler did not mark has none.
        JsonNode block = JsonNode.Parse(File.ReadAllText(StateFile(marked)))!["mods"]!["mod.a"]!;
        Assert.Equal(["version", "needs", "state"], block.AsObject().Select(pair => pair.Key));
        Assert.Equal(MarkedNeeds, JsonNode.Parse(block["needs"]!.ToJsonString())!.ToJsonString(
            new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Assert.Equal("""{"s:saves":1}""", Block(marked, "mod.a"));
        Assert.Null(Needs(plain, "mod.a"));

        // The native save is the same save either way: the mark is not in it.
        NativeNumberedSaveFile with = new DirectoryNativeDatStore(marked, Identity).LoadNumberedFile(1)!;
        NativeNumberedSaveFile without = new DirectoryNativeDatStore(plain, Identity).LoadNumberedFile(1)!;
        Assert.Equal(without.Document.Payload, with.Document.Payload);
        Assert.Equal(without.HistoryTail, with.HistoryTail);
    }

    [Fact]
    public void AModWithNoNameIsNamedByItsId()
    {
        string saves = Saves();
        Run(Root(), Native(Marking(name: null)), Store(saves));

        Assert.Equal("mod.a", (string?)Needs(saves, "mod.a")!["name"]);
    }

    [Theory]
    [InlineData(0x1a1)]
    [InlineData(0x19f)]
    public void ADeclinedLoadOfASaveThatNeedsAMissingModChangesNothingAndReturnsToTheTitle(int load)
    {
        string saves = Saves();
        Run(Root(), Native(Marking()), Store(saves));
        byte[] save = File.ReadAllBytes(Path.Combine(saves, "SAVE01.DAT"));
        string state = File.ReadAllText(StateFile(saves));
        // LOADER: load slot 1 (its status in G[0x30]), then a cell the declined load must not reach.
        Script loader = WithPackedId(ScriptAssembler.Assemble(Table, "LOADER.BIN", new List<(int, Operand[])>
        {
            (load, [G(0x30), Imm(1)]),
            (Mov, [G(0x31), Imm(7)]),
            (0x2, []),
        }, []), 0x99);
        // Another mod is in the stack and watches the status cell; the marking mod is not.
        LuaStackBuilder watching = new LuaStackBuilder()
            .Mod("mod.w", """
                -- file: watch.lua
                function on_write(ctx)
                    maid.log.info(string.format("0x%x %d->%d %s", ctx.address, ctx.old, ctx.new, maid.session.reason))
                end
                function on_start(e) maid.log.info("start " .. e.reason) end
                """)
            .Engine(Scripting.SessionStartEvent, "mod.w", "watch.lua:on_start")
            .Watch("G[0x30..]", 0x30, "mod.w", "watch.lua:on_write", count: 2);
        Scripting native = Native(watching);
        var waits = new AskedWaits(load: false);

        VirtualMachine vm = Run(loader, native, Store(saves), Provider(CallbackLoad(), Title()), waits);

        // Asked once, about the one mod, with what the save's state file says of it.
        Assert.Equal(new MissingSaveMod("mod.a", "Mod A", "1.0.0", Reason), Assert.Single(Assert.Single(waits.Asked)));
        // The op answered status 1 and nothing was read into the game: no CALLBACK_LOAD, no session of a load. The
        // instruction after the op did not run: the engine returned to the title, whose session is a title's.
        Assert.Equal(["start boot", "0x30 0->1 boot", "start title"], Lines(native, "mod.w"));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((0, 0, 1), (vm.Globals.GetValueOrDefault(0x102), vm.Globals.GetValueOrDefault(0x31), vm.Globals[0x104]));
        // The save and the file beside it are as they were.
        Assert.Equal(save, File.ReadAllBytes(Path.Combine(saves, "SAVE01.DAT")));
        Assert.Equal(state, File.ReadAllText(StateFile(saves)));
        Assert.Equal(["save slot 1 was not loaded: it is marked as needing mods that are not enabled: mod.a 1.0.0"],
                     waits.Warnings);
    }

    [Fact]
    public void WaitsWithNobodyToAskDeclineTheLoad()
    {
        // The interface's own answer, which a stand-in's waits and a headless run give (spec §4.3).
        string saves = Saves();
        Run(Root(), Native(Marking()), Store(saves));

        VirtualMachine vm = Run(Loader(), Native(null), Store(saves), Provider(CallbackLoad(), Title()));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((0, 1), (vm.Globals.GetValueOrDefault(0x102), vm.Globals[0x104]));   // not loaded: the title ran
    }

    [Fact]
    public void TheAnswerToLoadAnywayLoadsAndTheAbsentModsBlockKeepsItsMarkAtTheNextSave()
    {
        string saves = Saves();
        Run(Root(), Native(Marking()), Store(saves));
        var waits = new AskedWaits(load: true);

        VirtualMachine vm = Run(Loader(), Native(null), Store(saves), Provider(CallbackLoad()), waits);

        Assert.Single(waits.Asked);
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((1, 0), (vm.Globals[0x102], vm.Globals[0x20]));   // CALLBACK_LOAD ran; the restored ROOT saved again
        // With the mod away nobody can say the save no longer needs it: its block is carried, the mark with it.
        Assert.Equal("""{"s:saves":1}""", Block(saves, "mod.a"));
        Assert.Equal("Mod A", (string?)Needs(saves, "mod.a")!["name"]);
        Assert.Equal(Reason, (string?)Needs(saves, "mod.a")!["reason"]);
        Assert.Equal(["save slot 1 was loaded without mods it is marked as needing: mod.a 1.0.0"], waits.Warnings);
    }

    [Fact]
    public void AModInTheStackIsNotAskedAboutAndASaveItDoesNotMarkAgainIsFreeOfIt()
    {
        string saves = Saves();
        Run(Root(), Native(Marking()), Store(saves));
        var waits = new AskedWaits(load: false);

        // The mod is there, and this time its handler does not mark: the restored ROOT saves slot 1 again.
        VirtualMachine vm = Run(Loader(), Native(Marking(mark: false)), Store(saves), Provider(CallbackLoad()), waits);

        Assert.Empty(waits.Asked);
        Assert.Equal((1, 0), (vm.Globals[0x102], vm.Globals[0x20]));
        Assert.Equal("""{"s:saves":2}""", Block(saves, "mod.a"));
        Assert.Null(Needs(saves, "mod.a"));

        // So the save loads without the mod, unasked.
        var later = new AskedWaits(load: false);
        Run(Loader(), Native(null), Store(saves), Provider(CallbackLoad()), later);
        Assert.Empty(later.Asked);
    }

    [Fact]
    public void AModThatIsOffForTheSessionKeepsItsMarkAndIsNotAskedAbout()
    {
        // The mod marks its saves and cannot start from one: at the load it is in the stack (nobody is asked), its init
        // fails, and its block is carried into the restored ROOT's save with the mark.
        string saves = Saves();
        LuaStackBuilder Build() => new LuaStackBuilder()
            .Mod("mod.a", $$"""
                -- file: init.lua
                if maid.state.saves then error("cannot start from a save") end
                -- file: hooks.lua
                function on_writing(e)
                    maid.state.saves = 1
                    maid.save.needs_mod("{{Reason}}")
                end
                """)
            .Engine(Scripting.SaveWritingEvent, "mod.a", "hooks.lua:on_writing");
        Run(Root(), Native(Build()), Store(saves));
        var waits = new AskedWaits(load: false);
        Scripting native = Native(Build());

        VirtualMachine vm = Run(Loader(), native, Store(saves), Provider(CallbackLoad()), waits);

        Assert.Empty(waits.Asked);
        Assert.Equal((1, 0), (vm.Globals[0x102], vm.Globals[0x20]));
        Assert.Contains(Lines(native), line => line.StartsWith("off for this session:"));
        Assert.Equal(Reason, (string?)Needs(saves, "mod.a")!["reason"]);
    }

    [Fact]
    public void AMarkMadeForASaveThatDidNotHappenDoesNotReachTheNextSave()
    {
        // TWICE: save slot 1, which a hook skips, then save slot 2. The handler marks slot 1's save only.
        string saves = Saves();
        Script twice = ScriptAssembler.Assemble(Table, "TWICE.BIN", new List<(int, Operand[])>
        {
            (0x1ad, []),
            (0x19e, [G(0x20), Imm(1)]),
            (0x19e, [G(0x21), Imm(2)]),
            (0x2, []),
        }, []);
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod("mod.a", $$"""
                -- file: hooks.lua
                function skips(ctx) ctx:skip() end
                function on_writing(e)
                    maid.log.info("writing slot=" .. e.slot)
                    maid.state.saves = (maid.state.saves or 0) + 1
                    if e.slot == 1 then maid.save.needs_mod("{{Reason}}") end
                end
                """)
            .Site(twice, 1, "mod.a", "hooks.lua:skips", skip: true)
            .Engine(Scripting.SaveWritingEvent, "mod.a", "hooks.lua:on_writing");
        Scripting native = Native(builder);

        VirtualMachine vm = Run(twice, native, Store(saves));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(["writing slot=1", "writing slot=2"], Lines(native));
        Assert.False(File.Exists(Path.Combine(saves, "SAVE01.DAT")));
        Assert.Equal("""{"s:saves":2}""", Block(saves, "mod.a", slot: 2));
        Assert.Null(Needs(saves, "mod.a", slot: 2));
    }

    [Fact]
    public void AHandlerThatFailsAfterItMarkedHasStillMarkedTheSave()
    {
        string saves = Saves();
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod("mod.a", $$"""
                -- file: hooks.lua
                function on_writing(e)
                    maid.save.needs_mod("{{Reason}}")
                    error("after the mark")
                end
                """)
            .Engine(Scripting.SaveWritingEvent, "mod.a", "hooks.lua:on_writing");
        Scripting native = Native(builder);

        VirtualMachine vm = Run(Root(), native, Store(saves));

        Assert.Equal(0, vm.Globals[0x20]);   // the game's save was written
        Assert.Contains(native.RecentLog, line => line.Contains("after the mark", StringComparison.Ordinal));
        Assert.Equal(Reason, (string?)Needs(saves, "mod.a")!["reason"]);
    }

    [Fact]
    public void AStateThatCannotBeSavedStillTakesTheSavesMark()
    {
        // The mod's state does not serialize at its first save: there is no block to keep, and the mark alone makes
        // one. At the second save the state is fine and the handler does not mark: the block has no mark.
        string saves = Saves();
        Script twice = ScriptAssembler.Assemble(Table, "TWICE.BIN", new List<(int, Operand[])>
        {
            (0x1ad, []),
            (0x19e, [G(0x20), Imm(1)]),
            (0x19e, [G(0x21), Imm(2)]),
            (0x2, []),
        }, []);
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod("mod.a", $$"""
                -- file: hooks.lua
                function on_writing(e)
                    if e.slot == 1 then
                        maid.state.bad = function() end
                        maid.save.needs_mod("{{Reason}}")
                    else
                        maid.state.bad = nil
                        maid.state.good = true
                    end
                end
                """)
            .Named("mod.a", "Mod A")
            .Engine(Scripting.SaveWritingEvent, "mod.a", "hooks.lua:on_writing");

        VirtualMachine vm = Run(twice, Native(builder), Store(saves));

        Assert.Equal((0, 0), (vm.Globals[0x20], vm.Globals[0x21]));
        Assert.Equal("{}", Block(saves, "mod.a", slot: 1));
        Assert.Equal(Reason, (string?)Needs(saves, "mod.a", slot: 1)!["reason"]);
        Assert.Equal("""{"s:good":true}""", Block(saves, "mod.a", slot: 2));
        Assert.Null(Needs(saves, "mod.a", slot: 2));
    }

    [Fact]
    public void TheMarkIsRefusedOutsideTheModsOwnSaveHandlerAndForAReasonThatIsNotOneLine()
    {
        string saves = Saves();
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod("mod.a", """
                -- file: init.lua
                local ok, err = pcall(maid.save.needs_mod, "at init")
                maid.log.info("init: " .. tostring(ok) .. " " .. tostring(err))
                -- file: hooks.lua
                local function try(what, ...)
                    local ok, err = pcall(maid.save.needs_mod, ...)
                    maid.log.info(what .. ": " .. tostring(ok) .. " " .. tostring(err))
                end
                function on_prologue(ctx) try("point", "at a point") end
                function on_writing(e)
                    try("empty", "")
                    try("blank", "   ")
                    try("lines", "one\ntwo")
                    try("long", string.rep("x", 201))
                    try("number", 5)
                    try("none")
                    try("limit", string.rep("x", 200))
                end
                """)
            .Point(Root(), 0, "mod.a", "hooks.lua:on_prologue")
            .Engine(Scripting.SaveWritingEvent, "mod.a", "hooks.lua:on_writing");
        Scripting native = Native(builder);

        Run(Root(), native, Store(saves));

        string[] lines = Lines(native);
        const string Where = "maid.save.needs_mod marks the save being written, so it is called from the mod's own "
                             + "ome.save.writing handler";
        Assert.Equal(9, lines.Length);
        Assert.EndsWith("init: false " + Where, lines[0].Replace("init.lua:1: ", ""));
        Assert.Contains("point: false", lines[1]);
        Assert.Contains(Where, lines[1]);
        Assert.Contains("empty: false", lines[2]);
        Assert.Contains("maid.save.needs_mod: the reason is empty", lines[2]);
        Assert.Contains("maid.save.needs_mod: the reason is empty", lines[3]);
        Assert.Contains("maid.save.needs_mod: the reason is one line, with no line break or control character", lines[4]);
        Assert.Contains("maid.save.needs_mod: the reason has 201 characters; it is one line of at most 200", lines[5]);
        Assert.Contains("bad argument #1 to 'needs_mod' (a string expected, got number)", lines[6]);
        Assert.Contains("bad argument #1 to 'needs_mod' (a string expected, got nil)", lines[7]);
        Assert.Equal("limit: true nil", lines[8]);
        // The refused calls marked nothing, and the last one did.
        Assert.Equal(new string('x', 200), (string?)Needs(saves, "mod.a")!["reason"]);

        // The console is no mod.
        ConsoleRequest request = native.SubmitConsole(null, "maid.save.needs_mod('from the console')");
        native.ServiceRequests();
        Assert.False(request.Result!.Succeeded);
        Assert.Contains("maid.save.needs_mod marks a save for a mod; the console is none", request.Result.Text);
    }

    [Fact]
    public void AnotherModsHandlerRunningInsideASaveHandlerCannotMarkForItself()
    {
        // mod.b's save handler raises its event; mod.a subscribes and tries to mark while mod.b's handler is the one
        // the save called.
        string saves = Saves();
        LuaStackBuilder builder = new LuaStackBuilder()
            .Mod("mod.a", """
                -- file: hooks.lua
                function on_saving(e)
                    local ok, err = pcall(maid.save.needs_mod, "inside another mod's handler")
                    maid.log.info(tostring(ok) .. " " .. tostring(err))
                end
                """)
            .Mod("mod.b", """
                -- file: hooks.lua
                function on_writing(e) maid.events.emit("mod.b.saving", {}) end
                """)
            .Event(new GameEvent("mod.b.saving", "mod.b", [], null, []))
            .LuaEvent("mod.b.saving", "mod.a", "hooks.lua:on_saving")
            .Engine(Scripting.SaveWritingEvent, "mod.b", "hooks.lua:on_writing");
        Scripting native = Native(builder);

        Run(Root(), native, Store(saves));

        string line = Assert.Single(Lines(native));
        Assert.StartsWith("false ", line);
        Assert.Contains("ome.save.writing handler (the one running is mod.b's)", line);
        Assert.Null(Needs(saves, "mod.a"));
        Assert.Null(Needs(saves, "mod.b"));
    }

    [Fact]
    public void AStateFileReadsItsMarksAndIgnoresAMalformedOne()
    {
        string saves = Saves();
        Run(Root(), Native(Marking()), Store(saves));
        Scripting native = Native(null);
        NativeNumberedSaveFile Saved() => Store(saves).LoadNumberedFile(1)!;
        IReadOnlyList<MissingSaveMod> Missing()
        {
            NativeNumberedSaveFile file = Saved();
            return native.MissingSaveMods(file.Sidecars, file.Document.Metadata);
        }
        void Rewrite(Action<JsonNode> change)
        {
            JsonNode file = JsonNode.Parse(File.ReadAllText(StateFile(saves)))!;
            change(file);
            File.WriteAllText(StateFile(saves), file.ToJsonString());
        }

        Assert.Equal([new MissingSaveMod("mod.a", "Mod A", "1.0.0", Reason)], Missing());

        // A stack with the mod lacks nothing.
        NativeNumberedSaveFile saved = Saved();
        Assert.Empty(Native(Marking(mark: false)).MissingSaveMods(saved.Sidecars, saved.Document.Metadata));

        // A name that is no text falls back to the id; the mark still counts.
        Rewrite(file => file["mods"]!["mod.a"]!["needs"]!["name"] = 5);
        Assert.Equal([new MissingSaveMod("mod.a", "mod.a", "1.0.0", Reason)], Missing());

        // A needs that is not an object with a reason is no mark, and the file still reads: the state is kept.
        foreach (JsonNode? bad in new JsonNode?[] { JsonValue.Create("yes"), new JsonObject(), new JsonObject { ["reason"] = 1 },
                                                   new JsonObject { ["reason"] = "" }, new JsonObject { ["reason"] = "a\nb" } })
        {
            Rewrite(file => file["mods"]!["mod.a"]!["needs"] = bad?.DeepClone());
            Assert.Empty(Missing());
        }
        var waits = new AskedWaits(load: false);
        Scripting back = Native(Marking(mark: false));
        Run(Loader(), back, Store(saves), Provider(CallbackLoad()), waits);
        Assert.Equal("""{"s:saves":2}""", Block(saves, "mod.a"));   // the state was read: 1, and the restored ROOT saved

        // A state file that is another save's gives no mark: the load reports it, as before.
        Run(Root(), Native(Marking()), Store(saves));
        Rewrite(file => file["save"]!["play_seconds"] = 4321);
        Assert.Empty(Missing());

        // Nor does a file that cannot be read.
        File.WriteAllText(StateFile(saves), "{ not json");
        Assert.Empty(Missing());
        File.Delete(StateFile(saves));
        Assert.Empty(Missing());
    }
}
