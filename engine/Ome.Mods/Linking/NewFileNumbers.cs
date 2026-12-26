using Ome.Engine.Modding;
using Ome.Engine.Sys4;
using Ome.Mods.Packages;

namespace Ome.Mods.Linking;

/// <summary>A new file of a mod: the manifest name its references use, and the number the game's scripts use for it.
/// <see cref="Stub"/> marks the generated record 0 of a mod without scripts.</summary>
public sealed record NewFile(string Name, bool IsScript, bool Stub, uint Number);

/// <summary>
/// The numbers of one link attempt's new files, and what the profile must remember of them (mod loader spec §6.2, SYS3
/// mods design §5). They are given once per attempt, before anything is compiled, and everything that needs a number or a
/// mod's selector reads them here: the linkers, <c>omp check</c> and <c>explain</c>, the cache key, <c>link.json</c>
/// and, from there, the stamp beside a save. In an append catalog a number is <c>selector &lt;&lt; 24 | record</c>. In a
/// game's one longer list it is the file's position there, which the profile keeps for each file.
/// </summary>
public sealed class NewFileNumbers
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<NewFile>> _files;

    private NewFileNumbers(IReadOnlyDictionary<string, int> selectors,
                           IReadOnlyDictionary<string, IReadOnlyList<NewFile>> files, NumberStore store,
                           IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? positions = null)
    {
        Selectors = selectors;
        _files = files;
        Store = store;
        Positions = positions;
    }

    /// <summary>Those of a stack without new files, over an empty store.</summary>
    public static NewFileNumbers None => new(new Dictionary<string, int>(), new Dictionary<string, IReadOnlyList<NewFile>>(),
                                             new NumberStore());

    /// <summary>The selector of each mod of the stack that ships new files, in load order. It names the mod's archive and
    /// its records' <c>$n$</c> prefix.</summary>
    public IReadOnlyDictionary<string, int> Selectors { get; }

    /// <summary>In a longer list, the number of each new file of the stack, by mod id and then by the file's name with its
    /// ending: what a save made with this stack depends on. Null for append catalogs, where the selector says it.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? Positions { get; }

    /// <summary>What the profile remembers after this link, which the caller saves only when the link succeeds.</summary>
    public NumberStore Store { get; }

    /// <summary>The numbers as text for the link's cache key.</summary>
    public string KeyText => NumberStore.KeyTextOf(Selectors, Positions);

    /// <summary>
    /// Numbers the new files of a stack: each mod of <paramref name="order"/> that ships some keeps its selector from
    /// <paramref name="kept"/> or gets the lowest free one, and in a longer list so does each of its files.
    /// <paramref name="kept"/> is not changed; <see cref="Store"/> is the one after the link. A mod that cannot get a selector,
    /// or a number for every file, is reported and has none here.
    /// </summary>
    public static NewFileNumbers Allocate(IReadOnlyList<ModPackage> order, NumberStore kept, ModLinkBase linkBase,
                                          ModLinkReport report)
    {
        NumberStore store = kept.Clone();
        IReadOnlyDictionary<string, int> selectors = store.AllocateSelectors(
            order.Where(mod => mod.Manifest.NeedsCatalog).Select(mod => mod.Id), linkBase.InstallSelectors, report);
        if (linkBase.FileList is { } list)
        {
            var numbered = order.Where(mod => selectors.ContainsKey(mod.Id)).ToList();
            var positions = store.AllocateFiles(numbered.Select(mod => (mod.Id, (IReadOnlyList<string>)NewFilesOf(mod)
                .Select(file => FileNameOf(file.Name, file.IsScript)).ToList())), list, report);
            numbered.RemoveAll(mod => !positions.ContainsKey(mod.Id));
            return new NewFileNumbers(numbered.ToDictionary(mod => mod.Id, mod => selectors[mod.Id], StringComparer.Ordinal),
                numbered.ToDictionary(mod => mod.Id, mod => (IReadOnlyList<NewFile>)NewFilesOf(mod)
                    .Select(file => new NewFile(file.Name, file.IsScript, Stub: false,
                                                (uint)positions[mod.Id][FileNameOf(file.Name, file.IsScript)])).ToList(),
                    StringComparer.Ordinal), store, positions);
        }
        var files = order.Where(mod => selectors.ContainsKey(mod.Id))
            .ToDictionary(mod => mod.Id, mod => Layout(mod, selectors[mod.Id]), StringComparer.Ordinal);
        return new NewFileNumbers(selectors, files, store);
    }

    /// <summary>A mod's new files: its scripts in <c>[scripts].names</c> order, then its assets in <c>[assets].names</c>
    /// order.</summary>
    private static IEnumerable<(string Name, bool IsScript)> NewFilesOf(ModPackage mod)
        => mod.Manifest.ScriptNames.Select(name => (name, true)).Concat(mod.Manifest.AssetNames.Select(name => (name, false)));

    /// <summary>The name of a new file as the game's folder would have it: a script's manifest name has no ending.</summary>
    internal static string FileNameOf(string name, bool isScript) => name + (isScript ? ".BIN" : "");

    /// <summary>A mod's new files in the order of its append catalog's records. One without scripts gets the stub first,
    /// since the game runs record 0 at its start.</summary>
    private static IReadOnlyList<NewFile> Layout(ModPackage mod, int selector)
    {
        var names = NewFilesOf(mod).Select(file => (file.Name, file.IsScript, Stub: false)).ToList();
        if (mod.Manifest.ScriptNames.Count == 0) names.Insert(0, (ModCatalogBuilder.StubName, true, true));
        return names.Select((file, record) => new NewFile(file.Name, file.IsScript, file.Stub, InAppend(selector, record)))
            .ToList();
    }

    /// <summary>The number of an append catalog's record, for a command that is given the selector and has no stack.</summary>
    public static uint InAppend(int selector, int record) => (uint)(selector << 24) | (uint)record;

    /// <summary>Refuses a command that numbers new files by a selector it is given, for an engine that mounts no append
    /// catalogs: there the numbers come with a link (SYS3 mods design §5).</summary>
    public static void RequireAppendCatalogs(string command, EngineModding engine)
    {
        if (engine.NewFiles != NewFiles.AppendCatalogs)
            throw new ArgumentException($"{command}: this game's engine ({engine.Name}) mounts no append catalogs"
                + (engine.NewFiles == NewFiles.LongerList ? ", and a new file gets its number when a mod is linked: put the files "
                    + "in a mod, pack it with omp build, and write what the original game loads with omp export" : ""));
    }

    /// <summary>A mod's new files in the order of its records; the mod must have a selector.</summary>
    public IReadOnlyList<NewFile> FilesOf(string modId) => _files[modId];

    /// <summary>The number a reference stands for, <c>mod.id:NAME</c> as a compiled script or a plan holds it. Throws
    /// <see cref="InvalidDataException"/> for a mod of the stack without new files, or a name it does not have.</summary>
    public uint Of(string reference)
    {
        int colon = reference.LastIndexOf(':');
        string modId = colon < 0 ? "" : reference[..colon], name = reference[(colon + 1)..];
        if (!_files.TryGetValue(modId, out var files))
            throw new InvalidDataException($"'{reference}' names a mod that has no new files in this stack");
        return files.FirstOrDefault(file => file.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Number
               ?? throw new InvalidDataException($"'{reference}': {modId} has no script or asset {name}");
    }
}
