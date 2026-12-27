using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>
/// Op 0x38's turn (AGE 3.21F's 0x43c050): anticlockwise by whole degrees about a pivot in the source, which comes to lie
/// at (<paramref name="X"/>, <paramref name="Y"/>) in the destination. Native keeps the sine and the cosine as floats and
/// cuts every product off towards zero, so a turn by a right angle is a pixel out on one side, as here.
/// </summary>
public readonly record struct PictureTurn(int Degrees, int PivotX, int PivotY, int X, int Y)
{
    // The constant at 0x476440.
    private const double RadiansPerDegree = 0.0174532925;

    private double Sine { get; } = (float)Math.Sin(Degrees * RadiansPerDegree);
    private double Cosine { get; } = (float)Math.Cos(Degrees * RadiansPerDegree);

    /// <summary>The destination's rectangle around the turned corners, its right and lower edges outside it.</summary>
    public (int Left, int Top, int Right, int Bottom) Bounds(int sourceX, int sourceY, int width, int height)
    {
        double left = double.MaxValue, top = double.MaxValue, right = double.MinValue, bottom = double.MinValue;
        foreach (int cornerX in (ReadOnlySpan<int>)[sourceX - PivotX, sourceX + width - PivotX])
            foreach (int cornerY in (ReadOnlySpan<int>)[sourceY - PivotY, sourceY + height - PivotY])
            {
                double x = cornerX * Cosine + cornerY * Sine, y = cornerY * Cosine - cornerX * Sine;
                (left, right) = (Math.Min(left, x), Math.Max(right, x));
                (top, bottom) = (Math.Min(top, y), Math.Max(bottom, y));
            }
        return ((int)left + X, (int)top + Y, (int)right + X, (int)bottom + Y);
    }

    /// <summary>The source's pixel a pixel of the destination takes.</summary>
    public (int X, int Y) SourceOf(int x, int y)
    {
        double across = x - X, down = y - Y;
        return ((int)(across * Cosine - (float)(down * Sine)) + PivotX, (int)(across * Sine + down * Cosine) + PivotY);
    }
}

public static partial class PictureSurfaceOps
{
    /// <summary>Op 0x38 (AGE 3.21F's 0x43c530): each pixel of the destination's rectangle takes the source's one that
    /// <paramref name="turn"/> names, where that lies in the source's rectangle and is not of the default key colour.</summary>
    public static void Rotate(RgbaImage source, RgbaImage destination, PictureTurn turn, int sourceX, int sourceY,
                              int sourceWidth, int sourceHeight, int x, int y, int width, int height, bool opaque)
    {
        ReadOnlySpan<uint> from = Read(source);
        Span<uint> to = Write(destination);
        for (int row = y; row < y + height; row++)
            for (int column = x; column < x + width; column++)
            {
                (int fromX, int fromY) = turn.SourceOf(column, row);
                if (fromX < sourceX || fromX >= sourceX + sourceWidth || fromY < sourceY || fromY >= sourceY + sourceHeight)
                    continue;
                uint pixel = from[fromY * source.Width + fromX];
                if (opaque || pixel != KeyPixel) to[row * destination.Width + column] = pixel;
            }
    }
}
