using System;
using System.Collections.Generic;

namespace Kalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Текстовый калькулятор";

            try
            {
                MenuHandler.ShowMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                Logger.Log($"Критическая ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}