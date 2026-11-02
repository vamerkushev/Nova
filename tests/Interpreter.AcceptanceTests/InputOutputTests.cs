using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class InputOutputTests
{
    [Theory]
    [MemberData(nameof(GetWritesOutputData))]
    public void Writes_Output(string fileName, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"features/input_output/{fileName}.nova");

        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<string, string> GetWritesOutputData()
    {
        return new TheoryData<string, string>
        {
            { "output", "1\n23\n" },
        };
    }

    [Theory]
    [MemberData(nameof(GetReadsInputData))]
    public void Reads_Input(string fileName, string input, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"features/input_output/{fileName}.nova", input);

        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<string, string, string> GetReadsInputData()
    {
        return new TheoryData<string, string, string>
        {
            { "input", "-007\n  \t15\t  \r\n-2147483648\n2147483647", "-7\n15\n-2147483648\n2147483647\n" },
            { "evaluation_order", "10\n3\n20\n6\n20\n6\n", "7\n3\n2\n" },
        };
    }
}