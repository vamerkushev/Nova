using Nova.Interpreter;

using Xunit;

namespace Interpreter.AcceptanceTests;

/// <summary>
/// Проверяет консольный интерфейс. Тесты подменяют потоки консоли, поэтому другие тесты не должны их использовать.
/// </summary>
public class CommandLineTests
{
    private static readonly string TestDataDirectory = Path.Combine(AppContext.BaseDirectory, "data");

    [Theory]
    [MemberData(nameof(GetRunsProgramData))]
    public void Runs_Program(string path, string input, string expectedOutput)
    {
        CommandLineResult result = RunCommandLine(input, Path.Combine(TestDataDirectory, path));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal("", result.Error);
    }

    public static TheoryData<string, string, string> GetRunsProgramData()
    {
        return new TheoryData<string, string, string>
        {
            { "programs/time_to_seconds.nova", "1\n2\n3\n", "3723\n" },
            { "programs/time_to_seconds.nova", "1\r2\r\n3", "3723\n" },
            { "features/structure/empty_body.nova", "", "" },
        };
    }

    [Theory]
    [MemberData(nameof(GetFailsOnProgramErrorData))]
    public void Fails_On_Program_Error(string path, string expectedOutput, string expectedError)
    {
        CommandLineResult result = RunCommandLine("", Path.Combine(TestDataDirectory, path));

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(expectedError + Environment.NewLine, result.Error);
    }

    public static TheoryData<string, string, string> GetFailsOnProgramErrorData()
    {
        return new TheoryData<string, string, string>
        {
            {
                "syntax_errors/statements/no_semicolon.nova",
                "",
                "Error: Expected token Semicolon (actual token: CloseBrace '')"
            },
            {
                "runtime_errors/arithmetic/div_by_zero.nova",
                "1\n",
                "Error: Division by zero"
            },
        };
    }

    [Theory]
    [MemberData(nameof(GetFailsOnInvalidArgumentsData))]
    public void Fails_On_Invalid_Arguments(string[] args, string expectedError)
    {
        CommandLineResult result = RunCommandLine("", args);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.Equal(expectedError + Environment.NewLine, result.Error);
    }

    public static TheoryData<string[], string> GetFailsOnInvalidArgumentsData()
    {
        return new TheoryData<string[], string>
        {
            { [], "Usage: Nova.Interpreter <file-path>" },
            { ["first.nova", "second.nova"], "Usage: Nova.Interpreter <file-path>" },
            { ["missing.nova"], "Error: source file 'missing.nova' not found" },
        };
    }

    private static CommandLineResult RunCommandLine(string input, params string[] args)
    {
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        TextWriter originalError = Console.Error;

        using StringWriter output = new();
        using StringWriter error = new();
        try
        {
            Console.SetIn(new StringReader(input));
            Console.SetOut(output);
            Console.SetError(error);

            int exitCode = Program.Main(args);

            return new CommandLineResult(exitCode, output.ToString(), error.ToString());
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
            Console.SetError(originalError);
        }
    }

    private sealed record CommandLineResult(int ExitCode, string Output, string Error);
}