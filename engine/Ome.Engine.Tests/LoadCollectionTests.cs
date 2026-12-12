using System.Diagnostics;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Natives;
using Xunit;

/// <summary>
/// The collection at a load (memory check notes §2.6): a stretch of at least <see cref="LoadCollection.LoadStretch"/>
/// without a wait is a load, and the next wait collects before it presents; a load that waits partway collects once.
/// </summary>
public class LoadCollectionTests
{
    private sealed class Clock
    {
        public long Now;
        public void Advance(double ms) => Now += (long)(ms * Stopwatch.Frequency / 1000.0);
        public long Ticks(double ms) => (long)(ms * Stopwatch.Frequency / 1000.0);
    }

    private static (LoadCollection Collection, Clock Clock, List<LoadCollectionRecord> Records, Func<int> Calls) Rig(
        double collectMs = 40)
    {
        var clock = new Clock { Now = 1_000_000_000 };
        var records = new List<LoadCollectionRecord>();
        int calls = 0;
        var collection = new LoadCollection(records.Add, TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(5),
                                            collect: () => { calls++; clock.Advance(collectMs); },
                                            timestamp: () => clock.Now);
        return (collection, clock, records, () => calls);
    }

    [Fact]
    public void AStretchShorterThanALoadDoesNotCollect()
    {
        var (collection, clock, records, calls) = Rig();
        long left = clock.Now;
        clock.Advance(149);

        Assert.False(collection.AtWait(left));
        Assert.Equal(0, calls());
        Assert.Empty(records);
    }

    [Fact]
    public void ALoadCollectsAtItsWaitAndSaysHowLongEachTook()
    {
        var (collection, clock, records, calls) = Rig(collectMs: 40);
        long left = clock.Now;
        clock.Advance(312);

        Assert.True(collection.AtWait(left));
        Assert.Equal(1, calls());
        Assert.Equal(1, collection.Count);
        LoadCollectionRecord record = Assert.Single(records);
        Assert.Equal(312, record.StretchMs, precision: 3);
        Assert.Equal(40, record.CollectMs, precision: 3);
    }

    [Fact]
    public void ALoadThatWaitsPartwayCollectsOnce()
    {
        // A save's load: its first part, a presentation, then the restored scene's part. Only the first collects; a
        // load more than the interval after the collection's end collects again.
        var (collection, clock, _, calls) = Rig(collectMs: 40);
        long left = clock.Now;
        clock.Advance(300);
        Assert.True(collection.AtWait(left));

        left = clock.Now;
        clock.Advance(270);
        Assert.False(collection.AtWait(left));

        clock.Advance(5000 - 270 - 1);
        left = clock.Now - clock.Ticks(200);
        Assert.False(collection.AtWait(left));   // 4,999 ms after the collection ended

        clock.Advance(1);
        Assert.True(collection.AtWait(left));
        Assert.Equal(2, calls());
    }

    [Fact]
    public void TheWaitsCollectAfterAStretchWithoutOne()
    {
        // Through the native: the test thread is the engine thread. A sleep after 400 ms of work collects before it
        // waits; a second sleep straight after does not, its stretch being the moment between the two.
        int calls = 0;
        var rig = new AudioRig();
        using var locator = new PageLocatorState("SC0000", null);
        InputAndWaits waits = HeadlessNativesTests.Waits(locator, rig.Clock, audio: rig);
        waits.LoadCollection = new LoadCollection(loadStretch: TimeSpan.FromMilliseconds(300),
                                                  interval: TimeSpan.Zero, collect: () => calls++);
        var stop = new CancellationTokenSource();
        Task frames = Task.Run(() =>
        {
            while (!stop.IsCancellationRequested)
            {
                rig.Clock.Advance(0.016);
                waits.PulseFrame();
                Thread.Sleep(1);
            }
        });
        try
        {
            waits.Sleep(16);
            int afterFirstSleep = calls;
            Thread.Sleep(400);   // the load: no wait for 400 ms
            waits.Sleep(16);
            Assert.Equal(afterFirstSleep + 1, calls);
            waits.Sleep(16);
            Assert.Equal(afterFirstSleep + 1, calls);
        }
        finally
        {
            stop.Cancel();
            frames.Wait();
        }
    }
}
