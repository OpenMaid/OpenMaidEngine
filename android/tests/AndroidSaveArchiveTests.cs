using System.IO.Compression;
using System.Security.Cryptography;
using Ome.Android.Hosting;

public sealed class AndroidSaveArchiveTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("ome-saf-archive-").FullName;

    [Fact]
    public void BacksUpAndValidatesAnUnmodifiedCheckpoint()
    {
        string checkpoint = MakeSnapshot([7, 8, 9]);
        string path = Path.Combine(_root, "out.zip");
        AndroidSaveArchive.Create(checkpoint, "bg0", path);
        Assert.Equal("bg0", AndroidSaveArchive.Validate(path));
        using var archive = ZipFile.OpenRead(path);
        Assert.Equal(3, archive.Entries.Count);
        Assert.NotNull(archive.GetEntry("SAVE01.DAT"));
    }

    [Fact]
    public void RejectsSameLengthCorruptionAndUnlistedZipEntries()
    {
        string checkpoint = MakeSnapshot([7, 8, 9]);
        string path = Path.Combine(_root, "out.zip");
        AndroidSaveArchive.Create(checkpoint, "bg0", path);

        using (var archive = ZipFile.Open(path, ZipArchiveMode.Update))
        {
            archive.GetEntry("SAVE01.DAT")!.Delete();
            using Stream changed = archive.CreateEntry("SAVE01.DAT").Open();
            changed.Write([1, 2, 3]);
        }
        Assert.Throws<InvalidDataException>(() => AndroidSaveArchive.Validate(path));

        string other = Path.Combine(_root, "other.zip");
        AndroidSaveArchive.Create(checkpoint, "bg0", other);
        using (var archive = ZipFile.Open(other, ZipArchiveMode.Update)) archive.CreateEntry("../extra");
        Assert.Throws<InvalidDataException>(() => AndroidSaveArchive.Validate(other));
    }

    private string MakeSnapshot(byte[] payload)
    {
        string checkpoint = Directory.CreateDirectory(Path.Combine(_root, "checkpoint")).FullName;
        File.WriteAllBytes(Path.Combine(checkpoint, "SAVE01.DAT"), payload);
        string hash = Convert.ToHexStringLower(SHA256.HashData(payload));
        File.WriteAllText(Path.Combine(checkpoint, "manifest.txt"),
            $"OME-ANDROID-SAVE-SNAPSHOT 1\n{hash}\t{payload.Length}\tSAVE01.DAT\n");
        return checkpoint;
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}
