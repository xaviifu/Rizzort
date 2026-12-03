using System;
using System.Security.Cryptography;

namespace Rizzort.Helpers
{
    // Passwords are never stored as plain text: PBKDF2 hash + random salt.
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;

        public static string GenerateSalt()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize));
        }

        public static string Hash(string password, string salt)
        {
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt),
                Iterations, HashAlgorithmName.SHA256, KeySize);
            return Convert.ToBase64String(key);
        }

        public static bool Verify(string password, string expectedHash, string salt)
        {
            byte[] actual = Convert.FromBase64String(Hash(password, salt));
            byte[] expected = Convert.FromBase64String(expectedHash);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
