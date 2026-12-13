namespace Ast.Declarations;

public class ParameterDeclaration : Declaration
{
    public ParameterDeclaration(Type type, string name)
        : base(name)
    {
    }

    public Type Type { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}