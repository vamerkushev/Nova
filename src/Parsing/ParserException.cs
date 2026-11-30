using Nova.Lexemes;

namespace Nova.Parsing;

#pragma warning disable RCS1194 // Конструкторы исключения не нужны, т.к. это не класс общего назначения.
/// <summary>
/// Исключение, возникающее при синтаксической ошибке в исходном коде.
/// </summary>
public class ParserException : Exception
{
    public ParserException(string message)
        : base(message)
    {
    }

    public ParserException(string message, Token actualToken)
        : base($"{message} (actual token: {actualToken.Type} '{actualToken.Value}')")
    {
    }
}
#pragma warning restore RCS1194