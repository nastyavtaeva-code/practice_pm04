using System;

// 6.4 Перевод числа в двоичный формат и подсчёт единиц.
// Перевожу сама делением на 2: остатки, записанные в обратном порядке,
// дают двоичную запись. Пример: 12 -> 1100 -> единиц 2.

class Program
{
    static string ToBinary(int n)
    {
        if (n == 0) return "0";
        string bin = "";
        while (n > 0)
        {
            bin = (n % 2) + bin;
            n /= 2;
        }
        return bin;
    }

    static int CountOnes(string bin)
    {
        int count = 0;
        foreach (char c in bin)
            if (c == '1') count++;
        return count;
    }

    static void Main()
    {
        Console.Write("Введите целое неотрицательное число: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
        {
            Console.WriteLine("Ошибка ввода.");
            return;
        }
        string bin = ToBinary(n);
        Console.WriteLine("Двоичная запись: " + bin);
        Console.WriteLine("Результат: " + CountOnes(bin));
    }
}
