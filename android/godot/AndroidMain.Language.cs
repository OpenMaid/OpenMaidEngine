using Godot;
using Ome.Android.Hosting;
using Ome.Engine.Hosting;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Mods.Localization;

/// <summary>
/// The game text's language on Android. Two sources, which can be combined:
/// <list type="bullet">
/// <item>the engine's text catalogs: the linked mods' text and a folder <c>ome-text/</c> beside the game, laid out
/// as <c>--text-root</c> takes it (<c>ome-text/&lt;tag&gt;/*.toml</c>);</item>
/// <item>an in-place Chinese translation, whose patched scripts hold GBK (<see cref="AndroidChineseText"/>).</item>
/// </list>
/// Both only change what is drawn; scripts, History and saves keep the game's own bytes.
/// </summary>
public partial class AndroidMain
{
    private const string TextFolderName = "ome-text";

    private sealed record AndroidTextSetup(LanguageLaunch? Catalogs, string? Language, string? TranslatedScript,
                                           bool Chinese)
    {
        public bool PrefersChineseFont => Chinese || Language?.StartsWith("zh", StringComparison.Ordinal) == true;
    }

    private AndroidTextSetup PrepareTextLanguage(AndroidGameInstall install, AndroidLaunchConfig config,
        string gameId, Sys4AssetCatalog catalog, IAssetStore assets, IReadOnlyList<string> looseRoots,
        Sys4AssetCatalog baseCatalog, IAssetStore baseStore, OpcodeTable table)
    {
        LanguageLaunch? catalogs = null;
        string? language = null;
        var sources = new List<TextSource>();
        if (_modLayer?.TextSource is { } packaged) sources.Add(packaged);
        try
        {
            if (Directory.EnumerateDirectories(install.Root)
                    .FirstOrDefault(path => Path.GetFileName(path).Equals(TextFolderName, StringComparison.OrdinalIgnoreCase))
                is { } folder) sources.Add(new TextSource(folder));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"[text] {TextFolderName}: {error.Message}");
        }
        if (sources.Count > 0)
        {
            catalogs = new LanguageLaunch(sources,
                TextSiteBinder.For(LanguageLaunch.BaseFingerprints(baseCatalog, baseStore), _modLayer), null,
                new ScriptMessageIndex(table, OmeRuntimeMetadata.LoadOpcodeContracts()));
            language = config.Language ?? catalogs.Languages().Select(entry => entry.Tag).FirstOrDefault();
        }

        string? translated = null;
        AndroidTextEncoding encoding = config.ChineseText switch
        {
            AndroidLaunchConfig.ChineseOn => AndroidTextEncoding.Gbk,
            AndroidLaunchConfig.ChineseOff => AndroidTextEncoding.ShiftJis,
            _ => _safLibrary?.TextEncoding(gameId) ?? AndroidTextEncoding.Auto,
        };
        bool chinese = encoding == AndroidTextEncoding.Gbk;
        if (encoding == AndroidTextEncoding.Auto)
        {
            ulong started = Time.GetTicksMsec();
            translated = AndroidChineseText.FindTranslatedScript(catalog, assets, table, looseRoots);
            chinese = translated != null;
            GD.Print(translated == null
                ? $"[text] No GBK-translated script found ({Time.GetTicksMsec() - started} ms)."
                : $"[text] {translated} holds GBK Chinese ({Time.GetTicksMsec() - started} ms); " +
                  "script text is drawn as Chinese.");
        }
        return new AndroidTextSetup(catalogs, language, translated, chinese);
    }

    /// <summary>Gives the VM the presenter. Call before the engine thread starts.</summary>
    private void ApplyTextLanguage(AndroidTextSetup setup, Graphics graphics, LanguageAssetStore? languageAssets)
    {
        if (_vm == null || _text == null) return;
        TextPresenter? presenter = null;
        IReadOnlyList<string> lookup = [];
        if (setup.Catalogs != null)
        {
            _vm.RecordsStringStores = setup.Catalogs.DefinesLanguage;
            if (setup.Language != null)
            {
                try
                {
                    var report = new TextLoadReport();
                    LanguageSelection selection = setup.Catalogs.Load(setup.Language, report);
                    foreach (string line in report.Lines()) GD.Print($"[text] {line}");
                    (presenter, lookup) = (selection.Presenter, selection.Lookup);
                }
                catch (Exception error) when (error is TextCatalogException or IOException
                                               or UnauthorizedAccessException or ArgumentException)
                {
                    GD.PushWarning($"[text] {setup.Language} did not load: {error.Message}");
                }
            }
        }
        if (setup.Chinese)
        {
            TextLanguage chinese = presenter?.Language
                ?? new TextLanguage(AndroidChineseText.LanguageTag, []) { LineBreak = LineBreakMode.Anywhere };
            presenter = new TextPresenter(chinese, [new AndroidGbkTextFilter()], messages: presenter?.Messages);
        }
        if (lookup.Count > 0) languageAssets?.Select(lookup);
        if (presenter == null) return;
        _text.UsePresentedFonts(presenter.Language);
        graphics.UseDrawingFonts(presenter.Language);
        _text.PresentsText = true;
        _text.Presenter = presenter;
        GD.Print($"[text] language={presenter.Language.Tag} catalogs={presenter.Language.Chain.Count} " +
                 $"gbk={setup.Chinese}");
    }
}
