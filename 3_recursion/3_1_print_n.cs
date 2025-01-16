using System;

// 3.1 Печать первых n натуральных чисел с помощью рекурсии.
// Функция печатает текущее число и вызывает сама себя для следующего.
// Условие выхода: текущее число стало больше n.

class Program
{
    static void PrintFrom(int current, int n)
    {
        if (current > n) return;
        Console.Write(current + " ");
        PrintFrom(current + 1, n);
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
        PrintFrom(1, n);
        Console.WriteLine();
    }
}
