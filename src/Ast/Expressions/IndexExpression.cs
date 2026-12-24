namespace Ast.Expressions;

/// <summary>
/// Доступ к элементу массива/символу строки по индексу
/// </summary>
public class IndexExpression : Expression
{
    public IndexExpression(Expression target, Expression index)
    {
        Target = target;
        Index = index;
    }

    public Expression Target { get; }

    public Expression Index { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}