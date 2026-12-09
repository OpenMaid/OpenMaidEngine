using Godot;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using System.Security.Cryptography;

public partial class AndroidMain
{
    private const string JapaneseFontName = "Noto Sans JP";
    private InstalledFontIndex? _androidFonts;
    private InstalledFontIndex? _chineseFonts;

    // The CJK fonts Android systems ship, with the family names their faces declare. The first file present is used.
    private static readonly string[] SystemChineseFontFiles =
    [
        "/system/fonts/NotoSansCJK-Regular.ttc",
        "/system/fonts/NotoSansSC-Regular.otf",
        "/system/fonts/DroidSansFallbackFull.ttf",
        "/system/fonts/DroidSansFallback.ttf",
    ];
    private static readonly string[] ChineseFontFamilies =
        ["Noto Sans CJK SC", "Noto Sans SC", "Droid Sans Fallback"];

    private static PortableTextRenderingPolicy LoadAndroidTextPolicy(string? path = null)
    {
        var policy = PortableTextRenderingPolicy.Load(path ?? PortableTextRenderingPolicy.JapaneseFallbackResourcePath);
        foreach (PortableFontFamilyPolicy family in policy.Families)
        {
            family.Substitutes = [JapaneseFontName, .. family.Substitutes];
        }
        policy.DefaultSubstitutes = [JapaneseFontName, .. policy.DefaultSubstitutes];
        return policy;
    }

    private AndroidGlyphRasterizer CreateAndroidRasterizer(PortableTextRenderingPolicy policy,
                                                           bool preferChinese = false)
    {
        OpenTypeFace japanese = AndroidFonts().Resolve(JapaneseFontName, 400)?.Face
            ?? throw new InvalidDataException("Noto Sans JP is missing from the installed font index.");
        return new AndroidGlyphRasterizer(new GodotTextServerGlyphMaskRasterizer(policy, AndroidFonts),
            () => CreateChineseRasterizer(), japanese, preferChinese);
    }

    private GodotTextServerGlyphMaskRasterizer? CreateChineseRasterizer()
    {
        if (ChineseFonts() is not { } fonts) return null;
        var policy = PortableTextRenderingPolicy.Load(PortableTextRenderingPolicy.JapaneseFallbackResourcePath);
        policy.DefaultSubstitutes = ChineseFontFamilies;
        foreach (PortableFontFamilyPolicy family in policy.Families) family.Substitutes = ChineseFontFamilies;
        return new GodotTextServerGlyphMaskRasterizer(policy, () => fonts);
    }

    private InstalledFontIndex? ChineseFonts()
    {
        if (_chineseFonts != null) return _chineseFonts;
        foreach (string path in SystemChineseFontFiles)
        {
            if (!System.IO.File.Exists(path)) continue;
            try
            {
                var fonts = InstalledFontIndex.FromFaces(OpenTypeFace.ReadFile(path));
                if (ChineseFontFamilies.All(name => fonts.Family(name) == null)) continue;
                GD.Print($"[text] Chinese glyphs come from {path}");
                return _chineseFonts = fonts;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException
                                           or ArgumentException or OverflowException)
            {
                GD.PushWarning($"[text] {path}: {error.Message}");
            }
        }
        GD.PushWarning("[text] No system Chinese font was found; the text server's fallback is used.");
        return null;
    }

    private InstalledFontIndex AndroidFonts()
    {
        if (_androidFonts != null) return _androidFonts;
        // The shared rasterizer opens each indexed face at OpenTypeFace.Source. Materialize the embedded
        // font in private storage under its content hash so an updated APK gets a new path.
        byte[] data = ShellAssets.Font.Data;
        string cache = ProjectSettings.GlobalizePath("user://font-cache");
        Directory.CreateDirectory(cache);
        string file = Path.Combine(cache, $"NotoSansJP-{Convert.ToHexString(SHA256.HashData(data))}.otf");
        if (!System.IO.File.Exists(file))
        {
            string pending = $"{file}.{Guid.NewGuid():N}.tmp";
            try
            {
                System.IO.File.WriteAllBytes(pending, data);
                System.IO.File.Move(pending, file, overwrite: true);
            }
            finally { System.IO.File.Delete(pending); }
        }
        return _androidFonts = InstalledFontIndex.FromFaces(OpenTypeFace.ReadFile(file));
    }

    private Func<IReadOnlyList<EnumeratedFontFamily>> AndroidFontFamilies(Sys4StartupSettings settings)
        => () => FontFamilyCatalog.Build(new OpenTypeFontFamilySource(AndroidFonts()),
                                          settings.UseProportionalFont, settings.ValidFontCheckers);

    private string CheckJapaneseGlyphs(PortableTextRenderingPolicy policy)
    {
        using var rasterizer = CreateAndroidRasterizer(policy);
        foreach ((char scalar, ushort cp932) in new (char, ushort)[]
                 { ('戦', 0x90ed), ('女', 0x8f97), ('神', 0x905f), ('あ', 0x82a0), ('ア', 0x8341) })
            CheckGlyph(rasterizer, scalar, cp932);
        return JapaneseFontName;
    }

    // Simplified characters that CP932 lacks, so they need the system's CJK font.
    private string CheckChineseGlyphs(PortableTextRenderingPolicy policy)
    {
        using var rasterizer = CreateAndroidRasterizer(policy, preferChinese: true);
        try
        {
            foreach (char scalar in "这说们为汉") CheckGlyph(rasterizer, scalar, 0);
            return "ok";
        }
        catch (InvalidDataException error)
        {
            GD.PushWarning($"[text] {error.Message}");
            return "missing";
        }
    }

    private static void CheckGlyph(AndroidGlyphRasterizer rasterizer, char scalar, ushort cp932)
    {
        const int height = 24;
        var request = new GlyphRasterRequest("ＭＳ 明朝", height, 0, 400, scalar, cp932,
                                              GlyphRasterPolicy.PortableUnicode, antialias: true);
        GlyphMask mask = rasterizer.Rasterize(request);
        if (mask.Width == 0 || mask.Height == 0)
            throw new InvalidDataException($"The font rendered U+{(int)scalar:X4} without ink.");
        // The ink must stay inside a surface of the requested height, as ＭＳ faces do.
        if (mask.Ascent is not { } ascent || ascent - mask.OriginY < 0 || ascent - mask.OriginY + mask.Height > height)
            throw new InvalidDataException($"U+{(int)scalar:X4} leaves its {height}-pixel cell.");
    }
}
