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
    public void Skip_Form_Feed_Parse_Token()
    {
        Lexer lexer = new Lexer("\f pulsar");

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

    [Theory]
    [MemberData(nameof(GetParseTokenData))]
    public void Parse_Token(string code, TokenType tokenType)
    {
        Lexer lexer = new Lexer(code);

        Assert.Equal(tokenType, lexer.ParseToken().Type);
    }

    public static TheoryData<string, TokenType> GetParseTokenData()
    {
        return new TheoryData<string, TokenType>
        {
            { "pulsar", TokenType.Pulsar },
            { "particle", TokenType.Particle },
            { "galaxy", TokenType.Galaxy },
            { "observe", TokenType.Observe },
            { "ignore", TokenType.Ignore },
            { "spin", TokenType.Spin },
            { "escape", TokenType.Escape },
            { "warp", TokenType.Warp },
            { "pulse", TokenType.Pulse },
            { "quantum", TokenType.Quantum },
            { "dipole", TokenType.Dipole },
            { "wave", TokenType.Wave },
            { "vacuum", TokenType.Vacuum },
            { "matter", TokenType.Matter },
            { "antimatter", TokenType.Antimatter },
            { "transmit", TokenType.Transmit },
            { "transmitln", TokenType.Transmitln },
            { "receiveParticle", TokenType.ReceiveParticle },
            { "magnitude", TokenType.Magnitude },
        };
    }

    [Theory]
    [MemberData(nameof(GetParseFirstUpperLetterTokenData))]
    public void Parse_First_Upper_Letter_Token(string code)
    {
        Lexer lexer = new Lexer(code);

        Assert.Equal(TokenType.Identifier, lexer.ParseToken().Type);
    }

    public static TheoryData<string> GetParseFirstUpperLetterTokenData()
    {
        return new TheoryData<string>
        {
            "Pulsar",
            "Particle",
            "Galaxy",
            "Observe",
            "Ignore",
            "Spin",
            "Escape",
            "Warp",
            "Pulse",
            "Quantum",
            "Dipole",
            "Wave",
            "Vacuum",
            "Matter",
            "Antimatter",
            "Transmit",
            "Transmitln",
            "ReceiveParticle",
            "Magnitude",
        };
    }

    [Theory]
    [MemberData(nameof(GetParseDifferentCaseTokenData))]
    public void Parse_Different_Case_Token(string code)
    {
        Lexer lexer = new Lexer(code);

        Assert.Equal(TokenType.Identifier, lexer.ParseToken().Type);
    }

    public static TheoryData<string> GetParseDifferentCaseTokenData()
    {
        return new TheoryData<string>
        {
            "pUlSaR",
            "pArTiClE",
            "gAlAxY",
            "oBsErVe",
            "iGnOrE",
            "sPiN",
            "eScApE",
            "wArP",
            "pUlSe",
            "qUaNtUm",
            "dIpOlE",
            "wAvE",
            "vAcUuM",
            "mAtTeR",
            "aNtImAtTeR",
            "tRaNsMiT",
            "tRaNsMiTlN",
            "rEcEiVePaRtIcLe",
            "mAgNiTuDe",
        };
    }

    [Theory]
    [MemberData(nameof(GetParseUpperCaseTokenData))]
    public void Parse_Upper_Case_Token(string code)
    {
        Lexer lexer = new Lexer(code);

        Assert.Equal(TokenType.Identifier, lexer.ParseToken().Type);
    }

    public static TheoryData<string> GetParseUpperCaseTokenData()
    {
        return new TheoryData<string>
        {
            "PULSAR",
            "PARTICLE",
            "GALAXY",
            "OBSERVE",
            "IGNORE",
            "SPIN",
            "ESCAPE",
            "WARP",
            "PULSE",
            "QUANTUM",
            "DIPOLE",
            "WAVE",
            "VACUUM",
            "MATTER",
            "ANTIMATTER",
            "TRANSMIT",
            "TRANSMITLN",
            "RECEIVEPARTICLE",
            "MAGNITUDE",
        };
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
    public void Parse_Double_Digit_0()
    {
        Lexer lexer = new Lexer("00");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal("00", token.Value!.ToString());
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

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal("015", token.Value!.ToString());
    }

    [Fact]
    public void First_Dot_On_Number()
    {
        Lexer lexer = new Lexer(".15");

        Token token1 = lexer.ParseToken();
        Assert.Equal(TokenType.Dot, token1.Type);
        Assert.Null(token1.Value);

        Token token2 = lexer.ParseToken();
        Assert.Equal(TokenType.IntLiteral, token2.Type);
        Assert.Equal(15, token2.Value!.ToInt());
    }

    [Fact]
    public void Last_Dot_In_Number()
    {
        Lexer lexer = new Lexer("15.");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal("15", token.Value!.ToString());
    }

    [Fact]
    public void First_Comma_On_Number()
    {
        Lexer lexer = new Lexer(",15");

        Token token1 = lexer.ParseToken();
        Assert.Equal(TokenType.Comma, token1.Type);
        Assert.Null(token1.Value);

        Token token2 = lexer.ParseToken();
        Assert.Equal(TokenType.IntLiteral, token2.Type);
        Assert.Equal(15, token2.Value!.ToInt());
    }

    [Fact]
    public void Last_Comma_In_Number()
    {
        Lexer lexer = new Lexer("15,");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal("15", token.Value!.ToString());
    }

    [Fact]
    public void Number_Followed_By_Identifier()
    {
        Lexer lexer = new Lexer("123abc");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal("123abc", token.Value!.ToString());
    }

    [Fact]
    public void Number_Followed_By_Underscore()
    {
        Lexer lexer = new Lexer("123_");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal("123_", token.Value!.ToString());
    }

    [Fact]
    public void Underscore_Followed_By_Number()
    {
        Lexer lexer = new Lexer("_123");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("_123", token.Value!.ToString());
    }

    [Fact]
    public void Overflow_Int()
    {
        Lexer lexer = new Lexer("9999999999999");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
    }

    [Fact]
    public void Max_Int_Minus_One_Value()
    {
        Lexer lexer = new Lexer("2147483646");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal(int.MaxValue - 1, token.Value!.ToInt());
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
    public void Max_Int_Plus_One_Value()
    {
        Lexer lexer = new Lexer("2147483648");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal("2147483648", token.Value!.ToString());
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

        Assert.Equal(TokenType.InvalidEscapeError, token.Type);
        Assert.Equal("\\x", token.Value!.ToString());
    }

    [Fact]
    public void UnterminatedString()
    {
        Lexer lexer = new Lexer("\"abc");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteStringError, token.Type);
        Assert.Equal("abc", token.Value!.ToString());
    }

    [Fact]
    public void String_With_Newline_Inside()
    {
        Lexer lexer = new Lexer("\"hel\nlo\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteStringError, token.Type);
        Assert.Equal("hel", token.Value!.ToString());
    }

    [Fact]
    public void String_With_Carriage_Inside()
    {
        Lexer lexer = new Lexer("\"hel\rlo\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteStringError, token.Type);
        Assert.Equal("hel", token.Value!.ToString());
    }

    [Theory]
    [MemberData(nameof(GetLexerParseTokenData))]
    public void Lexer_Parse_Token(string code, TokenType tokenType)
    {
        Lexer lexer = new Lexer(code);

        Assert.Equal(tokenType, lexer.ParseToken().Type);
    }

    public static TheoryData<string, TokenType> GetLexerParseTokenData()
    {
        return new TheoryData<string, TokenType>
        {
            { "+", TokenType.Plus },
            { "-", TokenType.Minus },
            { "*", TokenType.Multiply },
            { "/", TokenType.Divide },
            { "%", TokenType.Modulo },
            { "(", TokenType.OpenParenthesis },
            { ")", TokenType.CloseParenthesis },
            { "{", TokenType.OpenBrace },
            { "}", TokenType.CloseBrace },
            { "[", TokenType.OpenBracket },
            { "]", TokenType.CloseBracket },
            { ".", TokenType.Dot },
            { ",", TokenType.Comma },
            { ";", TokenType.Semicolon },
            { ":", TokenType.Colon },
            { "<", TokenType.LessThan },
            { "<=", TokenType.LessThanOrEqual },
            { ">", TokenType.GreaterThan },
            { ">=", TokenType.GreaterThanOrEqual },
            { "==", TokenType.Equal },
            { "=", TokenType.Assign },
            { "!", TokenType.Not },
            { "!=", TokenType.NotEqual },
            { "&&", TokenType.And },
            { "||", TokenType.Or },
            { "&", TokenType.UnknownSymbolError },
            { "@", TokenType.UnknownSymbolError },
            { "|", TokenType.UnknownSymbolError },
        };
    }

    [Theory]
    [MemberData(nameof(GetLexerParseInvalidTokenData))]
    public void Lexer_Parse_Invalid_Token(string code, TokenType tokenType1, TokenType tokenType2)
    {
        Lexer lexer = new Lexer(code);

        Token token1 = lexer.ParseToken();
        Assert.Equal(tokenType1, token1.Type);
        Assert.Null(token1.Value);

        Token token2 = lexer.ParseToken();
        Assert.Equal(tokenType2, token2.Type);
        Assert.Null(token1.Value);
    }

    public static TheoryData<string, TokenType, TokenType> GetLexerParseInvalidTokenData()
    {
        return new TheoryData<string, TokenType, TokenType>
        {
            { "===", TokenType.Equal, TokenType.Assign },
            { "!==", TokenType.NotEqual, TokenType.Assign },
            { ">>", TokenType.GreaterThan, TokenType.GreaterThan },
            { "<<", TokenType.LessThan, TokenType.LessThan },
            { "=>", TokenType.Assign, TokenType.GreaterThan },
            { "=<", TokenType.Assign, TokenType.LessThan },
        };
    }

    [Theory]
    [MemberData(nameof(GetLexerParseInvalidMathsTokenData))]
    public void Lexer_Parse_Invalid_Maths_Token(string code, TokenType tokenType1, TokenType tokenType2)
    {
        Lexer lexer = new Lexer(code);

        Token token1 = lexer.ParseToken();
        Assert.Equal(tokenType1, token1.Type);
        Assert.Null(token1.Value);

        Token token2 = lexer.ParseToken();
        Assert.Equal(tokenType2, token2.Type);
    }

    public static TheoryData<string, TokenType, TokenType> GetLexerParseInvalidMathsTokenData()
    {
        return new TheoryData<string, TokenType, TokenType>
        {
            { "--5", TokenType.Minus, TokenType.Minus },
            { "+5", TokenType.Plus, TokenType.IntLiteral },
        };
    }
}