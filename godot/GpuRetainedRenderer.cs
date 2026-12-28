using System;
using System.Collections.Generic;
using Godot;
using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Model;

/// <summary>
/// The GPU renderer (engine layering spec §6.3, part 3): draws every frame description of a GPU run, with pooled
/// Sprite2D canvas items, and a polygon item (AGE 4.38D's polygon objects) with a pooled MeshInstance2D in the same
/// order. Static decoded/color-key variants are uploaded once. The reference renderer
/// (Ome.Engine.Hosting.ReferenceRenderer) defines each item, and this must match it within the stated tolerance
/// (tools-reference.md, "Game driver", reference-diff). Objects sample as native's D3D9 sprite does
/// (docs/engine-re.md, "Object sampling"): bilinear for any transform other than an integer translation, clamped to
/// the texture's edge rather than the source region.
/// </summary>
/// <remarks>
/// The items draw into <see cref="Texture"/>, a canvas-sized viewport that keeps its pixels from one frame to the next,
/// as AGE's back buffer does: a frame that starts clean clears it, and a frame that keeps the existing pixels draws its
/// items over them, the reference renderer's rule (Graphics.SnapshotBackbufferObjects). A whole-screen
/// transition draws its source items there; its target is flattened in a second viewport, over the overlay colour,
/// then blended over the source at the transition's alpha, or shown inside the pattern's rectangles. A mosaic draws
/// its frame in the second viewport and copies the top-left pixel of each block (LegacyScreenTransitionComposite).
/// </remarks>
internal sealed class GpuRetainedRenderer : IDisposable, IFrameRenderer
{
    internal readonly record struct FrameStats(int DrawItems, int TextureUploads, long TextureUploadTicks);

    private sealed class CachedTexture
    {
        public required ImageTexture Texture;
        public required int Width;
        public required int Height;
        // The image the upload came from, held weakly so the cache does not keep an image the graphics native has
        // let go. A static asset's decoded image is one instance until the native drops it (past its budget, or a
        // language switch), so another instance under the same key is that file decoded again, or the newer one. The
        // image is the identity, not its pixel array: the engine uses a large array again for a later image
        // (FrameImageSource).
        public required FrameImageSource Source;

        public bool IsFrom(RgbaImage image) => Source.Is(image);
    }

    /// <summary>The bytes of uploaded textures kept between frames. Past it, those no frame has drawn lately go: a
    /// released surface's, a finished movie's, an asset off the screen, which is uploaded again when next drawn.</summary>
    /// <remarks>A frame's own textures stay whatever this is, and inside a frame the cache passes it by what the frame
    /// creates, until the frame's trim. On Vulkan Godot commits texture memory in blocks, the fourth of them 256 MiB
    /// at once. With 256 MiB kept here the measured route crossed into that block at its first fight and kept it;
    /// with 128 it does not, and once warm a battle of it makes no texture again (memory check notes §2.11).</remarks>
    public const long TextureBudgetBytes = 128L << 20;

    /// <summary>The bytes of Live2D mask textures kept between frames. A mask is 256 by 256 texels, a quarter of a
    /// MiB (Live2DMaskChannel.Size), and a frame's own stay whatever this is: this keeps the masks of 64 channels no
    /// frame draws at the moment. It is apart from <see cref="TextureBudgetBytes"/>, so the two caches together keep
    /// no more than the two numbers' sum.</summary>
    public const long MaskTextureBudgetBytes = 16L << 20;

    /// <summary>The tint materials kept between frames (each counts as one): an effect that steps a tint makes one per
    /// step.</summary>
    public const long MaterialBudget = 256;

    /// <summary>The items a pending frame keeps past this, while the window draws nothing (minimized), before they are
    /// let go: see <see cref="Draw"/>.</summary>
    public const int PendingItemLimit = 16384;

    // One viewport's pooled canvas items, in drawing order. A polygon item takes its slot's mesh node in place of the
    // slot's sprite: the node is made when a slot first draws a polygon, and sits right after the sprite among the
    // stage's children, so the order stays the items'.
    private sealed class Layer(Node2D stage)
    {
        public readonly Node2D Stage = stage;
        public readonly List<Sprite2D> Items = new(1024);
        public readonly List<PolygonNode?> Polygons = new(1024);
        public int Used;
    }

    // The screen: the canvas, which keeps its pixels between renders (clear mode never) and renders once for each frame
    // drawn. The offscreen viewport, a child of it so that it renders first, holds a screen transition's flattened
    // target, or a mosaic's frame.
    private readonly SubViewport _screen;
    private readonly SubViewport _offscreen;
    private readonly Layer _screenLayer;
    private readonly Layer _offscreenLayer;
    private Layer _layer;
    private readonly int _width;
    private readonly int _height;
    // The transition's composites: the flattened target's colour at an alpha (a uniform, so a target pixel's own alpha
    // does not count), and a mosaic's blocks.
    private readonly Shader _targetShader;
    private readonly ShaderMaterial _blendMaterial;
    private readonly ShaderMaterial _revealMaterial;
    private readonly Shader _slantShader;
    private readonly ShaderMaterial _slantRightMaterial, _slantLeftMaterial;
    private readonly Shader _mosaicShader;
    private readonly ShaderMaterial _mosaicMaterial;
    // A frame drawn into the screen that it has not rendered yet: the window draws nothing while it is minimized.
    // A frame that keeps the existing pixels then draws after the pending frame's items rather than in their place,
    // so the two land in order when it renders.
    private readonly bool _rendersFrames;
    private bool _renderPending;
    private bool _pendingLimitReported;
    private int _offscreenItems;   // this frame's items in the offscreen viewport

    private sealed class PolygonNode
    {
        public required MeshInstance2D Node;
        public required ArrayMesh Mesh;
        // The geometry the mesh was built from: a frame's geometry object is replaced when the polygon changes.
        public FramePolygonGeometry? Geometry;
        // The arrays the mesh is built from, kept for the next build of as many vertices: a Live2D model's meshes are
        // built each frame its pose moves, and new arrays each time made garbage enough for a collection every
        // second or so (the live2d design's §10).
        public Vector2[] Points = [];
        public Color[] Colors = [];
        public Vector2[] Uvs = [];
        public Godot.Collections.Array? Arrays;
        // A polygon a shader draws (the replace blend, two textures, or a mask) has a material of its own, which holds
        // its textures, and the shader it was made with.
        public ShaderMaterial? ShaderMaterial;
        public Shader? MaterialShader;
    }
    private readonly ByteBudgetCache<(int AssetId, long ColorKey, long DynamicKey), CachedTexture> _textures =
        new(TextureBudgetBytes, (_, cached) => cached.Texture.Dispose());
    // AGE 4.85Q's Live2D masks (FramePolygonMask), under their own keys, apart from every asset's: an image made for a
    // frame, uploaded again when the pixels are another array.
    private readonly ByteBudgetCache<long, CachedTexture> _maskTextures =
        new(MaskTextureBudgetBytes, (_, cached) => cached.Texture.Dispose());
    private readonly ByteBudgetCache<(long Tint, int Strength, BlendKind Blend), ShaderMaterial> _lerpMaterials =
        new(MaterialBudget, (_, material) => material.Dispose());

    /// <summary>One texture cache's use, for the memory step (memory check notes §4, §2.11): what it holds and its
    /// budget; the most it held (it passes its budget inside a frame, until the frame's trim) and the most one frame
    /// used, both since this was last read; what its trims dropped; and its uploads since the renderer was made, a
    /// texture created apart from one updated in place.</summary>
    internal readonly record struct TextureCacheFacts(
        long Bytes, int Entries, long BudgetBytes, long BytesPeak, long FramePeak, long Trimmed, long TrimmedBytes,
        long Creates, long CreateBytes, long Updates, long UpdateBytes);

    /// <summary>The caches' use: the textures', with the creates among its own that made a static asset's texture
    /// again (the cache had dropped it); the masks'; the most one frame used of both together since this was last
    /// read; and the tint materials kept.</summary>
    internal readonly record struct CacheFacts(
        TextureCacheFacts Textures, long Recreates, TextureCacheFacts Masks, long FramePeak, int Materials);

    private sealed class UploadCounts
    {
        public long Creates;
        public long CreateBytes;
        public long Updates;
        public long UpdateBytes;

        public void Created(RgbaImage source)
        {
            Creates++;
            CreateBytes += TextureBytes(source);
        }

        public void Updated(RgbaImage source)
        {
            Updates++;
            UpdateBytes += TextureBytes(source);
        }
    }
    private readonly UploadCounts _textureUploadCounts = new();
    private readonly UploadCounts _maskUploadCounts = new();
    // The static assets a texture was made of, to tell one made again. At most the catalog's images and their keys.
    private readonly HashSet<(int AssetId, long ColorKey)> _staticTexturesMade = new();
    private long _textureRecreates;
    private long _frameBytesPeak;

    /// <summary>Reads <see cref="CacheFacts"/> and starts the next span of its peaks.</summary>
    public CacheFacts TakeCacheUse()
    {
        long framePeak = _frameBytesPeak;
        _frameBytesPeak = _textures.FrameBytes + _maskTextures.FrameBytes;
        return new CacheFacts(Facts(_textures.Bytes, _textures.Count, _textures.BudgetBytes, _textures.TakePeaks(),
                                    _textures.Trimmed, _textures.TrimmedBytes, _textureUploadCounts),
                              _textureRecreates,
                              Facts(_maskTextures.Bytes, _maskTextures.Count, _maskTextures.BudgetBytes,
                                    _maskTextures.TakePeaks(), _maskTextures.Trimmed, _maskTextures.TrimmedBytes,
                                    _maskUploadCounts),
                              framePeak, _lerpMaterials.Count);
    }

    private static TextureCacheFacts Facts(long bytes, int entries, long budget, (long Bytes, long FrameBytes) peaks,
                                           long trimmed, long trimmedBytes, UploadCounts uploads)
        => new(bytes, entries, budget, peaks.Bytes, peaks.FrameBytes, trimmed, trimmedBytes, uploads.Creates,
               uploads.CreateBytes, uploads.Updates, uploads.UpdateBytes);
    private readonly CanvasItemMaterial _alphaMaterial = new() { BlendMode = CanvasItemMaterial.BlendModeEnum.Mix };
    // A surface's blend shapes and levels of detail, none: Godot's binding makes a new array and dictionary for each
    // call that leaves them out, and their finalizers keep them past the youngest collection.
    private static readonly Godot.Collections.Array<Godot.Collections.Array> NoBlendShapes = new();
    private static readonly Godot.Collections.Dictionary NoLods = new();
    private readonly CanvasItemMaterial _additiveMaterial = new() { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
    private readonly CanvasItemMaterial _subtractiveMaterial = new() { BlendMode = CanvasItemMaterial.BlendModeEnum.Sub };
    private readonly Dictionary<(FramePolygonBlend Blend, bool TwoTextures, bool Wrap, bool Masked), Shader>
        _polygonShaders = new();
    private readonly ImageTexture _whiteTexture;
    private readonly Shader _lerpShader;
    private readonly Shader _additiveLerpShader;
    private readonly Shader _subtractiveLerpShader;
    private PerformanceFrameLog? _perf;
    private int _textureUploads;
    private long _textureUploadTicks;

    /// <summary>The screen the frames are drawn into, canvas-sized: what the front end shows.</summary>
    public Texture2D Texture => _screen.GetTexture();

    /// <summary><c>--perf-log</c>'s per-frame counters for the frames this draws.</summary>
    public PerformanceFrameLog? Perf { get; set; }

    /// <summary>
    /// Draw <paramref name="frame"/> into <see cref="Texture"/>, which renders it with Godot's next frame. A frame that
    /// starts clean (or holds a screen transition) clears the screen and fills its background colour; one that keeps
    /// the existing pixels draws its items over them.
    /// </summary>
    /// <remarks>While the window draws nothing, a frame that keeps the existing pixels adds its items after those of the
    /// frame not yet rendered, so both land in order. Past <see cref="PendingItemLimit"/> items the pending ones go, and
    /// the log says so once: the next render then shows the newest frame over the last one rendered.</remarks>
    public void Draw(FrameDescription frame)
    {
        bool clean = frame.ScreenTransition != null || !frame.PreserveExistingPixels;
        bool keepPending = !clean && _renderPending;
        if (keepPending && _screenLayer.Used + frame.Items.Count > PendingItemLimit)
        {
            keepPending = false;
            if (!_pendingLimitReported)
            {
                _pendingLimitReported = true;
                GD.PushWarning($"[renderer] more than {PendingItemLimit} items drawn while the window showed nothing; " +
                               "the screen keeps the newest frame over the last one rendered");
            }
        }
        if (!keepPending)
        {
            // A pending frame's sprites still show their textures, so the cache keeps what they use.
            _textures.BeginFrame();
            _maskTextures.BeginFrame();
            _lerpMaterials.BeginFrame();
            _screenLayer.Used = 0;
        }
        _perf = Perf;
        _textureUploads = 0;
        _textureUploadTicks = 0;
        _offscreenItems = 0;
        _layer = _screenLayer;
        if (clean)
        {
            _screen.RenderTargetClearMode = SubViewport.ClearMode.Once;
            DrawBackground(frame.BackgroundRgb);
        }
        if (frame.ScreenTransition is { } screen) DrawScreenTransition(frame, screen);
        else DrawItems(frame.Items);
        FrameStats stats = EndFrame();
        _screen.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        _renderPending = _rendersFrames;
        Perf?.RecordGpu(stats.DrawItems, stats.TextureUploads, stats.TextureUploadTicks);
        _frameBytesPeak = Math.Max(_frameBytesPeak, _textures.FrameBytes + _maskTextures.FrameBytes);
        _textures.Trim();
        _maskTextures.Trim();
        _lerpMaterials.Trim();
    }

    // A frame that starts clean shows its background colour under the items, as the reference fills it after its
    // clear; the viewport's clear is transparent black, as the reference's is.
    private void DrawBackground(long backgroundRgb)
    {
        if (backgroundRgb == 0) return;
        var screen = new Affine2D(1, 0, 0, 1, 0, 0);
        Perf?.RecordFillLayer();
        if (DrawFill(_width, _height, screen, backgroundRgb, 1f))
            Perf?.RecordGpuLayer(_width, _height, screen, _width, _height, dynamic: false, BlendKind.Alpha);
    }

    private void DrawItems(List<FrameItem> items)
    {
        for (int index = 0; index < items.Count; index++)
        {
            FrameItem item = items[index];
            if (item.Kind == FrameItemKind.Fill)
            {
                if (DrawFill(item.Width, item.Height, item.Matrix, item.Tint, item.Opacity))
                    Perf?.RecordGpuLayer(item.Width, item.Height, item.Matrix, _width, _height,
                                         dynamic: false, BlendKind.Alpha);
            }
            else if (item.Kind == FrameItemKind.Polygon)
            {
                if (DrawPolygon(item))
                    Perf?.RecordGpuLayer(_width, _height, item.Matrix, _width, _height, item.Dynamic,
                                         BlendKind.Alpha);
            }
            else if (DrawTexture(item.Pixels!, item.AssetId, item.ColorKey,
                         item.SourceX, item.SourceY, item.Width, item.Height, item.Matrix, item.Tint,
                         item.TintStrength, item.Opacity, item.MultiplyTint, item.Dynamic, item.DynamicKey,
                         item.Blend))
                Perf?.RecordGpuLayer(item.Width, item.Height, item.Matrix, _width, _height, item.Dynamic,
                                     item.Blend);
        }
    }

    // Native's screen_transition_tick mode 4 and its patterned and mosaic forms, as the reference renderer draws them
    // (ReferenceRenderer.Draw): the source frame on the cleared screen, then the target frame, flattened over the
    // overlay colour, blended over it at the alpha (0..256) or copied inside the pattern's rectangles. A mosaic shows one
    // frame in blocks, each the colour of its top-left pixel.
    private void DrawScreenTransition(FrameDescription frame, FrameScreenTransition screen)
    {
        var identity = new Affine2D(1, 0, 0, 1, 0, 0);
        if (screen.MosaicDot > 1)
        {
            DrawOffscreen(frame.BackgroundRgb, overlay: false, screen.Source);
            _mosaicMaterial.SetShaderParameter("ome_dot", screen.MosaicDot);
            DrawComposite(new Rect2I(0, 0, _width, _height), _mosaicMaterial);
            return;
        }
        DrawItems(screen.Source);
        if (screen.Alpha == 0) return;
        DrawOffscreen(screen.OverlayRgb, overlay: true, screen.Target);
        if (screen.Patterned)
        {
            foreach (FrameRect rect in screen.Reveal)
            {
                int left = Math.Max(0, rect.Left), right = Math.Min(_width, rect.Right);
                int top = Math.Max(0, rect.Top), bottom = Math.Min(_height, rect.Bottom);
                if (left < right && top < bottom)
                    DrawComposite(new Rect2I(left, top, right - left, bottom - top), _revealMaterial);
            }
            foreach (FrameRevealBand band in screen.Bands) DrawBand(band);
            return;
        }
        _blendMaterial.SetShaderParameter("ome_alpha", Math.Clamp(screen.Alpha, 0, 256) / 256f);
        DrawComposite(new Rect2I(0, 0, _width, _height), _blendMaterial);
        Perf?.RecordGpuLayer(_width, _height, identity, _width, _height, dynamic: true, BlendKind.Alpha);
    }

    // The offscreen viewport, cleared: the overlay colour under the items (a transition's flattened target), or the
    // background colour, as a frame that starts clean has it (a mosaic's frame). It renders once, before the screen.
    private void DrawOffscreen(long rgb, bool overlay, List<FrameItem> items)
    {
        _offscreenLayer.Used = 0;
        _layer = _offscreenLayer;
        if (overlay) DrawFill(_width, _height, new Affine2D(1, 0, 0, 1, 0, 0), rgb, 1f);
        else DrawBackground(rgb);
        DrawItems(items);
        EndLayer(_offscreenLayer);
        _offscreenItems = _offscreenLayer.Used;
        _offscreen.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        _layer = _screenLayer;
    }

    // One rectangle of the offscreen viewport, drawn at its place on the screen with a composite's material.
    private void DrawComposite(Rect2I rect, Material material)
    {
        Sprite2D item = NextItem();
        item.Texture = _offscreen.GetTexture();
        item.RegionEnabled = true;
        item.RegionRect = new Rect2(rect.Position, rect.Size);
        item.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        item.Transform = new Godot.Transform2D(0, new Vector2(rect.Position.X, rect.Position.Y));
        item.Modulate = Colors.White;
        item.Material = material;
        item.Visible = true;
    }

    // Part of the offscreen viewport drawn away from its place, as FrameRevealBand describes it.
    private void DrawBand(FrameRevealBand band)
    {
        int left = band.Rect.Left, right = band.Rect.Right;
        int top = Math.Max(Math.Max(0, band.OffsetY), band.Rect.Top);
        int bottom = Math.Min(Math.Min(_height, _height + band.OffsetY), band.Rect.Bottom);
        if (band.Shear == 0)
        {
            left = Math.Max(Math.Max(0, band.OffsetX), left);
            right = Math.Min(Math.Min(_width, _width + band.OffsetX), right);
        }
        else
        {
            left += band.Shear * (top - band.Rect.Top);
            right += band.Shear * (top - band.Rect.Top);
        }
        if (left >= right || top >= bottom) return;
        // A slanted band is a slanted sprite. A row's pixels are sampled at its middle, half a row below its top, where
        // the slant has moved the edge by half a pixel: the sprite starts that much back, so the edges fall between
        // pixels.
        float slant = band.Shear * 0.5f;
        Sprite2D item = NextItem();
        item.Texture = _offscreen.GetTexture();
        item.RegionEnabled = true;
        item.RegionRect = new Rect2(left - slant - band.OffsetX, top - band.OffsetY, right - left, bottom - top);
        item.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        item.Transform = new Godot.Transform2D(new Vector2(1, 0), new Vector2(band.Shear, 1),
                                               new Vector2(left - slant, top));
        item.Modulate = Colors.White;
        item.Material = band.Shear switch { 0 => _revealMaterial, > 0 => _slantRightMaterial, _ => _slantLeftMaterial };
        item.Visible = true;
    }

    // The target in a slanted band: the sprite's slant is taken out of the texture position, and nothing shows where
    // that leaves the target.
    private const string SlantShaderCode = """
        shader_type canvas_item;
        render_mode blend_disabled, unshaded;
        uniform float ome_slant = 1.0;
        void vertex() {
            UV.x += ome_slant * VERTEX.y * TEXTURE_PIXEL_SIZE.x;
        }
        void fragment() {
            if (UV.x < 0.0 || UV.x >= 1.0 || UV.y < 0.0 || UV.y >= 1.0) discard;
            COLOR = vec4(texture(TEXTURE, UV).rgb, 1.0);
        }
        """;

    // The flattened target's colour, at the uniform alpha: a target pixel's own alpha (a replace polygon writes one)
    // is not part of it, as the reference's blend reads the target's colour alone.
    private const string TargetShaderCode = """
        shader_type canvas_item;
        render_mode blend_mix, unshaded;
        uniform float ome_alpha = 1.0;
        void fragment() {
            COLOR = vec4(texture(TEXTURE, UV).rgb, ome_alpha);
        }
        """;

    // MosaicTexture: each pixel takes the pixel at the top-left corner of its dot × dot block, alpha included.
    private const string MosaicShaderCode = """
        shader_type canvas_item;
        render_mode blend_disabled, unshaded;
        uniform int ome_dot = 1;
        void fragment() {
            ivec2 size = textureSize(TEXTURE, 0);
            ivec2 pixel = ivec2(floor(UV * vec2(size)));
            pixel -= pixel % ome_dot;
            COLOR = texelFetch(TEXTURE, pixel, 0);
        }
        """;

    /// <param name="parent">The node the two viewports join (they draw only into their textures).</param>
    /// <param name="width">The canvas's width.</param>
    /// <param name="height">The canvas's height.</param>
    public GpuRetainedRenderer(Node parent, int width, int height)
    {
        _width = width;
        _height = height;
        _screen = NewViewport("GpuScreen", width, height, SubViewport.ClearMode.Never);
        parent.AddChild(_screen);
        _offscreen = NewViewport("GpuOffscreen", width, height, SubViewport.ClearMode.Always);
        _screen.AddChild(_offscreen);
        _screenLayer = NewLayer(_screen, "GpuScreenStage");
        _offscreenLayer = NewLayer(_offscreen, "GpuOffscreenStage");
        _layer = _screenLayer;
        // A headless run renders nothing, so no frame waits for a render there.
        _rendersFrames = DisplayServer.GetName() != "headless";
        RenderingServer.FramePostDraw += OnFramePostDraw;

        var white = Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        white.SetData(1, 1, false, Image.Format.Rgba8, new byte[] { 255, 255, 255, 255 });
        _whiteTexture = ImageTexture.CreateFromImage(white);

        _lerpShader = new Shader { Code = LerpShaderCode("blend_mix") };
        _additiveLerpShader = new Shader { Code = LerpShaderCode("blend_add") };
        _subtractiveLerpShader = new Shader { Code = LerpShaderCode("blend_sub") };
        _targetShader = new Shader { Code = TargetShaderCode };
        _blendMaterial = new ShaderMaterial { Shader = _targetShader };
        _revealMaterial = new ShaderMaterial { Shader = _targetShader };
        _revealMaterial.SetShaderParameter("ome_alpha", 1f);
        _slantShader = new Shader { Code = SlantShaderCode };
        _slantRightMaterial = new ShaderMaterial { Shader = _slantShader };
        _slantRightMaterial.SetShaderParameter("ome_slant", 1f);
        _slantLeftMaterial = new ShaderMaterial { Shader = _slantShader };
        _slantLeftMaterial.SetShaderParameter("ome_slant", -1f);
        _mosaicShader = new Shader { Code = MosaicShaderCode };
        _mosaicMaterial = new ShaderMaterial { Shader = _mosaicShader };
    }

    private static SubViewport NewViewport(string name, int width, int height, SubViewport.ClearMode clear) => new()
    {
        Name = name,
        Size = new Vector2I(width, height),
        Disable3D = true,
        TransparentBg = true,
        GuiDisableInput = true,
        RenderTargetClearMode = clear,
        RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
    };

    private static Layer NewLayer(SubViewport viewport, string name)
    {
        var stage = new Node2D { Name = name };
        viewport.AddChild(stage);
        return new Layer(stage);
    }

    private void OnFramePostDraw() => _renderPending = false;

    // A polygon's source colour, as the reference renderer has it (SoftwareAffineRasterizer.Polygons.cs): its texture
    // times the interpolated vertex colour, alpha included; with two textures the second goes over the first by its
    // own alpha, colour and alpha alike, before that. The textures are uniforms and the node draws none: a canvas
    // item's COLOR in fragment() is already the vertex colour times the node's texture, so with the node's own texture
    // the texture would count twice. The node's white leaves COLOR the vertex colour times the item's opacity. The
    // textures clamp or wrap as the geometry says. A mask (AGE 4.85Q's Live2D clipping) is sampled at the pixel's
    // centre through the map from the frame's pixels, which the vertex shader applies to the vertex's position in
    // canvas pixels, and its alpha multiplies the source's.
    private static string PolygonShaderCode(string blendMode, bool twoTextures, bool wrap, bool masked)
    {
        string repeat = wrap ? "repeat_enable" : "repeat_disable";
        return $$"""
            shader_type canvas_item;
            render_mode {{blendMode}}, unshaded;
            uniform sampler2D ome_first : filter_linear, {{repeat}};
            {{(twoTextures ? $"uniform sampler2D ome_second : filter_linear, {repeat};" : "")}}
            {{(masked ? MaskDeclarations : "")}}
            void fragment() {
                vec4 source = texture(ome_first, UV);
                {{(twoTextures ? SecondTextureOver : "")}}
                COLOR = source * COLOR;
                {{(masked ? "COLOR.a *= texture(ome_mask, ome_mask_uv).a;" : "")}}
            }
            """;
    }

    private const string SecondTextureOver =
        "vec4 second = texture(ome_second, UV); source = mix(source, second, second.a);";

    private const string MaskDeclarations = """
        uniform sampler2D ome_mask : filter_linear, repeat_disable;
        uniform vec3 ome_mask_u;
        uniform vec3 ome_mask_v;
        varying vec2 ome_mask_uv;
        void vertex() {
            ome_mask_uv = vec2(dot(ome_mask_u, vec3(VERTEX, 1.0)), dot(ome_mask_v, vec3(VERTEX, 1.0)));
        }
        """;

    private static string RenderMode(FramePolygonBlend blend) => blend switch
    {
        FramePolygonBlend.Additive => "blend_add",
        FramePolygonBlend.Replace => "blend_disabled",
        FramePolygonBlend.Subtractive => "blend_sub",
        _ => "blend_mix",
    };

    // A LERP tint moves texel RGB toward the tint by the strength, then the item's opacity scales alpha and the item
    // blends source-over or, additive, SRCALPHA/ONE, or subtractive, SRCALPHA/ONE reverse-subtracted: the reference
    // renderer's order (SoftwareAffineRasterizer).
    private static string LerpShaderCode(string blendMode) => $$"""
        shader_type canvas_item;
        render_mode {{blendMode}}, unshaded;
        uniform vec3 ome_tint = vec3(1.0);
        uniform float ome_strength = 0.0;
        void fragment() {
            vec4 source = texture(TEXTURE, UV);
            source.rgb = mix(source.rgb, ome_tint, ome_strength);
            COLOR = source * COLOR;
        }
        """;

    /// <summary>Start drawing items into the screen by hand, as the self-test does: the screen's items so far are let
    /// go. <see cref="EndFrame"/> ends it.</summary>
    public void BeginFrame(PerformanceFrameLog? perf = null)
    {
        _perf = perf;
        _layer = _screenLayer;
        _screenLayer.Used = 0;
        _offscreenItems = 0;
        _textureUploads = 0;
        _textureUploadTicks = 0;
    }

    public bool DrawTexture(RgbaImage source, int assetId, long colorKey,
                            int srcX, int srcY, int width, int height,
                            Affine2D localToDest, long tint, int tintStrength,
                            float opacity, bool multiplyTint, bool dynamic, long dynamicKey, BlendKind blend)
    {
        // A rectangle that reaches outside the image is clipped as native clips it: what lies outside draws nothing and
        // the rest keeps its place (FrameItem.ClipSourceToImage). 戦女神ZERO's FIELD scrolls a map's source past its edge.
        if (opacity <= 0 || !FrameItem.ClipSourceToImage(source.Width, source.Height, ref srcX, ref srcY,
                                                         ref width, ref height, ref localToDest))
            return false;
        int clippedWidth = width, clippedHeight = height;

        long started = _perf != null ? PerformanceFrameLog.Timestamp() : 0;
        long allocated = _perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        var texture = ResolveTexture(source, assetId, colorKey, dynamic, dynamicKey);
        _perf?.RecordGpuTextureLookup(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        started = _perf != null ? PerformanceFrameLog.Timestamp() : 0;
        allocated = _perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        var item = NextItem();
        item.Texture = texture;
        item.RegionEnabled = true;
        item.RegionRect = new Rect2(srcX, srcY, clippedWidth, clippedHeight);
        item.TextureFilter = SoftwareAffineRasterizer.IsIntegerTranslation(localToDest)
            ? CanvasItem.TextureFilterEnum.Nearest
            : CanvasItem.TextureFilterEnum.Linear;
        item.Transform = ToGodot(localToDest);
        item.Modulate = Modulation(tint, opacity, multiplyTint);
        item.Material = ResolveMaterial(tint, tintStrength, multiplyTint, blend);
        item.Visible = true;
        _perf?.RecordGpuSpriteUpdate(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        return true;
    }

    public bool DrawFill(int width, int height, Affine2D localToDest, long tint, float opacity)
    {
        if (width <= 0 || height <= 0 || opacity <= 0) return false;
        long started = _perf != null ? PerformanceFrameLog.Timestamp() : 0;
        long allocated = _perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        var item = NextItem();
        item.Texture = _whiteTexture;
        item.RegionEnabled = false;
        item.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        item.Transform = ToGodot(new Affine2D(
            localToDest.XX * width, localToDest.XY * width,
            localToDest.YX * height, localToDest.YY * height,
            localToDest.TX, localToDest.TY));
        item.Modulate = Modulation(tint, opacity, multiplyTint: true);
        item.Material = _alphaMaterial;
        item.Visible = true;
        _perf?.RecordGpuSpriteUpdate(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        return true;
    }

    /// <summary>A polygon item: its triangles as a mesh in canvas pixels, with a colour at each vertex. The mesh is
    /// built again only when the item's geometry is another object.</summary>
    public bool DrawPolygon(in FrameItem item)
    {
        FramePolygonGeometry geometry = item.Polygon!;
        if (geometry.Vertices.Length < 3) return false;
        if (item.Opacity <= 0 && geometry.Blend != FramePolygonBlend.Replace) return false;
        long started = _perf != null ? PerformanceFrameLog.Timestamp() : 0;
        long allocated = _perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        Texture2D? first = item.Pixels is { } pixels
            ? ResolveTexture(pixels, item.AssetId, item.ColorKey, item.Dynamic, item.DynamicKey)
            : null;
        Texture2D? second = item.SecondTexture is { } texture
            ? ResolveTexture(texture.Pixels, texture.AssetId, texture.ColorKey, texture.Dynamic, texture.DynamicKey)
            : null;
        _perf?.RecordGpuTextureLookup(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        started = _perf != null ? PerformanceFrameLog.Timestamp() : 0;
        allocated = _perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;

        PolygonNode polygon = NextPolygon();
        if (!ReferenceEquals(polygon.Geometry, geometry))
        {
            BuildMesh(polygon, geometry.Vertices);
            polygon.Geometry = geometry;
        }
        MeshInstance2D node = polygon.Node;
        node.Modulate = new Color(1, 1, 1, Math.Clamp(item.Opacity, 0, 1));
        bool wrap = geometry.Addressing == FramePolygonAddressing.Wrap;
        // The pool's node may have drawn the other addressing last.
        node.TextureRepeat = wrap ? CanvasItem.TextureRepeatEnum.Enabled : CanvasItem.TextureRepeatEnum.Disabled;
        if (second != null || geometry.Blend == FramePolygonBlend.Replace || geometry.Mask != null)
        {
            // A shader draws it, with its textures as uniforms (PolygonShaderCode).
            node.Texture = null;
            node.Material = PolygonShaderMaterial(polygon, geometry.Blend, first ?? _whiteTexture, second, wrap,
                                                  geometry.Mask);
        }
        else
        {
            // With no texture the canvas samples white, so the vertex colour alone is drawn.
            node.Texture = first;
            node.Material = geometry.Blend switch
            {
                FramePolygonBlend.Additive => _additiveMaterial,
                FramePolygonBlend.Subtractive => _subtractiveMaterial,
                _ => _alphaMaterial,
            };
        }
        node.Visible = true;
        _perf?.RecordGpuSpriteUpdate(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        return true;
    }

    // The surface is made again from the node's arrays, which Godot copies; they are made new only when the vertex
    // count changes.
    private static void BuildMesh(PolygonNode polygon, FramePolygonVertex[] vertices)
    {
        int count = vertices.Length - vertices.Length % 3;
        if (polygon.Points.Length != count)
        {
            polygon.Points = new Vector2[count];
            polygon.Colors = new Color[count];
            polygon.Uvs = new Vector2[count];
        }
        Vector2[] points = polygon.Points, uvs = polygon.Uvs;
        Color[] colors = polygon.Colors;
        for (int index = 0; index < count; index++)
        {
            FramePolygonVertex vertex = vertices[index];
            points[index] = new Vector2(vertex.X, vertex.Y);
            colors[index] = new Color(((vertex.Argb >> 16) & 0xff) / 255f, ((vertex.Argb >> 8) & 0xff) / 255f,
                                      (vertex.Argb & 0xff) / 255f, (vertex.Argb >> 24) / 255f);
            uvs[index] = new Vector2(vertex.U, vertex.V);
        }
        if (polygon.Arrays == null)
        {
            polygon.Arrays = new Godot.Collections.Array();
            polygon.Arrays.Resize((int)Mesh.ArrayType.Max);
        }
        Godot.Collections.Array arrays = polygon.Arrays;
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.Color] = colors;
        arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        polygon.Mesh.ClearSurfaces();
        polygon.Mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, NoBlendShapes, NoLods);
    }

    // The textures are shader parameters, so a polygon a shader draws has a material of its own; the shaders are
    // shared, one for each blend with one texture or two, clamped or wrapped, masked or not.
    private ShaderMaterial PolygonShaderMaterial(PolygonNode polygon, FramePolygonBlend blend, Texture2D first,
                                                 Texture2D? second, bool wrap, FramePolygonMask? mask)
    {
        var key = (blend, second != null, wrap, mask != null);
        if (!_polygonShaders.TryGetValue(key, out Shader? shader))
        {
            shader = new Shader
            {
                Code = PolygonShaderCode(RenderMode(blend), twoTextures: second != null, wrap, masked: mask != null),
            };
            _polygonShaders[key] = shader;
        }
        if (polygon.ShaderMaterial == null || !ReferenceEquals(polygon.MaterialShader, shader))
        {
            polygon.ShaderMaterial?.Dispose();
            polygon.ShaderMaterial = new ShaderMaterial { Shader = shader };
            polygon.MaterialShader = shader;
        }
        polygon.ShaderMaterial.SetShaderParameter("ome_first", first);
        if (second != null) polygon.ShaderMaterial.SetShaderParameter("ome_second", second);
        if (mask != null)
        {
            Affine2D map = mask.ScreenToMask;
            polygon.ShaderMaterial.SetShaderParameter("ome_mask", ResolveMaskTexture(mask));
            polygon.ShaderMaterial.SetShaderParameter("ome_mask_u", new Vector3((float)map.XX, (float)map.YX,
                                                                                (float)map.TX));
            polygon.ShaderMaterial.SetShaderParameter("ome_mask_v", new Vector3((float)map.XY, (float)map.YY,
                                                                                (float)map.TY));
        }
        return polygon.ShaderMaterial;
    }

    // A mask's image under its own key, uploaded again when it is another image.
    private Texture2D ResolveMaskTexture(FramePolygonMask mask)
    {
        RgbaImage source = mask.Coverage;
        bool found = _maskTextures.TryGet(mask.Key, out CachedTexture? cached);
        if (found && cached!.IsFrom(source)) return cached.Texture;
        long started = System.Diagnostics.Stopwatch.GetTimestamp();
        using var image = Image.CreateFromData(source.Width, source.Height, false, Image.Format.Rgba8, source.Pixels);
        if (found && cached!.Width == source.Width && cached.Height == source.Height)
        {
            cached.Texture.Update(image);
            _maskUploadCounts.Updated(source);
        }
        else
        {
            _maskUploadCounts.Created(source);
            // A node that still shows the old texture keeps its own reference to it.
            ImageTexture? old = found ? cached!.Texture : null;
            cached = new CachedTexture
            {
                Texture = ImageTexture.CreateFromImage(image),
                Width = source.Width,
                Height = source.Height,
                Source = new FrameImageSource(source),
            };
            old?.Dispose();
            _maskTextures.Set(mask.Key, cached, TextureBytes(source));
        }
        cached.Source = new FrameImageSource(source);
        _textureUploadTicks += System.Diagnostics.Stopwatch.GetTimestamp() - started;
        _textureUploads++;
        return cached.Texture;
    }

    /// <summary>End the screen's items: the pool's others are hidden. The draws counted are the screen's and the
    /// offscreen viewport's.</summary>
    public FrameStats EndFrame()
    {
        EndLayer(_screenLayer);
        return new FrameStats(_screenLayer.Used + _offscreenItems, _textureUploads, _textureUploadTicks);
    }

    private static void EndLayer(Layer layer)
    {
        for (int i = layer.Used; i < layer.Items.Count; i++)
        {
            layer.Items[i].Visible = false;
            if (layer.Polygons[i] is { } polygon) polygon.Node.Visible = false;
        }
    }

    /// <summary>The items the last frame drew into the screen, and into the offscreen viewport (0 when it drew none
    /// there): what the self-test checks of a screen transition.</summary>
    public (int Screen, int Offscreen) LastFrameItems => (_screenLayer.Used, _offscreenItems);

    // The next slot as a polygon: its sprite hidden, its mesh node shown in the sprite's place.
    private PolygonNode NextPolygon()
    {
        Sprite2D sprite = NextItem();
        sprite.Visible = false;
        Layer layer = _layer;
        int slot = layer.Used - 1;
        if (layer.Polygons[slot] is { } existing) return existing;
        var mesh = new ArrayMesh();
        var node = new MeshInstance2D
        {
            Mesh = mesh,
            // D3D9's CLAMP addressing with bilinear filtering, as native draws a polygon's texture.
            TextureFilter = CanvasItem.TextureFilterEnum.Linear,
            TextureRepeat = CanvasItem.TextureRepeatEnum.Disabled,
            Visible = false,
        };
        layer.Stage.AddChild(node);
        layer.Stage.MoveChild(node, sprite.GetIndex() + 1);
        var created = new PolygonNode { Node = node, Mesh = mesh };
        layer.Polygons[slot] = created;
        return created;
    }

    private Sprite2D NextItem()
    {
        Layer layer = _layer;
        if (layer.Used == layer.Items.Count)
        {
            var item = new Sprite2D
            {
                Centered = false,
                // D3D9's CLAMP addressing reads the texels just outside a source region, so do not clip there.
                RegionFilterClipEnabled = false,
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                Visible = false,
            };
            layer.Stage.AddChild(item);
            layer.Items.Add(item);
            layer.Polygons.Add(null);
        }
        var result = layer.Items[layer.Used];
        // The slot draws a sprite this frame: its polygon of an earlier frame, if any, is not shown.
        if (layer.Polygons[layer.Used] is { } polygon) polygon.Node.Visible = false;
        // The children's order is the items' order, which is AGE's z-order.
        result.ZIndex = 0;
        layer.Used++;
        return result;
    }

    // Each upload's Image is disposed at once: the texture holds its own copy of the pixels, and a movie uploads one
    // per frame, so leaving them to the GC lets native image memory pile up.
    private Texture2D ResolveTexture(RgbaImage source, int assetId, long colorKey, bool dynamic, long dynamicKey)
    {
        // One movie resource may play concurrently on multiple surfaces. Static assets share one upload;
        // dynamic surfaces use their surface/playback identity so one frame cannot overwrite another. Either uploads
        // again when it is another image: a dynamic surface's next sample, or a static asset decoded again
        // after a language switch (so a frame lowered before the switch cannot leave the old file cached).
        var key = (assetId, colorKey, dynamic ? dynamicKey : 0);
        if (!_textures.TryGet(key, out var cached))
        {
            byte[] pixels = PreparePixels(source.Pixels, colorKey);
            using var image = Image.CreateFromData(source.Width, source.Height, false, Image.Format.Rgba8, pixels);
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            var texture = ImageTexture.CreateFromImage(image);
            _textureUploadTicks += System.Diagnostics.Stopwatch.GetTimestamp() - started;
            _textureUploads++;
            _textureUploadCounts.Created(source);
            if (!dynamic && !_staticTexturesMade.Add((assetId, colorKey))) _textureRecreates++;
            cached = new CachedTexture
            {
                Texture = texture,
                Width = source.Width,
                Height = source.Height,
                Source = new FrameImageSource(source),
            };
            _textures.Set(key, cached, TextureBytes(source));
        }
        else if (!cached.IsFrom(source) || cached.Width != source.Width || cached.Height != source.Height)
        {
            byte[] pixels = PreparePixels(source.Pixels, colorKey);
            using var image = Image.CreateFromData(source.Width, source.Height, false, Image.Format.Rgba8, pixels);
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            if (cached.Width == source.Width && cached.Height == source.Height)
            {
                cached.Texture.Update(image);
                _textureUploadCounts.Updated(source);
            }
            else
            {
                _textureUploadCounts.Created(source);
                // A sprite that still shows the old texture keeps its own reference to it.
                ImageTexture old = cached.Texture;
                cached.Texture = ImageTexture.CreateFromImage(image);
                old.Dispose();
                cached.Width = source.Width;
                cached.Height = source.Height;
                _textures.Set(key, cached, TextureBytes(source));
            }
            _textureUploadTicks += System.Diagnostics.Stopwatch.GetTimestamp() - started;
            _textureUploads++;
            cached.Source = new FrameImageSource(source);
        }
        return cached.Texture;
    }

    private static long TextureBytes(RgbaImage source) => (long)source.Width * source.Height * 4;

    private static byte[] PreparePixels(byte[] source, long colorKey)
    {
        if (!BlendMath.HasColorKey(colorKey)) return source;
        byte[] pixels = (byte[])source.Clone();
        for (int i = 0; i < pixels.Length; i += 4)
            if (BlendMath.ColorKeyMatches(pixels[i], pixels[i + 1], pixels[i + 2], colorKey))
                pixels[i + 3] = 0;
        return pixels;
    }

    private Material ResolveMaterial(long tint, int tintStrength, bool multiplyTint, BlendKind blend)
    {
        if (!multiplyTint && tintStrength > 0)
        {
            var key = (tint & 0x00ff_ffff, tintStrength, blend);
            if (!_lerpMaterials.TryGet(key, out var material))
            {
                material = new ShaderMaterial
                {
                    Shader = blend switch
                    {
                        BlendKind.Additive => _additiveLerpShader,
                        BlendKind.Subtractive => _subtractiveLerpShader,
                        _ => _lerpShader,
                    },
                };
                material.SetShaderParameter("ome_tint", new Vector3(
                    ((tint >> 16) & 0xff) / 255f,
                    ((tint >> 8) & 0xff) / 255f,
                    (tint & 0xff) / 255f));
                material.SetShaderParameter("ome_strength", tintStrength / 255f);
                _lerpMaterials.Set(key, material, 1);
            }
            return material;
        }
        // The copies (BlendKind.Copy, CopyAll) come only from a render target's drawing, which the reference renderer
        // does: a frame for the screen has none.
        return blend switch
        {
            BlendKind.Additive => _additiveMaterial,
            BlendKind.Subtractive => _subtractiveMaterial,
            _ => _alphaMaterial,
        };
    }

    private static Color Modulation(long tint, float opacity, bool multiplyTint)
    {
        float r = 1, g = 1, b = 1;
        if (multiplyTint)
        {
            r = ((tint >> 16) & 0xff) / 255f;
            g = ((tint >> 8) & 0xff) / 255f;
            b = (tint & 0xff) / 255f;
        }
        return new Color(r, g, b, Math.Clamp(opacity, 0, 1));
    }

    private static Godot.Transform2D ToGodot(Affine2D value) => new(
        new Vector2((float)value.XX, (float)value.XY),
        new Vector2((float)value.YX, (float)value.YY),
        new Vector2((float)value.TX, (float)value.TY));

    /// <summary>Drops the uploads of static assets, so the next frame uploads what the asset store serves now: a
    /// language switch changes which file an asset id stands for (localization spec §12). A sprite that still shows
    /// one keeps its own reference until it is drawn again.</summary>
    public void ForgetStaticTextures() => _textures.RemoveWhere(key => key.DynamicKey == 0);

    public void Dispose()
    {
        RenderingServer.FramePostDraw -= OnFramePostDraw;
        foreach (Layer layer in new[] { _screenLayer, _offscreenLayer })
        {
            foreach (var item in layer.Items)
            {
                item.Texture = null;
                item.Material = null;
            }
            foreach (PolygonNode? polygon in layer.Polygons)
            {
                if (polygon == null) continue;
                polygon.Node.Texture = null;
                polygon.Node.Material = null;
                polygon.ShaderMaterial?.Dispose();
                polygon.Arrays?.Dispose();
                polygon.Mesh.Dispose();
            }
            layer.Polygons.Clear();
            layer.Items.Clear();
        }
        _whiteTexture.Dispose();
        _alphaMaterial.Dispose();
        _additiveMaterial.Dispose();
        _subtractiveMaterial.Dispose();
        foreach (Shader shader in _polygonShaders.Values) shader.Dispose();
        _polygonShaders.Clear();
        _lerpMaterials.Clear();
        _textures.Clear();
        _maskTextures.Clear();
        _lerpShader.Dispose();
        _additiveLerpShader.Dispose();
        _subtractiveLerpShader.Dispose();
        _blendMaterial.Dispose();
        _revealMaterial.Dispose();
        _slantRightMaterial.Dispose();
        _slantLeftMaterial.Dispose();
        _mosaicMaterial.Dispose();
        _slantShader.Dispose();
        _targetShader.Dispose();
        _mosaicShader.Dispose();
    }
}
