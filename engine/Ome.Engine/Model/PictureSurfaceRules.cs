namespace Ome.Engine.Model;

/// <summary>The steps of a build's screen transitions over its picture surfaces.</summary>
public enum PictureTransitionSteps
{
    /// <summary>AGE 0.87D (0x418b50): a fade has fifteen or sixteen pictures, a sixteenth apart, and each waits the
    /// operand's interval from the picture before. No input ends one, and the triggers that arrive stay latched.</summary>
    Sixteenths,

    /// <summary>AGE 3.37C (0x42b210): a fade runs over 256 levels. An interval of up to 64 ms is a sixteenth's, as in
    /// 0.87D; a longer one is divided by sixteen and each level is drawn. The levels fall due on a grid from the start,
    /// the latched triggers are dropped as a transition begins, and system:EffectSkipOnClick lets a click end it.</summary>
    Fine,
}

/// <summary>
/// How a SYS3 build draws, whose screen is one of the surfaces its scripts draw into (<see
/// cref="GfxRules.Pictures"/>): start-up makes surfaces 0 to 2 at the screen's size, scripts copy, fill and blend
/// rectangles between surfaces of opaque pixels, a write to surface 0 shows at once, and the screen transitions (ops
/// 0x21 to 0x2a) blend into it and leave their last picture in surface 1 (docs/engine-re.md, "ARCGameEngine 0.87D" and
/// "AGE 3.37C"). The later builds draw a frame from retained objects over a background colour.
/// </summary>
/// <param name="SurfaceCount">The surfaces a script can name: 40 in AGE 0.87D, 100 in 3.37C.</param>
/// <param name="ClipsBlends">Whether a stretched copy and the blends (ops 0xb, 0x1e, 0x1f, 0x34) are cut to the clip
/// rectangles of their surfaces, as in 3.37C. 0.87D refuses a rectangle that crosses an edge, and has no clip rectangle
/// but the surface itself. The plain copy and the fill (ops 0x11, 0x20) are cut in both. The same builds blend with
/// 3.37C's MMX formulas over 256 levels, and by the alpha channel a loaded picture brought (PictureSurfaceOps.Mmx.cs);
/// 0.87D works in sixteenths and has no picture with an alpha channel.</param>
/// <param name="Transitions">The steps of the screen transitions.</param>
public sealed record PictureSurfaceRules(int SurfaceCount, bool ClipsBlends = false,
                                         PictureTransitionSteps Transitions = PictureTransitionSteps.Sixteenths);
