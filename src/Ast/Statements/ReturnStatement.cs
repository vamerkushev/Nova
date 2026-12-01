using Nova.Ast.Expressions;

namespace Nova.Ast.Statements;

/// <summary>
/// Блок инструкций возврата из функции.
/// </summary>
public sealed class ReturnStatement : Statement
{
    public ReturnStatement(Expression? value)
    {
        Value = value;
    }

    public Expression? Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}