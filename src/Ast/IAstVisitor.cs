using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode programNode);

    void Visit(DeclarationStatement statement);

    void Visit(ExpressionStatement statement);

    void Visit(Block block);

    void Visit(ReturnStatement statement);

    void Visit(FunctionDeclaration declaration);

    void Visit(ParameterDeclaration declaration);

    void Visit(VariableDeclaration declaration);

    void Visit(FunctionCallExpression expression);

    void Visit(LiteralExpression expression);

    void Visit(BinaryOperationExpression expression);

    void Visit(AssignmentExpression expression);

    void Visit(VariableAccessExpression expression);

    void Visit(UnaryMinusExpression expression);
}