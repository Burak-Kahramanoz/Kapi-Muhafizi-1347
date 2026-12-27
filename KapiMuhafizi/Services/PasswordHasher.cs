using System;
using System.Globalization;
using System.Security.Cryptography;

namespace KapiMuhafizi.Services
{
    // Şifreleri PBKDF2-HMAC-SHA256 ve rastgele salt ile hash'ler
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int DefaultIterations = 100000;

        public static string CreateSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        // Özet "iterasyon:base64Hash" biçiminde saklanır
        public static string HashPassword(string password, string salt)
        {
            byte[] hash = ComputeHash(password, salt, DefaultIterations);
            return DefaultIterations.ToString(CultureInfo.InvariantCulture) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split(':');
            int iterations;
            if (parts.Length != 2 || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out iterations) || iterations <= 0)
            {
                return false;
            }

            byte[] expected;
            try
            {
                expected = Convert.FromBase64String(parts[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actual = ComputeHash(password, salt, iterations);
            return AreEqual(expected, actual);
        }

        private static byte[] ComputeHash(string password, string salt, int iterations)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        private static bool AreEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
