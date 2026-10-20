namespace Nova.VirtualMachine.Exceptions;

/// <summary>
/// Исключение вызывается при ошибке выполнения программы.
/// </summary>
public class RuntimeErrorException : Exception
{
    public RuntimeErrorException()
    {
    }

    public RuntimeErrorException(string message)
        : base(message)
    {
    }

    public RuntimeErrorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}