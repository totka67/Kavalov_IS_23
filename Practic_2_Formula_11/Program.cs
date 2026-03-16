using System;

namespace Program
{
    public class Program
    {
        static void Main()
        {
            double x = 0;
            try
            {
                Console.WriteLine("Введите x");
                x = Convert.ToDouble(Console.ReadLine());
                if (x == 0) 
                {
                    Console.WriteLine("Ошибка: введен ноль");
                    return;
                }

                double formula = 0;

                if (x > 1.1)
                {
                    formula = -x + 9;
                }
                else if (x < -1.1)
                {
                    formula = Math.Sin(3 * x) / (Math.Pow(x, 4) + 1);
                }

                Console.WriteLine($"Результат работы функции = {formula:F2}");
            }
            catch(OverflowException)
            {
                Console.WriteLine("Ошибка: переполнение");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: некорректное значение");
            }
        }
    }
}