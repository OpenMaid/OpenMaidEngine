namespace Ome.Engine.Hosting;

/// <summary>
/// How an app that embeds this runtime starts it. The standalone build keeps the defaults: its own launch
/// configuration, its game library, the touch shortcuts, and a failure page that can scan again. An embedding app sets
/// them from its partial <c>AndroidMain.ConfigureHost</c>.
/// </summary>
public sealed record AndroidHostOptions
{
    /// <summary>The launch configuration to read instead of the runtime's own.</summary>
    public string? LaunchConfigPath { get; init; }

    /// <summary>Whether the runtime offers its own game library. An app that picks the game itself turns it off.</summary>
    public bool GameLibrary { get; init; } = true;

    /// <summary>Whether the floating shortcuts and the virtual pad are available at all.</summary>
    public bool FloatingControls { get; init; } = true;

    /// <summary>Another app picked the game: a failure page offers Close, returning to that app, rather than a scan.
    /// </summary>
    public bool LaunchedByApp { get; init; }

    /// <summary>The interface language the embedding app asks for, "en" or "zh-Hans", used until the player picks
    /// one in the game menu; null follows the device.</summary>
    public string? UiLanguage { get; init; }

    /// <summary>"en" or "zh-Hans" for a language tag such as "zh-hans", "zh_CN" or "en-US", else null.</summary>
    public static string? UiLanguageFor(string? tag)
    {
        string language = (tag ?? "").Trim().Split('-', '_')[0];
        if (language.Equals("zh", StringComparison.OrdinalIgnoreCase)) return "zh-Hans";
        if (language.Equals("en", StringComparison.OrdinalIgnoreCase)) return "en";
        return null;
    }
}
