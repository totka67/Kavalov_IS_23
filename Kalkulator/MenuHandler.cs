using System;
using System.Collections.Generic;

namespace Kalkulator
{
    public static class MenuHandler
    {
        private static int clickCount = 0;
        private static List<string> results = new List<string>();

        public static void ShowMenu()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("         ТЕКСТОВЫЙ КАЛЬКУЛЯТОР      ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Сцепить две строки");
                Console.WriteLine("2. Показать историю результатов");
                Console.WriteLine("3. Показать статистику");
                Console.WriteLine("4. Выйти");
                Console.WriteLine("====================================");
                Console.Write("Выберите действие (1-4): ");

                string choice = Console.ReadLine();
                Logger.Log($"Выбран пункт меню: {choice}");

                switch (choice)
                {
                    case "1":
                        ConcatStrings();
                        break;
                    case "2":
                        ShowHistory();
                        break;
                    case "3":
                        ShowStats();
                        break;
                    case "4":
                        exit = true;
                        Logger.Log("Выход из программы");
                        ResultSaver.SaveFinalResults();
                        Console.WriteLine("\nДо свидания!");
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор! Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ConcatStrings()
        {
            Console.Clear();
            Console.WriteLine("=== СЦЕПЛЕНИЕ СТРОК ===\n");

            Console.Write("Введите первую строку: ");
            string str1 = Console.ReadLine();
            Logger.Log($"Введена первая строка: {str1}");

            Console.Write("Введите вторую строку: ");
            string str2 = Console.ReadLine();
            Logger.Log($"Введена вторая строка: {str2}");

            string result = ConcatHelper.Concat(str1, str2);

            clickCount++;

            Console.WriteLine($"\nРезультат сцепления: {result}");

            results.Add(result);
            ResultSaver.SaveResult(result);

            Logger.Log($"Сцепление #{clickCount}: '{str1}' + '{str2}' = '{result}'");

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void ShowHistory()
        {
            Console.Clear();
            Console.WriteLine("=== ИСТОРИЯ РЕЗУЛЬТАТОВ ===\n");

            if (results.Count == 0)
            {
                Console.WriteLine("История пуста");
            }
            else
            {
                for (int i = 0; i < results.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {results[i]}");
                }
            }

            Logger.Log($"Просмотр истории ({results.Count} записей)");

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void ShowStats()
        {
            Console.Clear();
            Console.WriteLine("=== СТАТИСТИКА ===\n");
            Console.WriteLine($"Всего сцеплений: {clickCount}");
            Console.WriteLine($"Результатов в истории: {results.Count}");

            int totalLength = 0;
            foreach (string s in results)
            {
                totalLength += s.Length;
            }
            Console.WriteLine($"Общая длина всех строк: {totalLength} символов");

            Logger.Log($"Просмотр статистики");

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}