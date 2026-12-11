namespace Nova.Ast.Expressions;

public sealed class RealLiteral(double value) : Expression
{
    public double Value { get; } = value;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}