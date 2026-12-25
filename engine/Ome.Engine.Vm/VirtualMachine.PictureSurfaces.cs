using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;

namespace Ome.Engine.Vm;

// The drawing opcodes of a build whose screen is a surface (GfxRules.ScreenIsSurface; AGE 0.87D's handlers for ops 0xa to
// 0xf, 0x11 to 0x13, 0x1e to 0x25 and 0x2a; docs/engine-re.md, "ARCGameEngine 0.87D"). The surfaces and what is drawn in
// them are the graphics native's (Natives/Graphics.PictureSurfaces.cs). Native's workers refuse with a line in the trace
// and the script goes on, so each refusal is a warning here. On a build without the rule the opcodes stop the run, as
// one the port does not implement does: no SYS4 game's scripts run them.
public sealed partial class VirtualMachine
{
    private StepResult PictureOp(Instruction ins, int pc, Func<int[], string?> draw)
    {
        if (!_graphics.ScreenIsSurface) return UnsupportedOpcode(ins, pc);
        if (draw(PictureOperands(ins)) is { } trace) ReportPictureTrace(ins, trace);
        return StepResult.Next;
    }

    private int[] PictureOperands(Instruction ins)
    {
        var values = new int[ins.Args.Count];
        for (int i = 0; i < values.Length; i++) values[i] = unchecked((int)Read(ins.Args[i]));
        return values;
    }

    private void ReportPictureTrace(Instruction ins, string trace)
        => _waits.ReportWarning($"{At(ins)}: skipped, as AGE skips it with the trace 「{trace}」");

    // 0xa (resource id)(surface): a picture into a surface of its size. A file native cannot open or read throws its box.
    private StepResult OpLoadPicture(Instruction ins, int pc)
    {
        if (!_graphics.ScreenIsSurface) return UnsupportedOpcode(ins, pc);
        long resourceId = Read(ins.Args[0]);
        return _graphics.LoadPictureSurface(unchecked((int)Read(ins.Args[1])), resourceId) is { } failure
            ? StepResult.Jump(RaiseInstructionScriptError(failure, pc))
            : StepResult.Next;
    }

    // 0xb (source)(destination)(srcX)(srcY)(w)(h)(dstX)(dstY)(dstW)(dstH)(opaque)
    private StepResult OpStretchSurfaceRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.StretchPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10] != 0)));

    // 0xc: the back surface to the screen
    private StepResult OpPresentBackSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, _ => _graphics.PresentBackSurface());

    // 0xd (surface)(w)(h)(memory): native's memory choice shows in nothing
    private StepResult OpCreatePictureSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.CreatePictureSurface(a[0], a[1], a[2]));

    // 0xe: op 0xb's operands and (mirror), 0 for none, 1 for left to right, anything else for top to bottom
    private StepResult OpStretchSurfaceRectMirrored(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.StretchPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10] != 0,
                            a[11] switch
                            {
                                0 => PictureMirror.None,
                                1 => PictureMirror.LeftToRight,
                                _ => PictureMirror.TopToBottom,
                            })));

    // 0xf (surface)
    private StepResult OpReleasePictureSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, a =>
        {
            _graphics.ReleasePictureSurface(a[0]);
            return null;
        });

    // 0x11 (source)(destination)(srcX)(srcY)(w)(h)(dstX)(dstY)(opaque)
    private StepResult OpCopyPictureRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.CopyPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[4], a[5], a[8] != 0)));

    // 0x12 (surface): native moves the surface to video memory, which shows in nothing
    private StepResult OpMoveSurfaceToVideoMemory(Instruction ins, int pc) => PictureOp(ins, pc, _ => null);

    // 0x13 (surface)(out w)(out h)(out in video memory)
    private StepResult OpQuerySurface(Instruction ins, int pc)
    {
        if (!_graphics.ScreenIsSurface) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        var (width, height, inVideoMemory) = _graphics.QueryPictureSurface(unchecked((int)Read(a[0])));
        Write(a[1], width);
        Write(a[2], height);
        Write(a[3], inVideoMemory);
        return StepResult.Next;
    }

    // 0x1e (source)(destination)(x)(y)(w)(h)(level)(colour)
    private StepResult OpBlendColorRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.BlendPictureColour(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7]));

    // 0x1f (first)(second)(destination)(firstX)(firstY)(w)(h)(dstX)(dstY)(dstW)(dstH)(level)
    private StepResult OpBlendTwoSurfaces(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.BlendPictures(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9],
                                                           a[10], a[11]));

    // 0x20 (surface)(x)(y)(w)(h)(colour)
    private StepResult OpFillPictureRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.FillPictureRect(a[0], a[1], a[2], a[3], a[4], a[5]));

    // 0x23 (surface)(interval ms): from white
    private StepResult OpFadeSurfaceInFromWhite(Instruction ins, int pc)
        => _graphics.ScreenIsSurface ? PictureFade(ins, PictureTransitionKind.FromWhite) : UnsupportedOpcode(ins, pc);

    // 0x2a (surface)(interval ms)(count)(kind): a shake of count + 1 pictures, by kind up and down, sideways or both
    private StepResult OpShakeSurface(Instruction ins, int pc)
    {
        if (!_graphics.ScreenIsSurface) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        long kind = Read(a[3]);
        if (kind is < 0 or > 2)
        {
            ReportSkipped(ins, "transition type", kind, "0..2",
                          "関数：ComEfSk エラー：Typeは0から2の間にしてください");
            return StepResult.Next;
        }
        int surface = unchecked((int)Read(a[0]));
        return PictureTransition(PictureTransitionKind.ShakeVertical + (int)kind, surface, surface,
                                 unchecked((int)Read(a[2])), Read(a[1]));
    }

    // 0x21 to 0x24 (surface)(interval ms), where the screen is a surface
    private StepResult PictureFade(Instruction ins, PictureTransitionKind kind)
    {
        int surface = unchecked((int)Read(ins.Args[0]));
        return PictureTransition(kind, surface, surface, 0, Read(ins.Args[1]));
    }

    // 0x25 (source)(target)(interval ms), where the screen is a surface
    private StepResult PictureCrossfade(Instruction ins)
        => PictureTransition(PictureTransitionKind.Crossfade, unchecked((int)Read(ins.Args[0])),
                             unchecked((int)Read(ins.Args[1])), 0, Read(ins.Args[2]));

    // Native sets run-state 8 and its main loop draws the levels; while messages are skipped the handler puts the last
    // picture up itself. Its input triggers stay latched, unlike SYS4's.
    private StepResult PictureTransition(PictureTransitionKind kind, int source, int target, int count, long interval)
    {
        if (AdvFastForwardActive)
        {
            _graphics.FinishPictureTransition(kind, source, target);
            return StepResult.Next;
        }
        _graphics.BeginPictureTransition(kind, source, target, count);
        _waits.WaitForPictureTransition(interval);
        _graphics.CompletePictureTransition();
        return StepResult.Next;
    }
}
