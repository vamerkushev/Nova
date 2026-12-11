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

    public Value(double value)
    {
        _value = value;
    }

    public Value(bool value)
    {
        _value = value;
    }

    internal bool IsReal => _value is double;

    public double AsDouble() => (double)_value;

    public bool AsBool() => (bool)_value;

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
            double d => d.ToString("R", CultureInfo.InvariantCulture),
            bool b => b ? "matter" : "antimatter",
            _ => throw new NotImplementedException(),
        };
    }

    internal bool HasSameValue(Value other) => _value.Equals(other._value);
}