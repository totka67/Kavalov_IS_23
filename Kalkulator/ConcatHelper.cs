using System;

namespace Kalkulator
{
    public static class ConcatHelper
    {
        public static string Concat(string str1, string str2)
        {
            try
            {
                return str1 + str2;
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
    }
}