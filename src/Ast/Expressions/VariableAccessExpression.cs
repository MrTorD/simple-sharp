using Ast.Declarations;

namespace Ast.Expressions;

public class VariableAccessExpression : Expression
{
    private AstAttribute<AbstractVariableDeclaration> _variable;

    public VariableAccessExpression(string name)
    {
        Name = name;
    }

    public AbstractVariableDeclaration Variable
    {
        get => _variable.Get();
        set => _variable.Set(value);
    }

    public string Name { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}