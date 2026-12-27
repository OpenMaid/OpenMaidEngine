using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// Op 0xd8's interval interrupt while an instruction waits (docs/engine-re.md, "Op 0xd8's interval interrupt"): native's
/// main loop asks its timer before it serves whatever wait is on, so 幻燐の姫将軍2's and 空帝戦騎's faces go on speaking and
/// blinking while a page waits for the click. The engine thread runs the script here and the test is the front end, which
/// moves the clock.
/// </summary>
public sealed class IntervalInterruptInWaitsTests : IDisposable
{
    private const int Imm = 0, GlobalInt = 3;
    private const int ExitRequest = 0x1, Exit = 0x2, Preload = 0x6, Add = 0x50, Mov = 0x55, WaitForInput = 0x72,
                      Jcc = 0xa0, Sleep = 0xc8, Arm = 0xd8;
    private const long Animation = 0x1234;
    private const int Runs = 0x200, After = 0x201, Leave = 0x202;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);

    private readonly FrameClock _clock = new();
    private readonly PageLocatorState _locator = new("FIELD", null);
    private readonly InputAndWaits _waits;
    private readonly VirtualMachine _vm;
    private readonly Task _engine;

    public void Dispose()
    {
        _waits.Stop();
        Assert.True(_engine.Wait(VmRunThread.HangGuard));
        _locator.Dispose();
    }

    private static Operand I(long value) => new(Imm, value);
    private static Operand G(int address) => new(GlobalInt, address);

    private static Script Assemble(string name, params (int, Operand[])[] ops)
        => ScriptAssembler.Assemble(Table, name, ops.ToList(), []);

    private sealed class OneScript(Script script) : IScriptProvider
    {
        public Script? GetById(long id) => id == Animation ? script : null;
    }

    public IntervalInterruptInWaitsTests()
    {
        // Slot 31 counts its runs. The script arms it every 50 ms, waits as the test asks and notes the count then.
        HeadlessNativesTests.NativeSet natives = HeadlessNativesTests.Natives(_locator, _clock);
        _waits = natives.Waits;
        _vm = natives.Vm(
            Assemble("FIELD.BIN",
                (Preload, [I(Animation), I(31)]),
                (Arm, [I(50), I(31)]),
                (WaitForInput, [I(0)]),
                (Mov, [G(After), G(Runs)]),
                (Sleep, [I(1_000_000)]),
                (Exit, [])),
            Table,
            provider: new OneScript(Assemble("FANIME.BIN",
                (Add, [G(Runs), G(Runs), I(1)]),        // at 0, of 7 words
                (Jcc, [G(Leave), I(0x0f), I(0x0e)]),    // at 7, of 7 words
                (Exit, []),                             // at 0x0e
                (ExitRequest, []))));                   // at 0x0f
        _engine = Task.Run(() => _waits.RunEngine(() => _vm.Run()));
    }

    private long Count => _waits.Invoke(() => _vm.Globals.GetValueOrDefault(Runs));

    /// <summary>One frame of the front end's, 60 ms on the clock: more than the interrupt's interval.</summary>
    private void Frame()
    {
        _clock.Advance(0.06);
        _waits.RunFrameTurn(null, null, null, (int)VmRunThread.HangGuard.TotalMilliseconds, out _);
    }

    private void FramesUntil(Func<bool> done, string what)
    {
        var deadline = DateTime.UtcNow + VmRunThread.HangGuard;
        while (!done())
        {
            Assert.True(DateTime.UtcNow < deadline, what);
            Frame();
        }
    }

    [Fact]
    public void ItGoesOnWhileAPageWaitsAndThroughASleep()
    {
        FramesUntil(() => _waits.IsWaiting, "the page did not wait");
        FramesUntil(() => Count >= 3, "nothing ran while the page waited");
        Assert.True(_waits.IsWaiting);   // and the page still waits for its click

        _waits.SignalInput();
        FramesUntil(() => _waits.Invoke(() => _vm.Globals.ContainsKey(After)), "the click did not end the page");
        long before = Count;
        FramesUntil(() => Count >= before + 3, "nothing ran during the sleep");
        _clock.Advance(2_000);
        FramesUntil(() => _engine.IsCompleted, "the sleep did not end");
        Assert.Equal("exit", _vm.HaltReason);
    }

    [Fact]
    public void WhatItsScriptEndsEndsTheWait()
    {
        FramesUntil(() => _waits.IsWaiting, "the page did not wait");
        _waits.Invoke(() => _vm.SeedGlobal(Leave, 1));
        FramesUntil(() => _engine.IsCompleted, "the script's exit request did not leave the wait");
        Assert.False(_vm.Globals.ContainsKey(After));   // the waiting script did not go on
        Assert.False(_waits.IsWaiting);
    }

    [Fact]
    public void AMenuOrADialogHoldsIt()
    {
        FramesUntil(() => _waits.IsWaiting, "the page did not wait");
        _waits.SetFrontendModalHold(true);
        Frame();   // the wait may have been past its look at the hold
        Frame();
        long held = Count;
        for (int frame = 0; frame < 10; frame++) Frame();
        Assert.Equal(held, Count);
        _waits.SetFrontendModalHold(false);
        FramesUntil(() => Count > held, "nothing ran after the hold");
    }
}
