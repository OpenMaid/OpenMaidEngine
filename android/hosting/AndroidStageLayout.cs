namespace Ome.Engine.Hosting;

internal readonly record struct AndroidButtonRect(double X, double Y, double Width, double Height);

/// <summary>
/// Where the game canvas and the two shortcut columns go on a screen, for any logical canvas. The canvas is fitted and
/// centred between two gutters, and each column stays inside its gutter, so the buttons never cover the game.
/// </summary>
internal static class AndroidStageLayout
{
    /// <summary>A size designed for a 600-pixel-high screen, on one of <paramref name="screenHeight"/> pixels.
    /// </summary>
    public static int Pixels(int pixels, double screenHeight)
        => Math.Max(1, (int)Math.Round(pixels * Math.Max(0.65, screenHeight / 600)));

    public static AndroidCanvasRect Canvas(double screenWidth, double screenHeight, int logicalWidth, int logicalHeight)
    {
        double gutter = Math.Min(Pixels(84, screenHeight), screenWidth / 4);
        var fit = AndroidCanvasRect.Fit(screenWidth - 2 * gutter, screenHeight, logicalWidth, logicalHeight);
        return fit with { X = fit.X + gutter };
    }

    /// <summary>A column of <paramref name="count"/> buttons, centred on the screen's height in the bar left or right of
    /// the canvas.</summary>
    public static AndroidButtonRect[] Column(AndroidCanvasRect canvas, double screenWidth, double screenHeight,
                                             int count, bool right)
    {
        if (count <= 0 || canvas.Width <= 0) return [];
        double margin = Math.Min(Pixels(8, screenHeight), canvas.X / 4);
        double width = Math.Max(0, Math.Min(Pixels(92, screenHeight), canvas.X - 2 * margin));
        double height = Math.Min(Pixels(68, screenHeight), (screenHeight - (count - 1) * margin) / count);
        double x = (canvas.X - width) / 2;
        if (right) x = screenWidth - x - width;
        double top = (screenHeight - (count * height + (count - 1) * margin)) / 2;
        var rects = new AndroidButtonRect[count];
        for (int i = 0; i < count; i++) rects[i] = new AndroidButtonRect(x, top + i * (height + margin), width, height);
        return rects;
    }
}
