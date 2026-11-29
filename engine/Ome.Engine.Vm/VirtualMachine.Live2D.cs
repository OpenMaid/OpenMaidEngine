using Ome.Engine.Model;

namespace Ome.Engine.Vm;

// AGE 4.60B's Live2D ops (docs/engine-re.md, "4.60B's Live2D"): the slots' loads through the graphics native
// (Graphics.Live2D.cs) and the Live2D map's records (GfxState.Live2D.cs). Each handler reads its operands as native does
// and calls the worker once. The slots are indexed unchecked, as native indexes the manager's +0xda04; the port halts
// where native would read another field as a wrapper.
public sealed partial class VirtualMachine
{
    private StepResult? Live2DSlotRefused(Instruction ins, long slot)
        => IndexRefused(ins, "Live2D slot", slot, GfxState.Live2DSlotCount, IndexTest.Unchecked);

    // A slot that holds no model, where native calls the null wrapper's method.
    private StepResult EmptyLive2DSlot(Instruction ins, long slot)
    {
        HaltReason ??= $"live2d-slot-empty: {At(ins)}: Live2D slot {slot} holds no model, where AGE calls through a null "
                       + "wrapper";
        return StepResult.Halt;
    }

    // 0x341 (file)(slot): load a .MOC into a slot (op_0x341_load_live2d_model@0x427ba0). A file that does not load
    // throws 「L2Dモデルファイル %s の読み込みに失敗しました」 with flags 0x10007.
    private StepResult OpLoadLive2DModel(Instruction ins, int pc)
    {
        var a = ins.Args;
        long file = Read(a[0]);
        long slot = Read(a[1]);
        if (Live2DSlotRefused(ins, slot) is { } refused) return refused;
        if (!_graphics.LoadLive2DModel((int)slot, file, out string name))
            return StepResult.Jump(RaiseInstructionScriptError(
                AgeBoxMessage.Keyed(AgeBoxText.Live2DModelLoadFailed, name), pc));
        return StepResult.Next;
    }

    // 0x342 (slot): release a slot's model (op_0x342_release_live2d_model@0x427c70)
    private StepResult OpReleaseLive2DModel(Instruction ins, int pc)
    {
        long slot = Read(ins.Args[0]);
        if (Live2DSlotRefused(ins, slot) is { } refused) return refused;
        Gfx.ReleaseLive2DSlot((int)slot);
        return StepResult.Next;
    }

    // 0x344 (handle)(slot): the handle's Live2D record draws the slot's model (op_0x344_attach_live2d_model@0x427cb0);
    // the slot is kept as given.
    private StepResult OpAttachLive2DModel(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[1]);
        Gfx.SetLive2DModelSlot(Read(a[0]), unchecked((int)slot));
        return StepResult.Next;
    }

    // 0x345 (file)(slot)(number): load a .PNG as the model's texture of that number
    // (op_0x345_load_live2d_texture@0x427cf0). A file that does not load, or a slot with no model, throws
    // 「L2Dテクスチャファイル %s の読み込みに失敗しました」 with flags 0x10007. The number indexes the wrapper's ten
    // textures unchecked.
    private StepResult OpLoadLive2DTexture(Instruction ins, int pc)
    {
        var a = ins.Args;
        long file = Read(a[0]);
        long number = Read(a[2]);
        long slot = Read(a[1]);
        if (Live2DSlotRefused(ins, slot) is { } refused) return refused;
        if (IndexRefused(ins, "Live2D texture", number, GfxState.Live2DTextureCount, IndexTest.Unchecked) is { } bad)
            return bad;
        if (!_graphics.LoadLive2DTexture((int)slot, (int)number, file, out string name))
            return StepResult.Jump(RaiseInstructionScriptError(
                AgeBoxMessage.Keyed(AgeBoxText.Live2DTextureLoadFailed, name), pc));
        return StepResult.Next;
    }

    // 0x349 (handle)(x)(y)(z): the Live2D record's translation (op_0x349_set_live2d_object_translation@0x427f30)
    private StepResult OpSetLive2DTranslation(Instruction ins, int pc)
    {
        var a = ins.Args;
        float x = ReadFloat(a[1]), y = ReadFloat(a[2]), z = ReadFloat(a[3]);
        Gfx.SetLive2DModelTranslation(Read(a[0]), x, y, z);
        return StepResult.Next;
    }

    // 0x34d (handle)(delay)(duration)(x)(y)(z): a timed translation of a Live2D record that has a slot
    // (op_0x34d_start_live2d_object_translation_tween@0x428170)
    private StepResult OpStartLive2DTranslationTween(Instruction ins, int pc)
    {
        var a = ins.Args;
        float x = ReadFloat(a[3]), y = ReadFloat(a[4]), z = ReadFloat(a[5]);
        long duration = Read(a[2]), delay = Read(a[1]);
        Gfx.StartLive2DModelTranslationTween(Read(a[0]), delay, duration, x, y, z);
        return StepResult.Next;
    }

    // 0x34e (file)(which)(slot)(loop): load a .MTN as motion A (which 0, which loops when the loop operand is above 0,
    // age_live2d_model_set_loop@0x4784d0) or B, and start it (op_0x34e_load_live2d_motion@0x428200, which passes
    // operand 2 to gfx_live2d_slot_load_motion@0x4a19f0 as which and operand 3 as the slot). A file that does not load
    // throws 「L2Dモーションファイル %s の読み込みに失敗しました」 with flags 0x10007; so does a slot with no model, where
    // native faults on the null wrapper.
    private StepResult OpLoadLive2DMotion(Instruction ins, int pc)
    {
        var a = ins.Args;
        long file = Read(a[0]);
        long loop = Read(a[3]), slot = Read(a[2]), which = Read(a[1]);
        if (Live2DSlotRefused(ins, slot) is { } refused) return refused;
        if (!_graphics.LoadLive2DMotion((int)slot, file, which, unchecked((int)loop) > 0, out string name))
            return StepResult.Jump(RaiseInstructionScriptError(
                AgeBoxMessage.Keyed(AgeBoxText.Live2DMotionLoadFailed, name), pc));
        return StepResult.Next;
    }

    // 0x352 (slot)(which)(milliseconds): the fade-in (which 0) or fade-out of the next motion op 0x34e loads into the
    // slot (op_0x352_set_live2d_fade_override@0x4283b0)
    private StepResult OpSetLive2DFadeOverride(Instruction ins, int pc)
    {
        var a = ins.Args;
        long milliseconds = Read(a[2]), which = Read(a[1]), slot = Read(a[0]);
        if (Live2DSlotRefused(ins, slot) is { } refused) return refused;
        if (!Gfx.SetLive2DFadeOverride((int)slot, which, unchecked((int)milliseconds))) return EmptyLive2DSlot(ins, slot);
        return StepResult.Next;
    }
}
