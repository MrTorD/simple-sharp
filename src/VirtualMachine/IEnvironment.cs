namespace VirtualMachine;

public interface IEnvironment
{
    void Write(int value);

    void Write(float value);

    string? ReadLine();
}