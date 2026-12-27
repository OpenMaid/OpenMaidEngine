using Ome.Engine.Hosting;
using Xunit;

public class FrameClockTests
{
    [Fact]
    public void Advance_AtSpeed1_AddsRealMilliseconds()
    {
        var c = new FrameClock();               // Speed defaults to 1.0
        c.Advance(0.016);                        // one ~60fps frame
        Assert.Equal(16, c.NowMs);
    }

    [Fact]
    public void Advance_ScalesBySpeed()
    {
        var c = new FrameClock { Speed = 4.0 };
        c.Advance(0.016);
        Assert.Equal(64, c.NowMs);               // 4x virtual time
    }

    [Fact]
    public void Advance_RetainsFractionalMillisecondsAtSlowSpeed()
    {
        var c = new FrameClock { Speed = 0.1 };
        for (int i = 0; i < 10; i++) c.Advance(1.0 / 144.0);
        Assert.Equal(6, c.NowMs);
    }

    // ---- Real-time mode: the Godot host's clock, read between frames as native reads timeGetTime. ----

    /// <summary>A timer of 1,000,000 ticks a second that moves only when a test moves it: no pause of the machine
    /// between two reads can change a result.</summary>
    private sealed class ManualTime : TimeProvider
    {
        private long _ticks = 123_456_789;
        public override long TimestampFrequency => 1_000_000;
        public override long GetTimestamp() => _ticks;
        public void Pass(double milliseconds) => _ticks += (long)(milliseconds * 1000);
    }

    [Fact]
    public void RealTime_AdvancesWithoutFrames()
    {
        var c = FrameClock.StartRealTime();
        Assert.True(c.IsRealTime);
        System.Threading.Thread.Sleep(30);
        Assert.True(c.NowMs >= 20);
    }

    [Fact]
    public void RealTime_CountsTheTimersMilliseconds()
    {
        var time = new ManualTime();
        var c = FrameClock.StartRealTime(time);
        Assert.Equal(0, c.NowMs);
        time.Pass(30.75);
        Assert.Equal(30, c.NowMs);
        time.Pass(0.25);
        Assert.Equal(31, c.NowMs);
    }

    [Fact]
    public void RealTime_IgnoresAdvance()
    {
        var c = FrameClock.StartRealTime(new ManualTime());
        c.Advance(10.0);
        Assert.Equal(0, c.NowMs);
    }

    [Fact]
    public void RealTime_SpeedChangeKeepsTheTimeContinuous()
    {
        var time = new ManualTime();
        var c = FrameClock.StartRealTime(time);
        time.Pass(20);
        c.Speed = 8.0;
        Assert.Equal(20, c.NowMs);    // no jump: the anchor is rebased, not rescaled
        time.Pass(20);
        Assert.Equal(180, c.NowMs);   // 20 real ms at 8x
    }

    [Fact]
    public void RealTime_NeverGoesBackwards()
    {
        var c = FrameClock.StartRealTime();
        long previous = c.NowMs;
        for (int i = 0; i < 10_000; i++)
        {
            if (i == 5_000) c.Speed = 0.05;
            long now = c.NowMs;
            Assert.True(now >= previous);
            previous = now;
        }
    }

    [Fact]
    public void RealMillisecondsUntil_FrameSteppedWaitsForFrames()
    {
        var c = new FrameClock();
        c.Advance(0.100);
        Assert.Equal(0, c.RealMillisecondsUntil(100, 50));
        Assert.Equal(50, c.RealMillisecondsUntil(101, 50));   // only a frame moves it
    }

    [Fact]
    public void RealMillisecondsUntil_RealTimeWakesAtTheDeadline()
    {
        var time = new ManualTime();
        var c = FrameClock.StartRealTime(time);
        time.Pass(100);
        Assert.Equal(0, c.RealMillisecondsUntil(99, 50));
        Assert.Equal(0, c.RealMillisecondsUntil(100, 50));
        Assert.Equal(50, c.RealMillisecondsUntil(10_100, 50));
        Assert.Equal(0, c.RealMillisecondsUntil(10_100, 0));   // a wait that only polls
        c.Speed = 4.0;
        Assert.Equal(10, c.RealMillisecondsUntil(140, 50));   // 40 virtual ms = 10 real
        time.Pass(9);
        Assert.Equal(1, c.RealMillisecondsUntil(140, 50));
        time.Pass(1);
        Assert.Equal(0, c.RealMillisecondsUntil(140, 50));
    }

    [Fact]
    public void WallClockPacer_RateDoesNotDependOnRenderCallbackCount()
    {
        static long Simulate(int callbacks)
        {
            var c = new FrameClock();
            var p = new WallClockOpPacer(c);
            long ops = 0;
            p.OpcodeCompleted(); ops++;
            for (int frame = 0; frame < callbacks; frame++)
            {
                c.Advance(1.0 / callbacks);
                while (p.CanRunNext) { p.OpcodeCompleted(); ops++; }
            }
            return ops;
        }

        long at60 = Simulate(60), at144 = Simulate(144), at240 = Simulate(240);
        Assert.InRange(at60, 198, 202);
        Assert.InRange(at144, 198, 202);
        Assert.InRange(at240, 198, 202);
        Assert.InRange(System.Math.Abs(at60 - at144), 0, 2);
        Assert.InRange(System.Math.Abs(at60 - at240), 0, 2);
    }

    [Fact]
    public void WallClockPacer_ResetDropsParkedTimeCredit()
    {
        var c = new FrameClock();
        var p = new WallClockOpPacer(c);
        p.OpcodeCompleted();
        c.Advance(10);
        p.Reset();
        p.OpcodeCompleted();
        Assert.False(p.CanRunNext);
    }
}
