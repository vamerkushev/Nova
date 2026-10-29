using Interpreter.AcceptanceTests.TestDoubles;

using Nova.Parsing;
using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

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

        IReadOnlyList<Instruction> instructions = new Parser(code).ParseProgram();
        NovaVm vm = new(environment, instructions);
        vm.RunProgram();
    }
}