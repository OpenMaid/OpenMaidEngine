namespace Ome.Engine.Profiles;

/// <summary>How well the port runs a game (docs/adding-a-game.md §1, the play track). A profile exists from
/// <see cref="Recognized"/> on; P0, a reference install, has none.</summary>
public enum PlayLevel
{
    /// <summary>P1: the engine names the install and reads all of it. No script runs, and nothing is saved.</summary>
    Recognized = 1,
    /// <summary>P2: the game goes by its own boot route to its first ADV page, with no opcode skipped.</summary>
    Boots = 2,
    /// <summary>P3: every opcode its scripts use has a handler, its engine build's rules are declared, and it
    /// saves.</summary>
    Complete = 3,
    /// <summary>P4: it has been driven to its ending on native AGE and on the port alike.</summary>
    Verified = 4,
}

/// <summary>What a modder gets for a game (docs/adding-a-game.md §1, the modding track).</summary>
public enum ModdingLevel
{
    None = 0,
    /// <summary>M1: script mods and text packages work.</summary>
    Scripts = 1,
    /// <summary>M2: the game's data tables are decoded, documented and named.</summary>
    Data = 2,
    /// <summary>M3: its base mod ships, so Lua mods and data files work.</summary>
    BaseMod = 3,
}

/// <summary>
/// What a modder does not get in a game, whatever its modding level: a level means everything the game and its engine allow
/// (docs/adding-a-game.md §1). The first four follow from the engine build (<see cref="Modding.EngineModding.Limits"/>), the
/// last from the game's base mod.
/// </summary>
public static class ModdingLimit
{
    /// <summary>The engine cannot load a file its list does not have, so a mod only changes files.</summary>
    public const string NewFiles = "new-files";
    /// <summary>Nothing runs a mod's first script when the game starts.</summary>
    public const string StartupScripts = "startup-scripts";
    /// <summary>A save holds no scene, so nothing a mod keeps beside one could come back with it.</summary>
    public const string ModState = "mod-state";
    /// <summary>The game's scripts draw its text themselves, so no text package translates it.</summary>
    public const string Translation = "translation";
    /// <summary>The base mod takes no data files: the game has no tables to change with one.</summary>
    public const string DataFiles = "data-files";

    public static IReadOnlyList<string> All { get; } = [DataFiles, ModState, NewFiles, StartupScripts, Translation];
}

/// <summary>
/// A game's two support levels, the manifest's <c>support</c> entry (<c>{ "play": "P3", "modding": "M3" }</c>), and what
/// the modding level leaves out for it (<c>"limits"</c>, <see cref="ModdingLimit"/>). The manifest is their one home: the
/// generated games page shows them (tools/modding_games_build.py), and the tests that hold a complete game to its promises
/// read them.
/// </summary>
public sealed record GameSupport(PlayLevel Play, ModdingLevel Modding)
{
    /// <summary>In the order of their ids; empty for a game that allows everything.</summary>
    public IReadOnlyList<string> Limits { get; init; } = [];

    /// <summary>P3 and M3: what "supported" means.</summary>
    public static GameSupport Supported { get; } = new(PlayLevel.Complete, ModdingLevel.BaseMod);

    /// <summary>Every opcode the game's scripts use has a handler, and it saves (P3 or above).</summary>
    public bool IsPlayable => Play >= PlayLevel.Complete;

    public string PlayId => $"P{(int)Play}";
    public string ModdingId => Modding == ModdingLevel.None ? "none" : $"M{(int)Modding}";

    public static GameSupport Parse(string? play, string? modding, IReadOnlyList<string>? limits = null)
    {
        PlayLevel playLevel = play switch
        {
            "P1" => PlayLevel.Recognized,
            "P2" => PlayLevel.Boots,
            "P3" => PlayLevel.Complete,
            "P4" => PlayLevel.Verified,
            _ => throw new InvalidOperationException($"support.play is '{play}', not P1, P2, P3 or P4"),
        };
        ModdingLevel moddingLevel = modding switch
        {
            "none" => ModdingLevel.None,
            "M1" => ModdingLevel.Scripts,
            "M2" => ModdingLevel.Data,
            "M3" => ModdingLevel.BaseMod,
            _ => throw new InvalidOperationException($"support.modding is '{modding}', not none, M1, M2 or M3"),
        };
        if (limits is not { Count: > 0 }) return new GameSupport(playLevel, moddingLevel);
        if (limits.FirstOrDefault(limit => !ModdingLimit.All.Contains(limit)) is { } unknown)
            throw new InvalidOperationException($"support.limits has '{unknown}'; it takes {string.Join(", ", ModdingLimit.All)}");
        if (!limits.SequenceEqual(limits.Distinct().Order(StringComparer.Ordinal)))
            throw new InvalidOperationException("support.limits is not in order, or has one twice");
        return new GameSupport(playLevel, moddingLevel) { Limits = limits };
    }
}
