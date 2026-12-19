namespace Ast;

public struct AstAttribute<T>
{
    private T _value;
    private bool _isSet;

    public readonly T Get()
    {
        return _isSet ? _value : throw new InvalidOperationException("Значение атрибута не установлено");
    }

    public void Set(T value)
    {
        if (_isSet)
        {
            throw new InvalidOperationException("Значение атрибута не может быть установлено повторно");
        }

        _value = value;
        _isSet = true;
    }
}