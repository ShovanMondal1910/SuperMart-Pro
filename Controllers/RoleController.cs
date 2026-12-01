using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;

namespace SuperMart_Pro.Controllers
{
    public static class RoleController
    {
        public static void EnsureTablesCreated()
        {
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS ""UserRoles"" (
                        ""RoleID""         VARCHAR(50) PRIMARY KEY,
                        ""RoleName""       VARCHAR(50) NOT NULL UNIQUE,
                        ""HierarchyLevel"" INTEGER     NOT NULL DEFAULT 100,
                        ""IsSystemRole""   BOOLEAN     NOT NULL DEFAULT FALSE,
                        ""IsActive""       BOOLEAN     NOT NULL DEFAULT TRUE,
                        ""CreatedBy""      VARCHAR(50) NOT NULL DEFAULT 'System',
                        ""CreatedAt""      TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""      VARCHAR(50) NOT NULL DEFAULT 'System',
                        ""UpdatedAt""      TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    DROP VIEW IF EXISTS ""vw_ActiveUserRoles"";
                    DROP VIEW IF EXISTS ""vw_ActiveSubRoles"";
                    ALTER TABLE ""UserRoles"" DROP COLUMN IF EXISTS ""Description"";
                    ALTER TABLE ""UserRoles"" DROP CONSTRAINT IF EXISTS ""CK_UserRoles_RoleID_Positive"";

                    DO $$
                    BEGIN
                        IF EXISTS (
                            SELECT 1 FROM information_schema.columns
                            WHERE table_schema = current_schema()
                              AND table_name = 'UserRoles'
                              AND column_name = 'RoleID'
                              AND data_type <> 'character varying'
                        ) THEN
                            IF EXISTS (
                                SELECT 1 FROM information_schema.tables
                                WHERE table_schema = current_schema() AND table_name = 'SubRoles'
                            ) THEN
                                ALTER TABLE ""SubRoles"" DROP CONSTRAINT IF EXISTS ""FK_SubRoles_RoleID"";
                                ALTER TABLE ""SubRoles"" ALTER COLUMN ""RoleID"" TYPE VARCHAR(50) USING ""RoleID""::TEXT;
                            END IF;

                            ALTER TABLE ""UserRoles"" ALTER COLUMN ""RoleID"" DROP IDENTITY IF EXISTS;
                            ALTER TABLE ""UserRoles"" ALTER COLUMN ""RoleID"" TYPE VARCHAR(50) USING ""RoleID""::TEXT;

                            UPDATE ""UserRoles""
                            SET ""RoleID"" = CASE ""RoleID""
                                WHEN '1' THEN 'R-001'
                                WHEN '2' THEN 'R-002'
                                WHEN '3' THEN 'R-003'
                                ELSE ""RoleID""
                            END
                            WHERE ""RoleID"" IN ('1', '2', '3')
                              AND NOT EXISTS (
                                  SELECT 1 FROM ""UserRoles"" ur2
                                  WHERE ur2.""RoleID"" IN ('R-001', 'R-002', 'R-003')
                              );

                            IF EXISTS (
                                SELECT 1 FROM information_schema.tables
                                WHERE table_schema = current_schema() AND table_name = 'SubRoles'
                            ) THEN
                                UPDATE ""SubRoles""
                                SET ""RoleID"" = CASE ""RoleID""
                                    WHEN '1' THEN 'R-001'
                                    WHEN '2' THEN 'R-002'
                                    WHEN '3' THEN 'R-003'
                                    ELSE ""RoleID""
                                END
                                WHERE ""RoleID"" IN ('1', '2', '3');
                            END IF;
                        END IF;
                    END $$;

                    CREATE TABLE IF NOT EXISTS ""SubRoles"" (
                        ""SubRoleID""            VARCHAR(50)  PRIMARY KEY,
                        ""RoleID""               VARCHAR(50)  NOT NULL REFERENCES ""UserRoles"" (""RoleID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""SubRoleName""          VARCHAR(100) NOT NULL,
                        ""IsDefault""            BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""IsActive""             BOOLEAN      NOT NULL DEFAULT TRUE,
                        ""CanManageUsers""       BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageRoles""       BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageBranches""    BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageStaff""       BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageProducts""    BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageInventory""   BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageStock""       BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageSuppliers""   BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageCustomers""   BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanApprovePurchases""  BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanManageExpenses""    BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanApproveExpenses""   BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanProcessSales""      BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanProcessReturns""    BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanApplyDiscounts""    BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanVoidTransactions""  BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanCloseRegister""     BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanViewBranchReports"" BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanViewReports""       BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CanExportData""        BOOLEAN      NOT NULL DEFAULT FALSE,
                        ""CreatedBy""            VARCHAR(50)  NOT NULL DEFAULT 'System',
                        ""CreatedAt""            TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""            VARCHAR(50)  NOT NULL DEFAULT 'System',
                        ""UpdatedAt""            TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        CONSTRAINT ""UQ_SubRoles_RoleID_SubRoleName"" UNIQUE (""RoleID"", ""SubRoleName"")
                    );

                    ALTER TABLE ""SubRoles"" DROP COLUMN IF EXISTS ""Description"";
                    ALTER TABLE ""SubRoles"" DROP CONSTRAINT IF EXISTS ""CK_SubRoles_SubRoleCode_Format"";
                    DROP INDEX IF EXISTS ""UX_SubRoles_SubRoleCode_Lower"";

                    DO $$
                    BEGIN
                        IF EXISTS (
                            SELECT 1 FROM information_schema.columns
                            WHERE table_schema = current_schema() AND table_name = 'SubRoles' AND column_name = 'SubRoleCode'
                        ) AND NOT EXISTS (
                            SELECT 1 FROM information_schema.columns
                            WHERE table_schema = current_schema() AND table_name = 'SubRoles' AND column_name = 'SubRoleID'
                        ) THEN
                            ALTER TABLE ""SubRoles"" RENAME COLUMN ""SubRoleCode"" TO ""SubRoleID"";
                        END IF;

                        IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_SubRoles_RoleID') THEN
                            ALTER TABLE ""SubRoles""
                                ADD CONSTRAINT ""FK_SubRoles_RoleID""
                                FOREIGN KEY (""RoleID"") REFERENCES ""UserRoles"" (""RoleID"")
                                ON UPDATE CASCADE ON DELETE RESTRICT;
                        END IF;
                    END $$;

                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageUsers""       BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageRoles""       BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageBranches""    BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageStaff""       BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageProducts""    BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageInventory""   BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageStock""       BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageSuppliers""   BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageCustomers""   BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanApprovePurchases""  BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanManageExpenses""    BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanApproveExpenses""   BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanProcessSales""      BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanProcessReturns""    BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanApplyDiscounts""    BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanVoidTransactions""  BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanCloseRegister""     BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanViewBranchReports"" BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanViewReports""       BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE ""SubRoles"" ADD COLUMN IF NOT EXISTS ""CanExportData""        BOOLEAN NOT NULL DEFAULT FALSE;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
            catch
            {
            }
        }

        /// <summary>
        /// Checks if a RoleID already exists in "UserRoles" (case-insensitive).
        /// </summary>
        public static bool IsRoleIDExists(string roleID)
        {
            if (string.IsNullOrWhiteSpace(roleID)) return false;
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"SELECT COUNT(*) FROM ""UserRoles"" WHERE LOWER(""RoleID"") = LOWER(@RoleID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleID", roleID.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a RoleName already exists in "UserRoles" (case-insensitive).
        /// </summary>
        public static bool IsRoleNameExists(string roleName, string? excludeRoleID = null)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return false;
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeRoleID)
                    ? @"SELECT COUNT(*) FROM ""UserRoles"" WHERE LOWER(""RoleName"") = LOWER(@RoleName);"
                    : @"SELECT COUNT(*) FROM ""UserRoles"" WHERE LOWER(""RoleName"") = LOWER(@RoleName) AND LOWER(""RoleID"") <> LOWER(@ExcludeRoleID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", roleName.Trim());
                if (!string.IsNullOrWhiteSpace(excludeRoleID))
                    cmd.Parameters.AddWithValue("@ExcludeRoleID", excludeRoleID.Trim());

                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Inserts a new Role into "UserRoles".
        /// </summary>
        public static bool AddRole(Role role, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (string.IsNullOrWhiteSpace(role.RoleID))
            {
                errorMessage = "Role ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                errorMessage = "Role Name is required.";
                return false;
            }

            if (role.HierarchyLevel <= 0)
            {
                errorMessage = "Hierarchy Level must be greater than 0.";
                return false;
            }

            string normalizedRoleID = role.RoleID.Trim().ToUpperInvariant();
            if (IsRoleIDExists(normalizedRoleID))
            {
                errorMessage = "Role ID already exists.";
                return false;
            }

            if (IsRoleNameExists(role.RoleName))
            {
                errorMessage = "Role Name already exists.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                DateTime now = DateTime.Now;
                string createdBy = string.IsNullOrWhiteSpace(role.CreatedBy) ? "System" : role.CreatedBy.Trim();
                DateTime createdAt = role.CreatedAt == default ? now : role.CreatedAt;
                string updatedBy = string.IsNullOrWhiteSpace(role.UpdatedBy) ? createdBy : role.UpdatedBy.Trim();
                DateTime updatedAt = role.UpdatedAt == default ? createdAt : role.UpdatedAt;

                const string query = @"
                    INSERT INTO ""UserRoles""
                    (""RoleID"", ""RoleName"", ""HierarchyLevel"", ""IsSystemRole"", ""IsActive"",
                     ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt"")
                    VALUES
                    (@RoleID, @RoleName, @HierarchyLevel, @IsSystemRole, @IsActive,
                     @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleID", normalizedRoleID);
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName.Trim());
                cmd.Parameters.AddWithValue("@HierarchyLevel", role.HierarchyLevel);
                cmd.Parameters.AddWithValue("@IsSystemRole", role.IsSystemRole);
                cmd.Parameters.AddWithValue("@IsActive", role.IsActive);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
                cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);
                cmd.Parameters.AddWithValue("@UpdatedAt", updatedAt);

                int rowsAffected = cmd.ExecuteNonQuery();
                role.RoleID = normalizedRoleID;
                return rowsAffected > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23505")
            {
                errorMessage = pex.ConstraintName != null && pex.ConstraintName.Contains("RoleName", StringComparison.OrdinalIgnoreCase)
                    ? "Role Name already exists."
                    : "Role ID already exists.";
                return false;
            }
            catch (PostgresException pex) when (pex.SqlState == "23514")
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
        /// Retrieves roles ordered by HierarchyLevel and RoleID.
        /// </summary>
        public static List<Role> GetAllRoles(bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<Role>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = activeOnly
                    ? @"
                        SELECT ""RoleID"", ""RoleName"", ""HierarchyLevel"", ""IsSystemRole"", ""IsActive"",
                               ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                        FROM ""UserRoles""
                        WHERE ""IsActive"" = TRUE
                        ORDER BY ""HierarchyLevel"" ASC, ""RoleID"" ASC;"
                    : @"
                        SELECT ""RoleID"", ""RoleName"", ""HierarchyLevel"", ""IsSystemRole"", ""IsActive"",
                               ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                        FROM ""UserRoles""
                        ORDER BY ""HierarchyLevel"" ASC, ""RoleID"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Role(
                        roleID: reader.GetString(0),
                        roleName: reader.GetString(1),
                        hierarchyLevel: reader.IsDBNull(2) ? 100 : reader.GetInt32(2),
                        isSystemRole: !reader.IsDBNull(3) && reader.GetBoolean(3),
                        isActive: reader.IsDBNull(4) || reader.GetBoolean(4),
                        createdBy: reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        createdAt: reader.IsDBNull(6) ? DateTime.Now : reader.GetDateTime(6),
                        updatedBy: reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                        updatedAt: reader.IsDBNull(8) ? DateTime.Now : reader.GetDateTime(8)
                    ));
                }
            }
            catch
            {
            }

            return list;
        }

        /// <summary>
        /// Checks if a SubRoleID already exists in "SubRoles" (case-insensitive).
        /// </summary>
        public static bool IsSubRoleIDExists(string subRoleID)
        {
            if (string.IsNullOrWhiteSpace(subRoleID)) return false;
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"SELECT COUNT(*) FROM ""SubRoles"" WHERE LOWER(""SubRoleID"") = LOWER(@SubRoleID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SubRoleID", subRoleID.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a SubRoleName already exists under the given RoleID (case-insensitive).
        /// </summary>
        public static bool IsSubRoleNameExistsForRole(string roleID, string subRoleName, string? excludeSubRoleID = null)
        {
            if (string.IsNullOrWhiteSpace(roleID) || string.IsNullOrWhiteSpace(subRoleName)) return false;
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeSubRoleID)
                    ? @"SELECT COUNT(*) FROM ""SubRoles"" WHERE LOWER(""RoleID"") = LOWER(@RoleID) AND LOWER(""SubRoleName"") = LOWER(@SubRoleName);"
                    : @"SELECT COUNT(*) FROM ""SubRoles"" WHERE LOWER(""RoleID"") = LOWER(@RoleID) AND LOWER(""SubRoleName"") = LOWER(@SubRoleName) AND LOWER(""SubRoleID"") <> LOWER(@ExcludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleID", roleID.Trim());
                cmd.Parameters.AddWithValue("@SubRoleName", subRoleName.Trim());
                if (!string.IsNullOrWhiteSpace(excludeSubRoleID))
                    cmd.Parameters.AddWithValue("@ExcludeID", excludeSubRoleID.Trim());

                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Inserts a new SubRole into "SubRoles".
        /// </summary>
        public static bool AddSubRole(SubRole subRole, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTablesCreated();

            if (string.IsNullOrWhiteSpace(subRole.RoleID) || !IsRoleIDExists(subRole.RoleID))
            {
                errorMessage = "Please select a valid parent Role.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(subRole.SubRoleID))
            {
                errorMessage = "Sub-Role ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(subRole.SubRoleName))
            {
                errorMessage = "Sub-Role Name is required.";
                return false;
            }

            string normalizedRoleID = subRole.RoleID.Trim().ToUpperInvariant();
            string normalizedSubRoleID = subRole.SubRoleID.Trim().ToUpperInvariant();

            if (IsSubRoleIDExists(normalizedSubRoleID))
            {
                errorMessage = "Sub-Role ID already exists.";
                return false;
            }

            if (IsSubRoleNameExistsForRole(normalizedRoleID, subRole.SubRoleName))
            {
                errorMessage = "Sub-Role Name already exists for the selected Role.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                // Ensure at most one active default sub-role per RoleID
                if (subRole.IsDefault && subRole.IsActive)
                {
                    const string clearDefaultQuery = @"
                        UPDATE ""SubRoles""
                        SET ""IsDefault"" = FALSE,
                            ""UpdatedAt"" = CURRENT_TIMESTAMP
                        WHERE ""RoleID"" = @RoleID
                          AND ""IsDefault"" = TRUE
                          AND ""IsActive"" = TRUE;";

                    using var clearCmd = new NpgsqlCommand(clearDefaultQuery, conn, tx);
                    clearCmd.Parameters.AddWithValue("@RoleID", normalizedRoleID);
                    clearCmd.ExecuteNonQuery();
                }

                DateTime now = DateTime.Now;
                string createdBy = string.IsNullOrWhiteSpace(subRole.CreatedBy) ? "System" : subRole.CreatedBy.Trim();
                DateTime createdAt = subRole.CreatedAt == default ? now : subRole.CreatedAt;
                string updatedBy = string.IsNullOrWhiteSpace(subRole.UpdatedBy) ? createdBy : subRole.UpdatedBy.Trim();
                DateTime updatedAt = subRole.UpdatedAt == default ? createdAt : subRole.UpdatedAt;

                const string insertQuery = @"
                    INSERT INTO ""SubRoles""
                    (""SubRoleID"", ""RoleID"", ""SubRoleName"", ""IsDefault"", ""IsActive"",
                     ""CanManageUsers"", ""CanManageRoles"", ""CanManageBranches"", ""CanManageStaff"",
                     ""CanManageProducts"", ""CanManageInventory"", ""CanManageStock"", ""CanManageSuppliers"",
                     ""CanManageCustomers"", ""CanApprovePurchases"", ""CanManageExpenses"", ""CanApproveExpenses"",
                     ""CanProcessSales"", ""CanProcessReturns"", ""CanApplyDiscounts"", ""CanVoidTransactions"",
                     ""CanCloseRegister"", ""CanViewBranchReports"", ""CanViewReports"", ""CanExportData"",
                     ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt"")
                    VALUES
                    (@SubRoleID, @RoleID, @SubRoleName, @IsDefault, @IsActive,
                     @CanManageUsers, @CanManageRoles, @CanManageBranches, @CanManageStaff,
                     @CanManageProducts, @CanManageInventory, @CanManageStock, @CanManageSuppliers,
                     @CanManageCustomers, @CanApprovePurchases, @CanManageExpenses, @CanApproveExpenses,
                     @CanProcessSales, @CanProcessReturns, @CanApplyDiscounts, @CanVoidTransactions,
                     @CanCloseRegister, @CanViewBranchReports, @CanViewReports, @CanExportData,
                     @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(insertQuery, conn, tx);
                cmd.Parameters.AddWithValue("@SubRoleID", normalizedSubRoleID);
                cmd.Parameters.AddWithValue("@RoleID", normalizedRoleID);
                cmd.Parameters.AddWithValue("@SubRoleName", subRole.SubRoleName.Trim());
                cmd.Parameters.AddWithValue("@IsDefault", subRole.IsDefault);
                cmd.Parameters.AddWithValue("@IsActive", subRole.IsActive);
                cmd.Parameters.AddWithValue("@CanManageUsers", subRole.CanManageUsers);
                cmd.Parameters.AddWithValue("@CanManageRoles", subRole.CanManageRoles);
                cmd.Parameters.AddWithValue("@CanManageBranches", subRole.CanManageBranches);
                cmd.Parameters.AddWithValue("@CanManageStaff", subRole.CanManageStaff);
                cmd.Parameters.AddWithValue("@CanManageProducts", subRole.CanManageProducts);
                cmd.Parameters.AddWithValue("@CanManageInventory", subRole.CanManageInventory);
                cmd.Parameters.AddWithValue("@CanManageStock", subRole.CanManageStock);
                cmd.Parameters.AddWithValue("@CanManageSuppliers", subRole.CanManageSuppliers);
                cmd.Parameters.AddWithValue("@CanManageCustomers", subRole.CanManageCustomers);
                cmd.Parameters.AddWithValue("@CanApprovePurchases", subRole.CanApprovePurchases);
                cmd.Parameters.AddWithValue("@CanManageExpenses", subRole.CanManageExpenses);
                cmd.Parameters.AddWithValue("@CanApproveExpenses", subRole.CanApproveExpenses);
                cmd.Parameters.AddWithValue("@CanProcessSales", subRole.CanProcessSales);
                cmd.Parameters.AddWithValue("@CanProcessReturns", subRole.CanProcessReturns);
                cmd.Parameters.AddWithValue("@CanApplyDiscounts", subRole.CanApplyDiscounts);
                cmd.Parameters.AddWithValue("@CanVoidTransactions", subRole.CanVoidTransactions);
                cmd.Parameters.AddWithValue("@CanCloseRegister", subRole.CanCloseRegister);
                cmd.Parameters.AddWithValue("@CanViewBranchReports", subRole.CanViewBranchReports);
                cmd.Parameters.AddWithValue("@CanViewReports", subRole.CanViewReports);
                cmd.Parameters.AddWithValue("@CanExportData", subRole.CanExportData);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
                cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);
                cmd.Parameters.AddWithValue("@UpdatedAt", updatedAt);

                int rowsAffected = cmd.ExecuteNonQuery();
                tx.Commit();

                subRole.SubRoleID = normalizedSubRoleID;
                subRole.RoleID = normalizedRoleID;
                return rowsAffected > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23505")
            {
                if (pex.ConstraintName != null && pex.ConstraintName.Contains("SubRoleName", StringComparison.OrdinalIgnoreCase))
                    errorMessage = "Sub-Role Name already exists for the selected Role.";
                else if (pex.ConstraintName != null && pex.ConstraintName.Contains("OneDefaultPerRole", StringComparison.OrdinalIgnoreCase))
                    errorMessage = "An active default Sub-Role already exists for this Role.";
                else
                    errorMessage = "Sub-Role ID already exists.";
                return false;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                errorMessage = "Selected parent Role does not exist.";
                return false;
            }
            catch (PostgresException pex) when (pex.SqlState == "23514")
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
        /// Retrieves sub-roles joined with their parent RoleName.
        /// </summary>
        public static List<SubRole> GetAllSubRoles(string? roleID = null, bool activeOnly = false)
        {
            EnsureTablesCreated();
            var list = new List<SubRole>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = @"
                    SELECT sr.""SubRoleID"", sr.""RoleID"", ur.""RoleName"", sr.""SubRoleName"",
                           sr.""IsDefault"", sr.""IsActive"",
                           sr.""CanManageUsers"", sr.""CanManageRoles"", sr.""CanManageBranches"", sr.""CanManageStaff"",
                           sr.""CanManageProducts"", sr.""CanManageInventory"", sr.""CanManageStock"", sr.""CanManageSuppliers"",
                           sr.""CanManageCustomers"", sr.""CanApprovePurchases"", sr.""CanManageExpenses"", sr.""CanApproveExpenses"",
                           sr.""CanProcessSales"", sr.""CanProcessReturns"", sr.""CanApplyDiscounts"", sr.""CanVoidTransactions"",
                           sr.""CanCloseRegister"", sr.""CanViewBranchReports"", sr.""CanViewReports"", sr.""CanExportData"",
                           sr.""CreatedBy"", sr.""CreatedAt"", sr.""UpdatedBy"", sr.""UpdatedAt""
                    FROM ""SubRoles"" sr
                    INNER JOIN ""UserRoles"" ur ON ur.""RoleID"" = sr.""RoleID""
                    WHERE (@RoleID IS NULL OR LOWER(sr.""RoleID"") = LOWER(@RoleID))
                      AND (@ActiveOnly = FALSE OR sr.""IsActive"" = TRUE)
                    ORDER BY ur.""HierarchyLevel"" ASC, sr.""IsDefault"" DESC, sr.""SubRoleName"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleID", string.IsNullOrWhiteSpace(roleID) ? DBNull.Value : roleID.Trim());
                cmd.Parameters.AddWithValue("@ActiveOnly", activeOnly);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SubRole(
                        subRoleID: reader.GetString(0),
                        roleID: reader.GetString(1),
                        roleName: reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        subRoleName: reader.GetString(3),
                        isDefault: !reader.IsDBNull(4) && reader.GetBoolean(4),
                        isActive: reader.IsDBNull(5) || reader.GetBoolean(5),
                        canManageUsers: !reader.IsDBNull(6) && reader.GetBoolean(6),
                        canManageRoles: !reader.IsDBNull(7) && reader.GetBoolean(7),
                        canManageBranches: !reader.IsDBNull(8) && reader.GetBoolean(8),
                        canManageStaff: !reader.IsDBNull(9) && reader.GetBoolean(9),
                        canManageProducts: !reader.IsDBNull(10) && reader.GetBoolean(10),
                        canManageInventory: !reader.IsDBNull(11) && reader.GetBoolean(11),
                        canManageStock: !reader.IsDBNull(12) && reader.GetBoolean(12),
                        canManageSuppliers: !reader.IsDBNull(13) && reader.GetBoolean(13),
                        canManageCustomers: !reader.IsDBNull(14) && reader.GetBoolean(14),
                        canApprovePurchases: !reader.IsDBNull(15) && reader.GetBoolean(15),
                        canManageExpenses: !reader.IsDBNull(16) && reader.GetBoolean(16),
                        canApproveExpenses: !reader.IsDBNull(17) && reader.GetBoolean(17),
                        canProcessSales: !reader.IsDBNull(18) && reader.GetBoolean(18),
                        canProcessReturns: !reader.IsDBNull(19) && reader.GetBoolean(19),
                        canApplyDiscounts: !reader.IsDBNull(20) && reader.GetBoolean(20),
                        canVoidTransactions: !reader.IsDBNull(21) && reader.GetBoolean(21),
                        canCloseRegister: !reader.IsDBNull(22) && reader.GetBoolean(22),
                        canViewBranchReports: !reader.IsDBNull(23) && reader.GetBoolean(23),
                        canViewReports: !reader.IsDBNull(24) && reader.GetBoolean(24),
                        canExportData: !reader.IsDBNull(25) && reader.GetBoolean(25),
                        createdBy: reader.IsDBNull(26) ? string.Empty : reader.GetString(26),
                        createdAt: reader.IsDBNull(27) ? DateTime.Now : reader.GetDateTime(27),
                        updatedBy: reader.IsDBNull(28) ? string.Empty : reader.GetString(28),
                        updatedAt: reader.IsDBNull(29) ? DateTime.Now : reader.GetDateTime(29)
                    ));
                }
            }
            catch
            {
            }

            return list;
        }
    }
}
