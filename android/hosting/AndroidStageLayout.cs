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

    /// <param name="safe">The wider of the display cutouts on the left and right, which both gutters leave clear.
    /// </param>
    public static AndroidCanvasRect Canvas(double screenWidth, double screenHeight, int logicalWidth, int logicalHeight,
                                           double safe = 0)
    {
        double gutter = Math.Min(Pixels(84, screenHeight) + Math.Max(0, safe), screenWidth / 4);
        var fit = AndroidCanvasRect.Fit(screenWidth - 2 * gutter, screenHeight, logicalWidth, logicalHeight);
        return fit with { X = fit.X + gutter };
    }

    /// <summary>A column of <paramref name="count"/> buttons in the bar left or right of the canvas, centred on the
    /// screen's height, or as short rows from its top when <paramref name="top"/> leaves the bottom to the virtual pad. Both
    /// stay clear of a display cutout <paramref name="safe"/> pixels wide.</summary>
    public static AndroidButtonRect[] Column(AndroidCanvasRect canvas, double screenWidth, double screenHeight,
                                             int count, bool right, bool top = false, double safe = 0)
    {
        if (count <= 0 || canvas.Width <= 0) return [];
        safe = Math.Clamp(safe, 0, canvas.X / 2);
        double bar = canvas.X - safe;
        double margin = Math.Min(Pixels(8, screenHeight), bar / 4);
        double width = Math.Max(0, Math.Min(Pixels(92, screenHeight), bar - 2 * margin));
        double height = Math.Min(Pixels(top ? 40 : 68, screenHeight), (screenHeight - (count - 1) * margin) / count);
        double x = safe + (bar - width) / 2;
        if (right) x = screenWidth - x - width;
        double first = top ? margin : (screenHeight - (count * height + (count - 1) * margin)) / 2;
        var rects = new AndroidButtonRect[count];
        for (int i = 0; i < count; i++) rects[i] = new AndroidButtonRect(x, first + i * (height + margin), width, height);
        return rects;
    }
}
