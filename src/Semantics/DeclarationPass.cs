using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Semantics.Exceptions;

namespace Nova.Semantics;

internal sealed class DeclarationPass : AbstractPass
{
    private readonly Dictionary<string, NovaType> _globals = new();
    private readonly Dictionary<string, FunctionDeclaration> _functions = new();

    public IReadOnlyDictionary<string, NovaType> Globals
    {
        get { return _globals; }
    }

    public IReadOnlyDictionary<string, FunctionDeclaration> Functions
    {
        get { return _functions; }
    }

    public override void Visit(VariableDeclaration node)
    {
        if (!_globals.TryAdd(node.Name, node.DeclaredType))
        {
            throw DuplicateSymbolException.DuplicateVariable(node.Name);
        }
    }

    public override void Visit(FunctionDeclaration node)
    {
        if (!_functions.TryAdd(node.Name, node))
        {
            throw DuplicateSymbolException.DuplicateFunction(node.Name);
        }
    }
}