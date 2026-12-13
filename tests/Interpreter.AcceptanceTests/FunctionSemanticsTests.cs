using Nova.Interpreter;
using Nova.Semantics.Exceptions;
using Nova.TestDoubles;
using Nova.VirtualMachine.Exceptions;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class FunctionSemanticsTests
{
    [Theory]
    [MemberData(nameof(GetInvalidCountArgumentData))]
    public void Invalid_Count_Argument(string statement, string message)
    {
        AssertSemanticError($"pulsar identity(x: quantum): quantum {{ pulse x; }} pulsar bigbang(): vacuum {{ transmitln(1); {statement} }}", message);
    }

    public static TheoryData<string, string> GetInvalidCountArgumentData()
    {
        return new TheoryData<string, string>
        {
            { "identity();", "Function 'identity' expects 1 arguments, got 0" },
            { "identity(10, 20);", "Function 'identity' expects 1 arguments, got 2" },
        };
    }

    [Theory]
    [MemberData(nameof(GetCheckReturnValueInFuncData))]
    public void Checks_Return_Value_In_Func(string type, string body, string message)
    {
        AssertSemanticError($"pulsar bigbang(): vacuum {{ transmitln(1); }} pulsar f(): {type} {{ {body} }}", $"Function 'f' {message}");
    }

    public static TheoryData<string, string, string> GetCheckReturnValueInFuncData()
    {
        return new TheoryData<string, string, string>
        {
            { "quantum", "", "must return a value" },
            { "quantum", "pulse;", "must return a value" },
            { "vacuum", "pulse 1;", "cannot return a value" },
        };
    }

    [Theory]
    [MemberData(nameof(GetVacuumCallInValueData))]
    public void Vacuum_Call_In_Value(string source)
    {
        AssertSemanticError(source + " pulsar f(): vacuum {}", "Function 'f' does not return a value");
    }

    public static TheoryData<string> GetVacuumCallInValueData()
    {
        return new TheoryData<string>
        {
            "pulsar bigbang(): vacuum { transmitln(f()); }",
            "pulsar bigbang(): vacuum { transmitln(1 + f()); }",
            "pulsar bigbang(): vacuum { -f(); }",
            "pulsar bigbang(): vacuum { particle x: quantum = f(); }",
            "pulsar bigbang(): vacuum { particle x: quantum; x = f(); }",
            "particle x: quantum = f(); pulsar bigbang(): vacuum {}",
            "pulsar g(): quantum { pulse f(); } pulsar bigbang(): vacuum {}",
            "pulsar g(x: quantum): vacuum {} pulsar bigbang(): vacuum { g(f()); }",
        };
    }

    [Fact]
    public void Local_Assignment_Close_Global()
    {
        FakeEnvironment environment = new();
        new NovaInterpreter(environment).Run("""
            particle x: quantum = 10;
            pulsar local(): vacuum {
                particle x: quantum = x + 1;
                x = x + 1;
                transmitln(x);
            }
            pulsar bigbang(): vacuum {
                local();
                transmitln(x);
            }
            """);

        Assert.Equal("12\n10\n", environment.Output);
    }

    [Fact]
    public void Read_Uninit_Variable()
    {
        FakeEnvironment environment = new();
        RuntimeErrorException error = Assert.Throws<RuntimeErrorException>(() =>
            new NovaInterpreter(environment).Run("pulsar bigbang(): vacuum { particle x: quantum; transmitln(1); transmitln(x); }"));

        Assert.Equal("Read of an uninitialized variable", error.Message);
        Assert.Equal("1\n", environment.Output);
    }

    private static void AssertSemanticError(string source, string message)
    {
        FakeEnvironment environment = new();
        InvalidOperationException error = Assert.ThrowsAny<InvalidOperationException>(() => new NovaInterpreter(environment).Run(source));
        Assert.Equal(message, error.Message);
        Assert.Equal("", environment.Output);
    }
}