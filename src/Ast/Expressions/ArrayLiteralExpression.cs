namespace Ast.Expressions;

/// <summary>
/// Литерал массива, перечисляющий его наполнение
/// </summary>
public class ArrayLiteralExpression : Expression
{
    public ArrayLiteralExpression(IReadOnlyList<Expression> elements)
    {
        Elements = elements;
    }

    public IReadOnlyList<Expression> Elements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}