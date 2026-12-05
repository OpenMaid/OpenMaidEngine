using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Xunit;

/// <summary>The engine's pool of large pixel arrays and the rule that says which arrays go back to it (memory check
/// notes §2.9): <see cref="PixelArrayPool"/> and <see cref="OwnedPixels"/>.</summary>
public class PixelArrayPoolTests
{
    private const int Large = 100_000;

    [Fact]
    public void ARentGetsTheArrayGivenBackLastOfItsExactLength()
    {
        var pool = new PixelArrayPool();
        byte[] first = pool.Rent(Large), second = pool.Rent(Large);
        Assert.NotSame(first, second);
        pool.Return(first);
        pool.Return(second);

        Assert.Same(second, pool.Rent(Large));         // the one given back last
        Assert.NotSame(first, pool.Rent(Large + 4));   // another length is another array
        Assert.Same(first, pool.Rent(Large));

        Assert.Equal(new PixelArrayPoolUse(Rents: 5, Hits: 2, Returns: 2, Dropped: 0, Arrays: 0, Bytes: 0,
                                           PixelArrayPool.DefaultCapacityBytes), pool.Use);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ARentedArrayIsClearedUnlessItsCallerWritesItAll(bool @checked)
    {
        var pool = new PixelArrayPool(@checked: @checked);
        byte[] array = pool.Rent(Large);
        Array.Fill(array, (byte)7);
        pool.Return(array);

        byte[] cleared = pool.Rent(Large);
        Assert.Same(array, cleared);
        Assert.All(cleared, value => Assert.Equal(0, value));

        Array.Fill(cleared, (byte)7);
        pool.Return(cleared);
        byte[] raw = pool.Rent(Large, cleared: false);
        // What its last holder left, or the poison a checked pool shows a reader of a returned array.
        Assert.All(raw, value => Assert.Equal(@checked ? PixelArrayPool.Poison : (byte)7, value));
    }

    [Fact]
    public void AnArrayUnderTheLargeObjectThresholdIsNotPooled()
    {
        var pool = new PixelArrayPool();
        byte[] small = pool.Rent(PixelArrayPool.MinimumLength - 1);
        pool.Return(small);

        Assert.NotSame(small, pool.Rent(PixelArrayPool.MinimumLength - 1));
        Assert.Equal(0, pool.Use.Rents);
        Assert.Equal(0, pool.Use.Returns);
    }

    [Fact]
    public void AnArrayGivenBackTwiceIsRefused()
    {
        var pool = new PixelArrayPool();
        byte[] array = pool.Rent(Large);
        pool.Return(array);

        Assert.Throws<InvalidOperationException>(() => pool.Return(array));
        Assert.Equal(1, pool.Use.Arrays);
    }

    [Fact]
    public void ACheckedPoolRefusesAnArrayWrittenAfterItWasGivenBack()
    {
        var pool = new PixelArrayPool(@checked: true);
        byte[] array = pool.Rent(Large);
        pool.Return(array);
        Assert.All(array, value => Assert.Equal(PixelArrayPool.Poison, value));

        array[Large - 1] = 0;   // a holder that kept the array writes it

        Assert.Throws<InvalidOperationException>(() => pool.Rent(Large));
    }

    [Fact]
    public void PastItsCapacityTheArraysGivenBackLongestAgoGo()
    {
        var pool = new PixelArrayPool(capacityBytes: 2 * Large + 10);
        byte[] first = pool.Rent(Large), second = pool.Rent(Large), third = pool.Rent(Large);
        pool.Return(first);
        pool.Return(second);
        pool.Return(third);

        Assert.Equal((2, 2L * Large, 1L), (pool.Use.Arrays, pool.Use.Bytes, pool.Use.Dropped));
        Assert.Same(third, pool.Rent(Large));
        Assert.Same(second, pool.Rent(Large));
        Assert.NotSame(first, pool.Rent(Large));

        // One larger than the whole pool is never held.
        pool.Return(new byte[3 * Large]);
        Assert.Equal(0, pool.Use.Arrays);
    }

    [Fact]
    public void ClearLetsEveryArrayGo()
    {
        var pool = new PixelArrayPool();
        byte[] array = pool.Rent(Large);
        pool.Return(array);

        pool.Clear();

        Assert.Equal((0, 0L), (pool.Use.Arrays, pool.Use.Bytes));
        Assert.NotSame(array, pool.Rent(Large));
        pool.Return(array);   // and it may be given back again later
    }

    // ---- which arrays go back, and when ----

    private static (OwnedPixels Owned, PixelArrayPool Pool) Owned(long capacityBytes = PixelArrayPool.DefaultCapacityBytes)
    {
        var pool = new PixelArrayPool(capacityBytes);
        return (new OwnedPixels(pool), pool);
    }

    [Fact]
    public void AnImageNoFrameHeldGoesBackAtTheNextLoweringAndNotBefore()
    {
        var (owned, pool) = Owned();
        RgbaImage image = owned.New(200, 200);
        Assert.True(owned.Owns(image));

        owned.LetGo(image);
        Assert.Equal(0, pool.Use.Returns);   // the op that dropped it may still read it
        Assert.Equal(1, owned.Waiting);

        owned.BeginLowering();
        Assert.Equal(1, pool.Use.Returns);
        Assert.Same(image.Pixels, pool.Rent(image.Pixels.Length));
        Assert.Equal(0, owned.Waiting);
    }

    [Fact]
    public void AnImageAFrameHeldGoesBackWhenThatFramesDescriptionIsUsedAgain()
    {
        var (owned, pool) = Owned();
        RgbaImage image = owned.New(200, 200);
        owned.BeginLowering();   // lowering 1 holds it
        owned.InFrame(image);
        owned.BeginLowering();   // and lowering 2
        owned.InFrame(image);
        owned.LetGo(image);

        owned.BeginLowering();   // lowering 3: the front end may still draw description 2
        Assert.Equal(0, pool.Use.Returns);
        owned.BeginLowering();   // lowering 4 uses description 2 again
        Assert.Equal(1, pool.Use.Returns);
    }

    [Fact]
    public void AnImageLetGoLongAfterItsLastFrameStillWaitsForALowering()
    {
        var (owned, pool) = Owned();
        RgbaImage image = owned.New(200, 200);
        owned.BeginLowering();
        owned.InFrame(image);
        for (int lowering = 0; lowering < 5; lowering++) owned.BeginLowering();

        owned.LetGo(image);
        Assert.Equal(0, pool.Use.Returns);
        owned.BeginLowering();
        Assert.Equal(1, pool.Use.Returns);
    }

    [Fact]
    public void AnImageSomethingKeepsOrThatWasNeverOwnedIsLeftToTheCollector()
    {
        var (owned, pool) = Owned();
        RgbaImage kept = owned.New(200, 200);
        owned.Keep(kept);
        Assert.False(owned.Owns(kept));
        var foreign = new RgbaImage(200, 200, new byte[160_000]);

        owned.LetGo(kept);
        owned.LetGo(foreign);
        owned.InFrame(foreign);
        owned.BeginLowering();
        owned.BeginLowering();

        Assert.Equal(0, pool.Use.Returns);
        Assert.Equal(0, owned.Waiting);
    }

    [Fact]
    public void OwningAnImageAgainKeepsTheFrameItWasIn()
    {
        var (owned, pool) = Owned();
        RgbaImage image = owned.New(200, 200);
        owned.BeginLowering();
        owned.InFrame(image);

        owned.Own(image);   // a surface storing the image it already has
        owned.LetGo(image);
        owned.BeginLowering();

        Assert.Equal(0, pool.Use.Returns);
        owned.BeginLowering();
        Assert.Equal(1, pool.Use.Returns);
    }

    [Fact]
    public void ACopyIsOwnedAndHoldsTheSamePixels()
    {
        var (owned, pool) = Owned();
        RgbaImage image = owned.New(200, 200);
        image.Pixels[5] = 9;

        RgbaImage copy = owned.CopyOf(image);

        Assert.NotSame(image.Pixels, copy.Pixels);
        Assert.Equal(image.Pixels, copy.Pixels);
        Assert.True(owned.Owns(copy));
        Assert.Equal(2, pool.Use.Rents);
    }

    [Fact]
    public void AnImageMadeForOneFrameGoesBackWhenItsDescriptionIsUsedAgain()
    {
        var (owned, pool) = Owned();
        owned.BeginLowering();
        RgbaImage coverage = owned.NewForFrame(256, 256);

        owned.BeginLowering();
        Assert.Equal(0, pool.Use.Returns);
        owned.BeginLowering();
        Assert.Equal(1, pool.Use.Returns);
        Assert.Same(coverage.Pixels, pool.Rent(coverage.Pixels.Length, cleared: false));
    }

    [Fact]
    public void ARunThatLowersNoFrameKeepsNoMoreWaitingThanThePoolHolds()
    {
        // A VM run without a front end creates and releases surfaces and never lowers: what it lets go must not pile up.
        var (owned, _) = Owned(capacityBytes: 2 * 160_000);
        for (int index = 0; index < 10; index++) owned.LetGo(owned.New(200, 200));

        Assert.Equal(2, owned.Waiting);
    }

    [Fact]
    public void AnImageTooSmallForThePoolIsNotFollowed()
    {
        var (owned, pool) = Owned();
        RgbaImage small = owned.New(16, 16);

        Assert.False(owned.Owns(small));
        owned.LetGo(small);
        Assert.Equal(0, owned.Waiting);
        Assert.Equal(0, pool.Use.Rents);
    }

    [Fact]
    public void TheCollectionAtALoadReleasesFirstAndOnlyWhenItCollects()
    {
        long now = 0;
        var order = new List<string>();
        var collection = new LoadCollection(loadStretch: TimeSpan.FromMilliseconds(150),
                                            collect: () => order.Add("collect"),
                                            timestamp: () => now);
        long left = now;
        now += System.Diagnostics.Stopwatch.Frequency / 10;   // 100 ms: no load
        Assert.False(collection.AtWait(left, () => order.Add("release")));
        Assert.Empty(order);

        now += System.Diagnostics.Stopwatch.Frequency / 10;   // 200 ms
        Assert.True(collection.AtWait(left, () => order.Add("release")));
        Assert.Equal(["release", "collect"], order);
    }
}
