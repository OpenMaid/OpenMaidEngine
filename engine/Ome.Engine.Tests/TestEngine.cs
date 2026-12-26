using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>The engine facts of a built-in game's build, as a composition hands them to a link base.</summary>
internal static class TestEngine
{
    public static EngineModding Of(string game) => EngineBuilds.ForProfile(GameProfileRegistry.BuiltIn.Find(game)!).Modding;
}

/// <summary>A built-in game as it is installed, for a check of its whole corpus: the catalog of its generation with what
/// the install mounts beside it, and its scripts. <c>OME_GAME_ROOT</c> names another folder than the usual one.</summary>
internal sealed record InstalledCorpus(string Game, string Root, Sys4AssetCatalog Catalog, OpcodeTable Table)
{
    public static InstalledCorpus Open(string game)
    {
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find(game)!;
        string root = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall(game);
        string catalog = Path.Combine(root, SysGeneration.Find(profile.SysGenerationId)!.CatalogFile);
        Assert.True(File.Exists(catalog), $"install not found at {root}");
        return new(game, root, Sys4AssetCatalog.Load(catalog, TestEngine.Of(game).NewFiles),
                   OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId));
    }

    /// <summary>Every script the catalogs name, null for one the install does not hold.</summary>
    public IEnumerable<(string Name, long PackedId, Func<byte[]?> Read)> Scripts()
    {
        var store = new Sys4AssetStore(Catalog, Root, Root);
        return Catalog.EnumerateScripts().Select(packed => (packed.Asset.Name, packed.PackedId,
            (Func<byte[]?>)(() => store.Holds(packed.Asset) ? store.ReadAll(packed.Asset) : null)));
    }
}
