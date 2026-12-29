# Backlog

Open work items that nothing else schedules: known fidelity gaps, deferred follow-ups and accepted ideas. Each item
says what is missing, where the evidence lives, and what "done" means. Delete an item in the change that resolves
it; git history keeps the record.

- Direction and phase order stay in `remake-architecture-and-roadmap.md`.
- Future work a design spec accepted stays in that spec, linked from here rather than restated.
- The cross-session status memory points here for open items instead of keeping its own list.

## Engine fidelity

- **Engine shell menu bar: undriven cases, and optional look differences.** The bar, the fullscreen strip and 終了
  come from the shell model, and 設定, ﾊﾞｰｼﾞｮﾝ情報 and 動作環境 are the options panel
  (`superpowers/specs/2026-11-09-engine-shell-design.md`). Every command either game can reach does what native's
  does, the rest are grayed as natively, and the `option` scenarios leave the same `SYS4REG.INI` on both targets
  (`engine-re.md`, "Native menu bar" and "Screen mode"). Still open:
  - Keyboard mode's pointer moves are not driven natively: the driver's posted moves do not reach Windows' menu
    loop. The port moves the selection without opening a dropdown, by Windows' rule. Escape in the loop is modelled
    on Windows' rule too, since the driver refuses ESC on native AGE. The strip's window-menu Move does nothing in
    the port; natively it would start Windows' move loop on the strip.

  Done when each case is driven natively and the port matches, or is accepted here as a gap. Optional, since the
  spec makes pixel parity of the chrome a non-goal (§10): native popups may extend past the game window (the ﾍﾙﾌﾟ
  popup spans x 744..989) where the port clamps them inside it, and so opens the window menu at the bar's top rather
  than one row above; Latin glyphs lack ClearType's exact rasterization; the strip's minimize and restore buttons use
  Windows 10's default hover colours. Out of scope since 2026-11-06: the 設定 radio groups, the right-click ﾒｯｾｰｼﾞ
  popup and 設定 page 101, which neither shipped game can reach (`engine-re.md`, "Native menu bar", "Out of scope").
- **Input-latch cases the port does not model.** The port's latch (`VirtualMachine.InputLatch`) covers effects,
  sleeps, the ops between waits, the coroutine yield, and every consumer and flush point that SC0000 reaches
  (`engine-re.md`, "Effect skipping and the input latch"). Still open:
  - A trigger held during a run-state-`0x400` effect with service-flags bit 0 set, which never polls, is not offered
    to a later effect that polls under `EffectSkipOnClick` 1. The port offers it only to the reveal, the movie, the
    hidden-window wait, the timed sequence and the resumed text wait.
  - The op-`0xd5` timed sequence's poll (`timed_callback_sequence_tick`) is implemented from the decode and
    synthesized tests only. No native run has clicked during a sequence: HISTORY's lasts 50 ms, and the others run
    deep in gameplay (SHOWGROW is the one Himegari sequence with an abort pc).
  - The window procedure's flush. `age_main_window_proc` sets the polling gate on `WM_ACTIVATE` (closed while a
    windowed AGE is inactive) and at the menu loop's end, then calls `input_flush_action_triggers`
    (4.24N `0x487e69`, `0x4885cc`). With a button down that arms the click suppressor, so the click that activates an
    inactive window probably never advances a page ("The click suppressor"). The port models neither the gate nor
    the activation flush. Driving it needs care: the driver keeps native polling while inactive
    (`[native.keep_polling]`), and a port gate would need the same.

  Done when each case is driven natively and the port matches, or the case is shown unreachable in both games.
- **A port exit that ends with an access violation, rarely.** The process exits with `0xC0000005` after its log's
  clean shutdown line, and Windows logs no Application Error event. The saves were written before each.
  - **2026-11-06:** a driven port, on `drive.py port stop`. That session had switched to fullscreen and shown the
    top-edge strip. An injected click had then landed in the side bar outside the canvas: the driver passed
    viewport coordinates as window coordinates, fixed the same day. Seven later sessions exited 0, over stops in
    fullscreen and while windowed and clicks in the side bars. The next start overwrote `godot.log`.
  - **2026-12-05** (the memory check notes' §2.10): a release stopped in the middle of a fight, after Frida had
    attached three times for heap walks. Six more stops at the same place exited 0, with and without Frida.
  - **2026-12-12** (the notes' §2.12): two of 739 release starts of labyrinth that were stopped at the title, with
    no Frida, of two packages; their logs are kept. None of 422 more exits under a debugger did, so there is no
    stack. Those 422 are no evidence that it is gone: at 2 in 739, that many clean exits come 30% of the time.
  - The start that died at the title was a different crash, found and fixed that day (§2.12). Whether its fix
    touches this one is not known.
  - Done when one is caught with its stack, as §2.12 caught the other, and fixed.
- **Sound levels that were never set: what a new player sees (2026-12-12).** With `sound:Volume0` to `Volume3`
  unset (`-1`), Kamidori's サウンド設定 page draws all four bars empty while the sound plays at full level. The user
  saw it on the port, in a manual run whose data folder was a copy of a driver sandbox with the master set to `-1`
  by hand.
  - **The port matches native there.** Native AGE from the same state (the `volcheck` sandbox: the master at 0, the
    others unset) draws the same empty bars, and op `0xc5` gives the script the stored `-1` on both
    (`vm-map/opcodes.toml`). The memory check's branches do not touch these settings.
  - **Not known: whether a real install ever has them unset.** `CONFIG.BIN` has an initialization that sets 10000,
    6500, 5000 and 8000 (the registry's `0xc5` entry); when it runs was not read. The driver's sandboxes keep `-1`
    through their runs, the master apart, which the driver sets.
  - **Not checked: a profile the launcher makes.** Whether it starts with the levels unset, and what the 設定 panel
    and the game's page then show.
  - Where the disc puts a settings file with levels beside the game (空帝戦騎, 峰深き瀬にたゆたう唄 and 魔法が世界を救います！ so far), a new profile starts
    with them since 2026-12-27 (`engine-re.md`, "Saves and settings in 3.32I"). Kamidori's install has no such file.
  - Done when a new profile's first start is compared on both targets, the page's bars and the levels heard, and the
    port's matches native's or the difference is decided. Until then a data folder made for manual play gets its
    levels set.
- **Aspect mode: the unmodelled parts.** The mode-1 calibration of the primary and single-byte fonts, the in-cell
  placement and the surface-text draws are implemented (`engine-re.md`, "Aspect-mode font calibration", "Aspect-mode
  surface text"). Still missing:
  - the `display:AspectMode` setting, which calibrates every face when nonzero;
  - mode 2 (`text_calibrate_mode2_glyph_font@0x451840`), which no shipped game selects;
  - the display scale on the placement (`+0x40c->+0x4e0`);
  - a control byte's blank extent in surface text: native measures it with `GetTextExtentPoint32A`, and the port gives
    it the fallback advance.

  No difference has been seen. Done when `display:AspectMode` and the display scale are modelled or shown
  unreachable.
- **The `0x90`-byte SYS4INI block.** Its meaning is unknown and no consumer is known (OMS spec §13). Revisit only if
  one appears.
- **LZSS encoder parity (optional).** Port saves match native byte for byte except the LZSS-compressed bytes,
  where the encoder's match choices differ. Matching is optional, since native reads both.
- **Resume the Kamidori fidelity sweep.** Since 2026-11-03 the sweep has driven native AGE and the port through
  the same steps (`tools/drive.py`, `rand-seed` before battles) and compared screenshots, VM positions and decoded
  saves, with every difference so far fixed or listed above. Until 2026-11-08 it ran on the translated install's
  4.33F build; since 2026-11-09 it runs on the clean install (4.33G, Japanese UI). It stands on turn 5 of
  蒼月の南湖畔 at シセティカ湖, the third stage, after the water-spirit event. Covered at parity:
  - the title, prologue and first map and battle;
  - 平穏なる採取地 to its clear (採取, DIG, STAGECLEAR) and the chapter scenes that follow;
  - the world map, town, church shop, tavern and workshop scenes, an alchemy craft and the SC1250 delivery;
  - 木漏れ日の深緑地 from turn 4 to its clear on the clean install: battles, both 採取 points, the Shinigami
    event, STAGECLEAR, the rewards, SC0000's chapter scenes and SC0010 through SHOWALLMAP (op `0xfa`'s click wait,
    fixed 2026-11-09);
  - the town's 領主の館 event (SC1150) and 酒場 event (SC1250; its second event-CG display was black on the port
    until SYS4433's op `0x215` rule, fixed 2026-11-09);
  - the town's 広場 event (SC1060), ウィルの工房's events (SC1000 with its 開業成績 settlement, SC6050, SC6100), the
    増築&家具配置 screens and the departure scene (SC1490), 2026-11-10;
  - 一陣の訓練地 to its clear on turn 23: the SC0500 and SC2000 openings, trap and 採取 cards, two vortex seals, a
    locked door, battles with a level-up and enemy-phase counters, healing support, the Earthman scenes (SC4000,
    SC4510), magic attacks, STAGECLEAR, the 素材袋鑑定 appraisal and SC0500's closing scene. Battles end about
    0.26 s sooner on the port (the "Kamidori battles end" item below);
  - back in town, the next ウィルの工房 event (SC1000 from `0x8364`) and its 開業成績 settlement, 2026-11-10;
  - the town's next 広場 event (SC1050) and 裏路地 event (`$1$SC2600`, with SHOWALLMAP), ウィルの工房's SC1020
    event, and 蒼月の南湖畔 turns 1-5: the SC0500 and SC2000 openings, the SC5500 stage events, enemy-phase
    counters with level-ups, attacks, healing support, and money and healing cards, 2026-11-10.

  Since 2026-11-20 the port clears a movie's surface at the movie's end as native does (`engine-re.md`, "Movie
  flags decide the effect wait", "The end of a movie"). Look at the next level-up on both targets: ADDEXP's banner
  is a flags-0 movie, which native's tick clears when it ends while SHOWGROW still runs; before the change the port
  showed its last frame until the script erased it.

  Saves on both targets compare by decoded payload (`Ome.Cli save-diff`, `tools-reference.md`). Clock
  samples, gfx start stamps and save-history globals are expected to differ (`engine-re.md`, "Op 0x216 reads past
  the live surface table" and "Finished channels reset their targets"). Done when the story has been driven to its
  ending on both targets, with each difference fixed or listed here.
- **Triage the opcode revision diff.** `tools/revision_diff.py himegari kamidori` lists 125 differing opcodes and
  26 differing shared helpers (`build/revision-diff/himegari-kamidori.md`), and `kamidori arterial` lists 36
  (`engine-re.md`, "Comparing engine builds"). Only `0x215` (fixed), `0x202` (the same in both) and the 4.33F/4.33G
  pair have been read. Each remaining row is a SYS4 revision change, an engine change outside the opcodes, or tool
  noise. The same triage is the first step for every game added later: diff its engine against the nearest
  profile's instead of playing it through. Start from the shared helpers, since one helper explains many rows
  (layering spec §7.2, §7.8). Each real change becomes a registry fact, a handler variant or a rule in the build's
  definition (spec §7.2, §7.3), or is recorded as unreachable by the port's games. Done when every Himegari–Kamidori row is triaged, with port changes made or listed here and
  native engine changes documented in `engine-re.md`.
- **Kamidori battles end about 0.26 s sooner on the port.** In 一陣の訓練地 (2026-11-10, sandbox k1clean) a battle
  took 10.92 s from 決定 to COMMITBTL on native and 10.66 s on the port. Timed in segments: click to BTL's
  timed sequence (`BTL@0x3c93`) 2.62 s against 2.52 s; from there to COMMITBTL 6.47 s against 6.31 s; COMMITBTL to
  REWARD 0.91 s against 0.89 s. SHOWGROW's level-up fill was visibly later on native too. The sequence itself cannot
  drift: native's `timed_callback_sequence_tick@0x408170` uses absolute `timeGetTime` deadlines, as the port does.
  Both gaps sit around the battle-effect movies: BTL opens them with op `0x236` before the sequence, and after it
  loops on `query-movie-surface-active` (`BTL@0x3d01`) until they end. This machine has LAV Filters installed, whose
  probe native pays on every movie open ("What the open costs" in `engine-re.md`). The probable cause is therefore
  the native environment, not the port. Done when the native driver can refuse third-party DirectShow filters
  (a `combase!CoCreateInstance` refusal of LAV's CLSIDs, as the 2026-11-06 probe did) and a battle timed with it
  either matches or shows a port gap to fix.
- **Revision diff: identify API calls and object layouts.** Windows API calls are facts without identity, so they
  are weak; `tools/frida/map_imports.py`'s RVA→name map (Himegari only so far) could name them per build. Object
  fields are weak because each struct's layout moves on its own; typing the base register (which struct a pointer
  holds) would let them map. Done when either makes a fact strong without raising the 4.33F/4.33G noise floor
  (one differing opcode).

- **The 3D scene's other cases are not drawn (AGE 4.38D).** Left out of the title's leaves by the user's word on
  2026-11-20 ("fine to leave out today but we should make sure we backlog it";
  `superpowers/specs/2026-11-20-title-leaves-design.md` §4 and §7). The rain and the snow DEBUG.BIN builds, and the
  effects in a range present and in a render target's frame, are drawn since (`engine-re.md`, "The 3D scene"). What
  no shipped script reaches is left, for an OMS test script: a point light or a spotlight on the leaves (op `0x32e`
  types 1 and 2), and the effects in a screen transition's source walk and in a movie mask's capture
  (`Graphics.CaptureObjectRange`), whose native walks were not read. Done when each is drawn as native draws it and
  an OMS script shows it on both.
- **What the wipes' and the mosaic's checks against native left out.** The range wipe `0x24f`, the legacy reveals
  `0x26` to `0x28` and the mosaic `0x36` were compared with native on 2026-12-13 (`engine-re.md`, "The range wipe's
  geometry", "The pattern reveals' geometry", "The mosaic transition"). Not covered:
  - A story portrait's range wipe in Kamidori (the helper's nine scripts after SC0010: two portraits and a text
    window on screen). The check ran the helper's chapter card and a portrait-sized picture in its place; no save
    reaches a portrait's wipe cheaply.
  - A reveal or mosaic whose period is shorter than a frame (創刻のアテリアル's `26 2 1 64 0`, 1 ms; its mosaic's
    3 ms): the port shows `elapsed / interval` periods at each of its frames, and how many native's tick has counted
    at each of its frames was not measured. Every measured period was 15 ms or longer.
  - The mosaic's second half (the target coming back) was not seen on native with a picture, only its tick count.
  - The range wipe's captures at a pixel-shader level under 2, and a polygon, model or Live2D record inside a range.

  Done when each is measured, or found not to matter.
- **The frame clock is sampled at every frame turn, and op `0x21b` gates no render.** Native samples the retained
  manager's frame clock (`manager+0xb550`, the previous sample at `+0xb554`), which every retained animation channel
  reads, at four places only (/v2):
  - the outer tick under draw mode 1 (`engine_main_tick_with_exception_policy@0x411840`), while
    `tick_presentation_enabled` (`ctx+0x99294`, op `0x21b`) is set or the run state holds `0x2400`;
  - op `0x20c` outside a statement block (`gfx_op_0x20c_present_frame@0x4174a0`);
  - the outermost op `0x1f4` (`op_0x1f4_statement_block_begin@0x4173a0`);
  - op `0x23c` (`op_0x23c_sample_frame_time@0x417580`).

  The tick runs at every pass of the loop, which runs one op a pass. So while the flag is set, native may draw
  between any two ops outside a block. While it is clear, native draws only at an explicit present, op `0x21c`'s park,
  a modal movie or a legacy screen transition. The flag starts clear, at engine start and at op `0x9`. The port
  samples wall time at every frame turn and draws only there (`GfxState.ConsumePresentationReasons`); op `0x21b`
  only stores its value for op `0x247` (`VirtualMachine.Presentation.cs`).

  The census and drive comparison of 2026-12-05 (`engine-re.md`, "Statement blocks", `0x21b`) settled the cheap
  route. A Kamidori page turn matches native at 110 ms a shot, and its stretch with the flag clear waits for nothing
  outside the page's block. But every game has stretches where the flag is clear and the script waits outside a
  block. Natively the screen stays as the script last presented it there, with its clock stopped:
  - sleeps in the menus the scripts draw (4 to 28 a game);
  - HISTORY's text waits and op `0xd5` sequences;
  - Kamidori's cut page `SC2100@0x2725`;
  - a quick load from the scenes' save menu, in 創刻のアテリアル and later engines. A save does not hold the flag, and
    a load leaves it as it was.

  The design is `docs/superpowers/specs/2026-12-05-frame-clock-design.md`: written 2026-12-05 and accepted by the user
  the same day; nothing built. Its §4 compares frame by frame against native at HISTORY, HIDEWIN, BUNKI, AIM and
  FIELD's map in Himegari, Kamidori and 魔導巧殻. No player-visible difference was found: the scripts that clear the
  flag present through their own callbacks, or hold a still screen. The user's answers are in its §10. The port keeps
  presenting only at a wait. The build waits until after 1.0, because it reaches the frame loop of all 13 games for
  no visible gain.

  Done when the design's milestones 0 to 6 are built after 1.0: the port samples its frame clock where native does and
  gates its tick render on `0x21b`, with the tests of its §8.1, checked frame by frame against native with its §8.2
  scenarios.
- **AGERC's developer scene picker.** Outside the ADV labelled-yield pattern, op `0x140` opens AGERC's dialog 8 on
  native (`agerc_label_dialog_proc@0x10002270`, /support/AGERC.DLL). The titles' debug menus pick a scene with it
  (`"BIN"`, `"SC????.BIN"`; 戦女神ZERO's `TITLE@0x685` and `0x741`, Verita's `TITLE@0x6e3` and `0x86b`), and only a
  mod that opens such a menu reaches it (`modding/games/bg0.md`, "The debug menu"). The dialog works like this:
  - its edit box starts at the name of the entry that operand 4 names;
  - OK answers the index of the entry named in the box;
  - Cancel answers 0.

  Since 2026-12-05 the port refuses it with a compatibility halt whose diagnostic names the picker
  (`VirtualMachine.ControlFlow.cs`, `RefuseDeveloperPicker`; `CoroutineHostModelTests`). Before that, the port went on
  and played the scene id the shared profile kept. The picker itself waits until after 1.0, as decided in the pre-1.0
  backlog review of 2026-12-05. Done when the shell offers it.
- **A voice replayed from History may loop natively.** Op `0x1bd` replays a History voice with playback variant 1,
  which `voice_play_indexed_asset@0x488330` writes into channel 12's sound-buffer state. That is the field
  `sound_buffer_start@0x484270` writes an op `0xb5`/`0xba` start mode to, and `sound_stream_fill_quarter@0x483b70`
  rewinds the decoder at the end of the sound whenever it is nonzero (`engine-re.md`, "Channels 10 to 12" and "SC0000
  native SFX / BGM-fade family"). So natively the replayed voice may play again from its start until something stops
  or replaces it. No native run has listened past a replayed voice's end. The port plays every voice once and only
  keeps the variant (`Audio.VoicePlaybackVariant`; `engine-re.md`, "Retained History record model and lifetime",
  calls its meaning unproven). Done when native is driven past the end of a History replay, with channel 12's state
  read while it runs, and the port plays variant 1 as native does, with `engine-re.md`'s passage saying which.
  AGE 4.45D's code says the same (read 2026-11-26): `sound_stream_play@0x4a5900` keeps the variant as the stream's
  loop flag and `sound_stream_fill_segment@0x4a5150` rewinds on it. Its background voice depends on it: op `0x2f5`
  schedules voice 2 with variant 3 (all 52 sites, in the SP scripts, CONFIG2 and CALLBACK_LOAD), which the tick starts
  with variant 1, so natively it loops until another voice pauses it. The port plays it once and starts it again 300 ms
  after it ends (`engine-re.md`, "The three voices"). A 天秤のLa DEA。 run that holds on an SP page past the voice's end
  would show both.
- **The port's mode-0 alpha is not native's (every build; older than 天秤のLa DEA。's branch).** Native draws a mode-0
  object by its colour's alpha whenever `+0x60` was written: its sprite blends with the colour unchanged and the bind
  leaves `+0x60` alone (`engine-re.md`, "Object blend modes", the restore). The port draws a textured mode-0 object
  opaque unless a fade or a colour written after its bind latched the alpha (`GfxState.Presentation.cs`), a rule
  opcodes.toml's op `0x203` gives for CGs initialised with `0x00ffffff` before their bind. The case it came from is not
  in the record: Himegari's SC0000 CGs that get `0x00ffffff` (`0x323a`, `0x326f` and the like) arm a fade to
  `0xffffffff` first (op `0x202`), so natively they fade in. A restored object now takes the latch, which a load needs
  (La DEA's SAVE rings). Done when a native run shows whether any object given alpha 0 before its bind is drawn, the
  port draws mode 0 by its alpha as native's code does or names the case that differs, and the latches go if nothing
  needs them.
- **The joystick reaches the port in Godot's numbering (older than 天秤のLa DEA。's branch).** The front end passes
  Godot's button and axis indexes (`Main.Input.cs`), which follow SDL's game-controller layout (A, B, X, Y, back,
  guide, start, …; the sticks, then the triggers from 0 to 1), where native reads WinMM's `joyGetPosEx`: the device's
  own buttons (`dwButtons`) and axes X, Y, Z, R, U and V, and a hat as the POV. So a script's button bindings (op
  `0xff`), op `0x2f9`'s six axes and op `0x2fb`'s buttons see another numbering than natively; La DEA's d-pad POV is
  made from Godot's four d-pad buttons. AGE 4.82J's pad mode (op `0x30c`) reads XInput pads instead, in a fixed
  numbering (`engine-re.md`, "Op `0x30c` (pad mode)"). The port follows it in the action poll and op `0x106`
  (`InputBindings.XInputActions`), but no host reports a pad's presence (`IInputAndWaits.JoystickButtonCount` is 0),
  so ops `0x2f9` and `0x2fb` still report none, where 4.82J gives a connected pad's XInput axes and buttons. Done when
  the front end reports a pad as WinMM does, or the mapping is chosen and documented, and reports a connected pad to
  4.82J's two readers, checked with a pad on both targets.
- **4.43B's 音声終了まで待つ writes display:ForceScreen (unverified).** On the ｵｰﾄﾒｯｾｰｼﾞ page, 4.43B's AGERC
  procedure (`0x6ff24880`) also calls the host's `+0xdc` (`0x473390`) on the check's click, which writes
  `display:ForceScreen`; 4.45D's page does not (`engine-re.md`, "魔導巧殻 against 天秤のLa DEA。, triaged", step 7).
  The port writes nothing then. Done when a native 魔導巧殻 run clicks the check and its `SYS4REG.INI` shows whether
  ForceScreen changes, and the port does the same.
- **The models' one-shots (AGE 4.43B).** The port draws 魔導巧殻's models since 2026-12-03 (`engine-re.md`, "The
  models", "The draw"; `superpowers/specs/2026-12-03-koukaku-models-design.md`). It leaves out what no 魔導巧殻 script
  runs: the model one-shots of ops `0x331`, `0x333` and `0x338` to `0x33a` and ops `0x336` and `0x33c`, with op
  `0x242`'s write to the model (`+0x1f8`) and op `0x244`'s restart of a model's one-shots, which read and restart only
  what those ops write. Two cases only a mod's file or script can reach are left too (the spec's §3.7 and §4): a skinned
  mesh draws unskinned, and a polygon at z above 0 drawn after a model is not hidden by it, where native tests the
  polygon's depth. Done when an OMS test script runs the one-shots on both targets and the port's models move as
  native's do.
- **Live2D's multiply blend (AGE 4.60B and 4.85Q).** A Live2D mesh can multiply what is under it: Cubism 2's blend
  and Cubism 3's mesh flag bit 1, which 4.85Q draws with `DEST_COLOR`, `INV_SRC_ALPHA` on the premultiplied colour
  (`engine-re.md`, "4.85Q's Live2D"). The polygon items have no such blend, so the port draws such a mesh with the
  normal blend (`superpowers/specs/2026-12-01-cubism3-design.md` §4). No amayui or labyrinth mesh multiplies. Done when
  the polygon items have a multiply blend in both renderers and a mod's multiplying mesh matches native's pixels.
- **Op `0x345`'s failure box (AGE 4.85Q).** A failed Live2D texture load (no model in the slot, or a texture that does
  not load) shows a message box of the handler's own, 「L2Dテクスチャファイル %s の読み込みに失敗しました。　%x」 captioned
  エラー (`op_0x345_load_live2d_texture@0x45f7f0`), and the script goes on. It is not one of AGE's boxes, the only ones
  the port's front end and driver show, so the port writes the message to its log and goes on. No labyrinth script
  reaches it. Done when the port shows the box and waits for its OK, as native does, and the driver can answer it.
- **GDI's 64-bit curve flattener.** AGE 4.43B's region tests (ops `0x2f0` to `0x2f2`) take an ellipse from
  `CreateEllipticRgnIndirect`, which flattens it with GDI's 32-bit forward-differencing flattener; the port has that
  one exactly (`engine-re.md`, "The region tests"). A quarter whose bounds reach `0x4000` in 28.4, an ellipse 2048
  pixels or more across, goes to GDI's 64-bit flattener instead (win32kbase.sys 10.0.19041, setup RVA `0x1414d0`, step
  RVA `0x140f20`), which the port does not have: it runs the 32-bit steps in 64 bits and marks the region
  `Approximate`. No script of 魔導巧殻 is known to make one; a search radius of 1024 or more would. Done when
  `GdiCurveFlattener` has the 64-bit flattener and matches gdi32 on ellipses past 2048 pixels.
## Robustness

Gaps the 2026-11-10 codebase review found and the fixes that followed it left open. None affects retail scripts.

- **The movie shim configures audio resampling once.** `native/ome_movie_ffmpeg/ome_movie.c` sets up swr when the
  movie opens, from the audio decoder's channel layout, sample format and rate, and a seek only re-initialises that
  setup. A stream whose layout or format changes mid-stream would be converted with the old setup, which can read a
  missing plane. This is inferred from FFmpeg's behaviour; no shipped movie is known to change layout. Done when the shim reconfigures swr when a frame's layout, rate or format differs from the
  last, with a synthesized test stream that changes layout.
- **A driven scenario cannot name a menu's own idle loop by one condition (found 2026-12-02).** A script-polled menu
  loops on a short sleep while its 50 ms mouse callback presents a frame, and the port's driver looks at the engine
  once a frame (`Main._Process`, `DriveServer.Pump`). At a raised `speed` the callback comes round sooner than a
  60 Hz frame, so the engine is found at the callback's present-frame at every look; where the port's frames come
  faster it is found at the sleep too. A wait for the sleep's position (`wait-state top=TOWN@0x2df waiting=menu`)
  therefore passed in most runs at `speed 4` and timed out in one: `kamidori-fixed-floor.steps`, at the step that
  passed in `kamidori-random-dungeon.steps` minutes later. The three scenarios of the mod-stages design now wait by
  `script=TOWN waiting=menu`, which holds at both positions, and no other committed scenario waits for a menu's sleep
  at a raised speed. But `script=` matches any frame of the stack, so it cannot say "this script's own loop" where
  the script is still on the stack under a menu it called: the title's waits stay at its callback's present-frame
  (`top=TITLE@0x9ab`), which every run so far has found. Done when the step language has a condition for the
  innermost frame's script without an offset (the wire's condition, on both targets:
  `superpowers/specs/2026-11-03-game-driving-design.md`), or the port reports one position for a menu's wait, and
  the tools reference says which to use.

- **What the shared profile gains after a save is on disk only at exit.** `SAVE.DAT` and `RT.DAT` (CG and scene
  unlocks, read marks) are written with every numbered save and at a clean exit, as native writes them. A process that
  is killed in between loses what came since the last save. On a desktop that takes a crash; a phone kills a
  background app as a matter of course, so it matters once a port runs there. A downstream Android project flushes when
  the app goes to the background. Done when the front end asks the save native for a flush at such a moment (losing
  focus on a phone, or a quiet moment some minutes after a change), without a write in the middle of a script's own
  save; or it is decided that native's rule stays.

- **Saving over a file that is not this game's save asks nothing.** Op `0x19e` reads the header of the file already in the
  slot, and where that names another game, or cannot be read, native asks first: 「すでにセーブデータが存在していますが、
  このセーブデータはこのゲームのセーブデータではありません。上書きすると他のゲームに影響を及ぼすかもしれません。本当に上書きして
  よろしいですか？」, titled 「セーブデータが不正です」 (`0x47b288` in 3.37C, `0x54c6d8` in 4.15D). No leaves the file and gives
  the script result 1. The port writes over it. A player meets it with a damaged slot, whose save is lost either way, or
  with a file put there by hand. Done when the op asks with that box, in the player's language as the engine's other boxes
  are, and No gives 1.

- **A damaged or overwritten save has little to fall back on.** As native does, the port keeps one `SAVE.BAK`, which a
  load falls back to, and an `RT.BAK` that no load reads; a numbered save has no backup, so one that is damaged, or
  saved over by mistake, is gone. A downstream Android project (Tyranor-Next-AGE, MIT, read 2026-12-23) says it keeps
  the last five complete copies of the save folder with checksums, made as saves are written, and restores from the
  newest good one when a main file is damaged. Done when the port keeps a few recent copies beside the saves, native's
  own files unchanged, and a player can bring one back, the numbered saves included; or it is decided that native's
  backups are enough.

## Architecture

Structural problems the 2026-11-10 codebase review found in `VirtualMachine` (29 partial files), `GodotAdvHost` (6;
lifted into `Ome.Engine` as `EngineHost` in milestone 4 of the design below, and removed in milestone 12) and `Main` (15). A partial class only changes which
file a member is in, so any file can still read or write any field. The review proposed one migration for all of them
(`vm-host-main-restructure-design-2026-11-10.md` at the workspace root, outside this repository); that plan was not
adopted. On 2026-11-12 the engine layering design was accepted instead
(`docs/superpowers/specs/2026-11-12-engine-layering-design.md`): handlers, natives and devices in three projects, and
engine builds declared in one file. Each item below that it covers names the milestone that does it; the others are
still handled on their own. Each change should be behaviour-neutral and pass the spec's acceptance 4: the suite, the
`oms-rebuild` trace gate, the drive scenarios, `save-diff`, and timing or frame-time captures where they apply.

- **No single error path.** The VM reports a fault in several ways: 57 `HaltReason` assignments, `VmHaltException`,
  the native error dialog (`ShowScriptError`), host warnings (`ReportWarning`), and exceptions that end the VM
  thread. The mod linker, the OMS compiler and the CLI each keep their own catch filters. Three of the review's bugs
  were a fault that matched no filter: a halt inside a callback, `ModPackageException` at launch, and a drive command
  that threw. All three are fixed. Done when each layer has one documented fault type that its filters name, and the
  VM turns any fault raised during a step into a halt, with a reason and a trace event, in one place.
- **Modal dialogs are separate fields.** `Main` keeps the 終了 dialog (`_exitConfirmation`), the script error box,
  the question about a save that needs a mod (`_saveNeedsDialog`; `MessageBoxOpen` tests the two boxes together),
  the options panel, the screenshot folder dialog and the full-width editor in their own fields, plus a hold
  counter (`_frontendModalHolds`). Input routing, the drive `dialogs` and `answer` steps and screen-mode changes each
  test the fields: they are used in 7 files. The host's half is done: since engine layering milestone 9
  (2026-11-13) the error box, the diagnostic box and the full-width editor are requests of the shell-services native
  (`Natives/ShellServices.Dialogs.cs`) that `Main` completes and a stop or a reset cancels, where the host kept an
  event and a result field for each. Done when one owner knows which modal is open, and routing and the drive steps
  ask it.
- **`Main` has no seams.** `_Ready` is 542 lines (`Main.cs:76-617`) of flag parsing, session building and wiring, and
  12 files read `_screenWidth`. Launch-flag parsing has its own item under Robustness. Done when startup, the frame
  pipeline and each front-end concern (audio, movies, compositing, the shell, input, driving, screenshots) own their
  fields; `_Process` calls them in an explicit order rather than Godot's node order; and the screen geometry is one
  shared object.
- **The two renderers filter scaled layers differently.** Where a texture item is scaled or rotated, the GPU renderer
  (Godot's linear filter) and the reference renderer (`engine/Ome.Engine/Model/SoftwareAffineRasterizer.cs`: D3D9's
  bilinear with 8-bit weights) differ by a level or two, in fine stripes across the layer. Both blend alike since
  2026-11-25 (`engine-re.md`, "The blend's arithmetic"). Before that, the reference renderer's integer blends, which
  truncated, made it more: on Himegari's page 14 and mid-effect on page 15
  (`tools/drive/scenarios/port/himegari-reference-diff.steps`), a full-screen CG drawn scaled under additive light,
  0.3 % and 10 % of the frame's pixels were more than 3 levels apart, at most 6. On 2026-11-25 every frame of the
  four games' `reference-diff` scenarios that holds a scaled draw is at most 2 apart and none is over the tolerance
  of 3: those two pages, Himegari's game start, Kamidori's field and its 214 scaled map cells, and Arterial's battle
  field and map. Neither renderer has been compared with native's output on a scaled layer. Done when a native
  capture of such a frame shows which filter matches AGE, and the other renderer is brought to it.

## Open Maid Script

- **Record keys and field values by name.** Tables index by number (`unit[761]`). The design goal is
  `unit[緑プテテット]` and id-valued fields by name (`.drop_item[0] = 緑の液`) through enums such as `unit_id` and
  `item_id` generated from the init image, with each table declaring its key kind and each field its value kind,
  as template parameters do (OMS spec §13). Open: names that are not identifiers or repeat
  (`牙コウモリ（牙蝙蝠/ニュクテリス）`), qualifying members of different enums that share a name, and translations
  that rename entries. Done when both games' registries generate the enums, the decompiler prints keys and
  values by name, and both games still rebuild byte-identically. A record that a mod adds would be a name of the
  same kind whose number the port supplies (`superpowers/specs/2026-11-28-named-records-notes.md` §8; notes, not
  accepted).
- **Compiler warnings.** Two of the five §8.2 warnings are missing: an implicit string↔number conversion, which needs
  a type checker, and an `atomic` body that contains a wait (OMS spec §8.2). The compiler reports the other three
  through `OmsWarning`: an opcode no corpus executes, a division by a constant zero, and a recursive call over bound
  parameters. Done when both are reported, each with a test.
- **Whole-script rebuilds drift saves.** `oms-compile` re-derives T1/T2/T3, so old saves can drift on a rebuilt
  scene. Fragments keep tables stable and are the save-safe route; a `replace/` script built from edited source does
  not. Done when whole-script compiles can keep the base's table order (for example from the sidecar).
- **Prelude coverage.** About 2.4k dialogue pages stay core statements: pages that interpolate `GS[…]`, carry
  furigana or span several rows. A scene-skeleton template would also replace the copied skeleton in
  `example.prologue`.
- **Arterial's unbalanced `atomic`.** `TALENTEFFECT.BIN` opens an atomic section (op `0x1f4`) inside one
  `if (G[0x36e6] & 1) != 1` block and closes it (op `0x1f5`) inside a later one, so the core decompiler cannot nest it
  and leaves the two as `@op` statements: `raw-statements=2` at the core and idiomatic levels and their fixed points
  (the round trip stays byte-identical). Arterial has no corpus tests in `OmsCoreTests`, which hold the other three
  games to zero raw statements, and its core temporary overrides (50,075, 8.3% of the folded instructions, 2026-11-25) are
  above the tests' 5% bound. Done when such a pair prints as source (a structured form, or a language form for an unbalanced
  section), and Arterial has the four corpus tests.
- **Allocator residue (optional).** The remaining temporary-slot overrides (OMS spec §13) and Kamidori's explicit
  `L[0x0]` in `place_scene_background` (394 sidecars) only matter for sidecar-free byte identity.
- **The `extended` compile mode.** The language design gives each target a mode (OMS spec §3.3). Under `extended` a
  unit may use engine extension opcodes, at `0x10000` and above, through a generated `abi.ome` module (§9.4); its new
  scripts get virtual identities the engine owns; and its unpinned globals live in engine-owned, namespaced mod state
  (§9.2). None of it is built. `Ome.Script` has no mode, and a manifest's `target = "extended"` only marks a package
  that the port alone runs (`ManifestReader`, `ModeCheck`). The loader spec leaves the mode out of version 1 (its §1)
  and does not list it as future work (its §12). Lua has since taken most of its purpose: mod state is `maid.state`,
  and logic beyond the AGE ABI is a handler. Still without a route: bytecode that calls the engine or a Lua function
  (Lua spec §16, "Calling Lua from bytecode"), and how mod state that OMS can reach would meet the save (OMS spec
  §13, "Extended mod-state model and its save interplay"). Notes toward that design, not accepted and set aside by
  the user on 2026-11-25, are `superpowers/specs/2026-11-25-engine-extension-notes.md`: functions a script can call,
  an extension registry for engine services, and port cells above the game's banks. Done when a design note settles
  which of the three parts are still wanted beside Lua, and each one kept is built with a gate while each one dropped
  is recorded as dropped.

## Mod loader and modding

- **Mod-owned globals.** `global` declarations must pin a cell (`@ address`). The linker-allocated and `saved`
  globals of the language design (OMS spec §5.2, §9.2) are not implemented, and which cells are free (and which a
  save keeps) is open (§13). Mods pick unused cells by hand meanwhile (`docs/modding/oms-language.md`). For
  `extended` mods, the engine extension notes' port cells would allocate above the banks instead
  (`superpowers/specs/2026-11-25-engine-extension-notes.md` §6; notes, not accepted). Done when the linker allocates
  mod globals per profile from evidenced free cells.
- **Named records: ids for the records mods add (the user, 2026-11-25).** A data file names a record by number, and
  nothing hands out free ids between mods (data patches spec §1.5), so two mods that each add a unit must each pick
  an id by hand. The user proposed that a mod name its record and the port give the name an id, once for a profile.
  The loader already allocates selectors this way (mod loader spec §6.2). Notes toward a design, not accepted, are
  `superpowers/specs/2026-11-28-named-records-notes.md`: the name's form, which ids are free, how a data file, a
  script and a Lua mod use a name, and the open choice between the base mod's Lua, the user's lean, and the loader.
  Its first step is to show by hand that a new record works at all in one table of one game:
  `example.kamidori-random-dungeon` (2026-12-01) adds five stages to Kamidori's `stage_catalog` at ids and floor
  numbers picked by hand (46 to 50), and they work through the stage list, the field and saves. It also wanted an
  id it could not get: a story flag of its own, for a reward row that pays again for each new layout and not for a
  withdrawal (its README, "Limits"). `example.kamidori-crossover` (2026-12-02, in `oms/examples/crossover/`) adds two
  partners to Kamidori's `unit` table at ids 53 and 54, picked by hand among the ids below 100 that UNITECH takes, with
  voice settings 33 and 34, profiles 60 and 61 and five class-change state columns, all picked by hand too: they join,
  fight, level and save (`kamidori-data-tables.md`, "A partner a mod adds"). Its join scene, MEET, takes decision and
  story flag 0x2500, picked by hand too among the ids no script of the game uses. Done when a design
  settles the notes' questions and two mods that each add a record to one table run together, with each record's
  id kept across launches and saves.
- **An inserted instruction does not name its mod.** For code a patch inserted, a Lua frame, a handler's error report
  and the trace give the offset in the linked script and every mod that patched that script, not the one mod that
  inserted the instruction (Lua spec §8.1, "Positions"). The applier knows the owner (`OmsPatchProvenance.Plan`); the
  link cache keeps only where the base instructions went (`ScriptOffsetMap`). Done when the cache keeps each inserted
  run's owner, and `vm.frame`, an error report and `--lua-trace` name that mod, with a test over two mods that patch
  one script.
- **Package size limits are provisional.** A package may hold 65,536 entries, 1 GiB an entry and 8 GiB in all, and no
  entry may expand past 1 MiB at over 200:1 (`PackageLimits`; loader spec §11). They were set before any real package
  existed, to admit a full voice or CG replacement and stop a decompression bomb, and the spec says to revisit them
  once real packages exist. Done when a package of that size has been built and loaded, with its link time and memory
  noted, and the limits are kept or changed on that evidence. The memory check's `memory` drive step (Platform and
  project) would read the memory.
- **A dev mod that stops the title's idle opening movie.** Kamidori's title leaves for `OP.BIN` once its idle
  count `L[0x29]` passes 100 while sound channel `0xb` is silent (`TITLE@0xd7`..`0xf1`). Callback slot `0xa`
  (`label_254`), the slot `dispatch-joy-callbacks` runs when no action is held, adds one every other 50 ms mouse
  tick, and a hover change resets it. So the title gives way to the movie after about 10 s without a hover change.
  Himegari's title has the same exit at 460 counts (`TITLE@0xd7`, `L[0x29] > 0x1cc`), about 46 s. A driven session
  or a person looking at the title that long finds the movie playing, and the next click skips the movie instead of
  pressing a button. That happened during the title-hover measurements (`../oms/examples/mods/README.md`,
  `example.kamidori-title-hover`). Done when a committed native-target mod removes that exit on each base it
  supports, so it runs in the port (`--mod`) and through `omp export` on native AGE. It is for development, so it
  goes outside `mods/`, which `Ome.Mods` embeds whole.
- **`kamidori.stage.loaded` is not raised at INIT2's rebuild of a floor.** Read from the disassembly, not run. At
  the load of a save made on a floor INIT2 runs the stage's loaders itself when `party_on_field` (`G[0x428c]`) is set
  (`INIT2@0x274`..`0x2b0`; FIELD sets it on entering a floor, `FIELD@0x1fd`). FIELD runs the loader chains again, and
  reaches the point `kamidori.stage.after_loader` (`FIELD@0x527`), only when `field_map_continue_mode` is not 1
  (`FIELD@0x4c9`). In ordinary play on a floor the mode is 1 (`FIELD@0x144d`), and FIELD's own save command sets it
  to 2 around `SAVE.BIN` (`FIELD@0x28cb`..`0x28d8`), so a save made with it loads with 2 and the event is raised
  (driven: `../tools/drive/scenarios/port/kamidori-stage-enemies.steps`). A save made on a floor by any other route
  would load with the mode at 1 and INIT2's run alone. Since `kamidori-base` 1.4 that run raises
  `kamidori.stage.layered` (`INIT2@0x2b3`), where a data file's stage part is applied, so a data file and a handler
  on that event are not missed. A handler on `kamidori.stage.loaded` still would be: the event means the played
  stage's entry, and a handler that draws at random there must not run at every run of the loaders. Not known:
  whether the game offers such a route (the menu of an event scene during a floor, for one). Himegari's INIT2 runs
  no stage loader. Done when a driven run shows that no such save can be made, or shows one, and the game guide then
  says what a handler on `kamidori.stage.loaded` does about it.
- **A whole stage as data, and events at every run of the loaders, are Kamidori's alone (2026-12-02).**
  `kamidori-base` 1.4 raises an event after every run of the map's and the stage's loaders and has tables for a whole
  stage (`superpowers/specs/2026-12-02-mod-stages-design.md`), so one data file adds a fixed floor
  (`example.kamidori-fixed-floor`). The other base mods were left as they were. Each applies its scope's part at one
  event of the played stage, floor, map or battle field (`<game>.stage.loaded` and its like), and none has been
  surveyed for the four things Kamidori needed: every script that runs the scope's loaders (a preview, a party
  screen, an information screen, the boot's rebuild at a load), with a point after each; which cells the loaders
  leave to a stage they do not know, so that a table holds each; whether the map lies in the saved prefix and its
  loader writes it whole (`saved = "as_built"`); and what a save keeps by the stage's id. Himegari's INIT2 runs no
  stage loader, and its base mod has `stage_goal`, `stage_object` and `stage_map_texture` under the stage scope but no
  header, party tiles or map. Done, for a game, when its guide says where its loaders run, its base mod raises an
  event at each, and a data-only example adds a stage, floor or map that a driver scenario shows on every screen
  that reads it and after a load.
- **A `<game>.tables` file says a shared record once for each id (found 2026-12-02).** A record is named by its
  id, and the format has no way to give several ids one record. `example.kamidori-random-dungeon` adds five stages
  with the same objective texts, reward rows, backdrops and rules, so its `stages.toml` holds each five times: of a
  stage's seven records there (a header, two objective panels, four reward rows) six are the same in all five
  stages, and the header differs in its description alone. A mod that adds many stages, units or items of one
  mould writes such a file with a script, or keeps the mould in Lua, which is what the data tables were to spare it.
  Done when a design
  says how a file gives one record to several ids (a key that lists ids, or a named record others start from) with
  the link report still naming each cell's writer, or records that the format stays as it is and why.
- **A data file cannot say that a save needs its mod (2026-12-02).** A mod with Lua marks a save as needing it
  (`maid.save.needs_mod`, `docs/modding/lua.md`, "A save that needs your mod"), and a load without the mod then
  asks first, naming the mod. A data-only mod has
  no Lua, so a save made on `example.kamidori-fixed-floor`'s stage and loaded without it still stops at the game's
  error box (`SETMAPTEX@0x7`). The base mod could mark such a save for the file's mod, since it knows which stages a
  file adds, but a mark names the mod that sets it, and a base mod is always there. Done when a design says how a
  mark is set for another mod (or how a data file declares the state its saves need it in), and a save made on the
  fixed floor warns by the example's name when loaded without it.
- **Accepted future work** in the mod loader design (`superpowers/specs/2026-11-03-mod-loader-design.md` §12; its
  launcher is built: `superpowers/specs/2026-11-15-launcher-design.md`, `launcher/`):
  - mod-owned sites (patching another mod's inserted code);
  - mod merging;
  - precompiled new scripts.
- **The link report misses an overlap through an old name.** A record table or a field the registry renames keeps its
  old name (a `[[table]]`'s `aliases`, its `[table.field_aliases]`), and a `<game>.tables` file may still write it:
  the applier writes the cell the current name does and logs the old name (`superpowers/plans/2026-11-18-data-patches.md`
  §9.1; `mods/ome-records/lua/init.lua`). The report compares the documents' paths as text (`ModLuaLinker.KindLines`,
  data patches spec §5.7), so a file that writes `units.12.experience_reward` and another that writes
  `unit.12.experience_reward` set one cell with no shared-path line (`modding/data-files.md`, "The report"). No
  registry has an old name yet. Done when the report reads each kind's old names from its owner (the record map, or a
  list the kind declares), lists such a pair as a shared path under the current spelling, and a two-mod link test shows
  it.
- **Nothing bounds a Lua mod's memory.** The Lua scripting spec states it (§15: "a managed interpreter has no hard
  memory cap, so a mod can still exhaust memory"), and so does `modding/lua.md` ("Errors and budgets": "a mod can use
  up memory"), but neither §16's future work nor this list holds it. Lua-CSharp's API has nothing for memory or for
  string length (`superpowers/plans/2026-11-14-lua-scripting.md` §2; its 0.5.8 assembly names no allocator hook or
  memory limit, read on 2026-11-19), and the user's acceptance of 2026-11-14 in that plan's §3.4 is for the pattern
  functions only. The instruction budget
  bounds a call's work, not what it allocates: a loop that fills a table stops at its budget with what it built still
  held by the mod, and one library call (`string.rep` with a large count, a long `table.concat`) allocates between two
  of the count hook's checks (`LuaModSession.HookInterval`, every 1,000 instructions). Spec §15 lists string length
  among the bounds, and the runtime has no such check. `maid.state` is bounded when a save captures it
  (`ModLimits.StateCharacters`, `LuaStateCodec`), not while it grows. A data file's view is bounded by its document's
  size (`DataBounds`), and a delivery's journal by the cells it wrote (data patches plan §12.6). A possible bound: the
  count hook reads `GC.GetAllocatedBytesForCurrentThread` and stops a call past an allowance, as the budget does, with
  the string functions that build a long string checking the length they would make. Done when a bound is built and
  measured against the base mods' largest delivery and a runaway handler, or the owner accepts the gap and spec §15's
  successor says so. The memory check (Platform and project) would measure the base mods' Lua state over long runs.
- **The link cache does not follow the text linker's scan of every script.** An entry records the base scripts its
  link read through `ModLinkBase.ReadScript` and is a miss when one changes (data patches plan §12.6), but the text
  linker scans `ModLinkBase.InstalledScripts`, every script of the install, to say which catalog entries reach no text
  (`ModTextLinker.BaseText`). Only the report's lines come from it, so a cached report can count misses against
  scripts a fan patch has since changed. Done when the scan's scripts join the entry's record (or the key) at a cost
  measured on a full install, or the gap is accepted here.
- **Accepted future work** in the Lua scripting design (`superpowers/specs/2026-11-10-lua-scripting-design.md` §16).
  The UI and settings items below are two of its entries; the others are kept there only:
  - Lua that waits, and queued script calls;
  - calling Lua from bytecode (see also the `extended` compile mode, under Open Maid Script);
  - `maid.audio` and `maid.assets`, and profile state;
  - write groups and pattern selectors;
  - hooks on another mod's code (with the loader's mod-owned sites, above);
  - a debugger, and outside capabilities.
- **Asset recipes in a release: a mod that makes its assets from another installed game (the user, 2026-12-02;
  held until after 1.0, 2026-12-03).**
  - **Today.** `tools/asset_recipe.py` builds a package's `assets/` from a recipe that names another game's files and
    how to convert them (copy, colour key, crop, scale, canvas, fade, cut, mirror, plate, panel; `tools-reference.md`).
    So `example.kamidori-crossover` ships only its `recipe.toml`, and the player's own Himegari supplies the pictures
    and voices. The tool needs a checkout, Python with Pillow and a built `Ome.Cli`, so a player with a release cannot
    run it. It stays as the experiment's tool until this item is done.
  - **The design.** `superpowers/specs/2026-12-03-asset-recipes-design.md` standardizes the tool. It was written
    2026-12-03 from the notes `superpowers/specs/2026-12-02-asset-recipes-notes.md`, and an agent reviewed it. It is
    not accepted, and its §12 holds the choices left open.
  - **Why it waits.** On 2026-12-03 the user set finalizing the design aside until after a 1.0 release. It is a fair
    amount of work, and much of it has to be tested in practice. With a single crossover between two Meister games,
    the format could fit Meister to Meister and not a conversion into another kind of game.
  - **When to reopen it.** After 1.0, once players' mods show what people do with it, and once a few more cross-game
    mods exist to test the steps against, some of them into games unlike their source.
  - **Done when** the spec, revised against those mods, is accepted and built (its §11), and the Python tool is
    retired.
- **A devkit for mod authors.** Writing a mod takes the command line and the port's flags: `omp check`, `build`,
  `export`, `explain` and `lua-stubs`, the `omp text` commands, `oms-patch --fingerprint` and `oms-decompile`, and in
  the port `--mod`, `--lua-dev` (the writes a mod does not declare), `--lua-trace`, `--lua-reload`, `--text-log`, the
  Lua console and the page locator (F2, F3). `modding/cli.md` and `modding/lua.md` document each, but an author has
  to know them all and read their output as text. A GUI devkit would put the common work in one window: start a mod
  folder, fingerprint a script and start a fragment at the page the locator names, check and build with each mod's
  report shown, list a Lua mod's writes beside its `[lua] writes`, export for native AGE, and run the port with the
  authoring flags while showing its logs (`diagnostics/lua.log`, the trace). It would drive the same commands and
  files, as the launcher drives the engine (`launcher/`, launcher spec §5.1), and may share the launcher's Avalonia
  shell (`launcher/Ome.Launcher`): the launcher serves players, the devkit authors. Outside the repository it uses
  the mod commands a release carries (the first item of this section). An editor extension (VS Code, say) is the other form to weigh, instead of the
  application or beside it: it could bundle OMS language support (highlighting, the modules' names, the compiler's
  errors in place), run the commands from the editor, point lua-language-server at `omp lua-stubs`' definitions, and
  open a game script (`.BIN`) as its `oms-decompile` text. Done when a design spec settles the form (an application,
  an extension or both), its scope and its toolkit, and a first version covers check, build and a port run with the
  authoring flags.
- **An Original mode for profiles: Play runs the game's own AGE instead of OME.** The user proposed it on 2026-11-16, to
  sanity-check the port against the original from the launcher. They left it out of the launcher's first version,
  so as not to turn the polish round into UI work (launcher plan §10).
  - **The modes:** Extended and Compatibility stay as they are (launcher spec §6), and Original is a third. It needs
    the install's AGE executable, and most settings are off in it.
  - **What a native run uses:** AGE reads and writes its own `SYS4REG.INI` and saves, by its `USEAPPDATAFOLDER` (the
    install folder or `%APPDATA%\Eushully\…`), not the profile's. No mods apply, nothing reaches the engine log, and
    it is Windows only.
  - **The name:** Original, stored as `mode = "original"` (the user's choice, 2026-11-16). Compatibility keeps
    `native`, which matches the package manifest's `[game] target = "native"`, the stack native AGE can run.
    The launcher already says "the original game" for AGE's own saves.
  - It changes the modes the user decided (spec §15.1).
  - Done when a short design note settles what the mode turns off, where its saves are shown, and how the launcher
    starts and waits for AGE, and the launcher builds it.
- **A hook point survey for each game.** Each base mod raises seven events: the experience award,
  `<game>.data.layered` and `<game>.data.ready` at boot, and the four stage events around FIELD's walks of the stage chains
  (`superpowers/plans/2026-11-14-lua-scripting.md` §11). The appends register handlers in many more chains, each a
  place Eushully's own extensions hook: Himegari's class change, SCJUMP and information messages; Kamidori's 18 32-slot
  chains (`kamidori-data-tables.md`, "Hook chains"), among them the shop, costume sprites, CG substitution and the
  stage flags. Done for a game when a session has surveyed its chains and other natural extension points, and the
  base mod raises an event at each that has a use, with its fields named in the registry and a test that it binds on
  every install the game guide lists. Repeat for each game the engine adds.
- **More base mod helpers.** Each base mod has one helper, `give_item` over ADDITEM (`mods/<game>-base/lua/`;
  plan §9.3). The check ahead found more wait-free scripts in both games (plan §9.2: 22 of 27 probed in Himegari, 30
  of 44 in Kamidori), most of them battle arithmetic (`CALC*`) or map and unit edits (`SET*`, `DEL*`) that read
  their arguments from cells nobody has named yet. Done for a script when its argument and scratch cells are in the
  registry with evidence, its base mod's helper sets and puts them back, and a test runs it on the game's own
  script.
- **A UI for Lua mods.** A mod cannot show the player anything but a log line, and the status line's notice belongs
  to errors; it cannot open a window or ask a question. The Lua spec leaves `maid.ui` as future work
  (`superpowers/specs/2026-11-10-lua-scripting-design.md` §16, "Engine services"). The way is not the game's own UI:
  a SYS screen is hot spots and graphics objects its scripts place one by one, so a mod would rebuild each game's look
  from cells. The front end already draws windows of its own over the game, the options panel (設定) and the 終了
  dialog, and holds the engine while one is open (the front end's modal hold). A mod would ask the front end, through
  the native that owns it, for a window built from a small set of controls (text, buttons, a list, number and switch
  fields) and get the player's answer back. To settle: whether a window holds the game, as the panel does, or stays
  open beside it; how the answer reaches the mod, since a handler cannot wait (§16, "Lua that waits"); what a save
  made while one is open records; and how a window looks in each game and language. Done when a design spec settles
  the API and the front end's part, and an example mod opens a window, reads the player's choice and acts on it, in
  the port and under the driver.
- **Settings for mods.** A mod has no setting a player can change: a value that should be tunable is written into
  its Lua. The Lua spec lists mod settings as future work (§16, "Profile state and mod settings"). The options panel
  already has a section of the port's own, OME, whose values live in `user://OME.INI` and are committed by 決定
  (`PortOptions`, `OmeIniStore`; `superpowers/specs/2026-11-09-engine-shell-design.md` §5.6). A mod would declare its
  settings in its manifest (a key, a label in the mod's languages, a type such as a switch, a number with a range or a
  choice, and a default); the panel would show each enabled mod's settings in a section of their own and keep the
  player's values outside the saves; and the mod would read them through `maid`, with a way to learn of a change made
  while it runs. To settle: one value per profile or one across games; what becomes of a kept value a mod's new
  version no longer accepts; whether a setting may also be per save; how `omp check` checks the declarations; and
  how the driver sets the values and sandboxes them, as it does `OME.INI`. Done when a design spec settles these, the
  panel shows a mod's settings and keeps the player's values, a handler reads them, and an example mod uses one
  (`example.random-enemies` choosing between every ordinary enemy and only those near the level of the stage's own, say), with a test
  and a driven run.
- **Lua-CSharp is built from an unreleased upstream commit (2026-12-13).** The Lua runtime references the packages
  `tools/lua_csharp_pack.py` builds from upstream's `main` at `0fb05ff` (2026-11-12) and keeps in `engine/packages/`,
  since no NuGet release follows 0.5.8 (`superpowers/plans/2026-11-14-lua-scripting.md` §5.6; the user chose the
  upstream build over 0.5.8's number text on 2026-12-13). So the project carries a binary of its own making, and
  upstream's later fixes reach it only by a new pack. Done when a Lua-CSharp release holds what §5.6 lists, the
  engine references it from nuget.org, the conformance run and the number measurement of plan §5 pass on it again,
  and the local feed, its `nuget.config` source and the pack script are removed, with `THIRD_PARTY_NOTICES.md` saying
  so.

## Localization

The localization framework is built: milestones 0 to 6 of `superpowers/specs/2026-11-10-localization-design.md`, with
its eleven gates, and `align`, `fit` and the overflow report (§7.2, §7.3), which no milestone held (2026-11-11).
Modders' guides: `modding/translating.md` (the walkthrough) and `modding/languages.md` (the reference); the import
test's results: `localization-import-test.md`. The future work spec §17 lists stays in the spec.

- **English in Kamidori's stat boxes and item tables is not compared with native.** With `--language en`, names and
  text spilled out of Kamidori's RPG stat boxes, and a name out of its plate in the opening ADV scene (the user's
  report, 2026-11-14). Presented text was then laid out by a second model; it now takes native's cells (localization
  spec §7.4), and on gate 12's ADV pages every plate and run of text is within a pixel of native AGE on the
  translated install (`localization-import-test.md`, "Gate 12 results"). The stat boxes and item tables have not
  been compared: a click route to the native item screen landed on another screen. Done when a geometry pair in
  `tools/drive/scenarios/geometry/` reaches a stat box screen and an item table on both targets, with their regions
  in `text_geometry_compare.py`, and passes, or each difference is explained.

The next two were found on 2026-12-02, when the random dungeon example
(`oms/examples/mods/example.kamidori-random-dungeon/`) was given an English catalog for the text its data file adds.
Such a file holds text in the game's language, not keys: Japanese stays the source, and a package may ship a `ja`
catalog that rewrites it (the user's decision, 2026-12-13; `docs/modding/languages.md`, "Japanese catalogs").

- **The text tools know the installed scripts only.** `omp text extract` writes its templates from the install's
  scripts, and the link and `omp text check` test an entry's source against the same scripts. Text a stack adds is
  outside both: a data file's strings, a mod's own scripts, what Lua writes. The dungeon's 17 entries therefore get
  the note "17 entries match nothing in the installed scripts" at every link and a warning from `omp text check`,
  and their sources were copied by hand from `data/stages.toml`. Done when `extract` can write templates for the
  text of a stack's mods, and an entry whose source a data file or a script of the stack holds is not reported.
  What Lua composes stays out of reach; the guide says so then.
- **A mod's texts outside the game's drawing have one language.** The reason a mod gives `maid.save.needs_mod`, and
  its manifest's `name` and `description`, are shown as written: the port's question about a save that needs a mod
  shows the name and the reason, and a list of mods shows the name and the description. Lua cannot read the port's
  language or look a text up, and the question is asked when the mod is absent, its catalogs with it, so a reason
  in the reader's language would have to be kept per language beside the save. The dungeon's reason is English in a dialog that is otherwise in the
  port's language. Done when a mod can give these texts per language, or it is decided that they stay as written
  (the Lua guide says so today for the reason).

The next two come from reading two downstream projects that run AGE games on Android (2026-12-23). They patch the engine
to draw Chinese; these are the ways that fit the localization design.

- **`omp text import-scripts` reads a translated install as code page 932 only.** Chinese fan translations write GBK
  bytes into the scripts and patch `AGE.EXE` to draw them, so an import of one would be mojibake. The loader loses
  nothing: `Sys4TextEncoding` keeps every byte of a string through its 932 reading and gives it back. So an option
  (`--from-encoding gbk`) could re-read the translated scripts' strings, where they differ from the base script's, as
  strict GBK; count the ones that are not valid GBK and keep their 932 reading; and write a `zh-hans` catalog that needs
  no engine change to draw. Two things to know: a string the translators changed but left in Japanese is often valid GBK
  too and would come out wrong, and the full-width space 0x8140 is a real but unused GBK character. Not built, since no
  such install was at hand to try it on: whether the patches also change instructions, and so the alignment, is
  unknown. The other project works around patches that translate the catalog's title too: `MountAppend` refuses an
  append whose title is still the Japanese one, so such an install would not open here at all. Done when an import of a
  real GBK-patched install aligns, and its `--verify` passes.
- **A translation that arrives later has no way in.** A mod that translates by machine, through a service or a local
  model, gets its answer long after the draw that asked. `ITextFilter` (localization spec §6.5) must answer at once,
  its answer is cached for good, and `ome.text.present` is refused. Blocking the draw would freeze the game for the
  length of a request. A design would hold: a filter's third answer, "not yet", which draws the source text and is not
  cached; a call that gives the translation later, drops the cached text and redraws the message still on the page;
  and a request ahead of the draw, since a loaded script already holds every message it can show (`MessageSegmenter`),
  so that a scene's text is asked for when the scene loads and most of it is there before it is read. What comes back
  is kept as a catalog in the profile, so a line is asked for once and a person can correct it. It needs network access
  for Lua, which the Lua spec leaves out until the user approves it (§16). Done when a design is accepted.

## Game data export and the site

From the user's design pass on the built site (2026-11-22). The export's design is
`superpowers/specs/2026-11-21-game-data-export-design.md`, and its plan's §5 keeps what was built since.

- **Stage maps on the site.** The user: "be able to render out the stage to display on the site, possibly with
  custom icons for things like enemy markers. This should probably be generalized so we can render out stages from
  other games, even if they're in a different format (arterial stages are a background, nodes and connectors for
  example)". The user asked to backlog it and think more on it later.
  - **Kamidori:** a floor is a tile grid with edges between tiles, terrain from LAINIT, doors and hidden doors
    (`kamidori-data-tables.md`, "How a dungeon floor is stored (MPINIT)"), with map objects placed on it (OBINIT,
    "Map objects (OBINIT) and hall art (HAINIT)") and the stage's enemies at their spawn tiles (`stage.enemy`'s
    `spawn_tile_x` and `spawn_tile_y`, which the export publishes).
  - **Arterial:** an area is a background picture with points and the routes between them (MPINIT and ROINIT,
    `arterial-data-tables.md`, "On-demand tables").
  - **Himegari:** a stage is a rectangle (`stage_catalog`'s `map_min_tile_x` to `map_max_tile_y`) of one shared
    terrain atlas (`stage_terrain_atlas`, MPINIT, 53 cells to a row; the append's `$1$MPINIT` adds rows from grid row
    1601 for its stages), on a doubled grid: tile (x, y) is cell (2x, 2y), and the odd cells join tiles
    (`FIELD@0x2e61`). DRAWMAP draws each tile 100 pixels square from its `terrain`: its layout class, area fill and
    texture slot, the slot naming the stage's `stage_map_texture` or the default `map_texture`, 500×500 MP sheets
    (`FIELD@0x9106`, `DRAWMAP@0x1d0` to `0x36a`), with walls and borders from SO005, SO007 and SO008A
    (`FIELD@0x9091`). Map objects are `stage.object` at `tile_x` and `tile_y`, drawn from their `object_type`'s
    sheet, its first frame, width by height, centred (`DRAWOBJ@0xcf`); the enemies stand at `stage.enemy`'s spawn
    tiles, or on the object slot they spawn from (`spawn_object_slot`). RENDERMAP draws DRAWMAP, SETOBJ, DRAWOBJ,
    DRAWCH, then DRAWMINIMAP. A slot's difficulty mask and story flags decide whether it is placed, which a drawing
    would show as markers. The decoded tables' writeups are `build/games/himegari/data/` (`MPINIT-field-profile.md`
    and the rest; `tools/extract_init.py`, `tools/init_table_profile.py`).
  - Done when the export declares a map for a kind in a form both games fit (a background or a grid, its nodes or
    tiles, the links between them, and the markers placed on them, each with an icon), the exporter writes it, and the
    site draws it on the entity's page.
- **Costumes.** The user: "One entity type we may want to add are costumes. Wil and the 3 heroines get them, and
  they contain upgrades costing materials and giving benefits." A costume is an item (`unit_default_costume_item_id`,
  ITINIT costume ids 101 to 151). Its board is 15×15 nodes (`item_costume_enhancement_grid`, whose node bits the
  player buys, saved state), laid out per costume by COINIT, run on demand with the costume in `0x2d2846`, into
  `costume_board_grid` (33×33, nodes at even cells holding 100 plus an AFINIT node type, links between them). A node
  type's effects are AFINIT's boot catalog (`costume_enhancement_effect_types`, `_targets`, `_amounts` and `_tiers`);
  CALCARM sums them. What a node costs in materials is not in the registry yet. Done when a `costume` kind (or the
  costume items' pages) shows each costume's board: its nodes, what each gives and what it costs, read through a
  loader that runs COINIT for each costume.
- **Himegari's section grows with its registry.** The section publishes fourteen kinds (2026-11-22; export plan §5):
  units with their icons and class changes, items, skills, stages with their enemies, goals and treasure, recipes,
  conditions, elements, terrain, map objects, cards, training actions, magic and the information menu's profiles and
  glossary. What is open:
  - **A card object's cards.** CDINIT builds the card list a type-28 object deals from (`card_list_entry`, nine
    lists: 1, 11, 31, 41, 55, 61, 71, 94 and 160) each time one is used, seeded with
    `current_card_generation_list_id`; a loader would run it once a list and read at its exit (a new patch point at
    `CDINIT@0x1e9a`). No kind has list ids for its ids, so a list needs a kind of its own, or a stage's card objects
    need a join to the list their payload names. The lists follow the chapters (STINIT's type-28 objects, 2026-11-23):
    stage 1 deals list 1 (11 cards: the small recovery, essence and research cards, traps and warp), stages 11 to 26
    list 11, 31 to 38 list 31, 41 to 56 list 41, 61 and 63 list 61, 71 to 108 list 71, and the EX dungeons 161 to 166
    list 160, each holding more than the one before: the medium cards come from list 41 on and the large from 71, a
    third of the 使い魔 cards each from lists 11, 41 and 71, the 星石 cards (72 to 81) only from list 160, and 36 cards
    wait for story flags. Done when a card's page says which
    stages deal it, and with what weight (a card's weight is its base, plus its growth for every full interval of
    turns the stage has lasted).
  - **Where the other summoning stones come from.** A unit's captives give its 喚石 once their contracts,
    brainwashings, sex magic and sacrifices reach `unit_summon_knowledge_threshold` (SALLY@0x17c7), and training gives
    ヒューリー's, ケルベロス's and 死王's (`training_action.awarded_item_id`). Seven units have neither: 戦姫アセンブリア
    (54), 漂着した異界の姫 (68) and the five from 魔神ラテンニール to 玉座斬りの亡霊 (74 to 78), each a boss's canonical unit. No script
    gives their items by a constant or sets their flags (`story_event_flags[1900 + id]`) by address, so the item is
    computed or given by a scene (2026-11-23). Done when each stone's page says where it comes from.
  - **Where a map object stands.** `stage_object.type_id` refers to the chests' item (`bases`), so a map object's page
    cannot list the stages that place it, and the objects other than chests are not shown on a stage: their payloads
    mean another thing for each type (a teleporter's destination, a base's owner, a card object's list). The stage
    maps item below would place them all. Done when a map object's page lists its stages, or the stage maps show them.
  - **Unnamed cells.** The export reports 65 integer cells INIT2 writes that the registry does not name
    (`0x6246a` to `0x62485`, beside `adv_gfx_surface_slot_work`, and READICON's sheet table at `0x15a75b`, 21 cells a
    row: a base sheet and up to twenty append sheets, row 0 the item icons' and row 1 the units'; the append's
    AUTORUN writes rows past them too, `$1$AUTORUN@0x79` to `0xa1`).
  - **Read at medium confidence, so not shown:** `magic_action_target_modes` (how FIELD's selection bits 9 to 11
    choose targets) and `object_type_interaction_class`.
- **Kamidori's field tables.** Elements, terrain, map objects and cards are published (2026-11-23; export plan §5). What
  is open:
  - **A card's floors.** A stage chooses the card list its card points deal from (`current_card_generation_list_id`
    from `0x14050e[stage]`), CDINIT's 55 lists, which deal 81 of the 85 cards. As for Himegari's card objects
    (above), done when a card's page says which stages deal it, and with what weight.
  - **Where a map object stands.** `stage_object.type_id` refers to the dig tables (`bases`), as Himegari's refers to
    the chests' items, so a map object's page cannot list the stages that place it. Done when it does, or the stage
    maps show the objects.
  - **The doors' keys.** `object_type_required_story_flag` is 9001 plus a key item's id on the 銅, 銀 and 金 doors
    (ADDITEM sets flag 9000 plus the id, CHECKOBJ@`0x3f` tests flag − 1) and a story flag on 封鎖された扉 and 飛行結界,
    so it is not published; the doors' descriptions name the key. Done when a door's page links its key, or the field
    is shown as a flag where it is one.
  - **Unnamed cells.** The element kind made INIT2 a builder, and the export reports 98 integer cells it writes that
    the registry does not name: resource ids at `0x3d40e0` to `0x3d42a0` and `0xfd43b` to `0xfd443`, the inline
    arrays at `0x2a2da4`, `0x2a2db5`, `0x2a2dc3`, `0x13ec57`, `0x13ec5b`, `0x13ec5f` and `0x3c9be9`
    (`INIT2@0x1e4` to `0x207`), and `0xfd410` (1).
  - **Read at medium or low confidence, so not shown:** `object_type_action_command_id` and
    `object_type_interaction_class`. A card's `visual_asset_id` is its animation, a movie FIELD plays when it is dealt,
    which the site cannot show yet.
- **File formats on the site (the user, 2026-11-26).** The user wants the site to document AGE's file formats apart
  from modding: the ALF archives, the append catalogs and the rest. The site shows the modding guides and the
  registries' pages today, and what is known of the formats is in working notes written for the port
  (`sys4-format-notes.md`, `engine-re.md`, `asset-resolution-re.md`). Notes toward it, not a design and not accepted,
  are `superpowers/specs/2026-11-28-file-format-pages-notes.md`: where each format is written down, what the pages,
  the reference bundle and the site would each need, and the questions a design would settle, first among them
  whether the pages become the formats' home. Done when the site has a formats section built from the bundle that
  covers at least the archives and their catalog, the append catalogs and the script file, and the `AGENTS.md` map
  names the pages' home.

## Platform and project

- **The memory check (pre-1.0; the user added it to the list on 2026-12-04).** The user's bound (2026-12-04): an
  unmodded game under 2 GiB, and well under ten times native's memory.
  - **Where it stands.** The check's tools and reductions were merged into develop on 2026-12-12: the `memory`
    drive step and the soak runner, a collection at a load, the pixel array pool, the BGM's kept sounds and a
    128 MiB budget for the GPU texture cache.
    - One route is measured, 天結いラビリンスマイスター's save, load and battles. A release peaks there at 1,546 to
      1,572 MiB and holds 1,319 to 1,322 at a battle cycle's end, about 4.4 times native's peak.
    - The only growth found, two counts in the trace sink, is fixed with tests.
    - The figures are in `platform-portability.md`, "Memory use". The method, each change's measurements and the
      user's answers are in `superpowers/specs/2026-12-04-memory-check-notes.md`, its §2.
  - Done when:
    - every route of the notes' §7 has been measured on both targets, with the long run at `speed 8`, and recorded;
    - every growth found is fixed with a deterministic test, or accepted here.
  - **Not measured yet.** The user put the other routes after the merge (2026-12-12). They should cover:
    - another game or route. A game whose scenes take turns between more than 128 MiB of textures would upload
      them at each change;
    - a route that draws a Live2D mask: the mask cache's 16 MiB is reasoned, not measured;
    - a game with Ogg tracks, AGE 4.72's xWMA tracks, three tracks that take turns (the device keeps two), a
      language switch on a release, and the Debug run;
    - Direct3D 12 and OpenGL with the lower budget, where it would save what it trims (up to 87 MiB on the measured
      route), and a slow or an integrated GPU.
  - **Found and not built; nothing is planned:**
    - a trim of the texture cache before a frame's creates. It comes after the draw, so a frame that makes about
      47 MiB or more over a full cache still takes Vulkan's next block;
    - the decoded image cache's budget (256 MiB; 122 MiB used at the route's soak and 201 at its battle, nothing
      trimmed);
    - the Live2D meshes, 82 MB of small objects a battle cycle;
    - the arrays the pool leaves out: decoded images, a model's image, a Direct2D drawing's image, a transition's
      image;
    - `ConserveMemory` and a background collection between loads (the notes' §2.5 and §2.6). The route is under the
      bound without them.
  - **Direct3D 12 stays a choice, not the default** (the user, 2026-12-04). It saved about 330 MB on this NVIDIA card;
    a player picks it in the launcher (Launcher settings, or a profile's Advanced tab) or with Godot's
    `--rendering-driver d3d12`.
  - **Godot's other rendering methods and drivers: an experiment the user asked for** (2026-12-12, for after the
    merge). The port runs on Godot's defaults, Forward+ on Vulkan, which `project.godot` never set. The user wants
    the other two methods tried, Mobile and Compatibility, and with Compatibility how different OpenGL is, as
    Direct3D 12 was tried.
    - Measured 2026-12-12 (`platform-portability.md`, "Godot's rendering methods and drivers on the port"): nothing
      in `godot/` needs Forward+, the pixels are the same on all five pairs, and frame times and the loads' freezes
      do not move. Mobile saves about 80 MB on Vulkan; Direct3D 12 holds 330 to 545 MB less than Vulkan and OpenGL
      with Compatibility 400 to 625 MB less.
    - The user took Mobile as the project's method (2026-12-13, set in `godot/project.godot`), and the launcher
      offers the method and the driver as two choices in place of its Direct3D 12 switch (launcher plan §11).
    - Still open: any pair on an AMD, Intel or integrated GPU; a Live2D mask and a 3D model frame through
      `reference-diff` on a pair other than the default; the battle cycles of the notes' §2.5 route (the battle here
      was `labyrinth-field-battle.steps`, once).
    - Done when the open checks are run or dropped.
- **Where a load's time goes (found 2026-12-23).** In the second after a Kamidori load the engine thread worked for
  about 400 ms, and interpreting took about 5 ms of it, so a faster interpreter does not make a load faster. The rest is
  in the opcode handlers and natives, most likely decoding images and fonts, and has not been split up. A battle is
  different and is fine as it is: its busiest 50 ms ran 170,000 instructions, in 15 to 18 ms of the engine thread, and
  over whole turns that thread used 3 % of one core. Done when a profile of a load, on a release build, names what the
  time is spent on, and each large part is made faster, done ahead, or accepted.
- **Reusing the part of a frame that did not change.** Not a priority: take it up only if testing on a phone or another
  slow device shows a need. `Graphics.LowerFrame` describes the whole frame every time, and the renderer draws all of
  it. A downstream project (EushullyHub, GPL-2.0, so its idea and not its code; read 2026-12-23) keeps the picture of a
  frame's leading items while only later ones change, for アテリアル's map and battles. Only its CPU renderer does so,
  not its GPU one; the port plays with a GPU renderer, and what the reuse would save there is not measured. Done when a
  slow device's frame times show whether drawing is the cost, and the reuse is built or dropped on that.
- **The engine without Godot, for another front end.** The same project runs its copy of the C# engine in apps of its
  own, with no Godot: on Android, iOS and Linux as a NativeAOT library with a small C interface (create, step a frame,
  pass input, flush the saves, read a global; its `native/Ome.NativeHost`), and on the Switch under Mono. So other
  programs can embed the engine without a rewrite in another language. The user wants to discuss forms of embedding in
  a thread of its own (2026-12-23), and holds a Rust rewrite until the main functionality is done. Done when that
  discussion has chosen a form, with a design, or dropped it.
- **Two SYS4 games nobody here has looked at.** They wait behind the mainline games, and the user wants to look into them first, since they relate to 戦女神VERITA (2026-12-27). A downstream project says it runs 戦女神VERITA外伝 and 永焔の戦姫 (AGE
  4.24N), 蒼海のヴァルキュリア (4.24J) and 蒼海の皇女たち (4.13C) on this engine; its word alone. 蒼海の皇女たち and
  蒼海のヴァルキュリア are taken in since 2026-12-28 (their own items); the first's install is 4.14A, the second's 4.24J as
  told. The other two would be a build the engine already
  declares, and so cheap to try with `intake` (`adding-a-game.md`) once there is an install. That project also makes the asset catalog accept
  two files of one name, which `Sys4AssetCatalog` refuses with an exception as it loads. Done when each has been through
  `intake`, or the user decides against it.
- **Portability gates** listed in `remake-architecture-and-roadmap.md` ("The open portability gates remain separate
  follow-ups"): fresh-profile writes, native Linux desktop and the movie preroll recheck.
- **Data beside the program.** Since 2026-11-18 the engine ships as one NativeAOT library (`platform-portability.md`,
  "Fewer files in a package"), and all its data stays inside it: the game manifests
  (`engine/Ome.Engine/Profiles/*.json`, which `GameProfileRegistry` reads from `Ome.Engine`'s resources), the opcode
  table, the base mods (`Ome.Mods`), the shell's strings, the panel font and the icon. On 2026-11-16 the user named
  the game manifests as data to separate out eventually. A manifest holds the art addresses and their hashes (launcher
  spec §8.7), so where a separate manifest is read from decides whether it is trusted as the program is.
  The game's OMS toolchain is embedded the same way, as part of each base mod (modding from a release spec §5).
  Done when the user has chosen the data that sits beside the library and the release builds ship it there.
- **A package folder in a cloud folder may be refused.**
  - `FolderPackageContainer` (`engine/Ome.Mods/Packages/`) refuses every entry with the `ReparsePoint` attribute, to
    keep a package inside its folder (mod loader spec §3.1). A cloud folder's placeholder (OneDrive's
    `IO_REPARSE_TAG_CLOUD_*`) is a reparse point too, so a working copy kept in OneDrive may not open.
  - Whether a process sees the attribute depends on Windows' placeholder compatibility mode. That is not measured,
    and making a placeholder needs a sync root registered through the Cloud Filter API, which changes the machine's
    state.
  - The launcher's copy refuses only what .NET reports a `LinkTarget` for (symbolic links and junctions), which
    would keep the rule and let placeholders through.
  - This is older than the launcher. It came to light on 2026-11-16, when the user dropped launcher spec §12's rule
    that a profile root holds no link (launcher plan §9.7); that rule's own placeholder question went with it.
  - Done when the package walk refuses only links, or a measurement on a real OneDrive folder (dehydrated files
    included) shows the attribute is not seen.
- **Game onboarding: what a third game still trips over.** Found on 2026-11-19 while writing `adding-a-game.md`
  and bringing Arterial to P1. Each is a place where the second game's support was written for two games, not for
  many. Fixed the same day: the first-look command (`Ome.Cli intake`), the install tables (every install is
  `games/<name>/`), the support level in the manifest (`support`), the workspace test filter of `validate.py`, and
  the Ghidra name port (`tools/ghidra_port_names.py`). The user's word is to take the rest as Arterial meets them:
  - **`validate.py --level full` has a branch per game** for its terminal gate. A game at P2 adds its own.
  - **A reference install and a profile keep their outputs apart.** `build/engines/<id>/` holds a reference's
    dump, scratch copy and `operand-access.json`, and `build/games/<id>/` a profile's; `native_scratch.py`,
    `dump_engine.py` and `operand_access.py` take `--reference` or `--engine` for the one and `--game` for the
    other. Arterial's were moved by hand when it got its profile.
  - **The launcher only hides a game below P3.** `Installs.Recognize` reports its install as one the engine does
    not support yet, with the level, and the Games list leaves it out. Nothing shows a game as "being added".
  - **The drive MCP server serves one game** (`drive_mcp.py --game ID`, registered for Himegari). Its tools take
    no game.
  - **Native driving facts are found by hand for each build** (`tools/drive/<id>.toml`, `[native.*]`). Arterial's
    took four searches by code (`adding-a-game.md`, step 5), done with a scratch script. A kept command that
    proposes them from the nearest build's would save the next game that work.
  - **The name port reaches only what an opcode or a unique string reaches.** 397 of 4.33G's 1,015 named or
    commented functions found no partner in 4.38D: start-up code, the frame loop, the renderer. More starting
    pairs (the window procedure, the main tick, import call sites) would reach them.

  Done when each is fixed or dropped with a reason, and `adding-a-game.md` describes no workaround.
- **Games written in Open Maid Script: a sample game, then 戦女神 (bg1) and 幻燐の姫将軍 (pg1) (the user, 2026-12-27; after
  1.0).** bg1 and pg1 are no AGE games (`PROJECT-STRUCTURE.md`), so OME can only have them as ports: their systems
  rewritten in OMS, and their scenes, text, pictures and sound converted from the player's own copy on the player's machine.
  - **Why.** They round out Eushully's catalog on OME. The PG1 remake stays out, since it is a Unity game. And bg1 would show
    that a whole game can be written in OMS, and how readable and usable OMS is where the code is ours and not decompiled.
    That OMS can express a game's scripts is shown already: every script of the supported games rebuilds from it.
  - **Why it waits.** It could sidetrack from the current goals, the rest of the AGE catalog first. If that is done early, the
    user may start these on a branch of their own.
  - **First, a sample game** of our own: one room, one conversation, one fight. It is the pilot, to see what hurts at once and
    queue those changes before bg1. It holds nobody else's content, so it can ship as OMS's sample project and run in CI, which
    has no game to run today. Expected to hurt:
    - a script's own globals need a cell picked by hand ("Mod-owned globals", under Mod loader and modding);
    - no call returns a value, `&&` and `||` evaluate both sides, and record tables are declared in the registry's TOML;
    - a mod joins an installed AGE game, so a game with none under it needs a catalog and a profile of its own.
  - **Then bg1.** The program is Delphi: 132,884 bytes of the game's own code, with the names of its 218 published routines, and
    138 `.adx` scene files with a small command set. Write its systems from notes on how the game behaves, not from its machine
    code line by line, and in OMS without Lua, or it shows little. The scene files' coding is not worked out, and `games/bg1`
    has no image of its disc, which holds the music. The first piece is one map with one scene.
  - **Then pg1.** Nearly all of it is scripts of another engine: 2,560 sections, 9.4 MB, of which 7.0 MB are battle animations.
    So it wants a translator of those scripts to OMS that runs on the player's machine. Its size is unknown until the
    instruction set is decoded.
  - **The conversion** is close to "Asset recipes in a release" (under Mod loader and modding), with a source that is no AGE
    game. The readers of these games' formats belong to the ports' tool, not to the engine.
  - **To decide: which generation and build a port is written for.** No script of theirs was ever AGE's, so none is given. The
    leaning, not a decision, is SYS4 and 4.24J or 4.33G:
    - these two are the best understood builds, with the driver, the guides and the most examples;
    - being closest in time gives SYS3 no advantage. Only 0.87D plays the tracks of a disc, and it takes no append catalog; for
      every other build the conversion makes files of the tracks;
    - bg1 asks for little: its full pictures are 640x480 in 256 colours, and 640x480 is AGE's default screen;
    - SYS5 is only being added now ("Onboard 百千の定にかわたれし剋").

    A second choice goes with it: keep to what that AGE can run (`native`), so that an original `AGE.EXE` can check the port, or
    use what only OME has (`extended`, whose compile mode is not built). The sample game can settle both. If it keeps the calls
    that depend on a build in one module, changing the build later costs little.

  Done when the sample game ships and runs in CI, and bg1 and pg1 are each playable from the player's own copy or dropped with a
  reason. The first step is a design spec for games without an AGE install.
- **Onboard 百千の定にかわたれし剋 (hyakusen, AGE 5.02, catalog `S5IC502`, scripts `SYS5502`).** The user, 2026-12-28, set its
  install up as the next game. It is the first of SYS5, so its generation comes first, by the design
  (`superpowers/specs/2026-12-28-sys5-design.md`), whose §9 has the milestones. What every SYS5 game needs is on
  `feature/sys5` with the game's own part, merged into it 2026-12-29; it reaches `develop` only after SYS3 does.
  - **Milestone 0 is done (2026-12-28): SYS5's files are read and written** (`sys4-format-notes.md`, "SYS5 catalogs and
    scripts"). Every intake check passes: 1,279 scripts, 258 of them in three appends, 4,803,198 instructions, 356 distinct
    opcodes, of which only `0x264` has no handler (9 sites in `ALLMAP`, `SHOWALLMAP` and `DRAWBF`). Saved prefix
    `[1566473, 21, 3010, 1, 1, 1]`, full banks `[8056550, 50, 307892, 2, 2, 2]`.
  - **Milestone 1 is done, and it stands at P1 (2026-12-28).** The engine's pin and operand contracts, the build `5.02` (4.85Q's
    child), the ABI layer `SYS5502` and the profile, whose saves are off (`engine-re.md`, "AGE 5.02"). Its archives are extracted
    (`../extracted-hyakusen/`). The compiler's shapes are ones Open Maid Script knows.
  - **Milestone 2 is done (2026-12-29).** The opcodes that count characters count UTF-16 units, op `0x19c` keeps a held skip
    key's fast-forward, and every row of the diff against 4.85Q has a disposition (`engine-re.md`).
  - **Milestone 3 is done (2026-12-29).** `drive.py native` drives 5.02 from the title through the first pages and a save
    (`engine-re.md`, "Driving native AGE"). No activation was asked for.
  - **Milestone 4 is done, and it stands at P2 (2026-12-29).** The port reaches the prologue's fourth page
    (`tools/drive/scenarios/hyakusen-opening.steps`), and its pages equal native's (`engine-re.md`, "Glyphs in 5.02").
  - **Milestone 5 is done (2026-12-29).** Saves are on: each target loads the other's, and the files differ only in times and ignored
    residue (`engine-re.md`, "Saves and settings in 5.02"; `tools/drive/scenarios/hyakusen-save-load.steps`). The comment dialog and
    `system:MovieSkip` are built.
  - **Milestone 6 is done, and it stands at P3 (2026-12-29).** Every opcode has a handler, and the world map, a town, a labyrinth, a battle and
    their saves equal native's (`engine-re.md`, "The shell and the core loop in 5.02", which also names what was not compared).
  - **Milestone 7 is done, and it stands at M3 (2026-12-29).** All 1,279 scripts rebuild from Open Maid Script.
    `hyakusen-data-tables.md` holds the tables, `globals-hyakusen.toml` 944 names and 32 record tables, and `mods/hyakusen-base/` the
    toolchain, twelve events at twelve patch points, three helpers and the kind `hyakusen.tables`; the guide is
    `modding/games/hyakusen.md`. A mod's scene in a catalog of its own plays on native AGE 5.02. Lua writes any character into a
    string cell. It has no entity declarations for the site's database yet.
  - **Open: P4**, the play to the ending on both targets, which is the user's.
  - **To look at again:** the install's `AGE.exe` is identified by its hash for now; the user will take another look at it.

  Done when it is P3 and M3 by `adding-a-game.md`.
- **Onboard 蒼海のヴァルキュリア (soukaiv, AGE 4.24J, catalog `S4IC424`, scripts `SYS4424`).** The user, 2026-12-28, set its
  install up as the next game, the last of the Anastasia brand. The id is `soukaiv`, the install `games/soukaiv/`
  (`PROJECT-STRUCTURE.md`). It runs Himegari's engine byte for byte, the first game to share a build (`engine-re.md`,
  蒼海のヴァルキュリア). It was merged into `develop` on
  2026-12-28.
  - **Steps 1 to 4 are done (2026-12-28).** Every intake check passes: 86 scripts and no append, 442,424 instructions, 236
    distinct opcodes; 8,171 catalog entries in five archives, 10 of them placeholders. Saved prefix
    `[7318, 1, 221, 1, 1, 1]`, full banks `[37147, 2, 11655, 2, 2, 2]`. Its archives are extracted
    (`../extracted-soukaiv/`). The opcode triage is empty.
  - **Every opcode its scripts use has a handler** since 2026-12-28: `0x2a`, `0x2f`, `0x30`, `0x33` and `0x37` were the five
    without. The SYS3 builds
    run `0x2a`, `0x33` and `0x37` on their picture surfaces, under the same names. `example.soukaiv-effect-tests` plays the
    developers' page of them, `DEBUGADV2`, from the title's Quit.
  - **Steps 5 to 7 are done, and it stands at P3 (2026-12-28).** The scenarios are `soukaiv-opening`, `soukaiv-save-load`
    and `soukaiv-options`; what was compared is in `engine-re.md`, "蒼海のヴァルキュリア on Himegari's engine".
  - **Step 9 is done (2026-12-28).** `soukaiv-data-tables.md` holds the seven tables, the story with its choices, and the
    information pages, `globals-soukaiv.toml` 165 names and six record tables. It has no entity declarations: the game has
    no records for the site's database, only scenes and names.
  - **Step 10 is done, and it stands at M3 (2026-12-28).** `mods/soukaiv-base/` has the toolchain, five events at five patch
    points, two helpers and the kind `soukaiv.tables`; the guide is `modding/games/soukaiv.md`. All 86 scripts rebuild from
    Open Maid Script. Its examples: the prologue line and the new scene played on both targets, and the event log and the
    data file in the port.
  - **Open: P4**, the play to the endings on both targets. Compared so far: some seventy pages of `SC0000`, the opening movie,
    the screens and a save. Not yet: a choice, a scene after the first script, the information pages with much seen.

  Done when it stands at P3 and M3, as the other games do.
- **Onboard 蒼海の皇女たち (soukai, AGE 4.14A, catalog `S4IC413`, scripts `SYS4413`).** The user, 2026-12-28, set its install
  up as the next game: a SYS4 game of the Anastasia brand, the oldest SYS4 build taken in. The id is `soukai`, the
  install `games/soukai/` (`PROJECT-STRUCTURE.md`). It was merged into `develop` on 2026-12-28.
  - **Steps 1 to 3 are done, and it stands at P1 (2026-12-28).** Every intake check passes: 174 scripts and no append,
    1,064,530 instructions, 226 distinct opcodes; 8,215 catalog entries in five archives, 79 of them placeholders. Saved
    prefix `[6316, 1, 211, 1, 1, 1]`, full banks `[34110, 2, 8545, 2, 2, 2]`; no settings key and no file type the other
    games lack. The engine is dumped, pinned and named, its profile (saves off until a native save is read) and build
    (`EngineBuilds.Age414A`, 4.15D with its own names) are in, and its archives are extracted (`../extracted-soukai/`).
  - **Every opcode its scripts use has a handler** since 2026-12-28: `0x237`, `0x1c5`, `0x245` and `0x2c2` were the four
    without (`engine-re.md`, 蒼海の皇女たち).
  - **Steps 4 to 7 are done, and it stands at P3 (2026-12-28).** The triage and what was compared are in `engine-re.md`,
    "戦女神ZERO against 蒼海の皇女たち, triaged"; the scenarios are `soukai-opening`, `soukai-save-load` and
    `soukai-options`.
  - **Step 9 is done (2026-12-28).** `soukai-data-tables.md` holds the four tables, the story, the patrols and the battles,
    `globals-soukai.toml` 180 names and three record tables. It has no entity declarations: the game has no records for
    the site's database, only scenes and names.
  - **Step 10 is done, and it stands at M3 (2026-12-28).** `mods/soukai-base/` has the toolchain, eleven events at twelve
    patch points, three helpers and the kind `soukai.tables`; the guide is `modding/games/soukai.md`. All 174 scripts rebuild
    from Open Maid Script. Five examples: the prologue line, the new scene and the debug menu played on both targets, and
    the event log and the data file in the port.
  - **Open: P4**, the play to the endings on both targets. Compared so far: some fifty pages of `SC0100`, its screens
    and a save. And, through
    the debug menu, the map on board and battle 110 to its first command. Not yet: a battle played through, a patrol's visits,
    the opening movie, op `0x245`'s seek on native.

  Done when it stands at P3 and M3, as the other games do.
- **Onboard みんな大好き子づくりばんちょう (kozukuri, AGE 3.35E, catalog `S3IC335`, scripts `SYS3335`).** The eighth SYS3 game and the
  second of the Anastasia brand. The work is on `feature/sys3` (merged there
  2026-12-28) and stays off `develop` until the user says so. It
  stands at **P3** and **M3** since 2026-12-28.
  - **Steps 1 and 2 are done (2026-12-28), P0.** Every intake check passes: 474 scripts (361 base, 113 append across three
    append catalogs, `APPEND01.AAI` 437 entries, `APPEND02.AAI` 440, `APPEND03.AAI` 409); 1,649,635 instructions, 203
    distinct opcodes, 1 without a handler (`0xda`, 1 site in `TITLE.BIN`, also the only opcode no supported game uses);
    7,552 base catalog entries in five archives, 0 placeholders, 0 without a file. Saved prefix `[9045, 1, 103, 1, 1, 1]`,
    full banks `[509695, 2, 5256, 2, 2, 2]`. 32 settings pairs, one key no compared install has (`KEEPMUSICVOLUME=1`), and
    `USEAPPDATAFOLDER=1` (`SAVEPATH=Anastasia\みんな大好き子づくりばんちょう\SAVE`, `REGFILEPATH=Anastasia\みんな大好き子づくりばんちょう`),
    `SAVEVERSION=210`, `RCVERSION=17`. No file type the other games lack. Op `0x143` is called once natively. The engine is
    pinned and compared with 3.37C, 3.32I and 3.32A (`engine-re.md`, "AGE 3.35E").
  - **The install is at the game's update 1.01.** Its five loose files (`ALLMAP.BIN`, `MP023H.AGF`, `SAVE.BIN`,
    `SC0000.BIN`, `SC0070.BIN`, dated 4 June 2007) are byte for byte the files of `KOZUKURI_101M.EXE` beside them (listed
    and unpacked with 7-Zip, not run).
  - **Step 3 is done (2026-12-28), P1:** the profile `kozukuri.json`, the engine build `3.35E` (`3.37C`'s child, rules
    waiting for step 4) and the ABI layer `SYS3335`. `catalog-scan` agrees with the intake (474 scripts, 1,649,635
    instructions, 203 distinct opcodes, 1 without a handler: `0xda` at `TITLE.BIN@0xa21` with 6 `l-int` operands).
    `operand_access.py --check-corpus` finds no literal-in-store and no operand without native access except op `0x1a7`'s
    compiler comment. `extract_phase2.py` (361/361 base scripts decode-clean) and `compiler_census.py` (0 unknown jump or
    block shapes) pass. `validate.py --level workspace --game kozukuri` passes.
  - **Step 4 is done (2026-12-28).** Every differing row is triaged (`engine-re.md`, "3.37C against 3.35E, triaged"). Built: the
    wheel, op `0xda` (the local time), set:KeepMusicVolume, 3.32I's menu rules, and the ten functions of a battle's land in the
    game's own `AGERC.DLL` (`AgercMapRules.Lands`). Every opcode of the scripts has a handler.
  - **Step 5 is done (2026-12-28):** `drive.py --game kozukuri native` drives the original.
  - **Step 6 is done (2026-12-28), P2:** the boot reaches the first page of `SC0000`, the prologue, with no opcode skipped, in the
    natural boot test and in `kozukuri-opening.steps`, and the pages are native's to the pixel but for what moves by the clock.
    The message history is the first to draw a recorded group where the glyphs are copied (op `0x1d1`), and that is built.
  - **Step 7 is done (2026-12-28), P3:** saves, settings, the options page and the menu are the original's, and each engine loads the
    other's save (`engine-re.md`, "Saves and settings in 3.35E"). It showed one thing that holds for nearly every build: a click on a
    control takes the wait mark off the page whatever the catalog says, which the port did not do.
  - **Step 9 is done (2026-12-28):** `kozukuri-data-tables.md` covers the start and the appends, the story, the town map, the
    hero's home, the units, a battle with its field, items and skills, what a scene shows, the settings and saved state;
    `vm-map/globals-kozukuri.toml` names 523 globals and declares 17 tables; the script index and the notes on 83 scripts are
    there. Not declared: what the project site would publish (`vm-map/entities-kozukuri.toml`).
  - **Step 8 is done (2026-12-28):** seventeen battles with every rule by which one is won, the pages around a battle, the home, the
    town map, the status page and a scene of our own run on both as the original has them (`engine-re.md`, "Battles, the home, the
    map and the pages against the original"). No fault of the port came up.
  - **Step 10 is done (2026-12-28), M3:** every script rebuilds from Open Maid Script at the three levels, and `kozukuri-base`
    carries the toolchain, twenty events with their patch points, six helpers and the data kind `kozukuri.tables`. Five examples
    play in the port, three of them on both targets. The guide is `modding/games/kozukuri.md`.
  - **Step 11 is done (2026-12-28):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 魔法が世界を救います！ (mahosuku, AGE 3.32A, catalog `S3IC324`, scripts `SYS3324`).** The user, 2026-12-27: "go ahead and
  bring mahosuku up to the same level" (the other SYS3 games' P3 and M3). The seventh SYS3 game and the first of the Anastasia brand.
  The work is on `feature/sys3` (merged there 2026-12-28) and stays off `develop` until the user says so. It stands at **P3** and
  **M3** since 2026-12-28.
  - **Steps 1 and 2 are done (2026-12-27), P0.** Every intake check passes: 102 scripts and no append; 490,961 instructions, 171
    distinct opcodes, none without a handler and none no supported game uses; 7,217 catalog entries in five archives, 105
    placeholders beside them, and one name no archive holds, `OP.MPG`, which lies loose in the install. Saved prefix
    `[3248, 1, 102, 1, 1, 1]`, full banks `[44488, 2, 553, 2, 2, 2]`. 25 settings pairs, no key and no file type the other games
    lack. Catalog and script revision are 冥色の隷姫's and 峰深き瀬にたゆたう唄's, so the title tells the three apart. The engine is
    pinned and compared with 3.32I, 3.30D and 3.37C (`engine-re.md`, "AGE 3.32A").
  - **The install is at the game's update 1.01.** Its three loose scripts (`SC240`, `SP254`, `SP263`, dated 26 June 2006) are byte
    for byte the files of `MAHOSUKU_101M.EXE` beside them (listed and unpacked with 7-Zip, not run). Each stands in for a script of
    the archives: a few lines of text differ, and `SC240` ends the page's button wait and suspends Skip around a movie (ops `0x93`,
    `0x19b`, `0x19c`). `DATA3.ALF` and `DATA4.ALF` are dated 17 July 2007 where the rest is of 2006, and are byte for byte those of
    the disc image beside them; every record of the catalog still opens on a file of its kind in them. Which disc that image was made from is not known.
  - **Step 3 is done (2026-12-27), P1:** the profile, the engine build 3.32A (3.32I's child) and the ABI layer `SYS3324`, which is
    now observed in three games. The catalog scan agrees with the intake. No script passes an operand its handler does not read, but
    for op `0x1a7`'s, the compiler's comment.
  - **Step 4 is done (2026-12-27):** every difference from 3.32I is read and has a disposition (`engine-re.md`, "3.32I against
    3.32A, triaged"). The build has 3.30D's fill, cancelling click and saves, and a menu that is a mixture.
  - **Step 5 is done (2026-12-27):** `drive.py --game mahosuku native` drives the original.
  - **Step 6 is done (2026-12-27), P2:** the boot reaches the first page of `SC000`, the first chapter, with no opcode skipped, in the
    natural boot test and in `mahosuku-opening.steps`, and the pages are native's to the pixel but for the wait mark.
  - **Step 7 is done (2026-12-27), P3:** saves, settings and the menu are the original's, and each engine loads the other's save
    (`engine-re.md`, "Saves and settings in 3.32A"). It showed one thing that holds for every build: a load empties the table of the
    controls, which the port did not do.
  - **Step 9 is done (2026-12-28):** `mahosuku-data-tables.md` covers the start, the chapters and what leads from one section to the
    next, the items, the training, the combatants, the reckoning of a battle, the enemies' routines, the battle animations, the
    gallery and saved state; `vm-map/globals-mahosuku.toml` names 179 globals and declares 8 tables; the script index and the notes on
    66 scripts are there. Not declared: what the project site would publish (`vm-map/entities-mahosuku.toml`).
  - **Step 8 is done (2026-12-28):** five battles, the training, the item and status pages, the extras room, what a won game hands on
    and 75 pages of the story run on both as the original has them (`engine-re.md`, "Battles, the training and the pages against the
    original"). No fault of the port came up.
  - **Step 10 is done (2026-12-28), M3:** every script rebuilds from Open Maid Script at the three levels, and `mahosuku-base`
    carries the toolchain, seventeen events, eighteen patch points, four helpers and the data kind `mahosuku.tables`. Five
    examples play in the port, three of them on both targets. The guide is `modding/games/mahosuku.md`. The round trip showed a
    fault of the decompiler, which is fixed: library subs whose bodies are the same took each other's names.
  - **Step 11 is done (2026-12-28):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 峰深き瀬にたゆたう唄 (tayuuta, AGE 3.32I, catalog `S3IC324`, scripts `SYS3324`).** The user, 2026-12-27: "let's get
  started on tayuuta". The sixth SYS3 game. The work is on `feature/sys3` (merged there 2026-12-27) and stays off `develop` until
  the user says so. It stands at **P3** and **M3** since 2026-12-27.
  - **Steps 1 and 2 are done (2026-12-27), P0.** Every intake check passes: 2,314 scripts and no append; 2,864,324 instructions,
    202 distinct opcodes, one of them without a handler (`0x31`, at two sites of `SHOPMAIN`); 19,743 catalog entries in five archives,
    118 placeholders beside them, no name without a file. Saved prefix `[504510, 1, 1903, 1, 1, 1]`, full banks
    `[1660564, 2, 37249, 2, 2, 2]`. 26 settings pairs, no key and no file type the other games lack. Catalog and script revision are
    冥色の隷姫's, so the title tells the two apart. The engine is pinned and compared with 3.30D and 3.37C (`engine-re.md`, "AGE 3.32I").
  - **The install is at the game's update 1.01.** Its 39 loose scripts, dated 28 and 29 August 2006, are byte for byte the 39 files
    of `TAYUUTA_101M.EXE` beside them (listed and unpacked with 7-Zip, not run). Each stands in for a script of the archives, and
    31 of them differ from it.
  - **Step 3 is done (2026-12-27), P1:** the profile, the engine build 3.32I (3.30D's child) and the ABI layer `SYS3324`, which
    is now observed in two games. Op `0x31` has its handler (`engine-re.md`, "The transition area"), so no opcode is without one, and
    the catalog scan agrees with the intake. No script passes an operand its handler does not read, but for op `0x1a7`'s, the
    compiler's comment.
  - **Step 4 is done (2026-12-27):** every difference from 3.30D is read and has a disposition (`engine-re.md`, "3.30D against
    3.32I, triaged"). Built from it: the click that cancels Skip in its third form, the fill that keeps to its clip rectangle, the
    save's comment in two strings (`textEntry` limit `two-strings`), and 3.37C's or 4.15D's rules for Auto, the menu and the settings.
  - **Step 5 is done (2026-12-27):** `drive.py --game tayuuta native` drives the original.
  - **Step 6 is done (2026-12-27), P2:** the boot reaches the first page of `SC0000`, the prologue, with no opcode skipped, in the
    natural boot test and in `tayuuta-opening.steps`, and the pages are native's to the pixel but for the wait mark.
  - **Step 7 is done (2026-12-27), P3:** saves, settings and the menu are the original's, and each engine loads the other's save
    (`engine-re.md`, "Saves and settings in 3.32I"). It showed two things that hold for other games too: the opening movie is
    marked as seen from 3.30D on, and a disc's own `SYS3REG.INI` gives a new profile its first settings. The driver has a step that
    types into the comment's editor (`enter`).
  - **Step 9 is done (2026-12-27):** `tayuuta-data-tables.md` covers the start, the options, the scene dispatch, time, the
    members, items, skills and ailments, the floors fixed and made at random, the field, encounters and found things, the
    reckoning of a battle, the routines step by step, the town and the shops; `vm-map/globals-tayuuta.toml` names 601 globals
    and declares 19 tables; the script index and the notes on 115 scripts are there. Not declared: what the project site would
    publish (`vm-map/entities-tayuuta.toml`).
  - **Step 8 is done (2026-12-27):** a fixed floor and one made at random, two battles, the pages of the field, the shops, the
    status page and a save in the dungeon run on both as the original has them (`engine-re.md`, "The dungeon, battles and the
    shops against the original"). No fault of the port came up.
  - **Step 10 is done (2026-12-27), M3:** every script rebuilds from Open Maid Script at the three levels, and `tayuuta-base`
    carries the toolchain, twenty events with their patch points in both revisions of the scripts update 1.01 changed, five
    helpers and the data kind `tayuuta.tables`. Five examples play in the port, three of them on both targets. The guide is
    `modding/games/tayuuta.md`. A language package showed a fault of the port, which is fixed: a narrowed glyph on a text
    surface left a black column beside it.
  - **Step 11 is done (2026-12-27):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 冥色の隷姫 (reiki, AGE 3.30D, catalog `S3IC324`, scripts `SYS3324`).** The user, 2026-12-27: "Let's take on reiki
  next". The fifth SYS3 game. The work is on `feature/sys3` (merged there 2026-12-27) and stays off `develop` until the user says
  so. It stands at **P3** and **M3** since 2026-12-27.
  - **Steps 1 and 2 are done (2026-12-27), P0.** Every intake check passes: 461 scripts, no append and none of them loose;
    1,839,642 instructions, 194 distinct opcodes, none without a handler; 14,243 catalog entries in five archives, no
    placeholder, and one name without a file (`OP.MPG`, which lies loose). Saved prefix `[158436, 1, 116, 1, 1, 1]`, full banks
    `[525630, 2, 11151, 2, 2, 2]`. 25 settings pairs, no key and no file type the other games lack. The engine is pinned and
    compared with 3.37C and 3.21F (`engine-re.md`, "AGE 3.30D").
  - **The install is the game's first version with other versions' pictures beside it.** Seven of its loose pictures (`SO025`,
    `SO042A` to `SO042E`, `SO074`) are byte for byte those of the game's Ver 2.0, and the other seven are dated June 2014 as the
    fan translation's `README.txt` is. Ver 2.0 itself is not installed: it is on the append disc (`MEISHOKU_append.bin`), as 48
    loose scripts, nine pictures, a sound and an append catalog (`APPEND.AAI`, 1,181 entries, 30 scripts). Laid over a scratch copy
    (2026-12-27) that combination passes the same intake: the same engine, 491 scripts, the same 194 opcodes, nothing without
    a handler.
  - **Step 3 is done (2026-12-27), P1:** the profile, the engine build 3.30D (3.37C's child) and the ABI layer `SYS3324`. The
    catalog scan agrees with the intake: no opcode is without a handler. No script passes an operand its handler does not
    read, but for op `0x1a7`'s, the compiler's comment: 2,809 of them, most of them texts the developers wrote.
  - **Step 4 is done (2026-12-27):** every row of the revision diff against 3.37C has a disposition, and the build's text, clip
    rectangles, wheel, Skip, Auto and settings follow it (`engine-re.md`, "3.37C against 3.30D, triaged" and the sections after
    it). Its catalog is the first whose wait indicator stays through a callback. Reading the Auto poll showed that 3.21F, too,
    does not mark a page as read that Auto turned; both builds have that now.
  - **Step 5 is done (2026-12-27):** `drive.py --game reiki native` drives the original.
  - **Step 6 is done (2026-12-27), P2:** the boot reaches the first page of `SC480`, the prologue, with no opcode skipped, in the
    natural boot test and in `reiki-opening.steps`, and the screens are native's to the pixel but for the wait mark.
  - **Step 7 is done (2026-12-27), P3:** saves, settings and the menu are the original's, and each engine loads the other's save
    (`engine-re.md`, "Saves and settings in 3.30D"). It showed that the port marked a page as read that choosing Auto in the
    menu ended, which no build of the original does; fixed for all.
  - **Step 9 is done (2026-12-27):** `reiki-data-tables.md` covers the start, the map, a week, the affairs, the countries, units
    and legions, the plots, the reckoning of a battle, the routines step by step, the scene dispatch and what a save keeps;
    `vm-map/globals-reiki.toml` names 574 globals and declares 27 tables; the script index and the notes on 139 scripts are
    there. Not declared: what the project site would publish (`vm-map/entities-reiki.toml`).
  - **Step 8 is done (2026-12-27):** fourteen weeks on the map, battles to the fall of the capital, plots, building, the menu, the
    shop and the save page run on both as the original has them (`engine-re.md`, "The map, a week, battles and the shop against the
    original"). One fault of the port came up and is fixed for all SYS3 builds: what a save says of the save page's surface.
  - **Step 10 is done (2026-12-27), M3:** every script rebuilds from Open Maid Script at the three levels, those of Ver 2.0 too,
    and `reiki-base` carries the toolchain, nineteen events with their patch points in both versions, three helpers and the data
    kind `reiki.tables`. Six examples play in the port, three of them on both targets. Playing them showed that a mod's changes to
    the tables were gone after a load, since the place for them was in `SYSTEM3`, which a load leaves before it. It is in `INIT2`
    now. The guide is `modding/games/reiki.md`.
  - **Step 11 is done (2026-12-27):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 空帝戦騎 (kuutei, AGE 3.21F, catalog `S3IC321`, scripts `SYS3321`).** The user, 2026-12-27: "let's get started on
  bringing kuutei up to the same standard". The fourth SYS3 game. The work is on `feature/sys3` (merged there 2026-12-27)
  and stays off `develop` until the user says so. It stands at **P3** and **M3** since 2026-12-27.
  - **Steps 1 and 2 are done (2026-12-27), P0.** Every intake check passes: 419 scripts and no append; 3,381,399 instructions,
    198 distinct opcodes, one of them without a handler (`0x38`, at one site of `SC_DEBUG`) and 10 that 幻燐の姫将軍2 never uses;
    12,344 catalog entries in five archives, 10,015 of them placeholders, and one name without a file (`OP.MPG`, which lies
    loose). Saved prefix `[42773, 1, 306, 1, 1, 1]`, full banks `[260305, 2, 18877, 2, 2, 2]`. 24 settings pairs, no key and no
    file type the other games lack. The engine is pinned and compared with 3.09H and 3.37C (`engine-re.md`, "AGE 3.21F").
  - **Step 3 is done (2026-12-27), P1:** the profile, the engine build 3.21F (3.09H's child) and the ABI layer `SYS3321`. The
    catalog scan agrees with the intake, and no script passes an operand its handler does not read, but for the one of op
    `0x1a7`, which every build ignores alike.
  - **Step 4 is done (2026-12-27):** what differs from 3.09H is read, and the build has 3.21F's rules (`engine-re.md`, "AGE
    3.21F"). Op `0x38` has a handler, so none is missing. Reading the Auto command beside it showed that 3.09H's does not end a
    text wait; the port did so for pg2 too, and no longer does.
  - **Step 5 is done (2026-12-27):** `drive.py --game kuutei native` drives the original.
  - **Step 6 is done (2026-12-27), P2:** the boot reaches `SC000`'s first page with no opcode skipped, in the natural boot test
    and in `kuutei-opening.steps`, and the screens are native's to the pixel but for the wait mark.
  - **Step 7 is done (2026-12-27), P3:** saves, settings and the menu are the original's, and each engine loads the other's save
    (`engine-re.md`, "Saves and settings in 3.21F").
  - **Step 9 is done (2026-12-27):** `kuutei-data-tables.md` covers the tables, the maps' format, the routines, the reckoning of
    a battle, the story's flags and what a save keeps; `vm-map/globals-kuutei.toml` names 534 globals and declares 14 tables and
    a scope; the script index and the notes on 80 scripts are there. Not declared: what the project site would publish
    (`vm-map/entities-kuutei.toml`).
  - **Step 8 is done (2026-12-27):** three turns of ハインズ島 with a battle, a battle of the test menu, the save card, the shop,
    the world map, the base and the start of サダルキア run on both as the original has them (`engine-re.md`, "Maps, battles, the
    shop and home against the original"). One fault of the port came up and is fixed: op `0xd8`'s interrupt did not run inside a
    wait, so the faces stood still, those of 幻燐の姫将軍2 too.
  - **Step 10 is done (2026-12-27), M3:** every script rebuilds from Open Maid Script at the three levels, and `kuutei-base`
    carries the toolchain, thirteen events with their patch points, two helpers and the data kind `kuutei.tables`. Six examples
    play in the port, three of them on both targets. The guide is `modding/games/kuutei.md`.
  - **Step 11 is done (2026-12-27):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 幻燐の姫将軍2 (pg2, AGE 3.09H, catalog `S3IC309`, scripts `SYS3309`).** The user, 2026-12-26: "Go ahead and delete
  the merged branches, then let's pick up pg2 next". The third SYS3 game, and the first whose install has an append
  (`APPEND.AAI`). The work is on `feature/sys3` (merged there 2026-12-27) and stays off `develop` until the user says so. It stands at **P3** and
  **M3** since 2026-12-27.
  - **Steps 1 and 2 are done (2026-12-26), P0.** Every intake check passes: 572 scripts, 21 of them the append's; 1,620,397
    instructions, 207 distinct opcodes, 6 of them without a handler (`0x17`, `0x37`, `0x1c0`, `0x1c2`, `0x1c3`, `0x1c5`; 1,350
    sites, 1,340 of them `0x1c3`'s) and 22 that 戦女神2 never uses; 13,052 catalog entries in six archives, 862 of them placeholders
    and 95 names without a file, and the append's 677. Saved prefix `[140110, 1, 1404, 1, 1, 1]`, full banks
    `[247774, 2, 10920, 2, 2, 2]`. 22 settings pairs, no key and no file type the other games lack. The engine is pinned and
    compared with 3.37C (`engine-re.md`, "AGE 3.09H").
  - **Step 3 is done (2026-12-26), P1:** the profile, the engine build 3.09H (3.37C's child) and the ABI layer `SYS3309`. The
    catalog scan agrees with the intake, and no script passes an operand its handler does not read, but for the one of op
    `0x1a7`, which every build ignores alike.
  - **Steps 4 and 5 are done (2026-12-26):** what differs from 3.37C is read, and the build has 3.09H's rules
    (`engine-re.md`, "AGE 3.09H"). `drive.py --game pg2 native` drives the original.
  - **Step 6 is done (2026-12-26), P2:** every opcode its scripts use has a handler. The boot reaches `SC000`'s first page with none
    skipped, in the natural boot test and in `pg2-opening.steps`, and the screens are native's to the pixel but for the
    turning wait mark.
  - **Step 7 is done (2026-12-26), P3:** each engine loads the other's save, and the settings, the menu bar and the dialogs are
    3.09H's. `pg2-options.steps` leaves the same `SYS3REG.INI` on both targets.
  - **Step 9 is done (2026-12-26):** `pg2-data-tables.md` covers the tables, the maps' format, the enemies' routine and what a save
    keeps; `vm-map/globals-pg2.toml` names 586 globals and declares 14 tables and 3 scopes; the script index and the notes on
    93 scripts are there. Not declared: what the project site would publish (`vm-map/entities-pg2.toml`).
  - **Step 8 is done (2026-12-26):** fights, the world map, the shops and the first map were played on both side by side, and
    no difference was found that is not on record (`engine-re.md`, "Fights, the world map, the shops and a map against the
    original"). So was the opening movie, by its length, its end at a click and a test clip in its place.
  - **Step 10 is done (2026-12-27), M3:** every script rebuilds from Open Maid Script at the three levels, and `pg2-base` carries
    the toolchain, thirteen events, fourteen patch points, two helpers and the data kind `pg2.tables`. Six examples play in the
    port, three of them on both targets. The guide is `modding/games/pg2.md`.
  - **Step 11 is done (2026-12-27):** the references are current, and the engine's suite and the workspace gates pass.
  - **Open:** the play to the ending (P4), which is the user's.

  Done at P3 and M3, or where the user stops it.
- **Onboard 戦女神2 (bg2, AGE 3.37C, catalog `S3IC288`, scripts `SYS3288` and `SYS3290`).** The user, 2026-12-26, on logging
  the mod notes and turning to it: "Yeah, do all that and start on bg2". The second SYS3 game, taken in to show what is
  the generation's and what is an engine build's before SYS3 mods are designed
  (`superpowers/specs/2026-12-26-sys3-mods-notes.md`, whose §5 has its answers). The work is on
  `feature/sys3` (merged there 2026-12-26) and stays off `develop` until the user says so. It stands at **P3** and **M3** since 2026-12-26 (its
  manifest's `support`).
  - **Steps 1 to 3 are done (2026-12-26).** Every intake check passes (`build/games/bg2/intake.json`): 567 scripts, 85 of
    them loose, no append; 1,188,574 instructions, 195 distinct opcodes; 15,531 catalog entries in four archives, 611 of
    them placeholders. Saved prefix `[163370, 1, 903, 1, 1, 1]`, full banks `[577374, 2, 15824, 2, 2, 2]`. 23 settings pairs,
    one key the other games lack, `CDLABEL`, the name of the disc to ask for; `SAVEVERSION` is 200. One new file type, `.ACI`: a single picture's alpha
    section (`ACIF`) as a file of its own (`SO023.ACI`).
  - **Step 5 is done (2026-12-26):** `drive.py --game bg2 native` drives the original (`engine-re.md`, "Driving native
    AGE"), without the game's disc.
  - **Step 6 is done (2026-12-26), P2:** the boot reaches SC2990's first page with no opcode skipped, in the natural boot
    test and in `bg2-opening.steps`, and the title, the chapter picture and the pages are native's to the pixel but for
    the turning wait mark. The drawing, the text and the timed callbacks of 3.37C are written up in `engine-re.md`,
    "AGE 3.37C".
  - **Every opcode the scripts use has a handler (2026-12-26).** The last five were `0x84` (the text view), `0x2d` (SELMOVE),
    `0x13d` and `0x13c` (FIELD) and `0x7` (MOVECH). All but MOVECH's were compared with
    native in step 8.
  - **Steps 4 and 7 are done (2026-12-26), P3:** every row of the revision diff against 4.15D has a disposition, each engine
    loads the other's save, and the settings, the menu bar and the dialogs are 3.37C's (`engine-re.md`, "AGE 3.37C", whose
    last section lists the deliberate differences). `bg2-options.steps` leaves the same `SYS3REG.INI` on both targets.
  - **Step 9 is done (2026-12-26):** `bg2-data-tables.md` covers the tables, `vm-map/globals-bg2.toml` names 439 globals and
    declares 13 tables, and the script index and the script notes are there. Not declared: what the project site would publish
    (`vm-map/entities-bg2.toml`). The exporter reads the tables at a patch point of the boot, which this game has since step 10.
  - **The targeted comparisons of step 8 are done (2026-12-26). The play to the ending is not**, so the game stays at P3.
    Both targets were driven alike with `rand-seed 13`, and every page compared to
    the pixel. What differs is only the phase of a turning mark.
    - The new game, page by page with its choices: SC2990, then SC1000 and the towns after it, up to SC0110's RITE. The
      three runs from SC1000 on are 721 pages, none different.
    - Three later scenes, each started by itself from a patched title: SC2670 and SC0410 with the towns after them, and
      SC0590 up to its battle. None of their pages differs, and with them the opcodes only later scenes use (`0xc3`, `0xba`)
      have run on both. Of the title's extras, the room, its explanations, the music and all 17 pages of the item list.
    - The rest by hand: the field's walk and an encounter with its mosaic (op `0x35`), a battle with every command, won,
      lost and escaped from, an attack, a spell and a technique picture by picture, the swap of a character, the
      characters' pages, the formation, the store, buying and selling, a pushed object (op `0x7`), the teleport circles
      and the way there by 飛翔の耳飾り, the world map with the walk a scene makes on it (op `0x33`), the slides of BUNKI's and
      SBUNKI's windows, and saves with their copy, move and delete.
    - Three faults found and fixed: a number in `show-text` was left out, so the shops showed no prices; a fade whose
      blend takes longer than its interval froze the window until it was over ("Transitions" in `engine-re.md`, "Drawing in
      3.37C"); and no click ended a wait of a frame that has a timed mouse callback, so a battle hung once an escape
      failed ("ADV skip/input-state refresh" there).
    - **Not compared:** the story past SC0110 as one play, and the two galleries and the scenes not to be shown, which alone
      use op `0x19d` and play a message's voice again from the history.
  - **Step 10's script part is done (2026-12-26), M1:** milestone 2 of `superpowers/specs/2026-12-26-sys3-mods-design.md`, whose §14
    has what it built. A mod's page, its own scene, its startup script and a save inside the scene run on native AGE 3.37C as in
    the port.
  - **Step 10's M3 is done (2026-12-26):** milestone 3 of that design (its §14). `mods/bg2-base/` declares eleven events, accepts
    `bg2.tables` (the boot tables, and a part for a map, a shop or a crystal) and gives `give_item` and `recalculate`.
    `ModLuaLinkTests` binds every event on both revisions of the scripts, and `port/bg2-base-events.steps` raises all of
    them in play. `port/bg2-map-battle.steps` plays a map with a data file's part and a battle whose enemies a mod chose.
  - **What is left for P4:** one play from the first page to the ending on both targets, beyond the list above.

  Done at P3 and M3, or where the user stops it.
- **Onboard めいどいんばに～ (maidinbunny, AGE 0.87D, catalog `S3IC087`, scripts `SYS3087`).** The user, 2026-12-25: "I think
  it's about time we started looking at SYS3. I have games\maidinbunny set up, so we can do our usual process to try and
  integrate it." The first SYS3 game. The design is `superpowers/specs/2026-12-25-sys3-design.md`, whose §9 has the
  milestones and §13 what each built. All of it, the generation's, the game's and its mods', is on
  `feature/sys3` (merged there 2026-12-26) and stays off `develop` until the user says so. It stands at **P3** since 2026-12-25
  and **M3** since 2026-12-26 (its manifest's `support`, whose `limits` list what a mod cannot do there).
  - **Steps 1 to 3 are done (2026-12-25), milestones 0 and 1:** every intake check passes. 1,537 scripts, no append,
    423,613 instructions, 116 distinct opcodes. 3,150 catalog records in one archive (`DA.ALF`), 38 of them names without
    a file, 14 of those scripts. The engine is pinned in `ENGINES` from its file, and every operand contract is derived.
    The build `Age087D` states its own rules. The archive is in `../extracted-maidinbunny/`.
  - **Milestone 3 is done (2026-12-25):** the port boots to the title through the opening, and both equal native's pictures in
    every pixel (the spec's §13). The drawing opcodes, ops `0x4`, `0x6d`, `0x7e`, `0xaa` to `0xac` and `0xfd` have handlers, and
    writes are on for the shared save.
  - **Milestone 4 is done (2026-12-25), P2:** a new game reaches the first pages by its own boot route, and its text, waits and
    choices equal native's (the spec's §13; `engine-re.md`, "The text of 0.87D" and "The waits of 0.87D"). The boot test and
    `maidinbunny-opening.steps` go there.
  - **Milestone 5 is done (2026-12-25):** the music, from the disc's image or files ripped from it beside the game (the spec's
    §13; `engine-re.md`, "Music" under "ARCGameEngine 0.87D"). The same section's "Where the port differs from 0.87D on purpose"
    lists every deliberate difference; each later milestone adds its own there.
  - **Step 5 is done (2026-12-25), milestone 2:** `drive.py --game maidinbunny native` drives the original, once the disc image
    in the install is mounted.
  - **Milestone 6 is done (2026-12-25), P3, and with it the design:** every opcode, the saves (each engine loads the other's), the
    settings in `SYS3REG.INI`, the menu bar that holds them, and the launcher (the spec's §13).
  - **The targeted comparisons of step 8 are done (2026-12-25). The sweep to the ending is not**, so the game stays at P3.
    - **The field.** It runs in real time, so it was compared frame by frame inside both engines, with the same keys, the same
      random numbers and a clock of the harness: every global, FIELD's locals and the operands of every drawing opcode at
      the top of each frame. 10,600 cases (every room, with the story's progress, the items and the place drawn at
      random, the menu, and scripts put on an object by hand where no room led to them), 3.2 million frames: no
      difference but the one cell that keeps the clock's own value (`0x1cff`). They ran 77% of the instructions of the
      rooms, the events, the enemies and the items, and 1,313 of those 1,436 scripts. Left out were starts the game cannot reach, where native reads outside its own memory and
      crashes. The harness stubs the scenes, SAVE, LOAD and OPTION. It was scratch work and is not in the repository.
    - **The field's pictures.** 60 rooms after 40 frames equal native's in every pixel. This found the rule for
      copies that change size (`engine-re.md`, "Drawing" under "ARCGameEngine 0.87D"), which the port had wrong for smaller ones.
    - **The story.** 3,497 pages of 60 scenes (all but 64 of their text waits and choices), each pictured on both targets in the
      same order (2026-12-26). They are equal but for the turning page mark, which runs on its own clock, and three pages of S_010B,
      where Mina stands 4 pixels and a "?" 1 pixel to the left of native's. That is the PC's speed and stays (`engine-re.md`, "Where the port differs
      from 0.87D on purpose"). This found that the port squashed a letter of 48 dots whose picture is 32 wide (っ and ッ;
      `engine-re.md`, "The text of 0.87D"). Five of the scenes not played have no text page (S_001G, S_009N, S_019B, S_043, S_074);
      S_005A and S_029 were left out beside the explicit ones.
    - **The menu, the Option page, the saves and the music** are milestones 4 to 6 (the spec's §13).
    - **What is left for P4:** one play from the first page to the ending on both targets. A good part of it has to be
      played by hand or by a new driver of the field, because nothing in the game can be skipped with a command.
      19 scenes hold explicit text and the 15 `H_` scripts explicit pictures; no picture was taken of either. CGMODE, KAISO, END and
      STAFF were not compared.
  - **Step 9 is done (2026-12-25), M2's work.** The game has no `*INIT` tables: its data is in the scripts that use it. The data
    document `maidinbunny-data-tables.md` has the shape of a room, its objects and their flags, the items, the maps, the
    story flags and the saved state, and lists what is not decoded. The registry `vm-map/globals-maidinbunny.toml` has 250
    names and 7 record tables, and there are the script index and notes for 51 scripts
    (`vm-map/scripts-maidinbunny.toml`). Nothing is declared for the project's site:
    the names of items and places are pictures, and no table of the game holds a text.
  - **Step 10 is done (2026-12-26), M3:** milestones 4 and 5 of `superpowers/specs/2026-12-26-sys3-mods-design.md` (its §14). A package
    can change and add files, which continue the game's list, in the port and in an export for the original, and a save
    carries the mod list. `mods/maidinbunny-base/` declares six events and gives `give_item`, `heal` and `redraw`. Both script
    examples ran in the original as in the port, and `port/maidinbunny-base-events.steps` raises every event in play.
  - **Saves without a scene have no mod state.** The design's §7 leaves two things open for them: `maid.state`, and with it
    the question before a save that needs a mod which is not enabled. A save made in a mod's room warns today, and then the
    room's number opens nothing. Done when a design says when a session's state changes where the banks are replaced in the middle of a
    script, and both are built, or the user leaves them out.
  - **Three groups of the menu are there and do nothing:** ｾｰﾌﾞ and ﾛｰﾄﾞ, the right click, and the opacity. This game's catalog
    removes them, so the port draws them grayed for a catalog that keeps them. bg2's may.
  - **A translation does not reach this game's text.** The text catalogs (`superpowers/specs/2026-11-10-localization-design.md`)
    work on the SYS4 text native; `ShowSurfaceText` draws what the script says. A run here is one line, cut by the script
    and drawn whole, so what a translated line does at the window's edge is a decision to take first. Done when a language
    package's text shows in this game, or the design says why not.
  - **No revision diff:** no build the port has is near enough. The 84 opcodes that had a handler are read one by one
    against it instead (the spec's §6; `engine-re.md`, "0.87D's shared opcodes against the port").

  - **The project's site asks every game of the reference bundle for a shape** (`ome-site`, `src/lib/reference-model.mjs`, line 82), and
    this game has none, because its base mod accepts no data file. Done when the site takes a game without one, before the
    first release that carries this game reaches it.
  - **Tools for making rooms** wait for a real mod that needs them (the user's decision of 2026-12-26; the design's §9 and §11): a
    room is a script that a patch or a handler of `maidinbunny.room.ready` changes, and there is no data kind for one.

  Done at P3 and M3, or where the user stops it.
- **Onboard 天結いラビリンスマイスター (labyrinth, AGE 4.85Q, catalog `S4IC485`, scripts `SYS4485`).** The user, 2026-12-01:
  "Let's get labyrinth up to P3/M3 and into the site next, as it's the last SYS4 game we need to hit baseline
  compatbility with". The id is `labyrinth`, the install `games/labyrinth/` (`PROJECT-STRUCTURE.md`). It is the newest
  build taken in; the nearest supported one is 天冥のコンキスタ's 4.82J. Work is on `feature/labyrinth`. It stands at
  **P3** and **M3** since 2026-12-01 (its manifest's `support`).
  - **Step 1, the intake, is done (2026-12-01):** every check passes (`build/games/labyrinth/intake.json`). 609 scripts
    (458 base, 151 in two appends: `APPEND01.AAI` and `APPEND02.AAI`, selectors 1 and 2, with 502 and 877 entries),
    2,588,187 instructions, 366 distinct opcodes. Catalog: 23,094 entries in five archives, none a placeholder; it ships
    the font AGE Extend (`AGE-EXTEND.TTF`, file 53). Saved prefix `[970691, 1, 3242, 1, 1, 1]`, full banks
    `[6598415, 30, 135487, 2, 2, 2]`. 56 settings pairs, three keys the other games lack: `VOLUMELIMITSE` (70),
    `VOLUMELIMITBGM` (80) and `VOLUMELIMITVOICE` (100); its screen is 1600 by 900 and `SAVEVERSION` is 330. Two file
    types no other game has: `.MOC3` (231, Live2D Cubism 3 models; `engine-re.md`, "天結いラビリンスマイスター") and
    `.JSON` (230); its movies are `.MP4` (201) and its sounds `.XWM` (16,424), as 天冥のコンキスタ's are.
    - **11 opcodes have no handler, at 43,436 sites:** `0x364` (28,911, in 123 scripts), `0x363` (14,457, in 124),
      `0x358` and `0x35a` (18 each, in 4: INIT2, SC0140, HISTORY, SC1080), `0x398` (11, in 3: BTL, FIELD,
      SHOWPOP), `0x39b` (8, in 3), `0x393` (5, BTL), `0x391` (4, BTL), `0x1c9` (2, GENMAPANEL), `0x262` and `0x263` (1
      each, DRAWMINIMAP). No supported game uses any of them. Its scripts also load 231 Live2D models through op
      `0x341`, Cubism 3's `.MOC3`, which the port reads, moves and draws since 2026-12-01
      (`superpowers/specs/2026-12-01-cubism3-design.md` §10); the next item keeps what its checks could not compare.
    - **Opcodes it uses that a supported game never does:** 天冥のコンキスタ 28, 封緘のグラセスタ 38, 天結いキャッスルマイスター
      39, 珊海王の円環 56, 神のラプソディ 68, 天秤のLa DEA。 71, 魔導巧殻 76, 創刻のアテリアル 86, Kamidori 118, Verita 122,
      Himegari 130, 戦女神ZERO 134.
  - **Step 2, the dump, is done (2026-12-01):** its `AGE.EXE` is packed, and the unpacked module is linked
    incrementally; its graphics are Direct3D 11, and it links Live2D's Cubism SDK for Native, Core and Framework
    (`engine-re.md`, "天結いラビリンスマイスター"). The build is pinned in `ENGINES` with 14 accessors; it empties op `0x89`
    (`EMPTY_HANDLERS`), and ops `0x2ef` and `0x2f1` loop over their operands as 4.82J's do (`LOOP_INDEXED`). The
    Ghidra image `/labyrinth/4.85Q` has 807 names ported from `/tenmei/4.82J` and the registry. The revision diff
    against 天冥のコンキスタ has 62 opcode rows and 13 helpers that differ, and 27 opcodes only 4.85Q has (`engine-re.md`,
    "天冥のコンキスタ against 天結いラビリンスマイスター").
  - **Step 3 is done (2026-12-01):** the profile (`Profiles/labyrinth.json`, the build `Age485Q`, writes off), the
    registry's observation and `SYS4485` snapshot, the operand access applied, the catalog scan, the extractions
    (`../extracted-labyrinth/`).
  - **Step 4, the triage, is done (2026-12-01):** every one of the 92 opcode rows (62 `differs`, 30 `minor`) and 24
    helper rows has a disposition (`engine-re.md`, "天冥のコンキスタ against 天結いラビリンスマイスター, triaged"). Of
    the opcode rows, 39 noise, 9 built or designed elsewhere (4.60B's Live2D map, which the erase, the clear, the
    clone and the restart reach; its drawing is the Cubism 3 design's), 5 the same in practice (op `0x2f8`'s pan, the
    voice play's ready test, the movie's `SetLoop`, the Live2D slots' release in a numbered load), 9 not modelled (the
    text surface's lock moved from each glyph to each string; the window's dpi sizing, ops `0x353` and `0x2cf`), 29
    run by no script, and one real: op `0x9`'s scene reset releases the ten Live2D slots after the 1000 surfaces under
    the AutoFreeTex gate, built (2026-12-01: `GfxRules.SceneResetReleasesLive2DSlots` in `Age485Q`,
    `Age485QSceneResetTests`). Of the helpers, 20 noise, 2 not modelled, 1 built elsewhere, 1 the same in practice.
  - **Steps 5 and 6 are done (2026-12-01):** the native driving facts (`tools/drive/labyrinth.toml`) and the opening
    scenario, which both targets run; with the channel effects (ops `0x358`, `0x35a`, `0x363`, `0x364`) the port's
    natural boot reaches SN0000's first page, as native's does (the boot test and its `validate.py` gate). It stands
    at **P2**.
  - **Step 7's settings, shell and saves are done (2026-12-01):** its `AGERC.DLL` holds dialogs and menus of the sizes
    4.82J's has (their bytes are packed), and the shell needs no `ShellRules` change: `labyrinth-options.steps` leaves
    byte-identical `SYS4REG.INI` files on both targets. Each target loads the other's saves
    (`labyrinth-save-load.steps`) with only the time differing: the save's and SAVE.DAT's timestamps and play time, the
    panning background's start stamp (`+0x34`, native's `timeGetTime` against the port's clock) and RT.DAT's ignored
    record pointer. The profile writes. The three `VOLUMELIMIT` keys are built (`engine-re.md`, "天冥のコンキスタ against
    天結いラビリンスマイスター, triaged", the volume limits).
  - **Step 9 is done (2026-12-01), M2's work.** The data document `labyrinth-data-tables.md` (the boot and its options,
    the 40 tables INIT2 calls, the two appends' AUTORUN, the 22 hook chains, and the 12 tables and 10 chain scripts run
    on demand, laid out on the executed boot image), the registry `vm-map/globals-labyrinth.toml` with 730 names, 54
    record tables and the scopes `town` (1 to 99), `shop` (1) and `stage` (1 to 999), the boot's two patch points
    (`labyrinth.boot.data_layered`, `labyrinth.boot.data_ready`), the script index (609 scripts), 255 script notes
    (`vm-map/scripts-labyrinth.toml`) and the entity declarations (`vm-map/entities-labyrinth.toml`: 24 kinds, a loader
    for a stage's enemies, and the relations `given_in` and `joins_in`; of the export's 438 pictures, six are explicit).
    The layout tool gained 天結いラビリンスマイスター's 38 leaders. Every boot table lies above the saved prefix, so INIT2 rebuilds
    them on every boot and load; its load restore runs ops `0x358` and `0x35a`, the channel effects
    (`INIT2@0x546`..`0x783`). What M2 leaves open:
    - **The data document's "What is not decoded":** fields read but not understood (INIT's `G[0xf091]` and
      `G[0x50f45]`, the SCJUMP contexts 2 to 10 in play terms, the played flags 7000 to 7120, EBINIT's `G[0x3da5c4]`,
      the voice columns, the routine providers and battle animation cases, the growth level values, the terrain layers,
      the per-stage cells `G[0xf47c]` and `G[0x10804]`), the writer of story flag 8001, which gates `$2$SHINIT`'s
      offers, 47 recipes and every unit's first drop, the readings left likely (an item's column 0 price, a condition's
      turns, a stage's select number and battle music, the allied sides of COMMITBTL), and arrays with no reader or no
      writer. Each is done when that document and the registry say it.
    - **What the export leaves out:** 610 cells the builders write with no name (EBINIT's `G[0x3da5c4]`, GEINIT's
      `G[0x2afede]`, LAINIT's and OBINIT's undecoded flags, SKINIT's single cells and INIT2's constants at
      `G[0x3b1a64]`), 20 ADDITEM calls and one UNITECH call whose arguments are computed, the on-demand tables but a
      stage's enemies (the town's sites, the shop's offers, the card lists, the floor maps, and a stage's objects,
      deployment points and conditions), a stage's allies (which sides are allied is not decoded), the class changes
      (every one a level rule, with no loader), the dig tables (no reference from an object to its table), and the
      speakers, styles and voice settings.
  - **Step 10's M1 is done (2026-12-01)**, on `feature/labyrinth-modding`: every script gate passes (609 scripts: the
    round trip at core, fixed point and idiomatic level; 124 of 124 scenes equivalent in the core, idiomatic and
    patch-probe rebuilds; the empty plans reproduce all 609 byte for byte). One fault was the gate's, not the game's:
    `$2$SC6230` ends in TITLE, which draws a title voice with op `0x60`, so the original and rebuilt runs differed by
    chance; `oms-rebuild` now gives both runs a generator of one seed. `labyrinth-base` has its manifest, `layout/` and
    the ADV module `oms/adv.oms` (49 speakers, the line template with the face, the header's handlers and 57 library
    subs; the idiomatic round trip makes 26,235 template lifts, of the 26,652 pages the scripts start, and covers 75.8%
    of the instructions). The text catalogs export (175 files, 34,627 entries), and a small language package checks
    clean and draws SN0000's page and SC0000's first page of scene 1 in the port. The first mod,
    `example.labyrinth-prologue-line`, is scene 1's first page in a headless new game (`NaturalBootIntegrationTests`),
    and `labyrinth-prologue-line.steps` draws it at `SC0000@0x1005` and the game's page after it at `SC0000@0x1204` in
    the port and on native AGE, from the exported `SC0000.BIN` in a scratch copy. `docs/modding/games/labyrinth.md` is
    written.
  - **Step 10's M3 is done (2026-12-01)**. The survey of the 22 hook chains puts seven new points in
    `vm-map/patch-points-labyrinth.toml` (nine with the boot's): after SETSTAGE's walk of STINIT, after FIELD's walks of
    STAGEREADY, STAGEROUND and STAGECLOSE, after TOWN's walk of SIINIT and MART's of SHINIT, and in ADDEXP before an
    award to a member is applied. `mods/labyrinth-base/` declares nine events: `labyrinth.data.layered` and `.ready`,
    `labyrinth.stage.loaded`, `.ready`, `.round` and `.close`, `labyrinth.town.loaded`, `labyrinth.shop.loaded` and
    `labyrinth.experience.award` (its amount `experience_award_amounts[member]`, read and write); the registry gains
    `stage_result`. It accepts `labyrinth.tables` (the 45 boot tables at `labyrinth.data.layered`, and through the
    scopes a stage's objects, enemies and deployment points, the town's settings and sites and the shop's offers, each
    at its loader's event) and gives `give_item` (ADDITEM). `ModLuaLinkTests` binds every event on the install and runs
    INIT2, SETSTAGE, TOWN and MART with a data file's scoped parts, the helper, and the two examples,
    `example.labyrinth-shop-edits` and `example.labyrinth-event-log`. The chains with no point, and why, are in the
    points file's header. In the port, `port/labyrinth-base-events.steps` checks the boot's events, the item's name and
    the gift at the title. The manifest said M3 while play was P2, which `docs/adding-a-game.md` has wait for P3 ("M3
    needs M2 and P3"); P3 came the same day, and the events not raised in play below are what play past the prologue
    would prove. What it leaves open:
    - **The events not yet raised in play:** `labyrinth.town.loaded` and `labyrinth.shop.loaded`, with the town's or
      the shop's part on screen. `port/labyrinth-base-events-play.steps` raises `labyrinth.stage.loaded`, `.ready`,
      `.round` and `.close` and `labyrinth.experience.award` on the core loop's run (2026-12-04), which wins event
      battle 901 and fights in 902; 902 is won only with every room occupied (flag 6502), a whole stage of play before
      the town (TOWN, MART). Done when a port run raises both and shows the moved 雑貨屋 and item 201 on offer.
    - **The town's second walk:** SELSTAGE walks the SIINIT chain for a town area of the world map, only to test its
      background (`SELSTAGE@0xcb4`..`0xd01`), and raises no event, so a town part that empties the background is not
      seen there. Done when SELSTAGE's walk has a point, or play shows the test needs none.
  - **Step 8, the sweep (P4), started 2026-12-04** with the core loop: a new game through the prologue's 286 pages,
    event battle 901 (新胴部第一層南区域) won in 14 turns, 182 pages more to event battle 902 and a fight there (SELACT,
    BTL, COMMITBTL), at the same VM positions on both targets (`tools/drive/scenarios/labyrinth-field-battle.steps`).
    Done when the story is driven to its ending on both targets, with each difference fixed or listed. Its MP4s that
    declare no colour matrix (87, all 640 by 480 or smaller but ED) convert as BT.601 in the port; whether Media
    Foundation takes BT.709 for ED, 1600 by 900, is part of that check (`engine-re.md`, "The movies are H.264 and
    Windows Media").
- **labyrinth's Live2D on the information screen, against native (found 2026-12-01).** The Cubism 3 design's M3
  (`superpowers/specs/2026-12-01-cubism3-design.md` §10) compared the models on native's debug battle and on a scratch
  TITLE, and since the merge with 4.85Q's 100 brush slots the port's debug battle draws them as native's does (§10, the
  battle). The information screen's unit pages (INFOEN, which draws a unit's model in slot 0) list no unit in a fresh
  save (0 of 239), so neither target shows a model there. Done when an INFOEN unit page, from a save that lists units,
  is compared with native's shots (shift-tolerant where the pose holds still) and with `reference-diff` on the port.
- **Onboard 天冥のコンキスタ (tenmei, AGE 4.82J, catalog `S4IC482`, scripts `SYS4482`).** The user, 2026-11-30: "Let's
  get tenmei to P3/M3, along with bringing it into the game database site". The id is `tenmei`, the install
  `games/tenmei/` (`PROJECT-STRUCTURE.md`). It is the newest build taken in; the nearest supported one is
  封緘のグラセスタ's 4.72. Work is on `feature/tenmei`. It stands at **P3** and **M3** since 2026-11-30 (its manifest's
  `support`).
  - **Step 1, the intake, is done (2026-11-30):** every check passes (`build/games/tenmei/intake.json`). 605 scripts
    (336 base, 269 in four appends: `APPEND01.AAI` to `APPEND03.AAI` and `APPEND11.AAI`, selectors 1 to 3 and 11, with
    362, 5,565, 6,674 and 263 entries; `APPEND03.AAI`'s records are in two archives), 2,303,692 instructions, 343
    distinct opcodes. Catalog: 8,314 entries in five archives, two of them placeholders; it ships the font AGE Extend
    (`AGE-EXTEND.TTF`, file 23). Saved prefix `[887236, 1, 1010, 1, 1, 1]`, full banks
    `[3231372, 30, 151567, 2, 2, 2]`. 53 settings pairs, two keys the other games lack: `FONTLINESPACE` (80) and
    `SEARCHREGFILE` (0); its screen is 1600 by 900 and `SAVEVERSION` is 330. Four file types no other game has:
    `.MP4` (8, its movies), `.WMV` (1), `.CMO` (2, Visual Studio's compiled meshes) and `.DDS` (1); its sounds are
    `.XWM` (16,419), as 封緘のグラセスタ's are.
    - **11 opcodes have no handler, at 450 sites:** `0x392` (112, in 39 scripts), `0x389` (84, in 47), `0x38f` (81,
      in 46), `0x384` (55, in 38), `0x387` and `0x388` (50 each, in 38), `0x399` (6, in 3), `0x30c` (5, in 3: CONFIG1,
      INITREGINPUT, SYSTEM4), `0x396` (3), `0x386` and `0x390` (2 each, SELACT and STATUS). No supported game uses any
      of them; `0x384` to `0x39c` are new in 4.82J. All have handlers since 2026-11-30: op `0x30c`'s pad mode and the
      ten Direct2D ops (`superpowers/specs/2026-11-30-direct2d-drawing-design.md`).
    - **Opcodes it uses that a supported game never does:** 封緘のグラセスタ 17, 天結いキャッスルマイスター 28, 珊海王の円環 34,
      神のラプソディ 48, 天秤のLa DEA。 55, 魔導巧殻 58, 創刻のアテリアル 68, Kamidori 103, Verita 106, Himegari 113, 戦女神ZERO
      117.
  - **Step 2, the dump, is done (2026-11-30):** its `AGE.EXE` is not packed and is linked incrementally, as 4.72's is;
    its graphics are Direct3D 11 with Direct2D and DirectWrite, and its movies Media Foundation's media engine
    (`engine-re.md`, "天冥のコンキスタ"). The build is pinned in `ENGINES` with 14 accessors; it empties ops `0x89` and
    `0x2f8` (`EMPTY_HANDLERS`). The Ghidra image `/tenmei/4.82J` has 683 names ported from `/fuukan/4.72` and the
    registry. The revision diff against 封緘のグラセスタ has 199 rows that differ (`engine-re.md`, "封緘のグラセスタ against
    天冥のコンキスタ").
  - **Step 3 is done (2026-11-30):** the profile (`Profiles/tenmei.json`, the build `Age482J`, writes off), the
    registry's observation and `SYS4482` snapshot, the operand access applied, the catalog scan, the extractions
    (`../extracted-tenmei/`).
  - **Step 4, the triage, is done (2026-11-30):** every one of the 199 rows has a disposition (`engine-re.md`,
    "封緘のグラセスタ against 天冥のコンキスタ, triaged"): 68 noise, 6 built or designed elsewhere, 1 the same in
    practice, 4 not modelled, 105 run by no script, and 15 real ones to build: the numbered save's 0x300-byte graphics
    records (ops `0x19e`, `0x1a1`), `system:LimitInactiveInput` and the pads' gate, a movie's linear volume (op
    `0xc6`), the thumbnails' 32 bits (ops `0x1ae`, `0x1af`, read as noise at step 4 and corrected at step 7), the
    movies' codecs (ops `0x20f`, `0x236`, `0x241`), the CMO meshes, the three lights and the leaves (ops `0x329`,
    `0x32d` to `0x32f`, `0x33f`; the leaves are tinted after all: `engine-re.md`, "4.82J's CMO meshes and leaves"),
    the rain's and the snow's Direct3D 11 pixel centres (ops `0x326`, `0x327`; the polygon objects and the sprites
    land as 4.72's do: the same section, "Pixel centres"), and the clone's copy of a drawing (op `0x21d`, built
    with the Direct2D drawing). All are built (2026-11-30: `Age482J`'s rules, `Age482JSavesInputAndAudioTests`,
    `Age482JSceneEffectsTests`; the codecs in the FFmpeg SDK's revision 2, `deps-ffmpeg-ome-8.1.3-r2`).
  - **4.82J's leaves are not depth-tested, and no stage's leaves were compared with native.** Native draws them in the
    leaves' order with a depth buffer cleared every frame, so a nearer leaf drawn earlier hides what lies behind it,
    its transparent texels included; the port, whose polygon items have no depth, lowers them farthest first
    (`engine-re.md`, "4.82J's CMO meshes and leaves", which lists the port's other departures). STINIT's first stage
    with leaves is the entry `G[0x2e017c]` (`STINIT@0x1ba`, kind 4), behind the prologue and the first battles, which
    no driven run has reached; the leaves were looked at only lowered offline from HAPPA.CMO and FIRE.CMO. Done when
    a stage with weather 3 or 4 is compared with native, and the leaves are depth-tested as native's are unless that
    comparison shows the difference cannot be seen.
  - **Step 5, native driving, is done (2026-11-30):** `tools/drive/tenmei.toml` and the scenario `tenmei-opening`
    (the title, GAMESTART's メインシナリオ card, SN0000's first four pages) pass on native AGE (`engine-re.md`,
    "Driving native AGE"). Since op `0x30c` (the pad mode, `Age482JPadModeTests`) and the Direct2D drawing
    (`superpowers/specs/2026-11-30-direct2d-drawing-design.md`, its §9) the port's natural boot reaches SN0000's first
    page, and the scenario passes on the port too; the natural boot test and the full level's terminal gate check it.
  - **Step 6, the boot, is done (2026-11-30):** the natural boot reaches SN0000's first page
    (`NaturalBootIntegrationTests`), and `validate.py --level full --game tenmei` has it as its terminal gate: 111 of
    111 gates passed on `b79cde23`.
  - **Step 7's settings, shell and saves are done (2026-11-30):** the shell needs no `ShellRules` change,
    `tenmei-options.steps` leaves byte-identical `SYS4REG.INI` files on both targets, and each target loads the other's
    saves with only the time differing (`tenmei-save-load.steps`); the profile writes (`engine-re.md`, "封緘のグラセスタ against
    天冥のコンキスタ, triaged", step 7).
  - **Step 9 is done (2026-11-30), M2's work.** The data document `tenmei-data-tables.md` (the boot and its options, the
    30 tables INIT2 calls, the four appends' AUTORUN, the 9 hook chains and the 4 tables run on demand, laid out on the
    executed boot image), the registry `vm-map/globals-tenmei.toml` with 579 names, 35 record tables and the scopes
    `look_class` (11 to 973), `battle_effect` (10 to 713) and `map` (1 to 503), the boot's two patch points
    (`tenmei.boot.data_layered`, `tenmei.boot.data_ready`), the script index (605 scripts), 286 script notes
    (`vm-map/scripts-tenmei.toml`) and the entity declarations (`vm-map/entities-tenmei.toml`: 10 kinds and the
    relations `given_in` and `joins_in`; of the export's 438 pictures, one is explicit). The layout tool gained
    天冥のコンキスタ's 29 leaders and reads a selector of two digits (`$11$`). No boot table needs an opcode the port lacks;
    SYSTEM4 runs op `0x30c` on every boot and load (`SYSTEM4@0x230`), and SETMAPTEX, which INIT2 runs on a load in the
    field, ends with `0x384`, `0x387` and `0x388` (`SETMAPTEX@0x367`..`0x386`). What M2 leaves open:
    - **The data document's "What is not decoded":** fields read but not understood (the scene pass's five state cells,
      CLINIT's `G[0x1371e0]`, the battle gauge, the area shapes, the army counts, stat column 6), whether a load adds
      the appends' cap bonuses a second time, why FIELD copies the item and unit routine arrays and back, the SCJUMP
      contexts in play terms, and arrays with no reader or no writer. Each is done when that document and the registry
      say it.
    - **What the export leaves out:** 252 cells the builders write with no name (191 in CLINIT's undecoded
      `G[0x1371e0]`, the rest INIT2's own constants), 15 ADDITEM calls whose arguments are computed, no loader for the
      on-demand MPINIT and USINIT (so a stage lists no enemies), the briefings and the missions' texts (strings of
      tables keyed by the stage, which the export publishes only as a kind's own text), CLINIT's class picture (the
      screen that shows it is not decoded; a class shows its battle look's pictures) and the field's object kinds.
  - **Step 10's M1 is done (2026-11-30)**: every script gate passes (605 scripts; 185 of 185 scenes equivalent in the
    core, idiomatic and patch-probe rebuilds), with no toolchain fault found. `tenmei-base` has its manifest, `layout/`
    and the ADV module `oms/adv.oms` (62 speakers, the line template, the header's 31 handlers and 37 library subs; it
    lifts 26,707 of the scenes' 29,078 pages, and 2,326 of the rest carry furigana). The text catalogs export (191
    files, 32,974 entries), and a small language package checks clean and draws SN0000's and SC2000's first pages in the
    port. The first mod, `example.tenmei-prologue-line`, is SC2000's first page in a headless new game
    (`NaturalBootIntegrationTests`), and the port draws it where `tenmei-prologue-line.steps` expects.
    `docs/modding/games/tenmei.md` is written, and the profile names the publisher's banner and cover. On native AGE,
    `tenmei-prologue-line.steps` passes on the exported `SC2000.BIN` too: the line at `SC2000@0xf84` and the game's page
    after it at `SC2000@0xfc4` (2026-11-30).
  - **Step 10's M3 is done (2026-11-30)**. The survey of the 9 hook chains and the 4 tables run on demand puts four new
    points in `vm-map/patch-points-tenmei.toml` (six with the boot's): after SETMAPDATA's walk of MPINIT and USINIT, at
    SETCP's exit after CPINIT, where FIELD marks a won stage, and in ADDEXP before an award is added.
    `mods/tenmei-base/` declares six events: `tenmei.data.layered` and `.ready`, `tenmei.map.loaded`,
    `tenmei.stage.won`, `tenmei.class_look.loaded` and `tenmei.experience.award` (its amount `experience_award`, read
    and write); the registry gains that name and `field_unit_in_work`. It accepts `tenmei.tables` (the 29 boot tables at
    `tenmei.data.layered`, and through the scopes a map's setting, rows and unit setup and a class's look, each at its
    loader's event) and gives `give_item` (ADDITEM). `ModLuaLinkTests` binds every event on the install and runs INIT2,
    SETMAPDATA and SETCP with a data file's scoped parts, the helper, and the two examples, `example.tenmei-map-edits`
    and `example.tenmei-event-log`. The chains with no point, and why, are in the points file's header. In the port,
    `port/tenmei-base-events.steps` checks the boot's events, the item's name and the gift at the title, then plays a
    new game into the first stage, where `tenmei.map.loaded` comes with the map part applied and
    `tenmei.class_look.loaded` for the units placed; `port/tenmei-base-events-play.steps` raises
    `tenmei.experience.award` and `tenmei.stage.won` on the core loop's run, the first stage won, and shows the
    example's class look part, クラウス drawn with ヘルミィナ's sheets (2026-12-04). What it leaves open:
    - **The on-demand tables without a part:** BTANINIT's battle effects, which FIELD walks once for each part of the
      animation in play, writing the part's record, have no event, so `tenmei.tables` refuses them, as it does the
      roster ADDUNIT writes into the save. Done when the effects have a point and a scope, or the guide says why not.
  - **What the database shows that reads poorly** (the points the site's plan §28 left for the user's look; the user,
    2026-12-01: backlog them). Each is in OME's declarations (`vm-map/entities-tenmei.toml`) or the registry
    (`vm-map/globals-tenmei.toml`), not in the site's code:
    - **A skill's "Charm"** is a value from 5 to 50 on seven skills (`skill_charm_values`, which CALCDAMAGE copies into
      `exchange_charm`), and its note says only that a unit of the player's side may use the skill. Done when the
      note says what the value does in an exchange, as far as the registry knows it.
    - **Rows without their column:** an item's "Skills by level" and a stage's mission rewards and items show their
      values without the level or the mission slot each belongs to, since no facet names those rows' columns. Done when
      a declaration names them and the pages show each value with its level or slot.
    - **An awakening goal does not name its character,** though its id is 30 × the character + the goal. Done when
      its page names and links the character.
  - **Step 8, the sweep (P4), started 2026-12-04** with the core loop: a new game through the opening, the sortie
    screen, stage 1 (序説　闇の力を操りし者) won in five turns with three fights' awards, RESULT's STAGE CLEAR and scene
    3000 to the camp, at the same VM positions on both targets (`tools/drive/scenarios/tenmei-field-battle.steps`).
    The camp's background movie came out darker in the port, which converted every movie as BT.601; it now converts
    with the matrix a stream declares (`engine-re.md`, "The movies are H.264 and Windows Media"). Done when the story
    is driven to its ending on both targets, with each difference fixed or listed; what Media Foundation takes for
    the third append's ED, 1600 by 900 with no colour matrix declared, is part of that check.
- **Onboard 封緘のグラセスタ (fuukan, AGE 4.72, catalog `S4IC472`, scripts `SYS4472`).** The user, 2026-11-30: "Let's
  push the pending doc commits, then get fuukan up to P3/M3 status". The id is `fuukan`, the install `games/fuukan/`
  (`PROJECT-STRUCTURE.md`). It is the newest build taken in; the nearest supported one is 天結いキャッスルマイスター's
  4.60B. Work is on `feature/fuukan`. It stands at **P3** and **M3** since 2026-11-30 (its manifest's `support`).
  - **Step 1, the intake, is done (2026-11-30):** every check passes (`build/games/fuukan/intake.json`). 1,531 scripts
    (1,119 base, 412 in four appends: `APPEND01.AAI` to `APPEND04.AAI`, selectors 1 to 4, 928, 2,694, 119 and 1,244
    entries), 2,841,312 instructions, 342 distinct opcodes. Catalog: 22,982 entries in six archives, none of them
    placeholders; it ships the font AGE Extend (`AGE-EXTEND.TTF`, file 35), `AGERC.DLL` and nine `.X` meshes. Saved
    prefix `[1594277, 21, 3009, 1, 1, 1]`, full banks `[9452673, 50, 352406, 2, 2, 2]`. 51 settings pairs, no key the
    other games lack; its screen is 1600 by 900 and `SAVEVERSION` is 320. One file type no other game has: `.XWM`
    (13,901), xWMA audio, XAudio2's format (`engine-re.md`, "天結いキャッスルマイスター against 封緘のグラセスタ"); its 90
    movies are `.MPG`, and it has no Live2D model.
    - **9 opcodes have no handler, at 1,387 sites:** `0x35c` and `0x35d` (642 each, in 234 scripts), `0x360` (31, in
      nine), `0x35b` (26, in seven), `0x361` (26, all in GAMECLEAR), `0x35f` (12, in ten), `0x354` (6, SAVE), `0xd8`
      (FIELD) and `0x353` (INITREGWIN), one each. No supported game uses any of them; `0x353` to `0x361` are new in
      4.72.
    - **Opcodes it uses that a supported game never does:** 天結いキャッスルマイスター 22, 珊海王の円環 26, 天秤のLa DEA。 45,
      神のラプソディ 46, 魔導巧殻 50, 創刻のアテリアル 61, Kamidori 98, Verita 100, Himegari 112, 戦女神ZERO 112.
  - **Step 2, the dump, is done (2026-11-30):** its `AGE.exe` is not packed, is linked incrementally and is built with
    Visual Studio 2017 (`engine-re.md`, "封緘のグラセスタ"). `dump_engine.py` keeps a module loaded at its preferred
    base without reading its relocations, and `operand_access.py` and `revision_diff.py` read the incremental-link
    jumps as their targets (`EngineFacts.jumps`). The build is pinned in `ENGINES` with 14 accessors; 4.60B's
    `vm_pointer_operand_slot` is inlined into op `0x65`. The Ghidra image `/fuukan/4.72` has 636 names ported from
    `/amayui/4.60B` and the registry. The revision diff against 天結いキャッスルマイスター has 271 rows that differ, most by
    the new compiler's inlining (`engine-re.md`, "天結いキャッスルマイスター against 封緘のグラセスタ").
  - **Step 3 is done (2026-11-30):** the profile (`Profiles/fuukan.json`, the build `Age472`, writes off), the
    registry's observation and `SYS4472` snapshot, the operand access applied, the catalog scan, the extractions.
  - **Step 4, the triage, is done (2026-11-30):** every differing row has a disposition (`engine-re.md`,
    "天結いキャッスルマイスター against 封緘のグラセスタ, triaged"). Op `0xd8`, the interval interrupt, the new ops
    `0x353`, `0x354` and `0x361`, and the real rows are ported: the numbered save's 32 sound-effect ids, the 32
    sound-effect channels, XAudio2's volume law, the BGM's music route through the catalog's track list, the xWMA
    decoder and the sound ops `0x35b`, `0x35c`, `0x35d`, `0x35f` and `0x360` (each row's "The port:"). What departs:
    - **The first pass ends at the loop's end.** Godot's wave stream has one loop region, so a first pass that ends
      elsewhere than the loop is not kept; every track's row of `global-int 0x1a1387` ends both at the same place.
      A track played without a loop ignores the first pass's end too.
    - **A master change reaches every source at once**, where native gives it to a source at its next volume set.
  - **Step 5, native driving, is done (2026-11-30):** `tools/drive/fuukan.toml` and the scenario `fuukan-opening`
    (`engine-re.md`, "Driving native AGE"). The profile reads 40 frame records, since SYSTEM4 preloads four draw
    scripts into records 28 to 31, and writes `display:WindowFlexible` 1 for a 1600 by 900 client. A killed native
    run leaves `$$AGE.TMP` in the profile folder, which makes the next start ask 「前回正常終了しませんでした．」; the
    profile answers No. Native saves for step 7 are in the driver's sandbox `p3`: slot 1 on SN0000's first page, slot
    2 on its fourth.
  - **Step 6, the natural boot, is done (2026-11-30):** the opening scenario passes on both targets at the same VM
    positions (`engine-re.md`, "Checked against native AGE (step 6, 2026-11-30)").
  - **Step 7 is done (2026-11-30):** 4.72's shell, settings and saves are checked against native and the profile
    writes (`engine-re.md`, "The shell, the settings and the saves"), and its `AGERC.DLL` map is ported
    (`engine-re.md`, "AGE 4.72's AGERC map"). Its field symbols were checked against native on the core loop sweep's
    run of 2026-12-04 (`engine-re.md`, the same section's "Checked against native"), and FIELD's symbol slots and radius
    are named (`map_symbol_*`, `field_clash_radius`).
  - **Step 9's export is done (2026-11-30):** `vm-map/entities-fuukan.toml` publishes 16 kinds (units, items, skills,
    cards, card combinations, formations, quests, places, arena matches and prizes, 魔王石, trade facts, the glossary,
    the character book, the rules book and the objectives) and the relations `given_in` (ADDINV), `added_in`
    (ADDITEM's key items), `joins_in` and `found_in`; 8 of the export's 1,190 pictures are explicit. The registry
    gained value facets, two references (an item's wearers, a quest's target) and the names `item_in_work` and
    `item_count_in_work`. What it leaves open:
    - **What the export leaves out:** 754 cells the builders write with no name, all in EBINIT's undecoded
      G[0x6d2117], G[0x7cb177] and G[0x7cec0f]; 11 ADDINV calls (OBJACT, RESULT, MPEV016 and the shops), 2 UNITECH
      calls (EMPLOY, GAMESTART) and one ADDGEM call (OBJACT) whose arguments are computed; an item's kind, which
      AFINIT's grid names by class and kind and no facet can, the elements, which no list names, and price columns 0
      and 1, which the document does not tell apart; the generated mazes, the world map's areas and the arena's
      missions, which have no kind. Done when the data document and the registry say each and the declarations take
      it.
  - **Step 10's M1 is done (2026-11-30):** every script gate passes (1,531 scripts; 205 of 205 scenes equivalent in
    the core, idiomatic and patch-probe rebuilds), with no toolchain fault found. `fuukan-base` has its manifest,
    `layout/` and the ADV module `oms/adv.oms` (91 speakers, the line template, the header's handlers and 43 library
    subs; it lifts 12,818 of the scenes' 27,616 pages, and 14,757 of the rest carry furigana). The text catalogs export
    (252 files, 36,755 entries) and a small language package checks clean and draws SN0000's first page in the port.
    The first mod, `example.fuukan-prologue-line`, is SC0000's first page in a headless new game
    (`NaturalBootIntegrationTests`), and both targets draw it at the same positions (`fuukan-prologue-line.steps`).
    `docs/modding/games/fuukan.md` is written.
  - **Step 10's M3 is done (2026-11-30).** The survey of the 29 hook chains puts five new points in
    `vm-map/patch-points-fuukan.toml` (seven with the boot's): after SETFLOOROBJ's walk of FLINIT, SETENC's of ENINIT,
    SETPARTY's of ESINIT and SETSALE's of SHINIT, and in ADDEXP before an award is added. `mods/fuukan-base/` declares
    seven events: `fuukan.data.layered` and `.ready`, `fuukan.floor.loaded`, `fuukan.encounter.loaded`,
    `fuukan.party.loaded`, `fuukan.shop.loaded` and `fuukan.experience.award` (its amount `script_argument`, read and
    write); the registry gains that one name. It accepts `fuukan.tables` (the 47 boot tables at `fuukan.data.layered`,
    and through the scopes a place's objects, an encounter group's patterns, an enemy formation's slots and a studio
    shop's wares, each at its loader's event) and gives `give_experience` (ADDEXP). `ModLuaLinkTests` binds every
    event on the install and runs INIT2, SETFLOOROBJ, SETENC, SETPARTY and SETSALE with a data file's four scoped
    parts, the helper, and the two examples, `example.fuukan-shop-edits` and `example.fuukan-event-log`. The chains
    with no point, and why, are in the points file's header. In the port, `port/fuukan-base-events.steps` checks the
    boot's events and the item's name at the title, then saves a new game and loads it, where the helper's gift raises
    `fuukan.experience.award`. What it leaves open:
    - **The events not yet raised in play:** `fuukan.encounter.loaded` and `fuukan.shop.loaded`, with the shop's
      edited stock on screen. `port/fuukan-base-events-play.steps` raises `fuukan.floor.loaded`,
      `fuukan.party.loaded` and `fuukan.experience.award` from RESULT on the core loop's run (2026-12-04), whose one
      battle is SC4000's, not a field symbol's: map 703's symbol walks the far bank of the river. Done when a port run
      raises both, from a symbol's battle and the studio, and the studio's shop 1 shows three of ブラウザガ改.
    - **The on-demand tables without a part:** EVINIT's event CGs, CSINIT's standing pictures, PAINIT's battle packs,
      FSINIT's guest sorties, DUINIT's fixed battles, BTANINIT's battle effects, LOINIT's first battle logic, MZINIT's
      maze cells and COINIT's leader sprites have no event at their walks, so `fuukan.tables` refuses them, as it does
      the item instances ADDASSET writes into the save. Done when each has a point and a scope, or the guide says why
      not.
    - **No item helper.** The amayui pattern's `give_item` needs ADDINV or ADDASSET, which take a flags argument and
      read cells the registry does not name (G[0x85d93c], G[0x11bf3d]; G[0x85d939] and G[0x85d93b] are `item_in_work`
      and `item_count_in_work` since step 9's export), so the helper is `give_experience`. Done when those cells are
      named and a `give_item` through ADDINV is tested, or the guide says why not.
  - **Step 8, the sweep (P4), started 2026-12-04** with the core loop: a new game through the prologue, the field
    tutorial and 東ウストーヌ渓谷 to the battle at 谷底の川, won and back on the field, at the same VM positions on both
    targets (`tools/drive/scenarios/fuukan-field-battle.steps`). Done when the story is driven to its ending on both
    targets, with each difference fixed or listed.
- **Onboard 天結いキャッスルマイスター (amayui, AGE 4.60B, catalog `S4IC450`, scripts `SYS4450`).** The user, 2026-11-29:
  "Let's onboard amayui and get it to P3/M3". The id is `amayui`, the install `games/amayui/` (`PROJECT-STRUCTURE.md`).
  It is the newest build taken in; the nearest supported one is 珊海王の円環's 4.48I. Work is on `feature/amayui`. It
  stands at **P3** and **M3** since 2026-11-29 (its manifest's `support`), with its models drawn.
  - **Step 1, the intake, is done (2026-11-29):** every check passes (`build/games/amayui/intake.json`). 941 scripts
    (565 base, 376 in five appends: `APPEND01.AAI` to `APPEND05.AAI`, selectors 1 to 5, 678, 261, 1,689, 425 and 918
    entries), 2,717,721 instructions, 338 distinct opcodes. Catalog: 21,109 entries in eight archives, none of them
    placeholders; it ships the font AGE Extend (`AGE-EXTEND.TTF`, file 44), `AGERC.DLL` and one model, `SAKURA1.X`.
    Saved prefix `[1015792, 1, 3421, 1, 1, 1]`, full banks `[7375580, 30, 130205, 2, 2, 2]`. 51 settings pairs, no
    key the other games lack; its screen is 1280 by 720 and `SAVEVERSION` is 320. Three file types no other game
    has: `.MOC` (335) and `.MTN` (330), Live2D models and motions, which `SETL2DMOC` names, and `.PNG` (437). The
    install has no Live2D library of its own. Its 180 movies (171 base, 9 in the appends) are all `.MPG`, MPEG-1
    program streams with MPEG-1 video and MPEG audio of layer I or II, which the port's FFmpeg build decodes
    (`native/ome_movie_ffmpeg/ffmpeg-source.json`). No catalog entry or script names an MP4, so 4.60B's MP4 path
    through Media Foundation (`engine-re.md`, "珊海王の円環 against 天結いキャッスルマイスター") goes unused.
    - **13 opcodes have no handler, at 32,094 sites:** `0x308` (31,279 sites in 345 scripts), `0x345` and `0x341`
      (437 and 335, in the six `SETL2DMOC` scripts), `0x34d` (12, in BTL), `0x349`, `0x342`, `0x344`, `0x34e` and
      `0x352` (4 to 7 each, in BTL, INFOEN, INFOIT and TITLE), and `0x2b` (SC2740), `0x1d7` and `0x1d8`
      (`$3$AUTORUN`) and `0x30a` (SYSTEM4), one each. No supported game uses any of them.
    - **Opcodes it uses that a supported game never does:** 珊海王の円環 26, 神のラプソディ 37, 天秤のLa DEA。 46, 魔導巧殻
      48, 創刻のアテリアル 58, Kamidori 89, Verita 95, Himegari 101, 戦女神ZERO 107.
  - **Step 2, the dump, is done (2026-11-29):** its `AGE.EXE` is packed, as 4.48I's is, and loads at `0x400000`. The
    build is pinned in `operand_access.py` `ENGINES` with 4.48I's 15 accessors, aligned against 珊海王の円環 and
    神のラプソディ unanimously. The Ghidra image `/amayui/4.60B` has its names ported from `/sankai/4.48I` and the
    registry. The revision diff against 珊海王の円環 has 36 rows that differ (`engine-re.md`, "珊海王の円環 against
    天結いキャッスルマイスター"); 21 opcodes are only 4.60B's. Its packer API sites are not restored and its imports not
    typed, as for the other packed games.
  - **Step 3, the profile, is done (2026-11-29):** `Profiles/amayui.json`, the engine build `Age460B` declared from
    4.48I, the registry's observation and `SYS4450` snapshot, and operand access for the opcodes its scripts use. Its
    outputs are in `build/games/amayui/` and its archives in `../extracted-amayui/`. `validate.py --level workspace
    --game amayui` passes.
  - **Step 4, the triage, is done (2026-11-29):** every row of the revision diff has a disposition (`engine-re.md`,
    "珊海王の円環 against 天結いキャッスルマイスター, triaged"). The real ones are Live2D's: its records are a fourth map
    that the frame walks draw in handle order, that erasing, cloning and clearing objects take with them, and that a
    load clears after releasing the ten slots. The movies' Media Foundation path, device loss and touch gestures are
    not modelled; a user-defined character's measure in AGE Extend is the port's already. Of the 13 opcodes without a
    handler, `0x308`, `0x30a`, `0x2b` (a tile transition, SC2740), `0x1d7` and `0x1d8` (the sound manager's
    lists, `$3$AUTORUN`) are read there and the eight Live2D ones in "4.60B's Live2D". The game adds no settings
    key; its new file types, `.MOC`, `.MTN` and the models' `.PNG` textures, are the Live2D runtime's to read.
  - **Step 5, native driving, is done (2026-11-29):** `tools/drive/amayui.toml` and the scenario `amayui-opening`
    (`engine-re.md`, "Driving native AGE"). The title's and GAMESTART's Live2D model never stops moving, so native's
    `settle` cannot end there.
  - **Step 6, the boot, is done (2026-11-29):** the natural boot reaches SN0000's first page
    (`NaturalBootIntegrationTests`), and `validate.py --level full --game amayui` has it as its terminal gate. The
    boot reached `0x308`, `0x1d7`, `0x1d8` and the Live2D ops; those and `0x30a`, twelve in all, have handlers
    (`Age460BOpsTests`). `catalog-scan`: one opcode without a handler, `0x2b` (SC2740). The opening scenario passes on
    both targets with the same VM positions. Their screens differed by the Live2D model, and on the title and
    GAMESTART by the stone pillar at the right, which is one of the title model's layers: since the model draws, the
    port's pillar matches native's. SN0000's sky drifts, so the port's `settle` does not end on its pages.
  - **Step 7, the handlers, the build rules, settings, the shell and saves, is done but for Live2D (2026-11-29):** op
    `0x2b`, the tile transition, has its handler (`engine-re.md`, "The tile transition"; `TileTransitionTests`), so
    `catalog-scan` finds no opcode without one; its frames have not been compared with native's. The DLL's one new
    export, `_SetNameLenMax@20`, sets the save comment's length (`Age460B`'s `NameLengthExport`); the settings and the
    saves match native both ways (`amayui-options.steps`, `amayui-save-load.steps`), and the profile writes. The save
    check found the header's second word, the saving frame's parent, which the port wrote as 0 in every game
    (`engine-re.md`, step 7 in "珊海王の円環 against 天結いキャッスルマイスター, triaged").
  - **Live2D (2026-11-29).** The 11 ops `0x341` to `0x352` load and draw Live2D Cubism 2 models, through Live2D's
    SDK 2.0.06 linked into `AGE.EXE` (`engine-re.md`, "4.60B's Live2D"). The user, the same day: "It's a pretty core
    part of Amayui's look and feel so I wouldnt call us P3 complete without it". The port has its own runtime
    (`superpowers/specs/2026-11-29-live2d-design.md`), built from the reverse engineering of `AGE.EXE`, M0 to M3. The
    title's model and four battle models, two of them with warp deformers or a keyed object over five parameters,
    draw and move equal to native's floats bit for bit (`tools/live2d_check.py`; the design's §10). The battle is the
    title's debug battle (`example.amayui-debug-menu`, `amayui-debug-battle.steps`): stage 1 has no enemy. Not yet
    seen: a model on the info screen INFOEN, which shows one only for a unit seen in battle, and a retail battle.
  - **Step 9 is done: M2 (2026-11-29).** The data document `amayui-data-tables.md` (the boot and its options, the 40
    tables INIT2 calls, the five appends' AUTORUN, the 19 hook chains and the 9 tables run on demand), the registry
    `vm-map/globals-amayui.toml` with 782 names, 54 record tables and the scopes `shop` (1 to 2), `drill_trainee` (50 to
    56) and `stage` (1 to 999), the boot's two patch points (`amayui.boot.data_layered`, `amayui.boot.data_ready`), the
    script index (941 scripts), 362 script notes (`vm-map/scripts-amayui.toml`) and the entity declarations
    (`vm-map/entities-amayui.toml`: 23 kinds, the relations `given_in`, `taken_in` and `joins_in`, and the stage
    catalog's loader for each stage's enemies and allies; 34 of the export's 987 pictures are explicit, the naked and
    bare-breasted monster figures and portraits and the fourth append's magazine covers). The layout tool gained
    天結いキャッスルマイスター's 38 leaders. What M2 leaves open:
    - **The data document's "What is not decoded":** fields read but not understood (the objectives' bit 1, EBINIT's
      voice columns and boss kinds, SKINIT's eight unnamed fields, RTINIT's step tests, the castle cells' kind 1,
      DPINIT's unread arrays), arrays with no reader or no writer, and the stage chains past their dispatch. Each is
      done when that document and the registry say it.
    - **What the export leaves out:** 594 cells the builders write with no name (373 of them in eight SKINIT arrays, 87
      in LAINIT's, 77 in OBINIT's, 49 in INIT2's inline rows), 14 ADDITEM calls and one UNITECH call whose argument is
      computed, the facilities, castle regions, recipes and dig tables, which have no kind yet (the facilities' names
      and lines are globals outside their table), and references the registry lacks (a stage's labyrinth, a recipe's
      output, a mission's stage, a field object's dig table). 23 gimmick units' portraits are an empty 16 by 16 picture
      and 7 topics' the game's NO IMAGE placeholder, which the exporter cannot skip. The lamias' figures (scales and
      claws over the breasts and groin) are not listed as explicit, as 珊海王の円環's leaf covers are not; a reviewer may
      decide otherwise.
  - **Step 10's M1 is done (2026-11-29):** every script gate passes (941 scripts; 206 of 206
    scenes equivalent in the core, idiomatic and patch-probe rebuilds), with no toolchain fault found. `amayui-base`
    has its manifest, `layout/` and the ADV module `oms/adv.oms` (70 speakers, the line template, the header's
    handlers and 41 library subs; lift coverage 69.2%, 25,260 of the scenes' 30,079 pages, the rest nearly all
    furigana). The text catalogs export (343 files, 38,099 entries) and a small language package checks clean. The
    first mod, `example.amayui-prologue-line`, is SC0000's first page in a headless new game
    (`NaturalBootIntegrationTests`), and both targets draw it at the same positions (`amayui-prologue-line.steps`);
    the language package draws SN0000's first page in the port. `docs/modding/games/amayui.md` and the launcher's art
    are written.
  - **Step 10's M3 is done (2026-11-29).** The survey of the 19 hook chains puts
    seven new points in `vm-map/patch-points-amayui.toml` (nine with the boot's): after SETSTAGE's walk of STINIT,
    after FIELD's walks of STAGEREADY, STAGEROUND and STAGECLOSE, after SHOP's walk of SHINIT, at SETDRILL's exit after
    DRINIT, and in ADDEXP before an award is added. `mods/amayui-base/` declares nine events: `amayui.data.layered`
    and `.ready`, `amayui.stage.loaded`, `.ready`, `.round` and `.close` (with the result `stage_result`),
    `amayui.shop.loaded`, `amayui.drill.loaded` and `amayui.experience.award` (its amount `experience_award_amount`,
    read and write); the registry gains those two names. It accepts `amayui.tables` (the 45 boot tables at
    `amayui.data.layered`, and through the scopes a stage's objects, enemies and deployment points, a shop's settings
    and offers and a pupil's drills, each at its loader's event) and gives `give_item` (ADDITEM). `ModLuaLinkTests`
    binds every event on the install and runs INIT2, SETSTAGE, SHOP and SETDRILL with a data file's three scoped parts,
    the helper, and the two examples, `example.amayui-shop-edits` and `example.amayui-event-log`. The chains with no
    point, and why, are in the points file's header. In the port, `port/amayui-base-events.steps` checks the boot's
    events, the item's name and the helper's gift at the title, and `port/amayui-base-events-play.steps` raises
    `amayui.stage.loaded`, `.ready` and `.round` and `amayui.drill.loaded` on a floor reached from the debug menu's
    castle. What it leaves open:
    - **The event not yet raised in play:** `amayui.shop.loaded`, and the shop's edited offer on screen, which need
      the castle's shop. `amayui.stage.close` and `amayui.experience.award` were raised in play on 2026-11-29 from
      the sweep's saves (the port with `example.amayui-event-log`): `stage=1 result=1 turn=19` as the first floor
      was cleared, and `slot=1 unit=1 character=1 level=1 experience=0 amount=20` after the second floor's first
      fight. Neither has a committed scenario: the route to them is the story's first floors. Done when a port run
      raises `amayui.shop.loaded` and the shop shows the edited offer.
    - **The on-demand tables without a part:** CDINIT's card lists, CCINIT's class change rules and AMINIT's world
      area states have no event at their walks (FIELD, CALCCC, ALLMAP), so `amayui.tables` refuses them. CCINIT's walk
      has a point since 2026-11-29, `amayui.class_change.rules_run` (CALCCC@0x5b, for the site's class changes), but no
      event or scope yet. Done when each has a point and a scope, or the guide says why not.
  - **Step 8, the sweep (P4), started 2026-11-29.** It drives native AGE and the port with `rand-seed 13` and
    compares screenshots, VM positions and decoded saves; the route, save slots and click points are in the
    checkpoint memory. No difference has been found. Covered at parity:
    - a new game: the title, GAMESTART, SN0000, and SC0000's prologue with its two background pans
      (`SC0000@0x39f1`, `@0x879c`), which run within a pixel of native's and end equal;
    - the labyrinth tutorial and the first floor, 遺跡地下の調査区域, to its clear on turn 19: the three tablets, the
      出撃門, a chest, the gathering point, every item drawn under the seed, STAGECLEAR, its reward and the appraisal;
    - SC0000's next part, the battle tutorial, and the second floor, 調査区域の奥, to turn 30: three fights (BTL,
      COMMITBTL, ADDEXP, REWARD) with the same damage, experience and drops, the defeat by the turn limit, GAME
      OVER and the title's load;
    - the second floor again from slot 1, won on turn 13: SC4700, two 魔物の渦 (one sealed), six fights, a healing
      item used from FELLOW, STAGE CLEAR and its reward;
    - SC0000's part after it (about 380 pages, with the OP movie inside it), SC0010 and SC2500, to the castle REIGN
      on day 0. SC0000@0xda6d starts a `set-translation-cycle` shake on two layers that loops while its pages wait;
      the two targets run it out of phase (up to 2 px apart, horizontally), as they do the other cyclic animations;
    - five saves, each written by both targets, whose decoded payloads differ only in the clocks (the play time and
      the cyclic starts `+0x20c` to `+0x21c`), the last in the castle. A save's surface records carry the session's
      history since boot, since a load does not restore the live table (`sys4-format-notes.md`, "Surface-record
      bookkeeping"): saves compare equal only between sessions that took the same path since boot;
    - a retail battle's Live2D model: Avalo's `BM001A`, 20 draws in two fights equal to native's bit for bit, with
      the motion played to native's time (`tools/live2d_check.py`).
    - **Where the sweep stands (2026-11-29):** at the start of the castle's first stage, 堆積した砦路樹, saved on
      both, after the castle's SELSTAGE and ORGANIZE screens, SC0500 and SC4010's tutorial, all at parity. Next: that
      stage, then on to the shop (`amayui.shop.loaded`): ディートヘルムの店, facility 11 of kind 3, which SC3090 gives
      (`SC3090@0x72c8`, ADDPLANT; `amayui-data-tables.md`, "How a facility is used"). Done when the story is driven
      to its ending on both targets, with each difference fixed or listed.
- **Onboard 神のラプソディ (rhapsody, AGE 4.46E, catalog `S4IC446`, scripts `SYS4446`).** The user, 2026-11-28:
  "Let's get rhapsody up to P3/M3 now as the next game". The id is `rhapsody`, the install `games/rhapsody/`
  (`PROJECT-STRUCTURE.md`). It is the newest build taken in; the nearest supported one is 天秤のLa DEA。's 4.45D. Work
  is on `feature/rhapsody`. It stands at **P3** and **M3** since 2026-11-28 (its manifest's `support`).
  - **Step 1, the intake, is done (2026-11-28):** every check passes (`build/games/rhapsody/intake.json`). 431 scripts
    (378 base, 53 in the append `APPEND01.AAI`, selector 1, 1,173 entries), 1,852,732 instructions, 317 distinct
    opcodes. Catalog: 19,276 entries in seven archives, 53 of them placeholders; it ships the font AGE Extend
    (`AGE-EXTEND.TTF`, file 45). Saved prefix `[736840, 1, 858, 1, 1, 1]`, full banks `[3653545, 30, 122312, 2, 2,
    2]`. 50 settings pairs, no key and no file type the other games lack; its screen is 1280 by 720 (`SCREENX`,
    `SCREENY`), where every earlier game's is smaller. Its catalog's title spells 神 with cp932's IBM extension
    (`0xFB7E`, U+FA19).
    - **4 opcodes have no handler, at 54 sites:** `0x2fc` (49 sites in 49 scripts, AIM, BRIEF, BUNKI among them),
      `0x2fd` (3: ALLMAP, CGVIEWER, FIELD), `0x13e` (1, FIELD) and `0x25b` (1, SYSTEM4). No supported game uses any
      of them, nor `0x32a`, which the port has a handler for.
    - **Opcodes it uses that a supported game never does:** 魔導巧殻 21, 天秤のLa DEA。 27, 創刻のアテリアル 37,
      Kamidori 70, Verita 80, Himegari 85, 戦女神ZERO 91.
  - **Step 2, the dump, is done (2026-11-28):** its `AGE.EXE` is packed again, as the builds before 4.45D are, and loads
    at `0x400000`. The build is pinned in `operand_access.py` `ENGINES` with 4.45D's 15 accessors, aligned against
    La DEA and 魔導巧殻 unanimously. The Ghidra image `/rhapsody/4.46E` has 858 names, ported from `/ladea/4.45D` and
    the registry. The revision diff against La DEA, the nearest build, has 14 rows that differ (`engine-re.md`,
    "天秤のLa DEA。 against 神のラプソディ"). Two opcodes are only 4.46E's, `0x2fc` and `0x2fd`.
  - **Left out of step 2:** the Ghidra image's packer API sites are not restored and its imports not typed, as for the
    other packed games.
  - **Step 3, the profile, is done (2026-11-28):** `Profiles/rhapsody.json` (P1, writes off, save version 320, its
    banks), the engine build `Age446E` declared from 4.45D with its own save stamp, the registry's observation and
    `SYS4446` snapshot, and operand access for all 317 opcodes its scripts use (`0x2ef` and `0x2f1` in
    `LOOP_INDEXED`, the same code as 4.45D's). Its outputs are in `build/games/rhapsody/` and its archives in
    `../extracted-rhapsody/`. `catalog-scan`: 4 opcodes without a handler at 54 sites, as the intake counted.
  - **Step 4, the triage, is done (2026-11-28):** every differing row has a disposition (`engine-re.md`, "天秤のLa
    DEA。 against 神のラプソディ, triaged"). One is real and ported: a timed Auto delay below 101 ms runs as 100 ms
    (`AutoRules` in `Age446E`). The name lookup's new search of the append catalogs finds nothing the engine looks up.
    The four opcodes without a handler are implemented: `0x13e`, the queue's count; `0x25b`, the display background's
    picture; `0x2fc` and `0x2fd`, the touch points. `catalog-scan`: no opcode without a handler.
  - **Left out of step 4:** touch input. Native reads each `WM_TOUCH` and ops `0x2fc` and `0x2fd` give its points; the
    port has no touch input and gives none, as native does with no touch screen. Done when the front end's touches
    reach the two ops, or the gap is dropped with the user's word. And the display background's frame: in full screen
    native draws op `0x25b`'s picture (神のラプソディ's `SO048.AGF`) scaled to the device around the game, where the
    port's bars are black (`GfxState.DisplayBackgroundPicture`). Done when the port's full screen
    draws it.
  - **Step 5, native driving, is done (2026-11-28):** `tools/drive/rhapsody.toml` (the packed 4.46E's `[native.*]`
    values, found by code from 4.45D's; `engine-re.md`, "Driving native AGE") and the opening scenario
    `rhapsody-opening.steps`.
  - **Step 6, the boot, is done (2026-11-28):** the natural boot reaches SC0000's first page with no opcode skipped,
    the opening scenario passes on both targets, and `validate.py --level full --game rhapsody` has its terminal gate
    and passes. The text matched native only once 4.33G and later builds used a font's size as written
    (`FontSizeRule`; `engine-re.md`, "Font sizes"), which also changes Kamidori's size-32 text and 4.24J's widths.
  - **Step 7, the shell and the saves, is done (2026-11-28):** `engine-re.md`, "天秤のLa DEA。 against 神のラプソディ,
    triaged", step 7. AGERC is La DEA's but for dialog 10's widths (the profile's `textEntry`; La DEA's profile got
    its own, 魔導巧殻's, at the same time); the settings and saves match native both ways
    (`rhapsody-options.steps`, `rhapsody-save-load.steps`), and the profile writes.
  - **Step 10's scripts are done (2026-11-28): M1.** All 431 scripts round-trip at both levels and at their fixed
    points, and all 171 scenes, the append's seven among them, rebuild equivalent from core and from idiomatic source
    and pass the patch probe. The probe met `DEBUGADV2.BIN`, the only empty code body in any supported game, and was
    fixed for it. The rebuild gate had picked its scenes from the base catalog alone, so no game's append scenes
    were rebuilt; it now lists the mounted appends' too, and all eight games pass (La DEA 186 scenes, where it had
    177). `mods/rhapsody-base` carries `rhapsody.adv` (45 speakers from CNINIT's names, the scene header's 31 units,
    24 library subs, La DEA's names where the two share a sub), which lifts 19,083 of the scenes' 20,892 pages, 61.0%
    of the instructions. Its example `example.rhapsody-prologue-line` links in a workspace test and runs on both
    targets (`rhapsody-prologue-line.steps`); an English test package ran in the port; the guide is
    `docs/modding/games/rhapsody.md`, and the launcher's art is `eu16/`.
  - **Step 9 is done: M2 (2026-11-28).** The data document `rhapsody-data-tables.md` (the 27 boot tables INIT2
    calls, the append's AUTORUN, the hook chains of 32 slots and the nine on-demand tables), the registry
    `vm-map/globals-rhapsody.toml` with 501 names, 31 record tables and the scope `battle` (a stage, 11 to 425), the
    script index (431 scripts), 207 script notes (`vm-map/scripts-rhapsody.toml`) and the entity declarations (9
    kinds, 11 with the boards, the relations `joins_in` and `given_in`; 66 of the export's 1,604 pictures are
    explicit). The layout tool
    gained 神のラプソディ's leaders, and a declared array keeps its base when a lower key matches its stride. What M2
    leaves open:
    - **The data document's "What is not decoded":** arrays with no reader or no writer, fields read but not
      understood (OBINIT's five flag arrays, STINIT's `G[0x36794e]`: 155 cells the export's builders write with no
      name since the second append), and the rule scripts' arguments past the cases read. Each is done when that
      document and the registry say it.
    - **What the export leaves out:** a skill's ZOC pattern and shield sides, which have no value facet; 6 skill
      and 1 join calls whose arguments are computed. The user's three answers of 2026-11-28 are built: the boards
      are the kinds `board` and `character_board`, with each board's grid of cells, and no kind merges records that
      only look alike (the export plan §5, "神のラプソディ's boards").
  - **The base mod level, M3, is reached (2026-11-28).** `mods/rhapsody-base/` declares four events at six named
    points (`vm-map/patch-points-rhapsody.toml`): the boot's data layered and ready (INIT2), a stage's map and
    deployment loaded (`rhapsody.stage.loaded`, after the MPINIT and USINIT chains in FIELD, BRIEF and INIT2's restore
    under a scene), and a stage's close (`rhapsody.stage.close`, RESULT before CHECKCONTRACT, with `battle_result` and
    `battle_turn`). The game has no experience, so there is no award event. It accepts `rhapsody.tables` (boot tables
    at `rhapsody.data.layered`, a stage's map cells and deployment slots through the scope `battle` at
    `rhapsody.stage.loaded`) and gives `give_skill` (ADDMEDAL: a stock, the book, a linked character's join).
    `ModLuaLinkTests` binds every event on the install, runs INIT2 with the boot events, with a stage part on a load
    in a scene over stage 11, and the helper. In the port, `example.rhapsody-speaker-name` renames ラヴィリエ's name
    plate (`port/rhapsody-speaker-name.steps`), and through the title's debug menu 全体マップ, stage 41's briefing and
    battle raise the stage event with a stage part, and 戦場から撤退 the close with result 3
    (`port/rhapsody-debug-stage.steps`). What M3 leaves open:
    - **Loaders without an event:** SETUN's battle units, ERINIT's board cells, GRINIT's growth rows, SHINIT's offers
      and BTANINIT's effects. Done when a mod needs one and it is added, or never.
    - **A won or a lost battle** has not been played to its end in a run, so `rhapsody.stage.close` has been raised
      only with result 3. Done when a run wins or loses a stage (the sweep, P4).
  - **The second append (2026-11-28, after M3):** the user installed `APPEND02.AAI` (selector 2, 「BugBug250号記念」).
    `catalog-scan`: 479 scripts (101 append records, 48 of them the second's), 1,881,507 instructions, the same 317
    opcodes, none without a handler. The data document says what its `$2$AUTORUN` and its layers add ("The appends'
    drivers" and each table): zone 51 with stages 511 and 512, their maps, deployments and briefings, quests 641 and
    642, characters 2701 to 2704, ten skills, routine 80, object kinds 901 to 917, scenes 6100 to 6107, CG entries
    1206 to 1224, extra 2, four animations and four effects; 16 of its layers and 12 of its chain slots are empty.
    The scope `battle` now runs 11 to 512, the script index has 479 scripts and the script notes 237, and 72 of the
    export's 1,629 pictures are explicit. `validate.py --level full --game rhapsody` passes: all 479 scripts
    round-trip and all 172 scenes, `$2$SC6100` among them, rebuild equivalent.
  - **Next, by the plan:** the sweep (P4, step 8).

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-28. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Onboard 珊海王の円環 (sankai, AGE 4.48I, catalog `S4IC448`, scripts `SYS4448`).** The user, 2026-11-28: "Let's
  start on the next game, sankai, and get it to P3/M3". The id is `sankai`, the install `games/sankai/`
  (`PROJECT-STRUCTURE.md`). It is the newest build taken in; the nearest supported one is 神のラプソディ's 4.46E. Work
  is on `feature/sankai`. It stands at **P3** since 2026-11-28 and **M3** since 2026-11-29 (its manifest's
  `support`).
  - **Step 1, the intake, is done (2026-11-28):** every check passes (`build/games/sankai/intake.json`). 664 scripts
    (469 base, 195 in three appends: `APPEND01.AAI` to `APPEND03.AAI`, selectors 1 to 3, 427, 135 and 531 entries),
    2,007,370 instructions, 328 distinct opcodes. Catalog: 16,062 entries in six archives, 46 of them placeholders; it
    ships the font AGE Extend (`AGE-EXTEND.TTF`, file 60). Saved prefix `[3469570, 1, 1008, 1, 1, 1]`, full banks
    `[8198951, 30, 114261, 2, 2, 2]`. 50 settings pairs, no key and no file type the other games lack; its screen is
    1280 by 720.
    - **16 opcodes had no handler, at 11,381 sites:** `0x2ff` (10,036 sites in 205 scripts), `0x2fe` (1,189 in 220),
      `0x304` and `0x305` (60 each, in SN0000, SN0010, SN0718 and SN5718), and `0x2c9`, `0x2cc`, `0x2cd`, `0x300` to
      `0x303`, `0x306`, `0x307`, `0x221`, `0x257` and `0x340` (1 to 10 each). No supported game uses any of them.
    - **Opcodes it uses that a supported game never does:** 魔導巧殻 and 神のラプソディ 33, 天秤のLa DEA。 40,
      創刻のアテリアル 48, Kamidori 88, Verita 95, Himegari 101, 戦女神ZERO 106.
  - **Step 2, the dump, is done (2026-11-28):** its `AGE.EXE` is packed, as 4.46E's is, and loads at `0x400000`. The
    build is pinned in `operand_access.py` `ENGINES` with 4.46E's 15 accessors, aligned against 神のラプソディ and La DEA
    unanimously. The Ghidra image `/sankai/4.48I` has its names ported from `/rhapsody/4.46E` and the registry. The
    revision diff against 神のラプソディ has 24 rows that differ (`engine-re.md`, "神のラプソディ against 珊海王の円環"); eleven
    opcodes are only 4.48I's. Its packer API sites are not restored and its imports not typed, as for the other packed
    games.
  - **Step 3, the profile, is done (2026-11-28):** `Profiles/sankai.json`, the engine build `Age448I` declared from
    4.46E, the registry's observation and `SYS4448` snapshot, and operand access for the opcodes its scripts use. Its
    outputs are in `build/games/sankai/` and its archives in `../extracted-sankai/`.
  - **Step 4, the triage, is done (2026-11-28):** every differing row has a disposition (`engine-re.md`, "神のラプソディ
    against 珊海王の円環, triaged"). Ported: the text batch, the row alignment of the publishers and History, the
    per-voice volume, the wheel's and the effect skip's two bits, Auto's per-character delay after a voice, and the
    polygon draw's triangle lists. All 16 opcodes are implemented. `catalog-scan`: no opcode without a handler.
  - **Left out of step 4:** vertical text's finer points (`engine-re.md`, "Vertical strings"). Op `0x221`'s strings
    are drawn, but not the dash joins of the two vertical drawers (`0xF041` to `0xF043` and `0xF151` to `0xF153`), the
    escapement-1800 font and the drop of `0xF040` to `0xF044`, or the vertical calibration of a face that aspect mode
    calibrates, which measures the face's vertical font where the port takes the horizontal widths; the portable
    backend's vertical glyphs are made from the horizontal ones. And History's vertical row alignment
    (`text_history_column_alignment_offset@0x456490`), which only a vertical History would use. Each is done when the
    port draws it as native does, or when it is dropped with the user's word because no supported game shows it:
    珊海王の円環's vertical strings are BRIEF's two.
  - **Step 5, native driving, is done (2026-11-28):** `tools/drive/sankai.toml` (the packed 4.48I's `[native.*]`
    values, found by code from 4.46E's; `engine-re.md`, "Driving native AGE") and the opening scenario
    `sankai-opening.steps`.
  - **Step 6, the boot, is done (2026-11-28):** the natural boot reaches SC0700's first page with no opcode skipped,
    and the opening scenario passes on both targets.
  - **Step 7, the shell, the settings and the saves, is done (2026-11-28): P3.** `engine-re.md`, "神のラプソディ
    against 珊海王の円環, triaged", step 7. AGERC's ﾒｯｾｰｼﾞ page loses the window's opacity and gains the wheel's skip check, its その他 page
    the wheel's effect skip (`ShellRules` in `Age448I`), and dialog 10 its widths (the profile's `textEntry`). The
    settings, two new keys among them, and the saves match native both ways (`sankai-options.steps`,
    `sankai-save-load.steps`), and the profile writes.
  - **Step 10's scripts are done (2026-11-28): M1.** All 664 scripts round-trip at both levels and at their fixed
    points, and the 190 scenes the rebuild gate lists, the appends' nine among them, rebuild equivalent from core and
    from idiomatic source and pass the patch probe. `mods/sankai-base` carries `sankai.adv` (66 speakers from CNINIT's
    names, the scene header's 32 units, 37 library subs, La DEA's names where the two share a sub), which lifts 13,898
    of the scenes' 14,287 pages, 72.1% of the instructions. Its example `example.sankai-tutorial-line` runs on both
    targets (`sankai-tutorial-line.steps`); an English test package ran in the port; the guide is
    `docs/modding/games/sankai.md`, and the launcher's art is `eu17/`. The rebuild gate now runs every lettered SP
    scene (`SP0051A.BIN`, 28 of them in five games) and 珊海王の円環's four story-mode SN scenes as well, which its
    pattern had skipped: 珊海王の円環's 199 scenes and the other 28 rebuild equivalent from core and from idiomatic
    source and pass the patch probe.
  - **Step 9 is done: M2 (2026-11-29).** The data document `sankai-data-tables.md` (the 41 boot tables INIT2 calls,
    the three appends' AUTORUN, the hook chains of 32 slots, the world's and the battle field's chains and the 19
    scripts run on demand), the registry `vm-map/globals-sankai.toml` with 717 names, 53 record tables and the scopes
    `world` (1 to 29) and `battle_field` (0 to 373), the script index (664 scripts), 280 script notes
    (`vm-map/scripts-sankai.toml`) and the entity declarations (21 kinds, the relation `given_in`; 13 of the export's
    951 pictures are explicit: 灰淵の海姫's four and the second append's magazine covers). The layout tool gained
    珊海王の円環's 40 leaders. What M2 leaves open:
    - **The data document's "What is not decoded":** arrays with no reader or no writer, fields read but not
      understood (CLINIT's requirements and seven of its nine stats, the factions' AI fields, SETSSBONUS's cases past
      4), and the routines (`RTN_*`) and the 43 scripts the notes leave out because the document does not describe
      them. Each is done when that document and the registry say it.
    - **What the export leaves out:** 1,356 cells the builders write with no name (most of them the map objects' and
      magics'), and 10 ADDITEM calls whose item is computed. Two of its findings are the game's own: legion set 980,
      which LBINIT writes without the marker SETLEG looks for, and the map objects 111 and 112, whose pictures are
      smaller than their frame.
  - **The base mod level, M3, is reached (2026-11-29).** `mods/sankai-base/` declares six events at twelve named
    points (`vm-map/patch-points-sankai.toml`): the boot's data layered and ready (INIT2), a world's tables written
    (`sankai.world.loaded`: SETWORLD for a new world and on a load, the sea map's second walk after its 「…に移動しますか？」
    and two debug screens), a battle field's (`sankai.field.loaded`: FIELD, BRIEF and MAP), a battle's close and each
    unit's experience award (AFTERMATH). It accepts `sankai.tables` (boot tables at `sankai.data.layered`, a world's
    settings, zones and sea areas through the scope `world`, a field's settings, walls, exit areas, objects and grid
    through the scope `battle_field`) and gives `give_item` (ADDITEM). `ome-records` 1.1.0 writes a one-record table's
    single cells through the base mod's scalars (`one = "cell"` or `"row"` in the record map), which world_map and
    field_setting need; it fixed 姫狩りダンジョンマイスター's stage goals too, which wrote nothing before (`himegari-base`
    1.3.1). `ModLuaLinkTests` binds every event on the install and runs INIT2 with the boot events, with a world part
    on a load, and the helper. In the port, `port/sankai-debug-battle.steps` runs the three examples through the debug
    menu: 戦闘１'s battle on field 79 with the field part, won to its RESULT with six awards and the close, then
    全体マップ, a save and its load, which rebuilds world 1 with the world part. What M3 leaves open:
    - **Loaders without an event:** BTANINIT's effects, SETUN's battle units, FRINIT's force growth, DCINIT's dock
      investments, SHINIT's offers and DDINIT's deeds. Done when a mod needs one and it is added, or never.
    - **A lost battle** has not been played to its end in a run, so `sankai.battle.close` has been raised only with
      winner 0. Done when a run loses one (the sweep, P4).
- **Onboard 天秤のLa DEA。 (ladea, AGE 4.45D, catalog `S4IC445`, scripts `SYS4445`).** The user, 2026-11-26: "Let's
  get ladea added and brought up to p3/m3 next". The id is `ladea`, the install `games/ladea/`
  (`PROJECT-STRUCTURE.md`). It is the newest build taken in; the nearest supported one is 魔導巧殻's 4.43B. Work is on
  `feature/ladea`. It stands at **P3** and **M3** since 2026-11-26 (its manifest's `support`).
  - **Step 1, the intake, is done (2026-11-26):** every check passes (`build/games/ladea/intake.json`). 1,054 scripts
    (914 base, 140 in the two appends: `APPEND01.AAI`, selector 1, 612 entries; `APPEND02.AAI`, selector 2, 1,317
    entries), 2,362,847 instructions, 317 distinct opcodes. Catalog: 25,363 entries in six archives, 936 of them
    placeholders; it ships the font AGE Extend (`AGE-EXTEND.TTF`, file 44). Saved prefix `[848614, 1, 847, 1, 1, 1]`,
    full banks `[16015186, 30, 159379, 2, 2, 2]`: one float saved, where 魔導巧殻 saves 88,241. 50 settings pairs, no
    key and no file type the other games lack. Its `AGE.EXE` is not packed (sections `.text` to `.reloc`, the entry in
    `.text`), unlike every other build's.
    - **12 opcodes have no handler, at 117,185 sites:** `0x2f6` (78,263 sites in 197 scripts), `0x2f7` (25,570 in
      168), `0x2f8` (13,264 in 194), `0x2f5` (52), `0x2fa` (21), `0x2f9` (5), `0x2fb` (4), `0x12d` (2, CHMENU), and one
      site each for `0xce` and `0xcf` (LAUNCH) and `0x2f3` and `0x2f4` (HISTORY). No supported game uses any of the
      12.
    - **Opcodes it uses that a supported game never does:** 魔導巧殻 23, 創刻のアテリアル 38, Kamidori 65, Verita 68,
      戦女神ZERO 80, Himegari 83.
  - **Step 2, the dump, is done (2026-11-26):** its `AGE.EXE` is the first not packed, and Windows loaded it at
    `0x5a0000`; `dump_engine.py` now takes such a module back to its preferred base by its relocations. The build is
    pinned in `operand_access.py` `ENGINES` with 4.43B's 15 accessors, aligned against 魔導巧殻 unanimously. The Ghidra
    image `/ladea/4.45D` has 837 names, ported from `/koukaku/4.43B` and the registry, and its 272 import slots named
    from the executable's own import table. The revision diff against 魔導巧殻, the nearest build, has 24 rows that
    differ (`engine-re.md`, "魔導巧殻 against 天秤のLa DEA。"). Nine opcodes are only 4.45D's, `0x2f3` to `0x2fb`.
  - **Step 3, the profile, is done (2026-11-26):** `Profiles/ladea.json` (P1, writes off, save version 320, its banks),
    the engine build `Age445D` declared from 4.43B with its own save stamp, the registry's observation and `SYS4445`
    snapshot, and operand access for all 317 opcodes its scripts use (`0x2ef` and `0x2f1` in `LOOP_INDEXED`, the same
    code as 4.43B's). Its outputs are in `build/games/ladea/` and its archives in `../extracted-ladea/`. Its installed-data
    tests and corpus decode pass in `validate.py --level workspace --game ladea` (82 of 82). `catalog-scan`: 12 opcodes
    without a handler at 117,185 sites, as the intake counted.
  - **Step 4, the triage, is done (2026-11-26):** every differing row has a disposition (`engine-re.md`, "魔導巧殻
    against 天秤のLa DEA。, triaged"), and the 12 opcodes without a handler are read there. The real ones go to: the audio
    native's three voices on channels 12 to 14, with ops `0x2f4` to `0x2f8` and History's voice index (step 6:
    SYSTEM4 and every scene stop and level the voices); the dash join's strip, the glyph's black box (step 6, against
    native pixels); the joystick's POV and the flag of op `0x2fa`, with ops `0x2f9` and `0x2fb` (step 7); ops
    `0x2f3`, `0x12d`, `0xce` and `0xcf` (step 7). Two rows are to read against native: whether 4.45D's layout still
    applies a window's style (`0x466a20`, step 6), and op `0x72`'s auto-mode character count (step 7).
  - **Step 5, native driving, is done (2026-11-26):** `tools/drive/ladea.toml` holds the title's and GAMESTART's
    points and the native facts, found from 4.43B's by their code. Windows loads this build at a different base each
    run, so the native agent now moves each fact by the module's base (`native-agent.js`, `image()`). The opening
    scenario passes on native.
  - **Step 6, the boot, is done (2026-11-26):** the natural boot reaches SC0000's first page with no opcode skipped
    (`NaturalBootIntegrationTests`, La DEA's case; `validate.py --level full --game ladea` runs it). The audio native
    has the three voices (`AudioRules.Voices`, `BackgroundVoices`), with ops `0x2f3` to `0x2f8` and History's voice
    index and pan (`engine-re.md`, "The three voices"). Every build's delayed voice now starts on its first due tick,
    clears the mute request and marks Auto's voice pending, and the voice ops mark it only while the Voice route is
    on, as native does. `tools/drive/scenarios/ladea-opening.steps` passes on both targets at the same positions,
    and its five shots match native but for the page-wait icon's frame; the port's `settle` now waits for detached
    animations (page 3's pictures). The two rows step 4 left to read: the dash strip changes no pixel of the game's
    text (its rule is ported since 2026-11-27, `TextRules.DashStrip`), and `0x466a20` does restyle, in the settings
    redraw, which the port has since 2026-11-27 for every build that does it (`TextRules.LiveTextRedraw`;
    `engine-re.md`, "The settings redraw").
  - **Step 7 is done (2026-11-26): it stands at P3.** Every opcode has a handler (`catalog-scan`: `unsupported=0`):
    `0x12d`, the joystick ops `0x2f9` to `0x2fb` with the POV's directions (`InputRules`), and the timed catch-up
    callback `0xce`/`0xcf`. Its shell is 4.43B's but for dialog 2's year, and its ｵｰﾄﾒｯｾｰｼﾞ page leaves the voice
    group's 文字単位時間 enabled (`ShellRules.VoiceEndDisablesVoicePitch`). The options scenario leaves the same
    `SYS4REG.INI` on both targets; native's save decodes as 4.43B's layout with its own stamp, so the profile writes;
    the save scenario passes on both targets with `save-diff` showing only the time, and saves load both ways
    (`engine-re.md`, "魔導巧殻 against 天秤のLa DEA。, triaged", step 7). On the way two faults older than the branch
    were fixed: op `0x82` now binds one object per record and writes each record's drawn rectangle back, as native
    does on every build, and a restored mode-0 object takes its saved alpha. Three items above came from it: the
    port's mode-0 alpha, the joystick's numbering, and 4.43B's ForceScreen write.
  - **Step 10's scripts are done (2026-11-26): it stands at M1.** All 1,054 scripts round-trip at both levels and at
    their fixed points, and all 177 scenes rebuild equivalent from core and from idiomatic source and pass the patch
    probe. `mods/ladea-base` carries the toolchain alone: `ladea.adv` (81 speakers from CHINIT's names, the scene
    header's 31 units, 30 library subs, koukaku.adv's names where the two share a sub) lifts 27,464 pages, 59.4% of the
    instructions. Its example `example.ladea-prologue-line` links in a workspace test and runs on both targets
    (`ladea-prologue-line.steps`); an English test package ran in the port; the guide is `docs/modding/games/ladea.md`,
    and the launcher's art is `eu15/`.
  - **Step 9 is done, and it stands at M2 (2026-11-26):** the data document `ladea-data-tables.md` (the 34 boot
    tables INIT2 calls, both appends' AUTORUNs, the hook chains of 32 slots and the on-demand loaders), the registry
    `vm-map/globals-ladea.toml` with 667 names, 40 record tables and the scopes `dungeon_floor` (a floor, 1 to 86) and
    `place` (a town place, 1 to 20), the script index (1,054 scripts), 133 script notes (`vm-map/scripts-ladea.toml`)
    and the entity declarations (16 kinds; 13 of the export's 1,282 pictures are explicit). The layout tool gained La
    DEA's 34 leaders. What M2 leaves open:
    - **The data document's "What is not decoded":** arrays with no reader or no writer, fields read but not
      understood, and the rule scripts RTN000 to RTN307. Each is done when that document and the registry say it.
    - **The layout tool's limits, older than the branch:** `init_layout.py` gives one capacity to all of a leader's
      arrays, so AFINIT has no leader and ILINIT's level names come out one record low; it has no mode for a table
      loaded on demand by a selector (COINIT, FLINIT, DUINIT, ORINIT, ENINIT, ESINIT, BTANINIT) or written as boards of
      rows (FMINIT, EEINIT). `scjump_decode.py` reads only Himegari's `SCJUMP`. Done when the tool or a game's
      extractor covers them, or never.
    - **What the export leaves out:** fields whose meaning is inferred (`character.playable`, the item's target side
      and defence attribute, the conditions' gauge drains and cure bits, a floor's encounter class), the item's
      conditions and the character's innate skill ranks (a column reference would name them), and the starting item
      kinds; 32 item and 3 join calls whose arguments are computed; and 6,735 written cells with no name. CHINIT's full
      names carry the developers' notes, （クエスト用） and （強いＶｅｒ）, which the site shows as titles.
  - **The base mod level, M3, is reached (2026-11-26).** `mods/ladea-base/` declares five events at five named points
    (`vm-map/patch-points-ladea.toml`): the boot's data layered and ready, a floor's objects loaded (FIELD, after the
    FLINIT chain), a town place's spots loaded (SETORNDATA, after the ORINIT chain), and one character's experience
    award (ADDEXP), whose amount is the add's third operand. It accepts `ladea.tables` (boot tables at
    `ladea.data.layered`, a floor's part at `ladea.floor.loaded`, a place's part at `ladea.town.place_loaded`) and
    gives `give_item`. `ModLuaLinkTests` binds every event on the install, runs INIT2 with the boot events, SETORNDATA
    with a place part, and the helper. In the port, `example.ladea-speaker-name` renames シュリ's name plate
    (`tools/drive/scenarios/port/ladea-speaker-name.steps`), and through the title's debug menu 迷宮マップ２ raises
    sixteen awards and the floor event with a floor part, again after a save on the floor and its load
    (`ladea-debug-field.steps`), 街 the town event for each of the 20 places (`ladea-debug-town.steps`), and a battle
    started by 索敵 on that floor RESULT's fourteen awards (`ladea-battle-award.steps`); the menu, 迷宮マップ２, the
    chest after a load and the battle's result screen run alike on native AGE. On the way the ADV
    module took in `set_goddess_gauge_conditions` (SC0000's `label_2876d`, five scenes; lift coverage 59.5%), and the
    two AFINIT tables traded names, so that `item_kind` and `item_class` mean what ITINIT's `item_kinds` and
    `item_classes` hold. What M3 leaves open:
    - **Loaders without an event:** ENINIT's encounter entries, ESINIT's formation slots and BTANINIT's effects. Done
      when a mod needs one and it is added, or never.
  - **Next, by the plan:** the sweep (P4, step 8).

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-26. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Onboard 魔導巧殻 (koukaku, AGE 4.43B, catalog `S4IC443`, scripts `SYS4443`).** The user, 2026-11-26: "Add support
  for the next game, koukaku, aiming for P3 / M3". The id is `koukaku`, the install `games/koukaku/`
  (`PROJECT-STRUCTURE.md`). It is the newest build taken in: every supported build is 4.38D or older. Work is on
  `feature/koukaku`. It stands at **P3** and **M3** since 2026-11-26 (its manifest's `support`).
  - **Step 1, the intake, is done (2026-11-26):** every check passes (`build/games/koukaku/intake.json`). 453 scripts
    (401 base, 52 in the one append, `APPEND01.AAI`, selector 1, 426 entries), 1,928,527 instructions, 321 distinct
    opcodes. Catalog: 19,822 entries in six archives, 511 of them placeholders; it ships the font AGE Extend
    (`AGE-EXTEND.TTF`, file 46). Saved prefix `[2169864, 88241, 433, 1, 1, 1]`, full banks
    `[10926781, 88272, 107732, 2, 2, 2]`. 50 settings pairs, with one key the other games lack,
    `TRANSFERMUSICVOLUME`, and no new file type.
    - **24 opcodes have no handler, at 1,256 sites:** `0x74` (350 sites in 175 scripts), `0x261` (327), `0xc3`
      (322), `0x260` (130), the `0x330` group (`0x330`, `0x332`, `0x335`, `0x33b`, 19 each; `0x337`, 14; `0x33e`, 6;
      `0x33d`, 2; `0x334`, 1; `0x33f`, 1, in TITLE), the `0x2ee` group (`0x2f0`, 9; `0x2ef`, 5; `0x2f1`, 3; `0x2f2`,
      2; `0x2ee`, 1), `0x2ce` (2), and one site each for `0x244` and `0x25c` to `0x25f`.
    - **Opcodes it uses that a supported game never does:** 創刻のアテリアル 34, Kamidori 71, Verita 79, Himegari 86,
      戦女神ZERO 92. 31 are used by no supported game; 7 of those have a port handler that no game's run has
      exercised (`0x254`, `0x2cf`, `0x2df`, `0x2e0`, `0x2e2`, `0x2e4`, `0x32f`).
  - **Step 2, the dump, is done (2026-11-26):** the engine is dumped from a scratch copy, the install unchanged. Its
    build is pinned in `operand_access.py` `ENGINES` with 4.38D's 15 accessors, aligned against Arterial and Kamidori
    alike. The Ghidra image `/koukaku/4.43B` has 783 names, ported from `/arterial/4.38D` and the registry. The
    revision diff against Arterial, the nearest build, has 25 rows that differ (`engine-re.md`, "Arterial against
    魔導巧殻"). 28 opcodes are only 4.43B's, none only 4.38D's, and op `0x191` works on floats.
  - **Left out of step 2:** the Ghidra image's packer API sites are not restored and its imports not typed, as for the
    other games.
  - **Step 3, the profile, is done (2026-11-26):** `Profiles/koukaku.json` (P1, writes off, save version 320, its
    banks), the engine build `Age443B` declared from 4.38D with its own save stamp, the registry's observation and
    `SYS4443` snapshot, and operand access for all 313 opcodes its scripts use (938 operands, 74 scoped to the build;
    `0x2ef` and `0x2f1` hand-read in `LOOP_INDEXED`). Its installed-data tests and corpus decode pass in
    `validate.py --level workspace`.
  - **Step 4, the triage, is done (2026-11-26):** every differing row has a disposition (`engine-re.md`, "Arterial
    against 魔導巧殻, triaged"), and the 24 opcodes without a handler are read there. The real ones go to: the graphics
    native's model map and its frame item, with the projection of op `0x33d` (step 7; the field's 3D models, ops
    `0x330` to `0x33e`); the text native's paddings, glyph fade and per-line images, and ruby shift mode 2 (step 6:
    `SYSTEM4` and nearly every scene use them); the BGM fade's `set:TransferMusicVolume`; the leaves' blend and colour
    (op `0x33f`, in TITLE); `0x191` on floats; and the integer fetch of a float pointer, for every build (step 6).
  - **Step 5, native AGE is driven (2026-11-26):** `tools/drive/koukaku.toml` and
    `tools/drive/scenarios/koukaku-opening.steps`: the title, Game Start's 初期設定 page and SC0000's first four pages,
    which native passes (`engine-re.md`, "Driving native AGE", 魔導巧殻).
  - **Step 6, the boot, is done (2026-11-26): it stands at P2.** The port's own boot reaches SC0000's first page with
    no opcode skipped. The natural boot test (`KoukakuSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage`)
    is the terminal gate of `validate.py --level full --game koukaku`, which passes. The opening scenario passes on
    both targets at the same VM positions; its shots are the same pixels, the title's falling leaves aside
    (`engine-re.md`, "Arterial against 魔導巧殻, triaged", "Checked against native AGE"). For it the port gained ops
    `0x74`, `0x2ee` and `0x25c` to `0x261`, op `0x33f`'s blend and leaf colour, the integer read of a float
    pointer for every build, the rules `RubyRule.ShiftModesRaisedByTopPadding` with its ink raise and
    `LayoutPublishersGrowOnce`, and the aspect raise's glyph top from `GGO_METRICS`.
  - **Step 7 is done (2026-11-26): it stands at P3.** Every opcode has a handler (`catalog-scan`: `unsupported=0`):
    op `0xc3` with the BGM fade's restarts and `set:TransferMusicVolume`; the region tests `0x2ef` to `0x2f2`, GDI's
    regions pixel for pixel (`engine-re.md`, "The region tests"); `0x2ce`; `0x191` on floats; the models `0x330` to
    `0x33e`, kept but not drawn, the projection `0x33d` and `0x244` (`engine-re.md`, "The models"), with the camera's
    rule `GfxRules.CameraHandsEffectsTheView`. The build binds `message:MessageFade` after `MessageSpeed`; its shell is
    4.38D's but for AGERC's dialog 10, the save comment, which the profile's `textEntry` now gives per game (this
    fixed 創刻のアテリアル's deck names too). The options scenario leaves the same `SYS4REG.INI` on both targets, and
    saves load both ways with `save-diff` showing only the time (`engine-re.md`, "Arterial against 魔導巧殻, triaged",
    "Checked against native AGE (step 7)"). On the way History's ruby gained the build's ink raise, and two faults
    common to the builds were fixed: the wait indicator erased whatever a script drew at its handle, and the catalog's
    font was not marked seen in SAVE.DAT.
  - **Step 10's M1 is done (2026-11-26): it stands at M1.** The scripts round-trip through Open Maid Script at both
    levels and as fixed points (453 of 453), the 165 scenes rebuild equivalent at both levels, and the patch probe gives
    every script back from an empty plan. `mods/koukaku-base` carries the toolchain alone: `koukaku.adv` has the header's
    handlers and window coroutines, 34 library subs under 創刻のアテリアル's names, the page template and 59 speakers
    from CHINIT's names (lift coverage 32.0%: most pages span two `show_text` calls and stay core). The rebuild check
    compared a runaway-line halt with its string's offset, which a canonical data layout moves; it no longer does. The
    example `example.koukaku-prologue-line` boots into its line in a workspace test and shows it on both targets, the
    same pixels (`koukaku-prologue-line.steps`); an English package of four lines and two names ran in the port;
    `docs/modding/games/koukaku.md`; the launcher's art (`eu14/`).
  - **Step 9 is done, and it stands at M2 (2026-11-26):** the data document `koukaku-data-tables.md` (the 37 boot
    tables, INIT2's hook chains, the append's `$1$AUTORUN` and the on-demand DUINIT, SHINIT and MPINIT), the registry
    `vm-map/globals-koukaku.toml` with 552 names, 38 record tables and the scope `battlefield` (a battlefield map, 1 to
    221), the script index (453 scripts), 104 script notes (`vm-map/scripts-koukaku.toml`) and the entity declarations
    (19 kinds; none of the export's 1,322 pictures is explicit). The layout tool gained declared arrays
    (`Leader.arrays`, for arrays written through local pointers or at another stride), the strides 11, 22 and 48, and
    an empty `--leader` group. What M2 leaves open:
    - **The data document's "What is not decoded":** arrays with no reader or no writer, fields read but not
      understood, RUSEACT's effects, the battle's AI and routing, and whether INFO2 means `tutorial_seen_flags` where it
      loads it by a tip's unlocking scene. Each is done when that document and the registry say it.
    - **The layout tool's limits, older than the branch:** it lays out one id space a table, so SKINIT's passive
      skills need `--leader GS:0x9296:1000`; RTINIT's blocks B to D have no layout; and MPINIT, one map's cells chosen
      by a selector, has none. `scjump_decode.py` reads only Himegari's `SCJUMP`. Done when the tool or a game's
      extractor covers them, or never.
    - **What the export leaves out:** the alchemy recipes, whose product is an item or a part by its type, which a
      reference naming one table cannot say, and the production sets, whose five kinds are not decoded.
  - **The base mod level, M3, is reached (2026-11-26).** `mods/koukaku-base/` declares five events at ten named points
    (`vm-map/patch-points-koukaku.toml`): the boot's data layered and ready, a battlefield map loaded by any of the six
    scripts that walk the MPINIT chain (FIELD, REIGN, PALACE, CHECKREG, OCCUPY, DELCN), the end of a week (ALLMAP), and
    one commander's experience award (RESULT), whose amount is the add's third operand. It accepts `koukaku.tables`
    (boot tables at `koukaku.data.layered`, a battlefield map's part at `koukaku.battlefield.loaded`) and gives
    `give_item` and `give_part`. `ModLuaLinkTests` binds every event on the install, runs INIT2 with the boot events,
    PALACE with a battlefield part, and both helpers. In the port, `example.koukaku-speaker-name` renames
    ヴァイスハイト's name plate (`tools/drive/scenarios/port/koukaku-speaker-name.steps`), and through the title's
    debug menu the battlefield event, a battlefield part and the week's end ran from 全体マップ
    (`koukaku-debug-events.steps`), and FIELD's event and RESULT's awards from 戦闘 (`koukaku-battle-award.steps`).
    What M3 leaves open:
    - **Loaders without an event:** DUINIT's battle setups and SHINIT's offers. Done when a mod needs one and it is
      added, or never.
    - **REIGN's, OCCUPY's and DELCN's loads** bind in the tests but were not raised in a played game (PALACE's runs in
      a test). Done when a run raises each.
  - **Next, by the plan:** the sweep (P4, step 8).

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-26. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Onboard 戦女神VERITA (Verita, AGE 4.24N, catalog `S4IC424`, scripts `SYS4424`).** The user, 2026-11-24:
  "we're gonna start working on compatibility on a new game, so we can get it to the same P3/M3 as the others". It
  stands at **P3** since 2026-11-25 (its manifest's `support`), on `feature/verita`: every opcode has a handler, its
  build is declared, and its saves load on native AGE and the port alike. Its modding level is **M3** since
  2026-11-25: script mods, text packages, Lua mods and data files work through its base mod `verita-base`
  (`modding/games/verita.md`).
  The install is `games/verita/`
  (`PROJECT-STRUCTURE.md`); its nearest build is Himegari's 4.24J.
  - **Done for P0 and P1.** The intake passes every check (`build/games/verita/intake.json`): 2,130 scripts (1,809
    base, 321 in three appends), 1,655,135 instructions, 262 distinct opcodes; saved prefix
    `[2525977, 1, 438, 1, 1, 1]`, full banks `[13075889, 2, 69390, 2, 2, 2]`; 38 settings pairs, no key the other
    games lack. Its dump, its Ghidra image `/verita/4.24N` with 805 ported names, its build in `operand_access.py`
    `ENGINES` with Himegari's twelve accessors, the revision diff against Himegari (`engine-re.md`, "Himegari against
    Verita"), its profile and engine build (declared from 4.24J), its observation and
    `SYS4424` snapshot in the opcode registry with operand access for every opcode its scripts use, its workspace
    tests (`validate.py --level workspace --game verita`), and its extracted archives (`../extracted-verita/`), with
    `parse_sys4ini.py`, `extract_phase2.py` (all 2,130 scripts; the two files it skips are not scripts) and
    `compiler_census.py` run.
  - **Step 4, the triage, is done (2026-11-24):** every differing and weak-only row of the revision diff has a
    disposition (`engine-re.md`, "Himegari against Verita, triaged"). Three are real, and `EngineBuilds.Age424N`
    has them: its furigana arm the glyph timer, its settings loader binds `display:VirtualFullScreenType`, and its
    fade to zero clears the retained track when it is armed. The last is 4.33G's and 4.38D's too
    (`AudioRules.ZeroFadeClearsTrack`), which the port lacked for Kamidori and 創刻のアテリアル. The virtual full
    screen's display paths and the save folder's Windows check are not modelled.
  - **Step 5, native AGE is driven (2026-11-24):** `tools/drive/verita.toml` (the build's engine facts, the title's
    entries, the character menu and the save page) and `tools/drive/scenarios/verita-opening.steps`: the title, Game
    Start and SC0000's first four pages, which native passes. `state`, `shot`, `stop` and the sandbox work, the install
    stays unchanged, and `rand-seed` counts the first battle's draws; the game draws none before it (`engine-re.md`,
    "Driving native AGE", Verita). A native save from the first field (slot 000), which loads back on native, is kept
    outside the repository in the native sandbox `field-ruins` (`--sandbox field-ruins`, or
    `--seed native:field-ruins`).
  - **Step 6, the boot, is done (2026-11-24):** the port's own boot reached SC0000's first page with no opcode
    skipped before any work, as the six opcodes without a handler are not on its route. The natural boot test
    (`VeritaSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage`) is the terminal gate of
    `validate.py --level full --game verita`, and the opening scenario passes on the port as on native, at the same
    VM positions and with the same shots.
  - **Step 7's AGERC ops are done (2026-11-24):** `0x14b` `load-agerc-module`, `0x14c` `set-agerc-export` and
    `0x14d` `call-agerc-export` (37 sites, all in `FIELD.BIN`) run `FIELD.BIN`'s 17 `AGERC.DLL` map functions in the
    engine (`AgercMap`): the wall, land and event polygons, the move, and the collision, land and event queries, read
    instruction for instruction in Himegari's `AGERC.DLL` and compared with Verita's own, dumped from a running game
    (`engine-re.md`, "Comparing engine builds", Verita).
  - **Op `0x24a` is done (2026-11-25):** `get-texture-memory` writes native's texture memory counters, and the graphics
    native holds the surfaces native's engine makes for itself, so they count and size alike: the composite surfaces
    36 and 37 and their release guards, op `0x70`'s layout surfaces, the 0x223/0x24f targets and scratch 32
    (`engine-re.md`, "Engine-owned surfaces and texture memory"). Verita's title holds native's slots exactly; the
    display background's texture, of the machine's device size, is left out.
  - **Ops `0x35` and `0x89` are done (2026-11-25), so every opcode has a handler** (`catalog-scan`: 262 opcodes, none
    unsupported). `0x35` `mosaic-copy-surface-rect` is native `MosaicTexture` (its one site `BTL@0x8f4b`, the battle
    start's mosaic of render target `0x66` into `0x67`), and `0x89` `draw-adv-string` draws a string as the ADV text
    is (its one site `ALCHEMY@0x2674`, `#######` for a price that does not fit) (`engine-re.md`, "Op 0x35, the mosaic
    copy" and "Op 0x89, a string drawn as the ADV text is"). Neither site has been reached on either target.
  - **Its settings and shell are 4.24J's (2026-11-25):** menu 110, the in-game 設定 and its pages compare equal
    resource by resource, so it needs no `ShellRules` entry, and `EngineBuilds.Age424N` binds its one extra
    `SYS4REG.INI` key. Its start-up settings dialog, which the port has for no game, adds virtual fullscreen controls
    (`engine-re.md`, "The start-up settings dialog").
  - **Its saves, and so P3, are done (2026-11-25):** a native save reads as the profile has it (stamp `"424N"`,
    version 3.10, Himegari's `0x2d4` records; `sys4-format-notes.md`, "Observed profile identities") and the codec
    writes it back byte for byte. `writesEnabled` is on. `tools/drive/scenarios/verita-save-load.steps` passes on
    both targets, each loads the other's save, and `save-diff` shows only the time stamp between the two targets'
    saves, before and after the cross-load. A save's thumbnail equals native's but for the wait icon, since op
    `0x32`'s shrink and the reference renderer's blend were brought to native's (`engine-re.md`, "Scaled surface
    rectangle copy" and "The blend's arithmetic").
  - **The compiler census** finds two shapes Himegari's and Kamidori's have none of: 5 conditional jumps with no
    target and 2 negative immediates (`build/games/verita/compiler-census.json`). The round trip keeps both (M1,
    below).
  - **The script level, M1, is reached (2026-11-25).** All 2,130 scripts round-trip byte for byte at the core and the
    idiomatic level, and the canonical rebuild, the idiomatic rebuild and the patch probe each run the 232 scenes
    equivalent to the originals. The scenes keep their integer-reference temporaries in a third order, rotated
    (`ref_rotate`, the OMS design spec §7.2), which the decompiler picks per script, as it picks the swap.
    `mods/verita-base/oms/adv.oms` lifts 8,531 library subs and 34,546 pages, 46.3% of the instructions, and its
    speaker enum names the 157 speakers the scenes set. `example.verita-prologue-line` links, shows its line as the
    first page on native AGE and the port, pixel for pixel alike, and has a workspace test. A language package with
    three lines and a name ran in the port. Pages with furigana, an interpolated name or several `show_text` calls
    stay core statements, as in the other games ("Prelude coverage" above).
  - **The data level, M2, is reached (2026-11-25).** In: the extraction, the layout tool `tools/init_layout.py`
    (`init_arterial.py` until then, now with each game's leaders), the layout and a reading of every boot table and
    the on-demand ones (`verita-data-tables.md`), and the registry `vm-map/globals-verita.toml` with 7,575 names, 50
    record tables and four scopes (`dungeon`, `war_stage`, `town`, `puzzle`); the script index, 159 script notes
    (`vm-map/scripts-verita.toml`) and the entity declarations (24 kinds; four of the export's 838 pictures are
    explicit). What M2 leaves open is the data document's last section, "What is not decoded": arrays with no reader
    or no writer, fields read but not understood, the war game's routine rules, the scene dispatch's tags, the six
    tables without a leader and three oddities in the data. Each is done when that document and the registry say it.
  - **The base mod level, M3, is reached (2026-11-25).** `mods/verita-base/` declares four events at four named
    points (`vm-map/patch-points-verita.toml`): the boot's data layered and ready, a dungeon map loaded, and one
    character's experience award, whose amount is `shared_number`. It accepts `verita.tables` (boot tables at
    `verita.data.layered`, a dungeon map's part at `verita.map.loaded`) and gives `give_item`. `ModLuaLinkTests`
    binds every event on the install, runs INIT2 with the boot events and runs the helper;
    `example.verita-speaker-name` renames セリカ's name plate (`tools/drive/scenarios/port/verita-speaker-name.steps`),
    and the map and experience events and a map part ran through the title's debug menu
    (`tools/drive/scenarios/port/verita-debug-events.steps`). What M3 leaves open:
    - **Chains and loaders without an event:** `SCJUMP`'s chain, the loaders of a town, a war stage and a box puzzle
      (the registry's scopes `town`, `war_stage` and `puzzle`, which no data file can give a part yet), the shop and
      the battle's tables. Done when a mod needs one and it is added, or never.
    - **A battle's own award** was not reached in a run: the debug menu's 戦闘 opens a battle against an enemy with
      11,440 HP, which a driven run did not win. Done when a run raises `verita.experience.award` from `RESULT`
      (`RESULT@0x9ae`).
  - **Next, by the plan:** the sweep (P4).
  - **Left out of steps 2 and 3:** the Ghidra image's packer API sites are not restored and its imports not typed
    (153 calls into the stub page), as Arterial's.

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-25. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Onboard 戦女神ZERO (BG0, AGE 4.15D, catalog `S4IC415`, scripts `SYS4415`).** The user, 2026-11-25: "we're going
  to start looking at BG0", toward a 1.0 that supports more of the SYS4 catalog, since more games make modding and
  the site generalize better. The id is `bg0`, the install `games/bg0/` (`PROJECT-STRUCTURE.md`). It is the oldest
  build taken in: every supported build is 4.24J or later. Work is on `feature/bg0`. It stands at **P3** and **M3**
  since 2026-11-25 (its manifest's `support`): every opcode has a handler, its saves load on native AGE and the port
  alike, and script mods, text packages, Lua mods and data files work through its base mod `bg0-base`
  (`modding/games/bg0.md`).
  - **Step 1, the intake, is done (2026-11-25):** every check passes (`build/games/bg0/intake.json`). 1,579 scripts
    (1,251 base, 328 in the one append, `APPEND.AAI`, selector 1, 428 entries), 1,771,109 instructions, 246 distinct
    opcodes. Catalog: 17,634 entries in seven archives, 1,238 of them placeholders. Saved prefix
    `[593923, 1, 224, 1, 1, 1]`, full banks `[3855235, 2, 33444, 2, 2, 2]`. 36 settings pairs, with no key and no
    file type that the other games lack.
    - **One opcode has no handler:** `0x226` (`u004217D0`, five operands), at one site in `DEBUGADV2.BIN`. No
      supported game uses it.
    - **Opcodes it uses that a supported game never does:** Himegari 15, 創刻のアテリアル 13, Kamidori 7, Verita 3
      (`0x226`, `0x227`, `0x23a`). Its scripts use the AGERC ops `0x14b` to `0x14d`, which only Verita's did before.
  - **Step 2, the dump, is done (2026-11-25):** the engine is dumped from a scratch copy, the install unchanged. Its
    build is pinned in `operand_access.py` `ENGINES` with 12 accessors aligned against Himegari and Verita alike. The
    Ghidra image `/bg0/4.15D` has 727 ported names. The revision diff against Himegari, the nearest build, has 54 rows
    that differ (`engine-re.md`, "Himegari against 戦女神ZERO"). 18 opcodes are only Himegari's, none only BG0's, and
    the saved script frame's layout differs.
  - **Step 3 is done, and it stands at P1 (2026-11-25):** its profile (`Profiles/bg0.json`, saves off until a native
    save is read) and engine build (`EngineBuilds.Age415D`, 4.24J with its own names), the registry's observation and
    `SYS4415` snapshot with operand access for every opcode its scripts use, its workspace tests (`validate.py --level
    workspace --game bg0`), and its extracted archives (`../extracted-bg0/`), with `parse_sys4ini.py`,
    `extract_phase2.py` (all 1,579 scripts decode; the three files it skips are not scripts) and `compiler_census.py`
    run. `catalog-scan`: 246 opcodes, one unsupported (`0x226`, read and named `query-gfx-scale-current`: the scale
    sibling of `0x227` and `0x228`; `engine-re.md`, 戦女神ZERO). `operand_access.py --check-corpus` finds only what it
    finds for the other games: op `0x1a7`'s operand 1 with no native access, and three unresolved calls.
  - **Its catalog** has Himegari's 36 settings keys in the same order and canvas, 800 by 600, and is the only one with
    `SAVEVERSION` 300 (`sys4-format-notes.md`); its saves, version 3.0, have Himegari's layout (step 7).
  - **Step 4, the triage, is done (2026-11-25):** every differing row has a disposition (`engine-re.md`, "Himegari
    against 戦女神ZERO, triaged"). 29 of the 54 differing opcodes occur in none of its scripts. Most of the rest are
    the frame record's size, code the port replaces (the virtual full screen, AGERC's dialogs, Direct3D), or the
    same in practice for every input its scripts give. What is left:
    - **For the sweep (P4):** the middle of op `0x25`'s crossfade (1,053 sites), whose start leaves a different field
      in each build and whose copy reads a render target back only in 4.24J; and objects drawn at a fractional
      position, which 4.24J's blit clips as floats and 4.15D's as integers. The opening's crossfades end as native's
      do (step 6). Neither has been sampled yet: the sweep so far compared settled frames only.
    - **Where the sweep stands (2026-11-26):** on map 1 (`MP01`, 廃都ノヒア), at the stained-glass building's door,
      after a random encounter, with every difference so far fixed. The route, save slots and click points are in the
      checkpoint memory (step 8). It ran on native AGE and the port with `rand-seed 13`, and compared screenshots, VM
      positions and decoded saves. Covered at parity:
      - a new game: the opening, the title, the game mode, and SC0000's prologue to the first field. From page 17
        (`SC0000@0x3a08`) BELTMOVE moves the text layout up 75 px, and the wait icon now follows it (op `0x198`,
        fixed 2026-11-26, `engine-re.md`, "A layout's origin moves its indicator");
      - map 1's field: MPEV01F0103's tutorial (SC0680, all seven topics), the field menu, save and load, the corridor,
        the bed room and the balcony. The balcony was black after its fade-in until a source rectangle off its picture
        was clipped as native clips it (fixed 2026-11-25, `engine-re.md`, "Object sampling");
      - MPEV01F0102's battle tutorial (SC0010, all fourteen topics), the battle that follows against two グレイハウンド
        (weapon attacks, target selection, the enemy turns, RESULT) and a random encounter: the same damage, the same
        encounter at the same step, and the same rewards;
      - a save after the battle decodes as native's does, apart from the shared-profile rows of a slot copied from
        the other target.
      Expected, not differences: animations out of phase (the wait icon, the room's wisp, the units' idle frames, the
      battle ring's pulse), and a field walk's few pixels of drift. The field walks while the button is held, so the
      walk's length follows the press's timing.
    - **The galleries** (`CGMODE`, `HMODE`, `MMODE`, `ED`): op `0x19d` in 4.15D handles no append's selector byte;
      whether a gallery table holds an append id is read when they are driven.
  - **Step 5, the driver, is done (2026-11-25):** `tools/drive/bg0.toml` names 4.15D's context, its `0x70`-byte frame
    record, the polling call, op `0x60`'s draw and the title's points (`engine-re.md`, "Driving native AGE").
    `drive.py --game bg0 native` reaches the title in a sandbox, reads positions, captures, counts a seeded draw (the
    Eushully-chan Room's) and closes AGE its own way, and the install checks unchanged. Its movies hung in LAV
    Splitter, a codec pack on the machine, so the profile refuses LAV's classes inside AGE (the driver's new
    `[[native.refuse_class]]`). `scenarios/bg0-opening.steps` runs the logo, the opening, the title, the game mode
    and SC0000's first six pages.
  - **Step 6 is done, and it stands at P2 (2026-11-25):** the port's natural boot reaches SC0000's first page through
    the logo, the opening, the title and the game-mode box with no opcode skipped, and with no change to the engine
    (`Bg0System4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage`, the terminal gate of `validate.py --level full
    --game bg0`). The opening scenario passes on the port as on native, at the same positions; the title, game-mode and
    page 4 shots equal native's to the pixel, page 1's differ only in the wait icon's frame. So the scenario's ends of
    op `0x25`'s crossfades and its draws match native; what neither shot shows is a crossfade's middle and an object
    moving by fractions of a pixel, which 4.15D's blit draws at whole pixels (the step 4 list above): the sweep (P4)
    compares those where a scene shows one.
  - **Step 7 is done, and it stands at P3 (2026-11-25):** every opcode its scripts use has a handler, op `0x226`
    with D3DX's decomposition (`catalog-scan` finds none unsupported), and every triage row has a disposition.
    - **Settings:** its build binds 4.24J's keys less seven: no wheel advance, no ForceScreen and no virtual full
      screen (`engine-re.md`, "戦女神ZERO's settings and 設定"). The options panel, the driver and the launcher follow
      the build's keys, and `bg0-options.steps` leaves the same `SYS4REG.INI` on both targets.
    - **Saves** are on. A numbered save is Himegari's layout as version 3.0, and its container is compressed: the
      codec decided that by the minor version and now decides it by the major one, as native does. SAVE.DAT has no
      append table below 3.10. Each target loads the other's saves, and `save-diff` shows only the time
      (`bg0-save-load.steps`; `sys4-format-notes.md`).
    - **Left as they are:** native 4.15D's SAVE.DAT drops the last two catalog slots' unlocks, which the port keeps
      (a file of the full length, which native reads); and AGERC's dialog 10, コメントの入力, which no script of the
      game opens.
  - **Step 10's scripts half is done, and it stands at M1 (2026-11-25),** before steps 8 and 9:
    - **The gates:** all 1,579 scripts pass the round trip, the core and idiomatic levels and the fixed point. The
      canonical and idiomatic rebuilds pass all 127 scenes, and so does the patch probe; an empty plan gives every
      script back byte for byte. Two toolchain faults were fixed on the way:
      - the core printer gave a loop that jumps to its own test (SC0300 at `0xeb58`) its label twice;
      - a canonical reference temporary now skips every reference slot the script names, not only the statement's.
        SORTSALLY in SC0030 and SC1060 had clobbered a named slot. A sidecar's `ref_local` restores the statement's
        rule where that fits the original better (93 of the game's scripts).
      - Like Arterial, it has no corpus tests in `OmsCoreTests`: its core temporary overrides (20,261, 5.9% of the
        folded instructions) are above the tests' 5% bound (the allocator residue item below).
    - **The base mod:** at M1 `bg0-base` carried only the toolchain, the game having no registry yet
      (`base_mod_build.py` wrote it an empty layout). Its `bg0.adv` has the header's handlers, the nine library
      subs, the page template and 135 speakers from CNINIT's names; it lifts 56.8% of the scenes' instructions.
      Furigana pages stay core statements, as in the other games.
    - **The example:** `example.bg0-prologue-line` links and is SC0000's first page on both targets
      (`bg0-prologue-line.steps`). An English package of three lines and セリカ's name ran in the port.
    - **The rest:** the guide `modding/games/bg0.md` and the launcher's art are added.
  - **Step 9 is done, and it stands at M2 (2026-11-25):** the data document `bg0-data-tables.md` (the 25 boot tables
    and the 6 on demand, the append's driver and its three fragments guarded by the game mode, the scene dispatch,
    what is saved), the registry `vm-map/globals-bg0.toml` with 422 names, 32 record tables and three scopes (`world`,
    `town`, `dungeon`), the script index, 63 script notes (`vm-map/scripts-bg0.toml`) and the entity declarations (12
    kinds; 35 of the export's 528 pictures are explicit, and three groups were close calls: the beastfolk girls
    CD227A–CD229A, the angel pairs CD350A–CD352A and ヘルテ CD360A, listed). `init_image.py` now records a table call
    its caller skips (`halt: skipped`, the special edition's fragments at a cold boot), and `init_layout.py` reads only
    the layers the boot ran. What M2 leaves open is the data document's last section, "What is not decoded", and the
    export's 104 unnamed cells of two item arrays with no reader. Each is done when that document and the registry
    say it.
  - **The base mod level, M3, is reached (2026-11-25).** `mods/bg0-base/` declares six events at seven named points
    (`vm-map/patch-points-bg0.toml`): the boot's data layered and ready, the world map loaded (at ALLMAP, and at
    SHOWALLMAP, which a scene uses to show the map), a town loaded, a field map loaded, and one character's experience
    award, whose amount is `script_arg_1`. It accepts `bg0.tables` (boot tables at `bg0.data.layered`, a place's part
    at its event, a field map's part after a load in a scene at `bg0.data.ready`) and gives `give_item`.
    `ModLuaLinkTests` binds every event on the install, runs INIT2 with the boot events, runs the helper, and runs
    ALLMAP, TOWN and SHOWALLMAP with a world and a town part over records their loaders write.
    `example.bg0-speaker-name` renames セリカ's name plate (`tools/drive/scenarios/port/bg0-speaker-name.steps`); the
    experience award, the map event and a map part ran through the title's debug menu
    (`tools/drive/scenarios/port/bg0-debug-events.steps`), whose menu and 迷宮マップ（ＰＧ１用） native AGE runs alike.
    A won battle's awards ran through the debug menu's 戦闘 (`tools/drive/scenarios/port/bg0-battle-award.steps`,
    2026-11-26): RESULT raises the event once for each character in the party, in order, with the level before the
    award. What M3 leaves open:
    - **The world map's and a town's events in play:** no run reached ALLMAP or TOWN yet; a new game starts on the
      first dungeon, which must be cleared first, and the debug menu reaches neither. Done when a played run raises
      `bg0.world.loaded` and `bg0.town.loaded` with a part applied.
    - **Loaders without an event:** the shop (`SHINIT`), the battle's tables (`BTANINIT`, `ESINIT`'s formation
      slots), the encounter entries (`ENINIT`) and `SCJUMP`. Done when a mod needs one and it is added, or never.
  - **Next, by the plan:** the sweep (P4), from where it stands (step 4's list above).
  - **Left out of step 2:** the Ghidra image's packer API sites are not restored and its imports not typed, as for
    Verita and 創刻のアテリアル.

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-25. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Onboard 創刻のアテリアル (Arterial, AGE 4.38D, catalog `S4IC438`, scripts `SYS4438`).** It stands at **P3**
  since 2026-11-20 by the user's word (`adding-a-game.md` §1; its manifest's `support`), merged into `develop` the same
  day from `feature/arterial`: the engine names its install, decodes all of it, has a handler for every opcode its scripts
  use, and boots it by its own route through the logo and the title to SC0000's first pages. Its saves load on
  native AGE as native's load on the port. The launcher lists it. Its modding level is **M3** since 2026-11-20:
  script mods, text packages, Lua mods and data files work through its base mod `arterial-base`
  (`modding/games/arterial.md`). Native AGE has not been driven past SC0000's first pages, and the port only to its
  24th page; the rest is the sweep's (P4).
  - **Done for P0 and P1.** Its dump, its Ghidra image with 658 ported or registry names, its build in
    `operand_access.py` `ENGINES` with a fifteenth accessor, the revision diffs (`engine-re.md`, "Comparing engine
    builds"), its profile and engine build (4.33G with its own names and nothing else changed), its observation and
    `SYS4438` snapshot in the opcode registry, operand access for every opcode its scripts use, and its workspace
    tests (`validate.py --level workspace --game arterial`).
  - **The catalog's font list** was the block the reader refused: file 37, `AGE-EXTEND.TTF`, as the face
    `AGE Extend` (`sys4-format-notes.md`, "The font list"). The port loads the font and draws the user-defined
    code area with it since 2026-11-19 (`engine-re.md`, "The dash join"). 4.38D also creates `@AGE Extend`
    fonts; of the drawers read, only the two behind op `0x221` use one, and the port has no handler for that
    opcode.
  - **The revision diff against 4.33G is triaged (2026-11-19):** every one of its 36 opcode rows and 11 helper
    rows has a disposition (`engine-re.md`, "Kamidori against Arterial, triaged"), and the port has every row it
    found real. The last, op `0x2c7`'s plain byte substring on 4.24J and 4.33G, came in 2026-11-20 as the build's
    `TextRules.SubstringKeepsDoubleByteCharacters` (`Age438StringOpsTests`); no script of either game has a site.

    In since the triage (2026-11-19): the `JUSTIFYCHAR` list as the build's `TextRules.LineEnd`, the four
    `SYS4REG.INI` keys 4.38D adds in its `SettingsRules`, and Auto's per-character delay with its three settings
    and four opcodes (`engine-re.md`, the same section; `LineEndCharactersTests`, `AutoMessagePitchTests`). None of
    the three is compared with native yet: no page of the game was driven with a `）` at a line's end or with a
    pitch set (its CONFIG2 sets the pitch, and so does 設定's ｵｰﾄﾒｯｾｰｼﾞ page, which the driver's `option` steps set
    on both targets). The kept window position (`SAVEWINPOS`) is in too, in `OME.INI` (`engine-re.md`, "The kept
    window position"; `WindowPositionTests`). The catalog's font, the extended face, the dash join and 4.38D's
    aspect-mode font calibration are in too, and compared (`ExtendedGlyphTests`, `AspectFontRealizationTests`; the
    frames of pages 1 and 4 equal native's in every pixel); the portable text backend draws the extended dashes too
    (2026-11-20; `engine-re.md`, the raw units' paragraph). So are the sprite's alpha test as a build rule, and object
    colour modes 2 and 3 (2026-11-20; `engine-re.md`, "Object blend modes"; `ObjectBlendModeTests`). Each mode is
    compared with native on a still frame, with the alpha a kind-1 render target keeps and kind 2's opaque surface
    (`example.arterial-object-blends`).
  - **File types no other game has:** two `.X` files (`LEAF0.X`, `LEAF1.X`) and the `.TTF`, among 21,349 entries
    in six archives and four appends.
  - **Its float bank is used:** the header's full bank sizes are 4,640,981 integers, 317 floats and 76,436
    strings, where both supported games have 2 floats. The saved prefix is 260,993 integers, 1 float and 231
    strings.
  - **Opcodes: every one its scripts use has a handler (2026-11-19).** 693 scripts (480 base, 213 append;
    3,229,915 instructions) use 303 opcodes, and `Ome.Cli catalog-scan --game arterial` reports none unsupported
    (45 at 56,206 sites when the profile was added). The last sixteen, with the siblings read beside them, are in
    `engine-re.md`, "The opcodes 創刻のアテリアル's scripts add": the float comparisons and the square root, the
    voice query, the transform reset and its range forms, the erase of queued transition commands, the stepped
    input callbacks, the horizontal wheel, the key state, the music's pause, the wipes (`0x26`) and the mosaic
    transition (`0x36`). Each was read in the 4.38D image and has tests; none was driven on a page or compared
    with native. Open there:
    - **The wipes and the mosaic** were compared with native on 2026-12-13; what is left is in the item "What the
      wipes' and the mosaic's checks against native left out".
    - **The music's pause** (`0xc1`, one site, in `MMODE`): a numbered save does not keep the flag, and the scene
      reset, op `0xbf`'s start-mode comparison and the Music route's restart are modelled from the code of all three
      builds (`engine-re.md`, "The retained start mode, the scene reset and the Music route"). The Godot device holds
      the stream with `StreamPaused`. No run has heard the hold, and none has heard a return to title start the title
      track again.
    - **The horizontal wheel** (`0x2e5`) reaches the port as Godot's wheel-left and wheel-right buttons. The
      driver has no step for it, so no scenario turns it.
    - **The stepped callbacks' last row** is one value for the process natively, and the port keeps it across a
      scene reset as native does (`SceneReloadTests`); no script of the game was followed through a reset with it.
    - **Ops `0x255` and `0x257`** (a rotation, and three floats, over a range of objects) are in native's table
      beside the range forms the port has. No script uses them, and the port has no handler for either.
  - **Float arithmetic is implemented (2026-11-19):** `0x2d0`–`0x2d3` (add, subtract, multiply, divide), `0x2d5`
    (move) and `0x2d7` (float to integer), 33,164 sites, read in the 4.38D image (`vm-map/opcodes.toml`;
    `FloatArithmeticOpsTests`). So are the local float references its scripts pass at 584 operands (type `0xd`)
    and float cells as array bases (`engine-re.md`, "Float cells as arrays, and float references", which lists
    the four ways the port differs from native where no retail script goes). Their precision is native's (2026-11-20):
    Direct3D runs the engine thread's x87 at single precision, which a probe on native confirmed, and the port rounds
    as it does, in the float ops, the 3D effects' motion and the polygon colour fade (`engine-re.md`, "The x87 runs
    at single precision").
  - **Op `0x252` is implemented (2026-11-19):** `set-present-clear`, which makes a present clear its render target
    first (`engine-re.md`, the Arterial paragraph; `GfxLifecycleOpsTests`). Not compared with native: the port
    clears where op `0x20e` would, and no frame of the two was put side by side.
  - **Its saves are proven and on (2026-11-19).** A native save reads as the profile and the build expect, and
    the codec re-encodes it byte for byte (`Ome.Cli save-info`; `engine-re.md`, the triage's Saves paragraph).
    `tools/drive/scenarios/arterial-save-load.steps` passes on both targets at the same positions, with frames
    equal in every pixel before the save and after the load. A save each target makes on SC0000's fourth page of
    a fresh sandbox differs in the time stamp, the play seconds and three animation start stamps; so does the save
    each makes after loading the other's. Getting there took one fix that Kamidori shares
    (`engine-re.md`, "The glyph publisher grows a cell") and the load's polygon clear. Open:
    - **Only one page was saved.** No save from a map, a battle or a later chapter has been compared; that is
      the sweep's work (P4).
  - **Numbered saves: the six bank sections are native's (2026-11-19).** The fifth and sixth carry their right
    names (`FloatPointers`, `StringPointers`; the manifests' `floatPointers` and `stringPointers`), and each build
    writes and restores what its writer and reader were read to (`sys4-format-notes.md`, the six counts;
    `SaveRules.KeepsFloatSections`; `ScriptMemoryTests`, `EngineBuildTests`). 創刻のアテリアル's float global 0
    is saved and comes back, as native's does. One thing stays open:
    - **Global float pointer operands (type 7) have no bank in the port**, so that section is written as zero. No
      script of the three games has one (`Ome.Cli intake` counts them).
  - **Left out of steps 2 and 3:** whether the Ghidra image's packer API sites are restored and its imports typed
    was not checked (`engine-re.md`, "Runbook"). The archives are extracted since 2026-11-20
    (`../extracted-arterial/`) and `extract_phase2.py` has run; `compiler_census.py` has not.
  - **Native AGE is driven (step 5, 2026-11-19).** `tools/drive/arterial.toml` and
    `tools/drive/scenarios/arterial-opening.steps`: the logo, the title, Game Start and SC0000's first pages, in a
    save sandbox, with the install unchanged afterwards (`engine-re.md`, "Driving native AGE").
  - **The boot is at P2 (2026-11-19).** `NaturalBootIntegrationTests` has its case, which is its terminal gate in
    `validate.py --level full --game arterial`, and `tools/drive/scenarios/arterial-opening.steps` passes on native
    AGE and on the port at the same VM positions: SC0000's first page waits at `SC0000@0xfff` 18.1 s after Game
    Start on native and 18.2 s on the port, and three clicks later both are at `SC0000@0x12cf`. Stepped second by
    second through SC0000's opening, the two show the same VM position each second, and their frames are equal in
    every pixel wherever nothing is in motion (the white screen, "Eushully Presents...", the black screen), and
    since 2026-11-19 at the pages too: the scenario's shots of pages 1 and 4 equal native's in every pixel. What
    differs:
    - **The title's leaves**, drawn since 2026-11-20 (`superpowers/specs/2026-11-20-title-leaves-design.md` §8):
      where each leaf is depends on the clock and the generator's seed, so about 2,000 to 5,000 pixels of each title
      frame differ. Over twelve shots a second apart, native shows 15 to 24 leaves at once and the port 15 to 26, of
      the same size and level.
  - **The polygon objects are in (2026-11-19):** ops `0x320` to `0x323`, 22,324 sites, with the reference
    renderer; the logo's frames and fade timing were compared with native
    (`superpowers/specs/2026-11-19-polygon-objects-design.md` §7). Every polygon path of the GPU renderer is
    compared with the reference since 2026-11-20: `tools/drive/scenarios/port/arterial-debug-reference-diff.steps`
    fails past 16 pixels over the tolerance on DEBUG.BIN's polygon test and its effects, BTLINFO, the battle field,
    RESULT and the whole map with its additive highlight. The scripts use the alpha and additive blends alone, so
    `example.arterial-polygon-blends` gives that test a replace and a subtractive polygon and one with two textures.
    Native AGE drew it, exported, equal to the reference renderer to one level; the GPU renderer counted a texture
    twice under the replace blend and with two textures until then. Native shows its screen's colour without the
    alpha the replace blend writes there, and the port's screen view does so too since. Open:
    - **A polygon or a Live2D model in a blur's source range is drawn unblurred.** `Graphics.LowerObjects` draws it
      in its place and `LowerBlurRange` skips it; native's pre-pass draws a range's polygons and models into the
      blur's surface. No use of one is known.
    - **Polygons are not depth-tested.** Native's frame walk tests a polygon's depth against the polygons drawn before
      it (`LESSEQUAL`, writes on), and the depth carries from frame to frame until op `0x20e`, op `0x252`'s bit 0 or an
      engine path clears it; sprites take no part (`engine-re.md`, "Polygon objects: winding, depth, texture size and
      the render targets", which also has the culling and the depth clip the port does). The port draws a later
      polygon over an earlier one whatever their depths. Every polygon of the game's scripts has z 0, which the test
      always passes, so only a mod sees it. Done when both renderers keep a depth buffer for polygons, cleared where
      native clears it, and the probe that section describes draws as native does.

  - **The title's 3D scene draws its leaves (2026-11-20).** Ops `0x324` to `0x32f`: the handlers keep what the
    scripts set (`Graphics.Scene3D.cs`), and the frame lowering draws the leaf effect from it
    (`superpowers/specs/2026-11-20-title-leaves-design.md`), and the rain and the snow of DEBUG.BIN since
    (`engine-re.md`, "The 3D scene"). What it leaves undrawn is its own item, "The 3D scene's other cases are not
    drawn", under Engine fidelity.
  - **The script level, M1, is reached (2026-11-20, by the user's word that it comes next).** All 693 scripts
    round-trip byte for byte at the core and the idiomatic level, and the canonical rebuild, the idiomatic rebuild
    and the patch probe each run the 271 scenes equivalent to the originals. `mods/arterial-base/oms/adv.oms` lifts 15,641
    library subs and 25,438 pages, 41.0% of the instructions. `example.arterial-prologue-line` links, shows its
    line as the first page on native AGE and on the port, and has a workspace test. A three-line language package
    ran in the port. The guide and the launcher's art entry are in, and so is `example.arterial-new-scene`
    (2026-11-20): new scripts and a scene, played on both targets with a save and a load inside it; its boot script
    is also the game's first table edit on native AGE. What M1 leaves open:
    - **No speaker names.** A line names its speaker by a face picture's id (`face: 0x16a`). The character and
      face tables are decoded (`arterial-data-tables.md`, "CFINIT"), and nothing turns a face id into a name in
      a decompiled line yet. Done when a decompiled line names its speaker.
    - **About 12,000 pages stay core statements** (37,568 page starts were counted in the scenes, 25,438 lift):
      pages with furigana, a name put into the text, several `show_text` calls, or commands between the page's
      start and its text. The same kinds stay core in the other two games ("Prelude coverage" above).
    - **The library's names are a first reading.** The 62 library functions were named from their bodies on
      2026-11-20, the families by their constants (`hide_message_window_150ms`, `fade_to_black_890ms`); which
      scene command each stands for was not traced. Rename where a better reading turns up; a module sub's name
      is not an export.
  - **The data level, M2, is reached (2026-11-20).** In: the extraction, the executed boot image (145
    scripts), the layout tool `tools/init_layout.py` (then `init_arterial.py`) with its tests, the layout of all 280 arrays of the 29 boot
    tables with a reading for each, the four on-demand tables, the append dispatch and the scene dispatch's
    protocol (`arterial-data-tables.md`), and the registry `vm-map/globals-arterial.toml` with 361 names and 27
    record tables under one scope. No table lies in the saved prefix; the copies the game makes into saved cells
    were found by three scans of the scripts ("Saved state" there). What M2 leaves open, each done when
    `arterial-data-tables.md` and the registry say it:
    - **Readings that stop at the reader.** The CPU profiles' settings and choices, a map unit's routine steps'
      arguments, `RFINIT`'s battle experience table, `REINIT`'s two bits, `DUINIT`'s switch, `FAINIT`'s two state
      bits and its reward's count, `ARINIT`'s tournament number and `MUINIT`'s list name the script that reads
      them and not what the number does. `ILINIT`'s `G[0x32f9aa]` adds to a card's number in battle
      (`G[0x45d145]`) whose meaning is not read. The battle scripts (`PHASECONTROLLER`, `PH12_CPU_MOVE` and the
      other `PH*` scripts, `ATTACK`) are where to read them.
    - **The area tables' numbers.** Eleven of `MPINIT`'s arrays, nine of `ROINIT`'s and ten of `UNINIT`'s are not
      read; `ALLMAP`, `DRAWOBJ` and the routine scripts are their readers.
    - **Five boot tables have no leader** (`IMINIT`, `RFINIT`, `DUINIT`, `RTINIT`, `EUINIT`): they are listed by
      the arrays the scripts index, which can lump two arrays into one (`RFINIT`'s `G[0x32fb16]` holds such a
      lump).
    - **Unnamed cells the builders write.** The data export's report (2026-11-22) counts 235 cells inside its kinds'
      tables that the builders write and no global names: battle 90, character 96, opponent 21, ultimate 26 and
      condition 2. `data-export --game arterial` prints each range. Done when the registry names them or says why
      they are not data. The export publishes each one it can then name.
    - **`SCJUMP`** is read as far as its protocol, its rule counts and what its rules test: the scenes' played
      cells (`scene_played_flags`), the area in play and the point unit 1 stands on, and its seven contexts
      (2026-11-20, `arterial-data-tables.md`, "Scene dispatch"). The story cells outside the played cells are not
      read (`story_flags.py` lists 836 candidates), and `scjump_decode.py`, written for Himegari's `SCJUMP`, was not
      run on the game.
  - **The base mod level, M3, is reached (2026-11-20).** `mods/arterial-base/` declares seven events at seven named
    points (`vm-map/patch-points-arterial.toml`): the boot's data layered and ready, an area loaded and its READY
    chain run, a battle's start and close, and one character's experience award, whose amount is an operand. It
    accepts `arterial.tables` (boot tables at `arterial.data.layered`, an area's part at `arterial.area.loaded`)
    and gives `give_item` and `give_card`. `ModLuaLinkTests` binds every event on the install, runs INIT2 with the
    boot events and runs both helpers; `example.arterial-character-name` renames a name plate the opening shows, and
    `tools/drive/scenarios/port/arterial-character-name.steps` drives the port to it. Driving it found the port
    stuck in the opening's first movie-mask transition, now fixed (`engine-re.md`, "Movie flags decide the effect
    wait", the correction of 2026-11-20). Every event has been raised in a run since, the area, battle and
    experience events through the title's debug menu, and an area part applied
    (`tools/drive/scenarios/port/arterial-debug-events.steps`). What M3 leaves open:
    - **Chains without an event:** `OPEN`, `SCJUMP`'s chain, `BGINIT`, `TUMES`, the item actions and the 奥義 and
      talent scripts, and RESULT's card experience. Done when a mod needs one and it is added, or never.
  - **Next, by the plan:** the sweep (P4).
    Step 7 is done: the opcodes, the build's rules, the saves, the shell (4.38D's ｵｰﾄﾒｯｾｰｼﾞ page;
    `engine-re.md`, "4.38D's menu bar and 設定 dialog") and the kept window position (`engine-re.md`, "The kept
    window position").

  The onboarding target, P3 and M3 (`adding-a-game.md`), was reached on 2026-11-20. The item stays for the open points
  above, each with its own end; the sweep (P4) is the next target by the plan, unless the user sets another.
- **Deferred by the user:** the `LICENSE` copyright holder is blank; artifacts published before their notices existed
  are not backfilled, but taken down or updated if anyone asks: the `v0.4.0` packages lack the Godot, .NET and
  MinGW-w64 notices, and the `deps-ffmpeg-ome-8.1.3-mpeg1-r1` Windows SDK lacks the MinGW-w64 one. Later SDK revisions
  and packages carry them.
