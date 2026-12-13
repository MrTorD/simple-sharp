using Ast.Declarations;
using Ast.Expressions;

namespace Ast.Statements;

public class DeclarationStatement : Statement
{
    public DeclarationStatement(VariableDeclaration declaration)
    {
        Declaration = declaration;
    }

    public VariableDeclaration Declaration { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}