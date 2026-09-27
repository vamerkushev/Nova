using Nova.Lexemes;

using Xunit;

namespace Lexemes.UnitTests;

public class TextScannerTests
{
    [Fact]
    public void Peek_Empty_String()
    {
        TextScanner scanner = new TextScanner("");

        char result = scanner.Peek();
        const char expected = '\0';

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Peek_Not_Empty_String_By_Steps()
    {
        TextScanner scanner = new TextScanner("abc");

        Assert.Equal('a', scanner.Peek(0));
        Assert.Equal('b', scanner.Peek(1));
        Assert.Equal('c', scanner.Peek(2));
    }

    [Fact]
    public void Peek_From_Eoln_Of_String()
    {
        TextScanner scanner = new TextScanner("ab");

        Assert.Equal('\0', scanner.Peek(10));
    }

    [Fact]
    public void Peek_After_Advance()
    {
        TextScanner scanner = new TextScanner("abc");

        scanner.Advance();
        Assert.Equal('b', scanner.Peek());
    }

    [Fact]
    public void Peek_After_Advance_From_Eoln_Of_String()
    {
        TextScanner scanner = new TextScanner("abc");

        scanner.Advance();
        scanner.Advance();
        scanner.Advance();
        Assert.Equal('\0', scanner.Peek());
    }

    [Fact]
    public void Not_End_Of_String()
    {
        TextScanner scanner = new TextScanner("abc");

        Assert.False(scanner.IsEnd());
    }

    [Fact]
    public void End_Of_String_From_Eoln()
    {
        TextScanner scanner = new TextScanner("ab");

        scanner.Advance();
        scanner.Advance();
        Assert.True(scanner.IsEnd());
    }

    [Fact]
    public void End_For_Empty_String()
    {
        TextScanner scanner = new TextScanner("");

        Assert.True(scanner.IsEnd());
    }
}