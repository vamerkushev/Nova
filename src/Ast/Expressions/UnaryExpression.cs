namespace Nova.Ast.Expressions;

public sealed class UnaryExpression : Expression
{
    public UnaryExpression(Expression operand, UnaryOperator op = UnaryOperator.Negate)
    {
        Operand = operand;
        Op = op;
    }

    public UnaryOperator Op { get; }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}