using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;
using Nova.Lexemes;

namespace Nova.Parsing;

/// <summary>
/// Парсер языка Nova.
/// </summary>
public class Parser
{
    private readonly TokenStream _tokens;

    public Parser(string code)
    {
        Lexer lexer = new(code);
        _tokens = new TokenStream(lexer);
    }

    /// <summary>
    /// Разбирает всю программу и возвращает её синтаксическое дерево.
    /// Правило: program = entry_point, end_of_file ;
    /// </summary>
    public Program ParseProgram()
    {
        FunctionDeclaration entryPoint = ParseEntryPoint();

        Match(TokenType.EndOfFile);

        return new Program([entryPoint]);
    }

    /// <summary>
    /// Правило: entry_point = "pulsar", identifier, "(", ")", ":", "vacuum", block ;
    /// </summary>
    private FunctionDeclaration ParseEntryPoint()
    {
        Match(TokenType.Pulsar);
        MatchIdentifier("bigbang");
        Match(TokenType.OpenParenthesis);
        Match(TokenType.CloseParenthesis);
        Match(TokenType.Colon);
        Match(TokenType.Vacuum);

        return new FunctionDeclaration("bigbang", [], returnsValue: false, ParseBlock());
    }

    /// <summary>
    /// Правило: block = "{", { statement }, "}" ;
    /// </summary>
    private BlockStatement ParseBlock()
    {
        Match(TokenType.OpenBrace);

        List<Statement> statements = [];
        while (_tokens.Peek().Type != TokenType.CloseBrace)
        {
            statements.Add(ParseStatement());
        }

        Match(TokenType.CloseBrace);
        return new BlockStatement(statements);
    }

    /// <summary>
    /// Правило: statement = output_statement | expression_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        TokenType current = _tokens.Peek().Type;

        if (current == TokenType.Transmit || current == TokenType.Transmitln)
        {
            return ParseOutputStatement();
        }

        return ParseExpressionStatement();
    }

    /// <summary>
    /// Правило: output_statement = ( "transmit" | "transmitln" ), "(", expression, ")", ";" ;
    /// </summary>
    private OutputStatement ParseOutputStatement()
    {
        OutputKind kind = _tokens.Peek().Type == TokenType.Transmitln ? OutputKind.Transmitln : OutputKind.Transmit;
        _tokens.Advance();

        Match(TokenType.OpenParenthesis);
        Expression value = ParseExpression();
        Match(TokenType.CloseParenthesis);
        Match(TokenType.Semicolon);

        return new OutputStatement(kind, value);
    }

    /// <summary>
    /// Правило: expression_statement = expression, ";" ;
    /// </summary>
    private ExpressionStatement ParseExpressionStatement()
    {
        Expression value = ParseExpression();
        Match(TokenType.Semicolon);

        return new ExpressionStatement(value);
    }

    /// <summary>
    /// Правило: expression = additive_expression ;
    /// </summary>
    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    /// <summary>
    /// Правило: additive_expression = multiplicative_expression, { ( "+" | "-" ), multiplicative_expression } ;
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();

        while (_tokens.Peek().Type == TokenType.Plus || _tokens.Peek().Type == TokenType.Minus)
        {
            TokenType op = _tokens.Peek().Type;
            _tokens.Advance();

            BinaryOperator operation = op == TokenType.Plus ? BinaryOperator.Add : BinaryOperator.Subtract;
            left = new BinaryExpression(left, operation, ParseMultiplicativeExpression());
        }

        return left;
    }

    /// <summary>
    /// Правило: multiplicative_expression = unary_expression, { ( "*" | "/" | "%" ), unary_expression } ;
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();

        while (_tokens.Peek().Type == TokenType.Multiply ||
               _tokens.Peek().Type == TokenType.Divide ||
               _tokens.Peek().Type == TokenType.Modulo)
        {
            TokenType op = _tokens.Peek().Type;
            _tokens.Advance();

            BinaryOperator operation = op switch
            {
                TokenType.Multiply => BinaryOperator.Multiply,
                TokenType.Divide => BinaryOperator.Divide,
                TokenType.Modulo => BinaryOperator.Modulo,
                _ => throw new ParserException($"Unexpected arithmetic operator {op}"),
            };
            left = new BinaryExpression(left, operation, ParseUnaryExpression());
        }

        return left;
    }

    /// <summary>
    /// Правило: unary_expression = "-", unary_expression | primary_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        if (_tokens.Peek().Type == TokenType.Minus)
        {
            _tokens.Advance();
            return new UnaryExpression(ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    /// <summary>
    /// Правило: primary_expression = integer_literal | input_expression | "(", expression, ")" ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        Token current = _tokens.Peek();

        if (current.Type == TokenType.IntLiteral)
        {
            _tokens.Advance();
            int value = current.Value!.ToInt();
            return new IntegerLiteral(value);
        }

        if (current.Type == TokenType.ReceiveParticle)
        {
            _tokens.Advance();
            Match(TokenType.OpenParenthesis);
            Match(TokenType.CloseParenthesis);
            return new InputExpression();
        }

        if (current.Type == TokenType.OpenParenthesis)
        {
            _tokens.Advance();
            Expression expression = ParseExpression();
            Match(TokenType.CloseParenthesis);
            return expression;
        }

        throw new ParserException("Expected expression", current);
    }

    /// <summary>
    /// Читает ожидаемую лексему либо бросает исключение, если встретит иную лексему.
    /// </summary>
    private Token Match(TokenType expected)
    {
        Token token = _tokens.Peek();
        if (token.Type != expected)
        {
            throw new ParserException($"Expected token {expected}", token);
        }

        _tokens.Advance();
        return token;
    }

    /// <summary>
    /// Проверяет, что текущий токен — идентификатор с ожидаемым именем.
    /// </summary>
    private void MatchIdentifier(string expectedName)
    {
        Token token = _tokens.Peek();
        if (token.Type != TokenType.Identifier || token.Value?.ToString() != expectedName)
        {
            throw new ParserException($"Expected identifier '{expectedName}'", token);
        }

        _tokens.Advance();
    }
}