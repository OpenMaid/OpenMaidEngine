using System.Text;
using System.Text.RegularExpressions;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Mods.Launch;
using Ome.Mods.Linking;

namespace Ome.Launcher.Core;

/// <summary>What the Saves page shows of a save folder (spec §8.4): how many saves of a player's place it holds, and when
/// the last was written.</summary>
public sealed record SaveCounts(int Saves, DateTime? LastWrittenUtc);

/// <summary>Where saves are copied from (spec §8.3, §8.4): a save folder, the <c>mods/</c> folder whose number store
/// (<see cref="NumberStore"/>) goes with it, the <c>SYS4REG.INI</c> that may go with it, and the
/// profile root to hold the lock of while copying.</summary>
public sealed record SaveSource(string SaveDirectory, string? NumberFolder, string? Sys4RegIni, string? ProfileRoot)
{
    /// <summary>A profile of the same game: its save folder by the game's <c>SAVEPATH</c>, and its selectors.</summary>
    public static SaveSource FromProfile(string profileRoot, Sys4StartupSettings startup)
    {
        Sys4PersistencePaths paths = Sys4PersistencePaths.ResolveProfileOverride(startup, profileRoot);
        return new SaveSource(paths.SaveDirectory,
                              SelectorRelease.FolderFor(profileRoot),
                              paths.Sys4RegIniPath, Path.GetFullPath(profileRoot));
    }

    /// <summary>The original game's saves, where native AGE keeps them (<c>Sys4PersistencePaths.ResolveNative</c>;
    /// Himegari's are under <c>%LOCALAPPDATA%</c>). Native AGE runs no mod, so there are no selectors.</summary>
    public static SaveSource Native(Sys4StartupSettings startup, string gameRoot, string? localApplicationData = null)
    {
        Sys4PersistencePaths paths = Sys4PersistencePaths.ResolveNative(startup, gameRoot, localApplicationData);
        return new SaveSource(paths.SaveDirectory, null, paths.Sys4RegIniPath, null);
    }
}

/// <summary>What a copy did: the saves it copied and those of the profile it replaced, each named as a unit
/// (<c>SAVE03</c>, <c>SAVE.DAT</c>, or a name the game's scripts gave, <c>SAVEA.DAT</c>).</summary>
public sealed record SaveCopyResult(IReadOnlyList<string> Copied, IReadOnlyList<string> Replaced);

/// <summary>A copy of saves that was refused before anything was written: the selectors clash, or saves would be
/// replaced without leave.</summary>
public sealed class SaveCopyRefusedException(string message, IReadOnlyList<string> details) : Exception(message)
{
    public IReadOnlyList<string> Details { get; } = details;
}

/// <summary>
/// A profile's saves (launcher spec §8.3, §8.4). Saves travel with the profile's number store (<see cref="NumberStore"/>):
/// a save made inside a mod's script holds that mod's selector (mod loader §6.2), or for a game with one longer list the
/// numbers of the mods' files. Copying into a profile that has a store of its own merges the two when they agree and is
/// refused, with the ids named, when they clash. A save moves as a whole: <c>SAVEnn.DAT</c> with its thumbnail and its
/// sidecars (the stack stamp and the mods' state), <c>SAVEA.DAT</c> with its sidecars, so a replaced save leaves none of
/// its files beside the new one. Only the files a save folder holds move: the numbered saves, the game's
/// shared <c>SAVE.DAT</c> and <c>RT.DAT</c>, and the saves a game's scripts name themselves (AGE 0.87D), which are told by
/// what is in them. A game with an empty <c>SAVEPATH</c> saves into the profile's root
/// (and native AGE into the install), and nothing else there is a save. The launcher copies nothing out of a
/// profile.
/// </summary>
public static partial class ProfileSaves
{
    /// <summary>The save folder of a profile root (<see cref="ProfileStore.SaveDirectory"/>).</summary>
    public static string Directory(Sys4StartupSettings startup, string root) => ProfileStore.SaveDirectory(startup, root);

    /// <param name="game">The game whose saves they are, which says what its shared save is called
    /// (<see cref="GamePersistencePolicy.SharedSave"/>); that one is not counted.</param>
    public static SaveCounts Count(string saveDirectory, GameProfileManifest? game)
    {
        if (!System.IO.Directory.Exists(saveDirectory)) return new SaveCounts(0, null);
        var saves = new DirectoryInfo(saveDirectory).EnumerateFiles("*", Folders.Entries)
            .Where(file => NumberedSave().IsMatch(file.Name)
                           || (IsNamedSave(file) && !string.Equals(file.Name, game?.Persistence.SharedSave,
                                                                    StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return new SaveCounts(saves.Count, saves.Count == 0 ? null : saves.Max(file => file.LastWriteTimeUtc));
    }

    /// <summary>Whether <paramref name="saveDirectory"/> holds anything a copy would bring: a save, or only what every
    /// play shares.</summary>
    public static bool HasAny(string saveDirectory) => Units(saveDirectory).Count > 0;

    /// <summary>The units of <paramref name="source"/> that copying into <paramref name="targetSaves"/> would
    /// replace.</summary>
    public static IReadOnlyList<string> WouldReplace(SaveSource source, string targetSaves)
    {
        var target = Units(targetSaves);
        return Units(source.SaveDirectory).Keys.Where(target.ContainsKey).ToList();
    }

    /// <summary>Copies saves into the profile at <paramref name="profileRoot"/>, holding its lock and the source
    /// profile's (so neither runs meanwhile). Refused, before anything is written, when the selectors clash, or when
    /// a save would be replaced and <paramref name="replace"/> is not set.</summary>
    /// <param name="withSettings">Also copies the source's <c>SYS4REG.INI</c> over the profile's.</param>
    public static SaveCopyResult CopyIn(string profileRoot, Sys4StartupSettings startup, SaveSource source,
                                        bool withSettings, bool replace)
    {
        using RunLock target = ProfileStore.Lock(profileRoot);
        using RunLock? sourceLock = source.ProfileRoot is { } sourceRoot ? ProfileStore.Lock(sourceRoot) : null;
        return CopyInLocked(profileRoot, startup, source, withSettings, replace);
    }

    /// <summary><see cref="CopyIn"/> for a caller that holds the profile's lock (a new profile's
    /// <c>fill</c>).</summary>
    public static SaveCopyResult CopyInLocked(string profileRoot, Sys4StartupSettings startup, SaveSource source,
                                              bool withSettings, bool replace)
    {
        string root = Path.GetFullPath(profileRoot);
        string targetSaves = ProfileStore.SaveDirectory(startup, root);
        if (OmeHome.PathsEqual(targetSaves, source.SaveDirectory, LauncherEnvironment.Current.Platform))
            throw new ArgumentException($"{source.SaveDirectory} is the profile's own save folder");

        // Everything that can refuse the copy is checked before the first write.
        string numberFolder = SelectorRelease.FolderFor(root);
        NumberStore? merged = null;
        if (source.NumberFolder is { } sourceNumbers && NumberStore.ExistsIn(sourceNumbers))
        {
            var clashes = new List<string>();
            merged = NumberStore.Merge(NumberStore.Load(numberFolder), NumberStore.Load(sourceNumbers), clashes);
            if (merged == null)
                throw new SaveCopyRefusedException(
                    $"the saves are not copied: their mods' numbers ({string.Join(", ", NumberStore.FileNames)}) and the "
                    + $"profile's clash ({string.Join("; ", clashes)}), and a save needs those it was made with",
                    clashes);
        }
        var from = Units(source.SaveDirectory);
        var into = Units(targetSaves);
        var replaced = from.Keys.Where(into.ContainsKey).ToList();
        if (replaced.Count > 0 && !replace)
            throw new SaveCopyRefusedException(
                $"the saves are not copied: the profile already has {string.Join(", ", replaced)}", replaced);
        if (from.Values.SelectMany(files => files)
                .FirstOrDefault(file => (file.Attributes & FileAttributes.ReparsePoint) != 0 && file.LinkTarget != null)
            is { } link)
            throw new IOException($"{link.FullName} is a link, which is not copied");

        if (from.Count > 0) System.IO.Directory.CreateDirectory(targetSaves);
        foreach (var (unit, files) in from)
        {
            if (into.TryGetValue(unit, out var old))
                foreach (FileInfo file in old) Folders.Delete(file);
            foreach (FileInfo file in files)
                Folders.CopyFile(file.FullName, Path.Combine(targetSaves, file.Name), overwrite: false);
        }
        merged?.Save(numberFolder);
        if (withSettings && source.Sys4RegIni is { } settings && File.Exists(settings))
            Folders.CopyFile(settings, Path.Combine(root, startup.SettingsFile), overwrite: true);
        return new SaveCopyResult(from.Keys.ToList(), replaced);
    }

    /// <summary>A save folder's saves by the unit they move in, sorted by unit; its other entries are not saves.</summary>
    private static SortedDictionary<string, List<FileInfo>> Units(string saveDirectory)
    {
        var units = new SortedDictionary<string, List<FileInfo>>(StringComparer.Ordinal);
        if (!System.IO.Directory.Exists(saveDirectory)) return units;
        foreach (FileInfo entry in new DirectoryInfo(saveDirectory).EnumerateFiles("*", Folders.Entries))
        {
            if ((UnitOf(entry.Name) ?? (IsNamedSave(entry) ? entry.Name.ToUpperInvariant() : null)) is not { } unit) continue;
            if (!units.TryGetValue(unit, out var files)) units[unit] = files = [];
            files.Add(entry);
        }
        return units;
    }

    /// <summary><c>SAVEnn</c> for a numbered save's files (its thumbnail, its sidecars, their temporaries);
    /// <c>SAVE.DAT</c> and <c>RT.DAT</c> with their backups and temporaries (<c>DirectoryNativeDatStore</c>);
    /// <c>SAVEA.DAT</c> for the sidecars of a save the game's scripts named; null for a file that is none of them.</summary>
    private static string? UnitOf(string name)
    {
        string upper = name.ToUpperInvariant();
        Match numbered = SlotPrefix().Match(upper);
        if (numbered.Success) return "SAVE" + numbered.Groups[1].Value;
        if (upper is DirectoryNativeDatStore.SharedFileName or DirectoryNativeDatStore.SharedBackupFileName
                  or DirectoryNativeDatStore.SharedTemporaryFileName)
            return DirectoryNativeDatStore.SharedFileName;
        if (upper is DirectoryNativeDatStore.ReadTextFileName or DirectoryNativeDatStore.ReadTextBackupFileName
                  or DirectoryNativeDatStore.ReadTextTemporaryFileName)
            return DirectoryNativeDatStore.ReadTextFileName;
        string written = upper.EndsWith(".TMP", StringComparison.Ordinal) ? upper[..^4] : upper;
        foreach (string suffix in new[] { ModSaveStamp.Suffix, Ome.Engine.Natives.Scripting.StateFileSuffix })
            if (written.Length > suffix.Length && written.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                return written[..^suffix.Length] + ".DAT";
        return null;
    }

    /// <summary>A save under a name the game's scripts gave it: a <c>.DAT</c> that <see cref="UnitOf"/> does not know and
    /// that starts as a save does. The folder may be the install's own, so the name alone does not say.</summary>
    private static bool IsNamedSave(FileInfo file)
    {
        if (!file.Extension.Equals(".DAT", StringComparison.OrdinalIgnoreCase) || UnitOf(file.Name) != null) return false;
        Span<byte> magic = stackalloc byte[4];
        using FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return stream.ReadAtLeast(magic, magic.Length, throwOnEndOfStream: false) == magic.Length
               && Enum.TryParse<NativeSaveMagic>(Encoding.ASCII.GetString(magic), out _);
    }

    [GeneratedRegex(@"^SAVE([0-9]+)\.", RegexOptions.CultureInvariant)]
    private static partial Regex SlotPrefix();

    [GeneratedRegex(@"^SAVE[0-9]+\.DAT$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex NumberedSave();
}
