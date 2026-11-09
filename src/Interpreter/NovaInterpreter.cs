using Nova.Parsing;
using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

namespace Nova.Interpreter;

public class NovaInterpreter
{
    private readonly IEnvironment _environment;

    public NovaInterpreter(IEnvironment environment)
    {
        _environment = environment;
    }

    public void Run(string code)
    {
        IReadOnlyList<Instruction> instructions = new Parser(code).ParseProgram();
        NovaVm vm = new(_environment, instructions);
        vm.RunProgram();
    }
}