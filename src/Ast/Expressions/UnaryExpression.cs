namespace Nova.Ast.Expressions;

public sealed class UnaryExpression : Expression
{
    public UnaryExpression(Expression operand)
    {
        Operand = operand;
    }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}