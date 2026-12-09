using System.Buffers.Binary;
using Ome.Android.Hosting;
using Ome.Engine.Hosting;
using Ome.Engine.Profiles;

/// <summary>Discovery knows installs by their files and the engine's profile registry, never by folder names.</summary>
public sealed class AndroidGenericGameTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("ome-generic-").FullName;

    [Fact]
    public void EveryRegisteredGameIsDiscoveredUnderAnyFolderName()
    {
        string shared = Path.Combine(_root, "shared");
        string[] names = ["游戏", "ゲーム フォルダ", "My Game (v1.02)", "戰女神：真實".Replace("：", "-")];
        var profiles = GameProfileRegistry.BuiltIn.Profiles;
        for (int i = 0; i < profiles.Length; i++)
        {
            GameCatalogIdentity identity = profiles[i].CatalogIdentities[0];
            Install(Path.Combine(shared, $"{names[i % names.Length]}-{i}"), identity.CatalogRevision, identity.Title,
                    profiles[i].NaturalBootScript, catalogName: i % 2 == 0 ? "sys4ini.bin" : "Sys4Ini.Bin");
        }

        var snapshot = Library(shared).Rescan();

        Assert.Equal(profiles.Select(profile => profile.Id), snapshot.Games.Select(game => game.Id));
        Assert.Empty(snapshot.Warnings);
        Assert.Empty(snapshot.Unsupported);
    }

    [Fact]
    public void AnInstallOneLevelDownAndTheSharedFolderItselfAreFound()
    {
        string nested = Path.Combine(_root, "shared-a");
        Install(Path.Combine(nested, "下载合集", "inner"), "S4IC415", "戦女神ZERO");
        string itself = Path.Combine(_root, "shared-b");
        Install(itself, "S4IC422", "姫狩りダンジョンマイスター");

        var snapshot = Library(nested, itself).Rescan();

        Assert.Equal(["bg0", "himegari"], snapshot.Games.Select(game => game.Id));
    }

    [Fact]
    public void AnUnregisteredGameIsListedWithItsCatalogSignature()
    {
        string shared = Path.Combine(_root, "shared");
        Install(Path.Combine(shared, "新作"), "S4IC499", "まだ無いゲーム");
        Install(Path.Combine(shared, "demo"), "S4IC415", "戦女神ZERO 体験版");

        var snapshot = Library(shared).Rescan();

        Assert.Empty(snapshot.Games);
        Assert.Equal(["S4IC415", "S4IC499"], snapshot.Unsupported.Select(game => game.CatalogRevision).Order());
        AndroidUnsupportedGame unknown = snapshot.Unsupported.Single(game => game.CatalogRevision == "S4IC499");
        Assert.Contains("S4IC499 / まだ無いゲーム", unknown.Reason);
        Assert.Contains("Registered", unknown.Reason);
        // Same catalog revision, other title: name the registered game without running it as that game.
        Assert.Contains("bg0", snapshot.Unsupported.Single(game => game.CatalogRevision == "S4IC415").Reason);
    }

    [Fact]
    public void AStartupScanReportsAnUnregisteredGameAndContinues()
    {
        string unknown = Path.Combine(_root, "unknown");
        Install(unknown, "S4IC499", "まだ無いゲーム");
        string known = Path.Combine(_root, "known");
        Install(known, "S4IC415", "戦女神ZERO");
        var reports = new List<(string Path, string Reason)>();
        var rejected = new List<GameCatalogIdentity>();

        var install = AndroidGameLaunch.FindInstall([], new AndroidLaunchConfig(), [unknown, known],
            (path, reason) => reports.Add((path, reason)), unsupported: error => rejected.Add(error.Identity));

        Assert.Equal(known, install?.Root);
        Assert.Equal("S4IC499", Assert.Single(rejected).CatalogRevision);
        Assert.Contains("not registered", reports[0].Reason);
    }

    [Fact]
    public void TwoCopiesOfOneGameAreBothListedAndSelectionKeepsTheFolder()
    {
        string shared = Path.Combine(_root, "shared");
        Install(Path.Combine(shared, "original"), "S4IC438", "創刻のアテリアル");
        Install(Path.Combine(shared, "translated"), "S4IC438", "創刻のアテリアル");
        var library = Library(shared);

        var games = library.Rescan().Games;
        Assert.Equal(["arterial", "arterial"], games.Select(game => game.Id));
        library.Select(games[1]);

        Assert.Equal(Path.Combine(shared, "translated"), library.Rescan().Active?.Root);
    }

    [Fact]
    public void OneFolderSeenThroughTwoPathsIsListedOnce()
    {
        // A shared folder mounted twice: same folder name and the same catalog file.
        string first = Path.Combine(_root, "mount-a", "game");
        string second = Path.Combine(_root, "mount-b", "game");
        Install(first, "S4IC415", "戦女神ZERO");
        Install(second, "S4IC415", "戦女神ZERO");
        File.SetLastWriteTimeUtc(Path.Combine(second, "SYS4INI.BIN"),
                                 File.GetLastWriteTimeUtc(Path.Combine(first, "SYS4INI.BIN")));

        var snapshot = Library(Path.Combine(_root, "mount-a"), Path.Combine(_root, "mount-b")).Rescan();

        Assert.Equal(first, Assert.Single(snapshot.Games).Root);
    }

    [Fact]
    public void TheTextEncodingIsKeptPerGame()
    {
        var library = Library();
        Assert.Equal(AndroidTextEncoding.Auto, library.TextEncoding("arterial"));
        library.SetTextEncoding("arterial", AndroidTextEncoding.Auto);
        foreach (var encoding in new[] { AndroidTextEncoding.Gbk, AndroidTextEncoding.ShiftJis })
        {
            library.SetTextEncoding("arterial", encoding);
            Assert.Equal(encoding, Library().TextEncoding("arterial"));
            Assert.Equal(AndroidTextEncoding.Auto, library.TextEncoding("bg0"));
        }
        library.SetTextEncoding("arterial", AndroidTextEncoding.Auto);
        Assert.Equal(AndroidTextEncoding.Auto, Library().TextEncoding("arterial"));
    }

    // 4:3 and 16:9 canvases on phone, tablet, 16:9 and portrait-narrow screens.
    [Theory]
    [InlineData(800, 600, 2800, 1264)]
    [InlineData(1024, 576, 2800, 1264)]
    [InlineData(1024, 576, 1920, 1080)]
    [InlineData(1280, 720, 1280, 720)]
    [InlineData(1920, 1080, 2000, 1200)]
    [InlineData(800, 600, 1024, 768)]
    [InlineData(1280, 720, 2560, 1080)]
    [InlineData(640, 480, 854, 480)]
    public void TheCanvasIsCentredAndTheShortcutColumnsNeverCoverIt(int logicalWidth, int logicalHeight,
                                                                    int screenWidth, int screenHeight)
    {
        var canvas = AndroidStageLayout.Canvas(screenWidth, screenHeight, logicalWidth, logicalHeight);

        Assert.Equal((double)logicalWidth / logicalHeight, canvas.Width / canvas.Height, 3);
        Assert.Equal(screenWidth / 2.0, canvas.X + canvas.Width / 2, 3);
        Assert.Equal(screenHeight / 2.0, canvas.Y + canvas.Height / 2, 3);
        Assert.True(canvas.TryMap(canvas.X, canvas.Y, out var first));
        Assert.Equal(new AndroidPoint(0, 0), first);
        Assert.True(canvas.TryMap(canvas.X + canvas.Width - 0.001, canvas.Y + canvas.Height - 0.001, out var last));
        Assert.Equal(new AndroidPoint(logicalWidth - 1, logicalHeight - 1), last);

        foreach (bool right in new[] { false, true })
        foreach (var button in AndroidStageLayout.Column(canvas, screenWidth, screenHeight, 5, right))
        {
            Assert.True(button.Width > 0 && button.Height > 0);
            Assert.True(button.X >= 0 && button.X + button.Width <= screenWidth);
            Assert.True(button.Y >= 0 && button.Y + button.Height <= screenHeight + 0.001);
            Assert.True(right ? button.X >= canvas.X + canvas.Width - 0.001 : button.X + button.Width <= canvas.X + 0.001);
        }
    }

    private AndroidGameLibrary Library(params string[] sharedDirectories)
    {
        string external = Path.Combine(_root, "external");
        return new AndroidGameLibrary(external, discoverRoots: () => AndroidGameLaunch.CandidateRoots(
            [], new AndroidLaunchConfig(), external, _root, sharedGameDirectories: sharedDirectories));
    }

    private static void Install(string root, string revision, string title, string bootScript = "SYSTEM4.BIN",
                                string catalogName = "SYS4INI.BIN")
    {
        Directory.CreateDirectory(root);
        byte[] expanded = SyntheticCatalog.Expanded([], fileNames: [bootScript]);
        const int bootSizeOffset = 4 + 256 + 4 + 76;
        BinaryPrimitives.WriteUInt32LittleEndian(expanded.AsSpan(bootSizeOffset, 4), 4);
        File.WriteAllBytes(Path.Combine(root, catalogName), SyntheticCatalog.Wrap(expanded, revision, title));
        File.WriteAllBytes(Path.Combine(root, "DATA.ALF"), new byte[4]);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }
}
