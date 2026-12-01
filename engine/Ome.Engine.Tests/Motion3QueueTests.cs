using System;
using System.Globalization;
using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Moc3;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;
using static Ome.Engine.Tests.Moc3TestWriter;

namespace Ome.Engine.Tests;

// AGE 4.85Q's motions (cubism3 design §2.3, §3.3; Moc3/Motion3Queue.cs, Model/GfxState.Live2DCubism3.cs): the queue's
// start, fades, loop and order as native's code runs them, and the wrapper's update around it. Every expected value is
// computed in floats as native computes it.
public sealed class Motion3QueueTests
{
    // Two parameters, A and B, in [-10, 10] with defaults of 0, and one mesh, which no binding moves.
    private static Moc3Model TwoParameters()
    {
        var w = new Moc3TestWriter();
        w.Parameters.Add(new Parameter("A", -10f, 10f, 0f));
        w.Parameters.Add(new Parameter("B", -10f, 10f, 0f));
        w.Bindings.Add(new());
        w.Parts.Add(new("Part", 0, [500f]));
        w.Meshes.Add(new("Mesh", 0, 0, -1, [0f, 0f, 1f, 0f, 0f, 1f], [0, 1, 2],
                         [new MeshKeyform(1f, 500f, [0f, 0f, 0.25f, 0f, 0f, 0.25f])]));
        return Moc3Reader.Read(w.Build(), "test");
    }

    // A motion of one linear curve from (0, 0) to (duration, end) on the parameter of that id.
    private static Motion3 Linear(string id, float duration, float end, bool loop = false, string target = "Parameter",
                                  string curveFades = "")
        => Motion3Reader.Read(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture,
            $"{{\"Meta\": {{\"Duration\": {duration}, \"Fps\": 30, \"Loop\": {(loop ? "true" : "false")}, " +
            $"\"CurveCount\": 1, \"TotalSegmentCount\": 1, \"TotalPointCount\": 2}}, \"Curves\": [" +
            $"{{\"Target\": \"{target}\", \"Id\": \"{id}\"{curveFades}, " +
            $"\"Segments\": [0, 0, 0, {duration}, {end}]}}]}}")),
            "test");

    private static Motion3Playback Play(Motion3 motion, float fadeIn = 0f, float fadeOut = 0f, bool loop = false)
        => new(motion) { FadeInTime = fadeIn, FadeOutTime = fadeOut, Loop = loop };

    private static float A(Moc3Pose pose) => pose.ParameterValues[0];
    private static float B(Moc3Pose pose) => pose.ParameterValues[1];

    [Fact]
    public void AMotionStartsAtItsFirstUpdateAndFinishesAtItsDuration()
    {
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 2f, 4f)));

        queue.Update(pose, 0.5f);                                 // starts at 0.5: the curve's time is 0
        Assert.Equal(0f, A(pose));
        queue.Update(pose, 1f);
        Assert.Equal(2f, A(pose));
        Assert.False(queue.IsFinished);
        queue.Update(pose, 1f);                                   // its duration: the last value, and it is deleted

        Assert.Equal(4f, A(pose));
        Assert.Equal((0, true, 2.5f), (queue.Count, queue.IsFinished, queue.Time));
    }

    [Fact]
    public void ALoopingMotionWrapsItsTimeAndStartsAgainAtItsDuration()
    {
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 2f, 4f), loop: true));

        queue.Update(pose, 0.5f);
        queue.Update(pose, 2.5f);                                 // 2.5 seconds in: the curve at 0.5
        Assert.Equal(1f, A(pose));
        queue.Update(pose, 0.25f);                                // it started again at the last update
        Assert.Equal(0.5f, A(pose));
        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void AWriteIsClampedToTheParametersRange()
    {
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 1f, 40f)));

        queue.Update(pose, 0f);
        queue.Update(pose, 0.5f);

        Assert.Equal(10f, A(pose));
    }

    [Fact]
    public void TheFadeInWeighsTheMotionFromItsSource()
    {
        var pose = new Moc3Pose(TwoParameters());
        pose.SetParameter(0, 1f);
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 4f, 8f), fadeIn: 1f));

        queue.Update(pose, 0.25f);                                // its first update: a weight of 0
        Assert.Equal(1f, A(pose));
        queue.Update(pose, 0.25f);

        float weight = 0.5f - (float)Math.Cos(MathF.PI * 0.25f) * 0.5f;
        Assert.Equal((0.5f - 1f) * weight + 1f, A(pose));
    }

    [Fact]
    public void ACurvesOwnFadeInReplacesTheMotions()
    {
        var pose = new Moc3Pose(TwoParameters());
        pose.SetParameter(0, 1f);
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 4f, 8f, curveFades: ", \"FadeInTime\": 0.5"), fadeIn: 4f));

        queue.Update(pose, 0f);
        queue.Update(pose, 0.25f);

        // The curve's half second, not the motion's four; the motion's weight and its fade-out, both 1, beside it.
        float weight = 0.5f - (float)Math.Cos(MathF.PI * 0.5f) * 0.5f;
        Assert.Equal((0.5f - 1f) * 1f * weight * 1f + 1f, A(pose));
    }

    [Fact]
    public void ANewMotionEndsTheOldOneASecondOnWhateverItsFadeOut()
    {
        // The end a fade-out request sets is the time plus 1 when the entry's fade-out is not 0 (native passes that
        // comparison where the fade-out belongs), so a fade-out of a quarter second fades over the last quarter of a
        // second.
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 2f, 8f), fadeOut: 0.25f, loop: true));
        queue.Update(pose, 0.5f);
        queue.Start(Play(Linear("B", 2f, 8f)));

        queue.Update(pose, 0.5f);                                 // 1.0: the old one's end becomes 2.0
        Assert.Equal((2f, 0f), (A(pose), B(pose)));
        queue.Update(pose, 0.5f);                                 // 1.5: still at its full weight
        Assert.Equal((4f, 2f), (A(pose), B(pose)));
        queue.Update(pose, 0.375f);                               // 1.875: half way through its fade
        Assert.Equal((5.5f - 4f) * Motion3.EaseSine(0.5f) + 4f, A(pose));
        Assert.Equal(2, queue.Count);
        float a = A(pose);
        queue.Update(pose, 0.25f);                                // 2.125: past its end, deleted

        Assert.Equal(a, A(pose));
        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void AnOldMotionWithNoFadeOutEndsAtTheUpdateAfterTheStart()
    {
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 2f, 8f), loop: true));
        queue.Update(pose, 0.5f);
        queue.Start(Play(Linear("B", 2f, 8f)));

        queue.Update(pose, 0.5f);                                 // its end becomes this update's time
        Assert.Equal(2, queue.Count);
        queue.Update(pose, 0.5f);

        Assert.Equal(1, queue.Count);
        Assert.Equal(4f, A(pose));
    }

    [Fact]
    public void AnUnknownIdAndAPartOpacityCurveGoToTheSideTable()
    {
        // A part opacity curve is written as the parameter of its id, which a part's id is not.
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("Part", 1f, 0.5f, target: "PartOpacity")));
        queue.Start(Play(Linear("Nothing", 1f, 3f)));

        queue.Update(pose, 0f);
        queue.Update(pose, 1f);

        Assert.Equal((0f, 0f), (A(pose), B(pose)));
        pose.Update();
        Assert.Equal(1f, pose.MeshOpacities[0]);                  // the part's opacity is still 1
        int index = pose.ParameterIndex("Nothing");
        Assert.Equal((3, 3f), (index, pose.GetParameter(index)));
    }

    [Fact]
    public void StoppingEmptiesTheQueueAndKeepsTheParameters()
    {
        var pose = new Moc3Pose(TwoParameters());
        var queue = new Motion3Queue();
        queue.Start(Play(Linear("A", 2f, 4f), loop: true));
        queue.Update(pose, 0f);
        queue.Update(pose, 1f);

        queue.StopAll();
        queue.Update(pose, 0.5f);

        Assert.Equal((0, true, 2f, 1.5f), (queue.Count, queue.IsFinished, A(pose), queue.Time));
    }

    // ---- the wrapper ----

    private static GfxState.Live2DCubism3Model Slot(GfxState gfx)
    {
        gfx.LoadLive2DCubism3Model(0, 1, TwoParameters());
        return gfx.TryGetLive2DSlot(0)!.Cubism3!;
    }

    [Fact]
    public void TheLoadsOverridesBecomeTheMotionsFadesAndOp0x352ChangesThem()
    {
        var gfx = new GfxState();
        GfxState.Live2DCubism3Model model = Slot(gfx);
        Motion3 motion = Linear("A", 2f, 4f);                       // the file's fades: a second each
        gfx.SetLive2DCubism3FadeOverride(0, 1, 250);

        gfx.LoadLive2DCubism3Motion(0, 2, 0, true, motion);
        Motion3Playback a = model.PlaybackA!;
        Assert.Equal((0f, 0.25f, true), (a.FadeInTime, a.FadeOutTime, a.Loop));
        gfx.LoadLive2DCubism3Motion(0, 3, 1, true, motion);        // a B never loops
        Assert.False(model.PlaybackB!.Loop);
        gfx.SetLive2DCubism3FadeOverride(0, 0, 500);

        Assert.Equal((0.5f, 0.5f), (a.FadeInTime, model.PlaybackB.FadeInTime));
        Assert.Equal(2, model.Queue.Count);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void AfterABWithWhich1TheQueueStartsAAgainAndStepsNothing(long which, bool restarts)
    {
        var gfx = new GfxState();
        GfxState.Live2DCubism3Model model = Slot(gfx);
        model.Drawn = true;
        gfx.LoadLive2DCubism3Motion(0, 2, 0, true, Linear("A", 2f, 4f));
        gfx.LoadLive2DCubism3Motion(0, 3, which, false, Linear("B", 0.5f, 2f));
        Moc3Pose pose = model.Pose!;
        GfxState.UpdateLive2DCubism3(model, 0.25f);               // A ends at once (no fade-out); B starts
        GfxState.UpdateLive2DCubism3(model, 0.25f);
        GfxState.UpdateLive2DCubism3(model, 0.5f);                // B ends: the queue has finished
        Assert.True(model.Queue.IsFinished);
        pose.SetParameter(0, 5f);

        GfxState.UpdateLive2DCubism3(model, 0.25f);

        Assert.Equal(5f, A(pose));                                 // no motion wrote
        Assert.Equal(1.25f, model.ModelTime);
        Assert.Equal((restarts ? 1 : 0, restarts ? 1f : 1.25f), (model.Queue.Count, model.Queue.Time));
        GfxState.UpdateLive2DCubism3(model, 0.25f);
        Assert.Equal(restarts ? 0f : 5f, A(pose));                 // A from its start
    }

    [Fact]
    public void Op0x350EmptiesTheQueueAndWhich()
    {
        var gfx = new GfxState();
        GfxState.Live2DCubism3Model model = Slot(gfx);
        gfx.LoadLive2DCubism3Motion(0, 3, 1, false, Linear("B", 0.5f, 2f));

        gfx.StopLive2DCubism3Motions(0);

        Assert.Equal((0, 0L), (model.Queue.Count, model.Which));
    }

    [Fact]
    public void TheSlotStepsAtItsDrawsByTheClockOnceForEachValue()
    {
        var gfx = new Graphics(null, new FrameClock(), new Sys4LogicalCanvas(64, 64)) { Live2DCubism3 = true }.State;
        GfxState.Live2DCubism3Model model = Slot(gfx);
        gfx.LoadLive2DTexture(0, 0, 0x99);
        gfx.SetLive2DModelSlot(10, 0);
        gfx.LoadLive2DCubism3Motion(0, 2, 0, true, Linear("A", 2f, 4f));

        gfx.SnapshotVisibleObjects(1000);                         // the first draw marks it drawn and steps nothing
        Assert.Equal((true, 0f, 0f), (model.Drawn, model.Queue.Time, A(model.Pose!)));
        gfx.SnapshotVisibleObjects(1500);
        gfx.SnapshotVisibleObjects(1500);
        gfx.SnapshotVisibleObjects(1200);

        Assert.Equal(0.5f, model.Queue.Time);
        Assert.Equal(0f, A(model.Pose!));                          // the motion's first update: its start
        gfx.SnapshotVisibleObjects(2000);
        Assert.Equal(1f, A(model.Pose!));
    }
}
