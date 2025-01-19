using System;

// 3.5 Возведение числа в степень с помощью рекурсии.
// power(b, e) = b * power(b, e-1), power(b, 0) = 1.

class Program
{
    static long Power(int b, int e)
    {
        if (e == 0) return 1;
        return checked(b * Power(b, e - 1));   // checked - чтобы заметить переполнение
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
        int b = ReadInt("Введите базовое значение: ", -1000, 1000);
        int e = ReadInt("Введите экспоненту: ", 0, 30);
        try
        {
            Console.WriteLine($"Значение {b} в степени {e} равно : {Power(b, e)}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Результат слишком большой для типа long.");
        }
    }
}
