using CodeGen;

using Parser;

using VirtualMachine;

namespace Interpreter.Tests;

public class InterpreterTests
{
    [Theory]
    [MemberData(nameof(WellFormedPrograms))]
    public void RunWellFormedProgram(string code, List<string> input, string expectedOutput)
    {
        FakeEnvironment environment = new(input);
        Interpreter interpreter = new(environment);
        interpreter.Execute(code);
        Assert.Equal(expectedOutput, environment.Output);
    }

    [Theory]
    [MemberData(nameof(ProgramsWithSyntaxExceptions))]
    [MemberData(nameof(ProgramsWithLexicalExceptions))]
    [MemberData(nameof(ProgramsWithRuntimeExceptions))]
    [MemberData(nameof(ProgramsWithGenerationException))]
    public void RunIllFormedProgram<T>(string code, List<string> input, T expectedException)
        where T : Exception
    {
        FakeEnvironment environment = new(input);
        Interpreter interpreter = new(environment);

        T exception = Assert.Throws<T>(() => interpreter.Execute(code));
        Assert.Equal(expectedException.Message, exception.Message);
    }

    public static TheoryData<string, List<string>, string> WellFormedPrograms() => new()
    {
        { "void main() { }", [], "" },
        { "void main() { ; {;{;;}} }", [], "" },
        { "void main() { Write(5); }", [], "5" },
        { "void main() { Write(1); Write(2); }", [], "12" },
        { "void main() { Write(3 + -2); }", [], "1" },
        { "void main() { Write(1 + 4 * 2 ^ 3); }", [], "33" },
        { "void main() { Write( (8 / 2 / 2) ^ 3 ^ 2); }", [], "512" },
        { "void main() { Write( (11 - -(4 % 3)) / 3 ); }", [], "4" },
        { "void main() { Write(2 ^ -2); }", [], "0" },
        { "void main() { Write(0 ^ 0); }", [], "1" },
        { "int myFunc(int x) { return x * x; } void main() { Write(myFunc(5)); }", [], "25" },
        { "void main() { int x = 7; Write(x - 1); Write(x); }", [], "67" },
        { "void main() { int x = 2; int y = 4; x = y = 7; Write(x); Write(y);}", [], "77" },
        { "void main() { int x = 2; int y = x = 4; Write(x); Write(y);}", [], "44" },
        { "void main() { int x = 2; { int x = 1; Write(x); } Write(x);}", [], "12" },
        { "void Foo(){ return; Write(4);} void main() { Foo(); }", [], "" },
        { "void Foo(int Foo){; Write(Foo);} void main() { int Foo = 4; Foo(Foo); }", [], "4" },
        {
            "int RectSquare(int x1, int y1, int x2, int y2) { return (x2 - x1) * (y2 - y1) ;}  " +
            "void main() { Write(RectSquare(-2, -2, 2, 2)); }",
            [], "16"
        },
        {
            "int RectSquare(int x1, int y1, int x2, int y2) { return (x2 - x1) * (y2 - y1) ;}  " +
            "void main() { Write(RectSquare(-2, -2, 2, 2)); }",
            [], "16"
        },
        {
            "int CircleSquare(int radius) { return radius * radius * 355/113; }  " +
            "void main() { Write(CircleSquare(6)); }",
            [], "113"
        },
        { "void main() { Write(ReadInt()); }", ["+60"], "60" },
        { "void main() { Write(Abs(-2147483647)); Write(Abs(2)); }", [], "21474836472" },
        {
            "void Foo(int x) { Write(y); } " +
            "void main() { int y = 4; Foo(2); } ",
            [], new("4")
        },
    };

    public static TheoryData<string, List<string>, SyntaxException> ProgramsWithSyntaxExceptions() => new()
    {
        { "Write(5);", [], new("Строка 1, столбец 6: Ожидались лексемы: Void, Int, встречена: Identifier") },
        {
            "void main() { Write(5) }", [], new(
                "Строка 1, столбец 25: " +
                "Ожидались лексемы: Semicolon, встречена: CloseBrace")
        },
        { "void main() { Write(5);", [], new("Ожидались лексемы: CloseBrace, встречен конец файла") },
        {
            "void main() { 5 + 5; }", [], new(
                "Строка 1, столбец 16: Ожидались лексемы: Identifier, встречена: IntLiteral")
        },
        {
            "void main() { Write(1 ++ 1); }", [], new(
                "Строка 1, столбец 25: Ожидались лексемы: IntLiteral, Identifier, OpenParenthesis, встречена: Plus")
        },
        {
            "void main() { } Write(5);", [], new(
                "Строка 1, столбец 22: Ожидались лексемы: " +
                "Void, Int, встречена: Identifier")
        },
    };

    public static TheoryData<string, List<string>, LexicalException> ProgramsWithLexicalExceptions() => new()
    {
        { "void main() { @ Write(1); }", [], new("Строка 1, столбец 15: Встретился неожиданный символ '@'") },
        { "void main() { } @", [], new("Строка 1, столбец 17: Встретился неожиданный символ '@'") },
    };

    public static TheoryData<string, List<string>, CodeGenerationException> ProgramsWithGenerationException() => new()
    {
        { "", [], new("Программа должна иметь точку входа") },
        { "void main() { Foo(5); }", [], new("Функция с именем Foo не объявлена") },
        { "int Foo() {return 4;} int Foo(int x){return x;}", [], new("Функция с именем Foo уже объявлена") },
        { "void main() { int x=5; x = 5 = 6; }", [], new("Левым операндом присваивания должна быть переменная") },
        { "int main() { Write(5); }", [], new("Программа должна иметь точку входа") },
        { "void Foo() {main();} void main() {}", [], new("Вызов функции main недопустим") },
        { "void Write() {} void main() {}", [], new("Функция с именем Write уже объявлена") },
    };

    public static TheoryData<string, List<string>, RuntimeException> ProgramsWithRuntimeExceptions() => new()
    {
        { "void main() { Write(2147483647 + 1); }", [], new("Переполнение целого числа") },
        { "void main() { Write(-2147483647 - 2); }", [], new("Переполнение целого числа") },
        { "void main() { Write(-(-2147483647 - 1)); }", [], new("Переполнение целого числа") },
        { "void main() { Write(1000000 * 3000); }", [], new("Переполнение целого числа") },
        { "void main() { Write(10 ^ 10); }", [], new("Переполнение целого числа") },
        { "void main() { Write(5 / 0); }", [], new("Деление на 0") },
        { "void main() { Write(0 ^ -2); }", [], new("Переполнение целого числа") },
        {
            "void main() { int x = 4; { int y = x + 2; Write(x); }" +
            " Write(x + y); }",
            [], new("Переменная с именем y не найдена")
        },
        { "void main() { int x = 4; int x = 5; }", [], new("Переменная с именем x уже существует") },
        { "void main() { Write(ReadInt()); }", [], new("Поток ввода пуст") },
        { "void main() { Write(ReadInt()); }", ["60abc"], new("Строка 60abc не является допустимым целым числом") },
        { "void main() { Write(Abs(-2147483647 - 1)); }", [], new("Переполнение целого числа") },
        {
            "void Foo(int x) { Write(y); } " +
            "void main() { int y = 4; Foo(2); Write(x); } ",
            [], new("Переменная с именем x не найдена")
        },
        {
            "void Foo() { int y=1; Write(x);} " +
            "void main() { int x = 2; Foo(); Write(y); } ",
            [], new("Переменная с именем y не найдена")
        },
    };
}