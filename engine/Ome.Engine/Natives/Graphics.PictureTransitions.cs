using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>What a picture transition does, in native's numbers (AGE 0.87D's 0x418b50, 3.37C's 0x42b210): op 0x21, 0x22,
/// 0x23 and 0x24's fades, op 0x25's crossfade and op 0x2a's three shakes.</summary>
public enum PictureTransitionKind
{
    FromBlack = 0,
    ToBlack = 1,
    FromWhite = 2,
    ToWhite = 3,
    Crossfade = 4,
    ShakeVertical = 5,
    ShakeHorizontal = 6,
    ShakeBoth = 7,
}

// The screen transitions over picture surfaces (Graphics.PictureSurfaces.cs): the engine thread draws one picture after
// another into the screen, at the times InputAndWaits.WaitForPictureTransition keeps. PictureSurfaceRules.Transitions
// says which engine's: 0.87D's (0x418b50, 0x418f30) or 3.37C's (0x42b210, 0x42b820, and its strips, 0x4290e0 and
// 0x429530).
public sealed partial class Graphics
{
    /// <summary>The intervals native passes the step when a click ends the transition: more than any level has left. A
    /// step of sixteen levels takes it times sixteen, which is nothing in 32 bits, so there a click brings the next
    /// picture at once and no more.</summary>
    public const int ClickedTransitionLateness = 0x10000000;

    private const int LevelStep = PictureSurfaceOps.FullLevel / 16;
    private const long LongestSixteenth = 64;   // 3.37C's longest interval whose fade has sixteen pictures

    // The shakes' offsets, by the level left (0.87D's table in 0x418f30, the same in 3.37C; the sideways one of a shake
    // both ways runs over its first half alone).
    private static ReadOnlySpan<int> ShakeOffsets =>
        [0, 5, 10, 14, 17, 19, 20, 19, 17, 14, 10, 5, 0, 0, -5, -10, -14, -17, -19, -20, -19, -17, -14, -10, -5, 0];

    private abstract class PictureTransition;

    // Width and Height: the part of the source the transition shows, from its corner, at the area's place.
    private sealed class LevelTransition(PictureTransitionKind kind, int source, int target, PictureEdges area, int width,
                                         int height) : PictureTransition
    {
        public readonly PictureTransitionKind Kind = kind;
        public readonly PictureEdges Area = area;
        public readonly int Source = source, Target = target, Width = width, Height = height;
        public int Level, Step;

        public int Colour => Kind is PictureTransitionKind.FromWhite or PictureTransitionKind.ToWhite ? 0xffffff : 0;
        public bool Shakes => Kind >= PictureTransitionKind.ShakeVertical;
        public bool Rises
            => Kind is PictureTransitionKind.ToBlack or PictureTransitionKind.ToWhite or PictureTransitionKind.Crossfade;
    }

    // A reveal in strips: each is Extent pixels across the way it grows, and Lag more pixels behind for each strip after
    // the first to start.
    private sealed class StripTransition(int source, PictureEdges area, int width, int height, int type, int count,
                                         int extent, int perStep, bool staggered) : PictureTransition
    {
        public readonly PictureEdges Area = area;
        public readonly int Source = source, Width = width, Height = height, Type = type, Count = count, Extent = extent,
                            PerStep = perStep;
        public readonly bool Staggered = staggered;
        public int Grown;
    }

    private bool FineTransitions => _pictures!.Transitions == PictureTransitionSteps.Fine;

    /// <summary>A picture transition runs.</summary>
    public bool PictureTransitionRunning => _scene.PictureTransition != null;

    /// <summary>The pictures fall due on a grid from the transition's start, and the input latch is polled as they do
    /// (AGE 3.37C).</summary>
    public bool PictureTransitionKeepsGrid => PictureTransitionRunning && FineTransitions;

    /// <summary>Op 0x31 (3.32I's 0x413490): the part of the screen the picture transitions work in, until the next one or a
    /// return to the root script. A transition shows its picture from the corner on, at the area's place, and a fade's colour
    /// fills the area alone. Native tests nothing.</summary>
    public void SetPictureTransitionArea(int x, int y, int width, int height)
        => _scene.PictureTransitionArea = PictureEdges.Of(x, y, width, height);

    // The whole screen until a script says otherwise.
    private PictureEdges PictureTransitionArea
        => _scene.PictureTransitionArea ?? new PictureEdges(0, 0, _screenWidth, _screenHeight);

    /// <summary>
    /// Begins a picture transition: its first picture goes to the screen and the back surface, black or white for a fade
    /// in and the source for the rest. <paramref name="intervalMs"/> is the operand's, a sixteenth of the whole fade; a
    /// shake has <paramref name="count"/> and one more pictures. Native makes surface 32 at the size of the picture for a
    /// fade and releases it at the end, so a surface a script kept there goes. Returns the time from one picture to the
    /// next.
    /// </summary>
    public long BeginPictureTransition(PictureTransitionKind kind, int source, int target, int count, long intervalMs)
    {
        PictureEdges area = PictureTransitionArea;
        (int width, int height) = FineTransitions ? ShownSize(source) : (_screenWidth, _screenHeight);
        var transition = new LevelTransition(kind, source, target, area, width, height);
        bool whole = !FineTransitions || transition.Shakes || intervalMs <= LongestSixteenth;
        _scene.PictureTransition = transition;
        if (FineTransitions && kind == PictureTransitionKind.Crossfade && _slotDims.GetValueOrDefault(source)
            != _slotDims.GetValueOrDefault(target))
        {
            // Native refuses to begin and its main loop goes on from the level and the step the last transition left.
            (int W, int H) from = _slotDims.GetValueOrDefault(source), to = _slotDims.GetValueOrDefault(target);
            TraceTransition($"関数：SetFade エラー：STOS SRCとDSTのサーフェイスのサイズが異なります．SRC={source} W={from.W} "
                            + $"H={from.H} DST={target} W={to.W} H={to.H}");
            transition.Level = _scene.LastTransitionLevel;
            transition.Step = Math.Max(1, _scene.LastTransitionStep);
            return whole ? intervalMs : intervalMs / 16;
        }
        transition.Step = whole && !transition.Shakes ? LevelStep : 1;
        if (!transition.Shakes) CreateOwnPictureSurface(ScratchSurface, width, height);
        transition.Level = transition.Shakes ? count
            : transition.Rises ? FineTransitions ? 1 : LevelStep
            : PictureSurfaceOps.FullLevel - (FineTransitions ? 1 : LevelStep);
        bool fromColour = kind is PictureTransitionKind.FromBlack or PictureTransitionKind.FromWhite;
        if (!FineTransitions)
        {
            if (fromColour) FillPictureRect(BackSurface, 0, 0, _screenWidth, _screenHeight, transition.Colour);
            else
                TraceTransition(StretchPictureRect(new PictureCopy(source, BackSurface, 0, 0, _screenWidth, _screenHeight,
                                                                   0, 0, _screenWidth, _screenHeight, Opaque: true)));
            PresentBackSurface();
            return intervalMs;
        }
        if (fromColour) FillPictureRect(ScreenSurface, area, transition.Colour);
        else TraceTransition(CopyFromCorner(source, ScreenSurface, width, height, area.Left, area.Top));
        // Native's fade from white copies the back surface to itself here.
        if (kind != PictureTransitionKind.FromWhite) CopyWholeScreen(ScreenSurface, BackSurface);
        return whole ? intervalMs : intervalMs / 16;
    }

    /// <summary>
    /// Begins a reveal in strips (3.37C's 0x4290e0): the source goes to the back surface, and from there strip by strip
    /// to the screen. Kinds 0 to 3 are one strip that grows <paramref name="perStep"/> pixels a picture, 4 to 7 that many
    /// strips which grow a pixel together, and 8 to 11 the same with each strip a picture behind the one before; each
    /// four are from the left, the right, the top and the bottom. Returns native's refusal, for a kind past 11 or where
    /// the area's extent is no multiple of <paramref name="perStep"/>.
    /// </summary>
    public string? BeginPictureStrips(int source, int perStep, int kind)
    {
        const string Function = "関数：SetLineFade エラー：";
        if (kind is < 0 or > 11) return Function + "タイプが不正です．";
        PictureEdges area = PictureTransitionArea;
        int extent = (kind & 2) == 0 ? area.Width : area.Height;
        if (perStep <= 0 || extent % perStep != 0)   // native divides by 0 and stops; it lets a number below 0 through
            return Function + $"{(kind < 4 ? "分割サイズ" : "分割数")}が不正です．"
                   + $"画面の{((kind & 2) == 0 ? "幅" : "高さ")}で割り切れるようにしてください．";
        (int width, int height) = ShownSize(source);
        TraceTransition(CopyFromCorner(source, BackSurface, width, height, area.Left, area.Top));
        bool one = kind < 4;
        // Native's one strip from below takes its place from the area's left edge, not from its top.
        if (kind == 3) area = new PictureEdges(area.Left, area.Left, area.Right, area.Left + area.Height);
        _scene.PictureTransition = new StripTransition(source, area, width, height, kind & 3, one ? 1 : perStep,
                                                       one ? extent : extent / perStep, one ? perStep : 1, kind >= 8);
        return null;
    }

    // The size of what a 3.37C transition shows: the smaller of the area and the source.
    private (int Width, int Height) ShownSize(int source)
    {
        PictureEdges area = PictureTransitionArea;
        return HoldsPictureSurface(source)
            ? (Math.Min(area.Width, _slotDims[source].W), Math.Min(area.Height, _slotDims[source].H))
            : (area.Width, area.Height);
    }

    /// <summary>
    /// The transition's next picture, <paramref name="late"/> intervals further on than the one after the last (0.87D's
    /// 0x418f30, 3.37C's 0x42b820 and 0x429530): native takes the whole intervals its step came late off the transition,
    /// and draws no picture for them. In a window a fade is blended straight into the screen, and a shake goes through
    /// the back surface. False when it was the last: the back surface then holds the picture the transition ends on.
    /// </summary>
    public bool StepPictureTransition(int late)
    {
        bool more = _scene.PictureTransition switch
        {
            LevelTransition levels => StepLevels(levels, late),
            StripTransition strips => StepStrips(strips, late),
            _ => false,
        };
        if (!more) _scene.PictureTransition = null;
        return more;
    }

    private bool StepLevels(LevelTransition transition, int late)
    {
        int jump = unchecked(transition.Step * late);
        int level = transition.Rises
            ? Math.Min(PictureSurfaceOps.FullLevel, transition.Level + jump)
            : Math.Max(0, transition.Level - jump);
        PictureEdges area = transition.Area;
        int width = transition.Width, height = transition.Height;
        switch (transition.Kind)
        {
            case PictureTransitionKind.Crossfade:
                TraceTransition(CrossfadePictures(transition.Source, transition.Target, ScreenSurface, width, height,
                                                  area.Left, area.Top, level));
                break;
            case >= PictureTransitionKind.ShakeVertical:
                int x = transition.Kind switch
                {
                    PictureTransitionKind.ShakeHorizontal => ShakeOffsets[level % 26],
                    PictureTransitionKind.ShakeBoth => ShakeOffsets[level % 13],
                    _ => 0,
                };
                int y = transition.Kind == PictureTransitionKind.ShakeHorizontal ? 0 : ShakeOffsets[level % 26];
                FillPictureRect(BackSurface, area, 0);
                // What the shake moves out of the shown size is cut off, on either side.
                TraceTransition(CopyPlainPart(transition.Source, BackSurface, Math.Max(0, -x), Math.Max(0, -y),
                                              width - Math.Abs(x), height - Math.Abs(y), area.Left + Math.Max(0, x),
                                              area.Top + Math.Max(0, y)));
                PresentBackSurface();
                break;
            default:
                TraceTransition(BlendPictureColour(transition.Source, ScreenSurface, 0, 0, width, height, area.Left,
                                                   area.Top, level, transition.Colour));
                break;
        }
        transition.Level = level + (transition.Rises ? transition.Step : -transition.Step);
        (_scene.LastTransitionLevel, _scene.LastTransitionStep) = (transition.Level, transition.Step);
        if (transition.Rises ? transition.Level <= PictureSurfaceOps.FullLevel : transition.Level >= 0) return true;
        // The last picture stays in the back surface. 3.37C puts it on the screen too where its pictures were sixteen
        // levels apart, since the last of them was not the end of the fade.
        if (FineTransitions && !transition.Shakes && transition.Step != 1)
            ShowLastPicture(transition, ScreenSurface, fromCorner: false);
        ShowLastPicture(transition, BackSurface, fromCorner: false);
        if (!transition.Shakes) ReleaseSurface(ScratchSurface);
        return false;
    }

    // The picture a transition ends on. At the end of a fade in or a shake native takes the source at the area's own place,
    // where every picture before it was from the source's corner (0x429df0). A transition that is not run takes the corner.
    private void ShowLastPicture(LevelTransition transition, int slot, bool fromCorner)
    {
        PictureEdges area = transition.Area;
        if (transition.Kind is PictureTransitionKind.ToBlack or PictureTransitionKind.ToWhite)
            FillPictureRect(slot, area, transition.Colour);
        else if (transition.Kind == PictureTransitionKind.Crossfade || fromCorner)
            TraceTransition(CopyFromCorner(
                transition.Kind == PictureTransitionKind.Crossfade ? transition.Target : transition.Source, slot,
                transition.Width, transition.Height, area.Left, area.Top));
        else
            TraceTransition(CopyPlainPart(transition.Source, slot, area.Left, area.Top, area.Width, area.Height, area.Left,
                                          area.Top));
    }

    // A strip shows what the back surface holds of it, so each picture copies what the strips have grown by. A click
    // whose product with PerStep is below 0 sends native's strip backwards for two thousand million pixels; here it
    // ends the reveal (docs/engine-re.md, "Where the port differs from AGE 3.37C on purpose").
    private bool StepStrips(StripTransition strips, int late)
    {
        int grown = unchecked(strips.PerStep * (late + 1));
        int before = strips.Grown, after = strips.Grown = grown < 0 ? int.MaxValue : before + grown;
        int lag = strips.Staggered ? strips.Count - 1 : 0;
        if (after - lag >= strips.Extent)
        {
            PictureEdges ends = PictureTransitionArea;
            TraceTransition(CopyFromCorner(strips.Source, ScreenSurface, strips.Width, strips.Height, ends.Left, ends.Top));
            CopyWholeScreen(ScreenSurface, BackSurface);
            return false;
        }
        PictureEdges area = strips.Area;
        bool backwards = (strips.Type & 1) != 0, down = (strips.Type & 2) != 0;
        for (int strip = 0; strip < strips.Count; strip++)
        {
            int behind = !strips.Staggered ? 0 : backwards ? strips.Count - 1 - strip : strip;
            int from = Math.Clamp(before - behind, 0, strips.Extent), to = Math.Clamp(after - behind, 0, strips.Extent);
            if (from == to) continue;
            int start = strip * strips.Extent + (backwards ? strips.Extent - to : from), length = to - from;
            PictureCopy copy = down
                ? InPlace(area.Left, area.Top + start, area.Width, length)
                : InPlace(area.Left + start, area.Top, length, area.Height);
            TraceTransition(StretchPictureRect(copy, clipped: true));
        }
        return true;

        static PictureCopy InPlace(int x, int y, int width, int height)
            => new(BackSurface, ScreenSurface, x, y, width, height, x, y, width, height, Opaque: true);
    }

    /// <summary>Runs the transition to its end at once: a run with no clock, or an engine that stops.</summary>
    public void CompletePictureTransition()
    {
        while (StepPictureTransition(PictureSurfaceOps.FullLevel)) { }
    }

    /// <summary>While the player skips messages a transition is not run: its last picture goes to the screen and the back
    /// surface at once (0.87D's handlers, 3.37C's 0x428f80).</summary>
    public void FinishPictureTransition(PictureTransitionKind kind, int source, int target)
    {
        int shown = kind == PictureTransitionKind.Crossfade ? target : source;
        (int width, int height) = FineTransitions ? ShownSize(shown) : (_screenWidth, _screenHeight);
        var transition = new LevelTransition(kind, source, target, PictureTransitionArea, width, height);
        for (int slot = ScreenSurface; slot <= BackSurface; slot++) ShowLastPicture(transition, slot, fromCorner: true);
    }

    // From the source's corner to a place on the screen or the back surface, without a picture's own alpha.
    private string? CopyFromCorner(int source, int destination, int width, int height, int x, int y)
        => CopyPlainPart(source, destination, 0, 0, width, height, x, y);

    private string? CopyPlainPart(int source, int destination, int sourceX, int sourceY, int width, int height, int x, int y)
    {
        var copy = new PictureCopy(source, destination, sourceX, sourceY, width, height, x, y, width, height, Opaque: true);
        return PictureCopyRefusal("関数：ddCpySpriteSurfaceFast エラー：", copy)
               ?? CopyPlainPictureRect(copy, _pictureClips[destination]);
    }

    private void FillPictureRect(int slot, PictureEdges area, int rgb)
        => FillPictureRect(slot, area.Left, area.Top, area.Width, area.Height, rgb);

    private void CopyWholeScreen(int source, int destination)
        => TraceTransition(CopyFromCorner(source, destination, _screenWidth, _screenHeight, 0, 0));

    private void TraceTransition(string? refusal)
    {
        if (refusal != null) _print($"screen transition: AGE's trace 「{refusal}」");
    }
}
