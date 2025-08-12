using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Helpers
{
    public class RandomGenerator
    {
        public static string GenerateRandomNumber(int digits)
        {
            if (digits <= 0) throw new ArgumentException("Digits must be positive.", nameof(digits));

            var rand = new Random();
            int minValue = (int)Math.Pow(10, digits - 1);
            int maxValue = (int)Math.Pow(10, digits) - 1;

            return rand.Next(minValue, maxValue + 1).ToString();
        }
    }
}
