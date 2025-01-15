using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Карта времени работы сортировок (к заданию 2.5).
// Для каждого размера 5/10/50/100 генерирую одинаковые случайные массивы
// (одинаковый seed), каждую сортировку запускаю на своей копии и беру
// среднее время. Перед замерами делаю прогрев, чтобы JIT-компиляция
// не попала в первое измерение.
// Болотную сортировку для 50 и 100 элементов запустить невозможно:
// в среднем нужно 50! (~3*10^64) перемешиваний, поэтому для них
// выводится только оценка.
// Атрибут AggressiveOptimization: метод сразу компилируется в оптимизированный
// код, иначе .NET сначала запускает "быструю" неоптимизированную версию
// и часть замеров получается нечестной.

class Program
{
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void ShellSort(int[] a)
    {
        int n = a.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
            for (int i = gap; i < n; i++)
            {
                int temp = a[i]; int j = i;
                while (j >= gap && a[j - gap] > temp) { a[j] = a[j - gap]; j -= gap; }
                a[j] = temp;
            }
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void BubbleSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
                if (a[j] > a[j + 1]) { int t = a[j]; a[j] = a[j + 1]; a[j + 1] = t; swapped = true; }
            if (!swapped) break;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void SelectionSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++) if (a[j] < a[min]) min = j;
            if (min != i) { int t = a[min]; a[min] = a[i]; a[i] = t; }
        }
    }

    static void MergeSort(int[] a)
    {
        int[] tmp = new int[a.Length];
        MergeSort(a, tmp, 0, a.Length - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void MergeSort(int[] a, int[] tmp, int left, int right)
    {
        if (left >= right) return;
        int mid = left + (right - left) / 2;
        MergeSort(a, tmp, left, mid);
        MergeSort(a, tmp, mid + 1, right);
        int i = left, j = mid + 1, k = left;
        while (i <= mid && j <= right) tmp[k++] = (a[i] <= a[j]) ? a[i++] : a[j++];
        while (i <= mid) tmp[k++] = a[i++];
        while (j <= right) tmp[k++] = a[j++];
        for (k = left; k <= right; k++) a[k] = tmp[k];
    }

    static Random rnd = new Random(7);
    static bool IsSorted(int[] a) { for (int i = 1; i < a.Length; i++) if (a[i - 1] > a[i]) return false; return true; }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void BogoSort(int[] a)
    {
        while (!IsSorted(a))
            for (int i = a.Length - 1; i > 0; i--) { int j = rnd.Next(i + 1); int t = a[i]; a[i] = a[j]; a[j] = t; }
    }

    static int[] MakeArray(int n, int seed)
    {
        Random r = new Random(seed);
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = r.Next(0, 1000);
        return a;
    }

    // среднее время одной сортировки в миллисекундах.
    // Одна сортировка маленького массива идёт меньше микросекунды, это на грани
    // точности Stopwatch. Поэтому сначала готовлю все копии массивов, а время
    // засекаю сразу на всю пачку и делю на количество запусков.
    static double MeasureBatch(Action<int[]> sort, int n, int repeats)
    {
        int[][] arrays = new int[repeats][];
        for (int r = 0; r < repeats; r++) arrays[r] = MakeArray(n, r + 1);
        GC.Collect();                       // чтобы сборка мусора не попала в замер
        var sw = Stopwatch.StartNew();
        for (int r = 0; r < repeats; r++) sort(arrays[r]);
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds / repeats;
    }

    // 5 серий, берём медиану - случайные выбросы не влияют на результат
    static double Measure(Action<int[]> sort, int n, int repeats)
    {
        double[] t = new double[5];
        for (int i = 0; i < t.Length; i++) t[i] = MeasureBatch(sort, n, repeats);
        Array.Sort(t);
        return t[2];
    }

    static void Main()
    {
        Action<int[]> shell = ShellSort, bubble = BubbleSort, selection = SelectionSort, bogo = BogoSort;
        Action<int[]> merge = a => MergeSort(a);

        // прогрев
        foreach (var s in new[] { shell, bubble, merge, selection }) Measure(s, 100, 50);
        Measure(bogo, 5, 50);

        int[] sizes = { 5, 10, 50, 100 };
        int repeats = 2000;
        Console.WriteLine("Карта времени работы сортировок");
        Console.WriteLine("Время одной сортировки в микросекундах (1 мкс = 0,001 мс),");
        Console.WriteLine("медиана 5 серий по " + repeats + " запусков, для болотной n=10 - 5 запусков");
        Console.WriteLine();
        Console.WriteLine("   n |    Шелла |  Пузырёк | Слиянием |  Выбором |     Болотная");
        Console.WriteLine("-----+----------+----------+----------+----------+-------------");
        foreach (int n in sizes)
        {
            double tShell = Measure(shell, n, repeats) * 1000;
            double tBubble = Measure(bubble, n, repeats) * 1000;
            double tMerge = Measure(merge, n, repeats) * 1000;
            double tSel = Measure(selection, n, repeats) * 1000;
            string bogoText = "не дождаться";
            if (n == 5) bogoText = (Measure(bogo, n, repeats) * 1000).ToString("F3");
            else if (n == 10) bogoText = (MeasureBatch(bogo, n, 5) * 1000).ToString("F0");
            Console.WriteLine($"{n,4} | {tShell,8:F3} | {tBubble,8:F3} | {tMerge,8:F3} | {tSel,8:F3} | {bogoText,12}");
        }
    }
}
