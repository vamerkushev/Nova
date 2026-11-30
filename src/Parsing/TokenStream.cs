using Nova.Lexemes;

namespace Nova.Parsing;

/// <summary>
/// Представляет поток токенов с двумя операциями:
///  - Peek() возвращает текущий токен;
///  - Advance() переходит к следующему токену.
/// </summary>
public class TokenStream
{
    private readonly Lexer _lexer;
    private Token _currentToken;

    public TokenStream(Lexer lexer)
    {
        _lexer = lexer ?? throw new ArgumentNullException(nameof(lexer));
        _currentToken = _lexer.ParseToken();
    }

    /// <summary>
    /// Возвращает текущий токен без его извлечения из потока.
    /// </summary>
    public Token Peek()
    {
        return _currentToken;
    }

    /// <summary>
    /// Переходит к следующему токену в потоке.
    /// </summary>
    public void Advance()
    {
        _currentToken = _lexer.ParseToken();
    }
}