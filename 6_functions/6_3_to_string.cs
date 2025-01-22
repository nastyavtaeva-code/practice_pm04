using System;
using System.Globalization;

// 6.3 Перевод массива из чисел и строк в строковый формат.
// Пример: ['hello', 1811, 'goodbye'] -> ['hello', '1811', 'goodbye']
// Массив object[] может хранить и числа, и строки. Функция ToStringArray
// превращает каждый элемент в строку через ToString().

class Program
{
    static string[] ToStringArray(object[] items)
    {
        string[] result = new string[items.Length];
        for (int i = 0; i < items.Length; i++)
            result[i] = Convert.ToString(items[i], CultureInfo.InvariantCulture);
        return result;
    }

    // печать в виде ['a', 'b'] - так видно, что все элементы стали строками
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
        object[] demo = { "hello", 1811, "goodbye" };
        Console.WriteLine("Входные данные: " + Show(demo));
        Console.WriteLine("Результат:      " + Show(ToStringArray(demo)));

        Console.Write("Введите свои элементы через пробел: ");
        object[] user = Parse(Console.ReadLine() ?? "");
        Console.WriteLine("Было:  " + Show(user));
        Console.WriteLine("Стало: " + Show(ToStringArray(user)));
    }
}
