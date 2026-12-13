using System.Diagnostics.CodeAnalysis;

using Lexer.Abstractions;

namespace Lexer;

/// <inheritdoc/>
public class TextReader : ITextReader
{
    private readonly string _input;
    private int _position;

    /// <summary>
    /// Позволяет посимвольно читать ввод. Последний отданный символ является разделителем,
    /// что убирает необходимость при достижении конца файла явно генерировать лексему на основе оставшихся символов в буфере
    /// </summary>
    /// <param name="input">Исходный код</param>
    /// <param name="lexemesDelimiter">Символ, используемый для разделения лексем</param>
    public TextReader(string input, char lexemesDelimiter)
    {
        _input = input + lexemesDelimiter;
        _position = 0;
    }

    public bool TryNext([NotNullWhen(true)] out char? c)
    {
        if (_position < _input.Length)
        {
            c = _input[_position++];
            return true;
        }

        c = null;
        return false;
    }
}