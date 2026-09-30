using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class TokenValueTests
{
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

    [Fact]
    public void Equal_String_Values()
    {
        TokenValue value1 = new TokenValue("abc");
        TokenValue value2 = new TokenValue("abc");

        Assert.True(value1.Equals(value2));
    }

    [Fact]
    public void Equal_Int_Values()
    {
        TokenValue value1 = new TokenValue(10);
        TokenValue value2 = new TokenValue(10);

        Assert.True(value1.Equals(value2));
    }

    [Fact]
    public void Not_Equal_Different_Types()
    {
        TokenValue value1 = new TokenValue("10");
        TokenValue value2 = new TokenValue(10);

        Assert.False(value1.Equals(value2));
    }

    [Fact]
    public void Not_Equal_Int_Values()
    {
        TokenValue value1 = new TokenValue(100);
        TokenValue value2 = new TokenValue(10);

        Assert.False(value1.Equals(value2));
    }

    [Fact]
    public void Not_Equal_String_Values()
    {
        TokenValue value1 = new TokenValue("abc");
        TokenValue value2 = new TokenValue("def");

        Assert.False(value1.Equals(value2));
    }

    [Fact]
    public void Compare_String_With_Null()
    {
        TokenValue value = new TokenValue("abc");

        Assert.False(value.Equals(null));
    }

    [Fact]
    public void Compare_Int_With_Null()
    {
        TokenValue value = new TokenValue(10);

        Assert.False(value.Equals(null));
    }

    [Fact]
    public void Convert_InvalidString_To_Int_ThrowsFormatException()
    {
        TokenValue value = new TokenValue("abc");

        Assert.Throws<FormatException>(() => value.ToInt());
    }
}