using CodeGen;

using Semantics;

using SimpleSharpLexer;

using VirtualMachine;

namespace Interpreter;

public class Interpreter
{
    private readonly IEnvironment _environment;

    public Interpreter(IEnvironment environment)
    {
        _environment = environment;
    }

    public void Execute(string sourceCode)
    {
        SimpleSharpLexer.SimpleSharpLexer lexer = new();
        IReadOnlyList<Token> tokens = lexer.ParseSourceCode(sourceCode);
        Parser.Parser parser = new(tokens);
        Ast.ProgramNode programNode = parser.ParseProgram();
        SemanticsChecker checker = new();
        checker.Check(programNode);
        CodeGenerator generator = new();
        List<Instruction> instructions = generator.Build(programNode);
        VirtualMachine.VirtualMachine vm = new(instructions, _environment);
        vm.RunProgram();
    }
}