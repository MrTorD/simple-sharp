using Ast.Declarations;

namespace Ast;

public class ProgramNode : AstNode
{
    public ProgramNode(IReadOnlyList<FunctionDeclaration> declarations)
    {
        Declarations = declarations;
    }

    public IReadOnlyList<FunctionDeclaration> Declarations { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}