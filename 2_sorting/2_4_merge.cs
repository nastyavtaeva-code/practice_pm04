using System;
using System.Collections.Generic;

// 2.4 Сортировка слиянием.
// Делим массив пополам, пока не останутся кусочки из одного элемента,
// а потом сливаем их обратно уже по порядку. Время O(n log n) всегда,
// но нужен дополнительный массив для слияния.

class Program
{
    // вспомогательный массив выделяется один раз на всю сортировку,
    // а не заново при каждом слиянии
    static void MergeSort(int[] a)
    {
        int[] tmp = new int[a.Length];
        MergeSort(a, tmp, 0, a.Length - 1);
    }

    static void MergeSort(int[] a, int[] tmp, int left, int right)
    {
        if (left >= right) return;
        int mid = left + (right - left) / 2;
        MergeSort(a, tmp, left, mid);
        MergeSort(a, tmp, mid + 1, right);
        Merge(a, tmp, left, mid, right);
    }

    static void Merge(int[] a, int[] tmp, int left, int mid, int right)
    {
        int i = left, j = mid + 1, k = left;
        while (i <= mid && j <= right)
            tmp[k++] = (a[i] <= a[j]) ? a[i++] : a[j++];
        while (i <= mid) tmp[k++] = a[i++];
        while (j <= right) tmp[k++] = a[j++];
        for (k = left; k <= right; k++) a[k] = tmp[k];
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
        Console.WriteLine("=== Сортировка слиянием ===");
        int[] demo = { 38, 27, 43, 3, 9, 82, 10 };
        Print("Заданный массив: ", demo);
        MergeSort(demo);
        Print("После сортировки: ", demo);

        int[] user = ReadArray();
        if (user.Length == 0)
        {
            Console.WriteLine("Массив пустой, сортировать нечего.");
            return;
        }
        MergeSort(user);
        Print("Отсортировано: ", user);
    }
}
