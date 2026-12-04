using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class BrandController
    {
        private static bool _tableEnsured;

        public static void EnsureTableCreated()
        {
            if (_tableEnsured) return;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Brands"" (
                        ""BrandID""          VARCHAR(50)  PRIMARY KEY,
                        ""BrandCode""        VARCHAR(30)  NULL,
                        ""BrandName""        VARCHAR(120) NOT NULL,
                        ""ManufacturerName"" VARCHAR(150) NULL,
                        ""CountryOfOrigin""  VARCHAR(80)  NULL,
                        ""Website""          VARCHAR(200) NULL,
                        ""Logo""             BYTEA        NULL,
                        ""Description""      TEXT         NULL,
                        ""IsActive""         BOOLEAN      NOT NULL DEFAULT TRUE,
                        ""CreatedBy""        VARCHAR(50)  NOT NULL DEFAULT 'System',
                        ""CreatedAt""        TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""        VARCHAR(50)  NOT NULL DEFAULT 'System',
                        ""UpdatedAt""        TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Brands_BrandID_Lower""
                        ON ""Brands"" (LOWER(""BrandID""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Brands_BrandName_Lower""
                        ON ""Brands"" (LOWER(""BrandName""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Brands_BrandCode_Lower""
                        ON ""Brands"" (LOWER(""BrandCode""))
                        WHERE ""BrandCode"" IS NOT NULL;";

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

        public static bool ValidateBrand(Brand? brand, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (brand == null)
            {
                errorMessage = "Brand data cannot be null.";
                return false;
            }

            if (!UserController.IsValidID(brand.BrandID))
            {
                errorMessage = "Brand ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(brand.BrandName) || brand.BrandName.Trim().Length > 120)
            {
                errorMessage = "Brand Name is required (1-120 characters).";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(brand.BrandCode) && !IsValidCode(brand.BrandCode))
            {
                errorMessage = "Brand Code must be 2-30 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (brand.Logo != null && brand.Logo.Length > UserController.MaxPhotoBytes)
            {
                errorMessage = "Brand Logo cannot exceed 5 MB.";
                return false;
            }

            return true;
        }

        public static bool AddBrand(Brand brand, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateBrand(brand, out errorMessage))
                return false;

            EnsureTableCreated();

            if (IsBrandIDExists(brand.BrandID))
            {
                errorMessage = "Brand ID already exists.";
                return false;
            }

            if (IsBrandNameExists(brand.BrandName))
            {
                errorMessage = "Brand Name already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(brand.BrandCode) && IsBrandCodeExists(brand.BrandCode))
            {
                errorMessage = "Brand Code already exists.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    INSERT INTO ""Brands"" (
                        ""BrandID"", ""BrandCode"", ""BrandName"", ""ManufacturerName"",
                        ""CountryOfOrigin"", ""Website"", ""Logo"", ""Description"",
                        ""IsActive"", ""CreatedBy"", ""UpdatedBy""
                    ) VALUES (
                        @BrandID, @BrandCode, @BrandName, @ManufacturerName,
                        @CountryOfOrigin, @Website, @Logo, @Description,
                        @IsActive, @CreatedBy, @UpdatedBy
                    );";

                using var cmd = new NpgsqlCommand(query, conn);
                BindParameters(cmd, brand);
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

        public static bool UpdateBrand(Brand brand, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateBrand(brand, out errorMessage))
                return false;

            EnsureTableCreated();

            if (IsBrandNameExists(brand.BrandName, brand.BrandID))
            {
                errorMessage = "Another Brand already uses this Name.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(brand.BrandCode) && IsBrandCodeExists(brand.BrandCode, brand.BrandID))
            {
                errorMessage = "Another Brand already uses this Code.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    UPDATE ""Brands"" SET
                        ""BrandCode"" = @BrandCode,
                        ""BrandName"" = @BrandName,
                        ""ManufacturerName"" = @ManufacturerName,
                        ""CountryOfOrigin"" = @CountryOfOrigin,
                        ""Website"" = @Website,
                        ""Logo"" = @Logo,
                        ""Description"" = @Description,
                        ""IsActive"" = @IsActive,
                        ""UpdatedBy"" = @UpdatedBy,
                        ""UpdatedAt"" = CURRENT_TIMESTAMP
                    WHERE LOWER(""BrandID"") = LOWER(@BrandID);";

                using var cmd = new NpgsqlCommand(query, conn);
                BindParameters(cmd, brand);
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Brand not found.";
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

        public static bool DeleteBrand(string brandID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(brandID))
            {
                errorMessage = "Brand ID is required.";
                return false;
            }

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"DELETE FROM ""Brands"" WHERE LOWER(""BrandID"") = LOWER(@BrandID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BrandID", brandID.Trim());
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Brand not found.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static List<Brand> GetAllBrands(bool activeOnly = false)
        {
            var list = new List<Brand>();
            EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string where = activeOnly ? @"WHERE ""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT ""BrandID"", COALESCE(""BrandCode"", ''), ""BrandName"",
                           COALESCE(""ManufacturerName"", ''), COALESCE(""CountryOfOrigin"", ''),
                           COALESCE(""Website"", ''), ""Logo"", COALESCE(""Description"", ''),
                           ""IsActive"", ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                    FROM ""Brands""
                    {where}
                    ORDER BY ""BrandName"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Brand(
                        brandID: r.GetString(0),
                        brandCode: r.GetString(1),
                        brandName: r.GetString(2),
                        manufacturerName: r.GetString(3),
                        countryOfOrigin: r.GetString(4),
                        website: r.GetString(5),
                        logo: r.IsDBNull(6) ? Array.Empty<byte>() : (byte[])r[6],
                        description: r.GetString(7),
                        isActive: r.GetBoolean(8),
                        createdBy: r.GetString(9),
                        createdAt: r.GetDateTime(10),
                        updatedBy: r.GetString(11),
                        updatedAt: r.GetDateTime(12)));
                }
            }
            catch
            {
            }

            return list;
        }

        public static bool IsBrandIDExists(string brandID) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandID"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandID"") = LOWER(@Val);",
                brandID, null);

        public static bool IsBrandNameExists(string brandName, string? excludeBrandID = null) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandName"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandName"") = LOWER(@Val) AND LOWER(""BrandID"") <> LOWER(@Ex);",
                brandName, excludeBrandID);

        public static bool IsBrandCodeExists(string brandCode, string? excludeBrandID = null) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandCode"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Brands"" WHERE LOWER(""BrandCode"") = LOWER(@Val) AND LOWER(""BrandID"") <> LOWER(@Ex);",
                brandCode, excludeBrandID);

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

        private static void BindParameters(NpgsqlCommand cmd, Brand b)
        {
            cmd.Parameters.AddWithValue("@BrandID", b.BrandID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@BrandCode", string.IsNullOrWhiteSpace(b.BrandCode) ? DBNull.Value : b.BrandCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@BrandName", b.BrandName.Trim());
            cmd.Parameters.AddWithValue("@ManufacturerName", UserController.DbNullIfWhiteSpace(b.ManufacturerName));
            cmd.Parameters.AddWithValue("@CountryOfOrigin", UserController.DbNullIfWhiteSpace(b.CountryOfOrigin));
            cmd.Parameters.AddWithValue("@Website", UserController.DbNullIfWhiteSpace(b.Website));
            cmd.Parameters.AddWithValue("@Logo", (b.Logo == null || b.Logo.Length == 0) ? DBNull.Value : b.Logo);
            cmd.Parameters.AddWithValue("@Description", UserController.DbNullIfWhiteSpace(b.Description));
            cmd.Parameters.AddWithValue("@IsActive", b.IsActive);
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(b.CreatedBy) ? "System" : b.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(b.UpdatedBy) ? "System" : b.UpdatedBy.Trim());
        }

        private static string MapPostgresError(PostgresException pex)
        {
            if (pex.SqlState == "23505" && pex.ConstraintName != null)
            {
                if (pex.ConstraintName.Contains("BrandName", StringComparison.OrdinalIgnoreCase))
                    return "Brand Name already exists.";
                if (pex.ConstraintName.Contains("BrandCode", StringComparison.OrdinalIgnoreCase))
                    return "Brand Code already exists.";
                return "Brand ID already exists.";
            }
            return pex.MessageText;
        }
    }
}
