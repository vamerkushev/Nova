using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class TokenTests
{
    public static TheoryData<Token, Token?, bool> EqualityCases => new()
    {
        { new(TokenType.Identifier, "abc"), new(TokenType.Identifier, "abc"), true },
        { new(TokenType.Identifier, "abc"), new(TokenType.Identifier, "def"), false },
        { new(TokenType.Pulsar), new(TokenType.Pulsar), true },
        { new(TokenType.Identifier, "abc"), new(TokenType.Pulsar), false },
    };

    public static TheoryData<string, string, bool> HashCodeCases => new()
    {
        { "abc", "abc", true },
        { "abc", "def", false },
    };

    [Fact]
    public void Check_Token_Type_Pulsar()
    {
        Token token = new Token(TokenType.Pulsar);

        Assert.Equal(TokenType.Pulsar, token.Type);
        Assert.Null(token.Value);
    }

    [Fact]
    public void Check_Token_Type_Identifier()
    {
        Token token = new Token(TokenType.Identifier, "abc");

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.NotNull(token.Value);
        Assert.Equal("abc", token.Value.ToString());
    }

    [Fact]
    public void Check_Token_Type_IntLiteral()
    {
        Token token = new Token(TokenType.IntLiteral, 10);

        Assert.Equal(TokenType.IntLiteral, token.Type);
        Assert.NotNull(token.Value);
        Assert.Equal(10, token.Value.ToInt());
    }

    [Theory]
    [MemberData(nameof(EqualityCases))]
    public void Compare_Values(Token left, Token? right, bool expected)
    {
        Assert.Equal(expected, left.Equals(right));
    }

    [Fact]
    public void Token_ToString()
    {
        Token token = new Token(TokenType.IntLiteral, 10);

        Assert.Equal("IntLiteral (10)", token.ToString());
    }

    [Fact]
    public void Negative_Number_Token_ToString()
    {
        Token token = new Token(TokenType.IntLiteral, -10);

        Assert.Equal("IntLiteral (-10)", token.ToString());
    }

    [Theory]
    [MemberData(nameof(HashCodeCases))]
    public void Compare_HashCodes(string left, string right, bool expected)
    {
        Token first = new(TokenType.Identifier, left);
        Token second = new(TokenType.Identifier, right);

        Assert.Equal(expected, first.GetHashCode() == second.GetHashCode());
    }
}