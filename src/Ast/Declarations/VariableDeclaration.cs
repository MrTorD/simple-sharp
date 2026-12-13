using Ast.Expressions;

namespace Ast.Declarations;

public class VariableDeclaration : Declaration
{
    public VariableDeclaration(Type type, string name, Expression value)
        : base(name)
    {
        Type = type;
        Value = value;
    }

    public Type Type { get; }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}