using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Улучшенный калькулятор ---");

        // 1. Запрашиваем первое число
        Console.Write("Введите первое число: ");
        double num1 = double.Parse(Console.ReadLine());

        // 2. Запрашиваем второе число
        Console.Write("Введите второе число: ");
        double num2 = double.Parse(Console.ReadLine());

        // 3. Запрашиваем символ операции
        Console.Write("Введите символ операции (+, -, *, /): ");
        string op = Console.ReadLine();

        // 4. Выполняем операцию через switch
        switch (op)
        {
            case "+":
                Console.WriteLine($"Результат: {num1} + {num2} = {num1 + num2}");
                break;

            case "-":
                Console.WriteLine($"Результат: {num1} - {num2} = {num1 - num2}");
                break;

            case "*":
                Console.WriteLine($"Результат: {num1} * {num2} = {num1 * num2}");
                break;

            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка: деление на ноль!");
                }
                else
                {
                    Console.WriteLine($"Результат: {num1} / {num2} = {num1 / num2}");
                }
                break;

            default:
                Console.WriteLine("Ошибка: неверный символ операции!");
                break;
        }

        Console.ReadKey();
    }
}