using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

using VirtualMachine.UnitTests.TestDoubles;

using Xunit;

namespace VirtualMachine.UnitTests;

public class HaltTests
{
    [Theory]
    [MemberData(nameof(GetStopProgramData))]
    public void Stops_Program(List<Instruction> program, string expectedOutput)
    {
        FakeEnvironment environment = new();
        NovaVm vm = new(environment, program);

        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<List<Instruction>, string> GetStopProgramData()
    {
        return new TheoryData<List<Instruction>, string>
        {
            // Пустая программа ничего не делает
            {
                [],
                ""
            },

            // Программа без Halt завершается после последней инструкции
            {
                [
                    new Instruction(InstructionCode.Push, 42),
                    new Instruction(InstructionCode.PrintLine),
                ],
                "42\n"
            },

            // Инструкции после Halt не выполняются
            {
                [
                    new Instruction(InstructionCode.Push, 42),
                    new Instruction(InstructionCode.PrintLine),
                    new Instruction(InstructionCode.Halt),
                    new Instruction(InstructionCode.Push, 17),
                    new Instruction(InstructionCode.PrintLine),
                ],
                "42\n"
            },
        };
    }
}