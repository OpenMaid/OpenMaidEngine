using Ome.Engine.Devices;

namespace Ome.Engine.Model;

/// <summary>Op 0x2a's shake: the surface, the timer's period, the count and the kind (0 up and down, 1 left and right,
/// 2 both).</summary>
public readonly record struct SurfaceShakeRequest(int Surface, long IntervalMilliseconds, int Count, int Kind);

/// <summary>
/// Op 0x2a's shake, modes 5 to 7 of <c>screen_transition_tick@0x43a7a0</c> (AGE 4.24J; docs/engine-re.md, "The shake"):
/// each timer period the surface shows moved over black by a step of a fixed swing, and the last period shows it in its
/// place.
/// </summary>
public static class LegacySurfaceShake
{
    // Native's table: a swing down and one up, 13 steps each.
    private static readonly int[] Swing =
        [0, 5, 10, 14, 17, 19, 20, 19, 17, 14, 10, 5, 0, 0, -5, -10, -14, -17, -19, -20, -19, -17, -14, -10, -5, 0];

    /// <summary>The periods the shake lasts: one for each count down to 0.</summary>
    public static long Periods(int count) => System.Math.Max(0, count) + 1L;

    /// <summary>How far the surface is moved in period <paramref name="period"/>, counted from 1. The counter runs down
    /// from the count, and sideways the kind that does both takes it modulo half the swing.</summary>
    public static (int X, int Y) At(int count, int kind, long period)
    {
        int counter = (int)System.Math.Max(0, System.Math.Max(0, count) - (period - 1));
        int swing = Swing[counter % 26];
        return kind switch { 0 => (0, swing), 1 => (swing, 0), _ => (Swing[counter % 13], swing) };
    }

    /// <summary>The screen's part the moved surface covers.</summary>
    public static FrameRevealBand Band(int width, int height, (int X, int Y) offset)
        => new(new FrameRect(System.Math.Max(0, offset.X), System.Math.Max(0, offset.Y),
                             System.Math.Min(width, width + offset.X), System.Math.Min(height, height + offset.Y)),
               offset.X, offset.Y);
}
