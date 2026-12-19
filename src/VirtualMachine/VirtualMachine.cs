using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using Ast;

namespace VirtualMachine;

public class VirtualMachine
{
    private readonly List<Instruction> _instructions;
    private readonly IEnvironment _environment;
    private readonly Stack<Value> _values;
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
            case InstructionType.TryPop:
                _values.TryPop(out Value _);
                break;
            case InstructionType.Push:
                _values.Push(instruction.Operand);
                break;
            case InstructionType.Add:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((left, right) => checked(left + right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left + right);
                }

                break;
            case InstructionType.Sub:

                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((left, right) => checked(left - right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left - right);
                }

                break;
            case InstructionType.Mul:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((left, right) => checked(left * right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left * right);
                }

                break;
            case InstructionType.Div:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp([SuppressMessage(
                            "ReSharper",
                            "RedundantOverflowCheckingContext",
                            Justification = "Поведение в unchecked контексте является implementation-defined")]
                        (
                            left,
                            right) => checked(left / right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left / right);
                }

                break;
            case InstructionType.Negate:
                if (_values.Peek().IsInt())
                {
                    _values.Push(new(checked(-_values.Pop().AsInt())));
                }

                break;
            case InstructionType.Abs:
                if (_values.Peek().IsInt())
                {
                    ExecuteUnaryOp(Math.Abs);
                }
                else
                {
                    ExecuteUnaryOp((float value) => Math.Abs(value));
                }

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
            {
                string line = ReadString();
                if (!int.TryParse(
                        line,
                        NumberStyles.None | NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture,
                        out int result))
                {
                    throw new RuntimeException($"Строка {line} не является допустимым целым числом");
                }

                _values.Push(new(result));
                break;
            }

            case InstructionType.ReadFloat:
            {
                string line = ReadString();
                if (!float.TryParse(
                        line,
                        NumberStyles.None | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture,
                        out float result))
                {
                    throw new RuntimeException($"Строка {line} не является допустимым числом с плавающей точкой");
                }

                _values.Push(new(result));
                break;
            }

            case InstructionType.Write:
                if (_values.Peek().IsInt())
                {
                    _environment.Write(_values.Pop().AsInt());
                }
                else
                {
                    _environment.Write(_values.Pop().AsFloat());
                }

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
            case InstructionType.Equal:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((int left, int right) => left == right);
                }
                else
                {
                    // ReSharper disable once CompareOfFloatsByEqualityOperator
                    ExecuteBinaryOp((float left, float right) => left == right);
                }

                break;
            case InstructionType.Jump:
                _instructionPointer = instruction.Operand.AsInt();
                break;
            case InstructionType.JumpIfFalse:
                if (!_values.Pop().AsBool())
                {
                    _instructionPointer = instruction.Operand.AsInt();
                }

                break;
            case InstructionType.Not:
                ExecuteUnaryOp(operand => !operand);
                break;
            case InstructionType.LessThan:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((int left, int right) => left < right);
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left < right);
                }

                break;
            case InstructionType.GreaterThan:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((int left, int right) => left > right);
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left > right);
                }

                break;
            case InstructionType.ToInt:
            {
                int value = checked((int)_values.Pop().AsFloat());
                _values.Push(new(value));
                break;
            }

            case InstructionType.ToFloat:
            {
                float value = _values.Pop().AsInt();
                _values.Push(new(value));
                break;
            }
        }
    }

    private string ReadString()
    {
        return _environment.ReadLine() ?? throw new RuntimeException("Поток ввода пуст");
    }

    private void ExecuteBinaryOp(Func<float, float, float> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        Value result = new(op.Invoke(left.AsFloat(), right.AsFloat()));
        if (float.IsInfinity(result.AsFloat()) || float.IsNaN(result.AsFloat()))
        {
            throw new RuntimeException("Невалидная операция с числом с плавающей точкой");
        }

        _values.Push(result);
    }

    private void ExecuteBinaryOp(Func<int, int, int> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        Value result = new(op.Invoke(left.AsInt(), right.AsInt()));
        _values.Push(result);
    }

    private void ExecuteBinaryOp(Func<int, int, bool> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        Value result = new(op.Invoke(left.AsInt(), right.AsInt()));
        _values.Push(result);
    }

    private void ExecuteBinaryOp(Func<float, float, bool> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        Value result = new(op.Invoke(left.AsFloat(), right.AsFloat()));
        _values.Push(result);
    }

    private void ExecuteUnaryOp(Func<int, int> op)
    {
        Value operand = _values.Pop();
        Value result = new(op.Invoke(operand.AsInt()));
        _values.Push(result);
    }

    private void ExecuteUnaryOp(Func<float, float> op)
    {
        Value operand = _values.Pop();
        Value result = new(op.Invoke(operand.AsFloat()));
        _values.Push(result);
    }

    private void ExecuteUnaryOp(Func<bool, bool> op)
    {
        Value operand = _values.Pop();
        Value result = new(op.Invoke(operand.AsBool()));
        _values.Push(result);
    }
}