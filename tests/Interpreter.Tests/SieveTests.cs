using System.Globalization;

using TestDoubles;

namespace Interpreter.Tests;

/// <summary>
/// Тесты "Решето Эратосфена"
/// </summary>
public class SieveTests
{
    private const string SieveProgram =
        """
        void main()
        {
            int n = ReadInt();
            bool[] composite = new bool[n + 1];

            int i = 2;
            while (i * i <= n)
            {
                if (!composite[i])
                {
                    int j = i * i;
                    while (j <= n)
                    {
                        composite[j] = true;
                        j = j + i;
                    }
                }
                i = i + 1;
            }

            int count = 0;
            int k = 2;
            while (k <= n)
            {
                if (!composite[k])
                {
                    WriteInt(k);
                    WriteChar(' ');
                    count = count + 1;
                }
                k = k + 1;
            }
            WriteString("\n");
            WriteInt(count);
        }
        """;

    public static TheoryData<int> SieveBoundValues() => [100, 1000, 10_000];

    [Theory]
    [MemberData(nameof(SieveBoundValues))]
    public void RunSieveOfEratosthenes(int n)
    {
        FakeEnvironment environment = new([n.ToString(CultureInfo.InvariantCulture)]);
        Interpreter interpreter = new(environment);

        interpreter.Execute(SieveProgram);

        List<int> primes = FindPrimes(n);
        string expected = string.Join(" ", primes) + " \n" + primes.Count.ToString(CultureInfo.InvariantCulture);
        Assert.Equal(expected, environment.Output);
    }

    private static List<int> FindPrimes(int n)
    {
        bool[] composite = new bool[n + 1];

        int i = 2;
        while (i * i <= n)
        {
            if (!composite[i])
            {
                int j = i * i;
                while (j <= n)
                {
                    composite[j] = true;
                    j = j + i;
                }
            }

            i = i + 1;
        }

        List<int> primes = new();
        int k = 2;
        while (k <= n)
        {
            if (!composite[k])
            {
                primes.Add(k);
            }

            k = k + 1;
        }

        return primes;
    }
}