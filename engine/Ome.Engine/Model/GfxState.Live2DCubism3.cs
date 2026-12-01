using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Moc3;

namespace Ome.Engine.Model;

// AGE 4.85Q's Live2D models (GfxRules.Live2DCubism3; docs/engine-re.md, "4.85Q's Live2D";
// docs/superpowers/specs/2026-12-01-cubism3-design.md §3.3, §3.5): the same ten slots and Live2D map as 4.60B's, each
// slot holding a Cubism 3 model in its Cubism3 part. A snapshot marks a drawn record's model drawn, builds the
// projection native's draw builds from the record's matrix and the screen, and lowers the meshes the pose leaves
// visible into polygon items, in render order, their textures wrapped and a masked mesh with its mask (§3.7). The
// slot's motions step on the frame clock at its draws (§3.6).
public sealed partial class GfxState
{
    /// <summary>Whether the slots run AGE 4.85Q's Cubism 3 wrapper (<c>GfxRules.Live2DCubism3</c>); the graphics native
    /// sets it from the engine build.</summary>
    public bool Live2DCubism3 { get; internal set; }

    /// <summary>A slot's Cubism 3 model: AGE 4.85Q's wrapper (<c>age_live2d_model_ctor@0x4a84a0</c>) around the model
    /// it loaded. The textures and their resource ids are the slot's (<see cref="Live2DSlot.Textures"/>).</summary>
    public sealed class Live2DCubism3Model
    {
        /// <summary>The model op 0x341 read, shared by every slot that loads the file; null where the port read no
        /// file (a run with no catalog).</summary>
        public Moc3Model? Model;
        /// <summary>The model's parameters and evaluation, made at the load, which evaluates it once
        /// (<c>cubism_core_initialize_model_in_place@0x584620</c>).</summary>
        public Moc3Pose? Pose;
        /// <summary>The model matrix's scale (<c>cubism_CubismModelMatrix_ctor@0x563800</c>, the user model's
        /// <c>+0x1c</c>): 2 over the canvas height in units, until a draw fits it to the width
        /// (<see cref="Moc3Projection.Build"/>).</summary>
        public float ModelScale;
        /// <summary>Op 0x34e's motion A (<c>+0xd8</c>) and B (<c>+0xdc</c>) as resource ids, -1 for none.</summary>
        public long MotionA = -1, MotionB = -1;
        /// <summary>The motions op 0x34e last made as A and B, which the queue plays by reference; null where the port
        /// read no file.</summary>
        public Motion3Playback? PlaybackA, PlaybackB;
        /// <summary>Motion A's loop flag, from op 0x34e's operand; B never loops.</summary>
        public bool Loop;
        /// <summary>The motion queue (the user model's motion manager).</summary>
        public readonly Motion3Queue Queue = new();
        /// <summary>The model's own time in seconds (<c>+0x60</c>), which each update advances.</summary>
        public float ModelTime;
        /// <summary>The frame clock at the slot's last step: a snapshot at that moment or before it does not step
        /// again.</summary>
        public long LastStepMs = long.MinValue;
        /// <summary>The fade-in and fade-out overrides in seconds (<c>+0x108</c>, <c>+0x10c</c>), 0 at the load, which
        /// op 0x352 sets and op 0x34e gives each motion it loads.</summary>
        public float FadeIn, FadeOut;
        /// <summary>The last op 0x34e's <c>which</c> (<c>+0x110</c>).</summary>
        public long Which;
        /// <summary>The renderer's model colour, red, green and blue from 0 to 1, white until op 0x34f sets it
        /// (<c>age_live2d_model_set_color@0x4a9150</c>); its alpha is 1.</summary>
        public Vector3 ModelColor = Vector3.One;
        /// <summary>Whether a draw has drawn the model (<c>+0x11c</c>, set by <c>age_live2d_model_draw@0x4a89b0</c>):
        /// native's thread updates only a drawn model.</summary>
        public bool Drawn;
        /// <summary>Whether an op changed what the pose's next update reads (a part's opacity) since the last one: the
        /// next snapshot updates the pose first. Native's thread updates every model it has drawn about every 16 ms
        /// (cubism3 design §3.4); the port's motions bring that clock (M2).</summary>
        public bool Stale;
        /// <summary>The model's mask groups, made at its first draw: each group's mask meshes, and each mesh's group,
        /// -1 for an unmasked one.</summary>
        public (int[][] Groups, int[] MeshGroups)? MaskGroups;
    }

    /// <summary>Op 0x341 under the Cubism 3 rule (<c>gfx_live2d_slot_load_model@0x4e3590</c>): the slot releases what
    /// it held and holds a new model read from <paramref name="file"/>, evaluated once at its defaults.</summary>
    public void LoadLive2DCubism3Model(int slot, long file, Moc3Model? model)
    {
        _live2DSlots[slot] = new Live2DSlot
        {
            ModelFile = file,
            Cubism3 = new Live2DCubism3Model
            {
                Model = model,
                Pose = model != null ? new Moc3Pose(model) : null,
                ModelScale = model != null ? Moc3Projection.ModelScale(model) : 1f,
            },
        };
        MarkRetainedMutation();
    }

    /// <summary>Op 0x34e under the Cubism 3 rule (<c>age_live2d_model_load_motion@0x4a8d40</c>): a new motion takes
    /// each fade override not below 0, becomes motion A with the loop operand (<paramref name="which"/> 0) or B, not
    /// looping (any other), and starts at priority 0, every queued motion asked to fade out; <paramref name="which"/>
    /// is kept. False when the slot holds no model.</summary>
    public bool LoadLive2DCubism3Motion(int slot, long file, long which, bool loop, Motion3? motion)
    {
        if (_live2DSlots[slot]?.Cubism3 is not { } model) return false;
        Motion3Playback? playback = null;
        if (motion != null)
        {
            playback = new Motion3Playback(motion);
            if (0f <= model.FadeIn) playback.FadeInTime = model.FadeIn;
            if (0f <= model.FadeOut) playback.FadeOutTime = model.FadeOut;
            playback.Loop = which == 0 && loop;
        }
        if (which == 0)
        {
            model.MotionA = file;
            model.PlaybackA = playback;
            model.Loop = loop;
        }
        else
        {
            model.MotionB = file;
            model.PlaybackB = playback;
        }
        if (playback != null) model.Queue.Start(playback);
        model.Which = which;
        MarkRetainedMutation();
        return true;
    }

    /// <summary>Op 0x350 under the Cubism 3 rule (<c>age_live2d_model_stop_motions@0x4a9360</c>): <c>which</c> back to
    /// 0 and every queued motion deleted at once, the parameters keeping what the motions last wrote. A slot with no
    /// model is left alone.</summary>
    public void StopLive2DCubism3Motions(int slot)
    {
        if (_live2DSlots[slot]?.Cubism3 is not { } model) return;
        model.Which = 0;
        model.Queue.StopAll();
        MarkRetainedMutation();
    }

    /// <summary>One update of a drawn model (<c>age_live2d_model_update@0x4a9380</c>), <paramref name="step"/> seconds
    /// on: the model's time advances; when the queue has finished, the last motion loaded was a B with <c>which</c> 1
    /// and an A is held, the queue is emptied and A starts again with nothing stepped; otherwise the queue steps and
    /// writes the parameters; then the model is updated. The saved parameters native loads before the motions and
    /// saves after them are the values the motions left, which the model's update does not change (every write is
    /// clamped), so the pose keeps them in place.</summary>
    public static void UpdateLive2DCubism3(Live2DCubism3Model model, float step)
    {
        if (!model.Drawn || model.Pose is not { } pose) return;
        model.ModelTime = step + model.ModelTime;
        if (model.Queue.IsFinished && model.Which == 1 && model.PlaybackA is { } a)
        {
            model.Queue.StopAll();
            model.Queue.Start(a);
        }
        else model.Queue.Update(pose, step);
        pose.Update();
        model.Stale = false;
    }

    /// <summary>Op 0x352 under the Cubism 3 rule (<c>gfx_live2d_slot_set_fade_override@0x4ef9a0</c>,
    /// <c>age_live2d_model_set_fade_in@0x4a9240</c>, <c>…set_fade_out@0x4a92a0</c>): milliseconds not negative become
    /// seconds in the fade-in (<paramref name="which"/> 0) or fade-out override. A slot with no model is left alone,
    /// as native's manager checks the slot.</summary>
    public void SetLive2DCubism3FadeOverride(int slot, long which, int milliseconds)
    {
        if (milliseconds < 0 || _live2DSlots[slot]?.Cubism3 is not { } model) return;
        float seconds = milliseconds / 1000f;
        if (which == 0)
        {
            model.FadeIn = seconds;
            if (model.PlaybackA is { } a) a.FadeInTime = seconds;
            if (model.PlaybackB is { } b) b.FadeInTime = seconds;
        }
        else
        {
            model.FadeOut = seconds;
            if (model.PlaybackA is { } a) a.FadeOutTime = seconds;
            if (model.PlaybackB is { } b) b.FadeOutTime = seconds;
        }
    }

    /// <summary>Op 0x34f under the Cubism 3 rule (<c>gfx_live2d_slot_set_color@0x4ef750</c>,
    /// <c>age_live2d_model_set_color@0x4a9150</c>): the model colour from the colour's red, green and blue bytes over
    /// 255. A slot with no model is left alone.</summary>
    public void SetLive2DCubism3Color(int slot, int color)
    {
        if (_live2DSlots[slot]?.Cubism3 is not { } model) return;
        model.ModelColor = new Vector3((color >> 16 & 0xff) / 255f, (color >> 8 & 0xff) / 255f, (color & 0xff) / 255f);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x351 under the Cubism 3 rule (<c>gfx_live2d_slot_set_part_opacity@0x4ef6b0</c>): the own opacity of
    /// the model's part of that id; an unknown id or a slot with no model does nothing.</summary>
    public void SetLive2DCubism3PartOpacity(int slot, string partId, float opacity)
    {
        if (_live2DSlots[slot]?.Cubism3 is not { Pose: { } pose } model) return;
        pose.SetPartOpacity(partId, opacity);
        model.Stale = true;
        MarkRetainedMutation();
    }

    // A Cubism 3 record in its turn of the walk (gfx_live2d_record_draw@0x4ea4a0,
    // age_live2d_manager_draw_slot@0x4a7d00): the record's matrix while a transform op has set it, else the identity;
    // the model marked drawn; the projection from the matrix's scales and translation and the screen's size; the meshes
    // lowered.
    private void SnapshotLive2DCubism3(long handle, GfxModel record, Live2DCubism3Model model, long nowMs,
                                       List<RenderObject> list)
    {
        bool tweening = record.Tweening;
        Matrix4x4 recordMatrix = record.ComposeWorldMatrix(nowMs);
        if (model.Pose is not { } pose) return;
        Matrix4x4 m = record.TransformSet ? recordMatrix : Matrix4x4.Identity;
        StepLive2DCubism3(model, nowMs);
        if (model.Stale)
        {
            pose.Update();
            model.Stale = false;
        }
        (int width, int height) = Live2DScreen;
        float[] matrix = Moc3Projection.Build(pose.Model, ref model.ModelScale, m.M11, m.M22, m.M41, m.M42, width,
                                              height);
        Live2DSlot slot = _live2DSlots[record.MeshSlot]!;
        Live2DMeshMask?[]? masks = Live2DCubism3Masks(record.MeshSlot, slot, model, pose, matrix, width, height);
        var state = new Live2DRenderState(LowerLive2DCubism3Meshes(slot, model, pose, matrix, width, height, masks));
        list.Add(new RenderObject(handle, 0, -1, 0, 0, 0, 0, 0, 0, default, default, 255, 0xffffff, 0,
                                  BlendKind.Opaque, false, TimeVarying: tweening || !model.Queue.IsFinished,
                                  Live2D: state));
    }

    // The draw marks the model drawn (age_live2d_model_draw@0x4a89b0, +0x11c), and its first draw shows the pose the
    // load left. From then on the slot steps at its draws by the frame clock's time since its last step, at most once
    // for a clock value and never back (cubism3 design §3.6), where native's thread steps it about every 16 ms.
    private static void StepLive2DCubism3(Live2DCubism3Model model, long nowMs)
    {
        if (!model.Drawn)
        {
            model.Drawn = true;
            model.LastStepMs = nowMs;
            return;
        }
        if (nowMs <= model.LastStepMs) return;
        float step = (nowMs - model.LastStepMs) / 1000f;
        model.LastStepMs = nowMs;
        UpdateLive2DCubism3(model, step);
    }

    // Each visible mesh in render order (cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0, …draw_mesh@0x55df30): its
    // triangles in screen pixels through the projection, with no half-pixel shift (Direct3D 11's pixel centres are the
    // renderers'); a mesh whose opacity is not above 0 skipped; the triangles native's rasterizer culls dropped when
    // the mesh is not double-sided (cull back, counter-clockwise front: a clockwise triangle on the y-down screen); the
    // vertices the model colour, opaque; the opacity kept as a float for the item; the normal blend as Alpha, additive
    // as Additive, multiply (no labyrinth mesh) as Alpha; the texture wrapped, as native's sampler does; a masked
    // mesh's mask.
    private Live2DMeshRenderState[] LowerLive2DCubism3Meshes(Live2DSlot slot, Live2DCubism3Model model, Moc3Pose pose,
                                                             float[] matrix, int width, int height,
                                                             Live2DMeshMask?[]? masks)
    {
        Moc3Model m = pose.Model;
        IReadOnlyList<Moc3MeshDraw> draws = pose.Draws;
        var meshes = new List<Live2DMeshRenderState>(draws.Count);
        Vector3 color = model.ModelColor;
        uint argb = 0xffu << 24 | Channel(color.X) << 16 | Channel(color.Y) << 8 | Channel(color.Z);
        foreach (Moc3MeshDraw draw in draws)
        {
            if (!(draw.Opacity > 0f)) continue;
            int mesh = draw.Mesh, uvBegin = m.MeshUvBegins[mesh], indexBegin = m.MeshIndexBegins[mesh];
            bool culls = (draw.Flags & Moc3MeshFlags.DoubleSided) == 0;
            List<FramePolygonVertex> vertices = _live2DVertices;
            vertices.Clear();
            for (int i = indexBegin, end = indexBegin + m.MeshIndexCounts[mesh]; i + 2 < end; i += 3)
            {
                FramePolygonVertex a = Vertex(m.Indices[i]), b = Vertex(m.Indices[i + 1]), c = Vertex(m.Indices[i + 2]);
                if (culls && (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X) > 0) continue;
                vertices.Add(a);
                vertices.Add(b);
                vertices.Add(c);
            }
            FramePolygonBlend blend = (draw.Flags & Moc3MeshFlags.Additive) != 0
                ? FramePolygonBlend.Additive : FramePolygonBlend.Alpha;
            int number = draw.Texture;
            long texture = (uint)number < Live2DTextureCount ? slot.Textures[number] : -1;
            var geometry = new FramePolygonGeometry(vertices.ToArray(), blend)
            {
                Addressing = FramePolygonAddressing.Wrap,
            };
            meshes.Add(new Live2DMeshRenderState(geometry, texture, draw.Opacity, masks?[mesh]));

            FramePolygonVertex Vertex(int index)
            {
                (float x, float y) = Moc3Projection.ToScreen(matrix, draw.Points[2 * index], draw.Points[2 * index + 1],
                                                             width, height);
                return new FramePolygonVertex(x, y, argb, m.Uvs[uvBegin + 2 * index], m.Uvs[uvBegin + 2 * index + 1]);
            }
        }
        return meshes.ToArray();

        static uint Channel(float value) => (uint)Math.Clamp((int)MathF.Round(value * 255f), 0, 255);
    }

    // The mask groups (cubism_CubismClippingManager_D3D11_initialize@0x55ecf0): in the model's mesh order each masked
    // mesh joins the first group with as many masks, each of them among its own, or makes one with its masks.
    internal static (int[][] Groups, int[] MeshGroups) Live2DCubism3MaskGroups(Moc3Model m)
    {
        var groups = new List<int[]>();
        var meshGroups = new int[m.MeshCount];
        for (int mesh = 0; mesh < m.MeshCount; mesh++)
        {
            meshGroups[mesh] = -1;
            int count = m.MeshMaskCounts[mesh];
            if (count < 1) continue;
            int[] masks = m.Masks.AsSpan(m.MeshMaskBegins[mesh], count).ToArray();
            int found = groups.FindIndex(group => group.Length == count && group.All(mask => masks.Contains(mask)));
            if (found < 0)
            {
                found = groups.Count;
                groups.Add(masks);
            }
            meshGroups[mesh] = found;
        }
        return (groups.ToArray(), meshGroups);
    }

    // Each masked mesh's mask for this draw, or null for a model with none
    // (cubism_CubismClippingManager_D3D11_setup_clipping_context@0x5601a0; docs/engine-re.md, "4.85Q's Live2D"). A
    // group's bounds are its masked meshes' points, grown by 5% of their width and height on each side; the layout
    // (…setup_layout@0x5608f0) gives it a channel and a rectangle of the texture; its mask meshes that are enabled are
    // drawn there, through the bounds onto the rectangle, with the texture's rows running down from the rectangle's top
    // as native's render target's do; and a masked mesh looks its mask up as native's masked shader does, the
    // rectangle's origin plus the bounds mapped onto it with y negated, wrapped once into 0 to 1.
    private Live2DMeshMask?[]? Live2DCubism3Masks(int slotIndex, Live2DSlot slot, Live2DCubism3Model model,
                                                   Moc3Pose pose, float[] matrix, int width, int height)
    {
        Moc3Model m = pose.Model;
        model.MaskGroups ??= Live2DCubism3MaskGroups(m);
        (int[][] groups, int[] meshGroups) = model.MaskGroups.Value;
        if (groups.Length == 0) return null;

        // The bounds, in canvas units: minimum x and y, width and height; NaN for a group with no points.
        var bounds = new (float X, float Y, float W, float H)[groups.Length];
        int used = 0;
        for (int g = 0; g < groups.Length; g++)
        {
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int mesh = 0; mesh < m.MeshCount; mesh++)
            {
                if (meshGroups[mesh] != g) continue;
                float[] points = pose.MeshPoints(mesh);
                for (int i = 0; i + 1 < points.Length; i += 2)
                {
                    float x = points[i], y = points[i + 1];
                    minX = minX <= x ? minX : x;
                    maxX = x <= maxX ? maxX : x;
                    minY = minY <= y ? minY : y;
                    maxY = y <= maxY ? maxY : y;
                }
            }
            if (minX == float.MaxValue)
            {
                bounds[g] = (float.NaN, float.NaN, float.NaN, float.NaN);
                continue;
            }
            used++;
            float w = maxX - minX, h = maxY - minY;
            float dx = w * 0.05f, dy = h * 0.05f;               // cubism_csmRectF_expand@0x575b30
            bounds[g] = (minX - dx, minY - dy, dx + dx + w, dy + dy + h);
        }

        // The layout of the groups with points, in order: channel c holds used / 4 of them, one more while c is below
        // used % 4; one fills it, two take its halves, three or four its quarters, five to nine its ninths, and more
        // each fill channel 0.
        var layout = new (int Channel, float X, float Y, float W, float H)[groups.Length];
        for (int g = 0; g < groups.Length; g++) layout[g] = (0, 0f, 0f, 1f, 1f);
        int next = 0;
        for (int c = 0; c < 4 && used > 0; c++)
        {
            int count = used / 4 + (c < used % 4 ? 1 : 0);
            for (int j = 0; j < count; j++, next++)
            {
                while (float.IsNaN(bounds[next].X)) next++;
                layout[next] = count switch
                {
                    1 => (c, 0f, 0f, 1f, 1f),
                    2 => (c, (j & 1) * 0.5f, 0f, 0.5f, 1f),
                    < 5 => (c, (j & 1) * 0.5f, (j >> 1) * 0.5f, 0.5f, 0.5f),
                    < 10 => (c, j % 3 / 3f, j / 3 / 3f, BitConverter.UInt32BitsToSingle(0x3eaaaaab),
                             BitConverter.UInt32BitsToSingle(0x3eaaaaab)),
                    _ => (0, 0f, 0f, 1f, 1f),
                };
            }
        }

        // The frame's pixels back to canvas units, through the projection.
        var toScreen = new Affine2D(matrix[0] * width * 0.5, -matrix[1] * height * 0.5,
                                    matrix[4] * width * 0.5, -matrix[5] * height * 0.5,
                                    (matrix[12] + 1.0) * width * 0.5, (1.0 - matrix[13]) * height * 0.5);
        if (!toScreen.TryInverse(out Affine2D fromScreen)) return null;

        const int size = Live2DMaskChannel.Size;
        var channelGroups = new List<Live2DMaskGroupDraw>[4];
        var lookups = new Affine2D[groups.Length];
        for (int g = 0; g < groups.Length; g++)
        {
            (float rx, float ry, float rw, float rh) = bounds[g];
            if (float.IsNaN(rx)) continue;
            (int c, float lx, float ly, float lw, float lh) = layout[g];
            float sx = lw / rw, sy = lh / rh;
            var meshes = new List<(FramePolygonGeometry, long)>();
            foreach (int mask in groups[g])
            {
                if (!pose.MeshEnabled[mask]) continue;
                float[] points = pose.MeshPoints(mask);
                bool culls = (m.MeshFlags[mask] & Moc3MeshFlags.DoubleSided) == 0;
                int uvBegin = m.MeshUvBegins[mask], indexBegin = m.MeshIndexBegins[mask];
                var vertices = new List<FramePolygonVertex>(m.MeshIndexCounts[mask]);
                for (int i = indexBegin, end = indexBegin + m.MeshIndexCounts[mask]; i + 2 < end; i += 3)
                {
                    FramePolygonVertex a = Texel(m.Indices[i]), b = Texel(m.Indices[i + 1]),
                                       d = Texel(m.Indices[i + 2]);
                    if (culls && (b.X - a.X) * (d.Y - a.Y) - (b.Y - a.Y) * (d.X - a.X) > 0) continue;
                    vertices.Add(a);
                    vertices.Add(b);
                    vertices.Add(d);
                }
                int number = m.MeshTextures[mask];
                long texture = (uint)number < Live2DTextureCount ? slot.Textures[number] : -1;
                meshes.Add((new FramePolygonGeometry(vertices.ToArray(), FramePolygonBlend.Alpha)
                {
                    Addressing = FramePolygonAddressing.Wrap,
                }, texture));

                FramePolygonVertex Texel(int index)
                    => new((lx + sx * (points[2 * index] - rx)) * size,
                           (1f - (ly + sy * (points[2 * index + 1] - ry))) * size,
                           0xff000000u, m.Uvs[uvBegin + 2 * index], m.Uvs[uvBegin + 2 * index + 1]);
            }
            // The texel centres inside the rectangle, as the setup shader's step tests keep them.
            int left = Math.Clamp((int)Math.Ceiling(lx * size - 0.5), 0, size);
            int right = Math.Clamp((int)Math.Floor((lx + lw) * size - 0.5) + 1, 0, size);
            int top = Math.Clamp((int)Math.Ceiling((1.0 - ly - lh) * size - 0.5), 0, size);
            int bottom = Math.Clamp((int)Math.Floor((1.0 - ly) * size - 0.5) + 1, 0, size);
            (channelGroups[c] ??= new()).Add(new Live2DMaskGroupDraw(left, top, right, bottom, meshes.ToArray()));
            // The lookup: (lx + sx (x - rx), ly - sy (y - ry)), wrapped into 0 to 1 by adding 1 where the rectangle's
            // lookups fall below 0 (a rectangle at the bottom, y 0).
            double wrap = ly - lh * 0.5 < 0 ? 1.0 : 0.0;
            lookups[g] = fromScreen.Then(new Affine2D(sx, 0, 0, -sy, lx - (double)sx * rx,
                                                      ly + (double)sy * ry + wrap));
        }

        var channels = new Live2DMaskChannel?[4];
        for (int c = 0; c < 4; c++)
            if (channelGroups[c] is { } draws) channels[c] = new Live2DMaskChannel(slotIndex * 4L + c, draws.ToArray());
        var result = new Live2DMeshMask?[m.MeshCount];
        for (int mesh = 0; mesh < m.MeshCount; mesh++)
        {
            int g = meshGroups[mesh];
            if (g < 0 || channels[layout[g].Channel] is not { } channel || float.IsNaN(bounds[g].X)) continue;
            bool inverted = (m.MeshFlags[mesh] & Moc3MeshFlags.InvertedMask) != 0;
            result[mesh] = new Live2DMeshMask(channel, lookups[g], inverted);
        }
        return result;
    }
}
