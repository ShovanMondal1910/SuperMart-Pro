using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class CategoryController
    {
        private static bool _tableEnsured;

        public static readonly IReadOnlyList<string> AllowedStorageTypes = new[]
        {
            "Ambient", "Chilled", "Frozen", "Fragile / Hazmat"
        };

        public static void EnsureTableCreated()
        {
            if (_tableEnsured) return;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Categories"" (
                        ""CategoryID""              VARCHAR(50)   PRIMARY KEY,
                        ""CategoryCode""            VARCHAR(30)   NULL,
                        ""CategoryName""            VARCHAR(100)  NOT NULL,
                        ""ParentCategoryID""        VARCHAR(50)   NULL REFERENCES ""Categories"" (""CategoryID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""DefaultVatPercent""       NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
                        ""DefaultStorageType""      VARCHAR(30)   NOT NULL DEFAULT 'Ambient',
                        ""DefaultTrackExpiry""      BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""DefaultAllowReturn""      BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""DefaultReturnWindowDays"" INTEGER       NOT NULL DEFAULT 7,
                        ""DisplayOrder""            INTEGER       NOT NULL DEFAULT 0,
                        ""Description""             TEXT          NULL,
                        ""IsActive""                BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CreatedBy""               VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""CreatedAt""               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""               VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedAt""               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Categories_CategoryID_Lower""
                        ON ""Categories"" (LOWER(""CategoryID""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Categories_Name_Parent_Lower""
                        ON ""Categories"" (LOWER(""CategoryName""), COALESCE(LOWER(""ParentCategoryID""), ''));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Categories_Code_Lower""
                        ON ""Categories"" (LOWER(""CategoryCode""))
                        WHERE ""CategoryCode"" IS NOT NULL;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                _tableEnsured = true;
            }
            catch
            {
            }
        }

        public static bool IsValidCode(string? code) =>
            !string.IsNullOrWhiteSpace(code) &&
            Regex.IsMatch(code.Trim(), @"^[A-Za-z0-9\-_]{2,30}$");

        public static bool ValidateCategory(Category? category, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (category == null)
            {
                errorMessage = "Category data cannot be null.";
                return false;
            }

            if (!UserController.IsValidID(category.CategoryID))
            {
                errorMessage = "Category ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(category.CategoryName) || category.CategoryName.Trim().Length > 100)
            {
                errorMessage = "Category Name is required (1-100 characters).";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(category.CategoryCode) && !IsValidCode(category.CategoryCode))
            {
                errorMessage = "Category Code must be 2-30 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(category.ParentCategoryID))
            {
                if (!UserController.IsValidID(category.ParentCategoryID))
                {
                    errorMessage = "Invalid Parent Category ID.";
                    return false;
                }

                if (string.Equals(category.ParentCategoryID.Trim(), category.CategoryID.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "A Category cannot be its own Parent Category.";
                    return false;
                }
            }

            if (category.DefaultVatPercent < 0m || category.DefaultVatPercent > 100m)
            {
                errorMessage = "Default VAT % must be between 0 and 100.";
                return false;
            }

            if (!AllowedStorageTypes.Any(s => string.Equals(s, category.DefaultStorageType?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Default Storage Type.";
                return false;
            }

            if (category.DefaultReturnWindowDays < 0)
            {
                errorMessage = "Return Window Days cannot be negative.";
                return false;
            }

            return true;
        }

        public static bool AddCategory(Category category, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateCategory(category, out errorMessage))
                return false;

            EnsureTableCreated();

            if (IsCategoryIDExists(category.CategoryID))
            {
                errorMessage = "Category ID already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(category.CategoryCode) && IsCategoryCodeExists(category.CategoryCode))
            {
                errorMessage = "Category Code already exists.";
                return false;
            }

            if (IsCategoryNameExists(category.CategoryName, category.ParentCategoryID))
            {
                errorMessage = "A Category with the same name already exists under this parent.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(category.ParentCategoryID) && !IsCategoryIDExists(category.ParentCategoryID))
            {
                errorMessage = "Selected Parent Category does not exist.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    INSERT INTO ""Categories"" (
                        ""CategoryID"", ""CategoryCode"", ""CategoryName"", ""ParentCategoryID"",
                        ""DefaultVatPercent"", ""DefaultStorageType"", ""DefaultTrackExpiry"",
                        ""DefaultAllowReturn"", ""DefaultReturnWindowDays"", ""DisplayOrder"",
                        ""Description"", ""IsActive"", ""CreatedBy"", ""UpdatedBy""
                    ) VALUES (
                        @CategoryID, @CategoryCode, @CategoryName, @ParentCategoryID,
                        @DefaultVatPercent, @DefaultStorageType, @DefaultTrackExpiry,
                        @DefaultAllowReturn, @DefaultReturnWindowDays, @DisplayOrder,
                        @Description, @IsActive, @CreatedBy, @UpdatedBy
                    );";

                using var cmd = new NpgsqlCommand(query, conn);
                BindParameters(cmd, category);
                cmd.ExecuteNonQuery();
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

        public static bool UpdateCategory(Category category, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateCategory(category, out errorMessage))
                return false;

            EnsureTableCreated();

            if (!string.IsNullOrWhiteSpace(category.CategoryCode) &&
                IsCategoryCodeExists(category.CategoryCode, category.CategoryID))
            {
                errorMessage = "Another Category already uses this Code.";
                return false;
            }

            if (IsCategoryNameExists(category.CategoryName, category.ParentCategoryID, category.CategoryID))
            {
                errorMessage = "Another Category with the same name already exists under this parent.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(category.ParentCategoryID))
            {
                if (!IsCategoryIDExists(category.ParentCategoryID))
                {
                    errorMessage = "Selected Parent Category does not exist.";
                    return false;
                }

                if (WouldCreateCycle(category.CategoryID, category.ParentCategoryID))
                {
                    errorMessage = "Invalid Parent Category: circular hierarchy is not allowed.";
                    return false;
                }
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    UPDATE ""Categories"" SET
                        ""CategoryCode"" = @CategoryCode,
                        ""CategoryName"" = @CategoryName,
                        ""ParentCategoryID"" = @ParentCategoryID,
                        ""DefaultVatPercent"" = @DefaultVatPercent,
                        ""DefaultStorageType"" = @DefaultStorageType,
                        ""DefaultTrackExpiry"" = @DefaultTrackExpiry,
                        ""DefaultAllowReturn"" = @DefaultAllowReturn,
                        ""DefaultReturnWindowDays"" = @DefaultReturnWindowDays,
                        ""DisplayOrder"" = @DisplayOrder,
                        ""Description"" = @Description,
                        ""IsActive"" = @IsActive,
                        ""UpdatedBy"" = @UpdatedBy,
                        ""UpdatedAt"" = CURRENT_TIMESTAMP
                    WHERE LOWER(""CategoryID"") = LOWER(@CategoryID);";

                using var cmd = new NpgsqlCommand(query, conn);
                BindParameters(cmd, category);
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Category not found.";
                    return false;
                }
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

        public static bool DeleteCategory(string categoryID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(categoryID))
            {
                errorMessage = "Category ID is required.";
                return false;
            }

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"DELETE FROM ""Categories"" WHERE LOWER(""CategoryID"") = LOWER(@CategoryID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoryID", categoryID.Trim());
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Category not found.";
                    return false;
                }
                return true;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                errorMessage = "Cannot delete this Category because products or subcategories reference it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static List<Category> GetAllCategories(bool activeOnly = false)
        {
            var list = new List<Category>();
            EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string where = activeOnly ? @"WHERE ""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT ""CategoryID"", COALESCE(""CategoryCode"", ''), ""CategoryName"",
                           COALESCE(""ParentCategoryID"", ''), ""DefaultVatPercent"", ""DefaultStorageType"",
                           ""DefaultTrackExpiry"", ""DefaultAllowReturn"", ""DefaultReturnWindowDays"",
                           ""DisplayOrder"", COALESCE(""Description"", ''), ""IsActive"",
                           ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                    FROM ""Categories""
                    {where}
                    ORDER BY ""DisplayOrder"" ASC, ""CategoryName"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(ReadCategory(r));
                }

                Dictionary<string, Category> map = list.ToDictionary(c => c.CategoryID, StringComparer.OrdinalIgnoreCase);
                foreach (Category c in list)
                {
                    if (!string.IsNullOrWhiteSpace(c.ParentCategoryID) && map.TryGetValue(c.ParentCategoryID, out Category? parent))
                        c.ParentCategory = parent;
                }
            }
            catch
            {
            }

            return list;
        }

        public static List<Category> SearchCategories(string keyword, bool activeOnly = false)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllCategories(activeOnly);

            string kw = keyword.Trim();
            return GetAllCategories(activeOnly)
                .Where(c => c.CategoryID.Contains(kw, StringComparison.OrdinalIgnoreCase)
                         || c.CategoryName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                         || c.CategoryCode.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public static bool IsCategoryIDExists(string categoryID) =>
            ExistsQuery(@"SELECT COUNT(*) FROM ""Categories"" WHERE LOWER(""CategoryID"") = LOWER(@Val);", categoryID);

        public static bool IsCategoryCodeExists(string code, string? excludeCategoryID = null) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Categories"" WHERE LOWER(""CategoryCode"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Categories"" WHERE LOWER(""CategoryCode"") = LOWER(@Val) AND LOWER(""CategoryID"") <> LOWER(@Ex);",
                code, excludeCategoryID);

        public static bool IsCategoryNameExists(string name, string? parentCategoryID, string? excludeCategoryID = null)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string query = string.IsNullOrWhiteSpace(excludeCategoryID)
                    ? @"SELECT COUNT(*) FROM ""Categories"" WHERE LOWER(""CategoryName"") = LOWER(@Name) AND COALESCE(LOWER(""ParentCategoryID""), '') = COALESCE(LOWER(@ParentID), '');"
                    : @"SELECT COUNT(*) FROM ""Categories"" WHERE LOWER(""CategoryName"") = LOWER(@Name) AND COALESCE(LOWER(""ParentCategoryID""), '') = COALESCE(LOWER(@ParentID), '') AND LOWER(""CategoryID"") <> LOWER(@Ex);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name.Trim());
                cmd.Parameters.AddWithValue("@ParentID", string.IsNullOrWhiteSpace(parentCategoryID) ? string.Empty : parentCategoryID.Trim());
                if (!string.IsNullOrWhiteSpace(excludeCategoryID))
                    cmd.Parameters.AddWithValue("@Ex", excludeCategoryID.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool WouldCreateCycle(string categoryID, string proposedParentID)
        {
            Dictionary<string, Category> map = GetAllCategories()
                .ToDictionary(c => c.CategoryID, StringComparer.OrdinalIgnoreCase);
            string current = proposedParentID.Trim();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { categoryID.Trim() };

            while (!string.IsNullOrWhiteSpace(current))
            {
                if (!visited.Add(current))
                    return true;
                if (!map.TryGetValue(current, out Category? node))
                    break;
                current = node.ParentCategoryID;
            }
            return false;
        }

        private static void BindParameters(NpgsqlCommand cmd, Category c)
        {
            string storage = AllowedStorageTypes.FirstOrDefault(s =>
                string.Equals(s, c.DefaultStorageType?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "Ambient";

            cmd.Parameters.AddWithValue("@CategoryID", c.CategoryID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@CategoryCode", string.IsNullOrWhiteSpace(c.CategoryCode) ? DBNull.Value : c.CategoryCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@CategoryName", c.CategoryName.Trim());
            cmd.Parameters.AddWithValue("@ParentCategoryID", string.IsNullOrWhiteSpace(c.ParentCategoryID) ? DBNull.Value : c.ParentCategoryID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@DefaultVatPercent", c.DefaultVatPercent);
            cmd.Parameters.AddWithValue("@DefaultStorageType", storage);
            cmd.Parameters.AddWithValue("@DefaultTrackExpiry", c.DefaultTrackExpiry);
            cmd.Parameters.AddWithValue("@DefaultAllowReturn", c.DefaultAllowReturn);
            cmd.Parameters.AddWithValue("@DefaultReturnWindowDays", c.DefaultReturnWindowDays);
            cmd.Parameters.AddWithValue("@DisplayOrder", c.DisplayOrder);
            cmd.Parameters.AddWithValue("@Description", UserController.DbNullIfWhiteSpace(c.Description));
            cmd.Parameters.AddWithValue("@IsActive", c.IsActive);
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(c.CreatedBy) ? "System" : c.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(c.UpdatedBy) ? "System" : c.UpdatedBy.Trim());
        }

        private static Category ReadCategory(NpgsqlDataReader r)
        {
            return new Category(
                categoryID: r.GetString(0),
                categoryCode: r.GetString(1),
                categoryName: r.GetString(2),
                parentCategoryID: r.GetString(3),
                defaultVatPercent: r.GetDecimal(4),
                defaultStorageType: r.GetString(5),
                defaultTrackExpiry: r.GetBoolean(6),
                defaultAllowReturn: r.GetBoolean(7),
                defaultReturnWindowDays: r.GetInt32(8),
                displayOrder: r.GetInt32(9),
                description: r.GetString(10),
                isActive: r.GetBoolean(11),
                createdBy: r.GetString(12),
                createdAt: r.GetDateTime(13),
                updatedBy: r.GetString(14),
                updatedAt: r.GetDateTime(15));
        }

        private static bool ExistsQuery(string sql, string? val)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Val", val.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool ExistsWithExclude(string sqlNoEx, string sqlWithEx, string? val, string? excludeId)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                string sql = string.IsNullOrWhiteSpace(excludeId) ? sqlNoEx : sqlWithEx;
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Val", val.Trim());
                if (!string.IsNullOrWhiteSpace(excludeId))
                    cmd.Parameters.AddWithValue("@Ex", excludeId.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        private static string MapPostgresError(PostgresException pex)
        {
            if (pex.SqlState == "23505" && pex.ConstraintName != null)
            {
                if (pex.ConstraintName.Contains("Code", StringComparison.OrdinalIgnoreCase))
                    return "Category Code already exists.";
                if (pex.ConstraintName.Contains("Name", StringComparison.OrdinalIgnoreCase))
                    return "Category Name already exists under this parent.";
                return "Category ID already exists.";
            }
            return pex.MessageText;
        }
    }
}
