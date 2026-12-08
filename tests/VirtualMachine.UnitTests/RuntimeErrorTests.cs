using Nova.TestDoubles;
using Nova.VirtualMachine;
using Nova.VirtualMachine.Exceptions;
using Nova.VirtualMachine.Instructions;

using Xunit;

namespace VirtualMachine.UnitTests;

public class RuntimeErrorTests
{
    [Theory]
    [MemberData(nameof(GetArithmeticErrorData))]
    public void Fails_On_Arithmetic_Error(List<Instruction> program, string expectedMessage)
    {
        FakeEnvironment environment = new();
        NovaVm vm = new(environment, program);

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(vm.RunProgram);

        Assert.Equal(expectedMessage, exception.Message);
        if (expectedMessage == "Integer overflow")
        {
            Assert.IsType<OverflowException>(exception.InnerException);
        }
    }

    public static TheoryData<List<Instruction>, string> GetArithmeticErrorData()
    {
        return new TheoryData<List<Instruction>, string>
        {
            // Переполнение при сложении: 2147483647 + 1
            {
                [
                    new Instruction(InstructionCode.Push, int.MaxValue),
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.Add),
                ],
                "Integer overflow"
            },

            // Переполнение при вычитании: -2147483647 - 2
            {
                [
                    new Instruction(InstructionCode.Push, -2147483647),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Subtract),
                ],
                "Integer overflow"
            },

            // Переполнение при умножении: 65536 * 32768
            {
                [
                    new Instruction(InstructionCode.Push, 65536),
                    new Instruction(InstructionCode.Push, 32768),
                    new Instruction(InstructionCode.Multiply),
                ],
                "Integer overflow"
            },

            // Переполнение при делении: -2147483648 / -1
            {
                [
                    new Instruction(InstructionCode.Push, int.MinValue),
                    new Instruction(InstructionCode.Push, -1),
                    new Instruction(InstructionCode.Divide),
                ],
                "Integer overflow"
            },

            // Переполнение при смене знака: -(-2147483648)
            {
                [
                    new Instruction(InstructionCode.Push, int.MinValue),
                    new Instruction(InstructionCode.Negate),
                ],
                "Integer overflow"
            },

            // Деление на ноль
            {
                [
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.Push, 0),
                    new Instruction(InstructionCode.Divide),
                ],
                "Division by zero"
            },

            // Остаток от деления на ноль
            {
                [
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.Push, 0),
                    new Instruction(InstructionCode.Modulo),
                ],
                "Division by zero"
            },
        };
    }

    [Theory]
    [MemberData(nameof(GetInvalidInputData))]
    public void Fails_On_Invalid_Input(string input, string expectedMessage)
    {
        FakeEnvironment environment = new(input);
        NovaVm vm = new(environment, [new Instruction(InstructionCode.ReadInt)]);

        RuntimeErrorException exception = Assert.Throws<RuntimeErrorException>(vm.RunProgram);

        Assert.Equal(expectedMessage, exception.Message);
    }

    public static TheoryData<string, string> GetInvalidInputData()
    {
        return new TheoryData<string, string>
        {
            { "", "Unexpected end of input" },
            { "\n", "Invalid integer input: \"\"" },
            { "abc", "Invalid integer input: \"abc\"" },
            { "12a", "Invalid integer input: \"12a\"" },
            { "+5", "Invalid integer input: \"+5\"" },
            { "-", "Invalid integer input: \"-\"" },
            { "- 5", "Invalid integer input: \"- 5\"" },
            { "1 2", "Invalid integer input: \"1 2\"" },
            { "2147483648", "Integer input is out of range: \"2147483648\"" },
            { "-2147483649", "Integer input is out of range: \"-2147483649\"" },
        };
    }

    [Fact]
    public void Keeps_Output_Before_Error()
    {
        FakeEnvironment environment = new();
        NovaVm vm = new(environment, [
            new Instruction(InstructionCode.Push, 1),
            new Instruction(InstructionCode.PrintLine),
            new Instruction(InstructionCode.Push, 1),
            new Instruction(InstructionCode.Push, 0),
            new Instruction(InstructionCode.Divide),
            new Instruction(InstructionCode.PrintLine),
        ]);

        Assert.Throws<RuntimeErrorException>(vm.RunProgram);

        Assert.Equal("1\n", environment.Output);
    }
}