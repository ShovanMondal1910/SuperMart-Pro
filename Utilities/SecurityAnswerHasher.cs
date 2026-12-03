using System;

namespace SuperMart_Pro.Utilities
{
    /// <summary>
    /// Normalizes (trim + lowercase), hashes, and verifies account recovery security answers using salted PBKDF2-SHA256.
    /// </summary>
    public static class SecurityAnswerHasher
    {
        private static string Normalize(string answer) =>
            answer.Trim().ToLowerInvariant();

        public static string HashAnswer(string answer)
        {
            if (string.IsNullOrWhiteSpace(answer))
                throw new ArgumentException("Security answer cannot be null or whitespace.", nameof(answer));

            return Pbkdf2SecretHelper.Hash(Normalize(answer));
        }

        public static bool VerifyAnswer(string answer, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(answer))
                return false;

            return Pbkdf2SecretHelper.Verify(Normalize(answer), storedHash);
        }

        public static bool IsHashed(string? value) =>
            Pbkdf2SecretHelper.IsHashed(value);
    }
}
