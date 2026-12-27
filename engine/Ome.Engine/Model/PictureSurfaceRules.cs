namespace Ome.Engine.Model;

/// <summary>The steps of a build's screen transitions over its picture surfaces.</summary>
public enum PictureTransitionSteps
{
    /// <summary>AGE 0.87D (0x418b50): a fade has fifteen or sixteen pictures, a sixteenth apart, and each waits the
    /// operand's interval from the picture before. No input ends one, and the triggers that arrive stay latched.</summary>
    Sixteenths,

    /// <summary>AGE 3.37C (0x42b210), and 3.09H likewise: a fade runs over 256 levels. An interval of up to 64 ms is a sixteenth's, as in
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
/// <param name="SurfaceCount">The surfaces a script can name: 40 in AGE 0.87D, 100 in 3.09H and 3.37C.</param>
/// <param name="MmxBlends">Whether the blends run the MMX workers of 3.09H and 3.37C over 256 levels, cut the three
/// rectangles of ops 0x1f and 0x34 together, and go by the alpha channel a loaded picture brought
/// (PictureSurfaceOps.Mmx.cs). 0.87D works in sixteenths, refuses a rectangle that crosses an edge, and has no picture
/// with an alpha channel.</param>
/// <param name="KeepsToClips">Whether a stretched copy and a colour blend (ops 0xb, 0x1e) are cut to the clip rectangles
/// of their surfaces, as in 3.37C. 0.87D, 3.09H and the builds up to 3.32I refuse them when a rectangle crosses an edge
/// (3.09H's 0x430300). 3.09H has clip rectangles, and the plain copy (op 0x11) and the blends of three surfaces keep to
/// them; in 0.87D the surface is the only one there is.</param>
/// <param name="FillKeepsToClip">Whether a fill (op 0x20) is cut to its surface's clip rectangle, as in 3.32I (0x4247e0)
/// and 3.37C (0x426210). The builds before them cut it to the whole surface (3.09H's 0x429a90).</param>
/// <param name="Transitions">The steps of the screen transitions.</param>
/// <param name="MoviesByName">Whether op 0x1c0 opens its movie by the file's name, as in 3.09H (0x445420) and 3.21F
/// (0x4491c0), so that the shared profile does not mark it seen. 3.30D (0x440880), 3.32I (0x440d30, 0x4415e0) and 3.37C
/// (0x444320, 0x444c00) open it through the catalog, which marks it.</param>
public sealed record PictureSurfaceRules(int SurfaceCount, bool MmxBlends = false, bool KeepsToClips = false,
                                         bool FillKeepsToClip = false,
                                         PictureTransitionSteps Transitions = PictureTransitionSteps.Sixteenths,
                                         bool MoviesByName = false);
