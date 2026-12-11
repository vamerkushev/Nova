using Nova.Ast.Declarations;
using Nova.Ast.Expressions;
using Nova.Ast.Statements;

namespace Nova.Ast;

public interface IAstVisitor
{
    void Visit(Program node);

    void Visit(VariableDeclaration node);

    void Visit(FunctionDeclaration node);

    void Visit(ParameterDeclaration node);

    void Visit(BlockStatement node);

    void Visit(ReturnStatement node);

    void Visit(OutputStatement node);

    void Visit(AssignmentStatement node);

    void Visit(ExpressionStatement node);

    void Visit(BinaryExpression node);

    void Visit(UnaryExpression node);

    void Visit(IntegerLiteral node);

    void Visit(BooleanLiteral node);

    void Visit(RealLiteral node);

    void Visit(ConversionExpression node);

    void Visit(VariableAccessExpression node);

    void Visit(CallExpression node);

    void Visit(InputExpression node);
}