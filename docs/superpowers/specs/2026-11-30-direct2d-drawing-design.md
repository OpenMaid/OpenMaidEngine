# Direct2D drawing — design

**Status: proposed 2026-11-30**, under the user's goal of that day ("Let's get tenmei to P3/M3, along with bringing it
into the game database site"), which needs it: 天冥のコンキスタ's scripts draw their menus' text this way. Native's
facts are in `docs/engine-re.md`, "4.82J's Direct2D drawing"; this document holds only the port's side.

## 1. Purpose

AGE 4.82J draws text and shapes with Direct2D and DirectWrite and attaches them to retained graphics objects. 天冥の
コンキスタ uses eight such opcodes at 391 sites in 46 scripts: GAMESTART, FIELD, and the DRAW*, INFO*, SEL* and SHOW*
scripts, which draw every unit name, number and help line of the game's menus. The port has no such drawing, so the
game cannot reach P2, and its menus would be empty without it.

| Op | Port name | Kind |
|---|---|---|
| `0x384` | `create-solid-brush` | slot |
| `0x386` | `create-radial-gradient-brush` | slot |
| `0x387` | `create-text-format` | slot |
| `0x388` | `set-text-format-alignment` | slot |
| `0x389` | `create-text-layout` | slot |
| `0x38f` | `attach-text-layout` | object |
| `0x390` | `attach-ellipse` | object |
| `0x392` | `release-brush` | slot |
| `0x396` | `set-drawing-scale` | object |
| `0x399` | `animate-drawing-scale` | object |

Op `0x30c` (the pad mode) is in the same build and the same boot, but is input, not drawing (§6).

## 2. The design

By layer, as the engine layering spec orders them (`2026-11-12-engine-layering-design.md`).

**Handlers** (`Ome.Engine.Vm`). Ten rows in the handler table. Each reads its operands as native's handler does
(floats through the float fetch, the text through the string reader, op `0x386`'s three arrays through the address
resolver) and calls the graphics native. A refusal native traces (an empty slot, a stop count under 2) goes through
`ReportSkipped` with native's text, and the instruction falls through, as native's does.

**The graphics native** (`Ome.Engine/Natives/Graphics.Direct2D.cs`, `Model/GfxState.Direct2D.cs`).

- *Slots.* `GfxState` gains 10 brushes, 10 text formats and 100 text layouts, as engine values, not device objects:
  - a brush is a solid ARGB or a radial gradient (stops of position and ARGB, centre, origin offset, radii);
  - a text format is its family, size, weight, stretch, style, the two alignments and its line spacing (uniform
    height and baseline, or none);
  - a text layout is its text, a copy of its format's values when it was made (DirectWrite's layout copies them),
    and its maximum width and height. Its lines are laid out once, when first drawn (below).

  An out-of-range slot is refused where native's array access is not checked: the handler reports it and does
  nothing (native writes past the array; no script passes one). The slots belong to the graphics manager, not to a
  scene; whether native releases them anywhere but at exit is not read, so the port keeps them until an engine reset.
- *The object's drawing.* A retained object gains a `Drawing`: its kind (text layout or ellipse), the brush slot, the
  layout slot, the origin or the ellipse, the text options and the stroke. The attach ops create the object as
  native's do. The drawing is part of native's object record, so erase, release and range operations drop it with
  the object. Native's walk also skips a drawing whose record has flag bit 16, which is not read; the port has no
  such flag until it is.
- *The drawing's transform.* The object also gains the drawing's scale channel: its current scale and centre, a
  target, a delay, a duration and a start, sampled on the frame clock with native's linear rule. It follows the
  port's Live2D model channels (`GfxState.Models.cs`), which were read from the same generation of code: it reports
  itself to the effect wait, and the force-complete request ends it. The rotation and translation channels native
  also keeps have no op in tenmei's scripts and are left out.

**Text layout** (`Ome.Engine/Text/DirectWriteLayout.cs`). The port lays a layout's text out itself, with the glyph
rasterizer's advances (`IGlyphMaskRasterizer`, `GlyphRasterPolicy.PortableUnicode`, the format's family at its size
in pixels: Direct2D's DIPs are pixels at 96 dpi). It breaks lines as DirectWrite does for Japanese and Latin text: at
a line feed, at the maximum width between two characters where the Unicode line-breaking rules allow a break (UAX
#14, which DirectWrite follows, with Japanese's line-start and line-end prohibitions), and inside a word only when
the word alone is wider than the line. It aligns each line (leading, trailing, centre; justified as leading) and the
block (near, far, centre) within the maximum width and height, and spaces lines by the format's uniform spacing or,
without one, by the font's own line height. Text beyond the maximum height is drawn, as DirectWrite's is unless the
draw clips (option 2, `D2D1_DRAW_TEXT_OPTIONS_CLIP`, honoured).

**Lowering** (`Graphics.Frame.cs`). An object with a drawing lowers, in its place in the walk, to one texture item:

- The native rasterizes the drawing into an RGBA image on the engine thread: a text layout's glyph masks composited
  with the brush (a solid colour, or the gradient sampled per pixel), or an ellipse filled or stroked with
  anti-aliased edges. The image is the drawing's bounds at scale 1, clipped to the canvas.
- The item's matrix places the image: the drawing's transform, then the origin. Its texture is dynamic, keyed by the
  drawing's content, so the image is made again only when the brush, the layout or the ellipse changes. A scale
  animation changes only the matrix.
- The slots are read when the frame is lowered, as native's draw reads them, so a brush or layout made again shows on
  every object that names it. An empty slot draws nothing, and its trace is reported once per object and slot.

Neither renderer changes: both already draw a texture item. Native draws vector text through the transform, so a
scaled drawing is sharper natively than its scaled image is here; at scale 1, where the drawings rest, the two match
as well as the glyphs do (§4).

## 3. Acceptance

1. Synthetic tests of each handler: slot replacement and release, the operand reads (op `0x386`'s arrays, op
   `0x387`'s spacing rule with and without `set:FontLineSpacePer`, op `0x389`'s `\n`), the traces of empty slots, and
   the drawing's scale channel (delay, linear blend, end, force-complete, effect wait).
2. Layout tests: Japanese text wrapping at the width with its prohibitions, Latin text at spaces, an overlong word,
   line feeds, each alignment, and uniform spacing.
3. Lowering tests on the reference renderer: a text layout with a solid brush at an origin, an ellipse filled and
   stroked, a radial gradient, a scaled drawing, and a slot remade between two frames.
4. `tools/drive/scenarios/tenmei-opening.steps` and the natural boot test reach SN0000's first page on the port, and
   GAMESTART's drawn text sits where native's does in the scenario's screenshots, compared by eye and by
   `reference-diff` where the screens are still.
5. The other games' gates are unchanged: no other game's scripts use these opcodes.

## 4. What this leaves out

- **Pixel identity with DirectWrite.** The glyphs come from the port's rasterizer, not DirectWrite's, so edges and
  advances can differ by a pixel; the layout's breaks follow the same rules and are checked against native's
  screenshots (§3.4). Differences found later go to the game's backlog item, step 8.
- **Native's other Direct2D ops.** 4.82J has more ops in this family (`0x385`, `0x38a` to `0x38e`, `0x391`, `0x393`
  to `0x395`, `0x397`, `0x398`, `0x39a` to `0x39c`) that no script of tenmei's uses, among them what would make a
  kind-2 geometry or animate the rotation and translation. They stay unread and unhandled, as unused ops of other
  builds do.
- **A texture and a drawing on one object.** Whether native draws both, and in which order, is not read; the port
  draws the texture first, then the drawing. No tenmei script was seen to do it.

## 5. Milestones

1. The slots, the handlers and the drawing state, with their tests; the port's boot passes GAMESTART with nothing
   drawn yet.
2. The text layout and the lowering, with their tests; GAMESTART's text shows on the reference renderer.
3. The GPU renderer shows it (expected without change), and the opening scenario is compared with native's.

## 6. Op 0x30c, for the record

Op `0x30c` stores the pad mode (`engine-re.md`, "Op `0x30c` (pad mode)"). It is built apart from this design: the port
keeps the mode in `InputBindings`, op `0x106` answers from it, and with XInput the action poll reads the front end's
pad in 4.82J's numbering. What remains is in the backlog's "The joystick reaches the port in Godot's numbering".
