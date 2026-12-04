# 魔導巧殻's models — design

**Status: written 2026-12-03 under the task "Draw 魔導巧殻's 3D models in the port", reviewed by an agent the same day,
and revised for its findings (§8); built the same day on `feature/koukaku-models`, its §9. Accepted by the user on
2026-12-03 as built, once FIELD's frame cost and the polygons' share of the depth buffer were written down (§10).**
Draws AGE 4.43B's models: the `.X` meshes that ops `0x330` to `0x33e` put at an object's handle. Before it the port kept
them as state and drew none (`docs/engine-re.md`, "The models"); what it leaves out is in `docs/backlog.md`, "The
models' one-shots (AGE 4.43B)". Everything in §2 was read in `/koukaku/4.43B/range_00400000.bin` or measured on native
AGE with Frida the same day, as each fact says. Each function named carries its reading in the Ghidra image.

## 1. Purpose

魔導巧殻 draws battle effects as animated 3D models. Each effect is an `.X` file (`EF001.X` to `EF010.X`), loaded into a
mesh slot and made a model at an object's handle. The frame walk then draws it with its own animation. The port draws
none of them. The title's leaves design (`2026-11-20-title-leaves-design.md`) lowered a static mesh into polygon items,
but the models need three things the leaves did not:

- **A hierarchy that moves.** The files hold up to 30 frames with keyframed animations, which D3DX plays.
- **Depth.** Native draws the models with the depth test and depth writes on. Their blend is additive, so which face
  lands first decides what is added: a face behind another adds nothing when the nearer one came first.
- **Perspective-correct textures.** Four files are textured. A polygon item maps its texture affinely.

## 2. What native does

### 2.1 The scripts

The model ops run in FIELD, REIGN, MARCH, ARMAMENT, ALLMAP, EXECSKILL, EXECRUSE and DEBUG. Every model site follows the
same pattern. It picks an entry of the animation table ANINIT and goes on only when the entry's kind
(`G[0xa43b3e]`) is 3, a model. FIELD's site at `0xb869` (entry 2) is typical:

| At | Op | Values |
|---|---|---|
| `0xb88a` | `0x329`, load a mesh | ANINIT's resource (`G[0xa43756]`) into slot `0x8f` |
| `0xb88f` | `0x330`, make the model | handle 25000 + 25·row + column, slot `0x8f` |
| `0xb89b` | `0x332`, the colour | ANINIT's blend (`G[0xa43f26]`), alpha `0xff`, RGB `0xffffff` |
| `0xb8a4` | `0x33b`, the pivot | 0, 0, 0 |
| `0xb8c9` | `0x335`, the scale | ANINIT's (`G[0xa45a7e]`), when it has one |

FIELD's other sites (`0xbd43`, `0xc1b0`, `0xc4a4`) make a model for each unit or cell an effect touches, at handles
from 30000 up. A loop that loads the same slot again for each cell makes every model of the area draw the last load.

- **Kind 3 entries.** ANINIT's ids 11 to 20 are kind 3: `EF001.X` to `EF010.X`, all with blend 1 (additive).
- **Every `set-model-color` site** in the eight scripts passes alpha `0xff` and RGB `0xffffff`, with blend 1 or
  ANINIT's.
- **DEBUG.BIN's システム test** makes 25 models of `EF999.X` in a 5 × 5 grid, with blend 1. It uses FIELD's camera,
  and FIELD's projection is op `0x33d`'s 45°, 1 and 2000.

**Polygons beside them.** Every polygon the scripts make has z 0 (`GF[0x158c1]` is only ever 0).

- **In FIELD**, every polygon's handle (35000 and up) is above every model's (25000 to 30250), so the polygons draw
  after the models.
- **Elsewhere**, ARMAMENT makes a polygon at 38000 before a model at 38200, and MARCH one at 800 before a model at
  900. ALLMAP and EXECRUSE put a model and a polygon at 90000.

### 2.2 The files

All eleven are text `.X` (`xof 0303txt 0032`). None is skinned, none has vertex colours, and all have `MeshNormals`.
Every material's diffuse alpha is 1.

| Files | Frames, meshes | Textures | Animation keys |
|---|---|---|---|
| `EF001`–`EF004` | 1–6, 1–4 | `TextureFilename` `EF00n.BMP` (`EF001.X` names `EF004.BMP`, and `EF004.X` names `EF001.BMP` twice) | scale (1), rotation (0), translation (2); `AnimTicksPerSecond` 4800 |
| `EF005`–`EF007`, `EF009`, `EF010` | 8–30, 2–15 | none | matrix (4), a key every 160 ticks; no `AnimTicksPerSecond` |
| `EF008`, `EF999` | 1, 1 | none | scale, rotation, translation; 4800 |

`EF999.X` is one frame, `Torus01`, with three materials, all opaque:

- **Grey**: 0.588.
- **Orange**: (0.784, 0.439, 0.271).
- **Brown**: (0.424, 0.2, 0.157).

All three have specular 0.9 at power 0.1 and no emissive. Its animation set, `default`, turns the torus by 60° about z
over 2560 ticks, and scales it from (1.5, 1.5, 0.75) to 1.8 over the first 640.

### 2.3 The mesh slot

Op `0x329` (`gfx_mesh_slot_load@0x490960`) loads the file with `D3DXLoadMeshHierarchyFromXInMemory`
(`mesh_slot_load_hierarchy_from_x@0x475fe0`). 4.38D uses `D3DXLoadMeshFromXInMemory` instead. The slot object keeps the
frame root (`[0]`) and an `ID3DXAnimationController` (`[1]`). D3DX is linked statically.

The allocator's `CreateMeshContainer` (`mesh_alloc_create_mesh_container@0x4760f0`):

- **The mesh.** It keeps the mesh as D3DX loaded it, and runs `D3DXComputeNormals` on a mesh without normals. A probe
  file measured its normals: each vertex's is the sum of its faces' unnormalized cross products (v1 − v0) × (v2 − v0),
  normalized, so a face counts by its area.
- **The tree.** D3DX's frames are the file's nesting, children in file order (the Frida dump of every file matches it).
  A file with one top-level frame has it as the root; a file with more gets an unnamed root over them, in file order.
  A top-level `Mesh` outside any frame gets an unnamed frame of its own among them (*probe*). An unnamed frame's name
  is the empty string.
- **Materials.** It copies each material and sets its ambient to its diffuse.
- **Textures.** It loads each material's texture file through `mesh_texture_load_agf@0x475540`, reading the file's
  `.BMP` name as `.AGF`. The four textures (`EF001.AGF` to `EF004.AGF`) are 24-bit AGFs, 32 × 32. Frida read each
  loaded texture's top level: every texel equals the AGF's plain decode. (The loader copies a palette and then the
  pixels to the same place, so a paletted AGF would load wrong; no 魔導巧殻 texture has a palette, and the port decodes
  one plainly, §4.) They load as
  `X8R8G8B8` (measured), so their alpha is 1.

D3DX attribute-sorts the loaded mesh, as Frida read its buffers for every file:

- the faces are grouped by material, in the file's order within one;
- each material's vertices are regrouped, so its faces index a range of their own;
- `DrawSubset(i)` draws material `i`'s faces in that order.

D3DX's frame layout:

| Offset | Field |
|---|---|
| `+0` | name |
| `+4` | `TransformationMatrix` |
| `+0x50` | mesh containers (next `+0x20`) |
| `+0x54` | next sibling |
| `+0x58` | first child |

AGE's derived frame adds the combined matrix at `+0x60`.

### 2.4 The walk and the draw

**The frame walk** (`gfx_render_frame@0x4a1c80`) runs for op `0x20c` and for the frames the engine draws itself. It
merges three maps by handle: the objects' (`+0x40c`), the polygons' (`+0x42c`) and the models' (`+0x43c`). At equal
handles the model comes first, then the polygon, then the object. `display_scene_effects_at_handle` runs before each.

A model draws when its flags `& 0x10001` are 1: it has a mesh slot, and no transition pre-pass has drawn it.

**Two walks draw no models.** Op `0x222`'s range present (`gfx_present_object_range@0x4a2060`) walks only the objects
and the polygons. So does the transition pre-pass (`FUN_0049e7a0`), which both walks call first. No transition surface
ever holds a model.

**A model's draw** (`gfx_model_draw_at_handle@0x49e0e0`) runs these steps:

1. **The slot.** A model whose slot is empty is skipped silently: nothing is traced, composed or advanced. The
   `DrawModel エラー：描画元メッシュモデルが作成されていません． Mesh=%d` trace is in `gfx_model_draw_mesh`, which the walk
   never reaches for an empty slot.
2. **The world.** `gfx_model_compose_world@0x48cf50` composes
   world = T(−pivot) · axis rotations (`+0x1fc`) · scale (`+0x50`) · rotation (`+0xd0`) · translation (`+0x150`) ·
   T(pivot). The port's `GfxModel.ComposeWorldMatrix` already does this. The manager's `+0xb5b4` takes the record's
   transform flag, and `+0xb5b8` the world.
3. **The clock.** `mesh_slot_advance_time@0x489e30` calls `AdvanceTime(delta / 1000)` on the slot's controller. The
   delta is `+0xd9e0` = `+0xb594` − `+0xb598`: this tick's `timeGetTime()` less the previous render's. Every walk in a
   tick uses the same delta.
   - **Every model's draw advances its slot**, so a slot that n models share runs n times as fast. FIELD's areas do
     that.
4. **The draw.** `gfx_model_draw_mesh@0x48ea20` (slot, blend, colour) sets these states:
   - **Blend.** `ALPHABLENDENABLE` on, then by mode:

     | Mode | State |
     |---|---|
     | 1 | `SRCALPHA`, `ONE` |
     | 3 | `BLENDOP_REVSUBTRACT`, `SRCALPHA`, `ONE` |
     | 2 | `ONE`, `ZERO` when the render target is a kind-1 surface, else left as it was. In a frame walk that is `ONE`, `ZERO` from the last draw's reset. |
     | Any other | `SRCALPHA`, `INVSRCALPHA` |

     Afterwards it sets `BLENDOP_ADD`, `ONE`, `ZERO`.
   - **Colour.** `mesh_set_draw_colors` sets mul = the colour's channels over 255 (alpha included) and add 0. At each
     `SetMaterial`, `mesh_material_apply_draw_colors@0x475290` makes every material colour (diffuse, ambient, specular,
     emissive) add + mul × colour, channel by channel.
   - **World.** Identity; times the manager's global matrices when `+0xa5b8` is set; times `+0xb5b8` when `+0xb5b4` is
     set. Only the transform stack's push and pop set `+0xa5b8`, and it is 0 at every draw.
   - **The frames.** `mesh_frames_draw@0x476030` (world) first runs `mesh_frames_update_combined@0x475930`: each frame's
     combined matrix is its `TransformationMatrix` times its parent's combined, the root's parent being the world.
     Then `mesh_frames_draw_containers@0x475f40` draws a frame's containers, then recurses into its next sibling
     (`+0x54`), then into its first child (`+0x58`). So a chain of siblings f1, f2, f3 draws f1's, f2's and f3's
     containers first, then f3's children, then f2's, then f1's: a parent before its children, and a later sibling's
     subtree before an earlier one's. The disassembly of both walks settles which link is which: the combined pass
     recurses into `+0x54` with the same parent matrix and loops on `+0x58` with this frame's combined as the parent.
   - **A frame's containers.** The container loop walks the list but passes the list's head each time, so a frame with
     n meshes draws its first mesh n times and never the others. No koukaku file has a frame with two meshes; the port
     keeps the rule for a mod's file.
   - **Each container.** `mesh_container_draw@0x4759c0` sets sampler 0 to `LINEAR`, `LINEAR`, mip `NONE`, and the world
     to the frame's combined matrix. For each material in order it calls `SetMaterial` (coloured as above),
     `SetTexture(0, its texture or null)` and `DrawSubset(i)`.

### 2.5 The device at the draw (Frida, DEBUG.BIN, 2026-12-03)

| State | Value |
|---|---|
| Depth | `ZENABLE` 1, `ZWRITEENABLE` 1, `ZFUNC` `LESSEQUAL`; a **D16** depth surface |
| Culling | `CCW` (4.43B has no op `0x340`) |
| Lighting | `LIGHTING` 1; `AMBIENT` op `0x32d`'s (`0xffffffff`); `COLORVERTEX` 1 with `DIFFUSEMATERIALSOURCE` `COLOR1`, the ambient and emissive sources the material; `SPECULARENABLE` 0; `NORMALIZENORMALS` 0; Gouraud. The files have no vertex colours, so every colour comes from the material. |
| Lights | light 0 off (DEBUG and FIELD turn it off); lights 1 to 3 never set |
| Stage 0 | whatever the last draw left (below); `MODULATE` (`TEXTURE`, `CURRENT`) and `SELECTARG1` (`TEXTURE`) in DEBUG |
| Sampler 0 | `WRAP`, `LINEAR`, `LINEAR`, mip `NONE` |
| Other | no fog, no alpha test, no dither, no multisampling, no shaders; target `X8R8G8B8` 1280 × 720; viewport 0, 0, 1280, 720, depth 0 to 1 |
| Transforms | view: op `0x32c`'s `LookAtLH`; projection: `PerspectiveFovLH`(fov · 0.01745329238, 1280 / 720, near, far) from `+0xd9e4` to `+0xd9ec` |

**The texture stage is inherited.** The model draw sets no texture-stage state. A polygon's draw sets stage 0 and never
restores it (`gfx_draw_polygon_primitive@0x48e6b0`):

- **One texture.** `MODULATE` (`TEXTURE`, `DIFFUSE`) for colour and for alpha.
- **Two textures.** Stage 0 `SELECTARG1` (`TEXTURE`); stage 1 `BLENDTEXTUREALPHA` (`TEXTURE`, `CURRENT`); stage 2
  `MODULATE` (`CURRENT`, `DIFFUSE`).

A Frida probe set each of those states at the model draw, pinned DEBUG's tori at 0.2 s and shot each:

- **The three states gave identical pixels.** A control state, `SELECTARG1` of the complemented diffuse, changed 30,184
  pixels, so the probe's states did reach the device.
- **An untextured model ignores the stage.** On this machine, with a null texture, every state gives the vertex colour
  and its alpha.
- **The alpha of op `0x332` is not visible either.** A torus drawn with colour `0x80ffffff` and one with `0xff808080`
  give the same pixels under the additive blend: the vertex alpha scales the colour once.
- **A textured model in 魔導巧殻 draws the same under every state.** Its texel alpha is 1, its material alpha 1, and op
  `0x332`'s alpha `0xff`. So colour = texel × vertex colour and alpha = 1 under all of them.

**Depth across the frame.** Each kind of item treats depth differently:

- **Sprites (objects)** draw through `ID3DXSprite`, which neither tests nor writes depth.
- **Polygons** draw with the walk's state: they test and write depth (`docs/engine-re.md`, "Polygon objects: winding,
  depth, …").
- **The clear.** The depth buffer is cleared to 1 with the colour before each frame render when op `0x252`'s bit 0 is
  set. 魔導巧殻's SYSTEM4 sets it (3, at `0x10`), so each frame's models test only against that frame's earlier models
  and polygons.

A polygon at z 0 writes 0 and hides every later model behind it, while a model never hides a polygon at z 0.

### 2.6 The animation (D3DX, measured)

A Frida script loaded each file through `mesh_slot_load_hierarchy_from_x` on the game thread. It dumped the stored keys
(`GetScaleKeys`, `GetRotationKeys`, `GetTranslationKeys`) and the set's `GetSRT` on a grid of 1/120 s over 1.25
periods. It also dumped each frame's `TransformationMatrix` after `SetTrackPosition` and `AdvanceTime(0)` on the same
grid. Small probe files settled what the eleven files cannot show (marked *probe* below).

- **Track 0** plays one set at speed 1, weight 1, `D3DXPLAY_LOOP`. Its local time is fmod(position, period).
  - **Which set.** Each file has one. With two, D3DX lists them in reverse, and track 0 plays the file's last (*probe*).
  - **The period** is the set's largest key time, over every channel, over its ticks per second, as a float (`EF999`:
    2560 / 4800 = 0.53333336 s).
  - **A file without `AnimTicksPerSecond`** plays at 4800.
- **The key reader** is `d3dx_xfile_read_animation_key@0x4b0d03`. It stores scale and translation keys as read.
  - **A rotation key** is stored as the file's `(w, x, y, z)` in D3DX's `(x, y, z, w)`, unchanged. `GetSRT` returns
    its conjugate.
  - **A matrix key** is decomposed as `XMMatrixDecompose` does it:
    1. The scales are the rows' lengths, with the axes sorted by scale (a ≥ b ≥ c).
    2. A row whose scale is below ε (1e-4, `0x625c30`) is replaced, then normalized: row a by basis vector a; row b by
       rowA × the basis vector of rowA's smallest component; row c by rowA × rowB.
    3. A negative determinant negates scale a and row a.
    4. The rotation is `D3DXQuaternionRotationMatrix` of the rows, stored conjugated, so `GetSRT` gives the matrix's
       own rotation.
    5. The translation is the last row.
  - **The hemisphere pass.** After each matrix key list, a quaternion whose dot with the one before is negative is
    negated.
  - **Precision.** This reproduces every stored key of the eleven files to 1e-7. The degenerate branch matters:
    `EF009` has 141 keys with near-zero scales, which become turns of up to 180°.
- **The pose.** Scale and translation interpolate linearly between keys, and the rotation by nlerp. A time before a
  channel's first key takes the first, and one after its last takes the last (*probe*: scale keys at 0.2 s and 0.6 s
  hold 1 before and the last after).
  - **Nlerp, not slerp.** Nlerp matches `GetSRT` everywhere to 1.1e-6, while slerp misses by up to 0.066.
  - **No shortest-path flip** (*probe*): from the identity to a 270° turn written in the far hemisphere, the midpoint is
    135°, where a flip would give 45°.
- **A frame's matrix** while its animation plays is Scaling · Rotation · Translation (row vectors). This matches the
  posed matrices to a relative 2.3e-7.
  - **Frames with no animation** keep their `FrameTransformMatrix`.
  - **A channel an animation lacks** is the identity: scale 1, no turn, no move. The frame's `FrameTransformMatrix` is
    dropped whole (*probe*: a frame of scale 2 at (5, 6, 7) with only rotation keys turns about the origin at scale 1).
    Every animation in the eleven files has all three key types.
  - **Two frames of one name**: the animation drives the later one in the file (*probe*).

## 3. The design

The sections follow the layers, in the engine layering spec's order.

### 3.1 The `.X` reader (`Ome.Engine/Sys4/XMeshDecoder.cs`, a new `XModel`)

The reader keeps its collapsed mesh for the effects (the leaves and the rain draw it), and also returns the file as a
hierarchy, `XModel`:

- **Frames.** A name, the `FrameTransformMatrix`, children in file order, and the meshes in each.
- **A mesh**, in its frame's space:
  - positions, and each triangle's corners with a normal and a texture coordinate;
  - each triangle's material, with faces of more than three corners fanned;
  - triangles grouped by material in the file's order within one, as D3DX's attribute sort leaves them (§2.3).
- **Materials.** Diffuse, power, specular, emissive, ambient = diffuse (as `CreateMeshContainer` sets it), and the
  `TextureFilename`, if any.
- **The animation set.** The file's last `AnimationSet` (§2.6). For each `Animation`, the frame it names and its keys, stored as
  D3DX stores them (§2.6): rotation keys raw, matrix keys decomposed with the hemisphere pass. The ticks per second come
  from `AnimTicksPerSecond`, 4800 when absent; the period is the largest key time over the ticks, as a float.

A file the reader refuses (binary or compressed) stays refused, as today. A mesh with no `MeshNormals` gets
`D3DXComputeNormals`' normals (§2.3). An animation that names no frame is ignored (§4).

### 3.2 The mesh slot and its clock (`Graphics.Scene3D.cs`)

- **Loading.** Op `0x329` keeps the `XModel` in the slot beside the collapsed mesh, with a load generation. It resolves
  each material's texture there: the name with `.AGF` for `.BMP`, through the resource index, decoded once. A texture
  that does not resolve leaves its material untextured, as native's null texture does (§2.5), and is reported once.
- **The clock.** Each slot has a clock in seconds, as a double, set to 0 when op `0x329` loads it, as D3DX's controller
  starts. It is the graphics native's engine state, not scene state, and it is not saved (native saves no mesh). Op
  `0x9`'s reset keeps it, as it keeps the slots.
- **The pose.** `Pose(seconds)` evaluates the set at fmod(seconds, period), as §2.6 says. A set with a period of 0
  holds its first keys.
- **Animated slots.** The graphics native tells `GfxState` which slots hold an animated model. §3.3 needs it for the
  continuous presentation.

### 3.3 The walk (`GfxState.Presentation.cs`, `GfxState.Models.cs`)

**The model entry.** `SnapshotVisibleObjects` merges the model map (`_scene.Models`) into the walk, where it merges AGE
4.60B's Live2D map: a model comes before a polygon or object of its handle. A made model emits a `RenderObject` with a
new optional `Mesh: MeshModelRenderState(Slot, World, Blend, Argb)`. Code that knows no models treats it as an object
that draws nothing, as it treats a Live2D record.

- **World** is `ComposeWorldMatrix(now)` when the transform flag is set, else identity.
- **The 4.43B model map and 4.60B's Live2D map** never both hold records in one build. If they did, the port would take
  the model first.

**Time-varying.** A model entry is time-varying while its slot is animated and the model time is not pinned (§3.6). The
same condition adds `ContinuousChannel` to the presentation reasons, so the engine draws every frame while a model
moves, as native renders every tick. `settle` reads `HasRunningFiniteAnimation`, which a looping model does not hold,
so a settle can end while one moves.

**The polygon's depth.** A polygon's snapshot entry gains its triangles' z, beside the geometry the renderers draw, so
the lowering can write depth (§3.4). The renderers never read it.

### 3.4 The lowering (`Graphics.MeshModels.cs`, a new `MeshRasterizer.cs`)

**Why a raster.** Each model is drawn into an image on the engine thread, and the frame carries the image as a texture
item.

- **What polygon items cannot give.** Polygon items, the leaves' way, give neither the depth test nor the
  perspective-correct texturing that native relies on (§2).
- **The renderers need no change.** Both already draw texture items with the alpha, additive and subtractive blends.
  4.82J's Direct2D drawings are drawn into images on the engine thread the same way.
- **The GPU renderer still draws the whole frame.** The image is engine data, as a drawing's is, and no renderer falls
  back to another.

**Which walks draw models.** The frame walk (`LowerObjects` for the backbuffer) does, and op `0x20c`'s publication into
a render target does. Op `0x222`'s range present and every screen transition's walk do not. `LowerPublishedRange` gains
a flag that only op `0x20c` sets.

**Captures.** Op `0x20c`'s publication into a surface draws its models into the surface's pixels. Its captured objects
then stop standing for those pixels whenever they hold a model, so a screen transition draws the surface's pixels
(`Graphics.SurfaceFrame`) rather than walking the objects without their models.

**The clock in a walk.** Every model entry a drawing walk reaches advances its slot's clock by the frame delta,
`GfxState.CurrentFrameTimeMs − PreviousFrameTimeMs`, which is native's `+0xd9e0`. An empty slot is skipped silently and
not advanced. With the model time pinned, the clock is set to the pin instead.

**The walk's depth buffer.** The graphics native keeps one D16 buffer the size of the walk's target. A walk clears it
to `0xffff` when it reaches its first model.

- **Polygons.** Every polygon the walk drew before a model writes its depth over its covered pixels first, as native's
  polygon draw does: each corner's z, clipped to 0 to 1 as its lowering clips it, whatever its alpha.
- **Objects, drawings and Live2D records** write none.

**For each model**, in the walk's order:

1. **The pose.** Pose the slot at its clock (§3.2).
2. **The frames.** Each frame's combined matrix is its pose matrix times its parent's combined, the root's parent being
   the model's world.
3. **The materials.** Each colour channel is multiplied by the model's colour over 255, alpha included.
4. **Each mesh**, frames in native's order (a frame's meshes, then its next sibling's walk, then its first child's),
   each mesh's triangles by material:
   - **The corners.** The position goes through combined · view · projection. The colour follows Direct3D 9's fixed
     function as §2.5 sets it: emissive + ambient × the ambient colour + diffuse × light diffuse × max(0, N · −direction)
     for each enabled directional light, clamped to 0..1, with the diffuse's alpha. N is the normal through the inverse
     transpose of combined, not renormalized. Point lights and spotlights are skipped and reported once, as the leaves
     do.
   - **Clipping** is against the near and far planes (0 ≤ z ≤ w), in clip space, before the divide.
   - **Culling** follows `GfxState.CullMode` (3, counter-clockwise, in 4.43B).
   - **Rasterizing** follows Direct3D 9's rules:
     - The screen position is (1 + x/w) · W/2, (1 − y/w) · H/2, snapped to 1/256 pixel.
     - A pixel is covered when its centre, at integer coordinates, is inside the triangle by the top-left rule.
     - Depth is z/w, interpolated linearly on screen and rounded to 16 bits. It is tested `LESSEQUAL` against the
       buffer and written when it passes.
     - Colour and texture coordinates are interpolated perspective-correctly.
   - **The fragment.** Textured: colour = texel × vertex colour, alpha = texel alpha × vertex alpha (§2.5 shows these
     equal native's in every 魔導巧殻 case). Untextured: the vertex colour and its alpha. Texels are sampled bilinearly
     and wrapped, from the texture's only level, with texel centres at half-integers.
   - **Into the model's image**, by its blend:

     | Mode | The image holds | The item's blend |
     |---|---|---|
     | 1, additive | Σ colour × alpha, clamped to 1; alpha 1 where drawn | additive |
     | 3, subtractive | Σ colour × alpha, clamped to 1; alpha 1 where drawn | subtractive |
     | 2, copy | the last passing fragment's colour; alpha 1 where drawn | alpha |
     | any other | the fragments composited over each other (premultiplied, then divided out) | alpha |

     A sum clamped once equals native's per-fragment clamped sums, because every term adds the same way (or subtracts,
     for mode 3).
5. **The item.** A texture item of the image, covering the bounding box of the model's drawn pixels at integer
   coordinates, so the renderers sample each texel at its centre. It is drawn at opacity 1 with the blend above. A model
   that draws no pixel emits nothing.

**Image identity.** A model's image is a new pixel array each time it is drawn. Its asset id is the models' own
(`MeshModelAssetId`), apart from the surfaces', the drawings' and the catalog's, and its dynamic key is its handle. So
the GPU renderer uploads a model's image again whenever it changes, and no item of another kind shares its key. A frame
description in the front end's hands keeps its own arrays, since none is reused.

**One image a model, not one a run.** The review proposed merging consecutive models into one image. A model's own box
keeps the images small (DEBUG's tori are about 80 × 60 pixels each, where the grid's box is over 1000 × 450). A merged
image would also be redrawn whole whenever any one model changes. `--perf-log` measures the cost (§5). If 25 items
prove slow, merging is the change to make.

### 3.5 The renderers

They need no change: both draw texture items with the alpha, additive and subtractive blends. The reference renderer
publishes a render target's pixels through `DrawItems`, so a model inside op `0x20c`'s publication is drawn there too.

### 3.6 Holding the animation still: the drive step `model-time`

Native's animation runs on `timeGetTime`, so no two runs draw the same frame. A new drive step, `model-time SECONDS|off`,
pins every mesh slot's time on both targets, as `rand-seed` pins op `0x60`:

- **Native.** The agent hooks `mesh_slot_advance_time` (the profile's `[native.models] advance`, 4.43B's `0x489e30`).
  Before it runs, the hook calls `SetTrackPosition(0, SECONDS)` on the slot's controller (vtable `+0x54`) and sets the
  delta to 0, so D3DX poses at that time. `off` removes the hook.
- **The port.** A control-channel command. While it is set, the lowering sets each slot's clock to SECONDS instead of
  advancing it, and no model entry is time-varying or continuous, so `settle` can finish.

A profile without the facts fails the step with a message that says so.

### 3.7 What stays out (the backlog keeps it)

- **The model one-shots**, ops `0x331`, `0x333`, `0x338` to `0x33a`, and ops `0x336` and `0x33c`: no 魔導巧殻 script
  runs them.
- **Op `0x242`'s write to `+0x1f8`** and **op `0x244`'s restart of a model's one-shots**: they read and restart only what
  those ops write. The backlog item keeps all of these, with this reason, for an OMS test script.
- **Skinned meshes** (`SkinWeights`): native draws them with indexed vertex blending, and no 魔導巧殻 file is skinned.
  The reader ignores a skinned mesh's weights and draws it unskinned, reporting it once.

## 4. Departures, and what it leaves out

- **D3DX's own work, not measured:**
  - **Files native refuses.** A probe file with an animation set and a second, named, top-level frame failed to load
    with `D3DERR_INVALIDCALL`, where the same file with that frame unnamed loaded; the rule was not found. The port
    loads such a file. An animation that names no frame is ignored; whether native refuses that file was not settled.
  - **Skinned meshes and vertex colours**, which no 魔導巧殻 file has (§3.7).
  - **A triangle that repeats a position.** D3DX gives its corners other normals than the port's split (`EF004.X` has
    two such triangles). It covers no pixel, so nothing drawn differs.
- **A paletted texture.** Native's loader would garble one (§2.3); the port decodes it as the picture loader does.
- **The inherited texture stage.** The port draws every model as if stage 0 were the default or a one-texture
  polygon's. A textured model whose texel, material or colour alpha is below 1 would differ on native after a polygon
  of two textures; 魔導巧殻 has none (§2.5).
- **Rasterizing precision.** A GPU's interpolation, its texture filter's weights (8 bits on most) and its 8-bit
  blending per draw differ from the port's single sum by a level or so where faces overlap. Native's D16 conversion of
  the interpolated depth is not measured: the port rounds z × 65535 to the nearest. Two faces at depths that round
  alike both pass `LESSEQUAL` on both, but a face whose depth differs by one step may pass on one and not the other.
  §5 bounds it.
- **Depth carried between frames.** Native keeps depth from frame to frame when op `0x252`'s bit 0 is clear; the port
  clears it in every walk that draws a model. 魔導巧殻 sets the bit before any model exists.
- **A polygon's own depth test.** A polygon at z above 0, after a model that covers it, is hidden there on native; the
  port draws it whole. Every polygon 魔導巧殻 makes has z 0, which always passes.
- **The window's scale.** Native draws the 3D scene into the canvas at 1280 × 720 and scales the canvas into a window of
  another size (the display's `+0x488`). The port draws the model's image at the canvas's size too. The checks compare
  at 1:1.

## 5. Checks

- **Tests**, with synthetic data, never a game file:
  - **the reader**: a small text `.X` with two frames; a child mesh with texture coordinates and a `TextureFilename`;
    an animation set with scale, rotation and translation keys, and one with matrix keys (one degenerate, one with a
    negative determinant, a pair across hemispheres); ticks absent and present;
  - **the pose**: lerp; nlerp of a raw key; a time past the period (wrap); before the first key and after the last;
  - **the clock**: one advance per model draw, so two models of one slot advance it twice; an empty slot not advanced;
    the pin;
  - **the rasterizer**: the top-left rule on a shared edge (each pixel once); the D16 test (a nearer face first hides a
    farther one, and a farther one first is covered); perspective-correct texture coordinates against the formula; a
    triangle clipped by the near plane; a counter-clockwise one culled;
  - **the fragment and the image** for each blend mode, and the null texture's alpha;
  - **depth with polygons**: a polygon at z 0 before a model hides it, and one after it does not;
  - **the walk**: a model before a polygon and an object of its handle; a model with an empty slot; no model in a
    range present, a transition's walk or a capture that stands for its pixels.
- **An offline check** of the reader and the pose against Frida's dumps of the eleven files: every stored key, and every
  posed frame matrix on the grid. It runs where the game is installed, as a test that skips without it.
- **The port**: `reference-diff` on a frame with models holds the GPU renderer to the reference renderer, and
  `--perf-log` gives the lowering's cost.
- **Against native**, with `model-time` pinned on both:
  - **DEBUG.BIN's システム test**: its 25 tori at 0.2 s and 0.45 s, pixel against pixel, every pixel within a few
    levels;
  - **EF001 to EF010** under FIELD's camera, through a test mod that changes the システム test to load each file
    (textured, matrix-keyed, a polygon before a model, overlapping models): the same;
  - **FIELD itself** with an effect on the map, if a route reaches one on both targets.

  The steps are committed as a scenario that runs on both targets.

## 6. Milestones

1. The reader's hierarchy and animation, the slot's texture and clock, and the pose (tests and the offline check).
2. The rasterizer and the image per blend (tests).
3. The walk, the depth buffer with the polygons, and the lowering (tests; DEBUG.BIN on the port; `reference-diff`).
4. `model-time` on both targets and the native comparisons, then the references:
   - the backlog item narrowed to §3.7;
   - the facts in `engine-re.md`;
   - the drive step in `tools-reference.md`;
   - the status.

## 7. Evidence

- **Ghidra**, `/koukaku/4.43B/range_00400000.bin`, read and annotated 2026-12-03: every function §2 names, and
  `d3dx_xfile_read_animation_key@0x4b0d03` with `d3dx_QuaternionRotationMatrix@0x5bc254`,
  `d3dx_MatrixDeterminant@0x5bd0e7` and `d3dx_Vec3Normalize_sse@0x5bf897`.
- **Frida on native AGE 4.43B**, 2026-12-03:
  - the device states at the model draw;
  - the controller and the stored keys;
  - the posed matrices on a grid;
  - the meshes' buffers and attribute tables;
  - the texture formats;
  - the texture-stage probe.
- **Native against the port**, 2026-12-03, with `model-time` (§9).

## 8. What the review changed

An agent reviewed the first draft on 2026-12-03. Its findings are folded in above, and the facts it asked for were read
or measured the same day:

- **Matrix keys.** The draft took them as small motions between keys. They turn up to 178° between keys, and `EF009`
  has degenerate ones. D3DX's reader was read and its stored keys measured (§2.6).
- **The walks.** The pre-pass and the range present draw no models, so the transition walks and op `0x222` do not
  either (§3.4). A capture holding a model no longer stands for its surface's pixels, and model images take keys of
  their own.
- **The clock.** It runs on the engine's frame delta. `ContinuousChannel` carries a moving model, and the pin controls it
  (§3.3, §3.6).
- **The texture stage** is inherited from the polygons. It was measured and shown not to matter in 魔導巧殻 (§2.5).
- **Depth.**
  - The polygon's z reaches the lowering (§3.3).
  - D16's rounding is a stated departure (§4).
  - ARMAMENT's and MARCH's polygon-before-model order is covered by a test and the test mod, not by a shot of those
    scenes.
- **Triangle order** was read: D3DX's attribute sort (§2.3).
- **Smaller corrections:**
  - the cache keys;
  - the empty slot, which is silent;
  - the AGFs' format;
  - the unresolved texture;
  - the window's scale;
  - the clock's home;
  - the checks, which now load every file through a test mod.
- **Two findings were left.** The review's merge of consecutive models into one image (§3.4 says why), and its image
  reuse across walks: a model that moves changes every frame, and a still one is cheap to draw again.

## 9. As built (2026-12-03)

Built in the four milestones of §6, committed on `feature/koukaku-models`.

- **Where it is.**
  - The reader and the pose: `Sys4/XModel.cs` and `Sys4/D3DXMath.cs`, read by `Sys4/XMeshDecoder.cs`.
  - The slot: `Natives/Graphics.Scene3D.cs` and `Sys4/ResourceMap.cs` (a texture name with a folder finds no record).
  - The walk: `Model/GfxState.Models.cs` and `GfxState.Presentation.cs`; the polygons' depths in `GfxState.Polygons.cs`.
  - The lowering: `Natives/Graphics.MeshModels.cs` and `Model/MeshRasterizer.cs`, called from `Graphics.Frame.cs` and
    `Graphics.Transitions.cs`.
  - `model-time`: `tools/drive_core.py`, `tools/drive_native.py`, `tools/drive/native-agent.js`,
    `tools/drive/koukaku.toml` (`[native.models]`), `DriveDispatcher.cs` and `godot/Main.Drive.cs`.
- **Tests.** `XModelTests` (the reader, the pose and the offline check against Frida's dumps, which skips without
  them), `MeshRasterizerTests`, `MeshModelTests` (the slot, the walk, the clock, the pin, depth with polygons, the walks
  that draw none), `DriveControlTests` and `test_drive_core.py` for the step.
- **Against native**, each target pinned by `model-time`, shot at the same VM position, 921,600 pixels a shot:

  | Scenario | Times (s) | Pixels more than 2 levels apart |
  |---|---|---|
  | `koukaku-models-debug.steps` (DEBUG's 25 models of `EF999.X`) | 0, 0.2, 0.45 | 0, 7, 3 |
  | `koukaku-models-effects.steps` (`EF001` to `EF010` and two polygons, through `example.koukaku-model-effects`) | 0.1, 0.25, 0.5, 1.5 | 4, 5, 8, 7 |
  | `koukaku-models-overlap.steps` (25 of `EF001` over one another, through `example.koukaku-model-overlap`; §11) | 0.05, 0.1, 0.2 | 11, 11, 5 |

  Every differing pixel lies on a triangle's edge: one rasterizer covers the pixel's centre and the other does not, by
  less than a sub-pixel step (up to 89 levels there). Colour, lighting, texture, blend, the pose and the depth with the
  polygons match elsewhere to the level. FIELD's models are `EF001` to `EF010` under the camera and projection the
  test mod's shots use. A battle in FIELD was later driven on the port alone for its cost (§10), then on both targets
  (§11).
- **The renderers.** `port/koukaku-debug-reference-diff.steps`: the GPU renderer against the reference renderer, two
  pinned frames and one running, at most 2 levels apart.
- **The cost.** An optimized build at DEBUG with the effects mod, 25 models moving: the frame turn (`pulse_ms`) 1.3 ms
  at the median and 1.7 ms at the 95th percentile, with about 15 model images uploaded a frame in 0.1 ms.
- **What the build departs from:**
  - **The delta.** Native reads the tick's delta unsigned; the port takes a negative delta as 0.
  - **Where the pixels are made.** The engine thread rasterizes each model into an image, which both renderers draw as
    a texture. The GPU renderer draws everything it is given and declines nothing, but a model's pixels come from the
    engine's rasterizer, not the GPU's. Native's depth buffer has to be shared by the models and the polygons drawn
    before them, and the frame description has no depth, so the model is drawn where its depth is known. The user
    accepted this way against merge `c12f0b23`'s rule (§10).
  - **`settle` at DEBUG.** DEBUG's test waits in a frame wait (the port's `waiting=transition`), which the port's
    `settle` never counts as idle, so the scenarios wait a second after each `model-time`. A pinned model counts as
    still (`MeshModelTests`), so `settle` can finish where the game waits for input.
  - **The skipped-light event.** A point or spot light the lighting skips is reported once a run as
    `leaf-light-skipped`, the event the leaves already used, for a model as for a leaf.

## 10. The user's decision and FIELD's cost (2026-12-03)

**The decision.** The user chose the build's way on 2026-12-03, relayed by the session that asked for the work: the
engine thread draws the models into images, and both renderers draw those images as texture items ("Yes, go with A").
Two conditions came with it. FIELD's frame cost was to be measured and written here before the design was called
accepted. The handling of the polygons that share the depth buffer was to be stated. Both follow.

**Why it meets merge `c12f0b23`'s rule.**

- **What the rule is for.** The rule says the GPU renderer draws everything, with no silent CPU fallback. It exists so
  that a change to one renderer cannot leave the other behind.
- **Why one rasterizer serves it better.** One rasterizer on the engine side feeds both renderers the same items. The
  alternative, depth-tested polygon items in each renderer, would implement the drawing twice.
- **Why it is not a fallback.** The image is engine data, as a Direct2D drawing's is (§3.4), not a renderer falling
  back.

The build draws one image a model, not one a run of models, for §3.4's reasons. The cost below is that build's.

### 10.1 The polygons and the shared depth buffer

**The scope.** The engine rasterizes only the models.

- **No polygon goes into a model's image.** It stays a polygon item, and each renderer draws it as before.
- **The depth of the polygons before a model.** A model needs a polygon's depth only when the walk drew that polygon
  before it. The corners' z travels in the walk's state, `PolygonRenderState.Depths`, which only the lowering reads. It
  is written into the engine's D16 buffer just before the model is drawn (§3.4).
- **The polygon items do not change.** The frame description's polygon items carry no depth, and the renderers draw
  them as they did before this work.
- **What is left out.** A polygon drawn after a model is not tested against the model's depth (§4).

**No 魔導巧殻 frame differs for it.** The evidence is the disassembly of all 453 scripts, counted on 2026-12-03.

- **Every polygon has z 0.**
  - **The z cells.** The scripts make polygons at 1,563 sites. Each takes its z from `GF[0x158c1]` to `GF[0x158c4]`,
    and the only writes to those cells set 0.0: four in INIT2 and four in CALLBACK_LOAD.
  - **No polygon op moves a corner.** The only other polygon ops the scripts use are the colour, its fade and
    `point-in-polygon`.
- **A polygon after a model is drawn whole on native too.** Native tests its z of 0 `LESSEQUAL` against a depth from
  0 to 1, so it always passes. The port draws such a polygon whole, the same.
- **A polygon before a model does interact.** At z 0 it hides the model wherever it covers it.
  - **Where.** ARMAMENT (polygon 38000, model 38200) and MARCH (800, 900) draw in that order (§2.1).
  - **How it is checked.** The depth write handles it, `MeshModelTests` covers it, and the test mod's polygon 19 was
    checked against native (§9).
- **In FIELD every polygon follows the models.** Its polygons have handles of 35000 and above, after every model (§2.1),
  so no FIELD polygon writes depth before a model.

### 10.2 FIELD's frame cost

**The route.** An optimized build (`drive.py port start --optimize`) ran windowed at speed 1, with `--perf-log`.

- **The battle.** The debug menu's 戦闘 (`example.koukaku-debug-menu`) ran with a scratch mod of two operand edits at
  `DEBUGMAP@0x244`. In place of `mov G[0xc07b] 0`, the edited instruction sets `battle_id` `G[0xc077]` to 1. FIELD then
  takes battle 1's setup from DUINIT: 東の都センタクス, on map 2.
- **On the way.** The debug corps lack some pictures. Their boxes were answered with 無視.
- **The fight.** Every unit was set to A進軍. The battle ran about 60 seconds, to 戦闘勝利.

**The two new columns.** `--perf-log` gained them for this measurement (`docs/tools-reference.md`):

- `model_ms`: the engine thread's time in the models' turns. That covers the clock, the depth write, the pose, the
  rasterizing and the image.
- `models_drawn`: how many models drew a pixel.

**The measurement.** 3,795 frames drew models, 5 to 29 of them a frame, 18 at the median. The frame delta was 10 ms.

| Measure | Median | 95th percentile | 99th percentile | Max |
|---|---|---|---|---|
| `model_ms`, the models' turns | 0.53 ms | 1.27 ms | 1.69 ms | 13.4 ms |
| `pulse_ms`, the whole frame turn | 0.81 ms | 1.61 ms | 2.09 ms | 14.8 ms |
| the same turn in FIELD's 873 redrawn frames with no model | 0.24 ms | 0.43 ms | | 0.74 ms |
| textures uploaded a frame, on the front end | 21 (0.14 ms) | 32 (0.28 ms) | | 33 (0.84 ms) |

- **By count.** The models' time grows with how many there are:
  - 10 to 14 models: 0.33 ms at the median, 0.96 ms at the 95th percentile;
  - 25 to 29 models: 0.90 ms at the median, 1.63 ms at the 95th percentile.
- **Memory.** About 12.6 KB was allocated a frame at the median. In the model frames there were 13 gen-0 collections and
  3 gen-1, and none of gen 2.
- **One burst.** Only 14 frames took over 4 ms, all in one burst of about 0.2 s, frames 28226 to 28248, with 10 models
  each. They were the run's first frames with models. The same ten models cost 5 to 8 ms a frame (13.4 ms the first),
  then 0.42 ms from frame 28248, with nothing else changed; textures decode when the mesh loads, not in the walk.
  That is .NET's tiered compilation: a method runs unoptimized code first, and is compiled optimized only after enough
  calls.
- **The burst fixed.** The rasterizer's per-pixel and per-triangle methods, and the lowering's per-model and per-vertex
  ones, are now compiled optimized at once (`MethodImplOptions.AggressiveOptimization`). Measured again on the same
  route, over a battle's first 20 seconds:
  - The first 25 frames with models cost 1.53 ms on average, against 3.92 ms. The 5 to 8 ms frames are gone; the first
    frame alone still takes 11.9 ms, likely the methods' compilation.
  - Over the same 1,189 frames after those, the median is 0.95 ms against 0.89 ms, within the two runs' spread: at 10
    models 0.50 ms against 0.57, at 20 models 1.02 ms against 0.95. The optimized code gives up .NET's profile-guided
    recompilation, and the measurement shows no cost from that.
  - The overlap check of §11 gives the same pixel counts with it.

**What it means.** A frame turn with FIELD's models stays near a millisecond, against a 10 ms frame. The one-image-a-run
merge that §3.4 holds in reserve is not needed at this cost.

## 11. FIELD against native (2026-12-03)

Once the design was accepted, the user asked for a real FIELD battle on both targets, the shots compared and what
differs fixed or explained.

**The route.** Battle 1, as in §10.2, on both targets. Native AGE ran a scratch install with the exported `TITLE.BIN`
of `example.koukaku-debug-menu` and the scratch mod's `DEBUGMAP.BIN`. Both reached the order screen and were set to
A進軍. A script then clicked 戦闘開始 on both at once, answered the picture boxes on both, and shot both at the same
times after the click, each target's model clock pinned by `model-time`.

**What compares, and what does not.** The battle runs on the clock, not in steps, so the two runs drift. Units, sprites
and their animation frames sit a few pixels or frames apart, and every shot differs in 8,500 to 23,000 pixels by more
than 24 levels. A FIELD shot cannot be compared pixel for pixel. What the shots do show:

- **At 0.3 s, corps 1's models draw nothing, on both targets.** Corps 1's ten effects are `EF001.X`. Its scale falls to
  0.0001 from 0.267 s to the end of its loop at 0.367 s, in native's own D3DX (measured for §2). The port drew none of
  their triangles there. The bright glow beside the leader's corps in native's shots at that time is not a model: the
  port draws one there too, in another frame of its animation.
- **At 0.1 s, the same models in the same places.** 6 and 8 seconds after the click, the port drew corps 1's ten
  cylinders around x 93 to 245, y 407 to 540. Native's shots show the same cylinders there, a few pixels apart as the
  units are.
- **The picture boxes.** The debug corps' missing pictures raise the same SETUN, ORGANIZE and DRAWSTATUS boxes on
  both targets. That is native's behaviour, not the port's.

**What FIELD adds, checked in DEBUG.** FIELD draws a corps's ten effects within about 100 pixels. Each is tested
against the depth the ones before it wrote: in the battle, the port's draw rejected up to 1,359 of one model's 2,190
covered pixels. DEBUG's 25 models stand 200 units apart, so the checks of §9 never had that. A new example mod,
`example.koukaku-model-overlap`, loads `EF001.X` into all 25 and lays them 25 units apart around the centre. Each
model still turns by its place, as in FIELD. `koukaku-models-overlap.steps` compares it with native at 0.05, 0.1 and
0.2 s: 11, 11 and 5 pixels more than 2 levels apart, of 921,600, as few as §9's.

**Nothing to fix in the models.** The comparison found no difference that the models make. It surfaced one cost, the
burst of §10.2, which is fixed.
