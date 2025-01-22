using System;

// 6.2 Соответствие между символом char и его кодом.
// В C# char хранится в кодировке UTF-16, поэтому код получается
// простым приведением к int. Для латиницы коды совпадают с ASCII: A -> 65.

class Program
{
    static int GetCode(char c)
    {
        return (int)c;
    }

    static char GetChar(int code)
    {
        return (char)code;
    }

    static void Main()
    {
        Console.Write("Введите символ: ");
        string s = Console.ReadLine() ?? "";
        if (s.Length != 1)
        {
            Console.WriteLine("Нужно ввести ровно один символ.");
            return;
        }
        int code = GetCode(s[0]);
        Console.WriteLine("Результат: " + code);
        Console.WriteLine("Обратная проверка: код " + code + " -> символ " + GetChar(code));
    }
}
