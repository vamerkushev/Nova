namespace Nova.Semantics.Exceptions;

#pragma warning disable RCS1194 // Конструкторы исключения не нужны, т.к. это не класс общего назначения.
/// <summary>
/// Базовый класс для всех ошибок семантического анализа.
/// </summary>
public abstract class SemanticException : InvalidOperationException
{
    protected SemanticException(string message)
        : base(message)
    {
    }
}

#pragma warning restore RCS1194