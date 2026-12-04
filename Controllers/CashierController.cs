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
    public static class CashierController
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
            ManagerController.EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Cashiers"" (
                        ""CashierID""                VARCHAR(50)   PRIMARY KEY,
                        ""UserID""                   VARCHAR(50)   NOT NULL UNIQUE REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Designation""              VARCHAR(100)  NULL,
                        ""Department""               VARCHAR(100)  NULL,
                        ""NationalID""               VARCHAR(50)   NULL,
                        ""EmploymentType""           VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
                        ""MonthlySalary""            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""HourlyRate""               NUMERIC(10,2) NOT NULL DEFAULT 0.00,
                        ""EmergencyContactName""     VARCHAR(150)  NULL,
                        ""EmergencyContactPhone""    VARCHAR(25)   NULL,
                        ""JoiningDate""              DATE          NULL,
                        ""TerminationDate""          DATE          NULL,
                        ""ReportsToManagerID""       VARCHAR(50)   NULL REFERENCES ""Managers"" (""ManagerID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""AssignedTerminalCode""     VARCHAR(50)   NULL,
                        ""OpeningFloatAmount""       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxDiscountPercent""       NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
                        ""MaxRefundAmount""          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxCashTransactionAmount"" NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""TwoFactorEnabled""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TwoFactorMethod""          VARCHAR(30)   NOT NULL DEFAULT 'None',
                        ""PinHash""                  VARCHAR(255)  NULL,
                        ""MustChangePassword""       BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""PasswordChangedAt""        TIMESTAMP     NULL,
                        ""PasswordExpiresAt""        TIMESTAMP     NULL,
                        ""FailedLoginAttempts""      INTEGER       NOT NULL DEFAULT 0,
                        ""IsLockedOut""              BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""LockoutEndAt""             TIMESTAMP     NULL,
                        ""LastLoginIP""              VARCHAR(64)   NULL,
                        ""ShiftStartTime""           TIME          NULL,
                        ""ShiftEndTime""             TIME          NULL,
                        ""CanProcessSales""          BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanProcessReturns""        BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanApplyDiscounts""        BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanVoidTransactions""      BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanOpenCashDrawer""        BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanCloseRegister""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageStock""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageCustomers""       BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""Notes""                    TEXT          NULL,
                        ""CreatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System'
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Cashiers_CashierID_Lower""
                        ON ""Cashiers"" (LOWER(""CashierID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Cashiers_UserID_Lower""
                        ON ""Cashiers"" (LOWER(""UserID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Cashiers_NationalID_Lower""
                        ON ""Cashiers"" (LOWER(""NationalID""))
                        WHERE ""NationalID"" IS NOT NULL;";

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

        public static bool IsValidTerminalCode(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^[A-Za-z0-9\-_]{2,50}$");

        public static bool IsValidPin(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^\d{4,12}$");

        private static bool IsRestrictedHigherRoleName(string? roleName) =>
            string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Super Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Manager", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Validates all <see cref="User"/> and <see cref="Cashier"/> fields before persistence.
        /// </summary>
        public static bool ValidateCashier(
            Cashier? cashier,
            out string errorMessage,
            bool requirePasswordHash = true,
            bool validateFutureExpiry = true)
        {
            errorMessage = string.Empty;
            if (cashier == null)
            {
                errorMessage = "Cashier data cannot be null.";
                return false;
            }

            if (!UserController.ValidateUser(cashier, out errorMessage, requirePasswordHash))
                return false;

            if (!UserController.IsValidID(cashier.CashierID))
            {
                errorMessage = "Cashier ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!UserController.IsValidID(cashier.SubRoleID))
            {
                errorMessage = "Valid Sub-Role is required for a Cashier.";
                return false;
            }

            if (IsRestrictedHigherRoleName(cashier.RoleName))
            {
                errorMessage = "Cashiers cannot be assigned an Admin or Manager role.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.Designation) && cashier.Designation.Trim().Length > 100)
            {
                errorMessage = "Designation cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.Department) && cashier.Department.Trim().Length > 100)
            {
                errorMessage = "Department cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.NationalID) && !IsValidNationalID(cashier.NationalID))
            {
                errorMessage = "National ID must be 5-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            string employmentType = string.IsNullOrWhiteSpace(cashier.EmploymentType) ? "Full-Time" : cashier.EmploymentType.Trim();
            if (!AllowedEmploymentTypes.Contains(employmentType))
            {
                errorMessage = "Invalid Employment Type.";
                return false;
            }

            if (cashier.MonthlySalary < 0m || cashier.HourlyRate < 0m)
            {
                errorMessage = "Salary and hourly rate cannot be negative.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.EmergencyContactName) &&
                !UserController.IsValidFullName(cashier.EmergencyContactName))
            {
                errorMessage = "Emergency Contact Name must be 2-150 valid name characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.EmergencyContactPhone) &&
                !UserController.IsValidPhoneNumber(cashier.EmergencyContactPhone))
            {
                errorMessage = "Please provide a valid Emergency Contact Phone (7-15 digits).";
                return false;
            }

            if (cashier.JoiningDate.HasValue && cashier.TerminationDate.HasValue &&
                cashier.TerminationDate.Value.Date < cashier.JoiningDate.Value.Date)
            {
                errorMessage = "Termination Date cannot be before Joining Date.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.ReportsToManagerID) && !UserController.IsValidID(cashier.ReportsToManagerID))
            {
                errorMessage = "Invalid Reports-To Manager ID.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.AssignedTerminalCode) && !IsValidTerminalCode(cashier.AssignedTerminalCode))
            {
                errorMessage = "Terminal Code must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (cashier.MaxDiscountPercent < 0m || cashier.MaxDiscountPercent > 100m)
            {
                errorMessage = "Max Discount (%) must be between 0 and 100.";
                return false;
            }

            if (cashier.OpeningFloatAmount < 0m ||
                cashier.MaxRefundAmount < 0m ||
                cashier.MaxCashTransactionAmount < 0m)
            {
                errorMessage = "Opening float and POS transaction limits cannot be negative.";
                return false;
            }

            string twoFactorMethod = string.IsNullOrWhiteSpace(cashier.TwoFactorMethod) ? "None" : cashier.TwoFactorMethod.Trim();
            if (!AllowedTwoFactorMethods.Contains(twoFactorMethod))
            {
                errorMessage = "Invalid 2FA Method.";
                return false;
            }

            if (cashier.TwoFactorEnabled && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Please select a valid 2FA Method (Email, SMS, or Authenticator) when Two-Factor Auth is enabled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.PinHash) &&
                !PinHasher.IsHashed(cashier.PinHash) &&
                !IsValidPin(cashier.PinHash))
            {
                errorMessage = "POS Quick PIN must be 4-12 digits.";
                return false;
            }

            if (validateFutureExpiry && cashier.PasswordExpiresAt.HasValue && cashier.PasswordExpiresAt.Value.Date <= DateTime.Today)
            {
                errorMessage = "Password expiration date must be in the future.";
                return false;
            }

            if (cashier.ShiftStartTime.HasValue != cashier.ShiftEndTime.HasValue)
            {
                errorMessage = "Both Shift Start and Shift End times must be provided together.";
                return false;
            }

            if (cashier.ShiftStartTime.HasValue && cashier.ShiftEndTime.HasValue &&
                cashier.ShiftStartTime.Value == cashier.ShiftEndTime.Value)
            {
                errorMessage = "Shift Start and Shift End times cannot be identical.";
                return false;
            }

            return true;
        }

        public static bool AddCashier(Cashier cashier, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateCashier(cashier, out errorMessage, requirePasswordHash: true, validateFutureExpiry: true))
                return false;

            if (IsCashierIDExists(cashier.CashierID))
            {
                errorMessage = "Cashier ID already exists.";
                return false;
            }

            if (UserController.IsUserIDExists(cashier.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (UserController.IsUsernameExists(cashier.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(cashier.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(cashier.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.NationalID) && IsNationalIDExists(cashier.NationalID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.ReportsToManagerID) &&
                !ManagerController.IsManagerIDExists(cashier.ReportsToManagerID))
            {
                errorMessage = "Selected Reports-To Manager does not exist.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.InsertUser(cashier, conn, tx);
                InsertCashierRow(cashier, conn, tx);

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

        private static void InsertCashierRow(Cashier cashier, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            if (!string.IsNullOrWhiteSpace(cashier.PinHash) && !PinHasher.IsHashed(cashier.PinHash))
                cashier.PinHash = PinHasher.HashPin(cashier.PinHash);

            const string query = @"
                INSERT INTO ""Cashiers""
                (""CashierID"", ""UserID"", ""Designation"", ""Department"", ""NationalID"",
                 ""EmploymentType"", ""MonthlySalary"", ""HourlyRate"",
                 ""EmergencyContactName"", ""EmergencyContactPhone"", ""JoiningDate"", ""TerminationDate"",
                 ""ReportsToManagerID"", ""AssignedTerminalCode"",
                 ""OpeningFloatAmount"", ""MaxDiscountPercent"", ""MaxRefundAmount"", ""MaxCashTransactionAmount"",
                 ""TwoFactorEnabled"", ""TwoFactorMethod"", ""PinHash"", ""MustChangePassword"",
                 ""PasswordChangedAt"", ""PasswordExpiresAt"", ""FailedLoginAttempts"", ""IsLockedOut"",
                 ""LockoutEndAt"", ""LastLoginIP"", ""ShiftStartTime"", ""ShiftEndTime"",
                 ""CanProcessSales"", ""CanProcessReturns"", ""CanApplyDiscounts"", ""CanVoidTransactions"",
                 ""CanOpenCashDrawer"", ""CanCloseRegister"", ""CanManageStock"", ""CanManageCustomers"",
                 ""Notes"", ""CreatedBy"", ""UpdatedBy"")
                VALUES
                (@CashierID, @UserID, @Designation, @Department, @NationalID,
                 @EmploymentType, @MonthlySalary, @HourlyRate,
                 @EmergencyContactName, @EmergencyContactPhone, @JoiningDate, @TerminationDate,
                 @ReportsToManagerID, @AssignedTerminalCode,
                 @OpeningFloatAmount, @MaxDiscountPercent, @MaxRefundAmount, @MaxCashTransactionAmount,
                 @TwoFactorEnabled, @TwoFactorMethod, @PinHash, @MustChangePassword,
                 @PasswordChangedAt, @PasswordExpiresAt, @FailedLoginAttempts, @IsLockedOut,
                 @LockoutEndAt, @LastLoginIP, @ShiftStartTime, @ShiftEndTime,
                 @CanProcessSales, @CanProcessReturns, @CanApplyDiscounts, @CanVoidTransactions,
                 @CanOpenCashDrawer, @CanCloseRegister, @CanManageStock, @CanManageCustomers,
                 @Notes, @CreatedBy, @UpdatedBy);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            BindCashierParameters(cmd, cashier);
            cmd.ExecuteNonQuery();
            cashier.CashierID = cashier.CashierID.Trim().ToUpperInvariant();
        }

        private static void BindCashierParameters(NpgsqlCommand cmd, Cashier cashier)
        {
            cmd.Parameters.AddWithValue("@CashierID", cashier.CashierID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@UserID", cashier.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Designation", UserController.DbNullIfWhiteSpace(cashier.Designation));
            cmd.Parameters.AddWithValue("@Department", UserController.DbNullIfWhiteSpace(cashier.Department));
            cmd.Parameters.AddWithValue("@NationalID", UserController.DbNullIfWhiteSpace(cashier.NationalID));
            cmd.Parameters.AddWithValue("@EmploymentType", string.IsNullOrWhiteSpace(cashier.EmploymentType) ? "Full-Time" : cashier.EmploymentType.Trim());
            cmd.Parameters.AddWithValue("@MonthlySalary", cashier.MonthlySalary);
            cmd.Parameters.AddWithValue("@HourlyRate", cashier.HourlyRate);
            cmd.Parameters.AddWithValue("@EmergencyContactName", UserController.DbNullIfWhiteSpace(cashier.EmergencyContactName));
            cmd.Parameters.AddWithValue("@EmergencyContactPhone", UserController.DbNullIfWhiteSpace(cashier.EmergencyContactPhone));
            cmd.Parameters.AddWithValue("@JoiningDate", cashier.JoiningDate.HasValue ? cashier.JoiningDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TerminationDate", cashier.TerminationDate.HasValue ? cashier.TerminationDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ReportsToManagerID", string.IsNullOrWhiteSpace(cashier.ReportsToManagerID) ? DBNull.Value : cashier.ReportsToManagerID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@AssignedTerminalCode", string.IsNullOrWhiteSpace(cashier.AssignedTerminalCode) ? DBNull.Value : cashier.AssignedTerminalCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@OpeningFloatAmount", cashier.OpeningFloatAmount);
            cmd.Parameters.AddWithValue("@MaxDiscountPercent", cashier.MaxDiscountPercent);
            cmd.Parameters.AddWithValue("@MaxRefundAmount", cashier.MaxRefundAmount);
            cmd.Parameters.AddWithValue("@MaxCashTransactionAmount", cashier.MaxCashTransactionAmount);
            cmd.Parameters.AddWithValue("@TwoFactorEnabled", cashier.TwoFactorEnabled);
            cmd.Parameters.AddWithValue("@TwoFactorMethod", string.IsNullOrWhiteSpace(cashier.TwoFactorMethod) ? "None" : cashier.TwoFactorMethod.Trim());
            cmd.Parameters.AddWithValue("@PinHash", UserController.DbNullIfWhiteSpace(cashier.PinHash));
            cmd.Parameters.AddWithValue("@MustChangePassword", cashier.MustChangePassword);
            cmd.Parameters.AddWithValue("@PasswordChangedAt", cashier.PasswordChangedAt.HasValue ? cashier.PasswordChangedAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordExpiresAt", cashier.PasswordExpiresAt.HasValue ? cashier.PasswordExpiresAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@FailedLoginAttempts", cashier.FailedLoginAttempts);
            cmd.Parameters.AddWithValue("@IsLockedOut", cashier.IsLockedOut);
            cmd.Parameters.AddWithValue("@LockoutEndAt", cashier.LockoutEndAt.HasValue ? cashier.LockoutEndAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLoginIP", UserController.DbNullIfWhiteSpace(cashier.LastLoginIP));
            cmd.Parameters.AddWithValue("@ShiftStartTime", cashier.ShiftStartTime.HasValue ? cashier.ShiftStartTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ShiftEndTime", cashier.ShiftEndTime.HasValue ? cashier.ShiftEndTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CanProcessSales", cashier.CanProcessSales);
            cmd.Parameters.AddWithValue("@CanProcessReturns", cashier.CanProcessReturns);
            cmd.Parameters.AddWithValue("@CanApplyDiscounts", cashier.CanApplyDiscounts);
            cmd.Parameters.AddWithValue("@CanVoidTransactions", cashier.CanVoidTransactions);
            cmd.Parameters.AddWithValue("@CanOpenCashDrawer", cashier.CanOpenCashDrawer);
            cmd.Parameters.AddWithValue("@CanCloseRegister", cashier.CanCloseRegister);
            cmd.Parameters.AddWithValue("@CanManageStock", cashier.CanManageStock);
            cmd.Parameters.AddWithValue("@CanManageCustomers", cashier.CanManageCustomers);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(cashier.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(cashier.CreatedBy) ? "System" : cashier.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(cashier.UpdatedBy) ? "System" : cashier.UpdatedBy.Trim());
        }

        public static bool UpdateCashier(Cashier cashier, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateCashier(cashier, out errorMessage, requirePasswordHash: updatePassword, validateFutureExpiry: false))
                return false;

            string normalizedCashierID = cashier.CashierID.Trim().ToUpperInvariant();
            string normalizedUserID = cashier.UserID.Trim().ToUpperInvariant();

            if (UserController.IsUsernameExists(cashier.Username, excludeUserID: normalizedUserID))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(cashier.Email, excludeUserID: normalizedUserID))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(cashier.PhoneNumber, excludeUserID: normalizedUserID))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.NationalID) &&
                IsNationalIDExists(cashier.NationalID, excludeCashierID: normalizedCashierID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cashier.ReportsToManagerID) &&
                !ManagerController.IsManagerIDExists(cashier.ReportsToManagerID))
            {
                errorMessage = "Selected Reports-To Manager does not exist.";
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(cashier.PinHash) && !PinHasher.IsHashed(cashier.PinHash))
                    cashier.PinHash = PinHasher.HashPin(cashier.PinHash);

                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.UpdateUser(cashier, conn, tx, updatePassword);

                const string query = @"
                    UPDATE ""Cashiers""
                    SET ""Designation""              = @Designation,
                        ""Department""               = @Department,
                        ""NationalID""               = @NationalID,
                        ""EmploymentType""           = @EmploymentType,
                        ""MonthlySalary""            = @MonthlySalary,
                        ""HourlyRate""               = @HourlyRate,
                        ""EmergencyContactName""     = @EmergencyContactName,
                        ""EmergencyContactPhone""    = @EmergencyContactPhone,
                        ""JoiningDate""              = @JoiningDate,
                        ""TerminationDate""          = @TerminationDate,
                        ""ReportsToManagerID""       = @ReportsToManagerID,
                        ""AssignedTerminalCode""     = @AssignedTerminalCode,
                        ""OpeningFloatAmount""       = @OpeningFloatAmount,
                        ""MaxDiscountPercent""       = @MaxDiscountPercent,
                        ""MaxRefundAmount""          = @MaxRefundAmount,
                        ""MaxCashTransactionAmount"" = @MaxCashTransactionAmount,
                        ""TwoFactorEnabled""         = @TwoFactorEnabled,
                        ""TwoFactorMethod""          = @TwoFactorMethod,
                        ""PinHash""                  = COALESCE(@PinHash, ""PinHash""),
                        ""MustChangePassword""       = @MustChangePassword,
                        ""PasswordExpiresAt""        = @PasswordExpiresAt,
                        ""FailedLoginAttempts""      = @FailedLoginAttempts,
                        ""IsLockedOut""              = @IsLockedOut,
                        ""LockoutEndAt""             = @LockoutEndAt,
                        ""ShiftStartTime""           = @ShiftStartTime,
                        ""ShiftEndTime""             = @ShiftEndTime,
                        ""CanProcessSales""          = @CanProcessSales,
                        ""CanProcessReturns""        = @CanProcessReturns,
                        ""CanApplyDiscounts""        = @CanApplyDiscounts,
                        ""CanVoidTransactions""      = @CanVoidTransactions,
                        ""CanOpenCashDrawer""        = @CanOpenCashDrawer,
                        ""CanCloseRegister""         = @CanCloseRegister,
                        ""CanManageStock""           = @CanManageStock,
                        ""CanManageCustomers""       = @CanManageCustomers,
                        ""Notes""                    = @Notes,
                        ""UpdatedBy""                = @UpdatedBy
                    WHERE LOWER(""CashierID"") = LOWER(@CashierID);";

                using var cmd = new NpgsqlCommand(query, conn, tx);
                BindCashierParameters(cmd, cashier);
                int rows = cmd.ExecuteNonQuery();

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

        public static bool DeleteCashier(string cashierID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(cashierID))
            {
                errorMessage = "Cashier ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string? userID = null;
                const string findQuery = @"SELECT ""UserID"" FROM ""Cashiers"" WHERE LOWER(""CashierID"") = LOWER(@CashierID) LIMIT 1;";
                using (var findCmd = new NpgsqlCommand(findQuery, conn, tx))
                {
                    findCmd.Parameters.AddWithValue("@CashierID", cashierID.Trim());
                    object? val = findCmd.ExecuteScalar();
                    userID = val as string;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    tx.Rollback();
                    errorMessage = "Cashier record not found.";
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
                errorMessage = "Cannot delete this cashier because sales/register records reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllCashierColumns = @"
            c.""CashierID"", c.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"", u.""Username"", u.""PasswordHash"",
            u.""RoleID"", u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            COALESCE(u.""SubRoleID"", ''), u.""RoleName"",
            u.""LastLogin"", u.""LastLogout"",
            c.""CreatedBy"", u.""CreatedAt"", c.""UpdatedBy"", u.""UpdatedAt"",
            c.""Designation"", c.""Department"", c.""NationalID"",
            c.""EmploymentType"", c.""MonthlySalary"", c.""HourlyRate"",
            c.""EmergencyContactName"", c.""EmergencyContactPhone"", c.""JoiningDate"", c.""TerminationDate"",
            COALESCE(c.""ReportsToManagerID"", ''), COALESCE(c.""AssignedTerminalCode"", ''),
            c.""OpeningFloatAmount"", c.""MaxDiscountPercent"", c.""MaxRefundAmount"", c.""MaxCashTransactionAmount"",
            c.""TwoFactorEnabled"", c.""TwoFactorMethod"", c.""PinHash"",
            c.""MustChangePassword"", c.""PasswordChangedAt"", c.""PasswordExpiresAt"",
            c.""FailedLoginAttempts"", c.""IsLockedOut"", c.""LockoutEndAt"",
            c.""LastLoginIP"", c.""ShiftStartTime"", c.""ShiftEndTime"",
            c.""CanProcessSales"", c.""CanProcessReturns"", c.""CanApplyDiscounts"", c.""CanVoidTransactions"",
            c.""CanOpenCashDrawer"", c.""CanCloseRegister"", c.""CanManageStock"", c.""CanManageCustomers"",
            c.""Notes""";

        private static Cashier ReadCashier(NpgsqlDataReader reader)
        {
            return new Cashier(
                cashierID: reader.GetString(0),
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
                hourlyRate: reader.IsDBNull(31) ? 0m : reader.GetDecimal(31),
                emergencyContactName: reader.IsDBNull(32) ? string.Empty : reader.GetString(32),
                emergencyContactPhone: reader.IsDBNull(33) ? string.Empty : reader.GetString(33),
                joiningDate: reader.IsDBNull(34) ? null : reader.GetDateTime(34),
                terminationDate: reader.IsDBNull(35) ? null : reader.GetDateTime(35),
                reportsToManagerID: reader.IsDBNull(36) ? string.Empty : reader.GetString(36),
                assignedTerminalCode: reader.IsDBNull(37) ? string.Empty : reader.GetString(37),
                openingFloatAmount: reader.IsDBNull(38) ? 0m : reader.GetDecimal(38),
                maxDiscountPercent: reader.IsDBNull(39) ? 0m : reader.GetDecimal(39),
                maxRefundAmount: reader.IsDBNull(40) ? 0m : reader.GetDecimal(40),
                maxCashTransactionAmount: reader.IsDBNull(41) ? 0m : reader.GetDecimal(41),
                twoFactorEnabled: reader.GetBoolean(42),
                twoFactorMethod: reader.IsDBNull(43) ? "None" : reader.GetString(43),
                pinHash: reader.IsDBNull(44) ? string.Empty : reader.GetString(44),
                mustChangePassword: reader.GetBoolean(45),
                passwordChangedAt: reader.IsDBNull(46) ? null : reader.GetDateTime(46),
                passwordExpiresAt: reader.IsDBNull(47) ? null : reader.GetDateTime(47),
                failedLoginAttempts: reader.IsDBNull(48) ? 0 : reader.GetInt32(48),
                isLockedOut: reader.GetBoolean(49),
                lockoutEndAt: reader.IsDBNull(50) ? null : reader.GetDateTime(50),
                lastLoginIP: reader.IsDBNull(51) ? string.Empty : reader.GetString(51),
                shiftStartTime: reader.IsDBNull(52) ? null : reader.GetFieldValue<TimeSpan>(52),
                shiftEndTime: reader.IsDBNull(53) ? null : reader.GetFieldValue<TimeSpan>(53),
                canProcessSales: reader.GetBoolean(54),
                canProcessReturns: reader.GetBoolean(55),
                canApplyDiscounts: reader.GetBoolean(56),
                canVoidTransactions: reader.GetBoolean(57),
                canOpenCashDrawer: reader.GetBoolean(58),
                canCloseRegister: reader.GetBoolean(59),
                canManageStock: reader.GetBoolean(60),
                canManageCustomers: reader.GetBoolean(61),
                notes: reader.IsDBNull(62) ? string.Empty : reader.GetString(62)
            );
        }

        public static List<Cashier> GetAllCashiers(bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<Cashier>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string whereClause = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllCashierColumns}
                    FROM ""Cashiers"" c
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(c.""UserID"")
                    {whereClause}
                    ORDER BY u.""CreatedAt"" DESC, c.""CashierID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadCashier(reader));
                }

                FinalizeLoadedCashiers(list);
            }
            catch
            {
            }

            return list;
        }

        public static Cashier? GetCashierById(string cashierID)
        {
            if (string.IsNullOrWhiteSpace(cashierID))
                return null;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllCashierColumns}
                    FROM ""Cashiers"" c
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(c.""UserID"")
                    WHERE LOWER(c.""CashierID"") = LOWER(@CashierID)
                    LIMIT 1;";

                Cashier? cashier = null;
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CashierID", cashierID.Trim());
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                        cashier = ReadCashier(reader);
                }

                if (cashier != null)
                    FinalizeLoadedCashiers(new[] { cashier });

                return cashier;
            }
            catch
            {
                return null;
            }
        }

        public static List<Cashier> SearchCashiers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllCashiers();

            EnsureTablesCreated();
            var list = new List<Cashier>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllCashierColumns}
                    FROM ""Cashiers"" c
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(c.""UserID"")
                    WHERE c.""CashierID"" ILIKE @kw
                       OR c.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""PhoneNumber"" ILIKE @kw
                       OR COALESCE(c.""AssignedTerminalCode"", '') ILIKE @kw
                       OR COALESCE(c.""Designation"", '') ILIKE @kw
                       OR COALESCE(c.""Department"", '') ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, c.""CashierID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        list.Add(ReadCashier(reader));
                }

                FinalizeLoadedCashiers(list);
            }
            catch
            {
            }

            return list;
        }

        private static void FinalizeLoadedCashiers(IEnumerable<Cashier> cashiers)
        {
            List<Cashier> cashierList = cashiers.ToList();
            if (cashierList.Count == 0)
                return;

            Dictionary<string, Role> roleMap = RoleController.GetAllRoles()
                .ToDictionary(r => r.RoleID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, SubRole> subRoleMap = RoleController.GetAllSubRoles()
                .ToDictionary(sr => sr.SubRoleID, StringComparer.OrdinalIgnoreCase);

            foreach (Cashier cashier in cashierList)
            {
                if (!string.IsNullOrWhiteSpace(cashier.RoleID) && roleMap.TryGetValue(cashier.RoleID, out Role? role))
                    cashier.AssignedRole = role;
                if (!string.IsNullOrWhiteSpace(cashier.SubRoleID) && subRoleMap.TryGetValue(cashier.SubRoleID, out SubRole? subRole))
                    cashier.AssignedSubRole = subRole;
            }
        }

        public static bool VerifyQuickPin(Cashier? cashier, string pin)
        {
            if (cashier == null || !cashier.IsActive || cashier.IsCurrentlyLockedOut())
                return false;

            return PinHasher.VerifyPin(pin, cashier.PinHash);
        }

        public static bool IsCashierIDExists(string cashierID)
        {
            if (string.IsNullOrWhiteSpace(cashierID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT COUNT(*) FROM ""Cashiers"" WHERE LOWER(""CashierID"") = LOWER(@CashierID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CashierID", cashierID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNationalIDExists(string nationalID, string? excludeCashierID = null)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeCashierID)
                    ? @"SELECT COUNT(*) FROM ""Cashiers"" WHERE LOWER(""NationalID"") = LOWER(@NationalID);"
                    : @"SELECT COUNT(*) FROM ""Cashiers"" WHERE LOWER(""NationalID"") = LOWER(@NationalID) AND LOWER(""CashierID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeCashierID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeCashierID.Trim());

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
                    if (c.Contains("CashierID", StringComparison.OrdinalIgnoreCase) || c.Contains("Cashiers_pkey", StringComparison.OrdinalIgnoreCase))
                        return "Cashier ID already exists.";
                }
            }

            return UserController.MapPostgresError(pex);
        }
    }
}
