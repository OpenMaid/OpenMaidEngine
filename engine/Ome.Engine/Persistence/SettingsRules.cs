namespace Ome.Engine.Persistence;

/// <summary>One SYS4REG.INI key an engine build's settings loader binds, with its registered default.</summary>
public readonly record struct Sys4RegIniKey(string Section, string Key, string Default);

/// <summary>
/// The SYS4REG.INI keys an engine build binds, in its loader's order (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3: a table). <see cref="Sys4RegIniStore"/> loads every one (defaults for missing ones) and writes them in this
/// order. The builds that differ are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>.
/// </summary>
public sealed record SettingsRules
{
    private SettingsRules(IReadOnlyList<Sys4RegIniKey> boundKeys) => BoundKeys = boundKeys;

    /// <summary>The rules of a build that names its keys itself, in its writer's order, and does not start from
    /// <see cref="LoaderKeys"/>.</summary>
    public static SettingsRules Of(params Sys4RegIniKey[] boundKeys)
    {
        ArgumentNullException.ThrowIfNull(boundKeys);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Sys4RegIniKey key in boundKeys)
            if (!names.Add($"{key.Section}:{key.Key}"))
                throw new ArgumentException($"{key.Section}:{key.Key} is bound twice", nameof(boundKeys));
        return new SettingsRules([.. boundKeys]);
    }

    /// <summary>The keys in load and write order.</summary>
    public IReadOnlyList<Sys4RegIniKey> BoundKeys { get; private init; }

    /// <summary>What sound:Music holds while the music is off, for a build where that is one value: -1 in AGE 0.87D, whose 0
    /// is the disc and 1 MIDI files. Null for the builds since, whose value is the music's kind (0 to 2) while it is on
    /// and that less 3 while it is off, so that turning it on brings the same kind back.</summary>
    public int? MusicOff { get; init; }

    /// <summary>The key of the sound effects' switch: sound:SE, or sound:Sound for a build without a switch for each kind of
    /// sound (AGE 0.87D). Where both are bound, Sound is the whole mixer's.</summary>
    public string SoundEffectKey => Binds("sound", "SE") || !Binds("sound", "Sound") ? "SE" : "Sound";

    /// <summary>
    /// The keys engine_settings_load_sys4reg_ini@0x46b6e0 binds (4.24J), in its order, with
    /// engine_settings_register_defaults@0x46be30's values. A SYS4INI trailer pair named like the key overrides the
    /// default (Himegari: FULLSCREENBIT=32, FONT), sound:Music follows NOSETMUSIC (<see cref="Sys4RegIniStore.ForPath"/>),
    /// and message:UseAntiFont is bound only when ENABLEANTIFONT is set.
    /// </summary>
    public static SettingsRules LoaderKeys { get; } = new(
    [
        new("display", "UseDirectDrawEmuration", "0"), new("display", "UseWideSurface", "0"),
        new("display", "ScreenMode", "0"), new("display", "FullScreenBit", "16"), new("display", "UseIVideoWindow", "1"),
        new("display", "DeviceType", "0"), new("display", "VertexProcessing", "0"), new("display", "PresentInterval", "0"),
        new("display", "TextureBit", "32"), new("display", "PixelShader", "-1"), new("display", "ForceScreen", "0"),
        new("display", "VirtualFullScreen", "0"), new("display", "AspectMode", "0"), new("display", "FullScreenWidth", "0"),
        new("display", "FullScreenHeight", "0"), new("display", "LimitAero", "0"),
        new("sound", "Sound", "1"), new("sound", "Music", "0"), new("sound", "SE", "1"), new("sound", "Voice", "1"),
        new("sound", "Movie", "1"), new("sound", "UseDirectSound", "1"), new("sound", "UseDirectSoundEmuration", "1"),
        new("sound", "DirectSoundCooperativeLevel", "1"), new("sound", "Volume0", "-1"), new("sound", "Volume1", "-1"),
        new("sound", "Volume2", "-1"), new("sound", "Volume3", "-1"), new("sound", "Volume4", "-1"),
        new("sound", "MusicFadeOnVoicePlaying", "1"), new("sound", "MusicFadeOnVoicePlayingVolume", "50"),
        new("message", "Font", ""), new("message", "RMouseEvent", "0"), new("message", "MessageSpeed", "5"),
        new("message", "MesWinAlpha", "8"), new("message", "UseAntiFont", "1"), new("message", "AutoMessageTime0", "500"),
        new("message", "AutoMessageTime1", "2000"), new("message", "ReadTextSkip", "0"),
        new("message", "AdvanceMesOnWheel", "0"),
        new("system", "SaveBMPPath", ""), new("system", "UseMMX", "1"), new("system", "EffectSkipOnClick", "0"),
        new("system", "OutErrorLog", "0"),
    ]);

    /// <summary>Whether these keys bind <paramref name="section"/>:<paramref name="key"/>: a key a build does not bind is
    /// no setting of that build, whatever a file holds.</summary>
    public bool Binds(string section, string key)
        => BoundKeys.Any(bound => string.Equals(bound.Section, section, StringComparison.OrdinalIgnoreCase)
                                  && string.Equals(bound.Key, key, StringComparison.OrdinalIgnoreCase));

    /// <summary>These keys without <paramref name="section"/>:<paramref name="key"/>, for a build whose loader does not
    /// bind it.</summary>
    public SettingsRules Without(string section, string key)
    {
        if (!Binds(section, key)) throw new ArgumentException($"{section}:{key} is not bound", nameof(key));
        return this with
        {
            BoundKeys = BoundKeys.Where(bound => !(string.Equals(bound.Section, section, StringComparison.OrdinalIgnoreCase)
                                                   && string.Equals(bound.Key, key, StringComparison.OrdinalIgnoreCase)))
                                 .ToList(),
        };
    }

    /// <summary>These keys with <paramref name="added"/> bound right after the key named <paramref name="after"/>.</summary>
    public SettingsRules BindingAfter(string after, Sys4RegIniKey added)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(after);
        int index = BoundKeys.ToList().FindIndex(key => key.Key == after);
        if (index < 0) throw new ArgumentException($"no bound key named '{after}'", nameof(after));
        if (BoundKeys.Any(key => key.Section == added.Section && key.Key == added.Key))
            throw new ArgumentException($"{added.Section}:{added.Key} is already bound", nameof(added));
        var keys = BoundKeys.ToList();
        keys.Insert(index + 1, added);
        return this with { BoundKeys = keys };
    }
}
