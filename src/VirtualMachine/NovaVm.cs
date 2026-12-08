using System.Globalization;

using Nova.VirtualMachine.Exceptions;
using Nova.VirtualMachine.Instructions;

namespace Nova.VirtualMachine;

public class NovaVm
{
    private readonly IEnvironment _environment;
    private readonly VmProgram _program;
    private readonly Dictionary<int, VmFunction> _functionsByEntryPoint;
    private readonly Value?[] _globals;
    private readonly Stack<CallFrame> _callStack = new();

    private CallFrame _frame = new(0, 0, false);

    /// <summary>
    /// Указатель на следующую инструкцию.
    /// </summary>
    private int _instructionPointer;

    public NovaVm(IEnvironment environment, IReadOnlyList<Instruction> instructions)
        : this(environment, new VmProgram(instructions, [], 0))
    {
    }

    public NovaVm(IEnvironment environment, VmProgram program)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(program.GlobalCount);
        _environment = environment;
        _program = program;
        _functionsByEntryPoint = program.Functions.ToDictionary(function => function.EntryPoint);
        _globals = new Value?[program.GlobalCount];
    }

    private Stack<Value> EvaluationStack => _frame.EvaluationStack;

    /// <summary>
    /// Выполняет программу до инструкции Halt либо до конца списка инструкций.
    /// </summary>
    public void RunProgram()
    {
        while (_instructionPointer < _program.Instructions.Count)
        {
            Instruction instruction = _program.Instructions[_instructionPointer++];
            switch (instruction.Code)
            {
                case InstructionCode.Push:
                    EvaluationStack.Push(GetOperand(instruction));
                    break;

                case InstructionCode.Pop:
                    EvaluationStack.Pop();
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
                    _environment.Write(EvaluationStack.Pop().ToString());
                    break;

                case InstructionCode.PrintLine:
                    _environment.Write(EvaluationStack.Pop() + "\n");
                    break;

                case InstructionCode.ReadInt:
                    PushInt(ReadInt());
                    break;

                case InstructionCode.LoadLocal:
                    LoadVariable(_frame.Locals, GetOperand(instruction).AsInt());
                    break;

                case InstructionCode.StoreLocal:
                    StoreVariable(_frame.Locals, GetOperand(instruction).AsInt());
                    break;

                case InstructionCode.LoadGlobal:
                    LoadVariable(_globals, GetOperand(instruction).AsInt());
                    break;

                case InstructionCode.StoreGlobal:
                    StoreVariable(_globals, GetOperand(instruction).AsInt());
                    break;

                case InstructionCode.Call:
                    Call(GetOperand(instruction).AsInt());
                    break;

                case InstructionCode.Return:
                    Return();
                    break;

                case InstructionCode.Halt:
                    return;

                default:
                    throw new NotImplementedException($"Unsupported instruction code: {instruction.Code}");
            }
        }

        if (_callStack.Count > 0)
        {
            throw new InvalidOperationException("Reached the end of bytecode without returning from a function");
        }
    }

    private static Value GetOperand(Instruction instruction)
    {
        return instruction.Operand
            ?? throw new InvalidOperationException($"Instruction {instruction.Code} requires an operand");
    }

    private static void CheckIndex(int index, int count, string kind)
    {
        if (index < 0 || index >= count)
        {
            throw new InvalidOperationException($"Invalid {kind} index: {index}");
        }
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
        catch (OverflowException e)
        {
            throw new RuntimeErrorException("Integer overflow", e);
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
        return EvaluationStack.Pop().AsInt();
    }

    private void PushInt(int value)
    {
        EvaluationStack.Push(new Value(value));
    }

    private void LoadVariable(Value?[] variables, int index)
    {
        CheckIndex(index, variables.Length, "variable");
        Value value = variables[index]
            ?? throw new RuntimeErrorException("Read of an uninitialized variable");
        EvaluationStack.Push(value);
    }

    private void StoreVariable(Value?[] variables, int index)
    {
        CheckIndex(index, variables.Length, "variable");
        variables[index] = EvaluationStack.Pop();
    }

    private void Call(int entryPoint)
    {
        CheckIndex(entryPoint, _program.Instructions.Count, "instruction");
        if (!_functionsByEntryPoint.TryGetValue(entryPoint, out VmFunction? function))
        {
            throw new InvalidOperationException($"No function at instruction {entryPoint}");
        }

        if (function.ParameterCount < 0 || function.LocalCount < function.ParameterCount ||
            function.ParameterCount > EvaluationStack.Count)
        {
            throw new InvalidOperationException($"Invalid call to function at instruction {entryPoint}");
        }

        CallFrame callee = new(_instructionPointer, function.LocalCount, function.ReturnsValue);
        for (int index = function.ParameterCount - 1; index >= 0; index--)
        {
            callee.Locals[index] = EvaluationStack.Pop();
        }

        _callStack.Push(_frame);
        _frame = callee;
        _instructionPointer = entryPoint;
    }

    private void Return()
    {
        if (!_callStack.TryPeek(out CallFrame? caller))
        {
            throw new InvalidOperationException("Return outside a function");
        }

        Value? value = _frame.ReturnsValue ? EvaluationStack.Pop() : null;
        _instructionPointer = _frame.ReturnAddress;
        _callStack.Pop();
        _frame = caller;
        if (value is not null)
        {
            EvaluationStack.Push(value);
        }
    }

    private sealed class CallFrame(int returnAddress, int localCount, bool returnsValue)
    {
        public int ReturnAddress { get; } = returnAddress;

        public bool ReturnsValue { get; } = returnsValue;

        public Value?[] Locals { get; } = new Value?[localCount];

        public Stack<Value> EvaluationStack { get; } = new();
    }
}