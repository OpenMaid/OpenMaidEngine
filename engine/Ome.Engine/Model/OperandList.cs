using System.Collections;
namespace Ome.Engine.Model;

/// <summary>An instruction's operands. A value around the array the loader decodes, so that an opcode handler's
/// <c>args[i]</c> is an array read and not a call through an interface, once or more for every operand the interpreter
/// reads.</summary>
public readonly struct OperandList(Operand[] operands) : IReadOnlyList<Operand>, IEquatable<OperandList>
{
    private readonly Operand[]? _operands = operands;

    public int Count => _operands?.Length ?? 0;

    public Operand this[int index] => (_operands ?? [])[index];

    public static implicit operator OperandList(Operand[] operands) => new(operands);

    /// <summary>Two lists are equal when they are the same operands of the same instruction, as the arrays they stand
    /// for are.</summary>
    public bool Equals(OperandList other) => ReferenceEquals(_operands, other._operands);
    public override bool Equals(object? obj) => obj is OperandList other && Equals(other);
    public override int GetHashCode() => _operands?.GetHashCode() ?? 0;

    IEnumerator<Operand> IEnumerable<Operand>.GetEnumerator() => ((IEnumerable<Operand>)(_operands ?? [])).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => (_operands ?? []).GetEnumerator();
}
