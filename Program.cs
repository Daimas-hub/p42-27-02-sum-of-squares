class Program
{
    // Верните сумму квадратов первых n натуральных чисел: 1² + 2² + … + n².
    static int SumOfSquares(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i * i;
        }
        return sum;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check("n = 2", SumOfSquares(2), 5);
        Check("n = 8", SumOfSquares(8), 204);
        Check("n = 1", SumOfSquares(1), 1);
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }
}
