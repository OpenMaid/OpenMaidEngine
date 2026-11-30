# Direct2D drawing — design

**Status: accepted 2026-11-30**, under the user's goal of that day ("Let's get tenmei to P3/M3, along with bringing it
into the game database site"), which needs it: 天冥のコンキスタ's scripts draw their menus' text this way. An agent
reviewed the first draft the same day, and the goal accepted it once its findings were folded in (§8), as the Live2D
design was. Native's facts are in `docs/engine-re.md`, "4.82J's Direct2D drawing"; this document holds only the port's
side.

## 1. Purpose

AGE 4.82J draws text and shapes with Direct2D and DirectWrite, in records of their own that it keeps beside the
retained objects. 天冥のコンキスタ uses ten such opcodes at 444 sites (engine-re gives the count by op): GAMESTART,
FIELD, and the DRAW*, INFO*, SEL* and SHOW* scripts, which draw every unit name, number and help line of the game's
menus. The port has no such drawing, so the game cannot reach P2, and its menus would be empty without it.

| Op | Port name | Kind |
|---|---|---|
| `0x384` | `create-solid-brush` | slot |
| `0x386` | `create-radial-gradient-brush` | slot |
| `0x387` | `create-text-format` | slot |
| `0x388` | `set-text-format-alignment` | slot |
| `0x389` | `create-text-layout` | slot |
| `0x38f` | `attach-text-layout` | drawing |
| `0x390` | `attach-ellipse` | drawing |
| `0x392` | `release-brush` | slot |
| `0x396` | `set-drawing-scale` | drawing |
| `0x399` | `animate-drawing-scale` | drawing |

The names go into `vm-map/opcodes.toml` with each op's semantics and evidence; `opcode_flow.py --apply` and
`opcodes_build.py --build` follow (the operand access is already applied from native's handlers).

## 2. The design

By layer, as the engine layering spec orders them (`2026-11-12-engine-layering-design.md`).

**Handlers** (`Ome.Engine.Vm`, `VirtualMachine.Direct2D.cs`). Ten rows in the handler table. Each reads its operands
as native's handler does (floats through the float fetch, which converts the integer literals the scripts pass; the
text through the string reader; op `0x386`'s arrays through the address resolver, one float cell and two integer
cells a stop, as op `0x320` reads its arrays) and calls the graphics state.
- Native checks no slot index, so one outside its table halts the run through `IndexRefused` with
  `IndexTest.Unchecked`, as every unchecked index does.
- What native traces as a script error (an empty format slot for op `0x388`, an empty text or format for op `0x389`,
  a stop count under 2 for op `0x386`) is a warning that quotes native's whole trace, through a reporter of its own
  beside `ReportSkipped` (whose words are for an index out of range); the instruction falls through, as native's does.

**The graphics state** (`Ome.Engine/Model/GfxState.Direct2D.cs`).

- *Slots.* 10 brushes, 10 text formats and 100 text layouts, as engine values:
  - a brush is a solid ARGB, or a radial gradient (its stops of position and ARGB, the centre, the origin offset and
    the radii), the channels straight, not premultiplied;
  - a text format is its family, size, weight, stretch and style, its two alignments (DirectWrite's numbering: text
    leading 0, trailing 1, centre 2, justified 3; paragraph near 0, far 1, centre 2) and its line spacing (a uniform
    height and baseline, or none);
  - a text layout is its text (each `\n` made a line feed), a copy of its format as it was when the layout was made
    (DirectWrite's layout copies it), its maximum width and height, and the feature it was given.

  The slots live outside the scene, as the Live2D slots do: op `0x9` and a return to the title leave them, and
  whether a numbered load releases them is not read (native's load, `0x4353d0`, was read only up to its clear of the
  retained records), so the port keeps them. Every slot write marks a retained mutation, so each drawing that names
  the slot is drawn again in the next frame.
- *The drawings.* A map in `GfxState.Scene` beside `Polygons` and `Live2DModels`, with its handles kept in order
  (`OrderedDrawingHandles`, as `OrderedPolygonHandles`). A drawing holds what native's record does: whether it is made
  (flag bit 0, which only the attach ops set), its kind (text layout or ellipse), the brush slot, the layout slot, the
  origin or the ellipse, the text options, the stroke, the animation-control word op `0x242` writes, and its
  transform (below). It lives as native's does:
  - every op on a handle makes its drawing when it has none, ops `0x396`, `0x399` and `0x242` too;
  - the handle's erase (`Release`, which `EraseRange` calls for op `0x1f7`) drops it;
  - the clone (`CloneObject`, op `0x21d`) copies it whole, transform included, whether or not the source has an
    object;
  - the clear of every retained record empties the map: op `0x1f6` (`ClearRetainedObjects`), the scene reset (a new
    `Scene`), and a numbered load when `set:CreateObject` has bit 1, beside the polygons and the Live2D records
    (`Graphics.ReadSaveRecords`);
  - the swap (op `0x214`) and op `0x244`'s restart leave it, as native's do;
  - a save holds none, so `CapturePersistenceSnapshot` does not change.
  Every change to the map marks a retained mutation.
- *The drawing's transform.* The drawing holds its scale channel: the scale and its centre, their targets, the
  delay, the duration and the start, and whether the transform is on (`+0x58`, which op `0x396` and op `0x399` set;
  before it, the drawing draws untransformed). Op `0x399` acts only on a made drawing. The channel follows native's
  rule, which is not the Live2D model's: it blends the scale and the centre, each `(from × remaining + to × elapsed) /
  duration` in single precision, and builds the matrix `[sx, 0, 0, sy, cx − cx·sx, cy − cy·sy]` from them. The start
  is taken at the first evaluation; at the end the targets become the values; when no channel runs, the animating
  flag, the control word's bit 0 and the start clear. The channel steps only when its drawing is drawn, as native's
  evaluation runs only in the draw. It takes part where the polygons' fades do:
  - the effect wait (`HasActiveTimedPresentation`, `HasActiveVisualPresentation`) and the continuous-channel test of
    `ConsumePresentationReasons`, for a made drawing whose channel runs and whose control word lacks bit 0;
  - the complete-all request (`ForceCompleteOneShotChannels`), which ends the channel of each made drawing whose
    control word lacks bit 0, as it skips such an object.
  The rotation and translation channels native also keeps have no op in tenmei's scripts and are left out (§4).

**Text layout** (`Ome.Engine/Text/DirectWriteLayout.cs`). The port lays a layout's text out itself, measuring with a
glyph rasterizer the graphics native is given (below), the format's family at its size as the em height in pixels
(`PixelHeight`, no requested width). It breaks lines at a line feed, and at the maximum width where the Unicode
line-breaking rules allow a break, with Japanese's line-start and line-end prohibitions; it reuses the rules the text
native's presented text uses (`PresentedLineBreaks`), extended where DirectWrite's differ, rather than keeping a second
copy. A word wider than the line breaks inside. It aligns each line (leading, trailing, centre; justified as leading,
§4) and the block (near, far, centre) within the maximum width and height, and spaces lines by the format's uniform
spacing or, without one, by the font's own line height. Text beyond the maximum height is drawn unless the draw's
options have bit 2 (`D2D1_DRAW_TEXT_OPTIONS_CLIP`).

**The glyph rasterizer.** The graphics native takes, at construction, a source of a rasterizer that answers Unicode
requests (`GlyphRasterPolicy.PortableUnicode`), as the layering spec's rule 3 has a native take its devices:
- the Godot front end builds the presented rasterizer once and gives the same one to the graphics native and to the
  text native (`TextDevices.Presented`), so a drawing uses the game's fonts and a language's, as presented text does;
- a headless run and a test give none, or a fixed-advance test rasterizer: with none, a text drawing draws nothing and
  says so once, and an ellipse still draws.

**Snapshot and lowering.** The snapshot merges the drawings into its walk as native's does: a handle's drawing comes
before its polygon and its object (`SnapshotUpTo`, beside the polygons and the Live2D records), so a drawing whose
handle has no visible object still draws (GAMESTART's are on handles that never bind a surface). A drawing's entry in
the snapshot (`RenderObject.Drawing`, as `Polygon` and `Live2D`) carries what it draws, not slot numbers: its matrix,
and the brush and the laid-out lines or the ellipse copied from the slots at that moment. Native reads the slots at
its draw, which for the port is the snapshot; a held snapshot (a transition's, a range published into a surface) so
keeps what it showed.

The frame lowering (`Graphics.Frame.cs`) turns a drawing's entry into one texture item:
- The graphics native rasterizes the drawing into an RGBA image on the engine thread: a text layout's glyph masks
  filled with the brush (a solid colour, or the gradient, interpolated in sRGB as Direct2D's gamma 2.2 does and
  clamped at its ends), or an ellipse filled or stroked with anti-aliased edges. The image covers the drawing's bounds
  at scale 1; the item's matrix places it, the drawing's transform then the origin, and it is clipped to the canvas
  after the transform.
- The image is made again only when what it draws changes: the native keeps one image a handle, with a content key
  compared by value (brush, lines, ellipse), and gives the item a texture key of its own namespace (an asset id apart
  from the surfaces', the handle as its dynamic key) and new pixels when the content changes. A scale animation
  changes only the matrix.
- Each lowering path says what it does with a drawing: `LowerObjects` draws it in its place; `LowerTransitionRange`
  and `LowerPublishedRange` with `DrawObjectRange` draw it as they draw a polygon; `LowerBlurRange`, which skips
  polygons and Live2D records, skips it too.
- An empty slot draws nothing, and its trace (native's script error at the draw) is a warning given once per drawing
  and slot.

Neither renderer changes: both already draw a texture item. The cost is measured on the opening scenario, as the Live2D
design's was: the full-canvas vignette SELACT and STATUS draw (an ellipse of radius 920 with a three-stop gradient) is
rasterized once and kept.

## 3. Acceptance

1. Synthetic tests of each handler: slot replacement and release, the operand reads (op `0x386`'s arrays, op
   `0x387`'s spacing rule with and without `set:FontLineSpacePer`, op `0x389`'s `\n` and its release of the slot
   before its checks), the traces of empty slots, an out-of-range slot's halt, and the drawing's lifetime (made by
   each op, erased, cloned, cleared, untouched by the swap).
2. Tests of the scale channel: the delay, the blend, the end, the complete-all request and the exemption of op
   `0x242`'s bit 0, the effect wait, and stepping only while drawn.
3. Layout tests with a fixed-advance rasterizer: Japanese text wrapping at the width with its prohibitions, Latin text
   at spaces, an overlong word, line feeds, each alignment, and uniform spacing.
4. Lowering tests on the reference renderer: a text layout with a solid brush at an origin, an ellipse filled and
   stroked, a radial gradient, a scaled drawing, a slot remade between two frames, and a held snapshot keeping what it
   showed.
5. `tools/drive/scenarios/tenmei-opening.steps` and the natural boot test reach SN0000's first page on the port. The
   scenario's screenshots of GAMESTART are compared with native's by eye, and with a shift-tolerant difference as the
   Live2D design's §5 did: the drawn text sits where native's does, within the glyphs' differences (§4).
6. The other games' gates are unchanged: no other game's scripts use these opcodes, and op `0x242`'s drawing records in
   their runs are never made, so nothing draws.

## 4. What this leaves out

- **Pixel identity with DirectWrite.** The glyphs come from the port's rasterizer, whose advances are whole pixels
  where DirectWrite's are fractional, so a long line can differ by a few pixels and edges by one. Every tenmei format
  is weight 400, stretch 5 (normal), style 0 (normal); the rasterizer request has no stretch or style, and other values
  stay unexercised. Differences found later go to the game's backlog item.
- **Justified text** is laid out as leading; no tenmei format asks for it (text alignments 0 and 2, paragraph
  alignments 0 to 2).
- **The device context's DPI** is not read: the port takes a DIP as a canvas pixel, which the comparison with native's
  screenshots checks. The screen's matrix (`d2d_build_screen_transform`) is the virtual screen's mapping to the window,
  which the port's canvas does not need.
- **Translation.** Op `0x389`'s text is game text (GAMESTART takes it from global strings), but a drawing is not a
  presentation site of the localization design: a language package does not translate it, and a drawing gives no
  `StringDrawn`, so the page map, the locator and the text hooks do not see it. That is a backlog item.
- **Flag bit 16.** Native's range-presenting walks mark each drawing they draw, as they mark objects and polygons; the
  port keeps no such mark, as for Live2D records: the published range decides.
- **Native's other Direct2D ops.** 4.82J has more ops in this family (`0x385`, `0x38a` to `0x38e`, `0x391`, `0x393`
  to `0x395`, `0x397`, `0x398`, `0x39a` to `0x39c`) that no script of tenmei's uses, among them what would make a
  kind-2 geometry or animate the rotation and the translation. They stay unread and unhandled, as unused ops of other
  builds do.

## 5. Milestones

1. The slots, the handlers and the drawings with their lifetime and scale channel, with their tests (§3.1, §3.2); the
   port's boot passes GAMESTART with nothing drawn yet.
2. The text layout, the rasterizer source, the snapshot entries and the lowering, with their tests (§3.3, §3.4);
   GAMESTART's text shows on the reference renderer.
3. The GPU renderer shows it (expected without change), the cost is measured, and the opening scenario is compared
   with native's (§3.5).

The living references follow each milestone: `vm-map/opcodes.toml` and its outputs, engine-re's section where the port
is named, the backlog's tenmei item, and `docs/tools-reference.md` if a tool changes.

## 6. Op 0x30c

Built apart from this design: `engine-re.md`, "Op `0x30c` (pad mode)", and `InputBindings`.

## 7. Evidence

Native's facts and their functions are in `docs/engine-re.md`, "4.82J's Direct2D drawing", read from `/tenmei/4.82J`,
whose functions carry the names and plates. The operand kinds come from every site in the extracted scripts: every
slot operand is a literal; op `0x386`'s arrays are a float local and two integer locals; op `0x389`'s text is a local
string, a local string reference or a global string; ops `0x38f`, `0x396` and `0x399` take the handle from a literal or
a local.

## 8. What the review changed

An agent reviewed the first draft on 2026-11-30, after the drawing was found to live in a map of its own. Its findings
are folded in above, and the facts it could not check were read in `/tenmei/4.82J` the same day:
- the drawings as a map beside the polygons', with the erase, the clone, the clears, the load and op `0x242` named at
  their port sites, and a made flag, so the records op `0x242` makes do not draw;
- the scale channel in the drawing record, with native's blend of the parameters, read from
  `gfx_object_d2d_transform`;
- the slots read when the snapshot is taken, not when the frame is lowered;
- the glyph rasterizer's source;
- an out-of-range slot halting, the traces' own reporter and their whole text, the texture keys and the image cache,
  every lowering path, the cost, the translation, the acceptance's comparison with native, the layout's metrics, the
  DPI and the line-breaking rules;
- read and settled: the swap and op `0x244` leave drawings; op `0x1f6`, the scene reset and a load with
  `set:CreateObject` bit 1 clear them; the walks mark bit 16; the draw reads no object; the gradient's gamma and
  extension; ops `0x396` and `0x399` make the record.

## 9. What the build found

Built on `feature/tenmei` on 2026-11-30, milestones 1 to 3. Where the build departs from §2 or measured what §3 asks:
- **The snapshot entry carries the layout as made**, not laid-out lines: `D2DDrawingContent` copies the brush and the
  text layout (its text, the format it copied and its box) from the slots, and the lowering lays it out
  (`DirectWriteLayout.Lay`) and keeps the result with the image, both keyed by the content. The layout depends only
  on the record and the rasterizer, so a held snapshot still draws what it showed.
- **The clip is the options' value 2** (`D2D1_DRAW_TEXT_OPTIONS_CLIP`), which §2 calls bit 2. Every one of op
  `0x38f`'s 81 sites passes 0, so it is unexercised.
- **The image covers only what the canvas can show** through the drawing's transform, with a pixel's margin. Under
  SHOWPOP's scale about the screen's centre that is the whole drawing, so the image stays through the animation.
- **A gradient's stops mix with their alpha premultiplied.** Whether native's stop collection mixes so is not
  compared; no gradient is on the opening.
- **The cost.** The opening's drawings are GAMESTART's descriptions, a few lines each. The largest drawing, SELACT's
  and STATUS's vignette (the ellipse of radius 920 with three stops, clipped to the 1600 × 900 canvas), takes 19 ms to
  rasterize once in a Release build (39 ms with the first JIT), and under 1 µs a frame after, from the cache; a
  throwaway timing test measured it.
- **The comparison with native** (§3.5), the opening scenario on both targets with a fresh profile:
  - the scenario cards' main card and SN0000's first page match (whole-screen mean differences 0 and 0.2);
  - hovering チュートリアル's ON shows its description, a centred text layout of two lines, whose ink covers the same
    box on both (x 283 to 626, y 683 to 726) with no shift; the rest is the glyphs' own differences (a mean of 2.8 in
    the box);
  - the GPU renderer draws it with no change;
  - the scenario now clicks GAME START until GAMESTART runs: the title waits in a sleep loop whose position the two
    targets sample on either side of the sleep (native `TITLE@0x16f`, the port `0x172`).
- **Every opcode tenmei's scripts use now has a handler**, which the install intake test asserts.
