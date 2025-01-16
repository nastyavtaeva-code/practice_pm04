using System;

// 3.2 Печать чисел от n до 1 с помощью рекурсии.
// Печатаем n, потом вызываем функцию для n-1. Выход, когда n стало 0.

class Program
{
    static void PrintDown(int n)
    {
        if (n < 1) return;
        Console.Write(n + " ");
        PrintDown(n - 1);
    }

    // чтение целого числа с проверкой
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (s == null) { Console.WriteLine(); Console.WriteLine("Ввод закончился, программа завершена."); Environment.Exit(1); }
            if (int.TryParse(s, out int x) && x >= min && x <= max) return x;
            Console.WriteLine($"Нужно целое число от {min} до {max}.");
        }
    }

    static void Main()
    {
        int n = ReadInt("Сколько чисел нужно напечатать: ", 1, 10000);
        Console.Write("Результат: ");
        PrintDown(n);
        Console.WriteLine();
    }
}
