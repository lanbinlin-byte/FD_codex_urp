using System;
using System.Globalization;

namespace FlightDreamer.UI
{
    public static class CompactNumberFormatter
    {
        public static string Format(long value)
        {
            bool isNegative = value < 0;
            double number = Math.Abs((double)value);
            string suffix = string.Empty;

            if (number >= 1000000000)
            {
                number /= 1000000000;
                suffix = "B";
            }
            else if (number >= 1000000)
            {
                number /= 1000000;
                suffix = "M";
            }
            else if (number >= 1000)
            {
                number /= 1000;
                suffix = "K";
            }

            string format = suffix.Length == 0 || number >= 100 ? "0" : "0.#";
            string text = number.ToString(format, CultureInfo.InvariantCulture) + suffix;

            return isNegative ? "-" + text : text;
        }
    }
}
