namespace Nova.VirtualMachine;

/// <summary>
/// Описывает точку входа, параметры и локальные переменные функции.
/// </summary>
public sealed record VmFunction(int EntryPoint, int ParameterCount, int LocalCount, bool ReturnsValue);