using Ome.Engine.Frontend.Shell;

/// <summary>
/// The options panel's 情報 names Open Maid Engine where AGE's ﾊﾞｰｼﾞｮﾝ情報 names AGE (engine shell spec §5.5): the
/// version it shows and the FFmpeg notice.
/// </summary>
public class EngineIdentityTests
{
    [Theory]
    [InlineData("v0.4.0", "0.4.0")]
    [InlineData("v0.4.0-32-gabc2403", "0.4.0-32-gabc2403")]
    [InlineData("v0.4.0-32-gabc2403+\n", "0.4.0-32-gabc2403+")]
    [InlineData("abc2403", "dev-abc2403")]
    [InlineData("abc2403+", "dev-abc2403+")]
    [InlineData("0.5.0-rc1", "0.5.0-rc1")]
    [InlineData("1234", "1234")]
    [InlineData("vintage", "vintage")]
    [InlineData("", "unknown")]
    [InlineData(null, "unknown")]
    public void DisplayVersionDropsTheTagsVAndMarksBareCommits(string? described, string shown) =>
        Assert.Equal(shown, EngineIdentity.DisplayVersion(described));

    [Theory]
    // The source language and its regions take the catalog title, as AGE titles its window.
    [InlineData("姫狩りダンジョンマイスター", "Himegari Dungeon Meister", "ja", "姫狩りダンジョンマイスター - Open Maid Engine")]
    [InlineData("姫狩りダンジョンマイスター", "Himegari Dungeon Meister", "ja-JP", "姫狩りダンジョンマイスター - Open Maid Engine")]
    [InlineData("姫狩りダンジョンマイスター", "Himegari Dungeon Meister", "", "姫狩りダンジョンマイスター - Open Maid Engine")]
    [InlineData("姫狩りダンジョンマイスター", "Himegari Dungeon Meister", null, "姫狩りダンジョンマイスター - Open Maid Engine")]
    // Any other language takes the profile's display title.
    [InlineData("姫狩りダンジョンマイスター", "Himegari Dungeon Meister", "en", "Himegari Dungeon Meister - Open Maid Engine")]
    [InlineData("天秤のLa DEA。 ～戦女神MEMORIA～", "Tenbin no La DEA", "pt_BR", "Tenbin no La DEA - Open Maid Engine")]
    [InlineData("戦女神ZERO", "Ikusa Megami ZERO", "x-pseudo", "Ikusa Megami ZERO - Open Maid Engine")]
    // An empty name gives way to the other one, and with neither the title is the engine's name.
    [InlineData(" 戦女神ZERO ", "", "en", "戦女神ZERO - Open Maid Engine")]
    [InlineData("   ", "Ikusa Megami ZERO", "ja", "Ikusa Megami ZERO - Open Maid Engine")]
    [InlineData("", null, "ja", "Open Maid Engine")]
    [InlineData(null, " ", "en", "Open Maid Engine")]
    public void TheWindowTitleNamesTheGameInTheLanguageThenTheEngine(string? catalogTitle, string? displayTitle,
                                                                     string? language, string shown) =>
        Assert.Equal(shown, EngineIdentity.WindowTitle(catalogTitle, displayTitle, language));

    [Fact]
    public void TheFfmpegNoticeNamesFfmpegItsLicenseAndItsSource() =>
        // FFmpeg's license checklist: the about box names FFmpeg, its license and where its source is.
        Assert.All(["FFmpeg", "LGPLv2.1", "FFmpeg-SOURCE.txt"], part => Assert.Contains(part, EngineIdentity.FfmpegNotice));
}
