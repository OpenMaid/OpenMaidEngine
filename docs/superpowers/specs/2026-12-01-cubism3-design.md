# Drawing 天結いラビリンスマイスター's Live2D Cubism 3 models — design

**Status: written 2026-12-01 and accepted the same day under the user's goal of that day, to get labyrinth to P3, once
an agent had reviewed it (§9 keeps the review and what it changed); built on `feature/labyrinth-live2d`.** It follows
the user's decision of 2026-11-29 for Live2D (`2026-11-29-live2d-notes.md`): the port's runtime is built from the
reverse engineering of `AGE.EXE`, as the engine is, with no clean-room step. It takes no code from Live2D's SDKs (the
Cubism Core, the Cubism Native or Web Framework sources), from `live2d.min.js`, or from ports or translations of them;
its facts come from native's code in the image and from the models themselves, and Live2D's name is used only to say
which format is read. The image carries the Framework's shaders as HLSL text: this design and the code describe what
they do, and never copy them. Everything in §2 was read in `/labyrinth/4.85Q/range_00400000.bin`, where each function
named carries its reading, and the prose of it is in `docs/engine-re.md`, "4.85Q's Live2D". Paths are relative to
`age-reimpl/`.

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
clip space, and a scale of `M[0] × h / w` and `M[5]` while the canvas is at most one unit wide or `h ≤ w`, as on
labyrinth's 1,600 by 900 screen; otherwise the model matrix is fitted to a width of 2 and the scale is `M[0]` and `M[5]
× w / h`. When the frame goes to the screen, both are also multiplied on each axis by the letterboxed screen's size in
the back buffer over the back buffer's (the device's `+0x490` and `+0x494` over `+0x468` and `+0x46c`, which `0x4c6400`
sets); into a surface, or while the device's `+0x484` is 1, by nothing. `w` by `h` is the screen's size either way. The
model matrix scales the model's units by 2 over its canvas height in units. So, with `M` the identity, labyrinth's
canvases, each one unit high with its origin in the middle, fill the screen; the record's translation is in pixels with
y up, and a rotation in `M` is dropped. 4.60B instead put the canvas at the screen's bottom through an orthographic
projection with y down.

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
meshes, no repeating parameter, every mesh double-sided. The runtime evaluates what native's code was read for, which is
more than labyrinth uses: version 1 and 2 files, warps without the corner flag, reflected and turned rotations, bindings
of any number of parameters. What was not read it refuses, so that a mod's model either draws as native's would or fails
its load (§4): glue, a repeating parameter, a draw order group that holds a part, or a second group, a version 3 file,
and a canvas whose flag has bit 0 set, which the revive neither swaps nor flips.

### 2.3 The motions and AGE's wrapper

A motion is JSON read with `strtof`: curves of linear, bezier, stepped and inverse stepped segments, a bezier evaluated
on the time fraction alone, whatever `AreBeziersRestricted` says. A motion's weight is its eased fade-in times its
eased fade-out; each parameter curve writes `source + (value - source) × weight`, clamped. The queue fades the playing
motions out when a new one starts and updates them oldest first.

AGE's wrapper keeps ten slots. A model's load evaluates it once (`cubism_core_initialize_model_in_place@0x584620` calls
the update), so its first draw shows its default parameters' pose. A slot's fade overrides start at 0 and op `0x352`
sets them in seconds, for the motions it holds too; op `0x34e` gives a new motion those overrides, so every labyrinth
motion plays at full weight from its first update. A motion A loops when its operand says so; a motion B never loops. A
thread updates every model drawn at least once about every 16 ms on the performance counter, under the manager's lock,
and a draw takes the last update's pose. An update (`age_live2d_model_update@0x4a9380`) loads the saved parameters.
Then, when the queue has finished, the last op `0x34e`'s `which` is 1 and an A is held, it stops the queue and starts A
again and steps nothing, so that the queue's time does not advance and no motion writes; otherwise it steps the queue,
adding the step to its time, even when nothing plays, and a `which` other than 0 and 1 leaves the queue empty once its B
ends. It then saves the parameters and evaluates the model. No eye blink, breath, physics, expression, lip sync or pose
is made.

### 2.4 The mesh draw

The renderer draws each mesh whose dynamic bit 0 is set, in render order, as an indexed triangle list, its UVs as the
file has them (the vertex shader undoes the Core's flip) and its texture a single level of straight-alpha RGBA, sampled
bilinearly and wrapped: 91 vertices of 29 meshes in 13 models have UVs outside 0 to 1. Its colour is the model colour
(white unless op `0x34f` sets it) with the alpha times the mesh's opacity, a float; the normal blend draws the
straight-alpha texture with the usual alpha blend, and the add adds the colour times its alpha. A masked mesh multiplies
its colour by the coverage of its masks, which the renderer draws first into a 256 by 256 texture over the masked
meshes' bounds, grown by 5% on each side, from the mask meshes' texture alpha, whatever their opacity, and samples
bilinearly. labyrinth has 46 adding meshes, no multiplying one, and one masked mesh (`BM850A`'s `ArtMesh120`, by
`ArtMesh0`).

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
| Op `0x345` failing | a fault with no model, else the load error | a message box of its own, and the script goes on |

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
  rotations, meshes, parameters, keyforms, keyform and parameter bindings and keys, and the draw order group, as
  `engine-re.md`'s table lays them out. It checks what the revive checks (the magic, a version up to 3, the endian byte,
  a size that is a multiple of 64), what an index needs to be safe (every range within its section, every index within
  its mesh) and what §2.2 leaves unread (glue, a repeating parameter, a part in a draw order group or a second group,
  version 3, canvas flag bit 0), and refuses a file that fails with an exception that names the cause; op `0x341` then
  fails as native's load does. It applies the revive's index swap and keeps the UVs as the file has them, which is what
  the vertex shader's flip gives back.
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
`which`, the model colour (white until op `0x34f`), and whether the model has been drawn. 4.60B's fields and their code
stay as they are, so its checks keep holding. The textures and their resource ids are shared; 4.60B's colour for each
texture is not used.

- **Op `0x341`** reads the model and evaluates it once at its defaults (§2.3); the parsed `Moc3Model` is cached by its
  packed asset's id, and each load makes its own pose and queue. A file that does not read, or that the reader refuses,
  fails the load with 4.60B's error.
- **Op `0x345`** keeps the texture's resource id, decoded as 4.60B's are (`ResourceMap.DecodeLive2DTexture`, a PNG).
- **Op `0x34e`** reads the motion (the parse cached by asset id; each load makes its own `Motion3`, which the overrides
  change), and does what `age_live2d_model_load_motion@0x4a8d40` does: each override that is not negative becomes the
  motion's fade, `which` 0 makes it motion A with the loop operand, any other value motion B not looping, the queue
  fades out what plays and starts it, and `which` is kept. A motion that does not read fails the load with 4.60B's error
  (§4).
- **Op `0x352`** sets an override from milliseconds not negative, and the same fade of the A and B the slot holds.
- **Ops `0x342` and `0x343`** empty the slot at once. Native stops updating and drawing the model at once and deletes it
  two slot draws later; a released model is neither updated nor drawn, and a load into the slot makes a new one, so the
  port draws the same.
- **Op `0x34f`** sets the model colour as native's handler does (`engine-re.md`).

Under the rule each load resolves its record by the extension 4.85Q's files have: `.MOC3` for op `0x341`,
`.MOTION3.JSON` for op `0x34e` and `.PNG` for op `0x345`, through `ResourceMap.ResolveLive2DFile`, which takes the
extension it is given. The slots are not scene state, as under 4.60B; the Live2D map's records are.

### 3.4 The ops (`Ome.Engine.Vm/VirtualMachine.Live2D.cs`)

The handlers read their operands as now; under the rule, ops `0x348` and `0x34c` change nothing, a failed op `0x345`
goes on (below), and ops `0x34f` to `0x351` set the model colour, stop the queue, and set a part's own opacity only
within 0 to 1. A failed op `0x345` (no model in the slot, or a texture that does not load) shows, in native, a message
box of its own, 「L2Dテクスチャファイル %s の読み込みに失敗しました。　%x」 with the file's name and the result, captioned エラー, and goes on; the
port has no such box, so it writes the message to its log and goes on (§4). The registry (`vm-map/opcodes.toml`) records
the 4.85Q handlers' behaviour beside 4.60B's, from their native addresses; `SYS4485`'s ABI layer gains the ten Live2D
ops labyrinth's corpus does not run, as `SYS4450`'s has them, with the 4.85Q dispatch table's handlers as evidence; and
`operand_access.py --apply` and `opcode_flow.py --apply` write their access and flow.

### 3.5 The lowering (`Model/GfxState.Live2D.cs`'s snapshot, `Natives/Graphics.Frame.cs`)

The Live2D records keep their place in the snapshot's merge, but for the order below. Under the rule, for each record
with flag bit 0 whose slot holds a model, the snapshot:

1. composes the record's world matrix at the frame's time (as now) and takes it only while `TransformSet` is;
2. marks the slot drawn, and steps its motions and pose from the next clock value on (§3.6);
3. builds §2.1's projection from the matrix's four elements, the canvas's width and the screen's size, either branch,
   with no letterbox ratio: the port draws the game's screen at its own size and scales the frame afterwards, which is
   what the ratio does in native;
4. maps each drawn mesh's points through the model matrix and the projection into screen pixels, `x = (ndc.x + 1) ×
   w / 2` and `y = (1 - ndc.y) × h / 2`, with no half-pixel offset: Direct3D 11's pixel centres are the renderers'
   (`GfxRules.Direct3D11PixelCentres`); drops the triangles native's rasterizer culls when the mesh culls;
5. adds the record's render object, one `Live2DMeshRenderState` for each mesh: its geometry with the file's UVs,
   wrapped, and white vertices (the model colour once op `0x34f` sets one), its opacity as a float, its blend
   (`Alpha` for normal, `Additive` for add) and its texture, and, for a masked mesh, its mask group's meshes (§3.7).

The frame lowering emits one textured polygon item for each mesh, as for 4.60B, the item's opacity the mesh's times the
range's. The opacity stays a float, as native's constant is, where 4.60B's lowering truncates it into the vertices'
alpha as `TEXTUREFACTOR` does.

Native's walk draws a Live2D record before a Direct2D drawing at the same handle (`gfx_render_frame_walk@0x4eade0` takes
the drawing first only while its handle is below the record's), where the snapshot's merge (`GfxState.Presentation.cs`)
took the drawing first. The merge changes to native's order with no rule: no other build that has both maps runs a
Live2D op (天冥のコンキスタ's and 封緘のグラセスタ's scripts run none).

### 3.6 The clock and the steps

The port times motions on its frame clock, as it does 4.60B's: the queue's time advances by the frame clock's step since
the slot's last step, in seconds, and an op `0x34e` takes the clock at the op. A slot steps at most once per clock
value, and only after the draw that marks it drawn, as native updates a model only after its first draw; that first draw
shows the pose the load left (§8). Native's thread steps every 16 ms whether or not the record is drawn, and the port
steps at the draws; since a motion's time is the queue's and the weights are 1 in labyrinth, the pose at a moment is the
same up to the rounding of `source + (value - source)`, which depends on the values before it (as 4.60B's check found).
It is a departure (§4). Everything runs on the engine thread.

### 3.7 What the renderers gain

**Wrapped coordinates.** `FramePolygonGeometry` gains its texture's addressing, clamped (as now) or wrapped, which both
renderers honour: a Cubism 3 mesh wraps, as native's sampler does, and every other polygon stays clamped. The GPU
renderer pools its polygon nodes, so a node that drew a wrapped polygon may draw a clamped one next: it sets the node's
repeat on every draw, and its polygon shaders, whose samplers name their repeat, are made for each addressing.

**The mask.** `FramePolygonGeometry` also gains an optional **`FramePolygonMask`**: an RGBA image whose alpha is the
coverage, a dynamic key, and an affine map from screen pixels to the image's texture coordinates. It rides on the
geometry, which the snapshot makes and the frame lowering completes, so that no other item carries it. A renderer
samples the mask's alpha at a pixel's centre, bilinearly with clamped coordinates, and multiplies the fragment's alpha
by it before the blend. That is native's masked shader on a straight-alpha texture: the premultiplied colour times the
coverage is the colour with its alpha times the coverage. The reference renderer
(`SoftwareAffineRasterizer.DrawPolygonRgba`) defines it; the GPU renderer gets a shader variant for masked polygons that
computes the mask's coordinates from the vertex's position with the map as a uniform, and caches a mask's image under
keys of its own, apart from every asset's id, so that a mask's upload never meets a picture's.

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
  parameters, or at a motion's time over given values, with how many keyform corners its pose blends with every fraction
  not 0 and how many points its warps map from outside their unit square, the paths M1's gate must reach; and with
  `--all` what every model uses of the runtime.
- **`tools/live2d_check.py`** gains 4.85Q's hooks, chosen by the game's engine build. Attached late to a running native
  game, at each model draw (`cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0`, under the manager's lock) it reads
  through the Core's own accessors (`csmGetParameterValues@0x580590`, `csmGetDrawableVertexPositions@0x580370`,
  `…Opacities@0x580270`, `…RenderOrders@0x5802b0`, `…DynamicFlags@0x5800f0`) the parameters and each mesh's points,
  opacity, render order and flags, and the matrix given to `cubism_CubismRenderer_set_mvp_matrix@0x564dd0`. For the
  motion check it hooks each update instead (`age_live2d_model_update@0x4a9380`), since the thread's 16 ms make zero,
  one or two updates between two draws: the step `age_live2d_timer_delta@0x4ac090` returns, whether the update restarted
  A (`cubism_CubismMotionQueueManager_stop_all_motions@0x568110`), and the parameters after the queue wrote them (at
  `cubism_CubismModel_save_parameters@0x563450`).

## 4. Departures, and what it leaves out

- **The clock and the steps** (§3.6): a pose at a moment can differ from native's in its last bits, and a moment
  cannot be matched; a pose at given values can (§5).
- **The multiply blend.** No labyrinth mesh multiplies, and the polygon items have no multiply: a mesh that does is
  drawn with the normal blend, as under 4.60B. Native's (`DEST_COLOR`, `INV_SRC_ALPHA` on the premultiplied colour)
  would be one more blend in both renderers (`backlog.md`).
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
- **What was not read.** A model with glue, a repeating parameter, a part in a draw order group or a second group, a
  version 3 file or a canvas flag with bit 0 fails its load (§2.2), where native draws it; no labyrinth model has any.
  Version 1 files, warps without the corner flag, reflected or turned rotations and bindings of three parameters or more
  are built from native's code, but no model checks them against native.
- **A motion that does not read** fails op `0x34e` with 4.60B's load error. What native's parser does with one was not
  read; no labyrinth motion fails.
- **Op `0x345`'s box.** Native shows a message box of its own and goes on; the port writes the message to its log and
  goes on, since its front end has only AGE's boxes (`backlog.md`). No labyrinth script reaches it.
- **Mods' own models.** The runtime reads any model and motion within §2.2's reading, not only the game's, and a mod's
  loose files resolve as the game's do; nothing more is designed for them here, as under 4.60B.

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
    wrapper's A and B, its restart after a B with `which` 1 (an update that steps nothing) and none after one with
    `which` 2, and op `0x352`'s overrides;
  - the projection, both branches: the identity, a scale and a translation; the merge's order at an equal handle; the
    lowering's pixels, items, opacities and blends; the mask: its bounds, its image, an inverted mask, and the reference
    renderer's masked fragment and wrapped coordinates;
  - the reader's refusals of what §2.2 leaves unread.
- **The installed game.** `catalog-corpus-scan` reads all 231 models and 230 motions of the installed labyrinth.
- **The vertices against native.** `tools/live2d_check.py` against `live2d-pose`, as for 4.60B: for each captured draw
  the port evaluates the model at native's parameters, and every point, opacity, render order and flag must equal
  native's bit for bit, as §2.2's precision lets them; the matrix must equal the port's projection. A screen of several
  models is checked one model at a time.
- **The motions against native.** Per update: from the first update native reports, the port's queue takes native's
  steps one by one over native's parameters before it, and after each the parameters must equal native's bit for bit.
- **The pixels.** Where both targets show a model, `tools/drive.py` shots compared with a shift-tolerant difference
  where the pose does not move, and the driver's `reference-diff` holding the GPU renderer to the reference renderer,
  `BM850A`'s mask included; and `reference-diff` on another polygon path (amayui's title or tenmei's leaves) as a
  regression, since the GPU renderer's polygon nodes and shaders change.

## 6. Milestones

Each is checked before the next, and committed on `feature/labyrinth-live2d`.

- **M0: the readers.** `Moc3Reader`, `Motion3Reader`, their tests, `catalog-scan` and the installed-game gate,
  `live2d-pose --all` over the 231 models. **Gate:** the tests pass and the gate reads every model and motion.
- **M1: a model at rest.** The sum orders read from the instructions and annotated (§8); `Moc3Pose` and its tests; the
  build rule, the slot, the ops; the projection and the lowering without masks; `live2d_check.py`'s 4.85Q hooks.
  **Gate:** the vertex check equals native's at native's parameters on at least one battle model with warps under
  rotations, rotations under warps and keyed draw orders, over several draws whose poses blend two-parameter corners
  with both fractions not 0 and map warp points from outside the unit square (`live2d-pose` counts them), and the matrix
  equals native's.
- **M2: motions.** `Motion3Queue`, the wrapper's motions and op `0x352`, the steps. **Gate:** the motion check equals
  native's at every update over several seconds of a battle model.
- **M3: masks, wrapping and the screen.** `FramePolygonMask` and the wrapped coordinates in the frame description and
  both renderers, the engine's mask. **Gate:** the vertex check and a shot of `BM850A`; `reference-diff` on a screen
  with models, one of the 13 with wrapped UVs among them, and on amayui's title or tenmei's leaves as a regression; a
  scratch script that shows `BM850A` and a model with wrapped UVs, on both targets where native's scratch install takes
  it; shots of a battle and the info screen against native where the port reaches them; the frame's cost with four
  battle units, measured. Then the Live2D part of labyrinth's P3 is done.

## 7. Where the facts go

- Native's reading: `docs/engine-re.md`, "4.85Q's Live2D" (written with this design), and what the build reads there
  (the sum orders, the open questions' answers).
- The tools: `docs/tools-reference.md` (`live2d-pose`, `live2d_check.py`, the gate).
- The ops: `vm-map/opcodes.toml`, 4.85Q's handlers.
- The backlog's labyrinth item, which loses its Live2D sentence when M3 lands; anything left goes there.
- What a modder may do with models: nothing new is promised (§4), so `docs/modding/` does not change.

## 8. Open questions

The questions as the design first put them, each with its answer.

1. **The mask's maker.** §3.7 has the engine draw each mask with the reference renderer's polygon code and hand both
   renderers a finished coverage image. The other way is a mask item each renderer draws into an offscreen target of its
   own, closer to native's GPU path but twice the work and a render-to-texture step in the GPU renderer. **Answered:**
   the engine's way, with the mask's own cache keys (§3.7).
2. **The multiply blend** (§4): leave it as a departure, as 4.60B's design did, or add it now? **Answered:** a
   departure, and a backlog item.
3. **The sum orders.** The interpolators' and the warp's orders, and the sign of `cubism_core_angle_between@0x58be10`'s
   result where the rotation's angle loses it, are read in M1 from the instructions (Ghidra's decompile hides SSE
   operand orders), and the vertex check confirms them. **Answered in M1:** each order is read and tested, and the
   instructions are checked for approximations (`rcpss`, `rsqrtss`) and packed arithmetic (`engine-re.md`).
4. **The first draw.** **Answered:** the load evaluates the model once (`cubism_core_initialize_model_in_place@0x584620`
   calls `cubism_core_update_model@0x58a600` at `0x5846be`), and `cubism_CubismUserModel_load_model@0x5647e0` calls no
   update of its own, so the first draw shows the default parameters' pose (§2.3).
5. **Reaching a model.** **Answered:** a debug route or a scratch script on both targets, as amayui's check used, where
   labyrinth's play does not reach a battle (§6).
6. **Op `0x34e` with a motion that does not parse, and op `0x345`'s failure.** **Answered:** the motion fails the load
   with 4.60B's error, a departure (§4). Op `0x345`'s handler (`op_0x345_load_live2d_texture@0x45f7f0`) shows a message
   box of its own on any failure and goes on (§3.4, §4).
7. **The ratio sizes.** **Answered:** the device's `+0x490` and `+0x494` are the letterboxed screen's size in the back
   buffer (`0x4c6400` sets them to the back buffer's size less both borders) and `+0x468` and `+0x46c` the back
   buffer's, so the ratio fits the model to the letterboxed screen, as the port's scaling of the whole frame does
   (§2.1).
8. **The option.** **Answered:** OPINIT1's 「Ｌｉｖｅ２Ｄ」 is global-int `0xe893`, 0 for on: INITCONFIG0 sets 0, LOADCONFIG
   loads it from the shared profile, CONFIG1 turns it over, and BTL and INFOEN load their models only while it is 0. The
   checks run with the default.

## 9. The review

An agent reviewed the design on 2026-12-01 (`0a248179`). Each finding was weighed against the image and the code; under
the user's goal of that day, to get labyrinth to P3, the design as changed here is accepted.

**Changed, where the review was right:**

1. **The motion check.** A check that samples at draws cannot replay native's motions: the update thread's 16 ms make
   zero, one or two updates between two draws, each rounding over the last. The check hooks each update (§3.8, §5), and
   M2's gate is per update.
2. **The merge order.** Native's walk draws a Live2D record before a Direct2D drawing at the same handle, and the
   snapshot drew the drawing first (`GfxState.Presentation.cs`, `SnapshotUpTo`). The order changes with no rule, since
   no other build that has both maps runs a Live2D op, and a test holds it (§3.5).
3. **The restart.** `age_live2d_model_update@0x4a9380` restarts A only when `which` is 1, and that update steps nothing:
   the queue's time does not advance and no motion writes. The design had any `which` but 0 restart and step as usual;
   §2.3, §3.3, the tests and `engine-re.md` now follow the image.
4. **The format.** "The whole format" was claimed without native's facts for glue, repeating parameters, a part in a
   draw order group, version 3 and canvas flag bit 0 (where the revive neither swaps nor flips, so keeping the file's
   UVs would be wrong). The reader refuses them (§2.2, §3.2, §4).
5. **The ABI.** `SYS4485`'s layer had no members, so the Live2D ops labyrinth does not run were outside its ABI, and the
   registry's Live2D entries said "AGE 4.60B only". The layer gains the ten ops with the 4.85Q dispatch table's handlers
   as evidence, and the entries gain 4.85Q (§3.4).
6. **The files.** The loads, the catalog scan and `live2d-pose` looked for `.MOC` and `.MTN` only; §3.3 and §3.8 name
   `.MOC3` and `.MOTION3.JSON`.
7. **The colour.** §3.3 shared 4.60B's colour for each texture while §3.4 had op `0x34f` set the renderer's one model
   colour; the Cubism 3 part holds the one colour.
8. **The GPU renderer.** A pooled polygon node keeps the repeat it was made with and the polygon shaders fix
   `repeat_disable`, so a wrapped mesh would draw clamped or leave a node wrapping; and a mask's image would share the
   texture cache's keys with pictures. The node's repeat is set on each draw, the shaders are made for each addressing,
   masks get keys of their own, and M3 runs `reference-diff` on another polygon path as a regression (§3.7, §5, §6).

**Taken from the suggestions:** the projection's other branch (§2.1, §3.5); M1's gate on two-parameter corners, warp
points outside the unit square and the matrix; M3's scratch script on both targets, the regression and the frame's cost
with four units; the softer words on ops `0x342` and `0x343` (§3.3); `w` by `h` into a surface, the screen's size
(§2.1); the mask on the geometry rather than the item (§3.7); the backlog's PNG item covering 4.85Q; the motions' bezier
points, which are thirds only to three decimals (`engine-re.md`); and the answers to §8's questions 4, 6, 7 and 8, read
in the image.

**Not taken:**

- **One interface over both runtimes.** The two share the textures and the shape of their output, which
  `Live2DMeshRenderState` already is; their clocks, fades, restart rules and colours differ, and so do the ops that
  drive them. An interface would carry the rule's branch into each member, where the slot's nullable part leaves 4.60B's
  code and checks untouched.
- **Op `0x345`'s failure as an AGE box with a text key.** Reading the handler for it showed that `engine-re.md` was
  wrong: the failure is a box of the handler's own, 「L2Dテクスチャファイル %s の読み込みに失敗しました。　%x」 captioned エラー with
  `MB_ICONERROR`, shown on any failure, not 「Live2Dモデルの読み込みに失敗しました。」, a string Ghidra finds no reference to. It is not
  one of AGE's boxes, which are the only ones the port's front end and driver know; making a plain box spans both for a
  path no labyrinth script reaches. The port logs the message and goes on (§4), and the backlog keeps the box.
- **The lifetime facts.** 4.85Q's `retained_gfx_objects_clear@0x4d92c0`, `gfx_object_clone@0x4da0f0` and
  `gfx_erase_handle_records@0x4dd160` each address `+0x430`, the Live2D map's offset, where 4.60B's clear, clone and
  erase handle its Live2D map; the port keeps 4.60B's rules for them, a numbered load's release of the slots included.
  They were not read further, so these are 4.60B's facts carried over on that evidence alone.

## 10. As built

What the checks of §5 found, and what the build adds to the design.

- **M0, the readers (2026-12-01).** `catalog-scan` reads all 231 models and 230 motions. In M1 `live2d-pose --all`
  evaluates every model at its defaults, at every minimum and at every maximum.
- **The battle on native.** Native's play reaches a battle only after the opening's stages, so the check reached one
  as amayui's did, through the debug menu. labyrinth's TITLE builds a debug menu (デバッグメニュー, at `0x86e`) right
  after its Quit case calls QUIT; a scratch install whose TITLE sends Quit's case (word 1716, `0x863`) to `0x86e` opens
  it, and its 戦闘 (at 800, 680) runs DEBUGBTL and BTL with `debug_battle_active` set. DEBUGBTL fields unit 1 in slot 1
  and the enemy `0x357` (855) in slot `0x1e`, and unit N draws `BM{N}A`; a scratch DEBUGBTL with another unit fields
  that unit's model. The battle lasts a few seconds and returns to the title, so the capture starts before 戦闘 is
  clicked. Neither overlay is committed.
- **Which model.** `live2d-pose --all` found one model that has every case M1's gate names: `BM240A`, with rotations
  under warps and warps under rotations, keyed draw orders, two-parameter corners whose fractions are both not 0 and
  warp points mapped from outside the unit square in its motion's poses.
- **M1, a model at rest (2026-12-01).** `live2d_check.py --game labyrinth` on native's battle, at native's parameters:
  `BM240A`, 40 draws of 40, each with 3,312 coordinates and 51 enabled meshes, 39 of them blending two-parameter
  corners (two bindings) with both fractions not 0 and two warp points mapped from outside the square; `BM855A`, 40 of
  40 (10,704 coordinates, up to 18 points from outside); `BM001A`, 30 of 30 (1,334 coordinates). In every draw the
  points, opacities, render orders, the dynamic flags' bits 0 and 5 and the matrix equal native's bit for bit. The
  draws' sizes were 1,600 by 900 with no ratio (a window), and the record's matrix had scales of 1 and translations
  that change as BTL slides its units in.
- **The orders.** The interpolators sum from 0 in corner order, a mesh's draw order is that sum plus 0.001, truncated,
  and a disabled mesh's render bucket is its group's minimum, where `engine-re.md` had said the maximum. The Core
  multiplies and adds four values at a time and has no approximating instruction (`engine-re.md`, "The evaluation").
  The projection's steps and the product's order are in `engine-re.md`, "The draw".
- **The ops.** Op `0x34f`'s colour is its red, green and blue bytes over 255 (`age_live2d_model_set_color@0x4a9150`),
  not clamped, and op `0x34e`'s loop operand loops when not 0 (`gfx_live2d_slot_load_motion@0x4e36b0`), where 4.60B's
  loops when above 0. The ops that reach a slot (`0x34f` to `0x352`) leave an empty slot alone; the port keeps 4.60B's
  halt for a slot outside 0 to 9.
- **M2, the motions (2026-12-01).** `live2d_check.py --motion` on native's debug battle, from each model's first
  update: `BM240A`, 750 updates of 750 over 12.69 seconds, all 21 parameters, and `BM855A`, 750 of 750, all 26, equal
  native's bit for bit, through each 10-second motion's loop. Native's steps ran from 16.3 to 39.7 ms. The check is
  stricter than §5's: the port's queue runs from the model's defaults on native's steps alone, rather than starting
  each update from native's parameters.
- **The queue as native runs it.** A fade-out request does not end an entry at its fade-out's length: the length
  `do_update_motion` passes is whether the fade-out is not 0, so a looping entry ends a second after the update that
  follows the request (or at that update with no fade-out), and a one-shot plays on to its own end (`engine-re.md`,
  "The motion queue"). The curves run in three runs by target, a fade's ease is 0 for NaN where the compiler inlined
  it, and the setter clamps to the maximum and then the minimum. `Motion3Queue` follows each; the tests cover them
  with synthetic motions.
- **The clock.** §3.6's op `0x34e` taking the clock at the op is not built: native's queue keeps its own time through a
  load and a new motion starts at its first update whatever the step before it, so a slot steps by the clock's time
  since its last step alone. The first draw marks the model drawn and steps nothing; the next draw at a later clock
  value makes its first update. A record whose queue plays keeps the frame animating.
- **Op `0x350`** also sets `which` to 0 (`age_live2d_model_stop_motions@0x4a9360`), so no restart of A follows it.
- **`live2d_check.py`** read the profile from `--game` after `paths.py` had taken it from the command line, so it always
  checked amayui; it reads the selected profile now.
- **M3, masks, wrapping and the screen (2026-12-01).** `live2d_check.py` on native's debug battle with a scratch
  DEBUGBTL that fields unit 850 against 855: `BM850A`, 20 draws of 20, each with 13,580 coordinates, 122 enabled meshes
  and up to 66 warp points from outside the square, equal native's bit for bit, the matrix with them. Native's battle
  shows `BM850A`, but the port's stops before its models (below), so the scratch script is a TITLE patch: OMS inserted
  before `TITLE@0xa0`, which the port takes as a mod and native's scratch install as the exported TITLE, loads `BM850A`
  and `BM855A` (11 UVs outside 0 to 1), attaches them to objects `0x2a000` and `0x2a001` and moves them 400 pixels
  apart. At rest, with no motion, the two targets' shots differ by more than 8 in 0.002% of the screen and by more than
  24 nowhere, the masked mesh's box included; with their motions they draw alike a moment apart. `reference-diff` on it
  counts 192 polygons, 191 of them wrapped and one masked (`ArtMesh120`, additive at 0.35), and none of the 1,440,000
  pixels over the tolerance, at most 3 apart. As regressions, amayui's title (61 clamped polygons) and arterial's
  DEBUG polygon test and effects (the replace and subtractive blends and two textures, the shaders' path) are 0 over.
- **The frame's cost.** Four battle models moving on the title (`BM850A`, `BM855A`, `BM240A`, `BM001A`), in an
  optimized port with `--perf-log`, 20 s past the fade-in, at a 10 ms display frame: the main loop took 4.95 ms a frame
  at the median and 6.02 at the 95th percentile (the title alone 0.10), the GPU renderer's polygon work 2.75 ms, and
  the snapshot 0.33 ms. No frame missed its display interval; 59 of 2,023 ran over 10 ms. The lowering made 1.64 MB a
  frame on the engine thread, 1.34 MB of it the four models' poses and geometry, which a held frame may draw again, and
  68 collections ran in the 20 s. The mask's channel is drawn into buffers kept between lowerings, and its coverage is
  the one image a frame makes for it.
- **What M3 could not compare.** On this branch the port's BTL stops at `BTL@0x2387`: op `0x384` names brush slot 80,
  and 4.82J's rule has 10 slots, where `feature/labyrinth` gives 4.85Q 100. The information screen's unit pages
  (INFOEN, which draws a unit's model in slot 0) list no unit in a fresh save (0 of 239), so neither target shows a
  model there. Both comparisons are in the backlog.
- **The battle, after the merge (2026-12-01).** With `feature/labyrinth`'s 100 brush slots the port's BTL runs on. The
  scratch TITLE and DEBUGBTL (unit 850 against 855) as the port's overlay and native's scratch install, both with
  `rand-seed 13`: both targets draw `BM850A` and the cut-in with the same poses, layout and masks, a moment apart, and
  the port's `reference-diff` at two points of the battle counts 193 polygons (191 wrapped, one masked, 192 alpha and
  one additive) and none over the tolerance, at most 2 apart. The information screen stays in the backlog.
- **The mask as built.** §3.7's image for each group at its part's size is not built: the engine draws each channel as
  native's texture holds it, 256 by 256 in native's layout, and a masked mesh looks it up as native does, with 1 added
  where native's wrapping sampler brings a group at the bottom back into the texture, and clamped. So a group's texels
  are native's, and the ninths' quirk, where groups at `ly` 1/3 and 2/3 read each other's masks, is kept
  (`engine-re.md`, "The mask's coordinates"). The groups are made at the model's first draw, and the bounds and the
  layout at each draw, from the masked meshes' points; a mask mesh's triangles are culled unless it is double-sided.
  The lowering draws a channel once for each of its coverages and makes the coverage a new image, under the key
  slot × 4 + channel, twice, plus 1 for an inverted mask, which the GPU renderer caches apart from every asset.
- **`reference-diff`** counts a frame's wrapped and masked polygons (`polygon_wrapped`, `polygon_masked`), and its items
  file gives each polygon's vertex count, bounds, blend, addressing and mask key.
