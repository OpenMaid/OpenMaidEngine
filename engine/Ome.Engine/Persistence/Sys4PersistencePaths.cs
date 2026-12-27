using System.Globalization;
using Ome.Engine.Sys4;

namespace Ome.Engine.Persistence;

/// <summary>
/// Resolves the two native AGE persistence locations from one SYS4INI profile. Native mode follows
/// USEAPPDATAFOLDER plus the independent SAVEPATH and REGFILEPATH values. A profile override replaces
/// the resolved REGFILEPATH directory while preserving SAVEPATH's relative tail beneath it.
/// <para>A catalog without a SAVEPATH saves into the engine's default, the folder SAVE (set:SavePath as 3.37C registers it,
/// 0x482154, and 4.15D). AGE 0.87D has no such setting: its scripts name their saves, which lie beside the program. Its
/// catalog is told by the SAVEVERSION it does not state either.</para>
/// </summary>
public readonly record struct Sys4PersistencePaths(
    string SaveDirectory,
    string Sys4RegIniPath)
{
    public static Sys4PersistencePaths ResolveNative(
        Sys4StartupSettings startupSettings,
        string gameRoot,
        string? localApplicationDataRoot = null)
    {
        ArgumentNullException.ThrowIfNull(startupSettings);
        ArgumentException.ThrowIfNullOrWhiteSpace(gameRoot);

        string root = UsesAppData(startupSettings)
            ? localApplicationDataRoot
                ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            : gameRoot;
        if (string.IsNullOrWhiteSpace(root))
            throw new InvalidDataException("Native AGE persistence root is unavailable.");

        string saveDirectory = CombineWindowsRelativePath(
            root, SavePath(startupSettings), "SAVEPATH");
        string settingsDirectory = CombineWindowsRelativePath(
            root, startupSettings.GetValueOrDefault("REGFILEPATH"), "REGFILEPATH");
        return new Sys4PersistencePaths(
            saveDirectory,
            Path.Combine(settingsDirectory, startupSettings.SettingsFile));
    }

    /// <summary>Where native AGE reads its settings when they lie in the install; null when they lie in the user's
    /// folder, or when the catalog names no folder that can be one.</summary>
    public static string? InstalledSettings(Sys4StartupSettings startupSettings, string gameRoot)
    {
        ArgumentNullException.ThrowIfNull(startupSettings);
        if (UsesAppData(startupSettings)) return null;
        try { return ResolveNative(startupSettings, gameRoot).Sys4RegIniPath; }
        catch (InvalidDataException) { return null; }
    }

    private static bool UsesAppData(Sys4StartupSettings startupSettings)
        => int.TryParse(startupSettings.GetValueOrDefault("USEAPPDATAFOLDER"), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out int value) && value != 0;

    public static Sys4PersistencePaths ResolveProfileOverride(
        Sys4StartupSettings startupSettings,
        string profileRoot)
    {
        ArgumentNullException.ThrowIfNull(startupSettings);
        ArgumentException.ThrowIfNullOrWhiteSpace(profileRoot);

        IReadOnlyList<string> settingsComponents = ParseWindowsRelativePath(
            startupSettings.GetValueOrDefault("REGFILEPATH"), "REGFILEPATH");
        IReadOnlyList<string> saveComponents = ParseWindowsRelativePath(
            SavePath(startupSettings), "SAVEPATH");
        if (settingsComponents.Count > saveComponents.Count
            || !settingsComponents
                .Select((component, index) => string.Equals(
                    component, saveComponents[index], StringComparison.OrdinalIgnoreCase))
                .All(matches => matches))
        {
            throw new InvalidDataException(
                "SAVEPATH is not beneath REGFILEPATH; one profile-root override cannot safely " +
                "represent both native AGE persistence locations.");
        }

        string root = Path.GetFullPath(profileRoot);
        string saveDirectory = saveComponents
            .Skip(settingsComponents.Count)
            .Aggregate(root, Path.Combine);
        return new Sys4PersistencePaths(
            saveDirectory,
            Path.Combine(root, startupSettings.SettingsFile));
    }

    private static string? SavePath(Sys4StartupSettings startupSettings)
        => startupSettings.GetValueOrDefault("SAVEPATH")
           ?? (startupSettings.GetValueOrDefault("SAVEVERSION") == null ? null : "SAVE");

    private static string CombineWindowsRelativePath(
        string root,
        string? relative,
        string settingName)
        => ParseWindowsRelativePath(relative, settingName)
            .Aggregate(Path.GetFullPath(root), Path.Combine);

    private static IReadOnlyList<string> ParseWindowsRelativePath(
        string? relative,
        string settingName)
    {
        string[] components = (relative ?? "").Split(
            ['\\', '/'],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (string component in components)
        {
            if (component is "." or ".." || component.Contains(':'))
                throw new InvalidDataException(
                    $"{settingName} contains unsafe component '{component}'.");
        }
        return components;
    }
}
