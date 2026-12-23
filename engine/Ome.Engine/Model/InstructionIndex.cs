using System.Collections;
using System.Diagnostics.CodeAnalysis;
namespace Ome.Engine.Model;

/// <summary>
/// The instruction at each code offset of a script: what a jump's target, a call's return and a table's entry name. An
/// array over the code's dwords, since every jump the interpreter takes looks one up; an offset inside an instruction,
/// past the code or negative names none.
/// </summary>
public sealed class InstructionIndex : IReadOnlyDictionary<int, int>
{
    // The instruction's index plus one, so a dword that starts no instruction reads 0.
    private readonly int[] _byOffset;

    /// <param name="codeEnd">The end of the code, past every instruction's offset.</param>
    public InstructionIndex(IReadOnlyList<Instruction> instructions, int codeEnd)
    {
        _byOffset = new int[codeEnd];
        for (int i = 0; i < instructions.Count; i++) _byOffset[instructions[i].Offset] = i + 1;
        Count = instructions.Count;
    }

    private InstructionIndex(Dictionary<int, int> indexByOffset)
    {
        _byOffset = new int[indexByOffset.Count == 0 ? 0 : indexByOffset.Keys.Max() + 1];
        foreach ((int offset, int index) in indexByOffset) _byOffset[offset] = index + 1;
        Count = indexByOffset.Count;
    }

    /// <summary>The index of a script a test or a tool puts together by hand.</summary>
    public static implicit operator InstructionIndex(Dictionary<int, int> indexByOffset) => new(indexByOffset);

    public int Count { get; }

    public bool TryGetValue(int offset, out int index)
    {
        int[] byOffset = _byOffset;
        index = (uint)offset < (uint)byOffset.Length ? byOffset[offset] - 1 : -1;
        if (index >= 0) return true;
        index = 0;
        return false;
    }

    /// <summary>The instruction at <paramref name="offset"/>, or <paramref name="fallback"/> when none starts there.
    /// </summary>
    public int GetValueOrDefault(int offset, int fallback) => TryGetValue(offset, out int index) ? index : fallback;

    public bool ContainsKey(int offset) => TryGetValue(offset, out _);

    public int this[int offset] => TryGetValue(offset, out int index)
        ? index
        : throw new KeyNotFoundException($"no instruction starts at code offset 0x{offset:x}");

    public IEnumerable<int> Keys => this.Select(pair => pair.Key);
    public IEnumerable<int> Values => this.Select(pair => pair.Value);

    /// <summary>The offsets with their instructions, in the code's order.</summary>
    public IEnumerator<KeyValuePair<int, int>> GetEnumerator()
    {
        for (int offset = 0; offset < _byOffset.Length; offset++)
            if (_byOffset[offset] != 0) yield return new(offset, _byOffset[offset] - 1);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
