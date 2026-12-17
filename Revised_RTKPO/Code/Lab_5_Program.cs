using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

internal sealed class Node
{
    public string Name;
    public int Accessed;
    public Node? Left, Right;
    public Node(string name, int accessed) { Name = name; Accessed = accessed; }
}
internal static class Program
{
    private static Node Insert(Node? node, string name, int date)
    {
        if (node == null) return new Node(name, date);
        int cmp = string.CompareOrdinal(name, node.Name);
        if (cmp < 0) node.Left = Insert(node.Left, name, date);
        else if (cmp > 0) node.Right = Insert(node.Right, name, date);
        else throw new ArgumentException("Имя уже существует.");
        return node;
    }
    private static void Traverse(Node? node, List<(string Name, int Date)> result)
    {
        if (node == null) return;
        Traverse(node.Left, result); result.Add((node.Name, node.Accessed)); Traverse(node.Right, result);
    }
    private static Node? Delete(Node? node, string name)
    {
        if (node == null) return null;
        int cmp = string.CompareOrdinal(name, node.Name);
        if (cmp < 0) node.Left = Delete(node.Left, name);
        else if (cmp > 0) node.Right = Delete(node.Right, name);
        else
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;
            Node next = node.Right;
            while (next.Left != null) next = next.Left;
            node.Name = next.Name; node.Accessed = next.Accessed;
            node.Right = Delete(node.Right, next.Name);
        }
        return node;
    }
    private static int ParseDate(string text)
    {
        if (!DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
            throw new ArgumentException("Введите дату в формате ГГГГ-ММ-ДД.");
        return d.Year * 10000 + d.Month * 100 + d.Day;
    }
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Node? root = null;
        try
        {
            Console.WriteLine("Введите имя и дату через пробел. Пустая строка завершает ввод.");
            while (true)
            {
                Console.Write("Файл: "); string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) break;
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2) throw new ArgumentException("Нужны имя без пробелов и дата.");
                root = Insert(root, parts[0], ParseDate(parts[1]));
            }
            Console.Write("Граничная дата: "); int cutoff = ParseDate(Console.ReadLine() ?? "");
            var items = new List<(string Name, int Date)>(); Traverse(root, items);
            Console.WriteLine("Удалены из модели:");
            foreach (var item in items) if (item.Date < cutoff) { Console.WriteLine(item.Name); root = Delete(root, item.Name); }
            items.Clear(); Traverse(root, items);
            Console.WriteLine("Остались:");
            foreach (var item in items) Console.WriteLine($"{item.Name} {item.Date / 10000:D4}-{item.Date / 100 % 100:D2}-{item.Date % 100:D2}");
            Console.WriteLine("Реальные файлы не изменяются.");
        }
        catch (ArgumentException ex) { Console.WriteLine("Ошибка: " + ex.Message); }
    }
}
