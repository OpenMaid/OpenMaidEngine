using System.Text;
using Ome.Android.Hosting;
using Ome.Engine.Localization;
using Ome.Engine.Sys4;
using Ome.Engine.Text;

public sealed class AndroidChineseTextTests
{
    // A string as the engine decodes the bytes a translation patched into a script.
    private static string AsScriptString(string text, int codePage)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Sys4TextEncoding.Strict.GetString(Encoding.GetEncoding(codePage).GetBytes(text));
    }

    [Theory]
    [InlineData("因为现在还有很多人认为胸部小的女孩子比较好。")]
    [InlineData("不要在意哦、美来酱……")]
    [InlineData("贫乳美来")]
    [InlineData("微软雅黑")]
    [InlineData("获得了１００点经验值！")]
    [InlineData("HP回复")]
    // GBK beyond GB 2312: Japanese forms of kanji, and kana, as a partly translated label holds them.
    [InlineData("中継点")]
    [InlineData("どら焼き")]
    [InlineData("「ーー队长，我们生死与共！！」")]
    public void GbkBytesReadByTheEngineComeBackAsChinese(string chinese)
        => Assert.Equal(chinese, AndroidChineseText.TryDecode(AsScriptString(chinese, 936)));

    [Theory]
    [InlineData("生ぬるい風に頬を撫でられた私は、焦燥の念を露わにした。")]
    [InlineData("戦闘開始")]
    [InlineData("飛翔の耳飾り")]
    [InlineData("魔法、攻撃力、防御力。")]
    [InlineData("ＭＳ ゴシック")]
    [InlineData("「……そう」")]
    [InlineData("神殿跡地")]
    [InlineData("SYSTEM4.BIN")]
    [InlineData("")]
    public void JapaneseAndAsciiStringsStayAsTheyAre(string japanese)
        => Assert.Null(AndroidChineseText.TryDecode(AsScriptString(japanese, 932)));

    [Fact]
    public void NumbersTheEngineBuildsInCp932SurviveInsideChinese()
    {
        string day = AsScriptString("１２", 932) + AsScriptString("日　星期一", 936);
        Assert.Equal("１２日　星期一", AndroidChineseText.TryDecode(day));
        // A number alone is no Chinese: it draws as the engine decoded it.
        Assert.Null(AndroidChineseText.TryDecode(AsScriptString("１２", 932)));
    }

    [Fact]
    public void TextWithCharactersNoScriptHoldsIsNotDecoded()
        => Assert.Null(AndroidChineseText.TryDecode("这是中文"));

    [Fact]
    public void AScriptCountsAsTranslatedOnlyWhenChineseDominatesIt()
    {
        string[] chinese = Enumerable.Range(0, 20).Select(i => AsScriptString($"第{i}天的早晨，天气很好。", 936)).ToArray();
        string[] japanese = Enumerable.Range(0, 20).Select(i => AsScriptString($"{i}日目の朝は晴れだった。", 932)).ToArray();

        Assert.True(AndroidChineseText.IsTranslatedScript(chinese));
        Assert.False(AndroidChineseText.IsTranslatedScript(japanese));
        Assert.False(AndroidChineseText.IsTranslatedScript(chinese.Take(5)));
        Assert.False(AndroidChineseText.IsTranslatedScript([.. chinese.Take(12), .. japanese]));
    }

    [Fact]
    public void TheFilterLeavesCatalogTextAlone()
    {
        var presenter = new TextPresenter(new TextLanguage(AndroidChineseText.LanguageTag, []),
                                          [new AndroidGbkTextFilter()]);
        var site = new TextSite("SC0100", 0);

        Assert.Equal("早上好。", presenter.Present(AsScriptString("早上好。", 936), site)?.Text);
        Assert.Null(presenter.Present(AsScriptString("おはよう。", 932), site));
        Assert.Null(new AndroidGbkTextFilter().Present(
            new TextFilterInput(AsScriptString("早上好。", 936), "译文", "zh-hans", site, site,
                                new Dictionary<string, string>())));
    }

    // Noto Sans JP at 24 pixels: ascent 28, cell 35, an ideograph from 20 rows above the baseline to 2 below.
    [Fact]
    public void AGlyphWithFontFileMetricsIsFittedIntoTheGameCell()
    {
        GlyphMask raw = Mask(originY: 20, height: 22, ascent: 28, cellHeight: 35);

        GlyphMask fitted = AndroidGlyphMetrics.Fit(raw, 24);

        Assert.Equal(24, fitted.CellHeight);
        Assert.Equal(21, fitted.Ascent);
        Assert.Equal(20, fitted.OriginY);
        Assert.Equal(22, fitted.Height);
        // The ink stays within the 24 rows the game gives the line.
        Assert.True(fitted.Ascent - fitted.OriginY >= 0);
        Assert.True(fitted.Ascent - fitted.OriginY + fitted.Height <= 24);
    }

    [Fact]
    public void ADescenderIsCompressedRatherThanCutOff()
    {
        GlyphMask raw = Mask(originY: 13, height: 19, ascent: 28, cellHeight: 35);   // 'g': 6 rows below

        GlyphMask fitted = AndroidGlyphMetrics.Fit(raw, 24);

        Assert.Equal(13 + 3, fitted.Height);
        Assert.Equal(13, fitted.OriginY);
        Assert.All(Enumerable.Range(0, fitted.Height), row => Assert.Equal(16, fitted.Coverage.Span[row * fitted.Width]));
    }

    [Fact]
    public void AGlyphAlreadyInTheCellIsUnchanged()
    {
        GlyphMask gdi = Mask(originY: 20, height: 22, ascent: 21, cellHeight: 24);
        Assert.Same(gdi, AndroidGlyphMetrics.Fit(gdi, 24));
    }

    [Fact]
    public void LooseBmpImagesUnderAgfNamesAreNoticed()
    {
        string root = Directory.CreateTempSubdirectory("ome-bmp-").FullName;
        try
        {
            File.WriteAllBytes(Path.Combine(root, "SO001.AGF"), [(byte)'A', (byte)'C', (byte)'G', (byte)'F']);
            File.WriteAllBytes(Path.Combine(root, "EMPTY.AGF"), []);
            Assert.False(Ome.Engine.Hosting.AndroidGameLaunch.HasBmpImages([root]));
            File.WriteAllBytes(Path.Combine(root, "so017.agf"), [(byte)'B', (byte)'M', 0, 0]);
            Assert.True(Ome.Engine.Hosting.AndroidGameLaunch.HasBmpImages([Path.Combine(root, "none"), root]));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static GlyphMask Mask(int originY, int height, int ascent, int cellHeight)
        => new(4, height, 4, 0, originY, 24, 0, 24, cellHeight, Enumerable.Repeat((byte)16, 4 * height).ToArray(),
               ascent);
}
