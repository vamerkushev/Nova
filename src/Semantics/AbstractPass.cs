using Nova.Ast;
using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;

namespace Nova.Semantics;

internal abstract class AbstractPass : IAstVisitor
{
    public virtual void Visit(Program node)
    {
        foreach (Declaration declaration in node.Declarations)
        {
            declaration.Accept(this);
        }
    }

    public virtual void Visit(FunctionDeclaration node)
    {
        foreach (ParameterDeclaration parameter in node.Parameters)
        {
            parameter.Accept(this);
        }

        node.Body.Accept(this);
    }

    public virtual void Visit(ParameterDeclaration node)
    {
    }

    public virtual void Visit(VariableDeclaration node)
    {
        node.Initializer?.Accept(this);
    }

    public virtual void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(ReturnStatement node)
    {
        node.Value?.Accept(this);
    }

    public virtual void Visit(OutputStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ExpressionStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);
    }

    public virtual void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
    }

    public virtual void Visit(IntegerLiteral node)
    {
    }

    public virtual void Visit(BooleanLiteral node)
    {
    }

    public virtual void Visit(RealLiteral node)
    {
    }

    public virtual void Visit(VariableAccessExpression node)
    {
    }

    public virtual void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }

    public virtual void Visit(InputExpression node)
    {
    }

    public virtual void Visit(ConversionExpression node)
    {
        node.Operand.Accept(this);
    }
}