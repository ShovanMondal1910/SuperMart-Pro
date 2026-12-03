using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class ManagerController
    {
        private static bool _tablesEnsured;

        private static readonly HashSet<string> AllowedTwoFactorMethods = new(StringComparer.OrdinalIgnoreCase)
        {
            "None", "Email", "SMS", "Authenticator"
        };

        private static readonly HashSet<string> AllowedEmploymentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Full-Time", "Part-Time", "Contract", "Probation"
        };

        public static void EnsureTablesCreated()
        {
            if (_tablesEnsured) return;

            UserController.EnsureTableCreated();
            BranchController.EnsureTableCreated();
            AdminController.EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Managers"" (
                        ""ManagerID""                   VARCHAR(50)   PRIMARY KEY,
                        ""UserID""                      VARCHAR(50)   NOT NULL UNIQUE REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Designation""                 VARCHAR(100)  NULL,
                        ""Department""                  VARCHAR(100)  NULL,
                        ""NationalID""                  VARCHAR(50)   NULL,
                        ""EmploymentType""              VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
                        ""MonthlySalary""               NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""EmergencyContactName""        VARCHAR(150)  NULL,
                        ""EmergencyContactPhone""       VARCHAR(25)   NULL,
                        ""JoiningDate""                 DATE          NULL,
                        ""TerminationDate""             DATE          NULL,
                        ""ReportsToAdminID""            VARCHAR(50)   NULL REFERENCES ""Admins"" (""AdminID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""MaxDiscountPercent""          NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
                        ""MaxRefundApprovalAmount""     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxPurchaseApprovalAmount""   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxExpenseApprovalAmount""    NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxCashDrawerVariance""       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""TwoFactorEnabled""            BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TwoFactorMethod""             VARCHAR(30)   NOT NULL DEFAULT 'None',
                        ""PinHash""                     VARCHAR(255)  NULL,
                        ""MustChangePassword""          BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""PasswordChangedAt""           TIMESTAMP     NULL,
                        ""PasswordExpiresAt""           TIMESTAMP     NULL,
                        ""FailedLoginAttempts""         INTEGER       NOT NULL DEFAULT 0,
                        ""IsLockedOut""                 BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""LockoutEndAt""                TIMESTAMP     NULL,
                        ""LastLoginIP""                 VARCHAR(64)   NULL,
                        ""ShiftStartTime""              TIME          NULL,
                        ""ShiftEndTime""                TIME          NULL,
                        ""CanManageStaff""              BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageInventory""          BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanApprovePurchases""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanViewBranchReports""        BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanOverridePrices""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanVoidTransactions""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanCloseRegister""            BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanApproveExpenses""          BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""Notes""                       TEXT          NULL,
                        ""CreatedBy""                   VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedBy""                   VARCHAR(50)   NOT NULL DEFAULT 'System'
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Managers_ManagerID_Lower""
                        ON ""Managers"" (LOWER(""ManagerID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Managers_UserID_Lower""
                        ON ""Managers"" (LOWER(""UserID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Managers_NationalID_Lower""
                        ON ""Managers"" (LOWER(""NationalID""))
                        WHERE ""NationalID"" IS NOT NULL;

                    CREATE TABLE IF NOT EXISTS ""ManagerBranches"" (
                        ""ManagerID"" VARCHAR(50) NOT NULL REFERENCES ""Managers"" (""ManagerID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""BranchID""  VARCHAR(50) NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        PRIMARY KEY (""ManagerID"", ""BranchID"")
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

        private static bool IsRestrictedAdminRoleName(string? roleName) =>
            string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Super Admin", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Validates all <see cref="User"/> and <see cref="Manager"/> fields before persistence.
        /// </summary>
        public static bool ValidateManager(
            Manager? manager,
            out string errorMessage,
            bool requirePasswordHash = true,
            bool validateFutureExpiry = true)
        {
            errorMessage = string.Empty;
            if (manager == null)
            {
                errorMessage = "Manager data cannot be null.";
                return false;
            }

            if (!UserController.ValidateUser(manager, out errorMessage, requirePasswordHash))
                return false;

            if (!UserController.IsValidID(manager.ManagerID))
            {
                errorMessage = "Manager ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!UserController.IsValidID(manager.SubRoleID))
            {
                errorMessage = "Valid Sub-Role is required for a Manager.";
                return false;
            }

            if (IsRestrictedAdminRoleName(manager.RoleName))
            {
                errorMessage = "Managers cannot be assigned an Admin role.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.Designation) && manager.Designation.Trim().Length > 100)
            {
                errorMessage = "Designation cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.Department) && manager.Department.Trim().Length > 100)
            {
                errorMessage = "Department cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.NationalID) && !IsValidNationalID(manager.NationalID))
            {
                errorMessage = "National ID must be 5-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            string employmentType = string.IsNullOrWhiteSpace(manager.EmploymentType) ? "Full-Time" : manager.EmploymentType.Trim();
            if (!AllowedEmploymentTypes.Contains(employmentType))
            {
                errorMessage = "Invalid Employment Type.";
                return false;
            }

            if (manager.MonthlySalary < 0m)
            {
                errorMessage = "Monthly Salary cannot be negative.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.EmergencyContactName) &&
                !UserController.IsValidFullName(manager.EmergencyContactName))
            {
                errorMessage = "Emergency Contact Name must be 2-150 valid name characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.EmergencyContactPhone) &&
                !UserController.IsValidPhoneNumber(manager.EmergencyContactPhone))
            {
                errorMessage = "Please provide a valid Emergency Contact Phone (7-15 digits).";
                return false;
            }

            if (manager.JoiningDate.HasValue && manager.TerminationDate.HasValue &&
                manager.TerminationDate.Value.Date < manager.JoiningDate.Value.Date)
            {
                errorMessage = "Termination Date cannot be before Joining Date.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.ReportsToAdminID) && !UserController.IsValidID(manager.ReportsToAdminID))
            {
                errorMessage = "Invalid Reports-To Admin ID.";
                return false;
            }

            if (manager.MaxDiscountPercent < 0m || manager.MaxDiscountPercent > 100m)
            {
                errorMessage = "Max Discount (%) must be between 0 and 100.";
                return false;
            }

            if (manager.MaxRefundApprovalAmount < 0m ||
                manager.MaxPurchaseApprovalAmount < 0m ||
                manager.MaxExpenseApprovalAmount < 0m ||
                manager.MaxCashDrawerVariance < 0m)
            {
                errorMessage = "Approval limits and cash drawer variance cannot be negative.";
                return false;
            }

            string twoFactorMethod = string.IsNullOrWhiteSpace(manager.TwoFactorMethod) ? "None" : manager.TwoFactorMethod.Trim();
            if (!AllowedTwoFactorMethods.Contains(twoFactorMethod))
            {
                errorMessage = "Invalid 2FA Method.";
                return false;
            }

            if (manager.TwoFactorEnabled && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Please select a valid 2FA Method (Email, SMS, or Authenticator) when Two-Factor Auth is enabled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.PinHash) &&
                !PinHasher.IsHashed(manager.PinHash) &&
                !IsValidPin(manager.PinHash))
            {
                errorMessage = "POS Override PIN must be 4-12 digits.";
                return false;
            }

            if (validateFutureExpiry && manager.PasswordExpiresAt.HasValue && manager.PasswordExpiresAt.Value.Date <= DateTime.Today)
            {
                errorMessage = "Password expiration date must be in the future.";
                return false;
            }

            if (manager.ShiftStartTime.HasValue != manager.ShiftEndTime.HasValue)
            {
                errorMessage = "Both Shift Start and Shift End times must be provided together.";
                return false;
            }

            if (manager.ShiftStartTime.HasValue && manager.ShiftEndTime.HasValue &&
                manager.ShiftStartTime.Value == manager.ShiftEndTime.Value)
            {
                errorMessage = "Shift Start and Shift End times cannot be identical.";
                return false;
            }

            return true;
        }

        public static bool AddManager(Manager manager, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateManager(manager, out errorMessage, requirePasswordHash: true, validateFutureExpiry: true))
                return false;

            if (IsManagerIDExists(manager.ManagerID))
            {
                errorMessage = "Manager ID already exists.";
                return false;
            }

            if (UserController.IsUserIDExists(manager.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (UserController.IsUsernameExists(manager.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(manager.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(manager.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.NationalID) && IsNationalIDExists(manager.NationalID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.ReportsToAdminID) &&
                !AdminController.IsAdminIDExists(manager.ReportsToAdminID))
            {
                errorMessage = "Selected Reports-To Admin does not exist.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.InsertUser(manager, conn, tx);
                InsertManagerRow(manager, conn, tx);
                ReplaceSupervisedBranches(manager.ManagerID, manager.SupervisedBranchIDs, conn, tx);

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

        private static void InsertManagerRow(Manager manager, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            if (!string.IsNullOrWhiteSpace(manager.PinHash) && !PinHasher.IsHashed(manager.PinHash))
                manager.PinHash = PinHasher.HashPin(manager.PinHash);

            const string query = @"
                INSERT INTO ""Managers""
                (""ManagerID"", ""UserID"", ""Designation"", ""Department"", ""NationalID"",
                 ""EmploymentType"", ""MonthlySalary"", ""EmergencyContactName"", ""EmergencyContactPhone"",
                 ""JoiningDate"", ""TerminationDate"", ""ReportsToAdminID"",
                 ""MaxDiscountPercent"", ""MaxRefundApprovalAmount"", ""MaxPurchaseApprovalAmount"",
                 ""MaxExpenseApprovalAmount"", ""MaxCashDrawerVariance"",
                 ""TwoFactorEnabled"", ""TwoFactorMethod"", ""PinHash"", ""MustChangePassword"",
                 ""PasswordChangedAt"", ""PasswordExpiresAt"", ""FailedLoginAttempts"", ""IsLockedOut"",
                 ""LockoutEndAt"", ""LastLoginIP"", ""ShiftStartTime"", ""ShiftEndTime"",
                 ""CanManageStaff"", ""CanManageInventory"", ""CanApprovePurchases"", ""CanViewBranchReports"",
                 ""CanOverridePrices"", ""CanVoidTransactions"", ""CanCloseRegister"", ""CanApproveExpenses"",
                 ""Notes"", ""CreatedBy"", ""UpdatedBy"")
                VALUES
                (@ManagerID, @UserID, @Designation, @Department, @NationalID,
                 @EmploymentType, @MonthlySalary, @EmergencyContactName, @EmergencyContactPhone,
                 @JoiningDate, @TerminationDate, @ReportsToAdminID,
                 @MaxDiscountPercent, @MaxRefundApprovalAmount, @MaxPurchaseApprovalAmount,
                 @MaxExpenseApprovalAmount, @MaxCashDrawerVariance,
                 @TwoFactorEnabled, @TwoFactorMethod, @PinHash, @MustChangePassword,
                 @PasswordChangedAt, @PasswordExpiresAt, @FailedLoginAttempts, @IsLockedOut,
                 @LockoutEndAt, @LastLoginIP, @ShiftStartTime, @ShiftEndTime,
                 @CanManageStaff, @CanManageInventory, @CanApprovePurchases, @CanViewBranchReports,
                 @CanOverridePrices, @CanVoidTransactions, @CanCloseRegister, @CanApproveExpenses,
                 @Notes, @CreatedBy, @UpdatedBy);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            BindManagerParameters(cmd, manager);
            cmd.ExecuteNonQuery();
            manager.ManagerID = manager.ManagerID.Trim().ToUpperInvariant();
        }

        private static void BindManagerParameters(NpgsqlCommand cmd, Manager manager)
        {
            cmd.Parameters.AddWithValue("@ManagerID", manager.ManagerID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@UserID", manager.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Designation", UserController.DbNullIfWhiteSpace(manager.Designation));
            cmd.Parameters.AddWithValue("@Department", UserController.DbNullIfWhiteSpace(manager.Department));
            cmd.Parameters.AddWithValue("@NationalID", UserController.DbNullIfWhiteSpace(manager.NationalID));
            cmd.Parameters.AddWithValue("@EmploymentType", string.IsNullOrWhiteSpace(manager.EmploymentType) ? "Full-Time" : manager.EmploymentType.Trim());
            cmd.Parameters.AddWithValue("@MonthlySalary", manager.MonthlySalary);
            cmd.Parameters.AddWithValue("@EmergencyContactName", UserController.DbNullIfWhiteSpace(manager.EmergencyContactName));
            cmd.Parameters.AddWithValue("@EmergencyContactPhone", UserController.DbNullIfWhiteSpace(manager.EmergencyContactPhone));
            cmd.Parameters.AddWithValue("@JoiningDate", manager.JoiningDate.HasValue ? manager.JoiningDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TerminationDate", manager.TerminationDate.HasValue ? manager.TerminationDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ReportsToAdminID", string.IsNullOrWhiteSpace(manager.ReportsToAdminID) ? DBNull.Value : manager.ReportsToAdminID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@MaxDiscountPercent", manager.MaxDiscountPercent);
            cmd.Parameters.AddWithValue("@MaxRefundApprovalAmount", manager.MaxRefundApprovalAmount);
            cmd.Parameters.AddWithValue("@MaxPurchaseApprovalAmount", manager.MaxPurchaseApprovalAmount);
            cmd.Parameters.AddWithValue("@MaxExpenseApprovalAmount", manager.MaxExpenseApprovalAmount);
            cmd.Parameters.AddWithValue("@MaxCashDrawerVariance", manager.MaxCashDrawerVariance);
            cmd.Parameters.AddWithValue("@TwoFactorEnabled", manager.TwoFactorEnabled);
            cmd.Parameters.AddWithValue("@TwoFactorMethod", string.IsNullOrWhiteSpace(manager.TwoFactorMethod) ? "None" : manager.TwoFactorMethod.Trim());
            cmd.Parameters.AddWithValue("@PinHash", UserController.DbNullIfWhiteSpace(manager.PinHash));
            cmd.Parameters.AddWithValue("@MustChangePassword", manager.MustChangePassword);
            cmd.Parameters.AddWithValue("@PasswordChangedAt", manager.PasswordChangedAt.HasValue ? manager.PasswordChangedAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordExpiresAt", manager.PasswordExpiresAt.HasValue ? manager.PasswordExpiresAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@FailedLoginAttempts", manager.FailedLoginAttempts);
            cmd.Parameters.AddWithValue("@IsLockedOut", manager.IsLockedOut);
            cmd.Parameters.AddWithValue("@LockoutEndAt", manager.LockoutEndAt.HasValue ? manager.LockoutEndAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLoginIP", UserController.DbNullIfWhiteSpace(manager.LastLoginIP));
            cmd.Parameters.AddWithValue("@ShiftStartTime", manager.ShiftStartTime.HasValue ? manager.ShiftStartTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ShiftEndTime", manager.ShiftEndTime.HasValue ? manager.ShiftEndTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CanManageStaff", manager.CanManageStaff);
            cmd.Parameters.AddWithValue("@CanManageInventory", manager.CanManageInventory);
            cmd.Parameters.AddWithValue("@CanApprovePurchases", manager.CanApprovePurchases);
            cmd.Parameters.AddWithValue("@CanViewBranchReports", manager.CanViewBranchReports);
            cmd.Parameters.AddWithValue("@CanOverridePrices", manager.CanOverridePrices);
            cmd.Parameters.AddWithValue("@CanVoidTransactions", manager.CanVoidTransactions);
            cmd.Parameters.AddWithValue("@CanCloseRegister", manager.CanCloseRegister);
            cmd.Parameters.AddWithValue("@CanApproveExpenses", manager.CanApproveExpenses);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(manager.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(manager.CreatedBy) ? "System" : manager.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(manager.UpdatedBy) ? "System" : manager.UpdatedBy.Trim());
        }

        private static void ReplaceSupervisedBranches(string managerID, IEnumerable<string>? branchIDs, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            string normalizedManagerID = managerID.Trim().ToUpperInvariant();

            const string deleteQuery = @"DELETE FROM ""ManagerBranches"" WHERE LOWER(""ManagerID"") = LOWER(@ManagerID);";
            using (var delCmd = new NpgsqlCommand(deleteQuery, conn, tx))
            {
                delCmd.Parameters.AddWithValue("@ManagerID", normalizedManagerID);
                delCmd.ExecuteNonQuery();
            }

            if (branchIDs == null)
                return;

            var distinctBranches = branchIDs
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim().ToUpperInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase);

            const string insertQuery = @"
                INSERT INTO ""ManagerBranches"" (""ManagerID"", ""BranchID"")
                VALUES (@ManagerID, @BranchID)
                ON CONFLICT DO NOTHING;";

            foreach (string branchID in distinctBranches)
            {
                using var insCmd = new NpgsqlCommand(insertQuery, conn, tx);
                insCmd.Parameters.AddWithValue("@ManagerID", normalizedManagerID);
                insCmd.Parameters.AddWithValue("@BranchID", branchID);
                insCmd.ExecuteNonQuery();
            }
        }

        public static bool UpdateManager(Manager manager, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateManager(manager, out errorMessage, requirePasswordHash: updatePassword, validateFutureExpiry: false))
                return false;

            string normalizedManagerID = manager.ManagerID.Trim().ToUpperInvariant();
            string normalizedUserID = manager.UserID.Trim().ToUpperInvariant();

            if (UserController.IsUsernameExists(manager.Username, excludeUserID: normalizedUserID))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(manager.Email, excludeUserID: normalizedUserID))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(manager.PhoneNumber, excludeUserID: normalizedUserID))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.NationalID) &&
                IsNationalIDExists(manager.NationalID, excludeManagerID: normalizedManagerID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(manager.ReportsToAdminID) &&
                !AdminController.IsAdminIDExists(manager.ReportsToAdminID))
            {
                errorMessage = "Selected Reports-To Admin does not exist.";
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(manager.PinHash) && !PinHasher.IsHashed(manager.PinHash))
                    manager.PinHash = PinHasher.HashPin(manager.PinHash);

                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.UpdateUser(manager, conn, tx, updatePassword);

                const string query = @"
                    UPDATE ""Managers""
                    SET ""Designation""                 = @Designation,
                        ""Department""                  = @Department,
                        ""NationalID""                  = @NationalID,
                        ""EmploymentType""              = @EmploymentType,
                        ""MonthlySalary""               = @MonthlySalary,
                        ""EmergencyContactName""        = @EmergencyContactName,
                        ""EmergencyContactPhone""       = @EmergencyContactPhone,
                        ""JoiningDate""                 = @JoiningDate,
                        ""TerminationDate""             = @TerminationDate,
                        ""ReportsToAdminID""            = @ReportsToAdminID,
                        ""MaxDiscountPercent""          = @MaxDiscountPercent,
                        ""MaxRefundApprovalAmount""     = @MaxRefundApprovalAmount,
                        ""MaxPurchaseApprovalAmount""   = @MaxPurchaseApprovalAmount,
                        ""MaxExpenseApprovalAmount""    = @MaxExpenseApprovalAmount,
                        ""MaxCashDrawerVariance""       = @MaxCashDrawerVariance,
                        ""TwoFactorEnabled""            = @TwoFactorEnabled,
                        ""TwoFactorMethod""             = @TwoFactorMethod,
                        ""PinHash""                     = COALESCE(@PinHash, ""PinHash""),
                        ""MustChangePassword""          = @MustChangePassword,
                        ""PasswordExpiresAt""           = @PasswordExpiresAt,
                        ""FailedLoginAttempts""         = @FailedLoginAttempts,
                        ""IsLockedOut""                 = @IsLockedOut,
                        ""LockoutEndAt""                = @LockoutEndAt,
                        ""ShiftStartTime""              = @ShiftStartTime,
                        ""ShiftEndTime""                = @ShiftEndTime,
                        ""CanManageStaff""              = @CanManageStaff,
                        ""CanManageInventory""          = @CanManageInventory,
                        ""CanApprovePurchases""         = @CanApprovePurchases,
                        ""CanViewBranchReports""        = @CanViewBranchReports,
                        ""CanOverridePrices""           = @CanOverridePrices,
                        ""CanVoidTransactions""         = @CanVoidTransactions,
                        ""CanCloseRegister""            = @CanCloseRegister,
                        ""CanApproveExpenses""          = @CanApproveExpenses,
                        ""Notes""                       = @Notes,
                        ""UpdatedBy""                   = @UpdatedBy
                    WHERE LOWER(""ManagerID"") = LOWER(@ManagerID);";

                using var cmd = new NpgsqlCommand(query, conn, tx);
                BindManagerParameters(cmd, manager);
                int rows = cmd.ExecuteNonQuery();

                ReplaceSupervisedBranches(normalizedManagerID, manager.SupervisedBranchIDs, conn, tx);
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

        public static bool DeleteManager(string managerID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(managerID))
            {
                errorMessage = "Manager ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string? userID = null;
                const string findQuery = @"SELECT ""UserID"" FROM ""Managers"" WHERE LOWER(""ManagerID"") = LOWER(@ManagerID) LIMIT 1;";
                using (var findCmd = new NpgsqlCommand(findQuery, conn, tx))
                {
                    findCmd.Parameters.AddWithValue("@ManagerID", managerID.Trim());
                    object? val = findCmd.ExecuteScalar();
                    userID = val as string;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    tx.Rollback();
                    errorMessage = "Manager record not found.";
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
                errorMessage = "Cannot delete this manager because operational records reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllManagerColumns = @"
            m.""ManagerID"", m.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"", u.""Username"", u.""PasswordHash"",
            u.""RoleID"", u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            COALESCE(u.""SubRoleID"", ''), u.""RoleName"",
            u.""LastLogin"", u.""LastLogout"",
            m.""CreatedBy"", u.""CreatedAt"", m.""UpdatedBy"", u.""UpdatedAt"",
            m.""Designation"", m.""Department"", m.""NationalID"",
            m.""EmploymentType"", m.""MonthlySalary"",
            m.""EmergencyContactName"", m.""EmergencyContactPhone"", m.""JoiningDate"", m.""TerminationDate"",
            COALESCE(m.""ReportsToAdminID"", ''),
            m.""MaxDiscountPercent"", m.""MaxRefundApprovalAmount"", m.""MaxPurchaseApprovalAmount"",
            m.""MaxExpenseApprovalAmount"", m.""MaxCashDrawerVariance"",
            m.""TwoFactorEnabled"", m.""TwoFactorMethod"", m.""PinHash"",
            m.""MustChangePassword"", m.""PasswordChangedAt"", m.""PasswordExpiresAt"",
            m.""FailedLoginAttempts"", m.""IsLockedOut"", m.""LockoutEndAt"",
            m.""LastLoginIP"", m.""ShiftStartTime"", m.""ShiftEndTime"",
            m.""CanManageStaff"", m.""CanManageInventory"", m.""CanApprovePurchases"",
            m.""CanViewBranchReports"", m.""CanOverridePrices"", m.""CanVoidTransactions"",
            m.""CanCloseRegister"", m.""CanApproveExpenses"", m.""Notes""";

        private static Manager ReadManager(NpgsqlDataReader reader)
        {
            return new Manager(
                managerID: reader.GetString(0),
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
                lastLogin: reader.IsDBNull(20) ? null : reader.GetDateTime(20),
                lastLogout: reader.IsDBNull(21) ? null : reader.GetDateTime(21),
                createdBy: reader.IsDBNull(22) ? string.Empty : reader.GetString(22),
                createdAt: reader.IsDBNull(23) ? DateTime.Now : reader.GetDateTime(23),
                updatedBy: reader.IsDBNull(24) ? string.Empty : reader.GetString(24),
                updatedAt: reader.IsDBNull(25) ? DateTime.Now : reader.GetDateTime(25),
                designation: reader.IsDBNull(26) ? string.Empty : reader.GetString(26),
                department: reader.IsDBNull(27) ? string.Empty : reader.GetString(27),
                nationalID: reader.IsDBNull(28) ? string.Empty : reader.GetString(28),
                employmentType: reader.IsDBNull(29) ? "Full-Time" : reader.GetString(29),
                monthlySalary: reader.IsDBNull(30) ? 0m : reader.GetDecimal(30),
                emergencyContactName: reader.IsDBNull(31) ? string.Empty : reader.GetString(31),
                emergencyContactPhone: reader.IsDBNull(32) ? string.Empty : reader.GetString(32),
                joiningDate: reader.IsDBNull(33) ? null : reader.GetDateTime(33),
                terminationDate: reader.IsDBNull(34) ? null : reader.GetDateTime(34),
                reportsToAdminID: reader.IsDBNull(35) ? string.Empty : reader.GetString(35),
                maxDiscountPercent: reader.IsDBNull(36) ? 0m : reader.GetDecimal(36),
                maxRefundApprovalAmount: reader.IsDBNull(37) ? 0m : reader.GetDecimal(37),
                maxPurchaseApprovalAmount: reader.IsDBNull(38) ? 0m : reader.GetDecimal(38),
                maxExpenseApprovalAmount: reader.IsDBNull(39) ? 0m : reader.GetDecimal(39),
                maxCashDrawerVariance: reader.IsDBNull(40) ? 0m : reader.GetDecimal(40),
                twoFactorEnabled: reader.GetBoolean(41),
                twoFactorMethod: reader.IsDBNull(42) ? "None" : reader.GetString(42),
                pinHash: reader.IsDBNull(43) ? string.Empty : reader.GetString(43),
                mustChangePassword: reader.GetBoolean(44),
                passwordChangedAt: reader.IsDBNull(45) ? null : reader.GetDateTime(45),
                passwordExpiresAt: reader.IsDBNull(46) ? null : reader.GetDateTime(46),
                failedLoginAttempts: reader.IsDBNull(47) ? 0 : reader.GetInt32(47),
                isLockedOut: reader.GetBoolean(48),
                lockoutEndAt: reader.IsDBNull(49) ? null : reader.GetDateTime(49),
                lastLoginIP: reader.IsDBNull(50) ? string.Empty : reader.GetString(50),
                shiftStartTime: reader.IsDBNull(51) ? null : reader.GetFieldValue<TimeSpan>(51),
                shiftEndTime: reader.IsDBNull(52) ? null : reader.GetFieldValue<TimeSpan>(52),
                canManageStaff: reader.GetBoolean(53),
                canManageInventory: reader.GetBoolean(54),
                canApprovePurchases: reader.GetBoolean(55),
                canViewBranchReports: reader.GetBoolean(56),
                canOverridePrices: reader.GetBoolean(57),
                canVoidTransactions: reader.GetBoolean(58),
                canCloseRegister: reader.GetBoolean(59),
                canApproveExpenses: reader.GetBoolean(60),
                notes: reader.IsDBNull(61) ? string.Empty : reader.GetString(61)
            );
        }

        private static Dictionary<string, List<string>> LoadAllSupervisedBranches(NpgsqlConnection conn)
        {
            var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            const string query = @"SELECT ""ManagerID"", ""BranchID"" FROM ""ManagerBranches"";";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string managerId = reader.GetString(0);
                string branchId = reader.GetString(1);
                if (!map.TryGetValue(managerId, out List<string>? branches))
                {
                    branches = new List<string>();
                    map[managerId] = branches;
                }
                branches.Add(branchId);
            }
            return map;
        }

        public static List<Manager> GetAllManagers(bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<Manager>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string whereClause = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllManagerColumns}
                    FROM ""Managers"" m
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(m.""UserID"")
                    {whereClause}
                    ORDER BY u.""CreatedAt"" DESC, m.""ManagerID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadManager(reader));
                }

                FinalizeLoadedManagers(list, conn);
            }
            catch
            {
            }

            return list;
        }

        public static Manager? GetManagerById(string managerID)
        {
            if (string.IsNullOrWhiteSpace(managerID))
                return null;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllManagerColumns}
                    FROM ""Managers"" m
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(m.""UserID"")
                    WHERE LOWER(m.""ManagerID"") = LOWER(@ManagerID)
                    LIMIT 1;";

                Manager? manager = null;
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ManagerID", managerID.Trim());
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                        manager = ReadManager(reader);
                }

                if (manager != null)
                    FinalizeLoadedManagers(new[] { manager }, conn);

                return manager;
            }
            catch
            {
                return null;
            }
        }

        public static List<Manager> SearchManagers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllManagers();

            EnsureTablesCreated();
            var list = new List<Manager>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllManagerColumns}
                    FROM ""Managers"" m
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(m.""UserID"")
                    WHERE m.""ManagerID"" ILIKE @kw
                       OR m.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""PhoneNumber"" ILIKE @kw
                       OR COALESCE(m.""Designation"", '') ILIKE @kw
                       OR COALESCE(m.""Department"", '') ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, m.""ManagerID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        list.Add(ReadManager(reader));
                }

                FinalizeLoadedManagers(list, conn);
            }
            catch
            {
            }

            return list;
        }

        private static void FinalizeLoadedManagers(IEnumerable<Manager> managers, NpgsqlConnection conn)
        {
            List<Manager> managerList = managers.ToList();
            if (managerList.Count == 0)
                return;

            Dictionary<string, List<string>> branchMap = LoadAllSupervisedBranches(conn);
            Dictionary<string, Role> roleMap = RoleController.GetAllRoles()
                .ToDictionary(r => r.RoleID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, SubRole> subRoleMap = RoleController.GetAllSubRoles()
                .ToDictionary(sr => sr.SubRoleID, StringComparer.OrdinalIgnoreCase);

            foreach (Manager manager in managerList)
            {
                if (branchMap.TryGetValue(manager.ManagerID, out List<string>? branches))
                    manager.SupervisedBranchIDs = branches;
                if (!string.IsNullOrWhiteSpace(manager.RoleID) && roleMap.TryGetValue(manager.RoleID, out Role? role))
                    manager.AssignedRole = role;
                if (!string.IsNullOrWhiteSpace(manager.SubRoleID) && subRoleMap.TryGetValue(manager.SubRoleID, out SubRole? subRole))
                    manager.AssignedSubRole = subRole;
            }
        }

        public static bool VerifyOverridePin(Manager? manager, string pin)
        {
            if (manager == null || !manager.IsActive || manager.IsCurrentlyLockedOut())
                return false;

            return PinHasher.VerifyPin(pin, manager.PinHash);
        }

        public static bool IsManagerIDExists(string managerID)
        {
            if (string.IsNullOrWhiteSpace(managerID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT COUNT(*) FROM ""Managers"" WHERE LOWER(""ManagerID"") = LOWER(@ManagerID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ManagerID", managerID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNationalIDExists(string nationalID, string? excludeManagerID = null)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeManagerID)
                    ? @"SELECT COUNT(*) FROM ""Managers"" WHERE LOWER(""NationalID"") = LOWER(@NationalID);"
                    : @"SELECT COUNT(*) FROM ""Managers"" WHERE LOWER(""NationalID"") = LOWER(@NationalID) AND LOWER(""ManagerID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeManagerID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeManagerID.Trim());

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
                    if (c.Contains("ManagerID", StringComparison.OrdinalIgnoreCase) || c.Contains("Managers_pkey", StringComparison.OrdinalIgnoreCase))
                        return "Manager ID already exists.";
                }
            }

            return UserController.MapPostgresError(pex);
        }
    }
}
