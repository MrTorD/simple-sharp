using Ast.Expressions;
using Ast.Statements;

using Type = Ast.Declarations.Type;

namespace Semantics.Passes;

public class CheckTypesPass : AbstractPass
{
    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);

        for (int i = 0; i < expression.Arguments.Count; i++)
        {
            Type argumentType = expression.Arguments[i].Type;
            Type parameterType = expression.Function.Parameters[i].Type;
            if (argumentType != parameterType)
            {
                throw new SemanticException(
                    $"В функции {expression.Function.Name} в качестве {i + 1}-го аргумента ожидался {parameterType}, получен {argumentType}");
            }
        }
    }

    public override void Visit(IfStatement statement)
    {
        base.Visit(statement);
        CheckExpectedType("условии if", statement.Condition.Type, Type.Bool);
    }

    public override void Visit(WhileStatement statement)
    {
        base.Visit(statement);
        CheckExpectedType("условии while", statement.Condition.Type, Type.Bool);
    }

    public override void Visit(ForStatement statement)
    {
        base.Visit(statement);
        CheckExpectedType("условии for", statement.Condition.Type, Type.Bool);
    }

    public override void Visit(BinaryOperationExpression expression)
    {
        base.Visit(expression);

        if (OperationsUtils.IsLogicalOperation(expression.Operation) && expression.Left.Type != Type.Bool)
        {
            throw new SemanticException(
                $"Операнды логической операции должны иметь тип {Type.Bool}, получен {expression.Left.Type}");
        }

        if (OperationsUtils.IsRelationalOperation(expression.Operation) && expression.Left.Type is not (Type.Float
                or Type.Int))
        {
            throw new SemanticException(
                $"Операнды операции сравнения должны иметь тип {Type.Float} или {Type.Int}, получен {expression.Left.Type}");
        }

        if (OperationsUtils.IsArithmeticOperation(expression.Operation) && expression.Left.Type is not (Type.Float
                or Type.Int))
        {
            throw new SemanticException(
                $"Операнды арифметической операции должны иметь тип {Type.Float} или {Type.Int}, получен {expression.Left.Type}");
        }

        if (expression.Type == Type.Float && !OperationsUtils.IsLegalFloatOperation(expression.Operation))
        {
            throw new SemanticException($"Операция {expression.Operation} запрещена для типа {Type.Float}");
        }
    }

    public override void Visit(UnaryExpression expression)
    {
        base.Visit(expression);

        if (expression.Operation == UnaryOperation.Not && expression.Type != Type.Bool)
        {
            throw new SemanticException($"Операндом логического НЕ должен быть тип {Type.Bool}");
        }

        if (expression is { Operation: UnaryOperation.Minus, Type: not (Type.Float or Type.Int) })
        {
            throw new SemanticException($"Операндом унарного минуса должен быть {Type.Float} или {Type.Int}");
        }
    }

    private static void CheckExpectedType(string statement, Type actualType, Type expectedType)
    {
        if (actualType != expectedType)
        {
            throw new SemanticException(
                $"Выражение в {statement} должно иметь тип {expectedType}, получен {actualType}");
        }
    }
}