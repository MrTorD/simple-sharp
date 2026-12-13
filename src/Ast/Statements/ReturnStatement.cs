using Ast.Expressions;

namespace Ast.Statements;

public class ReturnStatement : Statement
{
    public ReturnStatement(Expression? expression = null)
    {
        Expression = expression;
    }

    public Expression? Expression { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}