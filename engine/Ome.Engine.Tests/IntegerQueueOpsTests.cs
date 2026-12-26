using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

public class IntegerQueueOpsTests
{
    private const int Immediate = 0, GlobalInt = 3, LocalInt = 9;

    private static Operand I(long value) => new(Immediate, value);
    private static Operand G(int address) => new(GlobalInt, address);
    private static Operand L(int address) => new(LocalInt, address);

    [Fact]
    public void IntegerQueues_AreIndependentFifosAndResetDiscardsPendingValues()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var script = ScriptAssembler.Assemble(table, "INT_QUEUE", new List<(int, Operand[])>
        {
            (0x132, new[] { I(0) }),
            (0x132, new[] { I(1) }),
            (0x133, new[] { I(0), I(11) }),
            (0x133, new[] { I(0), I(-22) }),
            (0x133, new[] { I(1), I(33) }),

            (0x134, new[] { I(0), L(0), L(1) }),
            (0x55, new[] { G(0x100), L(0) }),
            (0x55, new[] { G(0x101), L(1) }),
            (0x134, new[] { I(0), L(0), L(1) }),
            (0x55, new[] { G(0x102), L(0) }),
            (0x55, new[] { G(0x103), L(1) }),
            (0x134, new[] { I(1), L(0), L(1) }),
            (0x55, new[] { G(0x104), L(0) }),
            (0x55, new[] { G(0x105), L(1) }),

            (0x55, new[] { L(1), I(777) }),
            (0x134, new[] { I(0), L(0), L(1) }),
            (0x55, new[] { G(0x106), L(0) }),
            (0x55, new[] { G(0x107), L(1) }),
            (0x133, new[] { I(1), I(44) }),
            (0x132, new[] { I(1) }),
            (0x134, new[] { I(1), L(0), L(1) }),
            (0x55, new[] { G(0x108), L(0) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var vm = new VirtualMachine(script, table, new RecordingWaits());

        vm.Run();

        Assert.Equal(1, vm.Globals[0x100]);
        Assert.Equal(11, vm.Globals[0x101]);
        Assert.Equal(1, vm.Globals[0x102]);
        Assert.Equal(-22, vm.Globals[0x103]);
        Assert.Equal(1, vm.Globals[0x104]);
        Assert.Equal(33, vm.Globals[0x105]);
        Assert.Equal(0, vm.Globals[0x106]);
        Assert.Equal(777, vm.Globals[0x107]);
        Assert.Equal(0, vm.Globals[0x108]);
    }

    /// <summary>Ops 0x13c and 0x13d (AGE 3.37C's RewindQ and AcquireQ): a second position reads the values and leaves
    /// them in the queue, and a take moves it along when it takes the value the position stood on.</summary>
    [Fact]
    public void AQueueIsReadWithoutTakingItsValues()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var ops = new List<(int, Operand[])>
        {
            (0x133, new[] { I(3), I(11) }), (0x133, new[] { I(3), I(-22) }), (0x133, new[] { I(3), I(33) }),
        };
        int reads = 0;
        void Read(int op)
        {
            ops.Add((0x55, new[] { L(1), I(777) }));
            ops.Add((op, new[] { I(3), G(0x100 + reads * 2), L(1) }));
            ops.Add((0x55, new[] { G(0x101 + reads * 2), L(1) }));
            reads++;
        }

        Read(0x13d); Read(0x13d);                       // 11, -22
        ops.Add((0x13c, new[] { I(3) }));
        Read(0x13d);                                    // 11 again
        Read(0x134); Read(0x134);                       // takes 11 and -22, which the position stood on
        Read(0x13d);                                    // so 33
        Read(0x13d);                                    // behind the last: the operand stays
        ops.Add((0x133, new[] { I(3), I(44) }));
        Read(0x13d);                                    // a value added later is next
        ops.Add((0x13c, new[] { I(3) }));
        Read(0x13d);                                    // from the front, which is 33 now
        ops.Add((0x2, System.Array.Empty<Operand>()));
        var vm = new VirtualMachine(ScriptAssembler.Assemble(table, "INT_QUEUE", ops, System.Array.Empty<string>()), table,
                                    new RecordingWaits());

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(new long[] { 1, 11, 1, -22, 1, 11, 1, 11, 1, -22, 1, 33, 0, 777, 1, 44, 1, 33 },
                     Enumerable.Range(0, reads * 2).Select(at => (long)vm.Globals[0x100 + at]));
    }

    /// <summary>The reading position keeps its value when the queue drops what was taken.</summary>
    [Fact]
    public void ALongQueueKeepsItsPlaces()
    {
        var queue = new Ome.Engine.Natives.IntQueue();
        int added = 0, taken = 0, read = 0;
        for (int round = 0; round < 40; round++)
        {
            for (int i = 0; i < 100; i++) queue.Enqueue(added++);
            for (int i = 0; i < 90; i++)
            {
                Assert.True(queue.TryDequeue(out int value));
                Assert.Equal(taken++, value);
            }
            read = System.Math.Max(read, taken);
            for (int i = 0; i < 3; i++)
            {
                Assert.True(queue.TryRead(out int value));
                Assert.Equal(read++, value);
            }
            Assert.Equal(added - taken, queue.Count);
        }
    }

    /// <summary>Op 0x7 frees what op 0x6 loaded: op 0x8 then finds the slot empty.</summary>
    [Fact]
    public void AReleasedScriptSlotIsEmpty()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var root = ScriptAssembler.Assemble(table, "ROOT", new List<(int, Operand[])>
        {
            (0x7, new[] { I(0x1e) }),
            (0x6, new[] { I(0x500), I(0x1e) }),
            (0x8, new[] { I(0x1e) }),
            (0x7, new[] { I(0x1e) }),
            (0x8, new[] { I(0x1e) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var worker = ScriptAssembler.Assemble(table, "WORKER", new List<(int, Operand[])>
        {
            (0x50, new[] { G(0x120), G(0x120), I(1) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var vm = new VirtualMachine(root, table, new RecordingWaits(),
            provider: new MapProvider(new Dictionary<long, Script> { [0x500] = worker }));

        vm.Run();

        Assert.Equal("script-error: この階層にはファイルが読み込まれていません．Depth=30", vm.HaltReason);
        Assert.Equal(1, vm.Globals[0x120]);
    }

    [Fact]
    public void PreloadedScriptSlot_RestartsCodeAndRetainsItsLocalBankAcrossCalls()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var root = ScriptAssembler.Assemble(table, "PRELOADED_ROOT", new List<(int, Operand[])>
        {
            (0x6, new[] { I(0x500), I(0x1f) }),
            (0x8, new[] { I(0x1f) }),
            (0x8, new[] { I(0x1f) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var worker = ScriptAssembler.Assemble(table, "PRELOADED_WORKER", new List<(int, Operand[])>
        {
            (0x50, new[] { L(0), L(0), I(1) }),
            (0x55, new[] { G(0x120), L(0) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var vm = new VirtualMachine(root, table, new RecordingWaits(),
            provider: new MapProvider(new Dictionary<long, Script> { [0x500] = worker }));

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x120]);
        Assert.Equal(2, vm.CallScriptDispatches);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void RegisteredRealMvseek_ExpandsMovementCostsThroughTheSystem4ServiceAbi()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var mvseek = Sys4Loader.Load(Paths.Scripts()["MVSEEK.BIN"], table);
        var root = ScriptAssembler.Assemble(table, "SYSTEM4_SERVICE_BRIDGE", new List<(int, Operand[])>
        {
            (0x6, new[] { I(0x3381), I(0x1f) }),
            (0x8, new[] { I(0x1f) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var vm = new VirtualMachine(root, table, new RecordingWaits(),
            provider: new MapProvider(new Dictionary<long, Script> { [0x3381] = mvseek }));
        SeedSearchGrid(vm, movementPoints: 3);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(3, vm.Globals[MovementCell(6, 5)]);
        Assert.Equal(3, vm.Globals[MovementCell(4, 5)]);
        Assert.Equal(3, vm.Globals[MovementCell(5, 6)]);
        Assert.Equal(3, vm.Globals[MovementCell(5, 4)]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void RealMvseek_ExpandsMovementCostsBeyondTheOrigin()
    {
        var vm = RealSearchVm("MVSEEK.BIN");
        SeedSearchGrid(vm, movementPoints: 3);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(3, vm.Globals[MovementCell(6, 5)]);
        Assert.Equal(3, vm.Globals[MovementCell(4, 5)]);
        Assert.Equal(3, vm.Globals[MovementCell(5, 6)]);
        Assert.Equal(3, vm.Globals[MovementCell(5, 4)]);
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void RealAtseek_ExpandsAttackDistancesBeyondTheOrigin()
    {
        var vm = RealSearchVm("ATSEEK.BIN");
        SeedSearchGrid(vm, movementPoints: 0);
        vm.SeedGlobal(0xcc9f3, 2);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(1, vm.Globals[AttackCell(6, 5)]);
        Assert.Equal(1, vm.Globals[AttackCell(4, 5)]);
        Assert.Equal(1, vm.Globals[AttackCell(5, 6)]);
        Assert.Equal(1, vm.Globals[AttackCell(5, 4)]);
    }

    private static VirtualMachine RealSearchVm(string name)
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var script = Sys4Loader.Load(Paths.Scripts()[name], table);
        return new VirtualMachine(script, table, new RecordingWaits());
    }

    private static void SeedSearchGrid(VirtualMachine vm, int movementPoints)
    {
        const int entity = 0;
        const int x = 5, y = 5;
        vm.SeedGlobal(0x66713, entity);
        vm.SeedGlobal(0x5231f + entity, x);
        vm.SeedGlobal(0x52351 + entity, y);
        vm.SeedGlobal(0x4e11b + entity * 14 + 10, movementPoints);

        vm.SeedGlobal(0xccbcf + 1, 1);
        vm.SeedGlobal(0xccbcf + 2, -1);
        vm.SeedGlobal(0xccbcf + 3, 0);
        vm.SeedGlobal(0xccbcf + 4, 0);
        vm.SeedGlobal(0xccbd4 + 1, 0);
        vm.SeedGlobal(0xccbd4 + 2, 0);
        vm.SeedGlobal(0xccbd4 + 3, 1);
        vm.SeedGlobal(0xccbd4 + 4, -1);

        // Terrain id 1 is passable. MVSEEK checks destination centers; ATSEEK checks the
        // fine-grid edge between the origin and each logical neighbor.
        vm.SeedGlobal(0xe6ae0 + 1, 1);
        SetTerrain(vm, x * 2, y * 2);
        SetTerrain(vm, (x + 1) * 2, y * 2);
        SetTerrain(vm, (x - 1) * 2, y * 2);
        SetTerrain(vm, x * 2, (y + 1) * 2);
        SetTerrain(vm, x * 2, (y - 1) * 2);
        SetTerrain(vm, x * 2 + 1, y * 2);
        SetTerrain(vm, x * 2 - 1, y * 2);
        SetTerrain(vm, x * 2, y * 2 + 1);
        SetTerrain(vm, x * 2, y * 2 - 1);
    }

    private static void SetTerrain(VirtualMachine vm, int x, int y)
        => vm.SeedGlobal(0x341ab + y * 53 + x, 1);

    private static int MovementCell(int x, int y) => 0xaba96 + y * 27 + x;
    private static int AttackCell(int x, int y) => 0xb8d86 + y * 27 + x;
}
