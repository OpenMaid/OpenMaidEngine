using System.Buffers.Binary;
using Ome.Engine.Hosting;

namespace Ome.Android.Hosting;

public sealed class AndroidGameLibraryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"ome-saf-{Guid.NewGuid():N}");

    [Fact]
    public void ImportsTwoGamesAndPersistsTheSelection()
    {
        var library = new AndroidGameLibrary(_root);
        var bg0 = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        var himegari = library.CommitImport(Stage(library, "S4IC422", "姫狩りダンジョンマイスター"));
        Assert.Equal("himegari", himegari.Id);
        Assert.Equal(["bg0", "himegari"], library.Rescan().Games.Select(game => game.Id));
        Assert.Equal(himegari, library.Rescan().Active);
        library.Select("bg0");
        Assert.Equal(bg0, new AndroidGameLibrary(_root).Rescan().Active);
    }

    [Fact]
    public void InsufficientSpaceKeepsThePreviousInstallation()
    {
        var library = new AndroidGameLibrary(_root);
        var first = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        Assert.Throws<IOException>(() => AndroidGameLibrary.CheckFreeSpace(AndroidGameLibrary.ReserveBytes + 1, 2));
        Assert.Throws<IOException>(() => AndroidGameLibrary.CheckFreeSpace(-1, 0));
        AndroidGameLibrary.CheckFreeSpace(AndroidGameLibrary.ReserveBytes + 2, 2);
        Assert.Equal(first, library.Rescan().Active);
    }

    [Fact]
    public void CancelledOrAbandonedCopyDoesNotPublishStaging()
    {
        var library = new AndroidGameLibrary(_root);
        var previous = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        string interrupted = Stage(library, "S4IC422", "姫狩りダンジョンマイスター", copiedBytes: 1);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.Throws<OperationCanceledException>(() => library.CommitImport(interrupted, cancelled.Token));
        library.DiscardImport(interrupted);
        Assert.False(Directory.Exists(interrupted));
        string abandoned = Stage(library, "S4IC422", "姫狩りダンジョンマイスター", copiedBytes: 1);
        Assert.Empty(new AndroidGameLibrary(_root).RemoveAbandonedWork());
        Assert.False(Directory.Exists(abandoned));
        Assert.Equal(previous, library.Rescan().Active);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidCatalogOrTruncatedArchiveIsRejected(bool corruptCatalog)
    {
        var library = new AndroidGameLibrary(_root);
        var first = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        string invalid = Stage(library, "S4IC422", "姫狩りダンジョンマイスター", copiedBytes: 1);
        if (corruptCatalog) File.WriteAllBytes(Path.Combine(invalid, "SYS4INI.BIN"), [0xFF]);
        Assert.Throws<InvalidDataException>(() => library.CommitImport(invalid));
        library.DiscardImport(invalid);
        Assert.Equal(first, library.Rescan().Active);
        Assert.Single(library.Rescan().Games);
    }

    [Fact]
    public void ReimportAndInvalidSelectPreserveAnExistingManagedCopy()
    {
        var library = new AndroidGameLibrary(_root);
        var original = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        string duplicate = Stage(library, "S4IC415", "戦女神ZERO", copiedBytes: 8);
        Assert.Throws<IOException>(() => library.CommitImport(duplicate));
        library.DiscardImport(duplicate);
        Assert.Throws<InvalidDataException>(() => library.Select("missing"));
        Assert.Equal(4, new FileInfo(Path.Combine(original.Root, "DATA.ALF")).Length);
        Assert.Equal(original, library.Rescan().Active);
    }

    [Fact]
    public void PointerPublicationFailureRollsBackTheMovedInstallation()
    {
        var library = new AndroidGameLibrary(_root);
        string stage = Stage(library, "S4IC415", "戦女神ZERO");
        Directory.CreateDirectory(Path.Combine(library.GamesDirectory, ".active-game"));
        Assert.True(Record.Exception(() => library.CommitImport(stage)) is IOException or UnauthorizedAccessException);
        Assert.True(Directory.Exists(stage));
        Assert.False(Directory.Exists(Path.Combine(library.GamesDirectory, "bg0")));
    }

    [Fact]
    public void DiscoveryCanBeSelectedAndItsFilesSurviveManagedDeletion()
    {
        string discovered = Path.Combine(_root, "shared");
        Install(discovered, "S4IC422", "姫狩りダンジョンマイスター", 4);
        var library = new AndroidGameLibrary(_root, [discovered]);
        Assert.False(library.Select("himegari").Managed);
        var bg0 = library.CommitImport(Stage(library, "S4IC415", "戦女神ZERO"));
        Assert.Null(library.Remove(bg0.Id));
        Assert.Null(library.Rescan().Active);
        Assert.False(Directory.Exists(bg0.Root));
        Assert.True(Directory.Exists(discovered));
        Assert.Single(library.Rescan().Games);
    }

    [Fact]
    public void RescanFindsNewSharedInstallsByCatalogIdentity()
    {
        string parent = Path.Combine(_root, "shared");
        string bg0 = Path.Combine(parent, "bg0");
        Install(bg0, "S4IC415", "戦女神ZERO", 4);
        var library = new AndroidGameLibrary(_root, discoverRoots: () =>
            AndroidGameLaunch.CandidateRoots([], new AndroidLaunchConfig(), _root, _root,
                sharedGameDirectories: [Path.Combine(_root, "unavailable"), parent]));
        Assert.Equal("bg0", Assert.Single(library.Rescan().Games).Id);

        string newGame = Path.Combine(parent, "arbitrary-folder");
        Install(newGame, "S4IC422", "姫狩りダンジョンマイスター", 4);
        Directory.CreateDirectory(Path.Combine(parent, "unrelated"));

        var snapshot = library.Rescan();
        Assert.Equal(["bg0", "himegari"], snapshot.Games.Select(game => game.Id));
        Assert.Empty(snapshot.Warnings);
        Assert.Equal(newGame, library.Select("himegari").Root);
        Assert.Equal("himegari", library.Rescan().Active?.Id);
    }

    private static string Stage(AndroidGameLibrary library, string magic, string title, int copiedBytes = 4)
    {
        string stage = library.NewImportPath();
        Install(stage, magic, title, copiedBytes);
        return stage;
    }

    private static void Install(string root, string magic, string title, int copiedBytes)
    {
        Directory.CreateDirectory(root);
        byte[] expanded = SyntheticCatalog.Expanded([], fileNames: ["SYSTEM4.BIN"]);
        const int bootSizeOffset = 4 + 256 + 4 + 76;
        BinaryPrimitives.WriteUInt32LittleEndian(expanded.AsSpan(bootSizeOffset, 4), 4);
        File.WriteAllBytes(Path.Combine(root, "SYS4INI.BIN"), SyntheticCatalog.Wrap(expanded, magic, title));
        File.WriteAllBytes(Path.Combine(root, "DATA.ALF"), new byte[copiedBytes]);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }
}
