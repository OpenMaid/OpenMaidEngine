using Ome.Engine.Profiles;
using Ome.Engine.Sys4;

namespace Ome.Mods.Launch;

/// <summary>One flag the engine reads after Godot's <c>--</c>: its name, the value it takes (a placeholder such as
/// <c>DIR</c>, null when it takes none), and whether it may be given more than once.</summary>
public sealed record LaunchFlag(string Name, string? Value = null, bool Repeatable = false)
{
    /// <summary>The flag as a command line writes it: <c>--game-root DIR</c>.</summary>
    public string Usage => Value == null ? Name : $"{Name} {Value}";
}

/// <summary>
/// Every flag the engine reads, in one table. Each option keeps its own reader (the run resolver, the selections, the
/// mod launch, the port options, <c>Main</c>); the table is what the start checks the command line against
/// (<see cref="Check"/>), so a misspelt flag or a stray value is reported instead of silently ignored.
/// <c>docs/tools-reference.md</c>, "Launch flags", lists the same flags with the same values, which
/// <c>LaunchFlagsTests</c> holds it to, and the tests check that each reader's flag is here.
/// </summary>
public static class LaunchFlags
{
    /// <summary>Every flag, in the order the tools reference lists them.</summary>
    public static IReadOnlyList<LaunchFlag> All { get; } =
    [
        // The game, the install and the profile root.
        new(GameProfileSelection.GameOptionName, "ID"),
        new(GameRootSelection.OptionName, "DIR"),
        new(AssetLaunchOptions.OverlayRootOptionName, "DIR", Repeatable: true),
        new(AssetLaunchOptions.AllowBmpAsAgfOptionName),
        new(GameProfileSelection.ProbeOptionName),
        new(RunResolver.DataRootOption, "DIR"),
        new(RunResolver.ProfileOption, "ID"),
        new(RootSafety.AllowNetworkPathsOption),
        // Mods and Lua.
        new(ModLaunchOptions.ModOption, "PATH", Repeatable: true),
        new(ModLaunchOptions.NoModsOption),
        new(ModLaunchOptions.SkipFailedOption),
        new(ModLaunchOptions.ForgetOption, "ID", Repeatable: true),
        new("--quit-after-link"),
        new(RunResolver.LuaErrorsOption, "MODE"),
        new(ModLaunchOptions.LuaDevOption),
        new("--lua-trace"),
        new("--lua-reload"),
        // Language and text.
        new("--language", "TAG"),
        new("--text-root", "DIR"),
        new("--text-log"),
        new(RunResolver.TextBackendOption, "NAME"),
        // The window, the shell and the renderer.
        new("--windowed"),
        new("--window-width", "PIXELS"),
        new("--window-height", "PIXELS"),
        new("--no-menu-bar"),
        new("--fps-counter"),
        new("--locator-hud"),
        new("--desktop-dir", "DIR"),
        new(RunResolver.RenderBackendOption, "NAME"),
        // Development and diagnostics.
        new("--scene", "NAME"),
        new("--seed", "ADDRESS=VALUE", Repeatable: true),
        new("--native-debug-menu"),
        new("--selftest"),
        new("--shot", "PNG"),
        new("--shot-page", "N"),
        new("--shot-settle", "FRAMES"),
        new("--shot-sequence", "DIR"),
        new("--frames", "N"),
        new("--sleep-scale", "FACTOR"),
        new("--speed", "FACTOR"),
        new("--transition-click-ms", "MS"),
        new("--hold-message-skip"),
        new("--gfx-log", "FILE"),
        new("--timeline-log", "FILE"),
        new("--perf-log", "FILE"),
        new("--no-load-collection"),
        new("--trace-histogram", "FILE"),
        new("--page-map", "FILE"),
        // Driving.
        new("--control"),
        new("--control-file", "FILE"),
        new("--control-input", "MODE"),
        // The release's package smoke.
        new("--package-smoke"),
        new("--hold"),
    ];

    private static readonly Dictionary<string, LaunchFlag> ByName = All.ToDictionary(flag => flag.Name, StringComparer.Ordinal);

    /// <summary>The flag named <paramref name="name"/>, or null.</summary>
    public static LaunchFlag? Find(string name) => ByName.GetValueOrDefault(name);

    /// <summary>What the start warns about in <paramref name="arguments"/> (the engine's, after Godot's <c>--</c>): an
    /// argument no flag of the table names, and a value with no flag before it. A flag that takes a value takes the
    /// next argument unless that starts with <c>--</c>, as the run resolver reads it; a missing value is its own
    /// reader's to report. Empty when every argument is known.</summary>
    public static IReadOnlyList<string> Check(IReadOnlyList<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        var warnings = new List<string>();
        for (int index = 0; index < arguments.Count; index++)
        {
            string argument = arguments[index];
            if (ByName.TryGetValue(argument, out LaunchFlag? flag))
            {
                if (flag.Value != null && index + 1 < arguments.Count
                    && !arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
                    index++;
                continue;
            }
            if (!argument.StartsWith('-'))
            {
                string after = index > 0 ? $" after {arguments[index - 1]}" : "";
                warnings.Add($"ignoring '{argument}'{after}: it is no flag's value");
                continue;
            }
            warnings.Add($"ignoring {argument}: the engine reads no such flag{Suggestion(argument)}");
        }
        return warnings;
    }

    // --speed=2 gives --speed its value the wrong way; --windowd is a slip of a flag's name.
    private static string Suggestion(string argument)
    {
        int equals = argument.IndexOf('=');
        if (equals > 0 && Find(argument[..equals]) is { } named)
            return named.Value != null ? $" (give its value apart: {named.Name} {argument[(equals + 1)..]})"
                                       : $" ({named.Name} takes no value)";
        LaunchFlag? nearest = null;
        int best = int.MaxValue;
        foreach (LaunchFlag flag in All)
        {
            int distance = Distance(argument, flag.Name);
            if (distance < best)
            {
                best = distance;
                nearest = flag;
            }
        }
        return nearest != null && best <= 2 ? $"; did you mean {nearest.Usage}?" : "";
    }

    // The edit distance: insertions, deletions and substitutions.
    private static int Distance(string a, string b)
    {
        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) previous[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            for (int j = 1; j <= b.Length; j++)
                current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1),
                                      previous[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            (previous, current) = (current, previous);
        }
        return previous[b.Length];
    }
}
