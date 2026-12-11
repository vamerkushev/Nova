namespace Nova.Ast.Expressions;

public sealed class ConversionExpression(NovaType targetType, Expression operand) : Expression
{
    public NovaType TargetType { get; } = targetType;

    public Expression Operand { get; } = operand;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}