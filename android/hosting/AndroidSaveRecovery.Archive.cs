using static Ome.Android.Hosting.AndroidUiText;

namespace Ome.Android.Hosting;

internal sealed partial class AndroidSaveRecovery
{
    private string PendingArchive => Path.Combine(Path.GetDirectoryName(_stagingRoot)!, "pending-archive");
    internal bool HasPendingArchiveRestore => Directory.Exists(PendingArchive);

    // The caller owns the profile run lock and has reached a VM boundary. A validated archive is
    // published on the save volume as a replayable transaction before touching the live save set.
    internal void RestoreArchive(string archivePath, string gameId)
    {
        if (HasPendingArchiveRestore) throw new IOException(T("The previous save restore has not finished.", "上一次存档恢复尚未完成。"));
        string staging = Path.Combine(_stagingRoot, NewVersionName());
        Directory.CreateDirectory(staging);
        try
        {
            AndroidSaveArchive.StageRestore(archivePath, gameId, staging);
            Snapshot snapshot = ReadArchiveSnapshot(staging);
            CheckRestoreTargets(snapshot);
            CaptureCheckpoint(requireReadableFiles: true);
            Directory.Move(staging, PendingArchive);
            CompleteArchiveRestore();
        }
        finally
        {
            TryDeleteDirectory(staging);
        }
    }

    private void CompleteArchiveRestore()
    {
        Snapshot snapshot = ReadArchiveSnapshot(PendingArchive);
        CheckRestoreTargets(snapshot);
        var numbers = snapshot.Manifest.Keys.Where(name => HasNumberedSuffix(name, ".DAT")).ToArray();
        foreach (string name in snapshot.Manifest.Keys)
        {
            if (HasNumberedSuffix(name, ".DAT") || IsNumberedCompanion(name)) continue;
            RestoreArchiveFile(snapshot, name);
        }
        foreach (string data in numbers)
        {
            string stem = Path.GetFileNameWithoutExtension(data);
            foreach (string suffix in NumberedCompanionSuffixes)
            {
                string name = stem + suffix;
                if (snapshot.Manifest.ContainsKey(name)) RestoreArchiveFile(snapshot, name);
                else File.Delete(Path.Combine(_directory, name));
            }
            RestoreArchiveFile(snapshot, data);
        }
        if (CaptureCheckpoint(requireReadableFiles: true) == null)
            throw new IOException(T("No checkpoint could be made of the restored saves.", "无法为恢复后的存档建立检查点。"));

        // Retire the transaction with a rename. A kill during cleanup can only leave ordinary staging files.
        string completed = Path.Combine(_stagingRoot, NewVersionName());
        Directory.Move(PendingArchive, completed);
        TryDeleteDirectory(completed);
        _log("save-recovery: restored save ZIP and refreshed the checkpoint.");
    }

    private Snapshot ReadArchiveSnapshot(string directory)
    {
        var manifest = ReadManifest(directory) ?? throw new InvalidDataException(T("The save restore manifest is invalid.", "存档恢复清单无效。"));
        var snapshot = new Snapshot(Path.GetFileName(directory), directory, manifest);
        if (!ValidateSnapshot(snapshot, requireNumberedPayload: true) || manifest.Keys.All(IsNumberedCompanion))
            throw new InvalidDataException(T("The backup is damaged, or the current game cannot read it.", "存档备份损坏，或无法由当前游戏读取。"));
        return snapshot;
    }

    private void CheckRestoreTargets(Snapshot snapshot)
    {
        foreach (string name in snapshot.Manifest.Keys)
        {
            if (IsNumberedCompanion(name)) continue;
            RequireFileOrMissing(Path.Combine(_directory, name));
            if (!HasNumberedSuffix(name, ".DAT")) continue;
            string stem = Path.GetFileNameWithoutExtension(name);
            foreach (string suffix in NumberedCompanionSuffixes)
                RequireFileOrMissing(Path.Combine(_directory, stem + suffix));
        }
    }

    private static void RequireFileOrMissing(string path)
    {
        try
        {
            if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                throw new IOException(T($"The save path {path} cannot be replaced safely.", $"无法安全替换存档路径 {path}。"));
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException) { }
    }

    private void RestoreArchiveFile(Snapshot snapshot, string name)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(snapshot.Directory, name));
        if (!MatchesManifest(bytes, snapshot.Manifest[name]))
            throw new InvalidDataException(T($"The backup changed during the restore: {name}.", $"存档备份在恢复期间发生变化：{name}。"));
        WriteReplacing(Path.Combine(_directory, name), bytes);
    }

    private static bool IsNumberedCompanion(string name)
        => NumberedCompanionSuffixes.Any(suffix => HasNumberedSuffix(name, suffix));
}
