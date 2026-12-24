using Ast.Declarations;

using Type = Ast.Declarations.Type;

namespace Ast;

/// <summary>
/// Значение массива
/// </summary>
public sealed class ArrayValue
{
    private readonly Value[] _elements;

    public ArrayValue(Type elementType, int length)
        : this(elementType, CreateDefaultElements(elementType, length))
    {
    }

    public ArrayValue(Type elementType, Value[] elements)
    {
        if (!elementType.IsScalar())
        {
            throw new ArgumentException($"Тип {elementType} не может быть типом элемента массива", nameof(elementType));
        }

        ElementType = elementType;
        _elements = elements;
    }

    public Type ElementType { get; }

    public int Length => _elements.Length;

    public Value this[int index]
    {
        get => _elements[index];
        set => _elements[index] = value;
    }

    private static Value[] CreateDefaultElements(Type elementType, int length)
    {
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Длина массива не может быть отрицательной");
        }

        Value defaultValue = elementType switch
        {
            Type.Int => new(0),
            Type.Float => new(0f),
            Type.Bool => new(false),
            Type.Char => new('\0'),
            Type.String => new(string.Empty),
            _ => throw new ArgumentException(
                $"Тип {elementType} не может быть типом элемента массива",
                nameof(elementType)),
        };

        Value[] elements = new Value[length];
        for (int i = 0; i < length; i++)
        {
            elements[i] = defaultValue;
        }

        return elements;
    }
}