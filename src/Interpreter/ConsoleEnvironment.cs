using System.Globalization;

using VirtualMachine;

namespace Interpreter;

public class ConsoleEnvironment : IEnvironment
{
    public void Write(int value)
    {
        Console.Write(value);
    }

    public void Write(float value)
    {
        Console.Write(value.ToString("R", CultureInfo.InvariantCulture));
    }

    public string? ReadLine()
    {
        return Console.ReadLine();
    }
}