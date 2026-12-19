namespace Semantics;

#pragma warning disable RCS1194
public class SemanticException : Exception
#pragma warning restore RCS1194
{
    public SemanticException(string? message)
        : base(message)
    {
    }
}