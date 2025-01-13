using System;
using System.Collections.Generic;

// 2.1 Сортировка Шелла.
// Это улучшенная сортировка вставками: сначала сравниваем элементы,
// которые стоят далеко друг от друга (на расстоянии gap), потом шаг
// уменьшаем, пока он не станет равен 1. Шаги беру по Шеллу: n/2, n/4 ... 1.

class Program
{
    static void ShellSort(int[] a)
    {
        int n = a.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            // обычная вставка, только "соседи" находятся через gap
            for (int i = gap; i < n; i++)
            {
                int temp = a[i];
                int j = i;
                while (j >= gap && a[j - gap] > temp)
                {
                    a[j] = a[j - gap];
                    j -= gap;
                }
                a[j] = temp;
            }
        }
    }

    // ввод массива с клавиатуры, неправильные числа пропускаются
    static int[] ReadArray()
    {
        Console.WriteLine("Введите целые числа через пробел:");
        string line = Console.ReadLine() ?? "";
        List<int> list = new List<int>();
        foreach (string part in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(part, out int x)) list.Add(x);
            else Console.WriteLine("Пропущено (не число): " + part);
        }
        return list.ToArray();
    }

    static void Print(string title, int[] a)
    {
        Console.WriteLine(title + string.Join(" ", a));
    }

    static void Main()
    {
        Console.WriteLine("=== Сортировка Шелла ===");
        int[] demo = { 5, 2, 9, 1, 5, 6 };
        Print("Заданный массив: ", demo);
        ShellSort(demo);
        Print("После сортировки: ", demo);

        int[] user = ReadArray();
        if (user.Length == 0)
        {
            Console.WriteLine("Массив пустой, сортировать нечего.");
            return;
        }
        ShellSort(user);
        Print("Отсортировано: ", user);
    }
}
