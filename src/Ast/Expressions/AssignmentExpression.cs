using Ast.Declarations;

namespace Ast.Expressions;

public class AssignmentExpression : Expression
{
    private AstAttribute<AbstractVariableDeclaration> _variable;

    public AssignmentExpression(Expression left, Expression right)
    {
        Left = left;
        Right = right;
    }

    public AbstractVariableDeclaration Variable
    {
        get => _variable.Get();
        set => _variable.Set(value);
    }

    public Expression Left { get; }

    public Expression Right { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}