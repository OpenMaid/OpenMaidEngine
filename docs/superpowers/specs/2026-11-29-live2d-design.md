# Drawing 天結いキャッスルマイスター's Live2D models — design

**Status: written 2026-11-29 under the user's goal of that day** ("Write the Live2D design, have an agent review it,
and build it without waiting for me"). It is accepted by that goal once an agent has reviewed it (§9 keeps the
review and what it changed). It starts from the notes `2026-11-29-live2d-notes.md`, which compared the options and
hold the user's decision: the port has its own runtime for the format, built from the reverse engineering of
`AGE.EXE`, with no code taken from `live2d.min.js` or its translations, and Live2D's name used only to say which
format is read. Everything in §2 was read in `/amayui/4.60B/range_00400000.bin`; each function named carries its
reading in that Ghidra image, and the prose of it is in `docs/engine-re.md`, "4.60B's Live2D". Paths are relative to
`age-reimpl/`.

## 1. Purpose

天結いキャッスルマイスター draws its characters as Live2D Cubism 2 models: one on the title, up to three in battle,
one on the info screens. The port keeps the ops' state and draws nothing in their place, so the title has an empty
stage where native's heroine moves, and amayui stands at P2. The user (2026-11-29): "It's a pretty core part of
Amayui's look and feel so I wouldnt call us P3 complete without it". This design draws the models: a reader for the
model and motion files, an evaluation of a model at its parameters, the motions that move the parameters, AGE's own
logic around them, and a lowering of each model into the polygon items both renderers already draw.

## 2. What native does

`engine-re.md`, "4.60B's Live2D", has the file format, the slots, the ops, the draw's matrices and blends, the clock
and the game's switch. This section gives what the design rests on, and what the reading added on 2026-11-29.

### 2.1 Where a model is drawn

The frame walks (`0x4b06d0`, `0x4b4040`) and `gfx_present_object_range@0x4b4460` merge three maps in handle
order: the objects (`+0x40c`), the polygons (`+0x42c`) and the Live2D records (`+0x44c`). At one handle the
Live2D record comes first, then the polygon, then the object (read in `0x4b06d0` on 2026-11-29: an object is taken
only while its handle is below the others', a polygon only while below the Live2D record's). An entry is drawn when
its flags have bit 0 and not bit `0x10000`, the mark of an entry a range present has drawn. Nothing tests the
object's visibility for a Live2D record.

`gfx_model_draw_live2d@0x4b0360` draws a record whose slot holds a model. It composes the record's world matrix
from the identity (§2.2), sets an orthographic projection of the screen (width by -height, depth -1 to 1) and the
identity view, and sets the world `T(-canvas width × 0.5, screen height × 0.5 - canvas height, 0)`, times the 3D
camera's matrices when `+0xa5c8` is set, times the record's world matrix only when the record's `+0x4c` is set (a
transform op has run since op `0x346`'s reset). Then it updates and draws the slot's model
(`age_live2d_model_update_and_draw@0x4783d0`) and writes the record back, the compose's changes included. A model
attached to two records is updated and drawn twice in a frame.
With the projection, a model point `(x, y)` lands on screen pixel `(x - canvas width / 2 + screen width / 2,
y + screen height - canvas height)` before the record's matrix: the canvas is centred and its bottom edge on the
screen's.

### 2.2 The record's world matrix

`gfx_model_compose_world_matrix@0x4a07f0` (read 2026-11-29) runs at each draw. With flag bit 1 (a timed transform):
- The start `+0x18` takes the manager's clock (`+0xb5a4`) at the first compose after the op, when it is 0.
- Each of the colour (`+0x30`), scale (`+0x34`), rotation (`+0x38`) and translation (`+0x3c`) durations above 0 runs
  after its delay (`+0x1c`, `+0x20`, `+0x24`, `+0x28`). Before the delay ends the current value holds. During it the
  scale and translation are `(elapsed × target + remaining × current) × (1 / duration)`, element by element in floats,
  with elapsed and remaining as integer milliseconds and the inverse a float; the colour is the same blend channel by
  channel in integers, divided by the duration; the rotation is rebuilt from the blended axis and angle. At or past the
  end, or while the manager's force-complete word (`+0xb5b0`) is 1 and the record is not held, the target becomes the
  current value, the target goes back to the identity and the duration and delay to 0. A record is held while op
  `0x242`'s control (`+0x1f8` bit 0) is set and the manager's `+0xb5c0` bit 2 is clear.
- When no channel still runs, flag bit 1, `+0x1f8` bit 0 and the start clear. While one runs and `+0x1f8` bit 0 is
  clear, the manager's animation word `+0xb5b4` is set.

The matrix is `T(-pivot) × axis rotations (+0x1fc) × scale × rotation × translation × T(pivot)`, the pivot being
op `0x34a`'s three floats at `+0x8`, multiplied on the right of the incoming world.

### 2.3 The evaluation

Read on 2026-11-29 by an agent from the decompiled code alone; `engine-re.md` keeps what it found ("The evaluation").
The decompiler does not keep the order inside a sum, so the orders were read from the instructions afterwards
(`engine-re.md`, "The orders"; §9).

- **The load.** `live2d_ModelContext_init@0x4c5050` sorts the deformers so that each follows its target: pass after
  pass it appends each deformer whose target is the canvas (`DST_BASE`) or one already placed, and drops one whose
  target never appears. Each parameter starts at its default.
- **The pivots.** A deformer or mesh keys its values to up to five parameters, each with a rising list of pivot
  values, and holds one value set for each combination of pivots, the first parameter varying fastest. A parameter
  within `1e-4f` of a pivot takes that pivot alone; between two it takes the lower and the fraction; outside the list
  it takes the end pivot and marks the object outside. The parameters that lie between pivots give the corners, which
  are blended multilinearly: the draw order truncated to an integer after each pairwise blend, the opacities and
  points in floats, and from five parameters on a weighted sum, the even and the odd corners summed apart.
- **The rotation deformer** (`BDAffine`) blends its origin, its scales and its rotation in degrees, with no wrapping,
  and takes its reflect flags from the first corner. Under a parent it maps its origin through the parent and turns
  by the angle through which the parent turns a probe pointing up the canvas (10 units under a rotation parent, 0.1
  under a warp, shortened tenfold up to ten times while it maps to no movement). It maps a point by its rotation, its
  reflections, its total scale (its x scale times its parent's total; the y scale is never used) and its origin.
- **The warp deformer** (`BDBoxGrid`) maps a point of the unit square onto its grid of W by H cells, the file giving
  the rows first. It splits the point's cell along a diagonal and blends the three corners of the triangle that holds
  the point. Outside the square it fits an affine map to the grid's corners: beyond -2 or 3 on an axis the point
  follows the map alone, and in the band between, cells whose outer corners come from the map are split the same way.
  A point inside the square that the cell test misses through rounding is left unwritten.
- **The mesh** (`DDTexture`) interpolates its draw order, which alone sets its outside flag, then its opacity and
  points, maps the points through its deformer and takes the deformer chain's opacity. It is drawn unless it or its
  own deformer is outside; a deformer that an outside ancestor makes unavailable still lends its last transform.
- **The parts.** A part's opacity is 1 when its visible bit, the second of its two bits (`MocPart.SecondBit`), is set
  and 0 otherwise, and nothing in the update
  changes it. The draw multiplies it into each of the part's meshes.
- **The order.** Each update runs every deformer's interpolation and transform in sorted order, then every mesh's,
  and the meshes draw by ascending draw order, ties in part and mesh order. A deformer or mesh none of whose
  parameters changed since the last update skips its interpolation, which changes nothing: its inputs are the same.
- **The precision.** This build creates its Direct3D device without `D3DCREATE_FPU_PRESERVE`, so the evaluation runs
  at the x87's single precision. Float arithmetic in the code's order reproduces it, except for the sines, cosines and
  arc tangents, which stay unrounded until the next operation.

### 2.4 The motions and AGE's wrapper

Read on 2026-11-29 by an agent from the decompiled code alone; `engine-re.md` keeps what it found ("The motions",
"The motion queue", "The wrapper's motions"). The orders inside the fades' products were checked against the
instructions afterwards (§9).

- **The file.** `loadMotion@0x4be490` reads a character at a time: `#` comments, `$fps`, `$fadein` and `$fadeout`
  (with limits and defaults 30, 1,000 and 1,000), a line's own fades (`$fadein:NAME=`), and a value line per
  parameter. `VISIBLE:` lines set a parameter of their whole name, which no model has, and `LAYOUT:` lines are never
  applied. Numbers have no exponent, and their fractions are built by repeated `× 0.1f`.
- **The update.** A motion's frame is the elapsed milliseconds × the frame rate × `0.001f`, truncated, interpolated
  to the next frame's value unless the step is more than 40% of the parameter's range. The value written is
  `current + (value - current) × weight`, clamped to the range. The weight is the fade-out × the fade-in, each
  `0.5 - 0.5 cos(3.1415 t)`. A looping motion restarts at its end; a one-shot one finishes.
- **The queue.** Starting a motion fades out every queued one; an entry starts at its first update; entries apply
  oldest first; a finished one goes in the update that finishes it.
- **The wrapper.** Op `0x34e` (its operands are file, which, slot and loop) makes a motion from the file, puts op
  `0x352`'s pending fades over the file's, starts it, and sets motion A's loop flag. Each draw: when the queue has
  emptied, B ends, or a looping A starts again, or A ends; then the queue updates. Nothing saves or restores the
  parameters between draws.
- **amayui** loads only a looping motion A, after a fade-in override of 0, at four sites (TITLE, INFOEN, BTL twice),
  so each motion plays at full weight from its first draw.

### 2.5 The mesh draw

`live2d_ModelContext_draw@0x4c4320` sets the device up once (linear minification, magnification and mip filtering;
alpha blending with a separate alpha blend) and draws each mesh through
`live2d_DrawParam_D3D_drawTexture_buffered@0x4c1ea0` (the virtual `live2d_DrawParam_D3D_drawTexture@0x4c3290` is the
path of other draw params, and does not run in AGE). A mesh is an indexed triangle list with its UVs as the file
stores them, and its texture, which AGE loads through D3DX with a full mip chain, is modulated by `TEXTUREFACTOR`:
- the alpha is the opacity (its deformer chain's times its part's, then times the mesh's own) times 255, truncated
  and clamped to 0 to 255;
- each RGB channel is the texture colour (op `0x34f`, white until set) times 255, truncated.

AGE draws non-premultiplied. The blends are normal (`SRCALPHA`, `INVSRCALPHA`), additive (`SRCALPHA`, `ONE`) and
multiply (`ZERO`, `SRCCOLOR`); amayui's models use the first two. The draw culls counter-clockwise triangles of a mesh
whose option bit 5 is clear, and every amayui mesh has it set. `age_live2d_model_update_and_draw` keeps the device's
state in a state block around the update and the draw.

## 3. The design

By layer, as the engine layering spec orders them (`2026-11-12-engine-layering-design.md`).

### 3.1 The runtime (`engine/Ome.Engine/Moc/`, namespace `Ome.Engine.Moc`)

A library with no engine dependency: it knows files, parameters and points, not slots, objects or frames. It is
named for the files it reads (`.MOC`, `.MTN`). Each type's comment cites the native function it follows.

- **`MocReader`** reads a `.MOC` into a **`MocModel`**, immutable: the parameters (id, minimum, maximum, default), the
  parts (id, the two bits, deformers, meshes), each deformer (`MocRotationDeformer`, `MocWarpDeformer`) and mesh
  (`MocMesh`) with its pivots, and the canvas size. It follows the object stream of `engine-re.md` (types, the
  back-reference table, each class's fields by format version) and requires the end marker from version 8. A file
  that does not read is refused with an exception that names where it stopped; op `0x341` then fails as native's load
  does.
- **`MocPose`** is one model's evaluation state: its **`MocParameters`** (native's model context: each parameter's
  value and range, a parameter added for an id the model lacks), the part opacities, and the scratch that each
  deformer and mesh needs. `Update()` runs §2.3's steps in native's order and leaves `Draws`: for each mesh drawn, in
  draw order, its points in canvas units, its opacity, its texture number and whether it culls. Each mesh's point
  arrays are made once and reused. Setting a parameter follows native's call, its clamping included.
- **`MtnReader`** reads a `.MTN` into an **`MtnMotion`**: its frame rate, fade-in, fade-out and each line's values
  and own fades, as §2.4 says. It never fails, as native's never does.
- **`MocMotion`** is a motion as a load leaves it: the file's data, the fades after any override, the loop flag.
- **`MocMotionQueue`** holds the playing motions with their start and fade times, and writes them into a pose's
  `MocParameters` at a time in milliseconds, as native's queue does.

### 3.2 The slots (`Model/GfxState.Live2D.cs`, `Natives/Graphics.Live2D.cs`)

- **Op `0x341`** reads the model. A parsed `MocModel` is cached by its packed asset's id (the file never changes in a
  run); the slot gets a new `MocPose` and motion queue. A file that does not read fails the load with native's error.
- **Op `0x345`** keeps the texture's resource id. The frame lowering decodes it with the engine's PNG decoder
  (`ResourceMap.DecodeLive2DTexture`: a picture load's AGF reader never sees these files) through the decoded-image
  cache, with the asset's id, so a renderer caches it as any picture. One that does not decode is reported once and
  its meshes drawn untextured.
- **Op `0x34e`** reads the motion (the parsed file cached by its packed asset's id; each load makes its own
  `MocMotion`, as
  native parses a new motion each time and the overrides change it) and does what
  `age_live2d_model_load_motion@0x478640` does with it (§2.4): the fade overrides, motion A or B, the loop flag, the
  start in the queue.
- **Op `0x352`**, **`0x342`** and the numbered load's release (which runs only under `set:CreateObject` bit 1, as the
  polygon map's does) stay as they are; a released slot drops its pose, queue and textures. Op `0x343` releases all
  ten (§10, "The ops no script runs").
- The slot's resource ids stay, for the timeline and the tests.

The slots are not scene state: native keeps them across op `0x9` and releases them on a numbered load, and saves
nothing of them. The Live2D map's records are scene state, as now.

### 3.3 The record's matrix (`Model/GfxState.Models.cs`)

`GfxModel` gains the pivot (op `0x34a`, `+0x8`, which is 4.43B's op `0x33b` vector) as what the compose reads, and
`ComposeWorldMatrix(nowMs)` does §2.2 for the channels the record holds: the timed translation of op `0x34d` (the
only timed op amayui runs), the scaling, the axis rotations and the translation. The force-complete request ends a
timed translation through `CompleteTimedTranslation()`, as native's word does at the next compose. The records of
4.43B's model map get the same method, though nothing draws them yet (`backlog.md`, "The models are not drawn (AGE
4.43B)"). The force-complete word is the port's force-complete request (`GfxState.ForceCompleteTimedPresentation`);
`+0xb5b0` was confirmed as that word in 4.60B while M1 was built (the waits' skip path sets it and commits at once).

### 3.4 The lowering (`Model/GfxState.Live2D.cs`'s snapshot, `Natives/Graphics.Frame.cs`)

The snapshot of the backbuffer's objects (`Graphics.SnapshotBackbufferObjects`, through
`GfxState.SnapshotVisibleObjects`) already merges the polygons into the objects' order and lowers each polygon's
geometry there. The Live2D records join that merge in native's order
(§2.1: at one handle the record before the polygon before the object). For each record with flag bit 0 whose slot
holds a model, the snapshot:

1. composes the record's world matrix at the frame's time (§3.3), and puts the canvas offset of §2.1 before it, the
   record's matrix applying only when its transform flag is set;
2. updates the slot's motions and pose at the frame's time (§2.4), and evaluates the pose (§3.1). Every snapshot
   does, a query's and a transition's sample's too, but a slot's motions step at most once per clock value and never
   back in time, so a snapshot that is not a draw changes nothing a draw at that moment would not (§4);
3. transforms each drawn mesh's points, in draw order, into screen pixels, plus half a pixel, as the title's leaves
   do so that the renderers' pixel-centre rule lands a point where Direct3D 9 does, and drops the triangles native
   culls (§2.3);
4. adds one render object for the record, as a polygon is one: its handle and a `Live2DRenderState` holding, for
   each mesh, its geometry (its vertices' colour the opacity in alpha and the texture colour in RGB; the blend
   `Alpha` for normal, `Additive` for additive), the slot and the mesh's texture number.

The frame lowering (`Graphics.Frame.cs`) emits one textured polygon item for each mesh, the texture resolved from the
slot's texture of that number through the decoded-image cache, as a surface's picture is. So do a range present's
lowering and a transition's range (at the transition's opacity), as native's walks draw the Live2D map with the
objects; a blur's range draws a model unblurred in its place, as it does a polygon (`backlog.md`). The port keeps no
`0x10000` mark on a record, as it keeps none on an object: the published handle range (`BackbufferRange`) decides
what the backbuffer shows, for every kind of item.

One item for each mesh keeps each vertex array small (an average mesh has about 45 triangles), off the large-object
heap, and needs no merging rule. At most three models of at most 62 meshes give about 190 items a frame.

**The renderers** do not change: a textured polygon item with vertex colours and those two blends is what they draw.

### 3.5 The clock

Native times motions and fades on the wall clock (`live2d_UtSystem_getUserTimeMSec@0x4bf8d0`, whole milliseconds
since the process started, read for each queue entry at each update) and the record's timed transforms on the
manager's clock. The port times both on its frame clock, the `nowMs` the frame lowering already takes, and an op
`0x34e` takes the same clock at the op. That keeps driven runs repeatable, follows the driver's `speed` step and
stops while the port is paused. It is a departure (§4).

### 3.6 Threads

Everything runs on the engine thread, where the frame is lowered. The front end gets frame descriptions, as now.

## 4. Departures, and what it leaves out

- **The clock** (§3.5): a motion's frame at a moment can differ from native's, since native's wall clock and the
  port's frame clock differ. A pose can be compared, a moment cannot (§5).
- **The ops no script runs** (`0x343`, `0x346` to `0x348`, `0x34a` to `0x34c`, `0x34f`, `0x350`, `0x351`) were left
  out at first, as the support levels count only the ops a game's scripts use, and are built since (§10). No run checks
  them against native, since no script runs them, and a rotation's matrix takes .NET's sines and cosines, not D3DX's.
- **The multiply blend.** The polygon items have no multiply, and no amayui model uses it. A mesh that does is drawn
  with the normal blend.
- **The 3D camera path** (`+0xa5c8`). Nothing in 4.60B sets it: the manager's constructor
  (`gfx_manager_init_transform_state@0x49dd70`) and the transform push write 0 to it, and the pop restores what the
  push saved. So the path never runs, and the port has none.
- **Mipmaps.** Native samples a mip chain linearly between its levels; the polygon items sample the full texture
  bilinearly. Where a mesh's texels are smaller than its pixels, native blends in the smaller levels and the port
  aliases a little more.
- **The destination alpha.** Native's normal blend adds the source alpha squared to the destination's alpha. The
  polygon items blend alpha as their own blend does. Whether anything reads the backbuffer's alpha after a model is
  drawn is not checked.
- **What native leaves undefined.** A motion line with no value (native reads before its values and faults): the
  port skips the line, and the installed-game gate fails on one. Motion A started again after a motion B (native
  restarts the motion B's fade-out freed): the port starts the same motion again. An empty slot under a texture or
  motion load (native faults on its null wrapper): the port raises the op's load error. A rotation deformer whose
  parent maps every probe to its origin's image (native leaves the direction unwritten): the port takes the probe
  itself, so the deformer does not turn. No amayui script or model reaches any of them, as far as the checks of §5
  show.
- **A slot stepped twice at one moment.** Native steps a slot's motions at each draw of a record on it, so two
  records on one slot, or a capture and the frame in one tick, step it twice there. A port snapshot is not always a
  draw (the driver's queries, a transition's samples), so the port steps a slot at most once per clock value
  (`Live2DSlot.LastStepMs`). Whether a script draws one slot twice at one moment is not known.
- **The GPU renderer's meshes.** Each frame's lowering makes new geometry, so the GPU renderer rebuilds every
  model's meshes every frame, a still pose's too: about 190 surfaces for three models. Measured in §10 ("The frame's
  cost"): well inside a frame.
- **The eye blink.** AGE never turns it on (`engine-re.md`), so the runtime has none.
- **Device loss.** The port has none.
- **Mods' own models.** The runtime reads any model of the format, not only the game's, and a mod's loose files
  resolve as the game's do. Nothing more is designed for them here.

## 5. Checks

- **Tests** use synthetic data, never a game file. A test-side writer emits the object stream, so each case builds
  its own model or motion:
  - the reader: every object type, a back reference, each class by format version, the end marker, and refusals of a
    truncated file and an unknown type;
  - the pivots: a parameter between, below, above and on its pivots, one and two parameters' weights;
  - each deformer and the mesh on known values, a rotation deformer inside a warp, a point outside a warp's grid;
  - the draw order, the parts' opacity, the culling;
  - the motion reader on each line kind; the fades; the queue; the wrapper's motion A and B logic;
  - the record's world matrix and its timed translation, before its delay, during it, at its end, and forced;
  - the lowering: a model's mesh in canvas pixels on the screen, its item's texture, colour and blend, and its place
    among the objects by handle;
  - a numbered load releases the slots' poses.
- **The installed game.** The workspace gate `catalog-corpus-scan` (`Ome.Cli catalog-scan`) reads every `.MOC` and
  `.MTN` of a catalog that has them and fails on one that does not read to its end.
- **The vertices against native.** The exact check, `tools/live2d_check.py`. It attaches late to a running native
  game (never at its start, which trips its protection) and reads, for each model draw of a few frames, the model's
  parameter values (`live2d_ModelContext_draw@0x4c4320`), each drawn mesh's points, opacity and texture
  (`live2d_DrawParam_D3D_drawTexture_buffered@0x4c1ea0`) and the motion's elapsed time
  (`live2d_Live2DMotion_updateParamExe@0x4bdb40`). `Ome.Cli live2d-pose` evaluates the same model at those values,
  and at the motion's time blended over the model's previous draw; both must give native's floats bit for bit, as
  the precision of §2.3 lets them. It does not depend on the moment. The motion's time is the last queue entry's, so
  that part holds while one motion plays, as at amayui's op `0x34e` sites; two motions fading over each other are
  not checked. A screen of several models is checked one model at a time, its draws told apart by their parameter
  and mesh counts or by the model context.
- **The pixels.** `tools/drive.py` shots of the title, a battle and an info screen on both targets. Since a motion's
  moment differs (§4), the shots show different poses: they are compared where the pose does not move, and a
  shift-tolerant difference (each pixel against the other shot's within a few pixels) shows colour, blend and
  alpha errors apart from the pose's. The driver's `reference-diff` holds the GPU renderer to the reference renderer
  on those screens.

## 6. Milestones

Each is checked before the next, and committed on `feature/amayui`.

- **M0: the reader.** `MocReader`, `MtnReader`, their tests, and the installed-game gate.
- **M1: a model at rest.** `MocPose` at default parameters, the slot's state, the record's matrix, the lowering; the
  title shows its model; the vertex check against native on the title.
- **M2: motions.** `MocMotionQueue` and the wrapper's logic; the title moves; the pose check against native.
- **M3: battle and the info screens.** BTL's timed translations and three models, INFOEN; shots against native; the
  force-complete word. Then amayui's P3 check.

## 7. Where the facts go

- Native's reading: `docs/engine-re.md`, "4.60B's Live2D", in place of "Their bodies are not read yet".
- The runtime's use and the gate: `docs/tools-reference.md` (the gate), and the backlog's amayui item, which loses its
  Live2D bullet when M3 lands.
- What a modder may do with models: nothing new is promised (§4), so `docs/modding/` does not change.

## 8. Open questions this design settles

From the notes' §9:
- Where the runtime lives: §3.1 to §3.4.
- The frame clock against native's wall clock: §3.5.
- Premultiplied drawing, a mesh's bit 5 and the 3D camera path: §2.3 and §4.
- Whether 4.43B's mesh models share the record's work: the world matrix is shared (§3.3); their drawing stays a
  backlog item.
- Whether mods may ship models of their own: they may, as files (§4), with nothing more designed.

## 9. The review

An agent reviewed the design on 2026-11-29, once M2 was built. It was given the spec and the code, not the author's
conclusions, and read native's functions in Ghidra (`0x4a07f0`, `0x4b0360`, `0x4783d0`, `0x4bfff0`, `0x4bdb40`,
`0x4c4c40`, `0x4cba60`, `0x4cb570`, `0x428200`, `0x4b0280`). It found these sound: the reader; the pivots, the
deformer sort and the outside rules; the opacities' interpolation; the motion parser, its update and the queue; the
wrapper and op `0x34e`'s operands; the record's matrix; the lowering's offset, half pixel, culling, alpha and blends;
the slots; the threads; and that no amayui rule is in engine code. What it found, and what changed:

1. **The sums' orders.** From two parameters on, the points summed in an order other than native's, and the code
   said where an order was not read. The orders were then read from the instructions for every interpolator and for
   the warp's cells, fit and band (`engine-re.md`, "The orders"), and the port follows them. A test for each, on
   values that round differently under a plain order, pins it. Two of the review's own claims did not hold against
   the bytes: from five parameters a corner's weight is multiplied from the first parameter, as the port does it;
   and a line's own fade writes `current + (value - current) × ((fade-out × weight) × fade-in)`, as the port does.
   §2.3 and §2.4 no longer say the reading was ported line by line.
2. **Snapshots that are not draws.** Every snapshot stepped the motions, so a driver's query or a transition's sample
   could blend a fading motion again or end motion B. A slot now steps at most once per clock value, never back in
   time (§3.4). A slot that native draws twice at one moment steps once in the port (§4).
3. **The ranges.** A range present, a render target's publication and a transition's range drew no model, and a
   Live2D item could fall through to the object path there. They lower it now; a blur's range draws it unblurred in
   its place, as it draws a polygon (§3.4, `backlog.md`).
4. **§2.2's arithmetic.** Native multiplies by `1 / duration`, and a record is held only while the manager's
   `+0xb5c0` bit 2 is clear. §2.2, `engine-re.md`, the Ghidra plate and a test's comment say so now; the code did
   already.
5. **The facts' home.** The Ghidra plates cited a scratchpad file. The orders are in `engine-re.md`, and the plates
   cite it.
6. **§4.** The ops without handlers have a backlog item now. §4 lists `DirectionOnParent`'s fallback and the GPU
   renderer's rebuilt meshes, which a second backlog item measures.
7. **§3.2.** Op `0x343` has no handler. The numbered load releases the slots only under `set:CreateObject` bit 1,
   which `engine-re.md` says too.
8. **The checks.** Tests were added for the orders, for the wrapper's motions A and B, for two records on one slot,
   for a line's own fades, for the walk's order at one handle, and for the frame lowering: one untextured item per
   mesh, and a published range. A texture through the decoded-image cache is checked on the game, not by a test.
   `live2d_check.py` now picks one model's draws out of a screen's several, by their parameter and mesh counts or by
   `--context`. `live2d-pose` writes the parameters as a list, which keeps two of one id. The motion check takes the
   last queue entry's time, so it holds while one motion plays, as at amayui's sites; its docstring says so. The
   review asked the reader to refuse bytes after the end marker. Native's load (`live2d_moc_load@0x4bd560`) checks
   the marker and reads nothing after it, so the reader still accepts them, and the installed-game gate checks that
   each model ends with its marker.
9. **Clarity.** Each wording it named is fixed: "from version 8", screen pixels, `Graphics.SnapshotBackbufferObjects`,
   the cache's key, the part's second bit, the opacity's order, the `0x10000` mark and the operands' history.

## 10. As built

What the checks of §5 found, and what the build adds to the design.

- **M1 and M2, the title (2026-11-29).** `tools/live2d_check.py --model TITLE.MOC --motion TITLE.MTN` on native's
  title: on every draw the 60 meshes' 4,672 coordinates, their opacities and textures equal native's bit for bit at
  native's parameters, and so do the 23 parameters and every point when the port's motion queue plays `TITLE.MTN` to
  native's elapsed time over native's previous draw. Played from the defaults instead, a value can differ by a few
  dozen ulps: `current + (value - current) × 1` absorbs differently for each `current`, so native's pose depends on
  the draws before it, and the check blends over the previous one. The port's title shows the heroine and the motion
  moves (`drive.py` shots a second and a half apart); against native's shot the shift-tolerant difference is near 0
  where the pose does not move (the wing, the body, the face), and the GPU renderer matches the reference renderer
  (`reference-diff`: no pixel over the tolerance, the largest difference 3).
- **A texture is a PNG.** The picture decoder reads AGF, and the first title showed no model ("expected an ACGF
  image"): a Live2D texture has its own decode (§3.2).
- **`live2d-pose`** (`Ome.Cli`) prints or writes a model's pose at given parameters, or at a moment of a motion: the
  port's side of the check. With `--all` it reads every model and prints what each uses of the runtime.
- **What amayui's models use** (`live2d-pose --all`, 2026-11-29). All 335 read. 15 have warp deformers, at most three
  (`BM003A`), all of them battle models (`BM`); none of the others has one. One keyed object interpolates over at most
  five parameters (`BM410A`, `BM411A`), over four in `BM565A`, `BM567A` and `$5$BM982A`, and over three in the title's
  model, which has 21 rotation deformers and no warp. So the title's check reaches neither a warp nor the points' sums
  from four parameters, and M3's check is on battle models.
- **The orders (2026-11-29).** The review's first finding (§9) changed the points' sums from two parameters on, the
  warp's cells, fit and band, and the tail added from five parameters. The title's check was run again on the changed
  code: three draws, every coordinate and parameter equal to native's.
- **M3, the battle (2026-11-29).** No retail run reaches a battle before stage 2: stage 1 has no enemy, and the info
  screens draw a unit's model only once it has been seen in battle. The title's debug menu, which
  `example.amayui-debug-menu` opens, runs a battle (`tools/drive/scenarios/amayui-debug-battle.steps`) on both
  targets, native AGE on the exported `TITLE.BIN`. Native draws the two units' models for about six seconds of it,
  and `live2d_check.py` started right after BTL begins compares each one's draws: `BM140A` (32 meshes, 1,768
  coordinates) and `BM020A` (60 meshes, 1,568), eight draws each, equal to native's bit for bit at native's parameters,
  and with the motion played to native's time. Neither has a warp. A scratch variant of `DEBUGBTL` (not committed)
  set the units to イオル (`BM003A`, three warp deformers) and unit 410 (`BM410A`, a keyed object over five
  parameters): eight draws each, equal again, the warps' cells, fit and band and the sums from five parameters
  included. In that battle the port's GPU renderer drew what the reference renderer draws (`reference-diff`: 26
  textured mesh items, no pixel over the tolerance, the largest difference 1). The battle moves on its own clock, so
  the shots against native are of nearby moments: in the scenario's, 1% of the screen is more than 24 apart, most of
  it in the cut-in that slides over the models, and 0.5% of the models' regions. BTL's timed translations (op `0x349`
  each frame, `0x34d` at the exchange) run in both. The info screen INFOEN draws through the same record and has not
  been reached on either target: it shows a model only for a unit seen in battle, and after the debug battle a stage 1
  save still lists units 20 and 140 as unseen.
- **The frame's cost (2026-11-29).** The title, its model moving, in an optimized port (`drive.py port start
  --optimize`, `--perf-log`, 22 s past the fade-in; its one model has more points than the battle's two together):
  the GPU renderer's polygon work took 0.70 ms a frame at the median and 0.97 ms at the 95th percentile, of a 10 ms
  frame, but each lowering made new arrays on both sides, 341 KB a frame on the front end and 380 KB on the engine
  thread (the logo without a model, 128 bytes), and every frame over 8.9 ms fell on a collection: 32 in the 22 s, the
  slowest frame 11.7 ms. A mesh now keeps its arrays and the arguments Godot's binding would make new for each surface,
  and the engine gathers a mesh's triangles in one kept list: 20 KB a frame on the front end and 191 KB, the frame's
  own geometry, on the engine thread, which a held snapshot may draw again, so it is never reused. Then 11
  collections in 22 s, 10 frames over 5 ms (31 before) and 3 over 10 ms (1 before; each collection is now of the
  older generation too, about 14 ms), the polygon work 0.66 ms at the median. The meshes do not cost a frame's budget,
  so a surface is still made again for each frame. `reference-diff` at the title after the change: no pixel over the
  tolerance, the largest difference 3.
- **The ops no script runs (2026-11-29).** Each has a handler as native's reads its operands
  (`VirtualMachine.Live2D.cs`), a registry entry from its native handler, and its place in SYS4450's ABI layer beside
  the corpus's ops, so a mod can call it. The record has the rotation (`+0xd0`) with its axis and angle, which op
  `0x348` sets and the compose multiplies between the scaling and the translation, and the timed scaling and rotation
  of ops `0x34b` and `0x34c` (`+0x20`, `+0x24` and `+0x34`, `+0x38`), which the compose steps before the translation
  in native's order: the rotation made again about the blended axis by the blended angle, the angle in degrees times π
  over 180 in floats. Op `0x346` resets the four matrices and keeps the axis, the angle and the targets. Op `0x34f`
  colours each loaded texture, and the lowering colours a mesh's vertices with its texture's colour; op `0x350` stops
  the queue and clears the flags; op `0x351` clamps its operand and sets a part's opacity; each halts on a slot with
  no model, where native faults. Tests: `Age460BOpsTests`, `Live2DRecordTests`, `Live2DLoweringTests`.
- **A battle's models draw only in its full mode.** BTL loads a unit's model only when a combatant is on side 1 and
  the 戦闘アニメ option is on, besides the Live2D option (`amayui-data-tables.md`, "Live2D `[1000][3]`").
- **A retail battle (2026-11-29).** The sweep (P4) reached the second floor's fights from a new game. In two of
  them, against a 牙コウモリ and a 雷蝶, `live2d_check.py` compared native's draws of Avalo's model `BM001A` (13
  meshes, 962 coordinates, no warp): 8 and 12 draws, equal to native's bit for bit at native's parameters and with
  the motion played to native's time. The model stays drawn under REWARD, where the check can start without racing
  the fight.
