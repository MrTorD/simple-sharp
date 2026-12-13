namespace VirtualMachine;

public class InstructionOperand
{
    private object? _value;

    public InstructionOperand()
    {
        _value = null;
    }

    public InstructionOperand(int value)
    {
        _value = value;
    }

    public InstructionOperand(string value)
    {
        _value = value;
    }

    public int AsInt() => _value as int? ?? throw new RuntimeException("Инструкция не содержит необходимого операнда");

    public string AsString() =>
        _value as string ?? throw new RuntimeException("Инструкция не содержит необходимого операнда");
}