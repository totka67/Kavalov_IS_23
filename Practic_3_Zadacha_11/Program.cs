using System;

namespace Program
{
    public class Program
    {
        static void Main()
        {
            do 
            {
                Console.WriteLine(new string('-', 10));

                Console.Write("Введите n: ");
                if (!int.TryParse(Console.ReadLine(), out var n))
                {
                    Console.WriteLine("Ошибка: некорретный ввод");
                    continue;
                }
                Console.WriteLine(new string('-', 10));
                Console.Write("Введите eps: ");
                if (!int.TryParse(Console.ReadLine(), out var eps))
                {
                    Console.WriteLine("Ошибка: некорретный ввод");
                    continue;
                }
                Console.WriteLine(new string('-', 10));
                double sum = 0;
                double a;
                double result = 1;
                for (int i = 1; i < n; i++)
                {
                    result *= i;
                    a = Math.Pow(10, i) / result;
                    if (Math.Abs(a) >= eps)
                    {
                        sum += a;
                    }
                    else { }
                }
                Console.WriteLine($"Сумма тех членов ряда, модуль которых больше или равен заданному eps = {sum:F2}");
            } while (true);

            
        }
    }
}