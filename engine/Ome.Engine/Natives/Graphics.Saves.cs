using Ome.Engine.Model;
using Ome.Engine.Persistence;

namespace Ome.Engine.Natives;

/// <summary>The graphics records of a numbered save (spec §5.1, rule 6): the surface records, the retained objects and
/// the range transform. The save native decides when they are written and read.</summary>
public sealed partial class Graphics
{
    /// <summary>The graphics records, encoded in the profile's record size. Presented text's glyphs are saved as the
    /// source text's (<paramref name="sourceText"/>, localization spec §8).</summary>
    public NativeNumberedSaveState WriteSaveRecords(NativeNumberedSaveState state, int recordSize,
                                                    IReadOnlyList<AdvTextSourceObjects> sourceText)
    {
        if (ScreenIsSurface) return state with { ResourceRecords = State.CapturePictureRecords(), GraphicsRecordSize = 0 };
        var gfx = NativeGfxPersistenceCodec.Capture(State, recordSize, sourceText, state.Text);
        return state with
        {
            SurfaceRecords = gfx.SurfaceRecords,
            GfxObjects = gfx.Objects,
            RangeTransformFirst = gfx.RangeFirst,
            RangeTransformCount = gfx.RangeCount,
            RangeTransformRecord = gfx.RangeRecord,
            GraphicsRecordSize = recordSize,
        };
    }

    /// <summary>
    /// A numbered load's graphics records, decoded beforehand so a damaged record fails the load before anything
    /// changes. save_data_deserialize_and_begin_restore: with <paramref name="releaseAllSurfaces"/> ((CreateObject &amp;
    /// 2) &amp;&amp; (AutoFreeTex &amp; 2)) the release worker runs over every slot first (docs/engine-re.md,
    /// "AutoFreeTex"). The restore loop reopens each flagged record through gfx_surface_load_asset, which also rewrites
    /// that slot's live record; the rest of the live and snapshot tables are not replaced by the load. After the
    /// release AGE 4.38D clears its polygon map with <paramref name="clearPolygons"/> (CreateObject &amp; 2): a save
    /// holds no polygon, so a load leaves none. AGE 4.60B also clears its Live2D map and releases the ten Live2D slots
    /// there (save_data_deserialize_and_begin_restore@0x410160, at 0x41023b to 0x410260), which a save holds none of
    /// either; in older builds both are empty. AGE 4.82J's clear (retained_gfx_objects_clear@0x4c4200, from 0x4354a5)
    /// empties its drawing map with them; the brush and text slots stay.
    /// <para>A build whose surfaces are pictures (AGE 3.37C's 0x40ba10) loads each flagged one as op 0xa does, and leaves
    /// every other surface as it is: its CALLBACK_LOAD puts the scene together from them.</para>
    /// </summary>
    public void ReadSaveRecords(GfxPersistenceSnapshot snapshot, bool releaseAllSurfaces, bool clearPolygons = false)
    {
        if (ScreenIsSurface)
        {
            foreach (GfxSurfacePersistenceState surface in snapshot.Surfaces
                         .Where(item => item.ReloadOnRestore && item.ResourceId >= 0))
                if (LoadPictureSurface(surface.Slot, surface.ResourceId) is { } refused)
                    _print($"load: surface {surface.Slot} not restored: {refused.Text(AgeBoxText.JapaneseText)} "
                           + "(AGE writes it to its trace and goes on)");
            return;
        }
        if (releaseAllSurfaces) ReleaseSurfaceRange(0, 1000);
        if (clearPolygons)
        {
            State.ClearPolygons();
            State.ClearLive2DModels();
            State.ReleaseLive2DSlots();
            State.ClearDrawings();
        }
        var restoredSurfaces = State.CapturePersistenceSnapshot().Surfaces
            .ToDictionary(item => item.Slot);
        foreach (GfxSurfacePersistenceState surface in snapshot.Surfaces
                     .Where(item => item.ReloadOnRestore && item.ResourceId >= 0))
            restoredSurfaces[surface.Slot] = surface;
        State.RestorePersistenceSnapshot(snapshot with
        {
            Surfaces = restoredSurfaces.Values.OrderBy(item => item.Slot).ToArray(),
        });
        foreach (GfxSurfacePersistenceState surface in snapshot.Surfaces
                     .Where(item => item.ReloadOnRestore && item.ResourceId >= 0))
            ReloadSurface(surface.Slot, surface.ResourceId, surface.ColorKey);
    }
}
