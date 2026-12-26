using Ast.Declarations;

using Type = Ast.Declarations.Type;

namespace Ast;

public static class Builtins
{
    public static readonly IReadOnlyList<BuiltinFunctionDeclaration> Functions =
    [
        new(Type.Void, "WriteInt", [new(Type.Int, "Value"),]),
        new(Type.Void, "WriteFloat", [new(Type.Float, "Value"),]),
        new(Type.Void, "WriteChar", [new(Type.Char, "Value"),]),
        new(Type.Void, "WriteString", [new(Type.String, "Value"),]),
        new(Type.Void, "WriteBool", [new(Type.Bool, "Value"),]),
        new(Type.Int, "ReadInt", []),
        new(Type.Float, "ReadFloat", []),
        new(Type.String, "ReadString", []),
        new(Type.Int, "AbsInt", [new(Type.Int, "Value"),]),
        new(Type.Int, "FloatToInt", [new(Type.Float, "Value"),]),
        new(Type.Float, "IntToFloat", [new(Type.Int, "Value"),]),
        new(Type.Int, "StringToInt", [new(Type.String, "Value"),]),
        new(Type.Float, "StringToFloat", [new(Type.String, "Value"),]),
        new(Type.String, "IntToString", [new(Type.Int, "Value"),]),
        new(Type.String, "FloatToString", [new(Type.Float, "Value"),]),
        new(Type.String, "CharToString", [new(Type.Char, "Value"),]),
        new(Type.Char, "StringToChar", [new(Type.String, "Value"),]),
        new(
            Type.String,
            "Substring",
            [new(Type.String, "Value"), new(Type.Int, "Start"), new(Type.Int, "Length")]),
        new(Type.ArrayChar, "StringToCharArray", [new(Type.String, "Value"),]),
        new(Type.String, "CharArrayToString", [new(Type.ArrayChar, "Value"),]),
    ];
}