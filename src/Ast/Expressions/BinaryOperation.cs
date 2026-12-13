namespace Ast.Expressions;

public enum BinaryOperation
{
    /// <summary>
    /// Сложение
    /// </summary>
    Add,

    /// <summary>
    /// Вычитание
    /// </summary>
    Sub,

    /// <summary>
    /// Умножение
    /// </summary>
    Multiply,

    /// <summary>
    /// Деление
    /// </summary>
    Divide,

    /// <summary>
    /// Деление с остатком
    /// </summary>
    DivWithRemainder,

    /// <summary>
    /// Возведение в степнь
    /// </summary>
    Exponent,
}