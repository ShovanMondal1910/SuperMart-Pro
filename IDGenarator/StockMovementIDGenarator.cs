using Npgsql;
using SuperMart_Pro.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SuperMart_Pro.IDGenarator
{
    public static class StockMovementIDGenarator
    {
        private const int MinSixDigitValue = 100000;
        private const int MaxSixDigitExclusive = 1000000;
        private const int MaxAttempts = 1000;

        private static readonly object _syncLock = new();
        private static readonly HashSet<string> _issuedSessionIDs = new(StringComparer.OrdinalIgnoreCase);

        public static string GenerateMovementID()
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                string candidateID = $"MOV-{RandomNumberGenerator.GetInt32(MinSixDigitValue, MaxSixDigitExclusive)}";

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

            throw new InvalidOperationException("Unable to generate a unique MovementID.");
        }

        public static bool IsIDInDatabase(string movementID)
        {
            if (string.IsNullOrWhiteSpace(movementID))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT EXISTS (SELECT 1 FROM ""StockMovements"" WHERE LOWER(""MovementID"") = LOWER(@id));";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", movementID.Trim());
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
