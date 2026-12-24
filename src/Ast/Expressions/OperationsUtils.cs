using Type = Ast.Declarations.Type;

namespace Ast.Expressions;

public static class OperationsUtils
{
    public static List<Type> GetTypesBasedOnBinaryOperation(BinaryOperation operation)
    {
        return operation switch
        {
            BinaryOperation.And or BinaryOperation.Or => [Type.Bool],
            BinaryOperation.Equal or BinaryOperation.NotEqual
                or BinaryOperation.LessThan or BinaryOperation.GreaterThan
                or BinaryOperation.LessThanOrEqual or BinaryOperation.GreaterThanOrEqual =>
                [Type.Float, Type.Int, Type.Char, Type.String],
            BinaryOperation.Add => [Type.Float, Type.Int, Type.String],
            BinaryOperation.Sub or BinaryOperation.Multiply or BinaryOperation.Divide =>
                [Type.Float, Type.Int],
            _ => [Type.Int],
        };
    }

    public static bool IsRelationalOperation(BinaryOperation operation)
    {
        return operation is BinaryOperation.Equal
            or BinaryOperation.NotEqual or BinaryOperation.LessThan or BinaryOperation.LessThanOrEqual
            or BinaryOperation.GreaterThan or BinaryOperation.GreaterThanOrEqual;
    }
}
