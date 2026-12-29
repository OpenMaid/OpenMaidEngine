using Ome.Engine.Modding;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Text;

namespace Ome.Engine.Vm;

/// <summary>Every rule an engine build gives the natives (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.3). The rule types live beside the natives that read them.</summary>
public sealed record EngineRules(TextRules Text, GfxRules Gfx, AudioRules Audio, SettingsRules Settings,
                                 SaveRules Saves, ShellRules Shell, InputRules Input, AutoRules Auto);

/// <summary>
/// One build of native AGE whose behaviour the port reproduces (spec §7.1). <see cref="Id"/> is the version the build
/// names itself by, and <see cref="AbiId"/> the opcode table it runs. Both are read only where the engine is put
/// together: code below that point takes <see cref="Rules"/> (spec §7.6).
/// </summary>
/// <param name="NewFiles">How the build takes a mod's new files. It is no rule, since no native reads it: the composition
/// hands it to the catalog reader and to the mod loader.</param>
public sealed record EngineBuild(string Id, string AbiId, EngineRules Rules, NewFiles NewFiles)
{
    /// <summary>The opcodes of the ABI's table that this build has no handler for. An ABI's table holds what every game with
    /// its scripts uses, and two of its games can run on two builds, the later with more opcodes.</summary>
    public IReadOnlySet<int> AbsentOpcodes { get; init; } = new HashSet<int>();

    /// <summary>What a link for this build has to know of it.</summary>
    public EngineModding Modding => new(Id, AbiId, NewFiles, SavesHoldScene: Rules.Saves.HoldsScene,
                                        DrawsText: !Rules.Text.DrawsIntoSurfaces) { AbsentOpcodes = AbsentOpcodes };
}

/// <summary>
/// The engine builds the port reproduces, each declared as its parent plus changes (spec §7.4). A change names the
/// behaviour, never the build, and its comment points to the evidence. Adding a game: spec §7.8. The first build of a
/// generation has no parent and states every rule (<see cref="Age087D"/>).
/// </summary>
public static class EngineBuilds
{
    /// <summary>AGE 4.24J, Himegari's (its version resource and the <c>424J</c> stamp in every save it writes;
    /// docs/engine-re.md, "Comparing engine builds").</summary>
    public static EngineBuild Age424J { get; } = new(
        Id: "4.24J",
        AbiId: "SYS4422",
        // asset_mount_append_catalogs@0x44f120, as in every later build and in 3.37C (0x438930).
        NewFiles: NewFiles.AppendCatalogs,
        Rules: new EngineRules(
            Text: new TextRules(
                GlyphCoverage: GlyphCoverageAlpha.Sixteenths,
                Ruby: RubyRule.FixedOffsets,
                FuriganaArmsGlyphTimer: false,
                HistoryLookupTestsSign: false,
                LineEnd: LineEndRule.FixedThree,
                ExtendedGlyphFace: null,
                AspectCalibration: AspectCalibration.BlackBoxOverCellIncrement,
                PublisherGrowsGlyphCells: false,
                PublisherMovesAliasedEffectGlyphs: false,
                // text_redraw_retained_group@0x451530 draws a record in its own render mode and in the current colours.
                Redraw: TextRedrawStyle.RecordMode),
            // gfx_object_blit_d3d9@0x4774c0 never sets D3DRS_ALPHATESTENABLE, so the sprite's alpha test holds.
            Gfx: new GfxRules(UnboundObjectReadsAbsent: false, SpriteAlphaTest: true),
            Audio: new AudioRules(PlayComparesStartMode: false),
            Settings: SettingsRules.LoaderKeys,
            Saves: new SaveRules(versionStamp: "424J", numberedGfxRecordSize: NativeGfxSaveLayout.BaseRecordSize),
            Shell: new ShellRules(AutoMessagePage: false),
            Input: InputRules.AxesOnly,
            Auto: AutoRules.ZeroOnly));

    /// <summary>AGE 4.15D, 戦女神ZERO's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff's triage (docs/engine-re.md, "Himegari against 戦女神ZERO,
    /// triaged") and its settings ("戦女神ZERO's settings and 設定").</summary>
    public static EngineBuild Age415D { get; } = Age424J with
    {
        Id = "4.15D",
        AbiId = "SYS4415",
        Rules = Age424J.Rules with
        {
            // engine_settings_save@0x45fbb0 writes 4.24J's keys but these seven, and none of their names is a string
            // in the image: no virtual fullscreen, no ForceScreen, and no wheel-down advance (adv_input_service_poll
            // @0x40ae90 has no such branch). A SYS4REG.INI native 4.15D wrote has exactly the rest.
            Settings = Age424J.Rules.Settings
                .Without("display", "ForceScreen").Without("display", "VirtualFullScreen")
                .Without("display", "AspectMode").Without("display", "FullScreenWidth")
                .Without("display", "FullScreenHeight").Without("display", "LimitAero")
                .Without("message", "AdvanceMesOnWheel"),
            // The stamp follows the version, and a numbered save has 4.24J's layout, its 0x2d4-byte graphics records
            // and its six counts: native 4.15D's saves of SC0000's fourth page read and re-encode byte for byte, and
            // the port's equal them (docs/sys4-format-notes.md; 2026-11-25). The in-memory frame record is 8 bytes
            // shorter, but the saved frame is not.
            Saves = new SaveRules(versionStamp: "415D", numberedGfxRecordSize: NativeGfxSaveLayout.BaseRecordSize),
        },
    };

    /// <summary>AGE 4.14A, 蒼海の皇女たち's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes from 4.15D are the real rows of the revision diff's triage (docs/engine-re.md, "戦女神ZERO against
    /// 蒼海の皇女たち, triaged").</summary>
    public static EngineBuild Age414A { get; } = Age415D with
    {
        Id = "4.14A",
        AbiId = "SYS4413",
        Rules = Age415D.Rules with
        {
            // op_0x23b_draw_decimal_glyphs@0x4225d0 draws without erasing what the number before left.
            Gfx = Age415D.Rules.Gfx with { DecimalGlyphsEraseCapacity = false },
            // engine_settings_register_defaults@0x45c4f0 registers neither, and neither name is a string in the image.
            Settings = Age415D.Rules.Settings.Without("display", "TextureBit").Without("display", "PixelShader"),
            // The stamp follows the version, and a numbered save has 4.15D's layout: a native 4.14A save of SC0100
            // reads and re-encodes byte for byte (docs/sys4-format-notes.md; 2026-12-28).
            // Its thumbnails and screenshots go through D3DXSaveSurfaceToFileA (0x467790, 0x477a2a).
            Saves = new SaveRules(versionStamp: "414A", numberedGfxRecordSize: NativeGfxSaveLayout.BaseRecordSize,
                                  bmpFormat: SaveBmpFormat.D3dx32),
        },
    };

    /// <summary>AGE 4.24N, 戦女神VERITA's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff's triage (docs/engine-re.md, "Himegari against Verita,
    /// triaged").</summary>
    public static EngineBuild Age424N { get; } = Age424J with
    {
        Id = "4.24N",
        AbiId = "SYS4424",
        Rules = Age424J.Rules with
        {
            // Its op 0x196 handler (0x41fe20) arms the glyph timer as op 0x6e does, as 4.33G's does.
            Text = Age424J.Rules.Text with { FuriganaArmsGlyphTimer = true },
            // bgm_fade_arm@0x465220 clears the retained track for a target of zero, as 4.33G's does; its bgm_play_track
            // compares the track alone, as 4.24J's does.
            Audio = Age424J.Rules.Audio with { ZeroFadeClearsTrack = true },
            // Start-up (0x47c880) guards slot 38 from the release worker as well as 36 and 37, as 4.33G's does.
            Gfx = Age424J.Rules.Gfx with { GuardsFrameSurface = true },
            // The SYS4REG.INI loader 0x46c1a0 binds display:VirtualFullScreenType after LimitAero, registered as 0;
            // it binds no AntiFontLevel.
            Settings = Age424J.Rules.Settings
                .BindingAfter("LimitAero", new Sys4RegIniKey("display", "VirtualFullScreenType", "0")),
            // The stamp follows the version, as 4.24J's and 4.33G's do, and the record size is 4.24J's: both read
            // from a native save on 2026-11-25 (sys4-format-notes.md, "Observed profile identities").
            Saves = new SaveRules(versionStamp: "424N", numberedGfxRecordSize: NativeGfxSaveLayout.BaseRecordSize),
            // Its AGERC's refresh grays ﾌﾙｽｸﾘｰﾝ under display:ForceScreen 1 (0x10002eaa in the running game); 4.24J's
            // reads no ForceScreen.
            Shell = Age424J.Rules.Shell with { ForceScreenGraysFullScreen = true },
        },
    };

    /// <summary>AGE 4.33G, Kamidori's clean install (docs/engine-re.md, "Kamidori engine builds"). The profile runs this
    /// build whichever executable the player has (spec §7.5).</summary>
    public static EngineBuild Age433G { get; } = Age424J with
    {
        Id = "4.33G",
        AbiId = "SYS4433",
        Rules = Age424J.Rules with
        {
            Text = Age424J.Rules.Text with
            {
                // text_blit_glyph_bitmap_sys4433@0x45cff0 divides coverage by 17.
                GlyphCoverage = GlyphCoverageAlpha.Seventeenths,
                // adv_text_draw_ruby_over_row_sys4433@0x4590d0 reads message:RubyShiftMode and set:DrawMode.
                Ruby = RubyRule.ShiftModes,
                // Its op 0x196 handler re-arms the glyph timer as op 0x6e does.
                FuriganaArmsGlyphTimer = true,
                // text_history_find_typed_value@0x4501b0 and text_history_find_pair@0x450270 return for a negative
                // record index.
                HistoryLookupTestsSign = true,
                // adv_text_publish_next_glyph@0x4509f0 and adv_text_publish_layout@0x4503b0 add the effect's vertical
                // offset to the bottom of the rectangle they bind.
                PublisherGrowsGlyphCells = true,
                // ...and in effect mode 3 with message:UseAntiFont 0 (text_set_use_anti_font@0x413de0) move the object
                // back by the effect offsets.
                PublisherMovesAliasedEffectGlyphs = true,
                // text_set_use_anti_font and display_toggle_screen_mode_and_menu_bar@0x4130f0 (while
                // display:VirtualFullScreenType is 2) draw windows 1 to 9 again in each window's style
                // (adv_text_redraw_live_records@0x4596f0).
                LiveTextRedraw = LiveTextRedraw.WindowStyle,
                LiveTextRedrawFirstLayout = 1,
                // text_set_primary_font_size@0x4163f0 and op 0x197's handler (0x41d530) make the size the height,
                // with no pixel taken off an odd size or 32.
                FontSizes = FontSizeRule.AsWritten,
                // text_redraw_retained_group@0x4553c0 restarts the pen from a record's left in aspect mode 0, and draws
                // every record in the current render mode and in its own colours.
                RedrawRestartsPen = true,
                Redraw = TextRedrawStyle.CurrentMode,
            },
            // Worker 0x486120 tests the record's bound bit before it returns the slot.
            Gfx = Age424J.Rules.Gfx with { UnboundObjectReadsAbsent = true, GuardsFrameSurface = true },
            // bgm_play_track@0x469e90 returns early only for the retained track with the retained start mode, and
            // bgm_fade_arm@0x469f80 clears the retained track for a target of zero.
            Audio = Age424J.Rules.Audio with { PlayComparesStartMode = true, ZeroFadeClearsTrack = true },
            // The SYS4REG.INI loader 0x472530 binds two more keys, and a native exit writes both as 0.
            Settings = Age424J.Rules.Settings
                .BindingAfter("LimitAero", new Sys4RegIniKey("display", "VirtualFullScreenType", "0"))
                .BindingAfter("UseAntiFont", new Sys4RegIniKey("message", "AntiFontLevel", "0")),
            // Numbered saves append a rotation cache to every graphics record. context_state_serialize@0x40d1e0 and
            // save_data_deserialize_and_begin_restore@0x40faa0 copy the float globals and the float pointers when the
            // save's minor version is above 0x13; 4.24J's have no such branch.
            Saves = new SaveRules(versionStamp: "433G", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // Its AGERC's refresh grays ﾌﾙｽｸﾘｰﾝ under display:ForceScreen 1 (0x6fe92ebc in the running game).
            Shell = Age424J.Rules.Shell with { ForceScreenGraysFullScreen = true },
        },
    };

    /// <summary>AGE 4.38D, 創刻のアテリアル's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff's triage (docs/engine-re.md, "Kamidori against Arterial,
    /// triaged"); the ones the port does not have yet are in the game's item in docs/backlog.md.</summary>
    public static EngineBuild Age438D { get; } = Age433G with
    {
        Id = "4.38D",
        AbiId = "SYS4438",
        Rules = Age433G.Rules with
        {
            Text = Age433G.Rules.Text with
            {
                // adv_text_append_horizontal_glyph_records@0x466000 asks text_is_justify_character@0x457950, whose
                // list is the catalog trailer's JUSTIFYCHAR values.
                LineEnd = LineEndRule.CatalogList,
                // text_draw_glyph_string_plain@0x4692f0 and text_draw_glyph_string_effect@0x46b1d0 select the font
                // text_rebuild_primary_font_resources@0x456800 creates with this face for codes 0xF040 to 0xF9FC.
                ExtendedGlyphFace = "AGE Extend",
                // text_calibrate_mode1_glyph_font@0x454ab0 divides the two black box widths.
                AspectCalibration = AspectCalibration.BlackBoxRatio,
                // op_0x2c7_byte_substring@0x42fe10 is SBSubstr; 4.33G's op 0x2c7 (@0x42d220) is std::string's substr.
                SubstringKeepsDoubleByteCharacters = true,
                // Its records carry their style, and adv_text_redraw_live_records@0x463630 draws each in its own, from
                // window 0, clearing a window with no records too.
                LiveTextRedraw = LiveTextRedraw.RecordStyle,
                LiveTextRedrawFirstLayout = 0,
                LiveTextRedrawClearsEmptyLayouts = true,
            },
            // engine_settings_save@0x47d1d0 writes four more keys; a SYS4REG.INI native 4.38D wrote has them in
            // these places.
            Settings = Age433G.Rules.Settings
                .BindingAfter("VirtualFullScreenType", new Sys4RegIniKey("display", "MultiSample", "0"))
                .BindingAfter("AutoMessageTime1", new Sys4RegIniKey("message", "AutoMessagePitch0", "0"))
                .BindingAfter("AutoMessagePitch0", new Sys4RegIniKey("message", "AutoMessagePitch1", "0"))
                .BindingAfter("AutoMessagePitch1", new Sys4RegIniKey("message", "AutoMessageOption", "0")),
            // The stamp follows the version, as 4.24J's and 4.33G's do; no 4.38D save has been read. The record size
            // is 4.33G's, unproven: the profile's writes stay off until a native save is read.
            // The float sections are 4.33G's, read in 0x40d5a0 and 0x40fe90.
            Saves = new SaveRules(versionStamp: "438D", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // Its AGERC menu 110 and 設定 dialog, read from the running game.
            Shell = Age433G.Rules.Shell with { AutoMessagePage = true },
            // gfx_draw_surface_through_sprite@0x48c6d0 sets D3DRS_ALPHATESTENABLE to 0 after the sprite's Begin;
            // 4.33G's (0x47dac0) does not.
            Gfx = Age433G.Rules.Gfx with { SpriteAlphaTest = false },
        },
    };

    /// <summary>AGE 4.43B, 魔導巧殻's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its changes
    /// are the real rows of the revision diff's triage (docs/engine-re.md, "Arterial against 魔導巧殻, triaged"); each
    /// joins this definition as it is ported, and the ones the port does not have yet are in the game's item in
    /// docs/backlog.md. The opcodes it adds need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age443B { get; } = Age438D with
    {
        Id = "4.43B",
        AbiId = "SYS4443",
        Rules = Age438D.Rules with
        {
            Text = Age438D.Rules.Text with
            {
                // adv_text_publish_next_glyph@0x459440, adv_text_publish_layout@0x4583e0,
                // text_redraw_retained_group@0x463310 and text_history_render_records@0x4646d0 raise a ruby character
                // by op 0x260's top padding in RubyShiftMode 2, the catalog trailer's RUBYSHIFTMODE.
                Ruby = RubyRule.ShiftModesRaisedByTopPadding,
                // The last three add the effect's offset under a cell once in mode 3 (0x45867a, the redraw and
                // History's 0x465a94), where 4.38D's add it twice.
                LayoutPublishersGrowOnce = true,
            },
            // gfx_set_view_look_at@0x48a050 passes the projection, the view and the world to
            // display_scene_effects_set_transforms@0x450a80 when the display exists (manager +0xc600), as the new op
            // 0x33d does; 4.38D's (0x486440) leaves that to the next device setup.
            Gfx = Age438D.Rules.Gfx with { CameraHandsEffectsTheView = true },
            // engine_settings_load@0x480c50 binds one key more than 4.38D's, message:MessageFade after MessageSpeed
            // (0x481308), which engine_settings_register_defaults@0x481ef0 registers with 0 (0x4823da) and
            // engine_initialize (0x4174e4) gives the text manager.
            Settings = Age438D.Rules.Settings
                .BindingAfter("MessageSpeed", new Sys4RegIniKey("message", "MessageFade", "0")),
            // The stamp follows the version, as the other builds' do; no 4.43B save has been read. The record size
            // and the float sections are 4.38D's, unproven: the profile's writes stay off until a native save is read.
            Saves = new SaveRules(versionStamp: "443B", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
        },
    };

    /// <summary>AGE 4.45D, 天秤のLa DEA。's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff against 4.43B (docs/engine-re.md, "魔導巧殻 against 天秤のLa DEA。");
    /// each joins this definition as it is ported, and the ones the port does not have yet are in the game's item in
    /// docs/backlog.md. The opcodes it adds need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age445D { get; } = Age443B with
    {
        Id = "4.45D",
        AbiId = "SYS4445",
        Rules = Age443B.Rules with
        {
            // text_draw_glyph_string_plain@0x46c4b0 (the join at 0x46ca70) and text_draw_glyph_string_effect@0x46e360
            // (0x46ede8) take the dash strip's rows from the glyph's black box, the effect drawer's widened by the
            // effect's vertical offset; 4.43B's take the cell's (docs/engine-re.md, "The dash join").
            //
            // adv_text_redraw_live_records@0x466a20 draws every record in the window's style, as 4.33G's does; 4.43B's
            // (0x466100) applies each record's own (docs/engine-re.md, "The settings redraw").
            Text = Age443B.Rules.Text with
            {
                DashStrip = DashStripRows.BlackBox,
                LiveTextRedraw = LiveTextRedraw.WindowStyle,
            },
            // 4.43B's record size and float sections with its own stamp: native's 4.45D save decodes so, and the
            // port's saves load on native and native's on the port (docs/engine-re.md, "魔導巧殻 against 天秤のLa DEA。,
            // triaged", step 7).
            Saves = new SaveRules(versionStamp: "445D", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // Three voices on channels 12 to 14, and the background voice of 4.45D's tick (docs/engine-re.md,
            // "魔導巧殻 against 天秤のLa DEA。, triaged": voice_play_indexed_asset@0x4a9b90 takes a voice index,
            // voice_any_playing@0x404c70, the facade's tick 0x4a9dc0).
            Audio = Age443B.Rules.Audio with { Voices = 3, BackgroundVoices = true },
            // The joystick's POV makes the directions (docs/engine-re.md, the same triage:
            // input_poll_joystick_action_bits@0x474450 and input_poll_joystick_action_edges@0x474660 read dwPOV).
            Input = Age443B.Rules.Input with { JoystickPovDirections = true },
            // 音声終了まで待つ leaves the voice group's 文字単位時間 enabled: AGERC's ｵｰﾄﾒｯｾｰｼﾞ page procedure
            // (0x6fea4d60 in the running game) handles only WM_INITDIALOG and WM_HSCROLL (docs/engine-re.md, the same
            // triage, the shell).
            // Op 0x142's gate grays このｺﾝﾋﾟｭｰﾀの動作環境 too (0x6fea2fd0's refresh).
            Shell = Age443B.Rules.Shell with { VoiceEndDisablesVoicePitch = false, SystemInfoGated = true },
        },
    };

    /// <summary>AGE 4.46E, 神のラプソディ's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff against 4.45D (docs/engine-re.md, "天秤のLa DEA。 against
    /// 神のラプソディ"); each joins this definition as it is ported, and the ones the port does not have yet are in the
    /// game's item in docs/backlog.md. The opcodes it adds need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age446E { get; } = Age445D with
    {
        Id = "4.46E",
        AbiId = "SYS4446",
        Rules = Age445D.Rules with
        {
            // 4.45D's record size and float sections with its own stamp: native's 4.46E save decodes so (docs/engine-re.md,
            // "天秤のLa DEA。 against 神のラプソディ, triaged", step 7).
            Saves = new SaveRules(versionStamp: "446E", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // op_0x72_wait_for_input@0x41df10, the Auto toggle@0x4089b0 and adv_input_service_poll@0x411540 run a timed
            // delay below 101 ms as 100 ms; 4.45D's only a delay of 0 (docs/engine-re.md, "天秤のLa DEA。 against
            // 神のラプソディ, triaged").
            Auto = Age445D.Rules.Auto with { TimedDelaysFloorAt100 = true },
        },
    };

    /// <summary>AGE 4.48I, 珊海王の円環's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff against 4.46E (docs/engine-re.md, "神のラプソディ against
    /// 珊海王の円環"); each joins this definition as it is ported, and the ones the port does not have yet are in the
    /// game's item in docs/backlog.md. The opcodes it adds need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age448I { get; } = Age446E with
    {
        Id = "4.48I",
        AbiId = "SYS4448",
        Rules = Age446E.Rules with
        {
            Saves = new SaveRules(versionStamp: "448I", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // message:AdvanceMesOnWheel's bit 0 advances and bit 1 fast-forwards to the next page
            // (adv_input_service_poll@0x411750 and the reveal service 0x408da0 test the bits), and
            // system:EffectSkipOnClick's bit 0 lets a click skip an effect and bit 1 a wheel turn down (engine_main_tick
            // @0x411e30; docs/engine-re.md, "神のラプソディ against 珊海王の円環, triaged").
            Input = Age446E.Rules.Input with { WheelAdvanceBits = true, EffectSkipBits = true },
            // Op 0x320's flags bit 1 draws a triangle list (gfx_render_polygon@0x49ffe0).
            Gfx = Age446E.Rules.Gfx with { PolygonTriangleLists = true },
            // The delay after a voice's end adds AutoMessagePitch0 per character and floors at 100 ms
            // (adv_input_service_poll@0x411750, at 0x411d13).
            Auto = Age446E.Rules.Auto with { PostVoicePitch = true },
            // The SYS4REG.INI loader (0x4850f0) and writer (0x4829c0) bind [system] LimitJoy and LimitTouch after
            // OutErrorLog, registered as 0 (engine_settings_register_defaults@0x483cc0). At 1 the input manager asks for
            // no joystick and the window does not register for touch; the port has neither. Only the start-up settings
            // dialog's page sets them (AGERC's checks 0x3eb and 0x3ec), which the in-game 設定 never creates.
            Settings = Age446E.Rules.Settings
                .BindingAfter("OutErrorLog", new Sys4RegIniKey("system", "LimitJoy", "0"))
                .BindingAfter("LimitJoy", new Sys4RegIniKey("system", "LimitTouch", "0")),
            // 設定's ﾒｯｾｰｼﾞ page has no opacity trackbar and adds the wheel's skip check, その他 the wheel's effect
            // skip; both are bit 1 of the keys above (AGERC's page procedures 0x6fe94b60 and 0x6fe957b0 and the apply
            // 0x6fe95e00 in the running game; docs/engine-re.md, the same triage, the shell).
            Shell = Age446E.Rules.Shell with { MessageWindowOpacity = false, WheelSkipChecks = true },
        },
    };

    /// <summary>AGE 4.60B, 天結いキャッスルマイスター's (its version resource; docs/engine-re.md, "Comparing engine
    /// builds"). Its changes are the real rows of the revision diff against 4.48I; each joins this definition as it is
    /// ported, and the ones the port does not have yet are in the game's item in docs/backlog.md. The opcodes it adds
    /// need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age460B { get; } = Age448I with
    {
        Id = "4.60B",
        AbiId = "SYS4450",
        Rules = Age448I.Rules with
        {
            Saves = new SaveRules(versionStamp: "460B", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20),
            // AGERC.DLL exports _SetNameLenMax@20, the full-width characters dialog 10's comment holds, which SAVE sets
            // to 18 (the running game's DLL, +0x1b10 and the dialog's procedure +0x2200; docs/engine-re.md, "珊海王の円環
            // against 天結いキャッスルマイスター, triaged", the shell).
            Shell = Age448I.Rules.Shell with { NameLengthExport = true },
        },
    };

    /// <summary>AGE 4.72, 封緘のグラセスタ's (its version resource reads "4.72 ", with no letter; docs/engine-re.md,
    /// "Comparing engine builds"). Its changes are the real rows of the revision diff against 4.60B; each joins this
    /// definition as it is ported, and the ones the port does not have yet are in the game's item in docs/backlog.md.
    /// The opcodes it adds need no rule: no older build's script runs them.</summary>
    public static EngineBuild Age472 { get; } = Age460B with
    {
        Id = "4.72",
        AbiId = "SYS4472",
        Rules = Age460B.Rules with
        {
            // The sound manager is XAudio2's, with 32 sound-effect channels where 4.60B's has ten: the BGM moves to 0x21
            // and the voices to 0x22, and a numbered save holds 32 sound-effect ids, everything after them 0x58 bytes on
            // (context_state_serialize@0x445840, sfx_reload_saved_channels@0x52e7d0; docs/engine-re.md,
            // "天結いキャッスルマイスター against 封緘のグラセスタ, triaged").
            Saves = new SaveRules(versionStamp: "472 ", numberedGfxRecordSize: NativeGfxSaveLayout.RotationCacheRecordSize,
                                  floatSectionsFromMinor: 20, numberedSoundEffects: Age472SoundEffects),
            // A level is XAudio2's linear amplitude, and the master counts twice: on each source voice and on the
            // mastering voice (xa2info_set_volume@0x53d8d0, xa2_set_master_volume@0x53d430; the same triage).
            // Its music route names a track's file through the catalog's track list (xa2_bgm_route_play@0x4eabb0),
            // and its XAudio2 wrapper fades a channel and keeps the BGM's play range (ops 0x35b to 0x360).
            Audio = Age460B.Rules.Audio with
            {
                SoundEffectChannels = Age472SoundEffects, LinearVolume = true, BgmTrackList = true,
                ChannelFades = true,
            },
            // Op 0x82's redraw adds each character's extent to the pen in aspect mode 0 too
            // (text_redraw_retained_group@0x4abd60, 0x4acb6f), and a ruby font taller than its size is raised (0x4a6e9d).
            Text = Age460B.Rules.Text with
            {
                RedrawRestartsPen = false, Ruby = RubyRule.ShiftModesRaisingTallFonts,
            },
            // The SYS4REG.INI loader (0x4f28b0) and writer (0x4f4440) bind display:WinWidth, WinHeight and WindowFlexible
            // after MultiSample, registered as 0 (0x4ee230): the sizeable window's client size, which op 0x353 stores,
            // and whether the window may be sized. A native run writes the same 56 keys in this order.
            Settings = Age460B.Rules.Settings
                .BindingAfter("MultiSample", new Sys4RegIniKey("display", "WinWidth", "0"))
                .BindingAfter("WinWidth", new Sys4RegIniKey("display", "WinHeight", "0"))
                .BindingAfter("WinHeight", new Sys4RegIniKey("display", "WindowFlexible", "0")),
            // Its AGERC's menu 110 has the 画面 popup with the two window-size commands, prunes 設定 item by item
            // (agerc472_menu_prune_by_settings@0x1000ae70), and writes its katakana full-width; its 設定 reads the BGM's
            // level from the XAudio2 BGM channel, 0 until a volume is set (0x4eaa40). Its map holds 1000 wall and 200
            // event polygons, exports the field symbols' functions (_CalcSymParams@20 and its 18 setters), computes
            // _FindClash's nearest point in SSE and resets a box whole in _InitRect (agerc472_* in
            // /fuukan/4.72/AGERC.DLL; docs/engine-re.md, "AGE 4.72's AGERC map").
            Shell = Age460B.Rules.Shell with
            {
                ScreenMenu = true, FullWidthKatakana = true, UnsetMusicVolumeReadsZero = true,
                Map = AgercMapRules.Symbols,
            },
        },
    };

    private const int Age472SoundEffects = 32;

    /// <summary>AGE 4.82J, 天冥のコンキスタ's (its version resource; docs/engine-re.md, "Comparing engine builds"). Its
    /// changes are the real rows of the revision diff against 4.72; each joins this definition as it is ported, and the
    /// ones the port does not have yet are in the game's item in docs/backlog.md. The opcodes it adds need no rule: no
    /// older build's script runs them.</summary>
    public static EngineBuild Age482J { get; } = Age472 with
    {
        Id = "4.82J",
        AbiId = "SYS4482",
        Rules = Age472.Rules with
        {
            // gfx_mesh_load_cmo@0x4cdc80 loads op 0x329's .CMO through DirectX Tool Kit's Model::CreateFromCMO
            // (0x509cb0), gfx_set_light@0x4d8830 and gfx_disable_light@0x4c7f80 take lights 0 to 2, and the leaves draw
            // as BasicEffect (leaf_draw_update_effect_lambda@0x49d860); leaf_particle_step@0x49d050 drops the drift's
            // jitter and the move to the top; the rain's, the snow's and the leaves' shaders (CSO resources 0xd4, 0xd6
            // and BasicEffect's) project with no half-pixel shift (docs/engine-re.md, "4.82J's CMO meshes and leaves").
            Gfx = Age472.Rules.Gfx with { DirectXToolKitEffects = true, PlainLeafStep = true, Direct3D11PixelCentres = true },
            // A numbered save's graphics block holds 0x300-byte records (tag 0x300 from context_state_serialize@0x439cf0,
            // whose allocation is 0x570d dwords for 1000 objects; save_data_deserialize_and_begin_restore@0x4353d0 copies
            // the tag's bytes and steps the tag's dwords): 4.72's fields with the matrices aligned to 16 bytes, as
            // gfx_object_init_default@0x4caed0 lays them out (NativeGfxSaveLayout.AlignedMatrixRecordSize).
            // Its BMPs, a save's thumbnail (op 0x1ae) and the screenshot, are 32 bits a pixel: its writer,
            // gfx_texture_write_bmp_by_format@0x4c2a00, writes a B8G8R8A8 or R8G8B8A8 texture's four bytes, where 4.72
            // wrote 24. A native thumbnail's alpha bytes are 255.
            Saves = new SaveRules(versionStamp: "482J", numberedGfxRecordSize: NativeGfxSaveLayout.AlignedMatrixRecordSize,
                                  floatSectionsFromMinor: 20, numberedSoundEffects: Age472SoundEffects,
                                  bmpFormat: SaveBmpFormat.Bgra32),
            // The SYS4REG.INI loader (0x4ac440) and writer (0x4adf90) bind system:LimitInactiveInput after LimitTouch,
            // registered 0 (0x4a8100): the 57 keys a native run writes. Its bit 0 and LimitJoy gate the pads (below).
            Settings = Age472.Rules.Settings
                .BindingAfter("LimitTouch", new Sys4RegIniKey("system", "LimitInactiveInput", "0")),
            // Its four pad polls read no pad while system:LimitJoy is 1, or while LimitInactiveInput's bit 0 is set and
            // the application is inactive (ctx+0xab5fd, from WM_ACTIVATEAPP in age_main_window_proc@0x4e35b0).
            Input = Age472.Rules.Input with { PadLimits = true },
            // Its movies play through Media Foundation's media engine, which movie_put_volume@0x4a0b00 gives the level as
            // a linear amplitude, v / 10⁴, the master once.
            Audio = Age472.Rules.Audio with { LinearMovieVolume = true },
        },
    };

    /// <summary>AGE 4.85Q, 天結いラビリンスマイスター's (its version resource; docs/engine-re.md, "Comparing engine builds").
    /// Its changes are the real rows of the revision diff against 4.82J; each joins this definition as it is ported, and
    /// the ones the port does not have yet are in the game's item in docs/backlog.md.</summary>
    public static EngineBuild Age485Q { get; } = Age482J with
    {
        Id = "4.85Q",
        AbiId = "SYS4485",
        Rules = Age482J.Rules with
        {
            // gfx_manager_construct@0x4cc2a0 clears 100 brush slots at gfx+0x7d0, 100 text-format slots at gfx+0x960
            // and 1000 text-layout slots at gfx+0xaf0, where 4.82J had 10, 10 and 100; BTL's brushes are 90 to 92
            // (docs/engine-re.md, "天冥のコンキスタ against 天結いラビリンスマイスター, triaged").
            // op_0x9_reset_scene_and_reload_root@0x459fc0 releases the ten Live2D slots after the 1000 surfaces
            // (gfx_live2d_slot_release@0x4de470), under the same AutoFreeTex gate; 4.60B's 0x428a60 keeps them.
            // Its Live2D ops run the Cubism 3 wrapper (age_live2d_manager_instance@0x4a7810; docs/engine-re.md,
            // "4.85Q's Live2D").
            Gfx = Age482J.Rules.Gfx with
            {
                D2DBrushSlots = 100, D2DTextFormatSlots = 100, D2DTextLayoutSlots = 1000,
                SceneResetReleasesLive2DSlots = true, Live2DCubism3 = true,
            },
            Saves = new SaveRules(versionStamp: "485Q", numberedGfxRecordSize: NativeGfxSaveLayout.AlignedMatrixRecordSize,
                                  floatSectionsFromMinor: 20, numberedSoundEffects: Age472SoundEffects,
                                  bmpFormat: SaveBmpFormat.Bgra32),
            // The channel load (0x5035e0) keeps SYS4INI's VOLUMELIMITSE, VOLUMELIMITBGM or VOLUMELIMITVOICE for the
            // channel's kind, and the volume set (0x505bb0) and the fade's step (0x501b10) scale the source voice by
            // it.
            Audio = Age482J.Rules.Audio with { VolumeLimits = true },
        },
    };

    /// <summary>
    /// AGE 0.87D, めいどいんばに～'s (its version resource, which names the program ARCGameEngine; docs/engine-re.md,
    /// "ARCGameEngine 0.87D"). The first SYS3 build read, and a root of its own: no build the port has is near enough
    /// for a list of changes, and an inherited rule would claim what nobody has read
    /// (docs/superpowers/specs/2026-12-25-sys3-design.md §5.1). Where a rule is about an opcode this engine does not
    /// have, its value is the one that adds nothing, and the comment says so.
    /// </summary>
    public static EngineBuild Age087D { get; } = new(
        Id: "0.87D",
        AbiId: "SYS3087",
        // It reads SYS3INI.BIN and mounts no other catalog, and sizes its table by what that list says
        // (docs/engine-re.md, "ARCGameEngine 0.87D").
        NewFiles: NewFiles.LongerList,
        Rules: new EngineRules(
            // Its text is GDI's TextOutA into the layout's surface, the shadow two pixels right and down and the text
            // over it (0x41bc50), and a run never wraps (0x41bce0): SurfaceText, which reads FontSizes and nothing else
            // here. The other values are the constructor's to give; no code reads them on this build, which has no
            // ruby (op 0x196), History (0x1d1 to 0x1d4), substring (0x2c7), aspect mode or UseAntiFont.
            Text: new TextRules(
                GlyphCoverage: GlyphCoverageAlpha.Sixteenths,
                Ruby: RubyRule.FixedOffsets,
                FuriganaArmsGlyphTimer: false,
                HistoryLookupTestsSign: false,
                LineEnd: LineEndRule.FixedThree,
                ExtendedGlyphFace: null,
                AspectCalibration: AspectCalibration.BlackBoxOverCellIncrement,
                PublisherGrowsGlyphCells: false,
                // 0x41bb70 makes a height that is a multiple of ten a pixel taller (0x41bbac).
                FontSizes: FontSizeRule.TensGainOne,
                DrawsIntoSurfaces: true),
            // No retained objects: its opcodes end at 0x131, so nothing reads the rules about them.
            Gfx: new GfxRules(UnboundObjectReadsAbsent: false, Pictures: new PictureSurfaceRules(SurfaceCount: 40),
                              BitmapPictures: true),
            // Ten sound effects: the waveOut player refuses a channel past 9 (0x422ad0), and the DirectSound one keeps
            // channel n at n + 1 of its eleven (0x40e460, 0x420510). No voices (its sounds are effects and the CD), and
            // no ops 0xbf to 0xc3, whose rules nothing reads. Its music is the CD's tracks (cd_play_track@0x41d960).
            // Setting either switch starts what it is for over (0x405b30, 0x405d20).
            Audio: new AudioRules(PlayComparesStartMode: false, MusicFromDisc: true, SwitchesStartOver: true),
            // The registry values 0x41e490 writes when the program ends, in its order, with the defaults of 0x41dba0.
            // The sections are the port's: the registry key has none, and SYS4's natives look for these names in them.
            // The loader (0x41de70) reads eight more (Directory, Debug and its kin), which are never written.
            Settings: SettingsRules.Of(
                new("system", "SaveBMPPath", ""), new("sound", "Music", "0"), new("sound", "Sound", "1"),
                new("message", "Font", "ＭＳ ゴシック"), new("display", "UseDirectDrawEmuration", "0"),
                new("display", "UseWideSurface", "0"), new("sound", "UseDirectSound", "1"),
                new("sound", "UseDirectSoundEmuration", "1"), new("sound", "DirectSoundCooperativeLevel", "1"),
                new("message", "RMouseEvent", "0"), new("message", "MessageSpeed", "5"),
                new("message", "MesWinAlpha", "8"), new("display", "ScreenMode", "0"),
                new("display", "FullScreenBit", "16"), new("system", "OutErrorLog", "0"))
                with { MusicOff = -1 },
            // Ops 0xaa and 0xab: the six banks whole, in save version 1.0 (0x405410). SAVEX.DAT, which native wrote,
            // has the stamp and nothing after the banks (docs/sys4-format-notes.md, "SYS3 catalogs and scripts"). Its
            // screenshot is a 24-bit BMP (0x412f90).
            Saves: SaveRules.BanksOnly("087D"),
            // No AGERC.DLL: the menu bar and the dialogs are its own (menu_bar_command@0x41ea00), and the settings are the
            // menu's items.
            Shell: new ShellRules(AutoMessagePage: false, SettingsInMenu: true, StripHoldsGame: true,
                                  StopsInBackground: true, ScreenshotKeyShown: true),
            // Op 0xfd gives each action its key, and op 0xff asks DirectInput for them (0x41d210). The joystick is
            // DirectInput's too: its x and y axes make the directions, and no hat is read (0x41d390, 0x41d4a0). It reads
            // no wheel. Its timed sequences poll the held keys (0x405fa0), and a mouse button is the wait's or the
            // sequence's that runs as it goes down (0x4216d0).
            Input: new InputRules(KeyPerAction: true, SequencesPollHeldInput: true, WaitsTakeMouseButtons: true,
                                  CatchUpKeepsTime: true),
            // No Auto: it has no such mode, key or opcode.
            Auto: AutoRules.ZeroOnly));

    /// <summary>AGE 3.37C, 戦女神2's (its version resource; docs/engine-re.md, "AGE 3.37C"), a SYS3 build. It is a child of
    /// 4.15D, whose opcodes include every one of its own, and not of <see cref="Age087D"/>. Its changes are the real rows
    /// of the revision diff's triage.</summary>
    public static EngineBuild Age337C { get; } = Age415D with
    {
        Id = "3.37C",
        AbiId = "SYS3288",
        Rules = Age415D.Rules with
        {
            // The scene text is the SYS4 builds' without their objects: glyphs are blended into the layout's surface by
            // 0x43ec10, and 0x439b90 copies each cell to the screen.
            Text = Age415D.Rules.Text with
            {
                GlyphCoverage = GlyphCoverageAlpha.OpaqueBlend,
                CopiesGlyphCells = true,
            },
            // No retained objects: the scripts draw into a hundred surfaces (0x451c20's methods), whose transitions
            // begin at 0x42b210.
            Gfx = new GfxRules(UnboundObjectReadsAbsent: false, Pictures: new PictureSurfaceRules(
                SurfaceCount: 100, MmxBlends: true, KeepsToClips: true, FillKeepsToClip: true,
                Transitions: PictureTransitionSteps.Fine)),
            // The window procedure has no case for the wheel.
            Input = Age415D.Rules.Input with { ReadsWheel = false },
            // Its AGERC.DLL is 4.15D's without the read-skip command and the map functions, which its scripts do not ask
            // for ("The menu bar and the dialogs of 3.37C").
            Shell = Age415D.Rules.Shell with
            {
                ReadSkipCommand = false, TogglesLaunchCallback = false, HiddenWindowKeepsCommand = false,
                ScreenshotKeyShown = true,
            },
            // The stamp follows the version. A numbered save is written by 0x40d8c0 and read by 0x40ba10; a native save
            // of SC2990's fourth page has this layout.
            Saves = SaveRules.PictureScene("337C"),
            // The keys a SYS3REG.INI that native 3.37C wrote has, in its order: 4.15D's without the Direct3D ones and
            // the movie's sound, which this build has neither of (it registers no other, 0x44a330).
            Settings = Age415D.Rules.Settings
                .Without("display", "DeviceType").Without("display", "VertexProcessing")
                .Without("display", "PresentInterval").Without("display", "TextureBit").Without("display", "PixelShader")
                .Without("sound", "Movie").Without("sound", "Volume4"),
        },
    };

    /// <summary>AGE 3.09H, 幻燐の姫将軍2's (its version resource; docs/engine-re.md, "AGE 3.09H"), a SYS3 build of 2003.
    /// It is a child of 3.37C, whose opcodes include every one of its own. Its changes are the real rows of the revision
    /// diff's triage.</summary>
    public static EngineBuild Age309H { get; } = Age337C with
    {
        Id = "3.09H",
        AbiId = "SYS3309",
        Rules = Age337C.Rules with
        {
            // The text of 3.37C, whose records it keeps in another way (0x43e730) and draws again by rules of its own
            // (0x43d820). A single-byte character never wraps (0x43ccd0), a ruby is not raised (0x43d2b0), a size that is
            // a multiple of ten gains a pixel, and a number has no sign (0x414d20).
            Text = Age337C.Rules.Text with
            {
                FontSizes = FontSizeRule.TensGainOne,
                LineEnd = LineEndRule.FixedThreeAndSingleBytes,
                Ruby = RubyRule.FixedOffsetsUnraised,
                Redraw = TextRedrawStyle.RecordChanges,
                RecordsLineBreaks = false,
                RubyRecordsKeepMode = true,
                SignedNumbers = false,
            },
            // The surfaces and the MMX workers of 3.37C, but a stretched copy, a colour blend (0x430300) and a fill
            // (0x429a90) do not read the clip rectangles. A movie is opened by its file's name (0x445420).
            Gfx = Age337C.Rules.Gfx with
            {
                Pictures = Age337C.Rules.Gfx.Pictures! with
                {
                    KeepsToClips = false, FillKeepsToClip = false, MoviesByName = true,
                },
            },
            // The window procedure (0x451360) reads the wheel, which 3.37C's does not: a turn at a text wait raises action
            // 3 or 1. A timed sequence that fell behind goes on from the times it fell due (0x41a6c0).
            Input = Age337C.Rules.Input with { ReadsWheel = true, CatchUpKeepsTime = true },
            // Op 0x72 (0x413b60) and the Auto toggle (0x409800) hand the times to the timer as they are, and the toggle
            // leaves a text wait running.
            Auto = Age337C.Rules.Auto with { ZeroDelayEndsAtOnce = true, ToggleEndsWait = false },
            // The stamp follows the version. No message is marked as read, and there is no RT.DAT (0x407310, 0x407e40).
            Saves = SaveRules.PictureScene("309H", keepsReadText: false),
            // The keys a SYS3REG.INI that native 3.09H wrote has, in its order: 3.37C's without the read skip and the
            // movies' way (its loader 0x449090).
            Settings = Age337C.Rules.Settings.Without("message", "ReadTextSkip").Without("display", "UseIVideoWindow"),
        },
    };

    /// <summary>AGE 3.21F, 空帝戦騎's (its version resource; docs/engine-re.md, "AGE 3.21F"), a SYS3 build of 2004.
    /// It is a child of 3.09H, whose opcodes it has all of, most of them as the same code. Its changes are the real rows of
    /// the revision diff's triage.</summary>
    public static EngineBuild Age321F { get; } = Age309H with
    {
        Id = "3.21F",
        AbiId = "SYS3321",
        Rules = Age309H.Rules with
        {
            // An Auto time of 0 is 100 ms again (0x409e40, 0x40ab20), and the toggle ends a text wait, as in 3.37C. The
            // click that cancels Skip is new, and works as the button goes down (0x40a680). A page that Auto turns is not
            // marked as read (0x40ab20).
            Auto = Age337C.Rules.Auto with { CancelClick = SkipCancelClick.Press, TurnMarksRead = false },
            // The stamp follows the version. The messages read are marked again, in RT.DAT (0x4091c0, 0x409420). A
            // numbered save (0x4077b0) has 3.09H's layout.
            Saves = SaveRules.PictureScene("321F"),
            // The keys a SYS3REG.INI that native 3.21F wrote has, in its order: 3.37C's without the movies' way (its
            // loader 0x44f020).
            Settings = Age337C.Rules.Settings.Without("display", "UseIVideoWindow"),
            // Its AGERC.DLL's menu has 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ, and is 3.09H's otherwise.
            Shell = Age309H.Rules.Shell with { ReadSkipCommand = true, ReadSkipCommandOnlySets = true },
        },
    };

    /// <summary>AGE 3.30D, 冥色の隷姫's (its version resource; docs/engine-re.md, "AGE 3.30D"), a SYS3 build of 2005.
    /// It is a child of 3.37C, which has every opcode of it, most of them as the same code. Its changes are the real rows of
    /// the revision diff's triage.</summary>
    public static EngineBuild Age330D { get; } = Age337C with
    {
        Id = "3.30D",
        AbiId = "SYS3324",
        // Its dispatch table has the default handler (0x410080) for both, which stops the game. 3.32I has them.
        AbsentOpcodes = new HashSet<int> { 0x10f, 0x1cf },
        Rules = Age337C.Rules with
        {
            // 3.09H's wrap of two-byte characters alone (0x43af40), its records without line breaks (0x437f50) and its
            // ruby that is not raised (0x43a310). The redraw (0x4379a0) is 3.37C's.
            Text = Age337C.Rules.Text with
            {
                LineEnd = LineEndRule.FixedThreeAndSingleBytes,
                Ruby = RubyRule.FixedOffsetsUnraised,
                RecordsLineBreaks = false,
                CatalogKeepsIndicatorForClicks = true,
            },
            // A stretched copy (0x4238f0), a colour blend (0x433610) and a fill (0x4244a0) do not read the clip rectangles.
            // A movie is opened through the catalog (0x440880), as in 3.37C.
            Gfx = Age309H.Rules.Gfx with { Pictures = Age309H.Rules.Gfx.Pictures! with { MoviesByName = false } },
            // The window procedure (0x44ce40) reads the wheel, and op 0xcf (0x4178b0) goes on from the times that fell due.
            Input = Age337C.Rules.Input with { ReadsWheel = true, CatchUpKeepsTime = true },
            // 3.21F's: the click that cancels Skip works as the button goes down (0x4062a0), and a page that Auto turns is
            // not marked as read (0x409580).
            Auto = Age321F.Rules.Auto,
            // Its AGERC.DLL's menu, commands (0x10002800) and 設定 are 3.21F's.
            Shell = Age321F.Rules.Shell,
            // The stamp follows the version. The numbered saves have 3.37C's layout, and the messages read are marked.
            Saves = SaveRules.PictureScene("330D"),
            // The keys a SYS3REG.INI that native 3.30D wrote has, in its order: 3.37C's without the movies' way (its writer
            // 0x444350).
            Settings = Age337C.Rules.Settings.Without("display", "UseIVideoWindow"),
        },
    };

    /// <summary>AGE 3.32I, 峰深き瀬にたゆたう唄's (its version resource; docs/engine-re.md, "AGE 3.32I"), a SYS3 build of 2006.
    /// It is a child of 3.30D: the games' scripts are of one ABI, and this build has two opcodes more. Its changes are the
    /// real rows of the revision diff's triage, most of them 3.37C's code.</summary>
    public static EngineBuild Age332I { get; } = Age330D with
    {
        Id = "3.32I",
        AbsentOpcodes = new HashSet<int>(),
        Rules = Age330D.Rules with
        {
            // A click at the wait stops the indicator whatever the catalog says, as in 3.37C.
            Text = Age330D.Rules.Text with { CatalogKeepsIndicatorForClicks = false },
            // A fill reads its surface's clip rectangle again (0x4247e0), and a stretched copy (0x423c30) and a colour blend
            // (0x433960) still do not.
            Gfx = Age330D.Rules.Gfx with { Pictures = Age330D.Rules.Gfx.Pictures! with { FillKeepsToClip = true } },
            // 3.37C's, which marks a page that Auto turns as read (0x4097c0), with a cancelling click of its own (0x409550).
            Auto = Age337C.Rules.Auto with { CancelClick = SkipCancelClick.ReleaseOfAnyPress },
            // Its AGERC.DLL's refresh (0x10002400) and commands (0x100028a0) are 4.15D's: the engine turns the read skip over
            // and looks at the page, and the three toggles launch CALLBACK_SETTING.
            Shell = Age415D.Rules.Shell,
            // The stamp follows the version. The numbered saves have 3.37C's layout.
            Saves = SaveRules.PictureScene("332I"),
            // 3.37C's keys, the movies' way among them (its writer 0x445090).
            Settings = Age337C.Rules.Settings,
        },
    };

    /// <summary>AGE 3.32A, 魔法が世界を救います！'s (its version resource; docs/engine-re.md, "AGE 3.32A"), three months older than
    /// 3.32I. It has the opcodes of its child, and its changes are where it still runs 3.30D's code.</summary>
    public static EngineBuild Age332A { get; } = Age332I with
    {
        Id = "3.32A",
        Rules = Age332I.Rules with
        {
            // A fill (0x4245f0) reads no clip rectangle.
            Gfx = Age330D.Rules.Gfx,
            // The click that cancels Skip works as the button goes down (0x405df0). A page that Auto turns is marked as read
            // (0x4095f0), as in 3.32I.
            Auto = Age332I.Rules.Auto with { CancelClick = SkipCancelClick.Press },
            // Its AGERC.DLL's commands (0x10002880) launch CALLBACK_SETTING for Skip and Auto, and only store the read skip.
            // The menu names the picture's key.
            Shell = Age332I.Rules.Shell with { ReadSkipCommandOnlySets = true, ScreenshotKeyShown = true },
            // The stamp follows the version.
            Saves = SaveRules.PictureScene("332A"),
        },
    };

    /// <summary>AGE 3.35E, みんな大好き子づくりばんちょう's (its version resource; docs/engine-re.md, "AGE 3.35E"), a SYS3 build
    /// of 2007. It is a child of 3.37C, whose code nearly all of it is. Its changes are the real rows of the revision diff's
    /// triage, and an AGERC.DLL of its own.</summary>
    public static EngineBuild Age335E { get; } = Age337C with
    {
        Id = "3.35E",
        AbiId = "SYS3335",
        Rules = Age337C.Rules with
        {
            // The window procedure (0x451260) reads the wheel, which 3.37C's does not.
            Input = Age337C.Rules.Input with { ReadsWheel = true },
            // Its AGERC.DLL's menu, refresh (0x10002bc0) and commands (0x100030a0) are 3.32I's, and it has the functions
            // of a battle's land, which BTL calls.
            Shell = Age332I.Rules.Shell with { Map = AgercMapRules.Lands },
            // The stamp follows the version.
            Saves = SaveRules.PictureScene("335E"),
        },
    };

    /// <summary>百千の定にかわたれし剋's AGE 5.02, the first SYS5 engine (docs/engine-re.md, "AGE 5.02"): 4.85Q's code with
    /// UTF-16 text.</summary>
    public static EngineBuild Age502 { get; } = Age485Q with
    {
        Id = "5.02",
        AbiId = "SYS5502",
        Rules = Age485Q.Rules with
        {
            // Its string opcodes count UTF-16 units (0x4531d0, 0x459130).
            Text = Age485Q.Rules.Text with { Characters = TextCharacters.Utf16Units },
            // Op 0x19c starts fast-forward again for a held key (0x453b80).
            Auto = Age485Q.Rules.Auto with { ResumeKeepsHeldSkip = true },
            // Its AGERC exports _SetMapWallEv@20 too, and a move meets the walls with an event first (agerc502_* in
            // /hyakusen/5.02/agerc_50080000.bin; docs/engine-re.md, "5.02's AGERC map").
            Shell = Age485Q.Rules.Shell with { Map = AgercMapRules.WallEventSymbols },
            Saves = new SaveRules(versionStamp: "502 ", numberedGfxRecordSize: NativeGfxSaveLayout.AlignedMatrixRecordSize,
                                  floatSectionsFromMinor: 20, numberedSoundEffects: Age472SoundEffects,
                                  bmpFormat: SaveBmpFormat.Bgra32),
            // Its SYS5REG.INI has two keys after 4.82J's: a movie's volume times the process's in Windows' mixer, which
            // needs nothing here, and no movies at all (movie_configure_volume_source_and_skip@0x4addd0).
            Settings = Age485Q.Rules.Settings
                .BindingAfter("LimitInactiveInput", new Sys4RegIniKey("system", "MovieVolSrc", "0"))
                .BindingAfter("MovieVolSrc", new Sys4RegIniKey("system", "MovieSkip", "0")),
        },
    };

    /// <summary>Every build, parents first.</summary>
    public static IReadOnlyList<EngineBuild> All { get; } =
        [Age424J, Age415D, Age414A, Age424N, Age433G, Age438D, Age443B, Age445D, Age446E, Age448I, Age460B, Age472, Age482J,
         Age485Q, Age502, Age087D, Age337C, Age309H,
         Age321F, Age330D, Age332I, Age332A, Age335E];

    public static EngineBuild? Find(string id)
        => All.FirstOrDefault(build => string.Equals(build.Id, id, StringComparison.Ordinal));

    /// <summary>The build a profile names. Its manifest also names the ABI, for the tools that read manifests; the
    /// two must agree.</summary>
    public static EngineBuild ForProfile(GameProfileManifest profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        EngineBuild build = Find(profile.EngineBuildId)
            ?? throw new InvalidDataException(
                $"profile '{profile.Id}' names engine build '{profile.EngineBuildId}', which is not declared; "
                + $"builds: {string.Join(", ", All.Select(known => known.Id))}");
        if (!string.Equals(build.AbiId, profile.EngineAbiId, StringComparison.Ordinal))
            throw new InvalidDataException(
                $"profile '{profile.Id}' names ABI '{profile.EngineAbiId}', but its engine build {build.Id} runs "
                + $"'{build.AbiId}'");
        return build;
    }

    /// <summary>
    /// The build a VM runs over <paramref name="table"/>: <paramref name="build"/> when the composition named one (it
    /// must run that table's ABI), else, for tests and tools that run a bare table, the first build declared for the
    /// table's ABI, or <see cref="Age424J"/> for a table of no build's ABI (the opcode catalog, a test's own table).
    /// </summary>
    public static EngineBuild ForVm(EngineBuild? build, OpcodeTable table)
    {
        ArgumentNullException.ThrowIfNull(table);
        if (build == null)
            return All.FirstOrDefault(known => string.Equals(known.AbiId, table.AbiId, StringComparison.Ordinal))
                   ?? Age424J;
        if (!string.Equals(build.AbiId, table.AbiId, StringComparison.Ordinal))
            throw new ArgumentException(
                $"engine build {build.Id} runs ABI '{build.AbiId}', not the opcode table's '{table.AbiId}'",
                nameof(build));
        return build;
    }
}
