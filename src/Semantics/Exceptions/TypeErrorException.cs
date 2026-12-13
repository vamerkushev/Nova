using Nova.Ast;

namespace Nova.Semantics.Exceptions;

#pragma warning disable RCS1194 // Конструкторы исключения не нужны, т.к. это не класс общего назначения.
/// <summary>
/// Исключение из-за несовместимых типов данных в программе.
/// </summary>
public class TypeErrorException : SemanticException
{
    public TypeErrorException(string message)
        : base(message)
    {
    }

    public TypeErrorException(string category, NovaType expected, NovaType actual)
        : base($"Type mismatch: {category} must be of type {TypeName(expected)}, got {TypeName(actual)}")
    {
    }

    private static string TypeName(NovaType type) => type.ToString().ToLowerInvariant();
}
#pragma warning restore RCS1194