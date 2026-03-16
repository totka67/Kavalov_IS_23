using System;
using System.IO;

namespace Kalkulator
{
    public static class Logger
    {
        private static string logFilePath;

        static Logger()
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            logFilePath = $"log_{date}.txt";

            WriteLog($"=== Сеанс начат {DateTime.Now} ===");
        }

        public static void Log(string message)
        {
            string logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            WriteLog(logMessage);
        }

        private static void WriteLog(string message)
        {
            try
            {
                using (StreamWriter writer = File.AppendText(logFilePath))
                {
                    writer.WriteLine(message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи лога: {ex.Message}");
            }
        }
    }
}