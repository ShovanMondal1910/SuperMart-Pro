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
    public static class AccountantController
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

        private static readonly HashSet<string> AllowedLedgerScopes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Branch Only", "Multi-Branch", "Enterprise"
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
                    CREATE TABLE IF NOT EXISTS ""Accountants"" (
                        ""AccountantID""                     VARCHAR(50)   PRIMARY KEY,
                        ""UserID""                           VARCHAR(50)   NOT NULL UNIQUE REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Designation""                      VARCHAR(100)  NULL,
                        ""Department""                       VARCHAR(100)  NULL,
                        ""NationalID""                       VARCHAR(50)   NULL,
                        ""EmploymentType""                   VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
                        ""MonthlySalary""                    NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""EmergencyContactName""             VARCHAR(150)  NULL,
                        ""EmergencyContactPhone""            VARCHAR(25)   NULL,
                        ""JoiningDate""                      DATE          NULL,
                        ""TerminationDate""                  DATE          NULL,
                        ""ReportsToAdminID""                 VARCHAR(50)   NULL REFERENCES ""Admins"" (""AdminID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""AssignedCostCenterCode""           VARCHAR(50)   NULL,
                        ""CertificationID""                  VARCHAR(80)   NULL,
                        ""FiscalLedgerScope""                VARCHAR(40)   NOT NULL DEFAULT 'Branch Only',
                        ""MaxExpenseEntryAmount""            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxJournalAdjustmentAmount""       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxSupplierPayoutAmount""          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxPettyCashReconciliationAmount"" NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""TwoFactorEnabled""                 BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TwoFactorMethod""                  VARCHAR(30)   NOT NULL DEFAULT 'None',
                        ""PinHash""                          VARCHAR(255)  NULL,
                        ""MustChangePassword""               BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""PasswordChangedAt""                TIMESTAMP     NULL,
                        ""PasswordExpiresAt""                TIMESTAMP     NULL,
                        ""FailedLoginAttempts""              INTEGER       NOT NULL DEFAULT 0,
                        ""IsLockedOut""                      BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""LockoutEndAt""                     TIMESTAMP     NULL,
                        ""LastLoginIP""                      VARCHAR(64)   NULL,
                        ""ShiftStartTime""                   TIME          NULL,
                        ""ShiftEndTime""                     TIME          NULL,
                        ""CanManageExpenses""                BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanApproveExpenses""               BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanViewBranchReports""             BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanViewReports""                   BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanExportData""                    BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanAuditCashRegisters""            BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanManageTaxCompliance""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanReconcileSuppliers""            BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""Notes""                            TEXT          NULL,
                        ""CreatedBy""                        VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedBy""                        VARCHAR(50)   NOT NULL DEFAULT 'System'
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Accountants_AccountantID_Lower""
                        ON ""Accountants"" (LOWER(""AccountantID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Accountants_UserID_Lower""
                        ON ""Accountants"" (LOWER(""UserID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Accountants_NationalID_Lower""
                        ON ""Accountants"" (LOWER(""NationalID""))
                        WHERE ""NationalID"" IS NOT NULL;

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Accountants_CertificationID_Lower""
                        ON ""Accountants"" (LOWER(""CertificationID""))
                        WHERE ""CertificationID"" IS NOT NULL;";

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

        public static bool IsValidCostCenterCode(string? value) =>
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

        public static bool ValidateAccountant(
            Accountant? accountant,
            out string errorMessage,
            bool requirePasswordHash = true,
            bool validateFutureExpiry = true)
        {
            errorMessage = string.Empty;
            if (accountant == null)
            {
                errorMessage = "Accountant data cannot be null.";
                return false;
            }

            if (!UserController.ValidateUser(accountant, out errorMessage, requirePasswordHash))
                return false;

            if (!UserController.IsValidID(accountant.AccountantID))
            {
                errorMessage = "Accountant ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!UserController.IsValidID(accountant.SubRoleID))
            {
                errorMessage = "Valid Sub-Role is required for an Accountant.";
                return false;
            }

            if (IsRestrictedHigherRoleName(accountant.RoleName))
            {
                errorMessage = "Accountant cannot be assigned an Admin or Manager role.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.Designation) && accountant.Designation.Trim().Length > 100)
            {
                errorMessage = "Designation cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.Department) && accountant.Department.Trim().Length > 100)
            {
                errorMessage = "Department cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.NationalID) && !IsValidNationalID(accountant.NationalID))
            {
                errorMessage = "National ID must be 5-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            string employmentType = string.IsNullOrWhiteSpace(accountant.EmploymentType) ? "Full-Time" : accountant.EmploymentType.Trim();
            if (!AllowedEmploymentTypes.Contains(employmentType))
            {
                errorMessage = "Invalid Employment Type.";
                return false;
            }

            if (accountant.MonthlySalary < 0m)
            {
                errorMessage = "Monthly Salary cannot be negative.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.EmergencyContactName) &&
                !UserController.IsValidFullName(accountant.EmergencyContactName))
            {
                errorMessage = "Emergency Contact Name must be 2-150 valid name characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.EmergencyContactPhone) &&
                !UserController.IsValidPhoneNumber(accountant.EmergencyContactPhone))
            {
                errorMessage = "Please provide a valid Emergency Contact Phone (7-15 digits).";
                return false;
            }

            if (accountant.JoiningDate.HasValue && accountant.TerminationDate.HasValue &&
                accountant.TerminationDate.Value.Date < accountant.JoiningDate.Value.Date)
            {
                errorMessage = "Termination Date cannot be before Joining Date.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.ReportsToAdminID) && !UserController.IsValidID(accountant.ReportsToAdminID))
            {
                errorMessage = "Invalid Reports-To Admin ID.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.AssignedCostCenterCode) && !IsValidCostCenterCode(accountant.AssignedCostCenterCode))
            {
                errorMessage = "Cost Center Code must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.CertificationID) && accountant.CertificationID.Trim().Length > 80)
            {
                errorMessage = "Certification ID cannot exceed 80 characters.";
                return false;
            }

            string ledgerScope = string.IsNullOrWhiteSpace(accountant.FiscalLedgerScope) ? "Branch Only" : accountant.FiscalLedgerScope.Trim();
            if (!AllowedLedgerScopes.Contains(ledgerScope))
            {
                errorMessage = "Invalid Fiscal Ledger Scope.";
                return false;
            }

            if (accountant.MaxExpenseEntryAmount < 0m ||
                accountant.MaxJournalAdjustmentAmount < 0m ||
                accountant.MaxSupplierPayoutAmount < 0m ||
                accountant.MaxPettyCashReconciliationAmount < 0m)
            {
                errorMessage = "Financial authority limits cannot be negative.";
                return false;
            }

            string twoFactorMethod = string.IsNullOrWhiteSpace(accountant.TwoFactorMethod) ? "None" : accountant.TwoFactorMethod.Trim();
            if (!AllowedTwoFactorMethods.Contains(twoFactorMethod))
            {
                errorMessage = "Invalid 2FA Method.";
                return false;
            }

            if (accountant.TwoFactorEnabled && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Please select a valid 2FA Method (Email, SMS, or Authenticator) when Two-Factor Auth is enabled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.PinHash) &&
                !PinHasher.IsHashed(accountant.PinHash) &&
                !IsValidPin(accountant.PinHash))
            {
                errorMessage = "Finance Approval PIN must be 4-12 digits.";
                return false;
            }

            if (accountant.PasswordChangedAt.HasValue && accountant.PasswordExpiresAt.HasValue &&
                accountant.PasswordExpiresAt.Value <= accountant.PasswordChangedAt.Value)
            {
                errorMessage = "Password expiration date must be after Password Changed timestamp.";
                return false;
            }

            if (validateFutureExpiry && accountant.PasswordExpiresAt.HasValue &&
                accountant.PasswordExpiresAt.Value <= DateTime.Now)
            {
                errorMessage = "Password expiration date must be in the future.";
                return false;
            }

            if (accountant.ShiftStartTime.HasValue != accountant.ShiftEndTime.HasValue)
            {
                errorMessage = "Please specify both Shift Start and Shift End times, or leave both blank.";
                return false;
            }

            if (accountant.ShiftStartTime.HasValue && accountant.ShiftEndTime.HasValue &&
                accountant.ShiftStartTime.Value == accountant.ShiftEndTime.Value)
            {
                errorMessage = "Shift Start and Shift End times cannot be identical.";
                return false;
            }

            return true;
        }

        private static object DbNullIfWhiteSpace(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        private static string NormalizeTwoFactorMethod(bool enabled, string? method)
        {
            if (!enabled) return "None";
            string trimmed = string.IsNullOrWhiteSpace(method) ? "None" : method.Trim();
            return AllowedTwoFactorMethods.FirstOrDefault(m => string.Equals(m, trimmed, StringComparison.OrdinalIgnoreCase)) ?? "None";
        }

        private static void BindAccountantParameters(NpgsqlCommand cmd, Accountant accountant, string normalizedPinHash)
        {
            cmd.Parameters.AddWithValue("@AccountantID", accountant.AccountantID.Trim());
            cmd.Parameters.AddWithValue("@UserID", accountant.UserID.Trim());
            cmd.Parameters.AddWithValue("@Designation", DbNullIfWhiteSpace(accountant.Designation));
            cmd.Parameters.AddWithValue("@Department", DbNullIfWhiteSpace(accountant.Department));
            cmd.Parameters.AddWithValue("@NationalID", DbNullIfWhiteSpace(accountant.NationalID));
            cmd.Parameters.AddWithValue("@EmploymentType", string.IsNullOrWhiteSpace(accountant.EmploymentType) ? "Full-Time" : accountant.EmploymentType.Trim());
            cmd.Parameters.AddWithValue("@MonthlySalary", accountant.MonthlySalary);
            cmd.Parameters.AddWithValue("@EmergencyContactName", DbNullIfWhiteSpace(accountant.EmergencyContactName));
            cmd.Parameters.AddWithValue("@EmergencyContactPhone", DbNullIfWhiteSpace(accountant.EmergencyContactPhone));
            cmd.Parameters.AddWithValue("@JoiningDate", accountant.JoiningDate.HasValue ? accountant.JoiningDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TerminationDate", accountant.TerminationDate.HasValue ? accountant.TerminationDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ReportsToAdminID", DbNullIfWhiteSpace(accountant.ReportsToAdminID));
            cmd.Parameters.AddWithValue("@AssignedCostCenterCode", DbNullIfWhiteSpace(accountant.AssignedCostCenterCode));
            cmd.Parameters.AddWithValue("@CertificationID", DbNullIfWhiteSpace(accountant.CertificationID));
            cmd.Parameters.AddWithValue("@FiscalLedgerScope", string.IsNullOrWhiteSpace(accountant.FiscalLedgerScope) ? "Branch Only" : accountant.FiscalLedgerScope.Trim());
            cmd.Parameters.AddWithValue("@MaxExpenseEntryAmount", accountant.MaxExpenseEntryAmount);
            cmd.Parameters.AddWithValue("@MaxJournalAdjustmentAmount", accountant.MaxJournalAdjustmentAmount);
            cmd.Parameters.AddWithValue("@MaxSupplierPayoutAmount", accountant.MaxSupplierPayoutAmount);
            cmd.Parameters.AddWithValue("@MaxPettyCashReconciliationAmount", accountant.MaxPettyCashReconciliationAmount);
            cmd.Parameters.AddWithValue("@TwoFactorEnabled", accountant.TwoFactorEnabled);
            cmd.Parameters.AddWithValue("@TwoFactorMethod", NormalizeTwoFactorMethod(accountant.TwoFactorEnabled, accountant.TwoFactorMethod));
            cmd.Parameters.AddWithValue("@PinHash", DbNullIfWhiteSpace(normalizedPinHash));
            cmd.Parameters.AddWithValue("@MustChangePassword", accountant.MustChangePassword);
            cmd.Parameters.AddWithValue("@PasswordChangedAt", accountant.PasswordChangedAt.HasValue ? accountant.PasswordChangedAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordExpiresAt", accountant.PasswordExpiresAt.HasValue ? accountant.PasswordExpiresAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@FailedLoginAttempts", accountant.FailedLoginAttempts);
            cmd.Parameters.AddWithValue("@IsLockedOut", accountant.IsLockedOut);
            cmd.Parameters.AddWithValue("@LockoutEndAt", accountant.LockoutEndAt.HasValue ? accountant.LockoutEndAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLoginIP", DbNullIfWhiteSpace(accountant.LastLoginIP));
            cmd.Parameters.AddWithValue("@ShiftStartTime", accountant.ShiftStartTime.HasValue ? accountant.ShiftStartTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ShiftEndTime", accountant.ShiftEndTime.HasValue ? accountant.ShiftEndTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CanManageExpenses", accountant.CanManageExpenses);
            cmd.Parameters.AddWithValue("@CanApproveExpenses", accountant.CanApproveExpenses);
            cmd.Parameters.AddWithValue("@CanViewBranchReports", accountant.CanViewBranchReports);
            cmd.Parameters.AddWithValue("@CanViewReports", accountant.CanViewReports);
            cmd.Parameters.AddWithValue("@CanExportData", accountant.CanExportData);
            cmd.Parameters.AddWithValue("@CanAuditCashRegisters", accountant.CanAuditCashRegisters);
            cmd.Parameters.AddWithValue("@CanManageTaxCompliance", accountant.CanManageTaxCompliance);
            cmd.Parameters.AddWithValue("@CanReconcileSuppliers", accountant.CanReconcileSuppliers);
            cmd.Parameters.AddWithValue("@Notes", DbNullIfWhiteSpace(accountant.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(accountant.CreatedBy) ? "System" : accountant.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(accountant.UpdatedBy) ? "System" : accountant.UpdatedBy.Trim());
        }

        public static bool AddAccountant(Accountant accountant, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateAccountant(accountant, out errorMessage, requirePasswordHash: true, validateFutureExpiry: true))
                return false;

            EnsureTablesCreated();

            if (IsAccountantIDExists(accountant.AccountantID))
            {
                errorMessage = "Accountant ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.NationalID) && IsNationalIDExists(accountant.NationalID))
            {
                errorMessage = "National ID already exists for another Accountant.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.CertificationID) && IsCertificationIDExists(accountant.CertificationID))
            {
                errorMessage = "Certification ID already exists for another Accountant.";
                return false;
            }

            if (UserController.IsUserIDExists(accountant.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (UserController.IsUsernameExists(accountant.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(accountant.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(accountant.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.ReportsToAdminID) &&
                !AdminController.IsAdminIDExists(accountant.ReportsToAdminID))
            {
                errorMessage = "Selected Reports-To Admin does not exist.";
                return false;
            }

            string normalizedPin = string.Empty;
            if (!string.IsNullOrWhiteSpace(accountant.PinHash))
            {
                normalizedPin = PinHasher.IsHashed(accountant.PinHash)
                    ? accountant.PinHash.Trim()
                    : PinHasher.HashPin(accountant.PinHash.Trim());
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.InsertUser(accountant, conn, tx);

                const string insertAccQuery = @"
                    INSERT INTO ""Accountants"" (
                        ""AccountantID"", ""UserID"", ""Designation"", ""Department"", ""NationalID"",
                        ""EmploymentType"", ""MonthlySalary"", ""EmergencyContactName"", ""EmergencyContactPhone"",
                        ""JoiningDate"", ""TerminationDate"", ""ReportsToAdminID"", ""AssignedCostCenterCode"",
                        ""CertificationID"", ""FiscalLedgerScope"",
                        ""MaxExpenseEntryAmount"", ""MaxJournalAdjustmentAmount"", ""MaxSupplierPayoutAmount"", ""MaxPettyCashReconciliationAmount"",
                        ""TwoFactorEnabled"", ""TwoFactorMethod"", ""PinHash"",
                        ""MustChangePassword"", ""PasswordChangedAt"", ""PasswordExpiresAt"",
                        ""FailedLoginAttempts"", ""IsLockedOut"", ""LockoutEndAt"",
                        ""LastLoginIP"", ""ShiftStartTime"", ""ShiftEndTime"",
                        ""CanManageExpenses"", ""CanApproveExpenses"", ""CanViewBranchReports"", ""CanViewReports"",
                        ""CanExportData"", ""CanAuditCashRegisters"", ""CanManageTaxCompliance"", ""CanReconcileSuppliers"",
                        ""Notes"", ""CreatedBy"", ""UpdatedBy""
                    ) VALUES (
                        @AccountantID, @UserID, @Designation, @Department, @NationalID,
                        @EmploymentType, @MonthlySalary, @EmergencyContactName, @EmergencyContactPhone,
                        @JoiningDate, @TerminationDate, @ReportsToAdminID, @AssignedCostCenterCode,
                        @CertificationID, @FiscalLedgerScope,
                        @MaxExpenseEntryAmount, @MaxJournalAdjustmentAmount, @MaxSupplierPayoutAmount, @MaxPettyCashReconciliationAmount,
                        @TwoFactorEnabled, @TwoFactorMethod, @PinHash,
                        @MustChangePassword, @PasswordChangedAt, @PasswordExpiresAt,
                        @FailedLoginAttempts, @IsLockedOut, @LockoutEndAt,
                        @LastLoginIP, @ShiftStartTime, @ShiftEndTime,
                        @CanManageExpenses, @CanApproveExpenses, @CanViewBranchReports, @CanViewReports,
                        @CanExportData, @CanAuditCashRegisters, @CanManageTaxCompliance, @CanReconcileSuppliers,
                        @Notes, @CreatedBy, @UpdatedBy
                    );";

                using (var cmd = new NpgsqlCommand(insertAccQuery, conn, tx))
                {
                    BindAccountantParameters(cmd, accountant, normalizedPin);
                    cmd.ExecuteNonQuery();
                }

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

        public static bool UpdateAccountant(Accountant accountant, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            if (!ValidateAccountant(accountant, out errorMessage, requirePasswordHash: updatePassword, validateFutureExpiry: false))
                return false;

            EnsureTablesCreated();

            if (!string.IsNullOrWhiteSpace(accountant.NationalID) &&
                IsNationalIDExists(accountant.NationalID, accountant.AccountantID))
            {
                errorMessage = "Another Accountant already uses this National ID.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.CertificationID) &&
                IsCertificationIDExists(accountant.CertificationID, accountant.AccountantID))
            {
                errorMessage = "Another Accountant already uses this Certification ID.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(accountant.ReportsToAdminID) &&
                !AdminController.IsAdminIDExists(accountant.ReportsToAdminID))
            {
                errorMessage = "Selected Reports-To Admin does not exist.";
                return false;
            }

            string normalizedPin = string.Empty;
            if (!string.IsNullOrWhiteSpace(accountant.PinHash))
            {
                normalizedPin = PinHasher.IsHashed(accountant.PinHash)
                    ? accountant.PinHash.Trim()
                    : PinHasher.HashPin(accountant.PinHash.Trim());
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.UpdateUser(accountant, conn, tx, updatePassword);

                const string updateAccQuery = @"
                    UPDATE ""Accountants"" SET
                        ""Designation"" = @Designation,
                        ""Department"" = @Department,
                        ""NationalID"" = @NationalID,
                        ""EmploymentType"" = @EmploymentType,
                        ""MonthlySalary"" = @MonthlySalary,
                        ""EmergencyContactName"" = @EmergencyContactName,
                        ""EmergencyContactPhone"" = @EmergencyContactPhone,
                        ""JoiningDate"" = @JoiningDate,
                        ""TerminationDate"" = @TerminationDate,
                        ""ReportsToAdminID"" = @ReportsToAdminID,
                        ""AssignedCostCenterCode"" = @AssignedCostCenterCode,
                        ""CertificationID"" = @CertificationID,
                        ""FiscalLedgerScope"" = @FiscalLedgerScope,
                        ""MaxExpenseEntryAmount"" = @MaxExpenseEntryAmount,
                        ""MaxJournalAdjustmentAmount"" = @MaxJournalAdjustmentAmount,
                        ""MaxSupplierPayoutAmount"" = @MaxSupplierPayoutAmount,
                        ""MaxPettyCashReconciliationAmount"" = @MaxPettyCashReconciliationAmount,
                        ""TwoFactorEnabled"" = @TwoFactorEnabled,
                        ""TwoFactorMethod"" = @TwoFactorMethod,
                        ""PinHash"" = COALESCE(NULLIF(@PinHash, ''), ""PinHash""),
                        ""MustChangePassword"" = @MustChangePassword,
                        ""PasswordChangedAt"" = @PasswordChangedAt,
                        ""PasswordExpiresAt"" = @PasswordExpiresAt,
                        ""FailedLoginAttempts"" = @FailedLoginAttempts,
                        ""IsLockedOut"" = @IsLockedOut,
                        ""LockoutEndAt"" = @LockoutEndAt,
                        ""LastLoginIP"" = @LastLoginIP,
                        ""ShiftStartTime"" = @ShiftStartTime,
                        ""ShiftEndTime"" = @ShiftEndTime,
                        ""CanManageExpenses"" = @CanManageExpenses,
                        ""CanApproveExpenses"" = @CanApproveExpenses,
                        ""CanViewBranchReports"" = @CanViewBranchReports,
                        ""CanViewReports"" = @CanViewReports,
                        ""CanExportData"" = @CanExportData,
                        ""CanAuditCashRegisters"" = @CanAuditCashRegisters,
                        ""CanManageTaxCompliance"" = @CanManageTaxCompliance,
                        ""CanReconcileSuppliers"" = @CanReconcileSuppliers,
                        ""Notes"" = @Notes,
                        ""UpdatedBy"" = @UpdatedBy
                    WHERE LOWER(""AccountantID"") = LOWER(@AccountantID);";

                using (var aCmd = new NpgsqlCommand(updateAccQuery, conn, tx))
                {
                    BindAccountantParameters(aCmd, accountant, normalizedPin);
                    int updated = aCmd.ExecuteNonQuery();
                    if (updated <= 0)
                    {
                        tx.Rollback();
                        errorMessage = "Accountant record not found.";
                        return false;
                    }
                }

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

        public static bool DeleteAccountant(string accountantID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(accountantID))
            {
                errorMessage = "Accountant ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string? userID = null;
                const string findQuery = @"SELECT ""UserID"" FROM ""Accountants"" WHERE LOWER(""AccountantID"") = LOWER(@AccountantID) LIMIT 1;";
                using (var findCmd = new NpgsqlCommand(findQuery, conn, tx))
                {
                    findCmd.Parameters.AddWithValue("@AccountantID", accountantID.Trim());
                    userID = findCmd.ExecuteScalar() as string;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    tx.Rollback();
                    errorMessage = "Accountant record not found.";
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
                errorMessage = "Cannot delete this Accountant because financial ledger or audit records reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllColumns = @"
            a.""AccountantID"", a.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"", u.""Username"", u.""PasswordHash"",
            u.""RoleID"", u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            COALESCE(u.""SubRoleID"", ''), u.""RoleName"",
            u.""LastLogin"", u.""LastLogout"",
            a.""CreatedBy"", u.""CreatedAt"", a.""UpdatedBy"", u.""UpdatedAt"",
            a.""Designation"", a.""Department"", a.""NationalID"",
            a.""EmploymentType"", a.""MonthlySalary"",
            a.""EmergencyContactName"", a.""EmergencyContactPhone"", a.""JoiningDate"", a.""TerminationDate"",
            COALESCE(a.""ReportsToAdminID"", ''), COALESCE(a.""AssignedCostCenterCode"", ''), COALESCE(a.""CertificationID"", ''),
            a.""FiscalLedgerScope"",
            a.""MaxExpenseEntryAmount"", a.""MaxJournalAdjustmentAmount"", a.""MaxSupplierPayoutAmount"", a.""MaxPettyCashReconciliationAmount"",
            a.""TwoFactorEnabled"", a.""TwoFactorMethod"", a.""PinHash"",
            a.""MustChangePassword"", a.""PasswordChangedAt"", a.""PasswordExpiresAt"",
            a.""FailedLoginAttempts"", a.""IsLockedOut"", a.""LockoutEndAt"",
            a.""LastLoginIP"", a.""ShiftStartTime"", a.""ShiftEndTime"",
            a.""CanManageExpenses"", a.""CanApproveExpenses"", a.""CanViewBranchReports"", a.""CanViewReports"",
            a.""CanExportData"", a.""CanAuditCashRegisters"", a.""CanManageTaxCompliance"", a.""CanReconcileSuppliers"",
            a.""Notes""";

        private static Accountant ReadAccountant(NpgsqlDataReader reader)
        {
            return new Accountant(
                accountantID: reader.GetString(0),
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
                reportsToAdminID: reader.GetString(35),
                assignedCostCenterCode: reader.GetString(36),
                certificationID: reader.GetString(37),
                fiscalLedgerScope: reader.IsDBNull(38) ? "Branch Only" : reader.GetString(38),
                maxExpenseEntryAmount: reader.IsDBNull(39) ? 0m : reader.GetDecimal(39),
                maxJournalAdjustmentAmount: reader.IsDBNull(40) ? 0m : reader.GetDecimal(40),
                maxSupplierPayoutAmount: reader.IsDBNull(41) ? 0m : reader.GetDecimal(41),
                maxPettyCashReconciliationAmount: reader.IsDBNull(42) ? 0m : reader.GetDecimal(42),
                twoFactorEnabled: !reader.IsDBNull(43) && reader.GetBoolean(43),
                twoFactorMethod: reader.IsDBNull(44) ? "None" : reader.GetString(44),
                pinHash: reader.IsDBNull(45) ? string.Empty : reader.GetString(45),
                mustChangePassword: !reader.IsDBNull(46) && reader.GetBoolean(46),
                passwordChangedAt: reader.IsDBNull(47) ? null : reader.GetDateTime(47),
                passwordExpiresAt: reader.IsDBNull(48) ? null : reader.GetDateTime(48),
                failedLoginAttempts: reader.IsDBNull(49) ? 0 : reader.GetInt32(49),
                isLockedOut: !reader.IsDBNull(50) && reader.GetBoolean(50),
                lockoutEndAt: reader.IsDBNull(51) ? null : reader.GetDateTime(51),
                lastLoginIP: reader.IsDBNull(52) ? string.Empty : reader.GetString(52),
                shiftStartTime: reader.IsDBNull(53) ? null : reader.GetTimeSpan(53),
                shiftEndTime: reader.IsDBNull(54) ? null : reader.GetTimeSpan(54),
                canManageExpenses: !reader.IsDBNull(55) && reader.GetBoolean(55),
                canApproveExpenses: !reader.IsDBNull(56) && reader.GetBoolean(56),
                canViewBranchReports: !reader.IsDBNull(57) && reader.GetBoolean(57),
                canViewReports: !reader.IsDBNull(58) && reader.GetBoolean(58),
                canExportData: !reader.IsDBNull(59) && reader.GetBoolean(59),
                canAuditCashRegisters: !reader.IsDBNull(60) && reader.GetBoolean(60),
                canManageTaxCompliance: !reader.IsDBNull(61) && reader.GetBoolean(61),
                canReconcileSuppliers: !reader.IsDBNull(62) && reader.GetBoolean(62),
                notes: reader.IsDBNull(63) ? string.Empty : reader.GetString(63));
        }

        public static List<Accountant> GetAllAccountants(bool activeOnly = false)
        {
            var list = new List<Accountant>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string where = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""Accountants"" a
                    INNER JOIN ""Users"" u ON u.""UserID"" = a.""UserID""
                    {where}
                    ORDER BY u.""CreatedAt"" DESC, a.""AccountantID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadAccountant(reader));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        public static List<Accountant> SearchAccountants(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllAccountants();

            var list = new List<Accountant>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""Accountants"" a
                    INNER JOIN ""Users"" u ON u.""UserID"" = a.""UserID""
                    WHERE a.""AccountantID"" ILIKE @kw
                       OR a.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""BranchID"" ILIKE @kw
                       OR COALESCE(a.""Designation"", '') ILIKE @kw
                       OR COALESCE(a.""AssignedCostCenterCode"", '') ILIKE @kw
                       OR COALESCE(a.""CertificationID"", '') ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, a.""AccountantID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        list.Add(ReadAccountant(reader));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        private static void FinalizeLoaded(IEnumerable<Accountant> items)
        {
            List<Accountant> list = items.ToList();
            if (list.Count == 0)
                return;

            Dictionary<string, Role> roleMap = RoleController.GetAllRoles()
                .ToDictionary(r => r.RoleID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, SubRole> subRoleMap = RoleController.GetAllSubRoles()
                .ToDictionary(sr => sr.SubRoleID, StringComparer.OrdinalIgnoreCase);

            foreach (Accountant accountant in list)
            {
                if (!string.IsNullOrWhiteSpace(accountant.RoleID) && roleMap.TryGetValue(accountant.RoleID, out Role? role))
                    accountant.AssignedRole = role;
                if (!string.IsNullOrWhiteSpace(accountant.SubRoleID) && subRoleMap.TryGetValue(accountant.SubRoleID, out SubRole? subRole))
                    accountant.AssignedSubRole = subRole;
            }
        }

        public static bool IsAccountantIDExists(string accountantID)
        {
            if (string.IsNullOrWhiteSpace(accountantID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT COUNT(*) FROM ""Accountants"" WHERE LOWER(""AccountantID"") = LOWER(@AccountantID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AccountantID", accountantID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNationalIDExists(string nationalID, string? excludeAccountantID = null)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeAccountantID)
                    ? @"SELECT COUNT(*) FROM ""Accountants"" WHERE LOWER(""NationalID"") = LOWER(@NationalID);"
                    : @"SELECT COUNT(*) FROM ""Accountants"" WHERE LOWER(""NationalID"") = LOWER(@NationalID) AND LOWER(""AccountantID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeAccountantID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeAccountantID.Trim());

                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsCertificationIDExists(string certificationID, string? excludeAccountantID = null)
        {
            if (string.IsNullOrWhiteSpace(certificationID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeAccountantID)
                    ? @"SELECT COUNT(*) FROM ""Accountants"" WHERE LOWER(""CertificationID"") = LOWER(@CertID);"
                    : @"SELECT COUNT(*) FROM ""Accountants"" WHERE LOWER(""CertificationID"") = LOWER(@CertID) AND LOWER(""AccountantID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CertID", certificationID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeAccountantID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeAccountantID.Trim());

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
                    if (c.Contains("CertificationID", StringComparison.OrdinalIgnoreCase))
                        return "Certification ID already exists.";
                    if (c.Contains("AccountantID", StringComparison.OrdinalIgnoreCase) || c.Contains("Accountants_pkey", StringComparison.OrdinalIgnoreCase))
                        return "Accountant ID already exists.";
                }
            }

            return UserController.MapPostgresError(pex);
        }
    }
}
