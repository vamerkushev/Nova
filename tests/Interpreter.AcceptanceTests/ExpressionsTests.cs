using Interpreter.AcceptanceTests.Helpers;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class ExpressionsTests
{
    [Theory]
    [MemberData(nameof(GetCalculatesExpressionsData))]
    public void Calculates_Expressions(string fileName, string expectedOutput)
    {
        string output = RunProgramTest.RunProgram($"features/expression/{fileName}.nova");

        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<string, string> GetCalculatesExpressionsData()
    {
        return new TheoryData<string, string>
        {
            { "div", "11\n3\n-3\n-3\n3\n" },
            { "mod", "1\n1\n-1\n-1\n0\n" },
            { "negate", "-5\n5\n-5\n0\n" },
            { "priority", "20\n7\n13\n-6\n1\n2\n-6\n" },
            { "associate", "5\n2\n3\n4\n4\n2\n" },
            { "limits", "2147483647\n-2147483648\n0\n" },
        };
    }
}