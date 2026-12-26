namespace Ast.Declarations;

/// <summary>
/// Вспомогательные операции над типами
/// </summary>
public static class TypeUtils
{
    /// <summary>
    /// Является ли массивом
    /// </summary>
    public static bool IsArray(this Type type)
    {
        return type is Type.ArrayInt or Type.ArrayFloat or Type.ArrayBool or Type.ArrayString;
    }

    /// <summary>
    /// Является ли скалярным (простым) типом
    /// </summary>
    /// <remarks>Скалярные (простые) типы могут быть элементами массива</remarks>
    public static bool IsScalar(this Type type)
    {
        return type is Type.Int or Type.Float or Type.Bool or Type.String;
    }

    /// <summary>
    /// Получить скалярный (простой) тип на основе типа массива
    /// </summary>
    public static Type GetElementType(this Type type)
    {
        return type switch
        {
            Type.ArrayInt => Type.Int,
            Type.ArrayFloat => Type.Float,
            Type.ArrayBool => Type.Bool,
            Type.ArrayString => Type.String,
            _ => throw new ArgumentException($"Тип {type} не является массивом", nameof(type)),
        };
    }

    /// <summary>
    /// Получить тип массива на основе скалярного (простого) типа
    /// </summary>
    public static Type GetArrayType(this Type type)
    {
        return type switch
        {
            Type.Int => Type.ArrayInt,
            Type.Float => Type.ArrayFloat,
            Type.Bool => Type.ArrayBool,
            Type.String => Type.ArrayString,
            _ => throw new ArgumentException($"Тип {type} не может быть типом элемента массива", nameof(type)),
        };
    }
}