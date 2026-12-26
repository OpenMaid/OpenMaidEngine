using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>The graphics native keeps decoded catalog images within its budget, and a surface whose image it let go
/// shows it again when drawn (backlog, "The port's image and texture caches never evict").</summary>
public class GraphicsImageCacheTests
{
    [Fact]
    [Trait("Category", "Workspace")]
    public void DecodedImagesStayWithinTheBudgetAndADroppedOneIsDecodedAgainWhenDrawn()
    {
        var catalog = Sys4AssetCatalog.Load(Paths.Sys4Ini, NewFiles.AppendCatalogs);
        var resources = new ResourceMap(catalog);
        var images = catalog.EnumerateAssets()
            .Where(asset => asset.Asset.Name.EndsWith(".AGF", StringComparison.OrdinalIgnoreCase))
            .Select(asset => (asset.PackedId, Image: TryDecode(resources, asset.Asset)))
            .Where(pair => pair.Image is { Width: >= 200, Height: >= 200 })
            .Take(6).ToList();
        Assert.Equal(6, images.Count);
        long budget = images[4].Image!.Pixels.LongLength + images[5].Image!.Pixels.LongLength;
        var graphics = new Graphics(resources, new FrameClock(), new Sys4LogicalCanvas(800, 600),
                                    decodedImageBudgetBytes: budget);

        for (int index = 0; index < images.Count; index++) graphics.LoadSurface(10 + index, images[index].PackedId, 0);

        // The last two loaded fill the budget; the four before them went.
        Assert.Equal(budget, graphics.DecodedImageBytes);
        Assert.Equal(2, graphics.DecodedImageCount);
        Assert.True(graphics.TryGetSurfaceSize(10, out var size));
        Assert.Equal((images[0].Image!.Width, images[0].Image!.Height), size);

        SurfaceTexture first = Assert.IsType<SurfaceTexture>(graphics.ResolveSurfaceTexture(10, images[0].PackedId));
        Assert.Equal(images[0].Image!.Pixels, first.Image.Pixels);
        Assert.True(graphics.DecodedImageBytes <= budget);
    }

    [Fact]
    public void TheNativeCountsItsDecodesThoseOfAnImageDecodedBeforeAndWhatItsTrimsDrop()
    {
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["ID0.AGF", "A.AGF", "B.AGF", "C.AGF"]));
        var ids = catalog.EnumerateAssets().ToDictionary(asset => asset.Asset.Name, asset => (long)asset.PackedId);
        // Each picture is 2x2, 16 bytes decoded: the budget holds two.
        var graphics = new Graphics(new ResourceMap(catalog, new PngAssets()), new FrameClock(),
                                    new Sys4LogicalCanvas(4, 4), decodedImageBudgetBytes: 32);
        Assert.Equal(new Graphics.DecodedImageFacts(0, 0, 32, 0, 0, 0, 0, 0, 0, 0), graphics.TakeDecodedImageUse());

        graphics.LoadSurface(10, ids["A.AGF"], -1);
        graphics.LoadSurface(11, ids["B.AGF"], -1);
        graphics.LoadSurface(11, ids["B.AGF"], -1);   // kept: no decode
        Graphics.DecodedImageFacts two = graphics.TakeDecodedImageUse();
        Assert.Equal((32, 2, 2, 32, 0, 0), (two.Bytes, two.Entries, two.Decodes, two.DecodeBytes, two.Redecodes,
                                            two.Trimmed));

        graphics.LoadSurface(12, ids["C.AGF"], -1);   // past the budget: A goes
        Graphics.DecodedImageFacts three = graphics.TakeDecodedImageUse();
        Assert.Equal((32, 2, 48, 3, 48, 0, 1, 16), (three.Bytes, three.Entries, three.BytesPeak, three.Decodes,
                                                    three.DecodeBytes, three.Redecodes, three.Trimmed,
                                                    three.TrimmedBytes));

        Assert.NotNull(graphics.ResolveSurfaceTexture(10, ids["A.AGF"]));   // drawn again: decoded again
        Graphics.DecodedImageFacts again = graphics.TakeDecodedImageUse();
        Assert.Equal((4, 64, 1, 2, 32), (again.Decodes, again.DecodeBytes, again.Redecodes, again.Trimmed,
                                         again.TrimmedBytes));
        Assert.Equal(0, again.FramePeak);             // no frame was lowered
    }

    private sealed class PngAssets : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry) => PngWriter.Write(new RgbaImage(2, 2, new byte[16]));
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (ReadAll(entry), true);
    }

    private static RgbaImage? TryDecode(ResourceMap resources, AssetEntry asset)
    {
        try { return resources.DecodeTexture(asset); }
        catch (Exception) { return null; }   // a movie, which shares the AGF extension
    }
}
