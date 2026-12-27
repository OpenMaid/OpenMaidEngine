using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>A copy between picture surfaces (ops 0x11, 0xb and 0xe): the two rectangles, whether the key colour's
/// pixels are copied too, and which way the source is turned over.</summary>
public readonly record struct PictureCopy(
    int Source, int Destination, int SourceX, int SourceY, int Width, int Height, int DestinationX, int DestinationY,
    int DestinationWidth, int DestinationHeight, bool Opaque, PictureMirror Mirror = PictureMirror.None);

/// <summary>A rectangle by its edges, as native's workers take one.</summary>
public readonly record struct PictureEdges(int Left, int Top, int Right, int Bottom)
{
    public int Width => Right - Left;
    public int Height => Bottom - Top;
    public bool IsEmpty => Left >= Right || Top >= Bottom;

    public static PictureEdges Of(int x, int y, int width, int height)
        => new(x, y, unchecked(x + width), unchecked(y + height));
}

// The drawing of a build whose screen is a surface (GfxRules.Pictures; the SYS3 builds). It has no retained objects:
// there are 40 or 100 surfaces of opaque pixels, the first of them the screen, and scripts copy, fill and blend
// rectangles between them (docs/engine-re.md, "ARCGameEngine 0.87D" and "AGE 3.37C"). A write to surface 0 is on the
// screen at the next frame turn, where native shows it at once. The blends are in Graphics.PictureBlends.cs and the
// transitions in Graphics.PictureTransitions.cs.
//
// Each method is one of native's workers. It gives back the message native writes to its trace when it refuses the
// work and draws nothing, null otherwise.
public sealed partial class Graphics
{
    /// <summary>The screen, the back surface a script composes in, and the third one native makes at start-up.</summary>
    public const int ScreenSurface = 0, BackSurface = 1, WorkSurface = 2;

    private readonly PictureSurfaceRules? _pictures;

    /// <summary>Whether a movie over the whole screen is opened by its file's name (<see
    /// cref="PictureSurfaceRules.MoviesByName"/>).</summary>
    internal bool OpensScreenMovieByName => _pictures is { MoviesByName: true };
    // What a slot keeps beside its pixels. A create or a load sets the clip rectangle to the whole surface and drops the
    // alpha of the picture before; the key colour stays, whatever the slot holds.
    private PictureEdges[] _pictureClips = [];
    private int[] _pictureKeys = [];
    private readonly Dictionary<int, RgbaImage> _pictureAlphas = [];

    /// <summary>Surface 0 is the screen, and scripts draw into it (<c>GfxRules.Pictures</c>).</summary>
    public bool ScreenIsSurface => _pictures != null;

    // Start-up's three surfaces of the screen's size. Native does not clear them; the port's begin black.
    private void CreateScreenSurfaces(PictureSurfaceRules rules)
    {
        _pictureClips = new PictureEdges[rules.SurfaceCount];
        _pictureKeys = new int[rules.SurfaceCount];
        Array.Fill(_pictureKeys, PictureSurfaceOps.DefaultKey);
        State.ClearSurfaceRecords();
        for (int slot = ScreenSurface; slot <= WorkSurface; slot++) CreateOwnPictureSurface(slot, _screenWidth, _screenHeight);
    }

    private bool IsPictureSlot(int slot) => slot >= 0 && slot < _pictureClips.Length;

    /// <summary>
    /// Op 0xa (0.87D's 0x412c20, 3.37C's 0x41c730): a picture into a surface of its own size. Native opens the file
    /// first, then refuses the screen's three surfaces and a slot past the last one with the box of a picture it cannot
    /// read. A picture's own alpha (an AGF of the second kind) stays beside the surface, whose pixels are opaque: 3.37C's
    /// whole copy and its blend of two pictures go by it (<see cref="CopyPictureRect"/>). Returns the box.
    /// </summary>
    public AgeBoxMessage? LoadPictureSurface(int slot, long resourceId)
    {
        if (_res?.CheckPictureLoad(resourceId) is { Opened: false } unopened) return unopened.Box;
        if (slot <= WorkSurface || !IsPictureSlot(slot))
            return AgeBoxMessage.Keyed(AgeBoxText.PictureLoadFailed, _res?.RecordName(resourceId) ?? $"0x{resourceId:x}");
        _pictureAlphas.Remove(slot);
        AgeBoxMessage? refusal = LoadSurface(slot, resourceId, -1);
        ResetPictureClip(slot);
        if (refusal == null && ReadSurfacePixels(slot) is { } picture && HasAlpha(picture))
        {
            _pictureAlphas[slot] = picture;
            StoreWrittenSurfacePixels(slot, KeepOpaqueCopy(picture));
        }
        return refusal;
    }

    /// <summary>Op 0x1af on such a build: native reads the save's thumbnail with op 0xa's loader and gives it no resource
    /// id (3.30D's 0x409060, called at 0x41a8d3), so a save says of the slot what it says after a load, that nothing is
    /// drawn over its picture. Null for a file that holds no picture, which leaves the slot released.</summary>
    public void LoadThumbnailPicture(int slot, RgbaImage? image)
    {
        if (image == null || !ReplaceSurfacePixels(slot, image))
        {
            ReleasePictureSurface(slot);
            return;
        }
        _pictureAlphas.Remove(slot);
        ResetPictureClip(slot);
        State.RecordPictureWithoutResource(slot);
    }

    private static bool HasAlpha(RgbaImage image)
    {
        for (int at = 3; at < image.Pixels.Length; at += 4)
            if (image.Pixels[at] != 255) return true;
        return false;
    }

    private RgbaImage KeepOpaqueCopy(RgbaImage image)
    {
        RgbaImage copy = CopyOf(image);
        for (int at = 3; at < copy.Pixels.Length; at += 4) copy.Pixels[at] = 255;
        return copy;
    }

    private void ResetPictureClip(int slot)
    {
        (int W, int H) size = _slotDims.GetValueOrDefault(slot);
        _pictureClips[slot] = new PictureEdges(0, 0, size.W, size.H);
    }

    /// <summary>Op 0x15 (3.37C's 0x413400): the rectangle of a surface that copies, fills and blends keep to, until its
    /// next create or load. Native writes it unchecked, so a slot it does not have changes something else there and
    /// nothing here.</summary>
    public string? SetPictureClip(int slot, int x, int y, int width, int height)
    {
        if (!IsPictureSlot(slot)) return $"SURFACE = {slot}: past the surfaces, which AGE does not test";
        _pictureClips[slot] = PictureEdges.Of(x, y, width, height);
        return null;
    }

    /// <summary>Op 0x16 (3.37C's 0x413490): the colour a copy from the surface leaves out. The slot keeps it for whatever
    /// it holds later. The blends go on looking for green.</summary>
    public string? SetPictureKey(int slot, int rgb)
    {
        if (!IsPictureSlot(slot)) return "関数：ddSetColor エラー：不正なsurface";
        _pictureKeys[slot] = rgb & 0xffffff;
        return null;
    }

    // What a stretched copy and the blends of 3.37C keep to. In a window native draws the screen's through surface 30,
    // whose clip rectangle is the whole screen, and only the plain copy and the fill read surface 0's own.
    private PictureEdges BlendClip(int slot)
        => slot == ScreenSurface ? new PictureEdges(0, 0, _slotDims[slot].W, _slotDims[slot].H) : _pictureClips[slot];

    /// <summary>Op 0xf: the slot's surface goes.</summary>
    public void ReleasePictureSurface(int slot)
    {
        if (IsPictureSlot(slot)) ReleaseSurface(slot);
    }

    /// <summary>Op 0x14 (3.37C's 0x40fee0): the fifty surfaces from 42 on go, which its scripts keep a scene's parts
    /// in.</summary>
    public void ReleaseScenePictureSurfaces()
    {
        for (int slot = 42; slot < 92; slot++) ReleasePictureSurface(slot);
    }

    /// <summary>Op 0xd: a surface of the given size, in place of the one the slot held. Native leaves its pixels as the
    /// memory was; the port's are black. The memory it asks for (the fourth operand) shows in nothing.</summary>
    public string? CreatePictureSurface(int slot, int width, int height)
        => CreatePictureSurface(slot, width, height, recorded: true);

    /// <summary>A surface the engine makes for itself: the screen's, a text layout's, a transition's copy. 3.37C makes it
    /// with the worker below op 0xd's (0x4249f0, not 0x451ce0), so what a save says of the slot does not change.</summary>
    public string? CreateOwnPictureSurface(int slot, int width, int height)
        => CreatePictureSurface(slot, width, height, recorded: false);

    private string? CreatePictureSurface(int slot, int width, int height, bool recorded)
    {
        if (!IsPictureSlot(slot)) return "関数：ddCSpriteSurface エラー：不正なサーフェイス";
        _pictureAlphas.Remove(slot);
        if (width <= 0 || height <= 0)
        {
            ReleaseSurface(slot);
            return $"関数：ddCSpriteSurface エラー：画面外サーフェスの設定に失敗しました。W{width} H{height} SPRITE = {slot}";
        }
        CreateSurface(slot, width, height, kind: 0, recorded);
        ResetPictureClip(slot);
        PictureSurfaceOps.Fill(_surfaceImages[slot], 0, 0, width, height, 0);
        ShowScreenWrite(slot);
        return null;
    }

    /// <summary>
    /// Op 0x11 (0.87D's 0x414e10, 3.37C's 0x451980): a copy at the source's size, cut to both clip rectangles in native's
    /// order. 3.37C copies a picture that brought an alpha by that alpha when the script asks for the whole rectangle,
    /// and leaves the key colour out like any other's when it does not.
    /// </summary>
    public string? CopyPictureRect(PictureCopy copy)
    {
        const string Function = "関数：ddCpySpriteSurfaceFast エラー：";
        if (PictureCopyRefusal(Function, copy) is { } refusal) return refusal;
        if (copy.Opaque && _pictures!.MmxBlends && _pictureAlphas.TryGetValue(copy.Source, out RgbaImage? alpha))
            return BlendByPictureAlpha(alpha, copy.Source, copy.Destination, copy.Destination,
                                       PictureEdges.Of(copy.SourceX, copy.SourceY, copy.Width, copy.Height),
                                       PictureEdges.Of(copy.DestinationX, copy.DestinationY, copy.Width, copy.Height),
                                       PictureSurfaceOps.FullLevel);
        return CopyPlainPictureRect(copy, _pictureClips[copy.Destination]);
    }

    /// <summary>The plain copy (3.09H's 0x428b80) into pixels a caller is drawing for surface
    /// <see cref="PictureCopy.Destination"/>, cut as a copy into that surface would be. Nothing without a source.</summary>
    internal void CopyPictureRectInto(RgbaImage pixels, PictureCopy copy)
    {
        if (!HoldsPictureSurface(copy.Source) || !HoldsPictureSurface(copy.Destination)
            || CutPlainCopy(copy, _pictureClips[copy.Destination]) is not { } cut
            || !InsidePictureSurface(copy.Source, cut.SourceX, cut.SourceY, cut.Width, cut.Height)
            || !InsidePictureSurface(copy.Destination, cut.DestinationX, cut.DestinationY, cut.Width, cut.Height)) return;
        RgbaImage source = ReadSurfacePixels(copy.Source)!;
        bool overItself = ReferenceEquals(source, pixels);
        if (overItself) source = CopyOf(source);
        PictureSurfaceOps.Copy(source, pixels, cut.SourceX, cut.SourceY, cut.Width, cut.Height, cut.DestinationX,
                               cut.DestinationY, copy.Opaque, _pictureKeys[copy.Source]);
        if (overItself) _pixels.LetGo(source);
    }

    // The copy without the picture's alpha, as the transitions run it.
    private string? CopyPlainPictureRect(PictureCopy copy, PictureEdges into)
    {
        if (CutPlainCopy(copy, into) is not { } cut) return null;
        if (!InsidePictureSurface(copy.Source, cut.SourceX, cut.SourceY, cut.Width, cut.Height)
            || !InsidePictureSurface(copy.Destination, cut.DestinationX, cut.DestinationY, cut.Width, cut.Height))
            return "関数：ddCpySpriteSurfaceFast エラー：サーフェスへのコピーに失敗しました。"
                   + $"SRCRECT L{cut.SourceX} T{cut.SourceY} R{cut.SourceX + cut.Width} B{cut.SourceY + cut.Height} "
                   + $"DSTRECT L{cut.DestinationX} T{cut.DestinationY} DSRC = {copy.Source} "
                   + $"DST = {copy.Destination}";     // a clip rectangle that is larger than its surface
        int key = _pictureKeys[copy.Source];
        WritePictureSurface(copy.Source, copy.Destination, (source, destination) =>
            PictureSurfaceOps.Copy(source, destination, cut.SourceX, cut.SourceY, cut.Width, cut.Height, cut.DestinationX,
                                   cut.DestinationY, copy.Opaque, key));
        return null;
    }

    // Native's cut of a plain copy to the two clip rectangles; null for one with nothing left.
    private PictureCopy? CutPlainCopy(PictureCopy copy, PictureEdges into)
    {
        PictureEdges from = _pictureClips[copy.Source];
        int left = copy.SourceX, top = copy.SourceY;
        int right = unchecked(left + copy.Width), bottom = unchecked(top + copy.Height);
        int x = copy.DestinationX, y = copy.DestinationY;
        if (x < into.Left) { left += into.Left - x; x = into.Left; }
        if (y < into.Top) { top += into.Top - y; y = into.Top; }
        right -= Math.Max(0, right - left - into.Right + x);
        bottom -= Math.Max(0, bottom - top - into.Bottom + y);
        if (left < from.Left) { x += from.Left - left; left = from.Left; }
        if (top < from.Top) { y += from.Top - top; top = from.Top; }
        right = Math.Min(right, from.Right);
        bottom = Math.Min(bottom, from.Bottom);
        if (left >= right || top >= bottom) return null;
        return copy with
        {
            SourceX = left, SourceY = top, Width = right - left, Height = bottom - top, DestinationX = x, DestinationY = y,
        };
    }

    /// <summary>
    /// Ops 0xb and 0xe (0.87D's 0x414c00 and 0x4152d0, 3.37C's 0x4254d0 and 0x425c80): a copy into a rectangle of any
    /// size. DirectDraw's <c>Blt</c> does it and cuts nothing, so a rectangle that is empty or crosses its surface's edge
    /// copies nothing. 3.37C cuts op 0xb's to the clip rectangles first (<paramref name="clipped"/>).
    /// </summary>
    public string? StretchPictureRect(PictureCopy copy, bool clipped = false)
    {
        const string Function = "関数：ddCpySpriteSurface エラー：";
        if (PictureCopyRefusal(Function, copy) is { } refusal) return refusal;
        PictureEdges from = PictureEdges.Of(copy.SourceX, copy.SourceY, copy.Width, copy.Height);
        PictureEdges to = PictureEdges.Of(copy.DestinationX, copy.DestinationY, copy.DestinationWidth,
                                          copy.DestinationHeight);
        if (clipped && _pictures!.KeepsToClips)
        {
            if (!CutStretch(ref from, ref to, BlendClip(copy.Source), BlendClip(copy.Destination)))
                return Function + $"({to.Left},{to.Top})-({to.Right},{to.Bottom}) crosses an edge and is not a whole "
                       + "multiple of its source, where AGE divides by zero and stops";
            if (from.IsEmpty) return null;
        }
        if (!InsidePictureSurface(copy.Source, from.Left, from.Top, from.Width, from.Height)
            || !InsidePictureSurface(copy.Destination, to.Left, to.Top, to.Width, to.Height))
            return Function + "サーフェスへのコピーに失敗しました。"
                   + $"SRCRECT L{from.Left} T{from.Top} R{from.Right} B{from.Bottom} "
                   + $"DSTRECT L{to.Left} T{to.Top} R{to.Right} B{to.Bottom} DSRC = {copy.Source} DST = {copy.Destination}";
        bool plain = from.Width == to.Width && from.Height == to.Height && copy.Mirror == PictureMirror.None;
        int key = _pictureKeys[copy.Source];
        WritePictureSurface(copy.Source, copy.Destination, (source, destination) =>
        {
            if (plain)
                PictureSurfaceOps.Copy(source, destination, from.Left, from.Top, from.Width, from.Height, to.Left, to.Top,
                                       copy.Opaque, key);
            else
                PictureSurfaceOps.Stretch(source, destination, from.Left, from.Top, from.Width, from.Height, to.Left,
                                          to.Top, to.Width, to.Height, copy.Opaque, copy.Mirror, key);
        });
        return null;
    }

    // 3.37C's cut of a stretched copy (0x4254d0): the destination's edges, then the source's, with the whole quotients of
    // the two extents, so a copy that is not a whole multiple is cut in the wrong place, and one that shrinks cannot be
    // cut on the destination's side: native divides by the quotient, 0. Its lower three edges use the quotient of the
    // widths, native's slip. False where native would divide by zero.
    private static bool CutStretch(ref PictureEdges taken, ref PictureEdges place, PictureEdges source, PictureEdges destination)
    {
        if (taken.Width == 0 || taken.Height == 0) return false;
        int across = place.Width / taken.Width, down = place.Height / taken.Height;
        if (across == 0 && (place.Left < destination.Left || place.Right > destination.Right)
            || down == 0 && (place.Top < destination.Top || place.Bottom > destination.Bottom)) return false;
        if (place.Left < destination.Left)
            (taken, place) = (taken with { Left = taken.Left - (place.Left - destination.Left) / across },
                          place with { Left = destination.Left });
        if (place.Top < destination.Top)
            (taken, place) = (taken with { Top = taken.Top - (place.Top - destination.Top) / down },
                          place with { Top = destination.Top });
        if (place.Right > destination.Right)
            (taken, place) = (taken with { Right = taken.Right - (place.Right - destination.Right) / across },
                          place with { Right = destination.Right });
        if (place.Bottom > destination.Bottom)
            (taken, place) = (taken with { Bottom = taken.Bottom - (place.Bottom - destination.Bottom) / down },
                          place with { Bottom = destination.Bottom });
        if (taken.Left < source.Left)
            (place, taken) = (place with { Left = place.Left - (taken.Left - source.Left) * across }, taken with { Left = source.Left });
        if (taken.Top < source.Top)
            (place, taken) = (place with { Top = place.Top - (taken.Top - source.Top) * across }, taken with { Top = source.Top });
        if (taken.Right > source.Right)
            (place, taken) = (place with { Right = place.Right - (taken.Right - source.Right) * across },
                          taken with { Right = source.Right });
        if (taken.Bottom > source.Bottom)
            (place, taken) = (place with { Bottom = place.Bottom - (taken.Bottom - source.Bottom) * across },
                          taken with { Bottom = source.Bottom });
        return true;
    }

    /// <summary>Op 0xc (0x412b80): the back surface is shown. In a window native copies it to the screen, key colour
    /// and all; in full screen it flips the two, which leaves the old screen in the back surface. The port does what
    /// the window does.</summary>
    public string? PresentBackSurface()
        => CopyPictureRect(new PictureCopy(BackSurface, ScreenSurface, 0, 0, _screenWidth, _screenHeight, 0, 0,
                                           _screenWidth, _screenHeight, Opaque: true));

    /// <summary>Op 0x20 (0.87D's 0x4154f0, 3.09H's 0x429a90, 3.37C's 0x426210): a rectangle filled with 0xRRGGBB, cut to
    /// the surface, or in 3.32I and 3.37C to its clip rectangle. Its left and top edges are cut after its right and bottom
    /// ones were taken from them.</summary>
    public string? FillPictureRect(int slot, int x, int y, int width, int height, int rgb)
    {
        if (!HoldsPictureSurface(slot)) return "関数：ddCpySpriteSurface エラー：不正なdestsurface";
        PictureEdges clip = _pictures!.FillKeepsToClip
            ? _pictureClips[slot]
            : new PictureEdges(0, 0, _slotDims[slot].W, _slotDims[slot].H);
        int right = unchecked(x + width), bottom = unchecked(y + height);
        if ((right | bottom) < 0) return null;
        int left = Math.Max(clip.Left, x), top = Math.Max(clip.Top, y);
        right = Math.Min(right, clip.Right);
        bottom = Math.Min(bottom, clip.Bottom);
        if (left >= right || top >= bottom) return null;
        if (!InsidePictureSurface(slot, left, top, right - left, bottom - top))
            return $"関数：ddCpySpriteSurface エラー：Blt (Fill)RECT L{left} T{top} R{right} B{bottom}";
        WritePictureSurface(slot, slot, (_, destination) =>
            PictureSurfaceOps.Fill(destination, left, top, right - left, bottom - top, rgb), sameIsStable: false);
        return null;
    }

    /// <summary>
    /// Op 0x17 (3.09H's 0x429670): a surface turned over in place, its picture's alpha with it. Native copies the surface
    /// into surface 32 within its clip rectangle, copies that back mirrored and releases surface 32.
    /// </summary>
    public string? MirrorPictureSurface(int slot, PictureMirror mirror)
    {
        const string Function = "関数：ddMirrorSurface エラー：";
        if (!IsPictureSlot(slot)) return Function + "surface指定が不正．";
        if (!HoldsPictureSurface(slot)) return Function + $"サーフェイスに画像が読み込まれていません SURFACE={slot}";
        (int width, int height) = _slotDims[slot];
        CreateOwnPictureSurface(MirrorCopySurface, width, height);
        CopyPlainPictureRect(new PictureCopy(slot, MirrorCopySurface, 0, 0, width, height, 0, 0, width, height, Opaque: true),
                             _pictureClips[MirrorCopySurface]);
        WritePictureSurface(MirrorCopySurface, slot, (from, to) => PictureSurfaceOps.Stretch(
            from, to, 0, 0, width, height, 0, 0, width, height, opaque: true, mirror));
        ReleasePictureSurface(MirrorCopySurface);
        if (_pictureAlphas.TryGetValue(slot, out RgbaImage? alpha))
        {
            RgbaImage turned = CopyOf(alpha);   // the picture itself may be the catalog's, which others show
            PictureSurfaceOps.Stretch(alpha, turned, 0, 0, alpha.Width, alpha.Height, 0, 0, alpha.Width, alpha.Height,
                                      opaque: true, mirror);
            _pictureAlphas[slot] = turned;
        }
        return null;
    }

    private const int MirrorCopySurface = 0x20;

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

    /// <summary>Whether <paramref name="slot"/> is one of the build's surfaces and holds one.</summary>
    public bool HoldsPictureSurface(int slot)
        => IsPictureSlot(slot) && HoldsSurface(slot) && ReadSurfacePixels(slot) != null;

    // Native tests the slots first, then the source's surface, then the destination's.
    private string? PictureCopyRefusal(string function, PictureCopy copy)
        => !IsPictureSlot(copy.Source) ? function + "不正なsrcsurface"
           : !IsPictureSlot(copy.Destination) ? function + "不正なdestsurface"
           : !HoldsPictureSurface(copy.Source)
               ? function + $"コピー元のサーフェイスに画像が読み込まれていません SURFACE={copy.Source}"
           : !HoldsPictureSurface(copy.Destination)
               ? function + $"コピー先のサーフェイスに画像が読み込まれていません SURFACE={copy.Destination}"
           : null;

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

    /// <summary>The movie over the whole screen is over (<see cref="Movies.StartOnScreen"/>): its last picture stays in
    /// the third surface, where native's movie draws, and on the screen, where its tick copied it stretched.</summary>
    internal void KeepScreenMovie(RgbaImage last)
    {
        WritePictureSurface(WorkSurface, WorkSurface, (_, work) => PictureSurfaceOps.Copy(
            last, work, 0, 0, Math.Min(last.Width, work.Width), Math.Min(last.Height, work.Height), 0, 0, opaque: true),
            sameIsStable: false);
        WritePictureSurface(ScreenSurface, ScreenSurface, (_, screen) => PictureSurfaceOps.Stretch(
            last, screen, 0, 0, last.Width, last.Height, 0, 0, screen.Width, screen.Height, opaque: true,
            PictureMirror.None), sameIsStable: false);
        _pixels.LetGo(last);
    }

    // The screen's pixels, at the bottom of the frame, or the movie that covers it.
    private void LowerScreenSurface(List<FrameItem> items)
    {
        if (_movies.TryResolveScreen(out MovieSurfaceFrame? movie) && movie != null)
        {
            RgbaImage picture = movie.Image;
            NoteResolved(picture);
            items.Add(new FrameItem(FrameItemKind.Texture, picture, movie.AssetId, true, WorkSurface, -1, 0, 0,
                                    picture.Width, picture.Height,
                                    new Affine2D(_screenWidth / (double)picture.Width, 0, 0,
                                                 _screenHeight / (double)picture.Height, 0, 0), 1f, 0xffffff, 0, true,
                                    BlendKind.Alpha));
            return;
        }
        if (ResolveSurfaceTexture(ScreenSurface, 0) is not { } screen) return;
        items.Add(new FrameItem(FrameItemKind.Texture, screen.Image, screen.AssetId, true, ScreenSurface, -1, 0, 0,
                                screen.Image.Width, screen.Image.Height, new Affine2D(1, 0, 0, 1, 0, 0), 1f, 0xffffff, 0,
                                true, BlendKind.Alpha));
    }
}
