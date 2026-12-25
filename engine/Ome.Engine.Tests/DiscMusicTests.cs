using System.Buffers.Binary;
using System.Text;
using Ome.Engine.Devices;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;

namespace Ome.Engine.Tests;

/// <summary>Music from a game's disc (SYS3 design §5.5): the two kinds of image and the ripped files, made up here. Each
/// sector of a made-up image is filled with its own number, so a track's samples say which sectors they are.</summary>
public sealed class DiscMusicTests : IDisposable
{
    private const int Sector = DiscImage.SectorBytes;
    private readonly string _root = Directory.CreateTempSubdirectory("ome-disc-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    // ---- a CloneCD image ----

    [Fact]
    public void ACcdTrackRunsToTheNextOnesStartAndTheLastToTheLeadOut()
    {
        WriteCcd("GAME", leadOut: 30, (1, Data: true, 0), (2, false, 10), (3, false, 14), (4, false, 25));

        DiscImage image = DiscImage.Open(PathOf("GAME.ccd"));

        Assert.Equal([2, 3, 4], image.AudioTracks.Select(track => track.Number));
        Assert.Equal(Sectors(10, 14), image.Read(image.AudioTrack(2)!));
        Assert.Equal(Sectors(14, 25), image.Read(image.AudioTrack(3)!));
        Assert.Equal(Sectors(25, 30), image.Read(image.AudioTrack(4)!));
        Assert.Null(image.AudioTrack(1));   // the data track
        Assert.Null(image.AudioTrack(5));
    }

    [Fact]
    public void ACcdsFirstSessionIsRead()
    {
        WriteCcd("GAME", leadOut: 30, (1, false, 0), (2, false, 10));
        File.AppendAllText(PathOf("GAME.ccd"),
            Entry(5, session: 2, point: 3, control: 4, plba: 11_430) + Entry(6, session: 2, point: 0xa2, control: 4, plba: 12_000));

        DiscImage image = DiscImage.Open(PathOf("GAME.ccd"));

        Assert.Equal([1, 2], image.AudioTracks.Select(track => track.Number));
        Assert.Equal(Sectors(10, 30), image.Read(image.AudioTrack(2)!));
    }

    [Theory]
    [InlineData("no lead-out", "GAME.ccd: its table of contents has no lead-out")]
    [InlineData("no image", "GAME.ccd: GAME.img is not beside it")]
    [InlineData("cut short", "GAME.ccd: GAME.img is cut short: it holds 47040 bytes of 70560")]
    [InlineData("out of order", "GAME.ccd: track 2 has no valid place in the image")]
    [InlineData("not a number", "GAME.ccd: an entry's PLBA is not a number (\"ten\")")]
    public void ACcdThatCannotBeUsedSaysWhy(string fault, string message)
    {
        WriteCcd("GAME", leadOut: 30, (1, true, 0), (2, false, fault == "out of order" ? 20 : 10), (3, false, 14));
        string sheet = PathOf("GAME.ccd");
        switch (fault)
        {
            case "no lead-out": File.WriteAllText(sheet, File.ReadAllText(sheet).Replace("0xa2", "0xa1")); break;
            case "no image": File.Delete(PathOf("GAME.img")); break;
            case "cut short": File.WriteAllBytes(PathOf("GAME.img"), Sectors(0, 20)); break;
            case "not a number": File.WriteAllText(sheet, File.ReadAllText(sheet).Replace("PLBA=10", "PLBA=ten")); break;
        }

        Assert.Equal(message, Assert.Throws<InvalidDataException>(() => DiscImage.Open(sheet)).Message);
    }

    // ---- a cue sheet ----

    [Fact]
    public void ACueTrackRunsFromItsIndex01WithThePauseBeforeTheNext()
    {
        File.WriteAllBytes(PathOf("GAME.bin"), Sectors(0, 400));
        File.WriteAllText(PathOf("GAME.cue"), """
            REM made up
            FILE "GAME.bin" BINARY
              TRACK 01 MODE1/2352
                INDEX 01 00:00:00
              TRACK 02 AUDIO
                TITLE "one"
                INDEX 00 00:01:00
                INDEX 01 00:02:10
              TRACK 03 AUDIO
                INDEX 00 00:04:00
                INDEX 01 00:05:00
            """);

        DiscImage image = DiscImage.Open(PathOf("GAME.cue"));

        Assert.Equal([2, 3], image.AudioTracks.Select(track => track.Number));
        Assert.Equal(Sectors(160, 375), image.Read(image.AudioTrack(2)!));
        Assert.Equal(Sectors(375, 400), image.Read(image.AudioTrack(3)!));
    }

    /// <summary>A data track of 2,048 bytes a sector ends at the next track's first index, whose sectors are whole.</summary>
    [Fact]
    public void ACuesDataTrackMayKeepSmallerSectors()
    {
        File.WriteAllBytes(PathOf("GAME.bin"), [.. new byte[75 * 2048], .. Sectors(75, 300)]);
        File.WriteAllText(PathOf("GAME.cue"),
            "FILE GAME.bin BINARY\r\nTRACK 01 MODE1/2048\r\nINDEX 01 00:00:00\r\n"
            + "TRACK 02 AUDIO\r\nINDEX 00 00:01:00\r\nINDEX 01 00:03:00\r\n");

        DiscImage image = DiscImage.Open(PathOf("GAME.cue"));

        Assert.Equal(Sectors(225, 300), image.Read(image.AudioTrack(2)!));
    }

    /// <summary>A pause the sheet states and the file leaves out is played as silence at the end of the track before.</summary>
    [Fact]
    public void ACuesUnstoredPauseIsSilenceAtTheEndOfTheTrackBefore()
    {
        File.WriteAllBytes(PathOf("GAME.bin"), Sectors(0, 150));
        File.WriteAllText(PathOf("GAME.cue"),
            "FILE \"GAME.bin\" BINARY\nTRACK 01 AUDIO\nINDEX 01 00:00:00\n"
            + "TRACK 02 AUDIO\nPREGAP 00:02:00\nINDEX 01 00:01:00\n");

        DiscImage image = DiscImage.Open(PathOf("GAME.cue"));

        Assert.Equal([.. Sectors(0, 75), .. new byte[150 * Sector]], image.Read(image.AudioTrack(1)!));
        Assert.Equal(Sectors(75, 150), image.Read(image.AudioTrack(2)!));
    }

    /// <summary>A path names the file beside the sheet, and a name that is not UTF-8 is cp932.</summary>
    [Fact]
    public void ACueNamesItsFileByNameAlone()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        File.WriteAllBytes(PathOf("めいど.bin"), Sectors(0, 5));
        File.WriteAllBytes(PathOf("GAME.cue"), Encoding.GetEncoding(932).GetBytes(
            "FILE \"D:\\rips\\めいど.bin\" BINARY\nTRACK 02 AUDIO\nINDEX 01 00:00:00\n"));

        Assert.Equal(PathOf("めいど.bin"), DiscImage.Open(PathOf("GAME.cue")).ImagePath);
    }

    [Theory]
    [InlineData("FILE \"a.bin\" BINARY\nTRACK 01 AUDIO\nINDEX 01 00:00:00\nFILE \"b.bin\" BINARY\n",
                "GAME.cue: it names more than one file; a sheet with one .bin is read")]
    [InlineData("FILE \"a.wav\" WAVE\n", "GAME.cue: its file is of type WAVE, not BINARY")]
    [InlineData("FILE \"b.bin\" BINARY\n", "GAME.cue: b.bin is not beside it")]
    [InlineData("REM nothing\n", "GAME.cue: it names no file")]
    [InlineData("FILE \"a.bin\" BINARY\nTRACK 01 AUDIO\n", "GAME.cue: track 1 has no INDEX 01")]
    [InlineData("FILE \"a.bin\" BINARY\nTRACK 01 CDG\n", "GAME.cue: a track of mode CDG is not read")]
    [InlineData("FILE \"a.bin\" BINARY\nTRACK 01 AUDIO\nINDEX 01 0:0\n", "GAME.cue: a line cannot be read: INDEX 01 0:0")]
    [InlineData("FILE \"a.bin\" BINARY\nTRACK 01 AUDIO\nINDEX 01 09:00:00\n",
                "GAME.cue: track 1 has no valid place in the image")]
    public void ACueThatCannotBeUsedSaysWhy(string sheet, string message)
    {
        File.WriteAllBytes(PathOf("a.bin"), Sectors(0, 5));
        File.WriteAllText(PathOf("GAME.cue"), sheet);

        Assert.Equal(message, Assert.Throws<InvalidDataException>(() => DiscImage.Open(PathOf("GAME.cue"))).Message);
    }

    // ---- where a track is found ----

    [Fact]
    public void ARippedFileStandsBeforeTheImagesTrack()
    {
        WriteCcd("GAME", leadOut: 30, (1, true, 0), (2, false, 10), (3, false, 14), (4, false, 20));
        Directory.CreateDirectory(PathOf("cd"));
        File.WriteAllBytes(PathOf("cd/track02.WAV"), "RIFF\0\0\0\0WAVE, two"u8.ToArray());
        File.WriteAllBytes(PathOf("cd/Track04.ogg"), "OggS, four"u8.ToArray());

        DiscMusic music = DiscMusic.Open(_root);

        Assert.True(music.Found);
        Assert.Equal("the music is 2 files in CD and 3 tracks of GAME.ccd", music.Summary);
        AudioClip two = music.Track(2)!.Read()!, three = music.Track(3)!.Read()!, four = music.Track(4)!.Read()!;
        Assert.Equal(("CD/track02.WAV", AudioEncoding.Wave), (two.Name, two.Encoding));
        Assert.Equal(("GAME.img track 3", AudioEncoding.DiscAudio), (three.Name, three.Encoding));
        Assert.Equal(Sectors(14, 20), three.Bytes);
        Assert.Equal(("CD/Track04.ogg", AudioEncoding.OggVorbis), (four.Name, four.Encoding));
        Assert.All(new long[] { -1, 0, 1, 5, 100, 0x1_0000_0002 }, number => Assert.Null(music.Track(number)));
    }

    /// <summary>An image that cannot be used, or has no audio, does not hide another.</summary>
    [Fact]
    public void TheFirstImageWithAudioIsTaken()
    {
        File.WriteAllText(PathOf("A.ccd"), "[CloneCD]\nVersion=3\n");
        WriteCcd("B", leadOut: 5, (1, true, 0));
        File.WriteAllBytes(PathOf("C.bin"), Sectors(0, 5));
        File.WriteAllText(PathOf("C.cue"), "FILE \"C.bin\" BINARY\nTRACK 02 AUDIO\nINDEX 01 00:00:00\n");

        DiscMusic music = DiscMusic.Open(_root);

        Assert.Equal("the music is 1 track of C.cue", music.Summary);
        Assert.Equal(Sectors(0, 5), music.Track(2)!.Read()!.Bytes);
    }

    [Fact]
    public void WithoutTheDiscTheSummarySaysWhatWouldGiveMusic()
    {
        string expected = $"there is no music: the game plays its disc's tracks, and {_root} holds neither an image of the "
                          + "disc (a .ccd with its .img, or a .cue with its .bin) nor the tracks as files (CD/Track02.wav or "
                          + ".ogg, and so on)";
        DiscMusic none = DiscMusic.Open(_root);
        Assert.False(none.Found);
        Assert.Equal(expected, none.Summary);
        Assert.Null(none.Track(2));

        WriteCcd("GAME", leadOut: 5, (1, true, 0));
        Assert.Equal(expected + "; GAME.ccd: it has no audio track", DiscMusic.Open(_root).Summary);
        File.Delete(PathOf("GAME.img"));
        Assert.Equal(expected + "; GAME.ccd: GAME.img is not beside it", DiscMusic.Open(_root).Summary);
    }

    [Fact]
    public void ATrackThatCannotBeReadIsReportedAndSilent()
    {
        WriteCcd("GAME", leadOut: 30, (2, false, 10));
        DiscMusic music = DiscMusic.Open(_root);
        File.Delete(PathOf("GAME.img"));
        var warnings = new List<string>();

        Assert.Null(music.Track(2, warnings.Add)!.Read());
        Assert.StartsWith("audio read failed GAME.img track 2: ", Assert.Single(warnings));
    }

    // ---- the audio native ----

    /// <summary>Under the build's rule a track is the disc's of its number: op 0xb7 loops it, op 0xb9 plays it once, and
    /// the device keeps it, so that it starts again without a read.</summary>
    [Fact]
    public void ABuildWhoseMusicIsTheDiscsPlaysItsTracks()
    {
        WriteCcd("GAME", leadOut: 30, (1, true, 0), (2, false, 10), (3, false, 14));
        var rig = new AudioRig(assets: new ResourceAudioAssets(HeadlessNativesTests.EmptyResources(), disc: DiscMusic.Open(_root)),
                               rules: new AudioRules(PlayComparesStartMode: false, MusicFromDisc: true));

        rig.Audio.RestartBgm(2, 1);
        rig.Audio.RestartBgm(3, 0);
        rig.Audio.RestartBgm(2, 1);
        rig.Audio.RestartBgm(1, 1);   // the data track, which is no music: the track that played goes on

        Assert.Equal(["GAME.img track 2", "GAME.img track 3"], rig.Device.Decoded);
        Assert.Equal(["play 11 GAME.img track 2 loop 0.0dB", "play 11 GAME.img track 3 once 0.0dB",
                      "play 11 GAME.img track 2 loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play", StringComparison.Ordinal)));
    }

    /// <summary>A build without the rule has no use for a disc beside the game.</summary>
    [Fact]
    public void ABuildWithoutTheRuleDoesNot()
    {
        WriteCcd("GAME", leadOut: 30, (2, false, 10));
        var rig = new AudioRig(assets: new ResourceAudioAssets(HeadlessNativesTests.EmptyResources(), disc: DiscMusic.Open(_root)));

        rig.Audio.RestartBgm(2, 1);

        Assert.Empty(rig.Device.Decoded);
    }

    // ---- めいどいんばに～'s disc ----

    /// <summary>The image beside the installed game: its sixteen audio tracks, each with sound that ends in the two seconds
    /// before the next one's start.</summary>
    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "maidinbunny")]
    public void TheInstalledMaidInBunnysDiscHasItsSixteenTracks()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("maidinbunny");
        Assert.Equal("the music is 16 tracks of M_BUNNY.ccd", DiscMusic.Open(gameRoot).Summary);
        DiscImage image = DiscImage.Open(Path.Combine(gameRoot, "M_BUNNY.ccd"));

        Assert.Equal([(2, 7167), (3, 22905), (4, 24605), (5, 14767), (6, 14159), (7, 13401), (8, 12805), (9, 12239),
                      (10, 13889), (11, 13413), (12, 16679), (13, 16157), (14, 13037), (15, 7345), (16, 4489), (17, 9596)],
                     image.AudioTracks.Select(track => (track.Number, track.Bytes / Sector)));
        Assert.Equal(77_208L * Sector, image.AudioTracks[0].Offset);
        Assert.Equal(new FileInfo(image.ImagePath).Length, image.AudioTracks[^1].Offset + image.AudioTracks[^1].Bytes);
        foreach (DiscImage.Track track in image.AudioTracks)
        {
            int sound = image.Read(track).AsSpan().LastIndexOfAnyExcept((byte)0) / Sector;
            Assert.InRange(track.Bytes / Sector - sound, 148, 156);
        }
    }

    // ---- made-up images ----

    private string PathOf(string name) => Path.Combine(_root, name);

    private static byte[] Sectors(int from, int to)
    {
        var bytes = new byte[(to - from) * Sector];
        for (int at = 0; at < bytes.Length; at += 4)
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(at), from + at / Sector);
        return bytes;
    }

    private void WriteCcd(string name, int leadOut, params (int Number, bool Data, int Start)[] tracks)
    {
        File.WriteAllBytes(PathOf(name + ".img"), Sectors(0, leadOut));
        var sheet = new StringBuilder("[CloneCD]\nVersion=3\n[Disc]\nSessions=1\n[Session 1]\nPreGapMode=1\n");
        sheet.Append(Entry(0, session: 1, point: 0xa0, control: 4, plba: 4350));
        sheet.Append(Entry(1, session: 1, point: 0xa2, control: 0, plba: leadOut));
        for (int k = 0; k < tracks.Length; k++)
            sheet.Append(Entry(k + 2, 1, tracks[k].Number, tracks[k].Data ? 4 : 0, tracks[k].Start));
        foreach ((int number, _, int start) in tracks) sheet.Append($"[TRACK {number}]\nMODE=0\nINDEX 1={start}\n");
        File.WriteAllText(PathOf(name + ".ccd"), sheet.ToString());
    }

    private static string Entry(int index, int session, int point, int control, int plba)
        => $"[Entry {index}]\nSession={session}\nPoint=0x{point:x2}\nADR=0x01\nControl=0x{control:x2}\nPLBA={plba}\n";
}
