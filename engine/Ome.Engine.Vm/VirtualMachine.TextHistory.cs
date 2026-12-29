using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Text;

namespace Ome.Engine.Vm;

public sealed partial class VirtualMachine
{
    // 0x1bb: HISTORY.BIN suppresses recording its own UI
    private StepResult OpSetTextHistoryRecording(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (Read(a[0]) is 0 or 1)
        {
            bool enabled = Read(a[0]) == 1;
            _text.History.SetRecordingEnabled(enabled);
            if (enabled) _text.EndTextHistoryPresentation(Gfx);
        }
        return StepResult.Next;
    }

    // 0x1d2: (metadata type, value)
    private StepResult OpAppendTextHistoryMetadata(Instruction ins, int pc)
    {
        var a = ins.Args;
        _text.History.AppendMetadata(Read(a[1]), Read(a[0]), _text.Style); return StepResult.Next;
    }

    // 0x1d0: cumulative delta from the latest retained boundary
    private StepResult OpStepTextHistory(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (_text.History.TryStepGroup((int)Read(a[2]), out var historyEntry))
        {
            Write(a[0], historyEntry.LayoutSlot);
            Write(a[1], historyEntry.FirstRecordIndex);
        }
        else
        {
            Write(a[0], -1);
            Write(a[1], -1);
        }
        return StepResult.Next;
    }

    // 0x83: redraw direction plus selected (layout, record)
    private StepResult OpQueryCurrentTextRedraw(Instruction ins, int pc)
    {
        var a = ins.Args;
        // The way the text view moved last, 0 outside it, and the message it shows, which is the newest outside it.
        // Kamidori's six callers discard the direction and feed the pair to 0x82.
        Write(a[0], _scene.TextViewDirection);
        if (_text.History.TryGetCurrentRedrawEntry(out var redrawEntry))
        {
            Write(a[1], redrawEntry.LayoutSlot);
            Write(a[2], redrawEntry.FirstRecordIndex);
        }
        else
        {
            Write(a[1], -1);
            Write(a[2], -1);
        }
        return StepResult.Next;
    }

    // 0x1c5 (out text)(layout)(record)(limit): the message that starts at the record, cut to the limit in full-width
    // characters. The layout is read and unused.
    private StepResult OpReadTextHistoryMessage(Instruction ins, int pc)
    {
        var a = ins.Args;
        string text = _text.History.MessageText(unchecked((int)Read(a[2])));
        int limit = unchecked((int)Read(a[3]));
        WriteStr(a[0], Utf16Characters ? Utf16Text.CutWithDots(text, limit)
                                       : Cp932Text.CutWithDots(text, limit, _memory.Encoding));
        return StepResult.Next;
    }

    // 0x2c2 (out text)(layout)(record)(limit)(flags)(ending): as 0x1c5, with the ruby the flags ask for and an ending of
    // its own. With an empty ending the text stays whole.
    private StepResult OpReadTextHistoryMessageMarked(Instruction ins, int pc)
    {
        var a = ins.Args;
        string text = _text.History.MessageText(unchecked((int)Read(a[2])), unchecked((int)Read(a[4])));
        string ending = ReadStr(a[5]);
        WriteStr(a[0], ending.Length == 0
            ? text
            : Utf16Characters ? Utf16Text.CutWithEnding(text, unchecked((int)Read(a[3])), ending)
            : Cp932Text.CutWithEnding(text, unchecked((int)Read(a[3])), ending, _memory.Encoding));
        return StepResult.Next;
    }

    // 0x1d1: rasterize/bind one retained group to a target layout
    private StepResult OpRenderTextHistory(Instruction ins, int pc)
    {
        var a = ins.Args;
        // The record index is tested first (an index outside the records skips the op); the layout slot is not, and slot
        // 0 is layout object 0 (text_history_render_records@0x4526c0 indexes the table itself).
        if (!HistoryRecordExists(Read(a[1]))) return StepResult.Next;
        if (LayoutSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        // Native History draws every record in the text manager's current style.
        ReplayGroupVoices((int)Read(a[1]), (int)Read(a[2]));
        _text.RenderHistoryGroup(Gfx, (int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), Read(a[3]), Read(a[4]));
        return StepResult.Next;
    }

    // 0x82: draw an ordinary ADV group again at its records' rectangles
    private StepResult OpRedrawRetainedTextGroup(Instruction ins, int pc)
    {
        var a = ins.Args;
        // As op 0x1d1: the record index is tested first, and slot 0 is layout object 0
        // (text_redraw_retained_group@0x451530).
        if (!HistoryRecordExists(Read(a[1]))) return StepResult.Next;
        if (LayoutSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        ReplayGroupVoices((int)Read(a[1]), (int)Read(a[2]));
        _text.RedrawGroup(Gfx, (int)Read(a[0]), (int)Read(a[1]), (int)Read(a[2]), Read(a[3]), Read(a[4]));
        return StepResult.Next;
    }

    // Flag 8 of both ops: the group is heard again.
    private void ReplayGroupVoices(int firstRecordIndex, int flags)
        => _audio.ReplayVoices((flags & 8) != 0 ? _text.History.GroupVoices(firstRecordIndex, flags) : []);

    private bool HistoryRecordExists(long record) => record >= 0 && record < _text.History.Records.Count;

    /// <summary>Ops 0x1d3 and 0x1d4 find nothing for a record index past the last record. A negative one is refused
    /// the same way, or, where the build does not test its sign (<see cref="Text.TextRules.HistoryLookupTestsSign"/>),
    /// ends the process in a checked subscript: the run halts.</summary>
    private StepResult? NegativeHistoryRecordRefused(Instruction ins, long record)
    {
        if (record >= 0 || _rules.Text.HistoryLookupTestsSign) return null;
        HaltReason ??= $"index-out-of-range: {At(ins)}: history record {record} is negative, where AGE's checked "
                       + "subscript ends the process";
        return StepResult.Halt;
    }

    // 0x1d3: operand 3 is accepted but ignored natively
    private StepResult OpFindTextHistoryValue(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (NegativeHistoryRecordRefused(ins, Read(a[3])) is { } refused) return refused;
        bool found = _text.History.TryFindMetadata((int)Read(a[3]), Read(a[4]), out long value);
        Write(a[0], found ? 1 : 0);
        Write(a[1], value);
        return StepResult.Next;
    }

    // 0x1d4: operand 3 is accepted but ignored natively
    private StepResult OpFindTextHistoryPair(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (NegativeHistoryRecordRefused(ins, Read(a[3])) is { } refused) return refused;
        _text.History.TryFindVoicePair((int)Read(a[3]), out long voiceId, out long voiceArgument);
        Write(a[0], voiceId);
        Write(a[1], voiceArgument);
        return StepResult.Next;
    }

    // 0x2f3 (AGE 4.45D): op 0x1d4 for one voice. Operands 1 to 3 receive the group's last voice record of the voice in
    // operand 6 (its id, argument and pan; -1, -1 and 0 when there is none); operand 4 is read and unused, as 0x1d4's
    // third, and operand 5 is the record index (op_0x2f3_find_text_history_voice_pair@0x430470).
    private StepResult OpFindTextHistoryVoicePair(Instruction ins, int pc)
    {
        var a = ins.Args;
        if (NegativeHistoryRecordRefused(ins, Read(a[4])) is { } refused) return refused;
        _text.History.TryFindVoicePair((int)Read(a[4]), unchecked((int)Read(a[5])), out long voiceId,
                                       out long voiceArgument, out int voicePan);
        Write(a[0], voiceId);
        Write(a[1], voiceArgument);
        Write(a[2], voicePan);
        return StepResult.Next;
    }

    // 0x85: bound the backlog to the current ordinary ADV block
    private StepResult OpClearTextHistory(Instruction ins, int pc)
    {
        _text.History.Clear(); return StepResult.Next;
    }
}
