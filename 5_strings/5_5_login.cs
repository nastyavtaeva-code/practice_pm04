using System;
using System.IO;

// 5.5 Проверка логина и пароля.
// Данные хранятся в файле users.txt, одна пара на строку в формате
//     "логин" : "пароль"
// CreateUsersFile - создаёт файл, WriteUser - записывает пару,
// FillUsers - заполняет файл несколькими парами, AskLogin - спрашивает логин,
// FindPassword - ищет логин в файле, Register - регистрация нового пользователя.

class Program
{
    const string FileName = "users.txt";

    static void CreateUsersFile()
    {
        File.Create(FileName).Close();
    }

    static void WriteUser(string login, string password)
    {
        File.AppendAllText(FileName, "\"" + login + "\" : \"" + password + "\"" + Environment.NewLine);
    }

    static void FillUsers()
    {
        WriteUser("admin", "12345");
        WriteUser("anastasia", "qwerty2025");
        WriteUser("student", "pm04");
    }

    // читает строку; если ввод закончился (Ctrl+D), программа завершается
    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string s = Console.ReadLine();
        if (s == null) { Console.WriteLine(); Console.WriteLine("Ввод закончился, программа завершена."); Environment.Exit(1); }
        return s.Trim();
    }

    // логин и пароль не могут быть пустыми и не должны содержать кавычки и двоеточие,
    // иначе строку "логин" : "пароль" в файле нельзя будет однозначно разобрать
    static bool IsValid(string text)
    {
        return text.Length > 0 && text.IndexOf('"') < 0 && text.IndexOf(':') < 0;
    }

    static string AskLogin()
    {
        while (true)
        {
            string login = ReadText("Логин: ");
            if (IsValid(login)) return login;
            Console.WriteLine("Логин не может быть пустым и не должен содержать символы \" и :");
        }
    }

    // возвращает пароль или null, если логина нет
    static string FindPassword(string login)
    {
        foreach (string line in File.ReadAllLines(FileName))
        {
            string[] parts = line.Split(" : ");
            if (parts.Length != 2) continue;
            string l = parts[0].Trim().Trim('"');
            string p = parts[1].Trim().Trim('"');
            if (l == login) return p;
        }
        return null;
    }

    // login == null - логин спрашиваем заново (старый уже занят)
    static void Register(string login)
    {
        string answer = ReadText("Зарегистрироваться в системе? (д/н): ").ToLower();
        if (answer != "д") { Console.WriteLine("До свидания."); return; }
        while (login == null || !IsValid(login) || FindPassword(login) != null)
        {
            login = ReadText("Новый логин: ");
            if (!IsValid(login)) Console.WriteLine("Логин пустой или содержит символы \" и :");
            else if (FindPassword(login) != null) Console.WriteLine("Такой логин уже занят.");
        }
        string password = ReadText("Придумайте пароль для " + login + ": ");
        while (!IsValid(password))
        {
            Console.WriteLine("Пароль не может быть пустым и не должен содержать символы \" и :");
            password = ReadText("Придумайте пароль для " + login + ": ");
        }
        WriteUser(login, password);
        Console.WriteLine("Пользователь " + login + " зарегистрирован.");
    }

    static void Main()
    {
        if (!File.Exists(FileName))
        {
            CreateUsersFile();
            FillUsers();
        }

        string login = AskLogin();
        string realPassword = FindPassword(login);
        if (realPassword == null)
        {
            Console.WriteLine("Пользователь не найден.");
            Register(login);
            return;
        }

        string password = ReadText("Пароль: ");
        if (password == realPassword)
        {
            Console.WriteLine("Вход выполнен успешно. Добро пожаловать, " + login + "!");
        }
        else
        {
            Console.WriteLine("Неверный пароль, аутентификация не пройдена.");
            Register(null);
        }
    }
}
