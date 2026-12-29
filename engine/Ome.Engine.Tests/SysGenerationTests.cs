using System.Buffers.Binary;
using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Launcher.Core;

/// <summary><see cref="SysGeneration"/> and what follows from it: the catalog's canvas and append mounts, and a profile's
/// statement of its generation (SYS3 design, §4).</summary>
public sealed class SysGenerationTests
{
    [Fact]
    public void AFileSaysItsGeneration()
    {
        Assert.Same(SysGeneration.Sys3, SysGeneration.OfCatalog("S3IC087 "u8));
        Assert.Same(SysGeneration.Sys4, SysGeneration.OfCatalog("S4IC422 "u8));
        Assert.Same(SysGeneration.Sys4, SysGeneration.OfAppendCatalog("S4AC422 "u8));
        Assert.Same(SysGeneration.Sys3, SysGeneration.OfScript("SYS3288 "u8));
        Assert.Null(SysGeneration.OfCatalog("S4AC422 "u8));
        Assert.Null(SysGeneration.OfCatalog("S4"u8));
        Assert.Null(SysGeneration.OfScript("SYS6000 "u8));
        // SYS5's marks are UTF-16, so the same characters in cp932 are none of its files.
        Assert.Same(SysGeneration.Sys5, SysGeneration.OfCatalog(FileText.Utf16.MagicBytes("S5IC502")));
        Assert.Same(SysGeneration.Sys5, SysGeneration.OfAppendCatalog(FileText.Utf16.MagicBytes("S5AC502")));
        Assert.Same(SysGeneration.Sys5, SysGeneration.OfScript(FileText.Utf16.MagicBytes("SYS5502")));
        Assert.Null(SysGeneration.OfScript("SYS5502 "u8));
        Assert.Null(SysGeneration.OfScript(FileText.Utf16.MagicBytes("SYS4422")));
        Assert.All(SysGeneration.All, generation => Assert.Same(generation, SysGeneration.Find(generation.Id)));
    }

    [Fact]
    public void ASys3CatalogReadsWithItsSettingsAndMountsItsOwnGenerationsAppends()
    {
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(
            SyntheticCatalog.Build(["A.BIN", "@"], [("CHECKVOLUME", "M_BUNNY")], "S3IC087 ", "Bunny"), "SYS3INI.BIN");
        Assert.Equal((SysGeneration.Sys3, "S3IC087 ", "Bunny"), (catalog.SysGeneration, catalog.Magic, catalog.Title));
        Assert.Equal("M_BUNNY", catalog.StartupSettings.GetValueOrDefault("CHECKVOLUME"));
        Assert.Equal((2, 1), (catalog.RawSlots.Count, catalog.Files.Count));
        Assert.Equal("S3AC087 ", catalog.AppendMagic);

        Sys4AssetCatalog Append(string magic) => Sys4AssetCatalog.Parse(Sys4AppendCatalogWriter.Write(
            magic, "Bunny", 2, "APPEND02.ALF", [new Sys4AppendCatalogWriter.File("$2$A.BIN", new byte[64])]).Catalog, "APPEND02.AAI");
        Assert.Contains("is not an S3AC append pack",
            Assert.Throws<InvalidDataException>(() => catalog.MountAppend(Append("S4AC422 "))).Message);
        catalog.MountAppend(Append(catalog.AppendMagic));
        Assert.Equal((SysGeneration.Sys3, "$2$A.BIN"), (catalog.AppendPacks[2].SysGeneration, catalog.ResolvePacked(0x02000000)!.Name));
        Assert.Equal("S4AC433 ", Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN"], "S4IC433 ")).AppendMagic);
    }

    /// <summary>The settings block counts characters and the font list bytes, which differ in SYS5.</summary>
    [Fact]
    public void ASys5CatalogReadsWithItsSettingsAndFonts()
    {
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Wrap(SyntheticCatalog.Expanded(
            [("SCREENX", "1600"), ("FONT", "メイリオ"), ("EMPTY", "")], fileNames: ["A.BIN", "@", "絵.AGF"],
            text: FileText.Utf16, fonts: [(0x26, "AGE Extend")]), "S5IC502 ", "百千"), "SYS5INI.BIN");
        Assert.Equal((SysGeneration.Sys5, "S5IC502 ", "百千"), (catalog.SysGeneration, catalog.Magic, catalog.Title));
        Assert.Equal(("メイリオ", "", 3), (catalog.StartupSettings.GetValueOrDefault("FONT"),
            catalog.StartupSettings.GetValueOrDefault("EMPTY"), catalog.StartupSettings.Count));
        Assert.Equal([new Sys4CatalogFont(0x26, "AGE Extend")], catalog.Fonts);
        Assert.Equal(["A.BIN", "絵.AGF"], catalog.Files.Select(file => file.Name));
        Assert.Equal(1600, catalog.LogicalCanvas.Width);
    }

    /// <summary>A profile keeps the settings in the file of its game's generation.</summary>
    [Theory]
    [InlineData("S3IC087 ", "SYS3REG.INI")]
    [InlineData("S4IC422 ", "SYS4REG.INI")]
    [InlineData("S5IC502 ", "SYS5REG.INI")]
    public void TheSettingsFileIsTheGenerations(string magic, string file)
    {
        Sys4StartupSettings settings = Sys4AssetCatalog.Parse(
            SyntheticCatalog.Build(["A.BIN"], [("SCREENMODE", "1")], magic, "x")).StartupSettings;
        string root = Directory.CreateTempSubdirectory("ome-generation-").FullName;
        try
        {
            Assert.Equal(Path.Combine(root, file),
                         Sys4PersistencePaths.ResolveProfileOverride(settings, root).Sys4RegIniPath);
            Assert.True(ProfileSettings.Load(root, settings).Windowed);
            Encoding text = SysGeneration.Find("SYS" + magic[1])!.Text.TextFile;
            File.WriteAllText(Path.Combine(root, file), "[display]\r\nScreenMode=0\r\nNote=メイリオ\r\n", text);
            Assert.False(ProfileSettings.Load(root, settings).Windowed);

            // Written in the same text, and without a byte order mark, as AGE 5.02 writes its own.
            Sys4RegIniStore.ForPath(settings, Path.Combine(root, file)).SaveMessageInt(Sys4RegIniStore.MesWinAlphaKey, 3);
            byte[] written = File.ReadAllBytes(Path.Combine(root, file));
            Assert.Equal((byte)'[', written[0]);
            Assert.Equal(magic[1] == '5' ? 0 : (byte)'d', written[1]);
            Assert.Contains("Note=メイリオ\r\n", text.GetString(written));
            Assert.Contains("MesWinAlpha=3\r\n", text.GetString(written));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>Some discs bring a settings file with the game's own volumes, which native AGE reads beside the program.
    /// A profile starts from it, and only its own file is written.</summary>
    [Theory]
    [InlineData("S3IC324 ", "SYS3REG.INI", null, true)]
    [InlineData("S4IC415 ", "SYS4REG.INI", "0", true)]
    [InlineData("S4IC422 ", "SYS4REG.INI", "1", false)]     // native reads the user's folder
    public void AProfileStartsFromTheSettingsBesideTheProgram(string magic, string file, string? useAppData, bool read)
    {
        string game = Directory.CreateTempSubdirectory("ome-install-").FullName;
        string profile = Directory.CreateTempSubdirectory("ome-profile-").FullName;
        try
        {
            string catalogFile = file[..4] + "INI.BIN", shipped = Path.Combine(game, file);
            (string, string)[] pairs = useAppData == null ? [("NOSETMUSIC", "1")]
                : [("USEAPPDATAFOLDER", useAppData), ("REGFILEPATH", "")];
            File.WriteAllBytes(Path.Combine(game, catalogFile), SyntheticCatalog.Build(["A.BIN"], pairs, magic, "x"));
            string text = "[sound]\r\nVolume1=5000\r\nMusic=2\r\n[message]\r\nMessageSpeed=25\r\n[debug]\r\nDebug=0\r\n";
            File.WriteAllText(shipped, text);

            Sys4StartupSettings settings =
                Sys4AssetCatalog.Load(Path.Combine(game, catalogFile), NewFiles.AppendCatalogs).StartupSettings;
            Assert.Equal(read ? shipped : null, settings.InstalledSettingsPath);
            Sys4RegIniStore Store() => Sys4RegIniStore.ForPath(settings, Path.Combine(profile, file));

            Sys4RegIniStore store = Store();
            Assert.Equal(read, store.Load().TryGetVolume((int)AudioMixerCategory.Music, out int level) && level == 5000);
            Assert.Equal(read ? 25 : 5, store.LoadMessageInt(Sys4RegIniStore.MessageSpeedKey, 5));
            Assert.False(File.Exists(Path.Combine(profile, file)), "reading writes nothing");

            store.SaveMessageInt(Sys4RegIniStore.MesWinAlphaKey, 3);
            Assert.Equal(text, File.ReadAllText(shipped));
            Assert.Equal(read, File.ReadAllText(Path.Combine(profile, file)).Contains("Volume1=5000"));

            // From then on the profile's own file is the whole of it.
            File.WriteAllText(shipped, "[message]\r\nMessageSpeed=70\r\n");
            Assert.Equal(read ? 25 : 5, Store().LoadMessageInt(Sys4RegIniStore.MessageSpeedKey, 5));
        }
        finally
        {
            Directory.Delete(game, recursive: true);
            Directory.Delete(profile, recursive: true);
        }
    }

    /// <summary>The header's default screen is the canvas where no setting overrides it.</summary>
    [Fact]
    public void TheCanvasIsTheHeadersUnlessASettingOverridesIt()
    {
        byte[] plain = SyntheticCatalog.Build(["A.BIN"], "S3IC087 ");
        Assert.Equal(new Sys4LogicalCanvas(640, 480), Sys4AssetCatalog.Parse(plain).LogicalCanvas);
        Assert.Equal(new Sys4LogicalCanvas(320, 240), Sys4AssetCatalog.Parse(WithScreen(plain)).LogicalCanvas);
        byte[] overridden = SyntheticCatalog.Build(["A.BIN"], [("SCREENX", "800"), ("SCREENY", "600")], "S4IC422 ", "x");
        Assert.Equal(new Sys4LogicalCanvas(800, 600), Sys4AssetCatalog.Parse(WithScreen(overridden)).LogicalCanvas);

        static byte[] WithScreen(byte[] catalog)
        {
            byte[] copy = [.. catalog];
            BinaryPrimitives.WriteInt32LittleEndian(copy.AsSpan(0x108), 320);
            BinaryPrimitives.WriteInt32LittleEndian(copy.AsSpan(0x10c), 240);
            return copy;
        }
    }

    [Fact]
    public void AProfileNamesAKnownGenerationThatItsCatalogsAreOf()
    {
        GameProfileManifest himegari = GameProfileRegistry.BuiltIn.Find("himegari")!;
        Assert.All(GameProfileRegistry.BuiltIn.Profiles, profile => Assert.NotNull(SysGeneration.Find(profile.SysGenerationId)));
        GameProfileManifest With(string generation, string revision) => new(
            "other", "other", [new GameCatalogIdentity(revision, "other")], himegari.ScriptRevisions, generation,
            himegari.EngineBuildId, himegari.EngineAbiId, himegari.NaturalBootScript, null, himegari.Persistence);

        Assert.Equal("SYS3", With("SYS3", "S3IC087").SysGenerationId);
        Assert.Contains("unknown SYS generation 'SYS6'; known: SYS5, SYS4, SYS3",
                        Assert.Throws<ArgumentException>(() => With("SYS6", "S3IC087")).Message);
        Assert.Contains("'S3IC087' is not of generation SYS4",
                        Assert.Throws<ArgumentException>(() => With("SYS4", "S3IC087")).Message);
    }
}
