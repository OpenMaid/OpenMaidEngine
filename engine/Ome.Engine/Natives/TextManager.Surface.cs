using Ome.Engine.Diagnostics;
using Ome.Engine.Model;
using Ome.Engine.Text;

namespace Ome.Engine.Natives;

// The text of a build that draws it into surfaces (TextRules.DrawsIntoSurfaces; AGE 0.87D). The text object there is its
// own (SurfaceText); what the text native adds is the rasterizer, the glyph delay and the record of the shown text that
// tools, listeners and the page map read.
public sealed partial class TextManager
{
    /// <summary>The surface text of a build that has it, null on every SYS4 build. The interpreter's text opcodes work
    /// on it in place of the layouts and the backlog.</summary>
    public SurfaceText? Surface { get; }

    private SurfaceText CreateSurfaceText()
        => new(_graphics, _sourceText is { } text
                   ? new SurfaceTextGlyphs(text.Cache, text.Policy, _fontSizes, SurfaceFontFace()) : null, _fontSizes);

    private string SurfaceFontFace()
    {
        const string Default = "ＭＳ ゴシック";
        string face = _settingsStore?.LoadString("message", "Font", Default) ?? Default;
        return string.IsNullOrWhiteSpace(face) ? Default : face;
    }

    /// <summary>Op 0x6e drew a run into <paramref name="layoutSlot"/>'s surface: the shown text, the page map and the
    /// listeners get it.</summary>
    public void SurfaceRunShown(int sourceOffset, string text, string script, IReadOnlyList<string> scriptStack,
                                int layoutSlot)
    {
        SurfaceText surface = Surface ?? throw new InvalidOperationException("This build's text lies in no surface.");
        Emitted.Add((sourceOffset, text, script));
        (int left, int top, int right, int layoutWidth) = surface.LastRun;
        int size = surface.FontSize;
        _locator?.Text(sourceOffset, text, null, new PageTextGeometry(
            layoutSlot, top, top, right, size, 0, layoutWidth, size + size / 4, left, left));
        var run = new AdvLiveTextRun(
            sourceOffset,
            surface.Snapshot(layoutSlot),
            AdvTextStyle.Default with
            {
                PrimaryFontSize = size, TextColor = surface.TextColour, EffectColor = surface.ShadowColour,
                RenderMode = surface.Shadow ? 1 : 0,
            },
            text, scriptStack);
        foreach (ITextListener listener in _listeners) listener.RunShown(run, _messageGlyphDelayMilliseconds);
    }

    /// <summary>Op 0x6f ended a line of a surface's text.</summary>
    public void SurfaceLineEnded(int layoutSlot)
    {
        foreach (ITextListener listener in _listeners) listener.LineEnded(layoutSlot);
    }
}
