using Interpreter.AcceptanceTests.TestDoubles;

using Nova.Interpreter;

namespace Interpreter.AcceptanceTests.Helpers;

public static class RunProgramTest
{
    private static readonly string TestDataDirectory = Path.Combine(AppContext.BaseDirectory, "data");

    public static string RunProgram(string path, string input = "")
    {
        FakeEnvironment environment = new(input);
        RunProgram(path, environment);
        return environment.Output;
    }

    public static void RunProgram(string path, FakeEnvironment environment)
    {
        string code = File.ReadAllText(Path.Combine(TestDataDirectory, path));

        new NovaInterpreter(environment).Run(code);
    }
}