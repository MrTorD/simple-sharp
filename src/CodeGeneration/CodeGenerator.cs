using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using VirtualMachine;

namespace CodeGen;

public class CodeGenerator : IAstVisitor
{
    private readonly InstructionsBuilder _builder = new();
    private readonly Dictionary<string, BasicBlock> _functions = new();
    private readonly Stack<(BasicBlock BreakBlock, BasicBlock ContinueBlock)> _loopBlocks = new();

    private readonly Stack<int> _loopScopes = new();
    private int _functionScopes;
    private bool _isInLoop;

    public CodeGenerator()
    {
        foreach (BuiltinFunctionDeclaration declaration in Builtins.Functions)
        {
            BasicBlock block = _builder.CreateBasicBlock(BuiltinsImplementation.Functions[declaration.Name]);
            _functions.Add(declaration.Name, block);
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
            BasicBlock block = _builder.CreateBasicBlock();
            _functions.Add(declaration.Name, block);
        }

        foreach (FunctionDeclaration declaration in programNode.Declarations)
        {
            declaration.Accept(this);
        }

        _builder.SetEntryPoint(_functions["main"]);
    }

    public void Visit(FunctionDeclaration function)
    {
        _builder.InsertPoint = _functions[function.Name];
        PushScope();

        foreach (ParameterDeclaration parameter in function.Parameters.Reverse())
        {
            _builder.Append(new(InstructionType.DefineVar, parameter.Name));
        }

        function.Body.Accept(this);

        PopScope();
        _builder.Append(new(InstructionType.Return));
    }

    public void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
        _builder.Append(new(InstructionType.TryPop));
    }

    public void Visit(Block block)
    {
        PushScope();

        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);
        }

        PopScope();
    }

    public void Visit(IfStatement statement)
    {
        BasicBlock nextBlock = _builder.CreateBasicBlock();
        BasicBlock? elseBlock = statement.ElseBranch is not null ? _builder.CreateBasicBlock() : null;

        statement.Condition.Accept(this);
        _builder.Append(new(InstructionType.JumpIfFalse, elseBlock?.Id ?? nextBlock.Id));
        statement.ThenBranch.Accept(this);
        _builder.Append(new(InstructionType.Jump, nextBlock.Id));

        if (elseBlock is not null)
        {
            _builder.InsertPoint = elseBlock;
            statement.ElseBranch!.Accept(this);
            _builder.Append(new(InstructionType.Jump, nextBlock.Id));
        }

        _builder.InsertPoint = nextBlock;
    }

    public void Visit(WhileStatement statement)
    {
        (BasicBlock loopBlock, BasicBlock nextBlock) = InitLoop();

        _builder.Append(new(InstructionType.Jump, loopBlock.Id));
        _builder.InsertPoint = loopBlock;
        statement.Condition.Accept(this);
        _builder.Append(new(InstructionType.JumpIfFalse, nextBlock.Id));
        statement.Body.Accept(this);
        _builder.Append(new(InstructionType.Jump, loopBlock.Id));

        LeaveLoop(nextBlock);
    }

    public void Visit(ForStatement statement)
    {
        (BasicBlock loopBlock, BasicBlock nextBlock) = InitLoop();

        // Область видимости в которой создается итератор не считается loopScope, т.е., например, не будет уничтожена инструкцией continue
        _isInLoop = false;
        PushScope();
        statement.Iterator.Accept(this);
        _isInLoop = true;
        _builder.Append(new(InstructionType.Jump, loopBlock.Id));
        _builder.InsertPoint = loopBlock;
        statement.Condition.Accept(this);
        _builder.Append(new(InstructionType.JumpIfFalse, nextBlock.Id));
        statement.Step.Accept(this);
        statement.Body.Accept(this);
        _builder.Append(new(InstructionType.Jump, loopBlock.Id));

        LeaveLoop(nextBlock);

        // Уничтожаем область видимости итератора сразу после выхода из цикла
        PopScope();
    }

    public void Visit(BreakStatement statement)
    {
        _builder.Append(new(InstructionType.PopTable, _loopScopes.Peek()));
        _builder.Append(new(InstructionType.Jump, _loopBlocks.Peek().BreakBlock.Id));
    }

    public void Visit(ContinueStatement statement)
    {
        _builder.Append(new(InstructionType.PopTable, _loopScopes.Peek()));
        _builder.Append(new(InstructionType.Jump, _loopBlocks.Peek().ContinueBlock.Id));
    }

    public void Visit(ReturnStatement statement)
    {
        statement.Expression?.Accept(this);
        _builder.Append(new(InstructionType.PopTable, _functionScopes));
        _builder.Append(new(InstructionType.Return));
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

        BasicBlock block = _functions[expression.Name];
        _builder.Append(new(InstructionType.Call, block.Id));
    }

    public void Visit(LiteralExpression expression)
    {
        _builder.Append(new(InstructionType.Push, expression.Value));
    }

    public void Visit(BinaryOperationExpression expression)
    {
        if (expression.Operation is BinaryOperation.And or BinaryOperation.Or)
        {
            GenerateShortCircuit(expression);
            return;
        }

        InstructionType type = expression.Operation switch
        {
            BinaryOperation.Add => InstructionType.Add,
            BinaryOperation.Sub => InstructionType.Sub,
            BinaryOperation.Multiply => InstructionType.Mul,
            BinaryOperation.Divide => InstructionType.Div,
            BinaryOperation.DivWithRemainder => InstructionType.DivWithRemainder,
            BinaryOperation.Exponent => InstructionType.Exponent,
            BinaryOperation.Equal or BinaryOperation.NotEqual => InstructionType.Equal,
            BinaryOperation.LessThan or BinaryOperation.GreaterThanOrEqual => InstructionType.LessThan,
            BinaryOperation.GreaterThan or BinaryOperation.LessThanOrEqual => InstructionType.GreaterThan,
            _ => throw new NotSupportedException($"Операция {expression.Operation} не поддерживается"),
        };

        expression.Left.Accept(this);
        expression.Right.Accept(this);
        _builder.Append(new(type));
        if (expression.Operation is BinaryOperation.NotEqual or BinaryOperation.GreaterThanOrEqual
            or BinaryOperation.LessThanOrEqual)
        {
            _builder.Append(new(InstructionType.Not));
        }
    }

    public void Visit(AssignmentExpression expression)
    {
        expression.Right.Accept(this);

        _builder.Append(new(InstructionType.Duplicate));

        if (expression.Left is VariableAccessExpression)
        {
            _builder.Append(new(InstructionType.StoreVar, expression.Variable.Name));
            return;
        }

        if (expression.Left is IndexExpression index)
        {
            index.Target.Accept(this);
            index.Index.Accept(this);
            _builder.Append(new(InstructionType.StoreElement));
            return;
        }

        throw new NotSupportedException("Неподдерживаемый левый операнд присваивания");
    }

    public void Visit(VariableAccessExpression expression)
    {
        _builder.Append(new(InstructionType.LoadVar, expression.Name));
    }

    public void Visit(UnaryExpression expression)
    {
        expression.Operand.Accept(this);
        InstructionType type = expression.Operation == UnaryOperation.Minus
            ? InstructionType.Negate
            : InstructionType.Not;

        _builder.Append(new(type));
    }

    public void Visit(ArrayLiteralExpression expression)
    {
        foreach (Expression element in expression.Elements)
        {
            element.Accept(this);
        }

        _builder.Append(new(InstructionType.CreateFilledArray, expression.Elements.Count));
    }

    public void Visit(NewArrayExpression expression)
    {
        expression.Size.Accept(this);
        _builder.Append(new(InstructionType.CreateEmptyArray, (int)expression.ElementType));
    }

    public void Visit(IndexExpression expression)
    {
        expression.Target.Accept(this);
        expression.Index.Accept(this);
        _builder.Append(new(InstructionType.LoadElement));
    }

    public void Visit(LengthExpression expression)
    {
        expression.Target.Accept(this);
        _builder.Append(new(InstructionType.Length));
    }

    private void GenerateShortCircuit(BinaryOperationExpression expression)
    {
        BasicBlock shortCircuit = _builder.CreateBasicBlock();
        BasicBlock nextBlock = _builder.CreateBasicBlock();

        bool circuitResult = expression.Operation != BinaryOperation.And;

        expression.Left.Accept(this);
        if (expression.Operation == BinaryOperation.Or)
        {
            _builder.Append(new(InstructionType.Not));
        }

        _builder.Append(new(InstructionType.JumpIfFalse, shortCircuit.Id));

        expression.Right.Accept(this);
        _builder.Append(new(InstructionType.Jump, nextBlock.Id));

        _builder.InsertPoint = shortCircuit;
        _builder.Append(new(InstructionType.Push, new Value(circuitResult)));
        _builder.Append(new(InstructionType.Jump, nextBlock.Id));
        _builder.InsertPoint = nextBlock;
    }

    private (BasicBlock LoopBlock, BasicBlock NextBlock) InitLoop()
    {
        BasicBlock loopBlock = _builder.CreateBasicBlock();
        BasicBlock nextBlock = _builder.CreateBasicBlock();
        _loopBlocks.Push((BreakBlock: nextBlock, ContinueBlock: loopBlock));
        _loopScopes.Push(0);
        _isInLoop = true;

        return (loopBlock, nextBlock);
    }

    private void LeaveLoop(BasicBlock nextBlock)
    {
        _isInLoop = false;
        _loopScopes.Pop();
        _loopBlocks.Pop();
        _builder.InsertPoint = nextBlock;
    }

    private void PushScope()
    {
        _functionScopes++;
        if (_isInLoop)
        {
            _loopScopes.Push(_loopScopes.Pop() + 1);
        }

        _builder.Append(new(InstructionType.PushTable));
    }

    private void PopScope()
    {
        _functionScopes--;
        if (_isInLoop)
        {
            _loopScopes.Push(_loopScopes.Pop() - 1);
        }

        _builder.Append(new(InstructionType.PopTable, 1));
    }
}