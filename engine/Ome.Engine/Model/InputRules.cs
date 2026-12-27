namespace Ome.Engine.Model;

/// <summary>
/// The input rules an engine build gives <see cref="InputBindings"/> (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3). The builds that differ are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>.
/// </summary>
/// <param name="JoystickPovDirections">Whether the joystick's POV makes the four direction actions. AGE 4.45D's polls
/// (<c>input_poll_joystick_action_bits@0x474450</c> and <c>input_poll_joystick_action_edges@0x474660</c>) read
/// <c>dwPOV</c> when the caps have <c>JOYCAPS_POV4DIR</c>, and while it is pressed take the directions from it in place of
/// the axes; 4.43B's (<c>0x473ed0</c>, <c>0x473fe0</c>) and older read only the axes (docs/engine-re.md, "魔導巧殻 against
/// 天秤のLa DEA。, triaged").</param>
/// <param name="WheelAdvanceBits">Whether message:AdvanceMesOnWheel is two bits. AGE 4.48I's adv_input_service_poll
/// (<c>0x411750</c>) and reveal service (<c>0x408da0</c>) advance on a wheel turn down with bit 0 set, and with bit 1 a
/// wheel advance at a text wait fast-forwards to the next page (<see cref="Natives.SkipAndAuto.StartWheelFastForward"/>);
/// 4.46E's and older advance only on the value 1 (docs/engine-re.md, "神のラプソディ against 珊海王の円環,
/// triaged").</param>
/// <param name="EffectSkipBits">Whether system:EffectSkipOnClick is two bits. AGE 4.48I's engine_main_tick
/// (<c>0x411e30</c>) polls input in the effect services while it is nonzero, forces the effect on a click with bit 0 set
/// and on a wheel turn down (set:WheelKeyDown's action, or the accumulated wheel delta below 0) with bit 1; 4.46E's and
/// older poll only while it is 1, and only the click skips (docs/engine-re.md, "神のラプソディ against 珊海王の円環,
/// triaged").</param>
/// <param name="PadLimits">Whether system:LimitJoy and system:LimitInactiveInput gate every read of the pads. AGE 4.82J's
/// four polls (the actions' level poll <c>input_poll_xinput_actions@0x49a670</c> and edge poll <c>0x499ee0</c>, op
/// 0x2f9's <c>input_read_xinput_axes@0x499720</c> and op 0x2fb's <c>input_read_xinput_buttons@0x49aac0</c>) read no pad,
/// XInput's or WinMM's, while LimitJoy is 1, or while LimitInactiveInput's bit 0 is set and the application is inactive
/// (<c>ctx+0xab5fd</c>, which the window procedure's WM_ACTIVATEAPP sets); a gated op 0x2f9 reports no pad and op 0x2fb
/// no button. The builds before it read neither key there (docs/engine-re.md, "封緘のグラセスタ against 天冥のコンキスタ,
/// triaged"; <see cref="InputBindings.PadsReadable"/>).</param>
/// <param name="KeyPerAction">Whether each action has one key of its own and op 0xff's poll asks for each action's key,
/// as AGE 0.87D's does (<c>0x41d210</c>): two actions with one key are both held by it, no mouse button makes an action,
/// and the joystick's buttons make the actions from 4 to below the action count (<c>0x41d390</c>), slot n being button n
/// until op 0x107 says otherwise. In every SYS4 build a key has one action, which several keys can share, and the two
/// mouse buttons make actions (docs/engine-re.md, "ARCGameEngine 0.87D").</param>
/// <param name="SequencesPollHeldInput">Whether op 0xd5's timed sequence asks which actions are held, as AGE 0.87D's main
/// loop does (<c>0x405fa0</c>, <c>0x41d210</c> and <c>0x41d390</c>). Every SYS4 build's tick takes the input latch, and op
/// 0xd5 empties that first (docs/engine-re.md, "ARCGameEngine 0.87D").</param>
/// <param name="WaitsTakeMouseButtons">Whether a mouse button reaches the wait or the timed sequence that runs as it goes
/// down, and nothing else, as AGE 0.87D's window procedure has it (<c>0x4216d0</c>): the left one is action 4 there, the
/// right one what message:RMouseEvent makes of it, and a press at any other time is lost. The SYS4 builds bind the
/// buttons to actions and latch every click (docs/engine-re.md, "The waits of 0.87D").</param>
/// <param name="CatchUpKeepsTime">Whether op 0xcf runs one step for each whole interval that has passed and keeps the
/// rest for the next, so that its scripts move at the pace they ask for. AGE 0.87D's (<c>0x40f5a0</c>) and 3.09H's
/// (<c>0x41a6c0</c>) run the catch-up target as soon as the interval is passed by a millisecond, which on the port's
/// frame clock would be always, and at twice the pace; every SYS4 build's runs the on-time target alone until a second
/// interval has passed, which would slow this generation's 10 and 20 ms steps to the frames' rate (docs/engine-re.md,
/// "Where the port differs from 0.87D on purpose" and the same of AGE 3.09H).</param>
/// <param name="ReadsWheel">Whether the window procedure reads the mouse wheel. AGE 3.37C's has no case for
/// WM_MOUSEWHEEL, and its image names neither set:WheelKeyUp nor op 0x10d's delta: a turn does nothing there
/// (docs/engine-re.md, "The text view of 3.37C").</param>
public sealed record InputRules(bool JoystickPovDirections = false, bool WheelAdvanceBits = false,
                                bool EffectSkipBits = false, bool PadLimits = false, bool KeyPerAction = false,
                                bool SequencesPollHeldInput = false, bool WaitsTakeMouseButtons = false,
                                bool CatchUpKeepsTime = false, bool ReadsWheel = true)
{
    /// <summary>The rules of every build before AGE 4.45D.</summary>
    public static InputRules AxesOnly { get; } = new();
}
