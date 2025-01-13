using System;
using System.Collections.Generic;

// 2.3 Сортировка пузырьком.
// Идём по массиву и меняем местами соседей, если они стоят неправильно.
// После каждого прохода самый большой элемент "всплывает" в конец.
// Добавила флаг swapped: если за проход не было обменов, массив уже
// отсортирован и дальше можно не крутить циклы.

class Program
{
    static void BubbleSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (a[j] > a[j + 1])
                {
                    int t = a[j]; a[j] = a[j + 1]; a[j + 1] = t;
                    swapped = true;
                }
            }
            if (!swapped) break;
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
        Console.WriteLine("=== Сортировка пузырьком ===");
        int[] demo = { 64, 34, 25, 12, 22, 11, 90 };
        Print("Заданный массив: ", demo);
        BubbleSort(demo);
        Print("После сортировки: ", demo);

        int[] user = ReadArray();
        if (user.Length == 0)
        {
            Console.WriteLine("Массив пустой, сортировать нечего.");
            return;
        }
        BubbleSort(user);
        Print("Отсортировано: ", user);
    }
}
