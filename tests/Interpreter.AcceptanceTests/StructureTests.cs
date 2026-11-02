using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class StructureTests
{
    [Theory]
    [MemberData(nameof(GetRunsProgramData))]
    public void Runs_Program(string fileName, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"features/structure/{fileName}.nova");

        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<string, string> GetRunsProgramData()
    {
        return new TheoryData<string, string>
        {
            { "empty_body", "" },
            { "comments", "3\n" },
            { "expression_statement", "4" },
        };
    }
}