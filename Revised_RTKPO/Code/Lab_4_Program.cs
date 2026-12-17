using System;
using System.Globalization;
using System.Text;

internal static class Program
{
    private static double ReadNumber(string prompt)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine()?.Trim().Replace(',', '.');
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
            throw new ArgumentException("Требуется конечное вещественное число.");
        return value;
    }
    private static double Integrate(double lambda)
    {
        const int n = 4096;
        double h = 1.0 / n;
        double F(double x) => 1 / Math.Sqrt(x * x - lambda * lambda);
        double sum = F(1) + F(2);
        for (int i = 1; i < n; i++) sum += (i % 2 == 0 ? 2 : 4) * F(1 + i * h);
        return sum * h / 3;
    }
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            double a = ReadNumber("λ1: "), b = ReadNumber("λ2: "), step = ReadNumber("Шаг: ");
            if (a <= -1 || b >= 1 || a > b || step <= 0) throw new ArgumentException("Нужны −1 < λ1 ≤ λ2 < 1 и шаг > 0.");
            double raw = (b - a) / step;
            if (!double.IsFinite(raw) || raw >= 1000) throw new ArgumentException("Допускается не более 1000 точек.");
            int count = (int)Math.Floor(raw + 1e-10) + 1;
            if (count > 1000) throw new ArgumentException("Допускается не более 1000 точек.");
            var results = new System.Collections.Generic.List<(double X, double Y)>();
            for (int i = 0; i < count; i++)
            {
                double x = a + i * step;
                if (x <= b + 1e-12 && Math.Abs(x) < 1) results.Add((x, Integrate(x)));
            }
            double min = double.MaxValue, max = double.MinValue;
            foreach (var item in results) { min = Math.Min(min, item.Y); max = Math.Max(max, item.Y); }
            foreach (var item in results)
            {
                int position = max == min ? 0 : (int)Math.Round(40 * (item.Y - min) / (max - min));
                Console.WriteLine($"{item.X,10:F5} | {item.Y,12:F8} | {new string(' ', position)}*");
            }
            Console.WriteLine("Горизонтальная позиция точки показывает значение интеграла.");
        }
        catch (ArgumentException ex) { Console.WriteLine("Ошибка: " + ex.Message); }
    }
}
