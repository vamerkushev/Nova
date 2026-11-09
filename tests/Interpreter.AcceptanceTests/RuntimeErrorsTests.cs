using Interpreter.AcceptanceTests.Helpers;
using Interpreter.AcceptanceTests.TestDoubles;

using Nova.VirtualMachine.Exceptions;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class RuntimeErrorsTests
{
    [Theory]
    [MemberData(nameof(GetFailsOnArithmeticErrorData))]
    public void Fails_On_Arithmetic_Error(string fileName, string expectedOutput, string expectedMessage)
    {
        FakeEnvironment environment = new();

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(
            () => RunProgramTest.RunProgram($"runtime_errors/arithmetic/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<string, string, string> GetFailsOnArithmeticErrorData()
    {
        return new TheoryData<string, string, string>
        {
            { "add", "1\n", "Integer overflow" },
            { "sub", "1\n", "Integer overflow" },
            { "mul", "1\n", "Integer overflow" },
            { "div", "1\n", "Integer overflow" },
            { "negate", "1\n", "Integer overflow" },
            { "div_by_zero", "1\n", "Division by zero" },
            { "mod_by_zero", "1\n", "Division by zero" },
        };
    }

    [Theory]
    [MemberData(nameof(GetFailsOnInvalidInputData))]
    public void Fails_On_Invalid_Input(string fileName, string input, string expectedOutput, string expectedMessage)
    {
        FakeEnvironment environment = new(input);

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(
            () => RunProgramTest.RunProgram($"runtime_errors/input/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<string, string, string, string> GetFailsOnInvalidInputData()
    {
        return new TheoryData<string, string, string, string>
        {
            { "read_number", "", "0\n", "Unexpected end of input" },
            { "read_number", "abc", "0\n", "Invalid integer input: \"abc\"" },
            { "read_number", "-", "0\n", "Invalid integer input: \"-\"" },
            { "read_number", "+5", "0\n", "Invalid integer input: \"+5\"" },
            { "read_number", "2147483648", "0\n", "Integer input is out of range: \"2147483648\"" },
        };
    }
}