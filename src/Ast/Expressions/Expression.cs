using Nova.Ast.Attributes;

namespace Nova.Ast.Expressions;

/// <summary>
/// Абстрактный подкласс выражения.
/// </summary>
public abstract class Expression : AstNode
{
    private AstAttribute<NovaType> _resultType;

    /// <summary>
    /// Тип результата выражения.
    /// </summary>
    public NovaType ResultType
    {
        get => _resultType.Get();

        set => _resultType.Set(value);
    }
}