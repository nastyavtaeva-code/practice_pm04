using System;
using System.IO;

// 4.1 Создание пустого файла с определённым именем.
// AskFileName      - спрашивает имя файла в консоли;
// CreateEmptyFile  - первая версия: создаёт файл в папке проекта;
// CreateFile       - доработанная версия с параметром "папка".
//                    Если вместо папки передан "-", файл создаётся в папке проекта.

class Program
{
    static string AskFileName()
    {
        while (true)
        {
            Console.Write("Введите имя файла: ");
            string name = Console.ReadLine();
            if (name == null) { Console.WriteLine(); Console.WriteLine("Ввод закончился, программа завершена."); Environment.Exit(1); }
            name = name.Trim();
            if (name.Length > 0 && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
                return name;
            Console.WriteLine("Имя пустое или содержит недопустимые символы.");
        }
    }

    static string AskFolder()
    {
        Console.Write("Введите папку для файла (или - для папки проекта): ");
        return (Console.ReadLine() ?? "").Trim();
    }

    // первая версия: файл всегда в папке проекта
    static string CreateEmptyFile(string name)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), name);
        File.Create(path).Close();
        return path;
    }

    // доработанная версия
    static string CreateFile(string name, string folder)
    {
        if (folder == "-" || folder == "")
            return CreateEmptyFile(name);
        Directory.CreateDirectory(folder);       // если папки нет - создаём
        string path = Path.Combine(folder, name);
        File.Create(path).Close();
        return path;
    }

    static void Main()
    {
        string name = AskFileName();
        string folder = AskFolder();
        string path = CreateFile(name, folder);
        // путь показываю относительно папки проекта
        Console.WriteLine("Создан файл: " + Path.GetRelativePath(Directory.GetCurrentDirectory(), path));
        Console.WriteLine("Размер файла: " + new FileInfo(path).Length + " байт");
    }
}
