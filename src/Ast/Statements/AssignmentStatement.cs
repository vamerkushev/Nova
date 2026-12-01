using Nova.Ast.Expressions;

namespace Nova.Ast.Statements;

/// <summary>
/// Блок инструкций присваивания переменной.
/// </summary>
public sealed class AssignmentStatement : Statement
{
    public AssignmentStatement(string target, Expression value)
    {
        Target = target;
        Value = value;
    }

    public string Target { get; }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}