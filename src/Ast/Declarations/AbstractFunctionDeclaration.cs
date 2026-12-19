namespace Ast.Declarations;

public abstract class AbstractFunctionDeclaration : Declaration
{
    protected AbstractFunctionDeclaration(Type returnType, string name, IReadOnlyList<ParameterDeclaration> parameters)
        : base(name)
    {
        ReturnType = returnType;
        Parameters = parameters;
    }

    public Type ReturnType { get; }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }
}