using System;
using System.Security.Cryptography;
using System.Text;

namespace SuperMart_Pro.Utilities
{
    /// <summary>
    /// Shared PBKDF2-SHA256 hashing and constant-time verification helper for sensitive credentials.
    /// </summary>
    internal static class Pbkdf2SecretHelper
    {
        private const string FormatPrefix = "pbkdf2-sha256";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string Hash(string secret)
        {
            if (string.IsNullOrEmpty(secret))
                return string.Empty;

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(secret),
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"{FormatPrefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string secret, string storedHash)
        {
            if (string.IsNullOrEmpty(secret) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4 || !string.Equals(parts[0], FormatPrefix, StringComparison.Ordinal))
                return false;

            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
                return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (salt.Length == 0 || expectedHash.Length == 0)
                return false;

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(secret),
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        public static bool IsHashed(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string[] parts = value.Split('$');
            return parts.Length == 4 &&
                   string.Equals(parts[0], FormatPrefix, StringComparison.Ordinal) &&
                   int.TryParse(parts[1], out int iterations) &&
                   iterations > 0;
        }
    }
}
