using System;

// 3.4 Числа Фибоначчи для n членов ряда с помощью рекурсии.
// fib(0) = 0, fib(1) = 1, fib(k) = fib(k-1) + fib(k-2).
// Простая рекурсия считает одно и то же много раз, поэтому
// ограничила n сорока членами, иначе программа долго думает.

class Program
{
    static long Fib(int k)
    {
        if (k < 2) return k;
        return Fib(k - 1) + Fib(k - 2);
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
        int n = ReadInt("Входное количество членов для ряда Фибоначчи: ", 1, 40);
        Console.Write("Результат: ");
        for (int i = 0; i < n; i++) Console.Write(Fib(i) + " ");
        Console.WriteLine();
    }
}
