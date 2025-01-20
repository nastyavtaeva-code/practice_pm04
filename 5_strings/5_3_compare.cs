using System;

// 5.3 Функция сравнения двух строк.
// Сравниваю посимвольно по кодам символов. Если все общие символы равны,
// больше та строка, которая длиннее. Возвращает 1, -1 или 0.

class Program
{
    static int CompareStrings(string a, string b)
    {
        int n = a.Length < b.Length ? a.Length : b.Length;
        for (int i = 0; i < n; i++)
        {
            if (a[i] > b[i]) return 1;
            if (a[i] < b[i]) return -1;
        }
        if (a.Length > b.Length) return 1;
        if (a.Length < b.Length) return -1;
        return 0;
    }

    static void Main()
    {
        Console.Write("Первая строка: ");
        string a = Console.ReadLine() ?? "";
        Console.Write("Вторая строка: ");
        string b = Console.ReadLine() ?? "";

        int result = CompareStrings(a, b);
        if (result > 0) Console.WriteLine("Первая строка больше второй.");
        else if (result < 0) Console.WriteLine("Первая строка меньше второй.");
        else Console.WriteLine("Строки равны.");
    }
}
