using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Text;

namespace Ome.Engine.Natives;

// The text of a build that has no objects to show it with (TextRules.CopiesGlyphCells; AGE 3.37C, docs/engine-re.md, "Text
// in 3.37C"): a glyph's cell is copied from its layout's surface to the screen's, or to the one op 0x1c3 names, as it is
// published, op 0x82 draws into the surface as it is, and the wait indicator keeps the part of the screen it covers in a
// surface of its own. In the third text version, 幻燐の姫将軍2's, the script keeps what stands behind the text in a surface
// (op 0x1c2), and it is put back from there under each glyph and under the indicator ("Text in 3.09H").
public sealed partial class TextManager
{
    /// <summary>The surface the wait indicator works in, twice as wide as one of its pictures: what it covers on the
    /// left, and the next picture over that on the right.</summary>
    public const int IndicatorSurface = 33;

    /// <summary>The wait indicator that turns (native's run-state 0x40000000): its layout, its next picture and when
    /// that one is due.</summary>
    private sealed class CopiedIndicatorState(int layoutSlot)
    {
        public readonly int LayoutSlot = layoutSlot;
        public readonly PeriodTimer Timer = new();
        public int Frame;
    }

    // 0x439b90: the key colour stays out, so the glyph's own background is left where it equals it.
    private void CopyGlyphCell(int layoutSlot, int surface, AdvRetainedGlyphPlacement placement)
        => CopyCell(layoutSlot, surface, placement.Record.Left, placement.Record.Top, placement.Record.Width,
                    placement.Record.Height, placement.LayoutOriginX, placement.LayoutOriginY);

    private void CopyCell(int layoutSlot, int surface, int left, int top, int width, int height, int originX, int originY)
        => _graphics.CopyPictureRect(new PictureCopy(surface, History.GetLayoutSurfaces(layoutSlot).Target, left, top,
                                                     width, height, originX + left, originY + top, width, height,
                                                     Opaque: false));

    // What puts the ground back under a layout's glyphs, or null: from the background surface at the place on the screen,
    // a plain copy cut to both surfaces' clip rectangles (0x428b80).
    private GlyphBackdrop? Backdrop(int layoutSlot)
    {
        if (!_restoresBackground) return null;
        AdvTextLayoutSnapshot layout = History.GetLayoutObjectSnapshot(layoutSlot);
        int surface = checked(layoutSlot + 0x14), background = History.GetLayoutSurfaces(layoutSlot).Background;
        return new GlyphBackdrop((pixels, x, y, width, height) => _graphics.CopyPictureRectInto(
            pixels, new PictureCopy(background, surface, layout.OriginX + x, layout.OriginY + y, width, height, x, y, width,
                                    height, Opaque: true)));
    }

    /// <summary>Op 0x82 (0x439cb0): each record drawn at its rectangle over what the layout's surface holds, and, unless
    /// flag 4 is set, its rectangle copied to where the layout's text goes. A group presented in the selected language
    /// (localization spec §8) is drawn whole and copied glyph by glyph.</summary>
    private void RedrawGroupInPlace(AdvTextLayoutPresentationBinding binding, AdvTextRedrawBatch batch)
    {
        int surface = binding.SourceSurfaceSlot;
        (int originX, int originY) = (batch.Layout.OriginX, batch.Layout.OriginY);
        bool copies = (batch.Flags & 4) == 0;
        if (batch.Presented is { } presented)
        {
            IReadOnlyList<(AdvRetainedGlyphRecord Cell, bool IsRuby)> cells = [];
            _graphics.DrawIntoPictureSurface(
                surface, image => cells = RedrawPresented(image, binding, batch, presented, _presentedText!.Value));
            if (copies)
                foreach ((AdvRetainedGlyphRecord cell, _) in cells)
                    CopyCell(batch.LayoutSlot, surface, cell.Left, cell.Top, cell.Width, cell.Height, originX, originY);
        }
        else
        {
            TextPipeline text = ActiveText;
            GlyphBackdrop? backdrop = Backdrop(batch.LayoutSlot);
            foreach (AdvTextRedrawRecord record in batch.Records)
            {
                if (record.Text.Length == 0) continue;   // a line break's rectangle is empty
                _graphics.DrawIntoPictureSurface(surface, image => text.Layout.RenderRedraw(
                    image, [record], text.Policy, _textAntialias, LiveRubyRules, text.Realization, backdrop: backdrop));
                if (copies)
                    CopyCell(batch.LayoutSlot, surface, record.Rect.Left, record.Rect.Top,
                             record.Rect.Right - record.Rect.Left, record.Rect.Bottom - record.Rect.Top, originX, originY);
            }
        }
        _timeline?.Event("text-redraw", new()
        {
            ["layout"] = batch.LayoutSlot, ["record"] = batch.FirstRecordIndex, ["flags"] = batch.Flags,
            ["records"] = batch.Records.Count,
        });
    }

    /// <summary>Op 0x1d1 (3.35E's 0x439c80): the group's records drawn from the layout's cursor over what the layout's
    /// surface holds, the background back under each record at once in the third text version, and, unless flag 4 is set,
    /// each record's rectangle copied to where the layout's text goes, a ruby run's character by character. It moves no
    /// cursor and keeps no record of its own.</summary>
    private void RenderHistoryGroupInPlace(GfxState gfx, AdvTextLayoutPresentationBinding binding,
                                           AdvTextHistoryRenderBatch batch, AdvLiveTextRun run)
    {
        var rubyGlyphs = new List<(int First, int Count)>();
        PrepareRetainedTextRun(
            gfx, binding, run, out RetainedAdvTextLayoutPresentation presentation, out AdvRetainedTextRunResult result,
            batch.Presented == null ? batch.RecordedLineBreaks : null, batch.Presented == null ? batch.Ruby : null,
            history: true, historyRubyGlyphs: rubyGlyphs,
            historyRuns: batch.Presented != null ? null
                : batch.Records.Where(record => record.GlyphCount > 0)
                       .ToDictionary(record => record.FirstGlyph, record => record.GlyphCount));
        if ((batch.Flags & 4) == 0)
            foreach (AdvTextRecordObject record in HistoryObjects(batch, binding, presentation, result, rubyGlyphs,
                                                                  static _ => null))
            {
                if (record.GlyphCount == 0) continue;   // a line break's rectangle is empty
                int first = result.FirstGlyphIndex + record.FirstGlyph;
                AdvRetainedGlyphRecord left = presentation.Glyphs[first].Record;
                AdvRetainedGlyphRecord right = presentation.Glyphs[first + record.GlyphCount - 1].Record;
                CopyCell(batch.LayoutSlot, binding.SourceSurfaceSlot, left.Left, left.Top, right.Right - left.Left,
                         right.Bottom - left.Top, batch.Layout.OriginX, batch.Layout.OriginY);
            }
        _timeline?.Event("history-render", new()
        {
            ["layout"] = batch.LayoutSlot, ["record"] = batch.FirstRecordIndex, ["flags"] = batch.Flags,
            ["glyphs"] = result.GlyphCount, ["presentation"] = "copied-cells",
        });
    }

    // ---- the wait indicator (0x43ac00) ----

    // Where the indicator stands, and its pictures; null for a layout op 0x73 gave none.
    private (AdvWaitIndicatorConfig Pictures, int X, int Y)? CopiedIndicatorPlace(int layoutSlot)
    {
        if (!_scene.WaitIndicators.TryGetValue(layoutSlot, out AdvWaitIndicatorConfig pictures)) return null;
        // The build has no op 0x1b1, so the place is always measured from the layout's corner.
        AdvTextLayoutSnapshot layout = History.GetLayoutObjectSnapshot(layoutSlot);
        return (pictures, layout.OriginX + pictures.X, layout.OriginY + pictures.Y);
    }

    /// <summary>Op 0x72 (0x4158e0), and again after each callback of its wait, since a callback returns to the op: what
    /// the indicator will cover is kept, and one that does not turn yet starts from its first picture, which is due a
    /// period from now. Under fast-forward the op leaves it alone.</summary>
    private void BeginCopiedIndicator()
    {
        if (_skip.FastForwardActive || CopiedIndicatorPlace(_scene.ActiveWaitLayout) is not { } place) return;
        (int width, int height) = (place.Pictures.CellWidth, place.Pictures.CellHeight);
        _graphics.CopyPictureRect(new PictureCopy(Graphics.ScreenSurface, IndicatorSurface, place.X, place.Y, width,
                                                  height, 0, 0, width, height, Opaque: true));
        StartCopiedIndicator();
    }

    // The part op 0x1ce shares: the indicator turns from its first picture, unless it turns already.
    private void StartCopiedIndicator()
    {
        if (_scene.CopiedIndicator != null || CopiedIndicatorPlace(_scene.ActiveWaitLayout) is not { } place) return;
        _scene.CopiedIndicator = new CopiedIndicatorState(_scene.ActiveWaitLayout);
        _scene.CopiedIndicator.Timer.Arm(_clock.NowMs, (int)Math.Clamp(place.Pictures.FramePeriodMs, 0, int.MaxValue));
    }

    // One picture for each poll that finds one due, however late it is (the main tick, 0x409db0).
    private void TurnCopiedIndicator()
    {
        if (_scene.CopiedIndicator is not { } turning || _scene.AdvPagePresentationSuspended
            || CopiedIndicatorPlace(turning.LayoutSlot) is not { } place || turning.Timer.Poll(_clock.NowMs) < 0)
            return;
        AdvWaitIndicatorConfig pictures = place.Pictures;
        (int width, int height) = (pictures.CellWidth, pictures.CellHeight);
        _graphics.CopyPictureRect(IndicatorGround(turning.LayoutSlot, place.X, place.Y, width, height) with
        {
            Destination = IndicatorSurface, DestinationX = width, DestinationY = 0,
        });
        _graphics.CopyPictureRect(new PictureCopy(pictures.SurfaceSlot, IndicatorSurface,
                                                  pictures.SourceX + turning.Frame * width, pictures.SourceY, width,
                                                  height, width, 0, width, height, Opaque: false));
        _graphics.CopyPictureRect(new PictureCopy(IndicatorSurface, Graphics.ScreenSurface, width, 0, width, height,
                                                  place.X, place.Y, width, height, Opaque: true));
        turning.Frame = (turning.Frame + 1) % Math.Max(1, pictures.TerminalFrame);
    }

    // The indicator stops (adv_wait_indicator_stop, 0x4048e0): what it covered comes back.
    private void EndCopiedIndicator()
    {
        if (_scene.CopiedIndicator is not { } turning) return;
        _scene.CopiedIndicator = null;
        if (CopiedIndicatorPlace(turning.LayoutSlot) is not { } place) return;
        (int width, int height) = (place.Pictures.CellWidth, place.Pictures.CellHeight);
        _graphics.CopyPictureRect(IndicatorGround(turning.LayoutSlot, place.X, place.Y, width, height));
    }

    // What the indicator stands on, as a copy back to its place on the screen: what op 0x72 kept of the screen, or, in the
    // third text version (0x43e330), the layout's background.
    private PictureCopy IndicatorGround(int layoutSlot, int x, int y, int width, int height)
        => _restoresBackground
            ? new PictureCopy(History.GetLayoutSurfaces(layoutSlot).Background, Graphics.ScreenSurface, x, y, width, height,
                              x, y, width, height, Opaque: true)
            : new PictureCopy(IndicatorSurface, Graphics.ScreenSurface, 0, 0, width, height, x, y, width, height,
                              Opaque: true);

    /// <summary>A hover's or a bound action's callback of the text wait is about to run (adv_input_service_poll, 3.37C's 0x408f70): in a build that
    /// copies the indicator to the screen it comes off first, or the callback would draw round it and copy it about.
    /// <see cref="RestoreWaitIndicator"/> starts it again. Under the catalog's <c>set:ControlDisibleCursor</c> it stays and
    /// turns on, and the op a callback returns to finds it going.</summary>
    public void StopWaitIndicatorForCallback()
    {
        if (!_copiesGlyphCells || _keepsIndicatorForCallbacks) return;
        EndCopiedIndicator();
        _scene.WaitIndicatorEnabled = false;
    }

    /// <summary>A callback of the text view is about to run. adv_text_view_service_tick (3.32A's 0x409360) takes the
    /// indicator off for it whatever the catalog says, and the callback's ret goes back to a run-state that has it on. The
    /// returned action does that, and draws nothing.</summary>
    public Action StopWaitIndicatorForViewCallback()
    {
        if (!_copiesGlyphCells) return static () => { };
        (bool enabled, CopiedIndicatorState? turning) = (_scene.WaitIndicatorEnabled, _scene.CopiedIndicator);
        EndCopiedIndicator();
        _scene.WaitIndicatorEnabled = false;
        return () => (_scene.WaitIndicatorEnabled, _scene.CopiedIndicator) = (enabled, turning);
    }
}
