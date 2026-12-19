using Ast.Statements;

namespace Ast.Declarations;

public class FunctionDeclaration : AbstractFunctionDeclaration
{
    public FunctionDeclaration(
        Type returnType,
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        Block body)
        : base(returnType, name, parameters)
    {
        Body = body;
    }

    public Block Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}