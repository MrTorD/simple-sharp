using Interpreter;

int x = 5;
while (true)
{
    for (int i = 0; i < 6; i = i + 1)
    {
        if (i % 2 == 0)
        {
            continue;
        }

        Console.WriteLine(i);
    }

    Console.WriteLine(x);
    x = x - 1;
    if (x < 3)
    {
        break;
    }
}

if (args.Length != 1)
{
    Console.Error.WriteLine("Передайте путь до файла с исходным кодом в качестве единственного аргумента");
    return 1;
}

try
{
    ConsoleEnvironment environment = new();
    Interpreter.Interpreter interpreter = new(environment);

    string code = File.ReadAllText(args[0]);
    interpreter.Execute(code);

    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine($"Интерпретатор выбросил исключение: {e.GetType()}: {e.Message}");
    return 1;
}