using Ome.Engine.Profiles;
using Ome.Engine.Sys4;

namespace Ome.Engine.Modding;

/// <summary>What a link has to know of the engine build it links for (SYS3 mods design §3, §8). The build makes it
/// (<c>EngineBuild.Modding</c>), so what a mod may do in a game follows from its engine and is stated once.</summary>
/// <param name="Version">The build's version, for messages: <c>0.87D</c>.</param>
/// <param name="AbiId">The opcode table the build runs.</param>
/// <param name="NewFiles">How the build takes a mod's new files.</param>
/// <param name="SavesHoldScene">Whether a numbered save holds the scene it was made in
/// (<see cref="Persistence.SaveRules.HoldsScene"/>). Without it a load goes on from no saved place, so the save events
/// have no moment to be raised at.</param>
/// <param name="DrawsText">Whether the engine draws the game's text itself, which is where the port translates it. False
/// where the scripts draw it into surfaces (<see cref="Text.TextRules.DrawsIntoSurfaces"/>).</param>
public sealed record EngineModding(string Version, string AbiId, NewFiles NewFiles, bool SavesHoldScene, bool DrawsText)
{
    /// <summary>The opcodes of the ABI's table that the build has no handler for: a mod's script cannot use them
    /// either.</summary>
    public IReadOnlySet<int> AbsentOpcodes { get; init; } = new HashSet<int>();

    /// <summary>The engine as a message names it.</summary>
    public string Name => $"AGE {Version}";

    /// <summary>Whether the original draws a shown text two bytes at a time, which half-width letters can upset. The engine
    /// whose scripts draw text into surfaces does.</summary>
    public bool DrawsTextInPairs => !DrawsText;

    /// <summary>What the engine leaves out of a game's modding, in the order a manifest lists it
    /// (<see cref="GameSupport.Limits"/>). A link refuses each of them by name, except a startup script: it is a new script
    /// like any other, which something in the game then has to run.</summary>
    public IReadOnlyList<string> Limits =>
    [
        .. SavesHoldScene ? Array.Empty<string>() : [ModdingLimit.ModState],
        .. NewFiles switch
        {
            NewFiles.None => [ModdingLimit.NewFiles],
            NewFiles.LongerList => [ModdingLimit.StartupScripts],
            _ => Array.Empty<string>(),
        },
        .. DrawsText ? Array.Empty<string>() : [ModdingLimit.Translation],
    ];
}
