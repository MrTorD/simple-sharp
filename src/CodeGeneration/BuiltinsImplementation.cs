using VirtualMachine;

namespace CodeGen;

public static class BuiltinsImplementation
{
    public static Dictionary<string, List<Instruction>> Functions { get; } =
        new()
        {
            ["WriteInt"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["WriteFloat"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["ReadInt"] = [new(InstructionType.ReadInt), new(InstructionType.Return)],
            ["ReadFloat"] = [new(InstructionType.ReadFloat), new(InstructionType.Return)],
            ["AbsInt"] = [new(InstructionType.Abs), new(InstructionType.Return)],
            ["ToInt"] = [new(InstructionType.ToInt), new(InstructionType.Return)],
            ["ToFloat"] = [new(InstructionType.ToFloat), new(InstructionType.Return)],
        };
}