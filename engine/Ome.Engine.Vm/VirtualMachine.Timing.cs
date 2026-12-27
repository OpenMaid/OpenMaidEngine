using Ome.Engine.Diagnostics;
using Ome.Engine.Model;
using Ome.Engine.Natives;

namespace Ome.Engine.Vm;

public sealed partial class VirtualMachine
{
    // Of two entries with one deadline the lower priority runs first. Op 0xd4 gives 100 (0x41e5e0).
    private readonly record struct TimedCallback(int DeadlineMs, int Priority, int PrimaryOffset, int CatchUpOffset);

    private void ResetTimedCallbackSequence()
    {
        _scene.TimedCallbacks.Clear();
        _scene.TimedCallbackCursor = 0;
        _scene.TimedCallbackStartedAtMs = 0;
        _scene.TimedCallbackAbortOffset = -1;
        _scene.TimedCallbackGuard = null;
    }

    private StepResult OpGetMonotonicTimeMs(Instruction ins, int pc)
    {
        var a = ins.Args;
        Write(a[0], unchecked((int)_waits.InputClockMilliseconds)); return StepResult.Next;
    }

    // 0xc8 (duration) — the waits sleep duration ms; headless stand-ins return at once (parity). Frame pacing.
    private StepResult OpSleep(Instruction ins, int pc)
    {
        var a = ins.Args;
        // sleep_op_0xc8@0x420ec0 arms nothing while ADV fast-forward (run-state 0x08000000) is active.
        if (AdvFastForwardActive) return StepResult.Next;
        _waits.Sleep(Read(a[0])); return StepResult.Next;
    }

    // 0xd8 (interval ms, frame slot): arm the interval interrupt (op_0xd8_arm_interval_interrupt; AGE 4.72 0x4626d0, the
    // same code as 4.60B's 0x421aa0): sleep_timer_arm on its own timer (an interval of 0 is 1), run-state 0x1000, and the
    // slot. The instruction boundary then runs the slot (ServiceIntervalInterrupt). Op 0xd9 disarms it. Arming again
    // restarts the timer, and a slot with no script raises its error only when the timer ticks.
    private StepResult OpArmIntervalInterrupt(Instruction ins, int pc)
    {
        var a = ins.Args;
        int interval = unchecked((int)Read(a[0]));
        _scene.IntervalInterruptPeriodMs = interval == 0 ? 1 : interval;
        _scene.IntervalInterruptArmedAtMs = _waits.InputClockMilliseconds;
        _scene.IntervalInterruptNextTick = 1;
        _scene.IntervalInterruptSlot = unchecked((int)Read(a[1]));
        _scene.IntervalInterruptArmed = true;
        return StepResult.Next;
    }

    /// <summary>
    /// Op 0xd8's interrupt, which native's main loop polls before each op and before it serves a wait (AGE 4.72
    /// 0x438c73, AGE 3.21F 0x40b5f0): outside a statement block and fast-forward, while armed and no launched script runs, a tick of its
    /// timer enqueues the slot on the script launch queue, whose dispatcher restarts the preloaded frame slot from its
    /// entry and runs it to its exit (docs/engine-re.md, "Op 0xd8's interval interrupt"). The port runs it nested at
    /// the boundary, so one instruction of the interrupted frame runs before the next tick is polled, as native's
    /// run-state 0x800 makes it. A slot with no script raises 「この階層にはファイルが読み込まれていません．Depth=n」 with
    /// the fatal box (flags 0x10001).
    /// </summary>
    private FrameOutcome? ServiceIntervalInterrupt()
    {
        if (!_scene.IntervalInterruptArmed || _scene.IntervalInterruptRunning || AdvFastForwardActive) return null;
        if (!IntervalInterruptTicked(_waits.InputClockMilliseconds)) return null;
        int slot = _scene.IntervalInterruptSlot;
        if (!_scene.PreloadedScriptSlots.TryGetValue(slot, out var loaded))
            FatalScriptError(AgeBoxMessage.Keyed(AgeBoxText.EmptyScriptSlot,
                slot.ToString(System.Globalization.CultureInfo.InvariantCulture)), _cur.Pc);
        if (_depth >= _o.CallDepthCap)
        {
            HaltReason ??= "call-depth-exceeded";
            return FrameOutcome.Halted;
        }
        CallScriptDispatches++;
        _sink.Emit(TraceEvent.CallScript(loaded!.ScriptId, loaded.Frame.Script.Name));
        loaded.Frame.CallStack.Clear();
        loaded.Frame.EmitSeen.Clear();
        loaded.Frame.Pc = EntryIndex(loaded.Frame.Script);
        Scene scene = _scene;
        scene.IntervalInterruptRunning = true;
        FrameOutcome outcome;
        try
        {
            outcome = RunFrame(loaded.Frame, FrameCause.CallScript, loaded.ScriptId);
        }
        finally
        {
            scene.IntervalInterruptRunning = false;
        }
        return outcome switch
        {
            FrameOutcome.Halted or FrameOutcome.RootReload or FrameOutcome.ExitRequested => outcome,
            _ => null,
        };
    }

    /// <summary>The interrupt's next tick, for the waits, which it runs in as between two instructions. Null where the
    /// boundary would not run it either.</summary>
    long? IInterpreterInput.IntervalInterruptDueAtMs
        => _scene.IntervalInterruptArmed && _scene.IntervalInterruptPeriodMs > 0 && MayLaunchScript
           && _callbackScriptsRunning == 0 && !AdvFastForwardActive
            ? _scene.IntervalInterruptArmedAtMs
              + unchecked(_scene.IntervalInterruptNextTick * _scene.IntervalInterruptPeriodMs) + 1L
            : null;

    void IInterpreterInput.RunIntervalInterruptInWait()
    {
        if (((IInterpreterInput)this).IntervalInterruptDueAtMs == null) return;
        // The waiting instruction neither calls the script nor ends what it ends (VirtualMachine.OpcodeFlow.cs).
        long loops = _loopsEntered;
        FrameOutcome? outcome = ServiceIntervalInterrupt();
        _loopsEntered = loops;
        if (outcome == null) return;
        // That instruction is not over, so the end has to leave the wait, as a wait's callback does (RunWaitCallback).
        _endedByInterrupt = outcome != FrameOutcome.Halted;   // the check does not look at a halt
        throw outcome switch
        {
            FrameOutcome.RootReload => new RootReloadRequestedException(),
            FrameOutcome.ExitRequested => new ProcessExitRequestedException(),
            _ => new VmHaltException(),
        };
    }

    /// <summary>sleep_timer_elapsed_ticks (AGE 4.72 0x4979f0) on op 0xd8's timer: a tick once the elapsed time passes
    /// the next tick's time, after which the next tick is the one after the elapsed time, on the grid of the arm
    /// time (late ticks are dropped). Native's 32-bit arithmetic.</summary>
    private bool IntervalInterruptTicked(long now)
    {
        int period = _scene.IntervalInterruptPeriodMs;
        if (period <= 0) return false;
        int elapsed = unchecked((int)(now - _scene.IntervalInterruptArmedAtMs));
        if (unchecked(_scene.IntervalInterruptNextTick * period - elapsed) >= 0) return false;
        _scene.IntervalInterruptNextTick = elapsed / period + 1;
        return true;
    }

    // Op 0xce's own interval timer (sleep_timer_arm on AGE 4.45D's ctx+0x68e00: start +0x14, interval +0x18), apart
    // from op 0xc8's (+0x68dc8) and op 0xcc's (+0x68de4).
    private int _timedCatchUpIntervalMs;
    private long _timedCatchUpArmedAtMs;

    // 0xce (interval ms, on-time target, catch-up target): register the engine's one timed catch-up callback, owned by
    // the running script, and start its timer (op_0xce_register_timed_catchup_callback; AGE 4.45D 0x421090, the same
    // code as 4.24J's 0x420fd0). sleep_timer_arm takes an interval of 0 as 1. A registration from any frame replaces
    // the earlier one.
    private StepResult OpRegisterTimedCatchUpCallback(Instruction ins, int pc)
    {
        var a = ins.Args;
        _scene.TimedCatchUpOnTimeTarget = unchecked((int)Read(a[1]));
        _scene.TimedCatchUpLateTarget = unchecked((int)Read(a[2]));
        _scene.TimedCatchUpOwner = _cur.Script;
        int interval = unchecked((int)Read(a[0]));
        _timedCatchUpIntervalMs = interval == 0 ? 1 : interval;
        _timedCatchUpArmedAtMs = _waits.InputClockMilliseconds;
        return StepResult.Next;
    }

    /// <summary>The most catch-up runs op 0xcf queues after the first: its loop stops at a count of 128.</summary>
    private const int MaxQueuedCatchUps = 127;

    // 0xcf (op_0xcf_dispatch_timed_catchup_callback; AGE 4.45D 0x41a830, the same code as 4.24J's 0x417f80). Once the
    // interval has passed (at once under fast-forward) it restarts the timer and pushes the following pc, as a call
    // does. Within two intervals it runs the on-time target; a -1 target pops the pc again. Later, it runs the catch-up
    // target instead, once for each further whole interval (at most 128 runs), then the on-time target, then returns
    // here: it pushes the on-time target and the further catch-ups as returns. A -1 catch-up target drops those and
    // runs nothing, but leaves the first pc pushed, so the frame's next ret comes back here. A target registered by
    // another script raises Depth with the pc still pushed: with the raw script ids on time (「Depth が不正です %d !=
    // %d」), with their names late.
    private StepResult OpDispatchTimedCatchUpCallback(Instruction ins, int pc)
    {
        long now = _waits.InputClockMilliseconds;
        int elapsed = unchecked((int)(now - _timedCatchUpArmedAtMs));
        int interval = _timedCatchUpIntervalMs;
        if (elapsed < interval && !AdvFastForwardActive) return StepResult.Next;
        int catchUps = TimedCatchUps(elapsed, interval);
        // AGE 0.87D's scripts keep the time past the last whole interval; every SYS4 build starts again at this moment.
        _timedCatchUpArmedAtMs = InputBindings.Rules.CatchUpKeepsTime && elapsed >= interval && catchUps <= MaxQueuedCatchUps
            ? now - (elapsed - (catchUps + 1) * interval)
            : now;
        // Native's reset leaves the owner -1, which is no frame's, and keeps the targets; the port's scene starts again
        // with no registration, so until op 0xce runs only the timer restarts.
        if (_scene.TimedCatchUpOwner is not { } owner) return StepResult.Next;
        _cur.CallStack.Add(pc + 1);
        if (catchUps == 0)
        {
            int onTime = _scene.TimedCatchUpOnTimeTarget;
            if (onTime == -1)
            {
                _cur.CallStack.RemoveAt(_cur.CallStack.Count - 1);
                return StepResult.Next;
            }
            if (!IsSameScript(owner, _cur.Script))
                return StepResult.Jump(RaiseInstructionScriptError(DepthIdError(owner), pc));
            return TryTimedCatchUpTarget(onTime, out int target) ? StepResult.Jump(target) : StepResult.Halt;
        }
        if (!IsSameScript(owner, _cur.Script))
            return StepResult.Jump(RaiseInstructionScriptError(DepthError(owner), pc));
        int late = _scene.TimedCatchUpLateTarget;
        if (late == -1) return StepResult.Next;
        if (!TryTimedCatchUpTarget(_scene.TimedCatchUpOnTimeTarget, out int onTimeReturn)
            || !TryTimedCatchUpTarget(late, out int catchUp))
            return StepResult.Halt;
        _cur.CallStack.Add(onTimeReturn);
        for (int run = 1; run < catchUps; run++) _cur.CallStack.Add(catchUp);
        return StepResult.Jump(catchUp);
    }

    // How many times op 0xcf runs the catch-up target before the on-time one: none within two intervals, then one more
    // for each interval that `elapsed` less one still exceeds. Under InputRules.CatchUpKeepsTime, one for each whole
    // interval past the first.
    private int TimedCatchUps(int elapsed, int interval)
    {
        if (elapsed < unchecked(interval * 2)) return 0;
        if (InputBindings.Rules.CatchUpKeepsTime)
            return interval <= 0 ? MaxQueuedCatchUps + 1 : System.Math.Min(elapsed / interval - 1, MaxQueuedCatchUps + 1);
        int queued = 0;
        for (int remaining = unchecked(elapsed - interval); interval < remaining && queued < MaxQueuedCatchUps; queued++)
            remaining = unchecked(remaining - interval);
        return queued + 1;
    }

    // Native moves the frame's pc to the target's dword offset unchecked; the port stops at one that is no instruction's.
    private bool TryTimedCatchUpTarget(int offset, out int target)
    {
        if (_cur.Script.IndexByOffset.TryGetValue(offset, out target)) return true;
        HaltReason ??= $"timed-catchup-target-not-an-instruction:{offset:#x}";
        return false;
    }

    // 0xd3: clear the engine-wide relative schedule
    private StepResult OpBeginTimedCallbackSequence(Instruction ins, int pc)
    {
        ResetTimedCallbackSequence();
        return StepResult.Next;
    }

    // 0xd4: (interval ms, count, on-time PC, catch-up PC)
    private StepResult OpAppendRelativeTimedCallbacks(Instruction ins, int pc)
    {
        var a = ins.Args;
        return AppendTimedCallbacks(-1, Read(a[0]), Read(a[1]), priority: 100, Read(a[2]), Read(a[3]));
    }

    // 0xd6 (op_0xd6_append_timed_callbacks, 3.37C 0x41e700): (start ms or below 0, interval ms, count, priority, on-time
    // PC, catch-up PC). The first entry of a start stands at it, whatever was added before; without a start each entry
    // stands an interval after the last one, as op 0xd4's do.
    private StepResult OpAppendTimedCallbacks(Instruction ins, int pc)
    {
        var a = ins.Args;
        return AppendTimedCallbacks(Read(a[0]), Read(a[1]), Read(a[2]), Read(a[3]), Read(a[4]), Read(a[5]));
    }

    private StepResult AppendTimedCallbacks(long startMs, long intervalMs, long count, long priority, long primaryOffset,
                                            long catchUpOffset)
    {
        List<TimedCallback> entries = _scene.TimedCallbacks;
        int entryCount = System.Math.Max(0, unchecked((int)count));
        if (entryCount > MaxScriptRunLength - entries.Count)
        {
            HaltReason ??= $"timed-callback-count-too-large:{entryCount}";
            return StepResult.Halt;
        }
        int start = unchecked((int)startMs);
        for (int i = 0; i < entryCount; i++)
        {
            long deadline = start >= 0 ? start + i * intervalMs
                : (entries.Count == 0 ? 0 : entries[^1].DeadlineMs) + intervalMs;
            entries.Add(new TimedCallback(unchecked((int)deadline), unchecked((int)priority),
                                          unchecked((int)primaryOffset), unchecked((int)catchUpOffset)));
        }
        return StepResult.Next;
    }

    /// <summary>Within this many milliseconds of an entry's deadline the sequence's tick sleeps the rest and runs the
    /// entry; before that it polls and comes round again (the <c>0x32</c> of timed_callback_sequence_tick).</summary>
    private const int TimedCallbackDueMs = 50;

    /// <summary>How long the port waits between two polls of an entry that is not due. Native polls about once a
    /// millisecond (AGE 0.87D without a pause); a key or a click lasts longer than this. The SYS4 games' sequences never
    /// come here: op 0xd4's literal intervals are 33 ms at most in all 13 games' scripts (checked 2026-12-05).</summary>
    private const int TimedCallbackPollMs = 10;

    // 0xd5: dispatch each scheduled local callback, resuming here after ret.
    //
    // One step of this op is one entry's ticks (timed_callback_sequence_tick, 4.24J @0x408170 and 4.85Q @0x446b60; AGE
    // 0.87D has it inside its main loop, 0x405fa0). A tick polls the input first, and a trigger moves the frame to the
    // abort pc. Then it looks at the entry, trigger or not: 50 ms or more before the deadline it ends there; nearer, it
    // sleeps the rest and runs the entry's callback, whose ret goes back to the frame's pc. So an abort that comes
    // just before an entry still runs that entry, and the callback then returns to the abort pc. Nothing polls after the
    // short sleep, nor once only the sentinel is left.
    private StepResult OpRunTimedCallbackSequence(Instruction ins, int pc)
    {
        var a = ins.Args;
        // op_0xd5_handler@0x421090 starts the sequence when its cursor is 0: it records the abort pc and the
        // running script as the guard (+0x5f6b8) and starts the clock.
        if (_scene.TimedCallbackCursor == 0)
        {
            if (!InputBindings.Rules.SequencesPollHeldInput) FlushActionTriggers();
            _scene.TimedCallbackStartedAtMs = _waits.InputClockMilliseconds;
            _scene.TimedCallbackAbortOffset = unchecked((int)Read(a[0]));
            _scene.TimedCallbackGuard = _cur.Script;
            _scene.TimedCallbacksUnderWay = true;
            NativeSort.Sort(_scene.TimedCallbacks, static (one, other) => one.DeadlineMs < other.DeadlineMs
                || one.DeadlineMs == other.DeadlineMs && one.Priority < other.Priority);
        }
        // Native op 0xd5 stops at last_index rather than count. The final entry is a
        // look-ahead sentinel: it supplies the next deadline for the preceding event but
        // is not itself dispatched.
        if (_scene.TimedCallbackCursor >= _scene.TimedCallbacks.Count - 1)
        {
            _scene.TimedCallbacksUnderWay = false;
            return StepResult.Next;
        }
        // AGE 0.87D's main loop serves no sequence while the player skips. It runs this op again and again, which starts
        // the clock anew each time while the cursor is 0.
        if (InputBindings.Rules.SequencesPollHeldInput && AdvFastForwardActive)
        {
            _waits.WaitForTimedCallbackDeadline(TimedCallbackPollMs);
            return StepResult.Jump(pc);
        }

        var callback = _scene.TimedCallbacks[_scene.TimedCallbackCursor];
        int resume = pc;
        long elapsedMs = _waits.InputClockMilliseconds - _scene.TimedCallbackStartedAtMs;
        // The polls are counted as well as timed, so that a host whose clock stands still comes to the entry too.
        for (long left = callback.DeadlineMs - elapsedMs; ;
             left = System.Math.Min(left - TimedCallbackPollMs, callback.DeadlineMs - elapsedMs))
        {
            bool aborted = TryAbortTimedCallbackSequence(out int abortTarget);
            if (aborted) resume = abortTarget;
            if (left < TimedCallbackDueMs) break;
            if (aborted) return StepResult.Jump(resume);
            _waits.WaitForTimedCallbackDeadline(TimedCallbackPollMs);
            elapsedMs = _waits.InputClockMilliseconds - _scene.TimedCallbackStartedAtMs;
        }
        if (elapsedMs < callback.DeadlineMs) _waits.WaitForTimedCallbackDeadline(callback.DeadlineMs - elapsedMs);

        // Native compares the following deadline with the time it read before that sleep.
        bool fellBehind = _scene.TimedCallbackCursor + 1 < _scene.TimedCallbacks.Count
            && _scene.TimedCallbacks[_scene.TimedCallbackCursor + 1].DeadlineMs < elapsedMs;
        int targetOffset = fellBehind ? callback.CatchUpOffset : callback.PrimaryOffset;
        // The schedule is engine-wide, so a frame that runs op 0xd5
        // while another script's sequence is under way dispatches that script's entry. When the guard is
        // another script, AGE raises Depth before the cursor moves; op 0xd5 recorded length 0, so 再試行 and
        // 無視 both run it again and the error repeats until 中止.
        if (targetOffset != -1 && _scene.TimedCallbackGuard is { } guard && !IsSameScript(guard, _cur.Script))
            return StepResult.Jump(RaiseInstructionScriptError(DepthError(guard), pc, ignoreSkipsInstruction: false));
        _scene.TimedCallbackCursor++;
        if (targetOffset < 0 || !_cur.Script.IndexByOffset.TryGetValue(targetOffset, out int target))
            return StepResult.Jump(resume);
        _cur.CallStack.Add(resume);
        return StepResult.Jump(target);
    }

    /// <summary>The poll at the head of a sequence's tick: any trigger moves the frame to the abort pc (op 0xd5's
    /// operand, recorded at cursor 0); with no abort pc (-1: 16 of Himegari's 17 sequences, 14 of Kamidori's 15) it is
    /// dropped. The SYS4 builds take the input latch; AGE 0.87D asks which actions are held, and takes a left click made
    /// since the last poll (<see cref="InputRules.SequencesPollHeldInput"/>, <see cref="TryRouteWaitMouseButton"/>).
    /// </summary>
    private bool TryAbortTimedCallbackSequence(out int target)
    {
        target = -1;
        bool triggered;
        if (InputBindings.Rules.SequencesPollHeldInput)
        {
            triggered = _scene.TimedCallbacksClicked || InputBindings.PollActionMask() != 0;
            _scene.TimedCallbacksClicked = false;
        }
        else triggered = TakeHeldTriggers() != 0;
        if (!triggered || _scene.TimedCallbackAbortOffset == -1) return false;
        _scene.TimedCallbacksUnderWay = false;
        return _cur.Script.IndexByOffset.TryGetValue(_scene.TimedCallbackAbortOffset, out target);
    }
}
