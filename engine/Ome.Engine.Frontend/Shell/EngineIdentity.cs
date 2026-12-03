using System.Reflection;
using Ome.Engine.Localization;

namespace Ome.Engine.Frontend.Shell;

/// <summary>
/// Open Maid Engine's own identity, which the options panel's 情報 section shows where AGE's ﾊﾞｰｼﾞｮﾝ情報 names AGE
/// (docs/superpowers/specs/2026-11-09-engine-shell-design.md, §5.5). The version is what <c>git describe</c> gave the
/// build (the root Directory.Build.targets, target OmeVersion, which the engine and the launcher both run); the build
/// stores it in an AssemblyMetadata attribute named <see cref="VersionMetadataKey"/>, and the commit beside it
/// (<see cref="CommitMetadataKey"/>).
/// </summary>
public static class EngineIdentity
{
    public const string Name = "Open Maid Engine";
    public const string License = "Released under the MIT License";
    /// <summary>FFmpeg's license checklist asks the about box to name FFmpeg, its license and where its source is
    /// (docs/platform-portability.md, item 10). FFmpeg-SOURCE.txt, beside the libraries in every package, links to the
    /// exact source.</summary>
    public const string FfmpegNotice =
        "This software uses FFmpeg, licensed under the LGPLv2.1; FFmpeg-SOURCE.txt links to its source.";
    public const string NoticesFile = "THIRD_PARTY_NOTICES.md";
    public const string NoticesPointer = "Third-party licenses: " + NoticesFile;
    public const string VersionMetadataKey = "OmeVersion";
    /// <summary>The commit the program was built from, <c>git rev-parse --short=12 HEAD</c> or a <c>-p:OmeCommit=</c>
    /// override: OME-Tool's <c>--version</c> names it (modding from a release plan §3.2).</summary>
    public const string CommitMetadataKey = "OmeCommit";

    /// <summary>The game window's title in the player's <paramref name="language"/>: the game's name, then the engine's,
    /// so a taskbar tells the games apart and names the port (docs/engine-re.md, "Screen mode", Title). In the games'
    /// source language (<c>ja</c> and its regions) the name is the catalog title (<c>set:GameName</c>), as AGE's
    /// engine_create_main_window titles its window; in any other it is the profile's <c>displayTitle</c>. Either one
    /// stands in for the other when it is empty, and with neither the title is the engine's name.</summary>
    public static string WindowTitle(string? catalogTitle, string? displayTitle, string? language)
    {
        string catalog = catalogTitle?.Trim() ?? "", display = displayTitle?.Trim() ?? "";
        (string preferred, string other) = ReadsSourceLanguage(language) ? (catalog, display) : (display, catalog);
        string game = preferred.Length > 0 ? preferred : other;
        return game.Length == 0 ? Name : $"{game} - {Name}";
    }

    /// <summary>Whether <paramref name="language"/> is the games' source language or a region of it; no language is
    /// the source's, as OME.INI's default is.</summary>
    private static bool ReadsSourceLanguage(string? language)
    {
        string tag = LanguageTag.Normalize(language ?? "");
        return tag.Length == 0 || tag == LanguageTag.Source || LanguageTag.Parents(tag).Contains(LanguageTag.Source);
    }

    /// <summary>The value of the AssemblyMetadata attribute <paramref name="key"/> that the build stamped into
    /// <paramref name="assembly"/>, or null.</summary>
    public static string? Stamp(Assembly assembly, string key)
        => assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(attribute => attribute.Key == key)?.Value;

    /// <summary>The version as 情報 shows it, from <c>git describe --tags --match "v[0-9]*" --dirty=+ --always</c> or a
    /// <c>-p:OmeVersion=</c> override: a release tag without its "v" ("0.4.0"), a later commit as git describes it
    /// ("0.4.0-66-gabc2403"), "+" after uncommitted changes, and "dev-" before a bare abbreviated commit, which a clone
    /// without tags gives. No version reads "unknown".</summary>
    public static string DisplayVersion(string? described)
    {
        string text = described?.Trim() ?? "";
        if (text.Length == 0) return "unknown";
        if (text.Length > 1 && text[0] == 'v' && char.IsAsciiDigit(text[1])) return text[1..];
        string commit = text.TrimEnd('+');
        if (commit.Length >= 7 && commit.All(char.IsAsciiHexDigit)) return "dev-" + text;
        return text;
    }
}
