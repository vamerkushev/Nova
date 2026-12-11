using Nova.Ast;

namespace Nova.Ast.Expressions;

/// <summary>
/// Абстрактный подкласс выражения.
/// </summary>
public abstract class Expression : AstNode
{
    public NovaType? ResultType { get; set; }
}