using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Persistence;

namespace Ome.Engine.Natives;

/// <summary>
/// The audio native (docs/superpowers/specs/2026-11-12-engine-layering-design.md §5.2, milestone 6): native's sound
/// manager of 13 channels (sound effects 0..9, BGM 11, voice 12), or 15 where the build has three voices (12 to 14),
/// or AGE 4.72's 37 (sound effects 0..31, BGM 33, voices 34 to 36; <see cref="AudioRules.SoundEffectChannels"/>),
/// and the engine state around it. It owns the retained BGM track and the BGM envelope (the op 0xc2 fade and the voice
/// duck with its release, run-state 0x200 and 0x4000), each voice that fast-forward holds back, the mute requests of
/// ops 0x1d5 and 0x2f7, delayed starts (ops 0x2bf, 0x2c0 and 0x2f5) and the mixer levels. Handlers call it with operands; it drives an <see cref="IAudioDevice"/> with commands, and the engine
/// tick (<see cref="EngineTick"/>) runs its timed work in <see cref="Service"/>.
/// </summary>
/// <remarks>
/// <para>The device contract of spec §6.2. The native holds every fact it answers: the level, the fade and its end,
/// and whether a channel plays, which it sets when it starts or stops a channel and clears when the device reports the
/// play ended. So no query waits on the device, and no device lag can disagree with it.</para>
/// <para>Time is the engine's <see cref="FrameClock"/>, so a fade, a delay and the duck release run at the clock's
/// speed. A fade advances only when the tick runs: native advances it in its main loop, which stops under a modal
/// dialog, and its period timer makes up the time on the first tick after (docs/engine-re.md, "A fade under the 終了
/// dialog stops, then catches up"). Computing the level from the elapsed time does the same.</para>
/// <para>Engine thread only (spec §5.1, rule 4): the options panel's mixer calls come as requests
/// (InputAndWaits.Invoke).</para>
/// </remarks>
public sealed partial class Audio : IFastForwardListener
{
    /// <summary>The most voices a build has: AGE 4.45D's three (docs/engine-re.md, "魔導巧殻 against 天秤のLa DEA。,
    /// triaged").</summary>
    public const int MaxVoices = 3;
    /// <summary>The most channels a build's sound manager has: AGE 4.72's 37, which a device that serves every build
    /// provides.</summary>
    public const int MaxChannelCount = AudioRules.MaxSoundEffectChannels + 2 + MaxVoices;

    /// <summary>The build's sound-effect channels, 0 to <see cref="SoundEffectChannelCount"/> - 1: ten through 4.60B,
    /// 32 in AGE 4.72 (<see cref="AudioRules.SoundEffectChannels"/>).</summary>
    public int SoundEffectChannelCount { get; }

    /// <summary>The BGM's channel, as a script names it: 11 through 4.60B, 33 (0x21) in AGE 4.72. The channel before it
    /// holds nothing.</summary>
    public int BgmChannel => SoundEffectChannelCount + 1;

    /// <summary>Voice 0's channel (12, or 34 in AGE 4.72); voice N plays on the channel N after it.</summary>
    public int VoiceChannel => SoundEffectChannelCount + 2;

    private readonly IAudioDevice _device;
    private readonly IAudioAssets _assets;
    private readonly FrameClock _clock;
    private readonly SkipAndAuto _skip;
    private readonly AudioMixerSettings _mixer;
    private readonly Sys4RegIniStore? _settings;
    private readonly TimelineLog? _timeline;
    private readonly bool _settleFadesAtOnce;
    private readonly bool _linearVolume;
    private readonly bool _linearMovieVolume;
    private readonly bool _switchesStartOver;
    // AudioRules.VolumeLimits: the game's limits, or none for a build without the rule.
    private readonly AudioVolumeLimits _volumeLimits;
    // Each mixer category's movie stream volume (AudioRules.LinearVolume, AudioRules.LinearMovieVolume), as float bits:
    // written on the engine thread, read on the front end's (MovieStreamVolumeDb).
    private readonly int[] _movieStreamDbBits = new int[AudioMixerSettings.CategoryCount];

    private readonly bool[] _playing = new bool[MaxChannelCount];
    private readonly int[] _playIds = new int[MaxChannelCount];
    private readonly int _voices;
    private int _lastPlayId;
    // Whether Service has anything to do besides taking the device's reports: a fade runs, a delayed start waits, or
    // the duck release is due. Read at every instruction boundary.
    private bool _timedWork;

    // Scene-lifetime state: op 0x9's reset rebuilds it (engine layering spec §5.1, rule 5).
    private sealed class Scene
    {
        public int DuckControl;                // op 0x1cf: bit 0 suppresses the duck and its release; 0x10000 one-shot
        // 3.35E's ctx+0x47010 at 0: a voice took the music down and nothing has armed its release since. A stop of the
        // music leaves it, and only op 0xbf under set:KeepMusicVolume reads it.
        public bool VoiceHoldsBgmLevel;
        public readonly DelayedStart?[] DelayedStarts;
        public readonly int[] VoiceMuteFlags = new int[MaxVoices];
        // AGE 4.48I's per-voice volume (ctx+0x14cb8[N] and +0x14cc4[N]): op 0x2ff arms the voice's next play at a scale
        // (bit 0), which the play promotes as it promotes a mute request; op 0x302 sets 0x10000 and applies its scale to
        // the voice playing. Ops 0x1bc and 0x2f6 clear the flags.
        public readonly int[] VoiceVolumeFlags = new int[MaxVoices];
        public readonly int[] VoiceVolumeScales = new int[MaxVoices];
        // message_skip_queued_voice_id/arg, one per voice: the last voice started while fast-forward ran, played when it
        // ends.
        public readonly VoiceStart?[] HeldVoices = new VoiceStart?[MaxVoices];
        // The voices of a message shown again that wait for the one before them (3.37C's ctx+0x66d40).
        public readonly Queue<long> ReplayedVoices = new();
        // Each voice's delayed start (ops 0x2c0 and 0x2f5; voice_schedule_delayed_playback@0x488480).
        public readonly ScheduledVoice?[] ScheduledVoices = new ScheduledVoice?[MaxVoices];
        // The BGM object's retained state, which scene_context_init_reset zeroes (4.38D 0x40c7f4, 4.33G 0x40c438, 4.24J
        // 0x40b513) while the stream plays on: what plays goes on, held if op 0xc1 held it; op 0xc0 then reads 0, a play
        // of the same track starts it again, and the Music route has no track to restart.
        public long BgmTrack;                  // +0x40c, EngineCtx.current_bgm_track_id: op 0xc0 and numbered saves
        public bool BgmPaused;                 // +0x410: op 0xc1's toggle; a start and a release clear it
        public int BgmStartMode;               // +0x414, EngineCtx.current_bgm_start_mode: 1 loops, 0 plays once

        public Scene(int soundEffects) => DelayedStarts = new DelayedStart?[soundEffects];
    }

    private Scene _scene;

    /// <param name="device">The sound output.</param>
    /// <param name="assets">Where sounds are found.</param>
    /// <param name="clock">The engine clock: fades and delays run on it.</param>
    /// <param name="skip">The skip and auto native: a fade under fast-forward ends at once, and a voice started under
    /// it is held until it ends.</param>
    /// <param name="mixer">The sound:* settings (SYS4REG.INI). The native applies them to the device now and on every
    /// change it makes; whoever loaded them persists them.</param>
    /// <param name="settings">SYS4REG.INI, for the voice duck settings read at each voice start; none uses native's
    /// registered defaults.</param>
    /// <param name="timeline">The timeline log, if one is kept.</param>
    /// <param name="settleFadesAtOnce">For a run whose clock nothing advances (a headless VM or tool): an op 0xc2 fade
    /// applies its endpoint at once, as under fast-forward, since on a standing clock it would never end.</param>
    /// <param name="rules">The engine build's audio rules, for its voices (<see cref="Voices"/>,
    /// <see cref="BackgroundVoices"/>); none is a build with one voice. The VM refuses a native whose voices are not its
    /// build's.</param>
    /// <param name="volumeLimits">The game's SYS4INI volume limits, which a build with the audio rule
    /// <see cref="AudioRules.VolumeLimits"/> applies; none is the registered 100 for every kind.</param>
    public Audio(IAudioDevice device, IAudioAssets assets, FrameClock clock, SkipAndAuto skip,
                 AudioMixerSettings mixer, Sys4RegIniStore? settings = null, TimelineLog? timeline = null,
                 bool settleFadesAtOnce = false, AudioRules? rules = null, AudioVolumeLimits? volumeLimits = null)
    {
        int voices = rules?.Voices ?? 1;
        ArgumentOutOfRangeException.ThrowIfLessThan(voices, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(voices, MaxVoices);
        _voices = voices;
        int soundEffects = rules?.SoundEffectChannels ?? AudioRules.ClassicSoundEffectChannels;
        ArgumentOutOfRangeException.ThrowIfLessThan(soundEffects, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(soundEffects, AudioRules.MaxSoundEffectChannels);
        SoundEffectChannelCount = soundEffects;
        _soundEffectNames = new string?[soundEffects];
        _soundEffectResourceIds = new long[soundEffects];
        _scene = new Scene(soundEffects);
        BackgroundVoices = rules?.BackgroundVoices ?? false;
        _linearVolume = rules?.LinearVolume ?? false;
        _linearMovieVolume = rules?.LinearMovieVolume ?? false;
        _volumeLimits = rules?.VolumeLimits == true ? volumeLimits ?? AudioVolumeLimits.None : AudioVolumeLimits.None;
        _bgmTrackList = rules?.BgmTrackList ?? false;
        _musicFromDisc = rules?.MusicFromDisc ?? false;
        _channelFades = rules?.ChannelFades ?? false;
        _switchesStartOver = rules?.SwitchesStartOver ?? false;
        _fades = new ChannelFade?[MaxChannelCount];
        _fadeSteppedAt = new long[MaxChannelCount];
        Array.Fill(_fadeSteppedAt, long.MinValue / 2);
        _device = device ?? throw new ArgumentNullException(nameof(device));
        _assets = assets ?? throw new ArgumentNullException(nameof(assets));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _skip = skip ?? throw new ArgumentNullException(nameof(skip));
        _mixer = mixer ?? throw new ArgumentNullException(nameof(mixer));
        _settings = settings;
        _timeline = timeline;
        _settleFadesAtOnce = settleFadesAtOnce;
        _skip.Listen(this);
        ApplyMixer(_mixer.Snapshot());
    }

    /// <summary>A native that plays nothing: no sounds, a silent device and a clock that stands still, so a script
    /// fade settles at once. Tests and tools that give the VM no audio native get one.</summary>
    public static Audio Silent(SkipAndAuto skip, AudioMixerSettings? mixer = null, AudioRules? rules = null)
        => new(new SilentAudioDevice(), NoAudioAssets.Instance, new FrameClock(), skip,
               mixer ?? new AudioMixerSettings(), settleFadesAtOnce: true, rules: rules);

    /// <summary>The engine build's <see cref="AudioRules.Voices"/>: how many voices it plays, each on its own channel
    /// from 12. AGE 4.45D has three; the builds before it one.</summary>
    public int Voices
    {
        get { return _voices; }
    }

    /// <summary>The engine build's <see cref="AudioRules.BackgroundVoices"/>: whether a delayed voice whose playback
    /// variant has bits 0 and 1 set is a background voice. AGE 4.45D's tick (<c>0x4a9dc0</c>) loops it, pauses it
    /// while another voice plays and starts it again its delay after they end, and no voice test counts it
    /// (<c>voice_any_playing@0x404c70</c>).</summary>
    public bool BackgroundVoices { get; }

    /// <summary>The sound manager's channels: 13, or 15 with three voices; 37 in AGE 4.72.</summary>
    public int ChannelCount => VoiceChannel + _voices;

    /// <summary>Op 0x1be: whether a channel plays (the sound effects, the BGM's and the voices'; any other channel is
    /// silent).</summary>
    public bool IsChannelPlaying(int channel)
        => (uint)channel < ChannelCount && _playing[channel];

    /// <summary>Whether a voice plays (op 0x1c4; ADV Auto waits for it, and the BGM duck's release for its end): the
    /// voice on channel 12, or with three voices any of them but a background voice (voice_any_playing@0x404c70).</summary>
    public bool IsVoicePlaying
    {
        get
        {
            for (int voice = 0; voice < _voices; voice++)
                if (_playing[VoiceChannel + voice] && !IsBackgroundVoice(voice)) return true;
            return false;
        }
    }

    /// <summary>The engine tick's audio step (spec §5.3, part 1). In native's order (engine_main_tick@0x411840): take
    /// the device's reports; the delayed sound effect and voice starts, unless the tick withholds them (an open statement
    /// block, EngineTick); the voice duck release (run-state 0x4000); then the BGM fade (run-state 0x200).</summary>
    public void Service(bool withholdDelayedStarts)
    {
        bool reported = _device.TryTakeEnded(out AudioChannelEnded ended);
        if (!reported && !_timedWork) return;
        while (reported)
        {
            ChannelEnded(ended);
            reported = _device.TryTakeEnded(out ended);
        }
        long now = _clock.NowMs;
        if (!withholdDelayedStarts)
        {
            ServiceDelayedSoundEffects(now);
            ServiceDelayedVoices(now);
        }
        ServiceDuckRelease();
        ServiceFade(now);
        ServiceChannelFades(now);
        UpdateTimedWork();
    }

    private void ChannelEnded(AudioChannelEnded ended)
    {
        if ((uint)ended.Channel >= MaxChannelCount || _playIds[ended.Channel] != ended.PlayId) return;   // an older play
        _playing[ended.Channel] = false;
    }

    private void UpdateTimedWork()
        => _timedWork = _fade != null || HasScheduledVoice() || HasDelayedSoundEffect() || DuckReleaseDue()
                        || _runningFades > 0;

    // ---- channels ----

    /// <summary>A channel's level in decibels, by the build's law (<see cref="AudioRules.LinearVolume"/>).</summary>
    private float Db(int basisPoints)
        => _linearVolume ? NativeAudioVolume.ToLinearDecibels(basisPoints) : NativeAudioVolume.ToDecibels(basisPoints);

    private void PlayChannel(int channel, bool loop, float volumeDb, AudioPlayRange? range = null)
    {
        int playId = ++_lastPlayId;
        _playIds[channel] = playId;
        _playing[channel] = true;
        if (range is { } over) _device.Play(channel, loop, volumeDb, playId, over);
        else _device.Play(channel, loop, volumeDb, playId);
    }

    private void StopChannel(int channel)
    {
        _playing[channel] = false;
        _device.Stop(channel);
    }

    private void UnloadChannel(int channel)
    {
        _playing[channel] = false;
        _device.Unload(channel);
    }

    // ---- scene ----

    /// <summary>scene_context_init_reset's audio part, at a root reload: the held and delayed voices go, the op 0x1cf
    /// control mask and the mute requests clear, delayed sound effect starts are cancelled
    /// (sfx_clear_scheduled_starts), and the BGM's retained track, pause flag and start mode are zeroed, all without
    /// stopping what plays or unloading a channel.</summary>
    public void ResetScene()
    {
        _scene = new(SoundEffectChannelCount);
        UpdateTimedWork();
    }
}
