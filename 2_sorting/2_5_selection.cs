using System;
using System.Collections.Generic;

// 2.5 Сортировка выбором.
// Сделана на основе пузырька из 2.3: там на каждом проходе соседние
// элементы меняются много раз, а здесь за проход мы только запоминаем
// индекс минимального элемента и делаем один обмен в конце прохода.
// Поэтому обменов не больше n-1, хотя сравнений столько же, сколько у пузырька.

class Program
{
    static void SelectionSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++)
                if (a[j] < a[min]) min = j;
            if (min != i)
            {
                int t = a[min]; a[min] = a[i]; a[i] = t;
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
        Console.WriteLine("=== Сортировка выбором ===");
        int[] demo = { 29, 10, 14, 37, 13 };
        Print("Заданный массив: ", demo);
        SelectionSort(demo);
        Print("После сортировки: ", demo);

        int[] user = ReadArray();
        if (user.Length == 0)
        {
            Console.WriteLine("Массив пустой, сортировать нечего.");
            return;
        }
        SelectionSort(user);
        Print("Отсортировано: ", user);
    }
}
