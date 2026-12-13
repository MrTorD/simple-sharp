using VirtualMachine;

namespace CodeGen;

public class BasicBlock
{
    public BasicBlock(int id)
    {
        Id = id;
        Instructions = [];
    }

    public BasicBlock(int id, List<Instruction> instructions)
    {
        Id = id;
        Instructions = instructions;
    }

    public int Id { get; }

    public List<Instruction> Instructions { get; }

    public void Append(Instruction instruction)
    {
        Instructions.Add(instruction);
    }
}