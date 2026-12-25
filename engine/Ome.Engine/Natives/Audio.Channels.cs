using Ome.Engine.Devices;
using Ome.Engine.Model;

namespace Ome.Engine.Natives;

/// <summary>
/// AGE 4.72's music route and the channel work of its XAudio2 wrapper (docs/engine-re.md, "天結いキャッスルマイスター
/// against 封緘のグラセスタ, triaged"): a BGM track names its file through the catalog's track list
/// (<see cref="AudioRules.BgmTrackList"/>), a channel fades in and out (ops 0x35b, 0x35f and 0x360) and the BGM keeps a
/// play range (ops 0x35c and 0x35d) (<see cref="AudioRules.ChannelFades"/>). A channel is a kind and a number: kind 0 the
/// sound effect n, 1 the BGM, 2 the voice n. Native keeps a fade and the range on the channel's XAudio2 object, which a
/// scene reset and a save leave alone; so does the port.
/// </summary>
public sealed partial class Audio
{
    // xa2info_fade_tick@0x53a900 steps a fade at most once every 101 ms.
    private const long FadeStepMs = 101;

    /// <summary>A channel's running fade: in from silence, or out to it, over <see cref="DurationMs"/> to
    /// <see cref="EndMs"/> (xa2info_fade_in_begin@0x53a370, xa2info_fade_out_begin@0x53a4a0).</summary>
    private sealed record ChannelFade(bool Out, long DurationMs, long EndMs);

    private readonly bool _bgmTrackList;
    private readonly bool _musicFromDisc;
    private readonly bool _channelFades;
    private readonly ChannelFade?[] _fades;
    // The last step of each channel's fade: a fade's begin leaves it, so its first step waits out the 101 ms.
    private readonly long[] _fadeSteppedAt;
    private int _runningFades;
    private AudioPlayRange? _bgmPlayRange;   // ops 0x35c and 0x35d; null until one runs

    // ---- the music route ----

    // xa2_bgm_route_play@0x4eabb0: a track below 0x1000000 is the catalog list's entry n − 2; track l << 24 | k is entry
    // k of sound list l, which must hold a file. Native's bound lets k be one past the list's end, which reads beyond
    // it; the port takes only an entry the list has. The file is found, not read (BgmSoundOf). On a build whose music is
    // the disc's (AudioRules.MusicFromDisc) a track is the disc's of that number.
    private AudioSource? BgmSource(long trackId)
    {
        if (_musicFromDisc) return _assets.DiscTrack(trackId);
        if (!_bgmTrackList) return _assets.Bgm(trackId);
        int track = unchecked((int)trackId);
        if ((track & unchecked((int)0xff000000)) == 0)
        {
            IReadOnlyList<int> files = _assets.BgmTrackFiles;
            int index = track - 2;
            return index >= 0 && index < files.Count ? _assets.BgmFile(files[index]) : null;
        }
        int list = track >> 24, entry = track & 0xffffff;
        if (list < 1 || list > _soundLists.Count || entry < 1) return null;
        List<int> entries = _soundLists[list - 1];
        return entry < entries.Count && entries[entry] != 0 ? _assets.BgmFile(entries[entry]) : null;
    }

    // ---- the BGM's play range ----

    /// <summary>Op 0x35c (xa2_channel_set_play_range on channel 0x21): the BGM's first pass, from
    /// <paramref name="startMs"/> for <paramref name="lengthMs"/> (0 to the data's end), at its next play of a PCM wave
    /// (xa2info_stream_begin_with_loop_points@0x53dbb0). An xWMA track plays its whole buffer.</summary>
    public void SetBgmPlayRange(int startMs, int lengthMs)
    {
        if (!_channelFades) return;
        AudioPlayRange range = _bgmPlayRange ?? default;
        _bgmPlayRange = range with { StartMs = startMs, LengthMs = lengthMs };
    }

    /// <summary>Op 0x35d (xa2_channel_set_loop_range on channel 0x21): the BGM's loop, from
    /// <paramref name="startMs"/> for <paramref name="lengthMs"/> (0 to the data's end). Native keeps the count only
    /// until the play, which sets its own from the play's loop flag.</summary>
    public void SetBgmLoopRange(int startMs, int lengthMs)
    {
        if (!_channelFades) return;
        AudioPlayRange range = _bgmPlayRange ?? default;
        _bgmPlayRange = range with { LoopStartMs = startMs, LoopLengthMs = lengthMs };
    }

    // Native streams only a PCM wave, and reads the range at the stream's start; an xWMA buffer and an Ogg file play
    // whole.
    private AudioPlayRange? BgmPlayRange(BgmSound sound)
        => sound.Encoding == AudioEncoding.Wave ? _bgmPlayRange : null;

    // ---- fades ----

    /// <summary>The channel of a kind and a number (ops 0x35b to 0x360): kind 0 the sound effect n, 1 the BGM, 2 the
    /// voice n; null for any other, or a number below 0, which the ops ignore.</summary>
    public int? FadeChannel(int kind, int number)
    {
        if (number < 0) return null;
        int channel = kind switch
        {
            0 => number,
            1 => BgmChannel,
            2 => VoiceChannel + number,
            _ => -1,
        };
        // xa2_channel_index_valid@0x53ad20 takes any channel below 0x25, the sound manager's count.
        return channel >= 0 && channel < ChannelCount ? channel : null;
    }

    /// <summary>Op 0x35f: with the channel playing, <paramref name="durationMs"/> not 0 and no fade running, the
    /// channel goes silent at once and rises to its level, linear in amplitude, over that many milliseconds
    /// (xa2info_fade_in_begin@0x53a370).</summary>
    public void FadeInChannel(int kind, int number, int durationMs) => BeginFade(kind, number, durationMs, fadeOut: false);

    /// <summary>Op 0x360: as op 0x35f, falling from the channel's level to silence, where it stays, playing, until its
    /// next play (xa2info_fade_out_begin@0x53a4a0).</summary>
    public void FadeOutChannel(int kind, int number, int durationMs) => BeginFade(kind, number, durationMs, fadeOut: true);

    /// <summary>Op 0x35b: a running fade ends at once with the channel at its level, and the channel's effect (ops
    /// 0x358 and 0x35a) goes (xa2_channel_clear_effect_and_fade@0x5046b0 of AGE 4.85Q). 4.72's also turns off an
    /// effect on the playing voice, which no op of 4.72 or 4.82J applies.</summary>
    public void CancelChannelFade(int kind, int number)
    {
        if (!_channelFades || FadeChannel(kind, number) is not int channel) return;
        ClearEffectAndFade(channel);
    }

    private void BeginFade(int kind, int number, int durationMs, bool fadeOut)
    {
        if (!_channelFades || FadeChannel(kind, number) is not int channel) return;
        if (durationMs == 0 || _fades[channel] is not null || !_playing[channel]) return;
        long now = _clock.NowMs;
        // A duration is native's unsigned count of milliseconds.
        long duration = (uint)durationMs;
        _timeline?.Event("channel-fade", new()
        {
            ["channel"] = channel, ["fade"] = fadeOut ? "out" : "in", ["duration_ms"] = duration,
        });
        _fades[channel] = new ChannelFade(fadeOut, duration, now + duration);
        _runningFades++;
        if (!fadeOut) _device.SetVolume(channel, Db(0));
        UpdateTimedWork();
    }

    private void EndFade(int channel)
    {
        _fades[channel] = null;
        _runningFades--;
    }

    // xa2info_fade_tick@0x53a900, from the sound thread's tick: a channel that stopped loses its fade; otherwise, once
    // 101 ms have passed since the last step, the channel gets its level times the elapsed (in) or the remaining (out)
    // share of the duration, and at the end its level (in) or silence (out).
    private void ServiceChannelFades(long now)
    {
        if (_runningFades == 0) return;
        for (int channel = 0; channel < MaxChannelCount; channel++)
        {
            if (_fades[channel] is not { } fade) continue;
            if (!_playing[channel])
            {
                EndFade(channel);
                continue;
            }
            if (now - _fadeSteppedAt[channel] < FadeStepMs) continue;
            _fadeSteppedAt[channel] = now;
            double share;
            if (now >= fade.EndMs)
            {
                share = fade.Out ? 0 : 1;
                EndFade(channel);
            }
            else
            {
                long remaining = fade.EndMs - now;
                share = (double)(fade.Out ? remaining : fade.DurationMs - remaining) / fade.DurationMs;
            }
            _device.SetVolume(channel, share <= 0 ? Db(0) : ChannelDb(channel) + (float)(20 * Math.Log10(share)));
        }
    }

    // A channel's own volume: the BGM's level, a voice's (its scale with it), a sound effect's full level.
    private float ChannelDb(int channel)
    {
        if (channel == BgmChannel) return Db(_bgmChannelLevel);
        if (channel >= VoiceChannel) return VoiceChannelDb(channel - VoiceChannel);
        return Db(FullLevel);
    }
}
