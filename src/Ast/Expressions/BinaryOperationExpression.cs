namespace Ast.Expressions;

public class BinaryOperationExpression : Expression
{
    public BinaryOperationExpression(Expression left, BinaryOperation op, Expression right)
    {
        Left = left;
        Operation = op;
        Right = right;
    }

    public Expression Left { get; }

    public BinaryOperation Operation { get; }

    public Expression Right { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}