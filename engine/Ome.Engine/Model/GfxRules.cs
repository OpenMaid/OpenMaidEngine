namespace Ome.Engine.Model;

/// <summary>
/// The graphics rules an engine build gives the graphics natives (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3). The builds that differ are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>.
/// </summary>
/// <param name="UnboundObjectReadsAbsent">Whether op 0x215's object query reads an object that no draw-texture has
/// bound as absent (-1) instead of its source slot. 4.33G's worker <c>0x486120</c> tests bit 0 of the record first;
/// 4.24J's returns the slot (docs/engine-re.md, "SYS4433 reads a draw-unbound object as absent";
/// <see cref="GfxState.QuerySlot"/>).</param>
/// <param name="SpriteAlphaTest">Whether an object's draw keeps the alpha test D3DX's sprite turns on at
/// <c>Begin(D3DXSPRITE_ALPHABLEND)</c>, so a texel whose alpha is 0 is not written. Only a copy (colour mode 2 into a
/// kind-1 render target, <see cref="BlendKind.Copy"/>) shows it; the other blends leave the target as it is for such a
/// texel (docs/engine-re.md, "Object blend modes").</param>
/// <param name="GuardsFrameSurface">Whether start-up guards slot 38, the frame's surface, from the release worker as well
/// as the composite surfaces 36 and 37. 4.24J's start-up sets only those two guards; 4.24N's, 4.33G's and 4.38D's set
/// the third too, whether or not they create the surface (docs/engine-re.md, "Engine-owned surfaces").</param>
/// <param name="CameraHandsEffectsTheView">Whether op 0x32c hands the display's 3D effects the projection, the new view
/// and the world at once, as AGE 4.43B's camera (0x48a050) does whenever the display exists; older builds' hand them
/// only at the next device setup. Only the snow projects with the transforms it was handed (docs/engine-re.md, "Arterial
/// against 魔導巧殻, triaged").</param>
/// <param name="PolygonTriangleLists">Whether bit 1 of op 0x320's flags makes a polygon a triangle list, its vertices
/// taken three at a time, when bit 0 (a fan) is clear. AGE 4.48I's gfx_render_polygon (<c>0x49ffe0</c>) draws
/// D3DPT_TRIANGLELIST for it; older builds draw a strip whatever bit 1 is (docs/engine-re.md, "神のラプソディ against
/// 珊海王の円環, triaged").</param>
/// <param name="DirectXToolKitEffects">Whether the 3D scene's meshes, lights and leaves are DirectX Tool Kit's, as AGE
/// 4.82J's are: op 0x329 loads a <c>.CMO</c> model with its DDS textures through <c>Model::CreateFromCMO</c>, ops 0x32e
/// and 0x32f address three directional lights (an index past them traced and ignored, a direction kept as given), op
/// 0x32d no longer reaches the leaves (their ambient light stays white), and a leaf is drawn as a BasicEffect draws its
/// model, op 0x33f's colour its diffuse colour and the fade its alpha (docs/engine-re.md, "4.82J's CMO meshes and
/// leaves"). Older builds load a Direct3D <c>.X</c> mesh and light it with Direct3D 9's fixed function.</param>
/// <param name="PlainLeafStep">Whether a leaf's step only moves and turns it, as AGE 4.82J's
/// <c>leaf_particle_step@0x49d050</c> does: it draws the drift's two jitters and keeps neither, and a fallen leaf stays
/// at its respawn's random height, where 4.72's step jitters the drift and puts the leaf at the top.</param>
/// <param name="Direct3D11PixelCentres">Whether the 3D effects (the rain, the snow and the leaves) land at Direct3D
/// 11's pixel centres, half a pixel in from a pixel's corner, as AGE 4.82J's do: their shaders project with the
/// display's transforms alone and the viewport maps the result, with no half-pixel shift. These are the renderers' own
/// centres, so the lowering adds nothing. Direct3D 9 puts a pixel's centre on its corner, and older builds draw the
/// effects there, so the lowering adds half a pixel. The 2D polygons and the sprites need no rule: 4.82J draws a
/// polygon's vertex where the script puts it and the D3D9 builds half a pixel up and left, which lands each on the
/// same pixels (docs/engine-re.md, "4.82J's CMO meshes and leaves"). The DirectX Tool Kit draws only through
/// Direct3D 11, so a build with <paramref name="DirectXToolKitEffects"/> has this too.</param>
/// <param name="D2DBrushSlots">How many brush slots the graphics manager has (<c>gfx+0x7d0</c>): AGE 4.82J's 10, 4.85Q's
/// 100. The Direct2D ops index them unchecked, so one past them halts the port (docs/engine-re.md, "4.82J's Direct2D
/// drawing" and "天冥のコンキスタ against 天結いラビリンスマイスター, triaged").</param>
/// <param name="D2DTextFormatSlots">How many text-format slots it has: 4.82J's 10 (<c>gfx+0x7f8</c>), 4.85Q's 100
/// (<c>gfx+0x960</c>).</param>
/// <param name="D2DTextLayoutSlots">How many text-layout slots it has: 4.82J's 100 (<c>gfx+0x820</c>), 4.85Q's 1000
/// (<c>gfx+0xaf0</c>).</param>
/// <param name="SceneResetReleasesLive2DSlots">Whether op 0x9's scene reset releases the ten Live2D slots after the
/// 1000 surfaces, under the same <c>(CreateObject &amp; 2) &amp;&amp; (AutoFreeTex &amp; 1)</c> gate, as AGE 4.85Q's
/// <c>op_0x9_reset_scene_and_reload_root@0x459fc0</c> does (<c>gfx_live2d_slot_release@0x4de470</c> for slots 0 to
/// 9); 4.60B's (<c>0x428a60</c>) releases only the surfaces, and its models stay loaded (docs/engine-re.md,
/// "天冥のコンキスタ against 天結いラビリンスマイスター, triaged").</param>
/// <param name="Live2DCubism3">Whether the Live2D ops run AGE 4.85Q's Cubism 3 wrapper: op 0x341 reads a <c>.MOC3</c>,
/// op 0x34e a motion3 JSON and op 0x345 a <c>.PNG</c>; the slots keep the 4.85Q wrapper's state; a record draws through
/// its projection (the canvas fills the screen, y up, from the record matrix's scales and translation); ops 0x348 and
/// 0x34c change nothing; a failed op 0x345 is logged and the script goes on; op 0x352 sets the fades in seconds for the
/// motions the slot holds too; and op 0x34f sets the model colour. A file of the other format fails the load
/// (docs/engine-re.md, "4.85Q's Live2D"; docs/superpowers/specs/2026-12-01-cubism3-design.md §3.1). Older builds run
/// 4.60B's Cubism 2 wrapper.</param>
/// <param name="Pictures">How the build's scripts draw where surface 0 is the screen, as in the SYS3 builds, which have
/// no retained objects; null for the later builds, which draw a frame from them (<see
/// cref="PictureSurfaceRules"/>).</param>
/// <param name="BitmapPictures">Whether a BMP under a picture's name is a picture without the launch option for one
/// (<see cref="Sys4.AssetLaunchOptions.AllowBmpAsAgf"/>). AGE 0.87D's picture load (0x412c20) looks for the
/// BMP's tag before the AGF's, and めいどいんばに～ has one such file, <c>INOKI.AGF</c>.</param>
/// <param name="DecimalGlyphsEraseCapacity">Whether op 0x23b erases the objects its digits may take, operand 6 of them,
/// before it draws. AGE 4.14A's handler (<c>0x4225d0</c>) erases nothing, so a number that takes fewer digits than the
/// one before leaves the last ones standing; every later build's erases them (docs/engine-re.md, "戦女神ZERO against
/// 蒼海の皇女たち, triaged").</param>
public sealed record GfxRules(bool UnboundObjectReadsAbsent, bool SpriteAlphaTest = true, bool GuardsFrameSurface = false,
                              bool CameraHandsEffectsTheView = false, bool PolygonTriangleLists = false,
                              bool DirectXToolKitEffects = false, bool PlainLeafStep = false,
                              bool Direct3D11PixelCentres = false, int D2DBrushSlots = 10, int D2DTextFormatSlots = 10,
                              int D2DTextLayoutSlots = 100, bool SceneResetReleasesLive2DSlots = false,
                              bool Live2DCubism3 = false, PictureSurfaceRules? Pictures = null,
                              bool BitmapPictures = false, bool DecimalGlyphsEraseCapacity = true);
