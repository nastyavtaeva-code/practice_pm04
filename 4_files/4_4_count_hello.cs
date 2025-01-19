using System;
using System.IO;

// 4.4 Подсчёт количества упоминаний слова "Привет" в файле.
// Текст делю на слова по любым символам, кроме букв и цифр; регистр не важен,
// поэтому "привет" и "ПРИВЕТ" тоже считаются, а "приветствие" - нет.

class Program
{
    // слово - это подряд идущие буквы и цифры; всё остальное (пробелы, знаки
    // препинания, кавычки «», тире, скобки, табуляция) считается разделителем
    static int CountWord(string text, string word)
    {
        int count = 0;
        string current = "";
        foreach (char c in text + " ")
        {
            if (char.IsLetterOrDigit(c)) { current += c; continue; }
            if (current.Length > 0 && string.Equals(current, word, StringComparison.OrdinalIgnoreCase)) count++;
            current = "";
        }
        return count;
    }

    static void Main()
    {
        Console.Write("Введите имя файла (Enter - hello.txt): ");
        string path = (Console.ReadLine() ?? "").Trim();
        if (path == "") path = "hello.txt";
        if (!File.Exists(path))
        {
            File.WriteAllText(path, "Привет! Как дела?\nПривет, Маша.\nА это приветствие не считается.\nпривет всем");
            Console.WriteLine("Файл не найден, создан пример: " + path);
        }
        string text = File.ReadAllText(path);
        Console.WriteLine("Слово \"Привет\" встречается " + CountWord(text, "Привет") + " раз(а)");
    }
}
