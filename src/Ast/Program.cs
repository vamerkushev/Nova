using Nova.Ast.Declarations;

namespace Nova.Ast;

/// <summary>
/// Корневой узел программы: список объявлений верхнего уровня.
/// </summary>
public sealed class Program : AstNode
{
    public const string EntryPointName = "bigbang";

    public Program(IReadOnlyList<Declaration> declarations) => Declarations = declarations;

    public IReadOnlyList<Declaration> Declarations { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}