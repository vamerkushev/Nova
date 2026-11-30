using System.Text;

using Nova.VirtualMachine;

namespace VirtualMachine.UnitTests.TestDoubles;

/// <summary>
/// Имитирует потоки ввода и вывода для тестов.
/// </summary>
public class FakeEnvironment : IEnvironment
{
    private readonly StringReader _input;
    private readonly StringBuilder _output = new();

    public FakeEnvironment(string input = "")
    {
        _input = new StringReader(input);
    }

    public string Output => _output.ToString();

    public string? ReadLine()
    {
        return _input.ReadLine();
    }

    public void Write(string text)
    {
        _output.Append(text);
    }
}