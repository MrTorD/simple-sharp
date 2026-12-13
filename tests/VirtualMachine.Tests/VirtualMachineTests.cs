using Interpreter.Tests;

namespace VirtualMachine.Tests;

public class VirtualMachineTests
{
    [Theory]
    [MemberData(nameof(WellFormedPrograms))]
    public void RunWellFormedProgram(List<string> input, string expectedOutput, List<Instruction> instructions)
    {
        FakeEnvironment environment = new(input);
        VirtualMachine vm = new(instructions, environment);
        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    [Theory]
    [MemberData(nameof(IllFormedPrograms))]
    public void RunIllFormedProgram(
        List<string> input,
        string output,
        string exceptionMessage,
        List<Instruction> instructions)
    {
        FakeEnvironment environment = new(input);
        VirtualMachine vm = new(instructions, environment);

        RuntimeException e = Assert.Throws<RuntimeException>(vm.RunProgram);
        Assert.Equal(exceptionMessage, e.Message);
        Assert.Equal(output, environment.Output);
    }

    public static TheoryData<List<string>, string, List<Instruction>> WellFormedPrograms() => new()
    {
        {
            [], "3", [
                new(InstructionType.Push, 1),
                new(InstructionType.Push, 2),
                new(InstructionType.Add),
                new(InstructionType.Write),
            ]
        },
        {
            [], "2", [
                new(InstructionType.Push, 3),
                new(InstructionType.Push, 1),
                new(InstructionType.Sub),
                new(InstructionType.Write),
            ]
        },
        {
            [], "12", [
                new(InstructionType.Push, 3),
                new(InstructionType.Push, 4),
                new(InstructionType.Mul),
                new(InstructionType.Write),
            ]
        },
        {
            [], "3", [
                new(InstructionType.Push, 13),
                new(InstructionType.Push, 4),
                new(InstructionType.Div),
                new(InstructionType.Write),
            ]
        },
        {
            [], "1", [
                new(InstructionType.Push, 13),
                new(InstructionType.Push, 4),
                new(InstructionType.DivWithRemainder),
                new(InstructionType.Write),
            ]
        },
        {
            [], "8", [
                new(InstructionType.Push, 2),
                new(InstructionType.Push, 3),
                new(InstructionType.Exponent),
                new(InstructionType.Write),
            ]
        },
        {
            [], "-2", [
                new(InstructionType.Push, 2),
                new(InstructionType.Negate),
                new(InstructionType.Write),
            ]
        },
        {
            [], "22", [
                new(InstructionType.Push, 2),
                new(InstructionType.Duplicate, 2),
                new(InstructionType.Write, 2),
                new(InstructionType.Write, 2),
            ]
        },
        {
            ["1"], "1", [
                new(InstructionType.ReadInt),
                new(InstructionType.DefineVar, "x"),
                new(InstructionType.LoadVar, "x"),
                new Instruction(InstructionType.Write),
            ]
        },
        {
            [], "32", [
                new(InstructionType.Push, 2),
                new(InstructionType.DefineVar, "x"),
                new(InstructionType.PushTable),
                new(InstructionType.Push, 3),
                new(InstructionType.DefineVar, "x"),
                new(InstructionType.LoadVar, "x"),
                new(InstructionType.Write),
                new(InstructionType.PopTable),
                new(InstructionType.LoadVar, "x"),
                new(InstructionType.Write),
            ]
        },
        {
            [], "42", [
                new(InstructionType.Call, 4),
                new(InstructionType.Push, 2),
                new(InstructionType.Write),
                new(InstructionType.Halt),
                new(InstructionType.Push, 4),
                new(InstructionType.Write),
                new(InstructionType.Return),
            ]
        },
    };

    public static TheoryData<List<string>, string, string, List<Instruction>> IllFormedPrograms() => new()
    {
        {
            [], "", "Поток ввода пуст", [
                new(InstructionType.ReadInt),
            ]
        },
        {
            ["Hello"], "", "Строка Hello не является допустимым целым числом", [
                new(InstructionType.ReadInt),
            ]
        },
        {
            ["2147483648"], "", "Строка 2147483648 не является допустимым целым числом", [
                new(InstructionType.ReadInt),
            ]
        },
        {
            [], "", "Попытка снять значение с пустого стека", [
                new(InstructionType.Return),
            ]
        },
        {
            [], "", "Попытка снять значение с пустого стека", [
                new(InstructionType.Write),
            ]
        },
        {
            [], "", "Попытка снять значение с пустого стека", [
                new(InstructionType.Push, 2),
                new(InstructionType.Add),
            ]
        },
        {
            [], "1", "Попытка снять значение с пустого стека", [
                new(InstructionType.Push, 1),
                new(InstructionType.Write),
                new(InstructionType.Write),
            ]
        },
        {
            [], "", "Деление на 0", [
                new(InstructionType.Push, 1),
                new(InstructionType.Push, 0),
                new(InstructionType.Div),
            ]
        },
        {
            [], "", "Деление на 0", [
                new(InstructionType.Push, 1),
                new(InstructionType.Push, 0),
                new(InstructionType.DivWithRemainder),
            ]
        },
        {
            [], "", "Инструкция не содержит необходимого операнда", [
                new(InstructionType.Push),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, 2147483647),
                new(InstructionType.Push, 1),
                new(InstructionType.Add),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, -2147483648),
                new(InstructionType.Push, 1),
                new(InstructionType.Sub),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, 2147483647),
                new(InstructionType.Push, 2),
                new(InstructionType.Mul),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, -2147483648),
                new(InstructionType.Push, -1),
                new(InstructionType.Div),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, -2147483648),
                new(InstructionType.Push, -1),
                new(InstructionType.DivWithRemainder),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, 1000),
                new(InstructionType.Push, 10),
                new(InstructionType.Exponent),
            ]
        },
        {
            [], "", "Переполнение целого числа", [
                new(InstructionType.Push, 0),
                new(InstructionType.Push, -1),
                new(InstructionType.Exponent),
            ]
        },
    };
}