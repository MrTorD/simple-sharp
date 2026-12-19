namespace Ast;

public record struct Value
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

    public Value(string value)
    {
        _value = value;
    }

    public bool IsInt()
    {
        return _value is int;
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

    public string AsString() => (_value as string)!;
}