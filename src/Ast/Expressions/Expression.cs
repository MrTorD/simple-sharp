using Type = Ast.Declarations.Type;

namespace Ast.Expressions;

public abstract class Expression : AstNode
{
    private AstAttribute<Type> _type;

    public Type Type
    {
        get => _type.Get();
        set => _type.Set(value);
    }
}