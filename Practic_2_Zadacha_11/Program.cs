using System;

namespace Program
{
    struct Kirpich
    {
        public double x, y, z;

        public Kirpich(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }
    public class Program
    {
        static void Main()
        {
            try
            {
                Console.WriteLine("Введите A и B прямоугольного отверствия");
                double A = Convert.ToDouble(Console.ReadLine());
                double B = Convert.ToDouble(Console.ReadLine());
                double hole_max, hole_min;
                if (A >= B)
                {
                    hole_max = A;
                    hole_min = B;
                }
                else
                {
                    hole_max = B;
                    hole_min = A;
                }


                Console.WriteLine("Введите xyz кирпича");
                Kirpich kirpich = new Kirpich();
                kirpich.x = Convert.ToDouble(Console.ReadLine());
                kirpich.y = Convert.ToDouble(Console.ReadLine());
                kirpich.z = Convert.ToDouble(Console.ReadLine());

                if (kirpich.x <= hole_min && kirpich.y <= hole_max)
                {
                    Console.WriteLine("Пройдёт");
                }
                else
                {
                    Console.WriteLine("Не пройдёт");
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("переполнение");
            }
            catch (FormatException)
            {
                Console.WriteLine("некорректное значение");
            }
        }
    }
}