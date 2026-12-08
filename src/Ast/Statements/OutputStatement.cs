using Nova.Ast.Expressions;

namespace Nova.Ast.Statements;

public sealed class OutputStatement : Statement
{
    public OutputStatement(OutputKind kind, Expression value)
    {
        Kind = kind;
        Value = value;
    }

    public OutputKind Kind { get; }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}