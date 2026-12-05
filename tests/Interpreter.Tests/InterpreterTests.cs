using Parser;

using VirtualMachine;

namespace Interpreter.Tests;

public class InterpreterTests
{
    [Theory]
    [MemberData(nameof(WellFormedPrograms))]
    public void RunWellFormedProgram(string code, string expected)
    {
        FakeEnvironment environment = new();
        Interpreter interpreter = new(environment);
        interpreter.Execute(code);
        Assert.Equal(expected, environment.Output);
    }

    [Theory]
    [MemberData(nameof(ProgramsWithSyntaxExceptions))]
    [MemberData(nameof(ProgramsWithLexicalExceptions))]
    [MemberData(nameof(ProgramsWithRuntimeExceptions))]
    public void RunIllFormedProgram<T>(string code, T expectedException)
        where T : Exception
    {
        FakeEnvironment environment = new();
        Interpreter interpreter = new(environment);

        T exception = Assert.Throws<T>(() => interpreter.Execute(code));
        Assert.Equal(expectedException.Message, exception.Message);
    }

    public static TheoryData<string, string> WellFormedPrograms() => new()
    {
        { "void main() { }", "" },
        { "void main() { ; {;{;;}} }", "" },
        { "void main() { Write(5); }", "5" },
        { "void main() { Write(1); Write(2); }", "12" },
        { "void main() { Write(3 + -2); }", "1" },
        { "void main() { Write(1 + 4 * 2 ^ 3); }", "33" },
        { "void main() { Write( (8 / 2 / 2) ^ 2 ^ 2); }", "16" },
        { "void main() { Write( (11 - -(4 % 3)) / 3 ); }", "4" },
        { "void main() { Write(2 ^ -2); }", "0" },
        { "void main() { Write(0 ^ 0); }", "1" },
    };

    public static TheoryData<string, SyntaxException> ProgramsWithSyntaxExceptions() => new()
    {
        { "", new("Ожидалась лексема Void, встречен конец файла") },
        { "Write(5);", new("Строка 1, столбец 6: Ожидалась лексема Void, встречена Identifier") },
        { "int main() { Write(5); }", new("Строка 1, столбец 4: Ожидалась лексема Void, встречена Int") },
        { "void main() { Write(5) }", new("Строка 1, столбец 25: Ожидалась лексема Semicolon, встречена CloseBrace") },
        { "void main() { Write(5);", new("Ожидалась лексема CloseBrace, встречен конец файла") },
        {
            "void main() { 5 + 5; }", new(
                "Строка 1, столбец 16: Ожидалась лексема Identifier со значением Write, " +
                "встречена IntLiteral со значением 5")
        },
        {
            "void main() { Write(1 ++ 1); }", new(
                "Строка 1, столбец 25: Ожидался IntLiteral или OpenParenthesis, встречен Plus")
        },
        { "void main() { } Write(5);", new("Лексемы после блока main недопустимы") },
    };

    public static TheoryData<string, LexicalException> ProgramsWithLexicalExceptions() => new()
    {
        { "void main() { @ Write(1); }", new("Строка 1, столбец 15: Встретился неожиданный символ '@'") },
        { "void main() { } @", new("Строка 1, столбец 17: Встретился неожиданный символ '@'") },
    };

    public static TheoryData<string, RuntimeException> ProgramsWithRuntimeExceptions() => new()
    {
        { "void main() { Write(2147483647 + 1); }", new("Переполнение целого числа") },
        { "void main() { Write(-2147483647 - 2); }", new("Переполнение целого числа") },
        { "void main() { Write(-(-2147483647 - 1)); }", new("Переполнение целого числа") },
        { "void main() { Write(1000000 * 3000); }", new("Переполнение целого числа") },
        { "void main() { Write(10 ^ 10); }", new("Переполнение целого числа") },
        { "void main() { Write(5 / 0); }", new("Деление на 0") },
        { "void main() { Write(0 ^ -2); }", new("Переполнение целого числа") },
    };
}