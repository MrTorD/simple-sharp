using VirtualMachine;

namespace CodeGen;

public static class Buildins
{
    public static Dictionary<string, List<Instruction>> Functions { get; } =
        new()
        {
            ["Write"] = [new(InstructionType.Write), new(InstructionType.Return)],
            ["ReadInt"] = [new(InstructionType.ReadInt), new(InstructionType.Return)],
            ["Abs"] = [new(InstructionType.Abs), new(InstructionType.Return)],
        };
}