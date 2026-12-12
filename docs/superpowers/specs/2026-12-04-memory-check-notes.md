# The memory check: notes

**Date:** 2026-12-04
**Status:** notes and a plan, not a design. The user added the memory check to the pre-1.0 list on 2026-12-04 and
asked for a plan first. One probe ran (§2.1), from a scratch script that is not committed. The user answered §12 the same
day and left the plan to the agent. Everything below was merged into develop on 2026-12-12, at the user's word
once the music of §2.10 had been listened to; where a point says a branch or "not merged", that is where it was
built. Since then, on `feature/memory-check`:
- the `memory` drive step, the soak runner and labyrinth's scenarios are built (§9);
- a release built locally has been measured on labyrinth's load cycle against native and the Debug run (§2.2);
- the two growths it found are fixed (§6);
- where that release's memory goes has been traced, and what would reduce it measured or estimated (§2.3);
- the three reductions the user approved were built and measured (§2.4). The surface change and the fonts are kept. The
  texture change was dropped: it did not move the memory it aimed at.
- `ConserveMemory=9` was measured for stutter against the surface change, on a longer route with a battle (§2.5). It
  holds the peak at 2.0 GB, where without it the route reaches 2.4 to 3.4 GB, at the cost of a short hitch every few
  minutes.
- The user kept the surface change and asked for a compacting collection inside a load's freeze. It is built and was
  measured the same way (§2.6). It costs a load nothing seen and holds the soak, but not the battles: the route
  still peaks at 2.37 GB. With `ConserveMemory=9` too it peaks at 1.92 to 1.96 GB. What to try next is in §2.6.
- The battle cycle's allocations were attributed, and the battle state's extra memory named (§2.7): movie frames and
  whole BGM files are two thirds of a cycle's 628 MB, and the extra 290 MB is mostly one 256 MB step of the
  driver's mapped memory at the first fight. Native on the same route holds 204 to 211 MB. Nothing was built.
- Godot's own baseline was measured per driver, and the front end's seam read (§2.8): an empty Godot window on
  Vulkan is two thirds of the port's memory outside the GC at an ADV page, Vulkan charges textures in steps of up to
  256 MiB, which are the 32 MB blocks and §2.7's step, and another front end is not worth pursuing now. Nothing was
  built.
- The large pixel arrays are pooled, on `feature/pixel-buffers` (§2.9; from this branch, not merged): a movie's
  frames, a surface's created, blanked and copied images, a mask movie's frame and capture. On the release a battle
  cycle allocates 378 MB against 627, the heap before a battle load's collection is 684 MB against 924, and the
  route peaks at 2.14 to 2.15 GB against 2.38. That is still past 2 GiB. The runs had no BGM fix (`c99391a7`), and
  the BGM files read whole were most of what still piled up.
- The BGM fix is built and measured, on the same branch (§2.10): a start of a track whose decoded sound the audio
  device still keeps reads and converts nothing. With the pool, a battle cycle allocates 210 MB, the route peaks
  at 1.80 to 1.84 GB, under 2 GiB for the first time without `ConserveMemory=9`, and the loads freeze for less.
  Nothing was listened to.
- The GPU renderer's texture cache was measured for what a frame needs, and its budget lowered, on the same
  branch (§2.11): no frame of the route uses more than 73 MiB of textures, and with 128 MiB kept between frames
  in place of 256 the first fight no longer takes Vulkan's 256 MiB block. The route peaks at 1.55 to 1.57 GB and
  a battle cycle's end holds 1.32 GB, with no cost seen. The budget is a commit of its own. §2.10's count of
  hitches is corrected there: the BGM fix added none.
- The release start that died 6 s in (§2.5, §2.11) was caught and fixed, on the same branch (§2.12). It was an
  access violation in Godot's wave loader, whose options dictionary Godot's C# binding leaves to the collector
  during the call. Every package had it, the first included, at about one start in sixty. 300 starts of the
  fixed build reached the title.

The other routes of §7 are still to run.
**Checked against:** `develop` at `5a69b378`. Each claim names the file it was read in, or the run it was measured in.
Paths are relative to `age-reimpl/`.
**The question:** how much memory does the port use next to native AGE on the same route, and does anything in it grow
without bound over a long session: references that stay reachable, GPU resources never freed, caches with no cap?

**Why it is asked.** Eushully moved their newest game to Unity, and at least one player reported about four times
AGE's memory use there. That game is not supported, but the port is C# too. In native AGE each game declares a fixed
cell count per bank, so its memory should have an upper bound apart from asset caching and runaway script stacks. The
user expects the port to have one too.

## 1. The short answer

- **Native AGE has a hard bound, and it is small.** Every installed `AGE.EXE` (all 13 games, and Kamidori's translated
  `age.exe`) is a 32-bit image without the large-address-aware flag: AGE can never address more than 2 GiB. On
  天結いラビリンスマイスター's save and load it held flat at 177 to 247 MB private over two runs under the driver, and
  peaked at 320 MB.
- **A release on the same route holds 1.19 GB private on Vulkan and 0.86 GB on Direct3D 12,** read after a forced
  collection and flat over 20 loads. Its peaks were 1.45 and 1.18 GB.
  - That is five times native on Vulkan and under four on Direct3D 12.
  - Both are inside the user's bound: under 2 GiB, and well under ten times native (§8, §12).
  - The figures are in `docs/platform-portability.md`, "Memory use"; how they were made is in §2.2.
- **A player's run keeps more,** because the GC is not forced: 1.42 to 1.64 GB on Vulkan, peaking at 1.76 GB. That is
  still under 2 GiB, but closer to it than anything else here.
  - The excess is large-object garbage: decoded images and surfaces that only a full collection frees.
  - Most of it comes from each drawing op copying its whole surface (§2.3).
- **Where the 1.18 GB goes** (Vulkan, collected, §2.3):
  - the graphics driver's memory mapped into the process: 450 MB write-combined and 60 MB cached;
  - the managed heap: 240 MB, mostly pixels;
  - Godot's own heap: 165 MB, a third of it font files;
  - the process heap: 170 MB, drivers and system, and a 51 MB block an injected overlay never touches.
  - C# itself costs little: the objects that are not pixels or fonts weigh about 25 MB.
- **What is reasonably reducible** (§2.3): about 200 to 400 MB off a player's peak, and about 175 MB off the steady
  figure on Vulkan, in the port's own code and settings.
  - A GC setting alone (`ConserveMemory=9`) took 220 MB off Vulkan's peak and 400 MB off Direct3D 12's.
  - The driver is the player's choice: Direct3D 12 or OpenGL hold about 310 MB less than Vulkan.
  - About 300 MB of driver memory stays on any API, and so does Godot's own heap.
- **Nothing on that route leaked but two counts in the trace sink. Both are fixed,** with tests (§6):
  - the call-script queue grew with every dispatch;
  - the script stack kept the frames each load unwound, which also gave the page locator a wrong call stack after a
    load.
- **The Debug probe's 22 MB a load was the GC not collecting,** not a leak. A Debug run weighs what a release does
  once both are collected.
- **Most of the managed heap is pixels by design:** the decoded image cache (a 256 MiB budget) and the surfaces the
  scripts make (§6).
- **In a battle the port holds more, and so does the gap** (§2.7): 1.68 to 1.70 GB at a battle cycle's end against
  native's 204 to 211 MB, eight times, and a peak of 2.37 GB against 353 MB.
  - A battle cycle allocates 628 MB: movie frames 37%, the BGM's file read whole at each start 27%, Live2D meshes
    13%.
  - The battle state's extra memory is the driver's: 256 MB mapped at once in the first fight, and kept.
  - With the pixel array pool and the BGM fix (§2.9, §2.10; neither merged) the same route peaks at 1.80 to
    1.84 GB and holds 1.57 to 1.58 GB at a battle cycle's end.
  - With the GPU texture cache's budget at 128 MiB as well (§2.11; not merged) the fight no longer takes that
    256 MB: the route peaks at 1.55 to 1.57 GB and holds 1.32 GB at a battle cycle's end, 6.3 to 6.5 times
    native's.
- **Built so far:** the `memory` drive step on both targets, the soak runner `tools/memory_soak.py`, labyrinth's
  scenarios and EventSource in a release (§9).
- **What is left:**
  - the other routes of §7, each on both targets, and the long runs at `speed 8`;
  - the reductions of §2.3, as the user chooses;
  - how the battles' peak is held: the collection at a load holds the soak but not the battles (§2.6). Who makes
    the battles' garbage is known (§2.7): the BGM's file read at each start and the movies' frames come first.
  - Direct3D 12 stays a player's choice, not Windows' default (§12, question 6). The numeric soak stays a manual check
    (§12).

## 2. What was measured

### 2.1 The probe (2026-12-04)

**What ran.** 天結いラビリンスマイスター (AGE 4.85Q, 1600 x 900) on both targets, one after the other, with `rand-seed 13`:
- the setup: `labyrinth-save-load.steps` from the title to SN0000's page 5, saving on page 4 to slot 1;
- ten cycles: load slot 1 (page 4), then advance to page 5;
- a scratch script read the game process from outside once a second and after each cycle: `GetProcessMemoryInfo`
  (working set, private bytes and their peaks), `NtQueryInformationProcess` (virtual size), the handle count, and
  GDI and USER objects.

Native ran under the driver (the scratch install under Frida). The port ran under the driver: the Debug build, Godot
4.7's .NET editor console binary, Vulkan on an RTX 4080 SUPER, the JIT optimizer off. `dotnet-counters`
9.0.661903 read the port's `System.Runtime` counters alongside.

| | Native AGE | The port (Debug run) |
|---|---|---|
| Title up (start) | 185 MB private, 126 MB working set | 908 MB private, 679 MB working set |
| After setup (page 5) | 195 MB | 1,414 MB |
| After each of 10 cycles, private | 175.5 to 178.0 MB, slope -0.03 MB a cycle, residual sd 0.7 MB | 1,519 to 1,798 MB, slope +22.5 MB a cycle, residual sd 59 MB |
| After each cycle, working set | 119.8 to 121.3 MB | 1,160 to 1,420 MB |
| Peak private (commit) | 320 MB | 1,891 MB |
| Peak working set | 198 MB | 1,474 MB |
| Peak virtual size | 758 MB of the 2,048 MB cap | 129 GB (reserved address space; not a measure) |
| Handles; GDI objects | 814 to 828; 30 | 958 to 974; 40 |

Steady private bytes were 9.5 times native's (1,673 against 177 MB, the means over the cycles), and the peak 5.9 times.

**The port's managed heap** (`dotnet-counters`):
- Live after the last collection: 320 to 350 MB at its low points, up to 480 MB when a collection ran during a load.
  The large-object heap was 270 to 320 MB of it. The low points rose over the run: 323, 325, 343, then 348 MB. A
  full collection's figure also counts what the younger generations held at that moment, so this is a lead, not a
  finding.
- The GC's committed memory: 439 MB after setup, 565 and 735 MB during the cycles, 673 MB at the end.
- Collections in the 200 s run: 16 of generation 2, 2 of generation 1, 5 of generation 0. Almost every collection was a
  full one, which large-object allocations trigger.
- The rest of private bytes, outside the GC's committed memory: about 975 MB after setup and 1,057 MB at the end.
  That is Godot's editor binary, the Vulkan driver, the JIT's code, FFmpeg, GDI and Godot's glyph images.

**What the probe does not settle.**
- No collection was forced before a reading. The port's noise (59 MB) hides any leak smaller than about 10 MB a
  cycle over ten cycles.
- Godot's own monitors and the engine's caches can be read only in process.
- Native's figures include Frida's agent.
- One route of one game.

The script and its output were left in the session group's shared notes folder (`memprobe/`), not in the repository.

### 2.2 The release, native and the Debug run, with the soak runner (later on 2026-12-04)

The figures are kept in `docs/platform-portability.md`, "Memory use"; this is how they were made, and what they mean.

**The release, built locally.** `tools/build-windows-x64.sh` cross-builds on Linux, and this machine has no Windows
export template, so the package was put together by hand into `build/export/memory-check/windows-x64/`, a disposable
folder:
1. `tools/publish_engine.py --runtime win-x64` built the NativeAOT library from the working tree (52 MB).
2. Godot 4.7's console binary exported the pack alone, with `--headless --path godot --export-pack "Windows x86_64"
   <folder>/OME.pck`, which needs no template.
3. The release template, `OME.exe`, and `av_libglesv2.dll` came from an installed release of 2026-11-21, whose
   `BUILD-INFO.json` names the same Godot 4.7.stable.mono template. They were copied; the install was not changed.
4. `data_OME_windows_x86_64/` holds the publish and `build/native/win-x64`'s FFmpeg. That FFmpeg was built here with
   MSVC, so its DLLs are larger than a release's.
5. `drive.py port start --package` ran it, and its hello reported NativeAOT.

The trace sink's fixes were published into the same folder afterwards, then the EventSource build (below).

**What ran.**
- 天結いラビリンスマイスター, `tools/drive/scenarios/memory/labyrinth-setup.steps` once, then `labyrinth-cycle.steps`
  23 times (load slot 1 on page 4, step to page 5), with `memory collect` after each.
- The summary leaves out the first three cycles.
- Native and the release ran at the same time. The Debug run (Godot's editor binary, the JIT optimizer off), the
  Direct3D 12 run (`--godot-arg=--rendering-driver --godot-arg=d3d12`) and the runs without a forced collection
  (`--no-collect`) came after.

**What it showed.**
- **No growth in memory on that route.** Private bytes, the managed heap, Godot's objects and nodes, and handles and
  GDI objects were flat once the warm-up was over. The first summary gave private bytes a least-squares slope of
  +0.12 MB a load, all of it from one low reading at cycle 4. That is why the runner now reports the median slope.
- **Two counts grew with every load:** the trace sink's call-script queue (+131) and its script stack (+5). Both are
  fixed (§6). With the fixes, the Debug run and the release read 153 call-script ids and a stack of 3 after every load.
- **A Debug run and a release weigh the same once collected:** 1,190 and 1,192 MB.
- **Without forced collections the GC keeps 470 to 610 MB committed,** against 235 MB live. That made the release's
  peak 1.76 GB. Most of it is large-object garbage (the decoded images and the surfaces), which only a full collection
  frees.
- **Vulkan's path holds about 330 MB more than Direct3D 12's** on this NVIDIA card (`platform-portability.md`, "Memory
  use"). A player already picks it: the launcher's Advanced switch "Start with Direct3D 12" (`graphics_api =
  "d3d12"` in `profile.toml`), or Godot's `--rendering-driver d3d12` before the `--`. It was there as a way past an
  overlay's crash; its help now names memory as a reason too. The user kept Vulkan as the default (§12, question 6).
- **Godot's static memory monitor reads 0 in the release.** The editor binary reported 131 MB.

**Diagnostics in a release (§12, question 4).**
- The same publish with `EventSourceSupport=true` made a library of 53.34 MB, against 51.99 MB without it: 1.3 MB, or
  2.6 %.
- With it, `dotnet-counters collect` attached to the release and read `System.Runtime`'s counters: the GC heap by
  generation, the committed memory, the working set and the collections. `dotnet-gcdump` attached too, but a
  NativeAOT dump holds no type names, so it gives only totals.
- The user had said yes if it is not a heavy add, so `godot/OME.csproj` sets `EventSourceSupport` in the release form.
  A `--memory-log` flag was not built: the `memory` step reads a release in process already.

What would reduce the footprint, and by how much, is in §2.3.

### 2.3 Where the memory goes, and what would reduce it (later on 2026-12-04)

The same release and route as §2.2, Vulkan unless named, read after `memory collect` unless named. The user asked
whether the memory is just the cost of managed code; this section answers it.

**How it was traced.** Scratch scripts, not committed; they are in the session group's shared notes folder
(`memprobe/alloc/`):
- A Frida tracer spawned the release under the driver and hooked, from the executable's entry point on:
  - `NtAllocateVirtualMemory` in the process, with a backtrace for every allocation of 64 KB or more;
  - `NtGdiDdDDILock2`, the call that maps a graphics allocation into the process.
- At a reading it walked the address space (`VirtualQueryEx`) and Godot's heaps (`HeapWalk`), and grouped the private
  commit by who allocated it.
- A second script ran the same soak under one setting at a time: a Godot argument, an `override.cfg` beside
  `OME.exe` (Godot reads it there; checked with verbose output), a port argument, or a .NET GC environment variable.
  After each run it walked the address space.

**Where 1.18 GB goes.** The traced run held 1,187 MB private. The table of owners is in
`docs/platform-portability.md`, "Memory use":
- the graphics driver's memory mapped into the process, about 510 MB;
- the managed heap, about 240 MB;
- Godot's heap, about 165 MB, and the process heap, about 170 MB;
- the rest, about 70 MB.

So C#'s own cost is small. Objects other than pixels and fonts weigh about 25 MB, and the GC's bookkeeping a few more.
The managed heap is large because the port keeps pixels there: the decoded images and the surfaces. In a player's run
it is larger again, because those pixels become garbage faster than the GC returns them (below).

**What the graphics memory is.**
- On any API, about 280 to 320 MB of write-combined memory is mapped into the process: Direct3D 12 293, OpenGL 281,
  Vulkan with the software renderer 319. That is the driver's and Godot's floor; the port does not control it.
- Vulkan with the GPU renderer maps about 130 MB more than Vulkan with the software renderer. That is 12 blocks of
  32 MB against 8. It follows the GPU renderer's textures.
- Most likely it is Godot's transfer workers' staging buffers. This is inferred from Godot 4.7's source and these
  figures, not shown by a change. **A change has since shown it is not** (§2.4): with no texture made with data, the
  blocks stayed at 12. What follows is the inference as it stood:
  - Godot's `RenderingDevice` uploads a texture created with data through a transfer worker.
    `GpuRetainedRenderer` creates its textures that way: `ImageTexture.CreateFromImage` (`godot/GpuRetainedRenderer.cs`).
  - Each worker keeps a staging buffer as large as the largest upload it made, rounded up to a power of two: 8 MB for a
    1600 x 900 surface. The buffer is freed only at exit.
  - The pool may have as many workers as the processor has threads (16 here): 16 times 8 MB is 128 MB.
  - No project setting caps the workers: `threading/worker_pool/max_threads=4` changed nothing, and neither did a
    smaller staging buffer (`rendering_device/staging_buffer/max_size_mb=32`), which is the per-frame upload path.
  - Updating an existing texture (`Texture.Update`) goes through the per-frame staging blocks, not a worker.
- Direct3D 12 does not show the extra blocks, which is part of why it holds about 320 MB less.

**The settings measured** are in `docs/platform-portability.md`, "Memory use": nine collected runs and five
runs without a forced collection, one run each.

**Why a player's run holds more.**
- The release allocated about 1.1 GB of managed memory over a player's 8 loads. Almost all of it is large arrays.
- A surface op copies the whole surface before it writes. A fill, a copy, a mosaic copy, a text run and a transition
  each clone the destination's pixels into a new `RgbaImage`: `(byte[])destination.Pixels.Clone()` in
  `engine/Ome.Engine/Natives/Graphics.Surfaces.cs`, `TextManager.Layout.cs` and `Graphics.Transitions.cs`.
  A 1600 x 900 surface is 5.8 MB, so a page that drew twenty times onto it would make about 115 MB of garbage.
- Arrays that large go to the large-object heap, which only a full collection frees. Every collection in these runs
  was a full one, started by that heap's budget.
- `ConserveMemory=9` makes the GC collect sooner. It halved the range and took 220 MB off Vulkan's peak and 400 MB off
  Direct3D 12's. It ran twice as many full collections; what that costs in pauses was not measured.
- A hard limit made it worse: the GC gave the room back more slowly.

**What is reasonably reducible, in the order it would pay:**

| # | What | Saves (here) | Effort | Evidence |
|---|---|---|---|---|
| 1 | Write into a surface in place, and copy it only when the renderer still holds the frame that showed it: once a frame at most, not once an op | Most of a player's excess: the peak by 200 to 400 MB | Medium: the frame snapshot and the renderer must never see a surface change under them | The allocation rate and the GC's counts; the saving is inferred |
| 2 | `System.GC.ConserveMemory=9` in the release | Peak −220 MB (Vulkan), −400 MB (Direct3D 12) | Small: one setting. Whether NativeAOT reads it from the build, not only from the environment, is to be checked | Measured, one run each. Pauses not measured |
| 3 | Create the GPU renderer's textures without data and fill them through an update, or keep a texture for each size, so no transfer worker's buffer grows | About 130 MB on Vulkan with 16 threads, less with fewer | Medium: `ImageTexture` has no form without data, so it means `RenderingDevice` textures (`Texture2DRD`) on Forward+ and Mobile, and the present path on Compatibility | Inferred from Godot's source and the software renderer's figure |
| 4 | Fonts: one `FontFile` for each file and face, shared by every chain; no managed copy of the bytes once Godot has them; the diagnostic font (`msgothic.ttc` for the status, locator and FPS overlays in `godot/Main.cs`) loaded when one is first shown | About 45 of the 75 MB of font bytes | Small to medium: text must draw the same, checked against the text gates | Measured in the heap walk |
| 5 | The decoded image cache's budget: 256 MiB, of which this route used 128 MB | Up to what a route fills, at the cost of decoding again | Small, but the right figure needs more routes | Not measured |
| 6 | The driver: Direct3D 12 holds about 320 MB less than Vulkan here. Mobile saves about 30 MB on Vulkan and nothing on Direct3D 12 | The player's choice (§12, question 6). OpenGL weighs what Direct3D 12 does but is not in the launcher's switch | None | Measured, NVIDIA only |

Together, 1 to 4 would take about 200 to 400 MB off a player's peak and about 175 MB off the steady figure on Vulkan.
§2.4 measured 1, 3 and 4 once built, and these estimates did not hold:
- 1 raised a player's peak unless `ConserveMemory=9` is set;
- 3 did not move the blocks;
- 4 saved about 21 MB on this route, which opens no dialog, and 37 MB more of Godot's heap once a dialog is open
  (himegari's 終了 dialog).

**What the port cannot reduce:**
- the driver's floor of mapped memory, about 280 to 320 MB on every API;
- Godot's own heap apart from the fonts, about 90 MB;
- the drivers' and system's share of the process heap, about 118 MB;
- an overlay's injected block (51 MB here), which a player without one does not have. Native's figures may include
  the same overlay; that was not checked.

### 2.4 The reductions built (2026-12-05)

The user approved reductions 1, 3 and 4 of §2.3 on 2026-12-04 ("Yes, build 1, 3, 4"). Reduction 2,
`ConserveMemory=9`, waits until its pause cost is measured. They were built on `feature/memory-check`, one commit
each, and labyrinth's route was measured before and after, on a release and the Debug run. The figures are in
`docs/platform-portability.md`, "Memory use".

**How it was measured.** A scratch runner, not committed, ran the soak runner twice from a fresh start for each build:
- collected: the setup, then 10 loads, each read after `memory collect`, the first 2 left out;
- a player's run: the setup, then 8 loads read without one.

After each run it walked the address space. The release after was put together as §2.2 says, into
`build/export/memory-check/windows-x64-after/`. The Debug run before ran from a worktree at `ccfa9415`. A player's run
varies from run to run, so it ran three times on each release.

**1, a surface copied at most once between hand-outs** (`d56d115b`). A write changes in place only pixels that a write
made and that nothing has been given since. Every frame, capture, transition, movie and load hands the image out,
and the next write copies it once. So no image a frame or capture holds ever changes, on either thread.
- Managed allocation per load fell from 162 to 110 MB.
- A player's peak rose. The GC ran a full collection half as often (2 or 3 in eight loads, against 6) and let its
  heap grow larger in between: up to 958 MB committed, and peaks of 1.81, 2.14 and 2.03 GB against 1.73, 1.80 and
  1.69. §2.3's estimate, a peak 200 to 400 MB lower, was wrong. Fewer allocations meant fewer collections, not a
  smaller heap.
- Collected, nothing grew, and the steady figure did not rise. A collected run's peak, reached before its first
  collection, rose: 1.55 against 1.47 GB on the release, 1.63 against 1.45 on the Debug run.
- With `DOTNET_GCConserveMemory=9` set, a player's run held what it held before: peak 1.44 GB against 1.48, with about
  a quarter fewer full collections (12 and 13 against 17). The change pays only beside that setting.

**3, textures made empty and filled by an update: dropped.** `GpuRetainedRenderer` was changed to make its textures
as `RenderingDevice` textures without data and fill them with `texture_update` (`Texture2DRD`; `ImageTexture` on
Compatibility).
- It drew without errors.
- On the Debug run, the 32 MB blocks stayed at 12.
- Write-combined memory rose from 451 MB in 14 allocations to 513 MB in 15, Godot's video memory from 201 to 221 MB,
  and private bytes from 1,194 to 1,257 MB.

So the blocks are not the transfer workers' buffers, as §2.3 had inferred, and the updates grew the frame's staging
blocks instead. The change was not kept. What the 32 MB blocks hold is still unknown; they follow the GPU renderer
and Vulkan.

**4, fonts held once** (`156b5de0`). `godot/SharedFontBytes.cs` holds a file's bytes once in Godot and gives them to
each `FontFile` as a Variant, which Godot shares; a `byte[]` set from C# is copied each time.
- In a scratch project, ten fonts on `YuGothR.ttc` took 0.5 MB that way, against 136.8 MB from a `byte[]`.
- The engine shell's dialogs and menus (`godot/Win32Dialog.cs`) now keep:
  - one portable `SystemFont` for each weight;
  - one `FontFile` for each face as it is drawn, so the caption and menu fonts share theirs;
  - one copy of each file;
  - none of the faces they try and do not take.
- The glyph rasterizer keeps no managed copy, and its chains share each file's bytes.
- The overlays' font is loaded the first time an overlay shows.
- On labyrinth's route, which opens no dialog, it saved about 21 MB, in two parts:
  - 8.4 MB of Godot's heap, the overlays' font (Godot's own counter, a Debug build);
  - 13 MB of the managed heap, the rasterizer's copy of `YuGothR.ttc`.
- Opening himegari's 終了 dialog added 39.4 MB to Godot's heap before and 10.8 MB after.
- Text drew the same, pixel for pixel: himegari's menu bar, 終了 dialog and locator overlay, and tenmei's Direct2D text
  at the camp. Each was captured before and after with `PrintWindow`, and the driver captured the camp's canvas.
- Not captured: the message box's font and the bold menu font (the window menu's Close), which go the same way.

### 2.5 `ConserveMemory=9` and stutter (2026-12-05)

The user asked for the setting's pauses to be measured before deciding on the surface change: more full collections
worried them, since a gen2 collection that compacts blocks the game. The figures are in `docs/platform-portability.md`,
"Memory use", "`ConserveMemory=9` and stutter".

**How it was measured.**
- `--perf-log` gained the columns it needed (`197edd6d`, `71b2f65b`):
  - every collection since the last row, on any thread, with its generation, kind and pause;
  - `turn_missed`, a frame turn the engine thread did not start within 4 ms.
- A scratch runner, not committed, ran the 2×2 as a player's runs: three per cell on a release built as §2.2 says,
  then three on the Debug run, the cells taken in turn. A run is one process: the soak's setup and 8 loads, then
  stage 902 of the labyrinth sweep's save, with 4 cycles of a turn end, a fight and a load. The route has page turns,
  the menus and the load screen, the LOGO and title movies, the field, and a battle's animation and movies.
- The window was on this machine's 100 Hz display, so a frame is due every 10 ms; at 60 Hz there is more slack.

**Two things the frame log taught.**
- **Godot smooths `delta_ms`.** With vsync on, `application/run/delta_smoothing` reported a 49 ms stall as 10.4 ms.
  The frame's time is the difference of `now_ms`, the real-time frame clock read at each frame's start.
- **A pause costs a frame only when it overlaps the game's own work.** A collection stops every managed thread, but
  Godot's main thread spends most of a frame in its own native code, and its managed work is 1 to 2 ms. A pause that
  ends before the next frame starts costs nothing. The engine thread is stopped too: if it is still stopped 4 ms into
  the next frame turn, the turn is missed and that frame shows nothing new. So the gen0 and gen1 collections, which
  block for up to 17 ms, rarely showed. Only a pause near or past a whole frame did.

**What a player would notice.**
- **Loads.** Every load freezes the picture for 0.5 to 0.8 s, in every cell. That is the port's largest hitch by far,
  and a collection inside one is not seen.
- **Without the setting, nearly nothing from the GC.** In twelve runs, three had one or two frames of 21 to 25 ms
  from a gen0 or gen1 collection: one repeated frame.
- **With it, a short hitch every few minutes.** Half of its compacting gen2 collections, of 6 to 48 ms, became a frame
  of 22 to 49 ms or a missed turn: in the field, in a battle's animation, on the load screen, on pages and in the
  LOGO movie. Without the surface change there were 12 such hitches in six runs of about 9 minutes, and with it 7.
- **The peak.** Without the setting, this route peaked at 2.4 to 3.4 GB in both variants, past the user's 2 GiB. The
  battle segment let the GC grow its heap to 1.0 to 1.5 GB. With it, every run held 2.0 GB.
- The longer route changes §2.4's reading of the surface change. On the soak alone it raised a player's peak. Here it
  did not (2.79 against 2.87 GB on average, the runs overlapping), and it halved the gen0 and gen1 collections. With
  the setting, it cut the compacting gen2s from 4.7 to 1.0 a run on the release.
- **One crash.** A release start with both died 6 s in, during the LOGO movie. It left no error report and no entry
  in Windows' log, and the next start overwrote its log. Its rerun and 24 other runs finished. The runner keeps each
  run's log since. §2.12 has the cause, which is neither the change nor the setting.

**Recommendation.**
- Keep the surface change: less garbage, half the ephemeral collections, and fewer compactions under any setting
  that compacts.
- Something must hold the peak, since without a setting this route passes 2 GiB in both variants.
- `ConserveMemory=9` holds it at 2.0 GB, but at the cost of one or two visible hitches in nine minutes. Try a
  compacting collection inside a load first (option 1 below), measured the same way. Take `ConserveMemory=9` if that
  does not hold the peak or the user accepts the hitches.

**What else could hold the peak with the surface change kept** (none built; the user decides):
1. **Collect where the game already stops.** A blocking, compacting full collection
   (`GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true)`, which also gives memory back) when a load, a scene jump or a battle's
   start or end has finished. It would sit inside a freeze of 0.5 s, where a pause of 30 to 50 ms is not seen. It bounds
   the heap from one such point to the next, not across a long stretch without one.
2. **`GCSettings.LatencyMode = SustainedLowLatency` between those points**, beside 1. The GC then avoids blocking
   gen2 collections during play, unless memory runs low, and the point's own collection compacts. Alone it would raise
   the peak.
3. **A cap on the managed heap** (`GCHeapHardLimit` or `GCHeapHardLimitPercent`), as a backstop. Live data here is
   about 220 to 460 MB and the heap grew to 1.5 GB, so a cap of about 1 GiB would bound it. Near the cap, the GC
   compacts with blocking collections too, and a cap set too low ends in an out-of-memory error.
4. **A lower `ConserveMemory` level** compacts only at more fragmentation: fewer hitches and a looser hold. Not
   measured.
5. **Less garbage.** A load allocates 110 MB, mostly large arrays. Pooling the largest (the surfaces' copies, the
   load's buffers) would fragment the large object heap less. This is the root cause and the most work.

### 2.6 The collection at a load (2026-12-05)

The user approved §2.5's recommendation the same day, relayed by the session "Pre-1.0 backlog review": keep the
surface change, and build a compacting collection inside a load's freeze to hold the peak, measured the same way
against the surface change alone and against `ConserveMemory=9`. If it did not hold the peak, the next step was to be
named and not built. The figures are in `docs/platform-portability.md`, "Memory use", "The collection at a load".

**What was built** (`70563738`, `665472e9`).
- **Where a load ends.** A load is the engine thread running the interpreter for a long stretch without reaching a
  wait: a save's restore and the restored scene's images, the field's rebuild. The waits all go through
  `InputAndWaits.Blocking.cs`, so each wait first asks `Hosting/LoadCollection.cs` whether the stretch since the
  engine thread last left a wait was 150 ms or more. If it was, the collection runs there, before the wait's frame
  turn presents what the load drew. That needs no game's names: the engine stays game-agnostic.
- **Once a load.** A load that waits partway, a presentation between its parts, collects once: another stretch
  collects only 5 s after the last collection ended.
- **The mode.** `GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true)`. A
  scratch program (4,000 arrays of 200 KB, every other one kept, beside small objects) showed that only Aggressive
  both compacts the large-object heap and gives the freed memory back:
  - a forced compacting collection left 383 MB of holes in the large-object heap, and 934 MB committed;
  - forced with `GCLargeObjectHeapCompactionMode.CompactOnce` compacted it but kept 1,271 MB committed;
  - Aggressive left no holes and 427 MB committed, in 212 ms for 385 MB of large arrays moved.
- **Who runs it.** The Godot front end turns it on, unless `--no-load-collection` or `--selftest`; headless runs and
  the tests leave it out. `--perf-log`'s last column, `load_collection`, names each one (`docs/tools-reference.md`).

**How it was measured.** As §2.5: the same route, a player's run of the soak and four battles, three runs a cell,
on a release first (the r1on release's executable and pack with the branch's `OME.dll`, in
`build/export/memory-check/windows-x64-loadgc/`), then on the Debug run. One build: the collection on, then
`--no-load-collection` for the surface change alone, and that with `ConserveMemory=9`. A fourth cell, both, was added
once the first run showed the battle peak (no build: an environment variable).

**Which loads it caught.** About 15 a run:
- each save load: 8 in the soak, at the restored page (SN0000) after CALLBACK_LOAD, and 5 in the battle segment, in
  FIELD;
- the first save of each run, whose stretch of 484 ms wrote the save while the save screen stood still;
- the start, at LOGO's first frames (the stretch from the engine's start).

It did not catch a battle's start (75 ms on screen) or its end: the field's rebuild after a battle froze the picture
for 230 to 270 ms, but in stretches under 150 ms with waits between them.

**What it costs.** 19 to 89 ms on the engine thread, median 28; 19 to 35 ms beside `ConserveMemory=9`, whose heap is
smaller. It lengthened a load's freeze by a few milliseconds at most. A soak load froze for 565 ± 4 ms with it and
560 ± 4 ms without on the release (means of 22 and 23 loads), 559 against 558 ms beside `ConserveMemory=9`, and 618 ±
3 against 610 ± 2 ms on the Debug run: 1 to 8 ms, about 1 %. A field load's median was 471 against 493 ms. So most of
the collection overlaps the load's own work on the main thread. Outside a freeze it made a frame twice a run, both
where nothing moves: the start's at LOGO's first frames (36 to 39 ms), and the first save's (30 to 43 ms) on the still
save screen. During play it made none.

**The peak: held in the soak, not in the battles.**
- **The soak** peaked at 1.41 to 1.54 GB, against 1.73 to 2.17 GB with the surface change alone and 1.45 to 1.49 GB
  with `ConserveMemory=9`. Each load gave the heap back to its live 259 MB.
- **The battle segment** peaked at 2,369 MB in all three runs, in the first battle cycle: below the surface change
  alone (2,446 to 2,778 MB) but past 2 GiB, where `ConserveMemory=9` held 1,929 to 2,008 MB. Between two of its loads
  (a turn end, a fight, the field's rebuild, the field menu and the save screen, about 45 s) the runtime ran no gen2
  collection, only three or four gen0 and gen1. The battle's large arrays piled up: the heap went from 347 MB after
  one load's collection to 978 MB before the next (905 MB in the later cycles), and each collection brought it back
  to 414 MB.
- **Both together** held the lowest: 1,922 to 1,954 MB, the soak 1.39 to 1.41 GB. But `ConserveMemory=9` still
  compacts 3.3 times a run, mostly in the battles: 7 frames of 22 to 29 ms in three runs, six in BTL and one on a
  page, against 3 of 26 to 39 ms in BTL with the setting alone. The loads' collections do not spare it those.

**The Debug run agreed on the memory.** Three runs a cell again: the collection at a load peaked at 2,337 to 2,387
MB, the surface change alone at 2,441 to 3,264 MB, `ConserveMemory=9` at 2,008 to 2,029 MB and both at 1,940 to 1,946
MB. The collections took 26 ms at the median and 73 at most, about 15 a run. Their frames outside a load were again
the start's and the first save's (29 to 50 ms), and once the title's (26 ms), whose load ran 166 ms on the Debug run. One
difference: beside the collection, `ConserveMemory=9` ran none of its own blocking, compacting collections on the
Debug run (2.3 a run without the collection), so both together made no frame in the battles there. The release, the
build a player runs, did: 3.3 a run. Why the two builds differ was not looked into.

**What a player would notice.**
- **The collection at a load:** nothing during play. Loads freeze 1 to 8 ms longer, which nothing shows. A frame of
  25 to 50 ms on the still save screen of a run's first save, and one at LOGO's first frames, where nothing moves.
- **With `ConserveMemory=9` too:** the same, and on the release one to three frames of 22 to 29 ms in each battle
  segment.

**Next, not built** (the user decides):
1. **A lower `ConserveMemory` level beside the collection** (§2.5's option 4). No build: an environment variable,
   measured like this. The loads' collections reset the fragmentation the setting reacts to, so a level that
   compacts later may hold the battles with fewer compactions in them. Measure 5 and 7.
2. **A background gen2 between loads** (not in §2.5). At a wait, when the heap has grown by about 200 MB since the
   last collection, ask for a background collection (`GC.Collect(2, GCCollectionMode.Forced, blocking: false)`). It
   frees the battle's dead arrays for reuse without compacting. The runtime's own background gen2s stopped the game
   for under 10 ms at a time, both their pauses together, and made no hitch in any run of §2.5 or this one. A small build in `LoadCollection.cs`.
3. **Fewer large arrays** (§2.5's option 5): the battle cycle allocates about 600 MB of them that die before the next
   load. Pooling them is the root cause, and the most work.
4. Catching the battle's end, by counting a load's stretches together, would split the battle cycle in two, but
   bound nothing inside the fight.

Recommended: 1 first, since it costs only runs; then 2 if 1 still hitches in the battles or does not hold them.
Until one of them holds, the collection at a load with `ConserveMemory=9` is the configuration that keeps the bound,
with a margin of about 100 MB.

### 2.7 The battle attribution (2026-12-05)

The user asked who allocates the battle cycle's managed memory and what the battle state's extra memory is, before
anything is pooled. Nothing was built, and no source changed. The route is §2.5's: the soak, then the battle cycles.
The figures are in `docs/platform-portability.md`, "Memory use".

**How the managed side was read.** The Debug run (CoreCLR) at `d27b3a73`, the collection at a load on, with
`dotnet-trace` attached for the whole route (`Microsoft-Windows-DotNETRuntime:0x1:5`: the GC's allocation ticks,
with stacks).
- The runtime raises a tick about every 100 KB allocated, for small and for large objects apart. An array of 100 KB
  or more gets a tick of its own, so the large arrays are counted, not sampled.
- A scratch C# program on the TraceEvent library that ships inside the `dotnet-trace` tool wrote the ticks and their
  stacks out; scripts ranked them by the first frame of the port's own code, per cycle.
- The trace's bytes matched the `memory` step's `total_allocated` within 1%: 633, 635 and 631 MB against 628 for
  battle cycles 2 to 4. One run: the allocations repeat from cycle to cycle, so this is not a spread.
- The release runs the same C#, so the same call sites allocate the same arrays there.

**Who allocates a battle cycle's 628 MB.** The trace counted 633 MB: 469 MB in 650 large arrays (85,000 bytes and
over) and 164 MB in small objects. The mean of cycles 2 to 4, in MiB as everywhere here:

| Owner | MB a cycle | Share | Large or small |
|---|---|---|---|
| Movie video frames: a new `byte[width*height*4]` per decoded frame (`FfmpegMovieSession.TryDecodeNextVideoFrame`, the decode thread) | 236 | 37% | large: 558 arrays of three sizes |
| A BGM file read whole at each start of a track (`ResourceAudioAssets.Read` under `Audio.StartBgm`) | 169 | 27% | large: 52.3 MB three times, 12.2 MB once |
| Live2D meshes lowered and uploaded each frame (`GfxState.LowerLive2DCubism3Meshes`, `GpuRetainedRenderer.BuildMesh`) | 82 | 13% | small |
| The save's load | 32 | 5% | large 27 |
| Surfaces created or blanked (`Graphics.CreateSurfacePixels`, `BlankSurfacePixels`) | 26 | 4% | large 19 |
| Movie audio chunks | 18 | 3% | small |
| `--perf-log`'s own strings (the measurement) | 17 | 3% | small |
| Surfaces copied after a hand-out (`Graphics.CopyOf`, §2.4's reduction 1) | 7 | 1% | large |
| Everything else (the VM, the frame snapshot, other audio and asset reads, text) | 46 | 7% | mostly small |

- **The movies.** A fight plays MVE002 (256 × 256, looping about 12 s: 360 frames), MVB021 (640 × 360, five plays:
  110 frames) and MVB107 and MVB204 (384 × 384: 88 frames), at about 30 frames a second. 360 × 0.25 MB, 110 × 0.88 MB
  and 88 × 0.56 MB come to 236 MB, the trace's figure. The decoder keeps one frame at a time, so each array is
  garbage within a few frames.
- **The BGM.** Each start of a track reads its file into one array; nothing keeps it for the next start. The field's
  track is 52.3 MB and a cycle starts it three times: once when the fight ends, and twice at the load
  (`StartOrRelease`, then `Audio.RestoreSaved`). A soak load reads a 28.4 MB track twice, half of its 117 MB.
- **Pixels are 263 MB of the 469 MB of large arrays,** nearly all of it movie frames. The other 206 MB is file
  bytes: the BGM, the save, other audio. The copy after a hand-out is 7 MB, and transition captures did not show.
- **Nothing in the list accumulates.** The heap is 406 MB after every load's collection (414 on the release).
- The first battle cycle adds image decodes (68 MB, then cached) and the script memory's dictionaries growing
  (27 MB). The soak's setup allocates 1.4 GB in 45 s: LOGO's and the opening's frames 909 MB, and 200 MB of
  `LinkedListNode<int>` in `LzssEncoder.AddPositions` at the first save.

**How the rest was read.** The release (`windows-x64-loadgc`, Vulkan), started as a player's, with three stops in one
run: the ADV page at the soak's end, the field at a battle cycle's end, and 6 s into the next fight. At each stop
the heaps were walked from inside (`HeapWalk`, Frida attached for the walk only) and the address space from outside
(`VirtualQueryEx`), and every private allocation given to an owner by what it is. A second run sampled the address
space every 0.25 s.
- §2.3's allocation tracer (every `NtAllocateVirtualMemory` hooked, with its stack) failed twice on this build: its
  dump hung the process, and a second start died. So these owners are named by protection, heap and size, not by
  the allocating stack.
- The release's Godot does not count its static memory (the monitor reads 0); Godot's heap is the heap walk's.

**What the battle state's extra memory is.** Private commit less the GC's: 933 MB at the ADV page, 1,226 MB at the
cycle's end, 293 MB more.
- **256 MB of it is eight more 32 MB blocks of graphics memory mapped write-combined:** 14 allocations (450 MB) at
  the ADV page, 22 (707 MB) in the battle state. They are the driver's memory, the kind §2.3 found.
  - All eight appear at once, 1.2 s after BTL starts in the first fight. None before it, none in later fights, and
    they stay through every load.
  - Godot's texture memory rose by 75 MB over the same stretch (57 more textures), so most of the 256 MB is not
    textures the port holds.
  - One step of 256 MB, after one of 128 MB at the title, fits Godot's Vulkan memory allocator giving a pool its
    next block, whose size doubles up to 256 MB. That is inferred from the sizes; Godot's source was not read for
    it. If so, the fight's first second needed more mapped memory than the pool had free, by any amount.
- **Godot's heap is 31 MB more,** 35 MB of it free space the heap kept: in use it rose by 11 MB.
- The process heap and everything else rose by 5 MB.
- **During a fight this memory does not rise.** What rises is the GC's heap: 349 MB in the field, about 850 MB at
  the fight's end.

**The BGM is in Godot's heap too.** Each start hands the file to Godot, which keeps it as 16-bit PCM in one block:
34.9 MB for the field's 52.3 MB track (two thirds, so the file is 24-bit), 19.0 MB for the ADV page's 28.4 MB track.
- A stream the next start replaces is freed only when its C# wrapper is finalized. The heap walk found two blocks
  of the field's track at the cycle's end and three of the page's at the ADV page: one playing, the rest dead.
- It explains a reading of §2.6's Debug runs. Without the collection at a load, Godot's static memory rose about
  43 MB a soak load (126, 169, 213 MB, then 147 MB once a collection ran): two starts a load leave two 19.0 MB
  blocks, 38 MB, until a collection runs their finalizers. The blocks are measured; that they are that rise is
  inferred.
- Twice a cycle, when the field's track starts (the fight's end, the load), the heaps rise by 85 to 125 MB for a
  moment: the file's copy on its way into Godot and the new block beside the old one.

**What the peak is made of.** The sampler's highest, 2,167 MB at the fight's end: the GC 848, write-combined 704,
the heaps and the rest 616. The process's own peak, 2,367 MB, falls at the load, which is shorter than the sampling
interval: there the heap passes 900 MB before its collection (§2.6).

**Native on the same route** (one run under the driver, the same steps and the sweep's save):
- 229 to 242 MB at the ADV page, 194 MB in the field, and 204 to 211 MB at a battle cycle's end. Its peak was 322 MB
  in the soak and 353 MB over the route.
- So the release is 8.0 to 8.4 times native at a cycle's end (1,682 to 1,704 MB) and 6.7 times at the peak. At the
  ADV page it is 5.1 to 5.4 times. The user's bound is well under ten times (§12); eight is under it, not well
  under. The peak is past the bound's 2 GiB, as §2.6 found.
- Native's battle state is lighter than its ADV page. The port's is 440 MB heavier.
- Native grew 2.4 MB and 48 handles a battle cycle over four cycles. Too few to say whether it goes on.

**What it points at, not built** (the user decides). Each is a way to make less garbage or hold less, the smallest
change first:
1. **The BGM.** Keep a track's bytes and its Godot stream for its next start (the last two tracks cover a battle
   cycle), so that a start of a track already held reads and converts nothing, and free a replaced stream at once
   instead of at its finalizer. That is up to 169 MB a battle cycle and 57 MB a soak load of large arrays, the 85
   to 125 MB the heaps jump at each start, and the dead blocks in Godot's heap. Small, in the audio native and the
   front end's audio device.
2. **The movie frames.** Three sizes cover a fight's 558 frames and one frame is live at a time, so a few buffers
   per size would take 236 MB a cycle. A buffer may be reused only once no frame still shows it.
3. **The Live2D vertex arrays** (82 MB a cycle, small objects): they cost gen0 collections, not the peak.
4. **The 256 MB block.** Find what the fight's first second uploads, in Godot's source and with a count of the
   blocks, before changing anything: it may be one large upload, or many in one frame.

With 1 and 2 a battle cycle would allocate about 220 MB instead of 628, under a third of it large arrays. §2.6's
options (a lower `ConserveMemory` level, a background collection between loads) act on the same garbage after it is
made; these act before. §2.8 has since named point 4's block: the allocator's next step as the textures' total
grows, not one upload.

### 2.8 Godot's baseline per driver, and the front end (2026-12-05)

The user asked whether the memory outside the managed heap is reasonable, and whether another front end is worth
exploring. A bounded study answered by measurement; no other front end was prototyped. The figures are in
`docs/platform-portability.md`, "Memory use", "Godot's baseline per driver".

**How it was measured.** A scratch Godot project in GDScript, outside the repository and not committed (the session
group's shared notes folder, `memprobe/frontend/`, with its `RESULT.md` and runs), on the Godot 4.7 mono binary the
Debug run uses, in a 1600 x 900 window. Each run lasted a few seconds and was read from outside: private bytes, the
working set and a walk of the address space. Its scenes: empty; full-screen RGBA textures made from data and shown as
sprites; a sub-viewport; a label in `YuGothR.ttc`; and those together. Each ran on Vulkan (Forward+ and Mobile),
Direct3D 12 and OpenGL. The port, the driver and native AGE were not run. It is one machine and one NVIDIA card, and
the editor binary, not an export template.

**What it showed.**
- **Most of the port's memory outside the GC is Godot on Vulkan.** An empty Godot window on Vulkan Forward+ holds
  612 MiB, two thirds of the port's 933 MB at the ADV page (§2.7); on Direct3D 12 it holds 351 and on OpenGL 310. A
  scene of 22 textures, a sub-viewport and the font, with none of the port's code, holds 868.
- **Vulkan charges texture memory in steps:** 96, 224, 480 and 736 MiB over the empty scene, as the textures' total
  passes about 12, 32 and 70 full-screen textures. Only the total decides the step, and freeing everything gives
  back only the last one. Direct3D 12 and OpenGL charge about 1 MiB for a MiB of pixels.
- **The steps are the 32 MB blocks** §2.3 and §2.4 could not name. They follow the textures' total on Vulkan, which
  is why they followed the GPU renderer, and why §2.4's texture change could not move them.
- **They are §2.7's 256 MB at the first fight.** The study and §2.7's walk ran apart. The study gave 22
  write-combined allocations for a fight's textures, and the walk found 707 MB in 22. Godot's video memory goes from
  224 MiB in the field to 283 after a fight, and the step lies between 227 and 239.
  - The cause is inferred from general knowledge of the Vulkan Memory Allocator library, not read in Godot's
    source: its blocks grow 32, 64, 128 and then 256 MiB, and each is committed whole.
- **No project setting lowers it.** Eleven were tried on the empty scene; a scan of the binary found no setting for
  the allocator's block size.
- **The lever inside Godot on Vulkan is the textures' total.** The GPU renderer's texture cache and its mask cache
  had 256 MiB each then (`godot/GpuRetainedRenderer.cs`, `TextureBudgetBytes`). A fight held 213 MB in the first. A
  budget of about 160 to 170 MiB for both together would keep a fight on the 224 MiB step, 256 MiB lower. With both
  caches full the step is 736. Not measured on the port: what a fight's frames need at once, and what uploading
  again costs.
- **Forward+ and Vulkan were never chosen:** they are Godot's defaults, and only that pair has been compared pixel
  for pixel (`platform-portability.md`, the same block).

**Another front end.** The seam holds: only `godot/` references Godot, 11,147 lines of C#. Under it stay the device
contracts (807 lines), `Ome.Engine.Frontend` (5,027), `Ome.Engine` (54,772) and `Ome.Engine.Vm` (11,038).
- A swap would also rebuild what Godot does behind `godot/`: the 2D renderer and its shaders, text shaping and
  glyphs, audio decoding and mixing, the menu bar, the dialogs and the options panel, and the packaging.
- A thin front end of our own (SDL3 with a small renderer, FNA, MonoGame) would have a floor of about 50 to 150 MiB
  by general knowledge, not measured here: 150 to 250 MiB under Godot on Direct3D 12 or OpenGL, and nothing off the
  managed heap.
- So it is not worth pursuing now. Godot's floor on its cheapest drivers, about 300 MiB, is the figure that would
  reopen it.

**Next, not built:** measure a budget for the two GPU caches under the Vulkan step, on the port. §2.11 did.

### 2.9 The pixel array pool (2026-12-05)

The user asked for the pixel buffers to stop being allocated only to be collected later (2026-12-05, after §2.6's
third option). §2.7 then ranked their owners on the battle route: movie frames 236 MB a cycle, surfaces created or
blanked 26 MB (19 MB of it large arrays), the copy a write makes after a hand-out 7 MB. All three are pooled now, on
`feature/pixel-buffers` (from this branch; not merged). The figures are in
`docs/platform-portability.md`, "Memory use", "The pixel array pool".

**What was built.**
- **Identity first** (`e10a96fd`). The two renderers told a changed surface by its pixel array. They now tell it by
  the `RgbaImage` object, held weakly (`FrameImageSource`): an image never changes once a frame has it, and only
  arrays are used again, each under a new image.
- **The pool** (`PixelArrayPool`, `68f00bc5`). Engine-owned, not `ArrayPool<byte>.Shared`: a rent gets an array of
  exactly the length it asks for, the one given back last, or a new one. Lengths under 85,000 bytes are ordinary
  allocations. It holds at most 72 MiB, and the arrays given back longest ago go first. It counts rents, hits,
  returns and drops, which the `memory` step reports (`engine.pixel_arrays`). In a Debug build a returned array is
  filled with `0xcd` and a rent throws if that fill was written over; a second return throws in every build.
- **The rule for giving one back** (`OwnedPixels`). An image is owned while only its one holder in the engine (a
  surface's slot, a movie playback's newest frame) and the frame descriptions it was lowered into can reach it. No
  array goes back inside an op: one let go waits for the next lowering, and one a description holds waits for the
  lowering after next. Anything else that is given the image keeps it for good, and its array is the collector's
  as before: a transition, a caller of the graphics native's public members, a resolver called outside a lowering.
  A missed return only loses the reuse; images are held weakly, so one dropped without a word is the collector's.
- **Why the lowering after next is safe.** `Graphics.LowerFrame` alternates two descriptions. The engine thread
  lowers only inside a frame turn and only when the front end has taken the last frame (`InputAndWaits.Turns.cs`).
  The front end takes a frame at the end of its turn and draws it at once, on its own thread, and both renderers
  copy the pixels they keep inside that draw. So lowering k + 2 can begin only after the front end took frame k + 1,
  and from then on it never reads frame k. Read from the code, and held by tests on the engine side; the renderers'
  side is covered by the runtime gates, where a read of a returned array would show the fill in a Debug build's
  picture.
- **The owners.**
  - Surfaces (`68f00bc5`): a created or blanked surface, the copy a write makes once a frame was handed the image, a
    render target's publication, the text natives' blank surfaces. A replaced or released image is let go in one
    place (`SetSurfaceImage`). The writable-in-place rule of §2.4 is unchanged.
  - Movie frames (`f422e392`): a decoder says whether a taken frame is the taker's alone
    (`IMovieDecoder.HandsOverFrames`). The FFmpeg decoder does, and rents each frame's array; the decode writes
    every row, so the array is not cleared. The playback's newest frame is let go when a newer one replaces it. A
    frame the decoder showed and no one took goes back from the decode thread.
  - A mask movie's frame goes back as soon as its green channel is read, and its capture is the surface's own
    (`d4da0dd3`). The Cubism 3 lowering's coverage image lives for one frame.
- **The collection at a load empties the pool first,** so it still gives the memory back. The pool fills again from
  the images let go after.

**What is not pooled, and why.**
- Decoded images (AGF, PNG, BMP, DDS): the decoded-image cache holds them under its own budget and hands them to
  frames, captures and other caches with no single holder to say when the last reader is done. They are decoded
  once on this route.
- A model's image (`MeshRasterizer`), a Direct2D drawing's image, the reference renderer's colour-keyed copies, a
  thumbnail's capture: none showed in §2.7's ranking, and their sizes vary with what is drawn.
- A transition's image and anything a caller of the graphics native was given: kept by design, above.
- File bytes are not pixels: a BGM file read whole at each start (169 MB a battle cycle) and the save (32 MB) are
  now most of a cycle's large arrays. §2.7's first point stands.

**How it was measured.** As §2.6: the same route, a player's run of the soak and four battle cycles, three runs a
cell, the cells taken in turn, on the release: `d27b3a73`'s package (`windows-x64-loadgc`) against a copy of it with
this branch's `OME.dll` (`tools/publish_engine.py --runtime win-x64`). The Debug run's cells were not run: it agreed
with the release on memory in every earlier measurement. The runs and the scripts are scratch files, not committed.
Three short compiles by another agent, about 8 s each, overlapped the runs: late in the first run without the pool,
and in the first seconds of the pool's second run and of the third run without. They do not touch the memory
figures; the one hitch that falls in such a window is marked below.

**What it changed.**
- **A battle cycle allocates 378 MB, against 627** (cycles 2 to 4; the first 510 against 758), and a soak load 98
  against 115. Over the run 4,264 MB against 6,317. Most of the rest of that difference is the start's two movies,
  by §2.7's count of their frames, not measured apart here.
- **The heap before a battle load's collection is 667 to 734 MB, against 905 to 979.** It still grows by about 245
  MB between two of a battle's loads, from 424 MB.
- **The route's peak is 2,137 to 2,154 MB, against 2,377 to 2,381,** in the first battle cycle as before. It is
  still past 2 GiB. The soak's peak did not move (1.41 to 1.50 GB against 1.42 to 1.56): the loads' collections
  already held it.
- **Fewer collections.** 4.3 gen2 collections in the background a run against 13.3, and 36 of every generation
  against 44. The gen0 and gen1 collections did not change: 18 a run in both.
- **A load's collection is shorter in the battles:** 36 to 43 ms against 48 to 55, the first 59 to 64 against 76 to
  79. Over all loads 24 ms at the median against 25.
- **Frame times and the loads' freezes did not move:** 10 ms at the median and 14 at the 99th percentile in both,
  45 frames over 20 ms a run in both, a soak load 571 ms against 576, a field load 486 against 490.
- **The pool itself:** 2,946 rents a run, of which 2,776 got an array given back. A battle cycle rents about 595
  and 570 of them hit. It held 12 MB at the run's end.

**What it costs.**
- **13 to 20 MB more at a battle cycle's end** (1,707 to 1,710 MB against 1,687 to 1,697), and 3 to 11 MB more
  heap after a load's collection. The pool's 12 MB is part of it. The likely rest, not checked: the arrays a load
  let go wait for the next lowering when the collection runs, so emptying the pool does not reach them.
- **Hitches outside a load: 9 in three runs against 3.** None is the pool's own collection, and two of the three
  kinds are in both cells:
  - the first save's collection in every run of both (frames of 30 to 40 ms on the still save screen, §2.6);
  - the start's collection at LOGO's first frames ran in all three runs with the pool (frames of 38 to 47 ms) and
    in none without. Its stretch read 159, 183 and 161 ms against the 150 ms it must pass. The 183 is the run whose
    start a compile overlapped, so that hitch may be the compile's; the third run without the pool had a compile
    there too and no collection. The pool's runs reached LOGO's first frame at 199 to 224 ms, the others at 177 to
    191. §2.6's runs of the same "before" build had this collection. Whether the pool or the separately published
    `OME.dll` makes the start slower was not looked into.
  - three frames of 21 to 22 ms in the field, at a gen1 collection of 12 ms that runs once a battle cycle in both
    cells (11.3 to 12.6 ms before, 11.8 to 13.5 with the pool, nine a cell). Before, none of its frames passed
    20 ms.

**How the picture was checked.** The engine tests run with a checked pool. Himegari's and labyrinth's runtime
gates pass (`validate.py --level full`), Himegari's GPU renderer against the reference renderer among them;
labyrinth has no such scenario. So labyrinth's Debug run was shot at 16 points of the route's start and one battle
cycle, before and after, and the same build a second time. The title is identical in all three. Every other shot
differs between the two runs of one build as much as it does before and after, in the same places: a page's
panning background, the save's thumbnail and time, the map's markers, the units after a fight. No shot shows the
fill, and no run logged an error.

**Next, not built.**
1. Measure again with the BGM fix beside it (`c99391a7`, built on this branch since and in none of these runs). If
   the 169 MB a cycle goes, the pile before a battle's load would be about 75 MB and the peak near 1.98 GB. That is
   inferred from the attribution, and the peak fell by as much as the heap did here; it has to be measured.
2. Forget the waiting arrays no description holds when a load's collection runs, so it starts from what is live:
   about 10 MB.
3. Pool a model's image or a Direct2D drawing's only if a route shows them.

**Pixels in native memory?** Not as a next step. With the pool, the pixel arrays that become garbage on this route
are a few MB a cycle; what is left on the heap is live: the decoded images (128 MB) and the surfaces (about 78 MB).
Native memory would take those off the GC's heap and make a load's collection shorter, but it would not lower the
process's memory. `RgbaImage.Pixels` is a `byte[]` at several hundred sites, Godot's `Image` takes a managed array
(so an upload would copy), and a read after a free would be memory corruption where it is now a wrong picture
that a Debug build shows. Inferred from the figures above; nothing was measured for it.

### 2.10 The BGM fix measured (2026-12-05)

§2.7 found that a start of a BGM track read its file whole and had it converted, every time: 169 MB of a battle
cycle's allocations, 57 MB of a soak load's, and a block of PCM in Godot's heap a start, freed only at a finalizer.
The user approved the fix on 2026-12-05. It is `c99391a7` on `feature/memory-check`, and it was measured on
`feature/pixel-buffers`, which is the pool of §2.9 on top of it. The figures are in `docs/platform-portability.md`,
"Memory use", "The BGM fix".

**What was built.**
- **The audio device keeps a track's decoded sound** (`c99391a7`). The audio native finds a track's file at every
  start and reads it only when the device does not keep the sound made of that file as it is now
  (`docs/asset-resolution-re.md`, "A BGM file is found at every start and read only when needed"). The device keeps
  two sounds: channel 11's and the track's before it (`Audio.KeptBgmSounds`). The native keeps no file bytes, and
  the Godot device disposes a stream as soon as no channel holds it and it is not kept.
- **What the device is told did not change:** a load and a play at every start, as before. A start of the playing
  track by an op that keeps it (op `0xbf`) still starts nothing.
- **Counts** (`57388504`). The `memory` step reports `engine.bgm_sounds`: the starts, the starts that read the
  file, the files read before, the sounds forgotten and kept, and what the device keeps. A release's Godot reports
  no static memory, so nothing showed the fix there before.

**How it was measured.** As §2.9: the same route and runner, three player's runs on the release, of a copy of the
pool's package with `OME.dll` published from `57388504`. The pool alone was run once more between them, to see
whether the machine had drifted since its three runs: it had not (the portability document has the figures), so
those runs stand as the baseline. Four more runs stopped three times, as §2.7's did, and walked the heaps at
each stop: three of the fix's package and one of the pool's. Nothing else compiled or ran meanwhile. The Debug
run was not measured. The runs and the scripts are scratch files, not committed.

**What it changed.**
- **The allocations fell by what §2.7 attributed to the BGM.** A battle cycle allocates 210 MB against 378 (169
  predicted, 168 measured), a soak load 41 against 98 (57 and 57). A battle cycle starts a track four times and a
  soak load twice, as before; none of those starts reads a file now. The whole run reads four files, each once.
- **The route peaks at 1,800 to 1,843 MB, against 2,137 to 2,154.** That is under 2 GiB, by about 200 MB, without
  `ConserveMemory=9`. §2.9 guessed a peak near 1.98 GB from the 169 MB alone; it fell by twice that, for two more
  reasons, both read from the figures and the code and not measured apart:
  - the audio native kept the playing track's file bytes, and at a load a second copy was on its way to the
    device. The heap after a battle load's collection is 319 MB against 424, and after most soak loads' 206 to
    208 against 263: twice the field's 52.3 MB file and twice the page's 28.4 MB;
  - Godot's side of a start, the copy it converts and the PCM block that waited for a finalizer, is the "100 MB
    or so" §2.7 put on the peak.
  The peak is still reached in the first battle cycle. Where in it was not sampled this time.
- **A battle cycle's end holds 1,573 to 1,578 MB, against 1,707 to 1,710,** and the soak's end 1,162 to 1,175
  against 1,228 to 1,249. Against native that is about 7.5 times at a battle cycle's end, where it was 8.0 to 8.4,
  and 5.1 to 5.2 times at the peak, where it was 6.7.
- **Godot's heap has one block a kept sound and no dead one.** At the ADV page it held two or three blocks of the
  page's track and holds one now, beside the 6.7 MB of the track before it. At a battle cycle's end it held two
  of the field's and holds one, beside the fight's 12.2 MB.
- **The loads' long frames are shorter.** The front end converted the file on its own thread at each start, in
  one long frame at the load's end. Counting the frames over 50 ms, a soak load freezes for 291 ms against 571,
  and a battle cycle's load for nothing after the first cycle, against 485 ms. The engine thread's own work at
  that load still holds the save screen, 436 ms at the median against 480. The field froze for about 240 ms
  after every fight and a fight's start for 52 to 81 ms; neither does now, and five freezes of 59 to 100 ms and
  five of 58 to 142 ms are left there in three runs, where the pool's runs had three and one beside the fights'.
  A load's collection is shorter too: 21 ms at a battle cycle's load against 39, 11 against 19 at a soak load.

**What it costs.**
- **A fight holds the field's track,** 34.9 MB of PCM that was freed during a fight before: against the pool
  alone the heaps in use were 31 MB higher at the stop in the fight, and 18 and 24 MB lower at the other two
  stops.
- **A load's collection now shows as a frame of its own.** By §2.5's rule the hitches a collection made outside a
  load are 36 in three runs against 9, and 28 of them are the collection at a load. The rule knows a load by a
  frame over 100 ms next to the collection, and that frame was the BGM's conversion. A player now sees a frame of
  14 to 38 ms a few milliseconds after a soak load's shorter freeze, and a frame of 22 to 31 ms where a battle
  cycle's load froze for 485 ms (52 to 78 ms in the first cycle, whose collection takes 45 to 74 ms). The other
  eight are the pool's kinds and one frame of 25 ms at a gen1 collection in a fight. The scratch rule was left as
  it is, so that the cells compare; it should tell a load's collection by the `load_collection` column. §2.11
  did that and counted every cell again: 3 hitches against the pool's 3, so the fix added none.

**The bound of two.** On this route two tracks take turns: the page's and the one that played before it, then
the field's and the fight's. No start missed a kept sound in three runs: no file was read twice, and two sounds
were forgotten a run, each replaced for good by the next pair. A route where three tracks take turns would read
the third at every change, which is what every start cost before the fix. That was not run.

**What is not verified.**
- **Nothing was listened to.** The engine tests hold what the device is told, and the route makes the starts it
  made before. Whether a track restarts, loops and fades as it did is for a listener; the backlog item names where.
- **One route of one game, on Vulkan, on this machine.** Its tracks are PCM waves, of 16 bits and, by §2.7's
  reading of the sizes, 24. Not measured: a game with Ogg tracks, whose kept sounds cost two files' bytes; AGE
  4.72's xWMA tracks, which are decoded whole, so two kept tracks are two whole decodes; a language switch on a
  release; the Debug run.
- **A file rewritten at the same size and time is not told apart** from the one a kept sound was made of. Read from
  the code.
- **One exit with an access violation is not explained.** The first heap walk run of the fix's package, stopped in
  the middle of a fight, exited with `0xC0000005` after its log's clean shutdown line; Windows logged no crash
  report for it. Frida had attached three times for the walks. It did not happen again: the fix's package was
  stopped at the same place four more times, twice with the walks and twice with no Frida at all, and the pool's
  package once each way, and all six exited 0, as did the four measured runs. §2.7's same run of the release
  before both changes exited 0 too. §2.12 saw two more such exits in 739 plain starts, with no Frida.

**Next, not built.**
1. The other routes of §7, with the pool and the fix, and a game with Ogg tracks among them.
2. §2.9's second and third points stand. §2.8's budget for the GPU renderer's caches is the largest step left on
   this route: the memory outside the GC's heap did not move here. §2.11 measures it.

### 2.11 The GPU texture cache's budget (2026-12-05)

§2.8 named the lever: on Vulkan Godot commits texture memory in blocks, the first fight took the route into the
256 MiB block, and the GPU renderer's texture cache had a budget it never reached. Nobody knew what a fight needs.
This measures it on the port, on `feature/pixel-buffers`, over the pool and the BGM fix. The figures are in
`docs/platform-portability.md`, "Memory use", "The GPU texture cache's budget".

**What was built.**
- **Counts** (`1319178b`). The `memory` step reports, for the GPU renderer's texture cache and its mask cache:
  the budget, the most the cache held and the most one frame used since the last report, the entries its trims
  dropped and their bytes, the textures made and those updated in place, and the textures of a static asset made
  a second time. For the decoded image cache it reports the same peaks and trims, the decodes, and the decodes of
  an image decoded before (`docs/tools-reference.md`, the `memory` row). Reading them changes nothing but the
  spans the peaks cover.
- **The budget** (`d62f60ba`, a commit of its own so that it can be dropped): the texture cache keeps 128 MiB
  between frames, where it kept 256, and the mask cache 16 MiB of its own, where it had 256 too.

**How it was measured.** §2.9's route and runner, on the release, each package a copy of the BGM fix's with
`OME.dll` published again:
1. **One run with the budget as it was,** read phase by phase, with the process's write-combined commit walked
   from outside every second. Vulkan's texture blocks are that memory: 450 MiB in 14 allocations below the step.
2. **One run each at 256, 160, 128 and 96 MiB,** of a build that reads the budget from an environment variable.
   That patch is not committed. The walk ran every second in these too.
3. **Three runs of 128 MiB as committed,** with no walk but one at each segment's end, against §2.10's three runs
   as the control. The control's package ran once more just before them and read close to its three runs: a peak
   of 1,818 MiB, 1,584 at a battle cycle's end, 707 MiB write-combined in 22 allocations. The three runs' package
   was published from `8104f57b`, the same tree as `d62f60ba`, whose message was written again after them.

Nothing else compiled or ran meanwhile. The Debug run was not measured. The runs and the scripts are scratch
files, not committed.

**What one frame needs** (step 1, the texture cache; 1 MiB is 1,048,576 bytes here).

| Where | The most one frame used, MiB | The cache holds, MiB (textures) |
|---|---|---|
| The title and the start screen | 72.8 | |
| A soak load, at the page | 64.8 | 141.6 (40) |
| The field | 44.6 | 155.8 (58) on arriving |
| The action menu | 55.2 | |
| A fight | 69.9 | 212.5 to 212.8 (97 to 98), from the first fight on |
| A battle cycle's load | 56.8 | |

- **No frame uses more than 73 MiB, and a fight's frame 70,** of the 213 the cache held in a fight. Nothing was
  trimmed at 256 MiB: two thirds of the cache was what earlier scenes had left.
- **Once warm a battle cycle makes almost nothing.** Cycles 2 to 4 each update 619 textures in place, 245 MiB:
  570 of them, 239 MiB, are the fights' movie frames. They make 21 to 25 textures of 0.1 to 0.3 MiB in all. A soak
  load updates 6, 12.9 MiB, and makes none.
- **The largest creates between two readings:** 26.0 MiB in a fight's first second, 8 textures in one frame;
  15.6 MiB at the action menu; 14.1 MiB on arriving in the field.
- **No image was decoded for any of it** after the first time: the decoded image cache holds 201 MiB of its 256
  at the battle and trims nothing, so a texture made again costs an upload and no decode on this route.

**Where the step is, on the port.** The write-combined commit was 450 MiB in 14 allocations up to the first fight's
start, with Godot's video memory at 244.0 MiB (its texture memory 215.4, the cache 174.7 in 77 textures). At the
next walk, 1.05 s later, it was 706 MiB in 22: eight more allocations of 32 MiB. Godot's video memory was 270.8
and the cache 200.7, and private bytes had gone from 1,369 to 1,689 MiB.
- §2.8's empty scene put the step between 227 and 239 MiB of Godot's video memory. The port stood at 241 to 244
  without the block, so the step is a little higher there.
- At 160 MiB the block came with the cache at 184.2 MiB at most. So on this route the step lies between 174.7 and
  184.2 MiB of cache. In Godot's video memory that is between 244 and about 254 MiB; the upper figure is inferred
  from the cache's.
- **Once taken, the block stays.** In that run the cache fell back to 159 MiB and Godot's video memory to 224,
  and the 22 allocations stayed to the run's end.

**What each budget did** (the table is in the portability document).
- **256 MiB:** the control's figures. The counts cost nothing seen.
- **160 MiB crossed.** The first battle cycle trimmed 13 textures, 53 MiB, but inside the fight's first frames the
  cache passed its budget by what those frames made, to 184 MiB, and the trim came after. The route peaked at
  1,802 MiB and held 1,578 at a battle cycle's end, as the control.
- **128 MiB stays under the step,** in its one run of step 2 and in all three of step 3: 449 to 450 MiB
  write-combined in 14 allocations at the battle's end, against 707 in 22.
  - The route peaks at 1,546 to 1,572 MiB against 1,800 to 1,843, and a battle cycle's end holds 1,319 to 1,322
    against 1,573 to 1,578: 251 to 259 MiB less. The soak's end did not move: 1,155 to 1,167 against 1,162 to
    1,175.
  - The trims are few and early. The soak's setup drops 2 or 3 textures, 11 to 17 MiB, after the title and the
    start screen. The battle's setup drops 4, 23 MiB. The first battle cycle drops 24, 55 MiB, makes 61 to 63,
    65 MiB, and makes 2 static assets' textures a second time. From the second cycle on nothing is trimmed and
    no asset's texture is made again: the cache holds 126 MiB in 69 or 70 textures.
  - The most the cache held was 152.5 MiB, in the first fight: 22 MiB under the lowest place the step can have,
    174.7.
- **96 MiB stays under it too, and pays every cycle.** Each battle cycle trims 48 textures, 86 MiB, and makes 67,
  86 MiB, 26 of them a static asset's again. That was 30 ms more upload time over the run and no frame it could
  be seen in, on this machine. It buys nothing 128 does not. The next step down would need Godot's textures
  under about 96 MiB in all (§2.8), and one frame's own are 73 MiB beside the 36 to 46 MiB Godot holds besides
  the cache: inferred, not tried.

**What 128 MiB costs.** Nothing the figures show, in three runs against three:
- Frame time is 10 ms at the median and 13 to 14 at the 99th percentile, as before. Frames over 20 ms are 25 to
  33 a run against 37 to 44, and over 33 ms 17 to 19 against 19 to 23. Outside loads they are 7 to 11 and 4 to 6
  against 16 to 23 and 7 to 11.
- The run uploads 3,098 to 3,104 textures in 219 to 230 ms, against 3,096 to 3,104 in 230 to 246.
- **The block's arrival was itself a slow upload.** The frame that makes the fight's 8 textures spends 3.0 to
  5.3 ms uploading when no block comes (five runs: these three, and 128 and 96 of step 2) and 9.1 to 28.9 ms when
  one does (six runs: the control's four, and 256 and 160). It falls inside the freeze at the fight's start either
  way.
- The loads' freezes are within the control's range or under it: 272 ms at a soak load against 295, 668 at the
  first load of the field against 734, 68 at a fight's start against 74.
- No hitch from a collection outside a load, by the corrected rule below, against 3.

**The hitch rule, corrected.** §2.5's rule called a collection "at a load" when a frame over 100 ms, or the save
screen's missed turns, lay within two frames of it. §2.10 found it miscounts once a load's freeze is short. The
scratch rule now also takes a load's own collection from the perf log's `load_collection` column. Every cell under
both rules, three runs each:

| | Before | The pool | The pool and the BGM fix | And 128 MiB |
|---|---|---|---|---|
| Hitches a collection made outside a load, first rule | 3 (1; 1; 1) | 9 (3; 4; 2) | 36 (11; 13; 12) | 31 (11; 12; 8) |
| The same, corrected rule | 0 | 3 (1; 2; 0) | 3 (0; 2; 1) | 0 |
| Frames over 20 ms outside loads | 21; 21; 24 | 22; 20; 19 | 17; 23; 16 | 11; 7; 7 |
| Frames over 33 ms outside loads | 13; 15; 15 | 16; 13; 11 | 7; 11; 8 | 5; 4; 6 |

- **The 3 before** were the first save's collection, one a run: a load's own.
- **The 9 with the pool** were those three, the start's collection at LOGO's first frames in each run, which is a
  load's own too, and three that are real: gen1 collections of 11.8 to 12.6 ms in the field, frames of 21 to
  22 ms.
- **The 36 with the BGM fix** were 28 collections at the soak's and the battle cycles' loads, 3 at the first save
  and 2 at LOGO, all loads' own, and three that are real: a gen1 collection of 16.4 ms in a fight, a frame of
  25 ms, and two of 12.3 and 12.6 ms in the field, frames of 23 ms.
- **So the BGM fix added no hitch:** 3 against the pool's 3. What §2.10 says a player sees after a load's shorter
  freeze stands: that frame is the load's collection.
- The control's fourth run had one, a gen1 collection of 17.9 ms in a fight and a frame of 21 ms. The three runs
  at 128 MiB had none; with counts this small that is not a difference.

**The decision.** 128 MiB is committed.
- 160 crosses, and 96 pays every cycle for nothing more.
- **Two numbers, not one shared budget.** A mask is 256 by 256 texels, a quarter of a MiB, and a frame's own
  entries stay whatever the budget is. One budget over both caches would need a trim that weighs entries of two
  kinds against each other, to share memory with a cache whose entries are a quarter of a MiB each. Two numbers
  bound the total, 144 MiB beyond a frame's own, and each cache still trims by itself.
- **The mask cache's 16 MiB is reasoned, not measured.** It keeps 64 masks beyond the frame's. This route draws no
  Live2D mask: the mask cache stayed empty in every run.

**One start died.** The first start of the 128 MiB package went away 6 s in, as the soak's setup clicked through
the logo: its log ends at the LOGO movie's stop, where the next line is the next movie's start, with no error, and
Windows logged nothing. It is the second such start: §2.5's died 6 s in too, during the LOGO movie, on the branch
before the pool, and its log was overwritten.
- The budget cannot have acted there. Fifteen more starts of the same package reached the title, each exiting 0:
  the cache had held 37 to 56 MiB at most by then and trimmed nothing.
- The three measured runs are that package's second to fourth complete starts. The dead start was not run again
  under its name.
- The cause was not known then. It was found on 2026-12-12 and is not in the movies: §2.12.

**What is not verified.**
- **One route of one game, on Vulkan, on one GPU** (a GeForce RTX 4080 SUPER). Other games' frames were not
  counted. A game whose scenes take turns between sets of textures over 128 MiB together would upload them at
  every change, as 96 MiB did here. On a slow GPU that could show as a frame; it did not here.
- **Where the step lies elsewhere.** It depends on what else Godot holds as textures, 36 to 46 MiB beyond the
  cache here, and so on the canvas's size and the game. Another game may cross with less in the cache, or sit a
  block lower still.
- **A frame that makes much over a full cache.** Inside a frame the cache passes its budget by what the frame
  makes, and the trim comes after the draw. Here that was 24 MiB over. By the step's place a frame that made
  about 47 MiB onto a full cache would cross: inferred, not run. Trimming before a frame's creates would bound
  it, and is not built.
- **The mask cache,** as above.
- **Other drivers.** Direct3D 12 and OpenGL charge textures about as Godot reports them (§2.8), so there the
  budget would save what it trims and no more, up to 87 MiB at a battle cycle's end here. Inferred, not run.
- **The decoded image cache held everything.** A route that passes its 256 MiB would decode an image again for a
  texture made again. Not measured.
- **The pictures were checked once, by shots.** §2.9's picture check ran on the Debug run with the budget: 16
  shots over the route's setup and one battle cycle, against the pool's shots at 256 MiB. The title, the start
  screen, the field on arriving and the action menu are the same pixel for pixel. The others differ where two
  runs of one build do: the pages' drifting background, the menu's turning circle, the map's markers, units in
  motion. Four of those were looked at, and nothing is missing in them. The run's trims were not counted; the
  release's runs had trimmed about 30 textures by the same point.
- **No gate compares labyrinth's renderers.** The gate that holds the GPU renderer against the reference renderer
  passes for Himegari, and labyrinth has no scenario for it. Whether Himegari's scenario ever fills 128 MiB was
  not counted.
- The Debug run was not measured.

**Next, not built.**
1. The other routes of §7, with these counts: what one frame needs in other games, whether a mask cache ever
   fills, and where each game stands against the step.
2. A trim before a frame's creates, if a route crosses the step by them.
3. The decoded image cache's budget, the same kind of bound in the managed heap: 201 MiB of its 256 were in use
   at the battle.

### 2.12 The start that died: a wave load's options (2026-12-12)

§2.5 and §2.11 each lost a release start 6 s in, with no error line and nothing in Windows' log. The user approved a
start loop to catch it. It is caught, it is not from the memory work, and it is fixed on `feature/pixel-buffers`
(`731e1938`).

**The loop.** A start is the soak setup's first steps: the p4 seed, `rand-seed 13`, the wait for TITLE with a click
every 3 s, then the stop. 250 starts each of three packages, taken in turn, on Vulkan:

| Package | Starts | Died before the title | Reached the title, then exited `0xC0000005` |
|---|---|---|---|
| The stack's tip (`7c039f2d`, §2.11's) | 250 | 5 | 0 |
| The same with `--no-load-collection` | 250 | 3 | 1 |
| The first package (§2.2's: no reduction, no collection at a load) | 250 | 3 | 1 |

- Every death's exit code is `0xC0000005`, an access violation. Windows logged none of them.
- All eleven came as the click skipped the LOGO movie, 6.4 to 6.5 s into the wait. Seven logs end at LOGO's first
  frame and four at "movie stopped LOGO.MP4".
- The first package dies too. So the reductions, the pool, the BGM fix, the budget and the collection at a load
  are not the cause, and neither is a compaction of the large object heap, the lead §2.11's death had left.
- The two starts of the last column wrote their clean shutdown line and the frame log's, then exited with the
  same code. They are §2.10's kind of exit: "Not explained" below.

**Catching it.** This machine has no debugger installed. A scratch script attached to each start as its debugger
(`DebugActiveProcess`, from Python) once the driver's start returned, and passed every exception on unhandled, so
the port ran as it does alone: a start took its usual 6.3 s and raised no access violation, only two managed
exceptions. At an access violation the script wrote the record, each thread's stack (`StackWalk64`) and a minidump.
- `OME.dll` is published without symbols. Linking the publish's own `OME.obj` again with `/MAP` gave an image that
  is the package's but for its timestamps, and the map names every method.
- Godot's executable is stripped. A function of it was named by the strings its code points at: the error macros
  leave the function's name and its source file there.
- 125 starts of the stack's tip ran under it. Three died, each with the same stack.

**The stack.** The main thread, in a deferred call from Godot's message queue: `Main.LoadAndKeepAudioChannel`,
`Main.DecodeAudioClip`, `AudioStreamWav.LoadFromBuffer`, Godot's `AudioStreamWAV::load_from_buffer`,
`Dictionary::get`, the key's type check failing, `vformat`, a string built from a `const char *`, and `strlen`
reading `0xe00000004` or `0xf00000005`, which is reserved address space.
- That pointer is the text the dictionary's type check names its container by. The options dictionary's own data
  was garbage: its key type was not a string's, and its text pointer was two small integers.
- All three are at the same instruction of the loader.
- The engine thread was decoding the title's images at each death (`LzssDecoder.Decode` under `OpSetTexture`):
  that is what allocates, and so collects, at that moment.

**The cause** is in Godot's C# binding, not in the movies.
- `AudioStreamWav.LoadFromBuffer(byte[], Dictionary options = null)` makes a new `Godot.Collections.Dictionary`
  when the options are left out, and passes its native value to Godot. Read in the compiled method: it calls
  `RhpNewFinalizable` and the dictionary's constructor, then the call into Godot, and does not touch the object
  again.
- So nothing holds the managed dictionary from there on: through the binding's copy of the file's bytes into a
  Godot array, and through the load, which reads its options ("edit/loop_mode", "force/max_rate" and others). A
  collection in that time finds the dictionary unreachable, its finalizer frees the native one, and Godot reads
  freed memory.
- The title's first sounds load while the engine thread decodes the title's images, right after the click that
  skips LOGO. That is why every death was there.
- The load is a deferred call, run when Godot flushes its message queue at the physics frame or at the process
  frame. The frame service prints the movie's stop between the two: hence the two shapes of log.
- A Debug run keeps such a temporary alive to its method's end, which is likely why only releases died. Not tested.

**The fix** (`731e1938`). Every wave load passes one dictionary that lives as long as the process:
`Main.NoWaveOptions`, through `Main.LoadWave` in `godot/Main.Audio.cs`, the self-test's two loads included.
- The GPU renderer already passed kept collections to `AddSurfaceFromArrays`, to spare the heap their finalizers.
- The text rasterizer's two collections given to a font's setter are now held until the setter returns
  (`GC.KeepAlive`): the same hazard, over a setter's first instructions.
- Those are the front end's calls that pass a collection. A Godot object passed to a call that outlasts its last
  managed use has the hazard too, in principle; none was found in a long call.

**Verified.** 300 starts of the fixed build under the same debugger all reached the title and exited 0, and none
raised an access violation. Before the fix 14 of 875 starts died, 1.6%: 300 clean starts at that rate have a chance
under 1%.

**Not explained.**
- **The exit that ends with an access violation.** Two of the 739 starts that reached the title in the first loop,
  §2.10's one, and the backlog's of 2026-11-06. None of the 422 exits under the debugger did, before or after
  the fix, so there is no stack; at 2 in 739, that many clean exits are no evidence either way. Each wrote its
  saves first. The backlog item has it ("A port exit that ends with an access violation").
- Only labyrinth was looped, on Vulkan, on this machine. The cause does not depend on the game: every game's wave
  sounds load this way.

**The scripts are scratch,** not in the repository: the start loop, the debugger loop and the function namer, under
`memprobe/alloc/start-loop/` in the session's scratch folder, with every start's line and each dead start's log,
captures and minidumps.

## 3. How the runtimes are laid out

**Native AGE.** One 32-bit process without the large-address-aware flag (read from each install's PE header,
2026-12-04), so 2 GiB of user address space. Under the driver it runs suspended under Frida until the agent is in, in
a kill-on-close job the daemon owns (`tools/drive_native.py`, `kill_on_close_job`). Frida's agent shares the process,
so its memory is in every native figure until it is measured apart (§9).

**The port, in a development run** (`drive.py port`, `run-godot.ps1`). Godot's .NET editor binary hosts CoreCLR
through `hostfxr`. The front end (`godot/`), the engine projects, Lua-CSharp (a managed interpreter, so each mod's Lua
state is on the same heap) and Tomlyn all load into that one runtime: one GC. The Debug configuration is the one the
editor binary loads (`tools/drive_port.py`, `build_command`); `--optimize` turns the JIT optimizer on.
`dotnet-counters` attached to it and read its counters. `dotnet-trace` 9.0.661903 is installed too.
`dotnet-gcdump` is not installed.

**The port, in a release.** The whole C# side, Godot's bindings included, is one NativeAOT library (`OME.dll`,
`OME.so`) that Godot's release template loads through `godotsharp_game_main_init` (`platform-portability.md`, "Fewer
files in a package"; `tools/build-windows-x64.sh` exports with `--export-release`). There is one GC here too, not two.
- **No diagnostic server, until 2026-12-04.** The library built on 2026-11-24 (`build/engine-publish/win-x64/OME.dll`)
  holds no `dotnet-diagnostic` pipe name and no EventPipe code, and no project file set `EventSourceSupport`. So
  `dotnet-counters`, `dotnet-trace` and `dotnet-gcdump` could not attach to a release. Since 2026-12-04, on
  `feature/memory-check`, the release form sets it and `dotnet-counters` attaches (§2.2). Reading memory from inside
  the process works in both runtimes: `GC.GetGCMemoryInfo`, `GC.GetTotalMemory`, `Environment.WorkingSet`.
- **No static memory figure.** Godot's documentation says `Performance`'s static memory monitor is not available in
  release builds, which are what a release exports, and a release read 0 for it on 2026-12-04 (§2.2). Its object,
  node, orphan-node and render-memory monitors read as in a development run.

**Native memory outside both heaps.** Godot (its renderer, the driver's memory; on a discrete GPU the textures are in
video memory), the FFmpeg shim (`native/ome_movie_ffmpeg/`), GDI fonts and DCs (`engine/Ome.Engine.Text.Windows/`,
`godot/GdiTextMetrics.cs`), and Godot `Image`s made per glyph miss. These show only in private bytes and in Godot's
render-memory monitors. The shim keeps one payload copy and a 32 KiB IO buffer per open movie, freed when the movie
closes (`native/ome_movie_ffmpeg/ome_movie.c`, `destroy_movie`).

## 4. What to measure on each target

| Target | Measure | How |
|---|---|---|
| Both | working set, private bytes, virtual size, and their peaks; handles; GDI and USER objects | from outside, as the probe did; also the `memory` step (§9) |
| Native | the peak over a whole run | the job's `PeakProcessMemoryUsed`, which the daemon can read at stop. For a one-process job it equals the process's own peak commit, so it adds a figure only after the process has exited |
| Native | its texture memory | op `0x24a`'s counters: the render targets' bytes and the textures' bytes, at fixed addresses per build (`engine-re.md`, "Engine-owned surfaces and texture memory"; Himegari `0x5c5d00` and on, Verita `0x5c7d00` and on). Other builds' addresses are still to read in Ghidra |
| Native | Frida's share | once per build: AGE started plainly from the scratch copy against a sandbox, read from outside, against the same point under the driver |
| Port | the managed heap | after a forced full collection: `GC.GetTotalMemory(true)`, then `GC.GetGCMemoryInfo()`: heap size, committed bytes, fragmentation, the size of each generation, the large-object and pinned-object heaps; the collection counts; `GC.GetTotalAllocatedBytes` |
| Port | Godot's own | `Performance` monitors: object, resource, node and orphan-node counts; texture, buffer and video memory; static memory in a development run |
| Port | the engine's own | each bounded cache's bytes and entries (the decoded images, the GPU renderer's two texture caches, the glyph caches, the reference renderer's pixels); the run-lifetime collections of §6 (parsed scripts, Live2D models and motions, the text history's records, the trace sink's queue and stack, each Lua session's views); `Graphics.TextureMemory`, which mirrors op `0x24a` |
| Port | what is left | private bytes minus the GC's committed memory: Godot, the driver, FFmpeg, GDI. Only a trend; nothing attributes it further without a native heap tool |

Comparing native's op `0x24a` counters with the port's `Graphics.TextureMemory` at the same points measures the one
part of both engines that does the same job, apart from runtime overhead.

## 5. How to find leaks, not just size

**Cycles that return to the same state.** Each cycle starts and ends at the same VM position with the same screen:
- load a save (every game has its `<game>-save-load.steps`);
- return to the title (`close-request`, then the 終了 dialog's return to title) and load again;
- enter and leave the field or a labyrinth, a battle, a movie, a scene jump;
- open and close 設定 (the `option` step);
- game-specific: Live2D's status screen, 魔導巧殻's FIELD battle with its models, Kamidori's mods' events.

**The reading.** After each cycle:
1. force a full blocking, compacting collection (`GCCollectionMode.Aggressive`, which also compacts the large-object
   heap and gives memory back), wait for finalizers, and collect again;
2. let Godot run two frames, so its queued frees run;
3. read everything in §4.

**The analysis.**
- Leave the first few cycles out as warm-up, for the caches and the JIT to fill: three, to be checked against the
  first long runs.
- Fit a line over the rest and report its slope and spread.
- For integer counts, report any change between cycles: Godot's objects, the engine's cache entries, handles.
- A growth found is then attributed with a heap snapshot (`dotnet-gcdump` on a development run, §12) and with the
  engine's own counts.

**Lengths.** Native runs at its own speed, so 20 cycles a route. The port runs 20 cycles at speed 1 for the
comparison, and 200 at `speed 8` for the leak's slope, which is hours of game time. The step `speed` already exists
(port only).

## 6. Suspects from the code

Read on 2026-12-04 (an agent's audit of the engine, the front end and the shim; the items marked "checked" were
read again by hand). Three kinds:

**Grows with play time** (the real leak candidates):
- **The trace sink's call-script queue** (`engine/Ome.Engine.Frontend/GodotTraceSink.cs`, `CallScripts`; checked).
  Every run makes the sink (`godot/Main.cs`, `new GodotTraceSink`), every call-script dispatch adds an entry, and only
  `ReportSubroutines` at the end of a run drains it. It is small per entry, but it never stops growing.
  **Confirmed and fixed (2026-12-04):** the release's soak counted 131 more entries a load (§2.2). The sink now keeps
  the count and each id once, which the game's scripts bound (`GodotTraceSinkTests`,
  `CallScriptsKeepTheCountAndEachIdOnce`).
- **The trace sink's script stack** (`_scripts`, same file). It is popped on `FrameExit`. A full load unwinds frames
  by `NumberedRestoreRequestedException`, which `RunFrame` does not catch before it emits `FrameExit`
  (`engine/Ome.Engine.Vm/VirtualMachine.cs`, `RunFrame`). The inference is that each load leaves names behind, which
  would also make the locator's call stack wrong after a load. **Confirmed and fixed (2026-12-04):** the release's
  soak counted five more names a load, the depth the load unwound (§2.2). A frame's depth on `FrameEnter` counts the
  frames under it, so the sink now drops any name deeper than the new frame's place before it pushes. A halt by an
  exception still leaves its stack for the failure's report (`GodotTraceSinkTests`,
  `FramesALoadUnwoundWithoutExitsLeaveTheStackAtTheNextEnter`).
- **The text history** (`engine/Ome.Engine/Model/AdvTextHistory.cs`, `_records`, `_entries`, `_lookupSpans`;
  checked). It has no cap. Op `0x85` or a load clears it, and op `0x9` keeps it. Native's history is also held in
  vectors (`engine-re.md`, the history rows), and whether native caps it has not been read. If it does not, the port
  matches native here, and only the cost per record can differ. **Measured (2026-12-04):** `engine-re.md` (the
  History rows) records that op `0x85` clears both vectors at two sites in each of 143 ordinary ADV scripts, bounding
  the history to the current ADV block, and the port does the same. On labyrinth's page 5 it held 77 records and 39
  entries, the same after every load. A port record is a `sealed record` of about 250 bytes plus its text, against
  native's 0x48 bytes and its string, so even a long block is some hundreds of KB. The user left the cap to the agent
  (§12): no cap.
- **A Lua session's views** (`engine/Ome.Scripting.Lua/LuaViews.cs`, `_views`): one per wrapped object, kept until the
  session ends at a scene reset. They grow within one long scene.
- **A mod's `maid.state`**: bounded only when a save captures it. That is the backlog's "Nothing bounds a Lua mod's
  memory", which stays its own item (a runaway allocation, not a leak). The soak's port-only Kamidori route gives it
  the measurement against the base mods it asks for.

**Grows with the content seen, up to the whole install** (bounded, but by the catalog, not by a budget):
- the parsed scripts, by id and by name, parsed apart (`engine/Ome.Engine/Sys4/Sys4ScriptProvider.cs`, `_cache` and
  `_nameCache`; checked), and with them the two `ConditionalWeakTable`s keyed by `Script`
  (`engine/Ome.Engine/Natives/Scripting.cs`, `_tables`; `engine/Ome.Mods/Localization/ScriptMessageIndex.cs`), whose keys the provider keeps
  alive;
- the Live2D models and motions of both runtimes (`engine/Ome.Engine/Natives/Graphics.Live2D.cs`; checked);
- whole font files, system fallbacks included (`godot/GodotTextServerGlyphMaskRasterizer.cs`, `_fontData`; checked),
  with the face lists beside them;
- a DC and a font per face and an advance per character (`godot/GdiTextMetrics.cs`), never deleted, by design;
- the movie resource ids (`engine/Ome.Engine/Natives/MovieSurfaceRegistry.cs`), integers.

Their ceiling can be measured without play: parse every script and load every Live2D model of an install once, in a
test, and read the heap.

**Bounded by a budget** (measured as size, not as a leak):
- **The decoded image cache:** 256 MiB (`engine/Ome.Engine/Natives/Graphics.Surfaces.cs`, `DecodedImageBudgetBytes`; checked), trimmed
  each frame. Entries used since the frame began are never trimmed, so a frame can pass the budget. Its arrays are on
  the large-object heap, and the probe's live large-object heap (270 to 320 MB) is mostly this cache. Native keeps its
  textures in Direct3D instead.
- **The GPU renderer's texture cache and its mask cache:** 128 MiB and 16 MiB since §2.11, 256 MiB each before
  (`godot/GpuRetainedRenderer.cs`), with a dispose on eviction. On a discrete GPU they are video memory, on an
  integrated GPU system memory. Trimming pauses while a frame is held pending, so the pinned set can grow then
  (inferred).
- the reference renderer's pixel cache (64 MiB), the glyph caches (2,048 entries each), the text presenter's cache,
  the font caches (16 GDI fonts, 8 TextServer fonts), the item and polygon pools (their high-water mark), the
  Direct2D drawings' images (64 plus the drawing count, pruned only when one is added, so stale ones outlive a scene).

**Churn that raises the peak, not the floor:** a new byte array and image per 3D model per frame
(`engine/Ome.Engine/Model/MeshRasterizer.cs`), a byte array per movie frame and a float array per audio chunk
(`engine/Ome.Engine.Frontend/FfmpegMovieNative.cs`), and a Godot `Image` per glyph miss that nothing disposes, so its native
memory waits for a finalizer (`godot/GodotTextServerGlyphMaskRasterizer.cs`, `FontGetTextureImage`).

**Cleared at known events** (the per-scene state of the layering design): each owner's `Scene` at op `0x9`, the Lua
session, the looping movies, the render-target snapshots. The disk-side link cache keeps eight entries
(`engine/Ome.Mods/Linking/ModLinkCache.cs`) and holds nothing in memory.

## 7. What to run

Weighted towards the heaviest builds. Native runs the same routes the same way, except the port-only ones.

| Game | Why | Cycles | From |
|---|---|---|---|
| 天結いラビリンスマイスター (labyrinth) | 1600 x 900, Cubism 3, H.264 movies | load a save (the probe's); town, labyrinth and a fight; the status screen's Live2D | `labyrinth-save-load.steps`, `labyrinth-field-battle.steps`, its sweep checkpoint |
| 封緘のグラセスタ (fuukan) | 1600 x 900, the largest field | field and battle; the town and a labyrinth | `fuukan-field-battle.steps`, its sweep checkpoint |
| 天冥のコンキスタ (tenmei) | 1600 x 900, Direct2D drawing | a stage and the camp | `tenmei-field-battle.steps`, its sweep checkpoint |
| 天結いキャッスルマイスター (amayui) | Cubism 2 | a debug battle; the castle and a stage | `amayui-debug-battle.steps`, its sweep checkpoint |
| 魔導巧殻 (koukaku) | 3D models drawn per frame | DEBUG's model test; a FIELD battle | `koukaku-models-debug.steps`, the models design §11 |
| 神採りアルケミーマイスター (Kamidori) | movies, Lua mods | the title's idle opening movie (it starts after about 10 s without a hover change, `docs/backlog.md`); port only: the random dungeon with its mods, for each mod's Lua state | `kamidori-opening-pages.steps`, `port/kamidori-random-dungeon.steps` |
| 姫狩りダンジョンマイスター (Himegari) | the baseline, the smallest | load a save; 設定; return to the title | `himegari-save-load.steps`, `himegari-settings-dialog.steps`, `himegari-exit-dialog.steps` |

Every route also runs once long on the port alone (200 cycles at `speed 8`). The sweep checkpoints are memories
of the agents' own; the scenarios are committed.

## 8. What counts as a failure (proposals)

**Growth.** After the warm-up, with a forced collection before each reading:
- **Integer counts do not move.** That covers Godot's objects, resources, nodes and orphan nodes, the engine's cache
  entries, the text history's records at the same page, and handles, GDI and USER objects. A count that differs
  between two readings at the same state is a finding until it is explained (a cache still filling, the content of
  the route).
- **The managed heap's live size has no trend.** The probe cannot set the band, because it forced no collection. The
  proposal: run the first harness runs, take the spread of the live size over 20 cycles, and set the band at three
  times it. Fail when the slope over 200 cycles times 200 passes the band.
- **Private bytes have no trend at `speed 8` over 200 cycles,** within the same kind of band, measured the same way.
- **The first noise, measured on labyrinth (2026-12-04, §2.2):**
  - Over 20 collected loads the release's private bytes stayed within 8 MB, one buffer caught by one reading, and the
    Debug run's within 0.1 MB.
  - The median slopes were +0.007 and -0.004 MB a load; native's private bytes varied by 22 MB.
  - Every integer count held, once the trace sink was fixed, except handles: a few either way on both targets, and
    falling more often than rising.

**The bound against native.** For the same route at the same points. The user set it on 2026-12-04 (§12): an
unmodded game's peak private bytes stay under 2 GiB, and its steady private bytes stay well under ten times native's;
a modded game has no bound. The proposals below came before the answer.
- **First measure a release.** It was built locally another way (§2.2): `tools/build-windows-x64.sh` cross-builds
  on Linux. The development run's 9.5 times includes Godot's editor binary and the Debug build, and no bound should
  be set from it.
- **Proposed hard ceiling:** the port's peak private bytes stay under 2 GiB on every route. Native can never use
  more address space than that, so a player who runs native has never needed more. The development run peaked at
  1.9 GB, so this is not slack.
- **Proposed ratio:** the port's steady private bytes within four times native's, the Unity figure the user cited.
  If the release misses it, these are the levers to measure first:
  - the decoded image cache's budget, and whether its arrays belong on the managed heap at all;
  - the GPU renderer's two budgets (128 and 16 MiB since §2.11), on an integrated GPU;
  - the GC's `ConserveMemory` setting;
  - what Godot keeps itself.

**Where it runs.**
- **The core CI gate:** a deterministic test for each suspect that is fixed. A `WeakReference` that must die after
  a scene reset, or a collection's count after N synthetic loads. No timing, and no GC figures.
- **Before each release, a manual check:** the soak runner over §7's routes on both targets. Its report goes beside
  the release's other measurements (§11).
- **A workspace gate** only if the first manual runs show the integer counts exactly stable: a short Himegari soak at
  `speed 8` that checks only counts. The heap and process figures stay a report, not a gate, because a band too
  tight to catch a leak is too tight to pass every run, and the project never retries a flaky
  check.

## 9. Tooling, and where it lives

Small pieces, in this order. Items 1 to 3 are built on `feature/memory-check` (2026-12-04), as described below except
where a note says otherwise. The native agent's op `0x24a` counters (in item 1), and items 4 to 6, are not built.

1. **A `memory [collect]` drive step on both targets** (capability `memory`). The step is defined in
   `tools/drive_core.py`, and documented in `docs/tools-reference.md` under "Game driver".
   - **The port:** `IDriveBackend.Memory(bool collect)` in `engine/Ome.Engine.Frontend/Control/DriveDispatcher.cs`,
     implemented in `godot/Main.Drive.cs`.
     - It collects as §5 says and waits two frames.
     - It reads the process, the GC and Godot's monitors on the front end.
     - It reads the engine's counts on the engine thread. They come from one report method per owner: `Graphics`,
       `TextManager`, `Scripting`, the script provider and the trace sink. (Built: the process is read by the driver
       instead, from outside, from the pid in the session's hello, so both targets read it the same way.)
     - `GpuRetainedRenderer` reports its two caches itself.
   - **Native:** `tools/drive_native.py` reads the process as the probe did. The agent (`tools/drive/native-agent.js`)
     reads op `0x24a`'s counters where the build's addresses are known, which a new key in each drive profile
     (`tools/drive/<game>.toml`) names.
   - The process fields have the same names on both, so one report compares them.
2. **A soak runner, `tools/memory_soak.py`,** grown from the probe's script.
   - It runs a setup `.steps` and a cycle `.steps` on one target or both in turn, N cycles, with `memory collect`
     after each.
   - It writes JSONL and a summary: slopes, spreads, and the counts that changed.
   - Its output goes to `build/games/<game>/drive/memory/`. Its tests sit beside `tools/test_drive_core.py`, against the
     fake server.
3. **Cycle scenarios** under `tools/drive/scenarios/memory/`, a setup and a cycle file per route, both targets where
   native has the route.
4. **The native Frida share,** measured once per build and recorded with the results.
5. **A memory column in the perf log** (optional): `managed_heap_mb` and `gc_committed_mb`, sampled once a second,
   in `engine/Ome.Engine/Diagnostics/PerformanceFrameLog.cs` and `godot/Main.Compositor.cs`. The step covers the soak.
   The log would show a peak inside a movie or a load, which a reading between cycles misses.
6. **A whole-install ceiling test** for the content-bounded collections of §6, at the workspace level (it reads the
   install).

## 10. Order of work

Steps 1 and 3 are done, and step 2 is done but for the 200-cycle run (2026-12-04, §2.2). Step 5 is done for what
labyrinth's route found.

1. The `memory` step on the port, then on native.
2. The soak runner and labyrinth's load cycle, run 20 and 200 times on the port and 20 on native, with a forced
   collection, to set the noise bands of §8.
3. A release built locally, run on the same route: the bound against native.
4. The other routes of §7.
5. Attribute and fix each growth, each fix with its deterministic test; or record it as accepted in the backlog.
6. The results, the bands and the bound written down (§11), and the gate question settled.

## 11. Where the results go

The figures of each run (per route, per target, per release) live in `docs/platform-portability.md`, section "Memory
use", since 2026-12-04. That is where the package's sizes and start times are kept too. A design spec would replace
these notes if the work grows into one.

## 12. Questions for the user, and the answers

Asked on 2026-12-04; the user answered the same day and left the rest of the plan to the agent.

1. **The bound against native.** A hard ceiling (peak private bytes under native's 2 GiB on every route), a ratio
   (steady private bytes within four times native's), both, or a figure of your own, decided after the release is
   measured?
   - **Answer:** ideally no more than 2 GiB for an unmodded game, and not something like 10 to 20 times native's
     memory. A modded game has no promise ("the gloves are kinda off"). §8 takes these as the bound.
2. **Gate or manual.** Deterministic tests in CI for each fix, plus a manual soak before releases (the
   recommendation), or a soak gate at the workspace level too?
   - **Answer:** no CI check until we know what we are dealing with. The fixes' tests are ordinary engine tests; no
     soak or memory figure is a gate.
3. **`dotnet-gcdump`.** May I install it (Microsoft's .NET global tool, from NuGet) for heap snapshots in development
   runs? Without it, growth is attributed from the engine's own counts alone.
   - **Answer:** yes, if it helps. Installed on 2026-12-04 (10.0.750501); what it showed is in §2.2.
4. **Diagnostics in a release.** Should a release carry a way for a player to report memory? One way is a
   `--memory-log` flag writing §4's in-process figures. The other is EventPipe compiled into the NativeAOT library, so
   `dotnet-counters` attaches; it costs library size, which would be measured first.
   - **Answer:** only if it is not a heavy add. The cost and the decision are in §2.2.
5. **The text history.** If native turns out not to cap its history, should the port cap it anyway, where native
   would only grow?
   - **Answer:** the agent's call. Native bounds it per ADV block and the port matches; it is small. No cap (§6).
6. **Direct3D 12 as Windows' default** (asked after §2.2's runs). Direct3D 12 held about 330 MB less than Vulkan on
   this NVIDIA card; should it become the default on Windows?
   - **Answer:** no. Keep the default, and let a player pick the driver that works for them: the launcher's Advanced
     switch and Godot's `--rendering-driver`, which both existed already. The switch's help text now gives memory as
     a reason to try it, beside an overlay's crash.

## 13. Related backlog items

- "The memory check" (Platform and project) is this plan's item.
- "Nothing bounds a Lua mod's memory" (Mod loader and modding) stays its own item. §6 says what the soak gives it.
- "Package size limits are provisional" (Mod loader and modding) asks for a large package's link time and memory.
  The `memory` step would measure the memory.
