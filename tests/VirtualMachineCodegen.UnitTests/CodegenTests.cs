using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;
using Nova.TestDoubles;
using Nova.VirtualMachine;
using Nova.VirtualMachine.Exceptions;
using Nova.VirtualMachineCodegen;

using Xunit;

namespace VirtualMachineCodegen.UnitTests;

public class CodegenTests
{
    [Fact]
    public void Area_Function_Called_From_Bigbang()
    {
        FunctionDeclaration area = new(
            "area",
            [new ParameterDeclaration("w"), new ParameterDeclaration("h")],
            returnsValue: true,
            new BlockStatement([
                new ReturnStatement(new BinaryExpression(
                    new VariableAccessExpression("w"),
                    BinaryOperator.Multiply,
                    new VariableAccessExpression("h")))
            ]));

        FunctionDeclaration bigbang = new(
            "bigbang",
            [],
            returnsValue: false,
            new BlockStatement([
                new VariableDeclaration("r", null),
                new AssignmentStatement("r", new CallExpression("area", [
                    new IntegerLiteral(2),
                    new IntegerLiteral(3)
                ])),
                new OutputStatement(OutputKind.Transmitln, new VariableAccessExpression("r"))
            ]));

        Program program = new([area, bigbang]);

        string output = Run(program);

        Assert.Equal("6\n", output);
    }

    [Fact]
    public void Globals_Accumulate_Through_Vacuum_Function()
    {
        FunctionDeclaration addNext = new(
            "addNext",
            [],
            returnsValue: false,
            new BlockStatement([
                new AssignmentStatement(
                    "total",
                    new BinaryExpression(
                        new VariableAccessExpression("total"),
                        BinaryOperator.Add,
                        new InputExpression())),
                new ReturnStatement(null)
            ]));

        FunctionDeclaration bigbang = new(
            "bigbang",
            [],
            returnsValue: false,
            new BlockStatement([
                new ExpressionStatement(new CallExpression("addNext", [])),
                new ExpressionStatement(new CallExpression("addNext", [])),
                new OutputStatement(OutputKind.Transmit, new VariableAccessExpression("total"))
            ]));

        Program program = new([
            new VariableDeclaration("total", new IntegerLiteral(10)),
            addNext,
            bigbang
        ]);

        string input = "5\n7\n";

        string output = Run(program, input);

        Assert.Equal("22", output);
    }

    [Fact]
    public void Forward_Reference_Call_Is_Patched()
    {
        FunctionDeclaration bigbang = new(
            "bigbang",
            [],
            returnsValue: false,
            new BlockStatement([
                new ExpressionStatement(new CallExpression("helper", []))
            ]));

        FunctionDeclaration helper = new(
            "helper",
            [],
            returnsValue: false,
            new BlockStatement([
                new OutputStatement(OutputKind.Transmitln, new IntegerLiteral(99))
            ]));

        Program program = new([bigbang, helper]);

        string output = Run(program);

        Assert.Equal("99\n", output);
    }

    [Fact]
    public void Mutual_Recursion_Terminates()
    {
        FunctionDeclaration ping = new(
            "ping",
            [new ParameterDeclaration("n")],
            returnsValue: true,
            new BlockStatement([
                new ReturnStatement(new CallExpression("pong", [
                    new VariableAccessExpression("n")
                ]))
            ]));

        FunctionDeclaration pong = new(
            "pong",
            [new ParameterDeclaration("n")],
            returnsValue: true,
            new BlockStatement([
                new ReturnStatement(new VariableAccessExpression("n"))
            ]));

        FunctionDeclaration bigbang = new(
            "bigbang",
            [],
            returnsValue: false,
            new BlockStatement([
                new OutputStatement(OutputKind.Transmitln, new CallExpression("ping", [
                    new IntegerLiteral(7)
                ]))
            ]));

        Program program = new([ping, pong, bigbang]);

        string output = Run(program);

        Assert.Equal("7\n", output);
    }

    [Fact]
    public void Uninitialized_Local_Read_Throws_At_Runtime()
    {
        FunctionDeclaration bigbang = new(
            "bigbang",
            [],
            returnsValue: false,
            new BlockStatement([
                new VariableDeclaration("x", null),
                new OutputStatement(OutputKind.Transmit, new VariableAccessExpression("x"))
            ]));

        Program program = new([bigbang]);

        Assert.Throws<RuntimeErrorException>(() => Run(program));
    }

    private static string Run(Program program, string input = "")
    {
        VmProgram vmProgram = new NovaVmCodegen().Generate(program);
        FakeEnvironment environment = new(input);
        new NovaVm(environment, vmProgram).RunProgram();
        return environment.Output;
    }
}