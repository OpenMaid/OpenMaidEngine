using Ome.Mods.Packages;

namespace Ome.Mods.Linking;

/// <summary>A new file of a mod: the manifest name its references use, and the number the game's scripts use for it.
/// <see cref="Stub"/> marks the generated record 0 of a mod without scripts.</summary>
public sealed record NewFile(string Name, bool IsScript, bool Stub, uint Number);

/// <summary>
/// The numbers of one link attempt's new files, and what the profile must remember of them (mod loader spec §6.2, SYS3
/// mods design §5). They are given once per attempt, before anything is compiled, and everything that needs a number or a
/// mod's selector reads them here: the linkers, <c>omp check</c> and <c>explain</c>, the cache key, <c>link.json</c>
/// and, from there, the stamp beside a save. A number is <c>selector &lt;&lt; 24 | record</c>, which is how an append catalog's
/// records are numbered.
/// </summary>
public sealed class NewFileNumbers
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<NewFile>> _files;

    private NewFileNumbers(IReadOnlyDictionary<string, int> selectors,
                           IReadOnlyDictionary<string, IReadOnlyList<NewFile>> files, NumberStore store)
    {
        Selectors = selectors;
        _files = files;
        Store = store;
    }

    /// <summary>Those of a stack without new files, over an empty store.</summary>
    public static NewFileNumbers None => new(new Dictionary<string, int>(), new Dictionary<string, IReadOnlyList<NewFile>>(),
                                             new NumberStore());

    /// <summary>The selector of each mod of the stack that ships new files, in load order. It names the mod's archive and
    /// its records' <c>$n$</c> prefix.</summary>
    public IReadOnlyDictionary<string, int> Selectors { get; }

    /// <summary>What the profile remembers after this link, which the caller saves only when the link succeeds.</summary>
    public NumberStore Store { get; }

    /// <summary>The numbers as text for the link's cache key.</summary>
    public string KeyText => NumberStore.KeyTextOf(Selectors);

    /// <summary>
    /// Numbers the new files of a stack: each mod of <paramref name="order"/> that ships some keeps its selector from
    /// <paramref name="kept"/> or gets the lowest free one. <paramref name="kept"/> is not changed; <see cref="Store"/> is
    /// the one after the link. A mod that cannot get a selector is reported and has none here.
    /// </summary>
    public static NewFileNumbers Allocate(IReadOnlyList<ModPackage> order, NumberStore kept, ModLinkBase linkBase,
                                          ModLinkReport report)
    {
        NumberStore store = kept.Clone();
        IReadOnlyDictionary<string, int> selectors = store.AllocateSelectors(
            order.Where(mod => mod.Manifest.NeedsCatalog).Select(mod => mod.Id), linkBase.InstallSelectors, report);
        var files = order.Where(mod => selectors.ContainsKey(mod.Id))
            .ToDictionary(mod => mod.Id, mod => Layout(mod, selectors[mod.Id]), StringComparer.Ordinal);
        return new NewFileNumbers(selectors, files, store);
    }

    /// <summary>A mod's new files in the order of its records: its scripts in <c>[scripts].names</c> order, or the stub in
    /// their place, then its assets in <c>[assets].names</c> order.</summary>
    private static IReadOnlyList<NewFile> Layout(ModPackage mod, int selector)
    {
        var names = mod.Manifest.ScriptNames.Select(name => (Name: name, IsScript: true, Stub: false)).ToList();
        if (names.Count == 0) names.Add((ModCatalogBuilder.StubName, true, true));
        names.AddRange(mod.Manifest.AssetNames.Select(name => (name, false, false)));
        return names.Select((file, record) => new NewFile(file.Name, file.IsScript, file.Stub, InAppend(selector, record)))
            .ToList();
    }

    /// <summary>The number of an append catalog's record, for a command that is given the selector and has no stack.</summary>
    public static uint InAppend(int selector, int record) => (uint)(selector << 24) | (uint)record;

    /// <summary>A mod's new files in the order of its records; the mod must have a selector.</summary>
    public IReadOnlyList<NewFile> FilesOf(string modId) => _files[modId];

    /// <summary>The number a reference stands for, <c>mod.id:NAME</c> as a compiled script or a plan holds it. Throws
    /// <see cref="InvalidDataException"/> for a mod of the stack without new files, or a name it does not have.</summary>
    public uint Of(string reference)
    {
        int colon = reference.LastIndexOf(':');
        string modId = colon < 0 ? "" : reference[..colon], name = reference[(colon + 1)..];
        if (!_files.TryGetValue(modId, out var files))
            throw new InvalidDataException($"'{reference}' names a mod that has no append catalog in this stack");
        return files.FirstOrDefault(file => file.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Number
               ?? throw new InvalidDataException($"'{reference}': {modId} has no script or asset {name}");
    }
}
