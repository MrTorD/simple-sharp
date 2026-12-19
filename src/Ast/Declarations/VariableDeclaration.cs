using Ast.Expressions;

namespace Ast.Declarations;

public class VariableDeclaration : AbstractVariableDeclaration
{
    public VariableDeclaration(Type type, string name, Expression value)
        : base(type, name)
    {
        Value = value;
    }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}