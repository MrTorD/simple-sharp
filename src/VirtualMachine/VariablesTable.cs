using Ast;

namespace VirtualMachine;

public class VariablesTable
{
    private readonly Dictionary<string, Value> _variables;

    public VariablesTable(VariablesTable? parent = null)
    {
        Parent = parent;
        _variables = [];
    }

    public VariablesTable? Parent { get; }

    public void DefineVariable(string name, Value value)
    {
        _variables.Add(name, value);
    }

    public Value GetValue(string name)
    {
        return _variables.TryGetValue(name, out Value value) ? value : Parent!.GetValue(name);
    }

    public void AssignVariable(string name, Value value)
    {
        if (_variables.ContainsKey(name))
        {
            _variables[name] = value;
            return;
        }

        Parent!.AssignVariable(name, value);
    }
}