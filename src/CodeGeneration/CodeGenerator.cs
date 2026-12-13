using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using VirtualMachine;

using Type = Ast.Declarations.Type;

namespace CodeGen;

public class CodeGenerator : IAstVisitor
{
    private readonly InstructionsBuilder _builder = new();
    private readonly Dictionary<string, BasicBlock> _functions = new();

    public CodeGenerator()
    {
        foreach ((string name, List<Instruction> instructions) in Buildins.Functions)
        {
            BasicBlock block = _builder.CreateBasicBlock(instructions);
            _functions.Add(name, block);
        }
    }

    public List<Instruction> Build(ProgramNode programNode)
    {
        Visit(programNode);
        return _builder.Build();
    }

    public void Visit(ProgramNode programNode)
    {
        foreach (FunctionDeclaration declaration in programNode.Declarations)
        {
            declaration.Accept(this);
            if (declaration is { Name: "main", ReturnType: Type.Void, Parameters.Count: 0 })
            {
                _builder.SetEntryPoint(_functions[declaration.Name]);
            }
        }
    }

    public void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
        _builder.Append(new(InstructionType.Pop));
    }

    public void Visit(Block block)
    {
        _builder.Append(new(InstructionType.PushTable));
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);
        }

        _builder.Append(new(InstructionType.PopTable));
    }

    public void Visit(ReturnStatement statement)
    {
        statement.Expression?.Accept(this);
        _builder.Append(new(InstructionType.Return));
    }

    public void Visit(FunctionDeclaration function)
    {
        BasicBlock block = _builder.CreateBasicBlock();
        _builder.InsertPoint = block;
        _builder.Append(new(InstructionType.PushTable));

        foreach (ParameterDeclaration parameter in function.Parameters.Reverse())
        {
            _builder.Append(new(InstructionType.DefineVar, parameter.Name));
        }

        function.Body.Accept(this);

        _builder.Append(new(InstructionType.PopTable));
        _builder.Append(new(InstructionType.Return));
        if (!_functions.TryAdd(function.Name, block))
        {
            throw new CodeGenerationException($"Функция с именем {function.Name} уже объявлена");
        }
    }

    public void Visit(ParameterDeclaration declaration)
    {
    }

    public void Visit(VariableDeclaration declaration)
    {
        declaration.Value.Accept(this);
        _builder.Append(new(InstructionType.DefineVar, declaration.Name));
    }

    public void Visit(FunctionCallExpression expression)
    {
        foreach (Expression ex in expression.Arguments)
        {
            ex.Accept(this);
        }

        if (expression.Name == "main")
        {
            throw new CodeGenerationException("Вызов функции main недопустим");
        }

        if (!_functions.TryGetValue(expression.Name, out BasicBlock? block))
        {
            throw new CodeGenerationException($"Функция с именем {expression.Name} не объявлена");
        }

        _builder.Append(new(InstructionType.Call, block.Id));
    }

    public void Visit(LiteralExpression expression)
    {
        _builder.Append(new(InstructionType.Push, expression.Value));
    }

    public void Visit(BinaryOperationExpression expression)
    {
        InstructionType type = expression.Operation switch
        {
            BinaryOperation.Add => InstructionType.Add,
            BinaryOperation.Sub => InstructionType.Sub,
            BinaryOperation.Multiply => InstructionType.Mul,
            BinaryOperation.Divide => InstructionType.Div,
            BinaryOperation.DivWithRemainder => InstructionType.DivWithRemainder,
            BinaryOperation.Exponent => InstructionType.Exponent,
            _ => throw new NotSupportedException($"Операция {expression.Operation} не поддерживается"),
        };

        expression.Left.Accept(this);
        expression.Right.Accept(this);
        _builder.Append(new(type));
    }

    public void Visit(AssignmentExpression expression)
    {
        expression.Right.Accept(this);
        if (expression.Left is not VariableAccessExpression access)
        {
            throw new CodeGenerationException("Левым операндом присваивания должна быть переменная");
        }

        _builder.Append(new(InstructionType.Duplicate));
        _builder.Append(new(InstructionType.StoreVar, access.Name));
    }

    public void Visit(VariableAccessExpression expression)
    {
        _builder.Append(new(InstructionType.LoadVar, expression.Name));
    }

    public void Visit(UnaryMinusExpression expression)
    {
        expression.Operand.Accept(this);
        _builder.Append(new(InstructionType.Negate));
    }
}