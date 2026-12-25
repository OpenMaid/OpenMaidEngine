using Ome.Engine.Model;
using Ome.Engine.Persistence;

namespace Ome.Engine.Vm;

// The saves of a build that writes its global banks whole (SaveRules.BanksOnly: AGE 0.87D), and the second bank set its
// scripts load the shared save into. 4.24J has the same four opcodes with other saves behind them (0xaa and 0xab
// serialize the scene as a numbered save does, and 0x6d asks set:EnableMemFlip first). No SYS4 game's scripts use them,
// so in those builds they stay unsupported.
public sealed partial class VirtualMachine
{
    // 0x6d (op_0x6d_handler@0x40b8e0): the global banks change places with the second set.
    private StepResult OpExchangeGlobalBanks(Instruction ins, int pc)
    {
        if (_rules.Saves.HoldsScene) return UnsupportedOpcode(ins, pc);
        _memory.ExchangeBanks();
        return StepResult.Next;
    }

    // 0xaa (out result, file) (op_0xaa_handler@0x40d570). Native writes the result once the file is closed.
    private StepResult OpSaveGlobalBanks(Instruction ins, int pc)
    {
        if (_rules.Saves.HoldsScene) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        Write(a[0], _saves.SaveBanks(Read(a[1]), _memory));
        return StepResult.Next;
    }

    // 0xab (out result, file) (op_0xab_handler@0x40d610). The result goes into the banks the load just replaced.
    private StepResult OpLoadGlobalBanks(Instruction ins, int pc)
    {
        if (_rules.Saves.HoldsScene) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        Write(a[0], _saves.LoadBanks(Read(a[1]), _memory));
        return StepResult.Next;
    }

    // 0xac (out result, file, out year, month, day, hour, minute, second, playtime) (op_0xac_handler@0x40d6c0): the
    // header alone. A file that is missing or another game's leaves the other outputs as they were.
    private StepResult OpQueryGlobalBanksSave(Instruction ins, int pc)
    {
        if (_rules.Saves.HoldsScene) return UnsupportedOpcode(ins, pc);
        var a = ins.Args;
        int result = _saves.QueryBanksSave(Read(a[1]), out NativeSaveMetadata? metadata);
        if (metadata != null) WriteSaveTime(ins, metadata);
        Write(a[0], result);
        return StepResult.Next;
    }

    // The seven outputs ops 0xac and 0x1a0 share, from operand 3 on.
    private void WriteSaveTime(Instruction ins, NativeSaveMetadata metadata)
    {
        var a = ins.Args;
        Write(a[2], metadata.Timestamp.Year);
        Write(a[3], metadata.Timestamp.Month);
        Write(a[4], metadata.Timestamp.Day);
        Write(a[5], metadata.Timestamp.Hour);
        Write(a[6], metadata.Timestamp.Minute);
        Write(a[7], metadata.Timestamp.Second);
        Write(a[8], unchecked((int)metadata.AccumulatedPlaySeconds));
    }
}
