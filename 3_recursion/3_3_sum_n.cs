using System;

// 3.3 Сумма первых n натуральных чисел с помощью рекурсии.
// sum(n) = n + sum(n-1), sum(0) = 0.
// Проверка: по формуле n*(n+1)/2 для n = 10 тоже получается 55.

class Program
{
    static long Sum(int n)
    {
        if (n == 0) return 0;
        return n + Sum(n - 1);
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
        int n = ReadInt("Сколько чисел нужно сложить: ", 1, 10000);
        Console.WriteLine("Сумма: " + Sum(n));
    }
}
