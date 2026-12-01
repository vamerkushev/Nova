using Nova.Ast.Expressions;

namespace Nova.Ast.Statements;

/// <summary>
/// Блок инструкций-выражений, вычисление с отбрасыванием результата.
/// </summary>
public sealed class ExpressionStatement : Statement
{
    public ExpressionStatement(Expression value)
    {
        Value = value;
    }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}