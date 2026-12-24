namespace Ast.Expressions;

/// <summary>
/// Получение длины массива/строки с помощью свойства Length
/// </summary>
public class LengthExpression : Expression
{
    public LengthExpression(Expression target)
    {
        Target = target;
    }

    public Expression Target { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}