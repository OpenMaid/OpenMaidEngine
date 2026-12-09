using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using static Ome.Android.Hosting.AndroidUiText;

namespace Ome.Android.Hosting;

/// <summary>Packs a completed P2-A snapshot and validates incoming backups without extracting them.</summary>
public static class AndroidSaveArchive
{
    public const string ManifestName = AndroidSaveRecovery.VersionManifestFileName;
    private const string GameName = "ome-game.txt";
    private const string Header = AndroidSaveRecovery.ManifestHeader;
    private const int MaxManifestBytes = 1024 * 1024;
    private const long MaxBytes = 1024L * 1024 * 1024;

    public static void Create(string checkpoint, string gameId, string destination,
                              CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameId);
        if (gameId.Length > 64 || !gameId.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_'))
            throw new ArgumentException(T("The game ID is invalid.", "游戏 ID 无效。"), nameof(gameId));
        string manifest = Path.Combine(checkpoint, ManifestName);
        using var manifestStream = File.OpenRead(manifest);
        var entries = ReadManifest(manifestStream, manifestStream.Length);
        manifestStream.Position = 0;
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var game = new StreamWriter(zip.CreateEntry(GameName).Open(), new UTF8Encoding(false)))
                game.Write(gameId + "\n");
            using (Stream contents = zip.CreateEntry(ManifestName).Open())
                manifestStream.CopyTo(contents);
            foreach (var (name, record) in entries)
            {
                cancellation.ThrowIfCancellationRequested();
                using var source = File.OpenRead(Path.Combine(checkpoint, name));
                using var to = zip.CreateEntry(name, CompressionLevel.Fastest).Open();
                VerifyPayload(source, source.Length, record, name, cancellation, to);
            }
        }
        if (output.Length > MaxBytes) throw new InvalidDataException(T("The save ZIP exceeds 1 GiB.", "存档 ZIP 超过 1 GiB。"));
        output.Flush(flushToDisk: true);
    }

    public static string Validate(string archivePath, CancellationToken cancellation = default)
        => ReadArchive(archivePath, cancellation);

    internal static void StageRestore(string archivePath, string gameId, string staging)
        => ReadArchive(archivePath, default, gameId, staging);

    private static string ReadArchive(string archivePath, CancellationToken cancellation,
                                      string? expectedGame = null, string? staging = null)
    {
        using var file = File.OpenRead(archivePath);
        if (file.Length > MaxBytes) throw new InvalidDataException(T("The save ZIP exceeds 1 GiB.", "存档 ZIP 超过 1 GiB。"));
        using var zip = new ZipArchive(file, ZipArchiveMode.Read);
        var members = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);
        foreach (var entry in zip.Entries)
        {
            cancellation.ThrowIfCancellationRequested();
            if (!members.TryAdd(entry.FullName, entry)) throw new InvalidDataException(T("The save ZIP has duplicate entries.", "存档 ZIP 包含重复条目。"));
        }
        if (!members.Remove(ManifestName, out var manifest) || !members.Remove(GameName, out var identity))
            throw new InvalidDataException(T("The save ZIP has no manifest or game ID.", "存档 ZIP 缺少清单或游戏标识。"));
        using var manifestStream = ReadSmallEntry(manifest, MaxManifestBytes);
        var entries = ReadManifest(manifestStream, manifest.Length);
        if (entries.Count != members.Count) throw new InvalidDataException(T("The saves do not match the manifest.", "存档内容与清单不一致。"));
        using var gameStream = ReadSmallEntry(identity, 80);
        using var game = new StreamReader(gameStream, Encoding.UTF8);
        string gameId = game.ReadToEnd().Trim();
        if (gameId.Length is <= 0 or > 64 || !gameId.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_'))
            throw new InvalidDataException(T("The save ZIP has an invalid game ID.", "存档游戏标识无效。"));
        if (expectedGame != null && gameId != expectedGame)
            throw new InvalidDataException(T($"This backup is for {gameId}. The current game is {expectedGame}.", $"此备份属于 {gameId}，当前游戏为 {expectedGame}。"));
        var verified = new StringBuilder().Append(Header).Append('\n');
        foreach (var (name, record) in entries)
        {
            if (!members.TryGetValue(name, out var entry))
                throw new InvalidDataException(T($"The save ZIP is missing {name}.", $"存档缺少 {name}。"));
            using var source = entry.Open();
            using FileStream? target = staging == null ? null
                : new FileStream(Path.Combine(staging, name), FileMode.CreateNew, FileAccess.Write, FileShare.None);
            VerifyPayload(source, entry.Length, record, name, cancellation, target);
            target?.Flush(flushToDisk: true);
            verified.Append(record.Hash.ToLowerInvariant()).Append('\t')
                    .Append(record.Length.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(name).Append('\n');
        }
        if (staging != null)
            AndroidSaveRecovery.WriteThrough(Path.Combine(staging, ManifestName), Encoding.UTF8.GetBytes(verified.ToString()));
        return gameId;
    }

    private static MemoryStream ReadSmallEntry(ZipArchiveEntry entry, int limit)
    {
        if (entry.Length <= 0 || entry.Length > limit)
            throw new InvalidDataException(T($"A save ZIP entry has an invalid size: {entry.FullName}.", $"存档 ZIP 条目大小无效：{entry.FullName}。"));
        byte[] bytes = new byte[checked((int)entry.Length)];
        using var input = entry.Open();
        input.ReadExactly(bytes);
        if (input.ReadByte() != -1) throw new InvalidDataException(T($"A save ZIP entry has the wrong length: {entry.FullName}.", $"存档 ZIP 条目长度不符：{entry.FullName}。"));
        return new MemoryStream(bytes, writable: false);
    }

    private static Dictionary<string, SaveEntry> ReadManifest(Stream stream, long length)
    {
        if (length is <= 0 or > MaxManifestBytes) throw new InvalidDataException(T("The save manifest has an invalid size.", "存档清单大小无效。"));
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        if (reader.ReadLine() != Header) throw new InvalidDataException(T("The save manifest version is not supported.", "存档清单版本不受支持。"));
        var entries = new Dictionary<string, SaveEntry>(StringComparer.OrdinalIgnoreCase);
        long total = 0;
        while (reader.ReadLine() is { } row)
        {
            string[] parts = row.Split('\t');
            if (parts.Length != 3 || parts[0].Length != 64 || !parts[0].All(Uri.IsHexDigit)
                || !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out long bytes)
                || bytes > MaxBytes - total || !AndroidSaveRecovery.IsCapturedFileName(parts[2])
                || !entries.TryAdd(parts[2], new SaveEntry(bytes, parts[0])))
                throw new InvalidDataException(T("The save manifest has invalid or duplicate entries.", "存档清单存在无效或重复条目。"));
            total += bytes;
        }
        if (entries.Count == 0) throw new InvalidDataException(T("The save manifest lists no files.", "存档清单没有文件。"));
        return entries;
    }

    private static void VerifyPayload(Stream source, long length, SaveEntry record, string name,
                                      CancellationToken cancellation, Stream? destination = null)
    {
        if (length != record.Length) throw new InvalidDataException(T($"The length of {name} does not match the manifest.", $"{name} 与清单中的长度不符。"));
        byte[] buffer = new byte[64 * 1024];
        long remaining = length;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int count;
        while ((count = source.Read(buffer)) != 0)
        {
            cancellation.ThrowIfCancellationRequested();
            if (count > remaining) throw new InvalidDataException(T($"{name} is longer than the manifest says.", $"{name} 的流长度超出清单。"));
            remaining -= count;
            hash.AppendData(buffer, 0, count);
            destination?.Write(buffer, 0, count);
        }
        if (remaining != 0 || !record.Hash.Equals(Convert.ToHexString(hash.GetHashAndReset()),
                                                   StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(T($"The contents of {name} failed verification.", $"{name} 的内容校验失败。"));
    }

    private sealed record SaveEntry(long Length, string Hash);
}
