using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Godot;
using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Natives;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using Script = Ome.Engine.Model.Script;

public partial class Main
{
    // Verifies that the Godot plumbing (background thread, semaphore suspension on input,
    // and deferred main-thread calls) drives the VM identically to a headless run.
    private void RunSelfTest()
    {
        // The live run's table, which runs the build's ABI as EngineBuilds.ForVm requires.
        var table = _opcodeTable;
        var (script, provider) = BuildSelfTestScene(table, _engineBuild.Rules.Text);
        var headless = new VirtualMachine(script, table, new HeadlessWaits(), null, provider, build: _engineBuild);
        headless.Run();
        var expected = headless.Emitted.ConvertAll(e => e.Offset);

        var actual = _text.Emitted.ConvertAll(c => c.Offset);
        bool ok = actual.Count == expected.Count;
        for (int i = 0; ok && i < actual.Count; i++) ok = actual[i] == expected[i];
        var debugEntries = DebugSceneCatalog.Build(_catalog);
        bool launcherOk = debugEntries.Count > 0
                          && debugEntries.Any(entry => entry.Launchable)
                          && debugEntries.Select(entry => entry.PackedId).Distinct().Count() == debugEntries.Count;
        var launcherSmoke = new DebugSceneLauncher();
        AddChild(launcherSmoke);
        string launcherContext = _selectedProfile.Profile.DebugSceneLaunch?.CoordinatorScript
                                 ?? _selectedProfile.Profile.NaturalBootScript;
        launcherSmoke.Open(debugEntries, launcherContext, present: false);
        launcherSmoke.Free();
        bool sleepMinimumOk = InputAndWaits.NormalizeSleepMilliseconds(0, 1.0) == 1
                              && InputAndWaits.NormalizeSleepMilliseconds(100, 1.0) == 100;
        // A sleep inside an open statement block presents nothing; outside one, a short sleep presents without
        // waiting for the display and a longer one waits for it.
        bool sleepPresentationOk =
            InputAndWaits.SleepPresentationFor(100, true) == InputAndWaits.SleepPresentation.None
            && InputAndWaits.SleepPresentationFor(1, true) == InputAndWaits.SleepPresentation.None
            && InputAndWaits.SleepPresentationFor(1, false) == InputAndWaits.SleepPresentation.Immediate
            && InputAndWaits.SleepPresentationFor(100, false) == InputAndWaits.SleepPresentation.Synchronized;
        bool inputTranslationOk = Win32VirtualKeyTranslator.TryTranslate(
                                      new InputEventKey { PhysicalKeycode = Key.Z }, out int zVk) && zVk == 0x5a
                                  && Win32VirtualKeyTranslator.TryTranslate(
                                      new InputEventKey { PhysicalKeycode = Key.Up }, out int upVk) && upVk == 0x26
                                  && Win32VirtualKeyTranslator.TryTranslate(
                                      new InputEventKey { PhysicalKeycode = Key.Ctrl }, out int ctrlVk) && ctrlVk == 0x11;
        byte[] pcmFormat = BuildSelfTestPcmFormat();
        byte[] pcmData = { 0x80, 0x81, 0x7f, 0x80 };
        byte[] cleanWav = BuildSelfTestWave(("fmt ", pcmFormat), ("data", pcmData));
        byte[] cp932Info =
        {
            (byte)'I', (byte)'N', (byte)'F', (byte)'O',
            (byte)'I', (byte)'P', (byte)'R', (byte)'D', 3, 0, 0, 0, 0x81, 0x45, 0,
        };
        byte[] cp932Wav = BuildSelfTestWave(
            ("fmt ", pcmFormat), ("LIST", cp932Info), ("data", pcmData));
        byte[] cp932GodotWav = RiffWaveSanitizer.PrepareForGodot(cp932Wav);
        bool cp932WavMetadataOk = cp932GodotWav.SequenceEqual(cleanWav)
                                 && LoadWave(cp932GodotWav) != null;
        byte[] trailingWav = [.. cleanWav, .. Encoding.ASCII.GetBytes("trailing non-RIFF bytes")];
        byte[] firstGodotWav = RiffWaveSanitizer.PrepareForGodot(trailingWav);
        bool firstRiffBoundaryOk = firstGodotWav.SequenceEqual(cleanWav)
                                   && LoadWave(firstGodotWav) != null;
        var selftestResources = new ResourceMap(_catalog, _assetStore);
        // The game's first Ogg file, or its first PCM wave where it has none: 封緘のグラセスタ's music is waves and xWMA.
        AudioPayload bgm = _catalog.Files
            .Where(entry => entry.Name.EndsWith(".OGG", StringComparison.OrdinalIgnoreCase)
                            || entry.Name.EndsWith(".WAV", StringComparison.OrdinalIgnoreCase))
            .OrderBy(entry => entry.Name.EndsWith(".OGG", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .Select(selftestResources.ReadAudio)
            .First(payload => ResourceAudioAssets.EncodingOf(payload.Name, payload.Bytes) != AudioEncoding.Wma);
        // The audio device (engine layering milestone 6), applied here as its deferred commands apply: the native's
        // start modes reach the stream, a volume reaches the player, an unload drops the stream, and a play with
        // nothing to play is reported ended at once. The envelope, ducking and delays are the native's
        // (AudioNativeTests).
        const int selfTestChannel = 11;   // the BGM's channel in a build with ten sound-effect channels
        var clip = new AudioClip(bgm.Name, bgm.Bytes, ResourceAudioAssets.EncodingOf(bgm.Name, bgm.Bytes));
        LoadAudioChannel(selfTestChannel, AudioBus.Music, clip);
        PlayAudioChannel(selfTestChannel, loop: false, volumeDb: 0, playId: 1);
        bool bgmOneShotModeOk = SelfTestStreamLoops(_audioChannels[selfTestChannel].Stream) == false
                                && _audioChannels[selfTestChannel].Bus == "Music";
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        bool bgmLoopModeOk = SelfTestStreamLoops(_audioChannels[selfTestChannel].Stream) == true;
        // A wave that loops with no play range loops its whole data: its file has no loop points, and Godot ends a
        // looping play between loop points left at 0 at once. Loaded again as a kept sound it has the decode's points,
        // and its next looping play the whole data again.
        var plainWave = new AudioClip("selftest.wav", cleanWav, AudioEncoding.Wave);
        LoadAudioChannel(selfTestChannel, AudioBus.Music, plainWave);
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        bool waveLoopsWholeOk = SelfTestWaveLoop(_audioChannels[selfTestChannel].Stream) == (0, pcmData.Length - 1);
        LoadAndKeepAudioChannel(selfTestChannel, AudioBus.Music, plainWave, sound: 2);
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        LoadKeptAudioChannel(selfTestChannel, AudioBus.Music, sound: 2);
        waveLoopsWholeOk &= SelfTestWaveLoop(_audioChannels[selfTestChannel].Stream) == (0, 0);
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        waveLoopsWholeOk &= SelfTestWaveLoop(_audioChannels[selfTestChannel].Stream) == (0, pcmData.Length - 1);
        ForgetAudioSound(2);
        // A disc's samples have no header: the stream says their form, holds them as they are, and loops them whole.
        byte[] discSamples = [.. Enumerable.Range(0, 4 * 588).Select(value => (byte)value)];
        LoadAudioChannel(selfTestChannel, AudioBus.Music, new AudioClip("selftest track", discSamples, AudioEncoding.DiscAudio));
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        bool discAudioOk = _audioChannels[selfTestChannel].Stream is AudioStreamWav
                               { Format: AudioStreamWav.FormatEnum.Format16Bits, MixRate: 44100, Stereo: true } disc
                           && disc.Data.SequenceEqual(discSamples) && SelfTestWaveLoop(disc) == (0, 587);
        // A wave with loop points of its own (its smpl chunk) keeps them, an end at or past its frame count at its last.
        foreach ((int fileEnd, int loopEnd) in new[] { (2, 2), (pcmData.Length, 3), (pcmData.Length + 5, 3) })
        {
            var sampler = new byte[60];
            BinaryPrimitives.WriteInt32LittleEndian(sampler.AsSpan(28, 4), 1);   // one loop, forward
            BinaryPrimitives.WriteInt32LittleEndian(sampler.AsSpan(44, 4), 1);
            BinaryPrimitives.WriteInt32LittleEndian(sampler.AsSpan(48, 4), fileEnd);
            byte[] loopedWav = BuildSelfTestWave(("fmt ", pcmFormat), ("smpl", sampler), ("data", pcmData));
            LoadAudioChannel(selfTestChannel, AudioBus.Music, new AudioClip("selftest.wav", loopedWav, AudioEncoding.Wave));
            waveLoopsWholeOk &= _audioChannels[selfTestChannel].Stream is AudioStreamWav looped
                                && (looped.LoopBegin, looped.LoopEnd) == (1, fileEnd);
            PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
            waveLoopsWholeOk &= SelfTestWaveLoop(_audioChannels[selfTestChannel].Stream) == (1, loopEnd);
        }
        using var wave = new AudioStreamWav
        {
            MixRate = 1000, Format = AudioStreamWav.FormatEnum.Format8Bits, Data = pcmData,
            LoopMode = AudioStreamWav.LoopModeEnum.Forward
        };
        waveLoopsWholeOk &= ApplyPlayRange(wave, new AudioPlayRange(1, 0, 2, 0)) == 0.001f
                            && SelfTestWaveLoop(wave) == (2, 3);
        ApplyPlayRange(wave, new AudioPlayRange(0, 0, 1, 4));
        waveLoopsWholeOk &= SelfTestWaveLoop(wave) == (1, 3);
        ApplyPlayRange(wave, new AudioPlayRange(0, 0, 3, 1));
        waveLoopsWholeOk &= SelfTestWaveLoop(wave) == (0, 3);
        foreach (int frames in new[] { 0, 1 })
        {
            wave.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
            SetWaveLoop(wave, frames, 0, 0);
            waveLoopsWholeOk &= wave.LoopBegin == 0 && wave.LoopEnd == 0 && wave.LoopMode == AudioStreamWav.LoopModeEnum.Disabled;
        }
        LoadAudioChannel(selfTestChannel, AudioBus.Music, clip);
        PlayAudioChannel(selfTestChannel, loop: true, volumeDb: 0, playId: 2);
        SetAudioChannelVolume(selfTestChannel, NativeAudioVolume.ToDecibels(5000));
        bool audioVolumeOk = System.Math.Abs(_audioChannels[selfTestChannel].VolumeDb - NativeAudioVolume.ToDecibels(5000)) < 0.001f;
        StopAudioChannel(selfTestChannel, unload: true);
        bool bgmStopReleaseOk = _audioChannels[selfTestChannel].Stream == null && !_audioChannels[selfTestChannel].Playing;
        // A kept sound (IAudioDevice.LoadAndKeep): its stream outlives the channel's unload and goes on the channel
        // again as it is; forgotten, it stays while the channel holds it, is freed when the channel drops it, and its
        // number then loads nothing. The device counts it, with the bytes its stream holds, while it is kept.
        const int selfTestSound = 1;
        LoadAndKeepAudioChannel(selfTestChannel, AudioBus.Music, clip, selfTestSound);
        AudioStream? keptStream = _audioChannels[selfTestChannel].Stream;
        StopAudioChannel(selfTestChannel, unload: true);
        bool keptSoundOk = keptStream != null && GodotObject.IsInstanceValid(keptStream)
                           && _audioChannels[selfTestChannel].Stream == null
                           && KeptAudioSoundUse is (1, > 0);
        LoadKeptAudioChannel(selfTestChannel, AudioBus.Music, selfTestSound);
        keptSoundOk &= ReferenceEquals(_audioChannels[selfTestChannel].Stream, keptStream);
        ForgetAudioSound(selfTestSound);
        keptSoundOk &= GodotObject.IsInstanceValid(keptStream)
                       && ReferenceEquals(_audioChannels[selfTestChannel].Stream, keptStream)
                       && KeptAudioSoundUse == (0, 0);
        StopAudioChannel(selfTestChannel, unload: true);
        keptSoundOk &= !GodotObject.IsInstanceValid(keptStream);
        LoadKeptAudioChannel(selfTestChannel, AudioBus.Music, selfTestSound);
        keptSoundOk &= _audioChannels[selfTestChannel].Stream == null;
        while (_audioEnded.TryDequeue(out _)) { }
        PlayAudioChannel(selfTestChannel, loop: false, volumeDb: 0, playId: 3);
        bool emptyPlayEndsOk = _audioEnded.TryDequeue(out AudioChannelEnded ended)
                               && ended == new AudioChannelEnded(selfTestChannel, 3);
        IReadOnlyList<(int X, int Y)> outline =
            AgeGlyphMaskCompositor.GetMode3OutlineOffsets(1, 1);
        bool textEffectModesOk =
            outline.Count == 12
            && outline.Contains((1, 0))
            && outline.Contains((-1, 0))
            && outline.Contains((0, 1))
            && outline.Contains((0, -1))
            && !outline.Contains((1, -1));
        bool fontCalibrationOk =
            FontSizeRule.Adjusted.PixelHeight(24) == 24
            && FontSizeRule.Adjusted.PixelHeight(25) == 24
            && FontSizeRule.Adjusted.PixelHeight(32) == 31
            && FontSizeRule.Adjusted.PixelHeight(33) == 31
            && FontSizeRule.AsWritten.PixelHeight(32) == 32;
        bool immediateSurfaceTextOk;
        string immediateSurfaceTextMode;
        _graphics.CreateSurface(997, 64, 24);
        var immediateStyle = AdvTextStyle.Default with
        {
            PrimaryFontSize = 16,
            TextColor = 0xffffff,
            FontFace = ImmediateSurfaceTextRenderer.DefaultFontFace,
        };
        _text.DrawStringToSurface(997, 1, 1, "A姫", immediateStyle);
        if (_text.UsesSurfaceTextPixels)
        {
            RgbaImage? pixels = _graphics.CaptureSurfacePixels(997);
            GlyphRasterizerBackendInfo? backend = _text.SurfaceTextBackendInfo;
            var cache = _text.SurfaceTextMaskCacheStats;
            bool pixelsPresent = pixels != null
                                 && pixels.Pixels.Where((_, index) => index % 4 == 3)
                                     .Any(alpha => alpha != 0);
            bool gpuAccepted = false;
            if (pixels != null)
            {
                _gpuRenderer.BeginFrame();
                gpuAccepted = _gpuRenderer.DrawTexture(
                    pixels, int.MinValue + 997, -1,
                    0, 0, pixels.Width, pixels.Height,
                    new Affine2D(1, 0, 0, 1, 2, 3),
                    0xff8080, 255, 0.5f, true,
                    dynamic: true, dynamicKey: 997, BlendKind.Alpha);
                GpuRetainedRenderer.FrameStats stats = _gpuRenderer.EndFrame();
                gpuAccepted &= stats.DrawItems == 1 && stats.TextureUploads == 1;
            }

            _graphics.CreateSurface(996, 64, 24);
            _graphics.CopySurfaceRect(new SurfaceRectCopy(
                997, 996, 0, 0, 64, 24, 0, 0));
            RgbaImage? copied = _graphics.CaptureSurfacePixels(996);
            bool copiedPixels = pixels != null
                                && copied != null
                                && pixels.Pixels.SequenceEqual(copied.Pixels);
            _graphics.FillSurfaceRect(new SurfaceRectFill(
                996, 0, 0, 64, 24, 0, 0));
            RgbaImage? cleared = _graphics.CaptureSurfacePixels(996);
            bool clearedPixels = cleared != null && cleared.Pixels.All(value => value == 0);
            immediateSurfaceTextOk =
                pixelsPresent
                && backend is not null
                && (backend.Policy == GlyphRasterPolicy.NativeCp932Gray4
                    ? backend is
                    {
                        Id: "windows-gdi-gray4",
                        NativePixelExact: true,
                    }
                    : backend is
                    {
                        Id: "portable-godot-textserver",
                        Policy: GlyphRasterPolicy.PortableUnicode,
                        NativePixelExact: false,
                    })
                && cache.Count is > 0 and <= 2048
                && cache.Capacity == 2048
                && gpuAccepted
                && copiedPixels
                && clearedPixels;
            immediateSurfaceTextMode =
                $"rgba:{backend?.Id}";
        }
        else
        {
            immediateSurfaceTextOk = false;
            immediateSurfaceTextMode = "unavailable";
        }
        _graphics.ReleaseSurface(996);
        _graphics.ReleaseSurface(997);
        // The scene's text: retained glyphs and their History, glyphs copied to the screen from their layout's surface, or
        // the pixels of a build that keeps no text.
        var (liveTextOk, liveTextMode, historyTextOk, historyTextMode) = _text.Surface is { } surfaceText
            ? CheckSurfaceText(surfaceText)
            : _engineBuild.Rules.Text.CopiesGlyphCells ? CheckCopiedText() : CheckRetainedText(immediateStyle);
        Window rootWindow = GetTree().Root;
        bool logicalCanvasOk = _graphics.Canvas == new Sys4LogicalCanvas(_screenWidth, _screenHeight)
                               && _screen.GetWidth() == _screenWidth
                               && _screen.GetHeight() == _screenHeight
                               && _reference.Pixels.Length == checked(_screenWidth * _screenHeight * 4)
                               && rootWindow.ContentScaleSize
                                  == new Vector2I(_screenWidth, _screenHeight + _menuBarHeight)
                               && _windowOptions == WindowLaunchOptions.Resolve(
                                      _launchArguments,
                                      new Sys4LogicalCanvas(_screenWidth, _screenHeight), _portOptions.Effective);
        var backbufferSnapshot = new List<RenderObject>();
        _waits.PresentFrame();
        BackbufferPublicationPolicy fullPolicy =
            _graphics.SnapshotBackbufferObjects(_clock.NowMs, backbufferSnapshot);
        bool backbufferPreservationOk = fullPolicy == new BackbufferPublicationPolicy(PreserveExistingPixels: true);
        _graphics.ClearRenderTarget();
        _waits.PresentFrame();
        BackbufferPublicationPolicy clearedPolicy =
            _graphics.SnapshotBackbufferObjects(_clock.NowMs, backbufferSnapshot);
        backbufferPreservationOk &= clearedPolicy == new BackbufferPublicationPolicy(false);
        string gpuTransitions = CheckGpuScreenTransitions();
        string gpuTextureCounts = CheckGpuTextureCounts();
        // Launcher spec §12: Ome.Cli and the launcher compute Godot's user folder by its rule; it must be Godot's own.
        bool machineFolderOk = string.Equals(
            Ome.Mods.Launch.RootSafety.Normalize(Ome.Mods.Launch.MachineState.DefaultFolder()),
            Ome.Mods.Launch.RootSafety.Normalize(ProjectSettings.GlobalizePath("user://")),
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        if (!machineFolderOk)
            GD.PushError($"[selftest] MachineState.DefaultFolder()={Ome.Mods.Launch.MachineState.DefaultFolder()} "
                         + $"but Godot's user folder is {ProjectSettings.GlobalizePath("user://")}");
        ok &= launcherOk && sleepMinimumOk && sleepPresentationOk && inputTranslationOk && cp932WavMetadataOk
              && firstRiffBoundaryOk
              && bgmOneShotModeOk && bgmLoopModeOk && waveLoopsWholeOk && discAudioOk && audioVolumeOk
              && bgmStopReleaseOk && keptSoundOk && emptyPlayEndsOk && textEffectModesOk && fontCalibrationOk
              && immediateSurfaceTextOk
              && liveTextOk
              && historyTextOk
              && logicalCanvasOk && backbufferPreservationOk && machineFolderOk && gpuTransitions == "ok"
              && gpuTextureCounts == "ok";
        if (ok) GD.Print($"SELFTEST OK: threaded host matches headless ({actual.Count} lines, full handling); " +
                         $"debug launcher catalog/UI smoke ({debugEntries.Count} packed scripts); " +
                         $"sleep-min=1ms; native-key-translation=ok; cp932-wav-info=ok; " +
                         $"first-riff-boundary=ok; " +
                         $"audio-device=ok; " +
                         $"text-effect-modes=ok; font-calibration=ok; " +
                         $"immediate-surface-text={immediateSurfaceTextMode}; " +
                         $"live-adv-text={liveTextMode}; " +
                         $"history-text={historyTextMode}; " +
                         $"backbuffer-preservation=ok; " +
                         $"gpu-screen-transitions=ok; gpu-texture-counts=ok; " +
                         $"logical-canvas={_screenWidth}x{_screenHeight}; " +
                         $"window-request={_windowOptions.Width}x{_windowOptions.Height}; " +
                         $"machine-folder=ok");
        else GD.Print($"SELFTEST FAIL: threaded={actual.Count} vs headless={expected.Count}; " +
                      $"debug-launcher={launcherOk}; sleep-min={sleepMinimumOk}; " +
                      $"sleep-presentation={sleepPresentationOk}; " +
                      $"native-key-translation={inputTranslationOk}; cp932-wav-info={cp932WavMetadataOk}; " +
                      $"first-riff-boundary={firstRiffBoundaryOk}; " +
                      $"audio-one-shot={bgmOneShotModeOk}; audio-loop={bgmLoopModeOk}; " +
                      $"audio-wave-loops-whole={waveLoopsWholeOk}; audio-disc={discAudioOk}; " +
                      $"audio-volume={audioVolumeOk}; audio-unload={bgmStopReleaseOk}; " +
                      $"audio-kept-sound={keptSoundOk}; " +
                      $"audio-empty-play-ends={emptyPlayEndsOk}; " +
                      $"text-effect-modes={textEffectModesOk}; font-calibration={fontCalibrationOk}; " +
                      $"immediate-surface-text={immediateSurfaceTextOk}({immediateSurfaceTextMode}); " +
                      $"live-adv-text={liveTextOk}({liveTextMode}); " +
                      $"history-text={historyTextOk}({historyTextMode}); " +
                      $"backbuffer-preservation={backbufferPreservationOk}; " +
                      $"gpu-screen-transitions={gpuTransitions}; gpu-texture-counts={gpuTextureCounts}; " +
                      $"logical-canvas={logicalCanvasOk}({_screenWidth}x{_screenHeight}); " +
                      $"window-request={_windowOptions.Width}x{_windowOptions.Height}; " +
                      $"machine-folder={machineFolderOk}");
        GetTree().Quit(ok ? 0 : 1);
    }

    /// <summary>The scene's text as retained glyphs: a complete line, the layout published again after an erase, the page
    /// hidden and shown, and the reset; then a History batch bound and cleared.</summary>
    private (bool LiveOk, string LiveMode, bool HistoryOk, string HistoryMode) CheckRetainedText(AdvTextStyle immediateStyle)
    {
        bool liveRetainedTextOk;
        string liveRetainedTextMode;
        AdvTextLayoutPresentationBinding liveBinding =
            _vm.TextHistory.GetPresentationBinding(1);
        if (_text.UsesSurfaceTextPixels)
        {
            static bool InLiveRange(
                RenderObject item, AdvTextLayoutPresentationBinding binding)
                => item.Handle >= binding.FirstObjectHandle
                   && item.Handle - binding.FirstObjectHandle < binding.ObjectCapacity;
            IReadOnlyList<RenderObject> liveObjects = _vm.Gfx.SnapshotVisibleObjects()
                .Where(item => InLiveRange(item, liveBinding))
                .ToArray();
            RgbaImage? liveSurface =
                _graphics.CaptureSurfacePixels(liveBinding.SourceSurfaceSlot);
            bool builtCompleteLine =
                liveObjects.Count == "HelloWorldSub".Length
                && liveObjects.Select(item => item.Handle)
                    .SequenceEqual(Enumerable.Range(0, liveObjects.Count)
                        .Select(index => liveBinding.FirstObjectHandle + index))
                && liveSurface != null
                && liveSurface.Pixels.Where((_, index) => index % 4 == 3)
                    .Any(alpha => alpha != 0)
                && _vm.TextHistory.GetLayoutSnapshot(1).CursorX
                   > liveBinding.ResetCursorX;

            // Op 0x20a binds records 0 to the reveal index inclusive (docs/engine-re.md, "The glyph publisher grows a
            // cell"): every glyph again, the erased one included, and the pending record after the last.
            _vm.Gfx.EraseRange(liveBinding.FirstObjectHandle + 1, 1);
            _text.PublishAdvTextLayout(_vm.Gfx, liveBinding);
            bool republishedPartialErase =
                _vm.Gfx.SnapshotVisibleObjects()
                    .Where(item => InLiveRange(item, liveBinding))
                    .Select(item => item.Handle)
                    .Order()
                    .SequenceEqual(Enumerable.Range(0, liveObjects.Count + 1)
                        .Select(index => liveBinding.FirstObjectHandle + index));

            _text.SetAdvPagePresentationSuspended(_vm.Gfx, true);
            bool suspended =
                !_vm.Gfx.SnapshotVisibleObjects()
                    .Any(item => InLiveRange(item, liveBinding));
            _text.SetAdvPagePresentationSuspended(_vm.Gfx, false);
            bool restored =
                _vm.Gfx.SnapshotVisibleObjects()
                    .Count(item => InLiveRange(item, liveBinding))
                == liveObjects.Count;

            _vm.Gfx.EraseRange(
                liveBinding.FirstObjectHandle, liveBinding.ObjectCapacity);
            _text.ResetRenderedAdvTextLayout(_vm.Gfx, liveBinding);
            RgbaImage? resetSurface =
                _graphics.CaptureSurfacePixels(liveBinding.SourceSurfaceSlot);
            bool reset =
                resetSurface != null
                && resetSurface.Pixels.All(value => value == 0)
                && !_vm.Gfx.SnapshotVisibleObjects()
                    .Any(item => InLiveRange(item, liveBinding));
            liveRetainedTextOk =
                builtCompleteLine
                && republishedPartialErase
                && suspended
                && restored
                && reset;
            liveRetainedTextMode =
                $"retained-glyphs;built={builtCompleteLine};objects={liveObjects.Count};" +
                $"republished={republishedPartialErase};suspended={suspended};" +
                $"restored={restored};reset={reset}";
        }
        else
        {
            liveRetainedTextOk = false;
            liveRetainedTextMode = "unavailable";
        }
        _vm.TextHistory.DefineLayout(2, 256, 64, 10, 100);
        _vm.TextHistory.SetResetCursor(2, 1, 1);
        _vm.TextHistory.SetBounds(2, 255, 63);
        _vm.TextHistory.SetTextObjectRange(2, 710000, 64);
        _vm.TextHistory.ResetLayout(2);
        AdvTextLayoutSnapshot historyLayout =
            _vm.TextHistory.GetLayoutSnapshot(2);
        AdvTextLayoutPresentationBinding historyBinding =
            _vm.TextHistory.GetPresentationBinding(2);
        _text.ResetRenderedAdvTextLayout(_vm.Gfx, historyBinding);
        // One text record over the group's seven glyphs, as op 0x1d1 builds it: History binds one object over each
        // record (and over each character of a ruby run, which this group has none of), not one per glyph.
        var historyBatch = new AdvTextHistoryRenderBatch(
            2,
            0,
            0,
            historyLayout,
            "History",
            immediateStyle)
        {
            Records = [new AdvTextHistoryRenderRecord(0, "History".Length, false)],
        };
        bool historyUsedRetained =
            _text.RenderTextHistory(
                _vm.Gfx,
                historyBinding,
                historyBatch);
        bool historyRetainedTextOk;
        string historyRetainedTextMode;
        if (_text.UsesSurfaceTextPixels)
        {
            RgbaImage? historySurface =
                _graphics.CaptureSurfacePixels(historyBinding.SourceSurfaceSlot);
            historyRetainedTextOk =
                historyUsedRetained
                && _vm.Gfx.SnapshotVisibleObjects()
                    .Count(item =>
                        item.Handle >= historyBinding.FirstObjectHandle
                        && item.Handle - historyBinding.FirstObjectHandle
                           < historyBinding.ObjectCapacity)
                   == historyBatch.Records.Count
                && historySurface != null
                && historySurface.Pixels.Where((_, index) => index % 4 == 3)
                    .Any(alpha => alpha != 0);
            _vm.Gfx.EraseRange(
                historyBinding.FirstObjectHandle,
                historyBinding.ObjectCapacity);
            _text.ClearRenderedAdvTextLayout(historyBinding.LayoutSlot);
            _text.EndTextHistoryPresentation(_vm.Gfx);
            historyRetainedTextOk &=
                !_vm.Gfx.SnapshotVisibleObjects()
                    .Any(item =>
                        item.Handle >= historyBinding.FirstObjectHandle
                        && item.Handle - historyBinding.FirstObjectHandle
                           < historyBinding.ObjectCapacity)
                && _graphics.CaptureSurfacePixels(historyBinding.SourceSurfaceSlot)
                    ?.Pixels.All(value => value == 0) == true;
            historyRetainedTextMode =
                $"retained-glyphs;used={historyUsedRetained}";
        }
        else
        {
            historyRetainedTextOk = false;
            _text.EndTextHistoryPresentation(_vm.Gfx);
            historyRetainedTextMode = "unavailable";
        }
        return (liveRetainedTextOk, liveRetainedTextMode, historyRetainedTextOk, historyRetainedTextMode);
    }

    /// <summary>The scene's text on a build that copies each glyph's cell from its layout's surface to the screen
    /// (TextRules.CopiesGlyphCells): every pixel of the glyphs, which are lighter than the black both surfaces begin
    /// with, is on the screen at the layout's place. Such a build's scripts show no History.</summary>
    private (bool LiveOk, string LiveMode, bool HistoryOk, string HistoryMode) CheckCopiedText()
    {
        AdvTextLayoutPresentationBinding binding = _vm.TextHistory.GetPresentationBinding(1);
        AdvTextLayoutSnapshot place = _vm.TextHistory.GetLayoutSnapshot(1);
        RgbaImage? drawn = _graphics.CaptureSurfacePixels(binding.SourceSurfaceSlot);
        RgbaImage? screen = _graphics.CaptureSurfacePixels(Graphics.ScreenSurface);
        int glyphPixels = 0, shown = 0;
        if (drawn != null && screen != null)
            for (int y = 0; y < Math.Min(drawn.Height, screen.Height - place.OriginY); y++)
                for (int x = 0; x < Math.Min(drawn.Width, screen.Width - place.OriginX); x++)
                {
                    ReadOnlySpan<byte> pixel = drawn.Pixels.AsSpan((y * drawn.Width + x) * 4, 4);
                    if (pixel[0] == 0 && pixel[1] == 0 && pixel[2] == 0) continue;
                    glyphPixels++;
                    int to = ((place.OriginY + y) * screen.Width + place.OriginX + x) * 4;
                    if (pixel.SequenceEqual(screen.Pixels.AsSpan(to, 4))) shown++;
                }
        bool advanced = place.CursorX > binding.ResetCursorX;
        return (glyphPixels > 0 && shown == glyphPixels && advanced,
                $"copied-cells;pixels={glyphPixels};shown={shown};advanced={advanced}", true, "none");
    }

    /// <summary>The scene's text on a build that draws it into its layout's surface (TextRules.DrawsIntoSurfaces): the
    /// glyphs lie in the layout's surface and, at the layout's place, on the screen; and the reset empties the surface
    /// and leaves the screen. Such a build has no History.</summary>
    private (bool LiveOk, string LiveMode, bool HistoryOk, string HistoryMode) CheckSurfaceText(SurfaceText text)
    {
        const int layout = 1, layoutSurface = SurfaceText.FirstLayoutSurface + layout;
        static bool IsKey(RgbaImage image, int at)
            => image.Pixels[at] == 0 && image.Pixels[at + 1] == 0xff && image.Pixels[at + 2] == 0;
        // Copies: the capture may be the surface's own image, which the reset below draws into.
        RgbaImage? Capture(int slot) => _graphics.CaptureSurfacePixels(slot) is { } image
            ? new RgbaImage(image.Width, image.Height, [.. image.Pixels])
            : null;
        AdvTextLayoutSnapshot place = text.Snapshot(layout);
        RgbaImage? drawn = Capture(layoutSurface), screen = Capture(Graphics.ScreenSurface);
        int glyphPixels = 0, shown = 0;
        if (drawn != null && screen != null)
            for (int y = 0; y < Math.Min(drawn.Height, screen.Height - place.OriginY); y++)
                for (int x = 0; x < Math.Min(drawn.Width, screen.Width - place.OriginX); x++)
                {
                    int from = (y * drawn.Width + x) * 4;
                    if (IsKey(drawn, from)) continue;
                    glyphPixels++;
                    int to = ((place.OriginY + y) * screen.Width + place.OriginX + x) * 4;
                    if (drawn.Pixels.AsSpan(from, 4).SequenceEqual(screen.Pixels.AsSpan(to, 4))) shown++;
                }
        text.ResetLayout(layout);
        RgbaImage? emptied = Capture(layoutSurface);
        bool reset = emptied != null
                     && Enumerable.Range(0, emptied.Width * emptied.Height).All(at => IsKey(emptied, at * 4))
                     && screen != null && Capture(Graphics.ScreenSurface)!.Pixels.SequenceEqual(screen.Pixels);
        return (glyphPixels > 0 && shown == glyphPixels && reset,
                $"surface;pixels={glyphPixels};shown={shown};reset={reset}", true, "none");
    }

    /// <summary>The GPU renderer draws each kind of whole-screen transition itself (no frame goes to the reference
    /// renderer): the source on the screen and the flattened target in the offscreen viewport, then one composite
    /// for a blend, one for each reveal rectangle and band inside the frame, and the mosaic's frame offscreen under one
    /// composite. Headless draws no pixels, so this counts what each frame drew where; the driver's reference-diff
    /// compares the pixels. Returns "ok" or what differed.</summary>
    private string CheckGpuScreenTransitions()
    {
        var identity = new Affine2D(1, 0, 0, 1, 0, 0);
        FrameItem Fill(long rgb) => FrameItem.Fill(_screenWidth, _screenHeight, identity, rgb, 1f);
        (int, int) Drawn(int alpha, bool patterned = false, int mosaic = 0, FrameRect[]? reveal = null,
                         FrameRevealBand[]? bands = null)
        {
            var screen = new FrameScreenTransition { Alpha = alpha, Patterned = patterned, MosaicDot = mosaic };
            screen.Source.Add(Fill(0x204060));
            screen.Target.Add(Fill(0x80c0ff));
            screen.Target.Add(Fill(0x102030));
            screen.Reveal.AddRange(reveal ?? []);
            screen.Bands.AddRange(bands ?? []);
            var frame = new FrameDescription { Width = _screenWidth, Height = _screenHeight, ScreenTransition = screen };
            _gpuRenderer.Draw(frame);
            return _gpuRenderer.LastFrameItems;
        }
        var problems = new List<string>();
        void Expect(string name, (int, int) drawn, (int, int) expected)
        {
            if (drawn != expected) problems.Add($"{name}={drawn}, expected {expected}");
        }
        Expect("fade", Drawn(128), (2, 3));                       // the source and one blend; the overlay and two targets
        Expect("fade-start", Drawn(0), (1, 0));                   // the source alone
        Expect("pattern", Drawn(256, patterned: true, reveal: [new FrameRect(0, 0, 16, 16), new FrameRect(8, 8, 40, 24),
                                                       new FrameRect(-50, -50, -10, -10)]),
               (3, 3));                                           // two rectangles inside the frame
        Expect("bands", Drawn(256, patterned: true, bands: [new FrameRevealBand(new FrameRect(0, 0, 40, 16), -24, 0),
                                                     new FrameRevealBand(new FrameRect(8, 8, 24, 40), 8, 8, 1),
                                                     new FrameRevealBand(new FrameRect(0, 0, 16, 16), 0, _screenHeight)]),
               (3, 3));                                           // a moved and a slanted band, and one with nothing in it
        Expect("mosaic", Drawn(0, mosaic: 8), (1, 1));            // the frame offscreen, one composite
        var preserved = new FrameDescription { Width = _screenWidth, Height = _screenHeight, PreserveExistingPixels = true };
        preserved.Items.Add(Fill(0x112233));
        _gpuRenderer.Draw(preserved);
        Expect("preserved", _gpuRenderer.LastFrameItems, (1, 0));
        return problems.Count == 0 ? "ok" : string.Join(",", problems);
    }

    /// <summary>The GPU renderer counts what its texture cache uploads and what one frame uses, which the memory
    /// step reports (memory check notes §2.11): a texture created apart from one updated in place, a static asset's
    /// made again after the cache dropped it, and a frame's bytes, each texture once. Returns "ok" or what differed.
    /// The trims' counts are the cache's own (ByteBudgetCacheTests): filling a budget here would take its bytes.
    /// </summary>
    private string CheckGpuTextureCounts()
    {
        var identity = new Affine2D(1, 0, 0, 1, 0, 0);
        const int picture = int.MinValue + 990, surface = int.MinValue + 991;   // ids no catalog has
        static RgbaImage Image(int width, int height) => new(width, height, new byte[width * height * 4]);
        FrameItem Item(RgbaImage image, int assetId, bool dynamic)
            => new(FrameItemKind.Texture, image, assetId, dynamic, dynamic ? assetId : 0, -1, 0, 0, image.Width,
                   image.Height, identity, 1f, 0xffffff, 0, true, BlendKind.Alpha);
        GpuRetainedRenderer.CacheFacts Draw(params FrameItem[] items)
        {
            var frame = new FrameDescription { Width = _screenWidth, Height = _screenHeight };
            frame.Items.AddRange(items);
            _gpuRenderer.Draw(frame);
            return _gpuRenderer.TakeCacheUse();
        }
        var problems = new List<string>();
        GpuRetainedRenderer.CacheFacts last = _gpuRenderer.TakeCacheUse();
        void Expect(string name, GpuRetainedRenderer.CacheFacts now, long creates, long createBytes, long updates,
                    long updateBytes, long recreates, long framePeak)
        {
            var got = (now.Textures.Creates - last.Textures.Creates, now.Textures.CreateBytes - last.Textures.CreateBytes,
                       now.Textures.Updates - last.Textures.Updates, now.Textures.UpdateBytes - last.Textures.UpdateBytes,
                       now.Recreates - last.Recreates, now.Textures.FramePeak, now.FramePeak);
            var expected = (creates, createBytes, updates, updateBytes, recreates, framePeak, framePeak);
            if (got != expected) problems.Add($"{name}={got}, expected {expected}");
            if (now.Textures.Trimmed != last.Textures.Trimmed || now.Masks != last.Masks)
                problems.Add($"{name}: a trim or a mask counted");
            last = now;
        }
        RgbaImage still = Image(8, 4), drawn = Image(4, 4);
        // A picture and a script-drawn surface, both new: two textures created, 128 + 64 bytes, all the frame's.
        Expect("created", Draw(Item(still, picture, false), Item(drawn, surface, true), Item(still, picture, false)),
               2, 192, 0, 0, 0, 192);
        // The picture as it is and the surface drawn again at its size: one update in place.
        Expect("updated", Draw(Item(still, picture, false), Item(Image(4, 4), surface, true)), 0, 0, 1, 64, 0, 192);
        // The surface at another size is a texture created: the frame's bytes are the picture's and its 256.
        Expect("resized", Draw(Item(still, picture, false), Item(Image(8, 8), surface, true)), 1, 256, 0, 0, 0, 384);
        // The picture dropped and drawn again: created again. The peak's span began inside the frame before.
        _gpuRenderer.ForgetStaticTextures();
        Expect("recreated", Draw(Item(still, picture, false)), 1, 128, 0, 0, 1, 384);
        Expect("alone", Draw(Item(still, picture, false)), 0, 0, 0, 0, 0, 128);
        return problems.Count == 0 ? "ok" : string.Join(",", problems);
    }

    private void RunSelfTestAndQuitOnFailure()
    {
        try
        {
            RunSelfTest();
        }
        catch (Exception exception) { FailSelfTest(exception); }
    }

    private void FailSelfTest(Exception exception)
    {
        GD.PushError($"SELFTEST FAILED: {exception}");
        GetTree().Quit(1);
    }

    private static byte[] BuildSelfTestPcmFormat()
    {
        var format = new byte[16];
        BinaryPrimitives.WriteUInt16LittleEndian(format.AsSpan(0, 2), 1); // PCM
        BinaryPrimitives.WriteUInt16LittleEndian(format.AsSpan(2, 2), 1); // mono
        BinaryPrimitives.WriteUInt32LittleEndian(format.AsSpan(4, 4), 8000);
        BinaryPrimitives.WriteUInt32LittleEndian(format.AsSpan(8, 4), 8000);
        BinaryPrimitives.WriteUInt16LittleEndian(format.AsSpan(12, 2), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(format.AsSpan(14, 2), 8);
        return format;
    }

    // Whether a loaded stream loops: an Ogg stream's flag, a wave's loop mode; null for any other stream.
    private static bool? SelfTestStreamLoops(AudioStream? stream) => stream switch
    {
        AudioStreamOggVorbis ogg => ogg.Loop,
        AudioStreamWav wav => wav.LoopMode != AudioStreamWav.LoopModeEnum.Disabled,
        _ => null,
    };

    // A looping wave's loop points, in frames; null for a stream that is no wave or does not loop.
    private static (int Begin, int End)? SelfTestWaveLoop(AudioStream? stream)
        => stream is AudioStreamWav { LoopMode: AudioStreamWav.LoopModeEnum.Forward } wav
            ? (wav.LoopBegin, wav.LoopEnd)
            : null;

    private static byte[] BuildSelfTestWave(params (string Id, byte[] Payload)[] chunks)
    {
        int length = 12 + chunks.Sum(chunk => 8 + chunk.Payload.Length + (chunk.Payload.Length & 1));
        var wave = new byte[length];
        Encoding.ASCII.GetBytes("RIFF").CopyTo(wave, 0);
        BinaryPrimitives.WriteInt32LittleEndian(wave.AsSpan(4, 4), length - 8);
        Encoding.ASCII.GetBytes("WAVE").CopyTo(wave, 8);
        int offset = 12;
        foreach ((string id, byte[] payload) in chunks)
        {
            Encoding.ASCII.GetBytes(id).CopyTo(wave, offset);
            BinaryPrimitives.WriteInt32LittleEndian(wave.AsSpan(offset + 4, 4), payload.Length);
            payload.CopyTo(wave, offset + 8);
            offset += 8 + payload.Length + (payload.Length & 1);
        }
        return wave;
    }

    // A deterministic synthesized scene: show-text, wait-for-input (exercises the suspend plumbing), a
    // nested call-script into a synthetic subroutine (exercises call-script handling), shared globals. Layout 0 is the
    // current layout; a build whose text lies in surfaces has none. Neither it nor one that copies its glyphs to the
    // screen has bounds or glyph objects to set.
    private static (Script, IScriptProvider) BuildSelfTestScene(OpcodeTable table, TextRules text)
    {
        int layout = text.DrawsIntoSurfaces ? 1 : 0;
        (int, Operand[]) ShowText(int s) => (0x6e, new[] { new Operand(0, layout), new Operand(2, s) });
        (int, Operand[]) Wait() => (0x72, new[] { new Operand(0, layout) });
        (int, Operand[]) CallScript(long id) => (0x3, new[] { new Operand(0, id) });
        (int, Operand[]) MovGG(int d, int s) => (0x55, new[] { new Operand(3, d), new Operand(3, s) });
        (int, Operand[]) MovGI(int d, long v) => (0x55, new[] { new Operand(3, d), new Operand(0, v) });
        (int, Operand[]) Exit() => (0x2, System.Array.Empty<Operand>());
        (int, Operand[])[] RetainedLayout() => text.DrawsIntoSurfaces ? []
            : text.CopiesGlyphCells ? [(0x76, new[] { new Operand(0, 0xffffff) })]   // the text's colour begins black
            : [
                (0x1c1, new[] { new Operand(0, 1), new Operand(0, 511), new Operand(0, 63) }),
                (0x213, new[] { new Operand(0, 1), new Operand(0, 700000), new Operand(0, 64) }),
            ];

        var callee = ScriptAssembler.Assemble(table, "SUBSCENE",
            new List<(int, Operand[])> { ShowText(0), MovGI(0x31, 42), Exit() }, new[] { "Sub" });
        var caller = ScriptAssembler.Assemble(table, "SELFTEST",
            [
                (0x70, new[]
                {
                    new Operand(0, 1), new Operand(0, 512), new Operand(0, 64),
                    new Operand(0, 0), new Operand(0, 0),
                }),
                (0x79, new[]
                {
                    new Operand(0, 1), new Operand(0, 1), new Operand(0, 1),
                }),
                (0x71, new[] { new Operand(0, 1) }),
                .. RetainedLayout(),
                ShowText(0),
                Wait(),
                ShowText(1),
                CallScript(5),
                MovGG(0x30, 0x31),
                Exit(),
            ],
            new[] { "Hello", "World" });
        return (caller, new ScriptMap(new Dictionary<long, Script> { [5] = callee }));
    }
}
