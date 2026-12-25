using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>What a picture transition does, in native's numbers (AGE 0.87D's 0x418b50): op 0x21, 0x22, 0x23 and 0x24's
/// fades, op 0x25's crossfade and op 0x2a's three shakes.</summary>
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

/// <summary>A copy between picture surfaces (ops 0x11, 0xb and 0xe): the two rectangles, whether the key colour's
/// pixels are copied too, and which way the source is turned over.</summary>
public readonly record struct PictureCopy(
    int Source, int Destination, int SourceX, int SourceY, int Width, int Height, int DestinationX, int DestinationY,
    int DestinationWidth, int DestinationHeight, bool Opaque, PictureMirror Mirror = PictureMirror.None);

// The drawing of a build whose screen is a surface (GfxRules.ScreenIsSurface; AGE 0.87D). It has no retained objects: 40
// surfaces of opaque pixels, the first of them the screen, and scripts copy, fill and blend rectangles between them
// (docs/engine-re.md, "ARCGameEngine 0.87D"). A write to surface 0 is on the screen at the next frame turn, where native
// shows it at once.
//
// Each method is one of native's workers. It gives back the message native writes to its trace when it refuses the
// work and draws nothing, null otherwise.
public sealed partial class Graphics
{
    /// <summary>The picture surfaces a script can name, 0 to 39.</summary>
    public const int PictureSurfaceCount = 40;

    /// <summary>The screen, the back surface a script composes in, and the third one native makes at start-up.</summary>
    public const int ScreenSurface = 0, BackSurface = 1, WorkSurface = 2;

    /// <summary>The engine build's <c>GfxRules.ScreenIsSurface</c>: surface 0 is the screen, and scripts draw into
    /// it.</summary>
    public bool ScreenIsSurface { get; }

    // Start-up's three surfaces of the screen's size. Native does not clear them; the port's begin black.
    private void CreateScreenSurfaces()
    {
        for (int slot = ScreenSurface; slot <= WorkSurface; slot++) CreatePictureSurface(slot, _screenWidth, _screenHeight);
    }

    /// <summary>
    /// Op 0xa (0x412c20): a picture into a surface of its own size. Native opens the file first, then refuses the
    /// screen's three surfaces and a slot past the last one with the box of a picture it cannot read. Returns the box.
    /// </summary>
    public AgeBoxMessage? LoadPictureSurface(int slot, long resourceId)
    {
        if (_res?.CheckPictureLoad(resourceId) is { Opened: false } unopened) return unopened.Box;
        if (slot is <= WorkSurface or >= PictureSurfaceCount)
            return AgeBoxMessage.Keyed(AgeBoxText.PictureLoadFailed, _res?.RecordName(resourceId) ?? $"0x{resourceId:x}");
        return LoadSurface(slot, resourceId, -1);
    }

    /// <summary>Op 0xf: the slot's surface goes.</summary>
    public void ReleasePictureSurface(int slot)
    {
        if (slot is >= 0 and < PictureSurfaceCount) ReleaseSurface(slot);
    }

    /// <summary>Op 0xd: a surface of the given size, in place of the one the slot held. Native leaves its pixels as the
    /// memory was; the port's are black. The memory it asks for (the fourth operand) shows in nothing.</summary>
    public string? CreatePictureSurface(int slot, int width, int height)
    {
        if (slot is < 0 or >= PictureSurfaceCount) return "関数：ddCSpriteSurface エラー：不正なサーフェイス";
        if (width <= 0 || height <= 0)
        {
            ReleaseSurface(slot);
            return $"関数：ddCSpriteSurface エラー：画面外サーフェスの設定に失敗しました。W{width} H{height} SPRITE = {slot}";
        }
        CreateSurface(slot, width, height);
        PictureSurfaceOps.Fill(_surfaceImages[slot], 0, 0, width, height, 0);
        ShowScreenWrite(slot);
        return null;
    }

    /// <summary>Op 0x11 (0x414e10): a copy at the source's size, cut to both surfaces in native's order.</summary>
    public string? CopyPictureRect(PictureCopy copy)
    {
        const string Function = "関数：ddCpySpriteSurfaceFast エラー：";
        if (PictureCopyRefusal(Function, copy) is { } refusal) return refusal;
        (int W, int H) from = _slotDims[copy.Source], to = _slotDims[copy.Destination];
        int left = copy.SourceX, top = copy.SourceY;
        int right = unchecked(left + copy.Width), bottom = unchecked(top + copy.Height);
        int x = copy.DestinationX, y = copy.DestinationY;
        if (x < 0) { left -= x; x = 0; }
        if (y < 0) { top -= y; y = 0; }
        right -= Math.Max(0, right - left - to.W + x);
        bottom -= Math.Max(0, bottom - top - to.H + y);
        if (left < 0) { x -= left; left = 0; }
        if (top < 0) { y -= top; top = 0; }
        right = Math.Min(right, from.W);
        bottom = Math.Min(bottom, from.H);
        if (left >= right || top >= bottom) return null;
        int width = right - left, height = bottom - top;
        WritePictureSurface(copy.Source, copy.Destination, (source, destination) =>
            PictureSurfaceOps.Copy(source, destination, left, top, width, height, x, y, copy.Opaque));
        return null;
    }

    /// <summary>Ops 0xb and 0xe (0x414c00, 0x4152d0): a copy into a rectangle of any size. DirectDraw's <c>Blt</c> does
    /// it and cuts nothing, so a rectangle that is empty or crosses its surface's edge copies nothing.</summary>
    public string? StretchPictureRect(PictureCopy copy)
    {
        const string Function = "関数：ddCpySpriteSurface エラー：";
        if (PictureCopyRefusal(Function, copy) is { } refusal) return refusal;
        if (!InsidePictureSurface(copy.Source, copy.SourceX, copy.SourceY, copy.Width, copy.Height)
            || !InsidePictureSurface(copy.Destination, copy.DestinationX, copy.DestinationY, copy.DestinationWidth,
                                     copy.DestinationHeight))
            return Function + "サーフェスへのコピーに失敗しました。"
                   + $"SRCRECT L{copy.SourceX} T{copy.SourceY} R{copy.SourceX + copy.Width} B{copy.SourceY + copy.Height} "
                   + $"DSTRECT L{copy.DestinationX} T{copy.DestinationY} R{copy.DestinationX + copy.DestinationWidth} "
                   + $"B{copy.DestinationY + copy.DestinationHeight} DSRC = {copy.Source} DST = {copy.Destination}";
        bool plain = copy.Width == copy.DestinationWidth && copy.Height == copy.DestinationHeight
                     && copy.Mirror == PictureMirror.None;
        WritePictureSurface(copy.Source, copy.Destination, (source, destination) =>
        {
            if (plain)
                PictureSurfaceOps.Copy(source, destination, copy.SourceX, copy.SourceY, copy.Width, copy.Height,
                                       copy.DestinationX, copy.DestinationY, copy.Opaque);
            else
                PictureSurfaceOps.Stretch(source, destination, copy.SourceX, copy.SourceY, copy.Width, copy.Height,
                                          copy.DestinationX, copy.DestinationY, copy.DestinationWidth,
                                          copy.DestinationHeight, copy.Opaque, copy.Mirror);
        });
        return null;
    }

    /// <summary>Op 0xc (0x412b80): the back surface is shown. In a window native copies it to the screen, key colour
    /// and all; in full screen it flips the two, which leaves the old screen in the back surface. The port does what
    /// the window does.</summary>
    public string? PresentBackSurface()
        => CopyPictureRect(new PictureCopy(BackSurface, ScreenSurface, 0, 0, _screenWidth, _screenHeight, 0, 0,
                                           _screenWidth, _screenHeight, Opaque: true));

    /// <summary>Op 0x20 (0x4154f0): a rectangle filled with 0xRRGGBB, cut to the surface. Its left and top edges are cut
    /// after its right and bottom ones were taken from them.</summary>
    public string? FillPictureRect(int slot, int x, int y, int width, int height, int rgb)
    {
        if (!HoldsPictureSurface(slot)) return "関数：ddCpySpriteSurface エラー：不正なdestsurface";
        (int W, int H) size = _slotDims[slot];
        int right = unchecked(x + width), bottom = unchecked(y + height);
        if ((right | bottom) < 0) return null;
        int left = Math.Max(0, x), top = Math.Max(0, y);
        right = Math.Min(right, size.W);
        bottom = Math.Min(bottom, size.H);
        if (left >= right || top >= bottom) return null;
        WritePictureSurface(slot, slot, (_, destination) =>
            PictureSurfaceOps.Fill(destination, left, top, right - left, bottom - top, rgb), sameIsStable: false);
        return null;
    }

    /// <summary>Op 0x1e (0x417130): <paramref name="level"/> sixteenths of a colour over the source's rectangle, into the
    /// destination at the same place. A level outside 0 to 16 draws nothing.</summary>
    public string? BlendPictureColour(int source, int destination, int x, int y, int width, int height, int level, int rgb)
        => BlendPictureColour(source, destination, x, y, width, height, x, y, level, rgb);

    /// <summary>The same worker with a place of its own in the destination, as a highlighted choice has
    /// (0x41c6a0).</summary>
    public string? BlendPictureColour(int source, int destination, int x, int y, int width, int height,
                                      int destinationX, int destinationY, int level, int rgb)
    {
        if (level is < 0 or > PictureSurfaceOps.FullLevel) return null;
        if (!HoldsPictureSurface(source)) return $"関数：GrtoX エラー：転送元の画像が読み込まれていませんSURFACE = {source}";
        if (!HoldsPictureSurface(destination))
            return $"関数：GrtoX エラー：転送先の画像が読み込まれていませんSURFACE = {destination}";
        if ((BlendRectRefusal("転送元", source, x, y, width, height)
             ?? BlendRectRefusal("転送先", destination, destinationX, destinationY, width, height)) is { } refusal)
            return refusal;
        if (width <= 0 || height <= 0) return null;
        WritePictureSurface(source, destination, (from, to) =>
            PictureSurfaceOps.BlendColour(from, to, x, y, width, height, destinationX, destinationY, level, rgb),
            sameIsStable: false);
        return null;
    }

    /// <summary>Op 0x1f (0x417880): <paramref name="level"/> sixteenths of the second source over the rest of the first,
    /// into the destination. The second is read at the destination's place. A level outside 0 to 16 draws
    /// nothing. Where the second is the destination too, native reads that surface's first byte for every pixel, a flat
    /// grey; the port reads it in place, and no script names one surface twice.</summary>
    public string? BlendPictures(int first, int second, int destination, int firstX, int firstY, int width, int height,
                                 int x, int y, int destinationWidth, int destinationHeight, int level)
    {
        if (level is < 0 or > PictureSurfaceOps.FullLevel) return null;
        if (!HoldsPictureSurface(first)) return $"関数：GrtoT エラー：転送元の画像が読み込まれていませんSURFACE = {first}";
        if (!HoldsPictureSurface(second)) return $"関数：GrtoT エラー：転送元の画像が読み込まれていませんSURFACE = {second}";
        if (!HoldsPictureSurface(destination))
            return $"関数：GrtoT エラー：転送先の画像が読み込まれていませんSURFACE = {destination}";
        if ((BlendRectRefusal("転送元", first, firstX, firstY, width, height)
             ?? BlendRectRefusal("転送先", destination, x, y, destinationWidth, destinationHeight)) is { } refusal)
            return refusal;
        if (destinationWidth <= 0 || destinationHeight <= 0) return null;
        // Native walks the destination's extent in the two sources, whatever theirs is, and tests neither end.
        if (!InsidePictureSurface(first, firstX, firstY, destinationWidth, destinationHeight)
            || !InsidePictureSurface(second, x, y, destinationWidth, destinationHeight))
            return $"SURFACE = {first} / {second}: ({x},{y}) {destinationWidth} x {destinationHeight} reads past a source's "
                   + "end, which AGE does not test and the port does not model";
        RgbaImage two = ReadSurfacePixels(second)!;
        WritePictureSurface(first, destination, (from, to) =>
            PictureSurfaceOps.BlendTwo(from, two, to, firstX, firstY, destinationWidth, destinationHeight, x, y, level),
            sameIsStable: false);
        return null;
    }

    /// <summary>The text native draws glyphs into a surface: <paramref name="draw"/> gets its opaque pixels, and an empty
    /// slot draws nothing.</summary>
    internal void DrawIntoPictureSurface(int slot, Action<RgbaImage> draw)
    {
        if (HoldsPictureSurface(slot)) WritePictureSurface(slot, slot, (_, image) => draw(image), sameIsStable: false);
    }

    /// <summary>Op 0x13 (0x415840): a surface's width and height, and 1 when it lies in video memory. The port's lie in
    /// none, as native's do when a script asks for no other memory. An empty slot reads 0, 0, 0.</summary>
    public (int Width, int Height, int InVideoMemory) QueryPictureSurface(int slot)
        => HoldsPictureSurface(slot) && _slotDims[slot] is var size ? (size.W, size.H, 0) : (0, 0, 0);

    /// <summary>Whether <paramref name="slot"/> is one of the forty and holds a surface.</summary>
    public bool HoldsPictureSurface(int slot)
        => slot is >= 0 and < PictureSurfaceCount && HoldsSurface(slot) && ReadSurfacePixels(slot) != null;

    // Native tests the slots first, then the source's surface, then the destination's.
    private string? PictureCopyRefusal(string function, PictureCopy copy)
        => copy.Source is < 0 or >= PictureSurfaceCount ? function + "不正なsrcsurface"
           : copy.Destination is < 0 or >= PictureSurfaceCount ? function + "不正なdestsurface"
           : !HoldsPictureSurface(copy.Source)
               ? function + $"コピー元のサーフェイスに画像が読み込まれていません SURFACE={copy.Source}"
           : !HoldsPictureSurface(copy.Destination)
               ? function + $"コピー先のサーフェイスに画像が読み込まれていません SURFACE={copy.Destination}"
           : null;

    // The blends' rectangle test: left | top | (width - right) | (height - bottom) is negative, in 32 bits.
    private string? BlendRectRefusal(string which, int slot, int x, int y, int width, int height)
    {
        (int W, int H) size = _slotDims[slot];
        int right = unchecked(x + width), bottom = unchecked(y + height);
        return unchecked(x | y | (size.W - right) | (size.H - bottom)) < 0
            ? $"関数：GrtoX エラー：{which}の座標が不正です ({x},{y})-({right},{bottom})" : null;
    }

    private bool InsidePictureSurface(int slot, int x, int y, int width, int height)
    {
        (int W, int H) size = _slotDims[slot];
        return x >= 0 && y >= 0 && width > 0 && height > 0 && (long)x + width <= size.W && (long)y + height <= size.H;
    }

    // Runs a write of one surface into another over their pixels. Within one surface a copy reads the pixels as they
    // were before it (sameIsStable), so it reads a copy of them; a blend reads each pixel before it writes it and needs
    // none.
    private void WritePictureSurface(int source, int destination, Action<RgbaImage, RgbaImage> write,
                                     bool sameIsStable = true)
    {
        RgbaImage from = ReadSurfacePixels(source)!;
        RgbaImage current = ReadSurfacePixels(destination)!;
        RgbaImage updated = WritableSurfacePixels(destination, current);
        bool overItself = ReferenceEquals(from, updated);
        RgbaImage read = overItself && sameIsStable ? CopyOf(from) : from;
        write(read, updated);
        if (overItself && sameIsStable) _pixels.LetGo(read);
        StoreWrittenSurfacePixels(destination, updated);
        ShowScreenWrite(destination);
    }

    private void ShowScreenWrite(int slot)
    {
        if (slot == ScreenSurface) RequestPresentation();
    }

    // The screen's pixels, at the bottom of the frame.
    private void LowerScreenSurface(List<FrameItem> items)
    {
        if (ResolveSurfaceTexture(ScreenSurface, 0) is not { } screen) return;
        items.Add(new FrameItem(FrameItemKind.Texture, screen.Image, screen.AssetId, true, ScreenSurface, -1, 0, 0,
                                screen.Image.Width, screen.Image.Height, new Affine2D(1, 0, 0, 1, 0, 0), 1f, 0xffffff, 0,
                                true, BlendKind.Alpha));
    }

    // ---- transitions (ops 0x21 to 0x25 and 0x2a) ----

    // The shakes' offsets, by the level left (0x418f30's table; the sideways one of a shake both ways runs over its first
    // half alone).
    private static ReadOnlySpan<int> ShakeOffsets =>
        [0, 5, 10, 14, 17, 19, 20, 19, 17, 14, 10, 5, 0, 0, -5, -10, -14, -17, -19, -20, -19, -17, -14, -10, -5, 0];

    private sealed record PictureTransition(PictureTransitionKind Kind, int Source, int Target)
    {
        public int Level { get; set; }

        public int Colour => Kind is PictureTransitionKind.FromWhite or PictureTransitionKind.ToWhite ? 0xffffff : 0;
    }

    /// <summary>A picture transition runs.</summary>
    public bool PictureTransitionRunning => _scene.PictureTransition != null;

    /// <summary>
    /// Begins a picture transition (0x418b50): its first picture goes through the back surface to the screen, black or
    /// white for a fade in and the source for the rest. The fades and the crossfade have sixteen levels, a shake
    /// <paramref name="count"/> and one more. Native makes surface 32 at the screen's size for a fade and releases it at
    /// the end, so a surface a script kept there goes.
    /// </summary>
    public void BeginPictureTransition(PictureTransitionKind kind, int source, int target, int count)
    {
        var transition = new PictureTransition(kind, source, target);
        bool shake = kind >= PictureTransitionKind.ShakeVertical;
        if (!shake) CreatePictureSurface(ScratchSurface, _screenWidth, _screenHeight);
        if (kind is PictureTransitionKind.FromBlack or PictureTransitionKind.FromWhite)
        {
            FillPictureRect(BackSurface, 0, 0, _screenWidth, _screenHeight, transition.Colour);
            transition.Level = PictureSurfaceOps.FullLevel - 1;
        }
        else
        {
            TraceTransition(StretchPictureRect(new PictureCopy(source, BackSurface, 0, 0, _screenWidth, _screenHeight,
                                                               0, 0, _screenWidth, _screenHeight, Opaque: true)));
            transition.Level = shake ? count : 1;
        }
        PresentBackSurface();
        _scene.PictureTransition = transition;
    }

    /// <summary>
    /// The transition's next picture, <paramref name="late"/> levels further on than the one after the last (0x418f30):
    /// native takes the whole intervals its step came late off a fade, and draws no picture for them. In a window a fade
    /// is blended straight into the screen, and a shake goes through the back surface. False when it was the last: the
    /// back surface then holds the picture the transition ends on.
    /// </summary>
    public bool StepPictureTransition(int late)
    {
        if (_scene.PictureTransition is not { } transition) return false;
        bool rising = transition.Kind is PictureTransitionKind.ToBlack or PictureTransitionKind.ToWhite
                                      or PictureTransitionKind.Crossfade;
        int level = transition.Level = rising
            ? Math.Min(PictureSurfaceOps.FullLevel, transition.Level + late)
            : Math.Max(0, transition.Level - late);
        switch (transition.Kind)
        {
            case PictureTransitionKind.Crossfade:
                TraceTransition(BlendPictures(transition.Source, transition.Target, ScreenSurface, 0, 0, _screenWidth,
                                              _screenHeight, 0, 0, _screenWidth, _screenHeight, level));
                break;
            case >= PictureTransitionKind.ShakeVertical:
                int x = transition.Kind switch
                {
                    PictureTransitionKind.ShakeHorizontal => ShakeOffsets[level % 26],
                    PictureTransitionKind.ShakeBoth => ShakeOffsets[level % 13],
                    _ => 0,
                };
                int y = transition.Kind == PictureTransitionKind.ShakeHorizontal ? 0 : ShakeOffsets[level % 26];
                FillPictureRect(BackSurface, 0, 0, _screenWidth, _screenHeight, 0);
                TraceTransition(CopyWholeScreen(transition.Source, BackSurface, x, y));
                PresentBackSurface();
                break;
            default:
                TraceTransition(BlendPictureColour(transition.Source, ScreenSurface, 0, 0, _screenWidth, _screenHeight,
                                                   level, transition.Colour));
                break;
        }
        transition.Level += rising ? 1 : -1;
        if (rising ? transition.Level <= PictureSurfaceOps.FullLevel : transition.Level >= 0) return true;
        EndPictureTransition(transition);
        return false;
    }

    /// <summary>Runs the transition to its end at once: a run with no clock, or an engine that stops.</summary>
    public void CompletePictureTransition()
    {
        while (StepPictureTransition(PictureSurfaceOps.FullLevel)) { }
    }

    private void EndPictureTransition(PictureTransition transition)
    {
        _scene.PictureTransition = null;
        if (transition.Kind is PictureTransitionKind.ToBlack or PictureTransitionKind.ToWhite)
            FillPictureRect(BackSurface, 0, 0, _screenWidth, _screenHeight, transition.Colour);
        else
            CopyWholeScreen(transition.Kind == PictureTransitionKind.Crossfade ? transition.Target : transition.Source,
                            BackSurface, 0, 0);
        if (transition.Kind <= PictureTransitionKind.Crossfade) ReleaseSurface(ScratchSurface);
    }

    /// <summary>While the player skips messages a transition is not run: its last picture goes to the screen and the back
    /// surface at once.</summary>
    public void FinishPictureTransition(PictureTransitionKind kind, int source, int target)
    {
        for (int slot = ScreenSurface; slot <= BackSurface; slot++)
            if (kind is PictureTransitionKind.ToBlack or PictureTransitionKind.ToWhite)
                FillPictureRect(slot, 0, 0, _screenWidth, _screenHeight,
                                kind == PictureTransitionKind.ToWhite ? 0xffffff : 0);
            else
                TraceTransition(CopyWholeScreen(kind == PictureTransitionKind.Crossfade ? target : source, slot, 0, 0));
    }

    private string? CopyWholeScreen(int source, int destination, int x, int y)
        => CopyPictureRect(new PictureCopy(source, destination, 0, 0, _screenWidth, _screenHeight, x, y, _screenWidth,
                                           _screenHeight, Opaque: true));

    private void TraceTransition(string? refusal)
    {
        if (refusal != null) _print($"screen transition: AGE's trace 「{refusal}」");
    }
}
