using Ome.Android.Hosting;

public sealed class AndroidUiTextTests
{
    [Theory]
    [InlineData(null, "zh", true)]
    [InlineData(null, "zh_CN", true)]
    [InlineData(null, "ZH-Hans", true)]
    [InlineData(null, "en", false)]
    [InlineData(null, "ja", false)]
    [InlineData(null, "zha", false)]
    [InlineData(null, null, false)]
    [InlineData("en", "zh", false)]
    [InlineData("zh-Hans", "en", true)]
    [InlineData("unknown", "zh", true)]
    [InlineData("", "en", false)]
    public void ASavedLanguageComesBeforeTheDeviceLanguage(string? saved, string? locale, bool chinese)
        => Assert.Equal(chinese, AndroidUiText.IsChinese(saved, locale));
}
