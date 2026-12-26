using Ome.Engine.Natives;

namespace Ome.Engine.Vm;

/// <summary>The bank an address names a cell of. <see cref="Global"/> is the integer bank for an integer pointer and
/// the string bank for a string pointer; a float cell has its own two spaces, so that a pointer keeps what it was
/// bound to.</summary>
public enum VmAddressSpace
{
    Global,
    GlobalFloat,
    LocalInteger,
    LocalFloat,
    LocalString,
    /// <summary>An element of a frame's int vector (AGE 4.48I's operand type 0x8009): <see cref="Frame.VectorStride"/>
    /// times the vector's number, plus the element's index.</summary>
    LocalIntegerVector,
}

/// <summary>A cell's address.</summary>
/// <param name="Owner">The frame a local cell belongs to; null for the running frame's own, and for a global cell. A
/// global pointer bound to a script's local names it for every script that reads the pointer (the scripts of
/// めいどいんばに～ hand a script they call an int of their own so).</param>
public readonly record struct VmAddress(VmAddressSpace Space, int Address, Frame? Owner = null) : IPointerTarget
{
    public static VmAddress Global(int address) => new(VmAddressSpace.Global, address);
    public static VmAddress GlobalFloat(int address) => new(VmAddressSpace.GlobalFloat, address);
    public static VmAddress LocalInteger(int address) => new(VmAddressSpace.LocalInteger, address);
    public static VmAddress LocalFloat(int address) => new(VmAddressSpace.LocalFloat, address);
    public static VmAddress LocalString(int address) => new(VmAddressSpace.LocalString, address);
    public static VmAddress LocalIntegerVector(int vector, int index)
        => new(VmAddressSpace.LocalIntegerVector, checked(vector * Frame.VectorStride + index));
    public VmAddress Offset(long offset) => new(Space, checked(Address + (int)offset), Owner);
}

public sealed class Frame
{
    // local-int: an array, as native's, grown to the highest cell written. An index no frame has (negative, or past
    // MaxIntegers), which a script can make with a pointer, keeps its cell in a dictionary.
    private const int MaxIntegers = 1 << 20;
    private int[] _integers = [];
    private Dictionary<int, int>? _farIntegers;
    public Dictionary<int, long> F = new();   // local-float (raw)
    public Dictionary<int, string> S = new(); // local-string
    public Dictionary<int, VmAddress> P = new();  // local-ptr (retains local/global address domain)
    public Dictionary<int, VmAddress> SP = new(); // local-string-ptr (same, for the string banks)
    public Dictionary<int, VmAddress> FP = new(); // local-float-ptr (AGE 4.38D; a float cell of a frame or of the globals)

    /// <summary>A local int, 0 when it was never written.</summary>
    public long Integer(int index)
    {
        int[] integers = _integers;
        if ((uint)index < (uint)integers.Length) return integers[index];
        return _farIntegers != null && _farIntegers.TryGetValue(index, out int value) ? value : 0;
    }

    /// <summary>Write a local int, in its one form (<see cref="ScriptMemory.IntegerCell"/>).</summary>
    public void SetInteger(int index, long value)
    {
        if ((uint)index >= (uint)_integers.Length)
        {
            if ((uint)index >= MaxIntegers)
            {
                (_farIntegers ??= new())[index] = unchecked((int)value);
                return;
            }
            Array.Resize(ref _integers, Math.Max(16, (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)index + 1)));
        }
        _integers[index] = unchecked((int)value);
    }

    // AGE 4.48I's local int vectors (operand type 0x8009). Native's local cell holds an encoded pointer to a heap
    // std::vector<int>, which vm_operand_resolve_address@0x429d50 makes empty on the cell's first use as a vector; the
    // port keeps the vectors beside the cells, numbered in the order they are made, and they end with the frame.
    private readonly Dictionary<int, int> _vectorOfCell = new();
    private readonly List<List<long>> _vectors = new();

    /// <summary>The elements one vector's addresses can reach: an element address is the vector's number times this,
    /// plus the index.</summary>
    public const int VectorStride = 1 << 20;

    /// <summary>The int vector local cell <paramref name="cell"/> names, made empty on its first use, and its number.
    /// </summary>
    public List<long> IntegerVector(int cell, out int vector)
    {
        if (!_vectorOfCell.TryGetValue(cell, out vector))
        {
            vector = _vectors.Count;
            _vectorOfCell[cell] = vector;
            _vectors.Add([]);
        }
        return _vectors[vector];
    }

    /// <summary>An element through its address. Native's pointer past the vector's end reads the heap; the port reads
    /// 0.</summary>
    public long VectorElement(int address)
    {
        (int vector, int index) = Math.DivRem(address, VectorStride);
        List<long> elements = _vectors[vector];
        return index < elements.Count ? elements[index] : 0;
    }

    /// <summary>Write an element through its address. Native's pointer past the vector's end writes the heap; the port
    /// grows the vector to it.</summary>
    public void SetVectorElement(int address, long value)
    {
        (int vector, int index) = Math.DivRem(address, VectorStride);
        List<long> elements = _vectors[vector];
        while (elements.Count <= index) elements.Add(0);
        elements[index] = ScriptMemory.IntegerCell(value);
    }
}
