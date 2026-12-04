using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;
using Nova.VirtualMachine;
using Nova.VirtualMachine.Instructions;

namespace Nova.VirtualMachineCodegen;

/// <summary>
/// Генерирует инструкции виртуальной машины NovaVm путём обхода абстрактного синтаксического дерева (AST) программы.
/// </summary>
public sealed class NovaVmCodegen : IAstVisitor
{
    private readonly InstructionsBuilder _builder = new();
    private readonly CodegenSymbolsTable _symbols = new();
    private readonly List<(int InstructionIndex, string FunctionName)> _callSites = new();

    private FunctionDeclaration? _currentFunction;
    private bool _hasReturn;

    public VmProgram Generate(Program program)
    {
        program.Accept(this);
        foreach ((int index, string name) in _callSites)
        {
            int entryPoint = _symbols.GetFunction(name).EntryPoint;
            _builder.ReplaceAt(index, new Instruction(InstructionCode.Call, entryPoint));
        }

        List<VmFunction> functions = _symbols.Functions
            .Select(f => new VmFunction(f.EntryPoint, f.ParameterCount, f.LocalCount, f.ReturnsValue))
            .ToList();

        return new VmProgram(_builder.Instructions, functions, _symbols.GlobalCount);
    }

    public void Visit(Program node)
    {
        foreach (Declaration declaration in node.Declarations)
        {
            switch (declaration)
            {
                case VariableDeclaration variable:
                    _symbols.DeclareGlobal(variable.Name);
                    break;
                case FunctionDeclaration function:
                    _symbols.DeclareFunction(function.Name, function.Parameters.Count, function.ReturnsValue);
                    break;
            }
        }

        foreach (Declaration declaration in node.Declarations)
        {
            if (declaration is VariableDeclaration { Initializer: not null } variable)
            {
                GenerateValue(variable.Initializer);
                int index = _symbols.ResolveVariable(variable.Name).Index;
                _builder.Append(new Instruction(InstructionCode.StoreGlobal, index));
            }
        }

        EmitCall(Program.EntryPointName);
        _builder.Append(new Instruction(InstructionCode.Halt));

        foreach (Declaration declaration in node.Declarations)
        {
            if (declaration is FunctionDeclaration function)
            {
                GenerateFunctionBody(function);
            }
        }
    }

    public void Visit(VariableDeclaration node)
    {
        if (node.Initializer is not null)
        {
            GenerateValue(node.Initializer);
            int index = _symbols.DeclareLocal(node.Name);
            _builder.Append(new Instruction(InstructionCode.StoreLocal, index));
        }
        else
        {
            _symbols.DeclareLocal(node.Name);
        }
    }

    public void Visit(FunctionDeclaration node)
    {
        throw new InvalidOperationException($"Unexpected function declaration in expression context: '{node.Name}'");
    }

    public void Visit(ParameterDeclaration node)
    {
    }

    public void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public void Visit(ReturnStatement node)
    {
        FunctionDeclaration function = _currentFunction ?? throw new InvalidOperationException("Return outside a function");
        if (function.ReturnsValue != (node.Value is not null))
        {
            throw new InvalidOperationException(function.ReturnsValue
                ? $"Function '{function.Name}' must return a value"
                : $"Function '{function.Name}' cannot return a value");
        }

        _hasReturn = true;
        if (node.Value is not null)
        {
            GenerateValue(node.Value);
        }

        _builder.Append(new Instruction(InstructionCode.Return));
    }

    public void Visit(OutputStatement node)
    {
        GenerateValue(node.Value);
        _builder.Append(new Instruction(node.Kind == OutputKind.Transmitln ? InstructionCode.PrintLine : InstructionCode.Print));
    }

    public void Visit(AssignmentStatement node)
    {
        GenerateValue(node.Value);
        CodegenSymbolsTable.VariableRef target = _symbols.ResolveVariable(node.Target);
        InstructionCode store = target.Kind == CodegenSymbolsTable.VariableKind.Local ? InstructionCode.StoreLocal : InstructionCode.StoreGlobal;
        _builder.Append(new Instruction(store, target.Index));
    }

    public void Visit(ExpressionStatement node)
    {
        node.Value.Accept(this);
        if (ProducesValue(node.Value))
        {
            _builder.Append(new Instruction(InstructionCode.Pop));
        }
    }

    public void Visit(BinaryExpression node)
    {
        GenerateValue(node.Left);
        GenerateValue(node.Right);
        InstructionCode code = node.Op switch
        {
            BinaryOperator.Add => InstructionCode.Add,
            BinaryOperator.Subtract => InstructionCode.Subtract,
            BinaryOperator.Multiply => InstructionCode.Multiply,
            BinaryOperator.Divide => InstructionCode.Divide,
            BinaryOperator.Modulo => InstructionCode.Modulo,
            _ => throw new NotImplementedException($"Unsupported binary operator {node.Op}"),
        };
        _builder.Append(new Instruction(code));
    }

    public void Visit(UnaryExpression node)
    {
        GenerateValue(node.Operand);
        _builder.Append(new Instruction(InstructionCode.Negate));
    }

    public void Visit(IntegerLiteral node)
    {
        _builder.Append(new Instruction(InstructionCode.Push, node.Value));
    }

    public void Visit(VariableAccessExpression node)
    {
        CodegenSymbolsTable.VariableRef variable = _symbols.ResolveVariable(node.Name);
        InstructionCode load = variable.Kind == CodegenSymbolsTable.VariableKind.Local ? InstructionCode.LoadLocal : InstructionCode.LoadGlobal;
        _builder.Append(new Instruction(load, variable.Index));
    }

    public void Visit(CallExpression node)
    {
        int expected = _symbols.GetFunction(node.FunctionName).ParameterCount;
        if (node.Arguments.Count != expected)
        {
            throw new InvalidOperationException($"Function '{node.FunctionName}' expects {expected} arguments, got {node.Arguments.Count}");
        }

        foreach (Expression argument in node.Arguments)
        {
            GenerateValue(argument);
        }

        EmitCall(node.FunctionName);
    }

    public void Visit(InputExpression node)
    {
        _builder.Append(new Instruction(InstructionCode.ReadInt));
    }

    private void GenerateFunctionBody(FunctionDeclaration function)
    {
        int entryPoint = _builder.Count;
        _symbols.SetFunctionEntryPoint(function.Name, entryPoint);
        _symbols.BeginFunctionScope(function.Parameters.Select(p => p.Name).ToList());

        _currentFunction = function;
        _hasReturn = false;
        function.Body.Accept(this);
        if (!_hasReturn)
        {
            if (function.ReturnsValue)
            {
                throw new InvalidOperationException($"Function '{function.Name}' must return a value");
            }

            _builder.Append(new Instruction(InstructionCode.Return));
        }

        _currentFunction = null;
        _symbols.SetFunctionLocalCount(function.Name, _symbols.CurrentLocalCounter);
        _symbols.EndFunctionScope();
    }

    private void GenerateValue(Expression expression)
    {
        if (expression is CallExpression call && !ProducesValue(call))
        {
            throw new InvalidOperationException($"Function '{call.FunctionName}' does not return a value");
        }

        expression.Accept(this);
    }

    private void EmitCall(string functionName)
    {
        int index = _builder.Append(new Instruction(InstructionCode.Call, 0));
        _callSites.Add((index, functionName));
    }

    private bool ProducesValue(Expression expression) =>
        expression switch
        {
            CallExpression call => _symbols.GetFunction(call.FunctionName).ReturnsValue,
            _ => true,
        };
}