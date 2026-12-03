using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class AdminController
    {
        private static bool _tablesEnsured;

        private static readonly HashSet<string> AllowedTwoFactorMethods = new(StringComparer.OrdinalIgnoreCase)
        {
            "None", "Email", "SMS", "Authenticator"
        };

        public static void EnsureTablesCreated()
        {
            if (_tablesEnsured) return;

            UserController.EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Admins"" (
                        ""AdminID""                        VARCHAR(50)   PRIMARY KEY,
                        ""UserID""                         VARCHAR(50)   NOT NULL UNIQUE REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Designation""                    VARCHAR(100)  NULL,
                        ""Department""                     VARCHAR(100)  NULL,
                        ""NationalID""                     VARCHAR(50)   NULL,
                        ""EmergencyContactName""           VARCHAR(150)  NULL,
                        ""EmergencyContactPhone""          VARCHAR(25)   NULL,
                        ""JoiningDate""                    DATE          NULL,
                        ""TerminationDate""                DATE          NULL,
                        ""IsSuperAdmin""                   BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanAccessAllBranches""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""MaxDiscountPercent""             NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
                        ""MaxRefundApprovalAmount""        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxPurchaseApprovalAmount""      NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxExpenseApprovalAmount""       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""RequiresDualApprovalAboveLimit"" BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""TwoFactorEnabled""               BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TwoFactorMethod""                VARCHAR(30)   NOT NULL DEFAULT 'None',
                        ""PinHash""                        VARCHAR(255)  NULL,
                        ""MustChangePassword""             BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""PasswordChangedAt""              TIMESTAMP     NULL,
                        ""PasswordExpiresAt""              TIMESTAMP     NULL,
                        ""FailedLoginAttempts""            INTEGER       NOT NULL DEFAULT 0,
                        ""IsLockedOut""                    BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""LockoutEndAt""                   TIMESTAMP     NULL,
                        ""LastLoginIP""                    VARCHAR(64)   NULL,
                        ""AllowedIPRange""                 VARCHAR(255)  NULL,
                        ""ShiftStartTime""                 TIME          NULL,
                        ""ShiftEndTime""                   TIME          NULL,
                        ""CanManageSystemSettings""        BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanViewAuditLogs""               BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageBackups""               BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageTaxAndPromotions""      BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanOverridePrices""              BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""Notes""                          TEXT          NULL,
                        ""CreatedBy""                      VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedBy""                      VARCHAR(50)   NOT NULL DEFAULT 'System'
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Admins_AdminID_Lower""
                        ON ""Admins"" (LOWER(""AdminID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Admins_UserID_Lower""
                        ON ""Admins"" (LOWER(""UserID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Admins_NationalID_Lower""
                        ON ""Admins"" (LOWER(""NationalID""))
                        WHERE ""NationalID"" IS NOT NULL;

                    CREATE TABLE IF NOT EXISTS ""AdminBranches"" (
                        ""AdminID""  VARCHAR(50) NOT NULL REFERENCES ""Admins"" (""AdminID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""BranchID"" VARCHAR(50) NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        PRIMARY KEY (""AdminID"", ""BranchID"")
                    );";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                _tablesEnsured = true;
            }
            catch
            {
            }
        }

        public static bool IsValidNationalID(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^[A-Za-z0-9\-_]{5,50}$");

        public static bool IsValidPin(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^\d{4,12}$");

        public static bool IsValidAllowedIpRange(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return true;

            string[] tokens = value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Length == 0)
                return false;

            foreach (string token in tokens)
            {
                int slashIndex = token.IndexOf('/');
                if (slashIndex < 0)
                {
                    if (!IPAddress.TryParse(token, out _))
                        return false;
                    continue;
                }

                string ipPart = token[..slashIndex];
                string prefixPart = token[(slashIndex + 1)..];
                if (!IPAddress.TryParse(ipPart, out IPAddress? ip) || !int.TryParse(prefixPart, out int prefix))
                    return false;

                int maxPrefix = ip.AddressFamily == AddressFamily.InterNetworkV6 ? 128 : 32;
                if (prefix < 0 || prefix > maxPrefix)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Validates all <see cref="User"/> and <see cref="Admin"/> fields before persistence.
        /// </summary>
        public static bool ValidateAdmin(
            Admin? admin,
            out string errorMessage,
            bool requirePasswordHash = true,
            bool validateFutureExpiry = true)
        {
            errorMessage = string.Empty;
            if (admin == null)
            {
                errorMessage = "Admin data cannot be null.";
                return false;
            }

            if (!UserController.ValidateUser(admin, out errorMessage, requirePasswordHash))
                return false;

            if (!UserController.IsValidID(admin.AdminID))
            {
                errorMessage = "Admin ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!UserController.IsValidID(admin.SubRoleID))
            {
                errorMessage = "Valid Sub-Role is required for an Admin.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.Designation) && admin.Designation.Trim().Length > 100)
            {
                errorMessage = "Designation cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.Department) && admin.Department.Trim().Length > 100)
            {
                errorMessage = "Department cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.NationalID) && !IsValidNationalID(admin.NationalID))
            {
                errorMessage = "National ID must be 5-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.EmergencyContactName) &&
                !UserController.IsValidFullName(admin.EmergencyContactName))
            {
                errorMessage = "Emergency Contact Name must be 2-150 valid name characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.EmergencyContactPhone) &&
                !UserController.IsValidPhoneNumber(admin.EmergencyContactPhone))
            {
                errorMessage = "Please provide a valid Emergency Contact Phone (7-15 digits).";
                return false;
            }

            if (admin.JoiningDate.HasValue && admin.TerminationDate.HasValue &&
                admin.TerminationDate.Value.Date < admin.JoiningDate.Value.Date)
            {
                errorMessage = "Termination Date cannot be before Joining Date.";
                return false;
            }

            if (admin.MaxDiscountPercent < 0m || admin.MaxDiscountPercent > 100m)
            {
                errorMessage = "Max Discount (%) must be between 0 and 100.";
                return false;
            }

            if (admin.MaxRefundApprovalAmount < 0m ||
                admin.MaxPurchaseApprovalAmount < 0m ||
                admin.MaxExpenseApprovalAmount < 0m)
            {
                errorMessage = "Approval limits cannot be negative.";
                return false;
            }

            string twoFactorMethod = string.IsNullOrWhiteSpace(admin.TwoFactorMethod) ? "None" : admin.TwoFactorMethod.Trim();
            if (!AllowedTwoFactorMethods.Contains(twoFactorMethod))
            {
                errorMessage = "Invalid 2FA Method.";
                return false;
            }

            if (admin.TwoFactorEnabled && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Please select a valid 2FA Method (Email, SMS, or Authenticator) when Two-Factor Auth is enabled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.PinHash) &&
                !PinHasher.IsHashed(admin.PinHash) &&
                !IsValidPin(admin.PinHash))
            {
                errorMessage = "POS Override PIN must be 4-12 digits.";
                return false;
            }

            if (validateFutureExpiry && admin.PasswordExpiresAt.HasValue && admin.PasswordExpiresAt.Value.Date <= DateTime.Today)
            {
                errorMessage = "Password expiration date must be in the future.";
                return false;
            }

            if (!IsValidAllowedIpRange(admin.AllowedIPRange))
            {
                errorMessage = "Allowed IP Range must contain valid IPv4/IPv6 addresses or CIDR ranges separated by commas.";
                return false;
            }

            if (admin.ShiftStartTime.HasValue != admin.ShiftEndTime.HasValue)
            {
                errorMessage = "Both Shift Start and Shift End times must be provided together.";
                return false;
            }

            if (admin.ShiftStartTime.HasValue && admin.ShiftEndTime.HasValue &&
                admin.ShiftStartTime.Value == admin.ShiftEndTime.Value)
            {
                errorMessage = "Shift Start and Shift End times cannot be identical.";
                return false;
            }

            return true;
        }

        public static bool AddAdmin(Admin admin, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateAdmin(admin, out errorMessage, requirePasswordHash: true, validateFutureExpiry: true))
                return false;

            if (IsAdminIDExists(admin.AdminID))
            {
                errorMessage = "Admin ID already exists.";
                return false;
            }

            if (UserController.IsUserIDExists(admin.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (UserController.IsUsernameExists(admin.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(admin.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(admin.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.NationalID) && IsNationalIDExists(admin.NationalID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.InsertUser(admin, conn, tx);
                InsertAdminRow(admin, conn, tx);
                ReplaceAssignedBranches(admin.AdminID, admin.AssignedBranchIDs, conn, tx);

                tx.Commit();
                return true;
            }
            catch (PostgresException pex)
            {
                errorMessage = MapPostgresError(pex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static void InsertAdminRow(Admin admin, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            if (!string.IsNullOrWhiteSpace(admin.PinHash) && !PinHasher.IsHashed(admin.PinHash))
                admin.PinHash = PinHasher.HashPin(admin.PinHash);

            const string query = @"
                INSERT INTO ""Admins""
                (""AdminID"", ""UserID"", ""Designation"", ""Department"", ""NationalID"",
                 ""EmergencyContactName"", ""EmergencyContactPhone"", ""JoiningDate"", ""TerminationDate"",
                 ""IsSuperAdmin"", ""CanAccessAllBranches"",
                 ""MaxDiscountPercent"", ""MaxRefundApprovalAmount"", ""MaxPurchaseApprovalAmount"", ""MaxExpenseApprovalAmount"", ""RequiresDualApprovalAboveLimit"",
                 ""TwoFactorEnabled"", ""TwoFactorMethod"", ""PinHash"", ""MustChangePassword"", ""PasswordChangedAt"", ""PasswordExpiresAt"",
                 ""FailedLoginAttempts"", ""IsLockedOut"", ""LockoutEndAt"", ""LastLoginIP"", ""AllowedIPRange"",
                 ""ShiftStartTime"", ""ShiftEndTime"",
                 ""CanManageSystemSettings"", ""CanViewAuditLogs"", ""CanManageBackups"", ""CanManageTaxAndPromotions"", ""CanOverridePrices"",
                 ""Notes"", ""CreatedBy"", ""UpdatedBy"")
                VALUES
                (@AdminID, @UserID, @Designation, @Department, @NationalID,
                 @EmergencyContactName, @EmergencyContactPhone, @JoiningDate, @TerminationDate,
                 @IsSuperAdmin, @CanAccessAllBranches,
                 @MaxDiscountPercent, @MaxRefundApprovalAmount, @MaxPurchaseApprovalAmount, @MaxExpenseApprovalAmount, @RequiresDualApprovalAboveLimit,
                 @TwoFactorEnabled, @TwoFactorMethod, @PinHash, @MustChangePassword, @PasswordChangedAt, @PasswordExpiresAt,
                 @FailedLoginAttempts, @IsLockedOut, @LockoutEndAt, @LastLoginIP, @AllowedIPRange,
                 @ShiftStartTime, @ShiftEndTime,
                 @CanManageSystemSettings, @CanViewAuditLogs, @CanManageBackups, @CanManageTaxAndPromotions, @CanOverridePrices,
                 @Notes, @CreatedBy, @UpdatedBy);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            BindAdminParameters(cmd, admin);
            cmd.ExecuteNonQuery();
            admin.AdminID = admin.AdminID.Trim().ToUpperInvariant();
        }

        private static void BindAdminParameters(NpgsqlCommand cmd, Admin admin)
        {
            cmd.Parameters.AddWithValue("@AdminID", admin.AdminID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@UserID", admin.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Designation", UserController.DbNullIfWhiteSpace(admin.Designation));
            cmd.Parameters.AddWithValue("@Department", UserController.DbNullIfWhiteSpace(admin.Department));
            cmd.Parameters.AddWithValue("@NationalID", UserController.DbNullIfWhiteSpace(admin.NationalID));
            cmd.Parameters.AddWithValue("@EmergencyContactName", UserController.DbNullIfWhiteSpace(admin.EmergencyContactName));
            cmd.Parameters.AddWithValue("@EmergencyContactPhone", UserController.DbNullIfWhiteSpace(admin.EmergencyContactPhone));
            cmd.Parameters.AddWithValue("@JoiningDate", admin.JoiningDate.HasValue ? admin.JoiningDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TerminationDate", admin.TerminationDate.HasValue ? admin.TerminationDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@IsSuperAdmin", admin.IsSuperAdmin);
            cmd.Parameters.AddWithValue("@CanAccessAllBranches", admin.CanAccessAllBranches || admin.IsSuperAdmin);
            cmd.Parameters.AddWithValue("@MaxDiscountPercent", admin.MaxDiscountPercent);
            cmd.Parameters.AddWithValue("@MaxRefundApprovalAmount", admin.MaxRefundApprovalAmount);
            cmd.Parameters.AddWithValue("@MaxPurchaseApprovalAmount", admin.MaxPurchaseApprovalAmount);
            cmd.Parameters.AddWithValue("@MaxExpenseApprovalAmount", admin.MaxExpenseApprovalAmount);
            cmd.Parameters.AddWithValue("@RequiresDualApprovalAboveLimit", admin.RequiresDualApprovalAboveLimit);
            cmd.Parameters.AddWithValue("@TwoFactorEnabled", admin.TwoFactorEnabled);
            cmd.Parameters.AddWithValue("@TwoFactorMethod", string.IsNullOrWhiteSpace(admin.TwoFactorMethod) ? "None" : admin.TwoFactorMethod.Trim());
            cmd.Parameters.AddWithValue("@PinHash", UserController.DbNullIfWhiteSpace(admin.PinHash));
            cmd.Parameters.AddWithValue("@MustChangePassword", admin.MustChangePassword);
            cmd.Parameters.AddWithValue("@PasswordChangedAt", admin.PasswordChangedAt.HasValue ? admin.PasswordChangedAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordExpiresAt", admin.PasswordExpiresAt.HasValue ? admin.PasswordExpiresAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@FailedLoginAttempts", admin.FailedLoginAttempts);
            cmd.Parameters.AddWithValue("@IsLockedOut", admin.IsLockedOut);
            cmd.Parameters.AddWithValue("@LockoutEndAt", admin.LockoutEndAt.HasValue ? admin.LockoutEndAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLoginIP", UserController.DbNullIfWhiteSpace(admin.LastLoginIP));
            cmd.Parameters.AddWithValue("@AllowedIPRange", UserController.DbNullIfWhiteSpace(admin.AllowedIPRange));
            cmd.Parameters.AddWithValue("@ShiftStartTime", admin.ShiftStartTime.HasValue ? admin.ShiftStartTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ShiftEndTime", admin.ShiftEndTime.HasValue ? admin.ShiftEndTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CanManageSystemSettings", admin.CanManageSystemSettings);
            cmd.Parameters.AddWithValue("@CanViewAuditLogs", admin.CanViewAuditLogs);
            cmd.Parameters.AddWithValue("@CanManageBackups", admin.CanManageBackups);
            cmd.Parameters.AddWithValue("@CanManageTaxAndPromotions", admin.CanManageTaxAndPromotions);
            cmd.Parameters.AddWithValue("@CanOverridePrices", admin.CanOverridePrices);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(admin.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(admin.CreatedBy) ? "System" : admin.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(admin.UpdatedBy) ? "System" : admin.UpdatedBy.Trim());
        }

        private static void ReplaceAssignedBranches(string adminID, IEnumerable<string>? branchIDs, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            string normalizedAdminID = adminID.Trim().ToUpperInvariant();

            const string deleteQuery = @"DELETE FROM ""AdminBranches"" WHERE LOWER(""AdminID"") = LOWER(@AdminID);";
            using (var delCmd = new NpgsqlCommand(deleteQuery, conn, tx))
            {
                delCmd.Parameters.AddWithValue("@AdminID", normalizedAdminID);
                delCmd.ExecuteNonQuery();
            }

            if (branchIDs == null)
                return;

            var distinctBranches = branchIDs
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim().ToUpperInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase);

            const string insertQuery = @"
                INSERT INTO ""AdminBranches"" (""AdminID"", ""BranchID"")
                VALUES (@AdminID, @BranchID)
                ON CONFLICT DO NOTHING;";

            foreach (string branchID in distinctBranches)
            {
                using var insCmd = new NpgsqlCommand(insertQuery, conn, tx);
                insCmd.Parameters.AddWithValue("@AdminID", normalizedAdminID);
                insCmd.Parameters.AddWithValue("@BranchID", branchID);
                insCmd.ExecuteNonQuery();
            }
        }

        public static bool UpdateAdmin(Admin admin, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateAdmin(admin, out errorMessage, requirePasswordHash: updatePassword, validateFutureExpiry: false))
                return false;

            string normalizedAdminID = admin.AdminID.Trim().ToUpperInvariant();
            string normalizedUserID = admin.UserID.Trim().ToUpperInvariant();

            if (UserController.IsUsernameExists(admin.Username, excludeUserID: normalizedUserID))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(admin.Email, excludeUserID: normalizedUserID))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(admin.PhoneNumber, excludeUserID: normalizedUserID))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(admin.NationalID) &&
                IsNationalIDExists(admin.NationalID, excludeAdminID: normalizedAdminID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(admin.PinHash) && !PinHasher.IsHashed(admin.PinHash))
                    admin.PinHash = PinHasher.HashPin(admin.PinHash);

                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                if ((!admin.IsActive || !admin.IsSuperAdmin || admin.IsLockedOut) &&
                    WouldRemoveLastActiveSuperAdmin(conn, tx, normalizedAdminID))
                {
                    tx.Rollback();
                    errorMessage = "Cannot deactivate, lock out, or remove SuperAdmin status from the last active SuperAdmin.";
                    return false;
                }

                UserController.UpdateUser(admin, conn, tx, updatePassword);

                const string query = @"
                    UPDATE ""Admins""
                    SET ""Designation""                    = @Designation,
                        ""Department""                     = @Department,
                        ""NationalID""                     = @NationalID,
                        ""EmergencyContactName""           = @EmergencyContactName,
                        ""EmergencyContactPhone""          = @EmergencyContactPhone,
                        ""JoiningDate""                    = @JoiningDate,
                        ""TerminationDate""                = @TerminationDate,
                        ""IsSuperAdmin""                   = @IsSuperAdmin,
                        ""CanAccessAllBranches""           = @CanAccessAllBranches,
                        ""MaxDiscountPercent""             = @MaxDiscountPercent,
                        ""MaxRefundApprovalAmount""        = @MaxRefundApprovalAmount,
                        ""MaxPurchaseApprovalAmount""      = @MaxPurchaseApprovalAmount,
                        ""MaxExpenseApprovalAmount""       = @MaxExpenseApprovalAmount,
                        ""RequiresDualApprovalAboveLimit"" = @RequiresDualApprovalAboveLimit,
                        ""TwoFactorEnabled""               = @TwoFactorEnabled,
                        ""TwoFactorMethod""                = @TwoFactorMethod,
                        ""PinHash""                        = COALESCE(@PinHash, ""PinHash""),
                        ""MustChangePassword""             = @MustChangePassword,
                        ""PasswordExpiresAt""              = @PasswordExpiresAt,
                        ""FailedLoginAttempts""            = @FailedLoginAttempts,
                        ""IsLockedOut""                    = @IsLockedOut,
                        ""LockoutEndAt""                   = @LockoutEndAt,
                        ""AllowedIPRange""                 = @AllowedIPRange,
                        ""ShiftStartTime""                 = @ShiftStartTime,
                        ""ShiftEndTime""                   = @ShiftEndTime,
                        ""CanManageSystemSettings""        = @CanManageSystemSettings,
                        ""CanViewAuditLogs""               = @CanViewAuditLogs,
                        ""CanManageBackups""               = @CanManageBackups,
                        ""CanManageTaxAndPromotions""      = @CanManageTaxAndPromotions,
                        ""CanOverridePrices""              = @CanOverridePrices,
                        ""Notes""                          = @Notes,
                        ""UpdatedBy""                      = @UpdatedBy
                    WHERE LOWER(""AdminID"") = LOWER(@AdminID);";

                using var cmd = new NpgsqlCommand(query, conn, tx);
                BindAdminParameters(cmd, admin);
                int rows = cmd.ExecuteNonQuery();

                ReplaceAssignedBranches(normalizedAdminID, admin.AssignedBranchIDs, conn, tx);
                tx.Commit();
                return rows > 0;
            }
            catch (PostgresException pex)
            {
                errorMessage = MapPostgresError(pex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool DeleteAdmin(string adminID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(adminID))
            {
                errorMessage = "Admin ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string? userID = null;
                const string findQuery = @"SELECT ""UserID"" FROM ""Admins"" WHERE LOWER(""AdminID"") = LOWER(@AdminID) LIMIT 1;";
                using (var findCmd = new NpgsqlCommand(findQuery, conn, tx))
                {
                    findCmd.Parameters.AddWithValue("@AdminID", adminID.Trim());
                    object? val = findCmd.ExecuteScalar();
                    userID = val as string;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    tx.Rollback();
                    errorMessage = "Admin record not found.";
                    return false;
                }

                if (WouldRemoveLastActiveSuperAdmin(conn, tx, adminID.Trim()))
                {
                    tx.Rollback();
                    errorMessage = "Cannot delete the last active SuperAdmin.";
                    return false;
                }

                const string delUserQuery = @"DELETE FROM ""Users"" WHERE LOWER(""UserID"") = LOWER(@UserID);";
                using var delCmd = new NpgsqlCommand(delUserQuery, conn, tx);
                delCmd.Parameters.AddWithValue("@UserID", userID);
                int rows = delCmd.ExecuteNonQuery();

                tx.Commit();
                return rows > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                errorMessage = "Cannot delete this admin because operational records reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static bool WouldRemoveLastActiveSuperAdmin(NpgsqlConnection conn, NpgsqlTransaction tx, string targetAdminID)
        {
            const string targetQuery = @"
                SELECT COALESCE(u.""IsActive"", FALSE) AND COALESCE(a.""IsSuperAdmin"", FALSE) AND NOT COALESCE(a.""IsLockedOut"", FALSE)
                FROM ""Admins"" a
                INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(a.""UserID"")
                WHERE LOWER(a.""AdminID"") = LOWER(@AdminID)
                LIMIT 1;";

            bool isCurrentlyActiveSuperAdmin;
            using (var cmd = new NpgsqlCommand(targetQuery, conn, tx))
            {
                cmd.Parameters.AddWithValue("@AdminID", targetAdminID);
                object? result = cmd.ExecuteScalar();
                isCurrentlyActiveSuperAdmin = result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }

            if (!isCurrentlyActiveSuperAdmin)
                return false;

            const string otherCountQuery = @"
                SELECT COUNT(*)
                FROM ""Admins"" a
                INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(a.""UserID"")
                WHERE u.""IsActive"" = TRUE
                  AND a.""IsSuperAdmin"" = TRUE
                  AND a.""IsLockedOut"" = FALSE
                  AND LOWER(a.""AdminID"") <> LOWER(@AdminID);";

            using (var countCmd = new NpgsqlCommand(otherCountQuery, conn, tx))
            {
                countCmd.Parameters.AddWithValue("@AdminID", targetAdminID);
                long otherActiveSuperAdmins = Convert.ToInt64(countCmd.ExecuteScalar());
                return otherActiveSuperAdmins == 0;
            }
        }

        private const string SelectAllAdminColumns = @"
            a.""AdminID"", a.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"", u.""Username"", u.""PasswordHash"",
            u.""RoleID"", u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            COALESCE(u.""SubRoleID"", ''), u.""RoleName"",
            a.""IsSuperAdmin"", u.""LastLogin"", u.""LastLogout"",
            a.""CreatedBy"", u.""CreatedAt"", a.""UpdatedBy"", u.""UpdatedAt"",
            a.""Designation"", a.""Department"", a.""NationalID"",
            a.""EmergencyContactName"", a.""EmergencyContactPhone"", a.""JoiningDate"", a.""TerminationDate"",
            a.""CanAccessAllBranches"",
            a.""MaxDiscountPercent"", a.""MaxRefundApprovalAmount"", a.""MaxPurchaseApprovalAmount"", a.""MaxExpenseApprovalAmount"",
            a.""RequiresDualApprovalAboveLimit"",
            a.""TwoFactorEnabled"", a.""TwoFactorMethod"", a.""PinHash"",
            a.""MustChangePassword"", a.""PasswordChangedAt"", a.""PasswordExpiresAt"",
            a.""FailedLoginAttempts"", a.""IsLockedOut"", a.""LockoutEndAt"",
            a.""LastLoginIP"", a.""AllowedIPRange"", a.""ShiftStartTime"", a.""ShiftEndTime"",
            a.""CanManageSystemSettings"", a.""CanViewAuditLogs"", a.""CanManageBackups"",
            a.""CanManageTaxAndPromotions"", a.""CanOverridePrices"", a.""Notes""";

        private static Admin ReadAdmin(NpgsqlDataReader reader)
        {
            return new Admin(
                adminID: reader.GetString(0),
                userID: reader.GetString(1),
                fullName: reader.GetString(2),
                dateOfBirth: reader.GetDateTime(3),
                gender: reader.GetString(4),
                photo: reader.IsDBNull(5) ? Array.Empty<byte>() : (byte[])reader[5],
                phoneNumber: reader.GetString(6),
                email: reader.GetString(7),
                address: reader.GetString(8),
                username: reader.GetString(9),
                passwordHash: reader.GetString(10),
                roleID: reader.GetString(11),
                isActive: reader.GetBoolean(12),
                branchID: reader.GetString(13),
                securityQuestion1: reader.GetString(14),
                securityAnswer1: reader.GetString(15),
                securityQuestion2: reader.GetString(16),
                securityAnswer2: reader.GetString(17),
                subRoleID: reader.GetString(18),
                roleName: reader.GetString(19),
                isSuperAdmin: reader.GetBoolean(20),
                lastLogin: reader.IsDBNull(21) ? null : reader.GetDateTime(21),
                lastLogout: reader.IsDBNull(22) ? null : reader.GetDateTime(22),
                createdBy: reader.IsDBNull(23) ? string.Empty : reader.GetString(23),
                createdAt: reader.IsDBNull(24) ? DateTime.Now : reader.GetDateTime(24),
                updatedBy: reader.IsDBNull(25) ? string.Empty : reader.GetString(25),
                updatedAt: reader.IsDBNull(26) ? DateTime.Now : reader.GetDateTime(26),
                designation: reader.IsDBNull(27) ? string.Empty : reader.GetString(27),
                department: reader.IsDBNull(28) ? string.Empty : reader.GetString(28),
                nationalID: reader.IsDBNull(29) ? string.Empty : reader.GetString(29),
                emergencyContactName: reader.IsDBNull(30) ? string.Empty : reader.GetString(30),
                emergencyContactPhone: reader.IsDBNull(31) ? string.Empty : reader.GetString(31),
                joiningDate: reader.IsDBNull(32) ? null : reader.GetDateTime(32),
                terminationDate: reader.IsDBNull(33) ? null : reader.GetDateTime(33),
                canAccessAllBranches: reader.GetBoolean(34),
                maxDiscountPercent: reader.IsDBNull(35) ? 0m : reader.GetDecimal(35),
                maxRefundApprovalAmount: reader.IsDBNull(36) ? 0m : reader.GetDecimal(36),
                maxPurchaseApprovalAmount: reader.IsDBNull(37) ? 0m : reader.GetDecimal(37),
                maxExpenseApprovalAmount: reader.IsDBNull(38) ? 0m : reader.GetDecimal(38),
                requiresDualApprovalAboveLimit: reader.GetBoolean(39),
                twoFactorEnabled: reader.GetBoolean(40),
                twoFactorMethod: reader.IsDBNull(41) ? "None" : reader.GetString(41),
                pinHash: reader.IsDBNull(42) ? string.Empty : reader.GetString(42),
                mustChangePassword: reader.GetBoolean(43),
                passwordChangedAt: reader.IsDBNull(44) ? null : reader.GetDateTime(44),
                passwordExpiresAt: reader.IsDBNull(45) ? null : reader.GetDateTime(45),
                failedLoginAttempts: reader.IsDBNull(46) ? 0 : reader.GetInt32(46),
                isLockedOut: reader.GetBoolean(47),
                lockoutEndAt: reader.IsDBNull(48) ? null : reader.GetDateTime(48),
                lastLoginIP: reader.IsDBNull(49) ? string.Empty : reader.GetString(49),
                allowedIPRange: reader.IsDBNull(50) ? string.Empty : reader.GetString(50),
                shiftStartTime: reader.IsDBNull(51) ? null : reader.GetFieldValue<TimeSpan>(51),
                shiftEndTime: reader.IsDBNull(52) ? null : reader.GetFieldValue<TimeSpan>(52),
                canManageSystemSettings: reader.GetBoolean(53),
                canViewAuditLogs: reader.GetBoolean(54),
                canManageBackups: reader.GetBoolean(55),
                canManageTaxAndPromotions: reader.GetBoolean(56),
                canOverridePrices: reader.GetBoolean(57),
                notes: reader.IsDBNull(58) ? string.Empty : reader.GetString(58)
            );
        }

        private static Dictionary<string, List<string>> LoadAllAssignedBranches(NpgsqlConnection conn)
        {
            var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            const string query = @"SELECT ""AdminID"", ""BranchID"" FROM ""AdminBranches"";";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string adminId = reader.GetString(0);
                string branchId = reader.GetString(1);
                if (!map.TryGetValue(adminId, out List<string>? branches))
                {
                    branches = new List<string>();
                    map[adminId] = branches;
                }
                branches.Add(branchId);
            }
            return map;
        }

        public static List<Admin> GetAllAdmins(bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<Admin>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string whereClause = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllAdminColumns}
                    FROM ""Admins"" a
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(a.""UserID"")
                    {whereClause}
                    ORDER BY u.""CreatedAt"" DESC, a.""AdminID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadAdmin(reader));
                }

                FinalizeLoadedAdmins(list, conn);
            }
            catch
            {
            }

            return list;
        }

        public static Admin? GetAdminById(string adminID)
        {
            if (string.IsNullOrWhiteSpace(adminID))
                return null;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllAdminColumns}
                    FROM ""Admins"" a
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(a.""UserID"")
                    WHERE LOWER(a.""AdminID"") = LOWER(@AdminID)
                    LIMIT 1;";

                Admin? admin = null;
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AdminID", adminID.Trim());
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                        admin = ReadAdmin(reader);
                }

                if (admin != null)
                    FinalizeLoadedAdmins(new[] { admin }, conn);

                return admin;
            }
            catch
            {
                return null;
            }
        }

        public static List<Admin> SearchAdmins(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllAdmins();

            EnsureTablesCreated();
            var list = new List<Admin>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllAdminColumns}
                    FROM ""Admins"" a
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(a.""UserID"")
                    WHERE a.""AdminID"" ILIKE @kw
                       OR a.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""PhoneNumber"" ILIKE @kw
                       OR COALESCE(a.""Designation"", '') ILIKE @kw
                       OR COALESCE(a.""Department"", '') ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, a.""AdminID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        list.Add(ReadAdmin(reader));
                }

                FinalizeLoadedAdmins(list, conn);
            }
            catch
            {
            }

            return list;
        }

        private static void FinalizeLoadedAdmins(IEnumerable<Admin> admins, NpgsqlConnection conn)
        {
            List<Admin> adminList = admins.ToList();
            if (adminList.Count == 0)
                return;

            Dictionary<string, List<string>> branchMap = LoadAllAssignedBranches(conn);
            Dictionary<string, Role> roleMap = RoleController.GetAllRoles()
                .ToDictionary(r => r.RoleID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, SubRole> subRoleMap = RoleController.GetAllSubRoles()
                .ToDictionary(sr => sr.SubRoleID, StringComparer.OrdinalIgnoreCase);

            foreach (Admin admin in adminList)
            {
                if (branchMap.TryGetValue(admin.AdminID, out List<string>? branches))
                    admin.AssignedBranchIDs = branches;
                if (!string.IsNullOrWhiteSpace(admin.RoleID) && roleMap.TryGetValue(admin.RoleID, out Role? role))
                    admin.AssignedRole = role;
                if (!string.IsNullOrWhiteSpace(admin.SubRoleID) && subRoleMap.TryGetValue(admin.SubRoleID, out SubRole? subRole))
                    admin.AssignedSubRole = subRole;
            }
        }

        public static bool VerifyOverridePin(Admin? admin, string pin)
        {
            if (admin == null || !admin.IsActive || admin.IsCurrentlyLockedOut())
                return false;

            return PinHasher.VerifyPin(pin, admin.PinHash);
        }

        public static bool IsAdminIDExists(string adminID)
        {
            if (string.IsNullOrWhiteSpace(adminID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT COUNT(*) FROM ""Admins"" WHERE LOWER(""AdminID"") = LOWER(@AdminID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AdminID", adminID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNationalIDExists(string nationalID, string? excludeAdminID = null)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeAdminID)
                    ? @"SELECT COUNT(*) FROM ""Admins"" WHERE LOWER(""NationalID"") = LOWER(@NationalID);"
                    : @"SELECT COUNT(*) FROM ""Admins"" WHERE LOWER(""NationalID"") = LOWER(@NationalID) AND LOWER(""AdminID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeAdminID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeAdminID.Trim());

                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        private static string MapPostgresError(PostgresException pex)
        {
            if (pex.SqlState == "23505")
            {
                string? c = pex.ConstraintName;
                if (c != null)
                {
                    if (c.Contains("NationalID", StringComparison.OrdinalIgnoreCase))
                        return "National ID already exists.";
                    if (c.Contains("AdminID", StringComparison.OrdinalIgnoreCase) || c.Contains("Admins_pkey", StringComparison.OrdinalIgnoreCase))
                        return "Admin ID already exists.";
                }
            }

            return UserController.MapPostgresError(pex);
        }
    }
}
