using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace VirtualMachine;

public class VirtualMachine
{
    private readonly List<Instruction> _instructions;
    private readonly IEnvironment _environment;
    private readonly Stack<int> _values;
    private VariablesTable? _variables;
    private readonly Stack<int> _returnStack;
    private int _instructionPointer;

    public VirtualMachine(IEnumerable<Instruction> instructions, IEnvironment environment)
    {
        _environment = environment;
        _instructions = instructions.ToList();
        _values = new();
        _instructionPointer = 0;
        _variables = new();
        _returnStack = new();
    }

    public void RunProgram()
    {
        try
        {
            while (_instructionPointer < _instructions.Count)
            {
                Instruction instruction = _instructions[_instructionPointer++];
                ExecuteInstruction(instruction);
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
        switch (instruction.Type)
        {
            case InstructionType.Halt:
                _instructionPointer = _instructions.Count;
                break;
            case InstructionType.Pop:
                _values.TryPop(out int _);
                break;
            case InstructionType.Push:
                _values.Push(instruction.Operand.AsInt());
                break;
            case InstructionType.Add:
                ExecuteBinaryOp((left, right) => checked(left + right));
                break;
            case InstructionType.Sub:
                ExecuteBinaryOp((left, right) => checked(left - right));
                break;
            case InstructionType.Mul:
                ExecuteBinaryOp((left, right) => checked(left * right));
                break;
            case InstructionType.Div:
                ExecuteBinaryOp([SuppressMessage(
                        "ReSharper",
                        "RedundantOverflowCheckingContext",
                        Justification = "Поведение в unchecked контексте является implementation-defined")]
                    (left, right) => checked(left / right));
                break;
            case InstructionType.Negate:
                _values.Push(checked(-_values.Pop()));
                break;
            case InstructionType.Abs:
                _values.Push(Math.Abs(_values.Pop()));
                break;
            case InstructionType.Exponent:
                ExecuteBinaryOp((left, right) => checked((int)Math.Pow(left, right)));
                break;
            case InstructionType.DivWithRemainder:
                ExecuteBinaryOp([SuppressMessage(
                        "ReSharper",
                        "RedundantOverflowCheckingContext",
                        Justification = "Поведение в unchecked контексте является implementation-defined")]
                    (left, right) => checked(left % right));
                break;
            case InstructionType.ReadInt:
                string? line = _environment.ReadLine();
                if (line == null)
                {
                    throw new RuntimeException("Поток ввода пуст");
                }

                if (!int.TryParse(
                        line,
                        NumberStyles.None | NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture,
                        out int result))
                {
                    throw new RuntimeException($"Строка {line} не является допустимым целым числом");
                }

                _values.Push(result);
                break;
            case InstructionType.Write:
                _environment.Write(_values.Pop());
                break;
            case InstructionType.Call:
                _returnStack.Push(_instructionPointer);
                _instructionPointer = instruction.Operand.AsInt();
                break;
            case InstructionType.Return:
                _instructionPointer = _returnStack.Pop();
                break;
            case InstructionType.PushTable:
                _variables = new VariablesTable(_variables);
                break;
            case InstructionType.PopTable:
                _variables = _variables?.Parent;
                break;
            case InstructionType.DefineVar:
                _variables!.DefineVariable(instruction.Operand.AsString(), _values.Pop());
                break;
            case InstructionType.LoadVar:
                _values.Push(_variables!.GetValue(instruction.Operand.AsString()));
                break;
            case InstructionType.StoreVar:
                _variables!.AssignVariable(instruction.Operand.AsString(), _values.Pop());
                break;
            case InstructionType.Duplicate:
                _values.Push(_values.Peek());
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