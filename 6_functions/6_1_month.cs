using System;

// 6.1 Функция, которая по номеру месяца возвращает его название.
// Пример: 3 -> Март

class Program
{
    static string GetMonthName(int number)
    {
        string[] months =
        {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };
        if (number < 1 || number > 12) return null;
        return months[number - 1];
    }

    static void Main()
    {
        Console.Write("Введите номер месяца (1-12): ");
        string s = Console.ReadLine();
        string name = int.TryParse(s, out int number) ? GetMonthName(number) : null;
        if (name != null)
            Console.WriteLine("Результат: " + name);
        else
            Console.WriteLine("Такого месяца нет, нужно число от 1 до 12.");
    }
}
