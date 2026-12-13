using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;
using Nova.Semantics.Exceptions;

namespace Nova.Semantics.Passes;

/// <summary>
/// Проход по AST для вычисления типа результата каждого выражения.
/// </summary>
internal sealed class ResolveTypesPass : AbstractPass
{
    private readonly IReadOnlyDictionary<string, NovaType> _globals;
    private readonly IReadOnlyDictionary<string, FunctionDeclaration> _functions;
    private Dictionary<string, NovaType>? _locals;
    private FunctionDeclaration? _currentFunction;

    public ResolveTypesPass(
        IReadOnlyDictionary<string, NovaType> globals,
        IReadOnlyDictionary<string, FunctionDeclaration> functions)
    {
        _globals = globals;
        _functions = functions;
    }

    public override void Visit(FunctionDeclaration node)
    {
        _locals = [];
        _currentFunction = node;
        try
        {
            base.Visit(node);
        }
        finally
        {
            _locals = null;
            _currentFunction = null;
        }
    }

    public override void Visit(ParameterDeclaration node)
    {
        base.Visit(node);
        DeclareLocal(node.Name, node.DeclaredType);
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        if (_currentFunction is not null)
        {
            DeclareLocal(node.Name, node.DeclaredType);
        }
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);
        node.TargetType = ResolveVariable(node.Target);
    }

    public override void Visit(IntegerLiteral node) => node.ResultType = NovaType.Quantum;

    public override void Visit(RealLiteral node) => node.ResultType = NovaType.Plasma;

    public override void Visit(BooleanLiteral node) => node.ResultType = NovaType.Dipole;

    public override void Visit(InputExpression node) => node.ResultType = node.InputType;

    public override void Visit(ConversionExpression node)
    {
        base.Visit(node);
        NovaType source = node.TargetType switch
        {
            NovaType.Plasma => NovaType.Quantum,
            NovaType.Quantum => NovaType.Plasma,
            _ => throw new TypeErrorException($"Unsupported conversion to {Lower(node.TargetType)}"),
        };
        RequireType(node.Operand.ResultType, source, $"Conversion to {Lower(node.TargetType)}");
        node.ResultType = node.TargetType;
    }

    public override void Visit(VariableAccessExpression node) => node.ResultType = ResolveVariable(node.Name);

    public override void Visit(CallExpression node)
    {
        base.Visit(node);
        node.ResultType = ResolveFunction(node.FunctionName).ReturnType;
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);
        RequireNonVacuum(node.Operand);
        NovaType operand = node.Operand.ResultType;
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

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);
        RequireNonVacuum(node.Left);
        RequireNonVacuum(node.Right);
        node.ResultType = GetBinaryResultType(node.Op, node.Left.ResultType, node.Right.ResultType);
    }

    private static NovaType GetBinaryResultType(BinaryOperator op, NovaType left, NovaType right)
    {
        switch (op)
        {
            case BinaryOperator.Add:
            case BinaryOperator.Subtract:
            case BinaryOperator.Multiply:
            case BinaryOperator.Divide:
                RequireNumber(left, $"Left operand of {op}");
                RequireType(right, left, $"Right operand of {op}");
                return left;
            case BinaryOperator.Modulo:
                RequireType(left, NovaType.Quantum, $"Left operand of {op}");
                RequireType(right, NovaType.Quantum, $"Right operand of {op}");
                return NovaType.Quantum;
            case BinaryOperator.LessThan:
            case BinaryOperator.LessThanOrEqual:
            case BinaryOperator.GreaterThan:
            case BinaryOperator.GreaterThanOrEqual:
                RequireNumber(left, $"Left operand of {op}");
                RequireType(right, left, $"Right operand of {op}");
                return NovaType.Dipole;
            case BinaryOperator.Equal:
            case BinaryOperator.NotEqual:
                RequireType(right, left, $"Right operand of {op}");
                return NovaType.Dipole;
            case BinaryOperator.And:
            case BinaryOperator.Or:
                RequireType(left, NovaType.Dipole, $"Left operand of {op}");
                RequireType(right, NovaType.Dipole, $"Right operand of {op}");
                return NovaType.Dipole;
            default:
                throw new InvalidOperationException($"Unexpected binary operator {op}");
        }
    }

    private NovaType ResolveVariable(string name)
    {
        if (_locals is not null && _locals.TryGetValue(name, out NovaType type))
        {
            return type;
        }

        if (_globals.TryGetValue(name, out type))
        {
            return type;
        }

        throw UnknownSymbolException.UndefinedVariable(name);
    }

    private FunctionDeclaration ResolveFunction(string name)
    {
        if (_functions.TryGetValue(name, out FunctionDeclaration? declaration))
        {
            return declaration;
        }

        throw UnknownSymbolException.UndefinedFunction(name);
    }

    private void DeclareLocal(string name, NovaType type)
    {
        if (_locals is null)
        {
            return;
        }

        if (!_locals.TryAdd(name, type))
        {
            throw DuplicateSymbolException.DuplicateVariable(name);
        }
    }

    private static void RequireNonVacuum(Expression expression)
    {
        if (expression.ResultType == NovaType.Vacuum)
        {
            if (expression is CallExpression call)
            {
                throw new TypeErrorException($"Function '{call.FunctionName}' does not return a value");
            }

            throw new TypeErrorException("Expression does not return a value");
        }
    }

    private static void RequireNumber(NovaType type, string context)
    {
        if (type is not (NovaType.Quantum or NovaType.Plasma))
        {
            throw new TypeErrorException($"{context} requires a numeric value, got {Lower(type)}");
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