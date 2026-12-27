namespace Ome.Engine.Model;

/// <summary>What a text wait's Auto timer reads (<c>AdvAutoAdvanceTimer</c>).</summary>
/// <param name="PostVoiceDelayMs">The delay after a pending voice ends.</param>
/// <param name="UnvoicedDelayMs">The delay on a page with no pending voice.</param>
/// <param name="VoicedTimerMs">AGE 4.38D with message:AutoMessageOption bit 0: a page with a pending voice is due this
/// long after the wait began, whether or not the voice still plays. Null waits for the voice and then
/// <paramref name="PostVoiceDelayMs"/>.</param>
public readonly record struct AdvAutoWaitState(
    bool Enabled, bool VoicePending, long PostVoiceDelayMs, long UnvoicedDelayMs, long? VoicedTimerMs = null);

/// <summary>AGERc command 10's synchronous full-width text edit request and result. <paramref name="MaxCharacters"/> is
/// what AGERC's <c>_SetNameLenMax@20</c> last stored (<c>AgercMap.NameLengthMax</c>), null while the DLL holds its own
/// value. <paramref name="CurrentText"/> is the op's first string and <paramref name="InitialText"/> its second. The result's
/// <paramref name="SecondText"/> is the second one's new value, null where the game's dialog leaves it alone.</summary>
public readonly record struct FullwidthTextEditRequest(string CurrentText, string InitialText, int? MaxCharacters = null);
public readonly record struct FullwidthTextEditResult(bool Accepted, string Text, string? SecondText = null);
