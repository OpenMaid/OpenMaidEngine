namespace Ome.Engine.Hosting;

internal readonly record struct AndroidPoint(int X, int Y);

internal readonly record struct AndroidCanvasRect(double X, double Y, double Width, double Height,
                                                  int LogicalWidth, int LogicalHeight)
{
    public static AndroidCanvasRect Fit(double width, double height, int logicalWidth, int logicalHeight)
    {
        if (width <= 0 || height <= 0 || logicalWidth <= 0 || logicalHeight <= 0) return default;
        double scale = Math.Min(width / logicalWidth, height / logicalHeight);
        double fittedWidth = logicalWidth * scale;
        double fittedHeight = logicalHeight * scale;
        return new((width - fittedWidth) / 2, (height - fittedHeight) / 2,
                   fittedWidth, fittedHeight, logicalWidth, logicalHeight);
    }

    public bool TryMap(double x, double y, out AndroidPoint point)
    {
        double localX = x - X, localY = y - Y;
        if (!(localX >= 0 && localY >= 0 && localX < Width && localY < Height))
        {
            point = default;
            return false;
        }
        point = new(Math.Min(LogicalWidth - 1, (int)(localX * LogicalWidth / Width)),
                    Math.Min(LogicalHeight - 1, (int)(localY * LogicalHeight / Height)));
        return true;
    }
}

/// <summary>One primary touch, with ordered edges even when successive taps arrive inside one hold interval.</summary>
internal sealed class AndroidInputRouter(Action<bool, AndroidPoint> button, Action<AndroidPoint> move,
                                         Action clearPointer)
{
    public const ulong MinimumHoldMs = 48;
    private enum Edge { Down, Move, Up }
    private readonly Queue<(Edge Edge, AndroidPoint Point)> _edges = new();
    private int? _finger;
    private bool _pressed;
    private ulong _downAt;

    public bool Press(int finger, AndroidPoint? point, ulong now)
    {
        if (_finger != null || point is not { } inside) return false;
        _finger = finger;
        _edges.Enqueue((Edge.Down, inside));
        Tick(now);
        return true;
    }

    public void Drag(int finger, AndroidPoint? point, ulong now)
    {
        if (_finger != finger || point is not { } inside) return;
        _edges.Enqueue((Edge.Move, inside));
        Tick(now);
    }

    public void Release(int finger, AndroidPoint? point, ulong now)
    {
        if (_finger != finger) return;
        _finger = null;
        if (point is not { } inside)
        {
            Cancel();
            return;
        }
        _edges.Enqueue((Edge.Up, inside));
        Tick(now);
    }

    public void Tick(ulong now)
    {
        while (_edges.TryPeek(out var next))
        {
            if (next.Edge == Edge.Up && now - _downAt < MinimumHoldMs) break;
            _edges.Dequeue();
            switch (next.Edge)
            {
                case Edge.Down:
                    _downAt = now;
                    _pressed = true;
                    button(true, next.Point);
                    break;
                case Edge.Move:
                    move(next.Point);
                    break;
                case Edge.Up:
                    _pressed = false;
                    button(false, next.Point);
                    // Separate the up and the next down by a service turn so polling games see both taps.
                    return;
            }
        }
    }

    public void Cancel(int finger)
    {
        if (_finger == finger) Cancel();
    }

    public void Cancel()
    {
        _finger = null;
        _edges.Clear();
        if (!_pressed) return;
        _pressed = false;
        clearPointer();
    }

    public void Reset()
    {
        _finger = null;
        _edges.Clear();
        _pressed = false;
    }
}
