using System;
using System.Globalization;
using System.Security.Cryptography;

namespace KapiMuhafizi.Services
{
    /// <summary>
    /// Şifreleri PBKDF2-HMAC-SHA256 ile özetler (hash). Şifre asla düz metin saklanmaz.
    /// Saklanan özet biçimi: "yinelemeSayısı:base64Özet" (örn. "100000:Xy...=").
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;        // 128 bit rastgele salt
        private const int HashSize = 32;        // 256 bit özet
        private const int DefaultIterations = 100000;

        /// <summary>Kullanıcıya özel rastgele salt üretir (base64).</summary>
        public static string CreateSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        /// <summary>Şifreyi verilen salt ile özetler. Yineleme sayısı özetin başına eklenir.</summary>
        public static string HashPassword(string password, string salt)
        {
            byte[] hash = ComputeHash(password, salt, DefaultIterations);
            return DefaultIterations.ToString(CultureInfo.InvariantCulture) + ":" + Convert.ToBase64String(hash);
        }

        /// <summary>Girilen şifrenin saklanan özetle eşleşip eşleşmediğini kontrol eder.</summary>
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

        // Sabit zamanlı karşılaştırma: zamanlama saldırılarına karşı tüm baytlar karşılaştırılır.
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
