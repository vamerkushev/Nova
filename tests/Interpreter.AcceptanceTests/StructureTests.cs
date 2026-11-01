using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class StructureTests
{
    [Theory]
    [InlineData("empty_body", "")]
    [InlineData("comments", "3\n")]
    [InlineData("expression_statement", "4")]
    public void Runs_Program(string fileName, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"features/structure/{fileName}.nova");

        Assert.Equal(expectedOutput, output);
    }
}