namespace Ome.Engine.Hosting;

internal enum AndroidPadItemKind { DPad, Key }

/// <summary>
/// One pad control. <see cref="X"/> and <see cref="Y"/> are its centre as fractions of the screen's width and height,
/// and <see cref="Size"/> its diameter as a fraction of the screen's height, so a layout survives a new resolution
/// and stays round. <see cref="Key"/> is the key a <see cref="AndroidPadItemKind.Key"/> button sends; a d-pad sends
/// the four arrows.
/// </summary>
internal sealed record AndroidPadItem(AndroidPadItemKind Kind, AndroidPadKey Key, double X, double Y, double Size);

/// <summary>A pad control placed on a screen, in pixels.</summary>
internal readonly record struct AndroidPadPlacement(double CenterX, double CenterY, double Diameter)
{
    public double Radius => Diameter / 2;
}

internal static class AndroidPadLayout
{
    public const int MaximumItems = 24;
    public const double MinimumKeySize = 0.07, MaximumKeySize = 0.3;
    public const double MinimumDPadSize = 0.18, MaximumDPadSize = 0.55;
    /// <summary>A touch this much beyond a button's edge, as a fraction of its radius, still hits it.</summary>
    public const double HitSlop = 0.15;

    public static double ClampSize(AndroidPadItemKind kind, double size)
    {
        if (!double.IsFinite(size)) size = kind == AndroidPadItemKind.DPad ? 0.25 : 0.1;
        return kind == AndroidPadItemKind.DPad
            ? Math.Clamp(size, MinimumDPadSize, MaximumDPadSize)
            : Math.Clamp(size, MinimumKeySize, MaximumKeySize);
    }

    public static AndroidPadItem Normalize(AndroidPadItem item) => item with
    {
        X = double.IsFinite(item.X) ? Math.Clamp(item.X, 0, 1) : 0.5,
        Y = double.IsFinite(item.Y) ? Math.Clamp(item.Y, 0, 1) : 0.5,
        Size = ClampSize(item.Kind, item.Size),
    };

    /// <summary>
    /// The default pad for a <paramref name="width"/> by <paramref name="height"/> screen whose usable area starts
    /// <paramref name="safeLeft"/> pixels in from the left and ends <paramref name="safeRight"/> from the right: a d-pad
    /// with Tab, Q and Space above it at the bottom left, and Z, X, C and Shift in a diamond with PageUp and PageDown
    /// above them at the bottom right. Sizes follow a 600-pixel-high design.
    /// </summary>
    public static AndroidPadItem[] Default(double width, double height, double safeLeft = 0, double safeRight = 0)
    {
        if (width <= 0 || height <= 0) return [];
        double u = height / 600;
        double margin = 18 * u;
        var items = new List<AndroidPadItem>();
        void Add(AndroidPadItemKind kind, AndroidPadKey key, double x, double y, double diameter)
            => items.Add(new(kind, key, x / width, y / height, diameter / height));

        double padDiameter = 150 * u;
        double padX = safeLeft + margin + padDiameter / 2, padY = height - margin - padDiameter / 2;
        Add(AndroidPadItemKind.DPad, AndroidPadKey.Up, padX, padY, padDiameter);
        double small = 42 * u, smallY = padY - padDiameter / 2 - 10 * u - small / 2;
        Add(AndroidPadItemKind.Key, AndroidPadKey.Sub1, padX - 48 * u, smallY, small);
        Add(AndroidPadItemKind.Key, AndroidPadKey.Sub2, padX, smallY, small);
        Add(AndroidPadItemKind.Key, AndroidPadKey.Sub3, padX + 48 * u, smallY, small);

        double face = 60 * u, spread = 58 * u;
        double cx = width - safeRight - margin - spread - face / 2, cy = height - margin - spread - face / 2;
        Add(AndroidPadItemKind.Key, AndroidPadKey.Confirm, cx + spread, cy, face);
        Add(AndroidPadItemKind.Key, AndroidPadKey.Cancel, cx, cy + spread, face);
        Add(AndroidPadItemKind.Key, AndroidPadKey.FastForward, cx - spread, cy, face);
        Add(AndroidPadItemKind.Key, AndroidPadKey.Special, cx, cy - spread, face);
        double pageY = cy - spread - face / 2 - 10 * u - small / 2;
        Add(AndroidPadItemKind.Key, AndroidPadKey.PagePrevious, cx - 26 * u, pageY, small);
        Add(AndroidPadItemKind.Key, AndroidPadKey.PageNext, cx + 26 * u, pageY, small);
        return [.. items];
    }

    /// <summary>Where <paramref name="item"/> goes on a screen: its size from the screen's height, its centre moved
    /// as little as needed to keep it whole inside the usable area.</summary>
    public static AndroidPadPlacement Place(AndroidPadItem item, double width, double height,
                                            double safeLeft = 0, double safeRight = 0)
    {
        double diameter = Math.Min(ClampSize(item.Kind, item.Size) * height, Math.Min(height, width - safeLeft - safeRight));
        double r = Math.Max(0, diameter / 2);
        double x = Clamp(item.X * width, safeLeft + r, width - safeRight - r);
        double y = Clamp(item.Y * height, r, height - r);
        return new(x, y, diameter);

        static double Clamp(double v, double lo, double hi) => hi < lo ? (lo + hi) / 2 : Math.Clamp(v, lo, hi);
    }

    /// <summary>The item under (<paramref name="x"/>, <paramref name="y"/>), nearest first, or -1.</summary>
    public static int HitTest(IReadOnlyList<AndroidPadItem> items, double width, double height, double x, double y,
                              double safeLeft = 0, double safeRight = 0)
    {
        int best = -1;
        double bestDistance = double.MaxValue;
        for (int i = 0; i < items.Count; i++)
        {
            var place = Place(items[i], width, height, safeLeft, safeRight);
            double dx = x - place.CenterX, dy = y - place.CenterY;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            if (distance > place.Radius * (1 + HitSlop) || distance >= bestDistance) continue;
            best = i;
            bestDistance = distance;
        }
        return best;
    }

    /// <summary>The keys a touch at (<paramref name="x"/>, <paramref name="y"/>) holds on <paramref name="item"/>:
    /// the d-pad's directions from its centre, or the button's key.</summary>
    public static AndroidPadKey[] KeysAt(AndroidPadItem item, AndroidPadPlacement place, double x, double y)
        => item.Kind == AndroidPadItemKind.DPad
            ? AndroidPadKeys.DirectionsAt(x - place.CenterX, y - place.CenterY, place.Radius * 0.22)
            : [item.Key];
}
