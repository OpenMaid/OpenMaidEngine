using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>A texture a surface or a resource resolves to: its pixels, a name for the logs, its asset id, and whether
/// its pixels are replaced while it is shown (a script-drawn surface, a movie).</summary>
public readonly record struct SurfaceTexture(RgbaImage Image, string Name, int AssetId, bool IsDynamic);

// The surface table (native's 1,000 surface records) and its pixels. Each op that native runs as one call is one
// method here, doing the record (GfxState) and the pixels in native's order.
public sealed partial class Graphics
{
    /// <summary>The bytes of decoded catalog images the native keeps by default. A surface holds only its resource id
    /// and each frame resolves the pixels, so the images drawn lately stay and the rest are decoded again when next
    /// drawn. What the frame being lowered draws stays even past the budget. Native AGE keeps a surface's pixels until
    /// the surface is released.</summary>
    public const long DecodedImageBudgetBytes = 256L << 20;

    private readonly ByteBudgetCache<int, RgbaImage?> _images;            // packed catalog id -> decoded pixels
    // Mutable AGE surfaces are published by replacing immutable RgbaImage snapshots, so a renderer can finish reading
    // an old frame while the VM prepares a copied-rectangle update.
    private readonly Dictionary<int, RgbaImage> _surfaceImages = new();
    // The surfaces whose own pixels a write may change in place: an image a write made (or a blank one) that nothing has
    // been handed since. A frame, a render target's capture and a transition keep the images they are given, and the GPU
    // texture cache and a capture tell a changed surface by its image's identity, so an image handed out is never written
    // again: the next write copies it, once, and writes the copy in place until it is handed out in turn (memory check
    // notes §2.3).
    private readonly Dictionary<int, RgbaImage> _writableSurfaceImages = new();
    private readonly Dictionary<int, long> _surfaceColorKeys = new();
    private readonly Dictionary<int, long> _surfaceResources = new();    // surface slot -> packed catalog id
    // slot -> dimensions of the currently allocated surface. Slot 0 begins as the selected game's logical canvas, but
    // op 0x1fa releases it like any other slot; later queries return 0x0.
    private readonly Dictionary<int, (int W, int H)> _slotDims = new();
    // The slots op 0x1f8 made with kind 1, an A8R8G8B8 render target (the surface's +0x418): native draws a colour
    // mode 2 object into one ONE/ZERO (gfx_object_blit_d3d9; docs/engine-re.md, "Object blend modes").
    private readonly HashSet<int> _alphaRenderTargets = new();
    // The slots op 0x1f8 made with kind 2, an X8R8G8B8 render target on any device that has the format (display
    // +0x464): it has no alpha channel, so what native draws into it (a clear, a present, a fill, a copy) samples
    // opaque.
    private readonly HashSet<int> _opaqueRenderTargets = new();

    /// <summary>The engine build's <c>GfxRules.SpriteAlphaTest</c>: whether an object's draw keeps the alpha test
    /// D3DX's sprite turns on, so a copy (colour mode 2 into a kind-1 render target) leaves out its texels of alpha
    /// 0.</summary>
    public bool SpriteAlphaTest { get; init; } = true;

    /// <summary><c>--gfx-log</c>: print set-texture/create-texture slot assignments.</summary>
    public bool TraceOps { get; set; }

    /// <summary>The CLI's <c>gfx</c> oracle: one line per surface op (create, load, release, size, draw).</summary>
    public Action<string>? OpTrace { get; set; }

    // ---- the ops ----

    /// <summary>Op 0x1f8: release the slot, then allocate a blank surface of the given size there. Its
    /// <paramref name="kind"/> is native's texture kind (gfx_surface_texture_create: 1 and 2 are render targets, 1 with
    /// an alpha channel; anything else a managed texture); the port keeps whether it is 1.</summary>
    public void CreateSurface(int slot, int width, int height, long kind = 0)
        => CreateSurface(slot, width, height, kind, recorded: true);

    private void CreateSurface(int slot, int width, int height, long kind, bool recorded)
    {
        ReleaseSurfacePixels(slot);
        State.CreateSurface(slot, recorded);
        CreateSurfacePixels(slot, width, height);
        if (kind == 1) _alphaRenderTargets.Add(slot);
        if (kind == 2)
        {
            _opaqueRenderTargets.Add(slot);
            KeepOpaque(slot, _surfaceImages[slot]);
        }
        OpTrace?.Invoke($"create-texture slot={slot} {width}x{height}" + (kind != 0 ? $" kind={kind}" : ""));
    }

    /// <summary>Ops 0x1f9 and 0x249: release the slot, then load a resource into it with a colour key. Op 0x249
    /// constructs native's mode-1 surface subclass (<paramref name="rawTextureMode"/>); the pixels are the same.
    /// Returns the box AGE throws for a load it refuses (<see cref="ResourceMap.CheckPictureLoad"/>), null when it
    /// loads. A record AGE cannot open leaves the slot's pixels and record, without its movie, which the ops delete
    /// before the open. A record whose header AGE refuses leaves the slot released and its record's resource id -1, as
    /// gfx_surface_load_asset leaves it. A load the port cannot decode but AGE would draw is traced and refuses
    /// nothing.</summary>
    public AgeBoxMessage? LoadSurface(int slot, long resourceId, long colorKey, bool rawTextureMode = false)
    {
        if (_res?.CheckPictureLoad(resourceId) is { } refused)
        {
            if (refused.Opened)
            {
                ReleaseSurfacePixels(slot);
                State.ClearSurface(slot);
            }
            else
            {
                foreach (ISurfaceListener listener in _listeners) listener.SurfaceMovieDeleted(slot);
            }
            OpTrace?.Invoke($"set-texture slot={slot} res=0x{resourceId:x} refused"
                            + (refused.Opened ? $" ({_res.RecordName(resourceId)}: not a picture)" : " (no record opens)"));
            return refused.Box;
        }
        ReleaseSurfacePixels(slot);
        State.SetSurface(slot, resourceId, colorKey, rawTextureMode);
        LoadSurfacePixels(resourceId, slot, colorKey);
        return null;
    }

    /// <summary>Op 0x1fb: bind object <paramref name="handle"/> to the slot's surface with a source rectangle and a
    /// position. Nothing draws now: the frame draws the retained objects.</summary>
    public void DrawTexture(long handle, int slot, int srcX, int srcY, int width, int height, int dstX, int dstY)
    {
        State.BindDraw(handle, slot, srcX, srcY, width, height, dstX, dstY);
        if (OpTrace is { } trace)
        {
            long resourceId;
            bool loaded;
            loaded = _surfaceResources.TryGetValue(slot, out resourceId);
            string file = loaded ? _res?.ResolveTexture(resourceId)?.Name ?? "<none>" : "<none>";
            trace($"draw-texture slot={slot} src=({srcX},{srcY} {width}x{height}) dst=({dstX},{dstY}) file={file}");
        }
    }

    /// <summary>A numbered load's restore loop reopens a flagged record through gfx_surface_load_asset, without a
    /// release first. A load AGE refuses raises no box there: the loop's catch writes the open's message to the host
    /// trace, and the loop writes 「画像ファイル %s の読み込みに失敗しました」 there, then goes on with the next record (here
    /// a diagnostic). A refused header leaves the slot released and its record's resource id -1, as
    /// gfx_surface_load_asset leaves it; a record that does not open leaves the slot and its restored record.</summary>
    public void ReloadSurface(int slot, long resourceId, long colorKey)
    {
        if (_res?.CheckPictureLoad(resourceId) is { } refused)
        {
            if (refused.Opened)
            {
                ReleaseSurfacePixels(slot);
                State.ClearSurface(slot);
            }
            _print($"load: surface {slot} not restored: {refused.Box.Text(AgeBoxText.JapaneseText)} "
                   + "(AGE writes it to its trace and goes on)");
            return;
        }
        State.SetSurface(slot, resourceId, colorKey);
        LoadSurfacePixels(resourceId, slot, colorKey);
    }

    /// <summary>Op 0x1fa: release one surface. The release worker leaves a guarded slot as it is, record included
    /// (<see cref="IsReleaseGuarded"/>).</summary>
    public void ReleaseSurface(int slot)
    {
        if (IsReleaseGuarded(slot))
        {
            OpTrace?.Invoke($"release-surface slot={slot} guarded");
            return;
        }
        ReleaseSurfacePixels(slot);
        State.ClearSurface(slot);
    }

    /// <summary>The release that ops 0x1f8, 0x1f9 and 0x249 run before they allocate.</summary>
    private void ReleaseSurfacePixels(int slot)
    {
        ReleaseSlotPixels(slot);
        OpTrace?.Invoke($"release-surface slot={slot}");
    }

    /// <summary>The release worker over a range (op 0x23d's fixed [42,1000), and the AutoFreeTex releases over all
    /// 1,000 slots). It passes over a guarded slot (<see cref="IsReleaseGuarded"/>).</summary>
    public void ReleaseSurfaceRange(int firstSlot, int count)
    {
        State.ReleaseSurfaceRange(firstSlot, count, IsReleaseGuarded);
        ReleaseSurfacePixelRange(firstSlot, count);
        OpTrace?.Invoke($"release-surface-range first={firstSlot} count={count}");
    }

    /// <summary>Op 0x208: the size of the slot's surface, 0 × 0 when none.</summary>
    public (int Width, int Height) SurfaceSize(int slot)
    {
        var size = _slotDims.TryGetValue(slot, out var d) ? (d.W, d.H) : (0, 0);
        OpTrace?.Invoke($"get-tex-size slot={slot} -> {size.Item1}x{size.Item2}");
        return size;
    }

    /// <summary>display:TextureBit, which engine_initialize_graphics_from_settings reads once (32 registered): the bits
    /// a texel takes in <see cref="TextureMemory"/>.</summary>
    public int TextureBits { get; init; } = 32;

    /// <summary>
    /// Op 0x24a: native's two texture memory counters, the bytes of the textures its surfaces hold, the render targets
    /// (kinds 1 and 2) first, then the rest. gfx_surface_texture_create adds a texture's width × height ×
    /// display:TextureBit / 8 to one of them and gfx_surface_texture_release subtracts it, in 32-bit arithmetic. A
    /// large image's tiles together have its size, so each surface counts its own size, and native's device gives every
    /// texture the size asked for. Native's count was its surfaces' at the logo, the title and the first field
    /// (Verita, 2026-11-25), but for one texture the port leaves out: the display background's, which takes its size
    /// from the Direct3D device (1024 × 428 there, 1,753,088 bytes; docs/engine-re.md, "Texture memory counters").
    /// </summary>
    public (int RenderTargets, int Others) TextureMemory()
    {
        int renderTargets = 0, others = 0;
        foreach (int slot in LiveSurfaceSlots())
        {
            if (!_slotDims.TryGetValue(slot, out var size)) continue;
            int bytes = unchecked(size.H * size.W * TextureBits) / 8;
            if (_alphaRenderTargets.Contains(slot) || _opaqueRenderTargets.Contains(slot))
                renderTargets = unchecked(renderTargets + bytes);
            else others = unchecked(others + bytes);
        }
        return (renderTargets, others);
    }

    /// <summary>The decoded image cache's use, for the memory step (memory check notes §4, §2.11): the bytes it holds,
    /// its entries (a failed decode is an entry of 0 bytes) and its budget; the most it held and the most one frame
    /// resolved since this was last read; what its trims dropped; and the decodes since the process began, their
    /// bytes and those of an image decoded before, which the cache had let go.</summary>
    public readonly record struct DecodedImageFacts(
        long Bytes, int Entries, long BudgetBytes, long BytesPeak, long FramePeak, long Trimmed, long TrimmedBytes,
        long Decodes, long DecodeBytes, long Redecodes);

    /// <summary>Reads <see cref="DecodedImageFacts"/> and starts the next span of its two peaks.</summary>
    public DecodedImageFacts TakeDecodedImageUse()
    {
        var (bytesPeak, framePeak) = _images.TakePeaks();
        return new DecodedImageFacts(_images.Bytes, _images.Count, _images.BudgetBytes, bytesPeak, framePeak,
                                     _images.Trimmed, _images.TrimmedBytes, _imageDecodes.Decodes,
                                     _imageDecodes.Bytes, _imageDecodes.Redecodes);
    }

    // What the decoded image cache's misses cost. A run's decoded ids are at most the catalog's.
    private sealed class ImageDecodeCounts
    {
        public long Decodes;
        public long Bytes;
        public long Redecodes;
        private readonly HashSet<int> _decoded = new();

        public void Count(int packedId, RgbaImage? image)
        {
            Decodes++;
            Bytes += image?.Pixels.LongLength ?? 0;
            if (!_decoded.Add(packedId)) Redecodes++;
        }
    }
    private readonly ImageDecodeCounts _imageDecodes = new();

    /// <summary>Op 0x20b: a clipped alpha/RGB fill of a surface.</summary>
    public void FillSurfaceRect(SurfaceRectFill fill)
    {
        State.MarkSurfaceContentWritten(fill.SurfaceSlot);
        RgbaImage? destination = ReadSurfacePixels(fill.SurfaceSlot);
        RgbaImage? updated = destination != null ? WritableSurfacePixels(fill.SurfaceSlot, destination) : null;
        if (updated == null && _slotDims.TryGetValue(fill.SurfaceSlot, out var dimensions)
            && dimensions.W >= 0 && dimensions.H >= 0)
            updated = _pixels.New(dimensions.W, dimensions.H);
        // FillRect writes nothing when it returns false.
        if (updated != null && RgbaSurfaceOps.FillRect(updated, fill.X, fill.Y, fill.Width, fill.Height,
                                                       unchecked((byte)fill.Alpha), fill.Rgb))
        {
            StoreWrittenSurfacePixels(fill.SurfaceSlot, KeepOpaque(fill.SurfaceSlot, updated));
            RequestPresentation();
        }
        _timeline?.Event("surface-fill", new()
        {
            ["surface"] = fill.SurfaceSlot, ["x"] = fill.X, ["y"] = fill.Y,
            ["w"] = fill.Width, ["h"] = fill.Height, ["alpha"] = fill.Alpha, ["rgb"] = fill.Rgb,
        });
    }

    /// <summary>Op 0x237 (gfx_surface_mirror_pixels, 4.14A 0x465340): mirror a surface's pixels in place, left to right
    /// and upside down. False when the slot holds no surface.</summary>
    public bool MirrorSurface(int slot, bool horizontal, bool vertical)
    {
        State.MarkSurfaceContentWritten(slot);
        // A surface with a size and no pixels yet is blank, the same either way round.
        if (ReadSurfacePixels(slot) is not { } image) return _slotDims.ContainsKey(slot);
        if (!horizontal && !vertical) return true;
        RgbaImage updated = WritableSurfacePixels(slot, image);
        RgbaSurfaceOps.Mirror(updated, horizontal, vertical);
        StoreWrittenSurfacePixels(slot, updated);
        RequestPresentation();
        return true;
    }

    /// <summary>
    /// Op 0x32 (gfx_scale_copy_surface_rect@0x47c6c0; 4.33G the same): a scaled copy. What a surface's edge cuts off
    /// one rectangle is cut off the other in proportion first (<see cref="ClipScaledAxis"/>). When one axis grows and the
    /// other shrinks, native goes through scratch surface 32: it creates a blank surface there as large as the larger
    /// extent on each axis (gfx_surface_create_blank, which destroys any surface the slot held), enlarges the source
    /// into it, shrinks it into the destination and releases it (retained_gfx_release_surface). Slot 32 is left with
    /// no surface, its record's resource id -1 and its created flag 1, whatever a script kept there.
    /// </summary>
    public void ScaleCopySurfaceRect(SurfaceRectCopy copy)
    {
        if (copy.Width > 0 && copy.Height > 0 && copy.DestinationWidth > 0 && copy.DestinationHeight > 0
            && ReadSurfacePixels(copy.SourceSurface) is { } from && CopyResolves(copy))
        {
            (int W, int H) to = ReadSurfacePixels(copy.DestinationSurface) is { } image
                ? (image.Width, image.Height) : _slotDims[copy.DestinationSurface];
            (int sourceX, int width, int destinationX, int destinationWidth) = ClipScaledAxis(
                copy.SourceX, copy.Width, from.Width, copy.DestinationX, copy.DestinationWidth, to.W);
            (int sourceY, int height, int destinationY, int destinationHeight) = ClipScaledAxis(
                copy.SourceY, copy.Height, from.Height, copy.DestinationY, copy.DestinationHeight, to.H);
            copy = copy with
            {
                SourceX = sourceX, SourceY = sourceY, Width = width, Height = height,
                DestinationX = destinationX, DestinationY = destinationY,
                DestinationWidth = destinationWidth, DestinationHeight = destinationHeight,
            };
        }
        bool mixed = copy.Width > 0 && copy.Height > 0 && copy.DestinationWidth > 0 && copy.DestinationHeight > 0
                     && (copy.DestinationWidth < copy.Width && copy.DestinationHeight > copy.Height
                         || copy.DestinationWidth > copy.Width && copy.DestinationHeight < copy.Height);
        if (!mixed || !CopyResolves(copy))
        {
            CopySurfaceRect(copy);
            return;
        }
        CreateSurface(ScratchSurface, Math.Max(copy.Width, copy.DestinationWidth),
                      Math.Max(copy.Height, copy.DestinationHeight));
        CopySurfaceRect(copy);
        ReleaseSurface(ScratchSurface);
    }

    /// <summary>Op 0x32's clip along one axis: the destination's edges first, each pixel it loses taking the source's
    /// share off the source, then the source's edges the same way round. The ratio is a float, taken before either edge
    /// moves, and each share is truncated.</summary>
    internal static (int Source, int Extent, int Destination, int DestinationExtent) ClipScaledAxis(
        int source, int extent, int sourceSize, int destination, int destinationExtent, int destinationSize)
    {
        int sourceEnd = source + extent, destinationEnd = destination + destinationExtent;
        float ratio = (float)extent / destinationExtent;
        if (destination < 0) (source, destination) = (source + (int)(-destination * ratio), 0);
        if (destinationEnd > destinationSize)
            (sourceEnd, destinationEnd) = (sourceEnd + (int)((destinationSize - destinationEnd) * ratio), destinationSize);
        ratio = (float)(destinationEnd - destination) / (sourceEnd - source);
        if (source < 0) (destination, source) = (destination + (int)(-source * ratio), 0);
        if (sourceEnd > sourceSize)
            (destinationEnd, sourceEnd) = (destinationEnd - (int)((sourceEnd - sourceSize) * ratio), sourceSize);
        return (source, sourceEnd - source, destination, destinationEnd - destination);
    }

    // Whether both of a copy's surfaces are there: native traces a missing one and copies nothing.
    private bool CopyResolves(SurfaceRectCopy copy)
        => ReadSurfacePixels(copy.SourceSurface) != null
           && (ReadSurfacePixels(copy.DestinationSurface) != null
               || _slotDims.TryGetValue(copy.DestinationSurface, out var dimensions)
                  && dimensions.W >= 0 && dimensions.H >= 0);

    /// <summary>Ops 0x207 and 0x32: a paired-clipped (0x207) or scaled (0x32) copy between surfaces.</summary>
    public void CopySurfaceRect(SurfaceRectCopy copy)
    {
        State.MarkSurfaceContentWritten(copy.DestinationSurface);
        RgbaImage? source = ReadSurfacePixels(copy.SourceSurface);
        RgbaImage? destination = ReadSurfacePixels(copy.DestinationSurface);
        bool blank = false;
        if (source != null && destination == null && _slotDims.TryGetValue(copy.DestinationSurface, out var dimensions)
            && dimensions.W >= 0 && dimensions.H >= 0)
        {
            destination = _pixels.New(dimensions.W, dimensions.H);
            blank = true;
        }
        if (source == null || destination == null)
        {
            System.Console.Error.WriteLine(
                $"surface copy unresolved source={copy.SourceSurface} destination={copy.DestinationSurface}");
            return;
        }

        // A copy within one surface reads the pixels as they were before it, so it writes into a copy of them.
        RgbaImage updated = blank ? destination
            : ReferenceEquals(source, destination) ? CopyOf(destination)
            : WritableSurfacePixels(copy.DestinationSurface, destination);
        bool copied = copy.Width == copy.DestinationWidth && copy.Height == copy.DestinationHeight
            ? RgbaSurfaceOps.CopyRect(source, updated, copy.SourceX, copy.SourceY,
                                      copy.Width, copy.Height, copy.DestinationX, copy.DestinationY)
            : RgbaSurfaceOps.ScaleCopyRect(source, updated, copy.SourceX, copy.SourceY,
                                           copy.Width, copy.Height, copy.DestinationX, copy.DestinationY,
                                           copy.DestinationWidth, copy.DestinationHeight,
                                           opaqueSource: SurfaceKind(copy.SourceSurface) != 0);
        if (copied)   // CopyRect and ScaleCopyRect write nothing when they return false
        {
            StoreWrittenSurfacePixels(copy.DestinationSurface, KeepOpaque(copy.DestinationSurface, updated));
            NoteCopySources(copy.SourceSurface, copy.DestinationSurface);
            RequestPresentation();
        }
        _timeline?.Event("surface-copy", new()
        {
            ["source"] = copy.SourceSurface, ["source_x"] = copy.SourceX, ["source_y"] = copy.SourceY,
            ["w"] = copy.Width, ["h"] = copy.Height,
            ["source_w"] = copy.Width, ["source_h"] = copy.Height,
            ["destination"] = copy.DestinationSurface,
            ["destination_x"] = copy.DestinationX, ["destination_y"] = copy.DestinationY,
            ["destination_w"] = copy.DestinationWidth,
            ["destination_h"] = copy.DestinationHeight,
        });
    }

    /// <summary>
    /// Op 0x35, native MosaicTexture (gfx_mosaic_texture: 4.24J 0x479ac0, 4.24N 0x47add0, 4.33G 0x480400, 4.38D
    /// 0x48ee10; docs/engine-re.md, "Op 0x35, the mosaic copy"). The destination's record reads created first, whatever
    /// follows. Native refuses with its trace a missing surface, the same surface twice, a dot of 0 and a rectangle
    /// outside its surface. Otherwise it walks the destination rectangle's size from the source rectangle's origin, so
    /// the source rectangle only places the reads, and each dot x dot block takes the source pixel at its top-left
    /// corner, opaque when the source is a render target. The destination keeps its pixels outside the rectangle.
    /// </summary>
    public SurfaceMosaicResult MosaicSurfaceRect(SurfaceMosaicCopy copy)
    {
        State.MarkSurfaceContentWritten(copy.DestinationSurface);
        if (MosaicRefusal(copy) is { } refusal)
            return new(SurfaceMosaicOutcome.Refused, "関数：MosaicTexture エラー：" + refusal);
        int width = unchecked(copy.DestinationRight - copy.DestinationLeft);
        int height = unchecked(copy.DestinationBottom - copy.DestinationTop);
        if (width <= 0 || height <= 0) return new(SurfaceMosaicOutcome.Copied);
        long dot = copy.Dot;
        if (dot < 0)
        {
            // Native indexes its line buffer at x / dot, which is negative from x = -dot on.
            if (width > -dot)
                return new(SurfaceMosaicOutcome.WritesBeforeLineBuffer, $"dot {copy.Dot} over {width} pixels");
            dot = -dot;   // one column, and the rows of -dot's blocks
        }

        RgbaImage? source = ReadSurfacePixels(copy.SourceSurface);
        RgbaImage? destination = ReadSurfacePixels(copy.DestinationSurface);
        bool blank = destination == null && _slotDims.TryGetValue(copy.DestinationSurface, out var dimensions)
                     && dimensions.W >= 0 && dimensions.H >= 0;
        if (source == null || destination == null && !blank)
        {
            System.Console.Error.WriteLine(
                $"surface mosaic unresolved source={copy.SourceSurface} destination={copy.DestinationSurface}");
            return new(SurfaceMosaicOutcome.Copied);
        }
        // The last pixel each axis samples, which the source rectangle's test does not cover.
        long lastX = copy.SourceLeft + (width - 1) / dot * dot, lastY = copy.SourceTop + (height - 1) / dot * dot;
        if (lastX >= source.Width || lastY >= source.Height)
            return new(SurfaceMosaicOutcome.ReadsPastSource,
                       $"pixel ({lastX},{lastY}) of surface {copy.SourceSurface}, which is {source.Width}x{source.Height}");
        // A blank destination is made only now that the mosaic is certain to store it.
        if (blank)
        {
            (int W, int H) size = _slotDims[copy.DestinationSurface];
            destination = _pixels.New(size.W, size.H);
        }

        // MosaicRefusal turns away a mosaic within one surface; one image in two slots would still read its own writes.
        RgbaImage updated = blank ? destination!
            : ReferenceEquals(source, destination) ? CopyOf(destination!)
            : WritableSurfacePixels(copy.DestinationSurface, destination!);
        bool opaque = SurfaceKind(copy.SourceSurface) != 0;   // native forces the alpha of a kind other than 0
        byte[] from = source.Pixels, to = updated.Pixels;
        for (int y = 0; y < height; y++)
        {
            long sampleRow = (copy.SourceTop + (y - y % dot)) * source.Width + copy.SourceLeft;
            int row = (copy.DestinationTop + y) * updated.Width + copy.DestinationLeft;
            for (int x = 0; x < width; x++)
            {
                int at = checked((int)(sampleRow + (x - x % dot)) * 4), into = (row + x) * 4;
                to[into] = from[at];
                to[into + 1] = from[at + 1];
                to[into + 2] = from[at + 2];
                to[into + 3] = opaque ? (byte)255 : from[at + 3];
            }
        }
        StoreWrittenSurfacePixels(copy.DestinationSurface, KeepOpaque(copy.DestinationSurface, updated));
        NoteCopySources(copy.SourceSurface, copy.DestinationSurface);
        RequestPresentation();
        _timeline?.Event("surface-mosaic", new()
        {
            ["source"] = copy.SourceSurface, ["source_x"] = copy.SourceLeft, ["source_y"] = copy.SourceTop,
            ["destination"] = copy.DestinationSurface,
            ["destination_x"] = copy.DestinationLeft, ["destination_y"] = copy.DestinationTop,
            ["w"] = width, ["h"] = height, ["dot"] = copy.Dot,
        });
        return new(SurfaceMosaicOutcome.Copied);
    }

    /// <summary>
    /// Op 0x33, native MonoToneTexture (gfx_mono_tone_texture@0x47a0c0, AGE 4.24J; docs/engine-re.md, "The grey copy
    /// and the blur"): the rectangle in both surfaces, cut to each, in grey. A pixel's luminance is
    /// 0.587 G + 0.299 R + 0.114 B, scaled by 255 and divided by 255 again, and truncated, all in single precision. The
    /// alpha is the source's, or 255 when it is a render target. The destination's record reads created first, whatever
    /// follows. Null when it copied, else native's trace.
    /// </summary>
    public string? GraySurfaceRect(SurfaceGrayCopy copy)
    {
        State.MarkSurfaceContentWritten(copy.DestinationSurface);
        foreach (int slot in new[] { copy.SourceSurface, copy.DestinationSurface })
            if (!HoldsSurface(slot))
                return $"関数：MonoToneTexture エラー：処理対象のテクスチャが作成されていません． TEXTURE={slot}";
        RgbaImage? source = ReadSurfacePixels(copy.SourceSurface);
        (int W, int H) from = _slotDims.GetValueOrDefault(copy.SourceSurface);
        (int W, int H) to = _slotDims.GetValueOrDefault(copy.DestinationSurface);
        int left = System.Math.Max(0, copy.Left), top = System.Math.Max(0, copy.Top);
        int right = System.Math.Min(copy.Right, System.Math.Min(from.W, to.W));
        int bottom = System.Math.Min(copy.Bottom, System.Math.Min(from.H, to.H));
        if (left >= right || top >= bottom || source == null) return null;
        RgbaImage current = ReadSurfacePixels(copy.DestinationSurface) ?? _pixels.New(to.W, to.H);
        // In place on one surface each pixel is read before it is written; one image in two slots is written as a copy.
        RgbaImage updated = ReferenceEquals(source, current) ? CopyOf(current)
            : WritableSurfacePixels(copy.DestinationSurface, current);
        bool opaque = SurfaceKind(copy.SourceSurface) != 0;
        byte[] read = source.Pixels, written = updated.Pixels;
        for (int y = top; y < bottom; y++)
            for (int x = left; x < right; x++)
            {
                int at = (y * source.Width + x) * 4, into = (y * updated.Width + x) * 4;
                byte gray = Luminance(read[at], read[at + 1], read[at + 2]);
                written[into] = written[into + 1] = written[into + 2] = gray;
                written[into + 3] = opaque ? (byte)255 : read[at + 3];
            }
        StoreWrittenSurfacePixels(copy.DestinationSurface, KeepOpaque(copy.DestinationSurface, updated));
        NoteCopySources(copy.SourceSurface, copy.DestinationSurface);
        RequestPresentation();
        return null;
    }

    // The x87 rounds each product and sum to a float.
    private static byte Luminance(byte red, byte green, byte blue)
    {
        float sum = (float)((float)(green * 0.587) + (float)(red * 0.299));
        sum = (float)(sum + (float)(blue * 0.114));
        return (byte)System.Math.Clamp((int)(float)((float)(sum * 255.0) / 255.0), 0, 255);
    }

    /// <summary>
    /// Op 0x37, native BlurTexture (gfx_blur_surface_rect@0x47a9f0, AGE 4.24J; docs/engine-re.md, "The grey copy and the
    /// blur") as the op calls it, with no angle and equal weights: each pixel of the destination rectangle is the average
    /// of the source's row from the radius to its left to the radius to its right, the pixel itself counted three times.
    /// A column outside the rectangle takes the nearest one inside, counted by the destination rectangle's width, and a
    /// row by the source rectangle's height. Each channel's sum is divided in integers. The alpha is averaged with them,
    /// or 255 when the source is a render target, and a source pixel of alpha 0 counts as black unless the destination
    /// is a render target.
    /// </summary>
    public SurfaceBlurResult BlurSurfaceRect(SurfaceBlurCopy copy)
    {
        if (BlurRefusal(copy) is { } refusal)
            return new(SurfaceBlurOutcome.Refused, "関数：BlurTexture エラー：" + refusal);
        int width = unchecked(copy.DestinationRight - copy.DestinationLeft);
        int height = unchecked(copy.DestinationBottom - copy.DestinationTop);
        int rows = unchecked(copy.SourceBottom - copy.SourceTop);
        if (width <= 0 || height <= 0) return new(SurfaceBlurOutcome.Copied);
        if (copy.Radius < 0) return new(SurfaceBlurOutcome.DividesByZero, $"a radius of {copy.Radius}");
        RgbaImage? source = ReadSurfacePixels(copy.SourceSurface);
        (int W, int H) size = _slotDims.GetValueOrDefault(copy.DestinationSurface);
        if (source == null) return new(SurfaceBlurOutcome.Copied);
        if (rows <= 0 || (long)copy.SourceLeft + width > source.Width)
            return new(SurfaceBlurOutcome.ReadsPastSource,
                       $"columns {copy.SourceLeft} to {(long)copy.SourceLeft + width - 1} and {rows} rows of surface "
                       + $"{copy.SourceSurface}, which is {source.Width}x{source.Height}");
        RgbaImage current = ReadSurfacePixels(copy.DestinationSurface) ?? _pixels.New(size.W, size.H);
        RgbaImage updated = ReferenceEquals(source, current) ? CopyOf(current)
            : WritableSurfacePixels(copy.DestinationSurface, current);
        bool opaque = SurfaceKind(copy.SourceSurface) != 0, keepsClear = SurfaceKind(copy.DestinationSurface) != 0;
        byte[] read = source.Pixels, written = updated.Pixels;
        int radius = copy.Radius, weights = checked(2 * radius + 3);
        for (int y = 0; y < height; y++)
        {
            int row = ((copy.SourceTop + System.Math.Min(y, rows - 1)) * source.Width + copy.SourceLeft) * 4;
            long red = 0, green = 0, blue = 0, alpha = 0;
            void Add(int column, int weight)
            {
                int at = row + System.Math.Clamp(column, 0, width - 1) * 4;
                if (read[at + 3] == 0 && !keepsClear) return;
                red += read[at] * weight;
                green += read[at + 1] * weight;
                blue += read[at + 2] * weight;
                alpha += read[at + 3] * weight;
            }
            for (int offset = -radius; offset <= radius; offset++) Add(offset, 1);
            int into = ((copy.DestinationTop + y) * updated.Width + copy.DestinationLeft) * 4;
            for (int x = 0; x < width; x++, into += 4)
            {
                Add(x, 2);
                written[into] = (byte)(red / weights);
                written[into + 1] = (byte)(green / weights);
                written[into + 2] = (byte)(blue / weights);
                written[into + 3] = opaque ? (byte)255 : (byte)(alpha / weights);
                Add(x, -2);
                Add(x - radius, -1);
                Add(x + radius + 1, 1);
            }
        }
        StoreWrittenSurfacePixels(copy.DestinationSurface, KeepOpaque(copy.DestinationSurface, updated));
        NoteCopySources(copy.SourceSurface, copy.DestinationSurface);
        RequestPresentation();
        return new(SurfaceBlurOutcome.Copied);
    }

    // BlurTexture's refusals in its order, each the text after 「関数：BlurTexture エラー：」.
    private string? BlurRefusal(SurfaceBlurCopy copy)
    {
        if (!HoldsSurface(copy.SourceSurface))
            return $"転送元のテクスチャが作成されていません． TEXTURE={copy.SourceSurface}";
        if (!HoldsSurface(copy.DestinationSurface))
            return $"転送先のテクスチャが作成されていません． TEXTURE={copy.DestinationSurface}";
        if (copy.SourceSurface == copy.DestinationSurface)
            return $"転送先と転送元が同じですtexture = {copy.DestinationSurface}";
        if (copy.Radius == 0) return "dotの指定が不正ですdot = 0";
        if (OutsideSurface(copy.SourceSurface, copy.SourceLeft, copy.SourceTop, copy.SourceRight, copy.SourceBottom))
            return $"転送元の座標が不正です ({copy.SourceLeft},{copy.SourceTop})-({copy.SourceRight},{copy.SourceBottom})";
        if (OutsideSurface(copy.DestinationSurface, copy.DestinationLeft, copy.DestinationTop, copy.DestinationRight,
                           copy.DestinationBottom))
            return $"転送先の座標が不正です ({copy.DestinationLeft},{copy.DestinationTop})-"
                   + $"({copy.DestinationRight},{copy.DestinationBottom})";
        return null;
    }

    // MosaicTexture's refusals in its order, each the text after 「関数：MosaicTexture エラー：」.
    private string? MosaicRefusal(SurfaceMosaicCopy copy)
    {
        if (!HoldsSurface(copy.SourceSurface))
            return $"転送元テクスチャが作成されていません． TEXTURE={copy.SourceSurface}";
        if (!HoldsSurface(copy.DestinationSurface))
            return $"転送先テクスチャが作成されていません． TEXTURE={copy.DestinationSurface}";
        if (copy.SourceSurface == copy.DestinationSurface)
            return $"転送先と転送元が同じですTEXTURE = {copy.DestinationSurface}";
        if (copy.Dot == 0) return "モザイクサイズの指定が不正ですsize = 0";
        if (OutsideSurface(copy.SourceSurface, copy.SourceLeft, copy.SourceTop, copy.SourceRight, copy.SourceBottom))
            return $"転送元の座標が不正です ({copy.SourceLeft},{copy.SourceTop})-({copy.SourceRight},{copy.SourceBottom})";
        if (OutsideSurface(copy.DestinationSurface, copy.DestinationLeft, copy.DestinationTop, copy.DestinationRight,
                           copy.DestinationBottom))
            return $"転送先の座標が不正です ({copy.DestinationLeft},{copy.DestinationTop})-"
                   + $"({copy.DestinationRight},{copy.DestinationBottom})";
        return null;
    }

    // MosaicTexture's and BlurTexture's rectangle test: left | top | (width - right) | (height - bottom) is negative, in 32 bits.
    private bool OutsideSurface(int slot, int left, int top, int right, int bottom)
    {
        (int W, int H) size = _slotDims.GetValueOrDefault(slot);
        return unchecked(left | top | (size.W - right) | (size.H - bottom)) < 0;
    }

    /// <summary>Op 0x20e: clear the selected render target's pixels; the backbuffer (-1) clears at its next
    /// publication.</summary>
    public void ClearRenderTarget()
    {
        int surfaceSlot = State.CurrentRenderTargetSlot;
        if (surfaceSlot < 0)
        {
            _scene.BackbufferClearPending = true;
        }
        else
        {
            // In place only while no one has been handed the image (WritableSurfacePixels): the GPU texture cache sees
            // a changed dynamic surface by its image's identity, and the front end may be drawing a frame that holds
            // the published one.
            _surfaceCopySources.Remove(surfaceSlot);
            if (_surfaceImages.TryGetValue(surfaceSlot, out var image))
                StoreWrittenSurfacePixels(surfaceSlot, KeepOpaque(surfaceSlot, BlankSurfacePixels(surfaceSlot,
                    image.Width, image.Height)));
            else if (_slotDims.TryGetValue(surfaceSlot, out var dimensions)
                     && dimensions.W > 0 && dimensions.H > 0)
                StoreWrittenSurfacePixels(surfaceSlot,
                                          KeepOpaque(surfaceSlot, _pixels.New(dimensions.W, dimensions.H)));
        }
        _timeline?.Event("render-target-clear", new() { ["surface"] = surfaceSlot });
    }

    // ---- pixels ----

    // A render target without an alpha channel (kind 2) takes every write at alpha 255, as an X8R8G8B8 texture samples.
    // The image is the caller's fresh copy, set in place.
    private RgbaImage KeepOpaque(int slot, RgbaImage image)
    {
        if (!_opaqueRenderTargets.Contains(slot)) return image;
        byte[] pixels = image.Pixels;
        for (int index = 3; index < pixels.Length; index += 4) pixels[index] = 255;
        return image;
    }

    /// <summary>The image a write to <paramref name="slot"/> goes into, given its current pixels: those pixels
    /// themselves while they are the surface's own and nothing has been handed them since a write made them, else a
    /// copy of them. The writer stores the result with <see cref="StoreWrittenSurfacePixels"/> or
    /// <see cref="PublishWrittenSurfacePixels"/>.</summary>
    internal RgbaImage WritableSurfacePixels(int slot, RgbaImage current)
        => _writableSurfaceImages.TryGetValue(slot, out RgbaImage? writable) && ReferenceEquals(writable, current)
            ? current
            : CopyOf(current);

    /// <summary>A blank image of the given size for <paramref name="slot"/>: its writable pixels cleared when they
    /// have that size (<see cref="WritableSurfacePixels"/>), else a new one.</summary>
    internal RgbaImage BlankSurfacePixels(int slot, int width, int height)
    {
        if (_writableSurfaceImages.TryGetValue(slot, out RgbaImage? writable)
            && _surfaceImages.TryGetValue(slot, out RgbaImage? current) && ReferenceEquals(writable, current)
            && current.Width == width && current.Height == height)
        {
            System.Array.Clear(current.Pixels);
            return current;
        }
        return _pixels.New(width, height);
    }

    // A copy for a write: the surface's own from here on, its array from the pool (OwnedPixels).
    private RgbaImage CopyOf(RgbaImage image) => _pixels.CopyOf(image);

    // A write's result becomes the surface's pixels, writable until handed out. The image is one a write made
    // (WritableSurfacePixels, BlankSurfacePixels, CopyOf) or a new one from the pool (OwnedPixels.New): each was owned
    // where it was made, and stays so unless something that may keep it was given it since (OwnedPixels.Keep), which
    // storing it again here does not undo.
    private void StoreWrittenSurfacePixels(int slot, RgbaImage image)
    {
        SetSurfaceImage(slot, image);
        _writableSurfaceImages[slot] = image;
    }

    // The slot's image, set or taken away (null) in this one place, so that the image it had is let go here: when the
    // surface owned it, its array goes back to the pool once the frames that hold it are no longer drawn (OwnedPixels).
    // The caller may still read the old image until its op returns.
    private void SetSurfaceImage(int slot, RgbaImage? image)
    {
        if (_surfaceImages.TryGetValue(slot, out RgbaImage? old) && !ReferenceEquals(old, image)) _pixels.LetGo(old);
        if (image != null) _surfaceImages[slot] = image;
        else _surfaceImages.Remove(slot);
    }

    // The slot's pixels are about to be seen by something else (a frame, a capture, a transition), or replaced by
    // pixels no write made: no write changes them in place from here on. Who may keep the image's pixels says so
    // itself (OwnedPixels.Keep); a frame and a capture, which holds the image for its identity alone, do not.
    private void HandOutSurfacePixels(int slot) => _writableSurfaceImages.Remove(slot);

    // The image a resolver gives out. The frame being lowered holds it until its description is used again; a range
    // drawn into an image (DrawObjectRange) has read it by the time the draw returns; any other caller may keep it.
    private void NoteResolved(RgbaImage image)
    {
        if (_rangeDraws > 0) return;
        if (_loweringFrame) _pixels.InFrame(image);
        else _pixels.Keep(image);
    }

    private void CreateSurfacePixels(int slot, int width, int height)
    {
        _surfaceResources.Remove(slot);
        _surfaceCopySources.Remove(slot);
        _alphaRenderTargets.Remove(slot);
        _opaqueRenderTargets.Remove(slot);
        int safeWidth = System.Math.Max(0, width);
        int safeHeight = System.Math.Max(0, height);
        StoreWrittenSurfacePixels(slot, _pixels.New(safeWidth, safeHeight));
        _surfaceColorKeys.Remove(slot);
        _slotDims[slot] = (safeWidth, safeHeight);
        if (TraceOps) _print($"[op] create-texture slot={slot} {width}x{height}");
    }

    // The catalog image is decoded synchronously on the VM thread, so a size queried at once sees its real size.
    private void LoadSurfacePixels(long resourceId, int slot, long colorKey)
    {
        SetSurfaceImage(slot, null);
        HandOutSurfacePixels(slot);
        _surfaceCopySources.Remove(slot);
        _alphaRenderTargets.Remove(slot);
        _opaqueRenderTargets.Remove(slot);
        _surfaceColorKeys[slot] = colorKey;
        _surfaceResources[slot] = resourceId;
        var asset = _res?.ResolveTexture(resourceId);
        var image = asset != null ? Decode(asset) : null;
        _slotDims[slot] = image != null ? (image.Width, image.Height) : (0, 0);
        if (TraceOps) _print($"[op] set-texture slot={slot} resId=0x{resourceId:x} -> {(asset?.Name ?? "<none>")}");
        OpTrace?.Invoke($"set-texture slot={slot} res=0x{resourceId:x} -> {(asset?.Name ?? "<unresolved>")}"
                        + (image == null ? " [NO AGF]" : ""));
    }

    private void ReleaseSlotPixels(int slot)
    {
        _renderTargetSnapshots.Remove(slot);
        // Native deletes the slot's movie object first, finished or not.
        foreach (ISurfaceListener listener in _listeners) listener.SurfaceReleasing(slot);
        SetSurfaceImage(slot, null);
        HandOutSurfacePixels(slot);
        _surfaceCopySources.Remove(slot);
        _surfaceColorKeys.Remove(slot);
        _surfaceResources.Remove(slot);
        _slotDims.Remove(slot);
        _alphaRenderTargets.Remove(slot);
        _opaqueRenderTargets.Remove(slot);
        foreach (ISurfaceListener listener in _listeners) listener.SurfaceReleased(slot);
    }

    private void ReleaseSurfacePixelRange(int firstSlot, int count)
    {
        foreach (ISurfaceListener listener in _listeners) listener.SurfaceRangeReleasing(firstSlot, count);
        int end = checked(firstSlot + count);
        for (int slot = firstSlot; slot < end; slot++)
            if (!IsReleaseGuarded(slot)) _renderTargetSnapshots.Remove(slot);
        for (int slot = firstSlot; slot < end; slot++)
        {
            if (IsReleaseGuarded(slot)) continue;
            SetSurfaceImage(slot, null);
            HandOutSurfacePixels(slot);
            _surfaceCopySources.Remove(slot);
            _surfaceColorKeys.Remove(slot);
            _slotDims.Remove(slot);
            _alphaRenderTargets.Remove(slot);
            _opaqueRenderTargets.Remove(slot);
        }
        for (int slot = firstSlot; slot < end; slot++)
            if (!IsReleaseGuarded(slot)) _surfaceResources.Remove(slot);
        foreach (ISurfaceListener listener in _listeners) listener.SurfaceRangeReleased(firstSlot, count);
        _timeline?.Event("surface-range-release", new() { ["first"] = firstSlot, ["count"] = count });
    }

    /// <summary>A stable copy of a surface's pixels, or null when it has none (op 0x1ae's thumbnail).</summary>
    public RgbaImage? CaptureSurfacePixels(int slot)
    {
        RgbaImage? image = ReadSurfacePixels(slot);
        return image == null
            ? null
            : new RgbaImage(image.Width, image.Height, (byte[])image.Pixels.Clone());
    }

    /// <summary>Replace a surface's pixels from outside (op 0x1af's thumbnail): the surface forgets its resource and
    /// colour key, and the layouts retained on it go.</summary>
    public bool ReplaceSurfacePixels(int slot, RgbaImage image)
    {
        if (image.Width <= 0 || image.Height <= 0
            || image.Pixels.Length != checked(image.Width * image.Height * 4))
            return false;
        StoreWrittenSurfacePixels(slot, CopyOf(image));
        _surfaceColorKeys.Remove(slot);
        _surfaceResources.Remove(slot);
        _surfaceCopySources.Remove(slot);
        foreach (ISurfaceListener listener in _listeners) listener.SurfaceReplaced(slot);
        _slotDims[slot] = (image.Width, image.Height);
        return true;
    }

    /// <summary>A surface's current pixels: its own, or its resource's with the colour key applied; null when it has
    /// neither. The caller may hold the image for as long as it likes: its array is never used for another image. (A
    /// write may still change it in place until a frame, a capture or a transition is handed it:
    /// <see cref="WritableSurfacePixels"/>.)</summary>
    public RgbaImage? SurfacePixels(int slot)
    {
        RgbaImage? image = ReadSurfacePixels(slot);
        if (image != null) _pixels.Keep(image);
        return image;
    }

    /// <summary><see cref="SurfacePixels"/> for the engine's own ops, which read the image before they return and keep
    /// no hold on it: the surface may let its array go afterwards (OwnedPixels).</summary>
    internal RgbaImage? ReadSurfacePixels(int slot)
    {
        if (_surfaceImages.TryGetValue(slot, out var mutable)) return mutable;
        long resourceId;
        if (!_surfaceResources.TryGetValue(slot, out resourceId)) return null;
        var resolved = ResolveResId(resourceId);
        if (resolved == null) return null;
        long colorKey;
        colorKey = _surfaceColorKeys.GetValueOrDefault(slot, -1);
        return RgbaSurfaceOps.WithColorKey(resolved.Value.Image, colorKey);
    }

    /// <summary>Publish new pixels for a surface, which the caller may keep. The surface keeps its resource and colour
    /// key; <paramref name="updateSize"/> also records the image's size as the surface's.</summary>
    public void PublishSurfacePixels(int slot, RgbaImage image, bool updateSize = true)
    {
        SetSurfaceImage(slot, image);
        HandOutSurfacePixels(slot);
        if (updateSize) _slotDims[slot] = (image.Width, image.Height);
    }

    /// <summary><see cref="PublishSurfacePixels"/> for an image made for the surface that its maker keeps no hold on
    /// (a movie mask's capture with a frame's alpha): the surface owns it (OwnedPixels). No write changes it in
    /// place.</summary>
    internal void PublishOwnedSurfacePixels(int slot, RgbaImage image, bool updateSize = true)
    {
        PublishSurfacePixels(slot, image, updateSize);
        _pixels.Own(image);
    }

    /// <summary>Publish pixels a write made (<see cref="WritableSurfacePixels"/>, <see cref="BlankSurfacePixels"/> or
    /// a new image the caller keeps no hold on), which later writes may change in place until they are handed
    /// out.</summary>
    internal void PublishWrittenSurfacePixels(int slot, RgbaImage image, bool updateSize = true)
    {
        StoreWrittenSurfacePixels(slot, image);
        if (updateSize) _slotDims[slot] = (image.Width, image.Height);
    }

    /// <summary>Take a surface's own pixels away (a movie starting on it keeps them until its first sample). The
    /// caller keeps the image.</summary>
    public RgbaImage? TakeSurfacePixels(int slot)
    {
        HandOutSurfacePixels(slot);
        if (!_surfaceImages.Remove(slot, out RgbaImage? image)) return null;
        _pixels.Keep(image);
        return image;
    }

    /// <summary>The surface draws without a colour key (a movie bound to it).</summary>
    public void ForgetSurfaceColorKey(int slot)
    {
        _surfaceColorKeys.Remove(slot);
    }

    /// <summary>Record a surface's size without pixels (a movie's before its first frame).</summary>
    public void SetSurfaceSize(int slot, int width, int height) => _slotDims[slot] = (width, height);

    /// <summary>Forget a surface's size (a movie that failed to start).</summary>
    public void ForgetSurfaceSize(int slot) => _slotDims.Remove(slot);

    /// <summary>The surface's size, if it has one.</summary>
    public bool TryGetSurfaceSize(int slot, out (int W, int H) size) => _slotDims.TryGetValue(slot, out size);

    // ---- texture resolution ----

    /// <summary>Resolve a resource through universal packed addressing and decode it from the loose-first asset
    /// store; a movie resource resolves to its playing frame, or to nothing. A caller other than the lowering may keep
    /// the image.</summary>
    public SurfaceTexture? ResolveResIdTexture(long resId)
    {
        SurfaceTexture? texture = ResolveResId(resId);
        if (texture is { IsDynamic: true } movie) NoteResolved(movie.Image);
        return texture;
    }

    private SurfaceTexture? ResolveResId(long resId)
    {
        if (_movies.TryResolveResource(resId, out var movie) && movie != null)
            return new SurfaceTexture(movie.Image, movie.Name, movie.AssetId, true);
        // Movie payloads use the same .AGF extension as still images. Do not misclassify the MPEG program stream
        // before its first frame or during the cleanup frame after its surface binding is detached. Packed catalog
        // identity is immutable, so a resource which entered the typed movie path remains a movie even when it has
        // no live playback.
        if (_movies.IsKnownMovieResource(resId)) return null;
        var asset = _res?.ResolveTexture(resId);
        var image = asset != null ? Decode(asset) : null;
        return asset != null && image != null ? new SurfaceTexture(image, asset.Name, asset.PackedId, false) : null;
    }

    /// <summary>What a surface shows: a movie mask's capture, a movie's frame, its own pixels, or its resource.
    /// A movie bound without a frame shows nothing. A caller other than the lowering may keep the image.</summary>
    public SurfaceTexture? ResolveSurfaceTexture(int surfaceSlot, long fallbackResourceId)
    {
        if (_movies.IsMaskedSurface(surfaceSlot))
            if (_surfaceImages.TryGetValue(surfaceSlot, out var masked))
            {
                HandOutSurfacePixels(surfaceSlot);
                NoteResolved(masked);
                return new SurfaceTexture(masked, $"<movie-mask:{surfaceSlot}>", int.MinValue + surfaceSlot, true);
            }
        if (_movies.TryResolveSurface(surfaceSlot, out var movie) && movie != null)
        {
            NoteResolved(movie.Image);
            return new SurfaceTexture(movie.Image, movie.Name, movie.AssetId, true);
        }
        if (_movies.IsBound(surfaceSlot)) return null;
        if (_surfaceImages.TryGetValue(surfaceSlot, out var surface))
        {
            HandOutSurfacePixels(surfaceSlot);   // a frame, a capture or a transition sees it
            NoteResolved(surface);
            return new SurfaceTexture(surface, $"<surface:{surfaceSlot}>", int.MinValue + surfaceSlot, true);
        }
        return fallbackResourceId != 0 ? ResolveResIdTexture(fallbackResourceId) : null;
    }

    /// <summary>The packed resource id surface <paramref name="slot"/> loaded, or null when it loaded none (released,
    /// created blank, or given pixels from outside).</summary>
    public long? SurfaceResource(int slot)
    {
        return _surfaceResources.TryGetValue(slot, out long resourceId) ? resourceId : null;
    }

    /// <summary>The slots holding a surface (pixels or a loaded resource), for the timeline.</summary>
    public int[] LiveSurfaceSlots()
    {
        var slots = new SortedSet<int>();
        slots.UnionWith(_surfaceImages.Keys);
        slots.UnionWith(_surfaceResources.Keys);
        return slots.ToArray();
    }

    /// <summary>Drops the decoded images, so each is read again when next drawn: after a language switch, its
    /// language assets apply from the next load (localization spec §12).</summary>
    public void ForgetDecodedImages()
    {
        _images.Clear();
    }

    /// <summary>The bytes and count of the decoded catalog images the native keeps.</summary>
    public long DecodedImageBytes => _images.Bytes;
    public int DecodedImageCount => _images.Count;

    private RgbaImage? Decode(AssetEntry asset, bool mask = false)
    {
        if (_images.TryGet(asset.PackedId, out var cached)) return cached;
        RgbaImage? image;
        try { image = mask ? _res!.DecodePictureMask(asset) : _res!.DecodeTexture(asset); }
        catch (System.Exception e)
        {
            _print($"AGF decode failed {asset.Name}: {e.Message}");
            image = null;
        }
        _imageDecodes.Count(asset.PackedId, image);
        _images.Set(asset.PackedId, image, image?.Pixels.LongLength ?? 0);
        _images.Trim();
        return image;
    }
}
