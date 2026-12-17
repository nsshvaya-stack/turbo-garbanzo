using System;
using System.Linq;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var random = new Random();
        double[] values = new double[120];
        // Преобразование Бокса — Мюллера: N(3, 2²), дисперсия равна 4.
        for (int i = 0; i < values.Length; i += 2)
        {
            double u1 = 1.0 - random.NextDouble();
            double u2 = random.NextDouble();
            double radius = Math.Sqrt(-2 * Math.Log(u1));
            values[i] = 3 + 2 * radius * Math.Cos(2 * Math.PI * u2);
            values[i + 1] = 3 + 2 * radius * Math.Sin(2 * Math.PI * u2);
        }
        Array.Sort(values);
        double[] differences = new double[values.Length - 1];
        for (int i = 1; i < values.Length; i++) differences[i - 1] = values[i] - values[i - 1];
        double mean = differences.Average();
        double variance = differences.Select(x => (x - mean) * (x - mean)).Average();
        double min = differences.Min(), max = differences.Max();
        int[] counts = new int[10];
        foreach (double x in differences)
        {
            int index = max == min ? 0 : Math.Min(9, (int)((x - min) / (max - min) * 10));
            counts[index]++;
        }
        Console.WriteLine("Разности: " + string.Join("; ", differences.Select(x => x.ToString("F4"))));
        Console.WriteLine($"Среднее: {mean:F6}; дисперсия: {variance:F6}");
        for (int i = 0; i < 10; i++)
        {
            double left = min + (max - min) * i / 10, right = min + (max - min) * (i + 1) / 10;
            string interval = max == min ? (i == 0 ? $"[{min:F4}]" : "пусто") : $"[{left:F4}; {right:F4}{(i == 9 ? "]" : ")")}";
            Console.WriteLine($"{interval}: {counts[i]} {new string('*', counts[i])}");
        }
    }
}
