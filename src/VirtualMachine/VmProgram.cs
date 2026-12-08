using Nova.VirtualMachine.Instructions;

namespace Nova.VirtualMachine;

public sealed class VmProgram(
    IReadOnlyList<Instruction> instructions,
    IReadOnlyList<VmFunction> functions,
    int globalCount)
{
    public IReadOnlyList<Instruction> Instructions { get; } = instructions;

    public IReadOnlyList<VmFunction> Functions { get; } = functions;

    public int GlobalCount { get; } = globalCount;
}