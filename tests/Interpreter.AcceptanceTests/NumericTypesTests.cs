using System.Globalization;

using Nova.Interpreter;
using Nova.Semantics.Exceptions;
using Nova.TestDoubles;
using Nova.VirtualMachine.Exceptions;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class NumericTypesTests
{
    [Fact]
    public void ReadsCalculatesConvertsAndPrintsInRussianCulture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        try
        {
            FakeEnvironment environment = new("7\n1.25e1");
            new NovaInterpreter(environment).Run("""
                particle scale: plasma = 2.0;

                pulsar divide(value: plasma, divisor: plasma): plasma {
                    pulse value / divisor;
                }

                pulsar bigbang(): vacuum {
                    particle whole: quantum = receiveParticle();
                    particle real: plasma = receivePlasma();
                    real = -real;
                    transmitln(whole / 2);
                    transmitln(divide(toPlasma(whole), scale));
                    transmitln(toQuantum(real));
                    transmitln(real + 2.0 * 3.0 - 0.5);
                    transmitln(real < 0.0 && scale == 2.0);
                    transmitln(whole % 2);
                }
                """);
            Assert.Equal("3\n3.5\n-12\n-7\nmatter\n1\n", environment.Output);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    public static TheoryData<string> GetRejectsInvalidTypesBeforeExecutionData() => new()
    {
        "particle x: plasma = 1;",
        "particle x: quantum; x = 1.0;",
        "particle x: plasma = matter;",
        "1.0 + 1;",
        "1.0 == 1;",
        "1.0 < 1;",
        "1.0 % 1.0;",
        "toPlasma(1.0);",
        "toQuantum(matter);",
        "toQuantum(1);",
        "f(1);",
    };

    [Theory]
    [MemberData(nameof(GetRejectsInvalidTypesBeforeExecutionData))]
    public void RejectsInvalidTypesBeforeExecution(string statement)
    {
        FakeEnvironment environment = new();
        string source = $"pulsar f(x: plasma): plasma {{ pulse x; }} "
            + $"pulsar bigbang(): vacuum {{ transmitln(1); {statement} }}";
        Assert.ThrowsAny<InvalidOperationException>(() => new NovaInterpreter(environment).Run(source));
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string> GetRejectsWrongReturnTypeInUnusedFunctionData() => new()
    {
        "pulsar f(): plasma { pulse 1; }",
        "pulsar f(): dipole { pulse 1; }",
    };

    [Theory]
    [MemberData(nameof(GetRejectsWrongReturnTypeInUnusedFunctionData))]
    public void RejectsWrongReturnTypeInUnusedFunction(string declaration)
    {
        FakeEnvironment environment = new();
        string source = declaration + " pulsar bigbang(): vacuum { transmitln(1); }";
        Assert.ThrowsAny<InvalidOperationException>(() => new NovaInterpreter(environment).Run(source));
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetHandlesConversionBoundariesAndScientificNotationData() => new()
    {
        { "toQuantum(2147483647.9)", "2147483647" },
        { "toQuantum(-2147483648.9)", "-2147483648" },
        { "2.25e-2", "0.0225" },
    };

    [Theory]
    [MemberData(nameof(GetHandlesConversionBoundariesAndScientificNotationData))]
    public void HandlesConversionBoundariesAndScientificNotation(string expression, string expected)
    {
        FakeEnvironment environment = new();
        new NovaInterpreter(environment).Run($"pulsar bigbang(): vacuum {{ transmitln({expression}); }}");
        Assert.Equal(expected + "\n", environment.Output);
    }

    public static TheoryData<string, string> GetRejectsRuntimeArithmeticErrorsData() => new()
    {
        { "toQuantum(2147483648.0)", "Integer overflow" },
        { "toQuantum(-2147483649.0)", "Integer overflow" },
        { "1.0 / -0.0", "Division by zero" },
        { "1e308 * 2.0", "Floating-point overflow" },
    };

    [Theory]
    [MemberData(nameof(GetRejectsRuntimeArithmeticErrorsData))]
    public void RejectsRuntimeArithmeticErrors(string expression, string expected)
    {
        FakeEnvironment environment = new();
        RuntimeErrorException error = Assert.Throws<RuntimeErrorException>(() =>
            new NovaInterpreter(environment).Run($"pulsar bigbang(): vacuum {{ transmitln({expression}); }}"));
        Assert.Equal(expected, error.Message);
    }

    public static TheoryData<string> GetRejectsInvalidFloatingPointInputData() => new()
    {
        "",
        "1,25",
        "NaN",
        "Infinity",
        "1e9999",
        "1.0\0",
    };

    [Theory]
    [MemberData(nameof(GetRejectsInvalidFloatingPointInputData))]
    public void RejectsInvalidFloatingPointInput(string input)
    {
        FakeEnvironment environment = new(input);
        Assert.Throws<RuntimeErrorException>(() =>
            new NovaInterpreter(environment).Run("pulsar bigbang(): vacuum { receivePlasma(); }"));
    }
}