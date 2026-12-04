namespace Nova.VirtualMachine.Exceptions;

#pragma warning disable RCS1194 // Каждая ошибка выполнения должна содержать сообщение.
/// <summary>
/// Исключение вызывается при ошибке выполнения программы.
/// </summary>
public class RuntimeErrorException : Exception
{
    public RuntimeErrorException(string message)
        : base(message)
    {
    }

    public RuntimeErrorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
#pragma warning restore RCS1194