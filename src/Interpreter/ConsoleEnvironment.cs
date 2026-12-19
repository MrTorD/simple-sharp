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
        Console.Write(value);
    }

    public string? ReadLine()
    {
        return Console.ReadLine();
    }
}