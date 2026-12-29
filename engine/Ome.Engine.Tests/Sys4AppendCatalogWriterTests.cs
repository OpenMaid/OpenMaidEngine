using System;
using System.IO;
using System.Linq;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>Generated append catalogs read back through the runtime parser and mount beside a real base catalog
/// (spec §9.3: a native mod's new scripts).</summary>
public class Sys4AppendCatalogWriterTests
{
    private static readonly Sys4AppendCatalogWriter.File[] Files =
    [
        new("$2$OMSAUTO.BIN", Enumerable.Range(0, 300).Select(i => (byte)i).ToArray()),
        new("$2$OMSHELLO.BIN", [1, 2, 3, 4, 5, 6, 7, 8]),
    ];

    [Fact]
    public void AGeneratedCatalogParsesWithItsSelectorRecordsAndArchiveRanges()
    {
        var (catalogBytes, archive) = Sys4AppendCatalogWriter.Write("S4AC422 ", "姫狩りダンジョンマイスター", 2,
            "APPEND02.ALF", Files);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(catalogBytes, "APPEND02.AAI");
        Assert.Equal("S4AC422", catalog.Magic.TrimEnd());
        Assert.Equal("姫狩りダンジョンマイスター", catalog.Title);
        Assert.Equal(2, catalog.PackId);
        Assert.Equal(["APPEND02.ALF"], catalog.Archives);
        Assert.Equal([0x02000000, 0x02000001], catalog.Files.Select(file => file.PackedId));
        Assert.Equal(["$2$OMSAUTO.BIN", "$2$OMSHELLO.BIN"], catalog.Files.Select(file => file.Name));
        Assert.Equal(Files[1].Bytes, archive.AsSpan((int)catalog.Files[1].Offset, (int)catalog.Files[1].Size).ToArray());
        Assert.Equal(308, archive.Length);
    }

    /// <summary>S3AC catalogs have the same layout; any other mark is no append catalog's.</summary>
    [Fact]
    public void TheMarkIsAnAppendMarkOfAKnownGeneration()
    {
        Assert.Equal("S3AC288", Sys4AssetCatalog.Parse(
            Sys4AppendCatalogWriter.Write("S3AC288 ", "戦女神2", 1, "APPEND01.ALF", Files).Catalog).Magic.TrimEnd());
        foreach (string magic in new[] { "S3IC288 ", "S6AC100 ", "S3AC288" })
            Assert.Contains("starting with S5AC or S4AC or S3AC", Assert.Throws<ArgumentException>(
                () => Sys4AppendCatalogWriter.Write(magic, "t", 1, "APPEND01.ALF", Files)).Message);
    }

    /// <summary>S5AC catalogs hold their magic, title and names in UTF-16, and the numbers after them further on.</summary>
    [Fact]
    public void ASys5CatalogReadsBackAndMountsOnItsOwnGenerationsList()
    {
        Sys4AssetCatalog list = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN", "絵한.AGF"], "S5IC502 ", "かわたれ한"), "SYS5INI.BIN");
        var (bytes, _) = Sys4AppendCatalogWriter.Write(list.AppendMagic, list.Title, 2, "APPEND02.ALF", Files);
        Assert.Equal(2, BitConverter.ToInt32(bytes, 0x210));
        Assert.Equal(bytes.Length - 0x220, BitConverter.ToInt32(bytes, 0x21c));
        Sys4AssetCatalog append = Sys4AssetCatalog.Parse(bytes, "APPEND02.AAI");
        Assert.Equal((SysGeneration.Sys5, "S5AC502 ", "かわたれ한", 2), (append.SysGeneration, append.Magic, append.Title, append.PackId));
        list.MountAppend(append);
        Assert.Equal("$2$OMSHELLO.BIN", list.ResolvePacked(0x02000001)!.Name);
        Assert.Equal((300L, 8L), (list.ResolvePacked(0x02000001)!.Offset, list.ResolvePacked(0x02000001)!.Size));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0x80)]
    public void SelectorsOutsideTheNativeMountTableAreRejected(int selector)
        => Assert.Throws<ArgumentOutOfRangeException>(() =>
            Sys4AppendCatalogWriter.Write("S4AC422 ", "t", selector, "APPEND02.ALF", Files));

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "himegari")]
    public void AGeneratedCatalogMountsBesideTheInstalledBaseCatalog()
    {
        string install = Paths.GameDir;
        string scratch = Directory.CreateTempSubdirectory("ome-append-").FullName;
        try
        {
            System.IO.File.Copy(Path.Combine(install, "SYS4INI.BIN"), Path.Combine(scratch, "SYS4INI.BIN"));
            Sys4AssetCatalog baseCatalog = Sys4AssetCatalog.Parse(System.IO.File.ReadAllBytes(Path.Combine(scratch, "SYS4INI.BIN")));
            var (catalogBytes, archive) = Sys4AppendCatalogWriter.Write("S4AC422 ", baseCatalog.Title, 2, "APPEND02.ALF", Files);
            System.IO.File.WriteAllBytes(Path.Combine(scratch, "APPEND02.AAI"), catalogBytes);
            System.IO.File.WriteAllBytes(Path.Combine(scratch, "APPEND02.ALF"), archive);

            Sys4AssetCatalog mounted = Sys4AssetCatalog.Load(Path.Combine(scratch, "SYS4INI.BIN"), NewFiles.AppendCatalogs);
            AssetEntry hello = Assert.IsType<AssetEntry>(mounted.ResolvePacked(0x02000001));
            Assert.Equal("$2$OMSHELLO.BIN", hello.Name);
            var store = new Sys4AssetStore(mounted, scratch, scratch);
            Assert.Equal(Files[1].Bytes, store.ReadAll(hello));
            Assert.Equal(Files[0].Bytes, store.ReadAll(mounted.ResolvePacked(0x02000000)!));
        }
        finally
        {
            Directory.Delete(scratch, recursive: true);
        }
    }
}
