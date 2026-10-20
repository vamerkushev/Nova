using System.Globalization;

namespace Nova.VirtualMachine;

/// <summary>
/// Представляет значение на стеке вычислений виртуальной машины.
/// </summary>
public class Value
{
    private readonly object _value;

    public Value(int value)
    {
        _value = value;
    }

    /// <summary>
    /// Возвращает значение в виде целого числа типа quantum.
    /// </summary>
    public int AsInt()
    {
        return _value switch
        {
            int i => i,
            _ => throw new InvalidOperationException($"Value {this} is not an integer"),
        };
    }

    /// <summary>
    /// Форматирует значение так, как его выводит программа.
    /// </summary>
    public override string ToString()
    {
        return _value switch
        {
            int i => i.ToString(CultureInfo.InvariantCulture),
            _ => throw new NotImplementedException(),
        };
    }
}