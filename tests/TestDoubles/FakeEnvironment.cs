using System.Globalization;
using System.Text;

using VirtualMachine;

namespace TestDoubles;

public class FakeEnvironment : IEnvironment
{
    private readonly StringBuilder _output = new();
    private readonly Queue<string> _input;

    public FakeEnvironment(IEnumerable<string> input)
    {
        _input = new(input);
    }

    public string Output => _output.ToString();

    public void Write(int value)
    {
        _output.Append(value);
    }

    public void Write(float value)
    {
        string s = value.ToString("R", CultureInfo.InvariantCulture);
        _output.Append(s);
    }

    public void Write(string value)
    {
        _output.Append(value);
    }

    public string? ReadLine()
    {
        return _input.TryDequeue(out string? value) ? value : null;
    }
}