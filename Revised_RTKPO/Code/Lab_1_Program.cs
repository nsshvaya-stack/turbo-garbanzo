using System;
using System.Text;

internal static class Program
{
    private static bool IsPrime(long n)
    {
        if (n < 2) return false;
        for (long d = 2; d <= n / d; d++)
            if (n % d == 0) return false;
        return true;
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Максимальный показатель p (от 2 до 20): ");
        if (!int.TryParse(Console.ReadLine(), out int limit) || limit < 2 || limit > 20)
        {
            Console.WriteLine("Ошибка: введите целое число от 2 до 20.");
            return;
        }
        for (int p = 2; p <= limit; p++)
        {
            if (!IsPrime(p)) continue;
            long number = (1L << p) - 1;
            Console.WriteLine($"p={p}, M={number}: {(IsPrime(number) ? "простое" : "составное")}");
        }
        Console.WriteLine("Контрпример: 2^11 − 1 = 2047 = 23 × 89; не все числа Мерсенна простые.");
    }
}
