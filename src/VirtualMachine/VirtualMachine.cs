using System.Diagnostics.CodeAnalysis;

namespace VirtualMachine;

public class VirtualMachine
{
    private readonly List<Instruction> _instructions;
    private readonly IEnvironment _environment;
    private readonly Stack<int> _values;
    private int _instructionPointer;

    public VirtualMachine(IEnumerable<Instruction> instructions, IEnvironment environment)
    {
        _environment = environment;
        _instructions = instructions.ToList();
        _values = new Stack<int>();
        _instructionPointer = 0;
    }

    public void RunProgram()
    {
        try
        {
            while (_instructionPointer < _instructions.Count)
            {
                Instruction instruction = _instructions[_instructionPointer];
                ExecuteInstruction(instruction);
                _instructionPointer++;
            }
        }
        catch (DivideByZeroException e)
        {
            throw new RuntimeException("Деление на 0", e);
        }
        catch (OverflowException e)
        {
            throw new RuntimeException("Переполнение целого числа", e);
        }
        catch (InvalidOperationException e)
        {
            throw new RuntimeException("Попытка снять значение с пустого стека", e);
        }
    }

    private void ExecuteInstruction(Instruction instruction)
    {
        switch (instruction.OperationType)
        {
            case OperationType.Push:
                _values.Push(
                    instruction.Operand ??
                    throw new RuntimeException(
                        $"Инструкция {instruction.OperationType} по указателю {_instructionPointer} не содержит необходимого операнда"));
                break;
            case OperationType.Add:
                ExecuteBinaryOp((left, right) => checked(left + right));
                break;
            case OperationType.Sub:
                ExecuteBinaryOp((left, right) => checked(left - right));
                break;
            case OperationType.Mul:
                ExecuteBinaryOp((left, right) => checked(left * right));
                break;
            case OperationType.Div:
                ExecuteBinaryOp([SuppressMessage(
                        "ReSharper",
                        "RedundantOverflowCheckingContext",
                        Justification = "Поведение в unchecked контексте является implementation-defined")]
                    (left, right) => checked(left / right));
                break;
            case OperationType.Negate:
                _values.Push(checked(-_values.Pop()));
                break;
            case OperationType.Exponent:
                ExecuteBinaryOp((left, right) => checked((int)Math.Pow(left, right)));
                break;
            case OperationType.DivWithRemainder:
                ExecuteBinaryOp([SuppressMessage(
                        "ReSharper",
                        "RedundantOverflowCheckingContext",
                        Justification = "Поведение в unchecked контексте является implementation-defined")]
                    (left, right) => checked(left % right));
                break;
            case OperationType.Write:
                _environment.Write(_values.Pop());
                break;
        }
    }

    private void ExecuteBinaryOp(Func<int, int, int> op)
    {
        int right = _values.Pop();
        int left = _values.Pop();
        _values.Push(op.Invoke(left, right));
    }
}