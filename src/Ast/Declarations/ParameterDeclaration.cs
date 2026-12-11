using Nova.Ast;

namespace Nova.Ast.Declarations;

/// <summary>
/// Узел, представляющий параметр функции.
/// </summary>
public sealed class ParameterDeclaration : AstNode
{
    public ParameterDeclaration(string name, NovaType declaredType = NovaType.Quantum)
    {
        Name = name;
        DeclaredType = declaredType;
    }

    public NovaType DeclaredType { get; }

    public string Name { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}