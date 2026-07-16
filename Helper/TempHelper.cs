namespace IoT_Engineering_Dashboard.Helpers
{
    public static class TempHelper
    {
        public static double? ParseTemp(string tempStr)
        {
            if (string.IsNullOrWhiteSpace(tempStr)) return null;

            if (double.TryParse(tempStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double temp))
                return temp;

            if (double.TryParse(tempStr, out temp))
                return temp;

            return null;
        }

        public static string GetTempStatusClass(string tempStr)
        {
            var temp = ParseTemp(tempStr);
            if (temp == null) return "unknown";

            if (temp >= 26 && temp <= 28) return "normal";
            if (temp > 28) return "warning";
            return "below";
        }

        public static string GetTempStatusText(string tempStr)
        {
            var temp = ParseTemp(tempStr);
            if (temp == null) return "Unknown";

            if (temp >= 26 && temp <= 28) return "Normal";
            if (temp > 28) return "Above Normal";
            return "Below Normal";
        }
    }
}