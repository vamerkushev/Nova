using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

using VirtualMachine.UnitTests.TestDoubles;

using Xunit;

namespace VirtualMachine.UnitTests;

public class EvaluationTests
{
    [Theory]
    [MemberData(nameof(GetEvaluateExpressionData))]
    public void Evaluates_Expression(List<Instruction> program, string expectedOutput)
    {
        FakeEnvironment environment = new();
        NovaVm vm = new(environment, program);

        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<List<Instruction>, string> GetEvaluateExpressionData()
    {
        return new TheoryData<List<Instruction>, string>
        {
            // Вывод одного значения со стека
            {
                [
                    new Instruction(InstructionCode.Push, 67),
                    new Instruction(InstructionCode.Print),
                ],
                "67"
            },

            // Сложение: 20 + 47 = 67
            {
                [
                    new Instruction(InstructionCode.Push, 20),
                    new Instruction(InstructionCode.Push, 47),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Print),
                ],
                "67"
            },

            // Вычитание учитывает порядок операндов: 3 - 10 = -7
            {
                [
                    new Instruction(InstructionCode.Push, 3),
                    new Instruction(InstructionCode.Push, 10),
                    new Instruction(InstructionCode.Subtract),
                    new Instruction(InstructionCode.Print),
                ],
                "-7"
            },

            // Умножение: 12 * -5 = -60
            {
                [
                    new Instruction(InstructionCode.Push, 12),
                    new Instruction(InstructionCode.Push, -5),
                    new Instruction(InstructionCode.Multiply),
                    new Instruction(InstructionCode.Print),
                ],
                "-60"
            },

            // Деление отбрасывает дробную часть: 7 / 2 = 3
            {
                [
                    new Instruction(InstructionCode.Push, 7),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Divide),
                    new Instruction(InstructionCode.Print),
                ],
                "3"
            },

            // Деление округляет к нулю: -7 / 2 = -3
            {
                [
                    new Instruction(InstructionCode.Push, -7),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Divide),
                    new Instruction(InstructionCode.Print),
                ],
                "-3"
            },

            // Остаток имеет знак делимого: 7 % -2 = 1
            {
                [
                    new Instruction(InstructionCode.Push, 7),
                    new Instruction(InstructionCode.Push, -2),
                    new Instruction(InstructionCode.Modulo),
                    new Instruction(InstructionCode.Print),
                ],
                "1"
            },

            // Остаток имеет знак делимого: -7 % 2 = -1
            {
                [
                    new Instruction(InstructionCode.Push, -7),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Modulo),
                    new Instruction(InstructionCode.Print),
                ],
                "-1"
            },

            // Остаток минимального значения quantum по модулю -1 равен нулю
            {
                [
                    new Instruction(InstructionCode.Push, int.MinValue),
                    new Instruction(InstructionCode.Push, -1),
                    new Instruction(InstructionCode.Modulo),
                    new Instruction(InstructionCode.Print),
                ],
                "0"
            },

            // Унарный минус
            {
                [
                    new Instruction(InstructionCode.Push, 1024),
                    new Instruction(InstructionCode.Negate),
                    new Instruction(InstructionCode.Print),
                ],
                "-1024"
            },

            // Удаление значения с вершины стека
            {
                [
                    new Instruction(InstructionCode.Push, 1024),
                    new Instruction(InstructionCode.Push, 702),
                    new Instruction(InstructionCode.Pop),
                    new Instruction(InstructionCode.Print),
                ],
                "1024"
            },

            // Минимальное значение quantum без переполнения: -2147483647 - 1
            {
                [
                    new Instruction(InstructionCode.Push, 2147483647),
                    new Instruction(InstructionCode.Negate),
                    new Instruction(InstructionCode.Push, 1),
                    new Instruction(InstructionCode.Subtract),
                    new Instruction(InstructionCode.Print),
                ],
                "-2147483648"
            },

            // Приоритет задаётся порядком инструкций: 10 + 2 * 5 = 20
            {
                [
                    new Instruction(InstructionCode.Push, 10),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Push, 5),
                    new Instruction(InstructionCode.Multiply),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Print),
                ],
                "20"
            },

            // Составное выражение: 10 + 7 * (2 * 3 + 4) + 5 + -5 = 80
            {
                [
                    new Instruction(InstructionCode.Push, 10),
                    new Instruction(InstructionCode.Push, 7),
                    new Instruction(InstructionCode.Push, 2),
                    new Instruction(InstructionCode.Push, 3),
                    new Instruction(InstructionCode.Multiply),
                    new Instruction(InstructionCode.Push, 4),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Multiply),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Push, 5),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Push, 5),
                    new Instruction(InstructionCode.Negate),
                    new Instruction(InstructionCode.Add),
                    new Instruction(InstructionCode.Print),
                ],
                "80"
            },
        };
    }
}