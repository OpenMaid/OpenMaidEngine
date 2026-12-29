using System.Buffers.Binary;
using System.Text;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>One raw catalog file record. Placeholder records remain addressable by
/// <see cref="RawIndex"/> but are excluded from scene and name views.</summary>
public sealed record AssetEntry(
    string Name,
    string Archive,
    long Offset,
    long Size,
    int RawIndex = -1,
    int ArchiveId = -1,
    int FileNumber = -1,
    bool IsPlaceholder = false,
    int PackId = 0)
{
    /// <summary>Whether an archive holds the file. A record at offset 0xffffffff only names one, which may be a loose file
    /// beside the game. めいどいんばに～'s save files are such records, and so are some scripts and pictures.</summary>
    public bool InArchive => Offset != uint.MaxValue;

    /// <summary>The exact packed SYS4INI/AAI id AGE uses to address this record.</summary>
    public int PackedId => checked((PackId << 24) | RawIndex);
}

/// <summary>A real catalog entry paired with the packed resource id AGE uses at runtime.</summary>
public sealed record PackedAssetEntry(long PackedId, AssetEntry Asset);

/// <summary>Runtime parser and lookup views for a base catalog of any generation, which share one layout, and
/// its append mounts.</summary>
public sealed class Sys4AssetCatalog
{
    private readonly Dictionary<string, AssetEntry> _byName;
    private readonly Dictionary<string, (int Start, int End)> _sceneRanges;
    private readonly Dictionary<int, Sys4AssetCatalog> _appendPacks = new();

    public SysGeneration SysGeneration { get; }
    /// <summary>How the catalog holds text, its generation's way.</summary>
    public FileText Text => SysGeneration.Text;
    public string Magic { get; }
    public string Title { get; }
    public int PackId { get; }
    public IReadOnlyList<string> Archives { get; }
    public IReadOnlyList<AssetEntry> RawSlots { get; }
    public IReadOnlyList<AssetEntry> Files { get; }
    public IReadOnlyDictionary<int, Sys4AssetCatalog> AppendPacks => _appendPacks;
    /// <summary>For an append catalog mounted from outside the game root (a mod layer): the directory its archive is
    /// opened from; for a mod layer's longer list, that of the archives it adds. Null for the install's own catalogs,
    /// whose archives sit in the store's archive root. <see cref="ArchiveDirectoryOf"/> answers for a record.</summary>
    public string? ArchiveDirectory { get; private set; }
    /// <summary>How many of <see cref="Archives"/> are the install's: all of them, except in a mod layer's longer list,
    /// where the layer's archives follow.</summary>
    private int _installArchives;
    public Sys4StartupSettings StartupSettings { get; private set; }
    /// <summary>The font files the game ships in its catalog, with the face each provides (the trailer's font list,
    /// AGE 4.38D). Empty for a catalog without the list.</summary>
    public IReadOnlyList<Sys4CatalogFont> Fonts { get; }
    /// <summary>The BGM files by track, from the trailer's second track list: track n (2 and up) is the packed resource
    /// id at n − 2, a track the game lacks naming a stand-in file. AGE 4.72's music route plays a track through it
    /// (docs/asset-resolution-re.md, "BGM"). Empty for an append catalog.</summary>
    public IReadOnlyList<int> BgmTrackFiles { get; }
    public Sys4LogicalCanvas LogicalCanvas { get; }

    /// <summary>The magic an append catalog for this base catalog carries, such as <c>"S4AC422 "</c>.</summary>
    public string AppendMagic => (SysGeneration.AppendMagic + Magic[4..]).PadRight(8)[..8];

    private Sys4AssetCatalog(SysGeneration generation, string magic, string title, int packId,
                             List<string> archives, List<AssetEntry> rawSlots,
                             Sys4StartupSettings startupSettings, IReadOnlyList<Sys4CatalogFont> fonts,
                             IReadOnlyList<int> bgmTrackFiles, Sys4LogicalCanvas logicalCanvas)
    {
        SysGeneration = generation;
        BgmTrackFiles = bgmTrackFiles;
        Magic = magic;
        Title = title;
        PackId = packId;
        Archives = archives;
        _installArchives = archives.Count;
        RawSlots = rawSlots;
        Files = rawSlots.Where(r => !r.IsPlaceholder).ToArray();
        _byName = Files.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        _sceneRanges = BuildSceneRanges(Files);
        StartupSettings = startupSettings;
        Fonts = fonts;
        LogicalCanvas = logicalCanvas;
    }

    /// <param name="newFiles">How the game's engine build takes new files (<c>EngineBuild.NewFiles</c>): only a build that
    /// mounts append catalogs gets the install's <c>*.AAI</c>, and any other ignores such a file, as it does.</param>
    /// <param name="layerDirectories">Directories of new files' catalogs from outside the install (the linked mod layer's
    /// <c>catalogs/</c>, mod loader spec §6.5). For a build that mounts append catalogs, further <c>*.AAI</c>, mounted after
    /// the install's own; a selector the install or an earlier one already mounts is an error here, not the native silent
    /// replace: mod selectors are allocated to avoid them. For one with a longer list (SYS3 mods design §5.2), the list that
    /// takes the install's place, if the directory has one. Either way a new file's archive is opened from the directory its
    /// catalog is in.</param>
    public static Sys4AssetCatalog Load(string path, NewFiles newFiles, IEnumerable<string>? layerDirectories = null)
    {
        var catalog = Parse(File.ReadAllBytes(path), Path.GetFileName(path));
        if (catalog.PackId != 0) return catalog;

        string? root = Path.GetDirectoryName(Path.GetFullPath(path));
        if (root == null) return catalog;
        // Whatever their case, in the order Windows lists them (InstallFileNames.Enumerate), on any file system.
        if (newFiles == NewFiles.AppendCatalogs)
            foreach (string appendPath in InstallFileNames.Enumerate(root, "*.AAI"))
                catalog.MountAppend(Parse(File.ReadAllBytes(appendPath), Path.GetFileName(appendPath)));
        Sys4AssetCatalog install = catalog;
        foreach (string directory in layerDirectories ?? [])
        {
            string full = Path.GetFullPath(directory);
            if (newFiles == NewFiles.LongerList && InstallFileNames.Find(full, Path.GetFileName(path)) is { } longer)
            {
                if (catalog != install)
                    throw new InvalidDataException($"{longer}: the game has one file list, and {catalog.ArchiveDirectory} "
                                                   + "already replaces it");
                catalog = Parse(File.ReadAllBytes(longer), longer);
                catalog.ContinueList(install, full, longer);
            }
            foreach (string appendPath in InstallFileNames.Enumerate(full, "*.AAI"))
            {
                if (newFiles != NewFiles.AppendCatalogs)
                    throw new InvalidDataException($"{appendPath}: this game's engine mounts no append catalogs");
                var append = Parse(File.ReadAllBytes(appendPath), Path.GetFileName(appendPath));
                if (catalog._appendPacks.ContainsKey(append.PackId))
                    throw new InvalidDataException(
                        $"{appendPath}: selector {append.PackId} is already mounted; a mod catalog cannot replace it");
                append.ArchiveDirectory = full;
                catalog.MountAppend(append);
            }
        }
        catalog.StartupSettings = catalog.StartupSettings.InstalledIn(root);
        return catalog;
    }

    /// <summary>Marks this list as <paramref name="install"/>'s made longer, whose further archives lie in
    /// <paramref name="directory"/>. It is refused unless it starts with everything the install's has: the game's scripts
    /// know its files by their positions.</summary>
    private void ContinueList(Sys4AssetCatalog install, string directory, string name)
    {
        if (Magic != install.Magic || Title != install.Title
            || !Archives.Take(install.Archives.Count).SequenceEqual(install.Archives)
            || !RawSlots.Take(install.RawSlots.Count).SequenceEqual(install.RawSlots))
            throw new InvalidDataException($"{name}: it does not continue the install's list");
        ArchiveDirectory = directory;
        _installArchives = install.Archives.Count;
    }

    /// <summary>The directory <paramref name="entry"/>'s archive is opened from when a mod layer supplies it, or null for an
    /// archive of the install, which sits in the store's archive root.</summary>
    public string? ArchiveDirectoryOf(AssetEntry entry)
        => entry.PackId != 0 ? _appendPacks.TryGetValue(entry.PackId, out Sys4AssetCatalog? pack) ? pack.ArchiveDirectory : null
            : entry.ArchiveId >= _installArchives ? ArchiveDirectory : null;

    public static Sys4AssetCatalog Parse(byte[] data, string name = "SYS4INI.BIN")
        => Parse(data, name, lenient: false, out _, out _);

    /// <summary>As <see cref="Parse(byte[], string)"/>, for a first look at an install the engine has no profile for
    /// (<see cref="InstallIntake"/>): what the settings trailer holds beyond what this reader knows comes back in
    /// <paramref name="unreadTrailer"/> with <paramref name="trailerProblem"/>, instead of being refused. A game is
    /// never run from this reading.</summary>
    internal static Sys4AssetCatalog ParseLeniently(
        byte[] data, string name, out byte[] unreadTrailer, out string? trailerProblem)
        => Parse(data, name, lenient: true, out unreadTrailer, out trailerProblem);

    private static Sys4AssetCatalog Parse(
        byte[] data, string name, bool lenient, out byte[] unreadTrailer, out string? trailerProblem)
    {
        unreadTrailer = [];
        trailerProblem = null;
        SysGeneration? ofAppend = SysGeneration.OfAppendCatalog(data);
        bool isAppend = ofAppend != null;
        SysGeneration generation = ofAppend ?? SysGeneration.OfCatalog(data)
            ?? throw new InvalidDataException($"{name}: expected a catalog that starts with "
                + string.Join(", ", SysGeneration.All.SelectMany(known => new[] { known.CatalogMagic, known.AppendMagic })));

        var fields = new Sys4CatalogFields(generation.Text);
        CatalogHeaderLayout header = isAppend ? CatalogHeaderLayout.OfAppend(generation.Text) : CatalogHeaderLayout.OfList(generation.Text);
        if (data.Length < header.StreamAt)
            throw new InvalidDataException($"{name}: catalog header is truncated");

        uint expandedSize = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(header.SizesAt + 4 * (isAppend ? 1 : 0), 4));
        uint packedSize = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(header.PackedSizeAt, 4));
        if (packedSize > data.Length - header.StreamAt)
            throw new InvalidDataException($"{name}: packed directory is truncated");
        if (expandedSize == 0 || expandedSize > int.MaxValue)
            throw new InvalidDataException($"{name}: invalid expanded size {expandedSize}");

        var blob = LzssDecoder.Decode(data.AsSpan(header.StreamAt, checked((int)packedSize)),
                                      checked((int)expandedSize), name);
        int p = 0;
        uint ReadU32()
        {
            if (p > blob.Length - 4) throw new InvalidDataException($"{name}: directory is truncated");
            uint value = BinaryPrimitives.ReadUInt32LittleEndian(blob.AsSpan(p, 4));
            p += 4;
            return value;
        }

        uint archiveCount = ReadU32();
        if (archiveCount is 0 or >= 0x1000 || archiveCount > (blob.Length - p) / fields.ArchiveNameSize)
            throw new InvalidDataException($"{name}: invalid archive count {archiveCount}");
        var archives = new List<string>(checked((int)archiveCount));
        for (int i = 0; i < archiveCount; i++, p += fields.ArchiveNameSize)
            archives.Add(generation.Text.ReadField(blob.AsSpan(p, fields.ArchiveNameSize)));

        uint fileCount = ReadU32();
        if (fileCount is 0 or >= 0x400000 || fileCount > (blob.Length - p) / fields.RecordSize)
            throw new InvalidDataException($"{name}: invalid file count {fileCount}");
        int packId = isAppend
            ? checked((int)BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(header.SelectorAt, 4))) : 0;
        // AGE uses SAR 24 before indexing its mount table, so selectors with the sign bit set do
        // not address slots 0x80..0xff. Reject them instead of inventing unsigned behavior.
        if (isAppend && packId is not (> 0 and < 0x80))
            throw new InvalidDataException($"{name}: invalid append pack selector {packId}");

        var slots = new List<AssetEntry>(checked((int)fileCount));
        for (int i = 0; i < fileCount; i++, p += fields.RecordSize)
        {
            var row = blob.AsSpan(p, fields.RecordSize);
            string fileName = generation.Text.ReadField(row[..fields.NameSize]);
            int archiveId = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(row.Slice(fields.NameSize, 4)));
            int fileNumber = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(row.Slice(fields.NameSize + 4, 4)));
            long offset = BinaryPrimitives.ReadUInt32LittleEndian(row.Slice(fields.NameSize + 8, 4));
            long size = BinaryPrimitives.ReadUInt32LittleEndian(row.Slice(fields.NameSize + 12, 4));
            string archive = archiveId >= 0 && archiveId < archives.Count ? archives[archiveId] : "";
            bool placeholder = fileName is "" or "@";
            slots.Add(new AssetEntry(fileName, archive, offset, size, i, archiveId, fileNumber,
                                     placeholder, packId));
        }

        string magic = generation.Text.ReadMagic(data);
        string title = generation.Text.ReadField(data.AsSpan(header.TitleAt, header.TitleSize));
        IReadOnlyList<Sys4CatalogFont> fonts = [];
        IReadOnlyList<int> bgmTracks = [];
        Sys4StartupSettings startupSettings = isAppend ? Sys4StartupSettings.Empty
            : lenient ? Sys4StartupSettings.ParseTrailerLeniently(
                blob, ref p, name, generation.Text, out fonts, out bgmTracks, out unreadTrailer, out trailerProblem)
            : Sys4StartupSettings.ParseTrailer(blob, ref p, name, generation.Text, out fonts, out bgmTracks);
        // A base catalog's header has the default screen; an append's has its selector there.
        Sys4LogicalCanvas canvas = isAppend ? Sys4LogicalCanvas.FromSettings(startupSettings)
            : Sys4LogicalCanvas.FromSettings(startupSettings,
                BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(header.CanvasAt, 4)),
                BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(header.CanvasAt + 4, 4)));
        return new Sys4AssetCatalog(generation, magic, title, packId, archives, slots,
                                    startupSettings.Of(generation), fonts, bgmTracks,
                                    canvas);
    }

    /// <summary>Mount an append catalog by its native header selector. A later mount of the same
    /// selector replaces the earlier one, matching AGE's FindNextFile/store loop.</summary>
    public void MountAppend(Sys4AssetCatalog append)
    {
        if (PackId != 0) throw new InvalidOperationException("append catalogs cannot own append mounts");
        string family = SysGeneration.AppendMagic;
        if (!append.Magic.StartsWith(family, StringComparison.Ordinal) || append.PackId == 0)
            throw new InvalidDataException($"mounted catalog is not an {family} append pack");
        if (!string.Equals(Title, append.Title, StringComparison.Ordinal))
            throw new InvalidDataException($"append title mismatch: {append.Title}");
        _appendPacks[append.PackId] = append;
    }

    /// <summary>Universal raw-id lookup. Placeholder slots are returned, not collapsed.</summary>
    public AssetEntry? ResolveRaw(long rawId)
        => rawId >= 0 && rawId < RawSlots.Count ? RawSlots[(int)rawId] : null;

    /// <summary>Native packed-id lookup: zero high byte selects SYS4INI; otherwise the high byte
    /// selects an append mount and the low 24 bits index that pack.</summary>
    public AssetEntry? ResolvePacked(long id)
    {
        if (id < 0 || id > uint.MaxValue) return null;
        int pack = (int)((id >> 24) & 0xff);
        if (pack >= 0x80) return null;
        long index = id & 0xffffff;
        return pack == 0 ? ResolveRaw(index)
            : _appendPacks.TryGetValue(pack, out var append) ? append.ResolveRaw(index) : null;
    }

    /// <summary>
    /// What asset_open_indexed_entry@0x44f390 says when it cannot open the record a packed id selects, which it throws
    /// with flags 0x10007 before any loader reads the record. A base id (high byte 0) past the file table:
    /// 「ファイル番号 n は不正な値です．」. A record with no file: 「name を開くことが出来ません．」 with ERROR CODE 2, the
    /// code of the loose open that failed first. A high byte naming no mounted catalog: 「拡張ファイル情報ファイル n
    /// は読み込まれていません．」; an index past that catalog: 「拡張ファイル ERROR を開くことが出来ません．n」. Null when the
    /// record opens, and where the port cannot follow AGE: a high byte of 0x80 and up reads below native's table of
    /// catalogs.
    /// </summary>
    public AgeBoxMessage? OpenFailure(long id)
    {
        uint packed = unchecked((uint)id);
        int selector = (int)(packed >> 24);
        int index = (int)(packed & 0xffffff);
        string Number(long value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (selector >= 0x80) return null;
        Sys4AssetCatalog catalog = this;
        if (selector != 0)
        {
            if (!_appendPacks.TryGetValue(selector, out Sys4AssetCatalog? append))
                return AgeBoxMessage.Keyed(AgeBoxText.AppendCatalogMissing, Number(selector));
            if (index >= append.RawSlots.Count)
                return AgeBoxMessage.Keyed(AgeBoxText.AppendFileOpenFailed, "ERROR", Number(index));
            catalog = append;
        }
        else if (index >= catalog.RawSlots.Count)
            return AgeBoxMessage.Keyed(AgeBoxText.FileNumberInvalid, Number(unchecked((int)packed)));
        AssetEntry entry = catalog.RawSlots[index];
        if (entry.IsPlaceholder) return AgeBoxMessage.Keyed(AgeBoxText.FileOpenFailed, entry.Name, "2");
        return null;
    }

    /// <summary>Case-insensitive exact-name lookup over real records.</summary>
    public AssetEntry? ResolveName(string name)
        => _byName.TryGetValue(Path.GetFileName(name), out var entry) && Path.GetFileName(name) == name
            ? entry : null;

    /// <summary><see cref="ResolveName"/> over this catalog's real records, then those of the append catalogs mounted
    /// on it in selector order. An append record's name keeps its <c>$n$</c> prefix, the name AGE opens it by.</summary>
    public AssetEntry? ResolveMountedName(string name)
        => ResolveName(name) ?? _appendPacks.OrderBy(pair => pair.Key)
            .Select(pair => pair.Value.ResolveName(name)).FirstOrDefault(entry => entry != null);

    /// <summary>Resolve within the owning scene section; ids cannot spill into the next section.</summary>
    public AssetEntry? ResolveScene(string scene, long localId)
    {
        string key = Path.GetFileNameWithoutExtension(scene);
        if (!_sceneRanges.TryGetValue(key, out var range)) return null;
        long pos = range.Start + localId;
        return localId >= 0 && pos <= range.End ? Files[(int)pos] : null;
    }

    public IReadOnlyList<string> ScriptNames => Files
        .Where(f => f.Name.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase))
        .Select(f => f.Name.ToUpperInvariant()).ToArray();

    /// <summary>Enumerate every real asset in native packed-id order, including mounted append packs.</summary>
    public IReadOnlyList<PackedAssetEntry> EnumerateAssets()
    {
        var assets = new List<PackedAssetEntry>();
        AddAssets(this, assets);
        foreach (var append in _appendPacks.OrderBy(pair => pair.Key).Select(pair => pair.Value))
            AddAssets(append, assets);
        return assets;
    }

    /// <summary>Enumerate every script in native packed-id order, including mounted append packs.
    /// Placeholder slots and non-script assets are excluded without collapsing raw indices.</summary>
    public IReadOnlyList<PackedAssetEntry> EnumerateScripts()
        => EnumerateAssets().Where(entry =>
            entry.Asset.Name.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase)).ToArray();

    /// <summary>The same without the scripts that have no file in <paramref name="store"/>: めいどいんばに～'s list names 14
    /// that neither its archive nor its folder holds.</summary>
    public IReadOnlyList<PackedAssetEntry> EnumerateScripts(IAssetStore store)
        => EnumerateScripts().Where(script => store.Holds(script.Asset)).ToArray();

    private static void AddAssets(Sys4AssetCatalog catalog, List<PackedAssetEntry> assets)
    {
        long selector = (long)catalog.PackId << 24;
        foreach (var entry in catalog.Files)
            assets.Add(new PackedAssetEntry(selector | (uint)entry.RawIndex, entry));
    }

    private static Dictionary<string, (int Start, int End)> BuildSceneRanges(IReadOnlyList<AssetEntry> files)
    {
        var ranges = new Dictionary<string, (int Start, int End)>(StringComparer.OrdinalIgnoreCase);
        int start = 0;
        for (int i = 1; i <= files.Count; i++)
        {
            bool end = i == files.Count || files[i].FileNumber <= files[i - 1].FileNumber;
            if (!end) continue;
            for (int k = start; k < i; k++)
                if (files[k].Name.Length == 10 && files[k].Name.StartsWith("SC", StringComparison.OrdinalIgnoreCase)
                    && files[k].Name.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase)
                    && files[k].Name.AsSpan(2, 4).ToString().All(char.IsDigit))
                {
                    ranges[Path.GetFileNameWithoutExtension(files[k].Name)] = (start, i - 1);
                    break;
                }
            start = i;
        }
        return ranges;
    }
}
