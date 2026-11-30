namespace Nova.VirtualMachine;

/// <summary>
/// Абстрагирует доступ виртуальной машины к потокам ввода и вывода.
/// </summary>
public interface IEnvironment
{
    /// <summary>
    /// Читает строку из потока ввода без символов переноса строки либо возвращает null, если ввод закончился.
    /// </summary>
    public string? ReadLine();

    /// <summary>
    /// Печатает текст в поток вывода.
    /// </summary>
    public void Write(string text);
}