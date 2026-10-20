using System.Text;

namespace Nova.VirtualMachine.Instructions;

public class Instruction
{
    public Instruction(InstructionCode code)
    {
        Code = code;
    }

    public Instruction(InstructionCode code, int operand)
    {
        Code = code;
        Operand = new Value(operand);
    }

    public InstructionCode Code { get; }

    public Value? Operand { get; }

    /// <summary>
    /// Форматирует инструкцию в стиле "Code Operand" либо просто "Code".
    /// </summary>
    public override string ToString()
    {
        StringBuilder sb = new();
        sb.Append(Code.ToString());
        if (Operand != null)
        {
            sb.Append($" {Operand}");
        }

        return sb.ToString();
    }
}