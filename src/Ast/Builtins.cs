using Ast.Declarations;

using Type = Ast.Declarations.Type;

namespace Ast;

public static class Builtins
{
    public static readonly IReadOnlyList<BuiltinFunctionDeclaration> Functions =
    [
        new(Type.Void, "WriteInt", [new(Type.Int, "Value"),]),
        new(Type.Void, "WriteFloat", [new(Type.Float, "Value"),]),
        new(Type.Int, "ReadInt", []),
        new(Type.Float, "ReadFloat", []),
        new(Type.Int, "AbsInt", [new(Type.Int, "Value"),]),
        new(Type.Int, "ToInt", [new(Type.Float, "Value"),]),
        new(Type.Float, "ToFloat", [new(Type.Int, "Value"),]),
    ];
}