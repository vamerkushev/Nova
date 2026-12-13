using Interpreter.AcceptanceTests.Helpers;

using Nova.Semantics.Exceptions;
using Nova.TestDoubles;

using Xunit;

namespace Interpreter.AcceptanceTests;

public class SemanticErrorsTests
{
    [Theory]
    [MemberData(nameof(GetSemanticErrorData))]
    public void Fails_On_Semantic_Error(string fileName, string expectedMessage)
    {
        FakeEnvironment environment = new("1\n");

        SemanticException exception = Assert.ThrowsAny<SemanticException>(
            () => RunProgramTest.RunProgram($"semantic_errors/{fileName}.nova", environment));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal("", environment.Output);
    }

    public static TheoryData<string, string> GetSemanticErrorData()
    {
        return new TheoryData<string, string>
        {
            { "type_mismatch/arithmetic_mixed", "Right operand of Add requires quantum, got plasma" },
            { "type_mismatch/not_on_number", "Operand of ! requires dipole, got quantum" },
            { "type_mismatch/assign_wrong_type", "Assignment to 'x' requires quantum, got dipole" },
            { "type_mismatch/init_wrong_type", "Initializer of 'x' requires plasma, got quantum" },
            { "type_mismatch/argument_wrong_type", "Argument 1 of 'f' requires quantum, got dipole" },
            { "type_mismatch/conversion_from_dipole", "Conversion to plasma requires quantum, got dipole" },
            { "type_mismatch/vacuum_as_value", "Function 'f' does not return a value" },
            { "undeclared/unknown_variable", "Nor variable neither function x is defined in the current scope" },
            { "undeclared/unknown_function", "Function g is not defined in the current scope" },
            { "call/wrong_argument_count", "Function 'f' expects 2 arguments, got 1" },
            { "duplicate/duplicate_local", "The variable name x is already used in the current scope" },
            { "return/return_value_in_vacuum", "Function 'bigbang' cannot return a value" },
            { "return/missing_return", "Function 'f' must return a value" },
        };
    }

    [Fact]
    public void Fails_On_Undeclared_Variable_With_Name_In_Exception()
    {
        FakeEnvironment environment = new("1\n");

        UnknownSymbolException exception = Assert.Throws<UnknownSymbolException>(
            () => RunProgramTest.RunProgram("semantic_errors/undeclared/unknown_variable.nova", environment));

        Assert.Equal("x", exception.Name);
    }
}