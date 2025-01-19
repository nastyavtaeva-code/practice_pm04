using System;
using System.IO;

// 4.2 Файл с текстом: создаём, выводим на экран, дописываем, очищаем.
// WriteToFile - запись информации в файл (append = true - дописать в конец);
// ClearFile   - удаление всей информации из файла;
// ShowFile    - вывод содержимого на экран.

class Program
{
    static void WriteToFile(string path, string text, bool append)
    {
        if (append) File.AppendAllText(path, text + Environment.NewLine);
        else File.WriteAllText(path, text + Environment.NewLine);
    }

    static void ClearFile(string path)
    {
        File.WriteAllText(path, string.Empty);
    }

    static void ShowFile(string path)
    {
        string text = File.ReadAllText(path);
        Console.WriteLine("--- содержимое " + Path.GetFileName(path) + " ---");
        Console.Write(text.Length == 0 ? "(файл пуст)" + Environment.NewLine : text);
        Console.WriteLine("---");
    }

    static void Main()
    {
        string path = "note.txt";
        WriteToFile(path, "Учебная практика ПМ.04, работа с файлами.", false);
        ShowFile(path);

        Console.Write("Введите строку, которую нужно дописать в файл: ");
        string line = Console.ReadLine() ?? "";
        WriteToFile(path, line, true);
        ShowFile(path);

        ClearFile(path);
        Console.WriteLine("Файл очищен.");
        ShowFile(path);
    }
}
