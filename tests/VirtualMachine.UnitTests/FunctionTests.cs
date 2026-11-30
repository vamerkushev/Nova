using Nova.VirtualMachine;
using Nova.VirtualMachine.Exceptions;
using Nova.VirtualMachine.Instructions;

using VirtualMachine.UnitTests.TestDoubles;

using Xunit;

namespace VirtualMachine.UnitTests;

public class FunctionTests
{
    [Fact]
    public void Nested_Calls_Preserve_Arguments_Locals_And_Caller_Stack()
    {
        FakeEnvironment environment = new();
        VmProgram program = new(
            [
                new Instruction(InstructionCode.Push, 100),
                new Instruction(InstructionCode.Push, 8),
                new Instruction(InstructionCode.Push, 3),
                new Instruction(InstructionCode.Call, 8),
                new Instruction(InstructionCode.Add),
                new Instruction(InstructionCode.PrintLine),
                new Instruction(InstructionCode.Call, 16),
                new Instruction(InstructionCode.Halt),

                new Instruction(InstructionCode.LoadLocal, 0),
                new Instruction(InstructionCode.LoadLocal, 1),
                new Instruction(InstructionCode.Subtract),
                new Instruction(InstructionCode.StoreLocal, 0),
                new Instruction(InstructionCode.Call, 16),
                new Instruction(InstructionCode.Push, 777),
                new Instruction(InstructionCode.LoadLocal, 0),
                new Instruction(InstructionCode.Return),

                new Instruction(InstructionCode.Push, 99),
                new Instruction(InstructionCode.StoreLocal, 0),
                new Instruction(InstructionCode.LoadLocal, 0),
                new Instruction(InstructionCode.PrintLine),
                new Instruction(InstructionCode.Push, 123),
                new Instruction(InstructionCode.Return),
            ],
            [new VmFunction(8, 2, 2, ReturnsValue: true), new VmFunction(16, 0, 1, ReturnsValue: false)],
            globalCount: 0);
        NovaVm vm = new(environment, program);

        vm.RunProgram();

        Assert.Equal("99\n105\n99\n", environment.Output);
    }

    [Fact]
    public void Global_Variable_Is_Shared_Between_Caller_And_Function()
    {
        FakeEnvironment environment = new();
        VmProgram program = new(
            [
                new Instruction(InstructionCode.Push, 40),
                new Instruction(InstructionCode.StoreGlobal, 0),
                new Instruction(InstructionCode.Call, 6),
                new Instruction(InstructionCode.LoadGlobal, 0),
                new Instruction(InstructionCode.Print),
                new Instruction(InstructionCode.Halt),

                new Instruction(InstructionCode.LoadGlobal, 0),
                new Instruction(InstructionCode.Push, 2),
                new Instruction(InstructionCode.Add),
                new Instruction(InstructionCode.StoreGlobal, 0),
                new Instruction(InstructionCode.Return),
            ],
            [new VmFunction(6, 0, 0, ReturnsValue: false)],
            globalCount: 1);
        NovaVm vm = new(environment, program);

        vm.RunProgram();

        Assert.Equal("42", environment.Output);
    }

    [Theory]
    [MemberData(nameof(GetUninitializedLoads))]
    public void Rejects_Uninitialized_Variable(InstructionCode load)
    {
        VmProgram program = new(
            [
                new Instruction(InstructionCode.Call, 2),
                new Instruction(InstructionCode.Halt),
                new Instruction(load, 0),
                new Instruction(InstructionCode.Return),
            ],
            [new VmFunction(2, 0, 1, ReturnsValue: true)],
            globalCount: 1);
        NovaVm vm = new(new FakeEnvironment(), program);

        RuntimeErrorException error = Assert.Throws<RuntimeErrorException>(vm.RunProgram);

        Assert.Equal("Read of an uninitialized variable", error.Message);
    }

    public static TheoryData<InstructionCode> GetUninitializedLoads()
    {
        return new TheoryData<InstructionCode> { InstructionCode.LoadLocal, InstructionCode.LoadGlobal };
    }

    [Fact]
    public void Rejects_Call_To_An_Instruction_That_Is_Not_A_Function_Entry()
    {
        VmProgram program = new(
            [
                new Instruction(InstructionCode.Call, 1),
                new Instruction(InstructionCode.Halt),
                new Instruction(InstructionCode.Return),
            ],
            [new VmFunction(2, 0, 0, ReturnsValue: false)],
            globalCount: 0);
        NovaVm vm = new(new FakeEnvironment(), program);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(vm.RunProgram);

        Assert.Equal("No function at instruction 1", error.Message);
    }

    [Theory]
    [MemberData(nameof(GetInvalidReturns))]
    public void Rejects_Invalid_Return(Instruction[] instructions, VmFunction[] functions)
    {
        VmProgram program = new(instructions, functions, globalCount: 0);
        NovaVm vm = new(new FakeEnvironment(), program);

        Assert.Throws<InvalidOperationException>(vm.RunProgram);
    }

    public static TheoryData<Instruction[], VmFunction[]> GetInvalidReturns()
    {
        return new TheoryData<Instruction[], VmFunction[]>
        {
            { [new Instruction(InstructionCode.Return)], [] },
            {
                [
                    new Instruction(InstructionCode.Call, 2),
                    new Instruction(InstructionCode.Halt),
                    new Instruction(InstructionCode.Push, 42),
                ],
                [new VmFunction(2, 0, 0, ReturnsValue: false)]
            },
            {
                [
                    new Instruction(InstructionCode.Push, 42),
                    new Instruction(InstructionCode.Call, 3),
                    new Instruction(InstructionCode.Halt),
                    new Instruction(InstructionCode.Return),
                ],
                [new VmFunction(3, 0, 0, ReturnsValue: true)]
            },
        };
    }
}