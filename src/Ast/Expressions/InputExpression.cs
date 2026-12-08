namespace Nova.Ast.Expressions;

public sealed class InputExpression : Expression
{
    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}