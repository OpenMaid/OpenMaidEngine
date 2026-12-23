using System.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// <c>vm-bench</c>: how fast the interpreter runs, in ns an instruction. Three made-up loops over the global ints, a
/// frame's local ints and an array through a pointer, then the selected profile's boot tables, which are real script
/// code. Each figure is the best of several runs, after one that is not counted. Compare a change's figures with those of
/// the same machine and the same kind of build: a release is NativeAOT, which runs without the JIT's profile and is
/// slower than <c>dotnet run</c> on the loops (docs/tools-reference.md).
/// </summary>
internal static class VmBenchCommand
{
    private const int Immediate = 0, GlobalInt = 3, LocalInt = 9, LocalPointer = 12;
    private const int Runs = 7;
    private const long Iterations = 1_000_000;

    public static int Run(GameProfileManifest profile, OpcodeTable table, Sys4ScriptProvider provider, EngineBuild build)
    {
        var options = new VmOptions(MaxSteps: 100_000_000);
        foreach (var (name, script) in new[]
                 {
                     ("global ints", Loop(table, GlobalInt, array: false)),
                     ("local ints", Loop(table, LocalInt, array: false)),
                     ("array by pointer", Loop(table, GlobalInt, array: true)),
                 })
            Report(name, () => Time(
                new VirtualMachine(script, table, new HeadlessWaits(), options, provider, build: build)));

        // As `play --boot` runs them: one VM a table, over one session's cells.
        if (profile.DirectSceneDiagnostics?.DataTableBootstrapScripts is { IsDefaultOrEmpty: false } tables)
        {
            var scripts = tables.Select(provider.RequireByName).ToList();
            Report("boot tables", () =>
            {
                var memory = new ScriptMemory();
                var total = (Steps: 0L, Milliseconds: 0.0);
                foreach (Script script in scripts)
                {
                    var (steps, milliseconds) = Time(new VirtualMachine(script, table, new HeadlessWaits(),
                        new VmOptions(HaltAtWaitForInput: false), provider, build: build, memory: memory));
                    total = (total.Steps + steps, total.Milliseconds + milliseconds);
                }
                return total;
            });
        }
        return 0;
    }

    private static (long Steps, double Milliseconds) Time(VirtualMachine vm)
    {
        long start = Stopwatch.GetTimestamp();
        vm.Run();
        return (vm.Steps, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }

    private static void Report(string name, Func<(long Steps, double Milliseconds)> run)
    {
        run();
        var best = (Steps: 0L, Milliseconds: double.MaxValue);
        for (int i = 0; i < Runs; i++)
        {
            var one = run();
            if (one.Milliseconds < best.Milliseconds) best = one;
        }
        Console.WriteLine($"{name,-18}{best.Steps,10} instructions{best.Milliseconds,8:f1} ms"
                          + $"{best.Milliseconds * 1e6 / best.Steps,7:f1} ns each");
    }

    /// <summary>A counted loop of six instructions: three of work on the cells, the count, the compare and the jump.
    /// </summary>
    private static Script Loop(OpcodeTable table, int bank, bool array)
    {
        Operand Cell(int address) => new(bank, address);
        static Operand Value(long value) => new(Immediate, value);
        int Op(string label) => table.ByLabel(label) ?? throw new InvalidOperationException($"no opcode {label}");
        const int counter = 0x100, sum = 0x101, scratch = 0x102, index = 0x103, less = 0x104, cells = 0x4000;
        var pointer = new Operand(LocalPointer, 1);
        var code = new List<(int, Operand[])>
        {
            (Op("mov"), [Cell(counter), Value(0)]),
            (Op("mov"), [Cell(sum), Value(0)]),
            (Op("add"), [Cell(sum), Cell(sum), Cell(counter)]),
        };
        const int head = 10;   // past the two movs, of an opcode and two operands of two dwords each
        if (array)
        {
            code.Add((Op("lookup-array"), [pointer, new Operand(GlobalInt, cells), Cell(index)]));
            code.Add((Op("mov"), [pointer, Cell(sum)]));
        }
        else
        {
            code.Add((Op("mov"), [Cell(scratch), Cell(sum)]));
            code.Add((Op("add"), [Cell(index), Cell(scratch), Value(7)]));
        }
        code.Add((Op("add"), [Cell(counter), Cell(counter), Value(1)]));
        code.Add((Op("lt"), [Cell(less), Cell(counter), Value(Iterations)]));
        code.Add((Op("jcc"), [Cell(less), Value(head), Value(0xffffffff)]));
        code.Add((Op("exit"), []));
        return ScriptAssembler.Assemble(table, "BENCH.BIN", code, []);
    }
}
