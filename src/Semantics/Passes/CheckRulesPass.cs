using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;
using Nova.Semantics.Exceptions;

namespace Nova.Semantics.Passes;

/// <summary>
/// Проход по AST для проверки контекстно-зависимых правил.
/// </summary>
internal sealed class CheckRulesPass : AbstractPass
{
    private readonly IReadOnlyDictionary<string, FunctionDeclaration> _functions;
    private FunctionDeclaration? _currentFunction;
    private bool _functionHasReturn;

    public CheckRulesPass(IReadOnlyDictionary<string, FunctionDeclaration> functions)
    {
        _functions = functions;
    }

    public override void Visit(FunctionDeclaration node)
    {
        _currentFunction = node;
        _functionHasReturn = false;
        base.Visit(node);
        if (node.ReturnsValue && !_functionHasReturn)
        {
            throw new InvalidExpressionException($"Function '{node.Name}' must return a value");
        }

        _currentFunction = null;
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        if (node.Initializer is not null)
        {
            RequireValue(node.Initializer);
            RequireType(node.Initializer.ResultType, node.DeclaredType, $"Initializer of '{node.Name}'");
        }
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);
        RequireValue(node.Value);
        RequireType(node.Value.ResultType, node.TargetType, $"Assignment to '{node.Target}'");
    }

    public override void Visit(ReturnStatement node)
    {
        FunctionDeclaration function = _currentFunction
            ?? throw new InvalidExpressionException("Return outside a function");
        if (function.ReturnsValue != (node.Value is not null))
        {
            throw new InvalidExpressionException(function.ReturnsValue
                ? $"Function '{function.Name}' must return a value"
                : $"Function '{function.Name}' cannot return a value");
        }

        _functionHasReturn = true;
        if (node.Value is not null)
        {
            RequireValue(node.Value);
            RequireType(node.Value.ResultType, function.ReturnType, $"Result of function '{function.Name}'");
        }
    }

    public override void Visit(OutputStatement node)
    {
        base.Visit(node);
        RequireValue(node.Value);
    }

    public override void Visit(CallExpression node)
    {
        base.Visit(node);
        FunctionDeclaration declaration = _functions[node.FunctionName];
        int expected = declaration.Parameters.Count;
        if (node.Arguments.Count != expected)
        {
            throw new InvalidFunctionCallException(
                $"Function '{node.FunctionName}' expects {expected} arguments, got {node.Arguments.Count}");
        }

        for (int i = 0; i < expected; i++)
        {
            Expression argument = node.Arguments[i];
            RequireValue(argument);
            RequireType(argument.ResultType, declaration.Parameters[i].DeclaredType, $"Argument {i + 1} of '{node.FunctionName}'");
        }
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);
        RequireValue(node.Left);
        RequireValue(node.Right);
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);
        RequireValue(node.Operand);
    }

    public override void Visit(ConversionExpression node)
    {
        base.Visit(node);
        RequireValue(node.Operand);
    }

    private static void RequireValue(Expression expression)
    {
        if (expression is CallExpression call && expression.ResultType == NovaType.Vacuum)
        {
            throw new TypeErrorException($"Function '{call.FunctionName}' does not return a value");
        }
    }

    private static void RequireType(NovaType actual, NovaType expected, string context)
    {
        if (actual != expected)
        {
            throw new TypeErrorException($"{context} requires {Lower(expected)}, got {Lower(actual)}");
        }
    }

    private static string Lower(NovaType type) => type.ToString().ToLowerInvariant();
}