using System;

namespace SuperMart_Pro.Utilities
{
    /// <summary>
    /// Hashes and verifies user login passwords using salted PBKDF2-SHA256.
    /// </summary>
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));

            return Pbkdf2SecretHelper.Hash(password);
        }

        public static bool VerifyPassword(string password, string storedHash) =>
            Pbkdf2SecretHelper.Verify(password, storedHash);

        public static bool IsHashed(string? value) =>
            Pbkdf2SecretHelper.IsHashed(value);
    }
}
