using System;
using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Model;
using Xunit;

/// <summary>What the interpreter reads of a script a step: the instruction at a code offset (InstructionIndex), the
/// instructions as an array (Script.Code) and an instruction's operands (OperandList).</summary>
public class InstructionIndexTests
{
    private static readonly Instruction[] Code =
    [
        new(0, 0x55, new[] { new Operand(3, 1), new Operand(0, 2) }),
        new(5, 0x8c, new[] { new Operand(0, 0) }),
        new(8, 0x2, Array.Empty<Operand>()),
    ];

    [Fact]
    public void AnOffsetNamesTheInstructionThatStartsThere()
    {
        var index = new InstructionIndex(Code, codeEnd: 9);

        Assert.Equal([new(0, 0), new(5, 1), new(8, 2)], index);
        Assert.Equal(3, index.Count);
        Assert.Equal([0, 5, 8], index.Keys);
        Assert.Equal([0, 1, 2], index.Values);
        Assert.Equal(1, index[5]);
        Assert.True(index.TryGetValue(0, out int first));
        Assert.Equal(0, first);
    }

    [Theory]
    [InlineData(1)]      // inside an instruction
    [InlineData(9)]      // the end of the code
    [InlineData(1000)]
    [InlineData(-1)]     // a conditional jump's 0xffffffff, which goes on to the next instruction
    [InlineData(int.MinValue)]
    public void AnOffsetWithNoInstructionNamesNone(int offset)
    {
        InstructionIndex[] indexes = [new(Code, codeEnd: 9), new Dictionary<int, int> { [0] = 0, [5] = 1, [8] = 2 }];
        foreach (InstructionIndex index in indexes)
        {
            Assert.False(index.TryGetValue(offset, out int at));
            Assert.Equal(0, at);
            Assert.False(index.ContainsKey(offset));
            Assert.Equal(77, index.GetValueOrDefault(offset, 77));
            Assert.Throws<KeyNotFoundException>(() => index[offset]);
        }
    }

    [Fact]
    public void AnEmptyScriptHasNoInstruction()
    {
        InstructionIndex index = new Dictionary<int, int>();
        Assert.False(index.TryGetValue(0, out _));
        Assert.Empty(index);
        Assert.Empty(new InstructionIndex([], codeEnd: 0));
    }

    [Fact]
    public void AnInstructionsOperandsReadAsAList()
    {
        OperandList operands = Code[0].Args;
        Assert.Equal(2, operands.Count);
        Assert.Equal(new Operand(0, 2), operands[1]);
        Assert.Equal([new Operand(3, 1), new Operand(0, 2)], operands);
        Assert.Throws<IndexOutOfRangeException>(() => operands[2]);

        OperandList none = default;
        Assert.True(none.Count == 0);
        Assert.Empty(none);
        Assert.Throws<IndexOutOfRangeException>(() => none[0]);

        Assert.Equal(Code[0], Code[0] with { });   // the same operands
        Assert.NotEqual(Code[0], new Instruction(0, 0x55, operands.ToArray()));
    }
}
