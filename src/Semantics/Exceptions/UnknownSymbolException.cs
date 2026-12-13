namespace Nova.Semantics.Exceptions;

#pragma warning disable RCS1194 // Конструкторы исключения не нужны, т.к. это не класс общего назначения.
/// <summary>
/// Исключение из-за отсутствия символа с указанным именем.
/// </summary>
public class UnknownSymbolException : SemanticException
{
    private UnknownSymbolException(string name, string message)
        : base(message)
    {
        Name = name;
    }

    public string Name { get; }

    public static UnknownSymbolException UndefinedVariable(string name)
    {
        return new UnknownSymbolException(name, $"Nor variable neither function {name} is defined in the current scope");
    }

    public static UnknownSymbolException UndefinedFunction(string name)
    {
        return new UnknownSymbolException(name, $"Function {name} is not defined in the current scope");
    }
}
#pragma warning restore RCS1194