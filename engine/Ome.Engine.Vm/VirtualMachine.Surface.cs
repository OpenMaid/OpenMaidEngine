using Ome.Engine.Hosting;
using Ome.Engine.Model;

namespace Ome.Engine.Vm;

public sealed partial class VirtualMachine
{
    private StepResult OpSetDisplayBackgroundColor(Instruction ins, int pc)
    {
        var a = ins.Args;
        Gfx.SetDisplayBackgroundColor(Read(a[0]));
        return StepResult.Next;
    }

    // 0x25b (resource id): the display background's picture, native's mode 2 (GfxState.DisplayBackgroundPicture)
    private StepResult OpSetDisplayBackgroundPicture(Instruction ins, int pc)
    {
        Gfx.SetDisplayBackgroundPicture(Read(ins.Args[0]));
        return StepResult.Next;
    }

    // 0x259, and 0xb3 of AGE 3.37C, whose records have no second field to clear
    private StepResult OpScriptEntry(Instruction ins, int pc)
    {
        Gfx.ClearSurfaceReloadPolicies();
        return StepResult.Next;
    }

    // 0x258 (slot)(flags): bit 0 = numbered-load reload
    private StepResult OpSetSurfacePersistenceFlags(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        Gfx.SetSurfacePersistenceFlags(unchecked((int)Read(a[0])), Read(a[1]));
        return StepResult.Next;
    }

    // 0xb2 (slot)(flag): op 0x258's bit 0 by itself, in the build whose surfaces are pictures. Its handler tests nothing.
    private StepResult OpSetSurfaceReload(Instruction ins, int pc)
    {
        var a = ins.Args;
        int slots = _rules.Gfx.Pictures?.SurfaceCount ?? GfxState.SurfaceRecordCount;
        if (IndexRefused(ins, "surface slot", Read(a[0]), slots, IndexTest.Unchecked) is { } refused) return refused;
        Gfx.SetSurfacePersistenceFlags(unchecked((int)Read(a[0])), Read(a[1]) & 1);
        return StepResult.Next;
    }

    // 0x1f8 (slot)(w)(h)(kind) — allocate a blank surface at the slot; kinds 1 and 2 are render targets
    private StepResult OpCreateTexture(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        _graphics.CreateSurface((int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), a.Count > 3 ? Read(a[3]) : 0);
        return StepResult.Next;
    }

    // 0x1f9 (resId)(slot)(colorkey) — load a file into the slot's surface. A record AGE cannot open, or whose header
    // is no picture's, throws its box with flags 0x10007 (Graphics.LoadSurface); 無視 goes on at the next instruction.
    private StepResult OpSetTexture(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused) return refused;
        long resourceId = Read(a[0]);
        if (_diagSetTexture)   // OME_DIAG_SETTEX: log the SLOT operand source (literal vs which global) — grey-BG slot dig
            System.Console.Error.WriteLine($"[settex] resId=0x{resourceId:x} slot={(int)Read(a[1])} " +
                $"slotOp=(type={a[1].Type} val=0x{a[1].Value:x}){(a[1].Type == 3 ? $" G[0x{a[1].Value:x}]" : "")}");
        long colorKey = a.Count > 2 ? Read(a[2]) : -1;
        if (_graphics.LoadSurface((int)Read(a[1]), resourceId, colorKey) is { } loadFailure)
            return StepResult.Jump(RaiseInstructionScriptError(loadFailure, pc));
        return StepResult.Next;
    }

    // 0x248 (edge pixels)
    private StepResult OpSetTiledSurfaceEdgeLength(Instruction ins, int pc)
    {
        var a = ins.Args;
        Gfx.SetTiledSurfaceEdgeLength(Read(a[0]));
        return StepResult.Next;
    }

    // 0x249 (packed resource id)(slot)(colorkey)
    private StepResult OpLoadRawTextureSurface(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused) return refused;
        // Native shares 0x1f9's release/load/colorkey path, but constructs its mode-1
        // surface subclass. Both texture opcodes receive the same universal packed id;
        // the CPU compositor does not need the D3D subclass distinction.
        long resourceId = Read(a[0]);
        int surfaceSlot = (int)Read(a[1]);
        if (_graphics.LoadSurface(surfaceSlot, resourceId, Read(a[2]), rawTextureMode: true) is { } loadFailure)
            return StepResult.Jump(RaiseInstructionScriptError(loadFailure, pc));
        return StepResult.Next;
    }

    // 0x1fb (handle)(slot)(srcX)(srcY)(w)(h)(dstX)(dstY) — bind object -> surface + rect + pos
    private StepResult OpDrawTexture(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (DrawSurfaceSlotRefused(ins, Read(a[1])) is { } refused) return refused;
        _graphics.DrawTexture(Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), (int)Read(a[3]),
                              (int)Read(a[4]), (int)Read(a[5]), (int)Read(a[6]), (int)Read(a[7]));
        return StepResult.Next;
    }

    // 0x208 (slot) (out_w) (out_h)
    private StepResult OpGetTextureSize(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]);
        // gfx_surface_get_size refuses a slot past 999 unsigned, so -1 too, with its trace, and gives 0 x 0, which
        // the handler writes as for any slot. Slot -1 is op 0x215's "no such object": HIDEWIN.BIN passes op 0x215's
        // answer for object 0xcb2a without testing it (both games), Kamidori runs it on every hide, and 4.33G answers
        // -1 once a scene has erased that object (engine-re.md, "The 28 ops' native tests").
        if (TextureSizeRefuses(slot))
        {
            _waits.ReportWarning($"{At(ins)}: surface slot {slot} is outside 0..999; reads 0 x 0, as AGE does with "
                                 + $"the trace 「{TextureSizeTrace(slot)}」");
            Write(a[1], 0); Write(a[2], 0);
            return StepResult.Next;
        }
        var (gw, gh) = _graphics.SurfaceSize((int)slot);
        Write(a[1], gw); Write(a[2], gh);
        return StepResult.Next;
    }

    // 0x24a (out_render_targets) (out_unused) (out_others): native's texture memory counters, in that order; the second
    // is a counter AGE only ever sets to 0 (Verita 0x467eb2).
    private StepResult OpGetTextureMemory(Instruction ins, int pc)
    {
        var a = ins.Args;
        var (renderTargets, others) = _graphics.TextureMemory();
        Write(a[0], renderTargets);
        Write(a[1], 0);
        Write(a[2], others);
        return StepResult.Next;
    }

    // 0x20b: clipped alpha/RGB fill of a mutable surface
    private StepResult OpFillSurfaceRect(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        _graphics.FillSurfaceRect(new SurfaceRectFill(
            (int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), (int)Read(a[3]), (int)Read(a[4]),
            (int)System.Math.Min(Read(a[5]), 255), Read(a[6]) & 0x00ff_ffff));
        return StepResult.Next;
    }

    // 0x237 (slot)(flags): mirror the surface's pixels, flag 1 left to right and flag 2 upside down. Native indexes the
    // surface table unchecked and traces an empty slot.
    private StepResult OpMirrorSurface(Instruction ins, int pc)
    {
        long slot = Read(ins.Args[0]), flags = Read(ins.Args[1]);
        if (SurfaceSlotRefused(ins, slot) is { } refused) return refused;
        if (!_graphics.MirrorSurface((int)slot, (flags & 1) != 0, (flags & 2) != 0))
            ReportScriptErrorTrace(ins, $"surface {slot} holds no texture",
                                   $"関数：MirrorTexture エラー：処理対象のテクスチャが作成されていません． TEXTURE={slot}\r\n");
        return StepResult.Next;
    }

    // 0x262 (slot), 0x263 (slot): AGE 4.85Q maps a CPU copy of the surface's texture, which fill-surface-rect then
    // writes, and copies it back (op_0x262_lock_surface_pixels@0x456070, op_0x263_unlock_surface_pixels@0x465140). A
    // fill locks and unlocks by itself otherwise, so the pair only batches fills; the port's fills write the surface at
    // once. Native indexes the surface table unchecked and traces an empty slot.
    private StepResult OpLockSurfacePixels(Instruction ins, int pc) => SurfacePixelLock(ins, "LockTextureEx");

    private StepResult OpUnlockSurfacePixels(Instruction ins, int pc) => SurfacePixelLock(ins, "UnLockTextureEx");

    private StepResult SurfacePixelLock(Instruction ins, string function)
    {
        long slot = Read(ins.Args[0]);
        if (SurfaceSlotRefused(ins, slot) is { } refused) return refused;
        if (!_graphics.TryGetSurfaceSize((int)slot, out _))
            ReportScriptErrorTrace(ins, $"surface {slot} holds no texture",
                                   $"関数：{function} エラー：テクスチャが作成されていません． TEXTURE={slot}");
        return StepResult.Next;
    }

    // 0x207: paired-clipped source-to-destination surface copy
    private StepResult OpCopySurfaceRect(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused2) return refused2;
        _graphics.CopySurfaceRect(new SurfaceRectCopy(
            (int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), (int)Read(a[3]),
            (int)Read(a[4]), (int)Read(a[5]), (int)Read(a[6]), (int)Read(a[7])));
        return StepResult.Next;
    }

    // 0x32: independent source/destination rectangle sizes
    private StepResult OpScaleCopySurfaceRect(Instruction ins, int pc)
    {
        if (_graphics.ScreenIsSurface) return ScalePicture(ins, pc);
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused2) return refused2;
        _graphics.ScaleCopySurfaceRect(new SurfaceRectCopy(
            (int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), (int)Read(a[3]),
            (int)Read(a[4]), (int)Read(a[5]), (int)Read(a[6]), (int)Read(a[7]),
            (int)Read(a[8]), (int)Read(a[9])));
        return StepResult.Next;
    }

    // 0x35 (source, destination, source x, y, width, height, destination x, y, width, height, dot): native
    // MosaicTexture. Native writes the destination's record before anything else and reads the source's surface
    // unchecked, so a slot outside 0..999 halts; its own refusals trace and do nothing more.
    private StepResult OpMosaicCopySurfaceRect(Instruction ins, int pc)
    {
        if (_graphics.ScreenIsSurface) return MosaicPicture(ins, pc);
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused2) return refused2;
        int Arg(int index) => unchecked((int)Read(a[index]));
        // The handler adds each extent to its origin in 32 bits.
        SurfaceMosaicResult result = _graphics.MosaicSurfaceRect(new SurfaceMosaicCopy(
            Arg(0), Arg(1),
            Arg(2), Arg(3), unchecked(Arg(2) + Arg(4)), unchecked(Arg(3) + Arg(5)),
            Arg(6), Arg(7), unchecked(Arg(6) + Arg(8)), unchecked(Arg(7) + Arg(9)), Arg(10)));
        switch (result.Outcome)
        {
            case SurfaceMosaicOutcome.Refused:
                _waits.ReportWarning($"{At(ins)}: skipped, as AGE skips it with the trace 「{result.Detail}」");
                break;
            case SurfaceMosaicOutcome.ReadsPastSource:
                HaltReason ??= $"mosaic-reads-past-source: {At(ins)}: AGE reads {result.Detail}, past its rows";
                return StepResult.Halt;
            case SurfaceMosaicOutcome.WritesBeforeLineBuffer:
                HaltReason ??= $"mosaic-dot-negative: {At(ins)}: AGE writes before its line buffer for a {result.Detail}";
                return StepResult.Halt;
        }
        return StepResult.Next;
    }

    // 0x33 (native MonoToneTexture) (source)(destination)(x)(y)(w)(h): the rectangle in grey, at the same place in both
    // surfaces (op_0x33_handler@0x41dc60, AGE 4.24J)
    private StepResult OpGraySurfaceRect(Instruction ins, int pc)
    {
        if (_graphics.ScreenIsSurface) return GrayPicture(ins, pc);
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused2) return refused2;
        int Arg(int index) => unchecked((int)Read(a[index]));
        if (_graphics.GraySurfaceRect(new SurfaceGrayCopy(
                Arg(0), Arg(1), Arg(2), Arg(3), unchecked(Arg(2) + Arg(4)), unchecked(Arg(3) + Arg(5)))) is { } trace)
            _waits.ReportWarning($"{At(ins)}: skipped, as AGE skips it with the trace 「{trace}」");
        return StepResult.Next;
    }

    // 0x37 (native BlurTexture) (source)(destination)(source x, y, w, h)(destination x, y, w, h)(radius): a blur along
    // the rows (op_0x37_handler@0x41e0c0, AGE 4.24J)
    private StepResult OpBlurPictureRect(Instruction ins, int pc)
    {
        if (_graphics.ScreenIsSurface) return BlurPicture(ins, pc);
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, Read(a[1])) is { } refused2) return refused2;
        int Arg(int index) => unchecked((int)Read(a[index]));
        SurfaceBlurResult result = _graphics.BlurSurfaceRect(new SurfaceBlurCopy(
            Arg(0), Arg(1),
            Arg(2), Arg(3), unchecked(Arg(2) + Arg(4)), unchecked(Arg(3) + Arg(5)),
            Arg(6), Arg(7), unchecked(Arg(6) + Arg(8)), unchecked(Arg(7) + Arg(9)), Arg(10)));
        switch (result.Outcome)
        {
            case SurfaceBlurOutcome.Refused:
                _waits.ReportWarning($"{At(ins)}: skipped, as AGE skips it with the trace 「{result.Detail}」");
                break;
            case SurfaceBlurOutcome.ReadsPastSource:
                HaltReason ??= $"blur-reads-past-source: {At(ins)}: AGE reads {result.Detail}, past its rows";
                return StepResult.Halt;
            case SurfaceBlurOutcome.DividesByZero:
                HaltReason ??= $"blur-radius-negative: {At(ins)}: AGE divides by zero for {result.Detail}";
                return StepResult.Halt;
        }
        return StepResult.Next;
    }

    // 0x20d: slot <1000 selects a surface; >=1000 restores backbuffer
    private StepResult OpSelectRenderTarget(Instruction ins, int pc)
    {
        var a = ins.Args;
        // Native's test is unsigned, so any slot outside 0..999 selects the backbuffer: 1000 and up, and -1, which
        // both games' retail scripts pass (a Himegari save load and a Kamidori new game reach one; docs/engine-re.md,
        // "The 28 ops' native tests").
        Gfx.SelectRenderTarget(Read(a[0])); return StepResult.Next;
    }

    // 0x20e: clear color to black and depth to one
    private StepResult OpClearRenderTarget(Instruction ins, int pc)
    {
        _graphics.ClearRenderTarget(); return StepResult.Next;
    }

    // 0x252 (flags): a present clears its render target first (AGE 4.38D)
    private StepResult OpSetPresentClear(Instruction ins, int pc)
    {
        _graphics.SetPresentClear(unchecked((int)Read(ins.Args[0]))); return StepResult.Next;
    }

    // 0x1fa (surface slot)
    private StepResult OpGfxElemRelease(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (SurfaceSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        _graphics.ReleaseSurface((int)Read(a[0]));
        return StepResult.Next;
    }

    // 0x23d: native fixed range [42,1000)
    private StepResult OpReleaseTransientSurfaces(Instruction ins, int pc)
    {
        _graphics.ReleaseSurfaceRange(42, 1000 - 42); return StepResult.Next;
    }
}
