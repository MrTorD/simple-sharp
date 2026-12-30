using Parser;

using Semantics;

using TestDoubles;

using VirtualMachine;

namespace Interpreter.Tests;

public class InterpreterTests
{
    [Theory]
    [MemberData(nameof(WellFormedPrograms))]
    public void RunWellFormedProgram(string code, string input, string expectedOutput)
    {
        FakeEnvironment environment = new(input);
        Interpreter interpreter = new(environment);
        interpreter.Execute(code);
        Assert.Equal(expectedOutput, environment.Output);
    }

    [Theory]
    [MemberData(nameof(ProgramsWithLexicalExceptions))]
    [MemberData(nameof(ProgramsWithSyntaxExceptions))]
    [MemberData(nameof(ProgramsWithSemanticException))]
    [MemberData(nameof(ProgramsWithRuntimeExceptions))]
    public void RunIllFormedProgram<T>(string code, string input, T expectedException)
        where T : Exception
    {
        FakeEnvironment environment = new(input);
        Interpreter interpreter = new(environment);

        T exception = Assert.Throws<T>(() => interpreter.Execute(code));
        Assert.Equal(expectedException.Message, exception.Message);
    }

    public static TheoryData<string, string, string> WellFormedPrograms() => new()
    {
        {
            """
            void main()
            {
                int b = 4;
                while(b > 3)
                {
                    int b = 2;
                    {
                        int c = 4;
                        { { { break; } } }
                    }
                }
                WriteInt(b);
            }
            """,
            "", "4"
        },
        { "void main() { }", "", "" },
        { "void main() { WriteInt(5); }", "", "5" },
        { "void main() { WriteInt(1); WriteInt(2); }", "", "12" },
        { "void main() { WriteInt(3 + -2); }", "", "1" },
        { "void main() { WriteInt(1 + 4 * 2 ^ 3); }", "", "33" },
        { "void main() { WriteInt( (8 / 2 / 2) ^ 3 ^ 2); }", "", "512" },
        { "void main() { WriteInt( (11 - -(4 % 3)) / 3 ); }", "", "4" },
        { "void main() { WriteInt(2 ^ -2); }", "", "0" },
        { "void main() { WriteInt(0 ^ 0); }", "", "1" },
        {
            "void main() { " +
            "float value = 2.3 + 2.4 * 1.2 - 0.2 / 0.1; " +
            "if (value >= 3.18 && value <= 3.19) WriteInt(1);}",
            "", "1"
        },
        { "int myFunc(int x) { return x * x; } void main() { WriteInt(myFunc(5)); }", "", "25" },
        { "void main() { int x = 7; WriteInt(x - 1); WriteInt(x); }", "", "67" },
        { "void main() { int x = 2; int y = 4; x = y = 7; WriteInt(x); WriteInt(y);}", "", "77" },
        { "void main() { int x = 2; int y = x = 4; WriteInt(x); WriteInt(y);}", "", "44" },
        { "void main() { int x = 2; { int x = 1; WriteInt(x); } WriteInt(x);}", "", "12" },
        { "void Foo(){ return; WriteInt(4);} void main() { Foo(); }", "", "" },
        { "void Foo(int Foo){ WriteInt(Foo);} void main() { int Foo = 4; Foo(Foo); }", "", "4" },
        {
            "int RectSquare(int x1, int y1, int x2, int y2) { return (x2 - x1) * (y2 - y1) ;}  " +
            "void main() { WriteInt(RectSquare(-2, -2, 2, 2)); }",
            "", "16"
        },
        {
            "int CircleSquare(int radius) { return radius * radius * 355/113; }" +
            "void main() { WriteInt(CircleSquare(6)); }",
            "", "113"
        },
        { "void main() { WriteInt(ReadInt()); }", "+60", "60" },
        { "void main() { WriteInt(AbsInt(-2147483647)); WriteInt(AbsInt(2)); }", "", "21474836472" },
        { "void main() { float x = -5.; WriteFloat(x / 2.); }", "", "-2.5" },
        {
            "void main() { WriteInt(Foo(4)); WriteInt(Foo(-2)); }" +
            "int Foo(int x) { if (x > 0) return x; else return 2 * x; }",
            "", "4-4"
        },
        { "void main() { int a = new int[4][3]; WriteInt(a); }", "", "0" },
        {
            """
            int Fibonacci(int n) 
            {
                int fib1 = 0;
                int fib2 = 1;
                for (int i = -1; i < n - 2; i = i + 1;)
                {
                    int fibSum = fib1 + fib2; 
                    fib1 = fib2; 
                    fib2 = fibSum;
                }
                return fib2;
            }
            void main() 
            { WriteInt(Fibonacci(10)); }
            """,
            "", "55"
        },
        {
            """
            void main()
            {
                WriteInt(Factorial(ReadInt()));
            }
            int Factorial(int num)
            {
                if (num <= 1)
                    return 1;
                else
                    return num * Factorial(num - 1);
            }
            """,
            "10", "3628800"
        },
        {
            """
            void main()
            {
                int x = 0;
                while (x < 5)
                {
                    WriteInt(x);
                    x = x + 1;
                }
            }
            """,
            "", "01234"
        },
        {
            """
            void main()
            {
                int x = 5;
                while (true)
                {
                    for (int i = 0; i < 6; i = i + 1;)
                    {
                        if (i % 2 == 0) { { continue; } }
                        WriteInt(i);
                    }

                    WriteInt(x);
                    x = x - 1;
                    if (x < 3) break;
                }
            }
            """,
            "", "135513541353"
        },
        {
            """
            void main()
            {
                int a = 7;
                int x = 0;
                while(x < 5)
                {
                    x = x + 1;
                    int a = 4;
                    {{ int a = 2;
                    {
                        for (int i = 2; i < 4; i = i + 1;)
                        { break; }
                        break;
                    }
                    }}
                }
                WriteInt(a);
            }
            """,
            "", "7"
        },
        {
            """
            void main()
            {
                for (int i = 0; i < 3 && !!Foo(i) || Bar(i); i = i + 1;)
                {}
            }
            bool Bar(int x) { if (x < 5) WriteInt(9); return x < 5; }
            bool Foo(int y) { if (y < 5) WriteInt(y); return y < 5; }
            """,
            "", "01299"
        },
        { "void main() { float x = ReadFloat(); WriteFloat(x); }", "4.452", "4.452" },
        {
            "void main() { Foo(4, 5); }" +
            "void Foo(int x, int y) { WriteInt(x); WriteInt(y); }",
            "", "45"
        },
        {
            "void main() { float x = 4.; float y = 5.; if (Foo(x, y) && x <= y && Bar(y, x) && Func(x, y)) WriteInt(2); }" +
            "bool Foo(float x, float y) { return x != y; }" +
            "bool Bar(float x, float y) { return x >= y; }" +
            "bool Func(float x, float y) { WriteInt(1); return y > x; } ",
            "", "12"
        },
        {
            "void main() { float x = ReadFloat(); int y = FloatToInt(x);" +
            "WriteInt(y); WriteFloat(IntToFloat(y)); }",
            "4.94", "44"
        },
        { "void main() { WriteString(\"\"); WriteInt(\"\".Length); }", "", "0" },
        {
            """
            void main()
            {
                string hello = "Hello";
                string world = "World";
                string s = hello + ", " + world + "!";
                WriteString(s);
                WriteInt(s.Length);
                WriteString(Substring(s, 7, 5));
                WriteInt(StringToInt("42"));
                WriteString(IntToString(-17));
                WriteFloat(StringToFloat("2.5"));
                WriteString(FloatToString(2.5));
            }
            """,
            "", "Hello, World!13World42-172.52.5"
        },
        {
            """
            void main()
            {
                string s = "abc";
                WriteString(s);
                WriteInt(s.Length);
                string[] arr = { "hello" };
                WriteString(arr[0][0]);
            }
            """,
            "", "abc3h"
        },
        {
            """
            void main()
            {
                string a = "abc";
                string b = "abd";
                if (a < b && a != b && a == "abc") WriteInt(1);
                if (a > b) WriteInt(2);
                if ("x" >= "x") WriteInt(3);
                if (a <= b || a >= b) WriteInt(4);
            }
            """,
            "", "134"
        },
        { "void main() { string s = ReadString(); WriteString(s + \"!\"); }", "hello", "hello!" },
        {
            "void main() { for (int i = 0; i < 4; i = i + 1;)" +
            " WriteString(ReadString()); }",
            "hello\rworld\nbye\r\nworld", "helloworldbyeworld"
        },
        {
            "void main() { for (int i = 0; i < 4; i = i + 1;)" +
            " WriteString(ReadString()); }",
            "\n\n\n\n\n", ""
        },
        {
            "void main() { if (StringToFloat(\"1.532001\") == 1.532001) WriteBool(true); " +
            "WriteString(\" \"); WriteBool(StringToFloat(\"1.532001\") != 1.532001); }",
            "", "true false"
        },
        {
            """
            void main()
            {
                int[] ints = { 1, 151, 3 };
                float[] floats = { 1.5, 2.5 };
                string[] strings = { "x", "y" };
                bool[] bools = { false, false };
                bools[1] = true;
                WriteInt(ints.Length);
                WriteInt(floats.Length);
                WriteInt(strings.Length);
                WriteInt(bools.Length);
                WriteString(" ");
                WriteInt(ints[1]);
                WriteFloat(floats[1]);
                WriteString(strings[1]);
                WriteBool(bools[1]);
            }
            """,
            "", "3222 1512.5ytrue"
        },
        {
            """
            void main()
            {
                int[] ints = new int[3];
                float[] floats = new float[2];
                string[] strings = new string[2];
                bool[] bools = new bool[2];
                WriteInt(ints.Length);
                WriteInt(floats.Length);
                WriteInt(strings.Length);
                WriteInt(bools.Length);
                WriteString(" ");
                WriteInt(ints[1]);
                WriteFloat(floats[1]);
                WriteString(strings[1]);
                WriteBool(bools[1]);
            }
            """,
            "", "3222 00false"
        },
        {
            """
            int[] Copy(int[] source)
            {
                int[] result = new int[source.Length];
                int i = 0;
                while (i < source.Length)
                {
                    result[i] = source[i];
                    i = i + 1;
                }
                return result;
            }

            void SetFirst(int[] values, int value)
            {
                values[0] = value;
            }

            void main()
            {
                int[] original = { 1, 2, 3, 4 };
                int[] copy = Copy(original);
                copy[1] = 20;
                SetFirst(original, 10);
                WriteInt(original.Length);
                WriteInt(original[0]);
                WriteInt(original[1]);
                WriteInt(copy[0]);
                WriteInt(copy[1]);
            }
            """,
            "", "4102120"
        },
        {
            "void main() { string s = \"hello\"; Foo(s); WriteString(s);  }" +
            "void Foo(string s) { s = \"bye\"; WriteString(s); WriteString(Bar(s)); }" +
            "string Bar(string s) { return \"bar\" + s; }",
            "", "byebarbyehello"
        },
        { "void main() { WriteInt(\"🚀\".Length); }", "", "2" },
        { "string Foo() { return \"abc\"; } void main() { WriteInt(Foo().Length); }", "", "3" },
    };

    public static TheoryData<string, string, LexicalException> ProgramsWithLexicalExceptions() => new()
    {
        { "void main() { @ WriteInt(1); }", "", new("Строка 1, столбец 15: Встретился неожиданный символ '@'") },
        { "void main() { } @", "", new("Строка 1, столбец 17: Встретился неожиданный символ '@'") },
    };

    public static TheoryData<string, string, SyntaxException> ProgramsWithSyntaxExceptions() => new()
    {
        {
            "WriteInt(5);", "", new(
                "Строка 1, столбец 9: Ожидались лексемы: " +
                "Void, Int, Float, Bool, String, встречена: Identifier")
        },
        {
            "void main() { WriteInt(5) }", "", new(
                "Строка 1, столбец 28: " +
                "Ожидались лексемы: Semicolon, встречена: CloseBrace")
        },
        { "void main() { WriteInt(5);", "", new("Ожидались лексемы: CloseBrace, встречен конец файла") },
        {
            "void main() { 5 + 5; }", "", new(
                "Строка 1, столбец 16: Ожидались лексемы: Identifier, встречена: IntLiteral")
        },
        {
            "void main() { WriteInt(1 ++ 1); }", "", new(
                "Строка 1, столбец 28: Ожидались лексемы: IntLiteral, True, False, FloatLiteral, StringLiteral, " +
                "Identifier, New, OpenBrace, OpenParenthesis, встречена: Plus")
        },
        {
            "void main() { } WriteInt(5);", "", new(
                "Строка 1, столбец 25: Ожидались лексемы: " +
                "Void, Int, Float, Bool, String, встречена: Identifier")
        },
        {
            "void main() { string x = \"1\"; WriteString(x[]); }", "", new(
                "Строка 1, столбец 46: Ожидались лексемы: " +
                "IntLiteral, True, False, FloatLiteral, StringLiteral, " +
                "Identifier, New, OpenBrace, OpenParenthesis, встречена: CloseBracket")
        },
        {
            "void main() { int[] a = new int[][4]; }", "", new(
                "Строка 1, столбец 34: Ожидались лексемы: " +
                "IntLiteral, True, False, FloatLiteral, StringLiteral, " +
                "Identifier, New, OpenBrace, OpenParenthesis, встречена: CloseBracket")
        },
        {
            "void main() { int[] a = new int[][]; }", "", new(
                "Строка 1, столбец 34: Ожидались лексемы: " +
                "IntLiteral, True, False, FloatLiteral, StringLiteral, " +
                "Identifier, New, OpenBrace, OpenParenthesis, встречена: CloseBracket")
        },
        {
            "void main() { int[] a = { 4, 2 }; WriteInt(a.Count); }", "", new(
                "Строка 1, столбец 51: Поддерживается только свойство Length")
        },
        {
            "void main() { int[][] a = { {5}, {4} }; }", "", new(
                "Строка 1, столбец 21: Ожидались лексемы: Identifier, встречена: OpenBracket")
        },
        {
            "void main() { }" +
            "void[] foo () { return {}; }",
            "", new(
                "Строка 1, столбец 21: Массив не может иметь тип void")
        },
        {
            "void main() { int x = 4; x + 1; }", "", new(
                "Строка 1, столбец 29: Ожидались лексемы: OpenParenthesis, Assign, встречена: Plus")
        },
        {
            "void main() { Foo() = 5; }" +
            "int Foo() { return 4;}",
            "", new(
                "Строка 1, столбец 22: Ожидались лексемы: Semicolon, встречена: Assign")
        },
        {
            "void main() { if (false) int i = 5; }", "", new(
                "Строка 1, столбец 29: Ожидались лексемы: Identifier, встречена: Int")
        },
        {
            "void main() { while (true) int k = 5; }", "", new(
                "Строка 1, столбец 31: Ожидались лексемы: Identifier, встречена: Int")
        },
        {
            "void main() { " +
            "for (int i = 0; i < 3; i = i + 1;) int j = 5;}",
            "", new("Строка 1, столбец 53: Ожидались лексемы: Identifier, встречена: Int")
        },
        {
            "void main() { int[] a = {}; }", "", new(
                "Строка 1, столбец 27: Ожидались лексемы: " +
                "IntLiteral, True, False, FloatLiteral, StringLiteral, Identifier, New, OpenBrace, OpenParenthesis, встречена: CloseBrace")
        },
    };

    public static TheoryData<string, string, SemanticException> ProgramsWithSemanticException() => new()
    {
        { "void main() { Foo(); }", "", new("Функция с именем Foo не объявлена") },
        { "void Foo() {} void main() {} int Foo(int x) {} ", "", new("Функция с именем Foo уже объявлена") },
        { "void main() { x = 4; }", "", new("Переменная с именем x не объявлена") },
        { "void main() { int x = 4; int x = 2; }", "", new("Переменная с именем x уже объявлена") },
        {
            "void Foo() { WriteInt(x); } " +
            "void main() { int x = 4; Foo(); }",
            "", new("Переменная с именем x не объявлена")
        },
        {
            "void Foo(int x) { WriteInt(x); }" +
            "void main() { int x = 4; Foo(); }",
            "", new("Количество аргументов в вызове функции должно соответствовать объявлению")
        },
        {
            "int Foo(int x) { return; WriteInt(x); } " +
            "void main() { Foo(5); }",
            "", new("Отсутствует возвращаемое значение")
        },
        {
            "void main() { WriteInt(Bar(10-4)); } " +
            "int Bar(int x, int y) { return x - 2 * y;}",
            "", new("Количество аргументов в вызове функции должно соответствовать объявлению")
        },
        {
            "void main() { WriteFloat(Bar(10-4)); } " +
            "int Bar(int x) { return x + 5; }",
            "", new("В функции WriteFloat в качестве 1-го аргумента ожидался Float, получен Int")
        },
        {
            "void main() {" +
            "if (5 + 1) WriteInt(4); }",
            "", new("Выражение в условии if должно иметь тип Bool, получен Int")
        },
        {
            "void main() { while (Foo()) WriteInt(4); }" +
            "float Foo() { return 4.;}",
            "", new("Выражение в условии while должно иметь тип Bool, получен Float")
        },
        {
            "void main() { for(int i = 0; Bar(); i = i + 1;){} }" +
            " void Bar() {}",
            "", new("Выражение в условии for должно иметь тип Bool, получен Void")
        },
        {
            "void main() {" +
            "bool flag = true + true; }",
            "", new("Операнды операции Add должны иметь тип Float, Int, String, получен Bool")
        },
        {
            "void main() { int x = 2 && 3; }", "", new(
                "Операнды операции And должны иметь тип Bool, получен Int")
        },
        { "void main() { float x = 2; }", "", new("Тип инициализатора должен совпадать с типом переменной") },
        {
            "int Foo() { if (5 > 4) return 5; }" +
            "void main() {}",
            "", new("Функция Foo должна возвращать значение на всех путях выполнения")
        },
        {
            "void main() {WriteBool(new bool[2] == {false, false});}", "", new(
                "Операнды операции Equal должны иметь тип Float, Int, String, получен ArrayBool")
        },
        {
            "void main() { string s = \"abc\"; s[0] = \"x\"; WriteString(s); }", "", new(
                "Строка неизменяема, нельзя присвоить значение ее символу")
        },
        {
            "int Foo() { break; }" +
            "void main() { while(false) Foo(); }",
            "", new("Инструкция break должна находиться в теле цикла")
        },
        {
            "int Foo() { if (5 > 4) continue; }" +
            "void main() {}",
            "", new("Инструкция continue должна находиться в теле цикла")
        },
        {
            "void main() { Foo();} " +
            "int Foo() { return 4.; }",
            "", new("Тип возвращаемого значения функции не соответствует типу выражения")
        },
        {
            "void main() { return Foo(); } " +
            "void Foo() { WriteInt(4); }",
            "", new("Инструкция Return в функции с типом Void не должна иметь какого-либо выражения")
        },
        {
            "void main() { for (int i = 0; i < 10; i = i + 1;) " +
            "{ if (i % 2 == 0) {{ continue; }} } WriteInt(i); }",
            "", new("Переменная с именем i не объявлена")
        },
        {
            "void main() { int[] a = { 4, 2 }; WriteInt(a.Length.Length); }", "", new(
                "Тип Int не имеет свойства Length")
        },
        {
            "void main() { bool a = 5 != 4; WriteInt(a.Length); }", "", new(
                "Тип Bool не имеет свойства Length")
        },
        {
            "void main() { int[] a = { {5}, {4} }; }", "", new(
                "Элементами массива могут быть только скалярные типы")
        },
        {
            """
            void main()
            {   
                while(true)
                {
                    int a = 4;
                    {{ int a = 2;
                    {
                        for (int i = 2; i < 4; i = i + 1;)
                        { break; }
                        { break; }
                    }
                    }}
                }
                WriteInt(a);
            }
            """,
            "", new("Переменная с именем a не объявлена")
        },
        { "", "", new("Программа должна иметь точку входа") },
        { "void main() { Foo(5); }", "", new("Функция с именем Foo не объявлена") },
        { "int Foo() {return 4;} int Foo(int x){return x;}", "", new("Функция с именем Foo уже объявлена") },
        { "void main() { int x=5; x = 5 = 6; }", "", new("Левый операнд присваивания должен быть переменной") },
        { "int main() { WriteInt(5); }", "", new("Функция main должна иметь сигнатуру: void main()") },
        { "void Foo() {main();} void main() {}", "", new("Вызов функции main недопустим") },
        { "void WriteInt() {} void main() {}", "", new("Функция с именем WriteInt уже объявлена") },
        {
            "void main() { WriteFloat(4.0 % 2.0); }", "", new(
                "Операнды операции DivWithRemainder" +
                " должны иметь тип Int, получен Float")
        },
        {
            "void main() { WriteFloat(4.0 ^ 2.0); }", "", new(
                "Операнды операции Exponent " +
                "должны иметь тип Int, получен Float")
        },
        { "void main() { if (!5) WriteInt(1); }", "", new("Операндом логического НЕ должен быть тип Bool") },
        {
            "void main() { int x = 4; x = 4.; }", "", new(
                "Тип левого операнда присваивания должен совпадать с типом правого операнда")
        },
        {
            "void main() { if (!false && -false) WriteInt(1); }", "", new(
                "Операндом унарного " +
                "минуса должен быть Float или Int")
        },
        {
            "void main() { if (false == false) " +
            "WriteInt(1); }",
            "", new("Операнды операции Equal должны иметь тип Float, Int, String, получен Bool")
        },
        {
            "void main() { if (!false == 4) WriteInt(1); }", "", new(
                "Операнды бинарной операции должны иметь одинаковые типы")
        },
        { "void main() { int[] a = { 1, 2 }; WriteInt(a[1.0]); }", "", new("Индекс массива должен иметь тип int") },
        { "void main() { int x = 1; WriteInt(x[0]); }", "", new("Тип int не поддерживает доступ по индексу") },
        { "void main() { bool f = false; WriteBool(f[0]); }", "", new("Тип bool не поддерживает доступ по индексу") },
        {
            "void main() { int[] a = { 1, 2.0 }; }", "", new(
                "Все элементы литерала массива должны иметь одинаковый тип")
        },
        { "void main() { int[] a = new int[\"x\"]; }", "", new("Размер массива должен иметь тип int") },
        {
            "void main() { int[] a = { 1 }; a[0] = \"x\"; }", "", new(
                "Тип левого операнда присваивания должен совпадать с типом правого операнда")
        },
        {
            "void main() { string x = \"1\"; WriteString(x[{4}]); }", "", new(
                "Индекс массива должен иметь тип int")
        },
        {
            "void main() { string x = \"1\" - \"0\"; WriteString(x); }", "", new(
                "Операнды операции Sub должны иметь тип Float, Int, получен String")
        },
    };

    public static TheoryData<string, string, RuntimeException> ProgramsWithRuntimeExceptions() => new()
    {
        { "void main() { WriteInt(2147483647 + 1); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(-2147483647 - 2); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(-(-2147483647 - 1)); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(1000000 * 3000); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(10 ^ 10); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(5 / 0); }", "", new("Деление на 0") },
        { "void main() { WriteInt(0 ^ -2); }", "", new("Переполнение целого числа") },
        { "void main() { WriteInt(ReadInt()); }", "", new("Поток ввода пуст") },
        { "void main() { WriteInt(ReadInt()); }", "60abc", new("Строка 60abc не является допустимым целым числом") },
        { "void main() { WriteInt(AbsInt(-2147483647 - 1)); }", "", new("Переполнение целого числа") },
        { "void main() { ReadInt(); }", "", new("Поток ввода пуст") },
        { "void main() { ReadFloat(); }", "", new("Поток ввода пуст") },
        { "void main() { ReadString(); }", "", new("Поток ввода пуст") },
        {
            "void main() " +
            "{ ReadFloat(); }",
            "4124a", new("Строка 4124a не является допустимым числом с плавающей точкой")
        },
        { "void main() { float a = 0. / 0.; }", "", new("Невалидная операция с числом с плавающей точкой") },
        {
            "void main() { float a = 999999999999999999999." +
            " * 99999999999999999999.; }",
            "", new("Невалидная операция с числом с плавающей точкой")
        },
        {
            "void main() { int[] a = { 1, 2 }; WriteInt(a[2]); }", "", new(
                "Индекс 2 выходит за границы массива длины 2")
        },
        {
            "void main() { int[] a = { 1, 2 }; WriteInt(a[-1]); }", "", new(
                "Индекс -1 выходит за границы массива длины 2")
        },
        {
            "void main() { int[] a = new int[3] ; a[3] = 4; }", "", new(
                "Индекс 3 выходит за границы массива длины 3")
        },
        { "void main() { int[] a = new int[ReadInt()]; }", "-1", new("Длина массива не может быть отрицательной") },
        {
            "void main() { string s = \"ab\"; WriteString(s[2]); }", "", new(
                "Индекс 2 выходит за границы строки длины 2")
        },
        { "void main() { WriteString(Substring(\"abc\", 2, 2)); }", "", new("Недопустимые границы подстроки") },
        { "void main() { WriteString(Substring(\"abc\", -1, 2)); }", "", new("Недопустимые границы подстроки") },
        { "void main() { WriteString(Substring(\"abc\", 4, 0)); }", "", new("Недопустимые границы подстроки") },
        { "void main() { WriteString(Substring(\"abc\", 0, 4)); }", "", new("Недопустимые границы подстроки") },
        {
            "void main() { WriteInt(StringToInt(\"abc\")); }", "", new("Строка abc не является допустимым целым числом")
        },
        {
            "void main() { WriteFloat(StringToFloat(\"abc\")); }", "", new(
                "Строка abc не является допустимым числом с плавающей точкой")
        },
    };
}