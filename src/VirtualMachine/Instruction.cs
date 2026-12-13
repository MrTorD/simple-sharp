namespace VirtualMachine;

public record struct Instruction
{
    public Instruction(InstructionType type)
    {
        Type = type;
    }

    public Instruction(InstructionType type, int operand)
    {
        Type = type;
        Operand = new(operand);
    }

    public Instruction(InstructionType type, string operand)
    {
        Type = type;
        Operand = new(operand);
    }

    public InstructionType Type { get; }

    public InstructionOperand Operand { get; } = new();
}