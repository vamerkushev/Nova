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
    /// </summary>
    public Program ParseProgram()
    {
        List<Declaration> declarations = ParseDeclarations(out bool hasEntryPoint);
        Match(TokenType.EndOfFile);
        if (!hasEntryPoint)
        {
            throw new ParserException($"Missing entry point '{Program.EntryPointName}'");
        }

        return new Program(declarations);
    }

    private List<Declaration> ParseDeclarations(out bool hasEntryPoint)
    {
        List<Declaration> declarations = [];
        hasEntryPoint = false;
        while (_tokens.Peek().Type is TokenType.Pulsar or TokenType.Particle)
        {
            Declaration declaration = _tokens.Peek().Type == TokenType.Particle
                ? ParseVariableDeclaration()
                : ParseFunctionDeclaration();
            if (declaration is FunctionDeclaration { Name: Program.EntryPointName })
            {
                if (hasEntryPoint)
                {
                    throw new ParserException($"Duplicate entry point '{Program.EntryPointName}'");
                }

                hasEntryPoint = true;
            }

            declarations.Add(declaration);
        }

        if (declarations.Count == 0)
        {
            throw new ParserException("Expected token Pulsar", _tokens.Peek());
        }

        return declarations;
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        Match(TokenType.Pulsar);
        string name = Match(TokenType.Identifier).Value!.ToString();
        Match(TokenType.OpenParenthesis);
        List<ParameterDeclaration> parameters = [];
        if (name != Program.EntryPointName && _tokens.Peek().Type != TokenType.CloseParenthesis)
        {
            do
            {
                parameters.Add(new ParameterDeclaration(ParseTypedName()));
            }
            while (TryMatch(TokenType.Comma));
        }

        Match(TokenType.CloseParenthesis);
        Match(TokenType.Colon);
        bool returnsValue = name != Program.EntryPointName && TryMatch(TokenType.Quantum);
        if (!returnsValue)
        {
            Match(TokenType.Vacuum);
        }

        return new FunctionDeclaration(name, parameters, returnsValue, ParseBlock());
    }

    private VariableDeclaration ParseVariableDeclaration()
    {
        Match(TokenType.Particle);
        string name = ParseTypedName();
        Expression? initValue = TryMatch(TokenType.Assign) ? ParseExpression() : null;
        Match(TokenType.Semicolon);
        return new VariableDeclaration(name, initValue);
    }

    private string ParseTypedName()
    {
        string name = Match(TokenType.Identifier).Value!.ToString();
        Match(TokenType.Colon);
        Match(TokenType.Quantum);
        return name;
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
    /// Правило: statement = variable_declaration | return_statement | output_statement | expression_or_assignment_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        TokenType current = _tokens.Peek().Type;

        if (current == TokenType.Transmit || current == TokenType.Transmitln)
        {
            return ParseOutputStatement();
        }

        if (current == TokenType.Particle)
        {
            return ParseVariableDeclaration();
        }

        if (TryMatch(TokenType.Pulse))
        {
            Expression? result = _tokens.Peek().Type == TokenType.Semicolon ? null : ParseExpression();
            Match(TokenType.Semicolon);
            return new ReturnStatement(result);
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
    /// Правило: expression_or_assignment_statement = expression, [ "=", expression ], ";" ;
    /// </summary>
    private Statement ParseExpressionStatement()
    {
        Token first = _tokens.Peek();
        Expression value = ParseExpression();
        if (_tokens.Peek().Type == TokenType.Assign)
        {
            if (first.Type != TokenType.Identifier || value is not VariableAccessExpression variable)
            {
                throw new ParserException("Expected variable name before assignment", _tokens.Peek());
            }

            _tokens.Advance();
            Expression right = ParseExpression();
            Match(TokenType.Semicolon);
            return new AssignmentStatement(variable.Name, right);
        }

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
    /// Правило: primary_expression = integer_literal | input_expression | identifier_expression | "(", expression, ")" ;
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

        if (current.Type == TokenType.Identifier)
        {
            return ParseIdentifierExpression();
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

    private Expression ParseIdentifierExpression()
    {
        string name = Match(TokenType.Identifier).Value!.ToString();
        if (!TryMatch(TokenType.OpenParenthesis))
        {
            return new VariableAccessExpression(name);
        }

        List<Expression> arguments = [];
        if (_tokens.Peek().Type != TokenType.CloseParenthesis)
        {
            do
            {
                arguments.Add(ParseExpression());
            }
            while (TryMatch(TokenType.Comma));
        }

        Match(TokenType.CloseParenthesis);
        return new CallExpression(name, arguments);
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

    private bool TryMatch(TokenType type)
    {
        if (_tokens.Peek().Type != type)
        {
            return false;
        }

        _tokens.Advance();
        return true;
    }
}