using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class ProgramsTests
{
    [Theory]
    [InlineData("geometry", "7\n5\n5\n3\n3\n5\n4\n", "35\n7\n16\n")]
    [InlineData("time_to_seconds", "1\n2\n3\n", "3723\n")]
    [InlineData("time_to_seconds", "23\n59\n59\n", "86399\n")]
    [InlineData("discount", "1000\n15\n", "850\n")]
    [InlineData("discount", "999\n10\n", "899\n")]
    [InlineData("average", "1\n2\n3\n4\n5\n", "3\n")]
    [InlineData("average", "10\n20\n30\n40\n51\n", "30\n")]
    [InlineData("average", "10\n20\n30\n40\n53\n", "31\n")]
    public void Runs_Program(string fileName, string input, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"programs/{fileName}.nova", input);

        Assert.Equal(expectedOutput, output);
    }
}