namespace Ome.Engine.Natives;

/// <summary>
/// What the input and waits native asks of the interpreter when it routes a device's input (engine layering spec §5.4,
/// rule 2: the native defines the interface, the interpreter implements it). The hotspot records, the callback frames
/// and the coroutine yield are the interpreter's; the native decides, as age_main_window_proc and the ADV services do,
/// which of them an input reaches.
/// </summary>
public interface IInterpreterInput
{
    /// <summary>The WM_MOUSEMOVE path: the native cursor coordinate, and the hover it changes.</summary>
    void UpdatePointer(int x, int y);
    /// <summary>One native mouse-button bit (left 0x1, right 0x2), which op 0x108 reads.</summary>
    void UpdateMouseButtonState(int bit, bool pressed);
    /// <summary>A physical mouse button through the script's bindings: the logical action, or -1.</summary>
    int UpdatePhysicalMouseButtonState(int physicalButton, bool pressed);
    /// <summary>A Win32 virtual key through the script's bindings: the logical action, or -1.</summary>
    int UpdateKeyboardVirtualKeyState(int virtualKey, bool pressed);
    /// <summary>A joystick button through the script's bindings: the mask of logical actions.</summary>
    int UpdateJoystickButtonState(int physicalButton, bool pressed);
    /// <summary>A joystick axis, 0 to 5 (X, Y, Z, R, U, V; the directions read 0 and 1), from -1 to 1.</summary>
    void UpdateJoystickAxisState(int axis, double value);
    /// <summary>The joystick's POV in hundredths of a degree clockwise from up, or 0xffff when it is not pressed
    /// (<c>JOYINFOEX.dwPOV</c>).</summary>
    void UpdateJoystickPovState(int hundredthsOfDegree);
    /// <summary>The direction actions the joystick has moved into since the last call, as triggers.</summary>
    int TakeJoystickDirectionTriggers();
    /// <summary>The application became active or inactive (WM_ACTIVATEAPP), which AGE 4.82J's pad polls test
    /// (<see cref="Model.InputRules.PadLimits"/>).</summary>
    void UpdateApplicationActive(bool active);
    /// <summary>Route one WM_MOUSEWHEEL delta as age_main_window_proc and the ADV services do.</summary>
    MouseWheelOutcome ApplyMouseWheel(int delta, bool advanceMessageOnWheel, bool textRevealing);
    /// <summary>Route one WM_MOUSEHWHEEL delta as AGE 4.38D's age_main_window_proc does.</summary>
    MouseWheelOutcome ApplyMouseHorizontalWheel(int delta);

    /// <summary>An ADV text wait polls input with no hotspot callback running (native run-state 0x80000000).</summary>
    bool IsAdvTextWaitPolling { get; }

    /// <summary>Latch triggers for an ADV coroutine yield (hide window), which no input service polls.</summary>
    bool TryLatchAdvCoroutineYieldTrigger(int actionMask);
    /// <summary>Latch an action-4 click for the fast-forward click cancel.</summary>
    bool TryLatchMessageSkipCancelClick();

    /// <summary>A mouse button changed on a build whose waits take the buttons themselves
    /// (<see cref="Model.InputRules.WaitsTakeMouseButtons"/>), which hands a press to the wait or the timed sequence that
    /// runs, or drops it. False on every other build: the button goes on to its action.</summary>
    bool TryRouteWaitMouseButton(int physicalButton, bool pressed);
    /// <summary>Queue the callback of the first armed hotspot bound to an action in the mask.</summary>
    bool TryActivateInputActions(int actionMask);

    /// <summary>When op 0xd8's interval interrupt ticks next, on the engine clock, or null while none may run. A wait
    /// wakes for it.</summary>
    long? IntervalInterruptDueAtMs => null;
    /// <summary>Run op 0xd8's interval interrupt inside a wait, if its timer has ticked: native's main loop asks the timer
    /// before it serves whatever wait is on.</summary>
    void RunIntervalInterruptInWait() { }
    /// <summary>Queue the activation callback of the armed hotspot under the pointer.</summary>
    bool TryActivatePointer(int x, int y);
    /// <summary>At a polling text wait, ask for the frame's coroutine yield (action 5: hide window).</summary>
    bool TryRequestAdvWaitCoroutineYield();
    /// <summary>At a polling text wait, page through the messages shown before (actions 3 and 1, under
    /// set:ReDrawTextOnKey).</summary>
    bool TryRequestTextView(int actionMask);
    /// <summary>Hold triggers in native's input latch while nothing polls it.</summary>
    void HoldTriggers(int actionMask);
    /// <summary>input_latch_mouse_click: a flush that found a mouse button down armed a one-shot suppressor, and the
    /// next click clears it instead of latching. True means this click is that one.</summary>
    bool TryConsumeClickSuppressor();
    /// <summary>Apply the menu commands and the 設定 values the shell native has queued. Native's window procedure runs
    /// them as they come, whatever the scripts wait for, so the engine thread asks for this wherever it takes the front
    /// end's messages.</summary>
    void ApplyMenuRequests();
}

/// <summary>Where <see cref="IInterpreterInput.ApplyMouseWheel"/> sent one wheel delta.</summary>
public enum MouseWheelOutcome
{
    /// <summary>Accumulated for op 0x10d.</summary>
    Accumulated,
    /// <summary>Queued the hotspot callback bound to the wheel's logical action.</summary>
    Activated,
    /// <summary>The wheel advances the page or finishes the text reveal, as a click does.</summary>
    Advance,
    /// <summary>Consumed with no effect.</summary>
    Dropped,
}
