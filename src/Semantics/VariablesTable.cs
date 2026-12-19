using Ast.Declarations;

namespace Semantics;

public class VariablesTable
{
    private readonly Dictionary<string, AbstractVariableDeclaration> _variables;

    public VariablesTable(VariablesTable? parent = null)
    {
        Parent = parent;
        _variables = [];
    }

    public VariablesTable? Parent { get; }

    public void DeclareVariable(AbstractVariableDeclaration variable)
    {
        if (!_variables.TryAdd(variable.Name, variable))
        {
            throw new SemanticException($"Переменная с именем {variable.Name} уже объявлена");
        }
    }

    public AbstractVariableDeclaration GetVariable(string name)
    {
        if (_variables.TryGetValue(name, out AbstractVariableDeclaration? variable))
        {
            return variable;
        }

        return Parent?.GetVariable(name)
               ?? throw new SemanticException($"Переменная с именем {name} не объявлена");
    }
}