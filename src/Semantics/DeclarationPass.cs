using Nova.Ast;
using Nova.Ast.Declarations;

namespace Nova.Semantics;

internal sealed class DeclarationPass : AbstractPass
{
    private readonly Dictionary<string, NovaType> _globals = new();
    private readonly Dictionary<string, FunctionDeclaration> _functions = new();

    public IReadOnlyDictionary<string, NovaType> Globals => _globals;

    public IReadOnlyDictionary<string, FunctionDeclaration> Functions => _functions;

    public override void Visit(VariableDeclaration node)
    {
        if (!_globals.TryAdd(node.Name, node.DeclaredType))
        {
            throw new InvalidOperationException($"Duplicate global variable '{node.Name}'");
        }
    }

    public override void Visit(FunctionDeclaration node)
    {
        if (!_functions.TryAdd(node.Name, node))
        {
            throw new InvalidOperationException($"Duplicate function name '{node.Name}'");
        }
    }
}