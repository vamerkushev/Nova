using Nova.Ast.Expressions;

namespace Nova.Ast.Declarations;

/// <summary>
///  Узел дерева, представляющий объявление переменной.
///  Тип переменной обязателен, начальное значение можно опустить.
/// </summary>
public sealed class VariableDeclaration : Declaration
{
    public VariableDeclaration(string name, Expression? initializer, NovaType declaredType = NovaType.Quantum)
    {
        Name = name;
        DeclaredType = declaredType;
        Initializer = initializer;
    }

    public NovaType DeclaredType { get; }

    public string Name { get; }

    public Expression? Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}