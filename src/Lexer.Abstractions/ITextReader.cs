using System.Diagnostics.CodeAnalysis;

namespace Lexer.Abstractions;

/// <summary>
/// Последний отданный символ должен быть разделителем
/// </summary>
public interface ITextReader
{
    bool TryNext([NotNullWhen(true)] out char? c);
}