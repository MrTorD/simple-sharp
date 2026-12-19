using Ast.Expressions;

namespace Ast.Statements;

public class ForStatement : Statement
{
    public ForStatement(
        DeclarationStatement iterator,
        Expression condition,
        ExpressionStatement step,
        Statement body)
    {
        Iterator = iterator;
        Condition = condition;
        Step = step;
        Body = body;
    }

    public DeclarationStatement Iterator { get; }

    public Expression Condition { get; }

    public ExpressionStatement Step { get; }

    public Statement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}