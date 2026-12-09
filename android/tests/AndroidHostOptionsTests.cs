using Ome.Android.Hosting;
using Ome.Engine.Hosting;

public sealed class AndroidHostOptionsTests
{
    [Fact]
    public void TheStandaloneDefaultsKeepEveryFeature()
    {
        var host = new AndroidHostOptions();
        Assert.Null(host.LaunchConfigPath);
        Assert.True(host.GameLibrary);
        Assert.True(host.FloatingControls);
        Assert.False(host.LaunchedByApp);
        Assert.Null(host.UiLanguage);
    }

    [Theory]
    [InlineData("zh-hans", "zh-Hans")]
    [InlineData("zh_CN", "zh-Hans")]
    [InlineData("ZH", "zh-Hans")]
    [InlineData("en-US", "en")]
    [InlineData("ja", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void LanguageTagsMapToTheInterfaceLanguages(string? tag, string? expected)
        => Assert.Equal(expected, AndroidHostOptions.UiLanguageFor(tag));

    [Theory]
    [InlineData("zh-Hans", "en", true)]
    [InlineData("en", "zh", false)]
    [InlineData(null, "zh", true)]
    [InlineData(null, "en", false)]
    public void AnAppLanguageActsLikeASavedChoice(string? hostLanguage, string device, bool chinese)
        => Assert.Equal(chinese, AndroidUiText.IsChinese(hostLanguage, device));
}
