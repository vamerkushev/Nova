using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class TokenTests
{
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

    [Fact]
    public void Equal_Tokens()
    {
        Token token1 = new Token(TokenType.Identifier, "abc");
        Token token2 = new Token(TokenType.Identifier, "abc");

        Assert.True(token1.Equals(token2));
    }

    [Fact]
    public void Not_Equal_Tokens_Different_Values()
    {
        Token token1 = new Token(TokenType.Identifier, "abc");
        Token token2 = new Token(TokenType.Identifier, "def");

        Assert.False(token1.Equals(token2));
    }

    [Fact]
    public void Equal_Tokens_Empty_Values()
    {
        Token token1 = new Token(TokenType.Pulsar);
        Token token2 = new Token(TokenType.Pulsar);

        Assert.True(token1.Equals(token2));
    }

    [Fact]
    public void Not_Equal_Tokens_Different_Types()
    {
        Token token1 = new Token(TokenType.Identifier, "abc");
        Token token2 = new Token(TokenType.Pulsar);

        Assert.False(token1.Equals(token2));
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

    [Fact]
    public void Equal_Tokens_HashCode()
    {
        Token token1 = new Token(TokenType.Identifier, "abc");
        Token token2 = new Token(TokenType.Identifier, "abc");

        Assert.Equal(token1.GetHashCode(), token2.GetHashCode());
    }

    [Fact]
    public void Not_Equal_Tokens_HashCode()
    {
        Token token1 = new Token(TokenType.Identifier, "abc");
        Token token2 = new Token(TokenType.Identifier, "def");

        Assert.NotEqual(token1.GetHashCode(), token2.GetHashCode());
    }
}