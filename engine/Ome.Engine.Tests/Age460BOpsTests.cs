using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// The ops 天結いキャッスルマイスター's boot reaches that no older build has, each as /amayui/4.60B's handler and worker
/// leave their state (docs/engine-re.md, "珊海王の円環 against 天結いキャッスルマイスター, triaged", and "4.60B's
/// Live2D"): the touch registration and gesture map (ops 0x308, 0x30a), the sound lists (0x1d7, 0x1d8), and the Live2D
/// slots and records, which the port keeps and does not draw yet.
/// </summary>
public class Age460BOpsTests
{
    private const int Exit = 0x2, ClearObjects = 0x1f6, EraseObjects = 0x1f7, CloneObject = 0x21d;
    private const int SetTouchRegistration = 0x308, MapTouchGesture = 0x30a, ResetSoundList = 0x1d7,
                      AddToSoundList = 0x1d8;
    private const int LoadModel = 0x341, ReleaseModel = 0x342, Attach = 0x344, LoadTexture = 0x345, Translate = 0x349,
                      Tween = 0x34d, LoadMotion = 0x34e, FadeOverride = 0x352;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4450");

    private static Operand I(long value) => new(0, value);
    private static Operand F(float value) => new(1, unchecked((uint)BitConverter.SingleToInt32Bits(value)));
    private static Operand G(int address) => new(3, address);

    private static (VirtualMachine Vm, RecordingWaits Host) Run(AudioRig? rig, params (int, Operand[])[] ops)
    {
        var all = ops.Append((Exit, Array.Empty<Operand>())).ToList();
        var script = ScriptAssembler.Assemble(Table, "AGE460B", all, []);
        var host = new RecordingWaits();
        VirtualMachine vm;
        if (rig is null)
            vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age460B);
        else
        {
            host.Clock = rig.Clock;
            vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age460B, skipAndAuto: rig.Skip,
                                    audio: rig.Audio, tick: rig.Tick);
        }
        vm.Run();
        return (vm, host);
    }

    // ---- touch, ops 0x308 and 0x30a ----

    [Fact]
    public void AGesturesActionIsMinusOneUntilOp0x30aMapsIt()
    {
        // input_manager_initialize_defaults@0x477dd0 fills the eight entries with -1.
        var (vm, host) = Run(null,
            (SetTouchRegistration, [I(1)]),               // registers nothing where USER32 loads
            (MapTouchGesture, [I(5), I(7)]),
            (MapTouchGesture, [I(31), I(0)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Warnings);
        Assert.Equal(5, vm.InputBindings.TouchGestureAction(7));
        Assert.Equal(31, vm.InputBindings.TouchGestureAction(0));
        Assert.Equal(-1, vm.InputBindings.TouchGestureAction(3));
        Assert.Equal(-1, vm.InputBindings.TouchGestureAction(8));
    }

    // ---- the sound lists, ops 0x1d7 and 0x1d8 ----

    [Fact]
    public void TheSoundListsAreBuiltAsAutorunBuildsThem()
    {
        var rig = new AudioRig(rules: EngineBuilds.Age460B.Rules.Audio);
        var (vm, _) = Run(rig,
            (ResetSoundList, [G(0x300), I(1)]),                  // $3$AUTORUN: 1D7 [0x1396] 1 makes list 1
            (AddToSoundList, [G(0x301), I(1), I(0x30003b2)]),    // and 1D8 [0x70801e] 1 0x30003b2 appends to it
            (AddToSoundList, [G(0x302), I(1), I(0x30003b3)]),
            (ResetSoundList, [G(0x303), I(3)]),                  // lists 2 and 3 made
            (ResetSoundList, [G(0x304), I(1)]),                  // list 1 back to its entry 0
            (AddToSoundList, [G(0x305), I(1), I(0x30003b4)]),
            (AddToSoundList, [G(0x306), I(1), I(0)]),            // a 0 is stored like a file...
            (AddToSoundList, [G(0x307), I(1), I(0x30003b5)]),    // ...and the next file takes its entry
            (ResetSoundList, [G(0x308), I(0)]),                  // list 0 changes nothing
            (ResetSoundList, [G(0x309), I(-1)]),
            (AddToSoundList, [G(0x30a), I(4), I(1)]),            // no list 4
            (AddToSoundList, [G(0x30b), I(0), I(1)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(new long[] { 0, 0x1000001, 0x1000002, 2, 0, 0x1000001, 0x1000002, 2, 0, -1, -1, -1 },
                     Enumerable.Range(0x300, 12).Select(address => vm.Globals[address]).ToArray());
        Assert.Equal([0, 0x30003b4, 0x30003b5], rig.Audio.SoundList(1));
        Assert.Equal([0], rig.Audio.SoundList(3));
        Assert.Null(rig.Audio.SoundList(4));
    }

    // ---- the Live2D slots, ops 0x341, 0x342, 0x345, 0x34e and 0x352 ----

    [Fact]
    public void ASlotKeepsItsModelTexturesAndMotionsUntilALoadOrAReleaseReplacesThem()
    {
        var (vm, host) = Run(null,
            (LoadModel, [I(0x4c8e), I(2)]),                       // SETL2DMOC's first model and its two textures
            (LoadTexture, [I(0x4f9a), I(2), I(0)]),
            (LoadTexture, [I(0x4f9b), I(2), I(1)]),
            (FadeOverride, [I(2), I(0), I(0)]),                   // TITLE: 352 0 0 0, then its motion
            (FadeOverride, [I(2), I(1), I(300)]),
            (LoadMotion, [I(0x5274), I(0), I(2), I(1)]),          // file, which, slot, loop
            (LoadMotion, [I(0x5275), I(1), I(2), I(1)]));         // the overrides went to motion A

        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        GfxState.Live2DSlot slot = Assert.IsType<GfxState.Live2DSlot>(vm.Gfx.TryGetLive2DSlot(2));
        Assert.Equal(0x4c8e, slot.ModelFile);
        Assert.Equal([0x4f9a, 0x4f9b, -1, -1, -1, -1, -1, -1, -1, -1], slot.Textures);
        Assert.Equal((0x5274L, true, true, (int?)0, (int?)300),
                     (slot.MotionA, slot.Loop, slot.MotionAPlaying, slot.MotionAFadeIn, slot.MotionAFadeOut));
        Assert.Equal((0x5275L, true, (int?)null, (int?)null),
                     (slot.MotionB, slot.MotionBPlaying, slot.MotionBFadeIn, slot.MotionBFadeOut));
        Assert.Null(slot.PendingFadeIn);
        Assert.Null(slot.PendingFadeOut);
        Assert.Null(vm.Gfx.TryGetLive2DSlot(0));

        (vm, _) = Run(null,
            (LoadModel, [I(0x4c8e), I(2)]),
            (ReleaseModel, [I(2)]), (ReleaseModel, [I(2)]),       // an empty slot stays empty
            (LoadModel, [I(0x395f), I(4)]), (LoadTexture, [I(0x4f9c), I(4), I(0)]),
            (LoadMotion, [I(0x5274), I(0), I(4), I(1)]),
            (LoadModel, [I(0x4f9e), I(4)]));                      // the slot's model and all it held are replaced
        Assert.Equal("exit", vm.HaltReason);
        Assert.Null(vm.Gfx.TryGetLive2DSlot(2));
        slot = vm.Gfx.TryGetLive2DSlot(4)!;
        Assert.Equal((0x4f9eL, -1L, -1L, false), (slot.ModelFile, slot.Textures[0], slot.MotionA, slot.Loop));

        // age_live2d_model_set_loop@0x4784d0 tests the operand signed: -1 does not loop.
        (vm, _) = Run(null, (LoadModel, [I(0x4c8e), I(2)]), (LoadMotion, [I(0x5274), I(0), I(2), I(-1)]));
        Assert.False(vm.Gfx.TryGetLive2DSlot(2)!.Loop);
    }

    [Theory]
    [InlineData(LoadTexture, "L2Dテクスチャファイル 9 の読み込みに失敗しました")]
    [InlineData(LoadMotion, "L2Dモーションファイル 9 の読み込みに失敗しました")]
    public void ATextureOrMotionForASlotWithNoModelRaisesNativesBox(int op, string text)
    {
        // age_live2d_model_load_texture@0x478370 and _load_motion@0x478640 read through the slot's wrapper, which an
        // empty slot does not have: native faults, and the port raises the op's load error (flags 0x10007) instead.
        Operand[] operands = op == LoadTexture ? [I(9), I(4), I(0)] : [I(9), I(0), I(4), I(1)];
        var (vm, host) = Run(null, (op, operands));

        Assert.StartsWith("script-error: ", vm.HaltReason);
        Assert.Contains(text, vm.HaltReason);
        Assert.Equal(AgeBoxButtons.AbortRetryIgnore, Assert.Single(host.Diagnostics).Parts!.Buttons);
    }

    [Fact]
    public void AFadeOverrideForASlotWithNoModelHalts()
    {
        // gfx_live2d_slot_set_fade_override@0x4a1ac0 writes through the slot's null wrapper.
        var (vm, _) = Run(null, (FadeOverride, [I(4), I(0), I(0)]));
        Assert.StartsWith("live2d-slot-empty: AGE460B@0x0 ", vm.HaltReason);
    }

    // ---- the Live2D records, ops 0x344, 0x349 and 0x34d ----

    private static void Near(Matrix4x4 expected, Matrix4x4 actual)
    {
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
                Assert.Equal(expected[row, column], actual[row, column], 5);
    }

    [Fact]
    public void TheRecordOpsFillTheHandlesLive2DRecord()
    {
        var (vm, _) = Run(null,
            (Tween, [I(0x15), I(0), I(200), F(1), F(2), F(3)]),     // no slot: the record is made, nothing starts
            (Attach, [I(0x14), I(3)]),                              // TITLE: 344 0x14 0
            (Translate, [I(0x14), F(-50), F(10.5f), F(0)]),
            (Tween, [I(0x14), I(400), I(500), F(5), F(6), F(7)]));  // BTL's delays and durations

        Assert.Equal("exit", vm.HaltReason);
        GfxState.GfxModel record = Assert.IsType<GfxState.GfxModel>(vm.Gfx.TryGetLive2DModel(0x14));
        Assert.Equal((true, 3, true), (record.Made, record.MeshSlot, record.TransformSet));
        Near(Matrix4x4.CreateTranslation(-50, 10.5f, 0), record.Translation);
        Assert.Equal((true, 0L, 400L, 500L),
                     (record.Tweening, record.TweenStartMs, record.TranslationDelayMs, record.TranslationDurationMs));
        Near(Matrix4x4.CreateTranslation(5, 6, 7), record.TranslationTarget);

        GfxState.GfxModel unattached = vm.Gfx.TryGetLive2DModel(0x15)!;
        Assert.Equal((false, false, false), (unattached.Made, unattached.Tweening, unattached.TransformSet));
        Assert.Null(vm.Gfx.TryGetModel(0x14));                      // not 4.43B's model map
        Assert.Null(vm.Gfx.TryGet(0x14));                           // and no retained object
    }

    [Fact]
    public void AnEraseOrAClearTakesTheRecordsAndACloneCopiesOne()
    {
        var (vm, _) = Run(null,
            (Attach, [I(1), I(0)]), (Attach, [I(2), I(0)]), (Attach, [I(3), I(0)]), (Attach, [I(10), I(1)]),
            (EraseObjects, [I(1), I(0)]),                           // one handle
            (EraseObjects, [I(2), I(2)]),                           // the range 2 and 3
            (CloneObject, [I(10), I(11)]));                         // gfx_object_clone@0x4ac0d0 copies the record
        Assert.Equal(2, vm.Gfx.Live2DModelCount);
        GfxState.GfxModel clone = vm.Gfx.TryGetLive2DModel(11)!;
        Assert.Equal((true, 1), (clone.Made, clone.MeshSlot));
        Assert.NotSame(vm.Gfx.TryGetLive2DModel(10), clone);

        (vm, _) = Run(null, (LoadModel, [I(0x4c8e), I(0)]), (Attach, [I(0x14), I(0)]), (ClearObjects, []));
        Assert.Equal(0, vm.Gfx.Live2DModelCount);
        Assert.NotNull(vm.Gfx.TryGetLive2DSlot(0));                // the slots outlive the scene's objects
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ANumberedLoadReleasesTheLive2DModelsWhereTheCatalogSaysSo(bool createObjectBit1)
    {
        // save_data_deserialize_and_begin_restore@0x410160 clears the Live2D map and releases the ten slots under
        // set:CreateObject bit 1, beside the polygon map; a save holds neither.
        Graphics graphics = Graphics.Headless();
        graphics.State.LoadLive2DModel(0, 0x4c8e);
        graphics.State.SetLive2DModelSlot(0x14, 0);

        graphics.ReadSaveRecords(graphics.State.CapturePersistenceSnapshot(), releaseAllSurfaces: false,
                                 createObjectBit1);

        Assert.Equal(createObjectBit1 ? 0 : 1, graphics.State.Live2DModelCount);
        Assert.Equal(!createObjectBit1, graphics.State.TryGetLive2DSlot(0) is not null);
    }
}
