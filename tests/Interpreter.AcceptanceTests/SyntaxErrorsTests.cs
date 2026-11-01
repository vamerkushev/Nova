using Interpreter.AcceptanceTests.Helpers;
using Interpreter.AcceptanceTests.TestDoubles;

using Nova.Parsing;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class SyntaxErrorsTests
{
    [Theory]
    [InlineData("code_after_end", "Expected token EndOfFile (actual token: Transmit '')")]
    [InlineData("empty_file", "Expected token Pulsar (actual token: EndOfFile '')")]
    [InlineData("has_parameters", "Expected token CloseParenthesis (actual token: Identifier 'x')")]
    [InlineData("missing_body", "Expected token OpenBrace (actual token: EndOfFile '')")]
    [InlineData("missing_colon", "Expected token Colon (actual token: Vacuum '')")]
    [InlineData("missing_name", "Expected identifier 'bigbang' (actual token: OpenParenthesis '')")]
    [InlineData("missing_parentheses", "Expected token OpenParenthesis (actual token: Colon '')")]
    [InlineData("missing_pulsar", "Expected token Pulsar (actual token: Identifier 'bigbang')")]
    [InlineData("wrong_return_type", "Expected token Vacuum (actual token: Quantum '')")]
    [InlineData("unclosed_body", "Expected expression (actual token: EndOfFile '')")]
    [InlineData("wrong_name", "Expected identifier 'bigbang' (actual token: Identifier 'main')")]
    public void Fails_On_Invalid_Entry_Point(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/entry_point/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    [Theory]
    [InlineData("empty", "Expected expression (actual token: Semicolon '')")]
    [InlineData("not_executed", "Expected expression (actual token: CloseParenthesis '')")]
    [InlineData("no_semicolon", "Expected token Semicolon (actual token: CloseBrace '')")]
    [InlineData("receive_with_argument", "Expected token CloseParenthesis (actual token: IntLiteral '1')")]
    [InlineData("receive_no_parentheses", "Expected token OpenParenthesis (actual token: Semicolon '')")]
    [InlineData("transmit_unclosed", "Expected token CloseParenthesis (actual token: Semicolon '')")]
    [InlineData("transmit_no_parentheses", "Expected token OpenParenthesis (actual token: IntLiteral '1')")]
    public void Fails_On_Invalid_Statement(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/statements/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    [Theory]
    [InlineData("reserved_operator", "Expected token CloseParenthesis (actual token: Equal '')")]
    [InlineData("zero_in_start", "Expected expression (actual token: InvalidNumberError '01')")]
    [InlineData("letter_after_digits", "Expected expression (actual token: InvalidNumberError '12abc')")]
    [InlineData("literal_out_of_range", "Expected expression (actual token: InvalidNumberError '2147483648')")]
    [InlineData("missing_operand", "Expected expression (actual token: Multiply '')")]
    [InlineData("unary_plus", "Expected expression (actual token: Plus '')")]
    [InlineData("unclosed_parenthesis", "Expected token CloseParenthesis (actual token: Semicolon '')")]
    [InlineData("unknown_symbol", "Expected token CloseParenthesis (actual token: UnknownSymbolError '#')")]
    public void Fails_On_Invalid_Expression(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/expressions/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }
}