using System.Collections.Generic;
using Ome.Engine.Devices;

namespace Ome.Engine.Model;

/// <summary>One copy of a range wipe's frame: the rectangle of range B's capture (<paramref name="FromRangeB"/>) or of
/// range A's, in the screen's pixels, that goes into the target surface. A rectangle may be empty, inverted or reach
/// outside the capture, as native's are; the copy draws what is left of it inside the capture and the target.</summary>
public readonly record struct PatternedRangeWipeCopy(bool FromRangeB, FrameRect Rect);

/// <summary>
/// The geometry of op 0x24f's range wipe, native's type-2 surface command (AGE 4.33G
/// <c>gfx_present_retained_effect_commands@0x486d50</c>, SYS4422 <c>retained_gfx_surface_command_composite@0x47fbc0</c>;
/// docs/engine-re.md, "Patterned retained-range transition opcode 0x24f"). Each frame native captures range A and range
/// B into the two composite surfaces, clears the target surface and copies these rectangles of the captures into it, in
/// this order, each placed from the effect rectangle's corner.
/// </summary>
/// <remarks>
/// <para>The effect rectangle is the command object's: its position, cut to integers, and its source rectangle's
/// size.</para>
/// <para>Modes 0 to 3 are one edge moving from the left, right, top or bottom: the extent is cut into steps of
/// <c>thickness</c> pixels, <c>extent / thickness + 2</c> of them over the duration, and range B shows behind the
/// edge. Modes 1 and 3 are one step ahead of modes 0 and 2.</para>
/// <para>Modes 4 to 7 cut the extent into <c>extent / thickness + 1</c> strips of <c>thickness</c> pixels, and range B
/// grows by one pixel a step in every strip at once, over <c>thickness + 1</c> steps. Modes 4 and 6 put the strips so
/// that the last one ends at the far edge, the first one starting before the near edge; modes 5 and 7 so that the
/// last one starts at the near edge.</para>
/// <para>Modes 8 to 11 are the same strips, each started one step after the one before it, over
/// <c>thickness + strips</c> steps.</para>
/// <para>A step's length is the duration over the steps, and the step reached is the elapsed time over it, cut to an
/// integer: 32-bit float arithmetic throughout, since native runs the x87 at single precision. Nothing is clamped:
/// before the delay ends the step is zero or negative.</para>
/// </remarks>
public static class PatternedRangeWipe
{
    /// <summary>The copies of one frame into <paramref name="into"/> (cleared first), in native's order.
    /// <paramref name="elapsedMs"/> is the frame clock less the command's start and delay. A mode outside 0 to 11 draws
    /// nothing, as native's does. A command that was completed by force, or has no duration, shows range B in the whole
    /// effect rectangle: native's own arithmetic divides by zero there.</summary>
    public static void Copies(SurfacePatternTransitionMode mode, int thickness, long durationMs, long elapsedMs,
                              bool forced, FrameRect effect, List<PatternedRangeWipeCopy> into)
    {
        into.Clear();
        int number = (int)mode;
        if (number is < 0 or > 11 || thickness < 1) return;
        if (forced || durationMs <= 0)
        {
            into.Add(new PatternedRangeWipeCopy(true, effect));
            return;
        }
        bool alongX = number % 4 < 2;
        bool fromFarEdge = (number & 1) != 0;   // the right or bottom edge
        long near = alongX ? effect.Left : effect.Top, far = alongX ? effect.Right : effect.Bottom;
        int extent = (int)(far - near);
        if (number <= 3)
        {
            float step = (float)durationMs / (extent / thickness + 2);
            long edge = fromFarEdge
                ? far - (long)thickness * Truncate((float)((float)elapsedMs / step) + 1f)
                : near + (long)thickness * Truncate((float)elapsedMs / step);
            if (fromFarEdge)
            {
                Add(false, near, edge);
                Add(true, edge, far);
            }
            else
            {
                Add(false, edge, far);
                Add(true, near, edge);
            }
            return;
        }
        int strips = extent / thickness + 1;
        bool staggered = number >= 8;
        float period = (float)durationMs / (staggered ? thickness + strips : thickness + 1);
        long reached = Truncate((float)elapsedMs / period);
        // C's remainder, as native's IDIV gives it.
        long start = fromFarEdge ? far - extent % thickness : near - (thickness - extent % thickness);
        for (int strip = 0; strip < strips; strip++)
        {
            long shown = staggered ? reached - strip : reached;
            if (fromFarEdge)
            {
                long edge = start + thickness - shown;
                Add(false, start, edge);
                Add(true, System.Math.Max(edge, start), start + thickness);
                start -= thickness;
            }
            else
            {
                long edge = start + shown;
                Add(false, edge, start + thickness);
                Add(true, start, System.Math.Min(edge, start + thickness));
                start += thickness;
            }
        }

        void Add(bool fromRangeB, long from, long to)
        {
            int a = Clamp(from), b = Clamp(to);
            into.Add(new PatternedRangeWipeCopy(fromRangeB, alongX
                ? new FrameRect(a, effect.Top, b, effect.Bottom)
                : new FrameRect(effect.Left, a, effect.Right, b)));
        }
    }

    // The conversion native calls: toward zero, and the integer indefinite for what does not fit.
    private static long Truncate(float value)
        => double.IsNaN(value) || value >= 2147483648.0 || value <= -2147483649.0 ? int.MinValue : (long)value;

    private static int Clamp(long value) => (int)System.Math.Clamp(value, -(1L << 30), 1L << 30);
}
