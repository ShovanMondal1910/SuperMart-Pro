using Npgsql;
using SuperMart_Pro.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SuperMart_Pro.IDGenarator
{
    public static class InventoryStaffIDGenarator
    {
        private const int MinSixDigitValue = 100000;
        private const int MaxSixDigitExclusive = 1000000;
        private const int MaxAttempts = 1000;

        private static readonly object _syncLock = new();
        private static readonly HashSet<string> _issuedSessionIDs = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Generates a unique InventoryStaffID in the format INV-XXXXXX (6-digit cryptographic random suffix).
        /// </summary>
        public static string GenerateInventoryStaffID()
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                string candidateID = $"INV-{RandomNumberGenerator.GetInt32(MinSixDigitValue, MaxSixDigitExclusive)}";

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

            throw new InvalidOperationException("Unable to generate a unique InventoryStaffID.");
        }

        /// <summary>
        /// Checks if the given InventoryStaffID exists in the PostgreSQL "InventoryStaff" table.
        /// </summary>
        public static bool IsIDInDatabase(string inventoryStaffID)
        {
            if (string.IsNullOrWhiteSpace(inventoryStaffID))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT EXISTS (SELECT 1 FROM ""InventoryStaff"" WHERE LOWER(""InventoryStaffID"") = LOWER(@id));";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", inventoryStaffID.Trim());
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
