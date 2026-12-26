using System.Globalization;
using Ome.Engine.Model;
using Ome.Engine.Natives;

namespace Ome.Engine.Vm;

// The text opcodes of a build whose text lies in surfaces (TextRules.DrawsIntoSurfaces; AGE 0.87D's ops 0x6e to 0x7c,
// 0x8d, 0x8e and 0xfa; docs/engine-re.md, "The text of 0.87D" and "The waits of 0.87D"). The layouts, the cells and the
// drawing are SurfaceText's. This is what native's main loop (0x405fa0) does between them: it serves the wait that is
// on, asks for the keys and moves the script on. The handlers they share with SYS4 come here when the text native has a
// SurfaceText; the two opcodes of the choices stop the run on any other build, whose scripts run neither.
public sealed partial class VirtualMachine
{
    private const int FastForwardTrigger = 1 << InputBindings.FastForwardAction;
    private const int HandlerTrigger = 1 << AdvWaitCoroutineYieldAction;

    // The surface text's wait the engine thread is in: the window procedure's mouse goes by it.
    private SurfaceTextWait? _surfaceTextWait;

    // ---- a run (op 0x6e) ----

    // 0x6e (layout)(text): cell by cell at the glyph delay, or whole when that is 0 or the player skips.
    private StepResult ShowSurfaceText(SurfaceText surface, Instruction ins, int pc)
    {
        var a = ins.Args;
        if (LayoutSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        int layout = (int)Read(a[0]);
        Operand operand = a[1];
        int offset = operand.Type == T_STR ? (int)operand.Value : ins.Offset;
        string text = IsStr(operand) ? ReadStr(operand) : FullWidthInteger(unchecked((int)Read(operand)));
        if (AuthoredLineRepeats(operand, offset)) return StepResult.Halt;
        bool atOnce = _text.MessageGlyphDelayMilliseconds == 0 || AdvFastForwardActive;
        if (atOnce) surface.ShowRunAtOnce(layout, text);
        bool reveals = !atOnce && surface.PrepareRun(layout, text);
        _text.SurfaceRunShown(offset, text, _cur.Script.Name, _activeFrameNames.ToArray(), layout);
        if (reveals) RevealSurfaceText(surface, layout);
        return StepResult.Next;
    }

    /// <summary>An integer as op 0x6e writes it (0x40b9f0): in full-width digits.</summary>
    private static string FullWidthInteger(int value)
        => string.Concat(value.ToString(CultureInfo.InvariantCulture).Select(digit => (char)(digit + 0xfee0)));

    // Run-state 0x20000000: a cell each glyph delay, the first one a delay after the run began. Native sleeps the delay
    // before each cell, and the pass that serves it comes round on top; the port keeps to the delay on its own clock.
    // Action 6 held ends it, unless op 0x101 came since it was last let go. Native then goes on to the script with one
    // more cell shown and leaves the rest of the run out of the picture for good; the port shows the rest.
    private void RevealSurfaceText(SurfaceText surface, int layout)
    {
        long due = -1;
        bool served = WaitForSurfaceText(SurfaceTextWait.Reveal, now =>
        {
            _skip.ServiceRevealStart(InputBindings);
            if (AdvFastForwardActive) return null;
            // Each cell's delay is read as it begins: the menu can change it while the text comes out.
            if (due < 0) due = now + _text.MessageGlyphDelayMilliseconds;
            for (; now >= due; due += _text.MessageGlyphDelayMilliseconds)
                if (!surface.PublishNextCell(layout)) return null;
            return due;
        });
        if (!served || AdvFastForwardActive)
            while (surface.PublishNextCell(layout)) { }
    }

    // ---- the page's wait (op 0x72) and the wait without a page (op 0xfa) ----

    // 0x72 (layout)
    private StepResult WaitAtSurfaceTextPage(SurfaceText surface, Instruction ins)
    {
        if (LayoutSlotRefused(ins, Read(ins.Args[0])) is { } refused) return refused;
        _skip.EnterTextWait(InputBindings);
        DiscardHeldTriggersUnlessFastForward();
        if (_o.HaltAtWaitForInput) { HaltReason ??= "wait-for-input"; return StepResult.Halt; }
        // Under skip native arms nothing; the port still counts the page.
        if (!AdvFastForwardActive) _scene.SurfacePollPending = false;
        WaitAtSurfaceText(surface, SurfaceTextWait.Page, (int)Read(ins.Args[0]));
        _skip.PagePassed();
        return StepResult.Next;
    }

    // 0xfa: the page's wait without its picture. Under skip the bit is set all the same, and the main loop serves it
    // once the skip is over, wherever the script is by then (ServePendingSurfacePoll).
    private StepResult WaitAtSurfaceTextPoll(SurfaceText surface)
    {
        TakeHeldTriggers();
        if (_o.HaltAtWaitForInput) { HaltReason ??= "wait-for-input"; return StepResult.Halt; }
        if (AdvFastForwardActive) _scene.SurfacePollPending = true;
        else WaitAtSurfaceText(surface, SurfaceTextWait.Poll, layout: 0);
        return StepResult.Next;
    }

    /// <summary>The wait op 0xfa left behind under skip, before the instruction at <paramref name="pc"/>.</summary>
    private void ServePendingSurfacePoll(int pc)
    {
        _scene.SurfacePollPending = false;
        if (_text.Surface is not { } surface) return;
        _cur.Pc = pc - 1;   // a waiting frame's pc is past the instruction that waits
        WaitAtSurfaceText(surface, SurfaceTextWait.Poll, layout: 0);
    }

    // Run-state 0x80000000, and 0x40000000 for the picture that turns: until action 4 or 6. Action 5 runs the frame's
    // handlers inside the wait, which then goes on.
    private void WaitAtSurfaceText(SurfaceText surface, SurfaceTextWait wait, int layout)
    {
        bool turning = wait == SurfaceTextWait.Page && !AdvFastForwardActive && surface.BeginIndicator(layout);
        long turnedAt = -1;
        for (bool newPage = true; ; newPage = false)
        {
            bool handler = false;
            WaitForSurfaceText(wait, now =>
            {
                if (AdvFastForwardActive) return null;
                int triggers = TakeSurfaceTextTriggers();
                if ((triggers & (AdvanceTrigger | FastForwardTrigger)) != 0)
                {
                    if ((triggers & FastForwardTrigger) != 0)
                        _skip.StartPhysicalFastForwardFromLatchedTrigger(InputBindings);
                    return null;
                }
                if ((triggers & HandlerTrigger) != 0 && HasSurfaceTextHandler)
                {
                    handler = true;
                    return null;
                }
                if (!turning) return long.MaxValue;
                // The picture shows a period after the wait began, and the next one a period after it was drawn.
                if (turnedAt < 0) turnedAt = now;
                if (now - turnedAt >= surface.IndicatorPeriodMs)
                {
                    surface.DrawIndicator(layout);
                    turnedAt = now;
                }
                return turnedAt + Math.Max(1, surface.IndicatorPeriodMs);
            }, newPage);
            if (!handler) break;
            RunSurfaceTextHandlers();
        }
        if (turning) surface.EndIndicator(layout);
    }

    // The wait's edge poll. With message:RMouseEvent 1 the right button counts as action 6 as long as it is held.
    private int TakeSurfaceTextTriggers()
        => TakeHeldTriggers() | (InputBindings.FastForwardButtonHeld ? FastForwardTrigger : 0);

    private bool HasSurfaceTextHandler
        => _cur.CoroutineYieldHandlerA != -1 && _cur.Script.IndexByOffset.ContainsKey(_cur.CoroutineYieldHandlerA);

    // Action 5 at a wait: op 0x7b's first handler, whose op 0x7c leaves the frame in the hidden wait until any press, then
    // the second one, whose op 0x7c goes back to the wait. The scripts put the picture without its windows on the screen
    // in between. Op 0x7c also forgets which choice was highlighted.
    private void RunSurfaceTextHandlers()
    {
        RunWaitCallback(EnterCoroutineYieldHandlerA(_cur.Pc + 1, resumesTextWait: true));
        _scene.SurfaceChoice = -1;
    }

    // Op 0x7c with nothing to go back to.
    private void RefuseSurfaceTextResume(Instruction ins, int pc)
        => FatalScriptError(AgeBoxMessage.Script(string.Create(CultureInfo.InvariantCulture,
            $"不正な位置でEndHWLが呼び出されました。\nCOMMAND={ins.Opcode} DEPTH={Math.Max(0, _depth - 1)} ADDRESS={ins.Offset:X}")), pc);

    private bool WaitForSurfaceText(SurfaceTextWait wait, Func<long, long?> service, bool newPage = true)
    {
        SurfaceTextWait? outer = _surfaceTextWait;
        _surfaceTextWait = wait;
        try
        {
            return _waits.WaitForSurfaceText(wait, now =>
            {
                ApplyMenuToggles();   // the menu's command acts at once, whatever the scripts wait for
                return service(now);
            }, newPage);
        }
        finally
        {
            _surfaceTextWait = outer;
        }
    }

    // ---- the choices (ops 0x8d and 0x8e) ----

    // 0x8d (text)(target): one more choice. The twenty-first ends the program with a box.
    private StepResult OpAddTextChoice(Instruction ins, int pc)
    {
        if (_text.Surface is not { } surface) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        if (!surface.AddChoice(ReadStr(a[0]), unchecked((int)Read(a[1]))))
            FatalScriptError(AgeBoxMessage.Script(string.Create(CultureInfo.InvariantCulture,
                $"選択肢が多すぎます。\n選択肢は最大20までです。\nDEPTH={Math.Max(0, _depth - 1)} ADDRESS={ins.Offset:X}")), pc);
        return StepResult.Next;
    }

    // 0x8e (layout): draws the choices into the layout and waits until the player takes one, whose target runs next. The
    // skip ends, and presses made before it count (it drops none).
    private StepResult OpTakeTextChoice(Instruction ins, int pc)
    {
        if (_text.Surface is not { } surface) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        if (LayoutSlotRefused(ins, Read(a[0])) is { } refused) return refused;
        _skip.EndPhysicalFastForward();
        surface.ShowChoices((int)Read(a[0]));
        _scene.SurfaceChoice = -1;
        int? target = null;
        while (true)
        {
            bool handler = false;
            bool served = WaitForSurfaceText(SurfaceTextWait.Choice, _ =>
            {
                int triggers = TakeHeldTriggers();
                // 0x41c660: actions 0 and 2 move the highlight and stop at the ends; from none either takes the first.
                if ((triggers & 1) != 0) _scene.SurfaceChoice = Math.Max(0, _scene.SurfaceChoice - 1);
                if ((triggers & 4) != 0)
                    _scene.SurfaceChoice = Math.Min(surface.ChoiceCount - 1, _scene.SurfaceChoice + 1);
                surface.HighlightChoice(_scene.SurfaceChoice);
                if ((triggers & AdvanceTrigger) != 0)
                {
                    target = surface.TakeChoice(_scene.SurfaceChoice);
                    return target == null ? long.MaxValue : null;
                }
                if ((triggers & HandlerTrigger) == 0 || !HasSurfaceTextHandler) return long.MaxValue;
                handler = true;
                return null;
            });
            if (handler)
            {
                RunSurfaceTextHandlers();
                continue;
            }
            if (served || _stopAndReload.StopRequested || _stopAndReload.ReloadRequested) break;
            HaltReason ??= "text-choice";   // nobody is there to take one
            return StepResult.Halt;
        }
        return target is int offset ? StepResult.Jump(_cur.Script.IndexByOffset.GetValueOrDefault(offset, pc + 1))
                                    : StepResult.Next;
    }

    // ---- a stretch of time (ops 0xd1 and 0xd2) ----

    // 0xd1: the time from which op 0xd2 counts
    private StepResult OpMarkIntervalStart(Instruction ins, int pc)
    {
        _scene.IntervalMarkedAtMs = _waits.InputClockMilliseconds;
        return StepResult.Next;
    }

    // 0xd2 (ms): sleeps until that long after the mark, which moves to where the sleep ended. Under skip it does nothing.
    private StepResult OpSleepSinceMark(Instruction ins, int pc)
    {
        long interval = unchecked((int)Read(ins.Args[0]));
        if (AdvFastForwardActive) return StepResult.Next;
        // Native's timer starts at 0, long past.
        if (_scene.IntervalMarkedAtMs is long mark && mark + interval - _waits.InputClockMilliseconds is > 0 and var left)
            _waits.Sleep(left);
        _scene.IntervalMarkedAtMs = _waits.InputClockMilliseconds;
        return StepResult.Next;
    }

    // ---- the mouse ----

    /// <summary>
    /// AGE 0.87D's window procedure (0x4216d0). The left button is action 4 in the trigger mask while a wait polls it (a
    /// page, op 0xfa's poll, a choice, the hidden wait) or a timed sequence is under way, its callbacks included. The right
    /// one, at one of those waits, is action 5 with message:RMouseEvent 0 and holds action 6 down with 1; with 2 native
    /// opens its settings menu, which the port does not have yet. Any other press is lost: during a reveal, a sleep or
    /// a handler.
    /// </summary>
    public bool TryRouteWaitMouseButton(int physicalButton, bool pressed)
    {
        if (!InputBindings.Rules.WaitsTakeMouseButtons) return false;
        bool waits = _surfaceTextWait is SurfaceTextWait.Page or SurfaceTextWait.Poll or SurfaceTextWait.Choice
                     || _hiddenWindowWaiting || _scene.SurfacePollPending;
        if (physicalButton == 0)
        {
            if (pressed && _scene.TimedCallbacksUnderWay) _scene.TimedCallbacksClicked = true;
            else if (pressed && waits) HoldTriggers(AdvanceTrigger);
            return true;
        }
        if (physicalButton != 1) return true;
        if (!pressed)
        {
            if (!InputBindings.FastForwardButtonHeld) return true;
            InputBindings.FastForwardButtonHeld = false;
            OnPhysicalSkipInputChanged();
            return true;
        }
        if (!waits) return true;
        switch (_saves.ReadSetting("message", "RMouseEvent", 0))
        {
            case 0:
                HoldTriggers(HandlerTrigger);
                break;
            case 1:
                InputBindings.FastForwardButtonHeld = true;
                HoldTriggers(FastForwardTrigger);
                break;
        }
        return true;
    }
}
