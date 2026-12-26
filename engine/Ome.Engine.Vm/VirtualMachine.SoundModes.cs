using Ome.Engine.Model;

namespace Ome.Engine.Vm;

// Ops 0xbb to 0xbe of a build whose scripts choose what plays the sound effects and the music
// (AudioRules.SwitchesStartOver: AGE 0.87D). The OPTION script turns each on and off with them, and so does the menu bar. No SYS4 game's scripts
// use them, so in those builds they stay unsupported.
public sealed partial class VirtualMachine
{
    private const string UseDirectSoundKey = "UseDirectSound";

    // 0xbb (mode) (op_0xbb_set_sound_mode@0x40f180, set_sound_mode@0x405d20): 0 no sound effects, 1 DirectSound, 2 waveOut.
    // The port plays both kinds alike, and keeps which one it is for op 0xbd. Native ignores another mode.
    private StepResult OpSetSoundMode(Instruction ins, int pc)
    {
        if (!_rules.Audio.SwitchesStartOver) return UnsupportedOpcode(ins, pc);
        SetSoundMode(unchecked((int)Read(ins.Args[0])));
        return StepResult.Next;
    }

    private void SetSoundMode(int mode)
    {
        if (mode is < 0 or > 2) return;
        if (mode != 0)
            _saves.WriteSetting("sound", UseDirectSoundKey, mode == 1 ? 1 : 0);
        _audio.TrySetRouteEnabled((int)AudioMixerCategory.SoundEffect, mode != 0);
    }

    private void SetMusicOn(bool on) => _audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, on);

    // 0xbc (mode + 1) (op_0xbc_set_music_mode@0x40f1c0, set_music_mode@0x405b30): 0 no music, 1 the disc, 2 the MIDI files
    // the catalog lists. Another operand leaves native's pc on the instruction for good. No catalog known lists a MIDI
    // file; native says so in a box and ends the program when there is a track to play. The port says it, and the
    // music stays what it was (docs/engine-re.md, "Where the port differs from 0.87D on purpose").
    private StepResult OpSetMusicMode(Instruction ins, int pc)
    {
        if (!_rules.Audio.SwitchesStartOver) return UnsupportedOpcode(ins, pc);
        long operand = Read(ins.Args[0]);
        switch (operand)
        {
            case 0 or 1:
                SetMusicOn(operand == 1);
                return StepResult.Next;
            case 2:
                _waits.ShowDiagnosticMessage(AgeBox(new AgeBoxParts(
                    AgeBoxMessage.Script("MIDI情報が存在しません。\nMIDIを再生できません。"), DiagnosticLocation(ins), AgeBoxButtons.Ok)));
                return StepResult.Next;
            default:
                HaltReason ??= $"music-mode:{operand}";
                return StepResult.Halt;
        }
    }

    // 0xbd (out mode) (op_0xbd_get_sound_mode@0x40f200): what op 0xbb set.
    private StepResult OpGetSoundMode(Instruction ins, int pc)
    {
        if (!_rules.Audio.SwitchesStartOver) return UnsupportedOpcode(ins, pc);
        _audio.TryGetRouteEnabled((int)AudioMixerCategory.SoundEffect, out bool on);
        Write(ins.Args[0], !on ? 0 : _saves.ReadSetting("sound", UseDirectSoundKey, 1) == 1 ? 1 : 2);
        return StepResult.Next;
    }

    // 0xbe (out mode + 1) (op_0xbe_get_music_mode@0x40f250): 0 off, 1 the disc.
    private StepResult OpGetMusicMode(Instruction ins, int pc)
    {
        if (!_rules.Audio.SwitchesStartOver) return UnsupportedOpcode(ins, pc);
        _audio.TryGetRouteEnabled((int)AudioMixerCategory.Music, out bool on);
        Write(ins.Args[0], on ? 1 : 0);
        return StepResult.Next;
    }
}
