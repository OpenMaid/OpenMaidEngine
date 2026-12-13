using Ome.Engine.Model;
using Ome.Engine.Persistence;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Ome.Android.Hosting;

/// <summary>
/// The phone's save repair contract (<see cref="AndroidSaveRecovery"/>): a corrupt primary is restored from AGE's own
/// native backup first, then from the newest complete checkpoint whose manifest and codecs still agree, while a valid
/// primary is never rewritten. Every fixture here is a real native file built by the production codecs; faults are
/// real files (truncated, garbage, half-written, missing), never mocks.
/// </summary>
public sealed class AndroidSaveRecoveryTests : IDisposable
{
    private static readonly NativeSystemTime Time = new(2026, 11, 0, 8, 12, 0, 0, 0);

    private static readonly NativeSaveIdentity Identity =
        new(NativeSaveMagic.S4SD, 0x4a343234, "bg0", 3, 10);

    private readonly string _root = Directory.CreateTempSubdirectory("ome-android-recovery-").FullName;
    private readonly List<string> _log = [];

    private DirectoryNativeDatStore Store => new(_root, Identity);

    private AndroidSaveRecovery Recovery => new(_root, Identity, _log.Add);

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    // ---- shared SAVE.DAT / RT.DAT unaffected while valid ----

    [Fact]
    public void AValidPrimaryIsKeptByteForByte_AndItsOlderBackupIsLeftAlone()
    {
        byte[] primary = SharedFile(2);
        byte[] backup = SharedFile(1);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), primary);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), backup);

        Recovery.Recover();

        Assert.Equal(2, SharedCell());
        Assert.Equal(primary, File.ReadAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName)));
        Assert.Equal(backup, File.ReadAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName)));
        Assert.Empty(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
    }

    [Fact]
    public void AValidPrimaryIsKept_EvenWhenTheBackupDoesNotValidate()
    {
        byte[] primary = SharedFile(2);
        byte[] garbage = [0x13, 0x37, 0x00, 0x01, 0x02];
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), primary);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), garbage);

        Recovery.Recover();

        Assert.Equal(2, SharedCell());
        Assert.Equal(garbage, File.ReadAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName)));
        Assert.Empty(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
    }

    // ---- native backup fallback (AGE's own previous write) ----

    [Fact]
    public void ACorruptSharedPrimaryIsRestoredFromTheNativeBackup_AndTheBadCopyIsIsolated()
    {
        byte[] backup = SharedFile(7);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), backup);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), Truncated(backup));

        Recovery.Recover();

        Assert.Equal(7, SharedCell());
        Assert.Equal(backup, File.ReadAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName)));
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
        Assert.Contains(_log, line => line.Contains("restored SAVE.DAT from SAVE.BAK"));
    }

    [Fact]
    public void ACorruptReadTextPrimaryIsRestoredFromTheNativeBackup_AndTheBadCopyIsIsolated()
    {
        byte[] backup = ReadTextFile(0x11);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextBackupFileName), backup);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), Truncated(backup));

        Recovery.Recover();

        Assert.True(Store.LoadReadText()!.Records.ContainsKey(0x11));
        Assert.Equal(backup, File.ReadAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName)));
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.ReadTextFileName));
    }

    [Fact]
    public void AMissingPrimaryIsRestoredFromTheNativeBackup()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), SharedFile(9));

        Recovery.Recover();

        Assert.Equal(9, SharedCell());
        Assert.Empty(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
    }

    // ---- checkpoints and the newest complete verified snapshot ----

    [Fact]
    public void RepeatedCheckpointsAreBothComplete_AndTheNewestSnapshotIsUsed()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(1));
        Recovery.Checkpoint();
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(2));
        Recovery.Checkpoint();

        string[] versions = VersionDirectories();
        Assert.Equal(2, versions.Length);
        Assert.All(versions, version =>
            Assert.True(File.Exists(Path.Combine(version, AndroidSaveRecovery.VersionManifestFileName))));

        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xde, 0xad]);
        Recovery.Recover();

        Assert.Equal(2, SharedCell());
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
        Assert.Contains(_log, line => line.Contains("restored SAVE.DAT from"));
    }

    [Fact]
    public void ADamagedNewestSnapshotIsSkippedForTheLastCompleteOne()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(1));
        Recovery.Checkpoint();
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(2));
        Recovery.Checkpoint();

        string newest = VersionDirectories()[^1];
        File.WriteAllBytes(Path.Combine(newest, DirectoryNativeDatStore.SharedFileName), [0x00, 0x01]);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xde, 0xad]);

        Recovery.Recover();

        Assert.Equal(1, SharedCell());
        Assert.Contains(_log, line => line.Contains("is incomplete or damaged at SAVE.DAT"));
    }

    [Fact]
    public void ReadTextIsRestoredFromASnapshotWhenBothNativeFilesFail()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), ReadTextFile(0x21));
        Recovery.Checkpoint();

        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), [0x01, 0x02, 0x03]);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextBackupFileName), [0x04, 0x05]);

        Recovery.Recover();

        Assert.True(Store.LoadReadText()!.Records.ContainsKey(0x21));
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.ReadTextFileName));
    }

    [Fact]
    public void RecoverLeavesAFreshProfileEmpty()
    {
        Recovery.Recover();

        Assert.False(File.Exists(PathOf(DirectoryNativeDatStore.SharedFileName)));
        Assert.False(File.Exists(PathOf(DirectoryNativeDatStore.ReadTextFileName)));
        Assert.Empty(Recovery.SetAsideUnreadable(NativeProfileFile.Shared));
        Assert.Empty(Recovery.SetAsideUnreadable(NativeProfileFile.ReadText));
    }

    [Fact]
    public void RecoverIsolatesAnUnreadablePrimary_WhenNoBackupOrSnapshotExists()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xba, 0xad]);

        Recovery.Recover();

        Assert.False(File.Exists(PathOf(DirectoryNativeDatStore.SharedFileName)));
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
        Assert.Contains(_log, line => line.Contains("no valid backup or snapshot exists"));
    }

    [Fact]
    public void AnInterruptedCaptureIsDiscarded_AndTheLastCompleteSnapshotIsKept()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(4));
        Recovery.Checkpoint();

        string staging = Path.Combine(
            _root, AndroidSaveRecovery.RecoveryDirectoryName, "staging", "20260101-000000000-deadbeef");
        Directory.CreateDirectory(staging);
        File.WriteAllBytes(Path.Combine(staging, DirectoryNativeDatStore.SharedFileName), SharedFile(99));

        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xba, 0xad]);
        Recovery.Recover();

        Assert.Equal(4, SharedCell());
        Assert.Empty(Directory.GetDirectories(Path.Combine(
            _root, AndroidSaveRecovery.RecoveryDirectoryName, "staging")));
        Assert.Single(VersionDirectories());
    }

    [Fact]
    public void ARepeatedWriteRepairedFromTheNativeBackupKeepsTheLastGoodSharedSave()
    {
        var store = new AndroidSaveStore(_root, Store, _log.Add);
        store.SaveShared(SharedPayload(7), Time, 0);
        store.SaveShared(SharedPayload(8), Time, 0);   // SAVE.DAT = 8, SAVE.BAK = 7
        store.Checkpoint();

        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xba, 0xad]);   // killed mid-write
        store.Recover();

        Assert.Equal(7, SharedCell());
        Assert.Contains(_log, line => line.Contains("restored SAVE.DAT from SAVE.BAK"));
    }

    [Theory]
    [InlineData(false, "SAVE.DAT", "SAVE.BAK")]
    [InlineData(true, "RT.DAT", "RT.BAK")]
    public void FailedBackupRotationKeepsThePrimaryAndAllowsRetry(bool readText, string primary, string backup)
    {
        var store = new AndroidSaveStore(_root, Store, _log.Add);
        void Save(int marker)
        {
            if (readText)
                store.SaveReadText(new ReadTextDatabaseSnapshot([new ReadTextScriptRecord((uint)marker, [0, 1])]));
            else
                store.SaveShared(SharedPayload(marker), Time, 0);
        }

        Save(7);
        byte[] original = File.ReadAllBytes(PathOf(primary));
        Directory.CreateDirectory(PathOf(backup));

        Exception? failure = Record.Exception(() => Save(8));

        Assert.True(failure is IOException or UnauthorizedAccessException, failure?.ToString());
        Assert.Equal(original, File.ReadAllBytes(PathOf(primary)));
        Assert.Empty(Directory.GetFiles(_root, primary + ".pending-*"));

        Directory.Delete(PathOf(backup));
        Save(8);
        byte[] second = File.ReadAllBytes(PathOf(primary));
        Assert.NotEqual(original, second);
        Assert.Equal(original, File.ReadAllBytes(PathOf(backup)));
        Save(9);
        Assert.Equal(second, File.ReadAllBytes(PathOf(backup)));

        // A torn primary must not rotate over the last good backup on the next write.
        File.WriteAllBytes(PathOf(primary), [0xba, 0xad]);
        Save(10);
        Assert.Equal(second, File.ReadAllBytes(PathOf(backup)));
    }

    [Fact]
    public void NativeBackupRecoveryWorksWhenTheSnapshotDirectoryIsUnavailable()
    {
        File.WriteAllBytes(PathOf(AndroidSaveRecovery.RecoveryDirectoryName), [0x00]);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), SharedFile(7));
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), [0xba, 0xad]);

        Recovery.Recover();

        Assert.Equal(7, SharedCell());
        Assert.Single(IsolatedFiles(DirectoryNativeDatStore.SharedFileName));
    }

    // ---- numbered DAT/STH repair from the checkpoint ----

    [Fact]
    public void ADeletedNumberedSlotStaysDeletedAfterRestart()
    {
        SaveNumbered(3, 42);
        Store.SaveNumberedThumbnail(3, Thumbnail());
        Recovery.Checkpoint();
        Assert.Equal(0, Store.DeleteNumberedPair(3));

        Recovery.Recover();

        Assert.False(Store.HasNumberedSave(3));
        Assert.False(Store.HasNumberedThumbnail(3));
        Assert.Single(VersionDirectories());
    }

    [Fact]
    public void AnInterruptedNumberedWriteIsRestoredWithItsThumbnail()
    {
        byte[] thumbnail = Thumbnail();
        SaveNumbered(3, 42);
        Store.SaveNumberedThumbnail(3, thumbnail);
        Recovery.Checkpoint();

        // The kill: the container is torn and the thumbnail never fully reached disk.
        File.WriteAllBytes(PathOf("SAVE03.DAT"), [0xba, 0xad]);
        File.WriteAllBytes(PathOf("SAVE03.STH"), [0x42]);

        Recovery.Recover();

        Assert.Equal(42, NumberedMarker(3));
        Assert.Equal(thumbnail, Store.LoadNumberedThumbnail(3));
        Assert.Single(IsolatedFiles("SAVE03.DAT"));
    }

    [Fact]
    public void AStaleWriteTemporaryIsNotTrusted_WhenTheNumberedSaveIsCorrupt()
    {
        SaveNumbered(3, 42);
        Recovery.Checkpoint();

        // Crash inside WriteReplacing: the half-written sibling survives and the target is torn.
        byte[] stale = [0x00, 0x01, 0x02, 0x03];
        File.WriteAllBytes(PathOf("SAVE03.DAT.tmp"), stale);
        File.WriteAllBytes(PathOf("SAVE03.DAT"), [0xba, 0xad]);

        Recovery.Recover();

        Assert.Equal(42, NumberedMarker(3));
        Assert.Equal(stale, File.ReadAllBytes(PathOf("SAVE03.DAT.tmp")));
    }

    [Fact]
    public void OnlyTheCorruptThumbnailIsRestored_WhenTheSaveItselfStillValidates()
    {
        byte[] thumbnail = Thumbnail();
        SaveNumbered(3, 42);
        Store.SaveNumberedThumbnail(3, thumbnail);
        Recovery.Checkpoint();

        byte[] saved = File.ReadAllBytes(PathOf("SAVE03.DAT"));
        File.WriteAllBytes(PathOf("SAVE03.STH"), [0x42]);

        Recovery.Recover();

        Assert.Equal(saved, File.ReadAllBytes(PathOf("SAVE03.DAT")));
        Assert.Equal(thumbnail, Store.LoadNumberedThumbnail(3));
    }

    [Fact]
    public void RestoringNumberedDataAlsoRestoresTheSameVersionsThumbnailAndSidecar()
    {
        byte[] thumbnail = Thumbnail();
        SaveNumbered(3, 42);
        Store.SaveNumberedThumbnail(3, thumbnail);
        File.WriteAllText(PathOf("SAVE03.mods.toml"), "original");
        Recovery.Checkpoint();

        Store.SaveNumberedThumbnail(3, Thumbnail(0xc0));
        File.WriteAllText(PathOf("SAVE03.mods.toml"), "newer");
        File.WriteAllBytes(PathOf("SAVE03.DAT"), [0xba, 0xad]);
        Recovery.Recover();

        Assert.Equal(42, NumberedMarker(3));
        Assert.Equal(thumbnail, Store.LoadNumberedThumbnail(3));
        Assert.Equal("original", File.ReadAllText(PathOf("SAVE03.mods.toml")));
    }

    [Fact]
    public void ACorruptThumbnailIsNotReplacedWithOneFromADifferentSave()
    {
        SaveNumbered(3, 42);
        Store.SaveNumberedThumbnail(3, Thumbnail());
        Recovery.Checkpoint();

        SaveNumbered(3, 43);
        File.WriteAllBytes(PathOf("SAVE03.STH"), [0xba, 0xad]);
        Recovery.Recover();

        Assert.Equal(43, NumberedMarker(3));
        Assert.False(Store.HasNumberedThumbnail(3));
        Assert.Single(IsolatedFiles("SAVE03.STH"));
    }

    [Fact]
    public void AnUnreadableNumberedSaveWithNoSnapshotIsIsolated_NotLeftInPlace()
    {
        File.WriteAllBytes(PathOf("SAVE07.DAT"), [0xba, 0xad]);

        Recovery.Recover();

        Assert.False(File.Exists(PathOf("SAVE07.DAT")));
        Assert.Single(IsolatedFiles("SAVE07.DAT"));
        Assert.Contains(_log, line => line.Contains("SAVE07.DAT is unreadable and no snapshot has it"));
    }

    [Fact]
    public void CheckpointSkipsFilesThatDoNotValidate_AndCapturesTheRest()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), SharedFile(5));
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), ReadTextFile(0x21));
        File.WriteAllBytes(PathOf("SAVE02.DAT"), [0xba, 0xad]);

        Recovery.Checkpoint();

        string captured = string.Join('\n',
            File.ReadAllLines(Path.Combine(VersionDirectories()[0], AndroidSaveRecovery.VersionManifestFileName)));
        Assert.Contains("\t" + DirectoryNativeDatStore.SharedFileName, captured);
        Assert.Contains("\t" + DirectoryNativeDatStore.ReadTextFileName, captured);
        Assert.DoesNotContain("\tSAVE02.DAT", captured);
        Assert.Contains(_log, line => line.Contains("checkpoint skipped SAVE02.DAT"));
    }

    // ---- unique isolation ----

    [Fact]
    public void SetAsideUnreadableMovesThePrimaryAndItsBackupUnderNewNames()
    {
        byte[] primary = SharedFile(2);
        byte[] backup = SharedFile(1);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedFileName), primary);
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.SharedBackupFileName), backup);

        IReadOnlyList<string> moved = Recovery.SetAsideUnreadable(NativeProfileFile.Shared);

        Assert.Equal(2, moved.Count);
        Assert.All(moved, name => Assert.StartsWith("SAVE.", name));
        Assert.Equal(primary, File.ReadAllBytes(PathOf(moved[0])));
        Assert.Equal(backup, File.ReadAllBytes(PathOf(moved[1])));
        Assert.False(File.Exists(PathOf(DirectoryNativeDatStore.SharedFileName)));
        Assert.False(File.Exists(PathOf(DirectoryNativeDatStore.SharedBackupFileName)));
    }

    [Fact]
    public void RepeatedIsolationInTheSameSecondGetsUniqueNames_AndLosesNoBytes()
    {
        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), [0x01, 0x02, 0x03]);
        IReadOnlyList<string> first = Recovery.SetAsideUnreadable(NativeProfileFile.ReadText);

        File.WriteAllBytes(PathOf(DirectoryNativeDatStore.ReadTextFileName), [0x04, 0x05, 0x06]);
        IReadOnlyList<string> second = Recovery.SetAsideUnreadable(NativeProfileFile.ReadText);

        Assert.Single(first);
        Assert.Single(second);
        Assert.NotEqual(first[0], second[0]);
        Assert.All(first.Concat(second), name => Assert.StartsWith("RT.DAT.unreadable-", name));
        Assert.Equal(new byte[] { 0x01, 0x02, 0x03 }, File.ReadAllBytes(PathOf(first[0])));
        Assert.Equal(new byte[] { 0x04, 0x05, 0x06 }, File.ReadAllBytes(PathOf(second[0])));
    }

    [Fact]
    public void IsolationMovesNothingWhenTheProfileFilesAreAbsent()
    {
        Assert.Empty(Recovery.SetAsideUnreadable(NativeProfileFile.Shared));
        Assert.Empty(Recovery.SetAsideUnreadable(NativeProfileFile.ReadText));
    }

    [Fact]
    public void RestoreZipKeepsAPreRestoreCheckpointAndPublishesTheImportedSaveSet()
    {
        byte[] importedProfile = SharedFile(1);
        File.WriteAllBytes(PathOf("SAVE.DAT"), importedProfile);
        SaveNumbered(0, 100);
        SaveNumbered(-1, 300);
        File.WriteAllText(PathOf("SAVE00.mods.toml"), "imported");
        string zip = PackageCheckpoint();

        byte[] previousProfile = SharedFile(2);
        File.WriteAllBytes(PathOf("SAVE.DAT"), previousProfile);
        SaveNumbered(0, 200);
        SaveNumbered(1, 201);
        File.WriteAllText(PathOf("SAVE00.mods.toml"), "current");
        File.WriteAllText(PathOf("SAVE00.modstate.json"), "stale");
        var store = new AndroidSaveStore(_root, Store, _log.Add);
        store.RestoreArchive(zip, "bg0");

        Assert.Equal(1, SharedCell());
        Assert.Equal(100, NumberedMarker(0));
        Assert.Equal(201, NumberedMarker(1));
        Assert.Equal(300, NumberedMarker(-1));
        Assert.Equal("imported", File.ReadAllText(PathOf("SAVE00.mods.toml")));
        Assert.False(File.Exists(PathOf("SAVE00.modstate.json")));
        Assert.False(store.HasPendingArchiveRestore);
        string[] versions = VersionDirectories();
        Assert.Equal(3, versions.Length);
        Assert.Equal(previousProfile, File.ReadAllBytes(Path.Combine(versions[^2], "SAVE.DAT")));
        Assert.Equal(importedProfile, File.ReadAllBytes(Path.Combine(versions[^1], "SAVE.DAT")));
    }

    [Theory]
    [InlineData("hash")]
    [InlineData("container")]
    [InlineData("payload")]
    [InlineData("game")]
    public void InvalidZipLeavesValidSavesAndCheckpointsUntouched(string damage)
    {
        File.WriteAllBytes(PathOf("SAVE.DAT"), SharedFile(7));
        SaveNumbered(0, 100);
        string checkpoint = Recovery.CaptureCheckpoint()!;
        string zip = PathOf("restore.zip");
        if (damage is "container" or "payload")
        {
            byte[] invalid = [1, 2, 3, 4];
            if (damage == "payload") invalid = NativeSaveContainerCodec.Encode(invalid, Metadata());
            string hash = Convert.ToHexStringLower(SHA256.HashData(invalid));
            File.WriteAllBytes(Path.Combine(checkpoint, "SAVE00.DAT"), invalid);
            File.WriteAllText(Path.Combine(checkpoint, "manifest.txt"),
                $"{AndroidSaveRecovery.ManifestHeader}\n{hash}\t{invalid.Length}\tSAVE00.DAT\n");
        }
        AndroidSaveArchive.Create(checkpoint, damage == "game" ? "kamidori" : "bg0", zip);
        if (damage == "hash")
        {
            using var archive = ZipFile.Open(zip, ZipArchiveMode.Update);
            int length = (int)archive.GetEntry("SAVE00.DAT")!.Length;
            archive.GetEntry("SAVE00.DAT")!.Delete();
            using Stream changed = archive.CreateEntry("SAVE00.DAT").Open();
            changed.Write(new byte[length]);
        }
        File.WriteAllBytes(PathOf("SAVE.DAT"), SharedFile(9));
        SaveNumbered(0, 200);

        Assert.Throws<InvalidDataException>(() => Recovery.RestoreArchive(zip, "bg0"));
        Assert.Equal(9, SharedCell());
        Assert.Equal(200, NumberedMarker(0));
        Assert.Single(VersionDirectories());
        Assert.False(Recovery.HasPendingArchiveRestore);
    }

    [Fact]
    public void RecoveryReplaysAPublishedArchiveBeforeOpeningTheProfile()
    {
        File.WriteAllBytes(PathOf("SAVE.DAT"), SharedFile(1));
        SaveNumbered(0, 100);
        string zip = PackageCheckpoint();
        File.WriteAllBytes(PathOf("SAVE.DAT"), SharedFile(2));
        SaveNumbered(0, 200);
        string pending = Directory.CreateDirectory(PathOf(".ome-recovery/pending-archive")).FullName;
        AndroidSaveArchive.StageRestore(zip, "bg0", pending);

        Recovery.Recover();

        Assert.Equal(1, SharedCell());
        Assert.Equal(100, NumberedMarker(0));
        Assert.False(Directory.Exists(pending));
        Assert.Equal(2, VersionDirectories().Length);
    }

    private string PackageCheckpoint()
    {
        string zip = PathOf("restore.zip");
        AndroidSaveArchive.Create(Recovery.CaptureCheckpoint()!, "bg0", zip);
        return zip;
    }

    // ---- native fixtures (real codecs, no mocks) ----

    private static NativeSaveMetadata Metadata(uint accumulatedSeconds = 0)
        => Identity.CreateMetadata(Time, accumulatedSeconds);

    private static byte[] SharedPayload(int cell)
        => SharedProfilePayloadCodec.Encode(
            new SharedProfilePayload(integerCells: [new KeyValuePair<int, uint>(0x900, (uint)cell)]),
            Metadata());

    private static byte[] SharedFile(int cell)
        => NativeSaveContainerCodec.Encode(SharedPayload(cell), Metadata());

    private static byte[] ReadTextFile(uint scriptId)
        => ReadTextDatabaseCodec.Encode(
            new ReadTextDatabaseSnapshot([new ReadTextScriptRecord(scriptId, [0, 1])]), Identity);

    private static byte[] Thumbnail(byte firstRed = 0x10)
        => NumberedThumbnailCodec.Encode(new RgbaImage(2, 2,
            [firstRed, 0x20, 0x30, 0xff, 0x40, 0x50, 0x60, 0xff,
             0x70, 0x80, 0x90, 0xff, 0xa0, 0xb0, 0xc0, 0xff]));

    private static byte[] Truncated(byte[] source) => source[..(source.Length / 2)];

    private static NativeNumberedSaveState NumberedState(int marker)
        => NativeNumberedSaveCodec.Empty([new NativeSavedScriptFrame(-1, 0x10, [], 8, -1)]) with
        {
            IntegerGlobals = [marker],
        };

    private void SaveNumbered(int slot, int marker)
        => Store.SaveNumbered(slot, NativeNumberedSaveCodec.Encode(NumberedState(marker)), Time, 0);

    private int NumberedMarker(int slot)
    {
        NativeSaveDocument document = Store.LoadNumbered(slot)!;
        return NativeNumberedSaveCodec.Decode(
            document.Payload, Identity.NumberedGfxRecordSize, Identity.NumberedSoundEffects).IntegerGlobals[0];
    }

    private int SharedCell()
    {
        NativeSaveDocument document = Store.LoadShared()!;
        return (int)SharedProfilePayloadCodec.Decode(document.Payload, document.Metadata).IntegerCells[0x900];
    }

    // ---- filesystem helpers ----

    private string PathOf(string name) => Path.Combine(_root, name);

    private string[] IsolatedFiles(string name)
        => Directory.GetFiles(_root, name + AndroidSaveRecovery.IsolatedMarker + "*");

    private string[] VersionDirectories()
    {
        string root = Path.Combine(_root, AndroidSaveRecovery.RecoveryDirectoryName, "versions");
        string[] directories = Directory.GetDirectories(root);
        Array.Sort(directories, StringComparer.Ordinal);
        return directories;
    }
}
