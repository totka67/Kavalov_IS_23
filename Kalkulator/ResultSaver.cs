using System;
using System.IO;
using System.Text;

namespace Kalkulator
{
    public static class ResultSaver
    {
        private static string tempFile = "temp_results.txt";
        private static int resultCount = 0;

        public static void SaveResult(string result)
        {
            try
            {
                resultCount++;
                string line = $"{resultCount}. [{DateTime.Now:HH:mm:ss}] {result}";

                File.AppendAllText(tempFile, line + Environment.NewLine, Encoding.UTF8);

                Console.WriteLine($"\nРезультат сохранен (№{resultCount})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения результата: {ex.Message}");
            }
        }

        public static void SaveFinalResults()
        {
            try
            {
                if (!File.Exists(tempFile))
                {
                    Console.WriteLine("\nНет результатов для сохранения");
                    return;
                }
                string resultsDir = "Results";
                if (!Directory.Exists(resultsDir))
                {
                    Directory.CreateDirectory(resultsDir);
                }
                string dateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string finalFileName = $"result_{dateTime}.txt";
                string finalPath = Path.Combine(resultsDir, finalFileName);

                File.Copy(tempFile, finalPath, true);

                File.Delete(tempFile);

                Console.WriteLine($"\nРезультаты сохранены в файл: {finalPath}");
                Logger.Log($"Результаты сохранены в {finalPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения финального файла: {ex.Message}");
            }
        }
    }
}