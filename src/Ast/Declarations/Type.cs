namespace Ast.Declarations;

public enum Type
{
    /// <summary>
    /// Отсутствие значения
    /// </summary>
    Void,

    /// <summary>
    /// Целое число
    /// </summary>
    Int,

    /// <summary>
    /// Число с плавающей точкой
    /// </summary>
    Float,

    /// <summary>
    /// Значение логического типа
    /// </summary>
    Bool,

    /// <summary>
    /// Неизменяемая строка
    /// </summary>
    String,

    /// <summary>
    /// Массив целых чисел
    /// </summary>
    ArrayInt,

    /// <summary>
    /// Массив чисел с плавающей точкой
    /// </summary>
    ArrayFloat,

    /// <summary>
    /// Массив логических значений
    /// </summary>
    ArrayBool,

    /// <summary>
    /// Массив строк
    /// </summary>
    ArrayString,
}