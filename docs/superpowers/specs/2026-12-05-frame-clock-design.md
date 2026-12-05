# The frame clock and op `0x21b`'s render gate — design

**Status: written 2026-12-05 under the pre-1.0 backlog review's task for the backlog item "The frame clock is sampled at
every frame turn, and op `0x21b` gates no render". Two agent reviews the same day, of the first draft and of its
revision; this version answers both (§11). Accepted by the user on 2026-12-05, with the burst barrier kept and the
build held until after 1.0 (§10). Nothing is built; the backlog item stays open until it is. Branch
`feature/frame-clock`.**

Native AGE samples its frame clock at four places and lets its own tick draw only while op `0x21b`'s flag is set. The
port samples the clock at every frame turn and draws at every turn that has a reason to. This design makes the port's
frame turn behave as native's tick does: it samples, and draws on its own, only where native would.

Native's facts live in `docs/engine-re.md`:
- "Statement blocks", the `0x21b` entry: the gate, the census of stretches with the flag clear, and Kamidori's page
  turn;
- "Shared frame clock and cyclic source-cell cadence": what reads the clock;
- "Service waits end on the engine clock": op `0x21c`'s park.

This design adds the measurements of §4 and the facts of §2.4 and §2.5. Both are written into those sections as well.
Everything in §2 was read in Himegari's image `/v2/range_00400000.bin`, or measured on native with Frida and
`tools/drive.py`, on 2026-12-05.

## 1. Purpose

The backlog item is done when the port meets two conditions:
- it samples the frame clock where native does, and gates its tick render on `0x21b`, with a test;
- a frame-by-frame check against native agrees at a HISTORY view and at a script menu's sleep.

The work lies in the engine natives (engine layering spec, `2026-11-12-engine-layering-design.md`) and names no game.
Every engine build that has been read has the gate (§2.1), so no engine build gets a rule of its own unless milestone 0
(§9) finds one that differs.

## 2. What native does

### 2.1 The tick's gate

`engine_main_tick_with_exception_policy@0x411840` runs one op per pass at run state 0, or one service poll per pass
while something waits. Native checks the gate from `0x411c42`, every pass, under draw mode 1 and when no dialog has
suspended presentation (`presentation_suspended_for_dialog`, `ctx+0x9b240`). The sequence:

1. The pass goes on only if `tick_presentation_enabled` (`ctx+0x99294`, op `0x21b`; read at `0x411c61`) is set, or run
   state has `0x2400`. That is `0x400`, op `0x21c`'s effect park, or `0x2000`, op `0x20f`'s modal movie.
2. Native samples the clock at `0x411c8d`. `frame_timer_current` (`ctx+0x51b64`, the manager's `+0xb550`) moves into
   `frame_timer_previous` (`ctx+0x51b68`), and a fresh `timeGetTime` becomes the current time.
3. Native renders (`gfx_render_frame@0x4820b0`, called at `0x411cdd`) when all of these hold:
   - run state has no `0x1000000` (minimized);
   - no movie wait holds;
   - no statement block is open, or run state has `0x400`;
   - `gfx_dirty_a` (`ctx+0x51b6c`, the manager's `+0xb558`) is 1, or a surface's movie produced a frame.

Draw mode 1 is the Direct3D mode every supported game runs in. Op `0x9` reads the draw mode again (`0x418f50`).

Verita's 4.24N tests the flag at `0x41242e`, as /v2 does. The other engine builds have not been read (§9, milestone 0).

### 2.2 Where the clock is sampled, and what reads it

The clock is sampled at four places, and nowhere else:

| Where | When |
|---|---|
| The tick (`0x411c8d`) | under the gate of §2.1, step 1, at every pass, whether a block is open or not |
| Op `0x20c` (`gfx_op_0x20c_present_frame@0x4174a0`) | only when no block is open; the op then always renders |
| The outermost op `0x1f4` (`0x4173a0`) | a nested open does not sample |
| Op `0x23c` (`0x417580`) | always |

Op `0x222` renders a range with no sample. `gfx_render_frame` does not sample either: it draws with the last sample.

The sampled pair is the retained graphics' clock. The following evaluate at `+0xb550`:
- the cyclic and finite transform channels;
- the colour channels;
- op `0x231`'s source cells;
- the foreground transitions that op `0x21c` waits for.

Op `0x231` raises the dirty flag only when a cell changes between the previous and the current sample. Native makes
that check inside a render: `gfx_object_anim_interpolate@0x473ed0` runs from `gfx_object_composite`, and
`gfx_render_frame` and `gfx_present_object_range@0x482230` clear `+0xb558` and `+0xb560` before they draw. So a cell
change raises the flag for the next pass, and only where something renders.

So while nothing samples, nothing that runs on the clock moves, and nothing raises the dirty flag on its own.

### 2.3 What draws while the flag is clear

With the flag clear and no `0x2400`, the tick neither samples nor renders. Only these reach the screen:
- op `0x20c`, which samples first when no block is open;
- op `0x222`;
- op `0x21c`'s park: run state `0x400` opens the gate. A click under `set:EffectSkipOnClick` that forces the park's
  end renders once more (`0x412463`). A natural end clears `0x400` at `0x4123f2` with no render of its own, so its last
  frame is the tick's last render under `0x400`.
- a modal movie (`0x2000` opens the gate);
- the legacy screen transitions (run states `0x8`, `0x10`, `0x80` and `0x100`). `screen_transition_tick@0x43a7a0` and
  `FUN_00440530` render and present their own frames.

A surface's movie frames reach the screen only through the tick's render, so they freeze too.

### 2.4 The flag's lifetime

- **It starts clear.** `scene_context_init_reset@0x40b3b0` clears it (`0x40b49c`). That function runs when the engine
  is built (`engine_ctx_construct_SYS4422`, `0x413fdd`) and at op `0x9` (`0x4190b9`). A boot therefore runs with the
  flag clear until a script sets it.
- **The reset keeps the clock.** `scene_context_init_reset` writes neither `+0x51b64` nor `+0x51b68`, so op `0x9`
  keeps the last sample.
- **Four sites touch `ctx+0x99294`:** the reset, the tick's read (`0x411c61`), op `0x21b` (`0x4232fc`) and op `0x247`
  (`0x42a5bc`).
- **A save does not hold it, and a load leaves it as it was.** Neither `context_state_serialize@0x40d320` nor
  `save_data_deserialize_and_begin_restore@0x40fd10` is among the four sites. A loaded game therefore runs with the
  value the flag had at the load op, until its script sets it again.
- **Measured after a load.** Native Himegari in a sandbox of its own (`fc3`), through the committed
  `tools/drive/scenarios/himegari-save-load.steps`, with the probe of §2.5:
  - With the menu open (`CHMENU@0x58c`, then `SAVE@0x47a`), the flag read 0.
  - After the menu's load, it read 1, with run state `0xc0000000`, no block, and the pair 2 to 7 ms apart. The shots
    showed the wait icon animating.
  - The save was made inside MENU's save screen, so the restored frames unwind through MENU's exit, whose `0x21b 1`
    (`MENU@0x302`) sets the flag again. `MENU@0x31` clears it only when `system_flow_request` is 1 or 5 and a bit of
    `G[0x665d3]` is clear.

### 2.5 Added facts (2026-12-05)

- **Measured cadence.** A read-only Frida probe read the flag, the run state, the block and the sampled pair every
  50 ms. Native Himegari was idle at AIM's stage-start overlay (`AIM@0xa8`) and then at FIELD's map (`FIELD@0x1029`),
  after the stage's first event. In both places:
  - the flag was 0, the run state 0, no block was open, and `gfx_dirty_a` stayed 1;
  - the sampled pair moved every 50 or 51 ms.

  The source is the scripts themselves: both register a 50 ms mouse callback (`mouse_callback 0x32`, at `AIM@0x177`
  and `FIELD@0x13db`), and both callbacks end in `present-frame` (`AIM@0xb1`, `FIELD@0xb383`). So native draws these
  screens at 20 Hz, all of it through op `0x20c`.
- **WM_PAINT draws nothing new.** `age_main_window_proc@0x486320`'s WM_PAINT calls
  `display_restore_after_minimize_and_present@0x45f8f0` and `wm_paint_redraw_screen@0x4860e0`. Under D3D both only
  present the back buffer again. So the driver's `PrintWindow` capture shows native's last rendered frame and cannot
  make native render.
- **The system scripts present for themselves.** Every script measured that clears the flag and waits outside a block
  either presents through its own callbacks or holds a still screen:
  - HISTORY presents through op `0x222` when it changes;
  - HIDEWIN presents from its mouse callback;
  - 魔導巧殻's MENU presents from a 16 ms mouse callback (`MENU@0x380`, `present-frame` at `0x1fd`);
  - AIM and FIELD present from their 50 ms callbacks.

  The only text wait with the flag clear outside HISTORY is Kamidori's cut page "没。" (`SC2100@0x2725`).
- **The wait indicator keeps a timer of its own.** The ADV wait indicator steps on `adv_wait_indicator_timer`
  (`ctx+0x5f64c`), serviced under run state `0x40000000`, not on the sampled pair. Its new cell reaches the screen only
  through a render.
- **Native takes a movie's new-frame flag at every pass** (`0x405120`, called at `0x411b31`), whether the pass renders
  or not.

## 3. What the port does today

- **The frame turn.** The front end asks for one turn each display frame (`InputAndWaits.RunFrameTurn`). The engine
  thread answers it at its next instruction boundary (`FrameYield`) or when a wait wakes (`InputAndWaits.Blocking.cs`).
- **The burst barrier.** `PresentTurn` presents only while `Presentable` holds: no script runs, or a wait has suspended
  the burst. So the screen sees a script's state only at a wait.
- **The block.** `ConsumePresentationReasons` (`InputAndWaits.Presentation.cs`) withholds while the outermost block is
  open. It lets the frame through when any presentation request is pending, a screen transition runs, or op `0x21c`
  parks (`TransitionWaiting`).
- **The clock.** Every turn that gets past those checks samples the clock: `GfxState.ConsumePresentationReasons(nowMs)`
  shifts the pair to wall time. Op `0x23c` samples too (`Gfx.SampleFrameTime`). Ops `0x20c` and `0x1f4` do not. Op
  `0x9`'s `GfxState.ResetSceneContext` replaces the graphics scene that holds the pair, so the pair reads 0 until the
  next sample.
- **The lowering.** `Graphics.LowerFrame(_clock.NowMs)` evaluates every channel at the wall clock's now, not at the
  sampled time. `Graphics.PresentFrame` (op `0x20c`) seeds and completes the foreground transitions at `NowMs` as well.
- **The flag.** Op `0x21b` stores the flag in the VM's scene (`VirtualMachine.cs`, `TickPresentationEnabled`), and op
  `0x247` reads it back. Nothing else reads it. A root reload clears it with the VM's scene.
- **One kind of request.** `Graphics.RequestPresentation` is a single flag for two different things:
  - native's explicit renders: ops `0x20c` and `0x222`, the end of op `0x21c`'s park;
  - native's dirty marks: text layout, the reveal, the wait indicator, surface writes, a movie's frames, the reset.

  A pending request of either kind lets a frame through an open block.
- **Synchronized requests.** Some waits ask for a frame and then wait until a turn has taken their request
  (`RequestSynchronizedPresentation`: the turn copies `_explicitPresentationRequestGeneration` into
  `_consumedPresentationRequestGeneration`). Today a turn takes the request only when it presents, and every pending
  request presents.
- **Sleeps.** A sleep (op `0xc8`) asks for a presentation (`SleepPresentationFor`) unless a block is open:
  - under 10 ms, an immediate request;
  - otherwise a synchronized one.

## 4. How visible the gap is

### 4.1 Method

Each comparison drove both targets with `tools/drive.py` from the worktree `age-reimpl-frameclock`:
- sandboxes `fc1` and `fc2` on both;
- native on the scratch install, the port a Debug build.

Each target reached the same VM position. Then, with the mouse still, it took a series of shots about 110 ms apart.
Moving the mouse or turning the wheel, then more shots, tested the scripts' own presents.

A scratch script compared each series. For each target, it counted the pixels that changed between consecutive shots.
Across targets, it counted the pixels per shot whose largest channel difference is over 8, with their bounding box.

### 4.2 Results

| Game | Place | Shots | Within each target | Across targets |
|---|---|---|---|---|
| Kamidori | HISTORY over `SC0000@0xdb3`, then a wheel scroll | 24 | still on both, the scroll's frames alike | identical from the second shot (the first native shot came before HISTORY's first present) |
| Kamidori | HIDEWIN (`menu hide`), then a mouse move | 21 | still on both | 0 px |
| Himegari | HISTORY over `SC0000@0xa18`, then a wheel scroll | 19 | still on both | 0 px |
| Himegari | BUNKI's choice in SC0200 (`BUNKI@0x316`) | 15 | still on both | 62 px in every shot, the same pixels (the renderers' rounding) |
| Himegari | AIM's stage-start overlay over FIELD (`AIM@0xa8`) | 20 | FIELD's units animate on both, 600 to 770 px a step | 590 to 950 px: the units' animation phase |
| Himegari | FIELD's map after the event (`FIELD@0x1029`) | 20 | the units animate on both, 140 to 1250 px a step | 820 to 1470 px: the units' phase |
| 魔導巧殻 | HISTORY over `SC0000@0xf9e` | 10 | still on both | identical |
| 魔導巧殻 | HIDEWIN, then a mouse move | 18 | still on both | identical |

In the ADV text waits these screens open from (flag set), only the wait icon animates, at a different phase on each
target: 185 px in Kamidori, 320 to 400 px in 魔導巧殻.

The load of §2.4 was measured on native only. The port was not run there: another session's validation counts every
Godot process on the machine, and asked for none until it finished. §8.2's load scenario runs it on both.

### 4.3 What the measurements say

Nowhere measured does a player see the gap.
- At HISTORY, HIDEWIN and BUNKI, nothing changes between the scripts' presents.
- At AIM and FIELD, the units animate on both targets: native draws them through the callbacks' op `0x20c` (§2.5),
  and the port draws them at its frame turns.

What does differ there is the rate. Native draws at 20 Hz; the port draws at the display's rate. Op `0x231`'s units
change cell every 200 ms, so a cell change shows at most 50 ms late on native, and at most a display frame late on the
port. A shot series taken 110 ms apart cannot see that.

The census in `engine-re.md` lists the other stretches with the flag clear. Most are the same system screens in other
games, and all of them present for themselves. The gap could show only where a script clears the flag, starts
something that runs on the clock, and then waits without presenting. Something that runs on the clock means a
continuous channel, op `0x231` cells, a surface movie, or Live2D and models in the later builds. No retail script
measured or read does that.

So this design does not fix anything a player can see today. It closes a fidelity gap in what the port publishes and
when, which a mod's script, or a game not yet checked, could expose.

### 4.4 The shots

The shots are the game's images, so they stay in `build/games/<game>/drive/{native,port}/shots/`:
- `k2-h*`, `k-w*` and `k-wm*` (Kamidori);
- `h-h*`, `h-hs*`, `fb-*`, `fa-*` and `fi-*` (Himegari);
- `ko-h*`, `ko-w*` and `ko-wm*` (魔導巧殻);
- `ld-*` (Himegari's load, native only).

They are not committed. The scenarios of §8.2 take them again.

## 5. The design

### 5.1 The flag belongs to the engine tick

`EngineTick` owns the flag next to the statement block, in its scene state:
- `TickPresentationEnabled` (get, set);
- `TickPresents` (§5.2).

Ops `0x21b` and `0x247` call it, and the VM's scene loses its field. `EngineTick.ResetScene` clears it with the block,
and that reset already runs at op `0x9`'s reset. The `EngineTick` constructor starts with a fresh scene, so the flag
starts clear. `RestoreStatementBlock`, used after a Lua call fails, leaves the flag alone, as native's block state does
not hold it.

The tick is the right owner. Native's gate is a step of the tick, the same as the block's withholding of delayed
starts. And every reader of the gate (the waits, the frame turn) already asks `EngineTick` about the block.

### 5.2 The frame turn is native's tick, taken once a display frame

Native's tick runs every op. A port frame turn stands for all the ticks native would have run since the previous turn,
and does once what the last of them would have done. A display shows the last frame presented before its refresh, so
one turn per refresh shows what native's window shows.

The turn's gate, in `InputAndWaits.PresentTurn` and `ConsumePresentationReasons`:

```
ticks   = EngineTick.TickPresents and no front-end hold is open
          // flag set, op 0x21c parks or a modal movie plays (§2.1 step 1); a hold closes the gate
if a frame published earlier is not yet taken: end the turn   (unchanged)
if !Presentable: end the turn                                  (the burst barrier, §5.6)
take the request generation                                    (every synchronized request so far is answered, §5.8)
if no front-end hold is open: step the wait indicator on its own clock   (§5.4)
if ticks: sample the frame clock                               (§5.4)
if an explicit render is pending or a screen transition runs: present, taking every pending reason
else if ticks and (no block is open or op 0x21c parks) and a reason is pending: present
else: the reasons stay pending
```

`EngineTick.TickPresents` is `TickPresentationEnabled || parkedOnEffectWait || modalMoviePlaying`. Its inputs are the
waits' own facts: `ParkedOnEffectWait` (`_scene.ForegroundGfx != null`, op `0x21c`) and `_scene.ModalMovieWaiting` (op
`0x20f`). The waits pass them in, as `Service` already takes `parkedOnEffectWait`.

The turn samples before it looks at the block, as native's tick does (§2.1).

A front-end hold (the 終了 dialog, a menu loop, the options panel; `_frontendModalRelease` not set) closes the gate,
because native's modal loop stops its tick (§5.8). The engine is held then, so no new explicit render comes. One asked
for before the hold still presents, as native rendered it at its op. After that the screen keeps the last frame, as
native's does.

Where the gate stays closed, the turn only asks whether a reason is pending. Today `GfxState.ConsumePresentationReasons`
consumes `RetainedMutation` (`GfxState.Presentation.cs:594`) and seeds op `0x231`'s `SrcStart` (`:622`) as it
computes the reasons. The turn that does not present must do neither, so the reasons gain a read that changes nothing,
and the consuming call runs only for the frame that presents.

### 5.3 Explicit renders and dirty marks

`Graphics.RequestPresentation` splits into two calls:
- `RequestRender`, native's explicit renders, which present whatever the flag and the block;
- `MarkDirty`, native's `gfx_dirty_a`, which presents only through the turn's gate.

| Site | Today | Becomes |
|---|---|---|
| Op `0x20c` (`InputAndWaits.PresentFrame`), op `0x222` (`PresentObjectRange`) | request | `RequestRender` |
| The end of op `0x21c`'s park (`Graphics.CommitTerminalSample`) | request | depends on the gate after the park (§5.8): with the flag set and no block open, `MarkDirty`; otherwise a synchronized `RequestRender`, so the park's last frame shows before the burst runs on. Native's last frame is the tick's render under `0x400`, and a forced end renders once more (`0x412463`, §2.3) |
| A screen transition started (`Graphics.StartScreenTransition`) or skipped (`SkipScreenTransition`) | request | `RequestRender` (a legacy transition renders its own frames, the last one included) |
| The driver's `reference-diff` arming (`godot/Main.Compositor.cs:118`) | request | `RequestRender`: the step needs a frame to compare, and native has no such step |
| Surface fills and copies (`Graphics.Surfaces.cs`) | request | `MarkDirty` |
| A movie's frame, its completion and a masked capture (`Movies.cs`) | request | `MarkDirty`; a modal movie opens the gate itself |
| Text layout, reveal, line images and the wait indicator's binds (`TextManager.*`) | request | `MarkDirty` |
| A text wait and the reveal wait (`InputAndWaits.TextWait.cs`) | request | `MarkDirty` |
| A sleep (`InputAndWaits.Sleep.cs`) | request, immediate or synchronized | `MarkDirty`, kept for the burst's state. Native's sleep raises no dirty flag (`engine-re.md`, "Shared frame clock"), so the port may present an unchanged frame where native does not (§7) |
| The scene reset (`InputAndWaits.ResetScene`, `Graphics.ResetScene`) | request | `MarkDirty`; the flag is clear after the reset, so nothing draws until the script draws or presents, as on native |
| The first frame (`Graphics._presentRequested = true`) | request | `MarkDirty`; the window shows the front end's background until the boot's first present or until a script sets the flag |

The waits ask through `InputAndWaits.RequestPresentation` and `RequestSynchronizedPresentation`
(`InputAndWaits.Presentation.cs:56` to `:88`), which send both kinds, so both take the request's kind as a parameter.

Only `RequestRender` lets a frame through an open block. Today any request does, so text drawn inside a block can show
at a wait inside that block. Native shows it only at the block's close or at an explicit present. The scripts that keep
a block open across a wait (ADDEXP, MES, SC0000's control strip) present explicitly or are meant to show nothing
(`engine-re.md`, "Blocks that span waits"). So the narrower rule matches native, and the scenarios of §8.2 check it.

### 5.4 Where the port samples the clock

`GfxState.SampleFrameTime(now)` becomes the only place that moves the sampled pair.
`GfxState.ConsumePresentationReasons` stops taking a time: it computes the reasons from the pair as it stands. The callers:

| Caller | Rule |
|---|---|
| The frame turn | when `TickPresents` holds (§5.2) |
| Op `0x20c` (`InputAndWaits.PresentFrame`) | at the op, on the engine thread, when no block is open, before `Graphics.PresentFrame()` starts, seeds and completes the foreground transitions |
| The outermost op `0x1f4` | in the VM's handler, when `EngineTick.OpenStatementBlock` reports that it opened the outermost block (it returns a `bool` for that). `EngineTick` depends only on the audio native, so it cannot sample itself |
| Op `0x23c` | always, in the VM's handler (unchanged) |
| Op `0x21c`'s park (`WaitForForegroundTransition`) | when the op parks, at the time it started and seeded the transitions (`startedAtMs`), and at the park's end, before `CommitTerminalSample` |

Op `0x21c`'s park stands for native's passes under `0x400`, which sample at every pass. Native samples only under
`0x400`, so an op `0x21c` that finds nothing to park on does not sample: the op decides on the engine clock, as today,
and samples only once it parks. The turns sample between the park's start and end. The park's poll keeps reading the
engine clock, as today: native's poll reads a sample under a millisecond old.

The time is `FrameClock.NowMs` in every case, so the driver's `speed` step scales it as before.

The ADV wait indicator keeps the engine clock (`TextManager.WaitIndicator.cs`), as native's keeps its own timer
(§2.5). `TextManager.UpdateWaitIndicators` runs at every turn that gets past the barrier while no front-end hold is
open, whether the gate is open or not. A new cell binds through `MarkDirty`, so it shows only when the gate lets a
frame through.

### 5.5 The time the lowering and the other readers use

**The pair outlives op `0x9`.** The sampled pair moves out of the graphics scene that `GfxState.ResetSceneContext`
replaces, into state that lives as long as the `GfxState`. Native's pair lives in the manager, which the reset does not
touch (§2.4). Otherwise a root reload would zero it, and the first op `0x222` before any sample would lower every
channel at time 0.

**Every read of `_clock.NowMs` in the graphics and the waits is one of three kinds.**

Render time: these become the sampled current time (`GfxState.CurrentFrameTimeMs`).
- `Graphics.LowerFrame`, at the turn: the backbuffer's snapshot, a render target's snapshot
  (`Graphics.Transitions.cs:95`, `:183`), the channels and cycles, and op `0x231`'s cells.
- `Graphics.PresentFrame` (op `0x20c`): the foreground transitions' start, seed and completion
  (`Graphics.Transitions.cs:108`). Outside a block the op has just sampled; inside one it uses the last sample, as
  native's render does.
- Op `0x222`'s range draw and the surface capture (`Graphics.Transitions.cs:162`): the last sample.
- `Graphics.CommitTerminalSample` (`Graphics.Transitions.cs:130`): the sample the park took at its end (§5.4).
- A screen transition's live source and target frames (`LiveFrame`, `Graphics.Transitions.cs:244`, called at `:276`,
  `:309` to `:310`, `:336` to `:337` and `:369`): they draw the objects, so they snapshot at the sample.

Event time: these keep the engine clock, because native times them from the op or from a timer of their own.
- The screen transitions' start times and progress (`Graphics.Transitions.cs:253` to `:366`, `:448`, and the
  lowering's `TrySnapshotScreenTransition`, `Graphics.Frame.cs:44`, whose progress is computed at `:468`;
  `InputAndWaits.Transitions.cs:180`). Native's `screen_transition_tick` times its own frames. On the sampled time a
  legacy fade with the flag clear would sit at progress 0 for its whole length and then jump to its target, and the
  census finds such fades in Himegari, Kamidori, Verita and 戦女神ZERO.
- Op `0x21c`'s poll and its click skip (`InputAndWaits.Transitions.cs:54`, `:118`) and the park's start mark (`:95`).
- The wait indicator (`TextManager.WaitIndicator.cs`, §5.4).
- Live2D's motion load (`Graphics.Live2D.cs:79`): the time the op ran.
- The scene effects' step, in the lowering (`Graphics.Frame.cs:115`) and in a range's publication to a surface
  (`Graphics.Transitions.cs:188`). Nothing read shows which clock native steps them on. They stay on the engine clock,
  at both sites, until milestone 0 reads it: `_sceneEffectsLastMs` (`Graphics.Scene3DLowering.cs:86` to `:88`) takes
  whichever time it is given, so two clocks would step them backward and forward.

Diagnostics: these read at the sampled time, and change nothing. Today `SnapshotVisibleObjects(now)` seeds a channel's
start on first sight and ends finished channels, so a diagnostic read changes what the next frame shows. The
diagnostics get a read-only evaluation that neither seeds nor ends a channel:
- `Graphics.PicturesOnScreen` (`Graphics.Pictures.cs:45`);
- the timeline's snapshots in op `0x21c`'s park (`InputAndWaits.Transitions.cs:126` to `:128`);
- the driver's reads (`godot/Main.Drive.cs`, §8.2).

**The lowering takes two times.** `Graphics.LowerFrame(sampleMs, engineMs, …)` lowers the objects and everything
drawn with them at the sample: the channels, op `0x231`'s cells, Live2D, the polygons, the Direct2D drawings and the
models. It gives the engine clock only to the screen transition's progress and the scene effects' step, as above.

Live2D's steps already skip a time that has not moved (`LastStepMs` in `GfxState.Live2D.cs:463` and
`GfxState.Live2DCubism3.cs:228`). So a frame lowered twice at one sample steps them once, and while nothing samples
they hold still. The 4.43B models do not have such a guard: each lowering adds current minus previous to the slot's
clock (`Graphics.MeshModels.cs:74`). Each explicit render with the flag clear would add the same stale delta again.
With the flag set, op `0x20c` samples at the op and the turn samples again before it lowers, so the interval before
the op would be lost from the models' clock, though native rendered at the op. So the models step from the sample at
the slot's last lowering, as Live2D does. Milestone 0 reads what native's `mesh_slot_advance_time` does when native
renders twice at one sample, and the port follows it.

Milestone 0 also reads whether native's later builds drive these subsystems from `+0xb550`. If one does not, that
subsystem takes the engine clock in the same change, as a rule of its build.

Today the sampled time and the engine clock differ by under a display frame at every turn. They part only where the
clock is not sampled:
- an op `0x222` present while the flag is clear;
- an op `0x20c` inside a block;
- a screen transition while the flag is clear.

There native shows the channels at the last sample, and so will the port.

### 5.6 The burst barrier stays

Native may render between any two ops while the flag is set and no block is open. The port presents only where a wait
suspends the burst. This design keeps the port's rule, for three reasons:
- **Native's partial frames are short.** A burst's ops run about 0.2 to 0.4 ms apart (`engine-re.md`, "Service waits
  end on the engine clock" and "Fast-forward pace"), and native renders again at the next dirty pass. How long one of
  those renders stays on screen depends on how native presents. `display:PresentInterval` (default `0`) is read at
  `0x4066ec`, but how it maps to the device's present parameters has not been read.
- **The port's would last a frame.** A turn that presented mid-burst would hold the partial state for a whole display
  frame. The port's interpreter is slower than native's, by far in a Debug build, so its turns would land inside bursts
  far more often.
- **The barrier's history.** It answered Himegari FIELD's minimap partial frames and the 2026-07-10 trace of setup that
  ran without a render. FIELD runs with the flag clear, so the gate alone would now hide those frames, but other
  bursts with the flag set would show theirs.

What the barrier loses: in a burst that runs for many frames without a wait, the port shows its end state where native
may show it moving. No retail script measured or read does that outside a block. Milestone 0's probe counts native's
renders inside bursts at run state 0. If that count shows native presenting mid-burst somewhere a player can see, the
question comes back to the user.

### 5.7 The statement block

The block's withholding becomes part of the gate in §5.2: "no block is open or op `0x21c` parks". Its timeline event
`statement-block-presentation` stays. A pending dirty mark no longer lets a frame through (§5.3). A screen transition
and op `0x21c`'s park still do, as now. The block's other readers are unchanged: the delayed audio starts and the
callback deferral.

### 5.8 The waits

**A synchronized request waits for a turn, not for a frame.** Today a turn takes a request only when it presents, and
every request presents. Under the gate a dirty mark may not present, so a wait on one would never end: with the flag
clear, a text wait (HISTORY's own text, the cut page) would loop in `RequestSynchronizedPresentation` until `Stopping`.
So a turn takes the request generation whenever it gets past the published frame and the barrier, whether it presents
or not (§5.2). A synchronized request then means "a turn has seen the burst's state". That is what the waits need: the
frame shows that state if the gate is open, and the reasons stay pending if not.

Every site that waits for a turn:

| Site | Kind (§5.3) | With the gate closed |
|---|---|---|
| A text wait (`InputAndWaits.TextWait.cs:41`) | dirty mark | taken, nothing presents; the page shows at the script's next present, as on native |
| The hidden-window wait (`InputAndWaits.TextWait.cs:149`) | dirty mark | taken; HIDEWIN presents from its callback |
| A sleep of 10 ms or more (`InputAndWaits.Sleep.cs:83`) | dirty mark | taken |
| Op `0x21c`'s start (`InputAndWaits.Transitions.cs:114`, before the park) | dirty mark | when the op parks, the gate opens and the turn presents; with nothing to park on, taken and nothing presents |
| A screen transition (`InputAndWaits.Transitions.cs:178`, `:185`) | explicit | presents |
| A modal movie (`InputAndWaits.Modal.cs:109`) | dirty mark | the movie opens the gate, so the turn presents. Inside a block it would be taken with no present, as native's render waits for the block; no game starts one in a block |
| Op `0x222` (`InputAndWaits.Presentation.cs:98`), op `0x20c` (`:113`) | explicit | presents |

The other waits:
- **Sleep (op `0xc8`).** `SleepPresentationFor` is unchanged: none inside a block, immediate under 10 ms, synchronized
  otherwise. The sleep still suspends the burst, so an explicit present that a callback makes during it shows (FIELD's
  and AIM's callbacks).
- **Text wait.** With the flag set, as at every ADV page, nothing changes. With it clear, the page shows at the
  script's next present, as on native.
- **Op `0xd5`'s timed sequence.** `WaitForTimedCallbackDeadline` already keeps presentation held until the callback's
  op `0x222`, and is unchanged.
- **Op `0x21c`'s park.** It opens the gate (`0x400`) whatever the flag, so effects run as now. It samples when it
  parks and at its end (§5.4). Native's park ends inside a tick and the script runs on in that tick, so the port's park
  does not wait for its last frame today (`CommitTerminalSample` requests one, and the burst runs on). The request is
  taken at the next wait's turn, which lowers the state as the burst has left it. With the gate open after the park,
  that matches native, which renders at its next dirty pass, so the end becomes a dirty mark. With the gate closed
  after the park (the flag clear, or a block open), native shows the park's last frame until the script's next present
  or the block's close, so the port's end render is synchronized there. The burst waits one turn, and only at those
  parks.
- **The front end's modal holds** (the 終了 dialog, a menu loop, the options panel). `FrameYield` holds the engine
  thread at an instruction boundary and keeps serving turns through `WaitModal`, and a wait does the same
  (`InputAndWaits.TextWait.cs:46` to `:49`, `InputAndWaits.Blocking.cs:42` to `:49`). Native's modal loop stops its
  tick altogether, and in full screen it also sets `presentation_suspended_for_dialog`. Today the port's turns go on
  sampling and presenting at a wait, so channels, op `0x231`'s cells and the wait indicator keep moving under the 終了
  dialog. A hold now closes the gate and stops the wait indicator (§5.2), so the screen keeps its last frame, as
  native's does.
- **Fast-forward.** Native's fast-forward branch renders "when tick presentation is on and the frame is dirty"
  (`0x411840`'s plate comment). The gate applies under fast-forward unchanged. The 50 ms limit on synchronized presents
  (`FastForwardPresentationInterval`) applies to the presents the gate lets through. So
  `_lastSynchronizedPresentationTimestamp` (`InputAndWaits.Presentation.cs:87`) is stamped only when the turn that
  took the request presented. Otherwise the turns that take a request with the gate closed would spend the 50 ms on
  frames that never show.

### 5.9 Movies

- **A surface's movie frames** are dirty marks (§5.3). With the flag clear, the surface holds its last presented frame
  until a present, as on native. The census found Arterial's in-block movie starts, which reach the block's close or op
  `0x21c`'s park with no wait. Op `0x21c`'s park opens the gate, so those play as now.
- **A modal movie** (op `0x20f`, run state `0x2000`) opens the gate itself.

### 5.10 Op `0x9`, saves and loads

- **Op `0x9`'s reset** clears the flag (`EngineTick.ResetScene`, already called by `ResetSceneContextForRootReload`),
  and keeps the sampled pair (§5.5).
- **The `EngineTick` constructor** starts with the flag clear. The boot then runs with it clear, as native's does.
- **A save** does not hold the flag: the port's save writes native's container, which has no field for it. No save
  format changes.
- **A load** leaves the flag at its value when the load op ran. The port's numbered load
  (`NumberedRestoreRequestedException`, then `CALLBACK_LOAD`) resets neither the VM's scene nor `EngineTick`'s. The
  scripts then set it as native's do: after Himegari's menu load, MENU's exit sets it again (§2.4), and §8.2's load
  scenario checks that the port reads 1 there too.
- **A quick load** from the scenes' save menu (創刻のアテリアル and later engines) runs with the flag clear, as the
  census found. The restored page's own `0x21b 1` sets it again, as on native.

### 5.11 The renderers

The GPU renderer and the CPU fallback both draw the frame description the turn publishes, and neither reads a clock.
This design changes only when a description is published and which time the lowering uses, so neither renderer
changes. The `reference-diff` gate compares the two on the frames the port publishes, so it still holds.

### 5.12 Layering

- **The VM's handlers** (ops `0x21b`, `0x247`, `0x20c`, `0x1f4`, `0x23c`) call the natives, and keep no state of the
  gate. Op `0x1f4`'s handler samples through the graphics native when the engine tick reports the outermost open.
- **The engine natives** hold the rest: the flag and its reset in `EngineTick`; the gate, the waits' rule and the
  park's samples in `InputAndWaits`; the sample, the pair and the split requests in `Graphics` and `GfxState`.
- **No device** changes.

No game is named. Every build that has been read has the gate. A build found different in milestone 0 gets a rule
declared in its C# engine build, never a check of the build's name.

## 6. What draws while the flag is clear, after the change

| Source | Native | Port, today | Port, after |
|---|---|---|---|
| A retained change (an object's ops) | at the next explicit render | at the next wait's turn | at the next explicit render |
| A continuous channel, op `0x231` cells | frozen: no sample | moving at every turn | frozen: no sample |
| Op `0x20c` | samples (outside a block), renders | renders at the next turn, at wall time | samples at the op, renders at the next turn |
| Op `0x222` | renders at the last sample | renders at wall time | renders at the last sample |
| Text and the wait indicator | at the next explicit render | at the next turn | at the next explicit render |
| A surface's movie | frozen | moving | frozen |
| Op `0x21c`'s park | samples and renders when dirty, under `0x400`; a forced end renders once more | renders | samples when it parks and at its end, renders (the gate opens); its last frame shows before the burst runs on |
| A modal movie | renders | renders | renders (the gate opens) |
| A screen transition | its own frames | its own frames | its own frames |

## 7. Departures

- **One sample per turn.** Native samples at every pass of its tick while the gate is open, often every op. The port
  samples once a display frame. The channels at the render give the same answer either way. The difference is the
  previous sample's age: a probe of the pair reads a small `dt` on native and a display frame on the port (§8.2).
- **Op `0x231`'s cell check.** Native checks a cell change inside a render, and the flag it raises is for the next
  pass (§2.2). The port checks it at the turn, between the previous and the current sample, before it lowers. They
  agree while the clock is sampled at every turn. Where a boundary falls between two samples with no render between,
  native may raise nothing, and the port raises a reason. Milestone 0 probes it on native (a screen whose only motion
  is op `0x231` cells, with the flag set), and the port follows what the probe finds.
- **The burst barrier** (§5.6).
- **Native's renders are immediate; the port's come at the next turn.** As today. Op `0x20c` now samples at the op. With
  the flag clear, the frame then shows the channels at the op's time, as native's does, a display frame later at most.
  With the flag set, the turn samples again before it lowers, so the frame shows the turn's time.
- **Fast-forward's unwaited renders.** Under fast-forward an op `0x20c` or `0x222` within 50 ms of the last present
  does not wait for its turn (`InputAndWaits.Presentation.cs:72` to `:73`). Its render is taken at the next turn, which
  lowers the state the burst has reached by then. With the gate closed, that frame can show changes native shows only
  at the next present. It lasts until the next present, under fast-forward a few milliseconds.
- **A park whose burst opens a block.** With the gate open at the park's end, the end is a dirty mark (§5.8). If the
  burst then opens a block and waits inside it before anything presents, the mark waits for the block's close. The
  screen keeps the park's last turn, under a display frame short of the effect's end, where native shows the end.
- **The sleep's dirty mark.** Native's sleep raises no dirty flag; the port's keeps one (§5.3), so with the gate open
  the port may present an unchanged frame where native does not. Nothing visible differs.
- **A surface movie's new frame.** Native takes the movie's new-frame flag at every pass (§2.5). A frame decoded while
  the gate is closed is dropped as a reason to render, and the surface shows it at the next render for another reason.
  The port's dirty mark stays pending, so the first open gate presents it. A playing movie makes new frames
  continuously, so the two differ by at most a frame's interval.
- **Draw mode.** The port models draw mode 1 only, as today. Native's gate runs only under it (§2.1).

## 8. Checks

### 8.1 Tests

Synthetic scripts and rigs, as in `GfxAnimationTests`, `ForegroundTransitionTests` and `VoiceStatementOpsTests`. The
existing `TickPresentationIsStoredAndQueried` moves to the engine tick's owner. The tests:

- **The flag.** Op `0x21b` sets it and op `0x247` reads it through `EngineTick`. A root reload clears it. A Lua call
  that fails and restores the block leaves it alone. A numbered load keeps the value it had (`SceneReloadTests`).
- **The gate.** With the flag clear, a retained change and a dirty mark publish no frame at a sleep's turn, and their
  reasons stay pending. Op `0x20c` publishes them. With the flag set, the turn at the sleep publishes them.
- **The gate opens without the flag.** Op `0x21c`'s park and a modal movie each let the turn present with the flag
  clear.
- **The block.** With the flag set and a block open, a dirty mark publishes nothing until the block closes, while op
  `0x20c` publishes inside it.
- **No wait hangs.** For every site in §5.8's table, one test with the flag clear and one with a block open. Each
  serves turns from a front-end thread and asserts, with a timeout, that the wait returns.
- **The samples.**
  - With the flag clear, turns leave the sampled pair alone.
  - Op `0x20c` samples outside a block and not inside one, and before it starts the foreground transitions.
  - The outermost op `0x1f4` samples, and a nested one does not.
  - Op `0x23c` samples; op `0x222` does not.
  - Op `0x21c`'s park samples at its start and end.
  - Op `0x9`'s reset keeps the pair.
- **The lowering's time.** A continuous channel presented by op `0x222` with the flag clear is lowered at the last
  sample, not at the clock's now. A legacy fade with the flag clear progresses on the engine clock. A 4.43B model
  rendered twice at one sample, and at op `0x20c` and the turn after it, steps by the time between its lowerings.
- **The park's end.** With the flag clear, a park whose burst changes an object after the park and then waits shows
  the park's end state, not the change. With the flag set and no block open, the burst runs on without waiting a turn.
- **The front-end hold.** With the flag set at a text wait, a hold publishes no frame and leaves the sampled pair and
  the wait indicator alone; after it, they move again.
- **Fast-forward's budget.** Turns that take a request with the gate closed do not stamp
  `_lastSynchronizedPresentationTimestamp`.
- **Diagnostics change nothing.** `PicturesOnScreen` and the driver's busy check, called between two turns, leave every
  channel's start and enable as they were.
- **The wait indicator.** With the flag clear it steps on its own clock and presents nothing; with it set, its new cell
  presents at the next turn.
- **Op `0x231`.** With the flag clear, a cell boundary that passes raises no reason. The next sample after it raises
  one.
- **Sleeps.** A long sleep with the flag clear returns; an explicit present from a callback during it publishes.
- **Fast-forward.** With the flag clear under fast-forward, only explicit renders publish.

The engine now starts with the flag clear, so the rigs that present without a script set it first, or ask for an
explicit render. Among them are `InputAndWaitsTests.cs:323` to `:363` and their kin. The tests that list scene fields
by reflection (`SceneReloadTests.cs:120`, `ProjectBoundaryTests.cs:291`) follow the fields that move. The existing
presentation, transition and movie tests keep passing, or change where they assumed that any request passes a block.
Each such change names the native fact behind it.

### 8.2 `drive.py` checks

- **A new step, `frame-clock`, on both targets.** It reports the flag, whether a block is open, the sampled pair with
  its difference, and a count of renders since the last `frame-clock`.
  - On native it reads `tick_presentation_enabled`, `statement_block_active`, `frame_timer_current` and
    `frame_timer_previous`, at the offsets `vm-map/engine-ctx.toml` gives for /v2, and counts calls to
    `gfx_render_frame` and `gfx_present_object_range`. Another build's offsets and addresses go in its driver profile
    (`tools/drive/<game>.toml`, `[native.engine]`), as `ctx_global` does today. Milestone 5 adds them for the builds the
    scenarios run.
  - On the port it reads `EngineTick` and `GfxState`, and counts the frames published.

  It answers "does the port sample and draw where native does" without a shot. The expectations, from §2.4, §2.5 and
  §4:
  - Idle at AIM and at FIELD: the flag 0 on both, and the pair 50 or 51 ms apart on both. With the flag clear the turn
    does not sample: op `0x20c` samples at the op on the engine clock, and op `0xcd` re-arms the callback as it
    dispatches it (`VirtualMachine.Input.cs:152` to `:156`). A wider difference would show a sample taken at a turn by
    mistake. About 20 renders a second on both.
  - Idle at HISTORY: the flag 0, and no renders until the wheel turns.
  - At an ADV text wait: the flag 1. Native's difference is a few milliseconds and the port's a display frame (§7).
  - After Himegari's menu load: the flag 1 on both (§2.4).
- **The driver's busy check.** `settle` waits on the port while a finite channel runs (`godot/Main.Drive.cs:167` to
  `:168`, `HasRunningFiniteAnimation(NowMs)`), and a channel not yet seeded counts as running
  (`GfxState.Presentation.cs:297` to `:313`). With the gate closed nothing seeds it, and a seeded channel evaluated at
  a sample that no longer moves stays short of its end. Either way `settle` would wait out its timeout where native's
  screen is still. So while the gate is closed no finite channel counts as running; the reveal and a screen transition
  still do. While it is open, the check reads the sampled time. `DriveWaiting.Of` (`DriveModel.cs:72` to `:78`) keeps
  reading a callback's present as the menu's wait.
- **The shot series comparison** becomes a tool, `tools/shot_series_compare.py`, with tests on synthetic images. It
  makes the two counts of §4.1 for a prefix of shots on both targets.
- **Scenarios** retake §4's measurements after the build:
  - Himegari: a new game into FIELD's first event, BUNKI's choice, AIM and FIELD's map, then a save and a load from the
    menu, with `frame-clock` probes (`tools/drive/scenarios/himegari-frame-clock.steps`). The choice loop needs
    "大丈夫", then "説明を終る".
  - HISTORY and HIDEWIN for Kamidori and 魔導巧殻 (`kamidori-frame-clock.steps`, `koukaku-frame-clock.steps`).

  Each is run on both targets, and the result is compared with §4.2 and the expectations above. They take a few minutes
  each and run by hand; no validation gate runs them.

### 8.3 Validation

`validate.py` at `full` for Himegari, Kamidori and 創刻のアテリアル: their boots, their terminal gates and
`reference-diff`. The boots matter here, because the first frame now waits for the boot's first present (§5.3). At
`workspace` for every other game.

## 9. Milestones

0. **Read before building.**
   - Read the tick's gate in every engine build image in the Ghidra project. A build that differs gets a rule in its C#
     engine build (§5.12).
   - Read whether 4.43B's models, 4.60B's and 4.85Q's Live2D, 4.38D's polygons and 4.82J's drawings evaluate at
     `+0xb550`, or at their build's equivalent (§5.5), and which clock steps the scene effects.
   - Probe native's renders inside bursts at run state 0 (§5.6), on Himegari's and Kamidori's ADV pages.
   - Probe op `0x231`'s cell check on native (§7).
   - Read what `mesh_slot_advance_time` does when native renders twice at one sample (§5.5).
   - Record each result in `engine-re.md`.
1. **The flag moves to `EngineTick`** (§5.1), and its tests.
2. **The split** (§5.3). Every site moves to `RequestRender` or `MarkDirty`, and the block lets only explicit renders
   through.
3. **The gate and the samples** (§5.2, §5.4, §5.8). The turn's gate, the sampling callers, the waits' rule and its
   hang tests.
4. **The time** (§5.5). The pair outlives op `0x9`; the lowering takes the sample and the engine clock; the models step
   between lowerings; the diagnostics read without changing anything.
5. **The checks** (§8.2). The `frame-clock` step, the busy check, `shot_series_compare.py`, and the scenarios, run
   against native.
6. **The references.**
   - `engine-re.md`'s `0x21b` entry: the port's side.
   - `vm-map/opcodes.toml`: the port's notes for ops `0x21b`, `0x247`, `0x20c`, `0x1f4` and `0x23c`, then
     `opcodes_build.py --build`. `opcode_flow.py --apply` too, if a handler's waits or exits change.
   - `vm-map/engine-ctx.toml`: names for any field the `frame-clock` step reads that it lacks, then
     `engine_ctx_build.py --build`.
   - The backlog item is deleted.
   - `tools-reference.md`'s "Game driver", and the MCP server's instructions.
   - The status memory and the changelog.

## 10. Questions for the user

1. **The burst barrier** (§5.6). Keep it, with a frame shown only at a wait, as this design proposes? Or present
   mid-burst while the flag is set, as native may?
2. **The fix's weight.** §4 found no visible gap in retail play. Build it before 1.0 for fidelity and for mods, or keep
   the design and leave the item in the backlog until a case shows?

**The user's answers, 2026-12-05,** relayed by the session "Pre-1.0 backlog review". The user accepted the design.
1. **Keep the barrier.** The port presents only at a wait. It does not present mid-burst while the flag is set, since a
   mid-burst frame can show a half-finished state and nothing visible differs. §5.6 stands as written. If milestone 0's
   probe finds native presenting mid-burst where a player can see it, the question comes back to the user.
2. **Build it after 1.0.** The design is kept, and the item stays in the backlog until then. The change reaches the
   frame loop of all 13 games for no visible gain.

## 11. Review

### 11.1 The first review

An agent reviewed the first draft on 2026-12-05, against the port's code and the /v2 image. Its verdict: revise
§5.3, §5.4, §5.5, §5.8, §5.10 and §8, and measure a load. Its 21 findings, and what became of each:

1. **Blocking: a synchronized wait on a dirty mark would hang** while the gate is closed (a text wait, the hidden-window
   wait, op `0x21c`'s start). Confirmed in `RequestSynchronizedPresentation`. §5.8 now has the turn take every request
   it reaches, classifies every site, and §8.1 adds a hang test for each.
2. **"A menu load resumes with the flag clear."** Refuted by measurement: after Himegari's menu load the flag reads 1,
   set again by MENU's exit (§2.4). §8.2's scenario adds the load.
3. **`0x412463` renders only at a forced end**, not at a natural one. Confirmed in the disassembly (`0x4123f2`,
   `0x412463`); §2.3 and §5.3 corrected.
4. **Op `0x9` zeroes the port's sampled pair**, and native keeps it. Confirmed: `scene_context_init_reset` does not
   touch `+0x51b64` or `+0x51b68`, and `GfxState.ResetSceneContext` replaces the scene that holds the pair. §5.5 now
   keeps the pair across the reset, classifies every read of the engine clock, makes the diagnostics read-only, and
   settles the lowering's one time with the subsystems' step guards.
5. **The wait indicator keeps its own timer.** §2.5 and §5.4 corrected: it keeps the engine clock, and only its binds
   are dirty marks.
6. **Op `0x231`'s check runs inside native's render.** §2.2 says so; §7 lists the difference, and milestone 0 probes
   it.
7. **Op `0x20c` must sample before `Graphics.PresentFrame` seeds the transitions, and op `0x1f4`'s sample belongs in the
   VM's handler.** §5.4 corrected.
8. **The front end's modal holds** go through the barrier before the gate. §5.8 and §7 say so.
9. **"Native presents without waiting for the display" had no source.** Removed; §5.6 restates the barrier's reasons
   and what it loses.
10. **The scene effects' clock** has no native evidence. §5.5 keeps them on the engine clock; milestone 0 reads it.
11. **The drive checks** needed a render count, expectations for HISTORY and the load, a 50 to 67 ms band at AIM and
    FIELD, other builds' offsets, and an answer for `settle`'s busy check. §8.2 has them.
12. **Test rigs** must set the flag, and two tests list scene fields by reflection. §8.1.
13. **Milestone 6** lacked the opcode registry and the ctx registry. §9.
14. **`reference-diff`'s arming** is a request too. §5.3: an explicit render.
15. **The sleep's own request** needed a kind. §5.3: a dirty mark, with the departure in §7.
16. **§7's op `0x20c` claim** held only with the flag clear. Corrected.
17. **The flag is read at `0x411c61`**, not `0x411c63`. Corrected here and in `engine-re.md`.
18. **Draw modes other than 1** are not modelled. §2.1 and §7 say so.
19. **"An engine's start"** is the `EngineTick` constructor. §5.1 and §5.10.
20. **Native takes a movie's new-frame flag at every pass.** §2.5 and §7.
21. **`engine-re.md` named op `0x236` for run state `0x2000`.** It is op `0x20f`; corrected there.

### 11.2 The second review

A second agent reviewed the revision the same day, against the port's code, with no part in the first. Its verdict:
revise. It found no wait that can hang under §5.8's rule. Every synchronized site suspends the burst before it asks,
a held frame delays the take by one turn, and fast-forward's limit skips the wait. The explicit sites still present
whenever a turn takes them, so op `0x222`'s capture surface and a screen transition's release stay safe. It found the
design names no game. Its nine findings, each checked against the code and accepted:

1. **Blocking: one time for the whole lowering would freeze a legacy fade with the flag clear**, since the lowering
   computes the screen transition's progress (`Graphics.Frame.cs:44`) and steps the scene effects (`:115`). The scene
   effects would also step on two clocks. And `LiveFrame` snapshots objects at a transition's start on the engine
   clock. §5.5 now gives the lowering two times and puts `LiveFrame` on the sample; §8.1 tests a fade with the flag
   clear.
2. **Blocking: the park's end render is taken at the next wait's turn**, after the burst has run on
   (`InputAndWaits.Transitions.cs:146` to `:151`). With the gate closed, that frame would show changes native shows
   only later. §5.8 synchronizes the end where the gate is closed after the park and makes it a dirty mark where the
   gate is open. §7 lists fast-forward's unwaited renders and a park whose burst opens a block.
3. **The 4.43B models step by current minus previous at every lowering** (`Graphics.MeshModels.cs:74`), with no
   guard. §5.5 steps them between lowerings; milestone 0 reads native's `mesh_slot_advance_time`.
4. **Fast-forward's 50 ms budget** would be spent by turns that present nothing. §5.8 stamps it only on a present.
5. **The front end's modal holds at a wait** keep the port's screen moving, where native's tick stops. §5.2 and §5.8
   now close the gate during a hold.
6. **Op `0x21c` sampled before it knew whether it parks.** §5.4 samples only once it parks.
7. **The busy check** would also count a seeded channel at a frozen sample as running. §8.2 counts no finite channel
   while the gate is closed.
8. **The AIM and FIELD expectation** contradicted §5.4. §8.2 now expects 50 or 51 ms on both.
9. **Two implementation notes:** the turn that does not present must not consume or seed while it computes the
   reasons, and the waits' request calls need the request's kind. §5.2 and §5.3.

No third review was run. Every finding of both reviews is answered where it was placed, and the one finding about
native behaviour that was not accepted (11.1's 2) was settled by measurement.
