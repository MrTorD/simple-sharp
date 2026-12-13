namespace VirtualMachine;

public interface IEnvironment
{
    void Write(int value);

    string? ReadLine();
}