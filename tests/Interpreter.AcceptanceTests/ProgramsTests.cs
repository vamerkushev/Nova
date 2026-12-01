using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class ProgramsTests
{
    [Theory]
    [MemberData(nameof(GetRunsProgramData))]
    public void Runs_Program(string fileName, string input, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"programs/{fileName}.nova", input);

        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<string, string, string> GetRunsProgramData()
    {
        return new TheoryData<string, string, string>
        {
            { "subtract_numbers", "5\n12\n", "-7\n" },
            { "increment_total", "8\n3\n", "11\n" },
            { "geometry", "7\n5\n5\n3\n3\n5\n4\n", "35\n7\n16\n" },
            { "time_to_seconds", "1\n2\n3\n", "3723\n" },
            { "time_to_seconds", "23\n59\n59\n", "86399\n" },
            { "discount", "1000\n15\n", "850\n" },
            { "discount", "999\n10\n", "899\n" },
            { "average", "1\n2\n3\n4\n5\n", "3\n" },
            { "average", "10\n20\n30\n40\n51\n", "30\n" },
            { "average", "10\n20\n30\n40\n53\n", "31\n" },
        };
    }
}