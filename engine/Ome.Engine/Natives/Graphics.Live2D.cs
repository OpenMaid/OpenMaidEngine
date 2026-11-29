using System.Globalization;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

// AGE 4.60B's Live2D loads (ops 0x341, 0x345 and 0x34e; docs/engine-re.md, "4.60B's Live2D"). Each finds its catalog
// record and keeps its resource id in the slot (GfxState.Live2D.cs); the port reads no model yet, so a load fails only
// for a record that is missing or of another kind, where native's read or parse fails.
public sealed partial class Graphics
{
    /// <summary>Op 0x341 (gfx_live2d_slot_load_model@0x4a1860): the slot releases what it held, then loads the
    /// <c>.MOC</c>. False, the slot left empty, when the record does not load; <paramref name="name"/> names it for
    /// native's error.</summary>
    public bool LoadLive2DModel(int slot, long resourceId, out string name)
    {
        State.ReleaseLive2DSlot(slot);
        if (!FindLive2DFile(resourceId, ".MOC", out name)) return false;
        State.LoadLive2DModel(slot, resourceId);
        _timeline?.Event("live2d-model-load", new() { ["slot"] = slot, ["resource"] = resourceId, ["name"] = name });
        return true;
    }

    /// <summary>Op 0x345 (gfx_live2d_slot_load_texture@0x4a1970): the model's texture <paramref name="number"/>. False
    /// when the record does not load or the slot holds no model.</summary>
    public bool LoadLive2DTexture(int slot, int number, long resourceId, out string name)
        => FindLive2DFile(resourceId, ".PNG", out name) && State.LoadLive2DTexture(slot, number, resourceId);

    /// <summary>Op 0x34e (gfx_live2d_slot_load_motion@0x4a19f0): motion A (<paramref name="which"/> 0) or B. False when
    /// the record does not load or the slot holds no model.</summary>
    public bool LoadLive2DMotion(int slot, long resourceId, long which, bool loop, out string name)
        => FindLive2DFile(resourceId, ".MTN", out name) && State.LoadLive2DMotion(slot, resourceId, which, loop);

    private bool FindLive2DFile(long resourceId, string extension, out string name)
    {
        name = resourceId.ToString(CultureInfo.InvariantCulture);
        if (_res == null) return true;
        name = _res.RecordName(resourceId) ?? name;
        AssetEntry? entry = _res.ResolveLive2DFile(resourceId, extension);
        if (entry == null) return false;
        name = entry.Name;
        return true;
    }
}
