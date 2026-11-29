namespace Parser;

public class LexicalException : Exception
{
    public LexicalException()
    {
    }

    public LexicalException(string? message)
        : base(message)
    {
    }

    public LexicalException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}