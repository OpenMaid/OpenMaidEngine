using System.Linq;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// AGE 4.82J's pad mode, op 0x30c (docs/engine-re.md, "Op <c>0x30c</c> (pad mode)"): what op 0x106 reports under it,
/// and the action poll reading the front end's pad as an XInput pad in native's numbering
/// (input_poll_xinput_actions@0x49a670). The front end reports a pad in SDL's game-controller layout (Godot's JoyButton
/// and JoyAxis).
/// </summary>
public class Age482JPadModeTests
{
    private const int Imm = 0, GlobalInt = 3;
    private const int Exit = 0x2, GetJoystickButtonCount = 0x106, SetPadMode = 0x30c;
    private const int Up = 1 << 0, Right = 1 << 1, Down = 1 << 2, Left = 1 << 3;

    // Godot's JoyButton and JoyAxis indexes.
    private const int SdlA = 0, SdlB = 1, SdlBack = 4, SdlStart = 6, SdlLeftShoulder = 9, SdlRightShoulder = 10,
                      SdlDpadUp = 11, SdlDpadDown = 12, SdlDpadLeft = 13, SdlDpadRight = 14;
    private const int AxisLeftX = 0, AxisLeftY = 1, AxisTriggerLeft = 4, AxisTriggerRight = 5;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482");

    private static Operand I(long value) => new(Imm, value);
    private static Operand G(int address) => new(GlobalInt, address);

    private static VirtualMachine Run(int hostCount, params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "SYSTEM4.BIN", ops.ToList(), []);
        var vm = new VirtualMachine(script, Table, new RecordingWaits { JoystickButtonCount = hostCount },
                                    build: EngineBuilds.Age482J);
        vm.Run();
        return vm;
    }

    private static InputBindings XInputBindings(int actionCount = 10)
    {
        var bindings = new InputBindings(EngineBuilds.Age482J.Rules.Input) { PadMode = 3 };
        Assert.True(bindings.SetActionCount(actionCount));
        // Every slot to a button no test presses, as a script's op 0x107 calls would leave them.
        for (int slot = 0; slot < InputBindings.MaximumActions; slot++) bindings.MapJoystickButton(slot, 31);
        return bindings;
    }

    private static int Action(int slot) => 1 << (slot + 4);

    [Fact]
    public void OpThreeZeroCSetsThePadModeAndOpOneZeroSixAnswersFromIt()
    {
        // op 0x106@0x448160: 12 with bit 0 even with no pad, else 0 with bit 1, else the joystick's own count.
        foreach ((long mode, long count) in new[] { (3L, 12L), (1L, 12L), (0x11L, 12L), (2L, 0L), (0L, 6L) })
        {
            VirtualMachine vm = Run(hostCount: 6, (SetPadMode, [I(mode)]),
                                    (GetJoystickButtonCount, [G(0x10)]), (Exit, []));
            Assert.Equal((int)mode, vm.InputBindings.PadMode);
            Assert.Equal(count, vm.Globals.GetValueOrDefault(0x10));
        }
        Assert.Equal(12, Run(hostCount: 0, (SetPadMode, [I(1)]), (GetJoystickButtonCount, [G(0x10)]), (Exit, []))
                         .Globals.GetValueOrDefault(0x10));
    }

    [Fact]
    public void WithoutThePadModeThePadKeepsItsOwnNumbering()
    {
        var bindings = new InputBindings(EngineBuilds.Age482J.Rules.Input);
        bindings.MapJoystickButton(0, SdlLeftShoulder);
        bindings.UpdateJoystickButton(SdlLeftShoulder, true);
        Assert.Equal(Action(0), bindings.PollActionMask() & Action(0));

        // Bit 1 alone: no WinMM joystick and no XInput, so no pad at all.
        bindings.PadMode = InputBindings.PadModeNoWinMM;
        Assert.Equal(0, bindings.PollActionMask());
    }

    [Fact]
    public void XInputNumbersTheButtonsAsNativeDoes()
    {
        // input_reset_bindings@0x499240's table: A, B, X, Y, LB, RB, Back, Start, LS, RS.
        InputBindings bindings = XInputBindings();
        bindings.MapJoystickButton(0, 4);   // LB
        bindings.MapJoystickButton(1, 5);   // RB
        bindings.MapJoystickButton(2, 6);   // Back
        bindings.MapJoystickButton(3, 7);   // Start
        bindings.MapJoystickButton(4, 0);   // A
        bindings.MapJoystickButton(5, 1);   // B
        foreach ((int sdl, int slot) in new[]
                 {
                     (SdlLeftShoulder, 0), (SdlRightShoulder, 1), (SdlBack, 2), (SdlStart, 3), (SdlA, 4), (SdlB, 5),
                 })
        {
            bindings.UpdateJoystickButton(sdl, true);
            Assert.Equal(Action(slot), bindings.PollActionMask());
            bindings.UpdateJoystickButton(sdl, false);
        }

        // In the pad's own numbering slot 0's button 4 would be Back; under XInput it is LB, so Back makes slot 2 only.
        bindings.UpdateJoystickButton(SdlBack, true);
        Assert.Equal(Action(2), bindings.PollActionMask());
    }

    [Fact]
    public void TheTriggersAreButtonsTenAndElevenAboveThirty()
    {
        InputBindings bindings = XInputBindings();
        bindings.MapJoystickButton(0, 10);
        bindings.MapJoystickButton(1, 11);
        bindings.UpdateJoystickAxis(AxisTriggerLeft, 30 / 255.0);
        Assert.Equal(0, bindings.PollActionMask());
        bindings.UpdateJoystickAxis(AxisTriggerLeft, 31 / 255.0);
        Assert.Equal(Action(0), bindings.PollActionMask());
        bindings.UpdateJoystickAxis(AxisTriggerRight, 1.0);
        Assert.Equal(Action(0) | Action(1), bindings.PollActionMask());

        // Op 0x2fa's bit 1 turns them off (0x49a7d4's tests of +0x1a74).
        bindings.JoystickAxesFlags = 2;
        Assert.Equal(0, bindings.PollActionMask());
    }

    [Fact]
    public void TheDpadMakesTheDirectionsElseTheLeftStickPastItsDeadZone()
    {
        InputBindings bindings = XInputBindings();
        foreach ((int sdl, int direction) in new[]
                 {
                     (SdlDpadUp, Up), (SdlDpadRight, Right), (SdlDpadDown, Down), (SdlDpadLeft, Left),
                 })
        {
            bindings.UpdateJoystickButton(sdl, true);
            Assert.Equal(direction, bindings.PollActionMask());
            bindings.UpdateJoystickButton(sdl, false);
        }

        // Godot's stick is -1 to 1 with down positive; XInput's is 16-bit with up positive, past 7,849 either way.
        bindings.UpdateJoystickAxis(AxisLeftX, 7849 / 32767.0);
        Assert.Equal(0, bindings.PollActionMask());
        bindings.UpdateJoystickAxis(AxisLeftX, 7850 / 32767.0);
        Assert.Equal(Right, bindings.PollActionMask());
        bindings.UpdateJoystickAxis(AxisLeftY, -0.5);
        Assert.Equal(Right | Up, bindings.PollActionMask());
        bindings.UpdateJoystickAxis(AxisLeftX, -0.5);
        bindings.UpdateJoystickAxis(AxisLeftY, 0.5);
        Assert.Equal(Left | Down, bindings.PollActionMask());

        // A held d-pad hides the stick; op 0x2fa's bit 0 hides the stick but not the d-pad.
        bindings.UpdateJoystickButton(SdlDpadUp, true);
        Assert.Equal(Up, bindings.PollActionMask());
        bindings.JoystickAxesFlags = 1;
        Assert.Equal(Up, bindings.PollActionMask());
        bindings.UpdateJoystickButton(SdlDpadUp, false);
        Assert.Equal(0, bindings.PollActionMask());
    }
}
