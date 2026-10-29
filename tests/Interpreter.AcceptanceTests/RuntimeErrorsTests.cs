using Interpreter.AcceptanceTests.Helpers;
using Interpreter.AcceptanceTests.TestDoubles;

using Nova.VirtualMachine.Exceptions;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class RuntimeErrorsTests
{
    [Theory]
    [InlineData("add", "1\n", "Integer overflow")]
    [InlineData("sub", "1\n", "Integer overflow")]
    [InlineData("mul", "1\n", "Integer overflow")]
    [InlineData("div", "1\n", "Integer overflow")]
    [InlineData("negate", "1\n", "Integer overflow")]
    [InlineData("div_by_zero", "1\n", "Division by zero")]
    [InlineData("mod_by_zero", "1\n", "Division by zero")]
    public void Fails_On_Arithmetic_Error(string fileName, string expectedOutput, string expectedMessage)
    {
        FakeEnvironment environment = new();

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(
            () => RunProgramTest.RunProgram($"runtime_errors/arithmetic/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(expectedOutput, environment.Output);
    }

    [Theory]
    [InlineData("read_number", "", "0\n", "Unexpected end of input")]
    [InlineData("read_number", "abc", "0\n", "Invalid integer input: \"abc\"")]
    [InlineData("read_number", "-", "0\n", "Invalid integer input: \"-\"")]
    [InlineData("read_number", "+5", "0\n", "Invalid integer input: \"+5\"")]
    [InlineData("read_number", "2147483648", "0\n", "Integer input is out of range: \"2147483648\"")]
    public void Fails_On_Invalid_Input(string fileName, string input, string expectedOutput, string expectedMessage)
    {
        FakeEnvironment environment = new(input);

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(
            () => RunProgramTest.RunProgram($"runtime_errors/input/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(expectedOutput, environment.Output);
    }
}