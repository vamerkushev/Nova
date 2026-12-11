namespace Nova.Lexemes;

public enum TokenType
{
    // Встроенные функции

    /// <summary>
    /// Встроенная функция transmit.
    /// </summary>
    Transmit,

    /// <summary>
    /// Встроенная функция transmitln.
    /// </summary>
    Transmitln,

    /// <summary>
    /// Встроенная функция receiveParticle.
    /// </summary>
    ReceiveParticle,

    /// <summary>
    /// Встроенная функция magnitude.
    /// </summary>
    Magnitude,

    // Ключевые слова

    /// <summary>
    /// Ключевое слово pulsar.
    /// </summary>
    Pulsar,

    /// <summary>
    /// Ключевое слово particle.
    /// </summary>
    Particle,

    /// <summary>
    /// Ключевое слово galaxy.
    /// </summary>
    Galaxy,

    /// <summary>
    /// Ключевое слово observe.
    /// </summary>
    Observe,

    /// <summary>
    /// Ключевое слово ignore.
    /// </summary>
    Ignore,

    /// <summary>
    /// Ключевое слово spin.
    /// </summary>
    Spin,

    /// <summary>
    /// Ключевое слово escape.
    /// </summary>
    Escape,

    /// <summary>
    /// Ключевое слово warp.
    /// </summary>
    Warp,

    /// <summary>
    /// Ключевое слово pulse.
    /// </summary>
    Pulse,

    /// <summary>
    /// Ключевое слово quantum.
    /// </summary>
    Quantum,

    /// <summary>
    /// Ключевое слово dipole.
    /// </summary>
    Dipole,

    /// <summary>
    /// Ключевое слово wave.
    /// </summary>
    Wave,

    /// <summary>
    /// Ключевое слово vacuum.
    /// </summary>
    Vacuum,

    /// <summary>
    /// Булев литерал matter.
    /// </summary>
    Matter,

    /// <summary>
    /// Булев литерал antimatter.
    /// </summary>
    Antimatter,

    // Операторы

    /// <summary>
    /// Оператор доступа к полю ".".
    /// </summary>
    Dot,

    /// <summary>
    /// Оператор логического "не" "!".
    /// </summary>
    Not,

    /// <summary>
    /// Оператор вычитания "-".
    /// </summary>
    Minus,

    /// <summary>
    /// Оператор умножения "*".
    /// </summary>
    Multiply,

    /// <summary>
    /// Оператор деления "/".
    /// </summary>
    Divide,

    /// <summary>
    /// Оператор остатка от деления "%".
    /// </summary>
    Modulo,

    /// <summary>
    /// Оператор сложения "+".
    /// </summary>
    Plus,

    /// <summary>
    /// Оператор сравнения "меньше".
    /// </summary>
    LessThan,

    /// <summary>
    /// Оператор сравнения "меньше или равно".
    /// </summary>
    LessThanOrEqual,

    /// <summary>
    /// Оператор сравнения "больше".
    /// </summary>
    GreaterThan,

    /// <summary>
    /// Оператор сравнения "больше или равно".
    /// </summary>
    GreaterThanOrEqual,

    /// <summary>
    /// Оператор сравнения "равно" "==".
    /// </summary>
    Equal,

    /// <summary>
    /// Оператор сравнения "не равно".
    /// </summary>
    NotEqual,

    /// <summary>
    /// Оператор логического "и".
    /// </summary>
    And,

    /// <summary>
    /// Оператор логического "или".
    /// </summary>
    Or,

    /// <summary>
    /// Оператор присваивания "=".
    /// </summary>
    Assign,

    // Скобки

    /// <summary>
    /// Открывающая круглая скобка.
    /// </summary>
    OpenParenthesis,

    /// <summary>
    /// Закрывающая круглая скобка.
    /// </summary>
    CloseParenthesis,

    /// <summary>
    /// Открывающая квадратная скобка.
    /// </summary>
    OpenBracket,

    /// <summary>
    /// Закрывающая квадратная скобка.
    /// </summary>
    CloseBracket,

    /// <summary>
    /// Открывающая фигурная скобка.
    /// </summary>
    OpenBrace,

    /// <summary>
    /// Закрывающая фигурная скобка.
    /// </summary>
    CloseBrace,

    // Разделители

    /// <summary>
    /// Точка с запятой.
    /// </summary>
    Semicolon,

    /// <summary>
    /// Запятая.
    /// </summary>
    Comma,

    /// <summary>
    /// Двоеточие.
    /// </summary>
    Colon,

    // Литералы и идентификаторы

    /// <summary>
    /// Идентификатор.
    /// </summary>
    Identifier,

    /// <summary>
    /// Литерал целого числа.
    /// </summary>
    IntLiteral,

    /// <summary>
    /// Литерал строки.
    /// </summary>
    StringLiteral,

    // Служебные

    /// <summary>
    /// Неверное число.
    /// </summary>
    InvalidNumberError,

    /// <summary>
    /// Строка не прочитана до конца.
    /// </summary>
    IncompleteStringError,

    /// <summary>
    /// Ошибка разбора escape-последовательности.
    /// </summary>
    InvalidEscapeError,

    /// <summary>
    /// Неизвестный символ.
    /// </summary>
    UnknownSymbolError,

    /// <summary>
    /// Конец потока токенов.
    /// </summary>
    EndOfFile,

    /// <summary>
    /// Ключевое слово plasma.
    /// </summary>
    Plasma,

    /// <summary>
    /// Встроенная функция receivePlasma.
    /// </summary>
    ReceivePlasma,

    /// <summary>
    /// Встроенная функция toPlasma.
    /// </summary>
    ToPlasma,

    /// <summary>
    /// Встроенная функция toQuantum.
    /// </summary>
    ToQuantum,

    /// <summary>
    /// Литерал вещественного числа.
    /// </summary>
    RealLiteral,
}