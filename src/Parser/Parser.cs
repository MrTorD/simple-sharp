using System.Globalization;
using System.Text;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using SimpleSharpLexer;

using Expression = Ast.Expressions.Expression;
using Type = Ast.Declarations.Type;
using UnaryExpression = Ast.Expressions.UnaryExpression;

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
    /// </summary>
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
    /// return_type = "int" | "float" | "bool" | "char" | "string" |
    /// "int array" | "float array" | "bool array" | "char array" | "string array" | "void" ;
    /// </summary>
    private Type ParseReturnType()
    {
        return ParseType(allowVoid: true);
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
        List<ParameterDeclaration> parameters = [ParseParameterDeclaration()];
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
            statements.Add(ParseStatement());
        }

        Match(TokenType.CloseBrace);

        return new(statements);
    }

    /// <summary>
    /// statement = declaration_statement | embedded_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        return PeekNextToken().Type switch
        {
            TokenType.Int or TokenType.Float or TokenType.Bool or TokenType.Char or TokenType.String =>
                ParseDeclarationStatement(),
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
    /// variable_type = "int" | "float" | "bool" | "char" | "string" |
    /// "int array" | "float array" | "bool array" | "char array" | "string array" ;
    /// </summary>
    private Type ParseVariableType()
    {
        return ParseType(allowVoid: false);
    }

    /// <summary>
    /// type = "int" | "float" | "bool" | "char" | "string" |
    /// "int array" | "float array" | "bool array" | "char array" | "string array" | "void" ;
    /// </summary>
    private Type ParseType(bool allowVoid)
    {
        Type type = ParseBaseType(allowVoid);
        if (_tokens.TryPeek(out Token next) && next.Type == TokenType.OpenBracket)
        {
            if (type == Type.Void)
            {
                throw new SyntaxException(
                    $"Строка {next.Line}, столбец {next.Column}: Массив не может иметь тип void");
            }

            _tokens.Dequeue();
            Match(TokenType.CloseBracket);
            type = type.GetArrayType();
        }

        return type;
    }

    /// <summary>
    /// scalar_type = "int" | "float" | "bool" | "char" | "string" | "void" ;
    /// </summary>
    private Type ParseBaseType(bool allowVoid)
    {
        Token token = PeekNextToken();
        Type? type = token.Type switch
        {
            TokenType.Void when allowVoid => Type.Void,
            TokenType.Int => Type.Int,
            TokenType.Float => Type.Float,
            TokenType.Bool => Type.Bool,
            TokenType.Char => Type.Char,
            TokenType.String => Type.String,
            _ => null,
        };

        if (type is null)
        {
            TokenType[] expected = allowVoid
                ? [TokenType.Void, TokenType.Int, TokenType.Float, TokenType.Bool, TokenType.Char, TokenType.String]
                : [TokenType.Int, TokenType.Float, TokenType.Bool, TokenType.Char, TokenType.String];
            throw new SyntaxException(GetUnexpectedLexemeMessage(expected, token));
        }

        _tokens.Dequeue();

        return type.Value;
    }

    /// <summary>
    /// embedded_statement = block | if_statement | while_statement | for_statement | break_statement | continue_statement | expression_statement | return_statement ;
    /// </summary>
    private Statement ParseEmbeddedStatement()
    {
        return PeekNextToken().Type switch
        {
            TokenType.OpenBrace => ParseBlock(),
            TokenType.If => ParseIfStatement(),
            TokenType.While => ParseWhileStatement(),
            TokenType.For => ParseForStatement(),
            TokenType.Break => ParseBreakStatement(),
            TokenType.Continue => ParseContinueStatement(),
            TokenType.Return => ParseReturnStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    /// <summary>
    /// if_statement = "if", "(", expression, ")", embedded_statement, [ "else", embedded_statement ] ;
    /// </summary>
    private IfStatement ParseIfStatement()
    {
        Match(TokenType.If);
        Match(TokenType.OpenParenthesis);
        Expression condition = ParseExpression();
        Match(TokenType.CloseParenthesis);
        Statement thenBranch = ParseEmbeddedStatement();
        if (PeekNextToken().Type != TokenType.Else)
        {
            return new(condition, thenBranch);
        }

        Match(TokenType.Else);
        Statement elseBranch = ParseEmbeddedStatement();

        return new(condition, thenBranch, elseBranch);
    }

    /// <summary>
    /// while_statement = "while", "(", expression, ")", embedded_statement ;
    /// </summary>
    private Statement ParseWhileStatement()
    {
        Match(TokenType.While);
        Match(TokenType.OpenParenthesis);
        Expression condition = ParseExpression();
        Match(TokenType.CloseParenthesis);
        Statement body = ParseEmbeddedStatement();

        return new WhileStatement(condition, body);
    }

    /// <summary>
    /// for_statement = "for", "(", declaration_statement, expression, ";", expression_statement, ")", embedded_statement ;
    /// </summary>
    private Statement ParseForStatement()
    {
        Match(TokenType.For);
        Match(TokenType.OpenParenthesis);
        DeclarationStatement iterator = ParseDeclarationStatement();
        Expression condition = ParseExpression();
        Match(TokenType.Semicolon);
        ExpressionStatement step = ParseExpressionStatement();
        Match(TokenType.CloseParenthesis);
        Statement body = ParseEmbeddedStatement();

        return new ForStatement(iterator, condition, step, body);
    }

    /// <summary>
    /// break_statement = "break", ";" ;
    /// </summary>
    private BreakStatement ParseBreakStatement()
    {
        Match(TokenType.Break);
        Match(TokenType.Semicolon);

        return new BreakStatement();
    }

    /// <summary>
    /// continue_statement = "continue", ";" ;
    /// </summary>
    private ContinueStatement ParseContinueStatement()
    {
        Match(TokenType.Continue);
        Match(TokenType.Semicolon);

        return new ContinueStatement();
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
    /// statement_expression = identifier, function_call_arguments | identifier |
    /// (function_call_arguments | identifier, "[", expression, "]"), assignment_right_side ;
    /// </summary>
    private Expression ParseStatementExpression()
    {
        Token identifier = PeekNextToken();
        Match(TokenType.Identifier);

        if (PeekNextToken().Type == TokenType.OpenParenthesis)
        {
            return new FunctionCallExpression(identifier.Value!, ParseFunctionCallArguments());
        }

        Expression target = new VariableAccessExpression(identifier.Value!);
        while (PeekNextToken().Type == TokenType.OpenBracket)
        {
            target = ParseIndexExpression(target);
        }

        Token token = PeekNextToken();
        if (token.Type == TokenType.Assign)
        {
            return new AssignmentExpression(target, ParseAssignmentRightSide());
        }

        throw new SyntaxException(
            GetUnexpectedLexemeMessage([TokenType.OpenParenthesis, TokenType.Assign], token));
    }

    /// <summary>
    /// index_expression = "[", expression, "]" ;
    /// </summary>
    private IndexExpression ParseIndexExpression(Expression target)
    {
        Match(TokenType.OpenBracket);
        Expression index = ParseExpression();
        Match(TokenType.CloseBracket);

        return new IndexExpression(target, index);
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
    /// assignment_right_side = "=", expression ;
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
        List<Expression> arguments = [ParseExpression()];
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
    /// assignment_expression = logical_or_expression, [ "=", assignment_expression ] ;
    /// </summary>
    private Expression ParseAssignmentExpression()
    {
        Expression expression = ParseLogicalOrExpression();
        if (PeekNextToken().Type != TokenType.Assign)
        {
            return expression;
        }

        _tokens.Dequeue();
        return new AssignmentExpression(expression, ParseAssignmentExpression());
    }

    /// <summary>
    /// logical_or_expression = logical_and_expression, { "||", logical_and_expression } ;
    /// </summary>
    private Expression ParseLogicalOrExpression()
    {
        Expression expression = ParseLogicalAndExpression();
        while (PeekNextToken().Type == TokenType.Or)
        {
            _tokens.Dequeue();
            expression = new BinaryOperationExpression(expression, BinaryOperation.Or, ParseLogicalAndExpression());
        }

        return expression;
    }

    /// <summary>
    /// logical_and_expression = relational_expression, { "&&", relational_expression } ;
    /// </summary>
    private Expression ParseLogicalAndExpression()
    {
        Expression expression = ParseRelationalExpression();
        while (PeekNextToken().Type == TokenType.And)
        {
            _tokens.Dequeue();
            expression = new BinaryOperationExpression(expression, BinaryOperation.And, ParseRelationalExpression());
        }

        return expression;
    }

    /// <summary>
    /// relational_expression = additive_expression, { ("==" | "!=" | "&lt;" | ">" | "&lt;=" | ">=" ), additive_expression } ;
    /// </summary>
    private Expression ParseRelationalExpression()
    {
        Expression expression = ParseAdditiveExpression();

        while (PeekNextToken().Type is TokenType.Equals or TokenType.NotEquals or TokenType.Less or TokenType.Greater
               or TokenType.LessOrEquals or TokenType.GreaterOrEquals)
        {
            BinaryOperation op = _tokens.Dequeue().Type switch
            {
                TokenType.Equals => BinaryOperation.Equal,
                TokenType.NotEquals => BinaryOperation.NotEqual,
                TokenType.Less => BinaryOperation.LessThan,
                TokenType.Greater => BinaryOperation.GreaterThan,
                TokenType.LessOrEquals => BinaryOperation.LessThanOrEqual,
                _ => BinaryOperation.GreaterThanOrEqual,
            };

            expression = new BinaryOperationExpression(expression, op, ParseAdditiveExpression());
        }

        return expression;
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
    /// unary_expression = ("-" | "!"), unary_expression | postfix_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        UnaryOperation? operation = PeekNextToken().Type switch
        {
            TokenType.Minus => UnaryOperation.Minus,
            TokenType.Not => UnaryOperation.Not,
            _ => null,
        };

        if (operation is null)
        {
            return ParsePostfixExpression();
        }

        _tokens.Dequeue();

        return new UnaryExpression(operation.Value, ParseUnaryExpression());
    }

    /// <summary>
    /// postfix_expression = primary_expression, ( "[", expression, "]" ) | ( ".", "Length" ) ;
    /// </summary>
    private Expression ParsePostfixExpression()
    {
        const string lengthProperty = "Length";

        Expression expression = ParsePrimaryExpression();
        while (true)
        {
            Token token = PeekNextToken();
            if (token.Type == TokenType.OpenBracket)
            {
                expression = ParseIndexExpression(expression);
                continue;
            }

            if (token.Type == TokenType.Point)
            {
                _tokens.Dequeue();
                Token property = PeekNextToken();
                if (property.Type != TokenType.Identifier || property.Value != lengthProperty)
                {
                    throw new SyntaxException(
                        $"Строка {property.Line}, столбец {property.Column}: Поддерживается только свойство {lengthProperty}");
                }

                _tokens.Dequeue();
                expression = new LengthExpression(expression);
                continue;
            }

            return expression;
        }
    }

    /// <summary>
    /// primary_expression = ( int_literal | bool_literal | float_literal | char_literal | string_literal
    ///     | array_literal | new_array_expression ) | name_expression | "(", expression, ")" ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        Token token = PeekNextToken();
        switch (token.Type)
        {
            case TokenType.IntLiteral:
                _tokens.Dequeue();
                return new LiteralExpression(int.Parse(token.Value!));
            case TokenType.True:
            case TokenType.False:
                _tokens.Dequeue();
                return new LiteralExpression(token.Type == TokenType.True);
            case TokenType.FloatLiteral:
                _tokens.Dequeue();
                return new LiteralExpression(
                    float.Parse(
                        token.Value!,
                        NumberStyles.None | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture));
            case TokenType.CharLiteral:
                _tokens.Dequeue();
                return new LiteralExpression(token.Value![0]);
            case TokenType.StringLiteral:
                _tokens.Dequeue();
                return new LiteralExpression(token.Value ?? string.Empty);
            case TokenType.Identifier:
                return ParseNameExpression();
            case TokenType.New:
                return ParseNewArrayExpression();
            case TokenType.OpenBrace:
                return ParseArrayLiteralExpression();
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
    /// array_literal = "{", [ expression, { ",", expression } ], "}" ;
    /// </summary>
    private Expression ParseArrayLiteralExpression()
    {
        Match(TokenType.OpenBrace);
        List<Expression> elements = new();

        // Считаем все выражения перечисляемыми элементами массива через запятую до тех пор,
        // пока не встретим закрывающую квадратную скобку
        if (PeekNextToken().Type != TokenType.CloseBrace)
        {
            elements.Add(ParseExpression());
            while (PeekNextToken().Type == TokenType.Comma)
            {
                _tokens.Dequeue();
                elements.Add(ParseExpression());
            }
        }

        Match(TokenType.CloseBrace);

        return new ArrayLiteralExpression(elements);
    }

    /// <summary>
    /// new_array_expression = "new", scalar_type, "[", expression, "]" ;
    /// </summary>
    private Expression ParseNewArrayExpression()
    {
        Match(TokenType.New);
        Type elementType = ParseBaseType(allowVoid: false);
        Match(TokenType.OpenBracket);
        Expression size = ParseExpression();
        Match(TokenType.CloseBracket);

        return new NewArrayExpression(elementType, size);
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

    private static string GetUnexpectedLexemeMessage(TokenType[] expected, Token actual)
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