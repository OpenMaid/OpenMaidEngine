namespace Ome.Engine.Model;
public sealed record Instruction(int Offset, int Opcode, OperandList Args);
