using System.Numerics;

namespace Ome.Engine.Model;

// AGE 4.60B's Live2D models (ops 0x341 to 0x352; docs/engine-re.md, "4.60B's Live2D"): ten slots of loaded models, and
// a fourth map beside the retained objects', the polygons' and 4.43B's models', keyed by the same handles (manager
// +0x448, head +0x44c), whose records are 4.43B's model records with a Live2D slot in place of a mesh slot. The port
// keeps what the ops write; it does not draw the models yet (docs/backlog.md, the amayui item).
public sealed partial class GfxState
{
    /// <summary>The graphics manager's Live2D slots (<c>+0xda04</c>, ten).</summary>
    public const int Live2DSlotCount = 10;

    /// <summary>The textures a Live2D model holds (the wrapper's <c>+0x24</c>, ten).</summary>
    public const int Live2DTextureCount = 10;

    /// <summary>A Live2D slot: AGE's wrapper of 0x4c bytes (age_live2d_model_ctor@0x478270) around the model it
    /// loaded. The port keeps the files' resource ids.</summary>
    public sealed class Live2DSlot
    {
        /// <summary>Op 0x341's <c>.MOC</c>.</summary>
        public long ModelFile;
        /// <summary>Op 0x345's <c>.PNG</c> for each texture number, or -1 (the wrapper's <c>+0x24</c>).</summary>
        public readonly long[] Textures = Enumerable.Repeat(-1L, Live2DTextureCount).ToArray();
        /// <summary>Op 0x34e's motion A, the looping one (<c>+0x4</c>), and motion B, the one-shot (<c>+0x8</c>); -1
        /// for none.</summary>
        public long MotionA = -1, MotionB = -1;
        /// <summary>Motion A's loop flag (<c>+0x14</c>).</summary>
        public bool Loop;
        /// <summary>Whether motion A and motion B play (<c>+0x15</c>, <c>+0x16</c>).</summary>
        public bool MotionAPlaying, MotionBPlaying;
        /// <summary>Op 0x352's fade-in and fade-out for the next motion op 0x34e loads (<c>+0x18</c> and <c>+0x1c</c>,
        /// <c>+0x19</c> and <c>+0x20</c>), in milliseconds; null when none is pending.</summary>
        public int? PendingFadeIn, PendingFadeOut;
        /// <summary>The fade-in and fade-out each motion took from a pending override when it loaded, else null: the
        /// motion's own (its file's <c>$fadein</c> and <c>$fadeout</c>).</summary>
        public int? MotionAFadeIn, MotionAFadeOut, MotionBFadeIn, MotionBFadeOut;
    }

    private readonly Live2DSlot?[] _live2DSlots = new Live2DSlot?[Live2DSlotCount];

    /// <summary>A Live2D slot's model, or null when the slot holds none. Slots outlive op 0x9's reset; a numbered load
    /// and ops 0x342 and 0x343 release them.</summary>
    public Live2DSlot? TryGetLive2DSlot(int slot) => (uint)slot < Live2DSlotCount ? _live2DSlots[slot] : null;

    /// <summary>Op 0x341 (gfx_live2d_slot_load_model@0x4a1860): the slot releases what it held and holds a new model
    /// read from <paramref name="file"/>.</summary>
    public void LoadLive2DModel(int slot, long file)
    {
        _live2DSlots[slot] = new Live2DSlot { ModelFile = file };
        MarkRetainedMutation();
    }

    /// <summary>Op 0x342 (gfx_live2d_slot_release@0x4a1a60): the slot's model goes, if it has one.</summary>
    public void ReleaseLive2DSlot(int slot)
    {
        if (_live2DSlots[slot] is null) return;
        _live2DSlots[slot] = null;
        MarkRetainedMutation();
    }

    /// <summary>Every slot's model goes: op 0x343, and a numbered load (save_data_deserialize_and_begin_restore@0x410160,
    /// under set:CreateObject bit 1).</summary>
    public void ReleaseLive2DSlots()
    {
        for (int slot = 0; slot < Live2DSlotCount; slot++) ReleaseLive2DSlot(slot);
    }

    /// <summary>Op 0x345 (gfx_live2d_slot_load_texture@0x4a1970, age_live2d_model_load_texture@0x478370): the model's
    /// texture <paramref name="number"/>. False when the slot holds no model, which native reports as a failed load.
    /// </summary>
    public bool LoadLive2DTexture(int slot, int number, long file)
    {
        if (_live2DSlots[slot] is not { } model) return false;
        model.Textures[number] = file;
        MarkRetainedMutation();
        return true;
    }

    /// <summary>Op 0x34e (gfx_live2d_slot_load_motion@0x4a19f0, age_live2d_model_load_motion@0x478640): motion A
    /// (<paramref name="which"/> 0, which takes <paramref name="loop"/>) or B (any other) from <paramref name="file"/>.
    /// Each pending fade override goes to the motion and is cleared, and the motion starts. False when the slot holds
    /// no model, which native reports as a failed load.</summary>
    public bool LoadLive2DMotion(int slot, long file, long which, bool loop)
    {
        if (_live2DSlots[slot] is not { } model) return false;
        int? fadeIn = model.PendingFadeIn, fadeOut = model.PendingFadeOut;
        model.PendingFadeIn = model.PendingFadeOut = null;
        if (which == 0)
        {
            model.MotionA = file;
            model.MotionAFadeIn = fadeIn;
            model.MotionAFadeOut = fadeOut;
            model.Loop = loop;
            model.MotionAPlaying = true;
        }
        else
        {
            model.MotionB = file;
            model.MotionBFadeIn = fadeIn;
            model.MotionBFadeOut = fadeOut;
            model.MotionBPlaying = true;
        }
        MarkRetainedMutation();
        return true;
    }

    /// <summary>Op 0x352 (gfx_live2d_slot_set_fade_override@0x4a1ac0): the fade-in (<paramref name="which"/> 0) or
    /// fade-out (any other) of the next motion op 0x34e loads into the slot. False when the slot holds no model, where
    /// native writes through a null wrapper.</summary>
    public bool SetLive2DFadeOverride(int slot, long which, int milliseconds)
    {
        if (_live2DSlots[slot] is not { } model) return false;
        if (which == 0) model.PendingFadeIn = milliseconds;
        else model.PendingFadeOut = milliseconds;
        return true;
    }

    /// <summary>The Live2D record of a handle, or null.</summary>
    public GfxModel? TryGetLive2DModel(long handle) => _scene.Live2DModels.GetValueOrDefault(handle);

    /// <summary>How many Live2D records the scene holds.</summary>
    public int Live2DModelCount => _scene.Live2DModels.Count;

    // gfx_live2d_model_get_or_create@0x4aaca0: every Live2D record op makes the handle's record when it has none.
    private GfxModel GetOrCreateLive2DModel(long handle)
    {
        if (_scene.Live2DModels.TryGetValue(handle, out GfxModel? model)) return model;
        model = new GfxModel();
        _scene.Live2DModels[handle] = model;
        return model;
    }

    /// <summary>Op 0x344 (gfx_model_set_live2d_slot@0x4afbf0): the handle's record draws the model in
    /// <paramref name="slot"/>, which native does not check; the draw skips a slot holding no model.</summary>
    public void SetLive2DModelSlot(long handle, int slot)
    {
        GfxModel model = GetOrCreateLive2DModel(handle);
        model.Made = true;
        model.MeshSlot = slot;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x349 (gfx_model_set_translation@0x4aff80, on the Live2D map): D3DXMatrixTranslation.</summary>
    public void SetLive2DModelTranslation(long handle, float x, float y, float z)
    {
        GfxModel model = GetOrCreateLive2DModel(handle);
        model.TransformSet = true;
        model.Translation = Matrix4x4.CreateTranslation(x, y, z);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x34d (gfx_model_start_translation_tween@0x4b0280): the record is made if it is missing, and only
    /// one with a slot (flags bit 0) starts a timed translation: flags bit 1, its start back to 0, the delay, the
    /// duration and the target translation.</summary>
    public void StartLive2DModelTranslationTween(long handle, long delayMs, long durationMs, float x, float y, float z)
    {
        GfxModel model = GetOrCreateLive2DModel(handle);
        if (!model.Made) return;
        model.Tweening = true;
        model.TweenStartMs = 0;
        model.TranslationDelayMs = delayMs;
        model.TranslationDurationMs = durationMs;
        model.TransformSet = true;
        model.TranslationTarget = Matrix4x4.CreateTranslation(x, y, z);
        MarkRetainedMutation();
    }

    /// <summary>gfx_model_map_clear@0x4a9d10 on the Live2D map: a numbered load (under set:CreateObject bit 1) and
    /// retained_gfx_objects_clear@0x4ab7a0 call it.</summary>
    public void ClearLive2DModels()
    {
        if (_scene.Live2DModels.Count == 0) return;
        _scene.Live2DModels.Clear();
        MarkRetainedMutation();
    }
}
