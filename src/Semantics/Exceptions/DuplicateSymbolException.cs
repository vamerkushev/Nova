namespace Nova.Semantics.Exceptions;

#pragma warning disable RCS1194 // Конструкторы исключения не нужны, т.к. это не класс общего назначения.
/// <summary>
/// Исключение из-за повторного объявления символа с тем же именем.
/// </summary>
public class DuplicateSymbolException : SemanticException
{
    private DuplicateSymbolException(string name, string message)
        : base(message)
    {
        Name = name;
    }

    public string Name { get; }

    public static DuplicateSymbolException DuplicateVariable(string name)
    {
        return new DuplicateSymbolException(name, $"The variable name {name} is already used in the current scope");
    }

    public static DuplicateSymbolException DuplicateFunction(string name)
    {
        return new DuplicateSymbolException(name, $"The function name {name} is already used in the current scope");
    }
}
#pragma warning restore RCS1194