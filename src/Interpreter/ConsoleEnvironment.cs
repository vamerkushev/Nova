using Nova.VirtualMachine;

namespace Nova.Interpreter;

/// <summary>
/// Связывает потоки ввода и вывода виртуальной машины с консолью.
/// </summary>
public class ConsoleEnvironment : IEnvironment
{
    public string? ReadLine()
    {
        return Console.ReadLine();
    }

    public void Write(string text)
    {
        Console.Write(text);
    }
}