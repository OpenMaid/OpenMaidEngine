using Ome.Engine.Persistence;

namespace Ome.Android.Hosting;

/// <summary>Preserves the native file formats and keeps a valid backup throughout profile writes.</summary>
internal sealed class AndroidSaveStore : INativeDatStore
{
    private readonly string _directory;
    private readonly INativeDatStore _inner;
    private readonly AndroidSaveRecovery _recovery;

    public AndroidSaveStore(string directory, INativeDatStore inner, Action<string> log)
    {
        _directory = Path.GetFullPath(directory);
        _inner = inner;
        _recovery = new AndroidSaveRecovery(_directory, inner.Identity, log);
    }

    public NativeSaveIdentity Identity => _inner.Identity;
    public void Recover() => _recovery.Recover();
    public void Checkpoint() => _recovery.Checkpoint();
    public string? CaptureCheckpoint() => _recovery.CaptureCheckpoint();
    public bool HasPendingArchiveRestore => _recovery.HasPendingArchiveRestore;
    public void RestoreArchive(string archive, string gameId) => _recovery.RestoreArchive(archive, gameId);
    public IReadOnlyList<string> SetAsideUnreadable(NativeProfileFile file) => _recovery.SetAsideUnreadable(file);

    public NativeSaveDocument? LoadShared() => _inner.LoadShared();
    public ReadTextDatabaseSnapshot? LoadReadText() => _inner.LoadReadText();

    public void SaveShared(ReadOnlySpan<byte> payload, NativeSystemTime timestamp, uint accumulatedPlaySeconds)
    {
        var encoded = NativeSaveContainerCodec.Encode(payload, Identity.CreateMetadata(timestamp, accumulatedPlaySeconds));
        WriteProfile(DirectoryNativeDatStore.SharedFileName, DirectoryNativeDatStore.SharedBackupFileName, encoded);
    }

    public void SaveReadText(ReadTextDatabaseSnapshot snapshot)
    {
        var encoded = ReadTextDatabaseCodec.Encode(snapshot, Identity);
        WriteProfile(DirectoryNativeDatStore.ReadTextFileName, DirectoryNativeDatStore.ReadTextBackupFileName, encoded);
    }

    private void WriteProfile(string file, string backupFile, byte[] encoded)
    {
        Directory.CreateDirectory(_directory);
        string primary = Path.Combine(_directory, file);
        string backup = Path.Combine(_directory, backupFile);
        string temporary = primary + ".pending-" + Guid.NewGuid().ToString("N");
        string backupTemporary = temporary + ".backup";
        try
        {
            AndroidSaveRecovery.WriteThrough(temporary, encoded);
            if (ReadValidPrimary(primary, file) is { } previous)
            {
                AndroidSaveRecovery.WriteThrough(backupTemporary, previous);
                File.Move(backupTemporary, backup, overwrite: true);
            }
            File.Move(temporary, primary, overwrite: true);
        }
        finally
        {
            TryDelete(temporary);
            TryDelete(backupTemporary);
        }
    }

    private byte[]? ReadValidPrimary(string path, string file)
    {
        try
        {
            byte[] data = File.ReadAllBytes(path);
            return _recovery.TryValidate(file, data, out _) ? data : null;
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    public NativeSaveMetadata? QueryNumberedMetadata(int slot) => _inner.QueryNumberedMetadata(slot);
    public NativeSaveDocument? LoadNumbered(int slot) => _inner.LoadNumbered(slot);
    public NativeNumberedSaveFile? LoadNumberedFile(int slot) => _inner.LoadNumberedFile(slot);
    public bool HasNumberedSave(int slot) => _inner.HasNumberedSave(slot);
    public bool HasNumberedThumbnail(int slot) => _inner.HasNumberedThumbnail(slot);
    public byte[]? LoadNumberedThumbnail(int slot) => _inner.LoadNumberedThumbnail(slot);

    public void SaveNumbered(int slot, ReadOnlySpan<byte> payload, NativeSystemTime timestamp, uint accumulatedPlaySeconds)
        => _inner.SaveNumbered(slot, payload, timestamp, accumulatedPlaySeconds);

    public void SaveNumberedFile(int slot, ReadOnlySpan<byte> payload, ReadOnlySpan<byte> historyTail,
                                 NativeSystemTime timestamp, uint accumulatedPlaySeconds)
        => _inner.SaveNumberedFile(slot, payload, historyTail, timestamp, accumulatedPlaySeconds);

    public void SaveNumberedFile(int slot, ReadOnlySpan<byte> payload, ReadOnlySpan<byte> historyTail,
                                 NativeSystemTime timestamp, uint accumulatedPlaySeconds,
                                 IReadOnlyDictionary<string, string?> sidecars)
        => _inner.SaveNumberedFile(slot, payload, historyTail, timestamp, accumulatedPlaySeconds, sidecars);

    public void SaveNumberedThumbnail(int slot, ReadOnlySpan<byte> data) => _inner.SaveNumberedThumbnail(slot, data);
    public int DeleteNumberedPair(int slot) => _inner.DeleteNumberedPair(slot);
    public int CopyNumberedPair(int sourceSlot, int destinationSlot) => _inner.CopyNumberedPair(sourceSlot, destinationSlot);
}
