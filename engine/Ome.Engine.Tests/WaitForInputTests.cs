using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

public class WaitForInputTests
{
    private sealed class NestedWaitHost : RecordingWaits
    {
        public VirtualMachine Vm = null!;
        public bool SawDormantParentCallback;
        public bool SawParentCallbackRestored;

        public override void WaitForInput(System.Func<bool> serviceInputCallback)
        {
            Waits++;
            SawDormantParentCallback =
                Vm.RawInputCallbackScriptName == "PARENT"
                && !Vm.IsRawInputCallbackActive;
        }

        public override void Sleep(long duration)
        {
            SawParentCallbackRestored =
                Vm.RawInputCallbackScriptName == "PARENT"
                && Vm.IsRawInputCallbackActive;
        }
    }

    // wait-for-input (0x72) fires per page. Synthesize a two-page scene and assert it fires exactly
    // twice — full handling, no dependency on a real scene's (stubbed) line count.
    [Fact]
    public void WaitForInputFiresOncePerPage()
    {
        var t = OpcodeTableJson.Load(Paths.OpcodesJson);
        (int, Operand[]) ShowText(int s) => (0x6e, new[] { new Operand(0, 0), new Operand(2, s) });
        (int, Operand[]) Wait() => (0x72, new[] { new Operand(0, 0) });
        (int, Operand[]) Exit() => (0x2, System.Array.Empty<Operand>());

        var scene = ScriptAssembler.Assemble(t, "TWOPAGE",
            new List<(int, Operand[])> { ShowText(0), Wait(), ShowText(1), Wait(), Exit() },
            new[] { "page one", "page two" });

        var host = new RecordingWaits();
        var vm = new VirtualMachine(scene, t, host);
        vm.Run();

        Assert.Equal(2, host.Waits);
        Assert.Equal(new[] { "page one", "page two" }, vm.Emitted.Select(e => e.Text).ToArray());
        Assert.Equal("exit", vm.HaltReason);
    }

    [Fact]
    public void DormantParentRawInputCallbackDoesNotOwnNestedDialogueWait()
    {
        var t = OpcodeTableJson.Load(Paths.OpcodesJson);
        var child = ScriptAssembler.Assemble(t, "CHILD", new List<(int, Operand[])>
        {
            (0x6e, new[] { new Operand(0, 0), new Operand(2, 0) }),
            (0x72, new[] { new Operand(0, 0) }),
            (0x2, System.Array.Empty<Operand>()),
        }, new[] { "nested dialogue" });
        var parent = ScriptAssembler.Assemble(t, "PARENT", new List<(int, Operand[])>
        {
            // FIELD-style timed mouse callback remains registered while call-script enters an ADV scene.
            (0xcc, new[] { new Operand(0, 50), new Operand(0, 0xffff_ffff) }),
            (0x3, new[] { new Operand(0, 5) }),
            (0xc8, new[] { new Operand(0, 0) }),
            (0x2, System.Array.Empty<Operand>()),
        }, System.Array.Empty<string>());
        var host = new NestedWaitHost();
        var vm = new VirtualMachine(parent, t, host, provider: new MapProvider(new() { [5] = child }));
        host.Vm = vm;

        vm.Run();

        Assert.True(host.SawDormantParentCallback);
        Assert.True(host.SawParentCallbackRestored);
        Assert.Equal(1, host.Waits);
        Assert.False(vm.IsRawInputCallbackActive);
        Assert.Equal("exit", vm.HaltReason);
    }

    // 戦女神2's battle keeps its 40 ms mouse callback registered while a message of its own waits (BTL@0x889c). Native's
    // poll of the wait (adv_input_service_poll) does not look at that callback: the click ends the wait.
    [Theory]
    [InlineData(0x72, false)]
    [InlineData(0xfa, false)]
    [InlineData(0xfa, true)]
    public void AClickEndsAWaitOfAFrameWithATimedMouseCallback(int wait, bool key)
    {
        var t = OpcodeTableJson.Load(Paths.OpcodesJson);
        Operand[] none = System.Array.Empty<Operand>();
        var script = ScriptAssembler.Assemble(t, "TIMED", new List<(int, Operand[])>
        {
            (0xcc, new[] { new Operand(0, 40), new Operand(0, wait == 0x72 ? 9 : 7) }),
            (wait, wait == 0x72 ? new[] { new Operand(0, 0) } : none),
            (0x2, none),
            (0x5, none),   // the callback
        }, System.Array.Empty<string>());
        using var locator = new PageLocatorState("TIMED", null);
        HeadlessNativesTests.NativeSet natives = HeadlessNativesTests.Natives(locator, new FrameClock());
        VirtualMachine vm = natives.Vm(script, t);
        InputAndWaits waits = natives.Waits;

        Task engine = Task.Run(() => waits.RunEngine(() => vm.Run()));
        Assert.True(SpinWait.SpinUntil(() => waits.IsWaiting, System.TimeSpan.FromSeconds(10)));
        if (key)
            waits.Key(0x0d, pressed: true);
        else
        {
            waits.MouseButton(0, pressed: true, 10, 20);
            waits.MouseButton(0, pressed: false, 10, 20);
        }
        bool ended = engine.Wait(System.TimeSpan.FromSeconds(5));
        if (!ended) waits.SignalInput();   // so that the engine thread ends with the test
        Assert.True(ended, "the click did not end the wait");
        Assert.Equal("exit", vm.HaltReason);
    }
}
