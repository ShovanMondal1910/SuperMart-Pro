using Npgsql;
using SuperMart_Pro.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SuperMart_Pro.IDGenarator
{
    public static class AdminIDGenarator
    {
        private const int MinSixDigitValue = 100000;
        private const int MaxSixDigitExclusive = 1000000;
        private const int MaxAttempts = 1000;

        private static readonly object _syncLock = new();
        private static readonly HashSet<string> _issuedSessionIDs = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Generates a unique AdminID in the format ADM-XXXXXX (6-digit cryptographic random suffix).
        /// </summary>
        public static string GenerateAdminID()
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                string candidateID = $"ADM-{RandomNumberGenerator.GetInt32(MinSixDigitValue, MaxSixDigitExclusive)}";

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

            throw new InvalidOperationException("Unable to generate a unique AdminID.");
        }

        /// <summary>
        /// Checks if the given AdminID exists in the PostgreSQL "Admins" table.
        /// </summary>
        public static bool IsIDInDatabase(string adminID)
        {
            if (string.IsNullOrWhiteSpace(adminID))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT EXISTS (SELECT 1 FROM ""Admins"" WHERE LOWER(""AdminID"") = LOWER(@id));";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", adminID.Trim());
                object? result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
            catch
            {
                // Return false if offline or "Admins" table is not created yet; session HashSet prevents duplicates
                return false;
            }
        }
    }
}
