using System;
using System.IO;

// 4.5 Подсчёт количества строк в файле.
// Читаю файл построчно через StreamReader, чтобы не загружать его в память целиком.

class Program
{
    static int CountLines(string path)
    {
        int count = 0;
        using (StreamReader reader = new StreamReader(path))
        {
            while (reader.ReadLine() != null) count++;
        }
        return count;
    }

    static void Main()
    {
        Console.Write("Введите имя файла (Enter - text.txt): ");
        string path = (Console.ReadLine() ?? "").Trim();
        if (path == "") path = "text.txt";
        if (!File.Exists(path))
        {
            File.WriteAllLines(path, new[] { "первая", "вторая", "третья", "четвёртая", "пятая" });
            Console.WriteLine("Файл не найден, создан пример: " + path);
        }
        Console.WriteLine("Количество строк в файле: " + CountLines(path));
    }
}
