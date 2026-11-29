# Drawing 天結いキャッスルマイスター's Live2D models: notes

**Date:** 2026-11-29
**Status:** an investigation the user asked for on 2026-11-29: "Do an investigation into the Live2D thing. It's a
pretty core part of Amayui's look and feel so I wouldnt call us P3 complete without it". This is not a design:
nothing here is accepted, and nothing is built. The user answered §6's question the same day: build the runtime
from the reverse engineering, as OME is built. A design spec would start from these notes and settle the questions
in §9.
**Checked against:** `feature/amayui` at `c7172e23` with the onboarding's uncommitted steps 1 to 3. What native does
was read in `/amayui/4.60B` and is written in `engine-re.md`, "4.60B's Live2D"; this note does not repeat it. The
figures in §3 come from a scratch parser run over the installed game's 335 models. What §4 and §6 say about other
projects and about Live2D's terms comes from their pages, read on 2026-11-29 and linked where used. Paths are relative
to `age-reimpl/`.
**The question:** how can the port draw the game's Live2D models, and what would it take?

## 1. The short answer

- Native draws them with Live2D's own runtime, the Cubism SDK 2.0.06, linked into `AGE.EXE`. The port can neither
  load nor ship anything in its place. Live2D stopped offering the 2.x SDK in 2019, its licence does not allow it in
  an open project, and the only open runtimes for Cubism 2 are translations of Live2D's own code (§4).
- So the port would have its own Cubism 2 runtime, written in C# from what native does, as the rest of the engine
  is. The file format is already read: a parser to the rules in `engine-re.md` reads all 335 models to their end
  marker. The models use a small part of what Cubism 2 can do: two blends, both of which the port has, and 20 warp
  deformers in all (§3).
- Each model would be lowered into polygon items, as the title's leaves are, so both renderers draw it with no new
  renderer work.
- The user decided that the project reimplements the library that the game links in, as it reimplements AGE
  (§6).
- The recommendation (§8) is to build it from the reverse engineering of native's code. Until it lands, the game's
  own option draws still pictures in every place the models appear.

## 2. What the game does with them

The models are on the title (one, `TITLE.MOC`, with a looping motion), in battle (up to three, which slide in with
timed translations), and on the info screens (one). Scripts load a model and its textures into one of ten slots,
attach the slot to a graphics object, set that object's transforms and start a motion. Native draws the model at its
object's place in the objects' order. Every place that draws a model reads the game's option "Ｌｉｖｅ２Ｄ" (global
`0xa9d0`, on by default, kept in the shared profile). With it off, the title, BTL and INFOEN draw a still picture
instead, and so do BTL and INFOEN for a unit with no model. So the game has a complete still-picture path of its own,
made of ordinary picture ops.

## 3. What the models use

From the scratch parser's run over the installed game:

| What | Count |
|---|---|
| Models, all format version 10 | 335 (12,213,018 bytes) |
| Parts | 3,576 |
| Rotation deformers (`BDAffine`) | 4,085 |
| Warp deformers (`BDBoxGrid`) | 20, at most 3 in a model, grids up to 9 by 9 |
| Meshes (`DDTexture`) | 6,686: 227,191 points, 303,897 triangles; at most 62 meshes and 2,930 points in a model |
| Parameters and pivots of a deformer; of a mesh | up to 5 and 243; up to 2 and 63 |
| Meshes that key their draw order; their opacity | 166; 438 |
| Blends | 6,509 normal, 177 additive, none multiply |
| Textures | 437 PNGs of 2,048 by 2,048, one to three to a model |
| Motions | 330 `.MTN` files, Live2D Animator's text format |

What the port would not need for this game: the multiply blend, clipping masks (Cubism 2.1's, which 2.0.06 lacks),
the eye blink (AGE never turns it on), physics (no physics class is linked), and ops `0x34f` (texture colour) and
`0x351` (part opacity), which no script runs. They are cheap to add later for another game or for mods.

The work at a frame is small: at most three models of at most 2,930 points each, evaluated on the CPU.

## 4. The options

**A. Our own Cubism 2 runtime.** It reads `.MOC` and `.MTN`, evaluates a model at given parameter values, and gives
triangles. The rest of this note is about it.

**B. Live2D's SDK, shipped or supplied by the player.** Ren'Py has its users install Live2D's current SDK
themselves (https://www.renpy.org/doc/html/live2d.html), but that SDK reads only Cubism 3 and later. For Cubism 2,
Live2D wrote on 2019-09-04 that "New downloads of Cubism 2.1 products and SDKs are no longer available"
(https://help.live2d.com/en/?p=2495). Since 2021 it has given the download only to holders of a Publication License,
case by case (https://help.live2d.com/en/?p=3997). Its current Proprietary Software License forbids redistribution
under any licence that releases source, and forbids reverse engineering, porting and translating
(https://www.live2d.com/eula/live2d-proprietary-software-license-agreement_en.html). No player could get the SDK, and
the project could not ship it.

**C. An open runtime.** None is independent of Live2D's code:
- live2d-py (https://github.com/EasyLive2D/live2d-py) is "a port of the Cubism 2.X WebSDK", and its pure-Python
  predecessor says its core was "translated from the obfuscated live2d.min.js".
- pixi-live2d-display (https://github.com/guansss/pixi-live2d-display) needs `live2d.min.js` itself.
- live2d-parser (Rust, MPL-2.0, https://docs.rs/crate/live2d-parser/latest) only parses, and only in part.
- D2Evil (https://github.com/UlyssesWu/D2Evil) parses `.moc` under CC BY-NC-SA 4.0, which cannot go into this
  project.

Mochi2D (https://github.com/waifucave/Mochi2D) is a documented clean-room runtime, but for Cubism 3's `.moc3` only.
It is useful as a model of the method (§6), not as code.

**D. Converting the models to Cubism 3 and drawing them with GDCubism.** No converter exists, and Live2D says
`.moc` and `.mtn` "cannot be converted" (https://docs.live2d.com/en/cubism-editor-manual/convert-data-cubism-2-to-3/).
GDCubism (https://github.com/MizunagiKB/gd_cubism) would also need each player to fetch Live2D's Cubism Core under
Live2D's terms.

**E. Still pictures only.** The game's own option does it already (§2). The user ruled it out as the end state.

**F. Calling the runtime inside the player's `AGE.EXE`.** It is 32-bit Windows code on Direct3D 9 inside a packed
executable, and the port is a reimplementation that runs without it. Not an option.

## 5. What our own runtime takes

1. **The reader.** `engine-re.md` gives the stream and each class's fields, and a prototype reads every model. In C#
   it is a decoder beside `Sys4/XMeshDecoder.cs` (the title leaves' `.X` reader). An installed-game gate would parse
   every model of a game that has them, as the script index is checked.
2. **The evaluation.** Parameters give each deformer's and mesh's pivot weights. The deformers are evaluated parent
   first: rotation deformers as interpolated affine transforms, warp deformers as interpolated grids that move the
   points inside them. Then the meshes' points, draw orders and opacities, and the parts' opacities. Native's code
   for it is in a handful of functions (`engine-re.md` names them): the rotation deformer's interpolation (2,940
   bytes), the warp's point transform (3,265), the point interpolation over pivots (2,148), the pivot manager (about
   1,000) and the meshes' slots. Most of the SDK's 72,231 bytes are containers, memory pools and the Direct3D back
   end, which the port does not need. The warp's transform outside its grid, and a rotation deformer inside a warp,
   are the parts to read with most care.
3. **Motions.** The `.MTN` parser; the motion queue's fade-in and fade-out weights; AGE's wrapper logic (a looping
   motion A, a one-shot motion B that returns to A, the fade overrides of op `0x352`).
4. **AGE's side.** The ten slots belong in the graphics native's state, with the ops `0x341` to `0x352`. The object's
   model record already exists (`Model/GfxState.Models.cs`, for 4.43B's ops `0x330` to `0x33e`). It would gain the
   timed transforms that BTL's slides need, and those are 4.43B's too (`backlog.md`, "The models are not drawn
   (AGE 4.43B)"). `engine-re.md` now gives the order in which 4.60B multiplies the record's matrices, and its
   `+0x8` floats as a pivot; 4.43B's code is not compared yet. Native releases the ten slots on a numbered load.
5. **The draw.** Each mesh becomes one `FrameItem.PolygonItem` (`Ome.Engine.Devices/Graphics/FramePolygon.cs`), with
   its texture, its opacity in the vertices' alpha, and the blend `Alpha` (native's normal: `SRCALPHA`,
   `INVSRCALPHA`) or `Additive` (`SRCALPHA`, `ONE`). The lowering would sit beside
   `Natives/Graphics.Scene3DLowering.cs`, in the objects' order, with native's projection and world matrix
   (`engine-re.md`, "The draw").
6. **The clock.** Native times motions on the wall clock. The port would time them on its frame clock, which keeps
   driven runs repeatable and follows the speed step. That is a departure to record in the design.

A possible order, each step checked before the next:
- **M0:** the C# reader, the synthetic tests and the installed-game gate.
- **M1:** a model at rest (default parameters) on the title, compared with native (§7).
- **M2:** motions and AGE's slot logic, so that the title moves.
- **M3:** battle and the info screens, with the timed transforms. Then amayui's P3 check.

## 6. The question for the user (not legal advice)

The project already reimplements AGE from its binary. Live2D's runtime is in the same binary, but it is a third
party's code, and Live2D's terms speak to it:
- Its SDK licence forbids reverse engineering and porting by its licensees (§4, B).
- Its Editor licence (v1.9, §5.1.9) says a licensee "may not use the Output File with software(s) or middleware(s)
  that compete with or could compete with the Software"
  (https://www.live2d.com/eula/live2D-editor-software-license-agreement_en.html). The models are the Editor's output
  files. That term binds the game's makers, who made the models; how far it reaches anyone else is not settled.
- Whether Live2D holds patents that a runtime would touch was not found either way. Mochi2D states that it has
  "taken no legal opinion" on Japanese or US patents
  (https://raw.githubusercontent.com/waifucave/Mochi2D/main/CLEANROOM.md).
- Nothing was found published on cases, or on Japanese law, about reimplementing Live2D's formats.

The project is not a licensee of Live2D's SDK, and it ships no model: the game's data stay out of the repositories,
as they do now.

**The user's answer (2026-11-29):** "I wouldn't super worry about whether we RE or not, and writing the runtime from a
summary of our RE work seems like backwards reasoning as opposed to just building it based on our RE work. We aren't a
licensee, we aren't using the editor, etc. This falls into the same bucket as OME itself in my opinion- there's
nothing legally wrong with reverse-engineering what they did and reimplementing it, but I'm also not going to go fight
a DMCA in court, so I'm fine with building our own based on the RE work."

So the runtime is built from the reverse engineering of `AGE.EXE`, as the engine is, and no clean-room step is
added. Two lines stay:
- No code is taken from `live2d.min.js` or from its translations (§4, C). Those are copies of Live2D's code, so they
  would bring Live2D's copyright into the project's MIT code, under a licence that their translators had no right to
  grant.
- Live2D's name is used only to say which format is read.

## 7. Checking it against native

- **The vertices.** This is the exact check. A Frida session attached late to a running native game (never at its
  start, which trips its protection) would read each mesh's parameter values and the points that
  `live2d_DrawParam_D3D_drawTexture@0x4c3290` draws. The port's runtime, given the same values, should give the same
  points within float tolerance. It does not depend on time, so the wall clock does not matter.
- **The pixels.** `tools/drive.py` shots of the title and of a battle, on both targets, compared as other polygon
  items are. Motions on native's wall clock make the frames differ in time, so a pixel check is of a pose, not of a
  moment.
- **The tests.** Models built in the tests themselves, as the leaves' tests write their `.X` meshes, since the
  game's models cannot enter the repository.

## 8. Recommendation

Build option A from the reverse engineering of native's code (the user, §6).
- The format is read, the models use little of it, and the drawing fits the polygon items the port already has. The
  work is the evaluation, which is a few thousand bytes of native code to describe and port.
- Until it lands, amayui's other onboarding steps can go on: the ops keep their state and draw nothing, the title and
  battles run, and a player who turns the game's option off sees its still pictures.
- amayui stays below P3 until the models are drawn, as the user said.

## 9. Questions a design would settle

- Where the runtime lives, by the engine layering (`superpowers/specs/2026-11-12-engine-layering-design.md`): a pure
  evaluation library, the slots in the graphics native, the lowering beside the 3D scene's.
- The frame clock against native's wall clock (§5, 6).
- Whether AGE draws premultiplied, what a mesh's bit 5 turns off (probably culling), and the 3D camera path of the
  draw (`+0xa5c8`), which amayui may never take.
- Whether 4.43B's mesh models and these share the record's work and land together.
- Whether mods may ship Cubism 2 models of their own. The runtime would read any model, not only the game's.
