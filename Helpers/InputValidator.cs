using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Rizzort.Helpers
{
    // Input rules kept out of the button click handlers.
    public static class InputValidator
    {
        public static bool IsValidEmail(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Trim();
            MailAddress address;
            return MailAddress.TryCreate(text, out address) && address.Address == text &&
                   address.Host.Contains(".");
        }

        // Accepts +639XXXXXXXXX or 09XXXXXXXXX (spaces and dashes are ignored).
        public static bool IsValidMobile(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            string digits = text.Trim().Replace(" ", "").Replace("-", "");
            return Regex.IsMatch(digits, @"^(\+63|0)9[0-9]{9}$");
        }

        // 3 to 20 letters, numbers, dots, dashes or underscores.
        public static bool IsValidUsername(string text)
        {
            return text != null && Regex.IsMatch(text, @"^[A-Za-z0-9._-]{3,20}$");
        }

        public static bool IsValidPassword(string text)
        {
            return text != null && text.Length >= 6;
        }
    }
}
