using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers
{
    public static class PasswordHasher
    {
        private const string FormatName = "PBKDF2-SHA256";
        private const int IterationCount = 30000; // ~30-50ms on .NET Framework (instant feel)
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            byte[] derivedKey;
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, IterationCount, HashAlgorithmName.SHA256))
            {
                derivedKey = pbkdf2.GetBytes(HashSize);
            }

            return string.Join("$", new[]
            {
                FormatName,
                IterationCount.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(derivedKey)
            });
        }

        public static bool VerifyPassword(string password, string storedValue)
        {
            if (password == null || storedValue == null)
                return false;

            if (!storedValue.StartsWith(FormatName + "$", StringComparison.Ordinal))
            {
                return FixedTimeEquals(
                    Encoding.UTF8.GetBytes(password),
                    Encoding.UTF8.GetBytes(storedValue));
            }

            string[] parts = storedValue.Split('$');
            if (parts.Length != 4 || parts[0] != FormatName)
                return false;

            int iterations;
            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations) ||
                iterations < 10000 || iterations > 2000000)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != SaltSize || expected.Length != HashSize)
                    return false;

                byte[] actual;
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    actual = pbkdf2.GetBytes(HashSize);
                }

                return FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool NeedsRehash(string storedValue)
        {
            if (storedValue == null ||
                !storedValue.StartsWith(FormatName + "$", StringComparison.Ordinal))
                return true;

            string[] parts = storedValue.Split('$');
            int iterations;
            return parts.Length != 4 ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations) ||
                iterations != IterationCount; 
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            int difference = left.Length ^ right.Length;
            int length = Math.Max(left.Length, right.Length);

            for (int i = 0; i < length; i++)
            {
                byte leftByte = i < left.Length ? left[i] : (byte)0;
                byte rightByte = i < right.Length ? right[i] : (byte)0;
                difference |= leftByte ^ rightByte;
            }

            return difference == 0;
        }
    }
}