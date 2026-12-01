using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using System;

namespace SuperMart_Pro.Controllers
{
    public static class BranchController
    {
        public static void EnsureTableCreated()
        {
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = @"
                    CREATE TABLE IF NOT EXISTS ""Branches"" (
                        ""BranchID""              VARCHAR(50) PRIMARY KEY,
                        ""BranchCode""            VARCHAR(30),
                        ""BranchName""            VARCHAR(100) NOT NULL,
                        ""BranchType""            VARCHAR(50),
                        ""BranchAddress""         VARCHAR(255) UNIQUE,
                        ""City""                  VARCHAR(100),
                        ""Region""                VARCHAR(100),
                        ""Country""               VARCHAR(100),
                        ""BranchZip""             VARCHAR(20),
                        ""BranchPhone""           VARCHAR(20) UNIQUE,
                        ""BranchEmail""           VARCHAR(100) UNIQUE,
                        ""IsActive""              BOOLEAN NOT NULL DEFAULT TRUE,
                        ""ManagerID""             VARCHAR(50) UNIQUE,
                        ""ParentBranchID""        VARCHAR(50),
                        ""TaxRegistrationNumber"" VARCHAR(50),
                        ""DefaultVatPercent""     NUMERIC(5,2) NOT NULL DEFAULT 0.00,
                        ""CurrencyCode""          VARCHAR(10),
                        ""ReceiptHeader""         TEXT,
                        ""ReceiptFooter""         TEXT,
                        ""OpeningDate""           DATE,
                        ""ClosingDate""           DATE,
                        ""OpeningTime""           TIME,
                        ""ClosingTime""           TIME,
                        ""TerminalCount""         INTEGER NOT NULL DEFAULT 0,
                        ""Notes""                 TEXT,
                        ""CreatedBy""             VARCHAR(50),
                        ""CreatedAt""             TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""             VARCHAR(50),
                        ""UpdatedAt""             TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""BranchCode""            VARCHAR(30);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""City""                  VARCHAR(100);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""Region""                VARCHAR(100);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""Country""               VARCHAR(100);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""ParentBranchID""        VARCHAR(50);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""TaxRegistrationNumber"" VARCHAR(50);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""DefaultVatPercent""     NUMERIC(5,2) NOT NULL DEFAULT 0.00;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""CurrencyCode""          VARCHAR(10);
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""ReceiptHeader""         TEXT;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""ReceiptFooter""         TEXT;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""OpeningDate""           DATE;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""ClosingDate""           DATE;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""OpeningTime""           TIME;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""ClosingTime""           TIME;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""TerminalCount""         INTEGER NOT NULL DEFAULT 0;
                    ALTER TABLE ""Branches"" ADD COLUMN IF NOT EXISTS ""Notes""                 TEXT;";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
            catch
            {
            }
        }

        private static object DbNullIfWhiteSpace(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        /// <summary>
        /// Inserts a new Branch record into the PostgreSQL database.
        /// </summary>
        /// <param name="branch">The Branch model instance to add.</param>
        /// <param name="errorMessage">Out parameter returning error message if operation fails.</param>
        /// <returns>True if insertion succeeded; otherwise false.</returns>
        public static bool AddBranch(Branch branch, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTableCreated();

            if (string.IsNullOrWhiteSpace(branch.BranchID))
            {
                errorMessage = "Branch ID is required.";
                return false;
            }

            if (IsBranchIDExists(branch.BranchID))
            {
                errorMessage = "Branch ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(branch.BranchCode) && IsBranchCodeExists(branch.BranchCode))
            {
                errorMessage = "Branch Code already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(branch.BranchAddress) && IsAddressExists(branch.BranchAddress))
            {
                errorMessage = "Branch Address already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(branch.BranchPhone) && IsPhoneExists(branch.BranchPhone))
            {
                errorMessage = "Branch Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(branch.BranchEmail) && IsEmailExists(branch.BranchEmail))
            {
                errorMessage = "Branch Email address already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(branch.ManagerID) && IsManagerIDExists(branch.ManagerID))
            {
                errorMessage = "Manager ID is already assigned to another branch.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = @"
                    INSERT INTO ""Branches""
                    (""BranchID"", ""BranchCode"", ""BranchName"", ""BranchType"",
                     ""BranchAddress"", ""City"", ""Region"", ""Country"", ""BranchZip"",
                     ""BranchPhone"", ""BranchEmail"",
                     ""IsActive"", ""ManagerID"", ""ParentBranchID"",
                     ""TaxRegistrationNumber"", ""DefaultVatPercent"", ""CurrencyCode"", ""ReceiptHeader"", ""ReceiptFooter"",
                     ""OpeningDate"", ""ClosingDate"", ""OpeningTime"", ""ClosingTime"", ""TerminalCount"", ""Notes"",
                     ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt"")
                    VALUES
                    (@BranchID, @BranchCode, @BranchName, @BranchType,
                     @BranchAddress, @City, @Region, @Country, @BranchZip,
                     @BranchPhone, @BranchEmail,
                     @IsActive, @ManagerID, @ParentBranchID,
                     @TaxRegistrationNumber, @DefaultVatPercent, @CurrencyCode, @ReceiptHeader, @ReceiptFooter,
                     @OpeningDate, @ClosingDate, @OpeningTime, @ClosingTime, @TerminalCount, @Notes,
                     @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BranchID", branch.BranchID.Trim());
                cmd.Parameters.AddWithValue("@BranchCode", DbNullIfWhiteSpace(branch.BranchCode));
                cmd.Parameters.AddWithValue("@BranchName", branch.BranchName.Trim());
                cmd.Parameters.AddWithValue("@BranchType", DbNullIfWhiteSpace(branch.BranchType));
                cmd.Parameters.AddWithValue("@BranchAddress", DbNullIfWhiteSpace(branch.BranchAddress));
                cmd.Parameters.AddWithValue("@City", DbNullIfWhiteSpace(branch.City));
                cmd.Parameters.AddWithValue("@Region", DbNullIfWhiteSpace(branch.Region));
                cmd.Parameters.AddWithValue("@Country", DbNullIfWhiteSpace(branch.Country));
                cmd.Parameters.AddWithValue("@BranchZip", DbNullIfWhiteSpace(branch.BranchZip));
                cmd.Parameters.AddWithValue("@BranchPhone", DbNullIfWhiteSpace(branch.BranchPhone));
                cmd.Parameters.AddWithValue("@BranchEmail", DbNullIfWhiteSpace(branch.BranchEmail));
                cmd.Parameters.AddWithValue("@IsActive", branch.IsActive);
                cmd.Parameters.AddWithValue("@ManagerID", DbNullIfWhiteSpace(branch.ManagerID));
                cmd.Parameters.AddWithValue("@ParentBranchID", DbNullIfWhiteSpace(branch.ParentBranchID));
                cmd.Parameters.AddWithValue("@TaxRegistrationNumber", DbNullIfWhiteSpace(branch.TaxRegistrationNumber));
                cmd.Parameters.AddWithValue("@DefaultVatPercent", branch.DefaultVatPercent);
                cmd.Parameters.AddWithValue("@CurrencyCode", string.IsNullOrWhiteSpace(branch.CurrencyCode) ? DBNull.Value : branch.CurrencyCode.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@ReceiptHeader", DbNullIfWhiteSpace(branch.ReceiptHeader));
                cmd.Parameters.AddWithValue("@ReceiptFooter", DbNullIfWhiteSpace(branch.ReceiptFooter));
                cmd.Parameters.AddWithValue("@OpeningDate", branch.OpeningDate.HasValue ? branch.OpeningDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@ClosingDate", branch.ClosingDate.HasValue ? branch.ClosingDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@OpeningTime", branch.OpeningTime.HasValue ? branch.OpeningTime.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ClosingTime", branch.ClosingTime.HasValue ? branch.ClosingTime.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TerminalCount", branch.TerminalCount);
                cmd.Parameters.AddWithValue("@Notes", DbNullIfWhiteSpace(branch.Notes));
                cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(branch.CreatedBy) ? "System" : branch.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedAt", branch.CreatedAt == default ? DateTime.Now : branch.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(branch.UpdatedBy) ? "System" : branch.UpdatedBy);
                cmd.Parameters.AddWithValue("@UpdatedAt", branch.UpdatedAt == default ? DateTime.Now : branch.UpdatedAt);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23505")
            {
                if (pex.ConstraintName != null && (pex.ConstraintName.Contains("PK_Branches", StringComparison.OrdinalIgnoreCase) || pex.ConstraintName.Contains("BranchID", StringComparison.OrdinalIgnoreCase)))
                {
                    errorMessage = "Branch ID already exists.";
                }
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("BranchCode", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Branch Code already exists.";
                }
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("BranchAddress", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Branch Address already exists.";
                }
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("BranchPhone", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Branch Phone number already exists.";
                }
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("BranchEmail", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Branch Email address already exists.";
                }
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("ManagerID", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Manager ID is already assigned to another branch.";
                }
                else
                {
                    errorMessage = "A record with this unique identifier already exists.";
                }
                return false;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503" || pex.SqlState == "23514")
            {
                errorMessage = pex.MessageText;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static bool IsColumnValueExists(string columnName, string? value, string? excludeBranchID = null)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = string.IsNullOrWhiteSpace(excludeBranchID)
                    ? $@"SELECT COUNT(*) FROM ""Branches"" WHERE LOWER(""{columnName}"") = LOWER(@val);"
                    : $@"SELECT COUNT(*) FROM ""Branches"" WHERE LOWER(""{columnName}"") = LOWER(@val) AND ""BranchID"" <> @excludeID;";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@val", value.Trim());
                if (!string.IsNullOrWhiteSpace(excludeBranchID))
                    cmd.Parameters.AddWithValue("@excludeID", excludeBranchID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a branch code already exists in the database.
        /// </summary>
        public static bool IsBranchCodeExists(string branchCode, string? excludeBranchID = null) =>
            IsColumnValueExists("BranchCode", branchCode, excludeBranchID);

        /// <summary>
        /// Checks if a branch ID already exists in the database.
        /// </summary>
        public static bool IsBranchIDExists(string branchID)
        {
            if (string.IsNullOrWhiteSpace(branchID)) return false;
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = @"SELECT COUNT(*) FROM ""Branches"" WHERE ""BranchID"" = @branchID;";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@branchID", branchID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a branch address already exists in the database.
        /// </summary>
        public static bool IsAddressExists(string address, string? excludeBranchID = null) =>
            IsColumnValueExists("BranchAddress", address, excludeBranchID);

        /// <summary>
        /// Checks if a branch phone number already exists in the database.
        /// </summary>
        public static bool IsPhoneExists(string phone, string? excludeBranchID = null) =>
            IsColumnValueExists("BranchPhone", phone, excludeBranchID);

        /// <summary>
        /// Checks if a branch email address already exists in the database.
        /// </summary>
        public static bool IsEmailExists(string email, string? excludeBranchID = null) =>
            IsColumnValueExists("BranchEmail", email, excludeBranchID);

        /// <summary>
        /// Checks if a manager ID is already assigned to a branch in the database.
        /// </summary>
        public static bool IsManagerIDExists(string managerID, string? excludeBranchID = null) =>
            IsColumnValueExists("ManagerID", managerID, excludeBranchID);

        private const string SelectAllBranchColumns = @"
            ""BranchID"", ""BranchCode"", ""BranchName"", ""BranchType"",
            ""BranchAddress"", ""City"", ""Region"", ""Country"", ""BranchZip"",
            ""BranchPhone"", ""BranchEmail"",
            ""IsActive"", ""ManagerID"", ""ParentBranchID"",
            ""TaxRegistrationNumber"", ""DefaultVatPercent"", ""CurrencyCode"", ""ReceiptHeader"", ""ReceiptFooter"",
            ""OpeningDate"", ""ClosingDate"", ""OpeningTime"", ""ClosingTime"", ""TerminalCount"", ""Notes"",
            ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""";

        private static Branch ReadBranch(NpgsqlDataReader reader)
        {
            return new Branch(
                branchID: reader.GetString(0),
                branchCode: reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                branchName: reader.GetString(2),
                branchType: reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                branchAddress: reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                city: reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                region: reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                country: reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                branchZip: reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                branchPhone: reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                branchEmail: reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                isActive: reader.GetBoolean(11),
                managerID: reader.IsDBNull(12) ? string.Empty : reader.GetString(12),
                parentBranchID: reader.IsDBNull(13) ? string.Empty : reader.GetString(13),
                taxRegistrationNumber: reader.IsDBNull(14) ? string.Empty : reader.GetString(14),
                defaultVatPercent: reader.IsDBNull(15) ? 0m : reader.GetDecimal(15),
                currencyCode: reader.IsDBNull(16) ? string.Empty : reader.GetString(16),
                receiptHeader: reader.IsDBNull(17) ? string.Empty : reader.GetString(17),
                receiptFooter: reader.IsDBNull(18) ? string.Empty : reader.GetString(18),
                openingDate: reader.IsDBNull(19) ? (DateTime?)null : reader.GetDateTime(19),
                closingDate: reader.IsDBNull(20) ? (DateTime?)null : reader.GetDateTime(20),
                openingTime: reader.IsDBNull(21) ? (TimeSpan?)null : reader.GetFieldValue<TimeSpan>(21),
                closingTime: reader.IsDBNull(22) ? (TimeSpan?)null : reader.GetFieldValue<TimeSpan>(22),
                terminalCount: reader.IsDBNull(23) ? 0 : reader.GetInt32(23),
                notes: reader.IsDBNull(24) ? string.Empty : reader.GetString(24),
                createdBy: reader.IsDBNull(25) ? string.Empty : reader.GetString(25),
                createdAt: reader.IsDBNull(26) ? DateTime.Now : reader.GetDateTime(26),
                updatedBy: reader.IsDBNull(27) ? string.Empty : reader.GetString(27),
                updatedAt: reader.IsDBNull(28) ? DateTime.Now : reader.GetDateTime(28)
            );
        }

        /// <summary>
        /// Retrieves all branches from the database.
        /// </summary>
        public static List<Branch> GetAllBranches()
        {
            EnsureTableCreated();
            var list = new List<Branch>();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = $@"
                    SELECT {SelectAllBranchColumns}
                    FROM ""Branches"" ORDER BY ""CreatedAt"" DESC, ""BranchID"" ASC;";
                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(ReadBranch(reader));
                }
            }
            catch
            {
            }
            return list;
        }

        /// <summary>
        /// Searches branches matching the keyword using PostgreSQL ILIKE across ID, Code, Name, Type, Address, City, Zip, Phone, Email, ManagerID.
        /// </summary>
        public static List<Branch> SearchBranches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAllBranches();
            EnsureTableCreated();
            var list = new List<Branch>();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = $@"
                    SELECT {SelectAllBranchColumns}
                    FROM ""Branches""
                    WHERE ""BranchID"" ILIKE @kw
                       OR ""BranchCode"" ILIKE @kw
                       OR ""BranchName"" ILIKE @kw
                       OR ""BranchType"" ILIKE @kw
                       OR ""BranchAddress"" ILIKE @kw
                       OR ""City"" ILIKE @kw
                       OR ""BranchZip"" ILIKE @kw
                       OR ""BranchPhone"" ILIKE @kw
                       OR ""BranchEmail"" ILIKE @kw
                       OR ""ManagerID"" ILIKE @kw
                    ORDER BY ""CreatedAt"" DESC;";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(ReadBranch(reader));
                }
            }
            catch
            {
            }
            return list;
        }

        private static string MapUniqueViolation(PostgresException pex)
        {
            if (pex.ConstraintName != null)
            {
                if (pex.ConstraintName.Contains("PK_Branches", StringComparison.OrdinalIgnoreCase) ||
                    pex.ConstraintName.Contains("BranchID", StringComparison.OrdinalIgnoreCase))
                    return "Branch ID already exists.";
                if (pex.ConstraintName.Contains("BranchCode", StringComparison.OrdinalIgnoreCase))
                    return "Branch Code already exists.";
                if (pex.ConstraintName.Contains("BranchAddress", StringComparison.OrdinalIgnoreCase))
                    return "Branch Address already exists.";
                if (pex.ConstraintName.Contains("BranchPhone", StringComparison.OrdinalIgnoreCase))
                    return "Branch Phone number already exists.";
                if (pex.ConstraintName.Contains("BranchEmail", StringComparison.OrdinalIgnoreCase))
                    return "Branch Email address already exists.";
                if (pex.ConstraintName.Contains("ManagerID", StringComparison.OrdinalIgnoreCase))
                    return "Manager ID is already assigned to another branch.";
            }
            return "A record with this unique identifier already exists.";
        }

        /// <summary>
        /// Updates an existing Branch record (all 24 updatable fields + UpdatedBy/UpdatedAt; preserves BranchID, CreatedBy, CreatedAt).
        /// </summary>
        public static bool UpdateBranch(Branch branch, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (branch == null || string.IsNullOrWhiteSpace(branch.BranchID))
            {
                errorMessage = "Invalid branch record.";
                return false;
            }
            EnsureTableCreated();

            string currentId = branch.BranchID.Trim();
            if (!string.IsNullOrWhiteSpace(branch.BranchCode) && IsBranchCodeExists(branch.BranchCode, currentId))
            {
                errorMessage = "Branch Code already exists.";
                return false;
            }
            if (!string.IsNullOrWhiteSpace(branch.BranchAddress) && IsAddressExists(branch.BranchAddress, currentId))
            {
                errorMessage = "Branch Address already exists.";
                return false;
            }
            if (!string.IsNullOrWhiteSpace(branch.BranchPhone) && IsPhoneExists(branch.BranchPhone, currentId))
            {
                errorMessage = "Branch Phone number already exists.";
                return false;
            }
            if (!string.IsNullOrWhiteSpace(branch.BranchEmail) && IsEmailExists(branch.BranchEmail, currentId))
            {
                errorMessage = "Branch Email address already exists.";
                return false;
            }
            if (!string.IsNullOrWhiteSpace(branch.ManagerID) && IsManagerIDExists(branch.ManagerID, currentId))
            {
                errorMessage = "Manager ID is already assigned to another branch.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = @"
                    UPDATE ""Branches""
                    SET ""BranchCode""            = @BranchCode,
                        ""BranchName""            = @BranchName,
                        ""BranchType""            = @BranchType,
                        ""BranchAddress""         = @BranchAddress,
                        ""City""                  = @City,
                        ""Region""                = @Region,
                        ""Country""               = @Country,
                        ""BranchZip""             = @BranchZip,
                        ""BranchPhone""           = @BranchPhone,
                        ""BranchEmail""           = @BranchEmail,
                        ""IsActive""              = @IsActive,
                        ""ManagerID""             = @ManagerID,
                        ""ParentBranchID""        = @ParentBranchID,
                        ""TaxRegistrationNumber"" = @TaxRegistrationNumber,
                        ""DefaultVatPercent""     = @DefaultVatPercent,
                        ""CurrencyCode""          = @CurrencyCode,
                        ""ReceiptHeader""         = @ReceiptHeader,
                        ""ReceiptFooter""         = @ReceiptFooter,
                        ""OpeningDate""           = @OpeningDate,
                        ""ClosingDate""           = @ClosingDate,
                        ""OpeningTime""           = @OpeningTime,
                        ""ClosingTime""           = @ClosingTime,
                        ""TerminalCount""         = @TerminalCount,
                        ""Notes""                 = @Notes,
                        ""UpdatedBy""             = @UpdatedBy,
                        ""UpdatedAt""             = @UpdatedAt
                    WHERE ""BranchID"" = @BranchID;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BranchID", currentId);
                cmd.Parameters.AddWithValue("@BranchCode", string.IsNullOrWhiteSpace(branch.BranchCode) ? DBNull.Value : branch.BranchCode.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@BranchName", branch.BranchName.Trim());
                cmd.Parameters.AddWithValue("@BranchType", DbNullIfWhiteSpace(branch.BranchType));
                cmd.Parameters.AddWithValue("@BranchAddress", DbNullIfWhiteSpace(branch.BranchAddress));
                cmd.Parameters.AddWithValue("@City", DbNullIfWhiteSpace(branch.City));
                cmd.Parameters.AddWithValue("@Region", DbNullIfWhiteSpace(branch.Region));
                cmd.Parameters.AddWithValue("@Country", DbNullIfWhiteSpace(branch.Country));
                cmd.Parameters.AddWithValue("@BranchZip", DbNullIfWhiteSpace(branch.BranchZip));
                cmd.Parameters.AddWithValue("@BranchPhone", DbNullIfWhiteSpace(branch.BranchPhone));
                cmd.Parameters.AddWithValue("@BranchEmail", DbNullIfWhiteSpace(branch.BranchEmail));
                cmd.Parameters.AddWithValue("@IsActive", branch.IsActive);
                cmd.Parameters.AddWithValue("@ManagerID", DbNullIfWhiteSpace(branch.ManagerID));
                cmd.Parameters.AddWithValue("@ParentBranchID", DbNullIfWhiteSpace(branch.ParentBranchID));
                cmd.Parameters.AddWithValue("@TaxRegistrationNumber", DbNullIfWhiteSpace(branch.TaxRegistrationNumber));
                cmd.Parameters.AddWithValue("@DefaultVatPercent", branch.DefaultVatPercent);
                cmd.Parameters.AddWithValue("@CurrencyCode", string.IsNullOrWhiteSpace(branch.CurrencyCode) ? DBNull.Value : branch.CurrencyCode.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@ReceiptHeader", DbNullIfWhiteSpace(branch.ReceiptHeader));
                cmd.Parameters.AddWithValue("@ReceiptFooter", DbNullIfWhiteSpace(branch.ReceiptFooter));
                cmd.Parameters.AddWithValue("@OpeningDate", branch.OpeningDate.HasValue ? branch.OpeningDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@ClosingDate", branch.ClosingDate.HasValue ? branch.ClosingDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@OpeningTime", branch.OpeningTime.HasValue ? branch.OpeningTime.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ClosingTime", branch.ClosingTime.HasValue ? branch.ClosingTime.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TerminalCount", branch.TerminalCount);
                cmd.Parameters.AddWithValue("@Notes", DbNullIfWhiteSpace(branch.Notes));
                cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(branch.UpdatedBy) ? "System" : branch.UpdatedBy);
                cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23505")
            {
                errorMessage = MapUniqueViolation(pex);
                return false;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503" || pex.SqlState == "23514")
            {
                errorMessage = pex.MessageText;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Deletes a Branch record from PostgreSQL database by BranchID.
        /// </summary>
        public static bool DeleteBranch(string branchID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(branchID))
            {
                errorMessage = "Branch ID is required.";
                return false;
            }
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = @"DELETE FROM ""Branches"" WHERE ""BranchID"" = @BranchID;";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BranchID", branchID.Trim());
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
