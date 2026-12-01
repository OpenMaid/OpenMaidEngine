# Drawing 天結いラビリンスマイスター's Live2D Cubism 3 models — design

**Status: written 2026-12-01, to be reviewed by an agent before it is built** (§9 will keep the review and what it
changed), on `feature/labyrinth-live2d`. It follows the user's decision of 2026-11-29 for Live2D
(`2026-11-29-live2d-notes.md`): the port's runtime is built from the reverse engineering of `AGE.EXE`, as the engine
is, with no clean-room step. It takes no code from Live2D's SDKs (the Cubism Core, the Cubism Native or Web Framework
sources), from `live2d.min.js`, or from ports or translations of them; its facts come from native's code in the image
and from the models themselves, and Live2D's name is used only to say which format is read. The image carries the
Framework's shaders as HLSL text: this design and the code describe what they do, and never copy them. Everything in §2
was read in `/labyrinth/4.85Q/range_00400000.bin`, where each function named carries its reading, and the prose of it is
in `docs/engine-re.md`, "4.85Q's Live2D". Paths are relative to `age-reimpl/`.

## 1. Purpose

天結いラビリンスマイスター (`labyrinth`, AGE 4.85Q) draws its battle units and its info screen's unit with Live2D Cubism 3
models: 231 `.MOC3` models, 230 motions and 244 textures. The port's Live2D ops are AGE 4.60B's
(`2026-11-29-live2d-design.md`), whose runtime reads Cubism 2's `.MOC`, so op `0x341` fails on every labyrinth model
with the load error. The user ruled for 天結いキャッスルマイスター that a game is not P3 until its models are drawn, and the
same holds here. This design draws them: a reader for the model and motion files, an evaluation of a model at its
parameters as the Cubism Core in 4.85Q does it, the motions and their queue, AGE 4.85Q's own wrapper and ops, and a
lowering of each model into the polygon items both renderers draw, which gain a mask for the one masked mesh.

## 2. What native does

`engine-re.md`, "4.85Q's Live2D", has the file format, the evaluation, the motions, the wrapper and its ops, the draw's
matrices, blends and masks, the clock and the counts of what labyrinth's models use. This section gives what the design
rests on.

### 2.1 Where a model is drawn

The frame walk (`gfx_render_frame_walk@0x4eade0`) merges the Live2D map (`+0x430`) with the four other maps in handle
order, a Live2D record first at an equal handle, and draws a record whose flags have bit 0 and not bit 16 when its slot
holds a model (`gfx_live2d_record_draw@0x4ea4a0`). It composes the record's world matrix with 4.60B's steps
(`gfx_model_compose_world_matrix@0x4d54e0`) and uses it only while the record's `+0x4c` is set, which ops `0x347`,
`0x349`, `0x34b` and `0x34d` set and op `0x346` clears. The 3D camera path never runs and the view is the identity.

`age_live2d_manager_draw_slot@0x4a7d00` reads only `M[0]`, `M[5]`, `M[12]` and `M[13]` of that matrix `M` and builds the
projection from them and the screen's size `w` by `h`: a translation of `M[12] / (w × 0.5)` and `M[13] / (h × 0.5)` in
clip space, and a scale of `M[0] × h / w` and `M[5]` while `h ≤ w`, as on labyrinth's 1,600 by 900 screen. Two ratio
sizes the device keeps scale both when the target is the screen; they are 0 when it is not (§8). The model matrix
scales the model's units by 2 over its canvas height in units. So, with `M` the identity, labyrinth's canvases, each
one unit high with its origin in the middle, fill the screen; the record's translation is in pixels with y up, and a
rotation in `M` is dropped. 4.60B instead put the canvas at the screen's bottom through an orthographic projection
with y down.

### 2.2 The evaluation

The Core runs `cubism_core_update_model@0x58a600`'s steps in a fixed order: parameters clamped, each parameter placed
among its keys with a tolerance of `0.1^decimals`, the keyform bindings' corner weights, the parts', deformers' and
meshes' keyforms blended, the parts' opacities multiplied down the tree, the deformers set up in index order against
their parents (a rotation's angle from a probe through its parent; a warp's grid through its parent), the meshes'
points mapped through their deformers, the y flipped, then the render orders and the dynamic flags. It computes in SSE
single precision; the rotation's sine and cosine are the CRT's in double, and the angle's arc tangents the x87's in
double. The orders of the interpolators' and the warp's sums are not read yet (§8).

labyrinth's models use a part of the format: two parameters at most to a keyform binding, every warp with its corner
flag (a cell's four corners blended bilinearly), no reflected or turned rotation base, no glue, one draw order group of
meshes, no repeating parameter, every mesh double-sided. The runtime still reads and evaluates the whole format the
Core reads, so that a mod's model of that format works too (§4).

### 2.3 The motions and AGE's wrapper

A motion is JSON read with `strtof`: curves of linear, bezier, stepped and inverse stepped segments, a bezier evaluated
on the time fraction alone, whatever `AreBeziersRestricted` says. A motion's weight is its eased fade-in times its
eased fade-out; each parameter curve writes `source + (value - source) × weight`, clamped. The queue fades the playing
motions out when a new one starts and updates them oldest first.

AGE's wrapper keeps ten slots. A slot's fade overrides start at 0 and op `0x352` sets them in seconds, for the motions
it holds too; op `0x34e` gives a new motion those overrides, so every labyrinth motion plays at full weight from its
first update. A motion A loops when its operand says so; a motion B never loops, and when the queue has finished after
a B, A starts again. A thread updates every model drawn at least once about every 16 ms on the performance counter,
under the manager's lock, and a draw takes the last update's pose. No eye blink, breath, physics, expression, lip sync
or pose is made.

### 2.4 The mesh draw

The renderer draws each mesh whose dynamic bit 0 is set, in render order, as an indexed triangle list, its UVs as the
file has them (the vertex shader undoes the Core's flip) and its texture a single level of straight-alpha RGBA, sampled
bilinearly and wrapped: 91 vertices of 29 meshes in 13 models have UVs outside 0 to 1. Its colour is white with the
alpha times the mesh's opacity, a float; the normal blend draws the straight-alpha texture with the usual alpha blend,
and the add adds the colour times its alpha. A masked mesh multiplies its colour by the coverage of its masks, which the
renderer draws first into a 256 by 256 texture over the masked meshes' bounds, grown by 5% on each side, from the mask
meshes' texture alpha, whatever their opacity, and samples bilinearly. labyrinth has 46 adding meshes, no multiplying
one, and one masked mesh (`BM850A`'s `ArtMesh120`, by `ArtMesh0`).

### 2.5 What 4.85Q changes from 4.60B

| | 4.60B (Cubism 2) | 4.85Q (Cubism 3) |
|---|---|---|
| Model, motion | `.MOC` object stream; `.MTN` text | `.MOC3` sections; `.MOTION3.JSON` |
| Keys | pivots, a tolerance of `1e-4f` | keys, a tolerance of `0.1^decimals` |
| Precision | the x87 at single precision | SSE floats; trigonometry in double |
| Clock | the wall clock in milliseconds, at each draw | a performance-counter thread every 16 ms |
| Fades | the file's unless op `0x352` overrides the next load, in ms | 0 unless op `0x352` sets them, in seconds |
| Projection | the screen, y down, the canvas at its bottom | the canvas fills the screen, y up; `M`'s scales and translation only |
| Opacity | `TEXTUREFACTOR`, 8 bits | a float in the shader's constants |
| Masks | none | an offscreen mask texture |
| Ops `0x348`, `0x34c` | the rotation and its tween | nothing |
| Op `0x345` with no model | a fault | a message box, and the script goes on |

## 3. The design

By layer, as the engine layering spec orders them (`2026-11-12-engine-layering-design.md`).

### 3.1 The build rule (`Model/GfxRules.cs`, `Ome.Engine.Vm/EngineBuilds.cs`)

`GfxRules` gains `Live2DCubism3`: whether the Live2D ops run AGE 4.85Q's Cubism 3 wrapper. `Age485Q` sets it. Under it
op `0x341` reads a `.MOC3`, op `0x34e` a motion3 JSON, the slots keep the 4.85Q wrapper's state (§3.3), the record
draws through §2.1's projection, and ops `0x348`, `0x34c`, `0x345` and `0x352` behave as 4.85Q's (§3.4). Without it
everything stays as 4.60B's. A file of the other format fails the load, as the build's own SDK would refuse it. No
engine code names the game or the revision.

### 3.2 The runtime (`engine/Ome.Engine/Moc3/`, namespace `Ome.Engine.Moc3`)

A library beside `Moc/` and like it: no engine dependency, files, parameters and points only, each type's comment
citing the native function it follows. The two formats share no byte layout and their evaluations differ in rule and
precision, so neither runtime bends to fit the other; what they share is the shape of their output (§3.5).

- **`Moc3Reader`** reads a `.MOC3` into a **`Moc3Model`**, immutable: the canvas, the parts, deformers, warps,
  rotations, meshes, parameters, keyforms, keyform and parameter bindings and keys, the draw order groups and the glue,
  as `engine-re.md`'s table lays them out. It checks what the revive checks (the magic, a version up to 3, the endian
  byte, the 64-byte alignment) and what an index needs to be safe (every range within its section, every index within
  its mesh), and refuses a file that fails with an exception that names the section; op `0x341` then fails as native's
  load does. It applies the revive's index swap and keeps the UVs as the file has them, which is what the vertex
  shader's flip gives back.
- **`Moc3Pose`** is one model's evaluation state: the parameter values (with a side table for an id the model lacks,
  as `cubism_CubismModel_get_parameter_index@0x5627a0` makes), the parts' own opacities, and the scratch each deformer
  and mesh needs, made once. `Update()` runs §2.2's steps in native's order, at native's precision: float arithmetic
  in the instructions' order, the rotation's sine, cosine and arc tangents in double as native's are. It leaves
  `Draws`: for each mesh, in render order, its points in canvas units (y up), its opacity, its texture number, its
  blend, whether it culls, its masks and whether they are inverted, and its dynamic flags. Native's setter clamps; so
  does the pose's.
- **`Motion3Reader`** reads a motion3 JSON into a **`Motion3`**: the meta, each curve's target, id, fades and
  segments, every number parsed from its text to a float once, as `strtof` rounds. A file that does not parse is
  refused.
- **`Motion3Queue`** holds the playing motions as native's queue does: each entry's start, fade-in start and end, set at
  its first update; the eased fades; the update oldest first; the writes through the pose's setter. Its time is in
  seconds, a float, advanced by the steps it is given, as `cubism_CubismMotionManager_update_motion@0x5682c0` adds
  them.

### 3.3 The slots (`Model/GfxState.Live2D.cs`, `Natives/Graphics.Live2D.cs`)

`Live2DSlot` gains a `Cubism3` part, null under a Cubism 2 build: the `Moc3Model` and its `Moc3Pose`, the
`Motion3Queue`, motions A and B, the fade-in and fade-out overrides in seconds (0 at the load), the last op `0x34e`'s
`which`, and whether the model has been drawn. 4.60B's fields and their code stay as they are, so its checks keep
holding. The textures, their resource ids and their colours are shared.

- **Op `0x341`** reads the model; the parsed `Moc3Model` is cached by its packed asset's id, and each load makes its
  own pose and queue.
- **Op `0x345`** keeps the texture's resource id, decoded as 4.60B's are (`ResourceMap.DecodeLive2DTexture`, a PNG).
- **Op `0x34e`** reads the motion (the parse cached by asset id; each load makes its own `Motion3`, which the
  overrides change), and does what `age_live2d_model_load_motion@0x4a8d40` does: each override that is not negative
  becomes the motion's fade, `which` 0 makes it motion A with the loop operand, any other value motion B not looping,
  the queue fades out what plays and starts it, and `which` is kept.
- **Op `0x352`** sets an override from milliseconds not negative, and the same fade of the A and B the slot holds.
- **Ops `0x342` and `0x343`** empty the slot at once. Native stops updating and drawing it at once and deletes it two
  slot draws later; nothing can tell the two apart.

The slots are not scene state, as under 4.60B; the Live2D map's records are.

### 3.4 The ops (`Ome.Engine.Vm/VirtualMachine.Live2D.cs`)

The handlers read their operands as now; under the rule, ops `0x348` and `0x34c` change nothing, op `0x345` with no
model in the slot shows 「Live2Dモデルの読み込みに失敗しました。」 as a message box and goes on, and ops `0x34f` to
`0x351` set the renderer's model colour (clamped), stop the queue, and set a part's own opacity only within 0 to 1. The
registry (`vm-map/opcodes.toml`) records the 4.85Q handlers' behaviour from their native addresses, and
`operand_access.py --apply` writes their access.

### 3.5 The lowering (`Model/GfxState.Live2D.cs`'s snapshot, `Natives/Graphics.Frame.cs`)

The Live2D records keep their place in the snapshot's merge. Under the rule, for each record with flag bit 0 whose slot
holds a model, the snapshot:

1. composes the record's world matrix at the frame's time (as now) and takes it only while `TransformSet` is;
2. marks the slot drawn, and steps its motions and pose from the next clock value on (§3.6);
3. builds §2.1's projection from the matrix's four elements and the screen's size, with no ratio, since the port draws
   the game's screen at its own size and scales the frame afterwards;
4. maps each drawn mesh's points through the model matrix and the projection into screen pixels, `x = (ndc.x + 1) ×
   w / 2` and `y = (1 - ndc.y) × h / 2`, with no half-pixel offset: Direct3D 11's pixel centres are the renderers'
   (`GfxRules.Direct3D11PixelCentres`); drops the triangles native's rasterizer culls when the mesh culls;
5. adds the record's render object, one `Live2DMeshRenderState` for each mesh: its geometry with the file's UVs,
   wrapped, and white vertices (the model colour once op `0x34f` sets one), its opacity as a float, its blend
   (`Alpha` for normal, `Additive` for add) and its texture, and, for a masked mesh, its mask group's meshes (§3.7).

The frame lowering emits one textured polygon item for each mesh, as for 4.60B, the item's opacity the mesh's times the
range's. The opacity stays a float, as native's constant is, where 4.60B's lowering truncates it into the vertices'
alpha as `TEXTUREFACTOR` does.

### 3.6 The clock and the steps

The port times motions on its frame clock, as it does 4.60B's: the queue's time advances by the frame clock's step since
the slot's last step, in seconds, and an op `0x34e` takes the clock at the op. A slot steps at most once per clock
value, and only after the draw that marks it drawn, as native updates a model only after its first draw; that first draw
shows the pose the load left (§8). Native's thread steps every 16 ms whether or not the record is drawn, and the port
steps at the draws; since a motion's time is the queue's and the weights are 1 in labyrinth, the pose at a moment is the
same up to the rounding of `source + (value - source)`, which depends on the values before it (as 4.60B's check found).
It is a departure (§4). Everything runs on the engine thread.

### 3.7 What the renderers gain

**Wrapped coordinates.** `FramePolygonGeometry` gains its texture's addressing, clamped (as now) or wrapped, which
both renderers honour: a Cubism 3 mesh wraps, as native's sampler does, and every other polygon stays clamped.

**The mask.** `FrameItem.PolygonItem` gains an optional **`FramePolygonMask`**: an RGBA image whose alpha is the
coverage, a dynamic key, and an affine map from screen pixels to the image's texture coordinates. A renderer samples the
mask's alpha at a pixel's centre, bilinearly with clamped coordinates, and multiplies the fragment's alpha by it before
the blend. That is native's masked shader on a straight-alpha texture: the premultiplied colour times the coverage is
the colour with its alpha times the coverage. The reference renderer (`SoftwareAffineRasterizer.DrawPolygonRgba`)
defines it; the GPU renderer gets a shader variant for masked polygons that computes the mask's coordinates from the
vertex's canvas position with the map as a uniform.

The engine makes the mask, so that both renderers sample the same pixels. For each mask group (native's layout,
`engine-re.md`; one group filling channel R in labyrinth) the snapshot takes the bounds of the group's masked meshes'
points in canvas units, grown by 5% of their width and height on each side, and keeps each enabled mask mesh mapped from
those bounds onto the mask's image. The frame lowering, which resolves the textures, draws them into a 256 by 256 white
image with the reference renderer's polygon code: each with its texture, black vertices and the `Alpha` blend, which
leaves each texel at the product of `1 - alpha` over the masks, as native's mask blend does to its channel. The coverage
is 1 less that, or the value itself for an inverted mask, so a renderer only multiplies. Native wraps the mask's
coordinates and the port clamps them; a masked mesh lies inside its bounds and the margin keeps its samples off the
edges, so nothing shows it. Under a layout of more groups each gets its own image at the size of its part of native's
texture (a half, a quarter or a ninth of it), so its texels are native's size.

### 3.8 The tools (`Ome.Cli`, `tools/`)

- **`catalog-scan`** reads every `.MOC3` and motion3 JSON of a catalog that has them, as it reads 4.60B's files, so the
  workspace gate `catalog-corpus-scan` fails on one that does not read.
- **`live2d-pose`** takes a `.MOC3` and motion3 JSON as it takes a `.MOC` and `.MTN`: a model's draws at given
  parameters, or at a motion's time over given values, and with `--all` what every model uses of the runtime.
- **`tools/live2d_check.py`** gains 4.85Q's hooks, chosen by the game's engine build: attached late to a running native
  game, at each model draw (`cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0`, under the manager's lock) it reads
  through the Core's own accessors (`csmGetParameterValues@0x580590`, `csmGetDrawableVertexPositions@0x580370`,
  `…Opacities@0x580270`, `…RenderOrders@0x5802b0`, `…DynamicFlags@0x5800f0`) the parameters and each mesh's points,
  opacity, render order and flags; the matrix given to `cubism_CubismRenderer_set_mvp_matrix@0x564dd0`; and the
  queue's time and its entries' start times for the motion check.

## 4. Departures, and what it leaves out

- **The clock and the steps** (§3.6): a pose at a moment can differ from native's in its last bits, and a moment
  cannot be matched; a pose at given values can (§5).
- **The multiply blend.** No labyrinth mesh multiplies, and the polygon items have no multiply: a mesh that does is
  drawn with the normal blend, as under 4.60B. Native's (`DEST_COLOR`, `INV_SRC_ALPHA` on the premultiplied colour)
  would be one more blend in both renderers (§8).
- **The destination alpha.** Native's normal blend writes `alpha + dest × (1 - alpha)` and its add keeps the
  destination's; the polygon items blend alpha their own way. Whether anything reads the back buffer's alpha after a
  model is not checked, as under 4.60B.
- **The ratio sizes.** The port draws at the screen's size and scales the frame afterwards, as native's path with no
  ratio does; what native's ratios change when the target is the screen is open (§8).
- **Ops no labyrinth script runs** (`0x343`, `0x346` to `0x348`, `0x34a` to `0x34c`, `0x34f` to `0x351`) are built as
  native reads them, since the handlers exist, but no run checks them against native.
- **What AGE never makes**: the eye blink, breath, physics, expressions, lip sync and pose. The runtime has none, and a
  `Model` curve, which drives only those, does nothing. A `PartOpacity` curve is written as a parameter of that id, as
  native's is, which changes nothing on screen.
- **Mods' own models.** The runtime reads any model and motion of the format, not only the game's, and a mod's loose
  files resolve as the game's do; nothing more is designed for them here, as under 4.60B.

## 5. Checks

- **Tests** use synthetic data, never a game file. A test-side writer (`Moc3TestWriter`, beside `MocTestWriter`) emits
  the sections, so each case builds its own model; motions are JSON text written in the test:
  - the reader: each section, the revive's index swap and UVs, the refusals (magic, version, alignment, a range or an
    index out of bounds);
  - the keys: a value below, on, within the tolerance of, between and above its keys, one key, two keys closer than
    1.5 ε; the corner weights over one, two and three parameters;
  - each deformer on known values: a rotation under a rotation and under a warp, its probe shortened, a warp with and
    without the corner flag, a point outside a warp's grid, in its band and beyond;
  - the parts' and meshes' opacities and enabled states, the render orders with keyed draw orders and a disabled mesh,
    the dynamic flags;
  - the motion reader and each segment kind; the fades and their ease; the queue's start, fade-out and order; the
    wrapper's A and B, its restart after a B and op `0x352`'s overrides;
  - the projection: the identity, a scale and a translation; the lowering's pixels, items, opacities and blends; the
    mask: its bounds, its image, an inverted mask, and the reference renderer's masked fragment and wrapped
    coordinates.
- **The installed game.** `catalog-corpus-scan` reads all 231 models and 230 motions of the installed labyrinth.
- **The vertices against native.** `tools/live2d_check.py` against `live2d-pose`, as for 4.60B: for each captured draw
  the port evaluates the model at native's parameters, and every point, opacity, render order and flag must equal
  native's bit for bit, as §2.2's precision lets them; the matrix must equal the port's projection. The motion check
  plays the motion to native's queue time over native's previous draw's parameters. A screen of several models is
  checked one model at a time.
- **The pixels.** Where both targets show a model, `tools/drive.py` shots compared with a shift-tolerant difference
  where the pose does not move, and the driver's `reference-diff` holding the GPU renderer to the reference renderer,
  `BM850A`'s mask included.

## 6. Milestones

Each is checked before the next, and committed on `feature/labyrinth-live2d`.

- **M0: the readers.** `Moc3Reader`, `Motion3Reader`, their tests, `catalog-scan` and the installed-game gate,
  `live2d-pose --all` over the 231 models. **Gate:** the tests pass and the gate reads every model and motion.
- **M1: a model at rest.** The sum orders read from the instructions and annotated (§8); `Moc3Pose` and its tests; the
  build rule, the slot, the ops; the projection and the lowering without masks; `live2d_check.py`'s 4.85Q hooks.
  **Gate:** the vertex check equals native's at native's parameters on at least one battle model with warps under
  rotations, rotations under warps and keyed draw orders, over several draws.
- **M2: motions.** `Motion3Queue`, the wrapper's motions and op `0x352`, the steps. **Gate:** the motion check equals
  native's over several draws of a battle model.
- **M3: masks, wrapping and the screen.** `FramePolygonMask` and the wrapped coordinates in the frame description and
  both renderers, the engine's mask. **Gate:** the vertex check and a shot of `BM850A`, and `reference-diff` on a screen
  with models, one of the 13 with wrapped UVs among them; shots of a battle and the info screen against native where the
  port reaches them. Then the Live2D part of labyrinth's P3 is done.

## 7. Where the facts go

- Native's reading: `docs/engine-re.md`, "4.85Q's Live2D" (written with this design), and what the build reads there
  (the sum orders, the open questions' answers).
- The tools: `docs/tools-reference.md` (`live2d-pose`, `live2d_check.py`, the gate).
- The ops: `vm-map/opcodes.toml`, 4.85Q's handlers.
- The backlog's labyrinth item, which loses its Live2D sentence when M3 lands; anything left goes there.
- What a modder may do with models: nothing new is promised (§4), so `docs/modding/` does not change.

## 8. Open questions

For the reviewer, or for the build to settle as it reads:

1. **The mask's maker.** §3.7 has the engine draw each mask with the reference renderer's polygon code and hand both
   renderers a finished coverage image. The other way is a mask item each renderer draws into an offscreen target of
   its own, closer to native's GPU path but twice the work and a render-to-texture step in the GPU renderer. The
   engine's way is chosen for one masked mesh in the whole corpus; is that right?
2. **The multiply blend** (§4): leave it as a departure, as 4.60B's design did, or add it now, since M3 opens both
   renderers anyway?
3. **The sum orders.** The interpolators' and the warp's orders, and the sign of `cubism_core_angle_between@0x58be10`'s
   result where the rotation's angle loses it, are read in M1 from the instructions (Ghidra's decompile hides SSE
   operand orders), and the vertex check confirms them.
4. **The first draw.** Native updates a model only after its first draw, so the first draw shows whatever the Core
   holds after the load. Whether the load updates the model once (and so what that draw shows) is read in M1; the port
   follows it.
5. **Reaching a model.** The checks need native to draw a model: the route to labyrinth's first battle, or to an info
   screen with a model, is M1's first task, under `drive.py native`. The port's shots need the port to reach a battle,
   which may wait for labyrinth's own play work; until then M3's pixel checks run on whatever screen with a model the
   port reaches, a port-only scenario included.
6. **Op `0x34e` with a motion that does not parse**, and op `0x345`'s message box: what native does after them is not
   read; no labyrinth file fails and every texture load follows a model load.
7. **The ratio sizes.** `gfx_live2d_record_draw` passes two sizes from the device (`+0x490`, `+0x494` of `ctx+0x740`'s
   record) when it draws to the screen. If they are the window's size against the screen's, they scale the model with
   the rest of the frame and the port's path draws the same; the vertex check's matrix shows which.
8. **The option.** OPINIT1's 「Ｌｉｖｅ２Ｄ」: its global, its default and which scripts read it are not read; the checks
   run with it on.
