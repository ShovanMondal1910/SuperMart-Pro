using Npgsql;
using SuperMart_Pro.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SuperMart_Pro.IDGenarator
{
    public static class AccountantIDGenarator
    {
        private const int MinSixDigitValue = 100000;
        private const int MaxSixDigitExclusive = 1000000;
        private const int MaxAttempts = 1000;

        private static readonly object _syncLock = new();
        private static readonly HashSet<string> _issuedSessionIDs = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Generates a unique AccountantID in the format ACC-XXXXXX (6-digit cryptographic random suffix).
        /// </summary>
        public static string GenerateAccountantID()
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                string candidateID = $"ACC-{RandomNumberGenerator.GetInt32(MinSixDigitValue, MaxSixDigitExclusive)}";

                bool reservedInSession;
                lock (_syncLock)
                {
                    reservedInSession = _issuedSessionIDs.Add(candidateID);
                }

                if (!reservedInSession)
                    continue;

                if (!IsIDInDatabase(candidateID))
                    return candidateID;
            }

            throw new InvalidOperationException("Unable to generate a unique AccountantID.");
        }

        /// <summary>
        /// Checks if the given AccountantID exists in the PostgreSQL "Accountants" table.
        /// </summary>
        public static bool IsIDInDatabase(string accountantID)
        {
            if (string.IsNullOrWhiteSpace(accountantID))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT EXISTS (SELECT 1 FROM ""Accountants"" WHERE LOWER(""AccountantID"") = LOWER(@id));";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", accountantID.Trim());
                object? result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
            catch
            {
                return false;
            }
        }
    }
}
