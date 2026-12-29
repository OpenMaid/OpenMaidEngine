namespace Ome.Engine.Natives;

/// <summary>How a click ends fast-forward with set:CancelMesSkipOnClick on (<see cref="SkipAndAuto.ServiceClickCancel"/>).
/// </summary>
public enum SkipCancelClick
{
    /// <summary>As the button comes up, if it was seen up before it went down: a button already held as fast-forward
    /// begins does not count. AGE 3.37C (0x408ce0) and the builds after it.</summary>
    Release,

    /// <summary>As the button comes up, whenever it went down. AGE 3.32I (adv_skip_tick@0x409550).</summary>
    ReleaseOfAnyPress,

    /// <summary>While the button is down. AGE 3.21F (adv_skip_tick@0x40a680) and 3.30D (0x4062a0), which leave the input's
    /// triggers alone and launch no script.</summary>
    Press,
}

/// <summary>
/// The Auto rules an engine build gives <see cref="SkipAndAuto"/> (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3). The builds that differ are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>.
/// </summary>
/// <param name="TimedDelaysFloorAt100">Whether a page's timed Auto delay below 101 ms runs as 100 ms: the unvoiced
/// delay (AutoMessageTime1 and its per-character part) and the voiced page's timer under AutoMessageOption bit 0
/// (AutoMessageTime0 and its part). AGE 4.46E's op_0x72_wait_for_input@0x41df10, its Auto toggle@0x4089b0 and its
/// adv_input_service_poll@0x411540 test <c>&lt; 0x65</c> where 4.45D's (0x41e670, 0x411cf0) test 0, so before it
/// only a delay of 0 runs as 100 ms (<see cref="Hosting.AdvAutoAdvanceTimer"/>). The delay after a voice's end,
/// AutoMessageTime0 alone, still runs 0 as 100 ms and keeps the rest (docs/engine-re.md, "天秤のLa DEA。 against
/// 神のラプソディ, triaged").</param>
/// <param name="PostVoicePitch">Whether the delay after a voice's end has the per-character part too: AGE 4.48I's
/// adv_input_service_poll@0x411750 arms AutoMessageTime0 + AutoMessagePitch0 × (the page's characters - op 0x2e9's
/// count) when the pending voice ends, and runs one below 101 ms as 100 ms (0x411d13), where 4.46E's arms
/// AutoMessageTime0 alone. Op 0x72 and the Auto toggle arm no delay after a voice in either build (docs/engine-re.md,
/// "神のラプソディ against 珊海王の円環, triaged").</param>
/// <param name="ZeroDelayEndsAtOnce">Whether an Auto time of 0 turns the page a millisecond later: AGE 3.09H's op 0x72
/// (0x413b60), its Auto toggle (0x409800) and its poll hand the setting to a timer that takes 0 for 1. 3.37C's and every
/// later build's run 0 as 100 ms (docs/engine-re.md, "Text in 3.09H").</param>
/// <param name="ToggleEndsWait">Whether turning Auto on with the skip service enabled ends a polling text wait and sets the
/// injected skip from the persistent one, as every build's does but AGE 3.09H's (0x409800).</param>
/// <param name="CancelClick">When set:CancelMesSkipOnClick ends fast-forward. 3.09H has no such setting.</param>
/// <param name="TurnMarksRead">Whether a page that Auto turns is marked as read, as a click marks it. AGE 3.21F's
/// adv_input_service_poll@0x40ab20 and 3.30D's (0x409580) only end the wait, so the read skip stops at such a page
/// later.</param>
/// <param name="ResumeKeepsHeldSkip">Whether op 0x19c starts fast-forward again for a held action 6. AGE 5.02's
/// op_0x19c_resume_adv_skip_service@0x453b80 tests the held mask where 4.85Q's (0x455d60) clears run-state 0x08000000
/// (docs/engine-re.md, "AGE 5.02").</param>
public sealed record AutoRules(bool TimedDelaysFloorAt100 = false, bool PostVoicePitch = false,
                               bool ZeroDelayEndsAtOnce = false, bool ToggleEndsWait = true,
                               SkipCancelClick CancelClick = SkipCancelClick.Release, bool TurnMarksRead = true,
                               bool ResumeKeepsHeldSkip = false)
{
    /// <summary>The rules of every build before AGE 4.46E.</summary>
    public static AutoRules ZeroOnly { get; } = new();

    /// <summary>A timed delay as the build runs it.</summary>
    public long TimedDelay(long delayMs)
        => TimedDelaysFloorAt100 && delayMs < 101 ? 100 : ZeroDelay(delayMs);

    /// <summary>A delay of 0 as the build runs it, any other as it is. <see cref="Hosting.AdvAutoAdvanceTimer"/> makes 100
    /// ms of a 0 that reaches it.</summary>
    public long ZeroDelay(long delayMs) => ZeroDelayEndsAtOnce && delayMs == 0 ? 1 : delayMs;
}
