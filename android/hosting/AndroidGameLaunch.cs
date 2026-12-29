using System.Text.Json;
using System.Text.Json.Serialization;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using static Ome.Android.Hosting.AndroidUiText;

namespace Ome.Engine.Hosting;

public sealed record AndroidLaunchConfig(string? GameRoot = null, bool NoMods = true, string? Language = null,
                                         string? ChineseText = null)
{
    /// <summary><see cref="ChineseText"/> values: read script text as GBK without looking for a translation, or
    /// never. Without either, the install's scripts decide.</summary>
    public const string ChineseOn = "on", ChineseOff = "off";

    public static AndroidLaunchConfig Parse(string json)
    {
        var config = JsonSerializer.Deserialize(json, AndroidLaunchJsonContext.Default.AndroidLaunchConfig)
            ?? throw new JsonException(T("Expected an Android launch configuration object.", "应为 Android 启动配置对象。"));
        if (config.GameRoot != null && string.IsNullOrWhiteSpace(config.GameRoot))
            throw new JsonException(T("gameRoot must be a nonempty directory path.", "gameRoot 必须是非空目录路径。"));
        if (config.ChineseText is not (null or "auto" or ChineseOn or ChineseOff))
            throw new JsonException(T("chineseText must be \"auto\", \"on\" or \"off\".", "chineseText 只能是 \"auto\"、\"on\" 或 \"off\"。"));
        return config;
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AndroidLaunchConfig))]
internal sealed partial class AndroidLaunchJsonContext : JsonSerializerContext;

public sealed record AndroidGameInstall(string Root, string CatalogPath, string[] Arguments, Sys4AssetCatalog Catalog);

/// <summary>A readable AGE/SYS4 install the engine has no profile for.</summary>
public sealed class UnsupportedGameException(GameCatalogIdentity identity) : IOException(Describe(identity))
{
    public GameCatalogIdentity Identity { get; } = identity;

    private static string Describe(GameCatalogIdentity identity)
    {
        var profiles = GameProfileRegistry.BuiltIn.Profiles;
        string[] sameRevision = profiles
            .Where(profile => profile.CatalogIdentities.Any(known => known.CatalogRevision == identity.CatalogRevision))
            .Select(profile => profile.Id).ToArray();
        string same = string.Join(T(", ", "、"), sameRevision);
        string registered = string.Join(T(", ", "、"), profiles.Select(profile => profile.Id));
        return T($"This AGE/SYS4 game is not registered in the engine: {identity.CatalogRevision} / {identity.Title}. ",
                 $"检测到 AGE/SYS4 游戏，但引擎尚未登记：{identity.CatalogRevision} / {identity.Title}。")
               + (sameRevision.Length == 0
                   ? T("No registered game has this catalog revision. ", "引擎中没有相同目录版本的作品。")
                   : T($"Registered with the same catalog revision: {same} (the titles differ, so it does not run as one). ",
                       $"目录版本相同的已登记作品：{same}（标题不同，不会自动按它运行）。"))
               + T($"Registered: {registered}.", $"已登记：{registered}。");
    }
}

/// <summary>Android's launch arguments and read-only game-install checks, independent of Godot.</summary>
public static class AndroidGameLaunch
{
    private const string NoModsOption = "--no-mods";
    private const int SearchDepth = 2;
    private static readonly string[] SharedGameDirectories =
    [
        "/sdcard/Download/OME",
        "/mnt/shared/MuMuShared/Download/OME",
        "/sdcard/OpenMaidEngine",
    ];

    public static IReadOnlyList<string> CandidateRoots(
        IReadOnlyList<string> commandLine, AndroidLaunchConfig config, string? externalFilesDirectory,
        string workingDirectory, IReadOnlyList<string>? sharedRoots = null,
        IReadOnlyList<string>? sharedGameDirectories = null)
    {
        var roots = new List<string>();
        Add(StripRootOptions(commandLine));
        Add(config.GameRoot);
        // The app's own installs come before shared storage. Every folder there is a candidate, so that an incomplete
        // copy is reported rather than ignored.
        if (!string.IsNullOrEmpty(externalFilesDirectory))
            AddFolders(Path.Combine(externalFilesDirectory, "games"));
        var sharedDirectories = sharedGameDirectories ?? (sharedRoots == null ? SharedGameDirectories : []);
        if (sharedRoots != null)
        {
            foreach (string root in sharedRoots) Add(root);
        }
        foreach (string parent in sharedDirectories)
        {
            if (HasCatalog(parent)) Add(parent);
            Discover(parent, SearchDepth);
        }
        if (sharedRoots == null)
        {
            // A device may allow opening a known path but not listing its parent: try folders named by profile ids.
            foreach (string parent in sharedDirectories)
            {
                bool listed = CanList(parent);
                foreach (var profile in GameProfileRegistry.BuiltIn.Profiles)
                {
                    string root = Path.Combine(parent, profile.Id);
                    if (!listed || Directory.Exists(root)) Add(root);
                }
            }
        }
        return roots;

        void AddFolders(string directory)
        {
            try
            {
                foreach (string child in Directory.EnumerateDirectories(directory).Order(StringComparer.Ordinal))
                    if (!Path.GetFileName(child).StartsWith('.')) Add(child);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // No app storage games yet, or none that can be listed.
            }
        }

        static bool HasCatalog(string directory)
        {
            try
            {
                return Directory.Exists(directory) && InstallFileNames.HasCatalog(directory);
            }
            catch (InvalidDataException)
            {
                return true;   // Install validation reports the ambiguous catalog.
            }
        }

        // A folder with a catalog is an install, whatever it is called. Other folders are searched one level further,
        // so that a game kept inside a download folder is still found.
        void Discover(string directory, int depth)
        {
            try
            {
                foreach (string child in Directory.EnumerateDirectories(directory).Order(StringComparer.Ordinal))
                {
                    if (Path.GetFileName(child).StartsWith('.')) continue;
                    try
                    {
                        if (InstallFileNames.HasCatalog(child)) Add(child);
                        else if (depth > 1) Discover(child, depth - 1);
                    }
                    catch (InvalidDataException)
                    {
                        // Let install validation report the ambiguous catalog without losing sibling games.
                        Add(child);
                    }
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // The next storage location may still be available, including a MuMu shared mount.
            }
        }

        static bool CanList(string directory)
        {
            try
            {
                using var entries = Directory.EnumerateFileSystemEntries(directory).GetEnumerator();
                _ = entries.MoveNext();
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                return true;   // Nothing is there to try either.
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        void Add(string? root)
        {
            if (root == null) return;
            string absolute = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root, workingDirectory));
            var comparison = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            if (!roots.Contains(absolute, comparison)) roots.Add(absolute);
        }
    }

    public static string[] BuildArguments(
        IReadOnlyList<string> commandLine, AndroidLaunchConfig config, string selectedRoot)
    {
        var arguments = new List<string>(commandLine.Count + 3);
        StripRootOptions(commandLine, arguments);
        arguments.Add(GameRootSelection.OptionName);
        arguments.Add(selectedRoot);
        if (config.NoMods && !arguments.Contains(NoModsOption)) arguments.Add(NoModsOption);
        return arguments.ToArray();
    }

    /// <summary>Select the first candidate with a readable boot catalog and the archives it references.</summary>
    public static AndroidGameInstall? FindInstall(
        IReadOnlyList<string> commandLine, AndroidLaunchConfig config, IEnumerable<string> candidates,
        Action<string, string> report, CancellationToken cancellation = default,
        Action<UnsupportedGameException>? unsupported = null)
    {
        foreach (string candidate in candidates)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                string catalogPath = FindCatalog(candidate);
                string root = Path.GetDirectoryName(Path.GetFullPath(catalogPath))!;
                string[] args = BuildArguments(commandLine, config, root);
                var catalog = Sys4AssetCatalog.Load(catalogPath);
                var identity = new GameCatalogIdentity(catalog.Magic, catalog.Title);
                if (GameProfileSelection.RequestedGameId(args) == null
                    && !GameProfileRegistry.BuiltIn.Profiles.Any(profile => profile.Matches(identity)))
                    throw new UnsupportedGameException(identity);
                string bootScript = GameProfileSelection.Resolve(args, identity).Profile.NaturalBootScript;
                if (catalog.ResolveName(bootScript) is not { Size: > 0 })
                    throw new FileNotFoundException(T($"SYS4INI.BIN has no {bootScript} payload.", $"SYS4INI.BIN 中没有 {bootScript} 的内容。"));

                ValidateArchives(root, catalog.Files, cancellation);
                foreach (Sys4AssetCatalog append in catalog.AppendPacks.Values)
                    ValidateArchives(root, append.Files, cancellation);
                report(root, T("Catalog and referenced archives are readable.", "目录索引和引用的封包均可读取。"));
                return new AndroidGameInstall(root, catalogPath, args, catalog);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                           or InvalidDataException or ArgumentException or OverflowException)
            {
                if (error is UnsupportedGameException unknown) unsupported?.Invoke(unknown);
                report(candidate, error switch
                {
                    DirectoryNotFoundException => T("The folder does not exist.", "目录不存在。"),
                    FileNotFoundException { FileName: { } name }
                        when Path.GetFileName(name).Equals(InstallFileNames.CatalogName, StringComparison.OrdinalIgnoreCase)
                        => T("SYS4INI.BIN is missing.", "缺少 SYS4INI.BIN。"),
                    _ => error.Message,
                });
            }
        }
        return null;
    }

    /// <summary>
    /// Whether a loose image under an AGF name holds a BMP, as translations that replace pictures often ship them (their
    /// patched executable reads either). The engine reads such files only when asked (<c>--allow-bmp-as-agf</c>).
    /// </summary>
    public static bool HasBmpImages(IEnumerable<string> looseRoots)
    {
        Span<byte> magic = stackalloc byte[2];
        foreach (string root in looseRoots)
        {
            try
            {
                foreach (string path in InstallFileNames.Enumerate(root, "*.AGF"))
                {
                    using FileStream file = File.OpenRead(path);
                    if (file.ReadAtLeast(magic, 2, throwOnEndOfStream: false) == 2 && magic.SequenceEqual("BM"u8))
                        return true;
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // The game reports an unreadable file when it loads it.
            }
        }
        return false;
    }

    private static string? StripRootOptions(IReadOnlyList<string> commandLine, List<string>? remaining = null)
    {
        string? root = null;
        for (int i = 0; i < commandLine.Count; i++)
        {
            if (commandLine[i] != GameRootSelection.OptionName)
            {
                remaining?.Add(commandLine[i]);
                continue;
            }
            if (i + 1 >= commandLine.Count || string.IsNullOrWhiteSpace(commandLine[i + 1])
                || commandLine[i + 1].StartsWith("--", StringComparison.Ordinal))
                throw new ArgumentException($"{GameRootSelection.OptionName} requires a directory path");
            root = commandLine[++i];
        }
        return root;
    }

    public static string FindCatalog(string root)
    {
        try
        {
            using FileStream file = OpenInstallFile(root, InstallFileNames.CatalogName, out string path);
            return path;
        }
        catch (DirectoryNotFoundException) when (!OperatingSystem.IsWindows())
        {
            string? directory = FindDirectory(root);
            if (directory == null || directory == root) throw;
            using FileStream file = OpenInstallFile(directory, InstallFileNames.CatalogName, out string path);
            return path;
        }
    }

    private static string? FindDirectory(string path)
    {
        if (Directory.Exists(path)) return path;
        string? parent = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(parent) || FindDirectory(parent) is not { } foundParent) return null;
        string name = Path.GetFileName(path);
        string[] matches = Directory.EnumerateDirectories(foundParent)
            .Where(directory => Path.GetFileName(directory).Equals(name, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (matches.Length > 1)
            throw new InvalidDataException(T($"{path}: multiple directories match this name ignoring case.", $"{path}：有多个仅大小写不同的同名目录。"));
        return matches.FirstOrDefault();
    }

    /// <summary>Check only archives with live rows. Open one handle per archive and check ranges without reading
    /// payloads. A loose installation can serve a row whose archive is absent or incomplete.</summary>
    public static void ValidateArchives(string root, IEnumerable<AssetEntry> entries, CancellationToken cancellation = default)
    {
        foreach (var archive in entries.Where(entry => !entry.IsPlaceholder && entry.Size > 0)
                                       .GroupBy(entry => entry.Archive, StringComparer.OrdinalIgnoreCase))
        {
            long length = -1;
            Exception? openError = null;
            try
            {
                using FileStream file = OpenInstallFile(root, archive.Key, out _);
                length = file.Length;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                openError = error;
            }
            foreach (AssetEntry entry in archive)
            {
                cancellation.ThrowIfCancellationRequested();
                if (length >= 0 && entry.Offset >= 0 && entry.Offset <= length && entry.Size <= length - entry.Offset)
                    continue;
                if (CanReadLooseFile(root, entry.Name)) continue;
                string archiveName = string.IsNullOrWhiteSpace(archive.Key) ? T("<unnamed archive>", "<未命名封包>") : archive.Key;
                string message = T($"{archiveName} (required by {entry.Name})", $"{archiveName}（{entry.Name} 需要）");
                if (openError is FileNotFoundException missing)
                    throw new FileNotFoundException(T($"{message}: file is missing", $"{message}：文件缺失"), missing.FileName, missing);
                if (openError is UnauthorizedAccessException denied)
                    throw new UnauthorizedAccessException(T($"{message}: permission denied. {denied.Message}", $"{message}：没有访问权限。{denied.Message}"), denied);
                if (openError != null)
                    throw new InvalidDataException($"{message}: {openError.Message}", openError);
                throw new InvalidDataException(T($"{message}: indexed range {entry.Offset}+{entry.Size} exceeds {length} bytes", $"{message}：索引范围 {entry.Offset}+{entry.Size} 超出文件长度 {length} 字节"));
            }
        }
    }

    private static bool CanReadLooseFile(string root, string name)
    {
        try
        {
            using FileStream file = OpenInstallFile(root, name, out _);
            return file.Length > 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            return false;
        }
    }

    private static FileStream OpenInstallFile(string root, string name, out string path)
    {
        if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || Path.IsPathRooted(name)
            || name.AsSpan().IndexOfAny('/', '\\') >= 0)
            throw new InvalidDataException(T($"Invalid install filename '{name}'.", $"安装文件名“{name}”无效。"));

        path = Path.Combine(root, name);
        try
        {
            return File.OpenRead(path);
        }
        catch (FileNotFoundException)
        {
            // Reuse AGE's case matching. If listing is denied, surface the access error rather than a missing file.
            if (InstallFileNames.Find(root, name) is { } match)
            {
                path = match;
                return File.OpenRead(path);
            }
            using var listing = Directory.EnumerateFileSystemEntries(root).GetEnumerator();
            _ = listing.MoveNext();
            throw;
        }
    }
}
