using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;

namespace Nova.Semantics;

internal sealed class TypeCheckingPass(
    IReadOnlyDictionary<string, NovaType> globals,
    IReadOnlyDictionary<string, FunctionDeclaration> functions) : AbstractPass
{
    private readonly Dictionary<string, NovaType> _locals = new();
    private FunctionDeclaration? _function;

    public override void Visit(FunctionDeclaration node)
    {
        _function = node;
        base.Visit(node);
        if (node.ReturnsValue && !node.Body.Statements.Any(statement => statement is ReturnStatement))
        {
            throw new InvalidOperationException($"Function '{node.Name}' must return a value");
        }

        _function = null;
        _locals.Clear();
    }

    public override void Visit(ParameterDeclaration node) => DeclareLocal(node.Name, node.DeclaredType);

    public override void Visit(VariableDeclaration node)
    {
        if (node.Initializer is not null)
        {
            RequireType(CheckValue(node.Initializer), node.DeclaredType, $"Initializer of '{node.Name}'");
        }

        if (_function is not null)
        {
            DeclareLocal(node.Name, node.DeclaredType);
        }
    }

    public override void Visit(ReturnStatement node)
    {
        FunctionDeclaration function = _function ?? throw new InvalidOperationException("Return outside a function");
        if (function.ReturnsValue != (node.Value is not null))
        {
            throw new InvalidOperationException(function.ReturnsValue
                ? $"Function '{function.Name}' must return a value"
                : $"Function '{function.Name}' cannot return a value");
        }

        if (node.Value is not null)
        {
            RequireType(CheckValue(node.Value), function.ReturnType, $"Result of function '{function.Name}'");
        }
    }

    public override void Visit(OutputStatement node) => CheckValue(node.Value);

    public override void Visit(AssignmentStatement node)
    {
        NovaType value = CheckValue(node.Value);
        RequireType(value, ResolveVariable(node.Target), $"Assignment to '{node.Target}'");
    }

    public override void Visit(BinaryExpression node)
    {
        NovaType left = CheckValue(node.Left);
        NovaType right = CheckValue(node.Right);
        switch (node.Op)
        {
            case BinaryOperator.And:
            case BinaryOperator.Or:
                RequireType(left, NovaType.Dipole, $"Left operand of {node.Op}");
                RequireType(right, NovaType.Dipole, $"Right operand of {node.Op}");
                node.ResultType = NovaType.Dipole;
                break;
            case BinaryOperator.Equal:
            case BinaryOperator.NotEqual:
                RequireType(right, left, $"Right operand of {node.Op}");
                node.ResultType = NovaType.Dipole;
                break;
            case BinaryOperator.Modulo:
                RequireType(left, NovaType.Quantum, $"Left operand of {node.Op}");
                RequireType(right, NovaType.Quantum, $"Right operand of {node.Op}");
                node.ResultType = NovaType.Quantum;
                break;
            case BinaryOperator.Add:
            case BinaryOperator.Subtract:
            case BinaryOperator.Multiply:
            case BinaryOperator.Divide:
            case BinaryOperator.LessThan:
            case BinaryOperator.LessThanOrEqual:
            case BinaryOperator.GreaterThan:
            case BinaryOperator.GreaterThanOrEqual:
                RequireNumber(left, $"Left operand of {node.Op}");
                RequireType(right, left, $"Right operand of {node.Op}");
                node.ResultType = node.Op is BinaryOperator.LessThan or BinaryOperator.LessThanOrEqual
                    or BinaryOperator.GreaterThan or BinaryOperator.GreaterThanOrEqual ? NovaType.Dipole : left;
                break;
            default:
                throw new InvalidOperationException($"Unexpected binary operator {node.Op}");
        }
    }

    public override void Visit(UnaryExpression node)
    {
        NovaType operand = CheckValue(node.Operand);
        if (node.Op == UnaryOperator.Not)
        {
            RequireType(operand, NovaType.Dipole, "Operand of !");
        }
        else
        {
            RequireNumber(operand, "Operand of unary -");
        }

        node.ResultType = operand;
    }

    public override void Visit(IntegerLiteral node) => node.ResultType = NovaType.Quantum;

    public override void Visit(BooleanLiteral node) => node.ResultType = NovaType.Dipole;

    public override void Visit(RealLiteral node) => node.ResultType = NovaType.Plasma;

    public override void Visit(VariableAccessExpression node) => node.ResultType = ResolveVariable(node.Name);

    public override void Visit(CallExpression node)
    {
        if (!functions.TryGetValue(node.FunctionName, out FunctionDeclaration? declaration))
        {
            throw new InvalidOperationException($"Undeclared function '{node.FunctionName}'");
        }

        int expected = declaration.Parameters.Count;
        if (node.Arguments.Count != expected)
        {
            throw new InvalidOperationException($"Function '{node.FunctionName}' expects {expected} arguments, got {node.Arguments.Count}");
        }

        for (int i = 0; i < expected; i++)
        {
            RequireType(CheckValue(node.Arguments[i]), declaration.Parameters[i].DeclaredType, $"Argument {i + 1} of '{node.FunctionName}'");
        }

        node.ResultType = declaration.ReturnType;
    }

    public override void Visit(InputExpression node) => node.ResultType = node.InputType;

    public override void Visit(ConversionExpression node)
    {
        NovaType source = node.TargetType switch
        {
            NovaType.Plasma => NovaType.Quantum,
            NovaType.Quantum => NovaType.Plasma,
            _ => throw new InvalidOperationException($"Unsupported conversion to {TypeName(node.TargetType)}"),
        };
        RequireType(CheckValue(node.Operand), source, $"Conversion to {TypeName(node.TargetType)}");
        node.ResultType = node.TargetType;
    }

    private static void RequireNumber(NovaType type, string context)
    {
        if (type is not (NovaType.Quantum or NovaType.Plasma))
        {
            throw new InvalidOperationException($"{context} requires a numeric value, got {TypeName(type)}");
        }
    }

    private static void RequireType(NovaType actual, NovaType expected, string context)
    {
        if (actual != expected)
        {
            throw new InvalidOperationException($"{context} requires {TypeName(expected)}, got {TypeName(actual)}");
        }
    }

    private static string TypeName(NovaType type) => type.ToString().ToLowerInvariant();

    private NovaType CheckValue(Expression expression)
    {
        expression.Accept(this);
        if (expression is CallExpression call && expression.ResultType == NovaType.Vacuum)
        {
            throw new InvalidOperationException($"Function '{call.FunctionName}' does not return a value");
        }

        return expression.ResultType ?? throw new InvalidOperationException("Expression type is missing");
    }

    private NovaType ResolveVariable(string name)
    {
        if (_locals.TryGetValue(name, out NovaType type) || globals.TryGetValue(name, out type))
        {
            return type;
        }

        throw new InvalidOperationException($"Undeclared variable '{name}'");
    }

    private void DeclareLocal(string name, NovaType type)
    {
        if (!_locals.TryAdd(name, type))
        {
            throw new InvalidOperationException($"Duplicate local/parameter name '{name}'");
        }
    }
}