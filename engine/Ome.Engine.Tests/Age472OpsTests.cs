using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// The ops AGE 4.72 adds that 封緘のグラセスタ runs outside its sound: op 0xd8's interval interrupt, as /fuukan/4.72's handler and main loop leave it (docs/engine-re.md, "Op 0xd8's
/// interval interrupt"): 封緘のグラセスタ's FIELD runs DRAWCHAPTER, preloaded into frame slot 28, every 50 ms between
/// two instructions until op 0xd9. Then op 0x354 (whether a numbered save is there), op 0x361 (op 0x1a2 over a run of
/// cells) and op 0x353 (the window's game area).
/// </summary>
public class Age472OpsTests
{
    private const int Imm = 0, GlobalInt = 3;
    private const int Exit = 0x2, Preload = 0x6, Add = 0x50, Mov = 0x55, Sleep = 0xc8, Arm = 0xd8, Disarm = 0xd9,
                      BlockBegin = 0x1f4, BlockEnd = 0x1f5;
    private const long DrawChapter = 0x5984;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4472");

    private static Operand I(long value) => new(Imm, value);
    private static Operand G(int address) => new(GlobalInt, address);

    /// <summary>A host whose clock moves only by op 0xc8's sleeps.</summary>
    private sealed class TimedHost : RecordingWaits
    {
        public long Now { get; set; } = 1000;
        public override long InputClockMilliseconds => Now;

        public override void Sleep(long duration)
        {
            base.Sleep(duration);
            Now += duration;
        }
    }

    private sealed class MapProvider(Dictionary<long, Script> scripts) : IScriptProvider
    {
        public Script? GetById(long id) => scripts.GetValueOrDefault(id);
    }

    private static Script Assemble(string name, IEnumerable<(int, Operand[])> ops)
        => ScriptAssembler.Assemble(Table, name, ops.ToList(), []);

    /// <summary>The interrupt's script: it counts its runs in 0x200.</summary>
    private static Script Counter() => Assemble("DRAWCHAPTER.BIN", [(Add, [G(0x200), G(0x200), I(1)]), (Exit, [])]);

    private static IEnumerable<(int, Operand[])> Sleeps(int count, int ms)
        => Enumerable.Repeat<(int, Operand[])>((Sleep, [I(ms)]), count);

    private static VirtualMachine Run(IEnumerable<(int, Operand[])> main, RecordingWaits? host = null,
                                      Script? slotScript = null)
    {
        var provider = new MapProvider(new() { [DrawChapter] = slotScript ?? Counter() });
        var vm = new VirtualMachine(Assemble("FIELD.BIN", main), Table, host ?? new TimedHost(), provider: provider,
                                    build: EngineBuilds.Age472);
        vm.Run();
        return vm;
    }

    private static long Global(VirtualMachine vm, int address) => vm.Globals.GetValueOrDefault(address);

    [Fact]
    public void TheSlotRunsOnTheArmTimesGridUntilOpD9()
    {
        // Ticks once more than a whole interval has passed since the arm: after 60, 110, 160, 210 and 260 ms.
        VirtualMachine vm = Run([
            (Preload, [I(DrawChapter), I(28)]),
            (Arm, [I(50), I(28)]),
            .. Sleeps(26, 10),
            (Disarm, []),
            .. Sleeps(10, 10),
            (Exit, []),
        ]);
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(5, Global(vm, 0x200));
    }

    [Fact]
    public void ALateTickRunsTheSlotOnceAndTheNextKeepsTheGrid()
    {
        // 500 ms runs it once and makes the next tick the one after 550 ms, so 540 does not run it and 560 does.
        VirtualMachine vm = Run([
            (Preload, [I(DrawChapter), I(28)]),
            (Arm, [I(50), I(28)]),
            (Sleep, [I(500)]),
            (Mov, [G(0x101), G(0x200)]),
            (Sleep, [I(40)]),
            (Mov, [G(0x102), G(0x200)]),
            (Sleep, [I(20)]),
            (Mov, [G(0x103), G(0x200)]),
            (Exit, []),
        ]);
        Assert.Equal((1, 1, 2), (Global(vm, 0x101), Global(vm, 0x102), Global(vm, 0x103)));
    }

    [Fact]
    public void NoTickRunsInsideAStatementBlock()
    {
        VirtualMachine vm = Run([
            (Preload, [I(DrawChapter), I(28)]),
            (Arm, [I(50), I(28)]),
            (BlockBegin, []),
            (Sleep, [I(60)]),
            (Mov, [G(0x101), G(0x200)]),
            (BlockEnd, []),
            (Mov, [G(0x102), G(0x200)]),
            (Exit, []),
        ]);
        Assert.Equal((0, 1), (Global(vm, 0x101), Global(vm, 0x102)));
    }

    [Fact]
    public void TheSlotsOwnOpD9EndsTheInterrupt()
    {
        // DRAWCHAPTER runs op 0xd9 on its last run, from inside the interrupt (native clears the saved run state's bit).
        Script once = Assemble("DRAWCHAPTER.BIN", [(Add, [G(0x200), G(0x200), I(1)]), (Disarm, []), (Exit, [])]);
        VirtualMachine vm = Run([
            (Preload, [I(DrawChapter), I(28)]),
            (Arm, [I(50), I(28)]),
            .. Sleeps(30, 10),
            (Exit, []),
        ], slotScript: once);
        Assert.Equal(1, Global(vm, 0x200));
    }

    [Fact]
    public void ASlotWithNoScriptShowsTheFatalBoxWhenTheTimerTicks()
    {
        var host = new TimedHost();
        host.ScriptErrorAnswers.Enqueue(ScriptErrorChoice.Retry);   // the fatal box has only OK
        VirtualMachine vm = Run([
            (Arm, [I(50), I(5)]),
            (Sleep, [I(40)]),
            (Mov, [G(0x101), I(1)]),
            (Sleep, [I(20)]),
            (Mov, [G(0x102), I(1)]),
            (Exit, []),
        ], host);
        DiagnosticMessage box = Assert.Single(host.Diagnostics);
        Assert.Equal(AgeBoxButtons.Fatal, box.Parts!.Buttons);
        Assert.Equal("script-error: この階層にはファイルが読み込まれていません．Depth=5", vm.HaltReason);
        Assert.Equal((1, 0), (Global(vm, 0x101), Global(vm, 0x102)));
    }

    // ---- op 0x354 ----

    [Fact]
    public void Op354SaysWhetherTheSavesFileIsThereWithoutReadingIt()
    {
        string folder = Directory.CreateTempSubdirectory("ome-354-").FullName;
        try
        {
            File.WriteAllBytes(Path.Combine(folder, "SAVE03.DAT"), [1, 2, 3]);   // damaged, which native never reads
            var store = new DirectoryNativeDatStore(folder, new NativeSaveIdentity(NativeSaveMagic.S4SD, 1, "test", 3, 10));
            var vm = new VirtualMachine(Assemble("SAVE.BIN", [
                (0x354, [G(0x101), I(3)]),
                (0x354, [G(0x102), I(4)]),
                (Exit, []),
            ]), Table, new TimedHost(), saves: new SavesAndSettings(store: store), build: EngineBuilds.Age472);
            vm.Run();
            Assert.Equal((1, 0), (Global(vm, 0x101), Global(vm, 0x102)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    // ---- op 0x361 ----

    [Fact]
    public void Op361StoresEachCellUnderItsOwnIndex()
    {
        var profile = new SharedProfile();
        profile.StoreInteger(0x903, 5);   // outside the run: kept
        var vm = new VirtualMachine(Assemble("GAMECLEAR.BIN", [
            (0x361, [G(0x900), I(3)]),
            (0x361, [G(0x910), I(0)]),
            (Exit, []),
        ]), Table, new TimedHost(), saves: new SavesAndSettings(profile: profile), build: EngineBuilds.Age472);
        vm.SeedGlobal(0x900, 7);
        vm.SeedGlobal(0x902, -1);
        vm.SeedGlobal(0x910, 9);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((7, 0, 0xffffffffL, 5),
                     (profile.LoadInteger(0x900), profile.LoadInteger(0x901), profile.LoadInteger(0x902) & 0xffffffffL,
                      profile.LoadInteger(0x903)));
        Assert.Equal(0, profile.LoadInteger(0x910));
    }

    // ---- op 0x353 ----

    private sealed class SizedWindow((int, int)? area) : IWindowDevice
    {
        public List<string> Calls { get; } = [];
        public (int Width, int Height)? GameAreaSize { get; set; } = area;
        public void ShowScreenMode(bool windowed) => Calls.Add(windowed ? "window" : "fullscreen");
        public void SizeWindowGameArea(int width, int height) => Calls.Add($"size {width}x{height}");
    }

    [Theory]
    [InlineData(1600, 900, false)]    // the game's size: nothing
    [InlineData(1280, 900, false)]    // the height is the same: nothing
    [InlineData(1280, 720, true)]
    public void Op353SizesTheWindowOnlyWhenBothSidesDiffer(int width, int height, bool sized)
    {
        var window = new SizedWindow((width, height));
        var shell = new ShellServices(window: window);
        shell.RequestGameAreaSize(1600, 900);
        shell.ServiceFrame();
        Assert.Equal(sized ? ["size 1600x900"] : [], window.Calls);
    }

    [Fact]
    public void Op353LeavesFullscreenForTheWindow()
    {
        var window = new SizedWindow((1920, 1080));
        var shell = new ShellServices(window: window);
        shell.StartScreenMode(windowedArgument: false);   // no settings: a window
        Assert.True(shell.Windowed);
        Assert.True(shell.SwitchScreenMode(windowed: false, "test"));
        window.Calls.Clear();
        var vm = new VirtualMachine(Assemble("INITREGWIN.BIN", [(0x353, [I(1600), I(900)]), (Exit, [])]), Table,
                                    new TimedHost(), shell: shell, build: EngineBuilds.Age472);
        vm.Run();
        shell.ServiceFrame();
        Assert.Equal(["size 1600x900", "window"], window.Calls);
        Assert.True(shell.Windowed);
    }
}
