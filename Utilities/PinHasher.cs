using System;

namespace SuperMart_Pro.Utilities
{
    /// <summary>
    /// Hashes and verifies POS supervisor override PINs using salted PBKDF2-SHA256.
    /// </summary>
    public static class PinHasher
    {
        public static string HashPin(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin))
                throw new ArgumentException("PIN cannot be null or whitespace.", nameof(pin));

            return Pbkdf2SecretHelper.Hash(pin.Trim());
        }

        public static bool VerifyPin(string pin, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(pin))
                return false;

            return Pbkdf2SecretHelper.Verify(pin.Trim(), storedHash);
        }

        public static bool IsHashed(string? value) =>
            Pbkdf2SecretHelper.IsHashed(value);
    }
}
