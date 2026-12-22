using Ast.Declarations;
using Ast.Statements;

using Type = Ast.Declarations.Type;

namespace Semantics.Passes;

public class CheckContextSensitiveRules : AbstractPass
{
    private AbstractFunctionDeclaration? _currentFunction;
    private readonly Stack<CurrentContext> _loopContext;

    public CheckContextSensitiveRules()
    {
        _loopContext = [];
        _loopContext.Push(CurrentContext.Default);
    }

    private enum CurrentContext
    {
        Default,
        InLoop,
    }

    public override void Visit(FunctionDeclaration declaration)
    {
        _currentFunction = declaration;
        _loopContext.Push(CurrentContext.Default);
        base.Visit(declaration);
        _loopContext.Pop();
        if (declaration.ReturnType != Type.Void && !IsAlwaysReturns(declaration.Body))
        {
            throw new SemanticException(
                $"Функция {declaration.Name} должна возвращать значение на всех путях выполнения");
        }
    }

    public override void Visit(WhileStatement statement)
    {
        _loopContext.Push(CurrentContext.InLoop);
        base.Visit(statement);
        _loopContext.Pop();
    }

    public override void Visit(ForStatement statement)
    {
        _loopContext.Push(CurrentContext.InLoop);
        base.Visit(statement);
        _loopContext.Pop();
    }

    public override void Visit(BreakStatement statement)
    {
        if (_loopContext.Peek() != CurrentContext.InLoop)
        {
            throw new SemanticException("Инструкция break должна находиться в теле цикла");
        }
    }

    public override void Visit(ContinueStatement statement)
    {
        if (_loopContext.Peek() != CurrentContext.InLoop)
        {
            throw new SemanticException("Инструкция continue должна находиться в теле цикла");
        }
    }

    public override void Visit(ReturnStatement statement)
    {
        base.Visit(statement);

        if (statement.Expression is not null && statement.Expression.Type != _currentFunction!.ReturnType)
        {
            throw new SemanticException("Тип возвращаемого значения функции не соответствует типу выражения");
        }

        if (statement.Expression == null && _currentFunction!.ReturnType != Type.Void)
        {
            throw new SemanticException("Отсутствует возвращаемое значение");
        }

        if (_currentFunction!.ReturnType == Type.Void && statement.Expression != null)
        {
            throw new SemanticException(
                $"Инструкция Return в функции с типом {Type.Void} не должна иметь какого-либо выражения");
        }
    }

    private static bool IsAlwaysReturns(Statement statement)
    {
        return statement switch
        {
            ReturnStatement => true,
            Block block => block.Statements.Any(IsAlwaysReturns),
            IfStatement { ElseBranch: not null } ifStatement =>
                IsAlwaysReturns(ifStatement.ThenBranch) && IsAlwaysReturns(ifStatement.ElseBranch),
            _ => false,
        };
    }
}