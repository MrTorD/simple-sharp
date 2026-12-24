using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

public abstract class AbstractPass : IAstVisitor
{
    public virtual void Visit(ProgramNode program)
    {
        foreach (FunctionDeclaration declaration in program.Declarations)
        {
            declaration.Accept(this);
        }
    }

    public virtual void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public virtual void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
    }

    public virtual void Visit(Block block)
    {
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(IfStatement statement)
    {
        statement.Condition.Accept(this);
        statement.ThenBranch.Accept(this);
        statement.ElseBranch?.Accept(this);
    }

    public virtual void Visit(WhileStatement statement)
    {
        statement.Condition.Accept(this);
        statement.Body.Accept(this);
    }

    public virtual void Visit(ForStatement statement)
    {
        statement.Iterator.Accept(this);
        statement.Condition.Accept(this);
        statement.Step.Accept(this);
        statement.Body.Accept(this);
    }

    public virtual void Visit(BreakStatement statement)
    {
    }

    public virtual void Visit(ContinueStatement statement)
    {
    }

    public virtual void Visit(ReturnStatement statement)
    {
        statement.Expression?.Accept(this);
    }

    public virtual void Visit(FunctionDeclaration declaration)
    {
        foreach (ParameterDeclaration parameter in declaration.Parameters)
        {
            parameter.Accept(this);
        }

        declaration.Body.Accept(this);
    }

    public virtual void Visit(ParameterDeclaration declaration)
    {
    }

    public virtual void Visit(VariableDeclaration declaration)
    {
        declaration.Value.Accept(this);
    }

    public virtual void Visit(FunctionCallExpression expression)
    {
        foreach (Expression argument in expression.Arguments)
        {
            argument.Accept(this);
        }
    }

    public virtual void Visit(LiteralExpression expression)
    {
    }

    public virtual void Visit(BinaryOperationExpression expression)
    {
        expression.Left.Accept(this);
        expression.Right.Accept(this);
    }

    public virtual void Visit(AssignmentExpression expression)
    {
        expression.Left.Accept(this);
        expression.Right.Accept(this);
    }

    public virtual void Visit(VariableAccessExpression expression)
    {
    }

    public virtual void Visit(UnaryExpression expression)
    {
        expression.Operand.Accept(this);
    }

    public virtual void Visit(ArrayLiteralExpression expression)
    {
        foreach (Expression element in expression.Elements)
        {
            element.Accept(this);
        }
    }

    public virtual void Visit(NewArrayExpression expression)
    {
        expression.Size.Accept(this);
    }

    public virtual void Visit(IndexExpression expression)
    {
        expression.Target.Accept(this);
        expression.Index.Accept(this);
    }

    public virtual void Visit(LengthExpression expression)
    {
        expression.Target.Accept(this);
    }
}