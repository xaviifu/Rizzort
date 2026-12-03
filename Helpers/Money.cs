using System.Globalization;

namespace Rizzort.Helpers
{
    public static class Money
    {
        public static string Peso(decimal amount)
        {
            return "₱" + amount.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}
