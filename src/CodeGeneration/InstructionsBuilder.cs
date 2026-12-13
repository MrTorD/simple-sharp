using VirtualMachine;

namespace CodeGen;

public class InstructionsBuilder
{
    private readonly List<BasicBlock> _basicBlocks;
    private BasicBlock? _entryPoint;

    public InstructionsBuilder()
    {
        _basicBlocks = [];
        InsertPoint = CreateBasicBlock([new(InstructionType.Call, 0), new(InstructionType.Halt)]);
    }

    public BasicBlock InsertPoint { get; set; }

    public List<Instruction> Build()
    {
        if (_entryPoint is null)
        {
            throw new CodeGenerationException("Программа должна иметь точку входа");
        }

        List<int> addresses = CalculateBasicBlockAddresses();
        List<Instruction> instructions = [];

        foreach (BasicBlock block in _basicBlocks)
        {
            foreach (Instruction instruction in block.Instructions)
            {
                if (IsJump(instruction.Type))
                {
                    int newAddress = addresses[instruction.Operand.AsInt()];
                    instructions.Add(new Instruction(instruction.Type, newAddress));
                }
                else
                {
                    instructions.Add(instruction);
                }
            }

            if (block == _entryPoint)
            {
                instructions[0] = new(InstructionType.Call, addresses[block.Id]);
            }
        }

        return instructions;
    }

    public void SetEntryPoint(BasicBlock block)
    {
        _entryPoint = block;
    }

    public BasicBlock CreateBasicBlock()
    {
        BasicBlock block = new(_basicBlocks.Count);
        _basicBlocks.Add(block);

        return block;
    }

    public BasicBlock CreateBasicBlock(List<Instruction> instructions)
    {
        BasicBlock block = new(_basicBlocks.Count, instructions);
        _basicBlocks.Add(block);

        return block;
    }

    public void Append(Instruction instruction)
    {
        if (IsJump(instruction.Type))
        {
            throw new InvalidOperationException($"Инструкцию с типом {instruction.Type} нельзя добавить этим методом");
        }

        InsertPoint.Append(instruction);
    }

    public void AppendJump(InstructionType type, BasicBlock target)
    {
        if (!IsJump(type))
        {
            throw new InvalidOperationException($"Инструкцию с типом {type} нельзя добавить этим методом");
        }

        InsertPoint.Append(new Instruction(type, target.Id));
    }

    private List<int> CalculateBasicBlockAddresses()
    {
        List<int> addresses = new(_basicBlocks.Count);
        int nextAddress = 0;
        foreach (BasicBlock block in _basicBlocks)
        {
            addresses.Add(nextAddress);
            nextAddress += block.Instructions.Count();
        }

        return addresses;
    }

    private static bool IsJump(InstructionType type)
    {
        return type is InstructionType.Call;
    }
}