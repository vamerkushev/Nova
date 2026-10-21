using Nova.Lexemes;
using Nova.VirtualMachine.Instructions;

namespace Nova.Parsing;

/// <summary>
/// Парсер языка Nova.
/// </summary>
public class Parser
{
    private readonly TokenStream _tokens;
    private readonly List<Instruction> _instructions;

    public Parser(string code)
    {
        Lexer lexer = new(code);
        _tokens = new TokenStream(lexer);
        _instructions = [];
    }

    /// <summary>
    /// Разбирает всю программу и возвращает список инструкций для VM.
    /// Правило: program = entry_point, end_of_file ;
    /// </summary>
    public IReadOnlyList<Instruction> ParseProgram()
    {
        ParseEntryPoint();

        Match(TokenType.EndOfFile);

        Emit(new Instruction(InstructionCode.Halt));

        return _instructions;
    }

    /// <summary>
    /// Правило: entry_point = "pulsar", identifier, "(", ")", ":", "vacuum", block ;
    /// </summary>
    private void ParseEntryPoint()
    {
        Match(TokenType.Pulsar);
        MatchIdentifier("bigbang");
        Match(TokenType.OpenParenthesis);
        Match(TokenType.CloseParenthesis);
        Match(TokenType.Colon);
        Match(TokenType.Vacuum);

        ParseBlock();
    }

    /// <summary>
    /// Правило: block = "{", { statement }, "}" ;
    /// </summary>
    private void ParseBlock()
    {
        Match(TokenType.OpenBrace);

        while (_tokens.Peek().Type != TokenType.CloseBrace)
        {
            ParseStatement();
        }

        Match(TokenType.CloseBrace);
    }

    /// <summary>
    /// Правило: statement = output_statement | expression_statement ;
    /// </summary>
    private void ParseStatement()
    {
        TokenType current = _tokens.Peek().Type;

        if (current == TokenType.Transmit || current == TokenType.Transmitln)
        {
            ParseOutputStatement();
        }
        else
        {
            ParseExpressionStatement();
        }
    }

    /// <summary>
    /// Правило: output_statement = ( "transmit" | "transmitln" ), "(", expression, ")", ";" ;
    /// </summary>
    private void ParseOutputStatement()
    {
        bool isLn = _tokens.Peek().Type == TokenType.Transmitln;
        _tokens.Advance();

        Match(TokenType.OpenParenthesis);
        ParseExpression();
        Match(TokenType.CloseParenthesis);
        Match(TokenType.Semicolon);

        Emit(new Instruction(isLn ? InstructionCode.PrintLine : InstructionCode.Print));
    }

    /// <summary>
    /// Правило: expression_statement = expression, ";" ;
    /// </summary>
    private void ParseExpressionStatement()
    {
        ParseExpression();
        Match(TokenType.Semicolon);

        Emit(new Instruction(InstructionCode.Pop));
    }

    /// <summary>
    /// Правило: expression = additive_expression ;
    /// </summary>
    private void ParseExpression()
    {
        ParseAdditiveExpression();
    }

    /// <summary>
    /// Правило: additive_expression = multiplicative_expression, { ( "+" | "-" ), multiplicative_expression } ;
    /// </summary>
    private void ParseAdditiveExpression()
    {
        ParseMultiplicativeExpression();

        while (_tokens.Peek().Type == TokenType.Plus || _tokens.Peek().Type == TokenType.Minus)
        {
            TokenType op = _tokens.Peek().Type;
            _tokens.Advance();

            ParseMultiplicativeExpression();

            Emit(new Instruction(op == TokenType.Plus ? InstructionCode.Add : InstructionCode.Subtract));
        }
    }

    /// <summary>
    /// Правило: multiplicative_expression = unary_expression, { ( "*" | "/" | "%" ), unary_expression } ;
    /// </summary>
    private void ParseMultiplicativeExpression()
    {
        ParseUnaryExpression();

        while (_tokens.Peek().Type == TokenType.Multiply ||
               _tokens.Peek().Type == TokenType.Divide ||
               _tokens.Peek().Type == TokenType.Modulo)
        {
            TokenType op = _tokens.Peek().Type;
            _tokens.Advance();

            ParseUnaryExpression();

            InstructionCode code;
            switch (op)
            {
                case TokenType.Multiply:
                    code = InstructionCode.Multiply;
                    break;
                case TokenType.Divide:
                    code = InstructionCode.Divide;
                    break;
                case TokenType.Modulo:
                    code = InstructionCode.Modulo;
                    break;
                default:
                    throw new ParserException($"Unexpected arithmetic operator {op}");
            }

            Emit(new Instruction(code));
        }
    }

    /// <summary>
    /// Правило: unary_expression = "-", unary_expression | primary_expression ;
    /// </summary>
    private void ParseUnaryExpression()
    {
        if (_tokens.Peek().Type == TokenType.Minus)
        {
            _tokens.Advance();
            ParseUnaryExpression();
            Emit(new Instruction(InstructionCode.Negate));
            return;
        }

        ParsePrimaryExpression();
    }

    /// <summary>
    /// Правило: primary_expression = integer_literal | input_expression | "(", expression, ")" ;
    /// </summary>
    private void ParsePrimaryExpression()
    {
        Token current = _tokens.Peek();

        if (current.Type == TokenType.IntLiteral)
        {
            _tokens.Advance();
            int value = current.Value!.ToInt();
            Emit(new Instruction(InstructionCode.Push, value));
            return;
        }

        if (current.Type == TokenType.ReceiveParticle)
        {
            _tokens.Advance();
            Match(TokenType.OpenParenthesis);
            Match(TokenType.CloseParenthesis);
            Emit(new Instruction(InstructionCode.ReadInt));
            return;
        }

        if (current.Type == TokenType.OpenParenthesis)
        {
            _tokens.Advance();
            ParseExpression();
            Match(TokenType.CloseParenthesis);
            return;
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

    /// <summary>
    /// Добавляет инструкцию в результирующий список байт-кода.
    /// </summary>
    private void Emit(Instruction instruction)
    {
        _instructions.Add(instruction);
    }
}