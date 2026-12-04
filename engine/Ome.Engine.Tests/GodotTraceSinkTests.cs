using Ome.Engine.Diagnostics;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

public class GodotTraceSinkTests
{
    [Fact]
    public void SnapshotRetainsCurrentStackAndBoundedRecentSteps()
    {
        using var locator = new PageLocatorState("SYSTEM4", null);
        var sink = new GodotTraceSink(locator);
        sink.Emit(TraceEvent.FrameEnter("SYSTEM4.BIN", 1, FrameCause.TopScene));
        sink.Emit(TraceEvent.FrameEnter("BTL.BIN", 2, FrameCause.CallScript, 0x2b10));

        for (int index = 0; index < 140; index++)
        {
            var instruction = new Instruction(0x2400 + index, 0x100 + index,
                                              Array.Empty<Operand>());
            sink.Emit(TraceEvent.Step(index, instruction, 1));
        }

        GodotTraceSnapshot snapshot = sink.Snapshot();

        Assert.Equal("BTL.BIN", snapshot.CurrentScript);
        Assert.Equal(0x2400 + 139, snapshot.CurrentOffset);
        Assert.Equal(0x100 + 139, snapshot.CurrentOpcode);
        Assert.Equal(new[] { "SYSTEM4.BIN", "BTL.BIN" }, snapshot.CallStack);
        Assert.Equal(128, snapshot.RecentSteps.Count);
        Assert.Equal(0x2400 + 12, snapshot.RecentSteps[0].Offset);
        Assert.Equal(0x2400 + 139, snapshot.RecentSteps[^1].Offset);
    }

    [Fact]
    public void AReaderOnAnotherThreadSeesWholeStepsInOrder()
    {
        // The engine thread records steps with no lock; the front end's diagnostics read them while it runs. Each step
        // a reader gets must be one step's fields (offset, opcode and depth are equal here), and a snapshot's steps
        // must follow each other with none missing.
        using var locator = new PageLocatorState("SYSTEM4", null);
        var sink = new GodotTraceSink(locator);
        sink.Emit(TraceEvent.FrameEnter("SYSTEM4.BIN", 1, FrameCause.TopScene));
        var instructions = Enumerable.Range(0, 1024)
            .Select(index => new Instruction(index, index, Array.Empty<Operand>())).ToArray();
        const int steps = 5_000_000;
        var writer = new Thread(() =>
        {
            for (int index = 0; index < steps; index++)
                sink.Emit(TraceEvent.Step(index, instructions[index & 1023], index & 1023));
        });
        writer.Start();
        do
        {
            IReadOnlyList<GodotTraceStepSnapshot> recent = sink.Snapshot().RecentSteps;
            Assert.True(recent.Count <= 128);
            for (int index = 0; index < recent.Count; index++)
            {
                Assert.Equal("SYSTEM4.BIN", recent[index].Script);
                Assert.Equal(recent[index].Offset, recent[index].Opcode);
                Assert.Equal(recent[index].Offset, recent[index].Depth);
                if (index > 0) Assert.Equal((recent[index - 1].Offset + 1) & 1023, recent[index].Offset);
            }
            if (sink.LatestStep is { } latest)
            {
                Assert.Equal(latest.Offset, latest.Opcode);
                Assert.Equal(latest.Offset, latest.Depth);
            }
        } while (writer.IsAlive);
        writer.Join();

        GodotTraceSnapshot last = sink.Snapshot();
        Assert.Equal(128, last.RecentSteps.Count);
        Assert.Equal((steps - 1) & 1023, last.CurrentOffset);
        Assert.Equal((steps - 1) & 1023, sink.LatestStep!.Value.Offset);
    }

    [Fact]
    public void HaltSnapshotRetainsDeepestStackBeforeFramesUnwind()
    {
        using var locator = new PageLocatorState("SYSTEM4", null);
        var sink = new GodotTraceSink(locator);
        sink.Emit(TraceEvent.FrameEnter("SYSTEM4.BIN", 1, FrameCause.TopScene));
        sink.Emit(TraceEvent.FrameEnter("FIELD.BIN", 2, FrameCause.CallScript, 0x337d));
        sink.Emit(TraceEvent.FrameEnter("SC0600.BIN", 3, FrameCause.CallScript, 0x1202));
        sink.Emit(TraceEvent.Step(10,
            new Instruction(0x3403, 0x8f, new[] { new Operand(0, 0x6f28) }), 3));

        sink.Emit(TraceEvent.FrameExit("SC0600.BIN", 3, "Halted"));
        sink.Emit(TraceEvent.FrameExit("FIELD.BIN", 2, "Halted"));
        sink.Emit(TraceEvent.FrameExit("SYSTEM4.BIN", 1, "Halted"));

        GodotTraceSnapshot snapshot = Assert.IsType<GodotTraceSnapshot>(sink.HaltSnapshot);
        Assert.Equal("SC0600.BIN", snapshot.CurrentScript);
        Assert.Equal(0x3403, snapshot.CurrentOffset);
        Assert.Equal(new[] { "SYSTEM4.BIN", "FIELD.BIN", "SC0600.BIN" }, snapshot.CallStack);
    }

    [Fact]
    public void FramesALoadUnwoundWithoutExitsLeaveTheStackAtTheNextEnter()
    {
        // A load's restore unwinds the running frames by an exception, so they send no exit (VirtualMachine.Run's
        // NumberedRestoreRequestedException). The next frame entered at depth 1 replaces them all: the stack held one
        // more set of names after every load before (memory check notes §6).
        using var locator = new PageLocatorState("SYSTEM4", null);
        var sink = new GodotTraceSink(locator);
        for (int load = 0; load < 3; load++)
        {
            sink.Emit(TraceEvent.FrameEnter("CALLBACK_LOAD.BIN", 1, FrameCause.SaveRestore));
            sink.Emit(TraceEvent.FrameExit("CALLBACK_LOAD.BIN", 1, "Returned"));
            sink.Emit(TraceEvent.FrameEnter("SYSTEM4.BIN", 1, FrameCause.SaveRestore));
            sink.Emit(TraceEvent.FrameEnter("MAIN.BIN", 2, FrameCause.SaveRestore));
            sink.Emit(TraceEvent.FrameEnter("SN0000.BIN", 3, FrameCause.SaveRestore));
            Assert.Equal(3, sink.ScriptStackDepth);
            Assert.Equal(new[] { "SYSTEM4.BIN", "MAIN.BIN", "SN0000.BIN" }, sink.Snapshot().CallStack);
        }
        // A frame entered deeper keeps the frames under it.
        sink.Emit(TraceEvent.FrameEnter("MES.BIN", 4, FrameCause.CallScript, 0x1234));
        Assert.Equal(new[] { "SYSTEM4.BIN", "MAIN.BIN", "SN0000.BIN", "MES.BIN" }, sink.Snapshot().CallStack);
        // A frame halted by an exception sends no exit either: its stack stays for the failure's report until another
        // frame is entered.
        Assert.Equal(4, sink.ScriptStackDepth);
    }

    [Fact]
    public void CallScriptsKeepTheCountAndEachIdOnce()
    {
        // Every dispatch was queued until the run ended, so a long session's queue grew without end (memory check
        // notes §6). The sink keeps the count and each id once, in the order first seen.
        using var locator = new PageLocatorState("SYSTEM4", null);
        var sink = new GodotTraceSink(locator);
        Assert.Equal(0, sink.CallScripts.Count);
        Assert.Empty(sink.CallScripts.Ids);
        for (int round = 0; round < 1000; round++)
            foreach (long id in new long[] { 0x2b10, 0x337d, 0x2b10, 0x1202 })
                sink.Emit(TraceEvent.CallScript(id, null));
        var (count, ids) = sink.CallScripts;
        Assert.Equal(4000, count);
        Assert.Equal(new long[] { 0x2b10, 0x337d, 0x1202 }, ids);
    }

    [Fact]
    public void StepLimitReportShowsCoordinateFramesHotSitesAndTail()
    {
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var recent = new[]
        {
            new GodotTraceStepSnapshot("FIELD.BIN", 0x100, 0x55, 1),
            new GodotTraceStepSnapshot("FIELD.BIN", 0x107, 0x8e, 1),
            new GodotTraceStepSnapshot("FIELD.BIN", 0x100, 0x55, 1),
        };
        var snapshot = new GodotTraceSnapshot(
            "FIELD.BIN", 0x100, 0x55, 1,
            new[] { "SYSTEM4.BIN", "FIELD.BIN" }, recent);

        string report = StepLimitDiagnosticFormatter.Format(snapshot, table, topSites: 2, tailSteps: 2);

        Assert.Contains("[step-limit] last: FIELD@0x100 op=0x055 mov depth=1", report);
        Assert.Contains("[step-limit] frames: SYSTEM4 > FIELD", report);
        Assert.Contains("2x FIELD@0x100 op=0x055 mov", report);
        Assert.DoesNotContain("SYSTEM4@0x", report);
        Assert.EndsWith("[step-limit]   FIELD@0x100 op=0x055 mov", report);
    }
}
