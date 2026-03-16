using System;

namespace Program
{
    public class Program
    {
        static void Main()
        {
            int[] arr = new int[17] { 1, 2, 2, 4, 5, 5, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 };

            int sum = 0;

            for (int i = 0; i < arr.Length; i++) 
            { 
                if (arr[i] == i)
                {
                    sum += arr[i];
                }
            }
            Console.WriteLine(sum);
        }
    }
}