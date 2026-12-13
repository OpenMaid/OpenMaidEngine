using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Mods.Linking;
using Ome.Mods.Packages;
using Ome.Mods.Tools;
using Ome.Script.Abi;

/// <summary>A package's PNG records (docs/modding/packages.md, "PNG records"): a plain <c>assets/NAME.png</c> is the
/// record <c>NAME.PNG</c>, which the builds with Live2D read (op 0x345). The layout, the link's rules for an override
/// and for a new record, the language version of a PNG record, the link cache, the store that serves the Live2D
/// texture load, and the native export. Packages are synthesized in a temporary folder per test.</summary>
public sealed class ModPngAssetTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ome-modpng-" + Guid.NewGuid().ToString("N"));
    private readonly List<ModPackage> _opened = new();
    // AGE 4.60B's table has op 0x345, the Live2D texture load; AGE 4.33's has not.
    private static readonly OpcodeTable Live2DTable = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4450");
    private static readonly OpcodeTable PlainTable = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4433");
    private static readonly OpcodeContracts Contracts = OpcodeContracts.Load(Paths.OpcodesJson);
    private static readonly string[] BaseAssets = ["BODY_00.PNG", "TITLE.AGF", "BOTH.PNG", "BOTH.AGF", "SC0100.BIN"];

    public void Dispose()
    {
        foreach (ModPackage mod in _opened) mod.Dispose();
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    private const string English = "[[language]]\ntag = \"en\"\nname = \"English\"\n";

    private ModPackage Mod(string id, string tables, IReadOnlyDictionary<string, byte[]> files)
    {
        string folder = Path.Combine(_root, id + "-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "manifest.toml"),
            $"omp = 2\nid = \"{id}\"\nname = \"{id}\"\nversion = \"1.0.0\"\n\n[game]\nprofile = \"synthetic\"\n"
            + $"target = \"native\"\n{tables}\n", new UTF8Encoding(false));
        foreach (var (path, bytes) in files)
        {
            string full = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllBytes(full, bytes);
        }
        ModPackage mod = ModPackage.Open(folder);
        _opened.Add(mod);
        return mod;
    }

    private static ModLinkBase Base(OpcodeTable? table = null, Func<string, bool>? hasAsset = null) => new()
    {
        Profile = "synthetic",
        CatalogFingerprint = "sha256:" + new string('1', 64),
        ReadScript = _ => null,
        HasAsset = hasAsset ?? (name => BaseAssets.Contains(name, StringComparer.OrdinalIgnoreCase)),
        Table = table ?? Live2DTable,
        Contracts = Contracts,
        Intrinsics = new IntrinsicCatalog(table ?? Live2DTable, Contracts),
        CatalogTitle = "Synthetic",
    };

    private static byte[] Bytes(string text) => Encoding.ASCII.GetBytes(text);

    private static byte[] Png(byte red) => PngWriter.Write(new RgbaImage(2, 1, [red, 0, 0, 255, red, 0, 0, 128]));

    private static readonly byte[] Red7 = [7, 0, 0, 255, 7, 0, 0, 128];

    private static ModLinkResult Link(ModLinkBase linkBase, params ModPackage[] order)
        => ModLinker.Link(linkBase, order, order.Select(mod => mod.Id).ToList());

    // ------------------------------------------------------------------------------------------------------ layout

    [Fact]
    public void APlainPngIsAnAssetOfItsNameWhateverTheCaseOfItsExtension()
    {
        ModPackage mod = Mod("tex", "[assets]\nnames = [\"NEW_00.PNG\"]\n", new Dictionary<string, byte[]>
        {
            ["assets/body_00.png"] = Png(7),
            ["assets/NEW_00.PNG"] = Png(8),
        });

        Assert.Equal([("NEW_00.PNG", true, true), ("body_00.png", false, true)],
                     mod.Layout.Assets.OrderBy(file => file.Name, StringComparer.Ordinal)
                         .Select(file => (file.Name, file.ListedAsNew, file.IsPng)));
        Assert.Empty(mod.Layout.LanguageAssets);
        Assert.False(mod.Layout.ChangesNoContent);   // a texture is content, as any asset override is
    }

    [Fact]
    public void TheBuildsWithTheLive2DTextureOpcodeReadPngRecords()
    {
        Assert.True(Base(Live2DTable).ReadsPng);
        Assert.True(Base(OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4485")).ReadsPng);
        Assert.False(Base(PlainTable).ReadsPng);
        Assert.False(Base(OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482")).ReadsPng);
    }

    // -------------------------------------------------------------------------------------------------------- link

    [Fact]
    public void AnUnlistedPngOverridesTheBasesPngRecordAndALaterPackageWins()
    {
        ModPackage first = Mod("a.first", "", new Dictionary<string, byte[]> { ["assets/body_00.png"] = Png(1) });
        ModPackage second = Mod("b.second", "", new Dictionary<string, byte[]> { ["assets/BODY_00.PNG"] = Png(7) });

        // Whether the build reads PNG does not matter for an override: the base has the record.
        ModLinkResult result = Link(Base(PlainTable), first, second);

        Assert.True(result.Succeeded, result.Report.Render());
        LinkedAsset asset = result.Assets["BODY_00.PNG"];
        Assert.Equal("b.second", asset.ModId);
        Assert.Equal(Red7, PngDecoder.Decode(asset.Bytes).Pixels);
        Assert.Contains(result.Report.Lines, line => line.Class == ModReportClass.Override
            && line.Message == "b.second's asset overrides a.first's (later in load order)");
    }

    [Theory]
    [InlineData(true, "A new PNG record must be listed in [assets].names")]
    [InlineData(false, "listed in [assets].names, on an engine build that reads PNG records; synthetic's reads none")]
    public void APngTheBaseHasNoRecordOfIsAnErrorThatSaysWhereAPictureGoes(bool live2D, string ending)
    {
        ModPackage mod = Mod("tex", "", new Dictionary<string, byte[]> { ["assets/TITLE.png"] = Png(1) });

        ModLinkResult result = Link(Base(live2D ? Live2DTable : PlainTable), mod);

        Assert.False(result.Succeeded);
        ModReportLine line = Assert.Single(result.Report.Lines, line => line.Class == ModReportClass.Error);
        Assert.StartsWith("assets/ holds it, but the base has no asset of that name. A PNG in assets/ is a PNG record of "
                          + "the game (a Live2D texture); a PNG that stands for an AGF image goes in assets/<language>/, "
                          + "and picture --encode writes an AGF from one.", line.Message);
        Assert.EndsWith(ending, line.Message);
        Assert.Empty(result.Assets);
    }

    [Fact]
    public void ANewPngRecordIsAcceptedOnABuildThatReadsPngAndRefusedOnOneThatDoesNot()
    {
        ModPackage Package() => Mod("tex", "[assets]\nnames = [\"NEW_00.PNG\"]\n",
                                    new Dictionary<string, byte[]> { ["assets/NEW_00.PNG"] = Png(7) });

        ModLinkResult accepted = Link(Base(Live2DTable), Package());
        Assert.True(accepted.Succeeded, accepted.Report.Render());
        LinkedCatalog catalog = Assert.Single(accepted.Catalogs);
        LinkedRecord record = catalog.Records[1];   // record 0 is the generated stub
        Assert.Equal($"${catalog.Selector}$NEW_00.PNG", record.CatalogName);
        Assert.Equal(Red7, PngDecoder.Decode(record.Bytes).Pixels);

        ModLinkResult refused = Link(Base(PlainTable), Package());
        Assert.False(refused.Succeeded);
        Assert.Contains(refused.Report.Lines, line => line.Class == ModReportClass.Error
            && line.Message == "[assets].names lists it as a new PNG record, but synthetic's engine build reads no PNG "
                               + "record (none of its opcodes loads a Live2D texture); a picture is an AGF there, which "
                               + "picture --encode writes from a PNG");
    }

    [Fact]
    public void APngThatDoesNotDecodeIsALinkErrorAgainstItsMod()
    {
        byte[] cut = Png(7)[..^20];   // the signature is whole; the image data is not
        ModPackage mod = Mod("tex", "[assets]\nnames = [\"NEW_00.PNG\"]\n", new Dictionary<string, byte[]>
        {
            ["assets/BODY_00.png"] = Bytes("not a png"),
            ["assets/NEW_00.PNG"] = cut,
        });

        ModLinkResult result = Link(Base(), mod);

        Assert.False(result.Succeeded);
        var errors = result.Report.Lines.Where(line => line.Class == ModReportClass.Error).ToList();
        Assert.Contains(errors, line => line.Mods.SequenceEqual(["tex"]) && line.Script == "BODY_00.png"
                                        && line.Message == "tex/assets/BODY_00.png: expected a PNG image");
        Assert.Contains(errors, line => line.Mods.SequenceEqual(["tex"]) && line.Script == "NEW_00.PNG"
                                        && line.Message.StartsWith("tex/assets/NEW_00.PNG: "));
        Assert.Empty(result.Assets);
    }

    // ------------------------------------------------------------------------------------------- language versions

    [Fact]
    public void ALanguagePngNamesThePngRecordWhereThereIsOneAndStandsForTheAgfOtherwise()
    {
        ModPackage mod = Mod("lang.en", English + "\n[assets]\nnames = [\"NEW_00.PNG\"]\n", new Dictionary<string, byte[]>
        {
            ["assets/NEW_00.PNG"] = Png(1),
            ["assets/en/body_00.png"] = Png(2),    // the base's PNG record
            ["assets/en/TITLE.png"] = Png(3),      // no TITLE.PNG: the image TITLE.AGF
            ["assets/en/NEW_00.png"] = Png(4),     // the package's own new PNG record
            ["assets/en/BOTH.png"] = Png(5),       // both records exist: the PNG record, with a note
        });

        ModLinkResult result = Link(Base(), mod);

        Assert.True(result.Succeeded, result.Report.Render());
        int selector = Assert.Single(result.Catalogs).Selector;
        Assert.Equal(["$" + selector + "$NEW_00.PNG", "body_00.PNG", "BOTH.PNG", "TITLE.AGF"],
                     result.LanguageAssets.Keys.Order(StringComparer.OrdinalIgnoreCase));
        Assert.False(result.LanguageAssets["BODY_00.PNG"].Single().Files["en"].Png);
        Assert.False(result.LanguageAssets["BOTH.PNG"].Single().Files["en"].Png);
        Assert.False(result.LanguageAssets[$"${selector}$NEW_00.PNG"].Single().Files["en"].Png);
        Assert.True(result.LanguageAssets[$"${selector}$NEW_00.PNG"].Single().Plain);
        Assert.True(result.LanguageAssets["TITLE.AGF"].Single().Files["en"].Png);
        Assert.False(result.LanguageAssets.ContainsKey("BOTH.AGF"));
        ModReportLine note = Assert.Single(result.Report.Lines, line => line.Class == ModReportClass.Note
                                                                        && line.Script == "BOTH.PNG");
        Assert.Equal("assets/en/BOTH.png is the en version of the PNG record BOTH.PNG, not of the image BOTH.AGF: both "
                     + "exist, and the file's own name decides. A en version of BOTH.AGF ships as an AGF", note.Message);
    }

    [Fact]
    public void ALanguagePngThatNamesNeitherRecordSaysBothNamesAndOneThatDoesNotDecodeIsAnError()
    {
        ModPackage mod = Mod("lang.en", English, new Dictionary<string, byte[]>
        {
            ["assets/en/NOSUCH.png"] = Png(1),
            ["assets/en/BODY_00.png"] = Bytes("not a png"),
        });

        string report = Link(Base(), mod).Report.Render();

        Assert.Contains("assets/en/NOSUCH.png: neither the base nor this package's [assets].names has an asset NOSUCH.AGF "
                        + "or NOSUCH.PNG", report);
        Assert.Contains("lang.en/assets/en/BODY_00.png: expected a PNG image", report);
    }

    // ------------------------------------------------------------------------- the cache, the store and the export

    /// <summary>A catalog with a Live2D texture record and the mounted layer of a link over it, as the engine mounts
    /// one: the layer's loose files above the archive, and its language assets above those.</summary>
    private (ResourceMap Resources, LanguageAssetStore Store, AssetEntry Texture, long Id, MountedModLayer Layer) Mount(
        params ModPackage[] order)
    {
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["ID0.AGF", "BODY_00.PNG", "TITLE.AGF"]));
        ModLinkBase linkBase = Base(hasAsset: name => catalog.ResolveMountedName(name) is { IsPlaceholder: false });
        ModLinkResult result = Link(linkBase, order);
        Assert.True(result.Succeeded, result.Report.Render());
        string cache = Path.Combine(_root, "cache-" + Guid.NewGuid().ToString("N")[..6]);
        ModLinkCache.Write(cache, "k", linkBase, result);
        MountedModLayer layer = ModLinkCache.TryOpen(cache, "k")!;
        var store = new LanguageAssetStore(new Sys4AssetStore(catalog, _root, layer.LooseRoot), layer.LanguageAssets);
        PackedAssetEntry texture = catalog.EnumerateAssets().Single(asset => asset.Asset.Name == "BODY_00.PNG");
        return (new ResourceMap(catalog, store), store, texture.Asset, texture.PackedId, layer);
    }

    [Fact]
    public void AModsPngReachesTheLive2DTextureLoadAndItsLanguageVersionWhileTheLanguageIsSelected()
    {
        ModPackage mod = Mod("tex", English, new Dictionary<string, byte[]>
        {
            ["assets/body_00.png"] = Png(7),
            ["assets/en/body_00.png"] = Png(9),
        });
        var (resources, store, _, id, layer) = Mount(mod);
        Assert.Contains("language assets: en from tex", layer.Explain("body_00.PNG"));

        // Op 0x345's load: the record by its packed id, then its bytes through the store.
        AssetEntry entry = resources.ResolveLive2DFile(id, ".PNG")!;
        Assert.Equal(Red7, resources.DecodeLive2DTexture(entry).Pixels);

        store.Select(["en"]);
        Assert.Equal(new byte[] { 9, 0, 0, 255, 9, 0, 0, 128 }, resources.DecodeLive2DTexture(entry).Pixels);
        // The language version of a PNG record is the record's own format, not a PNG standing for an AGF.
        Assert.False(store.ReadImage(entry).Png);
        Assert.EndsWith(".PNG", store.Resolve(entry)!, StringComparison.OrdinalIgnoreCase);

        store.Select([]);
        Assert.Equal(Red7, resources.DecodeLive2DTexture(entry).Pixels);
    }

    [Fact]
    public void TheNativeExportWritesAPngOverrideLooseAndANewPngRecordInTheAppendCatalog()
    {
        ModPackage mod = Mod("tex", "[assets]\nnames = [\"NEW_00.PNG\"]\n", new Dictionary<string, byte[]>
        {
            ["assets/BODY_00.PNG"] = Png(7),
            ["assets/NEW_00.PNG"] = Png(8),
        });
        string output = Path.Combine(_root, "export");
        var console = new StringWriter();

        int exit = OmpCommands.Export(Base(), null, [mod.Location], output, console);

        Assert.True(exit == 0, console.ToString());
        Assert.Equal(Red7, PngDecoder.Decode(File.ReadAllBytes(Path.Combine(output, "BODY_00.PNG"))).Pixels);
        string aai = Directory.GetFiles(output, "APPEND*.AAI").Single();
        Sys4AssetCatalog append = Sys4AssetCatalog.Parse(File.ReadAllBytes(aai), Path.GetFileName(aai));
        AssetEntry record = append.Files.Single(file => file.Name.EndsWith("$NEW_00.PNG", StringComparison.Ordinal));
        byte[] archive = File.ReadAllBytes(Path.Combine(output, record.Archive));
        Assert.Equal(new byte[] { 8, 0, 0, 255, 8, 0, 0, 128 },
                     PngDecoder.Decode(archive.AsSpan(checked((int)record.Offset), checked((int)record.Size))).Pixels);
    }
}
