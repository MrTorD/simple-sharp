namespace VirtualMachine;

#pragma warning disable RCS1194
public class RuntimeException : Exception
#pragma warning restore RCS1194
{
    public RuntimeException(string? message)
        : base(message)
    {
    }

    public RuntimeException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
#pragma warning restore RCS1194