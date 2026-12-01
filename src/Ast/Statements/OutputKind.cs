namespace Nova.Ast.Statements;

/// <summary>
/// Вид операции вывода.
/// </summary>
public enum OutputKind
{
    /// <summary>
    /// Вывод значения без переноса строки.
    /// </summary>
    Transmit,

    /// <summary>
    /// Вывод значения с переносом строки.
    /// </summary>
    Transmitln,
}