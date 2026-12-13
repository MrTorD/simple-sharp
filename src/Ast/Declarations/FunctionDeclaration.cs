using Ast.Statements;

namespace Ast.Declarations;

public class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(
        Type returnType,
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        Block body)
        : base(name)
    {
        ReturnType = returnType;
        Parameters = parameters;
        Body = body;
    }

    public Type ReturnType { get; }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    public Block Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}