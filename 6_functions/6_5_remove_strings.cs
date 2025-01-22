using System;
using System.Globalization;
using System.Collections.Generic;

// 6.5 Убрать все строковые значения из массива чисел и строк.
// Пример: [881, 'laugh', 16, 'b', 'k', 'programming'] -> [881, 16]

class Program
{
    static object[] RemoveStrings(object[] items)
    {
        List<object> result = new List<object>();
        foreach (object item in items)
            if (!(item is string)) result.Add(item);
        return result.ToArray();
    }

    static string Show(object[] items)
    {
        string text = "[";
        for (int i = 0; i < items.Length; i++)
        {
            text += items[i] is string ? "'" + items[i] + "'" : Convert.ToString(items[i], CultureInfo.InvariantCulture);
            if (i < items.Length - 1) text += ", ";
        }
        return text + "]";
    }

    // из введённой строки: целые числа становятся int или long (если не влезают в int),
    // дробные (3.14 или 3,14) - double, всё остальное остаётся строкой
    static object ParseItem(string part)
    {
        if (int.TryParse(part, out int i)) return i;
        if (long.TryParse(part, out long l)) return l;
        string p = part.Replace(',', '.');
        if (double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
            && !double.IsInfinity(d) && !double.IsNaN(d)) return d;
        return part;
    }

    static object[] Parse(string line)
    {
        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        object[] items = new object[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            items[i] = ParseItem(parts[i]);
        return items;
    }

    static void Main()
    {
        object[] demo = { 881, "laugh", 16, "b", "k", "programming" };
        Console.WriteLine("Входные данные:  " + Show(demo));
        Console.WriteLine("Выходные данные: " + Show(RemoveStrings(demo)));

        Console.Write("Введите свои элементы через пробел: ");
        object[] user = Parse(Console.ReadLine() ?? "");
        Console.WriteLine("Результат: " + Show(RemoveStrings(user)));
    }
}
