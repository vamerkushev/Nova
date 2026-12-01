namespace Nova.Ast.Expressions;

public sealed class IntegerLiteral : Expression
{
    public IntegerLiteral(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}