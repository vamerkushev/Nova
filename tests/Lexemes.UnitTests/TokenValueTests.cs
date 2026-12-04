using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class TokenValueTests
{
    public static TheoryData<TokenValue, TokenValue?, bool> EqualityCases => new()
    {
        { new("abc"), new("abc"), true },
        { new(10), new(10), true },
        { new("10"), new (10), false },
        { new(100), new(10), false },
        { new("abc"), new("def"), false },
        { new("abc"), null, false },
        { new(10), null, false },
    };

    [Fact]
    public void Convert_From_String_To_String()
    {
        TokenValue value = new TokenValue("abc");

        string result = value.ToString();
        const string expected = "abc";

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Convert_From_Int_To_Int()
    {
        TokenValue value = new TokenValue(10);

        int result = value.ToInt();
        const int expected = 10;

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Convert_From_Int_To_String()
    {
        TokenValue value = new TokenValue(10);

        string result = value.ToString();
        const string expected = "10";

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Convert_From_String_To_Int()
    {
        TokenValue value = new TokenValue("10");

        int result = value.ToInt();
        const int expected = 10;

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(EqualityCases))]
    public void Compare_Values(TokenValue left, TokenValue? right, bool expected)
    {
        Assert.Equal(expected, left.Equals(right));
    }

    [Fact]
    public void Convert_InvalidString_To_Int_ThrowsFormatException()
    {
        TokenValue value = new TokenValue("abc");

        Assert.Throws<FormatException>(() => value.ToInt());
    }
}