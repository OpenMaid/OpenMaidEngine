using Ome.Engine.Sys4;
using Ome.Script.Ir;
using Ome.Script.Syntax;

namespace Ome.Script.Compile;

/// <summary>The canonical layout rules shared by the compiler and the decompiler (spec §7.3, §7.5).</summary>
public static class OmsCanonical
{
    /// <summary>The script magic implied by an engine ABI id: "SYS4422" → "SYS4422 ".</summary>
    public static byte[] MagicFor(string abiId) => TextFor(abiId).MagicBytes(abiId);

    /// <summary>How a script of an engine ABI holds text: as its generation's files do.</summary>
    public static FileText TextFor(string abiId) => SysGeneration.OfScript(abiId)?.Text ?? FileText.Cp932;

    /// <summary>Header F0..F5: per local bank, the slots up to the highest one used, and <paramref name="header"/>'s spare
    /// ones (1, and 2 for <c>SYS3087</c>), which an unused bank has too. Declared local
    /// arrays count to their last element (<paramref name="declared"/>: bank operand type → highest declared slot),
    /// because their upper elements are reached only by computed index.</summary>
    public static int[] LocalCounts(IEnumerable<IrInstruction> code, ScriptHeaderForm header,
                                    IReadOnlyDictionary<int, long>? declared = null)
    {
        var highest = new long[StorageBanks.LocalBankTypes.Length];
        Array.Fill(highest, -1);
        if (declared != null)
            for (int bank = 0; bank < highest.Length; bank++)
                highest[bank] = Math.Max(highest[bank], declared.GetValueOrDefault(StorageBanks.LocalBankTypes[bank], -1));
        foreach (IrInstruction instruction in code)
            foreach (IrOperand operand in instruction.Operands)
            {
                if (operand.Kind != IrOperandKind.Literal) continue;
                int bank = Array.IndexOf(StorageBanks.LocalBankTypes, operand.Type);
                if (bank >= 0) highest[bank] = Math.Max(highest[bank], operand.Value);
            }
        return highest.Select((h, bank) => h < int.MaxValue - header.SpareLocals ? (int)h + 1 + header.SpareLocals
            : throw new InvalidDataException(
                $"local slot {h} of operand type 0x{StorageBanks.LocalBankTypes[bank]:x} is too large for a script header")).ToArray();
    }
}
