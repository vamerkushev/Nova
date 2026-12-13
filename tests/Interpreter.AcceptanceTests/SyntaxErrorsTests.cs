using Interpreter.AcceptanceTests.Helpers;

using Nova.Parsing;
using Nova.TestDoubles;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class SyntaxErrorsTests
{
    [Theory]
    [MemberData(nameof(GetFailsOnInvalidEntryPointData))]
    public void Fails_On_Invalid_Entry_Point(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/entry_point/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetFailsOnInvalidEntryPointData()
    {
        return new TheoryData<string, string>
        {
            { "code_after_end", "Expected token EndOfFile (actual token: Transmit '')" },
            { "empty_file", "Expected token Pulsar (actual token: EndOfFile '')" },
            { "has_parameters", "Expected token CloseParenthesis (actual token: Identifier 'x')" },
            { "missing_body", "Expected token OpenBrace (actual token: EndOfFile '')" },
            { "missing_colon", "Expected token Colon (actual token: Vacuum '')" },
            { "missing_name", "Expected token Identifier (actual token: OpenParenthesis '')" },
            { "missing_parentheses", "Expected token OpenParenthesis (actual token: Colon '')" },
            { "missing_pulsar", "Expected token Pulsar (actual token: Identifier 'bigbang')" },
            { "wrong_return_type", "Expected token Vacuum (actual token: Quantum '')" },
            { "unclosed_body", "Expected expression (actual token: EndOfFile '')" },
            { "wrong_name", "Missing entry point 'bigbang'" },
        };
    }

    [Theory]
    [MemberData(nameof(GetFailsOnInvalidStatementData))]
    public void Fails_On_Invalid_Statement(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/statements/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetFailsOnInvalidStatementData()
    {
        return new TheoryData<string, string>
        {
            { "variable_in_brackets", "Expected variable name before assignment (actual token: Assign '')" },
            { "empty", "Expected expression (actual token: Semicolon '')" },
            { "not_executed", "Expected expression (actual token: CloseParenthesis '')" },
            { "no_semicolon", "Expected token Semicolon (actual token: CloseBrace '')" },
            { "receive_with_argument", "Expected token CloseParenthesis (actual token: IntLiteral '1')" },
            { "receive_no_parentheses", "Expected token OpenParenthesis (actual token: Semicolon '')" },
            { "transmit_unclosed", "Expected token CloseParenthesis (actual token: Semicolon '')" },
            { "transmit_no_parentheses", "Expected token OpenParenthesis (actual token: IntLiteral '1')" },
        };
    }

    [Theory]
    [MemberData(nameof(GetFailsOnInvalidExpressionData))]
    public void Fails_On_Invalid_Expression(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        ParserException exception = Assert.Throws<ParserException>(
            () => RunProgramTest.RunProgram($"syntax_errors/expressions/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetFailsOnInvalidExpressionData()
    {
        return new TheoryData<string, string>
        {
            { "reserved_operator", "Expected token CloseParenthesis (actual token: Dot '')" },
            { "zero_in_start", "Expected expression (actual token: InvalidNumberError '01')" },
            { "letter_after_digits", "Expected expression (actual token: InvalidNumberError '12abc')" },
            { "literal_out_of_range", "Expected expression (actual token: InvalidNumberError '2147483648')" },
            { "invalid_real_exponent", "Expected expression (actual token: InvalidNumberError '1.0e+')" },
            { "real_literal_out_of_range", "Expected expression (actual token: InvalidNumberError '1e9999')" },
            { "missing_operand", "Expected expression (actual token: Multiply '')" },
            { "unary_plus", "Expected expression (actual token: Plus '')" },
            { "unclosed_parenthesis", "Expected token CloseParenthesis (actual token: Semicolon '')" },
            { "unknown_symbol", "Expected token CloseParenthesis (actual token: UnknownSymbolError '#')" },
        };
    }
}