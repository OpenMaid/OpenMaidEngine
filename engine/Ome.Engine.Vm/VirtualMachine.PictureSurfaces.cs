using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;

namespace Ome.Engine.Vm;

// The drawing opcodes of a build whose screen is a surface (GfxRules.Pictures; ops 0xa to 0x26, 0x28, 0x2a, 0x2d and 0x32 to
// 0x35 of AGE 0.87D and 3.37C; docs/engine-re.md, "ARCGameEngine 0.87D" and "AGE 3.37C"). The surfaces and what is drawn
// in them are the graphics native's (Natives/Graphics.PictureSurfaces.cs). Native's workers refuse with a line in the
// trace and the script goes on, so each refusal is a warning here. On a build without the rule the opcodes that are
// theirs alone stop the run, as one the port does not implement does: no SYS4 game's scripts run them. Ops 0x17 and 0x37,
// which 幻燐の姫将軍2 is the first game to use, are AGE 3.09H's.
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

    // An op that draws into the surface its operand <destination> names. 3.37C marks that surface as drawn into, which a
    // save keeps, before it looks at anything else (0x451400 to 0x451a80, the drawing object's own methods); what the
    // engine draws for itself goes past those.
    private StepResult PictureDraw(Instruction ins, int pc, int destination, Func<int[], string?> draw)
        => PictureOp(ins, pc, a =>
        {
            Gfx.MarkSurfaceContentWritten(a[destination]);
            return draw(a);
        });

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
        => PictureDraw(ins, pc, destination: 1, a => _graphics.StretchPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10] != 0), clipped: true));

    // 0xc: the back surface to the screen
    private StepResult OpPresentBackSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, _ => _graphics.PresentBackSurface());

    // 0xd (surface)(w)(h)(memory): native's memory choice shows in nothing
    private StepResult OpCreatePictureSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.CreatePictureSurface(a[0], a[1], a[2]));

    // 0xe: op 0xb's operands and (mirror), 0 for none, 1 for left to right, anything else for top to bottom
    private StepResult OpStretchSurfaceRectMirrored(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 1, a => _graphics.StretchPictureRect(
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
        => PictureDraw(ins, pc, destination: 1, a => _graphics.CopyPictureRect(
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

    // 0x14: a scene's parts go, surfaces 42 to 91
    private StepResult OpReleaseSceneSurfaces(Instruction ins, int pc)
        => PictureOp(ins, pc, _ =>
        {
            _graphics.ReleaseScenePictureSurfaces();
            return null;
        });

    // 0x15 (surface)(x)(y)(w)(h): the rectangle its drawing is cut to
    private StepResult OpSetSurfaceClip(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.SetPictureClip(a[0], a[1], a[2], a[3], a[4]));

    // 0x16 (surface)(colour): the colour a copy from it leaves out
    private StepResult OpSetSurfaceColorKey(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.SetPictureKey(a[0], a[1]));

    // 0x31 (x)(y)(w)(h): the part of the screen the transitions below work in
    private StepResult OpSetTransitionArea(Instruction ins, int pc)
        => PictureOp(ins, pc, a =>
        {
            _graphics.SetPictureTransitionArea(a[0], a[1], a[2], a[3]);
            return null;
        });

    // The blends' levels are sixteenths in the operands.
    private static int BlendLevel(int sixteenths) => unchecked(sixteenths * 16);

    // 0x17 (surface)(mirror), 1 for left to right and anything else for top to bottom: the surface itself. Native's worker
    // is called past the methods that mark a surface as drawn into.
    private StepResult OpMirrorPictureSurface(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.MirrorPictureSurface(
            a[0], a[1] == 1 ? PictureMirror.LeftToRight : PictureMirror.TopToBottom));

    // 0x37: op 0x35's operands with (shift) last: a copy blurred along its rows. It marks nothing either.
    private StepResult OpBlurPictureRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.BlurPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], Opaque: true), a[10]));

    // 0x38 (source)(destination)(srcX)(srcY)(w)(h)(pivotX)(pivotY)(dstX)(dstY)(degrees)(opaque): a rectangle turned about
    // its pivot, which comes to lie at the destination's place. It marks nothing.
    private StepResult OpRotatePictureRect(Instruction ins, int pc)
        => PictureOp(ins, pc, a => _graphics.RotatePictureRect(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9],
                                                               a[10], a[11] != 0));

    // 0x1e (source)(destination)(x)(y)(w)(h)(level)(colour)
    private StepResult OpBlendColorRect(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 1, a => _graphics.BlendPictureColour(a[0], a[1], a[2], a[3], a[4], a[5],
                                                                BlendLevel(a[6]), a[7]));

    // 0x1f (first)(second)(destination)(firstX)(firstY)(w)(h)(dstX)(dstY)(dstW)(dstH)(level)
    private StepResult OpBlendTwoSurfaces(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 2, a => _graphics.BlendPictures(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9],
                                                           a[10], BlendLevel(a[11])));

    // 0x2d (mask resource)(first)(second)(destination)(firstX)(firstY)(w)(h)(dstX)(dstY)(dstW)(dstH); the native marks the
    // destination itself, once the mask is read
    private StepResult OpBlendByMask(Instruction ins, int pc)
    {
        AgeBoxMessage? box = null;
        StepResult next = PictureOp(ins, pc, a => _graphics.BlendPicturesByMask(Read(ins.Args[0]), a[1], a[2], a[3], a[4], a[5], a[6],
                                                                a[7], a[8], a[9], a[10], a[11], out box));
        return box == null ? next : StepResult.Jump(RaiseInstructionScriptError(box, pc));
    }

    // 0x34, op 0x1f's operands: the first is added to the second
    private StepResult OpAddSurfaces(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 2, a => _graphics.AddPictures(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10],
                                                         BlendLevel(a[11])));

    // 0x33 (source)(destination)(x)(y)(w)(h): in grey
    private StepResult OpGraySurfaceRect(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 1, a => _graphics.GreyPictureRect(a[0], a[1], a[2], a[3], a[4], a[5]));

    // 0x20 (surface)(x)(y)(w)(h)(colour)
    private StepResult OpFillPictureRect(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 0, a => _graphics.FillPictureRect(a[0], a[1], a[2], a[3], a[4], a[5]));

    // 0x32 and 0x35 where the screen is a surface: a copy whose pixels are averages, and one in squares
    private StepResult ScalePicture(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 1, a => _graphics.ScalePictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], Opaque: true)));

    private StepResult MosaicPicture(Instruction ins, int pc)
        => PictureDraw(ins, pc, destination: 1, a => _graphics.MosaicPictureRect(
            new PictureCopy(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], Opaque: true), a[10]));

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
    // picture up itself. The input triggers stay latched in 0.87D; 3.37C drops them, as SYS4 does.
    private StepResult PictureTransition(PictureTransitionKind kind, int source, int target, int count, long interval)
    {
        if (AdvFastForwardActive)
        {
            _graphics.FinishPictureTransition(kind, source, target);
            return StepResult.Next;
        }
        interval = _graphics.BeginPictureTransition(kind, source, target, count, interval);
        if (_graphics.PictureTransitionKeepsGrid) FlushActionTriggersUnlessFastForward();
        _waits.WaitForPictureTransition(interval);
        _graphics.CompletePictureTransition();
        return StepResult.Next;
    }

    // 0x26, 0x27 and 0x28 where the screen is a surface (surface)(interval ms)(per step)(type): run-state 0x10. The type
    // has been tested; the triggers stay latched.
    private StepResult RevealPictureInStrips(Instruction ins, int firstKind)
    {
        int[] a = PictureOperands(ins);
        if (AdvFastForwardActive)
        {
            _graphics.FinishPictureTransition(PictureTransitionKind.FromBlack, a[0], a[0]);
            return StepResult.Next;
        }
        if (_graphics.BeginPictureStrips(a[0], a[2], firstKind + a[3]) is { } trace)
        {
            ReportPictureTrace(ins, trace);
            return StepResult.Next;
        }
        _waits.WaitForPictureTransition(a[1]);
        _graphics.CompletePictureTransition();
        return StepResult.Next;
    }
}
