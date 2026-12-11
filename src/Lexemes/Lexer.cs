using System.Globalization;
using System.Text;

namespace Nova.Lexemes;

public class Lexer
{
    /// <summary>
    /// Соответствие между текстом встроенной функции и ключевого слова с видом токена.
    /// </summary>
    private static readonly Dictionary<string, TokenType> Keywords = new()
    {
        {
            "transmit", TokenType.Transmit
        },
        {
            "transmitln", TokenType.Transmitln
        },
        {
            "receiveParticle", TokenType.ReceiveParticle
        },
        {
            "magnitude", TokenType.Magnitude
        },
        {
            "pulsar", TokenType.Pulsar
        },
        {
            "particle", TokenType.Particle
        },
        {
            "galaxy", TokenType.Galaxy
        },
        {
            "observe", TokenType.Observe
        },
        {
            "ignore", TokenType.Ignore
        },
        {
            "spin", TokenType.Spin
        },
        {
            "escape", TokenType.Escape
        },
        {
            "warp", TokenType.Warp
        },
        {
            "pulse", TokenType.Pulse
        },
        {
            "quantum", TokenType.Quantum
        },
        {
            "dipole", TokenType.Dipole
        },
        {
            "plasma", TokenType.Plasma
        },
        {
            "receivePlasma", TokenType.ReceivePlasma
        },
        {
            "toPlasma", TokenType.ToPlasma
        },
        {
            "toQuantum", TokenType.ToQuantum
        },
        {
            "wave", TokenType.Wave
        },
        {
            "vacuum", TokenType.Vacuum
        },
        {
            "matter", TokenType.Matter
        },
        {
            "antimatter", TokenType.Antimatter
        },
    };

    /// <summary>
    /// Соответствие между escape-последовательностями строковых литералов.
    /// </summary>
    private static readonly Dictionary<char, char> SimpleEscapes = new()
    {
        {
            'n', '\n'
        },
        {
            'r', '\r'
        },
        {
            't', '\t'
        },
        {
            '"', '\"'
        },
        {
            '\\', '\\'
        },
    };

    private readonly TextScanner _scanner;

    public Lexer(string code)
    {
        _scanner = new TextScanner(code);
    }

    /// <summary>
    /// Возвращает очередной токен.
    /// </summary>
    public Token ParseToken()
    {
        SkipWhiteSpacesAndComments();

        if (_scanner.IsEnd())
        {
            return new Token(TokenType.EndOfFile);
        }

        char ch = _scanner.Peek();

        if (char.IsAsciiLetter(ch) || ch == '_')
        {
            return ParseIdentifierOrKeyword();
        }

        if (char.IsAsciiDigit(ch))
        {
            return ParseNumberLiteral();
        }

        if (ch == '"')
        {
            return ParseStringLiteral();
        }

        return ParseOperatorOrSeparator();
    }

    /// <summary>
    /// Разбирает идентификатор или ключевое слово.
    /// </summary>
    private Token ParseIdentifierOrKeyword()
    {
        string value = ReadIdentifier();

        if (Keywords.TryGetValue(value, out TokenType type))
        {
            return new Token(type);
        }

        return new Token(TokenType.Identifier, value);
    }

    private Token ParseNumberLiteral()
    {
        string integerPart = ReadDigits();
        string text = integerPart;
        if (_scanner.Peek() == '.' && char.IsAsciiDigit(_scanner.Peek(1)))
        {
            _scanner.Advance();
            text += "." + ReadDigits();
        }

        if (_scanner.Peek() is 'e' or 'E')
        {
            text += _scanner.Peek();
            _scanner.Advance();
            if (_scanner.Peek() is '+' or '-')
            {
                text += _scanner.Peek();
                _scanner.Advance();
            }

            string exponent = ReadDigits();
            if (exponent.Length == 0)
            {
                return new Token(TokenType.InvalidNumberError, text + ReadIdentifier());
            }

            text += exponent;
        }

        if (IsIdentifierStart(_scanner.Peek()))
        {
            return new Token(TokenType.InvalidNumberError, text + ReadIdentifier());
        }

        if (text.Length == integerPart.Length)
        {
            return ParseIntLiteral(integerPart);
        }

        if ((integerPart.Length > 1 && integerPart[0] == '0') ||
            !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
            !double.IsFinite(value))
        {
            return new Token(TokenType.InvalidNumberError, text);
        }

        return new Token(TokenType.RealLiteral, value);
    }

    private string ReadDigits()
    {
        StringBuilder sb = new();
        for (char ch = _scanner.Peek(); char.IsAsciiDigit(ch); ch = _scanner.Peek())
        {
            sb.Append(ch);
            _scanner.Advance();
        }

        return sb.ToString();
    }

    private string ReadIdentifier()
    {
        StringBuilder sb = new();
        for (char ch = _scanner.Peek();
             char.IsAsciiLetter(ch) || ch == '_' || char.IsAsciiDigit(ch);
             ch = _scanner.Peek())
        {
            sb.Append(ch);
            _scanner.Advance();
        }

        return sb.ToString();
    }

    /// <summary>
    /// Разбирает строку цифр в int.
    /// Возвращает InvalidNumberError, если:
    /// 1) многозначный литерал начинается с нуля
    /// 2) значение выходит за пределы типа int
    /// </summary>
    private Token ParseIntLiteral(string digits)
    {
        if (digits.Length > 1 && digits[0] == '0')
        {
            return new Token(TokenType.InvalidNumberError, digits);
        }

        if (!int.TryParse(digits, CultureInfo.InvariantCulture, out int value))
        {
            return new Token(TokenType.InvalidNumberError, digits);
        }

        return new Token(TokenType.IntLiteral, value);
    }

    private static bool IsIdentifierStart(char ch)
    {
        return char.IsAsciiLetter(ch) || ch == '_';
    }

    /// <summary>
    /// Разбирает литерал строки.
    /// Возвращает ошибку IncompleteStringError, если:
    /// 1) встречает неизвестную escape-последовательность
    /// 2) у строки нет закрывающей кавычки
    /// 3) внутри строки встречается LF или CR
    /// </summary>
    private Token ParseStringLiteral()
    {
        StringBuilder valueBuilder = new();
        bool hasError = false;

        _scanner.Advance();

        for (char ch = _scanner.Peek(); ch != '"'; ch = _scanner.Peek())
        {
            if (_scanner.IsEnd() || IsNewLine(ch))
            {
                return new Token(TokenType.IncompleteStringError, valueBuilder.ToString());
            }

            if (ch == '\\')
            {
                if (!DecodeEscapeSequence(valueBuilder))
                {
                    hasError = true;
                    valueBuilder.Append('\\');
                }
            }
            else
            {
                valueBuilder.Append(ch);
                _scanner.Advance();
            }
        }

        _scanner.Advance();

        if (hasError)
        {
            return new Token(TokenType.InvalidEscapeError, valueBuilder.ToString());
        }

        return new Token(TokenType.StringLiteral, valueBuilder.ToString());
    }

    /// <summary>
    /// Разбирает escape-последовательность после обратного слеша.
    /// </summary>
    private bool DecodeEscapeSequence(StringBuilder valueBuilder)
    {
        _scanner.Advance();

        char ch = _scanner.Peek();
        if (SimpleEscapes.TryGetValue(ch, out char unescaped))
        {
            _scanner.Advance();
            valueBuilder.Append(unescaped);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Разбирает оператор, скобку или разделитель.
    /// </summary>
    private Token ParseOperatorOrSeparator()
    {
        char ch = _scanner.Peek();

        switch (ch)
        {
            case '.':
                _scanner.Advance();
                return new Token(TokenType.Dot);

            case '!':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.NotEqual);
                }

                return new Token(TokenType.Not);

            case '-':
                _scanner.Advance();
                return new Token(TokenType.Minus);

            case '*':
                _scanner.Advance();
                return new Token(TokenType.Multiply);

            case '/':
                _scanner.Advance();
                return new Token(TokenType.Divide);

            case '%':
                _scanner.Advance();
                return new Token(TokenType.Modulo);

            case '+':
                _scanner.Advance();
                return new Token(TokenType.Plus);

            case '<':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.LessThanOrEqual);
                }

                return new Token(TokenType.LessThan);

            case '>':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.GreaterThanOrEqual);
                }

                return new Token(TokenType.GreaterThan);

            case '=':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.Equal);
                }

                return new Token(TokenType.Assign);

            case '&':
                _scanner.Advance();
                if (_scanner.Peek() == '&')
                {
                    _scanner.Advance();
                    return new Token(TokenType.And);
                }

                return new Token(TokenType.UnknownSymbolError, "&");

            case '|':
                _scanner.Advance();
                if (_scanner.Peek() == '|')
                {
                    _scanner.Advance();
                    return new Token(TokenType.Or);
                }

                return new Token(TokenType.UnknownSymbolError, "|");

            case '(':
                _scanner.Advance();
                return new Token(TokenType.OpenParenthesis);

            case ')':
                _scanner.Advance();
                return new Token(TokenType.CloseParenthesis);

            case '[':
                _scanner.Advance();
                return new Token(TokenType.OpenBracket);

            case ']':
                _scanner.Advance();
                return new Token(TokenType.CloseBracket);

            case '{':
                _scanner.Advance();
                return new Token(TokenType.OpenBrace);

            case '}':
                _scanner.Advance();
                return new Token(TokenType.CloseBrace);

            case ';':
                _scanner.Advance();
                return new Token(TokenType.Semicolon);

            case ',':
                _scanner.Advance();
                return new Token(TokenType.Comma);

            case ':':
                _scanner.Advance();
                return new Token(TokenType.Colon);
        }

        _scanner.Advance();
        return new Token(TokenType.UnknownSymbolError, ch.ToString());
    }

    /// <summary>
    /// Пропускает пробельные символы и комментарии, пока не встретит лексему.
    /// </summary>
    private void SkipWhiteSpacesAndComments()
    {
        while (true)
        {
            if (SkipWhiteSpace() || SkipLineComment())
            {
                continue;
            }

            break;
        }
    }

    /// <summary>
    /// Пропускает пробельные символы, пока не встретит иной символ.
    /// </summary>
    private bool SkipWhiteSpace()
    {
        bool skipped = false;
        while (IsWhiteSpace(_scanner.Peek()))
        {
            _scanner.Advance();
            skipped = true;
        }

        return skipped;
    }

    /// <summary>
    /// Пропускает комментарий вида "//..." до конца строки или файла.
    /// </summary>
    private bool SkipLineComment()
    {
        if (_scanner.Peek() == '/' && _scanner.Peek(1) == '/')
        {
            _scanner.Advance();
            _scanner.Advance();

            while (!_scanner.IsEnd() && !IsNewLine(_scanner.Peek()))
            {
                _scanner.Advance();
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// Проверяет, является ли символ пробельным.
    /// </summary>
    private static bool IsWhiteSpace(char ch)
    {
        return ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r' || ch == '\f';
    }

    /// <summary>
    /// Проверяет, является ли символ переводом строки.
    /// </summary>
    private static bool IsNewLine(char ch)
    {
        return ch == '\n' || ch == '\r';
    }
}