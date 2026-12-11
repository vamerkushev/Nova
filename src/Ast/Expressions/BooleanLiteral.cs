namespace Nova.Ast.Expressions;

public sealed class BooleanLiteral(bool value) : Expression
{
    public bool Value { get; } = value;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}