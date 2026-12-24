using System.Globalization;

namespace RD_PowerMorph_Generator.Helpers {
    internal static class InvariantNumber {
        private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

        public static bool TryParse(string? text, out double value) {
            return double.TryParse(text, NumberStyles.Float, InvariantCulture, out value);
        }

        public static double Parse(string? text) {
            return double.Parse(text!, NumberStyles.Float, InvariantCulture);
        }

        public static string Format(double value) {
            return value.ToString(InvariantCulture);
        }

        public static string FormatAdjusted(double value) {
            return value.ToString("0.##", InvariantCulture);
        }
    }
}
