using Ome.Engine.Hosting;

public sealed class AndroidInputRouterTests
{
    private readonly List<(bool Down, AndroidPoint Position)> _buttons = [];
    private readonly List<AndroidPoint> _moves = [];
    private int _silentClears;

    private AndroidInputRouter Router() => new(
        (pressed, point) => _buttons.Add((pressed, point)), _moves.Add, () => _silentClears++);

    [Fact]
    public void AShortTapKeepsTheButtonHeldForExactly48Milliseconds()
    {
        var router = Router();
        var point = new AndroidPoint(13, 42);

        Assert.True(router.Press(0, point, 100));
        router.Release(0, point, 101);
        router.Tick(147);
        Assert.Equal([(true, point)], _buttons);

        router.Tick(148);
        router.Tick(149);
        Assert.Equal([(true, point), (false, point)], _buttons);
    }

    [Fact]
    public void ConsecutiveShortTapsEachGetTheirOwnHold()
    {
        var router = Router();
        var first = new AndroidPoint(5, 9);
        var second = new AndroidPoint(30, 44);
        router.Press(0, first, 0);
        router.Release(0, first, 1);
        router.Press(0, second, 2);
        router.Release(0, second, 3);

        router.Tick(48);
        Assert.Equal([(true, first), (false, first)], _buttons);
        router.Tick(49);
        router.Tick(96);
        Assert.Equal([(true, first), (false, first), (true, second)], _buttons);
        router.Tick(97);
        Assert.Equal((false, second), _buttons[^1]);
    }

    [Fact]
    public void DragAndReleaseUseThePrimaryFingerAndTheLatestGameCoordinates()
    {
        var router = Router();
        var primary = new AndroidPoint(3, 4);
        var dragged = new AndroidPoint(6, 7);
        Assert.True(router.Press(2, primary, 0));
        Assert.False(router.Press(4, dragged, 1));
        router.Drag(4, dragged, 2);
        router.Release(4, dragged, 3);
        router.Drag(2, dragged, 50);
        router.Release(2, dragged, 51);
        Assert.Equal([dragged], _moves);
        Assert.Equal([(true, primary), (false, dragged)], _buttons);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CancellingOrReleasingInABlackBarDoesNotEmitAClickRelease(bool useCancel)
    {
        var router = Router();
        var point = new AndroidPoint(40, 90);
        Assert.False(router.Press(1, null, 0));
        Assert.True(router.Press(2, point, 3));
        if (useCancel) router.Cancel(2);
        else router.Release(2, null, 9);
        router.Tick(55);

        Assert.Equal(1, _silentClears);
        Assert.Equal([(true, point)], _buttons);
        Assert.True(router.Press(3, point, 56));
    }

    [Fact]
    public void PauseClearsADeferredRelease()
    {
        var router = Router();
        var point = new AndroidPoint(22, 51);
        router.Press(2, point, 0);
        router.Release(2, point, 4);
        router.Cancel();
        router.Tick(500);
        Assert.Equal([(true, point)], _buttons);
        Assert.Equal(1, _silentClears);
    }

    [Theory]
    [InlineData(239.999, 0, false, 0, 0)]
    [InlineData(240, 0, true, 0, 0)]
    [InlineData(960, 540, true, 400, 300)]
    [InlineData(1679.999, 1079.999, true, 799, 599)]
    [InlineData(1680, 540, false, 0, 0)]
    [InlineData(999, 1080, false, 0, 0)]
    public void WideWindowMapsOnlyTheCenteredGameCanvas(double x, double y, bool inside, int gameX, int gameY)
    {
        var rect = AndroidCanvasRect.Fit(1920, 1080, 800, 600);
        Assert.Equal(inside, rect.TryMap(x, y, out var point));
        Assert.Equal(new AndroidPoint(gameX, gameY), point);
    }

    [Fact]
    public void TallWindowUsesTheSameMappingWithTopAndBottomBars()
    {
        var rect = AndroidCanvasRect.Fit(600, 800, 800, 600);
        Assert.False(rect.TryMap(300, 174, out _));
        Assert.True(rect.TryMap(300, 400, out var point));
        Assert.Equal(new AndroidPoint(400, 300), point);
        Assert.False(rect.TryMap(300, 625, out _));
    }
}
