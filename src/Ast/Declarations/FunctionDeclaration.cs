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
        : this(name, parameters, returnsValue ? NovaType.Quantum : NovaType.Vacuum, body)
    {
    }

    public FunctionDeclaration(
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        NovaType returnType,
        BlockStatement body)
    {
        Name = name;
        Parameters = parameters;
        ReturnType = returnType;
        Body = body;
    }

    public string Name { get; }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    public NovaType ReturnType { get; }

    public bool ReturnsValue => ReturnType != NovaType.Vacuum;

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}