namespace Ome.Engine.Natives;

/// <summary>
/// The audio rules an engine build gives the audio native (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3). The builds that differ are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>.
/// </summary>
/// <param name="PlayComparesStartMode">Whether op 0xbf keeps the retained track's stream only when the retained start
/// mode is also its own (1). 4.33G's <c>bgm_play_track@0x469e90</c> and 4.38D's <c>@0x4763e0</c> compare the track
/// and the start mode; 4.24J's <c>@0x464750</c> compares the track alone (docs/engine-re.md, "The retained start mode,
/// the scene reset and the Music route"; <see cref="Audio.PlayBgm"/>).</param>
/// <param name="ZeroFadeClearsTrack">Whether an op 0xc2 fade to zero clears the retained track when it is armed, while
/// the music still fades out. 4.24N's <c>bgm_fade_arm@0x465220</c>, 4.33G's <c>@0x469f80</c> and 4.38D's
/// <c>@0x4764d0</c> do; 4.24J's <c>@0x464830</c> leaves it to the fade's end (docs/engine-re.md, "BGM fades run in the
/// background"; <see cref="Audio.FadeBgm"/>).</param>
/// <param name="Voices">How many voices the build plays, each on its own channel from 12, so its sound manager has
/// 12 + <paramref name="Voices"/> channels. AGE 4.45D has three (ctx+0x14c68[3], the voice facade's per-voice arrays,
/// ops 0x2f4 to 0x2f8); the builds before it one (docs/engine-re.md, "魔導巧殻 against 天秤のLa DEA。, triaged";
/// <see cref="Audio.Voices"/>).</param>
/// <param name="SoundEffectChannels">How many sound-effect channels the build's sound manager has, 0 to n - 1. A script
/// names the BGM's channel n + 1 and voice N's n + 2 + N; channel n holds nothing. The builds through 4.60B have ten
/// (the sound manager's 13 or 15 channels); AGE 4.72's XAudio2 manager has 32 (its 37 channels, the BGM at 0x21 and the
/// voices from 0x22; docs/engine-re.md, "天結いキャッスルマイスター against 封緘のグラセスタ, triaged").</param>
/// <param name="LinearVolume">Whether a level is XAudio2's linear amplitude, as in AGE 4.72, where the builds before it
/// give DirectSound and DirectShow an attenuation of 10 dB a halving (<see cref="Model.NativeAudioVolume"/>). 4.72's
/// source voice gets master × level / 10⁸ (xa2info_set_volume@0x53d8d0; a voice op 0x302 scaled gets scale × level /
/// 10⁸, without the master) and its mastering voice master / 10⁴ as well (xa2_set_master_volume@0x53d430), so the
/// master counts twice. Its movies keep DirectShow's curve with the master once (docs/engine-re.md,
/// "天結いキャッスルマイスター against 封緘のグラセスタ, triaged").</param>
/// <param name="BgmTrackList">Whether a BGM track names its file through the catalog's BGM track list and the sound
/// lists, as AGE 4.72's music route does (xa2_bgm_route_play@0x4eabb0): track n below 0x1000000 is the list's entry
/// n − 2, and track l &lt;&lt; 24 | k entry k of sound list l (ops 0x1d7 and 0x1d8). The builds before it name track n's file
/// BGMnnn.OGG (docs/asset-resolution-re.md, "BGM").</param>
/// <param name="ChannelFades">Whether a channel's fade and play range run as AGE 4.72's XAudio2 wrapper runs them (ops
/// 0x35b to 0x360; <see cref="Audio.FadeInChannel"/>). Without it those ops do nothing, as native's do without
/// XAudio2.</param>
/// <param name="LinearMovieVolume">Under <paramref name="LinearVolume"/>, whether a movie's level is a linear amplitude
/// too, as in AGE 4.82J: movie_put_volume@0x4a0b00 gives Media Foundation's media engine v / 10⁴, v being the route's
/// volume × master / 10⁴, and 0 for v at 0 or below, where 4.72's movie_put_volume@0x4e2fb0 gave DirectShow its
/// attenuation curve. The master still counts once (docs/engine-re.md, "封緘のグラセスタ against 天冥のコンキスタ,
/// triaged"; <see cref="Audio.MovieStreamVolumeDb"/>).</param>
/// <param name="VolumeLimits">Whether the build gives each kind of source voice its SYS4INI volume limit
/// (<see cref="Model.AudioVolumeLimits"/>), as AGE 4.85Q's XAudio2 channels do: a sound effect's, the BGM's and a
/// voice's level times its percent, a voice op 0x302 scaled included. Its movies, which Media Foundation plays, take
/// none. The builds before it read no such keys.</param>
/// <param name="BackgroundVoices">Whether a delayed voice whose playback variant has bits 0 and 1 set is a background
/// voice: AGE 4.45D's tick (0x4a9dc0) loops it, pauses it while another voice plays and starts it again its delay
/// after they end, and voice_any_playing@0x404c70 does not count it. The tick of 4.43B and before (4.43B 0x4a9110,
/// 4.24J voice_tick_delayed_playback@0x4884d0) starts it as any other (<see cref="Audio.BackgroundVoices"/>).</param>
/// <param name="MusicFromDisc">Whether a BGM track is a track of the game's compact disc, by its number there, as in AGE
/// 0.87D (cd_play_track@0x41d960): from its start to the next track's. The port takes it from the disc's image or from
/// files ripped from it, beside the game, and never from a drive (<see cref="DiscMusic"/>).</param>
/// <param name="SwitchesStartOver">Whether turning the music or the sound effects on starts them over even when they are
/// on, as in AGE 0.87D, where the scripts (ops 0xbb and 0xbc) and the menu bar choose what plays each: a disc or MIDI files,
/// DirectSound or waveOut. The music's (set_music_mode@0x405b30) stops the old one and starts the retained track on the new
/// one from its beginning, looping whatever started it. The effects' (set_sound_mode@0x405d20) releases every channel and
/// loads the sounds they held again, without starting them. The builds after it do nothing when the switch is where it
/// was, and start the music with its retained start mode (<see cref="Audio.TrySetRouteEnabled"/>).</param>
public sealed record AudioRules(bool PlayComparesStartMode, bool ZeroFadeClearsTrack = false, int Voices = 1,
                                bool BackgroundVoices = false,
                                int SoundEffectChannels = AudioRules.ClassicSoundEffectChannels,
                                bool LinearVolume = false,
                                bool BgmTrackList = false,
                                bool ChannelFades = false,
                                bool LinearMovieVolume = false,
                                bool VolumeLimits = false,
                                bool MusicFromDisc = false,
                                bool SwitchesStartOver = false)
{
    /// <summary>The sound-effect channels of every build through 4.60B.</summary>
    public const int ClassicSoundEffectChannels = 10;

    /// <summary>The most sound-effect channels a build has: AGE 4.72's.</summary>
    public const int MaxSoundEffectChannels = 32;
}
