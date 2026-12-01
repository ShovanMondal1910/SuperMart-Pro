using Npgsql;
using SuperMart_Pro.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SuperMart_Pro.IDGenarator
{
    public static class RoleIDGenarator
    {
        private const int MinSixDigitValue = 100000;
        private const int MaxSixDigitExclusive = 1000000;
        private const int MaxAttempts = 1000;

        private static readonly object _syncLock = new();
        private static readonly HashSet<string> _issuedSessionIDs = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Generates a cryptographically unpredictable, unique 6-digit numeric RoleID (100000-999999).
        /// </summary>
        public static string GenerateRoleID() =>
            GenerateUniqueSixDigitID();

        /// <summary>
        /// Generates a cryptographically unpredictable, unique 6-digit numeric SubRoleID (100000-999999).
        /// </summary>
        public static string GenerateSubRoleID() =>
            GenerateUniqueSixDigitID();

        private static string GenerateUniqueSixDigitID()
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                string candidateID = RandomNumberGenerator.GetInt32(MinSixDigitValue, MaxSixDigitExclusive).ToString();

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

            throw new InvalidOperationException("Unable to generate a unique 6-digit Role/Sub-Role ID.");
        }

        /// <summary>
        /// Checks if the given RoleID exists in the PostgreSQL "UserRoles" table.
        /// </summary>
        public static bool IsRoleIDInDatabase(string roleID) =>
            ExistsByIdQuery(@"SELECT EXISTS (SELECT 1 FROM ""UserRoles"" WHERE LOWER(""RoleID"") = LOWER(@id));", roleID);

        /// <summary>
        /// Checks if the given SubRoleID exists in the PostgreSQL "SubRoles" table.
        /// </summary>
        public static bool IsSubRoleIDInDatabase(string subRoleID) =>
            ExistsByIdQuery(@"SELECT EXISTS (SELECT 1 FROM ""SubRoles"" WHERE LOWER(""SubRoleID"") = LOWER(@id));", subRoleID);

        /// <summary>
        /// Checks if the given ID already exists in either "UserRoles" or "SubRoles".
        /// </summary>
        public static bool IsIDInDatabase(string id) =>
            ExistsByIdQuery(
                @"SELECT (
                    EXISTS (SELECT 1 FROM ""UserRoles"" WHERE LOWER(""RoleID"") = LOWER(@id))
                    OR EXISTS (SELECT 1 FROM ""SubRoles"" WHERE LOWER(""SubRoleID"") = LOWER(@id))
                );",
                id);

        private static bool ExistsByIdQuery(string query, string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id.Trim());
                object? result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
            catch
            {
                // Return false on connection failure; session-level HashSet still prevents duplicates
                return false;
            }
        }
    }
}
