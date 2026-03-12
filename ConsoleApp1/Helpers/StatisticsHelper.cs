using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Helpers
{
    public static class StatisticsHelper
    {
        public static int GetCharsCount(this string text, char countedChar) => text.Count(c => c == countedChar);
        public static bool StartsWithUppercase(this string text, char countedChar) => char.IsUpper(text[0]);

        public static double CalculateAverage(int[] values) => values.Average();
        public static int CalculateMax(int[] values) => values.Max();
        public static int CalculateMin(int[] values) => values.Min();
    }
}
