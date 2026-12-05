using Interpreter.Tests;

namespace VirtualMachine.Tests;

public class VirtualMachineTests
{
    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ProgramsWithoutExceptions(string expectedOutput, List<Instruction> instructions)
    {
        FakeEnvironment environment = new();
        VirtualMachine vm = new(instructions, environment);
        vm.RunProgram();

        Assert.Equal(expectedOutput, environment.Output);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ProgramsWithRuntimeExceptions(string output, string exceptionMessage, List<Instruction> instructions)
    {
        FakeEnvironment environment = new();
        VirtualMachine vm = new(instructions, environment);

        RuntimeException e = Assert.Throws<RuntimeException>(vm.RunProgram);
        Assert.Equal(exceptionMessage, e.Message);
        Assert.Equal(output, environment.Output);
    }

    public static TheoryData<string, List<Instruction>> ValidPrograms() => new()
    {
        {
            "3", [
                new(OperationType.Push, 1),
                new(OperationType.Push, 2),
                new(OperationType.Add),
                new(OperationType.Write),
            ]
        },
        {
            "2", [
                new(OperationType.Push, 3),
                new(OperationType.Push, 1),
                new(OperationType.Sub),
                new(OperationType.Write),
            ]
        },
        {
            "12", [
                new(OperationType.Push, 3),
                new(OperationType.Push, 4),
                new(OperationType.Mul),
                new(OperationType.Write),
            ]
        },
        {
            "3", [
                new(OperationType.Push, 13),
                new(OperationType.Push, 4),
                new(OperationType.Div),
                new(OperationType.Write),
            ]
        },
        {
            "1", [
                new(OperationType.Push, 13),
                new(OperationType.Push, 4),
                new(OperationType.DivWithRemainder),
                new(OperationType.Write),
            ]
        },
        {
            "8", [
                new(OperationType.Push, 2),
                new(OperationType.Push, 3),
                new(OperationType.Exponent),
                new(OperationType.Write),
            ]
        },
        {
            "-2", [
                new(OperationType.Push, 2),
                new(OperationType.Negate),
                new(OperationType.Write),
            ]
        },
    };

    public static TheoryData<string, string, List<Instruction>> InvalidPrograms() => new()
    {
        {
            "", "Попытка снять значение с пустого стека", [
                new(OperationType.Write),
            ]
        },
        {
            "", "Попытка снять значение с пустого стека", [
                new(OperationType.Push, 2),
                new(OperationType.Add),
            ]
        },
        {
            "1", "Попытка снять значение с пустого стека", [
                new(OperationType.Push, 1),
                new(OperationType.Write),
                new(OperationType.Write),
            ]
        },
        {
            "", "Деление на 0", [
                new(OperationType.Push, 1),
                new(OperationType.Push, 0),
                new(OperationType.Div),
            ]
        },
        {
            "", "Деление на 0", [
                new(OperationType.Push, 1),
                new(OperationType.Push, 0),
                new(OperationType.DivWithRemainder),
            ]
        },
        {
            "", "Инструкция Push по указателю 0 не содержит необходимого операнда", [
                new(OperationType.Push),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, 2147483647),
                new(OperationType.Push, 1),
                new(OperationType.Add),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, -2147483648),
                new(OperationType.Push, 1),
                new(OperationType.Sub),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, 2147483647),
                new(OperationType.Push, 2),
                new(OperationType.Mul),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, -2147483648),
                new(OperationType.Push, -1),
                new(OperationType.Div),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, -2147483648),
                new(OperationType.Push, -1),
                new(OperationType.DivWithRemainder),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, 1000),
                new(OperationType.Push, 10),
                new(OperationType.Exponent),
            ]
        },
        {
            "", "Переполнение целого числа", [
                new(OperationType.Push, 0),
                new(OperationType.Push, -1),
                new(OperationType.Exponent),
            ]
        },
    };
}