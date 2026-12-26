using System.Buffers.Binary;
using Ome.Engine.Sys4;

/// <summary>A game's one file list made longer (SYS3 mods design §5.2), and reading it in place of the install's: AGE 0.87D
/// loads such a list (docs/engine-re.md, "ARCGameEngine 0.87D").</summary>
public sealed class Sys4LongerListWriterTests : IDisposable
{
    private static readonly (string, string)[] Settings = [("SCREENX", "640"), ("SCREENY", "480")];
    private static readonly byte[] Installed = SyntheticCatalog.Build(["START.BIN", "@", "TITLE.AGF"], Settings, "S3IC087 ", "ばに");

    private readonly string _root = Directory.CreateTempSubdirectory("ome-longer-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static Sys4LongerListWriter.File File(int number, string name, params byte[] bytes) => new(number, name, bytes);

    private static (byte[] List, IReadOnlyList<byte[]> Archives) Two() => Sys4LongerListWriter.Write(Installed,
    [
        new("APPEND02.ALF", [File(5, "$2$B.BIN", 5, 5), File(3, "$2$A.AGF", 3)]),
        new("APPEND07.ALF", [File(6, "$7$C.BIN", 6, 6, 6)]),
    ]);

    /// <summary>The game's records, archives, title and settings stay as they are, each new file is at its number, and a
    /// number no file has is an empty record.</summary>
    [Fact]
    public void TheNewFilesFollowTheGamesOwnAtTheirNumbers()
    {
        Sys4AssetCatalog before = Sys4AssetCatalog.Parse(Installed), after = Sys4AssetCatalog.Parse(Two().List);

        Assert.Equal((before.Magic, before.Title, before.LogicalCanvas), (after.Magic, after.Title, after.LogicalCanvas));
        Assert.Equal("640", after.StartupSettings.GetValueOrDefault("SCREENX"));
        Assert.Equal(["DATA.ALF", "APPEND02.ALF", "APPEND07.ALF"], after.Archives);
        Assert.Equal(before.RawSlots, after.RawSlots.Take(3));
        Assert.Equal(["$2$A.AGF", "@", "$2$B.BIN", "$7$C.BIN"], after.RawSlots.Skip(3).Select(entry => entry.Name));
        Assert.Equal([("APPEND02.ALF", 2L, 1L), ("APPEND02.ALF", 0L, 2L), ("APPEND07.ALF", 0L, 3L)],
                     after.RawSlots.Skip(3).Where(entry => !entry.IsPlaceholder).Select(entry => (entry.Archive, entry.Offset, entry.Size)));
        Assert.False(after.RawSlots[4].InArchive);
        // The three sizes 0x4033a0 reads: a list whose first and third are equal is one stored as it is.
        Assert.Equal(BitConverter.ToInt32(Two().List, 0x12c), BitConverter.ToInt32(Two().List, 0x130));
        Assert.NotEqual(BitConverter.ToInt32(Two().List, 0x12c), BitConverter.ToInt32(Two().List, 0x134));
        Assert.Equal(Installed.Take(0x12c), Two().List.Take(0x12c));
    }

    /// <summary>With the engine's one list, a mod layer's takes the place of the install's. The game's archives stay in the
    /// install, and the new ones are opened from the layer.</summary>
    [Fact]
    public void ALayersListIsReadInPlaceOfTheInstalls()
    {
        string layer = Directory.CreateDirectory(Path.Combine(_root, "layer")).FullName;
        string ini = Path.Combine(_root, "Sys3ini.bin");
        System.IO.File.WriteAllBytes(ini, Installed);
        System.IO.File.WriteAllBytes(Path.Combine(_root, "START.BIN"), [1]);
        var (list, archives) = Two();
        System.IO.File.WriteAllBytes(Path.Combine(layer, "Sys3ini.bin"), list);
        System.IO.File.WriteAllBytes(Path.Combine(layer, "APPEND02.ALF"), archives[0]);
        System.IO.File.WriteAllBytes(Path.Combine(layer, "APPEND07.ALF"), archives[1]);
        // An export's archive beside the game does not stand in for the layer's.
        System.IO.File.WriteAllBytes(Path.Combine(_root, "APPEND02.ALF"), [9, 9, 9]);

        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(ini, NewFiles.LongerList, [layer]);
        var store = new Sys4AssetStore(catalog, _root, _root);
        Assert.Equal([3], store.ReadAll(catalog.ResolvePacked(3)!));
        Assert.Equal([5, 5], store.ReadAll(catalog.ResolvePacked(5)!));
        Assert.Equal([6, 6, 6], store.ReadAll(catalog.ResolvePacked(6)!));
        Assert.Equal([1], store.ReadAll(catalog.ResolvePacked(0)!));
        Assert.Null(catalog.ArchiveDirectoryOf(catalog.ResolvePacked(2)!));
        Assert.Equal(Path.Combine(_root, "DATA.ALF"), store.Locate(catalog.ResolvePacked(2)!).Path);
        Assert.Equal(layer, catalog.ArchiveDirectoryOf(catalog.ResolvePacked(6)!));
        Assert.Equal(3, Sys4AssetCatalog.Load(ini, NewFiles.LongerList).RawSlots.Count);

        // A layer without new files has no list, so the install's stays.
        string bare = Directory.CreateDirectory(Path.Combine(_root, "bare")).FullName;
        Assert.Equal(3, Sys4AssetCatalog.Load(ini, NewFiles.LongerList, [bare]).RawSlots.Count);
        Assert.Contains("already replaces it", Refused([layer, layer]));

        // One made from another list, whose files have other numbers.
        System.IO.File.WriteAllBytes(ini, SyntheticCatalog.Build(["START.BIN", "OTHER.BIN", "TITLE.AGF"], Settings, "S3IC087 ", "ばに"));
        Assert.Contains("does not continue the install's list", Refused([layer]));

        string Refused(string[] layers)
            => Assert.Throws<InvalidDataException>(() => Sys4AssetCatalog.Load(ini, NewFiles.LongerList, layers)).Message;
    }

    [Fact]
    public void ANumberTheGameHasOrTwoFilesWithOneAreRefused()
    {
        string Refused(params Sys4LongerListWriter.File[] files) => Assert.Throws<ArgumentException>(
            () => Sys4LongerListWriter.Write(Installed, [new("APPEND01.ALF", files)])).Message;
        Assert.Contains("has number 2, which the list's own 3 records use", Refused(File(2, "$1$A.BIN")));
        Assert.Contains("$1$A.BIN and $1$B.BIN both have number 4", Refused(File(4, "$1$A.BIN"), File(4, "$1$B.BIN")));
        Assert.Contains("needs at least one new file", Refused());
        Assert.Contains("is too long", Refused(File(3, "$1$" + new string('A', 61))));
    }

    /// <summary>The real list, whose music list and settings follow its records.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    public void MaidinbunnysOwnListKeepsEveryByteOfItsDirectory()
    {
        byte[] installed = System.IO.File.ReadAllBytes(InstallFileNames.CatalogPath(Paths.GameInstall("maidinbunny")));
        byte[] longer = Sys4LongerListWriter.Write(installed, [new("APPEND01.ALF", [File(3151, "$1$A.BIN", 1, 2)])]).List;
        byte[] before = Directory(installed), after = Directory(longer);

        const int archivesEnd = 4 + 256, records = 3150 * 80, added = 256, two = 2 * 80;
        Assert.Equal(before[4..archivesEnd], after[4..archivesEnd]);
        Assert.Equal(before[(archivesEnd + 4)..(archivesEnd + 4 + records)],
                     after[(archivesEnd + added + 4)..(archivesEnd + added + 4 + records)]);
        Assert.Equal(before[(archivesEnd + 4 + records)..], after[(archivesEnd + added + 4 + records + two)..]);
        Assert.Equal(before.Length + added + two, after.Length);
        Assert.Equal(3152, Sys4AssetCatalog.Parse(longer).RawSlots.Count);

        static byte[] Directory(byte[] list) => LzssDecoder.Decode(
            list.AsSpan(0x138, BinaryPrimitives.ReadInt32LittleEndian(list.AsSpan(0x134))),
            BinaryPrimitives.ReadInt32LittleEndian(list.AsSpan(0x130)), "list");
    }
}
