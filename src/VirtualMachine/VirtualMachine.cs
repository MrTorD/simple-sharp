using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using Ast;

using Type = Ast.Declarations.Type;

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
                    ExecuteBinaryOp((int left, int right) => checked(left + right));
                }
                else if (_values.Peek().IsString())
                {
                    ExecuteBinaryOp((string left, string right) => left + right);
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left + right);
                }

                break;
            case InstructionType.Sub:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((int left, int right) => checked(left - right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left - right);
                }

                break;
            case InstructionType.Mul:
                if (_values.Peek().IsInt())
                {
                    ExecuteBinaryOp((int left, int right) => checked(left * right));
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
                        (int left, int right) => checked(left / right));
                }
                else
                {
                    ExecuteBinaryOp((float left, float right) => left / right);
                }

                break;
            case InstructionType.Negate:
                if (_values.Peek().IsInt())
                {
                    ExecuteUnaryOp(value => checked(-value));
                }
                else
                {
                    ExecuteUnaryOp((float value) => -value);
                }

                break;
            case InstructionType.Abs:
                ExecuteUnaryOp(Math.Abs);
                break;
            case InstructionType.Exponent:
                ExecuteBinaryOp((int left, int right) => checked((int)Math.Pow(left, right)));
                break;
            case InstructionType.DivWithRemainder:
                ExecuteBinaryOp([SuppressMessage(
                        "ReSharper",
                        "RedundantOverflowCheckingContext",
                        Justification = "Поведение в unchecked контексте является implementation-defined")]
                    (int left, int right) => checked(left % right));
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
                        out float result) || !float.IsFinite(result))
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
                else if (_values.Peek().IsFloat())
                {
                    _environment.Write(_values.Pop().AsFloat());
                }
                else if (_values.Peek().IsString())
                {
                    _environment.Write(_values.Pop().AsString());
                }
                else if (_values.Peek().IsChar())
                {
                    _environment.Write(_values.Pop().AsChar().ToString());
                }
                else
                {
                    _environment.Write(_values.Pop().AsBool() ? "true" : "false");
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
                for (int i = 0; i < instruction.Operand.AsInt(); i++)
                {
                    _variables = _variables?.Parent;
                }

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
                else if (_values.Peek().IsChar())
                {
                    ExecuteBinaryOp((char left, char right) => left == right);
                }
                else if (_values.Peek().IsString())
                {
                    ExecuteBinaryOp((string left, string right) => left == right);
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
                else if (_values.Peek().IsChar())
                {
                    ExecuteBinaryOp((char left, char right) => left < right);
                }
                else if (_values.Peek().IsString())
                {
                    ExecuteBinaryOp((left, right) => string.CompareOrdinal(left, right) < 0);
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
                else if (_values.Peek().IsChar())
                {
                    ExecuteBinaryOp((char left, char right) => left > right);
                }
                else if (_values.Peek().IsString())
                {
                    ExecuteBinaryOp((left, right) => string.CompareOrdinal(left, right) > 0);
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

            case InstructionType.CreateFilledArray:
            {
                int count = instruction.Operand.AsInt();
                Value[] elements = new Value[count];
                for (int i = count - 1; i >= 0; i--)
                {
                    elements[i] = _values.Pop();
                }

                if (count == 0)
                {
                    throw new RuntimeException("Пустой литерал массива не позволяет определить тип элементов");
                }

                Type elementType = elements[0].ValueType;
                _values.Push(new(new ArrayValue(elementType, elements)));
                break;
            }

            case InstructionType.CreateEmptyArray:
            {
                int length = _values.Pop().AsInt();
                Type elementType = (Type)instruction.Operand.AsInt();
                if (length < 0)
                {
                    throw new RuntimeException("Длина массива не может быть отрицательной");
                }

                _values.Push(new(new ArrayValue(elementType, length)));
                break;
            }

            case InstructionType.LoadElement:
            {
                int index = _values.Pop().AsInt();
                Value target = _values.Pop();
                if (target.IsString())
                {
                    string str = target.AsString();
                    CheckIndex(index, str.Length, "строки");
                    _values.Push(new(str[index]));
                }
                else if (target.IsArray())
                {
                    ArrayValue array = target.AsArray();
                    CheckIndex(index, array.Length, "массива");
                    _values.Push(array[index]);
                }
                else
                {
                    throw new RuntimeException("Доступ по индексу возможен только для массива или строки");
                }

                break;
            }

            case InstructionType.StoreElement:
            {
                int index = _values.Pop().AsInt();
                Value target = _values.Pop();
                Value value = _values.Pop();
                if (!target.IsArray())
                {
                    throw new RuntimeException("Запись по индексу возможна только для массива");
                }

                ArrayValue array = target.AsArray();
                CheckIndex(index, array.Length, "массива");
                array[index] = value;
                break;
            }

            case InstructionType.Length:
            {
                Value target = _values.Pop();
                if (target.IsString())
                {
                    _values.Push(new(target.AsString().Length));
                }
                else if (target.IsArray())
                {
                    _values.Push(new(target.AsArray().Length));
                }
                else
                {
                    throw new RuntimeException("Свойство Length доступно только для массива или строки");
                }

                break;
            }

            case InstructionType.ReadString:
            {
                string line = ReadString();
                _values.Push(new(line));
                break;
            }

            case InstructionType.StringToInt:
            {
                string line = _values.Pop().AsString();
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

            case InstructionType.StringToFloat:
            {
                string line = _values.Pop().AsString();
                if (!float.TryParse(
                        line,
                        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowExponent,
                        CultureInfo.InvariantCulture,
                        out float result) || !float.IsFinite(result))
                {
                    throw new RuntimeException($"Строка {line} не является допустимым числом с плавающей точкой");
                }

                _values.Push(new(result));
                break;
            }

            case InstructionType.IntToString:
                _values.Push(new(_values.Pop().AsInt().ToString(CultureInfo.InvariantCulture)));
                break;

            case InstructionType.FloatToString:
                _values.Push(new(_values.Pop().AsFloat().ToString("R", CultureInfo.InvariantCulture)));
                break;

            case InstructionType.CharToString:
                _values.Push(new(_values.Pop().AsChar().ToString()));
                break;

            case InstructionType.StringToChar:
            {
                string value = _values.Pop().AsString();
                if (value.Length != 1)
                {
                    throw new RuntimeException($"Строка {value} содержит более одного символа");
                }

                _values.Push(new(value[0]));
                break;
            }

            case InstructionType.Substring:
            {
                int length = _values.Pop().AsInt();
                int start = _values.Pop().AsInt();
                string value = _values.Pop().AsString();
                if (start < 0 || length < 0 || start > value.Length - length)
                {
                    throw new RuntimeException("Недопустимые границы подстроки");
                }

                _values.Push(new(value.Substring(start, length)));
                break;
            }

            case InstructionType.StringToCharArray:
            {
                string value = _values.Pop().AsString();
                Value[] elements = new Value[value.Length];
                for (int i = 0; i < value.Length; i++)
                {
                    elements[i] = new(value[i]);
                }

                _values.Push(new(new ArrayValue(Type.Char, elements)));
                break;
            }

            case InstructionType.CharArrayToString:
            {
                ArrayValue array = _values.Pop().AsArray();
                if (array.ElementType != Type.Char)
                {
                    throw new RuntimeException("Ожидался массив символов");
                }

                char[] chars = new char[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    chars[i] = array[i].AsChar();
                }

                _values.Push(new(new string(chars)));
                break;
            }
        }
    }

    private string ReadString()
    {
        return _environment.ReadLine() ?? throw new RuntimeException("Поток ввода пуст");
    }

    private static void CheckIndex(int index, int length, string targetName)
    {
        if (index < 0 || index >= length)
        {
            throw new RuntimeException($"Индекс {index} выходит за границы {targetName} длины {length}");
        }
    }

    private void ExecuteBinaryOp(Func<string, string, string> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        _values.Push(new(op.Invoke(left.AsString(), right.AsString())));
    }

    private void ExecuteBinaryOp(Func<string, string, bool> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        _values.Push(new(op.Invoke(left.AsString(), right.AsString())));
    }

    private void ExecuteBinaryOp(Func<char, char, bool> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        _values.Push(new(op.Invoke(left.AsChar(), right.AsChar())));
    }

    private void ExecuteBinaryOp(Func<float, float, float> op)
    {
        Value right = _values.Pop();
        Value left = _values.Pop();
        Value result = new(op.Invoke(left.AsFloat(), right.AsFloat()));
        if (!float.IsFinite(result.AsFloat()))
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