using Nova.VirtualMachine.Instructions;

namespace Nova.VirtualMachineCodegen;

public sealed class InstructionsBuilder
{
    private readonly List<Instruction> _instructions = new();

    public int Count => _instructions.Count;

    public IReadOnlyList<Instruction> Instructions => _instructions;

    public int Append(Instruction instruction)
    {
        _instructions.Add(instruction);
        return _instructions.Count - 1;
    }

    public void ReplaceAt(int index, Instruction instruction)
    {
        _instructions[index] = instruction;
    }
}