using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

public class TimedCallbackOpsTests
{
    private const int T_IMM = 0, T_GINT = 3;
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static Operand I(long value) => new(T_IMM, value);
    private static Operand G(int address) => new(T_GINT, address);

    private sealed class ClockHost(long overshootMs = 0) : RecordingWaits
    {
        private long _now;
        public override long InputClockMilliseconds => _now;

        public override void Sleep(long duration)
        {
            base.Sleep(duration);
            _now += duration + overshootMs;
        }
    }

    private sealed class NonPresentingClockHost : RecordingWaits
    {
        private long _now;
        public override long InputClockMilliseconds => _now;

        public override void Sleep(long duration)
            => throw new InvalidOperationException("Timed callback pacing used presentation-capable sleep.");

        public override void WaitForTimedCallbackDeadline(long duration)
        {
            TimedCallbackWaitDurations.Add(duration);
            _now += duration;
        }
    }

    private static Script BuildTwoEventSequence()
        => ScriptAssembler.Assemble(Table, "TIMED_CALLBACKS",
            new List<(int, Operand[])>
            {
                (0xd3, Array.Empty<Operand>()),                  // 0
                (0xd4, new[] { I(10), I(3), I(14), I(22) }),   // 1: two events + look-ahead sentinel
                (0xd5, new[] { I(-1) }),                        // 10
                (0x2, Array.Empty<Operand>()),                   // 13
                (0x50, new[] { G(0x100), G(0x100), I(1) }),    // 14: on-time callback
                (0x5, Array.Empty<Operand>()),                   // 21: ret
                (0x50, new[] { G(0x101), G(0x101), I(1) }),    // 22: catch-up callback
                (0x5, Array.Empty<Operand>()),                   // 29: ret
            }, Array.Empty<string>());

    [Fact]
    public void RelativeSequenceRunsEveryPrimaryCallbackAtItsDeadline()
    {
        var host = new ClockHost();
        var vm = new VirtualMachine(BuildTwoEventSequence(), Table, host);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);
        Assert.Equal(0, vm.Globals.GetValueOrDefault(0x101));
        Assert.Equal(new long[] { 10, 10 }, host.SleptDurations);
        Assert.Equal(new long[] { 10, 10 }, host.TimedCallbackWaitDurations);
    }

    [Fact]
    public void SequenceUsesCatchUpTargetWhenTheFollowingDeadlineHasPassed()
    {
        // The first entry's wait ends at 35 ms, past the sentinel's 30. The first entry itself is on time: AGE compares
        // the second's deadline with the time it read before that wait.
        var host = new ClockHost(overshootMs: 25);
        var vm = new VirtualMachine(BuildTwoEventSequence(), Table, host);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(1, vm.Globals[0x100]);
        Assert.Equal(1, vm.Globals[0x101]);
        Assert.Equal(new long[] { 10 }, host.SleptDurations);
        Assert.Equal(new long[] { 10 }, host.TimedCallbackWaitDurations);
    }

    [Fact]
    public void SequencePacingDoesNotUsePresentationCapableScriptSleep()
    {
        var host = new NonPresentingClockHost();
        var vm = new VirtualMachine(BuildTwoEventSequence(), Table, host);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(new long[] { 10, 10 }, host.TimedCallbackWaitDurations);
        Assert.Empty(host.SleptDurations);
    }

    /// <summary>A click arrives while the sequence waits (<paramref name="clickAtWait"/>, 0 the first): the frontend holds
    /// it in the input latch, as nothing polls but timed_callback_sequence_tick.</summary>
    private sealed class ClickDuringWaitHost(int clickAtWait = 0) : RecordingWaits
    {
        private long _now;
        public VirtualMachine? Vm;
        public override long InputClockMilliseconds => _now;

        public override void WaitForTimedCallbackDeadline(long duration)
        {
            if (TimedCallbackWaitDurations.Count == clickAtWait) Vm!.HoldTriggers(1 << VirtualMachine.AdvanceAction);
            TimedCallbackWaitDurations.Add(duration);
            _now += duration;
        }
    }

    private static Script BuildSequenceWithAbort(long abortOffset, int entries = 3, int intervalMs = 10)
        => ScriptAssembler.Assemble(Table, "TIMED_CALLBACK_ABORT",
            new List<(int, Operand[])>
            {
                (0xd3, Array.Empty<Operand>()),                  // 0
                (0xd4, new[] { I(intervalMs), I(entries), I(14), I(22) }),   // 1: the events + look-ahead sentinel
                (0xd5, new[] { I(abortOffset) }),               // 10
                (0x2, Array.Empty<Operand>()),                   // 13
                (0x50, new[] { G(0x100), G(0x100), I(1) }),    // 14: on-time callback
                (0x5, Array.Empty<Operand>()),                   // 21: ret
                (0x50, new[] { G(0x101), G(0x101), I(1) }),    // 22: catch-up callback
                (0x5, Array.Empty<Operand>()),                   // 29: ret
                (0x50, new[] { G(0x102), G(0x102), I(1) }),    // 30: the abort target
                (0x2, Array.Empty<Operand>()),                   // 37
            }, Array.Empty<string>());

    [Fact]
    public void ATriggerDuringASequenceWithoutAnAbortPcIsTakenAndDropped()
    {
        var host = new ClickDuringWaitHost();
        var vm = new VirtualMachine(BuildSequenceWithAbort(-1), Table, host);
        host.Vm = vm;

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);   // both entries still run
        Assert.Equal(0, vm.Globals.GetValueOrDefault(0x102));
        Assert.Equal(0, vm.HeldTriggers);     // the sequence's poll took the click: no later reveal sees it
    }

    // The tick polls before it looks at the entry, and an entry due within 50 ms runs even so: the click during the
    // first entry's wait lets that entry and the next one run, and the second's ret goes to the abort pc.
    [Fact]
    public void ATriggerDuringASequenceReturnsTheNextDueEntryToTheAbortPc()
    {
        var host = new ClickDuringWaitHost();
        var vm = new VirtualMachine(BuildSequenceWithAbort(30, entries: 6), Table, host);
        host.Vm = vm;

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);   // of five
        Assert.Equal(1, vm.Globals[0x102]);
        Assert.Equal(new long[] { 10, 10 }, host.TimedCallbackWaitDurations);
        Assert.Equal(0, vm.HeldTriggers);
    }

    // 50 ms or more before an entry the tick only polls, so a click during a long wait aborts at once.
    [Fact]
    public void ATriggerDuringALongWaitAbortsAtOnce()
    {
        var host = new ClickDuringWaitHost(clickAtWait: 2);
        var vm = new VirtualMachine(BuildSequenceWithAbort(30, intervalMs: 1000), Table, host);
        host.Vm = vm;

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(0, vm.Globals.GetValueOrDefault(0x100));   // no entry ran
        Assert.Equal(1, vm.Globals[0x102]);
        Assert.Equal(new long[] { 10, 10, 10 }, host.TimedCallbackWaitDurations);
    }

    [Fact]
    public void ALongWaitEndsAtItsDeadline()
    {
        var host = new ClockHost();
        var vm = new VirtualMachine(BuildSequenceWithAbort(30, intervalMs: 1003), Table, host);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);
        Assert.Equal(2006, host.InputClockMilliseconds);
        Assert.Equal(2006, host.TimedCallbackWaitDurations.Sum());
    }

    // A host whose clock stands still (a bare recording host) comes to every entry too.
    [Fact]
    public void ALongWaitEndsWhereTheClockStandsStill()
    {
        var vm = new VirtualMachine(BuildSequenceWithAbort(30, intervalMs: 1000), Table, new RecordingWaits());

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);
    }

    [Fact]
    public void ATriggerHeldBeforeTheSequenceStartsIsFlushed()
    {
        var host = new ClockHost();
        var vm = new VirtualMachine(BuildSequenceWithAbort(30), Table, host);
        vm.HoldTriggers(1 << VirtualMachine.AdvanceAction);   // op 0xd5 at cursor 0 runs input_flush_action_triggers

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(2, vm.Globals[0x100]);
        Assert.Equal(0, vm.Globals.GetValueOrDefault(0x102));
    }

    // ---- op 0xd6 (AGE 3.37C) ----

    /// <summary>A sequence of these appends, each an op 0xd6 or, with four operands, an op 0xd4: the callbacks in the
    /// order they ran, a letter each, and the waits between them. A callback operand is a letter's number, or -1.</summary>
    private static (string Ran, long[] Waits) RunSequence(params int[][] appends)
    {
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288");
        const int CallbackLength = 7 + 7 + 1, Letters = 3;
        int callbacks = 1 + appends.Sum(operands => 1 + 2 * operands.Length) + 3 + 1;
        var code = new List<(int, Operand[])> { (0xd3, []) };
        foreach (int[] operands in appends)
            code.Add((operands.Length == 6 ? 0xd6 : 0xd4, operands.Select((value, i) => I(
                i >= operands.Length - 2 && value >= 0 ? callbacks + value * CallbackLength : value)).ToArray()));
        code.Add((0xd5, [I(-1)]));
        code.Add((0x2, []));
        for (int letter = 0; letter < Letters; letter++)
            code.AddRange([(0x52, [G(0x100), G(0x100), I(10)]), (0x50, [G(0x100), G(0x100), I(letter + 1)]), (0x5, [])]);
        var host = new ClockHost();
        var vm = new VirtualMachine(ScriptAssembler.Assemble(table, "TIMED", code, []), table, host,
                                    build: EngineBuilds.Age337C);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        string ran = vm.Globals.GetValueOrDefault(0x100).ToString();
        return (string.Concat(ran.Where(digit => digit != '0').Select(digit => (char)('a' + digit - '1'))),
                host.TimedCallbackWaitDurations.ToArray());
    }

    [Fact]
    public void RunsOfCallbacksWithStartsOfTheirOwnAreLaidOverEachOther()
    {
        // a at 5, 25 and 45; b at 15 and 30, added after it; the last entry in time, a's, only closes the sequence.
        (string ran, long[] waits) = RunSequence([5, 20, 3, 0, 0, 0], [15, 15, 2, 0, 1, 1]);
        Assert.Equal("abab", ran);
        Assert.Equal([5, 10, 10, 5], waits);
    }

    [Fact]
    public void WithoutAStartACallbackFollowsTheLastOneAdded()
    {
        // As LOGO chains its parts: a at 0 and 10, b at 15, a pause to 30 that calls nothing, c at 40.
        (string ran, long[] waits) = RunSequence([0, 10, 2, 100, 0, 0], [-1, 5, 1, 100, 1, 1], [-1, 15, 1, 100, -1, -1],
                                                 [-1, 10, 2, 100, 2, 2]);
        Assert.Equal("aabc", ran);
        Assert.Equal([10, 5, 15, 10], waits);
        // Without anything before it, it stands an interval after the start, as op 0xd4's first does.
        Assert.Equal([7], RunSequence([-1, 7, 2, 0, 0, 0]).Waits);
    }

    [Fact]
    public void OfTwoCallbacksAtOneTimeTheLowerPriorityRunsFirst()
    {
        Assert.Equal("ba", RunSequence([10, 0, 1, 100, 0, 0], [10, 0, 1, 0, 1, 1], [20, 0, 1, 0, 2, 2]).Ran);
        // Op 0xd4's have priority 100, and equal ones run as they were added.
        Assert.Equal("cba", RunSequence([10, 1, 1, 0], [10, 0, 1, 100, 0, 0], [10, 0, 1, 99, 2, 2],
                                        [20, 0, 1, 0, 2, 2]).Ran);
    }

    /// <summary>VirtualMachine.MaxScriptRunLength (internal to Ome.Engine): the most entries the schedule holds.</summary>
    private const int MaxScriptRunLength = 1 << 20;

    // The schedule holds at most the run limit: one append past it, or appends that together pass it, halt.
    [Theory]
    [InlineData(new[] { MaxScriptRunLength + 1 }, "timed-callback-count-too-large:1048577")]
    [InlineData(new[] { MaxScriptRunLength / 2, MaxScriptRunLength / 2, 1 }, "timed-callback-count-too-large:1")]
    public void AppendsPastTheRunLimitHalt(int[] counts, string reason)
    {
        var ops = new List<(int, Operand[])> { (0xd3, Array.Empty<Operand>()) };
        foreach (int count in counts) ops.Add((0xd4, new[] { I(10), I(count), I(0), I(0) }));
        ops.Add((0x55, new[] { G(0x103), I(1) }));
        ops.Add((0x2, Array.Empty<Operand>()));
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "TIMED_LIMIT", ops, Array.Empty<string>()), Table,
                                    new ClockHost());

        vm.Run();

        Assert.Equal(reason, vm.HaltReason);
        Assert.False(vm.Globals.ContainsKey(0x103));
    }
}
