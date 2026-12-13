namespace CodeGen;

#pragma warning disable RCS1194
public class CodeGenerationException : Exception
#pragma warning restore RCS1194
{
    public CodeGenerationException(string? message)
        : base(message)
    {
    }
}
#pragma warning restore RCS1194