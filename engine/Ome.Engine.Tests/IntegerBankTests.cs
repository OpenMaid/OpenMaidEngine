using System;
using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Natives;
using Ome.Engine.Vm;
using Xunit;

/// <summary>The integer bank's pages (IntegerBank) and a frame's local ints: what a dictionary of the cells answers,
/// for the same writes.</summary>
public class IntegerBankTests
{
    // Cells at a page's ends, at the paged range's end, past it, and where a negative index reaches.
    private static readonly int[] Edges =
        [0, 1, 63, 64, 1023, 1024, 0x62428, 3_469_569, IntegerBank.PagedCells - 1, IntegerBank.PagedCells,
         int.MaxValue, -1, int.MinValue];

    [Fact]
    public void ACellNeverWrittenReadsZeroAndIsNotInTheBank()
    {
        var bank = new IntegerBank();
        foreach (int address in Edges)
        {
            Assert.Equal(0, bank.Get(address));
            Assert.False(bank.ContainsKey(address));
            Assert.False(bank.TryGetValue(address, out long value));
            Assert.Equal(0, value);
            Assert.Throws<KeyNotFoundException>(() => bank[address]);
        }
        Assert.Empty(bank);

        bank.Set(1024, 5);   // a neighbour on the page is still unwritten
        Assert.False(bank.ContainsKey(1025));
        Assert.Equal([new KeyValuePair<int, long>(1024, 5)], bank);
    }

    [Fact]
    public void ACellWrittenZeroIsInTheBank()
    {
        var bank = new IntegerBank();
        foreach (int address in Edges) bank.Set(address, 0);

        Assert.Equal(Edges.Length, bank.Count);
        Assert.All(Edges, address => Assert.True(bank.TryGetValue(address, out long value) && value == 0));
        Assert.All(Edges, address => Assert.Equal(0, bank[address]));
    }

    [Fact]
    public void TheBankAnswersAsADictionaryOfItsCells()
    {
        var random = new Random(13);
        var bank = new IntegerBank();
        var expected = new Dictionary<int, long>();
        for (int i = 0; i < 20_000; i++)
        {
            int address = random.Next(4) == 0 ? Edges[random.Next(Edges.Length)] : random.Next(6_000);
            if (random.Next(5) == 0) Assert.Equal(expected.Remove(address), bank.Remove(address));
            else
            {
                int value = random.Next(3) == 0 ? 0 : random.Next(int.MinValue, int.MaxValue);
                bank.Set(address, value);
                expected[address] = value;
            }
        }

        Assert.Equal(expected.Count, bank.Count);
        // By address, the cells outside the pages last.
        Assert.Equal(expected.OrderBy(pair => (uint)pair.Key < IntegerBank.PagedCells ? 0 : 1).ThenBy(pair => pair.Key),
                     bank);
        Assert.Equal(bank.Select(pair => pair.Key), bank.Keys);
        Assert.Equal(bank.Select(pair => pair.Value), bank.Values);

        bank.Clear();
        Assert.Empty(bank);
        Assert.True(bank.Count == 0);
        Assert.All(expected.Keys, address => Assert.False(bank.ContainsKey(address)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1024)]
    [InlineData(1500)]
    [InlineData(5000)]
    public void ASavesSectionIsTheBanksFirstCells(int count)
    {
        var bank = new IntegerBank();
        foreach (int address in new[] { 0, 1023, 1024, 1499, 1500, 4095, 9000, -1 }) bank.Set(address, address + 7);

        int[] section = bank.Prefix(count);

        Assert.Equal(count, section.Length);
        for (int address = 0; address < count; address++) Assert.Equal(bank.Get(address), section[address]);
    }

    [Fact]
    public void AFramesLocalIntsReadWhatWasWrittenAndZeroElsewhere()
    {
        var frame = new Frame();
        Assert.Equal(0, frame.Integer(0));
        Assert.Equal(0, frame.Integer(-1));

        int[] indices = [0, 15, 16, 700, (1 << 20) - 1, 1 << 20, int.MaxValue, -1];
        foreach (int index in indices) frame.SetInteger(index, 0x1_8000_0000L + index);   // the cell keeps the low 32 bits

        Assert.All(indices, index => Assert.Equal(unchecked((int)(0x80000000 + index)), frame.Integer(index)));
        Assert.Equal(0, frame.Integer(17));
        Assert.Equal(0, frame.Integer(-2));
    }
}
