using Ome.Mods.Linking;

namespace Ome.Mods.Launch;

/// <summary>One id given to <see cref="SelectorRelease.Release"/>: the selector it released, or null when it held
/// none, and how many of its files' numbers went with it (SYS3 mods design §5.2).</summary>
public sealed record ReleasedSelector(string Id, int? Selector, int Files = 0)
{
    public bool Held => Selector != null || Files > 0;

    /// <summary>What was released, in words.</summary>
    public string What => Files == 0 ? "its selector" : $"its selector and the numbers of {Files} files";
}

/// <summary>
/// Releasing a selector (mod loader spec §6.2, launcher spec §5.9) as a call: what <c>--forget-mod</c> does at a
/// start, and what the launcher's "release" does at once. Saves made inside a released package's scripts stop
/// resolving. The caller holds the data root's run lock, as the engine does at its start and the launcher takes it, so
/// a release never races a running engine.
/// </summary>
public static class SelectorRelease
{
    /// <summary>The folder of a data root's number store, its <c>mods/</c>: the store stays there when a profile file names
    /// the packages' folders (launcher spec §5.3).</summary>
    public static string FolderFor(string profileRoot) => Path.Combine(profileRoot, ModLaunch.ModsFolder);

    /// <summary>What the data root remembers of its mods' numbers.</summary>
    public static NumberStore Held(string profileRoot) => NumberStore.Load(FolderFor(profileRoot));

    /// <summary>Releases each id's selector and its files' numbers, and says, per id, which it held. Writes the store only
    /// when one was released.</summary>
    public static IReadOnlyList<ReleasedSelector> Release(string profileRoot, IReadOnlyList<string> ids)
    {
        NumberStore store = Held(profileRoot);
        var released = new List<ReleasedSelector>();
        foreach (string id in ids)
        {
            int? selector = store.TryGet(id, out int value) ? value : null;
            var entry = new ReleasedSelector(id, selector, store.FileCount(id));
            if (entry.Held) store.Release(id);
            released.Add(entry);
        }
        if (released.Any(entry => entry.Held)) store.Save(FolderFor(profileRoot));
        return released;
    }
}
