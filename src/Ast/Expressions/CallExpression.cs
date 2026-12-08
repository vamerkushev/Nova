namespace Nova.Ast.Expressions;

/// <summary>
/// Выражение доступа к переменной по имени с аргументами.
/// </summary>
public sealed class CallExpression : Expression
{
    public CallExpression(string functionName, IReadOnlyList<Expression> arguments)
    {
        FunctionName = functionName;
        Arguments = arguments;
    }

    public string FunctionName { get; }

    public IReadOnlyList<Expression> Arguments { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}