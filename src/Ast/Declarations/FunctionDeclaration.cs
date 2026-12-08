using Nova.Ast.Statements;

namespace Nova.Ast.Declarations;

/// <summary>
/// Объявление пользовательской функции.
/// </summary>
public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        bool returnsValue,
        BlockStatement body)
    {
        Name = name;
        Parameters = parameters;
        ReturnsValue = returnsValue;
        Body = body;
    }

    public string Name { get; }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    public bool ReturnsValue { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}