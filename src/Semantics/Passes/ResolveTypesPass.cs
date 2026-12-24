using Ast.Declarations;
using Ast.Expressions;

using Type = Ast.Declarations.Type;

namespace Semantics.Passes;

public class ResolveTypesPass : AbstractPass
{
    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);
        expression.Type = expression.Function.ReturnType;
    }

    public override void Visit(UnaryExpression expression)
    {
        base.Visit(expression);
        expression.Type = expression.Operand.Type;
    }

    public override void Visit(VariableDeclaration declaration)
    {
        base.Visit(declaration);

        if (declaration.Type != declaration.Value.Type)
        {
            throw new SemanticException(GetDifferentOperandsMessage());
        }
    }

    public override void Visit(VariableAccessExpression expression)
    {
        expression.Type = expression.Variable.Type;
        base.Visit(expression);
    }

    public override void Visit(BinaryOperationExpression expression)
    {
        base.Visit(expression);

        if (expression.Left.Type != expression.Right.Type)
        {
            throw new SemanticException(GetDifferentOperandsMessage());
        }

        if (OperationsUtils.IsRelationalOperation(expression.Operation))
        {
            expression.Type = Type.Bool;
            return;
        }

        expression.Type = expression.Left.Type;
    }

    public override void Visit(AssignmentExpression expression)
    {
        base.Visit(expression);
        if (expression.Left is IndexExpression { Target.Type: Type.String })
        {
            throw new SemanticException("Строка неизменяема, нельзя присвоить значение ее символу");
        }

        if (expression.Left.Type != expression.Right.Type)
        {
            throw new SemanticException(GetDifferentOperandsMessage());
        }

        expression.Type = expression.Left.Type;
    }

    public override void Visit(ArrayLiteralExpression expression)
    {
        base.Visit(expression);

        if (expression.Elements.Count == 0)
        {
            throw new SemanticException("Пустой литерал массива не позволяет определить тип элементов");
        }

        Type elementType = expression.Elements[0].Type;
        if (!elementType.IsScalar())
        {
            throw new SemanticException("Элементами массива могут быть только скалярные типы");
        }

        foreach (Expression element in expression.Elements)
        {
            if (element.Type == elementType)
            {
                continue;
            }

            throw new SemanticException("Все элементы литерала массива должны иметь одинаковый тип");
        }

        expression.Type = elementType.GetArrayType();
    }

    public override void Visit(NewArrayExpression expression)
    {
        base.Visit(expression);
        if (expression.Size.Type != Type.Int)
        {
            throw new SemanticException("Размер массива должен иметь тип int");
        }

        if (!expression.ElementType.IsScalar())
        {
            throw new SemanticException("Элементами массива могут быть только скалярные типы");
        }

        expression.Type = expression.ElementType.GetArrayType();
    }

    public override void Visit(IndexExpression expression)
    {
        base.Visit(expression);
        if (expression.Index.Type != Type.Int)
        {
            throw new SemanticException("Индекс массива должен иметь тип int");
        }

        Type targetType = expression.Target.Type;
        if (targetType.IsArray())
        {
            expression.Type = targetType.GetElementType();
            return;
        }

        // Строки тоже имеют доступ по индексу, хоть и не являются массивом
        if (targetType == Type.String)
        {
            expression.Type = Type.Char;
            return;
        }

        throw new SemanticException($"Тип {targetType.ToString().ToLower()} не поддерживает доступ по индексу");
    }

    public override void Visit(LengthExpression expression)
    {
        base.Visit(expression);
        Type targetType = expression.Target.Type;
        if (!targetType.IsArray() && targetType != Type.String)
        {
            throw new SemanticException($"Тип {targetType} не имеет свойства Length");
        }

        expression.Type = Type.Int;
    }

    private static string GetDifferentOperandsMessage()
    {
        return "Операнды бинарной операции должны иметь одинаковые типы";
    }
}