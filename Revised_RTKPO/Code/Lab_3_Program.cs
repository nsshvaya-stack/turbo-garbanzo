using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

internal sealed class Subscriber
{
    public Subscriber() { }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public int Year { get; set; }
    public int Repairs { get; set; }
    public string RepairType { get; set; } = "";
    public string Master { get; set; } = "";
}
internal sealed class ReportTemplate
{
    public ReportTemplate() { }
    public string Title { get; set; } = "Отчёт по ремонтам";
    public int MinimumRepairs { get; set; }
}
internal static class Program
{
    private static readonly string DataPath = Path.Combine(AppContext.BaseDirectory, "subscribers.json");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt); string text = (Console.ReadLine() ?? "").Trim();
        if (text.Length == 0) throw new ArgumentException("Поле не должно быть пустым.");
        return text;
    }
    private static int ReadInt(string prompt, int min, int max)
    {
        if (!int.TryParse(ReadRequired(prompt), out int number) || number < min || number > max)
            throw new ArgumentException($"Необходимо целое число от {min} до {max}.");
        return number;
    }
    private static void Print(IEnumerable<Subscriber> items)
    {
        bool found = false;
        foreach (Subscriber s in items)
        {
            found = true;
            Console.WriteLine($"{s.Id} | {s.Name} | {s.Address} | {s.Phone} | {s.Year} | ремонтов: {s.Repairs} | {s.RepairType} | {s.Master}");
        }
        if (!found) Console.WriteLine("Записи не найдены.");
    }
    private static List<Subscriber> Load()
    {
        if (!File.Exists(DataPath))
        {
            var initial = new List<Subscriber>
            {
                new() { Id = "1", Name = "Иванов И.И.", Address = "Пинск, ул. Лесная, 1", Phone = "101", Year = 2020, Repairs = 1, RepairType = "замена", Master = "Петров П.П." },
                new() { Id = "2", Name = "Сидорова А.А.", Address = "Пинск, ул. Полевая, 2", Phone = "102", Year = 2021, Repairs = 0, RepairType = "нет", Master = "нет" },
                new() { Id = "3", Name = "Ковалев В.В.", Address = "Пинск, ул. Садовая, 3", Phone = "103", Year = 2019, Repairs = 2, RepairType = "линия", Master = "Иванов Н.Н." },
                new() { Id = "4", Name = "Романова О.О.", Address = "Пинск, ул. Мира, 4", Phone = "104", Year = 2022, Repairs = 1, RepairType = "линия", Master = "Петров П.П." },
                new() { Id = "5", Name = "Орлов М.М.", Address = "Пинск, ул. Парковая, 5", Phone = "105", Year = 2023, Repairs = 0, RepairType = "нет", Master = "нет" }
            };
            Save(initial);
            return initial;
        }
        return JsonSerializer.Deserialize<List<Subscriber>>(File.ReadAllText(DataPath))
               ?? throw new InvalidDataException("Файл базы пуст или повреждён.");
    }
    private static void Save(List<Subscriber> rows)
    {
        string temp = DataPath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(rows, JsonOptions), Encoding.UTF8);
        File.Move(temp, DataPath, true);
    }
    private static Subscriber InputRecord(string id) => new()
    {
        Id = id,
        Name = ReadRequired("ФИО: "), Address = ReadRequired("Адрес: "),
        Phone = ReadRequired("Телефон: "), Year = ReadInt("Год установки (1900–2100): ", 1900, 2100),
        Repairs = ReadInt("Количество ремонтов: ", 0, int.MaxValue),
        RepairType = ReadRequired("Вид ремонта (или нет): "), Master = ReadRequired("ФИО мастера (или нет): ")
    };
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        List<Subscriber> rows;
        try { rows = Load(); }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        { Console.WriteLine("Ошибка загрузки базы: " + ex.Message); return; }
        Console.WriteLine("Файл базы: " + DataPath);
        while (true)
        {
            Console.WriteLine("\n1 — список; 2 — добавить/изменить; 3 — удалить; 4 — поиск; 5 — период; 6 — третья форма; 0 — выход");
            Console.Write("Команда: "); string? command = Console.ReadLine();
            if (command == null || command == "0") break;
            try
            {
                switch (command)
                {
                    case "1": Print(rows); break;
                    case "2":
                        string id = ReadRequired("ID: "); Subscriber record = InputRecord(id);
                        var updated = new List<Subscriber>(rows);
                        int index = updated.FindIndex(s => s.Id == id);
                        if (index < 0) updated.Add(record); else updated[index] = record;
                        Save(updated); rows = updated; Console.WriteLine("Сохранено."); break;
                    case "3":
                        string deleteId = ReadRequired("ID: ");
                        var remaining = rows.Where(s => s.Id != deleteId).ToList();
                        if (remaining.Count == rows.Count) { Console.WriteLine("Запись не найдена."); break; }
                        Save(remaining); rows = remaining; Console.WriteLine("Удалено."); break;
                    case "4":
                        string name = ReadRequired("Фрагмент ФИО: ");
                        Print(rows.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase))); break;
                    case "5":
                        int from = ReadInt("Год от: ", 1900, 2100), to = ReadInt("Год до: ", 1900, 2100);
                        if (from > to) throw new ArgumentException("Начало периода позже конца.");
                        Print(rows.Where(s => s.Year >= from && s.Year <= to)); break;
                    case "6":
                        Console.Write("Путь к JSON-файлу формы (Enter — стандартная форма): ");
                        string? inputPath = Console.ReadLine();
                        string path = string.IsNullOrWhiteSpace(inputPath)
                            ? Path.Combine(AppContext.BaseDirectory, "report-template.json") : inputPath.Trim();
                        if (!File.Exists(path) && string.IsNullOrWhiteSpace(inputPath))
                            File.WriteAllText(path, JsonSerializer.Serialize(new ReportTemplate { Title = "Абоненты с выполненными ремонтами", MinimumRepairs = 1 }, JsonOptions), Encoding.UTF8);
                        ReportTemplate template = JsonSerializer.Deserialize<ReportTemplate>(File.ReadAllText(path))
                            ?? throw new InvalidDataException("Пустой шаблон.");
                        if (template.MinimumRepairs < 0 || string.IsNullOrWhiteSpace(template.Title))
                            throw new ArgumentException("Некорректный шаблон отчёта.");
                        Console.WriteLine(template.Title);
                        Print(rows.Where(s => s.Repairs >= template.MinimumRepairs)); break;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or JsonException or UnauthorizedAccessException)
            { Console.WriteLine("Ошибка: " + ex.Message); }
        }
    }
}
