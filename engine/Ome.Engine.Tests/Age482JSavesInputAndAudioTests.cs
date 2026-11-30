using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// Three real rows of AGE 4.82J's triage (docs/engine-re.md, "封緘のグラセスタ against 天冥のコンキスタ, triaged"): the
/// numbered save's 0x300-byte graphics records, system:LimitInactiveInput and the gate it and LimitJoy put on the pads,
/// and a movie's linear volume.
/// </summary>
public class Age482JSavesInputAndAudioTests
{
    // ---- the numbered save's graphics records ----

    // 4.82J's record as gfx_object_init_default@0x4caed0 fills it, with 4.72's dwords 0x1a, 0x1b and 0xb8 (its bytes
    // 0x68, 0x6c and 0x2e0) written at 4.82J's 0x68, 0x70 and 0x2f0, and its padding dwords 0x1b, 0x95 to 0x97 and
    // 0xbd to 0xbf left as a native run leaves them.
    private static byte[] AlignedRecord()
    {
        byte[] record = new byte[0x300];
        void Int(int at, int value) => BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(at), value);
        void Float(int at, float value) => Int(at, BitConverter.SingleToInt32Bits(value));
        Int(0, 1);                    // visible
        Int(4, 7);                    // the source slot
        Int(0x60, -1);
        Int(0x64, -1);
        foreach (int matrix in new[] { 0x70, 0xb0, 0xf0, 0x130, 0x170, 0x1b0, 0x260, 0x2a0 })
            foreach (int diagonal in new[] { 0, 0x14, 0x28, 0x3c })
                Float(matrix + diagonal, 1);
        Int(0x244, -1);               // the cyclic colour's target, 4.72's 0x240
        Int(0x68, 1);                 // 4.72's dword 0x1a: a transform setter ran
        Float(0x70, 2);               // 4.72's dword 0x1b: the current scale's x
        Float(0x2e4, 0);              // the rotation cache, 4.72's 0x2d4 to 0x2e0
        Float(0x2e8, 0);
        Float(0x2ec, 1);
        Float(0x2f0, 0.75f);          // 4.72's dword 0xb8: its radians
        foreach (int padding in new[] { 0x6c, 0x254, 0x258, 0x25c, 0x2f4, 0x2f8, 0x2fc })
            Int(padding, 0x5a5a5a5a);
        return record;
    }

    [Fact]
    public void ANumberedSavesGraphicsRecordsAreThreeHundredBytesWithTheirMatricesAligned()
    {
        SaveRules rules = EngineBuilds.Age482J.Rules.Saves;
        Assert.Equal(NativeGfxSaveLayout.AlignedMatrixRecordSize, rules.NumberedGfxRecordSize);
        NativeGfxSaveLayout layout = NativeGfxSaveLayout.FromRecordSize(0x300);
        Assert.True(layout.HasRotationCache);
        // context_state_serialize@0x439cf0 writes tag 0x300 and steps (0x300 + 1) dwords an object.
        Assert.Equal(0xc04, layout.EntryStrideBytes);
        Assert.Equal(new[] { 0x68, 0x70, 0x24c, 0x260, 0x2f0 },
                     new[] { 0x68, 0x6c, 0x248, 0x250, 0x2e0 }.Select(layout.FieldOffset).ToArray());

        byte[] record = AlignedRecord();
        NativeNumberedSaveState state = NativeNumberedSaveCodec.Empty(
            [new NativeSavedScriptFrame(-1, 0, [], 0, -1)], rules.NumberedGfxRecordSize, rules.NumberedSoundEffects) with
        {
            GfxObjects = [new NativeSavedGfxObject(0x100, record)],
            RangeTransformRecord = AlignedRecord(),
        };
        NativeNumberedSaveState read = NativeNumberedSaveCodec.Decode(
            NativeNumberedSaveCodec.Encode(state), rules.NumberedGfxRecordSize, soundEffects: rules.NumberedSoundEffects);
        Assert.Equal(record, read.GfxObjects.Single().Record);

        GfxPersistenceSnapshot snapshot = NativeGfxPersistenceCodec.Decode(read);
        GfxState.GfxObject restored = snapshot.Objects.Single().Object;
        Assert.True(restored.TransformMarked);
        Assert.Equal((2.0, 1.0, 1.0), restored.ScaleCurrent);
        Assert.Equal(0.75, restored.EvaluatedRotationCache!.Value.Radians, 6);
        Assert.Equal(7, restored.SourceSlot);

        // Restored and saved again, the record comes back as it was read, its padding included.
        var gfx = new GfxState();
        gfx.RestorePersistenceSnapshot(snapshot);
        var captured = NativeGfxPersistenceCodec.Capture(gfx, rules.NumberedGfxRecordSize);
        Assert.Equal(record, captured.Objects.Single().Record);
        Assert.Equal(record, captured.RangeRecord);
    }

    [Fact]
    public void ANewObjectsRecordIsTheAlignedDefault()
    {
        var gfx = new GfxState();
        gfx.SetSurface(1, 5, -1);
        gfx.BindDraw(0x100, 1, 0, 0, 10, 10, 0, 0);
        byte[] record = NativeGfxPersistenceCodec.Capture(gfx, NativeGfxSaveLayout.AlignedMatrixRecordSize)
            .Objects.Single().Record;
        int Int(int at) => BinaryPrimitives.ReadInt32LittleEndian(record.AsSpan(at));
        float Float(int at) => BitConverter.Int32BitsToSingle(Int(at));

        Assert.Equal(0x300, record.Length);
        Assert.Equal((-1, -1, -1), (Int(0x60), Int(0x64), Int(0x244)));
        foreach (int matrix in new[] { 0x70, 0xb0, 0xf0, 0x130, 0x170, 0x1b0, 0x260, 0x2a0 })
        {
            Assert.Equal(new[] { 1f, 1f, 1f, 1f }, new[] { 0, 0x14, 0x28, 0x3c }.Select(at => Float(matrix + at)).ToArray());
            Assert.Equal(0f, Float(matrix + 4));
        }
        Assert.All(new[] { 0x6c, 0x254, 0x258, 0x25c, 0x2f4, 0x2f8, 0x2fc }, at => Assert.Equal(0, Int(at)));
        Assert.Equal(0, Int(0x240));   // 4.72's colour target lies 4 on: 4.82J's 0x240 holds the source's columns
    }

    /// <summary>Its thumbnails and screenshots are 32-bit BMPs (gfx_texture_write_bmp_by_format@0x4c2a00), with the
    /// older writer's bfSize, which leaves out the file header; the port reads either depth.</summary>
    [Fact]
    public void ItsThumbnailsAreThirtyTwoBitBitmaps()
    {
        Assert.Equal(32, EngineBuilds.Age482J.Rules.Saves.ThumbnailBitsPerPixel);
        Assert.Equal(24, EngineBuilds.Age472.Rules.Saves.ThumbnailBitsPerPixel);

        var image = new RgbaImage(3, 2, [10, 20, 30, 255, 40, 50, 60, 255, 70, 80, 90, 255,
                                         1, 2, 3, 255, 4, 5, 6, 128, 7, 8, 9, 255]);
        byte[] file = NumberedThumbnailCodec.Encode(image, EngineBuilds.Age482J.Rules.Saves.ThumbnailBitsPerPixel);
        Assert.Equal(54 + 3 * 2 * 4, file.Length);
        Assert.Equal((40 + 24, 32), (BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(2)),
                                     (int)BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(28))));
        // The bottom row first, each pixel B, G, R, A.
        Assert.Equal(new byte[] { 3, 2, 1, 255, 6, 5, 4, 128 }, file.AsSpan(54, 8).ToArray());
        Assert.Equal(image.Pixels, NumberedThumbnailCodec.Decode(file).Pixels);

        byte[] older = NumberedThumbnailCodec.Encode(image);
        Assert.Equal(54 + 2 * 12, older.Length);   // 9 bytes a row, padded to 12
        Assert.Equal(image.Pixels.Select((value, at) => at % 4 == 3 ? (byte)255 : value),
                     NumberedThumbnailCodec.Decode(older).Pixels);
    }

    // ---- system:LimitInactiveInput and the pads ----

    /// <summary>The SYS4REG.INI loader (0x4ac440) and writer (0x4adf90) bind system:LimitInactiveInput after LimitTouch,
    /// registered 0 (0x4a8100): 4.72's 56 keys and it.</summary>
    [Fact]
    public void TheSettingsBindLimitInactiveInputAfterLimitTouch()
    {
        IReadOnlyList<Sys4RegIniKey> keys = EngineBuilds.Age482J.Rules.Settings.BoundKeys;
        Assert.Equal(EngineBuilds.Age472.Rules.Settings.BoundKeys, keys.Where(key => key.Key != "LimitInactiveInput"));
        List<string> names = keys.Select(key => $"{key.Section}:{key.Key}={key.Default}").ToList();
        Assert.Equal(57, names.Count);
        Assert.Equal(["system:LimitJoy=0", "system:LimitTouch=0", "system:LimitInactiveInput=0"],
                     names.Skip(names.IndexOf("system:LimitJoy=0")).Take(3));

        string folder = Directory.CreateTempSubdirectory("ome-482j-settings-").FullName;
        try
        {
            string path = Path.Combine(folder, Sys4RegIniStore.FileName);
            new Sys4RegIniStore(path, 0, settingsRules: EngineBuilds.Age482J.Rules.Settings).SaveInt("system", "LimitJoy", 0);
            List<string> lines = File.ReadAllLines(path).ToList();
            Assert.Equal(["LimitJoy=0", "LimitTouch=0", "LimitInactiveInput=0"],
                         lines.Skip(lines.IndexOf("LimitJoy=0")).Take(3));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    // Godot's JoyButton A, and native's XInput button 0 (input_reset_bindings@0x499240).
    private const int SdlA = 0;

    private static int Action(int slot) => 1 << (slot + 4);

    private static InputBindings PadBindings(InputRules rules, Func<(int, int)> settings)
    {
        var bindings = new InputBindings(rules) { PadMode = InputBindings.PadModeXInput, PadLimitSettings = settings };
        Assert.True(bindings.SetActionCount(10));
        for (int slot = 0; slot < InputBindings.MaximumActions; slot++) bindings.MapJoystickButton(slot, 31);
        bindings.MapJoystickButton(0, 0);
        bindings.UpdateJoystickButton(SdlA, true);
        return bindings;
    }

    [Fact]
    public void LimitJoyOrAnInactiveWindowUnderLimitInactiveInputReadsNoPad()
    {
        (int LimitJoy, int LimitInactiveInput) settings = (0, 0);
        InputBindings bindings = PadBindings(EngineBuilds.Age482J.Rules.Input, () => settings);
        Assert.Equal(Action(0), bindings.PollActionMask());

        bindings.ApplicationActive = false;
        Assert.Equal(Action(0), bindings.PollActionMask());   // bit 0 clear: an inactive window still reads the pads
        settings = (0, 1);
        Assert.Equal(0, bindings.PollActionMask());
        Assert.Equal(0, bindings.JoystickButtonActionMask(0));
        settings = (0, 2);
        Assert.Equal(Action(0), bindings.PollActionMask());   // only bit 0 counts
        bindings.ApplicationActive = true;
        settings = (0, 1);
        Assert.Equal(Action(0), bindings.PollActionMask());

        settings = (1, 0);
        Assert.Equal(0, bindings.PollActionMask());
        settings = (2, 0);
        Assert.Equal(Action(0), bindings.PollActionMask());   // the polls test LimitJoy == 1

        // 4.72 reads neither key there.
        InputBindings older = PadBindings(EngineBuilds.Age472.Rules.Input, () => (1, 1));
        older.ApplicationActive = false;
        Assert.Equal(Action(0), older.PollActionMask());
    }

    [Fact]
    public void GatedOpsTwoF9AndTwoFbReportNoPad()
    {
        const int Imm = 0, GlobalInt = 3, GlobalFloat = 4, Exit = 0x2, SetPadMode = 0x30c, ReadAxes = 0x2f9, ReadButtons = 0x2fb;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482");
        Script script = ScriptAssembler.Assemble(table, "SETJOY.BIN",
        [
            (SetPadMode, [new Operand(Imm, 3)]),
            (ReadAxes, [new Operand(GlobalInt, 0x100), new Operand(GlobalFloat, 1), new Operand(GlobalFloat, 2),
                        new Operand(GlobalFloat, 3), new Operand(GlobalFloat, 4), new Operand(GlobalFloat, 5),
                        new Operand(GlobalFloat, 6)]),
            (ReadButtons, [new Operand(GlobalInt, 0x101)]),
            (Exit, []),
        ], []);

        foreach ((int limitJoy, bool gated) in new[] { (0, false), (1, true) })
        {
            var saves = new SavesAndSettings();
            saves.WriteSetting("system", "LimitJoy", limitJoy);
            var vm = new VirtualMachine(script, table, new RecordingWaits { JoystickButtonCount = 12 }, saves: saves,
                                        build: EngineBuilds.Age482J);
            vm.InputBindings.UpdateJoystickButton(SdlA, true);
            vm.Run();
            Assert.Equal("exit", vm.HaltReason);
            Assert.Equal(gated ? (0L, 0L) : (1L, 1L),
                         (vm.Globals.GetValueOrDefault(0x100), vm.Globals.GetValueOrDefault(0x101)));
        }
    }

    // ---- a movie's volume ----

    /// <summary>movie_put_volume@0x4a0b00 gives the media engine route × master / 10⁸ as a linear amplitude: the
    /// master once, where the buses carry it twice, so the stream gives one back. 4.72's DirectShow curve is in
    /// AudioNativeTests.</summary>
    [Fact]
    public void AMoviesVolumeIsLinearWithTheMasterOnce()
    {
        var rig = new AudioRig(rules: EngineBuilds.Age482J.Rules.Audio);
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Music, 5000));
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Master, 5000));
        // 2500 is -12.04 dB, of which the buses give -18.06.
        Assert.Equal(6.02f, rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.Music), 0.01f);
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Master, 10_000));
        Assert.Equal(0f, rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.Music), 0.01f);

        var older = new AudioRig(rules: EngineBuilds.Age472.Rules.Audio);
        Assert.True(older.Audio.TrySetVolume((int)AudioMixerCategory.Music, 5000));
        Assert.Equal(-10.0f + 6.02f, older.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.Music), 0.01f);
    }
}
