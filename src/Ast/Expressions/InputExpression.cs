namespace Nova.Ast.Expressions;

public sealed class InputExpression : Expression
{
    public InputExpression(NovaType inputType = NovaType.Quantum)
    {
        InputType = inputType;
    }

    public NovaType InputType { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}