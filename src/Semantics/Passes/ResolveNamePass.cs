using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Type = Ast.Declarations.Type;

namespace Semantics.Passes;

public class ResolveNamePass : AbstractPass
{
    private VariablesTable _variables = new();
    private readonly Dictionary<string, AbstractFunctionDeclaration> _functions = new();

    public ResolveNamePass()
    {
        foreach (BuiltinFunctionDeclaration declaration in Builtins.Functions)
        {
            _functions.Add(declaration.Name, declaration);
        }
    }

    public override void Visit(ProgramNode program)
    {
        foreach (FunctionDeclaration declaration in program.Declarations)
        {
            if (!_functions.TryAdd(declaration.Name, declaration))
            {
                throw new SemanticException($"Функция с именем {declaration.Name} уже объявлена");
            }
        }

        if (!_functions.TryGetValue("main", out AbstractFunctionDeclaration? main))
        {
            throw new SemanticException("Программа должна иметь точку входа");
        }

        if (main.Parameters.Count != 0 || main.ReturnType != Type.Void)
        {
            throw new SemanticException("Функция main должна иметь сигнатуру: void main()");
        }

        base.Visit(program);
    }

    public override void Visit(FunctionDeclaration declaration)
    {
        VariablesTable currentScope = _variables;
        _variables = new VariablesTable();
        base.Visit(declaration);
        _variables = currentScope;
    }

    public override void Visit(FunctionCallExpression e)
    {
        if (!_functions.TryGetValue(e.Name, out AbstractFunctionDeclaration? function))
        {
            throw new SemanticException($"Функция с именем {e.Name} не объявлена");
        }

        if (e.Name == "main")
        {
            throw new SemanticException("Вызов функции main недопустим");
        }

        if (e.Arguments.Count != function.Parameters.Count)
        {
            throw new SemanticException("Количество аргументов в вызове функции должно соответствовать объявлению");
        }

        e.Function = function;
        base.Visit(e);
    }

    public override void Visit(Block block)
    {
        _variables = new(_variables);
        base.Visit(block);
        _variables = _variables.Parent!;
    }

    public override void Visit(ForStatement statement)
    {
        _variables = new(_variables);
        base.Visit(statement);
        _variables = _variables.Parent!;
    }

    public override void Visit(VariableDeclaration declaration)
    {
        base.Visit(declaration);
        _variables.DeclareVariable(declaration);
    }

    public override void Visit(ParameterDeclaration declaration)
    {
        base.Visit(declaration);
        _variables.DeclareVariable(declaration);
    }

    public override void Visit(AssignmentExpression expression)
    {
        base.Visit(expression);

        if (expression.Left is VariableAccessExpression access)
        {
            expression.Variable = access.Variable;
            return;
        }

        if (expression.Left is IndexExpression { Target: VariableAccessExpression })
        {
            return;
        }

        throw new SemanticException("Левый операнд присваивания должен быть переменной");
    }

    public override void Visit(VariableAccessExpression expression)
    {
        base.Visit(expression);
        expression.Variable = _variables.GetVariable(expression.Name);
    }
}