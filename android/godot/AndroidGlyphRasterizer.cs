using Godot;
using Ome.Android.Hosting;
using Ome.Engine.Text;

/// <summary>
/// The shared Godot rasterizer as Android uses it: glyphs keep the game's cell (<see cref="AndroidGlyphMetrics"/>),
/// Han characters the Japanese font lacks (all of them while Chinese text is shown) come from the system's CJK font,
/// and a character no font has draws blank instead of stopping the game.
/// </summary>
internal sealed class AndroidGlyphRasterizer(GodotTextServerGlyphMaskRasterizer primary,
                                             Func<GodotTextServerGlyphMaskRasterizer?> createChinese,
                                             OpenTypeFace japanese, bool preferChinese)
    : IIdentifiedGlyphMaskRasterizer, ILanguageFontRasterizer, IGameFontRasterizer, IFontMetricsProbe, IDisposable
{
    private readonly object _gate = new();
    private readonly HashSet<string> _gameFaces = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<int> _missing = [];
    private Func<string, IReadOnlyList<string>?>? _languageFonts;
    private GodotTextServerGlyphMaskRasterizer? _chinese;
    private bool _chineseCreated;

    public GlyphRasterizerBackendInfo BackendInfo => primary.BackendInfo;

    public GlyphMask Rasterize(GlyphRasterRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        // A vertical glyph is turned from the horizontal one, so fit the horizontal one first.
        GlyphRasterRequest horizontal = request.Vertical ? request with { Vertical = false } : request;
        GlyphMask mask = AndroidGlyphMetrics.Fit(Draw(horizontal), request.PixelHeight);
        return request.Vertical ? VerticalGlyphs.FromHorizontal(mask, request) : mask;
    }

    private GlyphMask Draw(GlyphRasterRequest request)
    {
        int scalar = request.UnicodeScalar;
        bool han = IsEastAsian(scalar);
        bool chineseFirst;
        lock (_gate)
        {
            chineseFirst = !_gameFaces.Contains(request.FontFace)
                           && (preferChinese && (han || scalar is >= 0x2010 and <= 0x2027)
                               || han && japanese.GlyphIndex(scalar) == 0);
        }
        if (chineseFirst && TryDraw(Chinese(), request) is { } chinese) return chinese;
        if (TryDraw(primary, request) is { } mask) return mask;
        if (!chineseFirst && scalar >= 0x80 && TryDraw(Chinese(), request) is { } fallback) return fallback;

        lock (_gate)
            if (_missing.Add(scalar)) GD.PushWarning($"[text] No Android font has U+{scalar:X4}; it draws blank.");
        return primary.Rasterize(new GlyphRasterRequest(request.FontFace, request.PixelHeight, request.RequestedWidth,
            request.Weight, 0x3000, 0x8140, request.Policy, request.Antialias));
    }

    private static GlyphMask? TryDraw(GodotTextServerGlyphMaskRasterizer? rasterizer, GlyphRasterRequest request)
    {
        if (rasterizer == null) return null;
        try
        {
            return rasterizer.Rasterize(request);
        }
        catch (InvalidOperationException)
        {
            return null;   // The chain has no glyph for this character.
        }
    }

    private GodotTextServerGlyphMaskRasterizer? Chinese()
    {
        lock (_gate)
        {
            if (_chineseCreated) return _chinese;
            _chineseCreated = true;
            _chinese = createChinese();
            if (_languageFonts != null) _chinese?.UseLanguageFonts(_languageFonts);
            return _chinese;
        }
    }

    private static bool IsEastAsian(int scalar)
        => scalar is >= 0x2e80 and <= 0x9fff or >= 0xf900 and <= 0xfaff or >= 0xff00 and <= 0xffef
            or >= 0x20000 and <= 0x2ffff;

    public FontProbeMetrics Measure(string faceName, int pixelHeight, int width, int weight, ushort code)
        => Fit(primary.Measure(faceName, pixelHeight, width, weight, code), pixelHeight);

    public FontProbeMetrics MeasureReference(int pixelHeight, int width, int weight, ushort code)
        => Fit(primary.MeasureReference(pixelHeight, width, weight, code), pixelHeight);

    private static FontProbeMetrics Fit(FontProbeMetrics metrics, int pixelHeight)
        => pixelHeight > 0 && metrics.Height > pixelHeight ? metrics with { Height = pixelHeight } : metrics;

    public EnumeratedFontFamily? Replacement(string faceName) => primary.Replacement(faceName);

    public void UseLanguageFonts(Func<string, IReadOnlyList<string>?>? fontsFor)
    {
        lock (_gate)
        {
            _languageFonts = fontsFor;
            primary.UseLanguageFonts(fontsFor);
            _chinese?.UseLanguageFonts(fontsFor);
        }
    }

    public void AddGameFont(string faceName, byte[] fontFile)
    {
        lock (_gate)
        {
            _gameFaces.Add(faceName);
            primary.AddGameFont(faceName, fontFile);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            primary.Dispose();
            _chinese?.Dispose();
            _chinese = null;
        }
    }
}
