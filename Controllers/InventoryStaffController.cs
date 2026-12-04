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
    public static class InventoryStaffController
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
                    CREATE TABLE IF NOT EXISTS ""InventoryStaff"" (
                        ""InventoryStaffID""         VARCHAR(50)   PRIMARY KEY,
                        ""UserID""                   VARCHAR(50)   NOT NULL UNIQUE REFERENCES ""Users"" (""UserID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Designation""              VARCHAR(100)  NULL,
                        ""Department""               VARCHAR(100)  NULL,
                        ""NationalID""               VARCHAR(50)   NULL,
                        ""EmploymentType""           VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
                        ""MonthlySalary""            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""EmergencyContactName""     VARCHAR(150)  NULL,
                        ""EmergencyContactPhone""    VARCHAR(25)   NULL,
                        ""JoiningDate""              DATE          NULL,
                        ""TerminationDate""          DATE          NULL,
                        ""ReportsToManagerID""       VARCHAR(50)   NULL REFERENCES ""Managers"" (""ManagerID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""AssignedWarehouseCode""    VARCHAR(50)   NULL,
                        ""AssignedZone""             VARCHAR(100)  NULL,
                        ""MaxStockAdjustmentValue""  NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxWriteOffAmount""        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MaxPurchaseReceiveAmount"" NUMERIC(14,2) NOT NULL DEFAULT 0.00,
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
                        ""CanManageProducts""        BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanManageInventory""       BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanManageStock""           BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanManageSuppliers""       BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanReceiveShipments""      BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CanTransferStock""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanAdjustStock""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""CanWriteOffDamaged""       BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""Notes""                    TEXT          NULL,
                        ""CreatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System'
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_InventoryStaff_InventoryStaffID_Lower""
                        ON ""InventoryStaff"" (LOWER(""InventoryStaffID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_InventoryStaff_UserID_Lower""
                        ON ""InventoryStaff"" (LOWER(""UserID""));

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_InventoryStaff_NationalID_Lower""
                        ON ""InventoryStaff"" (LOWER(""NationalID""))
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

        public static bool IsValidWarehouseCode(string? value) =>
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

        public static bool ValidateInventoryStaff(
            InventoryStaff? staff,
            out string errorMessage,
            bool requirePasswordHash = true,
            bool validateFutureExpiry = true)
        {
            errorMessage = string.Empty;
            if (staff == null)
            {
                errorMessage = "Inventory staff data cannot be null.";
                return false;
            }

            if (!UserController.ValidateUser(staff, out errorMessage, requirePasswordHash))
                return false;

            if (!UserController.IsValidID(staff.InventoryStaffID))
            {
                errorMessage = "Inventory Staff ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!UserController.IsValidID(staff.SubRoleID))
            {
                errorMessage = "Valid Sub-Role is required for Inventory Staff.";
                return false;
            }

            if (IsRestrictedHigherRoleName(staff.RoleName))
            {
                errorMessage = "Inventory Staff cannot be assigned an Admin or Manager role.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.Designation) && staff.Designation.Trim().Length > 100)
            {
                errorMessage = "Designation cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.Department) && staff.Department.Trim().Length > 100)
            {
                errorMessage = "Department cannot exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.NationalID) && !IsValidNationalID(staff.NationalID))
            {
                errorMessage = "National ID must be 5-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            string employmentType = string.IsNullOrWhiteSpace(staff.EmploymentType) ? "Full-Time" : staff.EmploymentType.Trim();
            if (!AllowedEmploymentTypes.Contains(employmentType))
            {
                errorMessage = "Invalid Employment Type.";
                return false;
            }

            if (staff.MonthlySalary < 0m)
            {
                errorMessage = "Monthly Salary cannot be negative.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.EmergencyContactName) &&
                !UserController.IsValidFullName(staff.EmergencyContactName))
            {
                errorMessage = "Emergency Contact Name must be 2-150 valid name characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.EmergencyContactPhone) &&
                !UserController.IsValidPhoneNumber(staff.EmergencyContactPhone))
            {
                errorMessage = "Please provide a valid Emergency Contact Phone (7-15 digits).";
                return false;
            }

            if (staff.JoiningDate.HasValue && staff.TerminationDate.HasValue &&
                staff.TerminationDate.Value.Date < staff.JoiningDate.Value.Date)
            {
                errorMessage = "Termination Date cannot be before Joining Date.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.ReportsToManagerID) && !UserController.IsValidID(staff.ReportsToManagerID))
            {
                errorMessage = "Invalid Reports-To Manager ID.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.AssignedWarehouseCode) && !IsValidWarehouseCode(staff.AssignedWarehouseCode))
            {
                errorMessage = "Warehouse Code must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.AssignedZone) && staff.AssignedZone.Trim().Length > 100)
            {
                errorMessage = "Assigned Zone cannot exceed 100 characters.";
                return false;
            }

            if (staff.MaxStockAdjustmentValue < 0m ||
                staff.MaxWriteOffAmount < 0m ||
                staff.MaxPurchaseReceiveAmount < 0m)
            {
                errorMessage = "Inventory adjustment and receiving limits cannot be negative.";
                return false;
            }

            string twoFactorMethod = string.IsNullOrWhiteSpace(staff.TwoFactorMethod) ? "None" : staff.TwoFactorMethod.Trim();
            if (!AllowedTwoFactorMethods.Contains(twoFactorMethod))
            {
                errorMessage = "Invalid 2FA Method.";
                return false;
            }

            if (staff.TwoFactorEnabled && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Please select a valid 2FA Method (Email, SMS, or Authenticator) when Two-Factor Auth is enabled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.PinHash) &&
                !PinHasher.IsHashed(staff.PinHash) &&
                !IsValidPin(staff.PinHash))
            {
                errorMessage = "Scanner Quick PIN must be 4-12 digits.";
                return false;
            }

            if (validateFutureExpiry && staff.PasswordExpiresAt.HasValue && staff.PasswordExpiresAt.Value.Date <= DateTime.Today)
            {
                errorMessage = "Password expiration date must be in the future.";
                return false;
            }

            if (staff.ShiftStartTime.HasValue != staff.ShiftEndTime.HasValue)
            {
                errorMessage = "Both Shift Start and Shift End times must be provided together.";
                return false;
            }

            if (staff.ShiftStartTime.HasValue && staff.ShiftEndTime.HasValue &&
                staff.ShiftStartTime.Value == staff.ShiftEndTime.Value)
            {
                errorMessage = "Shift Start and Shift End times cannot be identical.";
                return false;
            }

            return true;
        }

        public static bool AddInventoryStaff(InventoryStaff staff, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateInventoryStaff(staff, out errorMessage, requirePasswordHash: true, validateFutureExpiry: true))
                return false;

            if (IsInventoryStaffIDExists(staff.InventoryStaffID))
            {
                errorMessage = "Inventory Staff ID already exists.";
                return false;
            }

            if (UserController.IsUserIDExists(staff.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (UserController.IsUsernameExists(staff.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(staff.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(staff.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.NationalID) && IsNationalIDExists(staff.NationalID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.ReportsToManagerID) &&
                !ManagerController.IsManagerIDExists(staff.ReportsToManagerID))
            {
                errorMessage = "Selected Reports-To Manager does not exist.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.InsertUser(staff, conn, tx);
                InsertInventoryStaffRow(staff, conn, tx);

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

        private static void InsertInventoryStaffRow(InventoryStaff staff, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            if (!string.IsNullOrWhiteSpace(staff.PinHash) && !PinHasher.IsHashed(staff.PinHash))
                staff.PinHash = PinHasher.HashPin(staff.PinHash);

            const string query = @"
                INSERT INTO ""InventoryStaff""
                (""InventoryStaffID"", ""UserID"", ""Designation"", ""Department"", ""NationalID"",
                 ""EmploymentType"", ""MonthlySalary"", ""EmergencyContactName"", ""EmergencyContactPhone"",
                 ""JoiningDate"", ""TerminationDate"", ""ReportsToManagerID"", ""AssignedWarehouseCode"", ""AssignedZone"",
                 ""MaxStockAdjustmentValue"", ""MaxWriteOffAmount"", ""MaxPurchaseReceiveAmount"",
                 ""TwoFactorEnabled"", ""TwoFactorMethod"", ""PinHash"", ""MustChangePassword"",
                 ""PasswordChangedAt"", ""PasswordExpiresAt"", ""FailedLoginAttempts"", ""IsLockedOut"",
                 ""LockoutEndAt"", ""LastLoginIP"", ""ShiftStartTime"", ""ShiftEndTime"",
                 ""CanManageProducts"", ""CanManageInventory"", ""CanManageStock"", ""CanManageSuppliers"",
                 ""CanReceiveShipments"", ""CanTransferStock"", ""CanAdjustStock"", ""CanWriteOffDamaged"",
                 ""Notes"", ""CreatedBy"", ""UpdatedBy"")
                VALUES
                (@InventoryStaffID, @UserID, @Designation, @Department, @NationalID,
                 @EmploymentType, @MonthlySalary, @EmergencyContactName, @EmergencyContactPhone,
                 @JoiningDate, @TerminationDate, @ReportsToManagerID, @AssignedWarehouseCode, @AssignedZone,
                 @MaxStockAdjustmentValue, @MaxWriteOffAmount, @MaxPurchaseReceiveAmount,
                 @TwoFactorEnabled, @TwoFactorMethod, @PinHash, @MustChangePassword,
                 @PasswordChangedAt, @PasswordExpiresAt, @FailedLoginAttempts, @IsLockedOut,
                 @LockoutEndAt, @LastLoginIP, @ShiftStartTime, @ShiftEndTime,
                 @CanManageProducts, @CanManageInventory, @CanManageStock, @CanManageSuppliers,
                 @CanReceiveShipments, @CanTransferStock, @CanAdjustStock, @CanWriteOffDamaged,
                 @Notes, @CreatedBy, @UpdatedBy);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            BindParameters(cmd, staff);
            cmd.ExecuteNonQuery();
            staff.InventoryStaffID = staff.InventoryStaffID.Trim().ToUpperInvariant();
        }

        private static void BindParameters(NpgsqlCommand cmd, InventoryStaff staff)
        {
            cmd.Parameters.AddWithValue("@InventoryStaffID", staff.InventoryStaffID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@UserID", staff.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Designation", UserController.DbNullIfWhiteSpace(staff.Designation));
            cmd.Parameters.AddWithValue("@Department", UserController.DbNullIfWhiteSpace(staff.Department));
            cmd.Parameters.AddWithValue("@NationalID", UserController.DbNullIfWhiteSpace(staff.NationalID));
            cmd.Parameters.AddWithValue("@EmploymentType", string.IsNullOrWhiteSpace(staff.EmploymentType) ? "Full-Time" : staff.EmploymentType.Trim());
            cmd.Parameters.AddWithValue("@MonthlySalary", staff.MonthlySalary);
            cmd.Parameters.AddWithValue("@EmergencyContactName", UserController.DbNullIfWhiteSpace(staff.EmergencyContactName));
            cmd.Parameters.AddWithValue("@EmergencyContactPhone", UserController.DbNullIfWhiteSpace(staff.EmergencyContactPhone));
            cmd.Parameters.AddWithValue("@JoiningDate", staff.JoiningDate.HasValue ? staff.JoiningDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TerminationDate", staff.TerminationDate.HasValue ? staff.TerminationDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ReportsToManagerID", string.IsNullOrWhiteSpace(staff.ReportsToManagerID) ? DBNull.Value : staff.ReportsToManagerID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@AssignedWarehouseCode", string.IsNullOrWhiteSpace(staff.AssignedWarehouseCode) ? DBNull.Value : staff.AssignedWarehouseCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@AssignedZone", UserController.DbNullIfWhiteSpace(staff.AssignedZone));
            cmd.Parameters.AddWithValue("@MaxStockAdjustmentValue", staff.MaxStockAdjustmentValue);
            cmd.Parameters.AddWithValue("@MaxWriteOffAmount", staff.MaxWriteOffAmount);
            cmd.Parameters.AddWithValue("@MaxPurchaseReceiveAmount", staff.MaxPurchaseReceiveAmount);
            cmd.Parameters.AddWithValue("@TwoFactorEnabled", staff.TwoFactorEnabled);
            cmd.Parameters.AddWithValue("@TwoFactorMethod", string.IsNullOrWhiteSpace(staff.TwoFactorMethod) ? "None" : staff.TwoFactorMethod.Trim());
            cmd.Parameters.AddWithValue("@PinHash", UserController.DbNullIfWhiteSpace(staff.PinHash));
            cmd.Parameters.AddWithValue("@MustChangePassword", staff.MustChangePassword);
            cmd.Parameters.AddWithValue("@PasswordChangedAt", staff.PasswordChangedAt.HasValue ? staff.PasswordChangedAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordExpiresAt", staff.PasswordExpiresAt.HasValue ? staff.PasswordExpiresAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@FailedLoginAttempts", staff.FailedLoginAttempts);
            cmd.Parameters.AddWithValue("@IsLockedOut", staff.IsLockedOut);
            cmd.Parameters.AddWithValue("@LockoutEndAt", staff.LockoutEndAt.HasValue ? staff.LockoutEndAt.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLoginIP", UserController.DbNullIfWhiteSpace(staff.LastLoginIP));
            cmd.Parameters.AddWithValue("@ShiftStartTime", staff.ShiftStartTime.HasValue ? staff.ShiftStartTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ShiftEndTime", staff.ShiftEndTime.HasValue ? staff.ShiftEndTime.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CanManageProducts", staff.CanManageProducts);
            cmd.Parameters.AddWithValue("@CanManageInventory", staff.CanManageInventory);
            cmd.Parameters.AddWithValue("@CanManageStock", staff.CanManageStock);
            cmd.Parameters.AddWithValue("@CanManageSuppliers", staff.CanManageSuppliers);
            cmd.Parameters.AddWithValue("@CanReceiveShipments", staff.CanReceiveShipments);
            cmd.Parameters.AddWithValue("@CanTransferStock", staff.CanTransferStock);
            cmd.Parameters.AddWithValue("@CanAdjustStock", staff.CanAdjustStock);
            cmd.Parameters.AddWithValue("@CanWriteOffDamaged", staff.CanWriteOffDamaged);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(staff.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(staff.CreatedBy) ? "System" : staff.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(staff.UpdatedBy) ? "System" : staff.UpdatedBy.Trim());
        }

        public static bool UpdateInventoryStaff(InventoryStaff staff, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (!ValidateInventoryStaff(staff, out errorMessage, requirePasswordHash: updatePassword, validateFutureExpiry: false))
                return false;

            string normalizedStaffID = staff.InventoryStaffID.Trim().ToUpperInvariant();
            string normalizedUserID = staff.UserID.Trim().ToUpperInvariant();

            if (UserController.IsUsernameExists(staff.Username, excludeUserID: normalizedUserID))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (UserController.IsEmailExists(staff.Email, excludeUserID: normalizedUserID))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (UserController.IsPhoneNumberExists(staff.PhoneNumber, excludeUserID: normalizedUserID))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.NationalID) &&
                IsNationalIDExists(staff.NationalID, excludeStaffID: normalizedStaffID))
            {
                errorMessage = "National ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(staff.ReportsToManagerID) &&
                !ManagerController.IsManagerIDExists(staff.ReportsToManagerID))
            {
                errorMessage = "Selected Reports-To Manager does not exist.";
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(staff.PinHash) && !PinHasher.IsHashed(staff.PinHash))
                    staff.PinHash = PinHasher.HashPin(staff.PinHash);

                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                UserController.UpdateUser(staff, conn, tx, updatePassword);

                const string query = @"
                    UPDATE ""InventoryStaff""
                    SET ""Designation""              = @Designation,
                        ""Department""               = @Department,
                        ""NationalID""               = @NationalID,
                        ""EmploymentType""           = @EmploymentType,
                        ""MonthlySalary""            = @MonthlySalary,
                        ""EmergencyContactName""     = @EmergencyContactName,
                        ""EmergencyContactPhone""    = @EmergencyContactPhone,
                        ""JoiningDate""              = @JoiningDate,
                        ""TerminationDate""          = @TerminationDate,
                        ""ReportsToManagerID""       = @ReportsToManagerID,
                        ""AssignedWarehouseCode""    = @AssignedWarehouseCode,
                        ""AssignedZone""             = @AssignedZone,
                        ""MaxStockAdjustmentValue""  = @MaxStockAdjustmentValue,
                        ""MaxWriteOffAmount""        = @MaxWriteOffAmount,
                        ""MaxPurchaseReceiveAmount"" = @MaxPurchaseReceiveAmount,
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
                        ""CanManageProducts""        = @CanManageProducts,
                        ""CanManageInventory""       = @CanManageInventory,
                        ""CanManageStock""           = @CanManageStock,
                        ""CanManageSuppliers""       = @CanManageSuppliers,
                        ""CanReceiveShipments""      = @CanReceiveShipments,
                        ""CanTransferStock""         = @CanTransferStock,
                        ""CanAdjustStock""           = @CanAdjustStock,
                        ""CanWriteOffDamaged""       = @CanWriteOffDamaged,
                        ""Notes""                    = @Notes,
                        ""UpdatedBy""                = @UpdatedBy
                    WHERE LOWER(""InventoryStaffID"") = LOWER(@InventoryStaffID);";

                using var cmd = new NpgsqlCommand(query, conn, tx);
                BindParameters(cmd, staff);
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

        public static bool DeleteInventoryStaff(string inventoryStaffID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(inventoryStaffID))
            {
                errorMessage = "Inventory Staff ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                string? userID = null;
                const string findQuery = @"SELECT ""UserID"" FROM ""InventoryStaff"" WHERE LOWER(""InventoryStaffID"") = LOWER(@InventoryStaffID) LIMIT 1;";
                using (var findCmd = new NpgsqlCommand(findQuery, conn, tx))
                {
                    findCmd.Parameters.AddWithValue("@InventoryStaffID", inventoryStaffID.Trim());
                    object? val = findCmd.ExecuteScalar();
                    userID = val as string;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    tx.Rollback();
                    errorMessage = "Inventory staff record not found.";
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
                errorMessage = "Cannot delete this inventory staff member because stock/receiving records reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllColumns = @"
            i.""InventoryStaffID"", i.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"", u.""Username"", u.""PasswordHash"",
            u.""RoleID"", u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            COALESCE(u.""SubRoleID"", ''), u.""RoleName"",
            u.""LastLogin"", u.""LastLogout"",
            i.""CreatedBy"", u.""CreatedAt"", i.""UpdatedBy"", u.""UpdatedAt"",
            i.""Designation"", i.""Department"", i.""NationalID"",
            i.""EmploymentType"", i.""MonthlySalary"",
            i.""EmergencyContactName"", i.""EmergencyContactPhone"", i.""JoiningDate"", i.""TerminationDate"",
            COALESCE(i.""ReportsToManagerID"", ''), COALESCE(i.""AssignedWarehouseCode"", ''), COALESCE(i.""AssignedZone"", ''),
            i.""MaxStockAdjustmentValue"", i.""MaxWriteOffAmount"", i.""MaxPurchaseReceiveAmount"",
            i.""TwoFactorEnabled"", i.""TwoFactorMethod"", i.""PinHash"",
            i.""MustChangePassword"", i.""PasswordChangedAt"", i.""PasswordExpiresAt"",
            i.""FailedLoginAttempts"", i.""IsLockedOut"", i.""LockoutEndAt"",
            i.""LastLoginIP"", i.""ShiftStartTime"", i.""ShiftEndTime"",
            i.""CanManageProducts"", i.""CanManageInventory"", i.""CanManageStock"", i.""CanManageSuppliers"",
            i.""CanReceiveShipments"", i.""CanTransferStock"", i.""CanAdjustStock"", i.""CanWriteOffDamaged"",
            i.""Notes""";

        private static InventoryStaff ReadInventoryStaff(NpgsqlDataReader reader)
        {
            return new InventoryStaff(
                inventoryStaffID: reader.GetString(0),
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
                reportsToManagerID: reader.IsDBNull(35) ? string.Empty : reader.GetString(35),
                assignedWarehouseCode: reader.IsDBNull(36) ? string.Empty : reader.GetString(36),
                assignedZone: reader.IsDBNull(37) ? string.Empty : reader.GetString(37),
                maxStockAdjustmentValue: reader.IsDBNull(38) ? 0m : reader.GetDecimal(38),
                maxWriteOffAmount: reader.IsDBNull(39) ? 0m : reader.GetDecimal(39),
                maxPurchaseReceiveAmount: reader.IsDBNull(40) ? 0m : reader.GetDecimal(40),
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
                canManageProducts: reader.GetBoolean(53),
                canManageInventory: reader.GetBoolean(54),
                canManageStock: reader.GetBoolean(55),
                canManageSuppliers: reader.GetBoolean(56),
                canReceiveShipments: reader.GetBoolean(57),
                canTransferStock: reader.GetBoolean(58),
                canAdjustStock: reader.GetBoolean(59),
                canWriteOffDamaged: reader.GetBoolean(60),
                notes: reader.IsDBNull(61) ? string.Empty : reader.GetString(61)
            );
        }

        public static List<InventoryStaff> GetAllInventoryStaff(bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<InventoryStaff>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string whereClause = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""InventoryStaff"" i
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(i.""UserID"")
                    {whereClause}
                    ORDER BY u.""CreatedAt"" DESC, i.""InventoryStaffID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadInventoryStaff(reader));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        public static InventoryStaff? GetInventoryStaffById(string inventoryStaffID)
        {
            if (string.IsNullOrWhiteSpace(inventoryStaffID))
                return null;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""InventoryStaff"" i
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(i.""UserID"")
                    WHERE LOWER(i.""InventoryStaffID"") = LOWER(@InventoryStaffID)
                    LIMIT 1;";

                InventoryStaff? staff = null;
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@InventoryStaffID", inventoryStaffID.Trim());
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                        staff = ReadInventoryStaff(reader);
                }

                if (staff != null)
                    FinalizeLoaded(new[] { staff });

                return staff;
            }
            catch
            {
                return null;
            }
        }

        public static List<InventoryStaff> SearchInventoryStaff(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllInventoryStaff();

            EnsureTablesCreated();
            var list = new List<InventoryStaff>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""InventoryStaff"" i
                    INNER JOIN ""Users"" u ON LOWER(u.""UserID"") = LOWER(i.""UserID"")
                    WHERE i.""InventoryStaffID"" ILIKE @kw
                       OR i.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""PhoneNumber"" ILIKE @kw
                       OR COALESCE(i.""AssignedWarehouseCode"", '') ILIKE @kw
                       OR COALESCE(i.""AssignedZone"", '') ILIKE @kw
                       OR COALESCE(i.""Designation"", '') ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, i.""InventoryStaffID"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        list.Add(ReadInventoryStaff(reader));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        private static void FinalizeLoaded(IEnumerable<InventoryStaff> items)
        {
            List<InventoryStaff> list = items.ToList();
            if (list.Count == 0)
                return;

            Dictionary<string, Role> roleMap = RoleController.GetAllRoles()
                .ToDictionary(r => r.RoleID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, SubRole> subRoleMap = RoleController.GetAllSubRoles()
                .ToDictionary(sr => sr.SubRoleID, StringComparer.OrdinalIgnoreCase);

            foreach (InventoryStaff staff in list)
            {
                if (!string.IsNullOrWhiteSpace(staff.RoleID) && roleMap.TryGetValue(staff.RoleID, out Role? role))
                    staff.AssignedRole = role;
                if (!string.IsNullOrWhiteSpace(staff.SubRoleID) && subRoleMap.TryGetValue(staff.SubRoleID, out SubRole? subRole))
                    staff.AssignedSubRole = subRole;
            }
        }

        public static bool IsInventoryStaffIDExists(string inventoryStaffID)
        {
            if (string.IsNullOrWhiteSpace(inventoryStaffID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"SELECT COUNT(*) FROM ""InventoryStaff"" WHERE LOWER(""InventoryStaffID"") = LOWER(@InventoryStaffID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InventoryStaffID", inventoryStaffID.Trim());
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNationalIDExists(string nationalID, string? excludeStaffID = null)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                return false;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeStaffID)
                    ? @"SELECT COUNT(*) FROM ""InventoryStaff"" WHERE LOWER(""NationalID"") = LOWER(@NationalID);"
                    : @"SELECT COUNT(*) FROM ""InventoryStaff"" WHERE LOWER(""NationalID"") = LOWER(@NationalID) AND LOWER(""InventoryStaffID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeStaffID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeStaffID.Trim());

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
                    if (c.Contains("InventoryStaffID", StringComparison.OrdinalIgnoreCase) || c.Contains("InventoryStaff_pkey", StringComparison.OrdinalIgnoreCase))
                        return "Inventory Staff ID already exists.";
                }
            }

            return UserController.MapPostgresError(pex);
        }
    }
}
