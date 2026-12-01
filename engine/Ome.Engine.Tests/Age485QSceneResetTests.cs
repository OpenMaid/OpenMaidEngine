using System;
using System.Collections.Generic;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// AGE 4.85Q's scene reset (docs/engine-re.md, "天冥のコンキスタ against 天結いラビリンスマイスター, triaged"):
/// op_0x9_reset_scene_and_reload_root@0x459fc0 releases the ten Live2D slots after the 1000 surfaces, under the gate
/// that releases the surfaces, <c>(CreateObject &amp; 2) &amp;&amp; (AutoFreeTex &amp; 1)</c>; 4.60B's reset keeps
/// the models (<see cref="GfxRules.SceneResetReleasesLive2DSlots"/>).
/// </summary>
public class Age485QSceneResetTests
{
    private const int Exit = 0x2, ResetScene = 0x9;

    [Theory]
    [InlineData("4.85Q", 2, 3, true)]    // 天結いラビリンスマイスター: CREATEOBJECT 2, AUTOFREETEX 3
    [InlineData("4.85Q", 2, 1, true)]
    [InlineData("4.85Q", 2, 2, false)]   // bit 1 releases at a numbered load only
    [InlineData("4.85Q", 1, 3, false)]   // without the object backend's bit
    [InlineData("4.60B", 2, 3, false)]   // 天結いキャッスルマイスター's reset releases the surfaces only
    public void TheResetReleasesTheLiveTwoDSlotsWhereTheBuildDoes(string buildId, int createObject, int autoFreeTex,
                                                                  bool released)
    {
        EngineBuild build = EngineBuilds.Find(buildId)!;
        var table = OpcodeTableJson.Load(Paths.OpcodesJson, build.AbiId);
        Script initial = ScriptAssembler.Assemble(table, "INITIAL", [(ResetScene, [])], []);
        Script system4 = ScriptAssembler.Assemble(table, "SYSTEM4", [(Exit, [])], []);
        var vm = new VirtualMachine(initial, table, new RecordingWaits(),
                                    new VmOptions(CreateObject: createObject, AutoFreeTex: autoFreeTex),
                                    provider: new MapProvider(new Dictionary<long, Script> { [0] = system4 }),
                                    build: build);
        vm.Gfx.LoadLive2DModel(0, 0x100);
        vm.Gfx.LoadLive2DModel(9, 0x109);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(released, vm.Gfx.TryGetLive2DSlot(0) is null);
        Assert.Equal(released, vm.Gfx.TryGetLive2DSlot(9) is null);
    }
}
