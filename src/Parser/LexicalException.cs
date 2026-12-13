namespace Parser;

#pragma warning disable RCS1194
public class LexicalException : Exception
{
    public LexicalException(string? message)
        : base(message)
    {
    }
}
#pragma warning restore RCS1194