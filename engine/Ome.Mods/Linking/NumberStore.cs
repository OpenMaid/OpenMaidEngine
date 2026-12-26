using System.Text;
using Tomlyn;
using Tomlyn.Model;

namespace Ome.Mods.Linking;

/// <summary>
/// What a profile remembers of the numbers its mods' new files got (mod loader spec §6.2), in its <c>mods/</c> folder.
/// <list type="bullet">
/// <item><c>selectors.toml</c>: a mod that ships new scripts or assets receives the lowest selector neither the install's own
/// <c>*.AAI</c> catalogs nor another mod use.</item>
/// <item><c>files.toml</c>, only for a game whose engine has one longer list (SYS3 mods design §5.2): each new file receives
/// the lowest number after the game's own that no other file has, by itself, so a later version of a mod can add
/// one.</item>
/// </list>
/// Both are kept on every later link, whatever the load order. Only <see cref="Release"/> takes them away, so removing a
/// package and installing it again restores its saves. The callers name the folder and never a file in it, so the store
/// decides what it is made of.
/// </summary>
public sealed class NumberStore
{
    /// <summary>The selector allocation's file.</summary>
    public const string SelectorsFile = "selectors.toml";
    /// <summary>The file numbers' file.</summary>
    public const string FilesFile = "files.toml";
    public const int FirstSelector = 1, LastSelector = 0x7f;

    /// <summary>The names of the store's files in a <c>mods/</c> folder, for a copy that leaves them out.</summary>
    public static IReadOnlyList<string> FileNames { get; } = [SelectorsFile, FilesFile];

    private readonly SortedDictionary<string, int> _selectors = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, SortedDictionary<string, int>> _files = new(StringComparer.Ordinal);

    /// <summary>Every mod's selector, by mod id.</summary>
    public IReadOnlyDictionary<string, int> Selectors => _selectors;

    /// <summary>The number of every mod's new files, by mod id and then by the file's name with its ending
    /// (<c>HELLO.BIN</c>), whatever its case. Empty for a game whose engine mounts append catalogs.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> Files
        => _files.ToDictionary(pair => pair.Key, pair => (IReadOnlyDictionary<string, int>)pair.Value, StringComparer.Ordinal);

    /// <summary>All of it as text, for the cache key of a link that dropped failed mods.</summary>
    public string KeyText => KeyTextOf(_selectors, Files);

    /// <summary>An allocation as cache key text: one line per mod by id, then one per file by mod and name.</summary>
    internal static string KeyTextOf(IReadOnlyDictionary<string, int> selectors,
                                     IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? files)
        => string.Concat(selectors.OrderBy(pair => pair.Key, StringComparer.Ordinal)
               .Select(pair => $"selector {pair.Key} {pair.Value}\n"))
           + string.Concat((files ?? new Dictionary<string, IReadOnlyDictionary<string, int>>())
               .OrderBy(pair => pair.Key, StringComparer.Ordinal)
               .SelectMany(pair => pair.Value.OrderBy(file => file.Key, StringComparer.OrdinalIgnoreCase)
                   .Select(file => $"file {pair.Key} {file.Key.ToUpperInvariant()} {file.Value}\n")));

    public NumberStore Clone()
    {
        var clone = new NumberStore();
        foreach (var (id, selector) in _selectors) clone._selectors[id] = selector;
        foreach (var (id, files) in _files) clone._files[id] = new(files, StringComparer.OrdinalIgnoreCase);
        return clone;
    }

    /// <summary>Whether <paramref name="modsDirectory"/> holds a store.</summary>
    public static bool ExistsIn(string modsDirectory) => FileNames.Any(file => File.Exists(Path.Combine(modsDirectory, file)));

    /// <summary>The store of a <c>mods/</c> folder, or an empty one when it holds none.</summary>
    public static NumberStore Load(string modsDirectory)
    {
        string selectors = Path.Combine(modsDirectory, SelectorsFile), files = Path.Combine(modsDirectory, FilesFile);
        NumberStore store = File.Exists(selectors)
            ? ParseSelectors(File.ReadAllText(selectors, Encoding.UTF8), selectors) : new NumberStore();
        if (File.Exists(files)) store.ReadFiles(File.ReadAllText(files, Encoding.UTF8), files);
        return store;
    }

    private static TomlTable ParseToml(string text, string origin)
    {
        try
        {
            return TomlDocument.Parse(text) ?? new TomlTable();
        }
        catch (TomlException error)
        {
            throw new InvalidDataException($"{origin}: {error.Message}", error);
        }
    }

    /// <summary>The store that <c>selectors.toml</c>'s text describes.</summary>
    public static NumberStore ParseSelectors(string text, string origin = SelectorsFile)
    {
        var store = new NumberStore();
        var owners = new Dictionary<int, string>();
        foreach (var (key, value) in ParseToml(text, origin))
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

    /// <summary>The store that <c>files.toml</c>'s text describes.</summary>
    public static NumberStore ParseFiles(string text, string origin = FilesFile)
    {
        var store = new NumberStore();
        store.ReadFiles(text, origin);
        return store;
    }

    private void ReadFiles(string text, string origin)
    {
        var owners = new Dictionary<int, string>();
        foreach (var (key, value) in ParseToml(text, origin))
        {
            if (key != "files" || value is not TomlTable mods || mods.Any(pair => pair.Value is not TomlTable))
                throw new InvalidDataException($"{origin}: unexpected key '{key}' (only a [files.\"ID\"] table for each mod)");
            foreach (var (id, table) in mods)
            {
                var files = _files[id] = new(StringComparer.OrdinalIgnoreCase);
                foreach (var (name, raw) in (TomlTable)table)
                {
                    if (raw is not long number || number is < 1 or > GameFileList.HighestByDefault)
                        throw new InvalidDataException(
                            $"{origin}: files.\"{id}\".\"{name}\" must be an integer 1..{GameFileList.HighestByDefault}");
                    if (!owners.TryAdd((int)number, $"{id}:{name}"))
                        throw new InvalidDataException($"{origin}: number {number} is given to both {owners[(int)number]} and {id}:{name}");
                    if (!files.TryAdd(name, (int)number))
                        throw new InvalidDataException($"{origin}: files.\"{id}\" has {name} twice");
                }
            }
        }
    }

    public bool TryGet(string modId, out int selector) => _selectors.TryGetValue(modId, out selector);

    /// <summary>How many of a mod's files hold a number, those a later version of it no longer has included.</summary>
    public int FileCount(string modId) => _files.TryGetValue(modId, out var files) ? files.Count : 0;

    /// <summary>
    /// Two allocations as one, for saves copied from one data root into another (launcher spec §8.4): every mod of
    /// either keeps its selector and its files' numbers. Null when they clash, each clash in <paramref name="clashes"/>
    /// with the ids named: one mod with two selectors or one of its files with two numbers, or one selector or number
    /// given twice.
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
        var numbers = first._files.SelectMany(pair => pair.Value.Select(file => (file.Value, Owner: $"{pair.Key}'s {file.Key}")))
            .ToDictionary(pair => pair.Value, pair => pair.Owner);
        foreach (var (id, files) in second._files)
        {
            if (!merged._files.TryGetValue(id, out var into))
                merged._files[id] = into = new(StringComparer.OrdinalIgnoreCase);
            foreach (var (name, number) in files)
                if (into.TryGetValue(name, out int kept))
                {
                    if (kept != number) clashes.Add($"{id}'s {name} has number {kept} in one and {number} in the other");
                }
                else if (!numbers.TryAdd(number, $"{id}'s {name}"))
                    clashes.Add($"number {number} is {numbers[number]} in one and {id}'s {name} in the other");
                else into[name] = number;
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

    /// <summary>
    /// Gives each new file of <paramref name="mods"/> (in that order) its kept number, or the lowest free one after the
    /// game's own up to the highest its scripts can use (SYS3 mods design §5.2). A number stays taken while the store holds
    /// it, whether or not its file is still there. Errors go to <paramref name="report"/>: no number free, or a kept number
    /// that the install's list now uses itself or that lies past the highest.
    /// </summary>
    /// <returns>The numbers of every mod that has all of them, by its files' names; the others are missing.</returns>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> AllocateFiles(
        IEnumerable<(string ModId, IReadOnlyList<string> Files)> mods, GameFileList list, ModLinkReport report)
    {
        var allocated = new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal);
        var used = _files.Values.SelectMany(files => files.Values).ToHashSet();
        int next = list.Count;
        foreach (var (id, names) in mods)
        {
            if (!_files.TryGetValue(id, out var held)) held = new(StringComparer.OrdinalIgnoreCase);
            var numbers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            string? problem = null;
            foreach (string name in names)
            {
                if (held.TryGetValue(name, out int kept))
                {
                    if (kept < list.Count)
                        problem ??= $"its {name} has number {kept} (mods/{FilesFile}), which the install's own {list.FileName} now "
                                    + $"uses ({list.Count} files); --forget-mod {id} releases its numbers, at the cost of saves that hold one";
                    else if (kept > list.HighestNumber)
                        problem ??= $"its {name} has number {kept} (mods/{FilesFile}), and the highest this game's scripts can use "
                                    + $"is {list.HighestNumber}; --forget-mod {id} releases its numbers, at the cost of saves that hold one";
                    numbers[name] = kept;
                    continue;
                }
                while (used.Contains(next)) next++;
                if (next > list.HighestNumber)
                {
                    problem ??= $"no number is left for its {name}: the game's list has {list.Count} files, the highest number "
                                + $"its scripts can use is {list.HighestNumber}, and the profile's mods hold {used.Count}. "
                                + "--forget-mod ID releases those of a mod that is no longer installed";
                    break;
                }
                used.Add(next);
                numbers[name] = held[name] = next;
            }
            if (held.Count > 0) _files[id] = held;
            if (problem != null) report.Add(ModReportClass.Error, id, null, problem);
            else allocated[id] = numbers;
        }
        return allocated;
    }

    /// <summary>Releases what a mod holds (<c>--forget-mod</c>). Saves made inside its scripts, or that hold a number of its
    /// files, stop resolving.</summary>
    public bool Release(string modId)
    {
        bool files = _files.Remove(modId);
        return _selectors.Remove(modId) || files;
    }

    /// <summary><c>selectors.toml</c>'s text.</summary>
    public string SelectorsToml()
    {
        var text = new StringBuilder();
        text.Append("# Append-catalog selectors of installed mods (mod loader spec §6.2). A mod keeps its selector while\n")
            .Append("# it stays here; --forget-mod ID releases it.\n[selectors]\n");
        foreach (var (id, selector) in _selectors) text.Append('"').Append(id).Append("\" = ").Append(selector).Append('\n');
        return text.ToString();
    }

    /// <summary><c>files.toml</c>'s text.</summary>
    public string FilesToml()
    {
        var text = new StringBuilder();
        text.Append("# The numbers of installed mods' new files in the game's file list (SYS3 mods design §5.2). A file keeps its\n")
            .Append("# number while it stays here; --forget-mod ID releases a mod's.\n");
        foreach (var (id, files) in _files)
        {
            text.Append("\n[files.\"").Append(id).Append("\"]\n");
            foreach (var (name, number) in files) text.Append('"').Append(name).Append("\" = ").Append(number).Append('\n');
        }
        return text.ToString();
    }

    /// <summary>Writes the store into a <c>mods/</c> folder, each file through a temporary one, so a failed write keeps the
    /// previous allocation. <c>files.toml</c> is written only for a game that has such numbers.</summary>
    public void Save(string modsDirectory)
    {
        Directory.CreateDirectory(modsDirectory);
        string files = Path.Combine(modsDirectory, FilesFile);
        if (_files.Count > 0 || File.Exists(files)) Replace(files, FilesToml());
        Replace(Path.Combine(modsDirectory, SelectorsFile), SelectorsToml());
    }

    private static void Replace(string path, string text)
    {
        string temporary = $"{path}.tmp-{Guid.NewGuid():N}";   // unique, so two writers never share one
        File.WriteAllText(temporary, text, new UTF8Encoding(false));
        File.Move(temporary, path, overwrite: true);
    }
}
