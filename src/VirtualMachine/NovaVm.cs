using System.Globalization;

using Nova.VirtualMachine.Exceptions;
using Nova.VirtualMachine.Instructions;

namespace Nova.VirtualMachine;

public class NovaVm
{
    private readonly IEnvironment _environment;
    private readonly IReadOnlyList<Instruction> _instructions;

    /// <summary>
    /// Стек для вычисления выражений.
    /// </summary>
    private readonly Stack<Value> _evaluationStack;

    /// <summary>
    /// Указатель на следующую инструкцию.
    /// </summary>
    private int _instructionPointer;

    public NovaVm(IEnvironment environment, IReadOnlyList<Instruction> instructions)
    {
        _environment = environment;
        _instructions = instructions;
        _evaluationStack = new Stack<Value>();
        _instructionPointer = 0;
    }

    /// <summary>
    /// Выполняет программу до инструкции Halt либо до конца списка инструкций.
    /// </summary>
    public void RunProgram()
    {
        while (_instructionPointer < _instructions.Count)
        {
            Instruction instruction = _instructions[_instructionPointer++];
            switch (instruction.Code)
            {
                case InstructionCode.Push:
                    _evaluationStack.Push(GetOperand(instruction));
                    break;

                case InstructionCode.Pop:
                    _evaluationStack.Pop();
                    break;

                case InstructionCode.Add:
                    {
                        int right = PopInt();
                        int left = PopInt();
                        PushInt(CheckOverflow(() => checked(left + right)));
                    }

                    break;

                case InstructionCode.Subtract:
                    {
                        int right = PopInt();
                        int left = PopInt();
                        PushInt(CheckOverflow(() => checked(left - right)));
                    }

                    break;

                case InstructionCode.Multiply:
                    {
                        int right = PopInt();
                        int left = PopInt();
                        PushInt(CheckOverflow(() => checked(left * right)));
                    }

                    break;

                case InstructionCode.Divide:
                    {
                        int right = PopInt();
                        int left = PopInt();
                        PushInt(Divide(left, right));
                    }

                    break;

                case InstructionCode.Modulo:
                    {
                        int right = PopInt();
                        int left = PopInt();
                        PushInt(Modulo(left, right));
                    }

                    break;

                case InstructionCode.Negate:
                    {
                        int operand = PopInt();
                        PushInt(CheckOverflow(() => checked(-operand)));
                    }

                    break;

                case InstructionCode.Print:
                    _environment.Write(_evaluationStack.Pop().ToString());
                    break;

                case InstructionCode.PrintLine:
                    _environment.Write(_evaluationStack.Pop() + "\n");
                    break;

                case InstructionCode.ReadInt:
                    PushInt(ReadInt());
                    break;

                case InstructionCode.Halt:
                    return;

                default:
                    throw new NotImplementedException($"Unsupported instruction code: {instruction.Code}");
            }
        }
    }

    private static Value GetOperand(Instruction instruction)
    {
        return instruction.Operand
            ?? throw new InvalidOperationException($"Instruction {instruction.Code} requires an operand");
    }

    /// <summary>
    /// Выполняет целочисленную операцию, превращая переполнение в ошибку выполнения.
    /// </summary>
    private static int CheckOverflow(Func<int> operation)
    {
        try
        {
            return operation();
        }
        catch (OverflowException)
        {
            throw new RuntimeErrorException("Integer overflow");
        }
    }

    /// <summary>
    /// Выполняет деление, превращая деление на 0 в ошибку выполнения.
    /// </summary>
    private static int Divide(int left, int right)
    {
        if (right == 0)
        {
            throw new RuntimeErrorException("Division by zero");
        }

        return CheckOverflow(() => left / right);
    }

    private static int Modulo(int left, int right)
    {
        if (right == 0)
        {
            throw new RuntimeErrorException("Division by zero");
        }

        if (right == -1)
        {
            return 0;
        }

        return left % right;
    }

    /// <summary>
    /// Читает строку ввода и разбирает её как число типа quantum по правилам спецификации.
    /// </summary>
    private int ReadInt()
    {
        string line = _environment.ReadLine()
            ?? throw new RuntimeErrorException("Unexpected end of input");

        string text = line.Trim(' ', '\t');
        string digits = text.StartsWith('-') ? text[1..] : text;
        if (digits.Length == 0 || !digits.All(char.IsAsciiDigit))
        {
            throw new RuntimeErrorException($"Invalid integer input: \"{line}\"");
        }

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int result))
        {
            throw new RuntimeErrorException($"Integer input is out of range: \"{line}\"");
        }

        return result;
    }

    private int PopInt()
    {
        return _evaluationStack.Pop().AsInt();
    }

    private void PushInt(int value)
    {
        _evaluationStack.Push(new Value(value));
    }
}