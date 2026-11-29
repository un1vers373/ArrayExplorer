using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30, 40, 50, 60, 70 };

        while (true)
        {
            Console.Clear();

            Console.WriteLine("ArrayExplorer");
            Console.WriteLine("Массив: " + string.Join(", ", numbers));

            Console.WriteLine("\n1. Первый элемент");
            Console.WriteLine("2. Последний элемент");
            Console.WriteLine("3. Последние 3 элемента");
            Console.WriteLine("4. Выбрать диапазон");
            Console.WriteLine("5. Показать весь массив");
            Console.WriteLine("0. Выход");

            Console.Write("\nВыберите действие: ");
            string choice = Console.ReadLine();

            Console.Clear();

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Первый элемент: {numbers[0]}");
                    break;

                case "2":
                    Console.WriteLine($"Последний элемент: {numbers[^1]}");
                    break;

                case "3":
                    int[] lastNumbers = numbers[^3..];
                    Console.WriteLine(string.Join(", ", lastNumbers));
                    break;

                case "4":
                    Console.Write("Начальный индекс: ");
                    int start = int.Parse(Console.ReadLine());

                    Console.Write("Конечный индекс: ");
                    int end = int.Parse(Console.ReadLine());

                    int[] range = numbers[start..end];

                    Console.WriteLine("Результат: " + string.Join(", ", range));
                    break;

                case "5":
                    Console.WriteLine(string.Join(", ", numbers[..]));
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            Console.WriteLine("\nНажмите enter...");
            Console.ReadLine();
        }
    }
}