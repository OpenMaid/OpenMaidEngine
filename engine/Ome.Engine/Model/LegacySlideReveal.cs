using System.Collections.Generic;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;

namespace Ome.Engine.Model;

/// <summary>
/// Op 0x30's transition, styles 7 to 12 of native's tile transition in the shipped draw mode
/// (<c>screen_tile_transition_begin@0x43ea90</c> and <c>screen_tile_transition_tick@0x440530</c>, AGE 4.24J;
/// docs/engine-re.md, "The spirals and the slides"): the screen is cut into bands, and the surface's part of each band
/// slides in over the frame that is there, two bands at a time, picked at random.
/// </summary>
/// <remarks>
/// <para>The bands are the rows of tiles for styles 7 (sliding in from the left) and 8 (from the right), the columns for
/// 9 (from the top) and 10 (from the bottom), and the diagonals for 11 (down to the right) and 12 (down to the left).
/// Each tick starts one more band while fewer than two slide, then copies each sliding band as far in as it has come
/// and moves it on by twice the step. The tick after a band has passed its end copies it in place, and the tick that
/// finds every band in place finishes. A tick moves the bands once however many periods passed since the last one.</para>
/// <para>The order depends on nothing but the game's generator, so the port plays every tick when the transition
/// begins, one tick a period.</para>
/// </remarks>
public sealed class LegacySlideReveal
{
    private readonly record struct Copy(int Lane, int Extent);

    private readonly int _width, _height, _tile, _style;
    private readonly List<Copy> _copies = new();
    private readonly List<int> _tickEnds = new();   // the copies made once tick index + 1 has run

    private LegacySlideReveal(int width, int height, int tile, int style)
        => (_width, _height, _tile, _style) = (width, height, tile, style);

    /// <summary>The tick, counted from 1, that finds every band in place and shows the surface alone.</summary>
    public int FinishPeriods { get; private set; }

    /// <summary>The bands a style has: rows, columns or diagonals.</summary>
    public static int BandCount(int width, int height, int tile, int style) => style switch
    {
        7 or 8 => height / tile,
        9 or 10 => width / tile,
        _ => width / tile + height / tile,
    };

    /// <summary>
    /// Why native's tick never ends a transition its begin lets through, or null when it does: a step that is negative,
    /// or doubled and added to a band's length is past 32 bits, never brings a band to its end; and a band is started
    /// only when fewer draws found it than there are bands (style 10 counts the rows there), so a lone one never is.
    /// </summary>
    public static string? NeverEnds(int width, int height, int tile, int step, int style)
    {
        long end = style is 7 or 8 ? width : height;
        if (step < 0 || end + 2L * step > int.MaxValue) return $"a step of {step}, which never brings a band to its end";
        int starts = style == 10 ? height / tile : BandCount(width, height, tile, style);
        return starts <= 1 ? $"a tile of {tile} leaves {starts} to draw from, and AGE's tick then starts no band" : null;
    }

    /// <summary>The whole transition, for one that ends (<see cref="NeverEnds"/>) and has at least one band: one draw
    /// from <paramref name="random"/> for each band a tick tries, up to as many as there are bands.</summary>
    public static LegacySlideReveal Plan(int width, int height, int tile, int step, int style, CrtRandom random)
    {
        if (tile <= 0) throw new System.ArgumentOutOfRangeException(nameof(tile));
        if (style is < 7 or > 12) throw new System.ArgumentOutOfRangeException(nameof(style));
        if (NeverEnds(width, height, tile, step, style) is { } reason)
            throw new System.ArgumentException(reason, nameof(step));
        var plan = new LegacySlideReveal(width, height, tile, style);
        int bands = BandCount(width, height, tile, style);
        int startLimit = style == 10 ? height / tile : bands;
        int end = style is 7 or 8 ? width : height;
        var extents = new int[bands];
        System.Array.Fill(extents, -1);   // not started
        var placed = new bool[bands];
        int sliding = 0;
        for (int tick = 1; ; tick++)
        {
            if (sliding < 2)
            {
                int tries = 0, band;
                do
                {
                    band = random.Next() % bands;
                    tries++;
                }
                while (extents[band] >= 0 && tries < bands);
                if (tries < startLimit)
                {
                    extents[band] = 0;
                    sliding++;
                }
            }
            int inPlace = 0;
            for (int band = 0; band < bands; band++)
            {
                if (extents[band] > end)
                {
                    if (!placed[band]) plan._copies.Add(new Copy(band, style >= 11 ? height - tile : end));
                    placed[band] = true;
                    inPlace++;
                }
                else if (extents[band] >= 0)
                {
                    plan._copies.Add(new Copy(band, extents[band]));
                    extents[band] += step * 2;
                    if (extents[band] > end) sliding--;
                }
            }
            plan._tickEnds.Add(plan._copies.Count);
            if (inPlace < bands) continue;
            plan.FinishPeriods = tick;
            return plan;
        }
    }

    /// <summary>What shows of the surface once <paramref name="periods"/> periods have passed, into
    /// <paramref name="into"/> (cleared first), in the order the copies were made.</summary>
    public void Bands(long periods, List<FrameRevealBand> into)
    {
        into.Clear();
        if (periods <= 0) return;
        int copies = _tickEnds[(int)System.Math.Min(periods, _tickEnds.Count) - 1];
        // The last copy of a band covers the earlier ones, but for a diagonal's that has slid past its place: it leaves
        // the rows above it as the copies before left them.
        var last = new Dictionary<int, List<FrameRevealBand>>();
        for (int index = 0; index < copies; index++)
        {
            Copy copy = _copies[index];
            FrameRevealBand band = At(copy);
            if (band.Rect.Left >= band.Rect.Right || band.Rect.Top >= band.Rect.Bottom) continue;
            if (!last.TryGetValue(copy.Lane, out List<FrameRevealBand>? shown)) last[copy.Lane] = shown = new();
            if (band.Shear == 0 || band.OffsetY <= 0) shown.Clear();
            shown.Add(band);
        }
        foreach (List<FrameRevealBand> shown in last.Values) into.AddRange(shown);
    }

    private FrameRevealBand At(Copy copy)
    {
        int extent = copy.Extent, from = copy.Lane * _tile;
        switch (_style)
        {
            case 7: return new(new FrameRect(0, from, extent, from + _tile), extent - _width, 0);
            case 8: return new(new FrameRect(_width - extent, from, _width, from + _tile), _width - extent, 0);
            case 9: return new(new FrameRect(from, 0, from + _tile, extent), 0, extent - _height);
            case 10: return new(new FrameRect(from, _height - extent, from + _tile, _height), 0, _height - extent);
        }
        // A diagonal's pixels have x - y (style 12: x counted from the right edge) in one tile's span, and the copy
        // moves it along itself.
        int offset = _tile + extent - _height;
        int top = System.Math.Max(0, offset), bottom = System.Math.Min(_height, _height + offset);
        int near = top + (copy.Lane - _height / _tile) * _tile + 1;
        return _style == 11
            ? new(new FrameRect(near, top, near + _tile, bottom), offset, offset, 1)
            : new(new FrameRect(_width - near - _tile, top, _width - near, bottom), -offset, offset, -1);
    }
}
