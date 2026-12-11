using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class LexerTests
{
    public static TheoryData<string> InvalidNumberCases => new()
    {
        "00",
        "015",
        "123abc",
        "123_",
        "9999999999999",
        "2147483648",
    };

    public static TheoryData<string, string> GetStringLiteralCases() => new()
    {
        { "\"\"", "" },
        { "\"abc\"", "abc" },
        { "\"abc def\"", "abc def" },
        { "\"a\\nb\\tc\"", "a\nb\tc" },
        { "\"\\n\"", "\n" },
        { "\"\\r\"", "\r" },
        { "\"\\t\"", "\t" },
        { "\"\\\"\"", "\"" },
        { "\"\\\\\"", "\\" },
    };

    [Theory]
    [MemberData(nameof(GetIgnoredTextCases))]
    public void Parse_Token_After_Ignored_Text(string source, TokenType expected)
    {
        Lexer lexer = new(source);

        Assert.Equal(expected, lexer.ParseToken().Type);
    }

    public static TheoryData<string, TokenType> GetIgnoredTextCases() => new()
    {
        { "", TokenType.EndOfFile },
        { "   \t\n\r  ", TokenType.EndOfFile },
        { "   \t\n\r  pulsar", TokenType.Pulsar },
        { "\f pulsar", TokenType.Pulsar },
        { "// comment\npulsar", TokenType.Pulsar },
        { "// comment pulsar", TokenType.EndOfFile },
        { "// comment // comment pulsar", TokenType.EndOfFile },
        { "// first\n  // second\n  \n  pulsar", TokenType.Pulsar },
    };

    [Theory]
    [MemberData(nameof(GetIdentifierCases))]
    public void Parse_Identifier(string source)
    {
        Lexer lexer = new(source);
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal(source, token.Value!.ToString());
    }

    public static TheoryData<string> GetIdentifierCases() => new()
    {
        "abc",
        "var",
        "var_123",
        "_var",
        "_123",
    };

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
    [MemberData(nameof(GetParseDifferentCaseTokenData))]
    [MemberData(nameof(GetParseUpperCaseTokenData))]
    public void Parse_Keyword_With_Different_Case_As_Identifier(string code)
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

    [Theory]
    [MemberData(nameof(GetIntegerCases))]
    public void Parse_Integer(string source, int expected)
    {
        Lexer lexer = new(source);
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.Equal(expected, token.Value!.ToInt());
    }

    public static TheoryData<string, int> GetIntegerCases() => new()
    {
        { "0", 0 },
        { "12345", 12345 },
        { "2147483646", int.MaxValue - 1 },
        { "2147483647", int.MaxValue },
    };

    [Theory]
    [MemberData(nameof(InvalidNumberCases))]
    public void Parse_InvalidNumber(string source)
    {
        Lexer lexer = new Lexer(source);
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidNumberError, token.Type);
        Assert.Equal(source, token.Value!.ToString());
    }

    [Theory]
    [MemberData(nameof(GetLeadingSeparatorCases))]
    public void Parse_Separator_Before_Integer(string source, TokenType separator)
    {
        Lexer lexer = new(source);
        Token first = lexer.ParseToken();
        Token second = lexer.ParseToken();

        Assert.Equal(separator, first.Type);
        Assert.Null(first.Value);
        Assert.Equal(TokenType.IntLiteral, second.Type);
        Assert.Equal(15, second.Value!.ToInt());
    }

    public static TheoryData<string, TokenType> GetLeadingSeparatorCases() => new()
    {
        { ".15", TokenType.Dot },
        { ",15", TokenType.Comma },
    };

    [Theory]
    [MemberData(nameof(GetTrailingSeparatorCases))]
    public void Parse_Integer_Before_Separator(string source, TokenType separator)
    {
        Lexer lexer = new(source);
        Token first = lexer.ParseToken();
        Token second = lexer.ParseToken();

        Assert.Equal(TokenType.IntLiteral, first.Type);
        Assert.Equal("15", first.Value!.ToString());
        Assert.Equal(separator, second.Type);
        Assert.Null(second.Value);
    }

    public static TheoryData<string, TokenType> GetTrailingSeparatorCases() => new()
    {
        { "15.", TokenType.Dot },
        { "15,", TokenType.Comma },
    };

    [Theory]
    [MemberData(nameof(GetStringLiteralCases))]
    public void Parse_String_Literal(string source, string expected)
    {
        Lexer lexer = new Lexer(source);
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal(expected, token.Value!.ToString());
    }

    [Fact]
    public void Unknown_Escape_Sequence()
    {
        Lexer lexer = new Lexer("\"\\x\"");
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.InvalidEscapeError, token.Type);
        Assert.Equal("\\x", token.Value!.ToString());
    }

    [Theory]
    [MemberData(nameof(GetIncompleteStringCases))]
    public void Parse_Incomplete_String(string source, string expected)
    {
        Lexer lexer = new(source);
        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.IncompleteStringError, token.Type);
        Assert.Equal(expected, token.Value!.ToString());
    }

    public static TheoryData<string, string> GetIncompleteStringCases() => new()
    {
        { "\"abc", "abc" },
        { "\"hel\nlo\"", "hel" },
        { "\"hel\rlo\"", "hel" },
    };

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
        Assert.Null(token2.Value);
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