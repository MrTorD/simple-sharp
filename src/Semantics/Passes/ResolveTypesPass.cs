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
            throw new SemanticException(GetDifferentAssignmentOperandTypesMessage());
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
            throw new SemanticException("Левый и правый операнды бинарной операции должны иметь одинаковый тип");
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
        if (expression.Left.Type != expression.Right.Type)
        {
            throw new SemanticException(GetDifferentAssignmentOperandTypesMessage());
        }

        expression.Type = expression.Left.Type;
    }

    private string GetDifferentAssignmentOperandTypesMessage()
    {
        return "Операнды операции присваивания должны иметь одинаковые типы";
    }
}