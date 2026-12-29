using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Ome.Engine.Persistence;

namespace Ome.Android.Hosting;

/// <summary>
/// Android's save-file repair and rollback shelter (docs/backlog.md's "survive a kill mid-write" concern for a phone
/// that can be killed at any moment). Each <see cref="Checkpoint"/> stages the native profile files in a unique
/// directory, writes a checksum manifest, and only then renames the directory into the version store, so a capture
/// interrupted at any point leaves no half snapshot and the last complete one untouched. <see cref="Recover"/> repairs
/// a corrupt or missing primary from the native backup first (native AGE's own SAVE.BAK/RT.BAK), and only then from the
/// newest snapshot whose whole file set still matches its manifest and every file still decodes with the profile's
/// identity: the file set is validated before any of it is used, and a restore is written through a flushed sibling and
/// moved into place so a crash during the restore leaves the previous primary. Corrupt files are isolated under a
/// unique <c>.unreadable-</c> name rather than deleted, and old versions are pruned to a small bound. Manifest and
/// version names never touch the native save formats; AGE itself reads none of this.
/// </summary>
internal sealed partial class AndroidSaveRecovery
{
    /// <summary>Complete versions kept. A capture beyond this prunes the oldest; the newest is never pruned.</summary>
    internal const int RetainedVersionCount = 5;

    internal const string RecoveryDirectoryName = ".ome-recovery";
    internal const string VersionManifestFileName = "manifest.txt";
    internal const string IsolatedMarker = ".unreadable-";
    internal const string ManifestHeader = "OME-ANDROID-SAVE-SNAPSHOT 1";
    private static readonly string[] NumberedCompanionSuffixes = [".STH", ".mods.toml", ".modstate.json"];

    private readonly string _directory;
    private readonly NativeSaveIdentity _identity;
    private readonly Action<string> _log;
    private readonly string _versionsRoot;
    private readonly string _stagingRoot;
    private long _lastVersionTicks;

    public AndroidSaveRecovery(string saveDirectory, NativeSaveIdentity identity, Action<string> log)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(saveDirectory);
        _directory = Path.GetFullPath(saveDirectory);
        _identity = identity ?? throw new ArgumentNullException(nameof(identity));
        _log = log ?? throw new ArgumentNullException(nameof(log));
        string recoveryRoot = Path.Combine(_directory, RecoveryDirectoryName);
        _versionsRoot = Path.Combine(recoveryRoot, "versions");
        _stagingRoot = Path.Combine(recoveryRoot, "staging");
    }

    /// <summary>
    /// Repair the profile: keep every primary that still validates, restore a corrupt or missing one from its native
    /// backup before any snapshot (<see cref="DirectoryNativeDatStore.SharedBackupFileName"/> is AGE's own previous
    /// write), and otherwise from the newest complete snapshot. Numbered saves are repaired the same way, except that
    /// they have no native backup; a thumbnail is only replaced when a snapshot has a readable one. The source of every
    /// file this touched is logged.
    /// </summary>
    public void Recover()
    {
        if (HasPendingArchiveRestore) CompleteArchiveRestore();
        DiscardStagingLeftovers();
        IReadOnlyList<Snapshot> snapshots = ReadSnapshots();
        RecoverProfileFile(NativeProfileFile.Shared, snapshots);
        RecoverProfileFile(NativeProfileFile.ReadText, snapshots);
        RecoverNumberedSaves(snapshots);
        PruneVersions();
    }

    /// <summary>
    /// Capture the save files as a new version: every file is copied and hashed into a unique staging directory, the
    /// manifest is written and flushed, and only then is the directory renamed into the version store. A capture that
    /// fails (unreadable source, unwritable store, a file that does not validate) leaves no trace and keeps the last
    /// complete snapshot; it never throws at the caller, since a save must not fail because a shelter could not be
    /// written.
    /// </summary>
    public void Checkpoint() => CaptureCheckpoint();

    internal string? CaptureCheckpoint(bool requireReadableFiles = false)
    {
        string version = NewVersionName();
        string staging = Path.Combine(_stagingRoot, version);
        try
        {
            Directory.CreateDirectory(_versionsRoot);
            Directory.CreateDirectory(staging);
            var manifest = new StringBuilder().Append(ManifestHeader).Append('\n');
            int captured = 0;
            foreach (string path in EnumerateCaptureCandidates(requireReadableFiles))
            {
                string name = Path.GetFileName(path);
                byte[] bytes;
                try
                {
                    bytes = File.ReadAllBytes(path);
                }
                catch (Exception error) when (!requireReadableFiles && IsFileError(error))
                {
                    _log($"save-recovery: checkpoint skipped {name}: {error.Message}");
                    continue;
                }

                if (TryValidate(name, bytes, out string? invalid) is false)
                {
                    _log($"save-recovery: checkpoint skipped {name}: {invalid}");
                    continue;
                }

                WriteThrough(Path.Combine(staging, name), bytes);
                manifest.Append(Convert.ToHexStringLower(SHA256.HashData(bytes)))
                        .Append('\t').Append(bytes.Length.ToString(CultureInfo.InvariantCulture))
                        .Append('\t').Append(name).Append('\n');
                captured++;
            }

            if (captured == 0)
            {
                TryDeleteDirectory(staging);
                _log("save-recovery: checkpoint found no valid save files to capture.");
                return null;
            }

            WriteThrough(Path.Combine(staging, VersionManifestFileName), Encoding.UTF8.GetBytes(manifest.ToString()));
            string published = Path.Combine(_versionsRoot, version);
            Directory.Move(staging, published);
            _log($"save-recovery: checkpoint {version} captured {captured} file(s).");
            PruneVersions();
            return published;
        }
        catch (Exception error) when (IsFileError(error))
        {
            TryDeleteDirectory(staging);
            if (requireReadableFiles) throw;
            _log($"save-recovery: checkpoint failed, the last complete snapshot is kept: {error.Message}");
            return null;
        }
    }

    /// <summary>
    /// Move a profile file set that failed to load out of the way under names no earlier isolation used, so the next
    /// save cannot overwrite it. Returns the names the files now have, or none when there was nothing to move.
    /// </summary>
    public IReadOnlyList<string> SetAsideUnreadable(NativeProfileFile file)
    {
        var moved = new List<string>();
        foreach (string name in ProfileFileNames(file))
        {
            string path = Path.Combine(_directory, name);
            if (!File.Exists(path)) continue;
            string? isolated = TryIsolate(path);
            if (isolated != null) moved.Add(isolated);
        }
        return moved;
    }

    private void RecoverProfileFile(NativeProfileFile file, IReadOnlyList<Snapshot> snapshots)
    {
        (string primaryName, string backupName) = file == NativeProfileFile.Shared
            ? (DirectoryNativeDatStore.SharedFileName, DirectoryNativeDatStore.SharedBackupFileName)
            : (DirectoryNativeDatStore.ReadTextFileName, DirectoryNativeDatStore.ReadTextBackupFileName);
        string primary = Path.Combine(_directory, primaryName);
        string backup = Path.Combine(_directory, backupName);

        bool primaryPresent = File.Exists(primary);
        if (primaryPresent && TryReadValid(primaryName, primary))
        {
            _log($"save-recovery: {primaryName} validated and is kept.");
            return;
        }

        byte[]? source = null;
        string sourceName = "none";
        if (File.Exists(backup) && TryReadValid(backupName, backup, out byte[] backupBytes))
        {
            source = backupBytes;
            sourceName = backupName;
        }
        else if (FindSnapshotFile(snapshots, primaryName, out byte[] snapshotBytes, out Snapshot? snapshot))
        {
            source = snapshotBytes;
            sourceName = $"{snapshot.Name}/{primaryName}";
        }

        string? isolated = primaryPresent ? TryIsolate(primary, keepOriginal: source != null) : null;
        string detail = isolated == null ? "" : $" (unreadable copy kept as {isolated})";
        if (source == null)
        {
            _log(primaryPresent
                ? $"save-recovery: {primaryName} is unreadable and no valid backup or snapshot exists{detail}."
                : $"save-recovery: {primaryName} is missing and no valid backup or snapshot exists.");
            return;
        }

        try
        {
            WriteReplacing(primary, source);
            _log($"save-recovery: restored {primaryName} from {sourceName}{detail}.");
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: restoring {primaryName} from {sourceName} failed: {error.Message}{detail}");
        }
    }

    private void RecoverNumberedSaves(IReadOnlyList<Snapshot> snapshots)
    {
        if (!Directory.Exists(_directory)) return;
        string[] paths;
        try
        {
            paths = Directory.GetFiles(_directory, "*", SearchOption.TopDirectoryOnly);
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: cannot list the save directory: {error.Message}");
            return;
        }

        // Native numbered writes replace the existing file in one move. A missing slot may be an intentional delete.
        Array.Sort(paths, StringComparer.Ordinal);
        foreach (string path in paths)
        {
            string name = Path.GetFileName(path);
            if (!IsNumberedFileName(name)) continue;
            if (!File.Exists(path)) continue;
            if (TryReadValid(name, path)) continue;

            if (FindSnapshotFile(snapshots, name, out byte[] source, out Snapshot? snapshot))
            {
                string? isolated = TryIsolate(path, keepOriginal: true);
                try
                {
                    if (name.EndsWith(".DAT", StringComparison.Ordinal))
                        RestoreNumberedCompanions(snapshot, Path.GetFileNameWithoutExtension(name));
                    WriteReplacing(path, source);
                    _log($"save-recovery: restored {name} from {snapshot.Name}/{name}"
                         + (isolated == null ? "." : $" (unreadable copy kept as {isolated})."));
                }
                catch (Exception error) when (IsFileError(error))
                {
                    _log($"save-recovery: restoring {name} from {snapshot.Name} failed: {error.Message}");
                }
                continue;
            }

            string? setAside = TryIsolate(path);
            _log($"save-recovery: {name} is unreadable and no snapshot has it"
                 + (setAside == null ? "." : $" (kept as {setAside})."));
        }
    }

    private void RestoreNumberedCompanions(Snapshot snapshot, string stem)
    {
        // Replace companions before publishing the recovered DAT. A kill during repair leaves the DAT eligible for retry.
        foreach (string suffix in NumberedCompanionSuffixes)
        {
            string name = stem + suffix;
            string path = Path.Combine(_directory, name);
            if (snapshot.Manifest.TryGetValue(name, out ManifestEntry? entry))
            {
                byte[] source = File.ReadAllBytes(Path.Combine(snapshot.Directory, name));
                if (!MatchesManifest(source, entry))
                    throw new IOException($"Snapshot companion {name} changed during recovery.");
                WriteReplacing(path, source);
            }
            else if (File.Exists(path) && TryIsolate(path) == null)
            {
                throw new IOException($"Cannot set aside unmatched companion {name}.");
            }
        }
    }

    /// <summary>The newest snapshot that holds <paramref name="name"/>, whose whole file set validates, and whose own
    /// copy of the file still decodes: a snapshot is validated before any of it is used.</summary>
    private bool FindSnapshotFile(
        IReadOnlyList<Snapshot> snapshots, string name, out byte[] bytes,
        [NotNullWhen(true)] out Snapshot? version)
    {
        bytes = [];
        version = null;
        string? dataName = HasNumberedSuffix(name, ".STH") ? Path.ChangeExtension(name, ".DAT") : null;
        byte[] currentData = [];
        if (dataName != null && !TryReadValid(dataName, Path.Combine(_directory, dataName), out currentData))
            return false;
        foreach (Snapshot snapshot in snapshots)
        {
            if (!snapshot.Manifest.TryGetValue(name, out ManifestEntry? entry)) continue;
            if (dataName != null && (!snapshot.Manifest.TryGetValue(dataName, out ManifestEntry? dataEntry)
                || !MatchesManifest(currentData, dataEntry))) continue;
            if (!ValidateSnapshot(snapshot)) continue;
            string path = Path.Combine(snapshot.Directory, name);
            try
            {
                byte[] source = File.ReadAllBytes(path);
                if (!MatchesManifest(source, entry)) continue;
                bytes = source;
                version = snapshot;
                return true;
            }
            catch (Exception error) when (IsFileError(error))
            {
                _log($"save-recovery: snapshot {snapshot.Name} cannot be read: {error.Message}");
            }
        }
        return false;
    }

    private static bool MatchesManifest(ReadOnlySpan<byte> bytes, ManifestEntry entry)
        => bytes.Length == entry.Length
            && string.Equals(Convert.ToHexStringLower(SHA256.HashData(bytes)), entry.Sha256, StringComparison.Ordinal);

    /// <summary>Every file of the version agrees with its manifest entry and still validates for this identity.</summary>
    private bool ValidateSnapshot(Snapshot snapshot, bool requireNumberedPayload = false)
    {
        if (snapshot.Validated is { } known) return known;
        bool valid = true;
        foreach ((string name, ManifestEntry entry) in snapshot.Manifest)
        {
            string path = Path.Combine(snapshot.Directory, name);
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                if (!MatchesManifest(bytes, entry) || !TryValidate(name, bytes, out _, requireNumberedPayload))
                {
                    _log($"save-recovery: snapshot {snapshot.Name} is incomplete or damaged at {name}; not used.");
                    valid = false;
                    break;
                }
            }
            catch (Exception error) when (IsFileError(error))
            {
                _log($"save-recovery: snapshot {snapshot.Name} cannot be read at {name}: {error.Message}");
                valid = false;
                break;
            }
        }
        snapshot.Validated = valid;
        return valid;
    }

    /// <summary>Complete versions, newest first. A version whose manifest cannot be read or names no file is dropped:
    /// the staged rename means it can only be a leftover.</summary>
    private IReadOnlyList<Snapshot> ReadSnapshots()
    {
        if (!Directory.Exists(_versionsRoot)) return [];
        string[] directories;
        try
        {
            directories = Directory.GetDirectories(_versionsRoot);
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: cannot list snapshots: {error.Message}");
            return [];
        }

        Array.Sort(directories, StringComparer.Ordinal);
        var snapshots = new List<Snapshot>();
        for (int i = directories.Length - 1; i >= 0; i--)
        {
            string directory = directories[i];
            Dictionary<string, ManifestEntry>? manifest = ReadManifest(directory);
            if (manifest == null)
            {
                _log($"save-recovery: dropping incomplete snapshot {Path.GetFileName(directory)}.");
                TryDeleteDirectory(directory);
                continue;
            }
            snapshots.Add(new Snapshot(Path.GetFileName(directory), directory, manifest));
        }
        return snapshots;
    }

    /// <summary>Keep the newest <see cref="RetainedVersionCount"/> complete versions and drop the rest.</summary>
    private void PruneVersions()
    {
        if (!Directory.Exists(_versionsRoot)) return;
        try
        {
            string[] directories = Directory.GetDirectories(_versionsRoot);
            if (directories.Length <= RetainedVersionCount) return;
            Array.Sort(directories, StringComparer.Ordinal);
            int kept = 0;
            for (int i = directories.Length - 1; i >= 0; i--)
            {
                string directory = directories[i];
                if (kept < RetainedVersionCount && ReadManifest(directory) is { } manifest
                    && ValidateSnapshot(new Snapshot(Path.GetFileName(directory), directory, manifest)))
                {
                    kept++;
                    continue;
                }
                if (TryDeleteDirectory(directory))
                    _log($"save-recovery: pruned snapshot {Path.GetFileName(directory)}.");
            }
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: pruning snapshots failed: {error.Message}");
        }
    }

    /// <summary><c>sha256 \t length \t name</c> per file under a header line, or null when the file is missing, empty
    /// or unparsable.</summary>
    private Dictionary<string, ManifestEntry>? ReadManifest(string directory)
    {
        string path = Path.Combine(directory, VersionManifestFileName);
        string[] lines;
        try
        {
            if (!File.Exists(path)) return null;
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: cannot read {path}: {error.Message}");
            return null;
        }

        if (lines.Length < 2 || !string.Equals(lines[0], ManifestHeader, StringComparison.Ordinal)) return null;
        var manifest = new Dictionary<string, ManifestEntry>(StringComparer.Ordinal);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] fields = lines[i].Split('\t');
            if (fields.Length != 3
                || fields[0].Length != 64
                || !long.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out long length)
                || !IsCapturedFileName(fields[2])
                || !manifest.TryAdd(fields[2], new ManifestEntry(fields[0], length)))
                return null;
        }
        return manifest.Count == 0 ? null : manifest;
    }

    private IEnumerable<string> EnumerateCaptureCandidates(bool requireReadableFiles)
    {
        if (!Directory.Exists(_directory)) return [];
        string[] paths;
        try
        {
            paths = Directory.GetFiles(_directory, "*", SearchOption.TopDirectoryOnly);
        }
        catch (Exception error) when (!requireReadableFiles && IsFileError(error))
        {
            _log($"save-recovery: cannot list the save directory: {error.Message}");
            return [];
        }

        var candidates = new List<string>(paths.Length);
        foreach (string path in paths)
        {
            if (IsCapturedFileName(Path.GetFileName(path))) candidates.Add(path);
        }
        candidates.Sort(StringComparer.Ordinal);
        return candidates;
    }

    /// <summary>SAVE.DAT, SAVE.BAK, RT.DAT, RT.BAK, the numbered SAVE##.DAT/.STH and their text sidecars: the native
    /// save set and nothing else (<c>$$SAVE.DAT</c>'s in-flight temporaries, isolated files and settings are skipped).</summary>
    internal static bool IsCapturedFileName(string name)
        => name is DirectoryNativeDatStore.SharedFileName or DirectoryNativeDatStore.SharedBackupFileName
            or DirectoryNativeDatStore.ReadTextFileName or DirectoryNativeDatStore.ReadTextBackupFileName
            || HasNumberedSuffix(name, ".DAT")
            || NumberedCompanionSuffixes.Any(suffix => HasNumberedSuffix(name, suffix));

    /// <summary><c>SAVE##.DAT</c> and <c>SAVE##.STH</c>, saving SAVE.DAT/SAVE.BAK themselves.</summary>
    private static bool IsNumberedFileName(string name)
        => HasNumberedSuffix(name, ".DAT") || HasNumberedSuffix(name, ".STH");

    private static bool HasNumberedSuffix(string name, string suffix)
    {
        if (!name.StartsWith("SAVE", StringComparison.Ordinal)
            || !name.EndsWith(suffix, StringComparison.Ordinal)
            || name.Length < 6 + suffix.Length) return false;
        ReadOnlySpan<char> slotText = name.AsSpan(4, name.Length - 4 - suffix.Length);
        return int.TryParse(slotText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int slot)
            && slotText.SequenceEqual(slot.ToString("00", CultureInfo.InvariantCulture));
    }

    private static string[] ProfileFileNames(NativeProfileFile file)
        => file == NativeProfileFile.Shared
            ? [DirectoryNativeDatStore.SharedFileName, DirectoryNativeDatStore.SharedBackupFileName]
            : [DirectoryNativeDatStore.ReadTextFileName, DirectoryNativeDatStore.ReadTextBackupFileName];

    /// <summary>Whether <paramref name="bytes"/> is what this profile's identity and codecs expect for
    /// <paramref name="name"/>; a text sidecar only has to exist.</summary>
    internal bool TryValidate(string name, ReadOnlySpan<byte> bytes, out string? error, bool requireNumberedPayload = false)
    {
        try
        {
            Validate(name, bytes, requireNumberedPayload);
            error = null;
            return true;
        }
        catch (Exception exception) when (
            exception is InvalidDataException or FormatException or ArgumentException
                or IndexOutOfRangeException or OverflowException)
        {
            error = exception.Message;
            return false;
        }
    }

    private void Validate(string name, ReadOnlySpan<byte> bytes, bool requireNumberedPayload)
    {
        if (name.EndsWith(".STH", StringComparison.OrdinalIgnoreCase))
        {
            NumberedThumbnailCodec.Decode(bytes);
            return;
        }
        bool readText =
            name.Equals(DirectoryNativeDatStore.ReadTextFileName, StringComparison.OrdinalIgnoreCase)
            || name.Equals(DirectoryNativeDatStore.ReadTextBackupFileName, StringComparison.OrdinalIgnoreCase);
        bool shared =
            name.Equals(DirectoryNativeDatStore.SharedFileName, StringComparison.OrdinalIgnoreCase)
            || name.Equals(DirectoryNativeDatStore.SharedBackupFileName, StringComparison.OrdinalIgnoreCase);
        if (readText)
        {
            ReadTextDatabaseCodec.Decode(bytes, _identity);
            return;
        }
        if (!shared && !IsNumberedFileName(name)) return;   // a text sidecar

        NativeSaveDocument document = NativeSaveContainerCodec.Decode(bytes);
        _identity.Validate(document.Metadata);
        if (shared)
        {
            // What the profile's loader reads: the shared payload must decode too, not just its container.
            SharedProfilePayloadCodec.Decode(document.Payload, document.Metadata);
            return;
        }

        // Container and identity are what AGE checks on load; the payload check only reports, since a build whose
        // numbered layout this port does not decode must not have its saves isolated.
        try
        {
            NativeNumberedSaveCodec.Decode(
                document.Payload, _identity.NumberedGfxRecordSize, _identity.NumberedSoundEffects);
        }
        catch (InvalidDataException) when (!requireNumberedPayload)
        {
            _log($"save-recovery: {name} has a numbered payload this build does not decode; its container is kept.");
        }
    }

    private bool TryReadValid(string name, string path) => TryReadValid(name, path, out _);

    private bool TryReadValid(string name, string path, out byte[] bytes)
    {
        bytes = [];
        try
        {
            byte[] source = File.ReadAllBytes(path);
            if (!TryValidate(name, source, out string? error))
            {
                _log($"save-recovery: {name} failed validation: {error}");
                return false;
            }
            bytes = source;
            return true;
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: {name} cannot be read: {error.Message}");
            return false;
        }
    }

    /// <summary>Keep a damaged file under a unique name. During repair, leave the original in place until replacement.</summary>
    private string? TryIsolate(string path, bool keepOriginal = false)
    {
        string target = path + IsolatedMarker
            + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)
            + "-" + Guid.NewGuid().ToString("N");
        try
        {
            if (keepOriginal)
                WriteThrough(target, File.ReadAllBytes(path));
            else
                File.Move(path, target);
            return Path.GetFileName(target);
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: cannot set aside {Path.GetFileName(path)}: {error.Message}");
        }
        return null;
    }

    private void DiscardStagingLeftovers()
    {
        if (!Directory.Exists(_stagingRoot)) return;
        try
        {
            foreach (string directory in Directory.GetDirectories(_stagingRoot))
            {
                if (!TryDeleteDirectory(directory)) continue;
                _log($"save-recovery: discarded incomplete capture {Path.GetFileName(directory)}.");
            }
        }
        catch (Exception error) when (IsFileError(error))
        {
            _log($"save-recovery: cannot clean the staging directory: {error.Message}");
        }
    }

    private string NewVersionName()
    {
        _lastVersionTicks = Math.Max(DateTime.UtcNow.Ticks, _lastVersionTicks + 1);
        return new DateTime(_lastVersionTicks, DateTimeKind.Utc)
            .ToString("yyyyMMdd-HHmmssfffffff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N");
    }

    /// <summary>Write through a unique sibling and move it into place, so a crash mid-restore leaves the previous
    /// file rather than a truncated one.</summary>
    private static void WriteReplacing(string path, ReadOnlySpan<byte> data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".restore-" + Guid.NewGuid().ToString("N");
        try
        {
            WriteThrough(temporary, data);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            TryDelete(temporary);
        }
    }

    internal static void WriteThrough(string path, ReadOnlySpan<byte> data)
    {
        using var stream = new FileStream(
            path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, FileOptions.SequentialScan);
        stream.Write(data);
        stream.Flush(flushToDisk: true);
    }

    private static bool TryDelete(string path)
    {
        try
        {
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }
        catch (Exception error) when (IsFileError(error))
        {
            return false;
        }
    }

    private static bool TryDeleteDirectory(string path)
    {
        try
        {
            if (!Directory.Exists(path)) return false;
            Directory.Delete(path, recursive: true);
            return true;
        }
        catch (Exception error) when (IsFileError(error))
        {
            return false;
        }
    }

    private static bool IsFileError(Exception error)
        => error is IOException or UnauthorizedAccessException or NotSupportedException;

    private sealed record ManifestEntry(string Sha256, long Length);

    private sealed class Snapshot(string name, string directory, Dictionary<string, ManifestEntry> manifest)
    {
        public string Name { get; } = name;
        public string Directory { get; } = directory;
        public Dictionary<string, ManifestEntry> Manifest { get; } = manifest;

        /// <summary>The result of this run's whole-file-set check, so one snapshot is not read twice.</summary>
        public bool? Validated { get; set; }
    }
}
