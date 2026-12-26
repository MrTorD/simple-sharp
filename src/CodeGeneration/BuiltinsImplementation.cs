using VirtualMachine;

namespace CodeGen;

public static class BuiltinsImplementation
{
    public static Dictionary<string, List<Instruction>> Functions { get; } =
        new()
        {
            ["WriteInt"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["WriteFloat"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["WriteChar"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["WriteString"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["WriteBool"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["ReadInt"] = [new(InstructionType.ReadInt), new(InstructionType.Return)],
            ["ReadFloat"] = [new(InstructionType.ReadFloat), new(InstructionType.Return)],
            ["ReadString"] = [new(InstructionType.ReadString), new(InstructionType.Return)],
            ["AbsInt"] = [new(InstructionType.Abs), new(InstructionType.Return)],
            ["FloatToInt"] = [new(InstructionType.ToInt), new(InstructionType.Return)],
            ["IntToFloat"] = [new(InstructionType.ToFloat), new(InstructionType.Return)],
            ["StringToInt"] = [new(InstructionType.StringToInt), new(InstructionType.Return)],
            ["StringToFloat"] = [new(InstructionType.StringToFloat), new(InstructionType.Return)],
            ["IntToString"] = [new(InstructionType.IntToString), new(InstructionType.Return)],
            ["FloatToString"] = [new(InstructionType.FloatToString), new(InstructionType.Return)],
            ["CharToString"] = [new(InstructionType.CharToString), new(InstructionType.Return)],
            ["StringToChar"] = [new(InstructionType.StringToChar), new(InstructionType.Return)],
            ["Substring"] = [new(InstructionType.Substring), new(InstructionType.Return)],
            ["StringToCharArray"] = [new(InstructionType.StringToCharArray), new(InstructionType.Return)],
            ["CharArrayToString"] = [new(InstructionType.CharArrayToString), new(InstructionType.Return)],
        };
}