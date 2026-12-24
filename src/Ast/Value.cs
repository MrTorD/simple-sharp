using Ast.Declarations;

using Type = Ast.Declarations.Type;

namespace Ast;

public readonly record struct Value
{
    private readonly object? _value;

    public Value(int value)
    {
        _value = value;
    }

    public Value(float value)
    {
        _value = value;
    }

    public Value(bool value)
    {
        _value = value;
    }

    public Value(char value)
    {
        _value = value;
    }

    public Value(string value)
    {
        _value = value;
    }

    public Value(ArrayValue value)
    {
        _value = value;
    }

    public Type ValueType =>
        _value switch
        {
            int => Type.Int,
            float => Type.Float,
            bool => Type.Bool,
            char => Type.Char,
            string => Type.String,
            ArrayValue array => array.ElementType.GetArrayType(),
            _ => throw new InvalidOperationException("Значение не содержит поддерживаемого типа"),
        };

    public bool IsInt()
    {
        return _value is int;
    }

    public bool IsFloat()
    {
        return _value is float;
    }

    public bool IsChar()
    {
        return _value is char;
    }

    public bool IsString()
    {
        return _value is string;
    }

    public bool IsArray()
    {
        return _value is ArrayValue;
    }

    public int AsInt()
    {
        return (_value as int?)!.Value;
    }

    public float AsFloat()
    {
        return (_value as float?)!.Value;
    }

    public bool AsBool() => (_value as bool?)!.Value;

    public char AsChar() => (_value as char?)!.Value;

    public string AsString() => (_value as string)!;

    public ArrayValue AsArray() => (_value as ArrayValue)!;
}