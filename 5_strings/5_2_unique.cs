using System;

// 5.2 Уникальные буквы, цифры и символы строки.
// Пробел не считается. Выводим каждый символ один раз (в порядке появления),
// затем "сколько уникальных / сколько всего символов без пробелов".
// Пример: Hello 117!  ->  H e l o 1 7 !   7 / 9

class Program
{
    static bool Contains(char[] arr, int count, char c)
    {
        for (int i = 0; i < count; i++)
            if (arr[i] == c) return true;
        return false;
    }

    static void Main()
    {
        Console.Write("Введите строку: ");
        string s = Console.ReadLine() ?? "";

        char[] unique = new char[s.Length];
        int uniqueCount = 0, total = 0;
        foreach (char c in s)
        {
            if (c == ' ') continue;
            total++;
            if (!Contains(unique, uniqueCount, c))
                unique[uniqueCount++] = c;
        }

        for (int i = 0; i < uniqueCount; i++)
            Console.Write(unique[i] + (i < uniqueCount - 1 ? " " : ""));
        Console.WriteLine();
        Console.WriteLine(uniqueCount + " / " + total);
    }
}
