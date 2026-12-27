using Ome.Engine.Diagnostics;
using Ome.Engine.Model;
using Ome.Engine.Natives;

namespace Ome.Engine.Vm;

/// <summary>
/// The interpreter's part of native set:CancelMesSkipOnClick (SYS4INI CANCELMESSKIPONCLICK). The press/release machine
/// on logical action 4 is the skip and auto native's (SkipAndAuto.ClickCancel.cs); adv_interpreter_tick@0x410fb0 runs
/// it before dispatching the next op, and a cancel also flushes the input triggers, sets message:ReadTextSkip to 0 and,
/// with value 2, queues CALLBACK_SETTING.BIN through script_launch_queue_enqueue@0x40f820. The native launch queue
/// suspends the current frame and runs the script in a reserved frame, refusing while a statement block is open (the
/// block's close dispatches it); the port runs it nested at the first instruction boundary outside a statement block.
/// </summary>
public sealed partial class VirtualMachine
{
    private bool AdvFastForwardActive => _skip.FastForwardActive;

    /// <summary>True while a completed action-4 click would cancel fast-forward instead of reaching hotspots.</summary>
    public bool IsMessageSkipClickCancelArmed => _skip.ClickCancelArmed;

    /// <summary>Latch an action-4 click trigger for the click-cancel state machine. False when the setting is off
    /// or fast-forward is inactive, in which case the click keeps its ordinary routing.</summary>
    public bool TryLatchMessageSkipCancelClick()
    {
        if (!_skip.TryLatchCancelClick()) return false;
        _waits.WakeInputCallbackService();
        return true;
    }

    /// <summary>The services native's tick runs before dispatching an op: the engine tick (EngineTick: the natives'
    /// timed work), the click-cancel machine (with CANCELMESSKIPONCLICK set), the shell native's queued menu commands,
    /// then any queued CALLBACK_SETTING.BIN or CALLBACK_WINDOW.BIN launch. Non-null only when the callback ends the enclosing
    /// frame. A queued launch waits while a statement block is open, and while a Lua script call runs (Lua scripting spec
    /// §10).</summary>
    private FrameOutcome? ServiceInstructionBoundary()
    {
        _tick.Service();
        if (_skip.ServiceClickCancel(InputBindings, _rules.Auto.CancelClick)) CancelMessageSkipFromClick();
        ApplyMenuToggles();
        // Native's launch queue runs one launched script at a time (ctx+0x86218): a callback queued while op 0xd8's
        // interrupt runs waits for it to exit.
        if (!MayLaunchScript) return null;
        if (_shell.TakeCallbackScript() is { } callback)
        {
            _callbackScriptsRunning++;
            try
            {
                return RunCallbackScript(callback);
            }
            finally
            {
                _callbackScriptsRunning--;
            }
        }
        return _callbackScriptsRunning == 0 ? ServiceIntervalInterrupt() : null;
    }

    private bool MayLaunchScript
        => !_tick.StatementBlockOpen && _modCalls == 0 && !_scene.IntervalInterruptRunning;

    /// <summary>The callback scripts the boundary runs (CALLBACK_SETTING.BIN, CALLBACK_WINDOW.BIN) that have not
    /// returned: native zeroes the run state while a launched script runs, so op 0xd8's interrupt does not tick.</summary>
    private int _callbackScriptsRunning;

    private void CancelMessageSkipFromClick()
    {
        _saves.Profile.ReadMessageSkipEnabled = false;
        _skip.CancelMessageSkipFromClick();
        if (_rules.Auto.CancelClick == SkipCancelClick.Press) return;
        _scene.QueuedInputCallbackMask = 0;   // input_flush_action_triggers
        FlushActionTriggers();
        if (_skip.Settings.CancelMessageSkipOnClick == 2) _shell.RequestSettingCallback();
    }

    private FrameOutcome? RunCallbackScript(string name)
    {
        Script? callback = _provider?.GetByName(name);
        if (callback == null) return null;
        if (_depth >= _o.CallDepthCap)
        {
            HaltReason ??= "call-depth-exceeded";
            return FrameOutcome.Halted;
        }
        int entry = callback.IndexByOffset.TryGetValue(0, out int ci) ? ci : 0;
        CallScriptDispatches++;
        _sink.Emit(TraceEvent.CallScript(callback.PackedId, callback.Name));
        FrameOutcome outcome = RunFrame(new ExecFrame(callback, entry), FrameCause.CallScript, callback.PackedId);
        return outcome switch
        {
            FrameOutcome.Halted => FrameOutcome.Halted,
            FrameOutcome.RootReload => FrameOutcome.RootReload,
            FrameOutcome.ExitRequested => FrameOutcome.ExitRequested,
            _ => null,
        };
    }
}
