using Ome.Engine.Localization;
using Ome.Engine.Model;

namespace Ome.Engine.Vm;

// AGE 4.82J's Direct2D drawing (docs/engine-re.md, "4.82J's Direct2D drawing";
// docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md): the brush, text-format and text-layout slots and the
// handles' drawings (GfxState.Direct2D.cs). Each handler reads its operands as native's does and calls the graphics state
// once. Native checks no slot index, so one outside its build's table (GfxRules) halts the run; what native traces as a
// script error is a warning quoting its trace, and the op goes on as native's does.
public sealed partial class VirtualMachine
{
    private StepResult? BrushSlotRefused(Instruction ins, long slot)
        => IndexRefused(ins, "brush slot", slot, _rules.Gfx.D2DBrushSlots, IndexTest.Unchecked);

    private StepResult? TextFormatSlotRefused(Instruction ins, long slot)
        => IndexRefused(ins, "text-format slot", slot, _rules.Gfx.D2DTextFormatSlots, IndexTest.Unchecked);

    private StepResult? TextLayoutSlotRefused(Instruction ins, long slot)
        => IndexRefused(ins, "text-layout slot", slot, _rules.Gfx.D2DTextLayoutSlots, IndexTest.Unchecked);

    // A script error native traces (vm_trace_script_error@0x423bd0: a trace line with the script and line, no box).
    private void ReportScriptErrorTrace(Instruction ins, string what, string trace)
        => _waits.ReportWarning($"{At(ins)}: {what}, as AGE traces 「{trace}」");

    // 0x384 (brush)(alpha)(rgb): a solid colour brush (op 0x384@0x441830, d2d_create_solid_brush@0x4bc8c0). The handler
    // keeps an alpha above 255 at 255 and packs the alpha's low byte over the colour's low 24 bits.
    private StepResult OpCreateSolidBrush(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]);
        if (BrushSlotRefused(ins, slot) is { } refused) return refused;
        int alpha = Math.Min(unchecked((int)Read(a[1])), 0xff);
        uint rgb = unchecked((uint)Read(a[2])) & 0xffffff;
        Gfx.SetD2DBrush((int)slot, new GfxState.D2DSolidBrush(unchecked((uint)alpha << 24) | rgb));
        return StepResult.Next;
    }

    // 0x386 (brush)(positions)(alphas)(colours)(count)(cx)(cy)(ox)(oy)(rx)(ry): a radial gradient brush of count stops
    // (op 0x386@0x441f20, d2d_create_radial_gradient_brush@0x4bcf90): each stop's position from the float cells, its
    // colour the alpha cell's low byte over the colour cell's low 24 bits. A count under 2 traces and makes nothing,
    // leaving the slot as it was.
    private StepResult OpCreateRadialGradientBrush(Instruction ins, int pc)
    {
        var a = ins.Args;
        int count = unchecked((int)Read(a[4]));
        if (count <= 1)
        {
            ReportScriptErrorTrace(ins, $"stop count {count} is below 2; skipped",
                                   $"関数：ComCRadialBrush エラー：基点数{count}は不正です．");
            return StepResult.Next;
        }
        if (count > MaxScriptRunLength)
        {
            HaltReason ??= $"radial-gradient-stop-count-too-large:{count}";
            return StepResult.Halt;
        }
        VmAddress alphas = BaseAddr(a[2]), colors = BaseAddr(a[3]), positions = BaseAddr(a[1]);
        var stops = new GfxState.D2DGradientStop[count];
        for (int index = 0; index < count; index++)
        {
            uint alpha = unchecked((uint)ReadIntCell(alphas.Offset(index)));
            uint color = unchecked((uint)ReadIntCell(colors.Offset(index)));
            float position = BitConverter.Int32BitsToSingle(unchecked((int)ReadFloatCell(positions.Offset(index))));
            stops[index] = new GfxState.D2DGradientStop(position, (alpha << 24) | (color & 0xffffff));
        }
        float centerX = ReadFloat(a[5]), centerY = ReadFloat(a[6]), offsetX = ReadFloat(a[7]), offsetY = ReadFloat(a[8]);
        float radiusX = ReadFloat(a[9]), radiusY = ReadFloat(a[10]);
        long slot = Read(a[0]);
        if (BrushSlotRefused(ins, slot) is { } refused) return refused;
        Gfx.SetD2DBrush((int)slot, new GfxState.D2DRadialGradientBrush(stops, centerX, centerY, offsetX, offsetY,
                                                                       radiusX, radiusY));
        return StepResult.Next;
    }

    // 0x387 (format)(family)(size)(weight)(stretch)(style)(spacing)(extra): a text format (op 0x387@0x441da0,
    // d2d_create_text_format@0x4bda70). The family is converted into 32 UTF-16 units, so at most 31 characters stay. With
    // spacing above 0 the line spacing is uniform: size + extra high, the baseline at 80% of it, or at
    // set:FontLineSpacePer percent when that is not 0.
    private StepResult OpCreateTextFormat(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]);
        if (TextFormatSlotRefused(ins, slot) is { } refused) return refused;
        string family = ReadStr(a[1]);
        if (family.Length > 31) family = family[..31];
        float size = ReadFloat(a[2]);
        int weight = unchecked((int)Read(a[3])), stretch = unchecked((int)Read(a[4])), style = unchecked((int)Read(a[5]));
        int spacing = unchecked((int)Read(a[6])), extra = unchecked((int)Read(a[7]));
        float? lineHeight = null, baseline = null;
        if (spacing > 0)
        {
            float height = extra + size;
            float percent = _o.FontLineSpacePer;
            lineHeight = height;
            baseline = percent != 0f ? percent * height / 100f : height * 0.8f;
        }
        Gfx.SetD2DTextFormat((int)slot, new GfxState.D2DTextFormat(family, size, weight, stretch, style, lineHeight,
                                                                    baseline));
        return StepResult.Next;
    }

    // 0x388 (format)(text alignment)(paragraph alignment): each alignment that is not negative (op 0x388@0x456a90,
    // d2d_set_text_format_alignment@0x4db310).
    private StepResult OpSetTextFormatAlignment(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]);
        if (TextFormatSlotRefused(ins, slot) is { } refused) return refused;
        if (!Gfx.SetD2DTextFormatAlignment((int)slot, Read(a[1]), Read(a[2])))
            ReportScriptErrorTrace(ins, $"text-format slot {slot} holds no format; skipped",
                                   $"関数：SetTextAlign エラー：テキストフォーマットが作成されていません． FormatNo={slot}");
        return StepResult.Next;
    }

    // 0x389 (layout)(format)(width)(height)(text)(feature): the slot releases its layout, then lays the text out in the
    // format (op 0x389@0x441e40, d2d_create_text_layout@0x4bdc70); each \n in the text (a backslash and an n) becomes a
    // line feed. An empty text or format traces and leaves the slot empty. The text is a presentation site
    // (localization spec §5.2): the layout is made from the presented text, whose backslash-n become line feeds as the
    // script's would, and keeps it until the script makes the layout again.
    private StepResult OpCreateTextLayout(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]);
        long formatSlot = Read(a[1]);
        float maxWidth = ReadFloat(a[2]), maxHeight = ReadFloat(a[3]);
        string text = ReadStr(a[4]);
        long feature = Read(a[5]);
        if (TextLayoutSlotRefused(ins, slot) is { } refused) return refused;
        Gfx.SetD2DTextLayout((int)slot, null);
        if (text.Length == 0)
        {
            ReportScriptErrorTrace(ins, $"text layout {slot} is given no text; left empty",
                                   $"関数：CTextLayout エラー：空文字が指定されました． FormatNo={formatSlot}");
            return StepResult.Next;
        }
        if (TextFormatSlotRefused(ins, formatSlot) is { } refusedFormat) return refusedFormat;
        if (Gfx.TryGetD2DTextFormat((int)formatSlot) is not { } format)
        {
            ReportScriptErrorTrace(ins, $"text-format slot {formatSlot} holds no format; text layout {slot} left empty",
                                   $"関数：CTextLayout エラー：テキストフォーマットが作成されていません． FormatNo={formatSlot}");
            return StepResult.Next;
        }
        PresentedText? presented = Present(text, ins, a[4]);
        string laid = (presented?.Text ?? text).Replace("\\n", "\n");
        Gfx.SetD2DTextLayout((int)slot, new GfxState.D2DTextLayout(laid, format, maxWidth, maxHeight, feature));
        _text.TextLayoutCreated((int)slot, text, presented);
        return StepResult.Next;
    }

    // 0x38f (handle)(brush)(layout)(x)(y)(options): the handle's drawing draws the layout with the brush at (x, y)
    // (op 0x38f@0x4444f0, gfx_object_attach_text_layout@0x4d8600). The draw indexes both slots unchecked.
    private StepResult OpAttachTextLayout(Instruction ins, int pc)
    {
        var a = ins.Args;
        long brush = Read(a[1]), layout = Read(a[2]);
        if (BrushSlotRefused(ins, brush) is { } refusedBrush) return refusedBrush;
        if (TextLayoutSlotRefused(ins, layout) is { } refusedLayout) return refusedLayout;
        Gfx.AttachD2DTextLayout(Read(a[0]), (int)brush, (int)layout, ReadFloat(a[3]), ReadFloat(a[4]), Read(a[5]));
        return StepResult.Next;
    }

    // 0x390 (handle)(brush)(cx)(cy)(rx)(ry)(stroke): the handle's drawing is an ellipse (op 0x390@0x4441e0,
    // gfx_object_attach_ellipse@0x4d7c40), filled when the stroke is 0 or less.
    private StepResult OpAttachEllipse(Instruction ins, int pc)
    {
        var a = ins.Args;
        long brush = Read(a[1]);
        if (BrushSlotRefused(ins, brush) is { } refused) return refused;
        Gfx.AttachD2DEllipse(Read(a[0]), (int)brush, ReadFloat(a[2]), ReadFloat(a[3]), ReadFloat(a[4]),
                             ReadFloat(a[5]), ReadFloat(a[6]));
        return StepResult.Next;
    }

    // 0x391 (brush)(surface): the slot releases its brush and holds a bitmap brush of the surface's texture (4.85Q's
    // op_0x391_create_bitmap_brush@0x44add0, d2d_create_bitmap_brush_from_surface@0x4d0850). An empty surface writes
    // native's host trace and leaves the slot empty. Native indexes both tables unchecked.
    private StepResult OpCreateBitmapBrush(Instruction ins, int pc)
    {
        var a = ins.Args;
        long slot = Read(a[0]), surface = Read(a[1]);
        if (BrushSlotRefused(ins, slot) is { } refused) return refused;
        if (SurfaceSlotRefused(ins, surface) is { } refusedSurface) return refusedSurface;
        Gfx.SetD2DBrush((int)slot, null);
        if (!_graphics.TryGetSurfaceSize((int)surface, out _))
        {
            ReportScriptErrorTrace(ins, $"surface {surface} holds no texture; brush slot {slot} left empty",
                                   $"関数：CBMPBrush エラー：作成元テクスチャが作成されていません．BrushNo={slot} ");
            return StepResult.Next;
        }
        Gfx.SetD2DBrush((int)slot, new GfxState.D2DBitmapBrush((int)surface));
        return StepResult.Next;
    }

    // 0x393 (handle)(brush)(xs)(ys)(count)(stroke): the handle's drawing is the open figure of count points, filled with
    // the brush when the stroke is 0 or less, else stroked (4.85Q's op_0x393_attach_polyline@0x44d950,
    // gfx_object_attach_polyline_geometry@0x4eebb0). The points come from the two float arrays. A count under 2 traces
    // and changes nothing.
    private StepResult OpAttachPolyline(Instruction ins, int pc)
    {
        var a = ins.Args;
        int count = unchecked((int)Read(a[4]));
        if (count <= 1)
        {
            ReportScriptErrorTrace(ins, $"point count {count} is below 2; skipped",
                                   $"関数：ComDrawLine エラー：基点数{count}は不正です．");
            return StepResult.Next;
        }
        if (count > MaxScriptRunLength)
        {
            HaltReason ??= $"polyline-point-count-too-large:{count}";
            return StepResult.Halt;
        }
        VmAddress xs = BaseAddr(a[2]), ys = BaseAddr(a[3]);
        var points = new System.Numerics.Vector2[count];
        for (int index = 0; index < count; index++)
            points[index] = new System.Numerics.Vector2(
                BitConverter.Int32BitsToSingle(unchecked((int)ReadFloatCell(xs.Offset(index)))),
                BitConverter.Int32BitsToSingle(unchecked((int)ReadFloatCell(ys.Offset(index)))));
        float stroke = ReadFloat(a[5]);
        long brush = Read(a[1]);
        if (BrushSlotRefused(ins, brush) is { } refused) return refused;
        Gfx.AttachD2DPolyline(Read(a[0]), (int)brush, points, stroke);
        return StepResult.Next;
    }

    // 0x392 (brush): release the slot's brush (op 0x392@0x447460, d2d_release_brush@0x4c91c0).
    private StepResult OpReleaseBrush(Instruction ins, int pc)
    {
        long slot = Read(ins.Args[0]);
        if (BrushSlotRefused(ins, slot) is { } refused) return refused;
        Gfx.SetD2DBrush((int)slot, null);
        return StepResult.Next;
    }

    // 0x396 (handle)(cx)(cy)(sx)(sy): the drawing's scale, percentages, about (cx, cy) at once (op 0x396@0x453ed0,
    // gfx_object_set_draw_scale@0x4d8110).
    private StepResult OpSetDrawingScale(Instruction ins, int pc)
    {
        var a = ins.Args;
        float scaleX = Percent(a[3]), scaleY = Percent(a[4]);
        Gfx.SetDrawingScale(Read(a[0]), ReadFloat(a[1]), ReadFloat(a[2]), scaleX, scaleY);
        return StepResult.Next;
    }

    // 0x398 (handle)(x)(y): the drawing's translation, at once (4.85Q's op_0x398_set_drawing_translation@0x45df60,
    // gfx_object_set_draw_translation@0x4ef0c0).
    private StepResult OpSetDrawingTranslation(Instruction ins, int pc)
    {
        var a = ins.Args;
        float x = ReadFloat(a[1]), y = ReadFloat(a[2]);
        Gfx.SetDrawingTranslation(Read(a[0]), x, y);
        return StepResult.Next;
    }

    // 0x39b (handle)(delay ms)(duration ms)(x)(y): animate the drawing's translation (4.85Q's
    // op_0x39b_animate_drawing_translation@0x45e190, gfx_object_animate_draw_translation@0x4ef390).
    private StepResult OpAnimateDrawingTranslation(Instruction ins, int pc)
    {
        var a = ins.Args;
        float x = ReadFloat(a[3]), y = ReadFloat(a[4]);
        Gfx.AnimateDrawingTranslation(Read(a[0]), Read(a[1]), Read(a[2]), x, y);
        return StepResult.Next;
    }

    // 0x399 (handle)(delay ms)(duration ms)(cx)(cy)(sx)(sy): animate the drawing's scale (op 0x399@0x4540f0,
    // gfx_object_animate_draw_scale@0x4d8400).
    private StepResult OpAnimateDrawingScale(Instruction ins, int pc)
    {
        var a = ins.Args;
        float scaleX = Percent(a[5]), scaleY = Percent(a[6]);
        Gfx.AnimateDrawingScale(Read(a[0]), Read(a[1]), Read(a[2]), ReadFloat(a[3]), ReadFloat(a[4]), scaleX, scaleY);
        return StepResult.Next;
    }
}
