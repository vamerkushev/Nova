using Nova.Ast.Attributes;
using Nova.Ast.Expressions;

namespace Nova.Ast.Statements;

/// <summary>
/// Блок инструкций присваивания переменной.
/// </summary>
public sealed class AssignmentStatement : Statement
{
    private AstAttribute<NovaType> _targetType;

    public AssignmentStatement(string target, Expression value)
    {
        Target = target;
        Value = value;
    }

    public string Target { get; }

    public Expression Value { get; }

    public NovaType TargetType
    {
        get => _targetType.Get();
        set => _targetType.Set(value);
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}