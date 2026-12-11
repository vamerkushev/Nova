using System.Globalization;
using System.Text.RegularExpressions;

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
                case InstructionCode.Subtract:
                case InstructionCode.Multiply:
                case InstructionCode.Divide:
                case InstructionCode.Modulo:
                    ExecuteArithmetic(instruction.Code);
                    break;
                case InstructionCode.Negate:
                    Negate();
                    break;
                case InstructionCode.Not:
                    EvaluationStack.Push(new Value(!EvaluationStack.Pop().AsBool()));
                    break;
                case InstructionCode.LessThan:
                case InstructionCode.LessThanOrEqual:
                case InstructionCode.GreaterThan:
                case InstructionCode.GreaterThanOrEqual:
                case InstructionCode.Equal:
                case InstructionCode.NotEqual:
                    Compare(instruction.Code);
                    break;
                case InstructionCode.Jump:
                    Jump(GetOperand(instruction).AsInt());
                    break;
                case InstructionCode.JumpIfFalse:
                case InstructionCode.JumpIfTrue:
                    if (EvaluationStack.Pop().AsBool() == (instruction.Code == InstructionCode.JumpIfTrue))
                    {
                        Jump(GetOperand(instruction).AsInt());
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
                case InstructionCode.ReadReal:
                    EvaluationStack.Push(new Value(ReadReal()));
                    break;
                case InstructionCode.ConvertToReal:
                    EvaluationStack.Push(new Value((double)EvaluationStack.Pop().AsInt()));
                    break;
                case InstructionCode.ConvertToInt:
                    PushInt(ConvertToInt(EvaluationStack.Pop().AsDouble()));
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

    private void ExecuteArithmetic(InstructionCode code)
    {
        Value right = EvaluationStack.Pop();
        Value left = EvaluationStack.Pop();
        if (right.IsReal)
        {
            double l = left.AsDouble();
            double r = right.AsDouble();
            double result = code switch
            {
                InstructionCode.Add => l + r,
                InstructionCode.Subtract => l - r,
                InstructionCode.Multiply => l * r,
                InstructionCode.Divide when r == 0 => throw new RuntimeErrorException("Division by zero"),
                InstructionCode.Divide => l / r,
                _ => throw new InvalidOperationException($"Instruction {code} does not accept floating-point operands"),
            };
            if (!double.IsFinite(result))
            {
                throw new RuntimeErrorException("Floating-point overflow");
            }

            EvaluationStack.Push(new Value(result));
            return;
        }

        int integerLeft = left.AsInt();
        int integerRight = right.AsInt();
        PushInt(code switch
        {
            InstructionCode.Add => CheckOverflow(() => checked(integerLeft + integerRight)),
            InstructionCode.Subtract => CheckOverflow(() => checked(integerLeft - integerRight)),
            InstructionCode.Multiply => CheckOverflow(() => checked(integerLeft * integerRight)),
            InstructionCode.Divide => Divide(integerLeft, integerRight),
            InstructionCode.Modulo => Modulo(integerLeft, integerRight),
            _ => throw new InvalidOperationException($"Unexpected arithmetic instruction {code}"),
        });
    }

    private void Negate()
    {
        Value operand = EvaluationStack.Pop();
        EvaluationStack.Push(operand.IsReal
            ? new Value(-operand.AsDouble())
            : new Value(CheckOverflow(() => checked(-operand.AsInt()))));
    }

    private void Compare(InstructionCode code)
    {
        Value right = EvaluationStack.Pop();
        Value left = EvaluationStack.Pop();
        if (code is InstructionCode.Equal or InstructionCode.NotEqual)
        {
            EvaluationStack.Push(new Value(left.HasSameValue(right) == (code == InstructionCode.Equal)));
            return;
        }

        int order = right.IsReal
            ? left.AsDouble().CompareTo(right.AsDouble())
            : left.AsInt().CompareTo(right.AsInt());
        EvaluationStack.Push(new Value(code switch
        {
            InstructionCode.LessThan => order < 0,
            InstructionCode.LessThanOrEqual => order <= 0,
            InstructionCode.GreaterThan => order > 0,
            InstructionCode.GreaterThanOrEqual => order >= 0,
            _ => throw new InvalidOperationException($"Unexpected comparison instruction {code}"),
        }));
    }

    private void Jump(int target)
    {
        CheckIndex(target, _program.Instructions.Count, "instruction");
        _instructionPointer = target;
    }

    private static int ConvertToInt(double value)
    {
        double truncated = Math.Truncate(value);
        return CheckOverflow(() => checked((int)truncated));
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

    private double ReadReal()
    {
        string line = _environment.ReadLine()
            ?? throw new RuntimeErrorException("Unexpected end of input");

        string text = line.Trim(' ', '\t');
        if (!Regex.IsMatch(text, @"\A-?[0-9]+(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?\z", RegexOptions.NonBacktracking) ||
            !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double result) ||
            !double.IsFinite(result))
        {
            throw new RuntimeErrorException($"Invalid floating-point input: \"{line}\"");
        }

        return result;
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