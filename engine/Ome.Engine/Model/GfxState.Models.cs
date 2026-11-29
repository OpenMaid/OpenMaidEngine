using System.Numerics;

namespace Ome.Engine.Model;

// AGE 4.43B's models (ops 0x330 to 0x33e): a third map beside the retained objects' and the polygons', keyed by the
// same handles (manager +0x43c), each record a mesh slot of op 0x329 with a colour, a blend mode and world matrices
// (docs/engine-re.md, "The models"). The port keeps what the ops 魔導巧殻's scripts run write; it does not draw them
// (docs/backlog.md, "The models are not drawn (AGE 4.43B)").
public sealed partial class GfxState
{
    /// <summary>A model record (native's 143 dwords; gfx_model_record_init@0x48cd50 gives the defaults). AGE 4.60B's
    /// Live2D map holds the same records (GfxState.Live2D.cs).</summary>
    public sealed class GfxModel
    {
        /// <summary>Flags bit 0: op 0x330 has given the model a mesh slot, or op 0x344 a Live2D slot.</summary>
        public bool Made;
        /// <summary>The mesh slot op 0x329 loaded, or in the Live2D map op 0x341's Live2D slot (+0x4).</summary>
        public int MeshSlot;
        /// <summary>Flags bit 1: a timed transform runs (AGE 4.60B's op 0x34d).</summary>
        public bool Tweening;
        /// <summary>The timed transforms' start (+0x18), 0 until the frame walk first steps them.</summary>
        public long TweenStartMs;
        /// <summary>The timed translation's delay (+0x28) and duration (+0x3c), in milliseconds.</summary>
        public long TranslationDelayMs, TranslationDurationMs;
        /// <summary>The timed translation's target (+0x190).</summary>
        public Matrix4x4 TranslationTarget = Matrix4x4.Identity;
        /// <summary>The pivot (+0x8 to +0x10), op 0x33b's three floats (AGE 4.60B's op 0x34a): the world matrix scales
        /// and turns the model about it (<see cref="ComposeWorldMatrix"/>).</summary>
        public Vector3 Pivot;
        /// <summary>Op 0x332's blend mode (+0x14).</summary>
        public long BlendMode;
        /// <summary>Op 0x332's colour, 0xAARRGGBB (+0x44); opaque white until set.</summary>
        public uint Argb = 0xffffffff;
        /// <summary>+0x4c: a transform op has run since op 0x334 reset them.</summary>
        public bool TransformSet;
        /// <summary>Op 0x335's scaling (+0x50).</summary>
        public Matrix4x4 Scale = Matrix4x4.Identity;
        /// <summary>Op 0x337's translation (+0x150).</summary>
        public Matrix4x4 Translation = Matrix4x4.Identity;
        /// <summary>The product of op 0x33e's rotations, each multiplied on the right (+0x1fc).</summary>
        public Matrix4x4 AxisRotation = Matrix4x4.Identity;

        public GfxModel Clone() => (GfxModel)MemberwiseClone();

        /// <summary>
        /// gfx_model_compose_world_matrix (AGE 4.60B's 0x4a07f0, read 2026-11-29): steps the timed translation on the
        /// clock at <paramref name="nowMs"/> and returns the world matrix, <c>T(-pivot)</c> times the axis rotations,
        /// the scaling, the translation and <c>T(pivot)</c>, in that order. Native also steps a timed colour, scale and
        /// rotation and multiplies op 0x336's rotation after the scaling; no op the port runs writes them, so they are
        /// the identity here.
        /// </summary>
        /// <remarks>The start takes the clock at the first compose after the op, when it is 0. Before the delay ends
        /// the translation holds; during the duration it is <c>(elapsed × target + remaining × current) × (1 /
        /// duration)</c>, element by element in floats with integer milliseconds, as native's x87 at single precision
        /// rounds each step; at or past the end the target becomes the translation and the channel clears
        /// (<see cref="CompleteTimedTranslation"/>). A record with no channel left stops tweening. The force-complete
        /// request ends the channel through <see cref="CompleteTimedTranslation"/>, as native's <c>+0xb5b0</c> does at
        /// the next compose.</remarks>
        public Matrix4x4 ComposeWorldMatrix(long nowMs)
        {
            Matrix4x4 translation = Translation;
            if (Tweening)
            {
                if (TweenStartMs == 0) TweenStartMs = unchecked((uint)nowMs);
                bool running = false;
                int duration = unchecked((int)TranslationDurationMs);
                if (duration > 0)
                {
                    uint now = unchecked((uint)nowMs), start = unchecked((uint)TweenStartMs);
                    uint delay = unchecked((uint)TranslationDelayMs);
                    if (now < unchecked(start + delay + (uint)duration))
                    {
                        if (unchecked(start + delay) < now)
                        {
                            float elapsed = unchecked((int)(now - delay - start));
                            float remaining = unchecked((int)(start + delay + (uint)duration - now));
                            translation = Blend(Translation, TranslationTarget, elapsed, remaining, 1f / duration);
                        }
                        running = true;
                    }
                    else
                    {
                        CompleteTimedTranslation();
                        translation = Translation;
                    }
                }
                if (!running)
                {
                    Tweening = false;
                    TweenStartMs = 0;
                }
            }
            return Matrix4x4.CreateTranslation(-Pivot) * AxisRotation * Scale * translation *
                   Matrix4x4.CreateTranslation(Pivot);
        }

        /// <summary>Whether the timed translation runs at <paramref name="nowMs"/>: what native's compose reports in
        /// the manager's animation word (<c>+0xb5b4</c>), which the presentation waits poll. A channel whose start is
        /// not taken yet runs.</summary>
        public bool TimedTranslationRunning(long nowMs)
        {
            int duration = unchecked((int)TranslationDurationMs);
            if (!Tweening || duration <= 0) return false;
            if (TweenStartMs == 0) return true;
            uint start = unchecked((uint)TweenStartMs), delay = unchecked((uint)TranslationDelayMs);
            return unchecked((uint)nowMs) < unchecked(start + delay + (uint)duration);
        }

        /// <summary>The timed translation's end, as the compose takes it at or past the end and under the
        /// force-complete request: the target becomes the translation, the target goes back to the identity, and the
        /// delay and duration to 0; with no channel left the record stops tweening. False when none ran.</summary>
        public bool CompleteTimedTranslation()
        {
            if (!Tweening || unchecked((int)TranslationDurationMs) <= 0) return false;
            Translation = TranslationTarget;
            TranslationTarget = Matrix4x4.Identity;
            TranslationDelayMs = TranslationDurationMs = 0;
            Tweening = false;
            TweenStartMs = 0;
            return true;
        }

        // Native blends all sixteen elements, the identity's included, so a 1 can come out a float step off it.
        private static Matrix4x4 Blend(Matrix4x4 current, Matrix4x4 target, float elapsed, float remaining,
                                       float inverse)
        {
            float At(float c, float t) => (elapsed * t + remaining * c) * inverse;
            return new Matrix4x4(
                At(current.M11, target.M11), At(current.M12, target.M12), At(current.M13, target.M13),
                At(current.M14, target.M14),
                At(current.M21, target.M21), At(current.M22, target.M22), At(current.M23, target.M23),
                At(current.M24, target.M24),
                At(current.M31, target.M31), At(current.M32, target.M32), At(current.M33, target.M33),
                At(current.M34, target.M34),
                At(current.M41, target.M41), At(current.M42, target.M42), At(current.M43, target.M43),
                At(current.M44, target.M44));
        }
    }

    /// <summary>The model record of a handle, or null.</summary>
    public GfxModel? TryGetModel(long handle) => _scene.Models.GetValueOrDefault(handle);

    /// <summary>How many model records the scene holds.</summary>
    public int ModelCount => _scene.Models.Count;

    // gfx_model_get_or_create@0x499b70: every model op makes the handle's record when it has none.
    private GfxModel GetOrCreateModel(long handle)
    {
        if (_scene.Models.TryGetValue(handle, out GfxModel? model)) return model;
        model = new GfxModel();
        _scene.Models[handle] = model;
        return model;
    }

    /// <summary>Op 0x330 (gfx_model_set_mesh@0x49cfa0): the model draws the mesh in <paramref name="meshSlot"/>, which
    /// native does not check; the frame walk traces an error for a slot holding no mesh.</summary>
    public void SetModelMesh(long handle, int meshSlot)
    {
        GfxModel model = GetOrCreateModel(handle);
        model.Made = true;
        model.MeshSlot = meshSlot;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x332 (gfx_model_set_color@0x49cff0 and its handler): the blend mode and the colour. An alpha of
    /// 0x100 or more is 0xff; a negative alpha or RGB takes the retained object's colour (+0x60,
    /// gfx_object_get_color@0x49c8f0), opaque white for a handle with no object, which the read does not create.
    /// </summary>
    public void SetModelColor(long handle, long blendMode, long alpha, long rgb)
    {
        long objectArgb = _scene.Objects.TryGetValue(handle, out GfxObject? o) ? o.Color & 0xffffffff : 0xffffffff;
        long resolvedAlpha = alpha >= 0x100 ? 0xff : alpha < 0 ? objectArgb >> 24 : alpha;
        long resolvedRgb = rgb < 0 ? objectArgb : rgb;
        GfxModel model = GetOrCreateModel(handle);
        model.BlendMode = blendMode;
        model.Argb = (uint)PackColor(resolvedAlpha, resolvedRgb & 0xffffff);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x334 (gfx_model_reset_transform@0x49d130): every matrix back to the identity, and the transform
    /// flag cleared.</summary>
    public void ResetModelTransform(long handle)
    {
        GfxModel model = GetOrCreateModel(handle);
        model.TransformSet = false;
        model.Scale = model.Translation = model.AxisRotation = Matrix4x4.Identity;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x335 (gfx_model_set_scale@0x49d310): D3DXMatrixScaling of the three factors, which the handler has
    /// divided by 100.</summary>
    public void SetModelScale(long handle, float x, float y, float z)
    {
        GfxModel model = GetOrCreateModel(handle);
        model.TransformSet = true;
        model.Scale = Matrix4x4.CreateScale(x, y, z);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x337 (gfx_model_set_translation@0x49d470): D3DXMatrixTranslation.</summary>
    public void SetModelTranslation(long handle, float x, float y, float z)
    {
        GfxModel model = GetOrCreateModel(handle);
        model.TransformSet = true;
        model.Translation = Matrix4x4.CreateTranslation(x, y, z);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x33b (gfx_model_set_vector_8@0x49d0f0): the pivot's three floats, as given.</summary>
    public void SetModelPivot(long handle, float x, float y, float z)
    {
        GetOrCreateModel(handle).Pivot = new Vector3(x, y, z);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x33e (gfx_model_rotate_axis@0x49d960): the rotation so far times D3DXMatrixRotationAxis(the axis,
    /// degrees × π / 180), so rotations add up until op 0x334. D3DX normalizes the axis; a zero axis stays zero.
    /// </summary>
    public void RotateModelAxis(long handle, float axisX, float axisY, float axisZ, float degrees)
    {
        var axis = new Vector3(axisX, axisY, axisZ);
        float length = axis.Length();
        if (length > 0) axis /= length;
        // The handler's x87 sum: degrees × π (as a float, 0x61d818) / 180, rounded once to a float.
        Matrix4x4 rotation = Matrix4x4.CreateFromAxisAngle(axis, (float)(degrees * (double)MathF.PI / 180.0));
        GfxModel model = GetOrCreateModel(handle);
        model.TransformSet = true;
        model.AxisRotation *= rotation;
        MarkRetainedMutation();
    }
}
