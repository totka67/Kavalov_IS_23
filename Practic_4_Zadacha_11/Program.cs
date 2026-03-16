using System;

namespace Program
{
    public class Program
    {
        static void Main()
        {
                Console.WriteLine(new string('-', 10));

                Console.Write("Введите a: ");
                if (!double.TryParse(Console.ReadLine(), out var a))
                {
                    Console.WriteLine("Ошибка: некорретный ввод");
                }
                Console.WriteLine(new string('-', 10));
                Console.Write("Введите b: ");
                if (!double.TryParse(Console.ReadLine(), out var b))
                {
                    Console.WriteLine("Ошибка: некорретный ввод");
                }
                Console.WriteLine(new string('-', 10));
                Console.Write("Введите шаг h: ");
                if (!double.TryParse(Console.ReadLine(), out var h))
                {
                    Console.WriteLine("Ошибка: некорретный ввод");
                }
                Console.WriteLine(new string('-', 10));
                Console.WriteLine(new string('-', 20));
                Console.WriteLine("|X\t\tF(x)|");
                Console.WriteLine(new string('-', 20));

                double Func = 0;
                for (double x = a; x<b; x += h)
                {
                    Func = 2 * Math.Cos(x) + 0.5 / x;
                    Console.WriteLine($"|{x}\t|\t{Func:F2}|");
                }
                Console.WriteLine(new string('-', 20));
        }
    }
}