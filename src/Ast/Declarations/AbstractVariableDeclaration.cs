namespace Ast.Declarations;

public abstract class AbstractVariableDeclaration : Declaration
{
    protected AbstractVariableDeclaration(Type type, string name)
        : base(name)
    {
        Type = type;
    }

    public Type Type { get; }
}