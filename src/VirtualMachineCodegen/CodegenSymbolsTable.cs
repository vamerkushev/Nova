using Nova.VirtualMachine;

namespace Nova.VirtualMachineCodegen;

/// <summary>
/// Таблица символов, основанная на лексических областях видимости (областях действия) символов в коде.
/// </summary>
public sealed class CodegenSymbolsTable
{
    public sealed class FunctionEntry
    {
        public FunctionEntry(string name, int parameterCount, bool returnsValue)
        {
            Name = name;
            ParameterCount = parameterCount;
            ReturnsValue = returnsValue;
            EntryPoint = -1;
            LocalCount = parameterCount;
        }

        public string Name { get; }

        public int EntryPoint { get; set; }

        public int ParameterCount { get; }

        public int LocalCount { get; set; }

        public bool ReturnsValue { get; }
    }

    public enum VariableKind
    {
        Global,
        Local,
    }

    public readonly record struct VariableRef(VariableKind Kind, int Index);

    private readonly Dictionary<string, int> _globals = new();
    private Dictionary<string, int>? _locals;
    private int _nextLocal;
    private readonly Dictionary<string, FunctionEntry> _functions = new();

    public int GlobalCount => _globals.Count;

    public int CurrentLocalCounter => _nextLocal;

    public void DeclareGlobal(string name)
    {
        if (_globals.ContainsKey(name))
        {
            throw new InvalidOperationException($"Duplicate global variable '{name}'");
        }

        _globals[name] = _globals.Count;
    }

    public void BeginFunctionScope(IReadOnlyList<string> parameterNames)
    {
        _locals = new();
        _nextLocal = 0;
        foreach (string name in parameterNames)
        {
            DeclareLocal(name);
        }
    }

    public int DeclareLocal(string name)
    {
        if (_locals is null)
        {
            throw new InvalidOperationException("No active function scope");
        }

        if (_locals.ContainsKey(name))
        {
            throw new InvalidOperationException($"Duplicate local/parameter name '{name}'");
        }

        _locals[name] = _nextLocal;
        return _nextLocal++;
    }

    public void EndFunctionScope()
    {
        _locals = null;
        _nextLocal = 0;
    }

    public VariableRef ResolveVariable(string name)
    {
        if (_locals is not null && _locals.TryGetValue(name, out int localIndex))
        {
            return new VariableRef(VariableKind.Local, localIndex);
        }

        if (_globals.TryGetValue(name, out int globalIndex))
        {
            return new VariableRef(VariableKind.Global, globalIndex);
        }

        throw new InvalidOperationException($"Undeclared variable '{name}'");
    }

    public void DeclareFunction(string name, int parameterCount, bool returnsValue)
    {
        if (_functions.ContainsKey(name))
        {
            throw new InvalidOperationException($"Duplicate function name '{name}'");
        }

        _functions[name] = new FunctionEntry(name, parameterCount, returnsValue);
    }

    public FunctionEntry GetFunction(string name)
    {
        if (_functions.TryGetValue(name, out FunctionEntry? entry))
        {
            return entry;
        }

        throw new InvalidOperationException($"Undeclared function '{name}'");
    }

    public void SetFunctionEntryPoint(string name, int entryPoint)
    {
        GetFunction(name).EntryPoint = entryPoint;
    }

    public void SetFunctionLocalCount(string name, int localCount)
    {
        GetFunction(name).LocalCount = localCount;
    }

    public IReadOnlyCollection<FunctionEntry> Functions => _functions.Values;
}