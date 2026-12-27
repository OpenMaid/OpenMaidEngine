using Ome.Engine.Model;

namespace Ome.Engine.Vm;

// The text view (docs/engine-re.md, "The text view of 3.37C"): at a text wait the player pages back through the messages
// shown before, in the window itself. The history holds which message is viewed (AdvTextHistory.StepView) and the game's
// CALLBACK_TEXT draws it through ops 0x83 and 0x82. Every AGE build has it, but each SYS4 catalog turns the keys off
// (REDRAWTEXTONKEY=0), and only scripts of the SYS3 builds use op 0x84.
public sealed partial class VirtualMachine
{
    private const string TextViewScript = "CALLBACK_TEXT.BIN";
    private const int ViewNewerTrigger = 1 << 1, ViewOlderTrigger = 1 << 3;   // the Right and the Left key

    private bool _textViewOpen;       // run-state 0x100000: the engine runs adv_text_view_service_tick
    private bool _textViewPolling;    // ...and no callback of the view runs
    private int _textViewRequested;   // actions 1 and 3 that reached a polling text wait

    /// <summary>adv_input_service_poll (3.37C's 0x408f70): under set:ReDrawTextOnKey 1, action 3 or 1 at a polling text
    /// wait opens the text view, or is dropped while the wait's indicator is off. True when a text wait took it.</summary>
    public bool TryRequestTextView(int actionMask)
    {
        int asked = actionMask & (ViewNewerTrigger | ViewOlderTrigger);
        if (asked == 0 || !_advTextWaitPolling || !_o.RedrawTextOnKey) return false;
        _textViewRequested |= asked;
        _waits.WakeInputCallbackService();
        return true;
    }

    /// <summary>A text wait's turn for a key that opens the view. True when it was open.</summary>
    private bool ServiceRequestedTextView()
    {
        int asked = Take(ref _textViewRequested);
        if (asked == 0 || !_text.WaitIndicatorEnabled) return false;
        if ((asked & ViewOlderTrigger) != 0) ViewOlderText();
        else if (!ViewNewerText()) return false;
        RunInsideWait(ServeTextView);
        RearmAfterWaitCallback();
        return true;
    }

    // 0x84: the text view one message back (a negative operand), forward (a positive one) or to its end (0)
    private StepResult OpStepTextView(Instruction ins, int pc)
    {
        long direction = Read(ins.Args[0]);
        if (_scene.TextViewDirection == 0)
        {
            if (direction == 0)
            {
                // Native leaves the instruction's length 0 there and runs it again for ever.
                HaltReason ??= $"text-view: {At(ins)}: op 0x84 with 0 and no message viewed never ends in AGE";
                return StepResult.Halt;
            }
            if (direction < 0) ViewOlderText();
            else if (!ViewNewerText()) return StepResult.Next;
            ServeTextView();
            return StepResult.Next;
        }
        // From a control's callback while a message is viewed: at the end of the messages the view that the callback
        // returns to is over.
        if (direction < 0) ViewOlderText();
        else if (direction > 0) ViewNewerText();
        else
        {
            while (_text.History.StepView(1)) { }
            _scene.TextViewDirection = 0;
        }
        if (_scene.TextViewDirection == 0) _textViewOpen = false;
        RunTextViewScript();
        return StepResult.Next;
    }

    // Going back past the first message stays on it, and still counts as viewing.
    private void ViewOlderText()
    {
        _text.History.StepView(-1);
        _scene.TextViewDirection = -1;
    }

    private bool ViewNewerText()
    {
        bool viewing = _text.History.StepView(1);
        _scene.TextViewDirection = viewing ? 1 : 0;
        return viewing;
    }

    /// <summary>The viewed message is drawn, and adv_text_view_service_tick (3.37C's 0x408a50) serves the player until the
    /// view is over: a click on a control runs its callback and any other ends the view on the newest message, actions 3
    /// and 1 page, the controls' hover callbacks run, and every other trigger is dropped. The indicator holds still
    /// meanwhile.</summary>
    private void ServeTextView()
    {
        _textViewOpen = true;
        _text.SetTextViewOpen(true);
        try
        {
            RunTextViewScript();
            while (_textViewOpen && !_stopAndReload.StopRequested && !_stopAndReload.ReloadRequested)
            {
                RearmAfterWaitCallback();
                _textViewPolling = true;
                try
                {
                    _waits.WaitForTextView(() =>
                    {
                        _audio.PlayNextReplayedVoice();
                        return HasTextViewInput();
                    });
                }
                finally
                {
                    _textViewPolling = false;
                }
                if (!ServiceTextView()) break;
            }
        }
        finally
        {
            _textViewOpen = false;
            _text.SetTextViewOpen(false);
            _scene.Hotspots.PauseDispatch();
        }
    }

    private bool HasTextViewInput()
    {
        ApplyMenuToggles();
        return _heldTriggers != 0 || (_shell.CallbackPending && !_tick.StatementBlockOpen)
               || _stopAndReload.StopRequested || _stopAndReload.ReloadRequested
               || _scene.Hotspots.HasPendingTargets;
    }

    // One turn of the view. False when there was nothing to serve: a stand-in for the waits has no input to give.
    private bool ServiceTextView()
    {
        if (ServiceWaitSettingCallback()) return true;
        int triggers = TakeHeldTriggers();
        if ((triggers & AdvanceTrigger) != 0)
        {
            if (!_scene.Hotspots.Activate())
            {
                _text.History.ViewNewest();
                _scene.TextViewDirection = 0;
                _textViewOpen = false;
                RunTextViewScript();
                return true;
            }
        }
        else if ((triggers & (ViewOlderTrigger | ViewNewerTrigger)) != 0)
        {
            if ((triggers & ViewOlderTrigger) != 0) ViewOlderText();
            else if (!ViewNewerText()) _textViewOpen = false;
            RunTextViewScript();
            return true;
        }
        // A callback may open a page of its own, whose indicator turns.
        _text.SetTextViewOpen(false);
        try
        {
            return DispatchHotspotCallback(static () => { }) || triggers != 0;
        }
        finally
        {
            _text.SetTextViewOpen(_textViewOpen);
        }
    }

    // The hotspots' hover callbacks wait until the script is done.
    private void RunTextViewScript()
    {
        _scene.Hotspots.PauseDispatch();
        RunScriptInsideWait(TextViewScript);
    }
}
