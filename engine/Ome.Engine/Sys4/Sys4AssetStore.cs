namespace Ome.Engine.Sys4;

/// <summary>Read-only byte seam after catalog resolution.</summary>
public interface IAssetStore
{
    Stream Open(AssetEntry entry);
    byte[] ReadAll(AssetEntry entry);

    /// <summary><see cref="ReadAll"/> of a file that AGE opens by its name and not through its catalog, so that the shared
    /// profile does not mark it opened (<see cref="CatalogTrackingAssetStore"/>).</summary>
    byte[] ReadByName(AssetEntry entry) => ReadAll(entry);

    /// <summary>Whether there is a file for <paramref name="entry"/>: its archive's, or for a record that only names one
    /// (<see cref="AssetEntry.InArchive"/>) a file the store serves in its place. It opens nothing.</summary>
    bool Holds(AssetEntry entry) => entry is { IsPlaceholder: false, InArchive: true };

    /// <summary>An image record's bytes, and whether they are a PNG that a language package supplied for it
    /// (localization spec §12; <see cref="LanguageAssetStore"/>). Every other image goes to the AGF decoder.</summary>
    (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (ReadAll(entry), false);

    /// <summary>
    /// What tells the bytes a read of <paramref name="entry"/> would return now from every other read's: the file
    /// that serves it (a loose file, a language file or an archive), the range read of it, and that file's size and
    /// time of last write. Two reads with one version read the same bytes, so what was made of the first can stand for
    /// the second; a file written again at its size within its time's resolution is not told apart. Null where the
    /// store cannot tell (no file serves the entry, or the store is not over files): nothing made of such a read may
    /// stand for a later one. It opens nothing, so it marks nothing opened.
    /// </summary>
    string? Version(AssetEntry entry) => null;
}

/// <summary>A file's part as an <see cref="IAssetStore.Version"/>.</summary>
internal static class AssetFileVersion
{
    /// <summary>The file's path, the range (a size of -1 for the whole file), its size and its time of last write;
    /// null for a file that is not there or cannot be asked.</summary>
    public static string? Of(string path, long offset = 0, long size = -1)
    {
        try
        {
            var file = new FileInfo(path);
            return file.Exists
                ? string.Create(System.Globalization.CultureInfo.InvariantCulture,
                                $"{file.FullName}|{offset}|{size}|{file.Length}|{file.LastWriteTimeUtc.Ticks}")
                : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
                                          or NotSupportedException or System.Security.SecurityException)
        {
            return null;
        }
    }
}

/// <summary>Reports only successful catalog opens, matching AGE's profile unlock marker timing.</summary>
public sealed class CatalogTrackingAssetStore : IAssetStore
{
    private readonly IAssetStore _inner;
    private readonly Action<AssetEntry> _opened;

    public CatalogTrackingAssetStore(IAssetStore inner, Action<AssetEntry> opened)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _opened = opened ?? throw new ArgumentNullException(nameof(opened));
    }

    public Stream Open(AssetEntry entry)
    {
        Stream stream = _inner.Open(entry);
        _opened(entry);
        return stream;
    }

    public byte[] ReadAll(AssetEntry entry)
    {
        using Stream stream = Open(entry);
        if (stream.Length > int.MaxValue)
            throw new InvalidDataException($"{entry.Name}: payload is too large");
        var bytes = new byte[checked((int)stream.Length)];
        stream.ReadExactly(bytes);
        return bytes;
    }

    public byte[] ReadByName(AssetEntry entry) => _inner.ReadByName(entry);

    public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry)
    {
        (byte[] Bytes, bool Png) image = _inner.ReadImage(entry);
        _opened(entry);
        return image;
    }

    public string? Version(AssetEntry entry) => _inner.Version(entry);
}

/// <summary>Where a store finds an entry's bytes: a loose file in one of its roots, or a range of an archive.</summary>
public sealed record AssetLocation(string Path, bool Loose, long Offset = 0, long Size = -1);

/// <summary>Native base-game precedence: exact-basename loose roots first, indexed ALF range second. A mod layer's
/// archive is opened from the layer (<see cref="Sys4AssetCatalog.ArchiveDirectoryOf"/>). A loose file or an archive
/// matches its name whatever the case, as on Windows (<see cref="InstallFileNames"/>).</summary>
public sealed class Sys4AssetStore : IAssetStore
{
    private readonly string _archiveRoot;
    private readonly string[] _looseRoots;

    public Sys4AssetCatalog Catalog { get; }

    public Sys4AssetStore(Sys4AssetCatalog catalog, string archiveRoot, params string[] looseRoots)
    {
        Catalog = catalog;
        _archiveRoot = Path.GetFullPath(archiveRoot);
        _looseRoots = looseRoots.Select(Path.GetFullPath).ToArray();
    }

    public Stream Open(AssetEntry entry)
    {
        ValidateBasename(entry.Name, "asset");
        if (entry.IsPlaceholder) throw new FileNotFoundException("SYS4INI placeholder has no payload", entry.Name);

        foreach (string root in _looseRoots)
        {
            if (InstallFileNames.Find(root, entry.Name) is not { } found) continue;
            string candidate = Path.GetFullPath(found);
            if (!IsDirectChild(root, candidate)) throw new InvalidDataException($"unsafe asset name: {entry.Name}");
            try
            {
                return new FileStream(candidate, FileMode.Open, FileAccess.Read, FileShare.Read,
                                      64 * 1024, FileOptions.SequentialScan);
            }
            // Native falls through on any INVALID_HANDLE_VALUE result from the loose CreateFileA.
            // Keep malformed payloads authoritative once open; only open failures reach the archive.
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        if (!entry.InArchive)
            throw new FileNotFoundException($"{entry.Name}: no archive holds this file, and there is none beside the game", entry.Name);
        string archivePath = ArchivePath(entry);
        var file = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                                  64 * 1024, FileOptions.SequentialScan);
        try
        {
            if (entry.Offset < 0 || entry.Size < 0 || entry.Offset > file.Length
                || entry.Size > file.Length - entry.Offset)
                throw new InvalidDataException($"{entry.Name}: ALF range {entry.Offset}+{entry.Size} exceeds {entry.Archive} ({file.Length})");
            return new BoundedReadStream(file, entry.Offset, entry.Size);
        }
        catch
        {
            file.Dispose();
            throw;
        }
    }

    public bool Holds(AssetEntry entry) => !entry.IsPlaceholder && (entry.InArchive || Locate(entry).Loose);

    /// <summary>Which root or archive would serve <paramref name="entry"/>, without opening it for reading (spec §6.5
    /// layer attribution). A loose file is reported when it exists; otherwise the archive range.</summary>
    public AssetLocation Locate(AssetEntry entry)
    {
        ValidateBasename(entry.Name, "asset");
        foreach (string root in _looseRoots)
        {
            if (InstallFileNames.Find(root, entry.Name) is not { } found) continue;
            string candidate = Path.GetFullPath(found);
            if (IsDirectChild(root, candidate)) return new AssetLocation(candidate, true);
        }
        return new AssetLocation(ArchivePath(entry), false, entry.Offset, entry.Size);
    }

    /// <summary>The loose file or the archive range <see cref="Locate"/> names, with the file's size and time. A loose
    /// file that is there and cannot be opened is still the one named, while <see cref="Open"/> reads the archive in
    /// its place: its version changes when the file does.</summary>
    public string? Version(AssetEntry entry)
    {
        if (entry.IsPlaceholder) return null;
        AssetLocation location;
        try
        {
            location = Locate(entry);
        }
        // A name the store refuses: the read says so.
        catch (Exception error) when (error is InvalidDataException or IOException or ArgumentException)
        {
            return null;
        }
        return AssetFileVersion.Of(location.Path, location.Offset, location.Size);
    }

    private string ArchivePath(AssetEntry entry)
    {
        ValidateBasename(entry.Archive, "archive");
        string root = Catalog.ArchiveDirectoryOf(entry) ?? _archiveRoot;
        string archivePath = Path.GetFullPath(InstallFileNames.Find(root, entry.Archive) ?? Path.Combine(root, entry.Archive));
        if (!IsDirectChild(root, archivePath))
            throw new InvalidDataException($"unsafe archive name: {entry.Archive}");
        return archivePath;
    }

    public byte[] ReadAll(AssetEntry entry)
    {
        using Stream stream = Open(entry);
        if (stream.Length > int.MaxValue) throw new InvalidDataException($"{entry.Name}: payload is too large");
        var bytes = new byte[checked((int)stream.Length)];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private static void ValidateBasename(string value, string kind)
    {
        if (string.IsNullOrWhiteSpace(value) || Path.IsPathRooted(value)
            || value.Contains('/') || value.Contains('\\') || value is "." or "..")
            throw new InvalidDataException($"unsafe {kind} name: {value}");
    }

    private static bool IsDirectChild(string root, string child)
        => string.Equals(Path.GetDirectoryName(child)?.TrimEnd(Path.DirectorySeparatorChar),
                         root.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);

    private sealed class BoundedReadStream : Stream
    {
        private readonly FileStream _file;
        private readonly long _start;
        private readonly long _length;
        private long _position;

        public BoundedReadStream(FileStream file, long start, long length)
        {
            _file = file; _start = start; _length = length;
            _file.Position = start;
        }

        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => _length;
        public override long Position { get => _position; set => Seek(value, SeekOrigin.Begin); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count)
            => Read(buffer.AsSpan(offset, count));
        public override int Read(Span<byte> buffer)
        {
            int wanted = (int)Math.Min(buffer.Length, _length - _position);
            if (wanted <= 0) return 0;
            int read = _file.Read(buffer[..wanted]);
            _position += read;
            return read;
        }
        public override long Seek(long offset, SeekOrigin origin)
        {
            long target = origin switch
            {
                SeekOrigin.Begin => offset,
                SeekOrigin.Current => checked(_position + offset),
                SeekOrigin.End => checked(_length + offset),
                _ => throw new ArgumentOutOfRangeException(nameof(origin)),
            };
            if (target < 0 || target > _length) throw new IOException("seek outside asset range");
            _file.Position = _start + target;
            return _position = target;
        }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        protected override void Dispose(bool disposing) { if (disposing) _file.Dispose(); base.Dispose(disposing); }
    }
}
