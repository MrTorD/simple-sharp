namespace Ast.Expressions;

public static class OperationsUtils
{
    public static bool IsLogicalOperation(BinaryOperation operation)
    {
        return operation is BinaryOperation.And or BinaryOperation.Or;
    }

    public static bool IsRelationalOperation(BinaryOperation operation)
    {
        return operation is BinaryOperation.Equal
            or BinaryOperation.NotEqual or BinaryOperation.LessThan or BinaryOperation.LessThanOrEqual
            or BinaryOperation.GreaterThan or BinaryOperation.GreaterThanOrEqual;
    }

    public static bool IsArithmeticOperation(BinaryOperation operation)
    {
        return operation is BinaryOperation.Add or BinaryOperation.Sub or BinaryOperation.Multiply
            or BinaryOperation.Divide or BinaryOperation.Exponent or BinaryOperation.DivWithRemainder;
    }

    public static bool IsLegalFloatOperation(BinaryOperation operation)
    {
        return operation is BinaryOperation.Add or BinaryOperation.Sub or BinaryOperation.Multiply
            or BinaryOperation.Divide;
    }
}