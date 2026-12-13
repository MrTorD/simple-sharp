namespace Ast.Declarations;

public abstract class Declaration : AstNode
{
    protected Declaration(string name)
    {
        Name = name;
    }

    public string Name { get; }
}