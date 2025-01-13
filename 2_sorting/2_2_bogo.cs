using System;
using System.Collections.Generic;
using System.Diagnostics;

// 2.2 Болотная (глупая) сортировка, bogosort.
// Алгоритм: проверяем, отсортирован ли массив; если нет - случайно
// перемешиваем его и проверяем снова. Повторяем, пока не повезёт.
// В среднем нужно около n! перемешиваний, поэтому для больших массивов
// она не подходит. Ниже она сравнивается с сортировкой Шелла и дана
// улучшенная версия (фиксируем элементы, которые уже встали на место).

class Program
{
    static Random rnd = new Random();

    static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
            if (a[i - 1] > a[i]) return false;
        return true;
    }

    // перемешивание Фишера-Йетса части массива от from до конца
    static void Shuffle(int[] a, int from)
    {
        for (int i = a.Length - 1; i > from; i--)
        {
            int j = rnd.Next(from, i + 1);
            int t = a[i]; a[i] = a[j]; a[j] = t;
        }
    }

    // возвращает количество перемешиваний
    static long BogoSort(int[] a)
    {
        long shuffles = 0;
        while (!IsSorted(a))
        {
            Shuffle(a, 0);
            shuffles++;
        }
        return shuffles;
    }

    // Улучшение: если минимальный элемент неотсортированной части уже
    // стоит в её начале, "замораживаем" его и дальше мешаем только хвост.
    static long BogoSortImproved(int[] a)
    {
        long shuffles = 0;
        int start = 0;
        while (start < a.Length - 1)
        {
            int min = a[start];
            for (int i = start + 1; i < a.Length; i++)
                if (a[i] < min) min = a[i];
            if (a[start] == min) { start++; continue; }
            Shuffle(a, start);
            shuffles++;
        }
        return shuffles;
    }

    // сортировка Шелла для сравнения, считает сравнения
    static long ShellSort(int[] a)
    {
        long cmp = 0;
        int n = a.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
            for (int i = gap; i < n; i++)
            {
                int temp = a[i]; int j = i;
                while (j >= gap)
                {
                    cmp++;
                    if (a[j - gap] <= temp) break;
                    a[j] = a[j - gap];
                    j -= gap;
                }
                a[j] = temp;
            }
        return cmp;
    }

    static int[] ReadArray(int maxCount)
    {
        while (true)
        {
            Console.WriteLine("Введите от 2 до " + maxCount + " целых чисел через пробел:");
            string line = Console.ReadLine();
            if (line == null) { Console.WriteLine("Ввод закончился, программа завершена."); Environment.Exit(1); }
            List<int> list = new List<int>();
            bool ok = true;
            foreach (string part in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out int x)) list.Add(x);
                else { ok = false; break; }
            }
            if (ok && list.Count >= 2 && list.Count <= maxCount) return list.ToArray();
            Console.WriteLine("Ошибка ввода, попробуйте ещё раз.");
        }
    }

    static void Main()
    {
        Console.WriteLine("=== Болотная сортировка ===");
        int[] demo = { 4, 1, 3, 2 };
        Console.WriteLine("Заданный массив: " + string.Join(" ", demo));
        long s = BogoSort(demo);
        Console.WriteLine("После сортировки: " + string.Join(" ", demo) + " (перемешиваний: " + s + ")");

        int[] user = ReadArray(9);

        // прогрев: первый вызов метода в .NET включает JIT-компиляцию,
        // поэтому каждую сортировку один раз запускаем вхолостую
        BogoSort(new[] { 2, 1 }); BogoSortImproved(new[] { 2, 1 }); ShellSort(new[] { 2, 1 });

        int[] a1 = (int[])user.Clone();
        var sw = Stopwatch.StartNew();
        long sh = BogoSort(a1);
        double tBogo = sw.Elapsed.TotalMilliseconds;
        Console.WriteLine("Болотная:            " + string.Join(" ", a1) +
                          $"  перемешиваний {sh}, время {tBogo:F3} мс");

        int[] a2 = (int[])user.Clone();
        sw = Stopwatch.StartNew();
        long sh2 = BogoSortImproved(a2);
        double tImp = sw.Elapsed.TotalMilliseconds;
        Console.WriteLine("Улучшенная болотная: " + string.Join(" ", a2) +
                          $"  перемешиваний {sh2}, время {tImp:F3} мс");

        int[] a3 = (int[])user.Clone();
        sw = Stopwatch.StartNew();
        long cmp = ShellSort(a3);
        double tShell = sw.Elapsed.TotalMilliseconds;
        Console.WriteLine("Шелла:               " + string.Join(" ", a3) +
                          $"  сравнений {cmp}, время {tShell:F3} мс");
    }
}
