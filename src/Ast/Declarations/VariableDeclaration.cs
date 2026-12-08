using Nova.Ast.Expressions;

namespace Nova.Ast.Declarations;

/// <summary>
///  Узел дерева, представляющий объявление переменной.
///  У переменной может быть указан тип и всегда указано начальное значение.
/// </summary>
public sealed class VariableDeclaration : Declaration
{
    public VariableDeclaration(string name, Expression? initializer)
    {
        Name = name;
        Initializer = initializer;
    }

    public string Name { get; }

    public Expression? Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}