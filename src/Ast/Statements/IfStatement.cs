using Ast.Expressions;

namespace Ast.Statements;

public class IfStatement : Statement
{
    public IfStatement(Expression condition, Statement thenBranch, Statement? elseBranch = null)
    {
        Condition = condition;
        ThenBranch = thenBranch;
        ElseBranch = elseBranch;
    }

    public Expression Condition { get; }

    public Statement ThenBranch { get; }

    public Statement? ElseBranch { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}