using System;

// 5.4 Сколько раз одно и то же слово встречается в предложении.
// Пример из задания: "привет привет мой дорогой друг", "привет" -> 2

class Program
{
    // слово - это подряд идущие буквы и цифры; всё остальное (пробелы, знаки
    // препинания, кавычки «», тире, скобки, табуляция) считается разделителем
    static int CountWord(string sentence, string word)
    {
        int count = 0;
        string current = "";
        foreach (char c in sentence + " ")
        {
            if (char.IsLetterOrDigit(c)) { current += c; continue; }
            if (current.Length > 0 && string.Equals(current, word, StringComparison.OrdinalIgnoreCase)) count++;
            current = "";
        }
        return count;
    }

    static void Main()
    {
        Console.Write("Введите предложение: ");
        string sentence = Console.ReadLine() ?? "";
        Console.Write("Введите слово: ");
        string word = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine("Результат: " + CountWord(sentence, word));
    }
}
