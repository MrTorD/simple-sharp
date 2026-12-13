using System.Text;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using SimpleSharpLexer;

using Type = Ast.Declarations.Type;

namespace Parser;

public class Parser
{
    private readonly Queue<Token> _tokens;

    public Parser(IEnumerable<Token> tokens)
    {
        _tokens = new Queue<Token>(tokens);
    }

    /// <summary>
    /// program = { function_declaration } ;
    /// </summary>
    /// <exception cref="SyntaxException">Ошибка синтаксического анализа</exception>
    /// <exception cref="LexicalException">Ошибка лексического анализа</exception>
    public ProgramNode ParseProgram()
    {
        Token? errorToken = _tokens
            .Select(t => new Token?(t))
            .FirstOrDefault(t => t!.Value.Type == TokenType.Error);

        if (errorToken is not null)
        {
            throw new LexicalException(
                $"Строка {errorToken.Value.Line}, столбец {errorToken.Value.Column}: {errorToken.Value.Value}");
        }

        List<FunctionDeclaration> declarations = new();
        while (_tokens.Count != 0)
        {
            FunctionDeclaration declaration = ParseFunctionDeclaration();
            declarations.Add(declaration);
        }

        return new(declarations);
    }

    /// <summary>
    /// function_declaration = return_type, identifier, "(", [ parameters_list ], ")", block ;
    /// /// </summary>
    private FunctionDeclaration ParseFunctionDeclaration()
    {
        Type returnType = ParseReturnType();
        string identifier = ParseIdentifier();
        Match(TokenType.OpenParenthesis);
        List<ParameterDeclaration> arguments = new();
        if (PeekNextToken().Type != TokenType.CloseParenthesis)
        {
            arguments = ParseParametersList();
        }

        Match(TokenType.CloseParenthesis);
        Block block = ParseBlock();

        return new(returnType, identifier, arguments, block);
    }

    /// <summary>
    /// return_type = "int" | "void" ;
    /// </summary>
    private Type ParseReturnType()
    {
        Token token = PeekNextToken();
        Type type = token.Type switch
        {
            TokenType.Void => Type.Void,
            TokenType.Int => Type.Int,
            _ => throw new SyntaxException(GetUnexpectedLexemeMessage([TokenType.Void, TokenType.Int], token)),
        };
        _tokens.Dequeue();

        return type;
    }

    private string ParseIdentifier()
    {
        Token token = PeekNextToken();
        Match(TokenType.Identifier);

        return token.Value!;
    }

    /// <summary>
    /// parameters_list = parameter_declaration "," parameters_list | parameter_declaration ;
    /// </summary>
    private List<ParameterDeclaration> ParseParametersList()
    {
        List<ParameterDeclaration> parameters = new();
        parameters.Add(ParseParameterDeclaration());
        while (PeekNextToken().Type == TokenType.Comma)
        {
            _tokens.Dequeue();
            parameters.Add(ParseParameterDeclaration());
        }

        return parameters;
    }

    /// <summary>
    /// parameter_declaration = variable_type, identifier ;
    /// </summary>
    private ParameterDeclaration ParseParameterDeclaration()
    {
        Type type = ParseVariableType();
        Token name = PeekNextToken();
        Match(TokenType.Identifier);

        return new(type, name.Value!);
    }

    /// <summary>
    /// block = "{", { statement },  "}" ;
    /// </summary>
    private Block ParseBlock()
    {
        Match(TokenType.OpenBrace);

        List<Statement> statements = new();
        while (_tokens.TryPeek(out Token token) && token.Type != TokenType.CloseBrace)
        {
            Statement? statement = ParseStatement();
            if (statement != null)
            {
                statements.Add(statement);
            }
        }

        Match(TokenType.CloseBrace);

        return new(statements);
    }

    /// <summary>
    /// statement = declaration_statement | embedded_statement ;
    /// </summary>
    private Statement? ParseStatement()
    {
        return PeekNextToken().Type switch
        {
            TokenType.Int => ParseDeclarationStatement(),
            _ => ParseEmbeddedStatement(),
        };
    }

    /// <summary>
    /// declaration_statement = variable_type, identifier, "=", expression, ";" ;
    /// </summary>
    private DeclarationStatement ParseDeclarationStatement()
    {
        Type type = ParseVariableType();
        string identifier = ParseIdentifier();
        Match(TokenType.Assign);
        Expression ex = ParseExpression();
        Match(TokenType.Semicolon);

        return new DeclarationStatement(new(type, identifier, ex));
    }

    /// <summary>
    /// variable_type = "int" ;
    /// </summary>
    private Type ParseVariableType()
    {
        Match(TokenType.Int);
        return Type.Int;
    }

    /// <summary>
    /// embedded_statement = block | empty_statement | expression_statement | return_statement ;
    /// </summary>
    private Statement? ParseEmbeddedStatement()
    {
        return PeekNextToken().Type switch
        {
            TokenType.OpenBrace => ParseBlock(),
            TokenType.Semicolon => ParseEmptyStatement(),
            TokenType.Return => ParseReturnStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    /// <summary>
    /// empty_statement = ";" ;
    /// </summary>
    private Statement? ParseEmptyStatement()
    {
        Match(TokenType.Semicolon);
        return null;
    }

    /// <summary>
    /// return_statement = "return", [ expression ], ";" ;
    /// </summary>
    private ReturnStatement ParseReturnStatement()
    {
        Match(TokenType.Return);
        Expression? expression = null;
        if (PeekNextToken().Type != TokenType.Semicolon)
        {
            expression = ParseExpression();
        }

        Match(TokenType.Semicolon);

        return new(expression);
    }

    /// <summary>
    /// expression_statement = statement_expression, ";" ;
    /// </summary>
    private ExpressionStatement ParseExpressionStatement()
    {
        Expression ex = ParseStatementExpression();
        Match(TokenType.Semicolon);
        return new(ex);
    }

    /// <summary>
    /// statement_expression = identifier, function_call_arguments | identifier, assignment_right_side ;
    /// </summary>
    private Expression ParseStatementExpression()
    {
        Token identifier = PeekNextToken();
        Match(TokenType.Identifier);

        Token token = PeekNextToken();
        return token.Type switch
        {
            TokenType.OpenParenthesis => new FunctionCallExpression(identifier.Value!, ParseFunctionCallArguments()),
            TokenType.Assign => new AssignmentExpression(
                new VariableAccessExpression(identifier.Value!),
                ParseAssignmentRightSide()),
            _ => throw new SyntaxException(
                GetUnexpectedLexemeMessage([TokenType.OpenParenthesis, TokenType.Assign], token)),
        };
    }

    /// <summary>
    /// function_call_arguments = "(", [ arguments_list ], ")" ;
    /// </summary>
    private List<Expression> ParseFunctionCallArguments()
    {
        Match(TokenType.OpenParenthesis);
        List<Expression> arguments = new();
        if (PeekNextToken().Type != TokenType.CloseParenthesis)
        {
            arguments = ParseArgumentsList();
        }

        Match(TokenType.CloseParenthesis);

        return arguments;
    }

    /// <summary>
    ///  assignment_right_side = "=", expression ;
    /// </summary>
    private Expression ParseAssignmentRightSide()
    {
        Match(TokenType.Assign);
        return ParseExpression();
    }

    /// <summary>
    /// arguments_list = expression, ",", arguments_list | expression ;
    /// </summary>
    private List<Expression> ParseArgumentsList()
    {
        List<Expression> arguments = new();
        arguments.Add(ParseExpression());
        while (PeekNextToken().Type == TokenType.Comma)
        {
            Match(TokenType.Comma);
            arguments.Add(ParseExpression());
        }

        return arguments;
    }

    /// <summary>
    /// expression = assignment_expression ;
    /// </summary>
    private Expression ParseExpression()
    {
        return ParseAssignmentExpression();
    }

    /// <summary>
    /// assignment_expression = additive_expression, [ "=", assignment_expression ] ;
    /// </summary>
    private Expression ParseAssignmentExpression()
    {
        Expression expression = ParseAdditiveExpression();
        if (PeekNextToken().Type != TokenType.Assign)
        {
            return expression;
        }

        _tokens.Dequeue();
        return new AssignmentExpression(expression, ParseAssignmentExpression());
    }

    /// <summary>
    /// additive_expression = multiplicative_expression, { ( "+" | "-" ), multiplicative_expression } ;
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        Expression expression = ParseMultiplicativeExpression();
        while (PeekNextToken().Type is TokenType.Plus or TokenType.Minus)
        {
            Token token = _tokens.Dequeue();
            BinaryOperation op = token.Type == TokenType.Plus
                ? BinaryOperation.Add
                : BinaryOperation.Sub;

            expression = new BinaryOperationExpression(expression, op, ParseMultiplicativeExpression());
        }

        return expression;
    }

    /// <summary>
    /// multiplicative_expression = exponentiation_expression, { ( "*" | "/" | "%" ), exponentiation_expression } ;
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        Expression ex = ParseExponentiationExpression();
        while (PeekNextToken().Type is TokenType.Multiply or TokenType.Divide or TokenType.Percent)
        {
            Token token = _tokens.Dequeue();

            BinaryOperation op = token.Type switch
            {
                TokenType.Multiply => BinaryOperation.Multiply,
                TokenType.Divide => BinaryOperation.Divide,
                _ => BinaryOperation.DivWithRemainder,
            };

            ex = new BinaryOperationExpression(ex, op, ParseExponentiationExpression());
        }

        return ex;
    }

    /// <summary>
    /// exponentiation_expression = unary_expression, [ "^", exponentiation_expression ] ;
    /// </summary>
    private Expression ParseExponentiationExpression()
    {
        Expression expression = ParseUnaryExpression();
        if (PeekNextToken().Type != TokenType.Caret)
        {
            return expression;
        }

        _tokens.Dequeue();
        return new BinaryOperationExpression(expression, BinaryOperation.Exponent, ParseExponentiationExpression());
    }

    /// <summary>
    /// unary_expression = "-", unary_expression | primary_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        if (PeekNextToken().Type != TokenType.Minus)
        {
            return ParsePrimaryExpression();
        }

        _tokens.Dequeue();
        return new UnaryMinusExpression(ParseUnaryExpression());
    }

    /// <summary>
    /// primary_expression = int_literal | name_expression | "(", expression, ")" ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        Token token = PeekNextToken();
        switch (token.Type)
        {
            case TokenType.IntLiteral:
                _tokens.Dequeue();
                return new LiteralExpression(int.Parse(token.Value!));
            case TokenType.Identifier:
                return ParseNameExpression();
            case TokenType.OpenParenthesis:
                _tokens.Dequeue();
                Expression ex = ParseExpression();
                Match(TokenType.CloseParenthesis);
                return ex;
            default:
                throw new SyntaxException(
                    GetUnexpectedLexemeMessage(
                        [TokenType.IntLiteral, TokenType.Identifier, TokenType.OpenParenthesis],
                        token));
        }
    }

    /// <summary>
    /// name_expression = identifier, function_call_arguments | identifier ;
    /// </summary>
    private Expression ParseNameExpression()
    {
        Token token = PeekNextToken();
        Match(TokenType.Identifier);
        if (PeekNextToken().Type == TokenType.OpenParenthesis)
        {
            return new FunctionCallExpression(token.Value!, ParseFunctionCallArguments());
        }

        return new VariableAccessExpression(token.Value!);
    }

    private void Match(TokenType type)
    {
        if (!_tokens.TryDequeue(out Token token))
        {
            throw new SyntaxException(
                $"Ожидались лексемы: {type}, встречен конец файла");
        }

        if (token.Type != type)
        {
            throw new SyntaxException(GetUnexpectedLexemeMessage([type], token));
        }
    }

    private Token PeekNextToken()
    {
        return _tokens.TryPeek(out Token token)
            ? token
            : throw new SyntaxException("Ожидалась лексема, встречен конец файла");
    }

    private string GetUnexpectedLexemeMessage(List<TokenType> expected, Token actual)
    {
        StringBuilder sb = new($"Строка {actual.Line}, столбец {actual.Column}: Ожидались лексемы: ");
        foreach (TokenType type in expected)
        {
            sb.Append($"{type}, ");
        }

        sb.Append($"встречена: {actual.Type}");

        return sb.ToString();
    }
}