using System.Text;
using Tomlyn;
using Tomlyn.Model;

namespace Ome.Mods.Linking;

/// <summary>
/// What a profile remembers of the numbers its mods' new files got (mod loader spec §6.2), in its <c>mods/</c> folder: the
/// selector allocation, <c>selectors.toml</c>. A mod that ships new scripts or assets receives the lowest selector
/// neither the install's own <c>*.AAI</c> catalogs nor another mod use, and keeps it on every later link, whatever the
/// load order. Only <see cref="Release"/> takes one away, so removing a package and installing it again restores its
/// saves. The callers name the folder and never a file in it, so the store decides what it is made of.
/// </summary>
public sealed class NumberStore
{
    /// <summary>The selector allocation's file.</summary>
    public const string SelectorsFile = "selectors.toml";
    public const int FirstSelector = 1, LastSelector = 0x7f;

    /// <summary>The names of the store's files in a <c>mods/</c> folder, for a copy that leaves them out.</summary>
    public static IReadOnlyList<string> FileNames { get; } = [SelectorsFile];

    private readonly SortedDictionary<string, int> _selectors;

    public NumberStore() : this(new SortedDictionary<string, int>(StringComparer.Ordinal)) { }

    private NumberStore(SortedDictionary<string, int> selectors) => _selectors = selectors;

    /// <summary>Every mod's selector, by mod id.</summary>
    public IReadOnlyDictionary<string, int> Selectors => _selectors;

    /// <summary>All of it as text, for the cache key of a link that dropped failed mods.</summary>
    public string KeyText => KeyTextOf(_selectors);

    /// <summary>An allocation as cache key text, one line per mod by id.</summary>
    internal static string KeyTextOf(IReadOnlyDictionary<string, int> selectors)
        => string.Concat(selectors.OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => $"selector {pair.Key} {pair.Value}\n"));

    public NumberStore Clone() => new(new SortedDictionary<string, int>(_selectors, StringComparer.Ordinal));

    /// <summary>Whether <paramref name="modsDirectory"/> holds a store.</summary>
    public static bool ExistsIn(string modsDirectory) => FileNames.Any(file => File.Exists(Path.Combine(modsDirectory, file)));

    /// <summary>The store of a <c>mods/</c> folder, or an empty one when it holds none.</summary>
    public static NumberStore Load(string modsDirectory)
    {
        string path = Path.Combine(modsDirectory, SelectorsFile);
        return File.Exists(path) ? ParseSelectors(File.ReadAllText(path, Encoding.UTF8), path) : new NumberStore();
    }

    /// <summary>The store that <c>selectors.toml</c>'s text describes.</summary>
    public static NumberStore ParseSelectors(string text, string origin = SelectorsFile)
    {
        TomlTable table;
        try
        {
            table = TomlDocument.Parse(text) ?? new TomlTable();
        }
        catch (TomlException error)
        {
            throw new InvalidDataException($"{origin}: {error.Message}", error);
        }
        var store = new NumberStore();
        var owners = new Dictionary<int, string>();
        foreach (var (key, value) in table)
        {
            if (key != "selectors" || value is not TomlTable selectors)
                throw new InvalidDataException($"{origin}: unexpected key '{key}' (only a [selectors] table)");
            foreach (var (id, raw) in selectors)
            {
                if (raw is not long number || number is < FirstSelector or > LastSelector)
                    throw new InvalidDataException($"{origin}: selectors.\"{id}\" must be an integer {FirstSelector}..{LastSelector}");
                if (owners.TryGetValue((int)number, out string? other))
                    throw new InvalidDataException($"{origin}: selector {number} is allocated to both {other} and {id}");
                owners[(int)number] = id;
                store._selectors[id] = (int)number;
            }
        }
        return store;
    }

    public bool TryGet(string modId, out int selector) => _selectors.TryGetValue(modId, out selector);

    /// <summary>
    /// Two allocations as one, for saves copied from one data root into another (launcher spec §8.4): every mod of
    /// either keeps its selector. Null when they clash, each clash in <paramref name="clashes"/> with the ids named:
    /// one mod with two selectors, or one selector given to two mods.
    /// </summary>
    public static NumberStore? Merge(NumberStore first, NumberStore second, List<string> clashes)
    {
        var merged = first.Clone();
        var owners = first._selectors.ToDictionary(pair => pair.Value, pair => pair.Key);
        foreach (var (id, selector) in second._selectors)
        {
            if (first._selectors.TryGetValue(id, out int kept))
            {
                if (kept != selector) clashes.Add($"{id} has selector {kept} in one and {selector} in the other");
                continue;
            }
            if (owners.TryGetValue(selector, out string? other))
            {
                clashes.Add($"selector {selector} is {other}'s in one and {id}'s in the other");
                continue;
            }
            owners[selector] = id;
            merged._selectors[id] = selector;
        }
        return clashes.Count == 0 ? merged : null;
    }

    /// <summary>
    /// Gives each mod of <paramref name="modIds"/> (in that order) its kept selector, or the lowest free one. Errors
    /// go to <paramref name="report"/>: no selector free, or a kept selector the install now mounts itself.
    /// </summary>
    /// <returns>The selector of every mod that has one; mods that could not get one are missing.</returns>
    public IReadOnlyDictionary<string, int> AllocateSelectors(IEnumerable<string> modIds, IReadOnlySet<int> installSelectors,
                                                              ModLinkReport report)
    {
        var allocated = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (string id in modIds)
        {
            if (_selectors.TryGetValue(id, out int kept))
            {
                if (installSelectors.Contains(kept))
                    report.Add(ModReportClass.Error, id, null,
                        $"its selector {kept} (mods/{SelectorsFile}) is now used by the install's own catalog APPEND{kept:00}.AAI; "
                        + $"--forget-mod {id} releases it, at the cost of saves made inside the mod's scripts");
                else
                    allocated[id] = kept;
                continue;
            }
            var used = _selectors.Values.ToHashSet();
            int free = Enumerable.Range(FirstSelector, LastSelector - FirstSelector + 1)
                .FirstOrDefault(selector => !used.Contains(selector) && !installSelectors.Contains(selector));
            if (free == 0)
            {
                report.Add(ModReportClass.Error, id, null,
                    $"no append-catalog selector is free (1..{LastSelector}; the install uses "
                    + $"{(installSelectors.Count == 0 ? "none" : string.Join(", ", installSelectors.Order()))}). Allocations: "
                    + string.Join(", ", _selectors.Select(pair => $"{pair.Key}={pair.Value}"))
                    + ". --forget-mod ID releases the selector of a mod that is no longer installed");
                continue;
            }
            _selectors[id] = free;
            allocated[id] = free;
        }
        return allocated;
    }

    /// <summary>Releases what a mod holds (<c>--forget-mod</c>). Saves made inside its scripts stop resolving.</summary>
    public bool Release(string modId) => _selectors.Remove(modId);

    /// <summary><c>selectors.toml</c>'s text.</summary>
    public string SelectorsToml()
    {
        var text = new StringBuilder();
        text.Append("# Append-catalog selectors of installed mods (mod loader spec §6.2). A mod keeps its selector while\n")
            .Append("# it stays here; --forget-mod ID releases it.\n[selectors]\n");
        foreach (var (id, selector) in _selectors) text.Append('"').Append(id).Append("\" = ").Append(selector).Append('\n');
        return text.ToString();
    }

    /// <summary>Writes the store into a <c>mods/</c> folder through a temporary file, so a failed write keeps the previous
    /// allocation.</summary>
    public void Save(string modsDirectory)
    {
        Directory.CreateDirectory(modsDirectory);
        string path = Path.Combine(modsDirectory, SelectorsFile);
        string temporary = $"{path}.tmp-{Guid.NewGuid():N}";   // unique, so two writers never share one
        File.WriteAllText(temporary, SelectorsToml(), new UTF8Encoding(false));
        File.Move(temporary, path, overwrite: true);
    }
}
