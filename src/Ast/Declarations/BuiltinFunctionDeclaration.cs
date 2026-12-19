namespace Ast.Declarations;

public class BuiltinFunctionDeclaration : AbstractFunctionDeclaration
{
    public BuiltinFunctionDeclaration(Type returnType, string name, IReadOnlyList<ParameterDeclaration> parameters)
        : base(returnType, name, parameters)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}