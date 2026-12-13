namespace VirtualMachine;

public class VariablesTable
{
    private readonly Dictionary<string, int> _variables;

    public VariablesTable(VariablesTable? parent = null)
    {
        Parent = parent;
        _variables = [];
    }

    public VariablesTable? Parent { get; }

    public void DefineVariable(string name, int value)
    {
        if (!_variables.TryAdd(name, value))
        {
            throw new RuntimeException($"Переменная с именем {name} уже существует");
        }
    }

    public int GetValue(string name)
    {
        if (_variables.TryGetValue(name, out int value))
        {
            return value;
        }

        return Parent?.GetValue(name) ??
               throw new RuntimeException($"Переменная с именем {name} не найдена");
    }

    public void AssignVariable(string name, int value)
    {
        if (_variables.ContainsKey(name))
        {
            _variables[name] = value;
            return;
        }

        if (Parent == null)
        {
            throw new RuntimeException($"Переменная с именем {name} не найдена");
        }

        Parent.AssignVariable(name, value);
    }
}