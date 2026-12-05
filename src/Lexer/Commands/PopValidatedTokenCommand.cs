using Lexer.Abstractions;

namespace Lexer.Commands;

public class PopValidatedTokenCommand<TTokenType> : ILexerCommand<TTokenType>
    where TTokenType : struct, Enum
{
    private Func<string, bool> _validation;
    private TTokenType _successToken;
    private TTokenType _failureToken;
    private string _failureTokenValue;

    public PopValidatedTokenCommand(
        Func<string, bool> validation,
        TTokenType successToken,
        TTokenType failureToken,
        string failureTokenValue)
    {
        _validation = validation;
        _successToken = successToken;
        _failureToken = failureToken;
        _failureTokenValue = failureTokenValue;
    }

    public void Execute(ILexerCommandContext<TTokenType> context)
    {
        if (_validation.Invoke(context.TokenBuffer.ToString()))
        {
            context.AddToken(_successToken);
        }
        else
        {
            context.AddToken(_failureToken, _failureTokenValue);
        }

        context.TokenBuffer.Clear();
    }
}