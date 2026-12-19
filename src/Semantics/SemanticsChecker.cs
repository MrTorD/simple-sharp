using Ast;

using Semantics.Passes;

namespace Semantics;

public class SemanticsChecker
{
    private readonly List<AbstractPass> _passes;

    public SemanticsChecker()
    {
        _passes =
        [
            new ResolveNamePass(),
            new ResolveTypesPass(),
            new CheckTypesPass(),
            new CheckContextSensitiveRules(),
        ];
    }

    public void Check(ProgramNode program)
    {
        foreach (AbstractPass pass in _passes)
        {
            program.Accept(pass);
        }
    }
}