using System;
using System.IO;

// 4.3 Чтение 1, 3 и 5 строк из файла.
// Если файла нет, программа сама создаёт пример из шести строк.

class Program
{
    static void CreateSample(string path)
    {
        File.WriteAllLines(path, new[]
        {
            "Понедельник - сортировки",
            "Вторник - рекурсия",
            "Среда - работа с файлами",
            "Четверг - строки",
            "Пятница - функции",
            "Суббота - отчёт"
        });
    }

    static void Main()
    {
        Console.Write("Введите имя файла (Enter - lines.txt): ");
        string path = (Console.ReadLine() ?? "").Trim();
        if (path == "") path = "lines.txt";
        if (!File.Exists(path))
        {
            CreateSample(path);
            Console.WriteLine("Файл не найден, создан пример: " + path);
        }

        string[] lines = File.ReadAllLines(path);
        int[] need = { 1, 3, 5 };
        foreach (int number in need)
        {
            if (number <= lines.Length)
                Console.WriteLine("Строка " + number + ": " + lines[number - 1]);
            else
                Console.WriteLine("Строки " + number + " в файле нет.");
        }
    }
}
