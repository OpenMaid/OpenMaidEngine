using System.Threading;
using Ome.Engine.Hosting;

namespace Ome.Engine.Natives;

// The one place the waits block the engine thread (engine layering spec §5.3). Each wait is a turn of native's main
// loop: before it blocks it answers the frame turn the front end asked for (InputAndWaits.Turns.cs), and each time it
// wakes it pumps the front end's messages (its requests, its input, its movie frames), runs the engine tick unless it is
// modal, and answers the frame turn that woke it, so the frame shows what the tick did. A BGM fade, a delayed start or
// a duck release goes on while the VM waits, as native's main loop runs them while its interpreter is parked. A modal
// wait runs no tick: native's modal loops (a message box, AGERC's dialogs, a menu's loop) freeze its main loop
// (docs/engine-re.md, "A fade under the 終了 dialog stops, then catches up"). It still pumps the front end's messages
// and answers its frame turns, so the front end that holds it never waits on it. Every wait wakes on the frame signal,
// which is what the front end sets for each of them, and for op 0xd8's interval interrupt, a script that native's main loop
// runs on a timer whatever wait is on (docs/engine-re.md, "Op 0xd8's interval interrupt"). InputAndWaitsTests fails on a blocking call anywhere else in the
// native; a zero timeout only polls and is allowed.
//
// The waits are also where a load ends (memory check notes §2.6): each starts by asking the collection at a load whether
// the stretch since the engine thread last left a wait was one, before the wait's first frame turn presents.
public sealed partial class InputAndWaits
{
    /// <summary>The collection at a load (memory check notes §2.6), or null for none: the headless runs and the tests
    /// leave it out. Set before the engine thread starts.</summary>
    public LoadCollection? LoadCollection { get; set; }

    /// <summary>Block until <paramref name="handle"/> is set or <paramref name="timeoutMs"/> passes, then run the
    /// tick. A frame turn answered first returns at once, so the wait looks at its state before it blocks.</summary>
    private bool WaitAndTick(WaitHandle handle, int timeoutMs)
    {
        CollectAfterALoad();
        try
        {
            if (ServeFrameTurn()) return handle.WaitOne(0);
            bool signalled = Block(handle, UntilIntervalInterrupt(timeoutMs));
            PumpMessages();
            _tick.Service(ParkedOnEffectWait);
            RunIntervalInterrupt();
            ServeFrameTurn();
            return signalled;
        }
        finally
        {
            LoadCollection?.LeftWait();
        }
    }

    /// <summary>Block until one of <paramref name="handles"/> (the frame signal among them) is set or
    /// <paramref name="timeoutMs"/> passes, then run the tick.</summary>
    private int WaitAnyAndTick(WaitHandle[] handles, int timeoutMs = Timeout.Infinite)
    {
        CollectAfterALoad();
        try
        {
            if (ServeFrameTurn()) return WaitHandle.WaitTimeout;
            int index = WaitHandle.WaitAny(handles, UntilIntervalInterrupt(timeoutMs));
            PumpMessages();
            _tick.Service(ParkedOnEffectWait);
            RunIntervalInterrupt();
            ServeFrameTurn();
            return index;
        }
        finally
        {
            LoadCollection?.LeftWait();
        }
    }

    // The time a wait may block: up to the interval interrupt's next tick, if one is armed.
    private int UntilIntervalInterrupt(int timeoutMs)
    {
        if (_interpreter.IntervalInterruptDueAtMs is not { } due) return timeoutMs;
        return _clock.RealMillisecondsUntil(due, timeoutMs == Timeout.Infinite ? 50 : timeoutMs);
    }

    // The interrupt's script draws as any script does: a frame turn does not present in the middle of it.
    private void RunIntervalInterrupt()
    {
        if (_interpreter.IntervalInterruptDueAtMs is not { } due || _clock.NowMs < due) return;
        bool suspended = _burstSuspended;
        _burstSuspended = false;
        try
        {
            _interpreter.RunIntervalInterruptInWait();
        }
        finally
        {
            _burstSuspended = suspended;
        }
    }

    /// <summary>A modal wait: block without running the tick.</summary>
    private bool WaitModal(WaitHandle handle, int timeoutMs)
    {
        CollectAfterALoad();
        try
        {
            if (ServeFrameTurn()) return handle.WaitOne(0);
            bool signalled = Block(handle, timeoutMs);
            PumpMessages();
            ServeFrameTurn();
            return signalled;
        }
        finally
        {
            LoadCollection?.LeftWait();
        }
    }

    // A wait after a stretch of at least LoadCollection.LoadStretch without one: the collection runs here, before the
    // wait's frame turn presents what the load drew.
    // The pool of pixel arrays is emptied first: its arrays are kept only to be used again, and the collection is there
    // to start the next stretch of play from what is live (it fills again from the images let go after).
    private void CollectAfterALoad() =>
        LoadCollection?.AtWait(_releasePixelArrays ??= _graphics.PixelArrays.Clear);

    private Action? _releasePixelArrays;

    // Native run-state 0x400: op 0x21c's effect wait parks the interpreter (WaitForForegroundTransition holds its
    // graphics state for exactly that park). The tick runs the delayed starts under a statement block during it.
    private bool ParkedOnEffectWait => _scene.ForegroundGfx != null;

    // The frame signal wakes every wait: the front end sets it for a frame turn, its input, a request or a movie frame.
    private bool Block(WaitHandle handle, int timeoutMs)
    {
        if (ReferenceEquals(handle, _frameSignal)) return handle.WaitOne(timeoutMs);
        _blockHandles[0] = handle;   // [1] is the frame signal
        return WaitHandle.WaitAny(_blockHandles, timeoutMs) == 0;
    }
}
