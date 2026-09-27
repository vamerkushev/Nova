using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class LexerTests
{
    [Fact]
    public void Eof_On_Empty_Input()
    {
        Lexer lexer = new Lexer("");

        Assert.Equal(TokenType.EndOfFile, lexer.ParseToken().Type);
    }

    [Fact]
    public void Eof_On_Not_Empty_Input()
    {
        Lexer lexer = new Lexer("abc");

        Assert.NotEqual(TokenType.EndOfFile, lexer.ParseToken().Type);
    }

    [Fact]
    public void Eof_On_Whitespaces_Input()
    {
        Lexer lexer = new Lexer("   \t\n\r  ");

        Assert.Equal(TokenType.EndOfFile, lexer.ParseToken().Type);
    }

    [Fact]
    public void Skip_Whitespaces_Parse_Token()
    {
        Lexer lexer = new Lexer("   \t\n\r  pulsar");

        Assert.Equal(TokenType.Pulsar, lexer.ParseToken().Type);
    }

    [Fact]
    public void Skips_Comment_On_Line_Parse_Token()
    {
        Lexer lexer = new Lexer("// comment\npulsar");

        Assert.Equal(TokenType.Pulsar, lexer.ParseToken().Type);
    }

    [Fact]
    public void Skips_Comment_Not_Parse_Token()
    {
        Lexer lexer = new Lexer("// comment pulsar");

        Assert.Equal(TokenType.EndOfFile, lexer.ParseToken().Type);
    }

    [Fact]
    public void Skips_Comment_In_Comment()
    {
        Lexer lexer = new Lexer("// comment // comment pulsar");

        Assert.Equal(TokenType.EndOfFile, lexer.ParseToken().Type);
    }

    [Fact]
    public void Skips_Multiple_Comments_And_Whitespaces()
    {
        Lexer lexer = new Lexer("// first\n  // second\n  \n  pulsar");

        Assert.Equal(TokenType.Pulsar, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Identifier()
    {
        Lexer lexer = new Lexer("var");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("var", token.Value!.ToString());
    }

    [Fact]
    public void Identifier_With_Digits()
    {
        Lexer lexer = new Lexer("var_123");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("var_123", token.Value!.ToString());
    }

    [Fact]
    public void Identifier_Starting_Underscore()
    {
        Lexer lexer = new Lexer("_var");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("_var", token.Value!.ToString());
    }

    [Fact]
    public void Parse_Token_Pulsar()
    {
        Lexer lexer = new Lexer("pulsar");

        Assert.Equal(TokenType.Pulsar, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Particle()
    {
        Lexer lexer = new Lexer("particle");

        Assert.Equal(TokenType.Particle, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Galaxy()
    {
        Lexer lexer = new Lexer("galaxy");

        Assert.Equal(TokenType.Galaxy, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Observe()
    {
        Lexer lexer = new Lexer("observe");

        Assert.Equal(TokenType.Observe, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Ignore()
    {
        Lexer lexer = new Lexer("ignore");

        Assert.Equal(TokenType.Ignore, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Spin()
    {
        Lexer lexer = new Lexer("spin");

        Assert.Equal(TokenType.Spin, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Escape()
    {
        Lexer lexer = new Lexer("escape");

        Assert.Equal(TokenType.Escape, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Warp()
    {
        Lexer lexer = new Lexer("warp");

        Assert.Equal(TokenType.Warp, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Pulse()
    {
        Lexer lexer = new Lexer("pulse");

        Assert.Equal(TokenType.Pulse, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Quantum()
    {
        Lexer lexer = new Lexer("quantum");

        Assert.Equal(TokenType.Quantum, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Dipole()
    {
        Lexer lexer = new Lexer("dipole");

        Assert.Equal(TokenType.Dipole, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Wave()
    {
        Lexer lexer = new Lexer("wave");

        Assert.Equal(TokenType.Wave, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Vacuum()
    {
        Lexer lexer = new Lexer("vacuum");

        Assert.Equal(TokenType.Vacuum, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Matter()
    {
        Lexer lexer = new Lexer("matter");

        Assert.Equal(TokenType.Matter, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Antimatter()
    {
        Lexer lexer = new Lexer("antimatter");

        Assert.Equal(TokenType.Antimatter, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Transmit()
    {
        Lexer lexer = new Lexer("transmit");

        Assert.Equal(TokenType.Transmit, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Transmitln()
    {
        Lexer lexer = new Lexer("transmitln");

        Assert.Equal(TokenType.Transmitln, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Receive_Particle()
    {
        Lexer lexer = new Lexer("receiveParticle");

        Assert.Equal(TokenType.ReceiveParticle, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Token_Magnitude()
    {
        Lexer lexer = new Lexer("magnitude");

        Assert.Equal(TokenType.Magnitude, lexer.ParseToken().Type);
    }

    [Fact]
    public void Parse_Digit()
    {
        Lexer lexer = new Lexer("0");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal(0, token.Value!.ToInt());
    }

    [Fact]
    public void Parse_Number()
    {
        Lexer lexer = new Lexer("12345");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal(12345, token.Value!.ToInt());
    }

    [Fact]
    public void First_Zero_Number()
    {
        Lexer lexer = new Lexer("015");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumber, token.Type);
        Assert.Equal("015", token.Value!.ToString());
    }

    [Fact]
    public void Number_Followed_By_Identifier()
    {
        Lexer lexer = new Lexer("123abc");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumber, token.Type);
        Assert.Equal("123abc", token.Value!.ToString());
    }

    [Fact]
    public void Number_Followed_By_Underscore()
    {
        Lexer lexer = new Lexer("123_");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumber, token.Type);
        Assert.Equal("123_", token.Value!.ToString());
    }

    [Fact]
    public void Overflow_Int()
    {
        Lexer lexer = new Lexer("9999999999999");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumber, token.Type);
    }

    [Fact]
    public void Max_Int_Value()
    {
        Lexer lexer = new Lexer("2147483647");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal(int.MaxValue, token.Value!.ToInt());
    }

    [Fact]
    public void Empty_String()
    {
        Lexer lexer = new Lexer("\"\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("", token.Value!.ToString());
    }

    [Fact]
    public void Parse_String()
    {
        Lexer lexer = new Lexer("\"abc\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("abc", token.Value!.ToString());
    }

    [Fact]
    public void String_With_Spaces()
    {
        Lexer lexer = new Lexer("\"abc def\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("abc def", token.Value!.ToString());
    }

    [Fact]
    public void Escape_Sequence_Newline()
    {
        Lexer lexer = new Lexer("\"\\n\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("\n", token.Value!.ToString());
    }

    [Fact]
    public void Escape_Sequence_Carriage()
    {
        Lexer lexer = new Lexer("\"\\r\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("\r", token.Value!.ToString());
    }

    [Fact]
    public void Escape_Sequence_Tab()
    {
        Lexer lexer = new Lexer("\"\\t\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("\t", token.Value!.ToString());
    }

    [Fact]
    public void Escape_Sequence_Quote()
    {
        Lexer lexer = new Lexer("\"\\\"\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("\"", token.Value!.ToString());
    }

    [Fact]
    public void Escape_Sequence_Backslash()
    {
        Lexer lexer = new Lexer("\"\\\\\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("\\", token.Value!.ToString());
    }

    [Fact]
    public void Multiple_Escapes_In_String()
    {
        Lexer lexer = new Lexer("\"a\\nb\\tc\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal("a\nb\tc", token.Value!.ToString());
    }

    [Fact]
    public void Unknown_Escape_Sequence()
    {
        Lexer lexer = new Lexer("\"\\x\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidEscape, token.Type);
        Assert.Equal("\\x", token.Value!.ToString());
    }

    [Fact]
    public void UnterminatedString()
    {
        Lexer lexer = new Lexer("\"abc");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteString, token.Type);
        Assert.Equal("abc", token.Value!.ToString());
    }

    [Fact]
    public void String_With_Newline_Inside()
    {
        Lexer lexer = new Lexer("\"hel\nlo\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteString, token.Type);
        Assert.Equal("hel", token.Value!.ToString());
    }

    [Fact]
    public void String_With_Carriage_Inside()
    {
        Lexer lexer = new Lexer("\"hel\rlo\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteString, token.Type);
        Assert.Equal("hel", token.Value!.ToString());
    }

    [Fact]
    public void Lexer_Parse_Token_Plus()
    {
        Lexer lexer = new Lexer("+");

        Assert.Equal(TokenType.Plus, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Minus()
    {
        Lexer lexer = new Lexer("-");

        Assert.Equal(TokenType.Minus, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Multiply()
    {
        Lexer lexer = new Lexer("*");

        Assert.Equal(TokenType.Multiply, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Divide()
    {
        Lexer lexer = new Lexer("/");

        Assert.Equal(TokenType.Divide, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Modulo()
    {
        Lexer lexer = new Lexer("%");

        Assert.Equal(TokenType.Modulo, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_OpenParenthesis()
    {
        Lexer lexer = new Lexer("(");

        Assert.Equal(TokenType.OpenParenthesis, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_CloseParenthesis()
    {
        Lexer lexer = new Lexer(")");

        Assert.Equal(TokenType.CloseParenthesis, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_OpenBracket()
    {
        Lexer lexer = new Lexer("[");

        Assert.Equal(TokenType.OpenBracket, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_CloseBracket()
    {
        Lexer lexer = new Lexer("]");

        Assert.Equal(TokenType.CloseBracket, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_OpenBrace()
    {
        Lexer lexer = new Lexer("{");

        Assert.Equal(TokenType.OpenBrace, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_CloseBrace()
    {
        Lexer lexer = new Lexer("}");

        Assert.Equal(TokenType.CloseBrace, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Semicolon()
    {
        Lexer lexer = new Lexer(";");

        Assert.Equal(TokenType.Semicolon, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Dot()
    {
        Lexer lexer = new Lexer(".");

        Assert.Equal(TokenType.Dot, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Comma()
    {
        Lexer lexer = new Lexer(",");

        Assert.Equal(TokenType.Comma, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Colon()
    {
        Lexer lexer = new Lexer(":");

        Assert.Equal(TokenType.Colon, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_LessThan()
    {
        Lexer lexer = new Lexer("<");

        Assert.Equal(TokenType.LessThan, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_LessThanOrEqual()
    {
        Lexer lexer = new Lexer("<=");

        Assert.Equal(TokenType.LessThanOrEqual, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_GreaterThan()
    {
        Lexer lexer = new Lexer(">");

        Assert.Equal(TokenType.GreaterThan, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_GreaterThanOrEqual()
    {
        Lexer lexer = new Lexer(">=");

        Assert.Equal(TokenType.GreaterThanOrEqual, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Equal()
    {
        Lexer lexer = new Lexer("==");

        Assert.Equal(TokenType.Equal, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Assign()
    {
        Lexer lexer = new Lexer("=");

        Assert.Equal(TokenType.Assign, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Not()
    {
        Lexer lexer = new Lexer("!");

        Assert.Equal(TokenType.Not, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_NotEqual()
    {
        Lexer lexer = new Lexer("!=");

        Assert.Equal(TokenType.NotEqual, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_And()
    {
        Lexer lexer = new Lexer("&&");

        Assert.Equal(TokenType.And, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Or()
    {
        Lexer lexer = new Lexer("||");

        Assert.Equal(TokenType.Or, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Unknown_Symbol1()
    {
        Lexer lexer = new Lexer("@");

        Assert.Equal(TokenType.UnknownSymbol, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Unknown_Symbol2()
    {
        Lexer lexer = new Lexer("|");

        Assert.Equal(TokenType.UnknownSymbol, lexer.ParseToken().Type);
    }

    [Fact]
    public void Lexer_Parse_Token_Unknown_Symbol3()
    {
        Lexer lexer = new Lexer("&");

        Assert.Equal(TokenType.UnknownSymbol, lexer.ParseToken().Type);
    }
}