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

    void Visit(IfStatement statement);

    void Visit(WhileStatement statement);

    void Visit(ForStatement statement);

    void Visit(BreakStatement statement);

    void Visit(ContinueStatement statement);

    void Visit(ReturnStatement statement);

    void Visit(FunctionDeclaration declaration);

    void Visit(ParameterDeclaration declaration);

    void Visit(VariableDeclaration declaration);

    void Visit(FunctionCallExpression expression);

    void Visit(LiteralExpression expression);

    void Visit(BinaryOperationExpression expression);

    void Visit(AssignmentExpression expression);

    void Visit(VariableAccessExpression expression);

    void Visit(UnaryExpression expression);

    void Visit(ArrayLiteralExpression expression);

    void Visit(NewArrayExpression expression);

    void Visit(IndexExpression expression);

    void Visit(LengthExpression expression);
}