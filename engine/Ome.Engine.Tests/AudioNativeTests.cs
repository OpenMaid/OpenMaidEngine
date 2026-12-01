using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Xunit;

/// <summary>
/// The audio native over a recording device and a stepped clock, without Godot (engine layering spec §5.2 and §6.2,
/// milestone 6): the BGM envelope, the voice duck and its release, delayed starts, the voice that fast-forward holds
/// back, the mixer routes and a numbered load.
/// </summary>
public class AudioNativeTests
{
    private static string Volume(int basisPoints)
        => $"volume 11 {RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(basisPoints))}";

    [Fact]
    public void AFadeMovesInWholeStepsAndCommitsItsTarget()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(5000, 500);   // under a second: 10 steps of 10 points
        rig.Device.Commands.Clear();

        rig.Advance(49);
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));   // the first step is not due yet
        rig.Advance(1);
        Assert.Equal([Volume(9500)], rig.Device.CommandsStartingWith("volume 11"));
        rig.Advance(450);
        Assert.Equal(Volume(5000), rig.Device.CommandsStartingWith("volume 11")[^1]);
        Assert.Equal(5, rig.Audio.CurrentBgmTrack);   // a target above zero keeps the track

        rig.Device.Commands.Clear();
        rig.Advance(1000);
        Assert.Empty(rig.Device.Commands);   // the fade is over: the tick sends nothing
    }

    /// <summary>AGE 4.43B's op 0xc2 with a fade running calls bgm_fade_transfer_volume@0x417b90 with
    /// set:TransferMusicVolume: 1 starts the new fade from the level mixed so far, 2 from the old target, and 0 (older
    /// builds, and a catalog without the key) from the committed level.</summary>
    [Theory]
    [InlineData(0, 10000)]   // from the committed full level to full: the level the first fade had reached is lost
    [InlineData(1, 8800)]    // from 7600, the first fade's 30 points: (50 × 7600 + 50 × 10000) / 100
    [InlineData(2, 6000)]    // from the first fade's target, 2000
    public void ASecondFadeStartsWhereTransferMusicVolumeSays(int mode, int levelHalfway)
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(2000, 1000);                  // 100 steps of one point, one each 10 ms
        rig.Advance(300);
        Assert.Equal(Volume(7600), rig.Device.CommandsStartingWith("volume 11")[^1]);

        rig.Audio.FadeBgm(10000, 1000, transferMode: mode);
        rig.Advance(500);
        Assert.Equal(Volume(levelHalfway), rig.Device.CommandsStartingWith("volume 11")[^1]);
        rig.Advance(500);
        Assert.Equal(Volume(10000), rig.Device.CommandsStartingWith("volume 11")[^1]);
    }

    [Fact]
    public void ThePauseToggleHoldsThePlayingTrackAndAStartOrAStopClearsIt()
    {
        // Op 0xc1 (bgm object +0x410): the backend holds channel 11 where it is, and plays it on.
        var rig = new AudioRig();
        rig.Audio.ToggleBgmPause();                     // nothing plays: the flag flips and the device hears nothing
        Assert.True(rig.Audio.BgmPaused);
        Assert.Empty(rig.Device.CommandsStartingWith("pause"));
        rig.Audio.ToggleBgmPause();

        rig.Audio.PlayBgm(5);
        rig.Audio.ToggleBgmPause();
        rig.Audio.ToggleBgmPause();
        rig.Audio.ToggleBgmPause();
        Assert.Equal(["pause 11", "resume 11", "pause 11"],
            rig.Device.Commands.Where(command => command is "pause 11" or "resume 11"));

        rig.Audio.PlayBgm(5);                           // the identical request keeps the stream, and the hold
        Assert.True(rig.Audio.BgmPaused);
        rig.Audio.PlayBgm(6);                           // another track starts unheld
        Assert.False(rig.Audio.BgmPaused);

        rig.Audio.ToggleBgmPause();
        rig.Audio.StopBgm();                            // the release clears it
        Assert.False(rig.Audio.BgmPaused);
    }

    /// <summary>4.24J keeps the retained track until a fade to zero ends; 4.24N's, 4.33G's and 4.38D's arm clears it
    /// at once, and the music fades on (AudioRules.ZeroFadeClearsTrack).</summary>
    [Theory]
    [InlineData(false, 5)]
    [InlineData(true, 0)]
    public void AFadeToZeroClearsTheRetainedTrackWhenItEndsOrWhereTheBuildSaysWhenItIsArmed(bool atArm, long during)
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(0, 1000, zeroTargetClearsTrack: atArm);
        rig.Advance(500);
        Assert.Equal(during, rig.Audio.CurrentBgmTrack);
        Assert.Equal(Volume(5000), rig.Device.CommandsStartingWith("volume 11")[^1]);   // the fade goes on
        Assert.True(rig.Device.IsLoaded(ClassicChannels.Bgm));
        rig.Advance(500);
        Assert.Equal(0, rig.Audio.CurrentBgmTrack);
        Assert.False(rig.Device.IsLoaded(ClassicChannels.Bgm));

        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(1, 1000, zeroTargetClearsTrack: true);   // only a target of zero
        Assert.Equal(5, rig.Audio.CurrentBgmTrack);
    }

    private static readonly string Silent = RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(0));

    [Fact]
    public void OpC3SetsTheTrackAndAFadeArmedOnASilentChannelStartsItFromSilence()
    {
        // 魔導巧殻's SC0000@0x50aa: stop-bgm, restart-bgm-loop 0, set-bgm-track 2, fade-bgm 10000 over 5000 ms.
        // bgm_fade_arm finds channel 11 silent and a track retained: it plays the track at volume 0, and the fade rises.
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.StopBgm();
        rig.Audio.RestartBgm(0, 1);
        rig.Device.Commands.Clear();

        rig.Audio.SetBgmTrack(2);
        Assert.Empty(rig.Device.Commands);
        Assert.Equal(2, rig.Audio.CurrentBgmTrack);

        rig.Audio.FadeBgm(10000, 5000);
        Assert.Equal(["load 11 Music bgm:2", $"play 11 bgm:2 loop {Silent}"], rig.Device.Commands);
        rig.Advance(2500);
        Assert.Equal(Volume(5000), rig.Device.CommandsStartingWith("volume 11")[^1]);
        rig.Advance(2500);
        Assert.Equal(Volume(10000), rig.Device.CommandsStartingWith("volume 11")[^1]);
    }

    [Fact]
    public void OpC3EndsARunningFadeBeforeItSetsTheTrack()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(0, 1000);
        rig.Advance(500);

        rig.Audio.SetBgmTrack(7);   // the fade to zero ends: the source goes and the track clears, then 7 is set
        Assert.False(rig.Device.IsLoaded(ClassicChannels.Bgm));
        Assert.Equal(7, rig.Audio.CurrentBgmTrack);
    }

    [Fact]
    public void TheFadesArmStartsTheTrackAgainOnlyWhenTheChannelIsSilentOrTheLevelIsZero()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();
        rig.Audio.FadeBgm(5000, 1000);   // playing at a level above zero: the arm starts nothing
        Assert.Empty(rig.Device.CommandsStartingWith("play"));

        // Op 0xc1's hold stops the buffer, whose playing flag clears: the arm plays the track again, silent, and the
        // pause flag stays.
        rig.Audio.ToggleBgmPause();
        rig.Device.Commands.Clear();
        rig.Audio.FadeBgm(10000, 1000);
        Assert.Equal(["load 11 Music bgm:5", $"play 11 bgm:5 loop {Silent}"], rig.Device.Commands);
        Assert.True(rig.Audio.BgmPaused);

        // A track played once that has run out: so does the duck's release, which arms a fade to full.
        rig.Audio.RestartBgm(6, 0);
        rig.Audio.PlayVoice(10);
        rig.Audio.ArmVoiceBgmDuckRelease();
        rig.Device.End(ClassicChannels.Bgm);
        rig.Device.End(ClassicChannels.Voice);
        rig.Device.Commands.Clear();
        rig.Advance(0);
        Assert.Equal(["load 11 Music bgm:6", $"play 11 bgm:6 once {Silent}"], rig.Device.CommandsStartingWith("load").Concat(rig.Device.CommandsStartingWith("play")));
        rig.Advance(1000);
        Assert.Equal(Volume(10000), rig.Device.CommandsStartingWith("volume 11")[^1]);
    }

    [Fact]
    public void AFadeArmedAgainPartWayStartsFromTheCommittedLevel()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(0, 1000);
        rig.Advance(500);
        Assert.Equal(Volume(5000), rig.Device.CommandsStartingWith("volume 11")[^1]);

        rig.Audio.FadeBgm(2000, 1000);   // from 10000, the level last committed, not the 5000 the channel plays at
        rig.Advance(500);
        Assert.Equal(Volume(6000), rig.Device.CommandsStartingWith("volume 11")[^1]);
    }

    [Fact]
    public void ADuckDropsToTheSettingAndItsReleaseFadesToFullOverASecond()
    {
        string path = Path.Combine(Path.GetTempPath(), $"ome-audio-{Guid.NewGuid():N}", "SYS4REG.INI");
        try
        {
            var settings = new Sys4RegIniStore(path, defaultMusicRouteValue: 2);
            settings.SaveInt("sound", "MusicFadeOnVoicePlayingVolume", 0);   // 0 reads as 100 basis points
            var rig = new AudioRig(settings: settings);
            rig.Audio.PlayBgm(5);
            rig.Device.Commands.Clear();

            rig.Audio.PlayVoice(10);
            Assert.Equal([Volume(100)], rig.Device.CommandsStartingWith("volume 11"));
            rig.Audio.ArmVoiceBgmDuckRelease();
            rig.Device.End(ClassicChannels.Voice);
            rig.Advance(0);   // the end is reported and the release starts: 100 steps of one point
            rig.Advance(10);
            Assert.Equal(Volume(NativeAudioVolume.InterpolateFade(100, 10000, 1)),
                         rig.Device.CommandsStartingWith("volume 11")[^1]);
            rig.Advance(990);
            Assert.Equal(Volume(10000), rig.Device.CommandsStartingWith("volume 11")[^1]);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
        }
    }

    [Fact]
    public void TheDuckNeedsARetainedTrackAndItsArmStartsATrackThatRanOutAtTheDuckLevel()
    {
        // voice_bgm_duck_begin (the settings' default: on, 50 %): no retained track, no duck.
        var rig = new AudioRig();
        rig.Audio.PlayVoice(10);
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();
        rig.Audio.FadeBgm(10000, 0);   // the level is still full: the voice ducked nothing
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));

        // It arms a fade and ticks it to its end, after the arm's restarts: a track played once that has run out plays
        // again from its start, at the duck level.
        rig.Audio.RestartBgm(6, 0);
        rig.Device.End(ClassicChannels.Bgm);
        rig.Tick.Service();
        rig.Device.Commands.Clear();
        rig.Audio.PlayVoice(11);
        Assert.Equal(["load 11 Music bgm:6", $"play 11 bgm:6 once {Silent}", Volume(5000)],
            rig.Device.Commands.Where(command => command.Split(' ')[1] == "11"));
    }

    [Fact]
    public void TheDuckReleaseWaitsUntilTheVoiceEndsAndTheReleaseIsArmed()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayVoice(10);
        rig.Device.Commands.Clear();

        rig.Device.End(ClassicChannels.Voice);
        rig.Advance(2000);
        Assert.Empty(rig.Device.Commands);   // ended, but not armed: BGM stays ducked between lines

        rig.Audio.ArmVoiceBgmDuckRelease();
        rig.Advance(0);
        rig.Advance(1000);
        Assert.Equal(Volume(10000), rig.Device.CommandsStartingWith("volume 11")[^1]);
    }

    [Fact]
    public void AVoiceDoesNotDuckWhileAFadeRuns()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(8000, 1000);
        rig.Device.Commands.Clear();

        rig.Audio.PlayVoice(10);
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));
        rig.Audio.ArmVoiceBgmDuckRelease();
        rig.Device.End(ClassicChannels.Voice);
        rig.Advance(3000);
        Assert.Equal(Volume(8000), rig.Device.CommandsStartingWith("volume 11")[^1]);   // no duck, so no release to full
    }

    [Fact]
    public void ControlBitZeroSuppressesTheDuckAndTheOneShotBitClearsTheMaskAtTheNextArm()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();

        rig.Audio.SetVoiceBgmDuckControl(0x10001);
        rig.Audio.PlayVoice(10);
        Assert.Empty(rig.Device.CommandsStartingWith("volume 11"));   // bit 0: no duck
        rig.Audio.ArmVoiceBgmDuckRelease();                             // 0x10000: the mask clears here

        rig.Audio.PlayVoice(11);
        Assert.Equal([Volume(5000)], rig.Device.CommandsStartingWith("volume 11"));
    }

    [Fact]
    public void DelayedStartsWaitWhileAStatementBlockIsOpen()
    {
        var rig = new AudioRig();
        rig.Audio.LoadSoundEffect(40, 2);
        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        rig.Audio.ScheduleVoicePlayback(10, 0, 100);
        rig.Tick.OpenStatementBlock();
        rig.Advance(500);
        Assert.Empty(rig.Device.CommandsStartingWith("play"));

        rig.Tick.CloseStatementBlock();
        rig.Advance(0);   // the sound effect was due; the voice's delay starts counting now
        Assert.Equal(["play 2 sfx:40 once 0.0dB"], rig.Device.CommandsStartingWith("play"));
        rig.Advance(99);
        Assert.Empty(rig.Device.CommandsStartingWith("play 12"));
        rig.Advance(1);
        Assert.Equal([(10L, false)], rig.Device.Voices);
    }

    [Fact]
    public void OneDelayedStartWaitsPerChannelAndALoadCancelsIt()
    {
        var rig = new AudioRig();
        rig.Audio.LoadSoundEffect(40, 2);
        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        rig.Audio.ScheduleSoundEffectStart(2, 1, 300);   // replaces the first
        rig.Advance(200);
        Assert.Empty(rig.Device.CommandsStartingWith("play"));
        rig.Advance(100);
        Assert.Equal(["play 2 sfx:40 loop 0.0dB"], rig.Device.CommandsStartingWith("play"));

        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        rig.Audio.LoadSoundEffect(41, 2);
        rig.Advance(500);
        Assert.Single(rig.Device.CommandsStartingWith("play"));
    }

    [Fact]
    public void FastForwardHoldsTheLastVoiceBackAndPlaysItWhenItEnds()
    {
        var rig = new AudioRig();
        rig.Audio.PlayVoice(9);
        rig.Device.Commands.Clear();
        rig.Device.Plays.Clear();

        rig.Skip.SetScriptFastForward(true);
        rig.Audio.PlayVoice(10);
        rig.Audio.PlayVoice(11);
        Assert.Equal(["stop 12"], rig.Device.Commands);   // the first held voice stops the one that played
        Assert.False(rig.Audio.IsVoicePlaying);

        rig.Skip.SetScriptFastForward(false);
        Assert.Equal([(11L, false)], rig.Device.Voices);   // the last one, once
        Assert.True(rig.Audio.IsVoicePlaying);
    }

    [Fact]
    public void ResetMessageVoiceStateDropsTheHeldVoice()
    {
        var rig = new AudioRig();
        rig.Skip.SetScriptFastForward(true);
        rig.Audio.PlayVoice(10);
        rig.Audio.ResetMessageVoiceState();
        rig.Skip.SetScriptFastForward(false);
        Assert.Empty(rig.Device.Voices);
    }

    [Fact]
    public void AnEndReportOfAnEarlierPlayLeavesTheChannelPlaying()
    {
        var rig = new AudioRig();
        rig.Audio.PlayVoice(10);
        rig.Device.End(ClassicChannels.Voice);   // reported, but not yet taken
        rig.Audio.PlayVoice(11);
        rig.Tick.Service();
        Assert.True(rig.Audio.IsVoicePlaying);   // the report was of voice 10

        rig.Device.End(ClassicChannels.Voice);
        rig.Tick.Service();
        Assert.False(rig.Audio.IsVoicePlaying);
    }

    [Fact]
    public void TheMusicRouteStopsTheBgmAndTurningItOnStartsTheRetainedTrackAgainAtFullLevel()
    {
        // sound_set_music_route_enabled: bgm_stop_release, then bgm_force_play_track(0, +0x414) on the new route.
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(5000, 0);
        rig.Audio.ToggleBgmPause();
        rig.Device.Commands.Clear();

        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, false));
        Assert.Equal(["stop 11", "bus-mute Music True"], rig.Device.Commands);
        Assert.False(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
        Assert.False(rig.Audio.BgmPaused);

        rig.Device.Commands.Clear();
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB", "bus-mute Music False"], rig.Device.Commands);
        Assert.True(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
    }

    [Fact]
    public void APlayOfTheRetainedTrackKeepsItsStreamUnlessTheBuildAlsoComparesTheStartMode()
    {
        var rig = new AudioRig();
        rig.Audio.RestartBgm(5, 0);                     // op 0xb9: once
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(5);                           // 4.24J: the track alone decides, and the stream goes on
        Assert.Empty(rig.Device.Commands);
        // The play left the start mode at 1, which the Music route restarts the track with.
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, false));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        Assert.Equal("play 11 bgm:5 loop 0.0dB", rig.Device.CommandsStartingWith("play")[^1]);

        var later = new AudioRig();
        later.Audio.RestartBgm(5, 0);
        later.Device.Commands.Clear();
        later.Audio.PlayBgm(5, comparesStartMode: true);   // 4.33G and 4.38D: the start mode differs, so it starts again
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB"], later.Device.Commands);
        later.Device.Commands.Clear();
        later.Audio.PlayBgm(5, comparesStartMode: true);   // now both match
        Assert.Empty(later.Device.Commands);
    }

    [Fact]
    public void PlayingTrackZeroStartsTheRetainedTrackAgainAndWithNoneReleasesTheSource()
    {
        // bgm_play_track with track 0, as Arterial's DEBUGADV2 plays it.
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(0);
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(5, rig.Audio.CurrentBgmTrack);

        rig.Audio.StopBgm();
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(0);
        Assert.Equal(["unload 11"], rig.Device.Commands);
        Assert.Equal(0, rig.Audio.CurrentBgmTrack);
    }

    [Fact]
    public void ARootReloadZeroesTheRetainedTrackPauseAndStartModeAndLeavesTheStream()
    {
        // scene_context_init_reset zeroes the BGM object's +0x40c, +0x410 and +0x414 and calls no backend.
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.ToggleBgmPause();
        rig.Device.Commands.Clear();
        rig.Audio.ResetScene();
        Assert.Empty(rig.Device.Commands);              // the stream stays, held
        Assert.Equal(0, rig.Audio.CurrentBgmTrack);
        Assert.False(rig.Audio.BgmPaused);
        rig.Audio.ToggleBgmPause();                     // so the next op 0xc1 holds it again
        Assert.Equal(["pause 11"], rig.Device.Commands);

        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(5);                           // a title's play of the track that plays starts it again
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);

        rig.Audio.ResetScene();
        rig.Device.Commands.Clear();
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, false));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        // No retained track to start again: the source goes at each change, as bgm_stop_release runs at each.
        Assert.Equal(["unload 11", "bus-mute Music True", "unload 11", "bus-mute Music False"], rig.Device.Commands);
        Assert.False(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
    }

    [Fact]
    public void WithTheSoundEffectRouteOffNothingStartsAndADelayedStartFallingDueIsUsedUp()
    {
        // sfx_channel_start tests the route before the manager, and sfx_tick_delayed_starts clears a request first.
        var rig = new AudioRig();
        rig.Audio.LoadSoundEffect(40, 2);
        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, false));
        rig.Audio.StartSoundEffect(2, 1);
        Assert.False(rig.Audio.IsChannelPlaying(2));
        rig.Advance(500);
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, true));
        rig.Advance(500);
        Assert.Empty(rig.Device.CommandsStartingWith("play"));
    }

    [Fact]
    public void ADelayedStartOutlivesTheSoundEffectRouteTurnedOffAndOnBeforeItFallsDue()
    {
        // sound_set_sfx_route_enabled only stops channels 0..9.
        var rig = new AudioRig();
        rig.Audio.LoadSoundEffect(40, 2);
        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, false));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, true));
        rig.Advance(500);
        Assert.Equal(["play 2 sfx:40 once 0.0dB"], rig.Device.CommandsStartingWith("play"));
    }

    [Fact]
    public void ChannelElevenPlaysItsTrackAgainFromItsStartAlsoAfterTheBgmStops()
    {
        // The DirectSound backend's BGM stop only stops channel 11's buffer, which keeps the track.
        var rig = new AudioRig();
        Assert.False(rig.Audio.ChannelHoldsSound(ClassicChannels.Bgm));
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(5000, 0);
        rig.Device.Commands.Clear();

        rig.Audio.StartSoundEffect(ClassicChannels.Bgm, 0);
        string half = RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(5000));
        Assert.Equal([$"play 11 bgm:5 once {half}"], rig.Device.Commands);
        // The Music route starts the retained track again with the retained start mode, not the op's, at full level.
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, false));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        Assert.Equal("play 11 bgm:5 loop 0.0dB", rig.Device.CommandsStartingWith("play")[^1]);

        rig.Audio.StopBgm();
        rig.Device.Commands.Clear();
        rig.Audio.StartSoundEffect(ClassicChannels.Bgm, 1);
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);
        Assert.True(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
        Assert.Equal(0, rig.Audio.CurrentBgmTrack);
    }

    [Fact]
    public void ChannelTwelvePlaysTheLastVoiceAgainAtItsLevelWithTheOpsStartModeAsItsVariant()
    {
        var rig = new AudioRig();
        rig.Audio.StartSoundEffect(ClassicChannels.Voice, 0);   // no voice yet
        Assert.Empty(rig.Device.Commands);
        rig.Audio.MuteNextVoice();
        rig.Audio.PlayVoice(10);
        rig.Audio.ResetMessageVoiceState();
        rig.Device.Commands.Clear();

        rig.Audio.StartSoundEffect(ClassicChannels.Voice, 1);

        Assert.Equal([$"play 12 voice:10 once {RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(0))}"],
                     rig.Device.Commands);
        Assert.True(rig.Audio.IsVoicePlaying);
        Assert.Equal(1, rig.Audio.VoicePlaybackVariant);
    }

    [Fact]
    public void ChannelTenHoldsNothingAndTheSoundEffectRouteGatesElevenAndTwelve()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayVoice(10);
        rig.Device.Commands.Clear();

        Assert.False(rig.Audio.ChannelHoldsSound(10));
        rig.Audio.StartSoundEffect(10, 0);
        Assert.Empty(rig.Device.Commands);

        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, false));
        rig.Audio.StartSoundEffect(ClassicChannels.Bgm, 0);
        rig.Audio.StartSoundEffect(ClassicChannels.Voice, 0);
        Assert.Empty(rig.Device.CommandsStartingWith("play"));
    }

    [Fact]
    public void AVolumeIsStoredAndAppliedToItsBusAndAPreviewIsOnlyApplied()
    {
        var rig = new AudioRig();
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Voice, 2500));
        rig.Audio.PreviewVolume((int)AudioMixerCategory.Voice, 7500);
        Assert.Equal([$"bus-volume Voice {RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(2500))}",
                      $"bus-volume Voice {RecordingAudioDevice.Db(NativeAudioVolume.ToDecibels(7500))}"],
                     rig.Device.Commands);
        Assert.True(rig.Audio.TryGetVolume((int)AudioMixerCategory.Voice, out int stored));
        Assert.Equal(2500, stored);
    }

    [Fact]
    public void ARestoreEndsTheFadeStartsTheSavedTrackAndReloadsEachChannel()
    {
        var rig = new AudioRig();
        rig.Audio.PlayBgm(5);
        rig.Audio.FadeBgm(0, 1000);
        rig.Audio.LoadSoundEffect(40, 1);
        rig.Device.Commands.Clear();

        rig.Audio.RestoreSaved(7, [0, 0, 41, 0, 0, 0, 0, 0, 0, 0]);
        Assert.Contains("load 11 Music bgm:7", rig.Device.Commands);
        Assert.Contains("load 2 SoundEffect sfx:41", rig.Device.Commands);
        Assert.False(rig.Device.IsLoaded(1));
        Assert.Equal([0L, 0, 41, 0, 0, 0, 0, 0, 0, 0], rig.Audio.SoundEffectResourceIds);
        rig.Advance(2000);
        Assert.Equal(7, rig.Audio.CurrentBgmTrack);   // the fade to zero ended before the restore: it cannot clear 7

        rig.Audio.RestoreSaved(0, new long[10]);
        Assert.False(rig.Device.IsLoaded(ClassicChannels.Bgm));
        Assert.Equal(0, rig.Audio.CurrentBgmTrack);
    }

    [Fact]
    public void AMissingTrackLeavesTheOnePlayingAndAnEmptyCatalogSendsNothing()
    {
        var rig = new AudioRig(assets: new TestAudioAssets(9));
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(9);
        Assert.Empty(rig.Device.Commands);
        Assert.True(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));

        var empty = new AudioRig(assets: new ResourceAudioAssets(HeadlessNativesTests.EmptyResources()));
        empty.Audio.PlayBgm(0x1234);
        empty.Audio.LoadSoundEffect(0x1234, 2);
        empty.Audio.StartSoundEffect(2, 0);
        empty.Audio.PlayVoice(0x1234);
        Assert.Empty(empty.Device.Commands);
    }

    [Fact]
    public void ASilentDeviceEndsEveryPlayAtOnce()
    {
        var audio = new Audio(new SilentAudioDevice(), new TestAudioAssets(), new FrameClock(),
                              SkipAndAuto.WithSystemClock(), new AudioMixerSettings());
        var tick = new EngineTick(audio);
        audio.PlayVoice(10);
        Assert.True(audio.IsVoicePlaying);   // the native's answer until the report is taken
        tick.Service();
        Assert.False(audio.IsVoicePlaying);
    }

    [Fact]
    public void ARootReloadDropsTheDelayedStartsAndTheMuteRequest()
    {
        var rig = new AudioRig();
        rig.Audio.LoadSoundEffect(40, 2);
        rig.Audio.ScheduleSoundEffectStart(2, 0, 100);
        rig.Audio.ScheduleVoicePlayback(10, 0, 0);
        rig.Audio.MuteNextVoice();
        rig.Audio.ResetScene();
        rig.Advance(0);
        rig.Advance(500);
        Assert.Empty(rig.Device.CommandsStartingWith("play"));
        Assert.True(rig.Device.IsLoaded(2));   // what a channel holds stays

        rig.Audio.PlayVoice(11);
        Assert.Equal([(11L, false)], rig.Device.Voices);
    }

    /// <summary>AGE 4.72's sound manager has 32 sound-effect channels: a script loads channel 30, names the BGM's
    /// channel 33 (0x21) and voice 0's 34 (0x22), and a numbered save keeps 32 sound effects
    /// (docs/engine-re.md, "天結いキャッスルマイスター against 封緘のグラセスタ, triaged").</summary>
    [Fact]
    public void Age472HasThirtyTwoSoundEffectChannelsAndTheBgmAndVoicesAfterThem()
    {
        AudioRig rig = Age472Rig(24, 25);
        Assert.Equal((32, 33, 34, 37), (rig.Audio.SoundEffectChannelCount, rig.Audio.BgmChannel,
                                        rig.Audio.VoiceChannel, rig.Audio.ChannelCount));

        rig.Audio.LoadSoundEffect(40, 30);
        rig.Audio.StartSoundEffect(30, startMode: 0);
        rig.Audio.PlayBgm(2);
        rig.Audio.PlayVoice(11);
        Assert.Equal(["sfx:40"], rig.Device.PlayedOn(30));
        Assert.Equal(["file:24"], rig.Device.PlayedOn(33));
        Assert.Equal(["voice:11"], rig.Device.PlayedOn(34));
        Assert.True(rig.Audio.ChannelHoldsSound(33));
        Assert.False(rig.Audio.ChannelHoldsSound(32));   // the channel before the BGM's holds nothing

        rig.Audio.StartSoundEffect(33, startMode: 1);    // a start of the BGM's channel plays its track again
        Assert.Equal(["file:24", "file:24"], rig.Device.PlayedOn(33));

        NativeNumberedSaveState saved = rig.Audio.WriteSaveRecords(
            NativeNumberedSaveCodec.Empty([new NativeSavedScriptFrame(-1, 0, [], 0, -1)], soundEffects: 32));
        Assert.Equal(32, saved.SoundEffectResourceIds.Count);
        Assert.Equal(40, saved.SoundEffectResourceIds[30]);
        Assert.Equal(2, saved.BgmTrackId);
    }

    /// <summary>AGE 4.72's law: a level is a linear amplitude (6 dB a halving, where DirectSound's curve costs 10), and
    /// the master counts twice, once on the source voice and once on the mastering voice; a voice op 0x302 scaled has
    /// no master on its source, and a movie keeps DirectShow's curve with the master once.</summary>
    [Fact]
    public void Age472LevelsAreLinearAndTheMasterCountsTwice()
    {
        Assert.Equal(-6.02f, NativeAudioVolume.ToLinearDecibels(5000), 0.01f);
        Assert.Equal(-20.0f, NativeAudioVolume.ToLinearDecibels(1000), 0.01f);
        Assert.Equal(NativeAudioVolume.ToDecibels(0), NativeAudioVolume.ToLinearDecibels(0));

        var rig = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age472.Rules.Audio);
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Music, 5000));
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Master, 5000));
        Assert.Equal(["bus-volume Music -6.0dB", "bus-volume Master -12.0dB"], rig.Device.CommandsStartingWith("bus-volume"));

        // The movie through the Music bus: DirectShow's -20 dB for 2500, of which the buses give -18.
        Assert.Equal(-20.0f - (-12.04f - 6.02f), rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.Music), 0.01f);
        Assert.Equal(0f, Audio.Silent(SkipAndAuto.WithSystemClock()).MovieStreamVolumeDb((int)AudioMixerCategory.Music));

        rig.Audio.PlayVoice(11);
        rig.Device.Commands.Clear();
        rig.Audio.SetVoiceVolume(0, 5000);   // the scale's -6 dB, the master's source share given back
        Assert.Equal(["volume 34 0.0dB"], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Master, 10_000));
        Assert.Equal(["volume 34 -6.0dB"], rig.Device.CommandsStartingWith("volume"));

        var classic = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age460B.Rules.Audio);
        Assert.True(classic.Audio.TrySetVolume((int)AudioMixerCategory.Master, 5000));
        Assert.Equal(["bus-volume Master -10.0dB"], classic.Device.CommandsStartingWith("bus-volume"));
    }

    private static AudioRig Age472Rig(params int[] trackFiles)
        => new(assets: new TestAudioAssets { BgmTrackFiles = trackFiles }, rules: Ome.Engine.Vm.EngineBuilds.Age472.Rules.Audio);

    private static string Volume(int channel, float db) => $"volume {channel} {RecordingAudioDevice.Db(db)}";

    /// <summary>AGE 4.72's music route (xa2_bgm_route_play@0x4eabb0): track n is the catalog list's file n − 2, and
    /// track l &lt;&lt; 24 | k sound list l's entry k; a track past the list, or an empty entry, plays nothing. The builds
    /// before it name the file by the track.</summary>
    [Fact]
    public void Age472NamesABgmTracksFileThroughTheCatalogsListAndTheSoundLists()
    {
        AudioRig rig = Age472Rig(7, 8);
        rig.Audio.PlayBgm(3);
        Assert.Equal(["file:8"], rig.Device.PlayedOn(33));
        rig.Audio.PlayBgm(4);                                   // past the list
        rig.Audio.PlayBgm(1);
        Assert.Equal(["file:8"], rig.Device.PlayedOn(33));

        Assert.Equal(0, rig.Audio.ResetSoundList(1));
        Assert.Equal(0x1000001, rig.Audio.AddToSoundList(1, 0x3000002));
        rig.Audio.PlayBgm(0x1000001);
        rig.Audio.PlayBgm(0x1000002);                           // past the sound list
        rig.Audio.PlayBgm(0x2000001);                           // no list 2
        Assert.Equal(["file:8", "file:50331650"], rig.Device.PlayedOn(33));

        var classic = new AudioRig(assets: new TestAudioAssets { BgmTrackFiles = [7, 8] });
        classic.Audio.PlayBgm(3);
        Assert.Equal(["bgm:3"], classic.Device.PlayedOn(11));
    }

    /// <summary>Ops 0x35c and 0x35d keep the BGM's first pass and loop for every later play of a PCM wave
    /// (xa2info_stream_begin_with_loop_points@0x53dbb0); an xWMA track plays whole, and a build without XAudio2's
    /// wrapper keeps nothing.</summary>
    [Fact]
    public void Age472KeepsTheBgmPlayRangeForItsPlaysOfAPcmWave()
    {
        AudioRig rig = Age472Rig(7, 1000);
        rig.Audio.SetBgmPlayRange(0, 126107);
        rig.Audio.SetBgmLoopRange(5000, 121107);
        rig.Audio.PlayBgm(2);
        Assert.Equal(["range 33 0 126107 5000 121107"], rig.Device.CommandsStartingWith("range"));
        rig.Device.Commands.Clear();
        rig.Audio.StartSoundEffect(33, startMode: 1);           // the channel's own start plays the range too
        Assert.Equal(["range 33 0 126107 5000 121107"], rig.Device.CommandsStartingWith("range"));
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(3);                                   // xWMA
        Assert.Empty(rig.Device.CommandsStartingWith("range"));
        Assert.Equal(["file:7", "file:7", "file:1000"], rig.Device.PlayedOn(33));

        var classic = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age460B.Rules.Audio);
        classic.Audio.SetBgmPlayRange(0, 1000);
        classic.Audio.PlayBgm(2);
        Assert.Empty(classic.Device.CommandsStartingWith("range"));
    }

    /// <summary>Ops 0x35f and 0x360 (xa2info_fade_tick@0x53a900): a fade in starts silent, a step comes at most every
    /// 101 ms, linear in amplitude, and the end gives the channel's level; a fade out ends silent with the channel
    /// playing; op 0x35b ends a running fade at the channel's level; a stop ends a fade, and a channel that does not
    /// play takes none.</summary>
    [Fact]
    public void Age472FadesAChannelInAndOutInStepsOf101Ms()
    {
        AudioRig rig = Age472Rig(7);
        float silent = NativeAudioVolume.ToLinearDecibels(0);
        rig.Audio.PlayBgm(2);
        rig.Device.Commands.Clear();
        rig.Audio.FadeInChannel(1, 0, 1000);
        Assert.Equal([Volume(33, silent)], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        rig.Advance(500);
        Assert.Equal([Volume(33, -6.02f)], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        rig.Advance(100);                                       // under 101 ms since the step
        Assert.Empty(rig.Device.CommandsStartingWith("volume"));
        rig.Audio.FadeInChannel(1, 0, 1000);                    // a fade runs: nothing
        rig.Advance(1);
        Assert.Equal([Volume(33, (float)(20 * Math.Log10(0.601)))], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        rig.Advance(500);
        Assert.Equal([Volume(33, 0f)], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        rig.Advance(500);
        Assert.Empty(rig.Device.CommandsStartingWith("volume"));   // ended

        rig.Audio.LoadSoundEffect(40, 0);
        rig.Audio.StartSoundEffect(0, startMode: 0);
        rig.Device.Commands.Clear();
        rig.Audio.FadeOutChannel(0, 0, 1000);
        Assert.Empty(rig.Device.CommandsStartingWith("volume"));
        rig.Advance(250);
        Assert.Equal([Volume(0, -2.50f)], rig.Device.CommandsStartingWith("volume"));
        rig.Device.Commands.Clear();
        rig.Audio.CancelChannelFade(0, 0);
        Assert.Equal([Volume(0, 0f)], rig.Device.CommandsStartingWith("volume"));
        rig.Audio.FadeOutChannel(0, 0, 1000);
        rig.Advance(1000);
        Assert.True(rig.Audio.IsChannelPlaying(0));
        rig.Device.Commands.Clear();
        rig.Audio.CancelChannelFade(0, 0);                       // no fade runs: the channel stays silent
        Assert.Empty(rig.Device.CommandsStartingWith("volume"));

        rig.Audio.FadeOutChannel(1, 0, 1000);
        rig.Audio.StopBgm();
        rig.Advance(200);
        rig.Device.Commands.Clear();
        rig.Audio.FadeInChannel(1, 0, 1000);                    // not playing: nothing
        rig.Audio.FadeInChannel(0, -1, 1000);
        rig.Audio.FadeInChannel(3, 0, 1000);
        Assert.Empty(rig.Device.CommandsStartingWith("volume"));

        var classic = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age460B.Rules.Audio);
        classic.Audio.PlayBgm(2);
        classic.Device.Commands.Clear();
        classic.Audio.FadeInChannel(1, 0, 1000);
        Assert.Empty(classic.Device.CommandsStartingWith("volume"));
    }

    /// <summary>AGE 4.85Q's channel effects: op 0x35a gives a channel an echo and op 0x358 a reverb, -1 for each
    /// default and a value out of range changing nothing; op 0x364 reads the kind, and writes nothing for a number below
    /// 0 or another kind; the channel's next load applies the effect only once op 0x363 asks, and once
    /// (xa2info_create_source_voice@0x5022b0); op 0x35b drops the setting. Native's channel numbers: voice 0 is 34.</summary>
    [Fact]
    public void Age485QAppliesAChannelsEffectAtTheLoadOp0x363AsksFor()
    {
        var rig = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age485Q.Rules.Audio);
        int KindOf(int kind, int number)
        {
            Assert.True(rig.Audio.TryChannelEffectKind(kind, number, out int effectKind));
            return effectKind;
        }
        Assert.Equal(Audio.NoEffect, KindOf(2, 0));
        rig.Audio.SetChannelEcho(2, 0, -1, -1, -1);
        rig.Audio.SetChannelReverb(2, 1, 40, 3, 20);
        Assert.Equal(Audio.EchoEffect, KindOf(2, 0));
        Assert.Equal(Audio.ReverbEffect, KindOf(2, 1));
        Assert.Equal(Audio.NoEffect, KindOf(0, 200));             // a channel the sound manager does not have
        Assert.False(rig.Audio.TryChannelEffectKind(2, -1, out _));
        Assert.False(rig.Audio.TryChannelEffectKind(3, 0, out _));

        rig.Audio.PlayVoice(5);                                    // op 0x363 did not ask: no effect
        Assert.Empty(rig.Device.CommandsStartingWith("effect"));
        rig.Device.Commands.Clear();
        rig.Audio.SetChannelEffectAtNextLoad(2, 0, 1);
        rig.Audio.PlayVoice(6);
        Assert.Equal(["effect 34 echo 0.50 0.50 500"], rig.Device.CommandsStartingWith("effect"));
        Assert.Equal(["load 34 Voice voice:6", "effect 34 echo 0.50 0.50 500"],
                     rig.Device.Commands.Where(c => c.StartsWith("load 34") || c.StartsWith("effect")).ToList());
        rig.Device.Commands.Clear();
        rig.Audio.PlayVoice(7);                                    // once
        Assert.Empty(rig.Device.CommandsStartingWith("effect"));

        rig.Audio.SetChannelEcho(2, 0, 101, -1, -1);               // out of range: the echo stays
        rig.Audio.SetChannelEcho(2, 0, -1, -1, 0);
        rig.Audio.SetChannelReverb(2, 0, -2, -1, 5);
        rig.Audio.SetChannelReverb(2, 0, -1, 16, 5);
        Assert.Equal(Audio.EchoEffect, KindOf(2, 0));
        rig.Audio.SetChannelReverb(2, 0, 40, 3, 20);
        rig.Audio.SetChannelEffectAtNextLoad(2, 0, 1);
        rig.Audio.PlayVoice(8);
        Assert.Equal(["effect 34 reverb 40 3 20"], rig.Device.CommandsStartingWith("effect"));

        rig.Device.Commands.Clear();
        rig.Audio.CancelChannelFade(2, 0);                         // op 0x35b: the setting goes
        Assert.Equal(Audio.NoEffect, KindOf(2, 0));
        rig.Audio.SetChannelEffectAtNextLoad(2, 0, 1);
        rig.Audio.PlayVoice(9);
        Assert.Empty(rig.Device.CommandsStartingWith("effect"));
        rig.Audio.SetChannelEcho(2, 0, 20, 30, 250);
        rig.Audio.SetChannelEffectAtNextLoad(2, 0, 1);
        rig.Audio.SetChannelEffectAtNextLoad(2, 0, 0);             // asked, then not
        rig.Audio.PlayVoice(10);
        Assert.Empty(rig.Device.CommandsStartingWith("effect"));

        var classic = new AudioRig(rules: Ome.Engine.Vm.EngineBuilds.Age460B.Rules.Audio);
        classic.Audio.SetChannelEcho(2, 0, -1, -1, -1);           // no XAudio2 manager
        Assert.Equal(Audio.NoEffect, classic.Audio.TryChannelEffectKind(2, 0, out int none) ? none : -1);
    }
}
