namespace Nova.Ast.Expressions;

public enum BinaryOperator
{
    /// <summary>
    /// Сложение.
    /// </summary>
    Add,

    /// <summary>
    /// Вычитание.
    /// </summary>
    Subtract,

    /// <summary>
    /// Умножение.
    /// </summary>
    Multiply,

    /// <summary>
    /// Деление с округлением к нулю.
    /// </summary>
    Divide,

    /// <summary>
    /// Остаток от деления со знаком делимого.
    /// </summary>
    Modulo,
    LessThan,
    LessThanOrEqual,
    GreaterThan,
    GreaterThanOrEqual,
    Equal,
    NotEqual,
    And,
    Or,
}