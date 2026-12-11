using Nova.Parsing;
using Nova.Semantics;
using Nova.VirtualMachine;
using Nova.VirtualMachineCodegen;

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
        Ast.Program ast = new Parser(code).ParseProgram();
        SemanticAnalyzer.Analyze(ast);
        VmProgram program = new NovaVmCodegen().Generate(ast);
        NovaVm vm = new(_environment, program);
        vm.RunProgram();
    }
}