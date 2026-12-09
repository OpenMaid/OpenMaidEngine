using Godot;
using Ome.Android.Hosting;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private const string UiLanguageFile = "user://android-ui-language.txt";
    private Font? _chineseUiFont;
    private Font? _uiFont;

    private static string AlternateUiLanguage => Chinese ? "English" : "简体中文";

    private void ReadUiLanguage()
    {
        string? saved = null;
        try { saved = System.IO.File.ReadAllText(ProjectSettings.GlobalizePath(UiLanguageFile)).Trim(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            if (error is not FileNotFoundException) GD.PushWarning($"[android-ui] {error.Message}");
        }
        AndroidUiText.Select(saved ?? _host.UiLanguage, OS.GetLocaleLanguage());
        ApplyUiFont();
    }

    private void ApplyUiFont()
    {
        _chineseUiFont ??= LoadChineseUiFont();
        Font japanese = ShellAssets.Font;
        Font primary = Chinese && _chineseUiFont != null ? _chineseUiFont : japanese;
        Font? fallback = primary == japanese ? _chineseUiFont : japanese;
        var font = new FontVariation { BaseFont = primary };
        if (fallback != null) font.Fallbacks = [fallback];
        _uiFont = font;
        ApplyUiTheme();
    }

    private void ApplyUiTheme()
    {
        if (_uiFont != null) Theme = AndroidUiStyle.Build(_uiFont, InterfacePixels);
    }

    private Font? LoadChineseUiFont()
    {
        if (ChineseFonts() is not { } fonts) return null;
        foreach (string family in ChineseFontFamilies)
        {
            if (fonts.Resolve(family, 400) is not { } choice) continue;
            var file = new FontFile();
            if (file.LoadDynamicFont(choice.Face.Source) != Error.Ok) continue;
            file.SetFaceIndex(0, choice.Face.Index);
            if (choice.Instance == null) return file;
            var coordinates = new Godot.Collections.Dictionary();
            foreach ((string axis, float value) in choice.Instance.Coordinates) coordinates[axis] = value;
            return new FontVariation { BaseFont = file, VariationOpentype = coordinates };
        }
        return null;
    }

    private void SwitchUiLanguage()
    {
        string language = Chinese ? "en" : "zh-Hans";
        try
        {
            string path = ProjectSettings.GlobalizePath(UiLanguageFile);
            System.IO.File.WriteAllText(path + ".tmp", language);
            System.IO.File.Move(path + ".tmp", path, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"[android-ui] {error.Message}");
        }
        AndroidUiText.Select(language, null);
        ApplyUiFont();
        _safOverlay?.QueueFree();
        _safOverlay = null;
        _safImport?.ClearStatus();
        if (_startupPage == null)
        {
            LayoutTouchOverlay();
            OpenExitConfirmation();
        }
        else if (_scan == null) BeginScan();
        else ShowSearchPage();
    }
}
