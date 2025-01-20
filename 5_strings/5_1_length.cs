using System;

// 5.1 Длина строки без готовых функций (без s.Length и методов библиотек).
// Просто перебираю символы строки и считаю их.

class Program
{
    static int MyLength(string s)
    {
        int count = 0;
        foreach (char c in s) count++;
        return count;
    }

    static void Main()
    {
        Console.Write("Введите строку: ");
        string s = Console.ReadLine() ?? "";
        Console.WriteLine("Длина строки: " + MyLength(s));
    }
}
