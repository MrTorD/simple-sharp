using Type = Ast.Declarations.Type;

namespace Ast.Expressions;

public class LiteralExpression : Expression
{
    public LiteralExpression(int value)
    {
        Type = Type.Int;
        Value = new(value);
    }

    public LiteralExpression(float value)
    {
        Type = Type.Float;
        Value = new(value);
    }

    public LiteralExpression(bool value)
    {
        Type = Type.Bool;
        Value = new(value);
    }

    public LiteralExpression(char value)
    {
        Type = Type.Char;
        Value = new(value);
    }

    public LiteralExpression(string value)
    {
        Type = Type.String;
        Value = new(value);
    }

    public Value Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}