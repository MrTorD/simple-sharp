using Type = Ast.Declarations.Type;

namespace Ast.Expressions;

/// <summary>
/// Создание нового массива заданной длины
/// </summary>
public class NewArrayExpression : Expression
{
    public NewArrayExpression(Type elementType, Expression size)
    {
        ElementType = elementType;
        Size = size;
    }

    public Type ElementType { get; }

    public Expression Size { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}