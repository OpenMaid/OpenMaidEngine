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
        collection.LeftWait();
        clock.Advance(149);

        Assert.False(collection.AtWait());
        Assert.Equal(0, calls());
        Assert.Empty(records);
    }

    [Fact]
    public void ALoadCollectsAtItsWaitAndSaysHowLongEachTook()
    {
        var (collection, clock, records, calls) = Rig(collectMs: 40);
        collection.LeftWait();
        clock.Advance(312);

        Assert.True(collection.AtWait());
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
        collection.LeftWait();
        clock.Advance(300);
        Assert.True(collection.AtWait());

        collection.LeftWait();
        clock.Advance(270);
        Assert.False(collection.AtWait());

        clock.Advance(5000 - 270 - 1 - 200);
        collection.LeftWait();
        clock.Advance(200);
        Assert.False(collection.AtWait());   // a stretch of 200 ms, 4,999 ms after the collection ended

        clock.Advance(1);
        Assert.True(collection.AtWait());
        Assert.Equal(2, calls());
    }

    [Fact]
    public void TheWaitsCollectAfterAStretchWithoutOne()
    {
        // Through the native, on this thread alone and on the test's clocks: the test thread is the engine thread, and
        // the collection reads the test's time. Each sleep is 16 ms of the frame clock, which no frame moves here: a
        // wait reads the collection's time as it starts, and that read moves the frame clock past the sleep's end, so
        // every sleep waits once (its wait times out) and then ends. A sleep after 400 ms without a wait collects
        // before it waits; a second sleep straight after does not, its stretch being nothing.
        // (A thread that moved the frame clock beside this one could move it between a sleep's reading of its end and
        // its first look at the clock, and the sleep then never waited: the test failed about once in many runs.)
        int calls = 0;
        var time = new Clock { Now = 1_000_000_000 };
        var rig = new AudioRig();
        using var locator = new PageLocatorState("SC0000", null);
        InputAndWaits waits = HeadlessNativesTests.Waits(locator, rig.Clock, audio: rig);
        waits.LoadCollection = new LoadCollection(
            loadStretch: TimeSpan.FromMilliseconds(300), interval: TimeSpan.Zero, collect: () => calls++,
            timestamp: () =>
            {
                rig.Clock.Advance(0.016);
                return time.Now;
            });

        waits.Sleep(16);
        Assert.Equal(0, calls);

        time.Advance(400);   // the load: no wait for 400 ms
        waits.Sleep(16);
        Assert.Equal(1, calls);

        waits.Sleep(16);
        Assert.Equal(1, calls);
    }
}
