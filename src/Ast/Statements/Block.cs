namespace Ast.Statements;

public class Block : EmbeddedStatement
{
    public Block(List<Statement> statements)
    {
        Statements = statements;
    }

    public List<Statement> Statements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}