namespace Ast.Declarations;

public class ParameterDeclaration : AbstractVariableDeclaration
{
    public ParameterDeclaration(Type type, string name)
        : base(type, name)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}