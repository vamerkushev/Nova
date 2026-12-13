using Nova.Interpreter;
using Nova.Semantics.Exceptions;
using Nova.TestDoubles;
using Nova.VirtualMachine.Exceptions;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class BooleanTests
{
    public static TheoryData<string, string> GetEvaluatesBooleanExpressionsData() => new()
    {
        { "matter || antimatter && antimatter", "matter" },
        { "!matter == antimatter", "matter" },
        { "!antimatter && matter", "matter" },
        { "matter != antimatter && (0.0 == -0.0)", "matter" },
        { "antimatter && (1 / 0 == 0)", "antimatter" },
        { "matter || (1 / 0 == 0)", "matter" },
        { "1 + 2 < 4 && 3 >= 3 && 1 != 2 && 2 <= 2 && 2 > 1", "matter" },
    };

    [Theory]
    [MemberData(nameof(GetEvaluatesBooleanExpressionsData))]
    public void EvaluatesBooleanExpressions(string expression, string expected)
    {
        FakeEnvironment environment = new();
        new NovaInterpreter(environment).Run($"pulsar bigbang(): vacuum {{ transmitln({expression}); }}");
        Assert.Equal(expected + "\n", environment.Output);
    }

    public static TheoryData<string> GetEvaluatesRightOperandWhenNeededData() => new()
    {
        "matter && (1 / 0 == 0)",
        "antimatter || (1 / 0 == 0)",
    };

    [Theory]
    [MemberData(nameof(GetEvaluatesRightOperandWhenNeededData))]
    public void EvaluatesRightOperandWhenNeeded(string expression)
    {
        FakeEnvironment environment = new();
        RuntimeErrorException error = Assert.Throws<RuntimeErrorException>(() =>
            new NovaInterpreter(environment).Run($"pulsar bigbang(): vacuum {{ transmitln({expression}); }}"));
        Assert.Equal("Division by zero", error.Message);
    }

    public static TheoryData<string> GetRejectsInvalidTypesBeforeExecutionData() => new()
    {
        "1 && matter;",
        "matter || 1;",
        "!1;",
        "-matter;",
        "matter + antimatter;",
        "matter < antimatter;",
        "matter == 1;",
        "particle x: dipole = 1;",
        "particle x: quantum; x = matter;",
        "isLeapYear(matter);",
    };

    [Theory]
    [MemberData(nameof(GetRejectsInvalidTypesBeforeExecutionData))]
    public void RejectsInvalidTypesBeforeExecution(string statement)
    {
        FakeEnvironment environment = new();
        string source = $"pulsar isLeapYear(year: quantum): dipole {{ pulse year % 4 == 0; }} "
            + $"pulsar bigbang(): vacuum {{ transmitln(1); {statement} }}";
        Assert.ThrowsAny<InvalidOperationException>(() => new NovaInterpreter(environment).Run(source));
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetChecksLeapYearsData() => new()
    {
        { "2024", "matter" },
        { "2025", "antimatter" },
        { "1900", "antimatter" },
        { "2000", "matter" },
    };

    [Theory]
    [MemberData(nameof(GetChecksLeapYearsData))]
    public void ChecksLeapYears(string year, string expected)
    {
        FakeEnvironment environment = new(year);
        new NovaInterpreter(environment).Run("""
            particle isLeap: dipole = antimatter;

            pulsar isLeapYear(year: quantum): dipole {
                pulse year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
            }

            pulsar print(result: dipole): vacuum {
                transmitln(result);
            }

            pulsar bigbang(): vacuum {
                isLeap = isLeapYear(receiveParticle());
                print(isLeap);
            }
            """);
        Assert.Equal(expected + "\n", environment.Output);
    }
}