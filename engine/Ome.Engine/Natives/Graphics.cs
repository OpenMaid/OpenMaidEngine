using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>
/// The graphics native (docs/superpowers/specs/2026-11-12-engine-layering-design.md §5.2, §6.3; milestone 7). It owns
/// the retained objects (<see cref="State"/>), the surface table with its pixels (<c>Graphics.Surfaces.cs</c>), the
/// render-target captures and the whole-screen transition (<c>Graphics.Transitions.cs</c>), and it lowers each frame
/// into a frame description (<c>Graphics.Frame.cs</c>) that a renderer or the reference renderer draws.
/// </summary>
/// <remarks>
/// <para>Engine thread only (spec §5.1, rule 4): it runs the ops and lowers the frames, in the input and waits native's
/// frame turns. A surface's image is never written once it has been handed out, so the front end draws a frame with the
/// pixels it was lowered with while the engine thread goes on. The large pixel arrays of images nothing can read any
/// more are used again (<see cref="PixelArrays"/>, <c>OwnedPixels</c>).</para>
/// <para>The movie native (<see cref="Movies"/>) answers which surfaces a movie owns (<see cref="IGraphicsMovies"/>),
/// and it and the text native hear when a surface is released or replaced (<see cref="ISurfaceListener"/>).</para>
/// </remarks>
public sealed partial class Graphics
{
    private readonly ResourceMap? _res;
    private readonly FrameClock _clock;
    private readonly TimelineLog? _timeline;
    private readonly Action<string> _print;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private IGraphicsMovies _movies = NoGraphicsMovies.Instance;
    private ISurfaceListener[] _listeners = [];

    /// <param name="resources">The catalog the surfaces load from; null for a run with no assets.</param>
    /// <param name="clock">The engine's frame clock.</param>
    /// <param name="canvas">The logical screen. Slot 0 begins as it; a canvas of 0 × 0 leaves slot 0 empty.</param>
    /// <param name="timeline"><c>--timeline-log</c>'s writer.</param>
    /// <param name="print">Where diagnostics go (a failed decode).</param>
    /// <param name="decodedImageBudgetBytes">The bytes of decoded catalog images kept (<see
    /// cref="DecodedImageBudgetBytes"/> by default).</param>
    /// <param name="gameRandom">The game's generator (<see cref="GameRandom"/>); a new one seeded from the tick count
    /// when none is given.</param>
    /// <param name="pixelArrays">The pool of large pixel arrays (<see cref="PixelArrays"/>); a new one when none is
    /// given.</param>
    /// <param name="pictures">The engine build's <c>GfxRules.Pictures</c>: with it, scripts draw into surface 0, which
    /// is the screen, and start-up makes surfaces 0 to 2 in place of the composite ones.</param>
    public Graphics(ResourceMap? resources, FrameClock clock, Sys4LogicalCanvas canvas, TimelineLog? timeline = null,
                    Action<string>? print = null, long decodedImageBudgetBytes = DecodedImageBudgetBytes,
                    CrtRandom? gameRandom = null, PixelArrayPool? pixelArrays = null, PictureSurfaceRules? pictures = null)
    {
        _pixels = new OwnedPixels(pixelArrays ?? new PixelArrayPool());
        GameRandom = gameRandom ?? CrtRandom.FromTickCount();
        _images = new ByteBudgetCache<int, RgbaImage?>(decodedImageBudgetBytes);
        _res = resources;
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _timeline = timeline;
        _print = print ?? (_ => { });
        _screenWidth = canvas.Width;
        _screenHeight = canvas.Height;
        if (_screenWidth > 0 && _screenHeight > 0) _slotDims[0] = (_screenWidth, _screenHeight);
        State.Live2DScreen = (_screenWidth, _screenHeight);
        _pictures = pictures;
        if (pictures != null) CreateScreenSurfaces(pictures);
        else CreateCompositeSurfaces();
    }

    /// <summary>A native with no catalog and no screen, for a VM run without a front end: a created surface has its
    /// size, a loaded one loads nothing and reads 0 × 0, and slot 0 is empty. Its generator is
    /// <paramref name="gameRandom"/>, or one seeded from the tick count. <paramref name="pictures"/> is the build's
    /// <c>GfxRules.Pictures</c>, for a build whose scripts draw into the screen.</summary>
    public static Graphics Headless(CrtRandom? gameRandom = null, PictureSurfaceRules? pictures = null)
        => new(null, new FrameClock(), new Sys4LogicalCanvas(0, 0), gameRandom: gameRandom, pictures: pictures);

    /// <summary>The retained objects, the surface records and the presentation channels.</summary>
    public GfxState State { get; } = new();

    /// <summary>The game's generator, the C runtime's <c>rand()</c> (<see cref="CrtRandom"/>): the title's leaves draw
    /// from it, and script memory takes the same one for op 0x60 and Lua.</summary>
    public CrtRandom GameRandom { get; }

    /// <summary>The logical screen.</summary>
    public Sys4LogicalCanvas Canvas => new(_screenWidth, _screenHeight);

    /// <summary>The pool the large pixel arrays of this native's images come from and go back to (memory check notes
    /// §2.9): its surfaces' images and the movie frames it is handed. A movie decoder that hands its frames over rents
    /// from it too.</summary>
    public PixelArrayPool PixelArrays => _pixels.Pool;

    /// <summary>The pool's counts, and the arrays let go that wait for a lowering before they go back to it: for the
    /// memory step. Engine thread.</summary>
    public (PixelArrayPoolUse Pool, int Waiting) PixelArrayUse => (_pixels.Pool.Use, _pixels.Waiting);

    // Which images' arrays go back to the pool, and when (OwnedPixels).
    private readonly OwnedPixels _pixels;

    /// <summary>The movie native's and the text native's way to the images this native owns.</summary>
    internal OwnedPixels Pixels => _pixels;

    /// <summary>The movie native, which answers which surfaces a movie shows (it attaches itself).</summary>
    public void AttachMovies(IGraphicsMovies movies) => _movies = movies ?? NoGraphicsMovies.Instance;

    /// <summary>Add one who hears that a surface is released or replaced: the movie native and the text native.
    /// Listeners hear in the order they were added. Composition adds them before the engine runs.</summary>
    public void Listen(ISurfaceListener listener)
        => _listeners = [.. _listeners, listener ?? throw new ArgumentNullException(nameof(listener))];

    // ---- presentation requests ----

    private bool _presentRequested = true;

    /// <summary>Something changed that the next frame must show (a surface write, an explicit present).</summary>
    public void RequestPresentation() => _presentRequested = true;

    /// <summary>Whether a presentation is requested and not yet taken.</summary>
    public bool PresentationRequested => _presentRequested;

    /// <summary>Take the pending request: true once per request.</summary>
    public bool TakePresentationRequest()
    {
        bool requested = _presentRequested;
        _presentRequested = false;
        return requested;
    }
}

/// <summary>The movie native as the graphics native needs it: which surfaces and resources a movie shows, and which
/// surfaces a movie mask transition draws into.</summary>
public interface IGraphicsMovies
{
    /// <summary>A movie mask transition publishes its frames into the surface's own pixels.</summary>
    bool IsMaskedSurface(int surfaceSlot);

    /// <summary>The frame a movie bound to the surface shows; false when no movie has a frame there.</summary>
    bool TryResolveSurface(int surfaceSlot, out MovieSurfaceFrame? frame);

    /// <summary>A movie is bound to the surface, with or without a frame yet.</summary>
    bool IsBound(int surfaceSlot);

    /// <summary>The frame of the movie that covers the whole screen (<see cref="Movies.StartOnScreen"/>); false when none
    /// does, or before its first.</summary>
    bool TryResolveScreen(out MovieSurfaceFrame? frame);

    /// <summary>The frame of a playing movie of this resource.</summary>
    bool TryResolveResource(long resourceId, out MovieSurfaceFrame? frame);

    /// <summary>The resource is a movie, playing or not, so it never decodes as a picture.</summary>
    bool IsKnownMovieResource(long resourceId);
}

/// <summary>Hears what happens to a surface: the movie native stops the movies on it, and the text native drops the
/// layouts retained on it (implementation plan §3.2, addition 2).</summary>
public interface ISurfaceListener
{
    /// <summary>Before surface <paramref name="slot"/> is released: native deletes the slot's movie first.</summary>
    void SurfaceReleasing(int slot);

    /// <summary>Before a range of surfaces is released.</summary>
    void SurfaceRangeReleasing(int firstSlot, int count);

    /// <summary>Surface <paramref name="slot"/> was released.</summary>
    void SurfaceReleased(int slot);

    /// <summary>A range of surfaces was released.</summary>
    void SurfaceRangeReleased(int firstSlot, int count);

    /// <summary>Surface <paramref name="slot"/>'s pixels were replaced from outside (op 0x1af's thumbnail).</summary>
    void SurfaceReplaced(int slot);

    /// <summary>Surface <paramref name="slot"/>'s movie is deleted and the surface stays: ops 0x1f9 and 0x249 delete it
    /// before they open the resource, so a resource that does not open leaves the slot's pixels and record without
    /// it (docs/engine-re.md, "A failed picture load").</summary>
    void SurfaceMovieDeleted(int slot);
}

internal sealed class NoGraphicsMovies : IGraphicsMovies
{
    public static readonly NoGraphicsMovies Instance = new();

    public bool IsMaskedSurface(int surfaceSlot) => false;

    public bool TryResolveSurface(int surfaceSlot, out MovieSurfaceFrame? frame)
    {
        frame = null;
        return false;
    }

    public bool IsBound(int surfaceSlot) => false;

    public bool TryResolveScreen(out MovieSurfaceFrame? frame)
    {
        frame = null;
        return false;
    }

    public bool TryResolveResource(long resourceId, out MovieSurfaceFrame? frame)
    {
        frame = null;
        return false;
    }

    public bool IsKnownMovieResource(long resourceId) => false;
}
