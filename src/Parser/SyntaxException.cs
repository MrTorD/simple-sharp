namespace Parser;

#pragma warning disable RCS1194
public class SyntaxException : Exception
{
    public SyntaxException(string? message)
        : base(message)
    {
    }
}
#pragma warning restore RCS1194