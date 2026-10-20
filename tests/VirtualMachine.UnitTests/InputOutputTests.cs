using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

using VirtualMachine.UnitTests.TestDoubles;

using Xunit;

namespace VirtualMachine.UnitTests;

public class InputOutputTests
{
    [Theory]
    [MemberData(nameof(GetPrintValuesData))]
    public void Prints_Values(List<Instruction> program, string expectedOutput)
    {
        FakeEnvironment environment = new();
        NovaVm vm = new(environment, program);

        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<List<Instruction>, string> GetPrintValuesData()
    {
        return new TheoryData<List<Instruction>, string>
        {
            // Print не добавляет перенос строки
            {
                [
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.Print),
                    new Instruction(InstructionCode.Push, -2),
                    new Instruction(InstructionCode.Print),
                ],
                "1-2"
            },

            // PrintLine добавляет перенос строки LF
            {
                [
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.PrintLine),
                    new Instruction(InstructionCode.Push, -2),
                    new Instruction(InstructionCode.PrintLine),
                ],
                "1\n-2\n"
            },
        };
    }

    [Theory]
    [MemberData(nameof(GetReadIntegerData))]
    public void Reads_Integer(string input, string expectedOutput)
    {
        FakeEnvironment environment = new(input);
        NovaVm vm = new(environment, [
            new Instruction(InstructionCode.ReadInt),
            new Instruction(InstructionCode.Print),
        ]);

        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<string, string> GetReadIntegerData()
    {
        return new TheoryData<string, string>
        {
            { "42", "42" },
            { "-17", "-17" },
            { "0", "0" },
            { "007", "7" },
            { "  15\t ", "15" },
            { "5\n", "5" },
            { "5\r\n", "5" },
            { "2147483647", "2147483647" },
            { "-2147483648", "-2147483648" },
        };
    }

    [Fact]
    public void Reads_Integers_Line_By_Line()
    {
        FakeEnvironment environment = new("10\r\n20\n30");
        NovaVm vm = new(environment, [
            new Instruction(InstructionCode.ReadInt),
            new Instruction(InstructionCode.ReadInt),
            new Instruction(InstructionCode.ReadInt),
            new Instruction(InstructionCode.Add),
            new Instruction(InstructionCode.Add),
            new Instruction(InstructionCode.Print),
        ]);

        vm.RunProgram();

        Assert.Equal("60", environment.Output);
    }
}