namespace VirtualMachine;

public interface IEnvironment
{
    void Write(int value);

    void Write(float value);

    void Write(string value);

    string? ReadLine();
}