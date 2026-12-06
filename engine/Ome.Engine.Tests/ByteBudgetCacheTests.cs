using Ome.Engine.Model;
using Xunit;

/// <summary>The bound the port's image and texture caches share (backlog, "The port's image and texture caches never
/// evict").</summary>
public class ByteBudgetCacheTests
{
    [Fact]
    public void TrimDropsTheLeastRecentlyUsedUntilTheCacheIsWithinItsBudget()
    {
        var dropped = new List<string>();
        var cache = new ByteBudgetCache<string, int>(100, (key, _) => dropped.Add(key));
        cache.Set("a", 1, 40);
        cache.Set("b", 2, 40);
        cache.Set("c", 3, 40);
        Assert.True(cache.TryGet("a", out _));   // a is now used later than b

        cache.Trim();

        Assert.Equal(["b"], dropped);
        Assert.Equal(80, cache.Bytes);
        Assert.Equal(1, cache.Trimmed);
        Assert.False(cache.TryGet("b", out _));
        Assert.True(cache.TryGet("a", out int a) && a == 1);
    }

    [Fact]
    public void WhatTheCurrentFrameUsesStaysEvenPastTheBudget()
    {
        var dropped = new List<string>();
        var cache = new ByteBudgetCache<string, int>(50, (key, _) => dropped.Add(key));
        cache.Set("old", 0, 40);
        cache.BeginFrame();
        cache.Set("x", 1, 40);
        cache.Set("y", 2, 40);

        cache.Trim();
        Assert.Equal(["old"], dropped);
        Assert.Equal(80, cache.Bytes);   // over the budget: the frame draws both

        cache.BeginFrame();
        Assert.True(cache.TryGet("y", out _));
        cache.Trim();
        Assert.Equal(["old", "x"], dropped);
        Assert.Equal(40, cache.Bytes);
    }

    [Fact]
    public void WithoutAFrameEveryEntryMayGo()
    {
        var cache = new ByteBudgetCache<int, int>(10);
        cache.Set(1, 1, 20);
        cache.Trim();
        Assert.Equal(0, cache.Count);
        Assert.Equal(0, cache.Bytes);
    }

    [Fact]
    public void SettingAKeyAgainReplacesItsValueAndBytesWithoutDroppingIt()
    {
        var dropped = new List<int>();
        var cache = new ByteBudgetCache<string, int>(100, (_, value) => dropped.Add(value));
        cache.Set("a", 1, 30);
        cache.Set("a", 2, 50);
        Assert.Empty(dropped);
        Assert.Equal(50, cache.Bytes);
        Assert.Equal(1, cache.Count);
        Assert.True(cache.TryGet("a", out int value) && value == 2);
    }

    [Fact]
    public void RemoveRemoveWhereAndClearCallTheDropCallback()
    {
        var dropped = new List<string>();
        var cache = new ByteBudgetCache<string, int>(1000, (key, _) => dropped.Add(key));
        foreach (string key in new[] { "a", "b", "c", "d" }) cache.Set(key, 0, 10);

        cache.Remove("a");
        cache.Remove("missing");
        cache.RemoveWhere(key => key == "b");
        cache.Clear();

        Assert.Equal(["a", "b", "c", "d"], dropped.Order());
        Assert.Equal(0, cache.Bytes);
        Assert.Equal(0, cache.Trimmed);
    }

    [Fact]
    public void AFramesBytesAreThoseOfTheEntriesItUsedEachCountedOnce()
    {
        var cache = new ByteBudgetCache<string, int>(1000);
        cache.Set("a", 1, 30);
        cache.Set("b", 2, 50);
        Assert.Equal(0, cache.FrameBytes);   // no frame has begun

        cache.BeginFrame();
        Assert.Equal(0, cache.FrameBytes);
        Assert.True(cache.TryGet("a", out _));
        Assert.True(cache.TryGet("a", out _));
        Assert.Equal(30, cache.FrameBytes);
        cache.Set("c", 3, 20);               // made in the frame
        Assert.Equal(50, cache.FrameBytes);
        cache.Set("c", 3, 25);               // and made again at another size
        Assert.Equal(55, cache.FrameBytes);
        cache.Set("b", 2, 60);               // an entry of an earlier frame, replaced in this one
        Assert.Equal(115, cache.FrameBytes);
        cache.Remove("a");
        Assert.Equal(85, cache.FrameBytes);

        cache.BeginFrame();
        Assert.Equal(0, cache.FrameBytes);
        cache.Remove("b");                   // not this frame's
        Assert.Equal(0, cache.FrameBytes);
        Assert.True(cache.TryGet("c", out _));
        Assert.Equal(25, cache.FrameBytes);
    }

    [Fact]
    public void ThePeaksAreTheMostTheCacheHeldAndTheMostOneFrameUsedSinceTheyWereLastTaken()
    {
        var cache = new ByteBudgetCache<string, int>(100);
        cache.Set("old", 0, 80);
        cache.BeginFrame();
        cache.Set("x", 1, 60);
        cache.Set("y", 2, 30);               // 170 bytes held, 90 of them the frame's
        cache.Trim();                        // old goes
        cache.BeginFrame();
        Assert.True(cache.TryGet("y", out _));
        cache.Trim();

        Assert.Equal((170, 90), cache.TakePeaks());
        Assert.Equal(90, cache.Bytes);
        Assert.Equal(30, cache.FrameBytes);
        // The next span starts from what the cache holds and the frame uses now.
        Assert.Equal((90, 30), cache.TakePeaks());

        cache.BeginFrame();
        Assert.True(cache.TryGet("x", out _));
        Assert.Equal((90, 60), cache.TakePeaks());
    }

    [Fact]
    public void TrimCountsTheBytesItDropsAndOnlyThose()
    {
        var cache = new ByteBudgetCache<string, int>(50);
        cache.Set("a", 1, 40);
        cache.Set("b", 2, 30);
        cache.Set("c", 3, 20);
        cache.Remove("c");
        Assert.Equal(0, cache.TrimmedBytes);

        cache.Trim();

        Assert.Equal(1, cache.Trimmed);
        Assert.Equal(40, cache.TrimmedBytes);
        Assert.Equal(30, cache.Bytes);
    }
}
