using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class ProductController
    {
        private static bool _tablesEnsured;

        public static readonly IReadOnlyList<string> AllowedProductTypes = new[]
        {
            "Standard", "Weighted/Bulk", "Pack/Bundle", "Perishable", "NonStock/Service"
        };

        public static readonly IReadOnlyList<string> AllowedBaseUnits = new[]
        {
            "PCS", "KG", "G", "L", "ML", "PACK", "BOX", "CARTON"
        };

        public static readonly IReadOnlyList<string> AllowedStorageTypes = new[]
        {
            "Ambient", "Chilled", "Frozen", "Fragile / Hazmat"
        };

        public static readonly IReadOnlyList<string> AllowedTaxCategories = new[]
        {
            "Standard VAT", "Reduced VAT", "Zero-Rated", "Exempt"
        };

        public static readonly IReadOnlyList<string> AllowedStatuses = new[]
        {
            "Active", "Inactive", "Discontinued", "Seasonal"
        };

        public static void EnsureTablesCreated()
        {
            if (_tablesEnsured) return;

            CategoryController.EnsureTableCreated();
            BrandController.EnsureTableCreated();
            BranchController.EnsureTableCreated();
            UserController.EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Products"" (
                        ""ProductID""               VARCHAR(50)   PRIMARY KEY,
                        ""SKU""                     VARCHAR(60)   NOT NULL,
                        ""Barcode""                 VARCHAR(64)   NULL,
                        ""ProductName""             VARCHAR(180)  NOT NULL,
                        ""ShortName""               VARCHAR(40)   NULL,
                        ""ProductImage""            BYTEA         NULL,
                        ""Description""             TEXT          NULL,
                        ""CategoryID""              VARCHAR(50)   NOT NULL REFERENCES ""Categories"" (""CategoryID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""BrandID""                 VARCHAR(50)   NULL REFERENCES ""Brands"" (""BrandID"") ON UPDATE CASCADE ON DELETE SET NULL,
                        ""ProductType""             VARCHAR(30)   NOT NULL DEFAULT 'Standard',
                        ""BaseUnit""                VARCHAR(20)   NOT NULL DEFAULT 'PCS',
                        ""PackSizeLabel""           VARCHAR(60)   NULL,
                        ""StorageType""             VARCHAR(30)   NOT NULL DEFAULT 'Ambient',
                        ""IsWeightedItem""          BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""AllowDecimalQuantity""    BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TrackExpiry""             BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""TrackBatchLot""           BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""ShelfLifeDays""           INTEGER       NULL,
                        ""LastPurchaseCostPrice""   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""AverageCostPrice""        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""SellingPrice""            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MRP""                     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""MinSellingPrice""         NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""WholesalePrice""          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
                        ""TaxCategory""             VARCHAR(30)   NOT NULL DEFAULT 'Standard VAT',
                        ""HSCode""                  VARCHAR(30)   NULL,
                        ""VatPercent""              NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
                        ""IsTaxInclusive""          BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""AllowDiscount""           BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""MaxDiscountPercent""      NUMERIC(5,2)  NOT NULL DEFAULT 100.00,
                        ""AllowPriceOverrideAtPOS"" BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""DefaultSupplierID""       VARCHAR(50)   NULL,
                        ""ReorderLevel""            NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""ReorderQuantity""         NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""MinStockLevel""           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""MaxStockLevel""           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
                        ""AllowReturn""             BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""ReturnWindowDays""        INTEGER       NOT NULL DEFAULT 7,
                        ""Status""                  VARCHAR(25)   NOT NULL DEFAULT 'Active',
                        ""IsActive""                BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""IsAvailableForSale""      BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""IsLoyaltyEligible""       BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""IsAgeRestricted""         BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""MinAgeRequired""          INTEGER       NULL,
                        ""Notes""                   TEXT          NULL,
                        ""CreatedBy""               VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""CreatedAt""               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""               VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedAt""               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Products_ProductID_Lower""
                        ON ""Products"" (LOWER(""ProductID""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Products_SKU_Lower""
                        ON ""Products"" (LOWER(""SKU""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Products_Barcode_Lower""
                        ON ""Products"" (LOWER(""Barcode""))
                        WHERE ""Barcode"" IS NOT NULL;

                    CREATE TABLE IF NOT EXISTS ""ProductBarcodes"" (
                        ""ProductBarcodeID""         VARCHAR(50)   PRIMARY KEY,
                        ""ProductID""                VARCHAR(50)   NOT NULL REFERENCES ""Products"" (""ProductID"") ON UPDATE CASCADE ON DELETE CASCADE,
                        ""Barcode""                  VARCHAR(64)   NOT NULL,
                        ""BarcodeType""              VARCHAR(30)   NOT NULL DEFAULT 'EAN-13',
                        ""PackUnitName""             VARCHAR(20)   NOT NULL DEFAULT 'PCS',
                        ""UnitMultiplier""           NUMERIC(12,3) NOT NULL DEFAULT 1.000,
                        ""PackSellingPriceOverride"" NUMERIC(14,2) NULL,
                        ""IsPrimary""                BOOLEAN       NOT NULL DEFAULT FALSE,
                        ""IsActive""                 BOOLEAN       NOT NULL DEFAULT TRUE,
                        ""CreatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""CreatedAt""                TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedBy""                VARCHAR(50)   NOT NULL DEFAULT 'System',
                        ""UpdatedAt""                TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_ProductBarcodes_Barcode_Lower""
                        ON ""ProductBarcodes"" (LOWER(""Barcode""));";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                _tablesEnsured = true;
            }
            catch
            {
            }
        }

        public static bool IsValidSKU(string? sku) =>
            !string.IsNullOrWhiteSpace(sku) &&
            Regex.IsMatch(sku.Trim(), @"^[A-Za-z0-9\-_]{2,60}$");

        public static bool IsValidBarcode(string? barcode) =>
            !string.IsNullOrWhiteSpace(barcode) &&
            Regex.IsMatch(barcode.Trim(), @"^[A-Za-z0-9\-_]{3,64}$");

        public static bool ValidateProduct(Product? product, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (product == null)
            {
                errorMessage = "Product data cannot be null.";
                return false;
            }

            if (!UserController.IsValidID(product.ProductID))
            {
                errorMessage = "Product ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!IsValidSKU(product.SKU))
            {
                errorMessage = "SKU must be 2-60 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(product.Barcode) && !IsValidBarcode(product.Barcode))
            {
                errorMessage = "Barcode must be 3-64 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.ProductName) || product.ProductName.Trim().Length > 180)
            {
                errorMessage = "Product Name is required (1-180 characters).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.CategoryID))
            {
                errorMessage = "Category is required.";
                return false;
            }

            if (!AllowedProductTypes.Any(t => string.Equals(t, product.ProductType?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Product Type.";
                return false;
            }

            if (!AllowedBaseUnits.Any(u => string.Equals(u, product.BaseUnit?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Base Unit.";
                return false;
            }

            if (!AllowedStorageTypes.Any(s => string.Equals(s, product.StorageType?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Storage Type.";
                return false;
            }

            if (!AllowedTaxCategories.Any(t => string.Equals(t, product.TaxCategory?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Tax Category.";
                return false;
            }

            if (!AllowedStatuses.Any(s => string.Equals(s, product.Status?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Invalid Product Status.";
                return false;
            }

            if (product.ProductImage != null && product.ProductImage.Length > UserController.MaxPhotoBytes)
            {
                errorMessage = "Product image cannot exceed 5 MB.";
                return false;
            }

            if (product.LastPurchaseCostPrice < 0m || product.AverageCostPrice < 0m ||
                product.SellingPrice < 0m || product.MRP < 0m ||
                product.MinSellingPrice < 0m || product.WholesalePrice < 0m)
            {
                errorMessage = "Prices cannot be negative.";
                return false;
            }

            if (product.MinSellingPrice > 0m && product.SellingPrice > 0m && product.MinSellingPrice > product.SellingPrice)
            {
                errorMessage = "Minimum Selling Price cannot exceed Selling Price.";
                return false;
            }

            if (product.MRP > 0m && product.SellingPrice > product.MRP)
            {
                errorMessage = "Selling Price cannot exceed printed MRP.";
                return false;
            }

            if (product.VatPercent < 0m || product.VatPercent > 100m ||
                product.MaxDiscountPercent < 0m || product.MaxDiscountPercent > 100m)
            {
                errorMessage = "VAT % and Max Discount % must be between 0 and 100.";
                return false;
            }

            if (product.ReorderLevel < 0m || product.ReorderQuantity < 0m ||
                product.MinStockLevel < 0m || product.MaxStockLevel < 0m)
            {
                errorMessage = "Stock policy levels cannot be negative.";
                return false;
            }

            if (product.MaxStockLevel > 0m && product.MinStockLevel > product.MaxStockLevel)
            {
                errorMessage = "Min Stock Level cannot exceed Max Stock Level.";
                return false;
            }

            if (product.IsAgeRestricted && (!product.MinAgeRequired.HasValue || product.MinAgeRequired.Value <= 0))
            {
                errorMessage = "Minimum required age must be greater than 0 when Age Restricted is checked.";
                return false;
            }

            return true;
        }

        public static bool AddProduct(Product product, out string errorMessage, IEnumerable<ProductBarcode>? additionalBarcodes = null)
        {
            errorMessage = string.Empty;
            if (!ValidateProduct(product, out errorMessage))
                return false;

            EnsureTablesCreated();

            if (IsProductIDExists(product.ProductID))
            {
                errorMessage = "Product ID already exists.";
                return false;
            }

            if (IsSKUExists(product.SKU))
            {
                errorMessage = "SKU already exists.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(product.Barcode) && IsBarcodeExists(product.Barcode))
            {
                errorMessage = "Barcode is already assigned to another Product or Pack.";
                return false;
            }

            if (!CategoryController.IsCategoryIDExists(product.CategoryID))
            {
                errorMessage = "Selected Category does not exist.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(product.BrandID) && !BrandController.IsBrandIDExists(product.BrandID))
            {
                errorMessage = "Selected Brand does not exist.";
                return false;
            }

            List<ProductBarcode> barcodes = additionalBarcodes?.ToList() ?? product.AdditionalBarcodes ?? new List<ProductBarcode>();
            if (!ValidateAdditionalBarcodes(product.ProductID, product.Barcode, barcodes, out errorMessage))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                const string query = @"
                    INSERT INTO ""Products"" (
                        ""ProductID"", ""SKU"", ""Barcode"", ""ProductName"", ""ShortName"",
                        ""ProductImage"", ""Description"", ""CategoryID"", ""BrandID"",
                        ""ProductType"", ""BaseUnit"", ""PackSizeLabel"", ""StorageType"",
                        ""IsWeightedItem"", ""AllowDecimalQuantity"", ""TrackExpiry"", ""TrackBatchLot"", ""ShelfLifeDays"",
                        ""LastPurchaseCostPrice"", ""AverageCostPrice"", ""SellingPrice"", ""MRP"",
                        ""MinSellingPrice"", ""WholesalePrice"", ""TaxCategory"", ""HSCode"", ""VatPercent"",
                        ""IsTaxInclusive"", ""AllowDiscount"", ""MaxDiscountPercent"", ""AllowPriceOverrideAtPOS"",
                        ""DefaultSupplierID"", ""ReorderLevel"", ""ReorderQuantity"", ""MinStockLevel"", ""MaxStockLevel"",
                        ""AllowReturn"", ""ReturnWindowDays"", ""Status"", ""IsActive"", ""IsAvailableForSale"",
                        ""IsLoyaltyEligible"", ""IsAgeRestricted"", ""MinAgeRequired"", ""Notes"", ""CreatedBy"", ""UpdatedBy""
                    ) VALUES (
                        @ProductID, @SKU, @Barcode, @ProductName, @ShortName,
                        @ProductImage, @Description, @CategoryID, @BrandID,
                        @ProductType, @BaseUnit, @PackSizeLabel, @StorageType,
                        @IsWeightedItem, @AllowDecimalQuantity, @TrackExpiry, @TrackBatchLot, @ShelfLifeDays,
                        @LastPurchaseCostPrice, @AverageCostPrice, @SellingPrice, @MRP,
                        @MinSellingPrice, @WholesalePrice, @TaxCategory, @HSCode, @VatPercent,
                        @IsTaxInclusive, @AllowDiscount, @MaxDiscountPercent, @AllowPriceOverrideAtPOS,
                        @DefaultSupplierID, @ReorderLevel, @ReorderQuantity, @MinStockLevel, @MaxStockLevel,
                        @AllowReturn, @ReturnWindowDays, @Status, @IsActive, @IsAvailableForSale,
                        @IsLoyaltyEligible, @IsAgeRestricted, @MinAgeRequired, @Notes, @CreatedBy, @UpdatedBy
                    );";

                using (var cmd = new NpgsqlCommand(query, conn, tx))
                {
                    BindParameters(cmd, product);
                    cmd.ExecuteNonQuery();
                }

                SaveAdditionalBarcodes(conn, tx, product.ProductID, barcodes, product.CreatedBy);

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

        public static bool UpdateProduct(Product product, out string errorMessage, IEnumerable<ProductBarcode>? additionalBarcodes = null)
        {
            errorMessage = string.Empty;
            if (!ValidateProduct(product, out errorMessage))
                return false;

            EnsureTablesCreated();

            if (IsSKUExists(product.SKU, product.ProductID))
            {
                errorMessage = "Another Product already uses this SKU.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(product.Barcode) && IsBarcodeExists(product.Barcode, product.ProductID))
            {
                errorMessage = "Another Product already uses this Barcode.";
                return false;
            }

            if (!CategoryController.IsCategoryIDExists(product.CategoryID))
            {
                errorMessage = "Selected Category does not exist.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(product.BrandID) && !BrandController.IsBrandIDExists(product.BrandID))
            {
                errorMessage = "Selected Brand does not exist.";
                return false;
            }

            List<ProductBarcode>? barcodesToSave = additionalBarcodes?.ToList();
            if (barcodesToSave != null && !ValidateAdditionalBarcodes(product.ProductID, product.Barcode, barcodesToSave, out errorMessage))
                return false;

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                const string query = @"
                    UPDATE ""Products"" SET
                        ""SKU"" = @SKU,
                        ""Barcode"" = @Barcode,
                        ""ProductName"" = @ProductName,
                        ""ShortName"" = @ShortName,
                        ""ProductImage"" = @ProductImage,
                        ""Description"" = @Description,
                        ""CategoryID"" = @CategoryID,
                        ""BrandID"" = @BrandID,
                        ""ProductType"" = @ProductType,
                        ""BaseUnit"" = @BaseUnit,
                        ""PackSizeLabel"" = @PackSizeLabel,
                        ""StorageType"" = @StorageType,
                        ""IsWeightedItem"" = @IsWeightedItem,
                        ""AllowDecimalQuantity"" = @AllowDecimalQuantity,
                        ""TrackExpiry"" = @TrackExpiry,
                        ""TrackBatchLot"" = @TrackBatchLot,
                        ""ShelfLifeDays"" = @ShelfLifeDays,
                        ""LastPurchaseCostPrice"" = @LastPurchaseCostPrice,
                        ""AverageCostPrice"" = @AverageCostPrice,
                        ""SellingPrice"" = @SellingPrice,
                        ""MRP"" = @MRP,
                        ""MinSellingPrice"" = @MinSellingPrice,
                        ""WholesalePrice"" = @WholesalePrice,
                        ""TaxCategory"" = @TaxCategory,
                        ""HSCode"" = @HSCode,
                        ""VatPercent"" = @VatPercent,
                        ""IsTaxInclusive"" = @IsTaxInclusive,
                        ""AllowDiscount"" = @AllowDiscount,
                        ""MaxDiscountPercent"" = @MaxDiscountPercent,
                        ""AllowPriceOverrideAtPOS"" = @AllowPriceOverrideAtPOS,
                        ""DefaultSupplierID"" = @DefaultSupplierID,
                        ""ReorderLevel"" = @ReorderLevel,
                        ""ReorderQuantity"" = @ReorderQuantity,
                        ""MinStockLevel"" = @MinStockLevel,
                        ""MaxStockLevel"" = @MaxStockLevel,
                        ""AllowReturn"" = @AllowReturn,
                        ""ReturnWindowDays"" = @ReturnWindowDays,
                        ""Status"" = @Status,
                        ""IsActive"" = @IsActive,
                        ""IsAvailableForSale"" = @IsAvailableForSale,
                        ""IsLoyaltyEligible"" = @IsLoyaltyEligible,
                        ""IsAgeRestricted"" = @IsAgeRestricted,
                        ""MinAgeRequired"" = @MinAgeRequired,
                        ""Notes"" = @Notes,
                        ""UpdatedBy"" = @UpdatedBy,
                        ""UpdatedAt"" = CURRENT_TIMESTAMP
                    WHERE LOWER(""ProductID"") = LOWER(@ProductID);";

                using (var cmd = new NpgsqlCommand(query, conn, tx))
                {
                    BindParameters(cmd, product);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows <= 0)
                    {
                        tx.Rollback();
                        errorMessage = "Product not found.";
                        return false;
                    }
                }

                if (barcodesToSave != null)
                    SaveAdditionalBarcodes(conn, tx, product.ProductID, barcodesToSave, product.UpdatedBy);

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

        public static bool DeleteProduct(string productID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(productID))
            {
                errorMessage = "Product ID is required.";
                return false;
            }

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"DELETE FROM ""Products"" WHERE LOWER(""ProductID"") = LOWER(@ProductID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID.Trim());
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Product not found.";
                    return false;
                }
                return true;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                errorMessage = "Cannot delete this Product because batch or stock movement history references it. Mark it Inactive or Discontinued instead.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllColumns = @"
            p.""ProductID"", p.""SKU"", COALESCE(p.""Barcode"", ''), p.""ProductName"", COALESCE(p.""ShortName"", ''),
            p.""ProductImage"", COALESCE(p.""Description"", ''), p.""CategoryID"", COALESCE(p.""BrandID"", ''),
            p.""ProductType"", p.""BaseUnit"", COALESCE(p.""PackSizeLabel"", ''), p.""StorageType"",
            p.""IsWeightedItem"", p.""AllowDecimalQuantity"", p.""TrackExpiry"", p.""TrackBatchLot"", p.""ShelfLifeDays"",
            p.""LastPurchaseCostPrice"", p.""AverageCostPrice"", p.""SellingPrice"", p.""MRP"",
            p.""MinSellingPrice"", p.""WholesalePrice"", p.""TaxCategory"", COALESCE(p.""HSCode"", ''), p.""VatPercent"",
            p.""IsTaxInclusive"", p.""AllowDiscount"", p.""MaxDiscountPercent"", p.""AllowPriceOverrideAtPOS"",
            COALESCE(p.""DefaultSupplierID"", ''), p.""ReorderLevel"", p.""ReorderQuantity"", p.""MinStockLevel"", p.""MaxStockLevel"",
            p.""AllowReturn"", p.""ReturnWindowDays"", p.""Status"", p.""IsActive"", p.""IsAvailableForSale"",
            p.""IsLoyaltyEligible"", p.""IsAgeRestricted"", p.""MinAgeRequired"", COALESCE(p.""Notes"", ''),
            p.""CreatedBy"", p.""CreatedAt"", p.""UpdatedBy"", p.""UpdatedAt""";

        public static List<Product> GetAllProducts(bool activeOnly = false, bool availableForSaleOnly = false)
        {
            var list = new List<Product>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                var conditions = new List<string>();
                if (activeOnly) conditions.Add(@"p.""IsActive"" = TRUE");
                if (availableForSaleOnly) conditions.Add(@"p.""IsAvailableForSale"" = TRUE");
                string where = conditions.Count > 0 ? $"WHERE {string.Join(" AND ", conditions)}" : string.Empty;

                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""Products"" p
                    {where}
                    ORDER BY p.""ProductName"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(ReadProduct(r));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        public static List<Product> SearchProducts(string keyword, bool activeOnly = false)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllProducts(activeOnly);

            var list = new List<Product>();
            EnsureTablesCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string activeClause = activeOnly ? @"AND p.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""Products"" p
                    LEFT JOIN ""Categories"" c ON c.""CategoryID"" = p.""CategoryID""
                    LEFT JOIN ""Brands"" b ON b.""BrandID"" = p.""BrandID""
                    WHERE (
                        p.""ProductID"" ILIKE @kw
                        OR p.""SKU"" ILIKE @kw
                        OR COALESCE(p.""Barcode"", '') ILIKE @kw
                        OR p.""ProductName"" ILIKE @kw
                        OR COALESCE(p.""ShortName"", '') ILIKE @kw
                        OR COALESCE(c.""CategoryName"", '') ILIKE @kw
                        OR COALESCE(b.""BrandName"", '') ILIKE @kw
                        OR EXISTS (
                            SELECT 1 FROM ""ProductBarcodes"" pb
                            WHERE pb.""ProductID"" = p.""ProductID"" AND pb.""Barcode"" ILIKE @kw
                        )
                    ) {activeClause}
                    ORDER BY p.""ProductName"" ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add(ReadProduct(r));
                }

                FinalizeLoaded(list);
            }
            catch
            {
            }

            return list;
        }

        public static Product? GetProductByBarcodeOrSKU(string scanCode)
        {
            if (string.IsNullOrWhiteSpace(scanCode))
                return null;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllColumns}
                    FROM ""Products"" p
                    WHERE LOWER(COALESCE(p.""Barcode"", '')) = LOWER(@code)
                       OR LOWER(p.""SKU"") = LOWER(@code)
                       OR EXISTS (
                           SELECT 1 FROM ""ProductBarcodes"" pb
                           WHERE pb.""ProductID"" = p.""ProductID""
                             AND pb.""IsActive"" = TRUE
                             AND LOWER(pb.""Barcode"") = LOWER(@code)
                       )
                    LIMIT 1;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@code", scanCode.Trim());
                using var r = cmd.ExecuteReader();
                if (!r.Read()) return null;
                Product product = ReadProduct(r);
                r.Close();
                FinalizeLoaded(new[] { product });
                return product;
            }
            catch
            {
                return null;
            }
        }

        public static List<ProductBarcode> GetProductBarcodes(string productID)
        {
            var list = new List<ProductBarcode>();
            if (string.IsNullOrWhiteSpace(productID)) return list;

            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    SELECT ""ProductBarcodeID"", ""ProductID"", ""Barcode"", ""BarcodeType"",
                           ""PackUnitName"", ""UnitMultiplier"", ""PackSellingPriceOverride"",
                           ""IsPrimary"", ""IsActive"", ""CreatedBy"", ""CreatedAt"", ""UpdatedBy"", ""UpdatedAt""
                    FROM ""ProductBarcodes""
                    WHERE LOWER(""ProductID"") = LOWER(@pid)
                    ORDER BY ""IsPrimary"" DESC, ""UnitMultiplier"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", productID.Trim());
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new ProductBarcode(
                        productBarcodeID: r.GetString(0),
                        productID: r.GetString(1),
                        barcode: r.GetString(2),
                        barcodeType: r.GetString(3),
                        packUnitName: r.GetString(4),
                        unitMultiplier: r.GetDecimal(5),
                        packSellingPriceOverride: r.IsDBNull(6) ? null : r.GetDecimal(6),
                        isPrimary: r.GetBoolean(7),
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

        public static bool IsProductIDExists(string productID) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""ProductID"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""ProductID"") = LOWER(@Val);",
                productID, null);

        public static bool IsSKUExists(string sku, string? excludeProductID = null) =>
            ExistsWithExclude(
                @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""SKU"") = LOWER(@Val);",
                @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""SKU"") = LOWER(@Val) AND LOWER(""ProductID"") <> LOWER(@Ex);",
                sku, excludeProductID);

        public static bool IsBarcodeExists(string barcode, string? excludeProductID = null)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return false;
            EnsureTablesCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string pQuery = string.IsNullOrWhiteSpace(excludeProductID)
                    ? @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""Barcode"") = LOWER(@Val);"
                    : @"SELECT COUNT(*) FROM ""Products"" WHERE LOWER(""Barcode"") = LOWER(@Val) AND LOWER(""ProductID"") <> LOWER(@Ex);";

                using (var cmd = new NpgsqlCommand(pQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Val", barcode.Trim());
                    if (!string.IsNullOrWhiteSpace(excludeProductID))
                        cmd.Parameters.AddWithValue("@Ex", excludeProductID.Trim());
                    if (Convert.ToInt64(cmd.ExecuteScalar()) > 0)
                        return true;
                }

                string pbQuery = string.IsNullOrWhiteSpace(excludeProductID)
                    ? @"SELECT COUNT(*) FROM ""ProductBarcodes"" WHERE LOWER(""Barcode"") = LOWER(@Val);"
                    : @"SELECT COUNT(*) FROM ""ProductBarcodes"" WHERE LOWER(""Barcode"") = LOWER(@Val) AND LOWER(""ProductID"") <> LOWER(@Ex);";

                using (var cmd = new NpgsqlCommand(pbQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Val", barcode.Trim());
                    if (!string.IsNullOrWhiteSpace(excludeProductID))
                        cmd.Parameters.AddWithValue("@Ex", excludeProductID.Trim());
                    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool ValidateAdditionalBarcodes(string productID, string mainBarcode, List<ProductBarcode> barcodes, out string errorMessage)
        {
            errorMessage = string.Empty;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(mainBarcode))
                seen.Add(mainBarcode.Trim());

            foreach (ProductBarcode pb in barcodes)
            {
                if (!IsValidBarcode(pb.Barcode))
                {
                    errorMessage = $"Additional barcode '{pb.Barcode}' must be 3-64 valid characters.";
                    return false;
                }

                if (!seen.Add(pb.Barcode.Trim()))
                {
                    errorMessage = $"Duplicate barcode '{pb.Barcode}' in this Product.";
                    return false;
                }

                if (pb.UnitMultiplier <= 0m)
                {
                    errorMessage = $"Unit multiplier for barcode '{pb.Barcode}' must be greater than zero.";
                    return false;
                }

                if (IsBarcodeExists(pb.Barcode, productID))
                {
                    errorMessage = $"Additional barcode '{pb.Barcode}' is already used by another Product.";
                    return false;
                }
            }

            return true;
        }

        private static void SaveAdditionalBarcodes(NpgsqlConnection conn, NpgsqlTransaction tx, string productID, List<ProductBarcode> barcodes, string actor)
        {
            const string delQuery = @"DELETE FROM ""ProductBarcodes"" WHERE LOWER(""ProductID"") = LOWER(@pid);";
            using (var dCmd = new NpgsqlCommand(delQuery, conn, tx))
            {
                dCmd.Parameters.AddWithValue("@pid", productID.Trim().ToUpperInvariant());
                dCmd.ExecuteNonQuery();
            }

            const string insQuery = @"
                INSERT INTO ""ProductBarcodes"" (
                    ""ProductBarcodeID"", ""ProductID"", ""Barcode"", ""BarcodeType"",
                    ""PackUnitName"", ""UnitMultiplier"", ""PackSellingPriceOverride"",
                    ""IsPrimary"", ""IsActive"", ""CreatedBy"", ""UpdatedBy""
                ) VALUES (
                    @ProductBarcodeID, @ProductID, @Barcode, @BarcodeType,
                    @PackUnitName, @UnitMultiplier, @PackSellingPriceOverride,
                    @IsPrimary, @IsActive, @CreatedBy, @UpdatedBy
                );";

            string user = string.IsNullOrWhiteSpace(actor) ? "System" : actor.Trim();
            foreach (ProductBarcode pb in barcodes)
            {
                string pbId = string.IsNullOrWhiteSpace(pb.ProductBarcodeID)
                    ? ProductBarcodeIDGenarator.GenerateProductBarcodeID()
                    : pb.ProductBarcodeID.Trim().ToUpperInvariant();

                using var iCmd = new NpgsqlCommand(insQuery, conn, tx);
                iCmd.Parameters.AddWithValue("@ProductBarcodeID", pbId);
                iCmd.Parameters.AddWithValue("@ProductID", productID.Trim().ToUpperInvariant());
                iCmd.Parameters.AddWithValue("@Barcode", pb.Barcode.Trim());
                iCmd.Parameters.AddWithValue("@BarcodeType", string.IsNullOrWhiteSpace(pb.BarcodeType) ? "EAN-13" : pb.BarcodeType.Trim());
                iCmd.Parameters.AddWithValue("@PackUnitName", string.IsNullOrWhiteSpace(pb.PackUnitName) ? "PCS" : pb.PackUnitName.Trim().ToUpperInvariant());
                iCmd.Parameters.AddWithValue("@UnitMultiplier", pb.UnitMultiplier);
                iCmd.Parameters.AddWithValue("@PackSellingPriceOverride", pb.PackSellingPriceOverride.HasValue ? pb.PackSellingPriceOverride.Value : DBNull.Value);
                iCmd.Parameters.AddWithValue("@IsPrimary", pb.IsPrimary);
                iCmd.Parameters.AddWithValue("@IsActive", pb.IsActive);
                iCmd.Parameters.AddWithValue("@CreatedBy", user);
                iCmd.Parameters.AddWithValue("@UpdatedBy", user);
                iCmd.ExecuteNonQuery();
            }
        }

        private static void FinalizeLoaded(IEnumerable<Product> items)
        {
            List<Product> list = items.ToList();
            if (list.Count == 0) return;

            Dictionary<string, Category> catMap = CategoryController.GetAllCategories()
                .ToDictionary(c => c.CategoryID, StringComparer.OrdinalIgnoreCase);
            Dictionary<string, Brand> brandMap = BrandController.GetAllBrands()
                .ToDictionary(b => b.BrandID, StringComparer.OrdinalIgnoreCase);

            foreach (Product p in list)
            {
                if (!string.IsNullOrWhiteSpace(p.CategoryID) && catMap.TryGetValue(p.CategoryID, out Category? cat))
                    p.AssignedCategory = cat;
                if (!string.IsNullOrWhiteSpace(p.BrandID) && brandMap.TryGetValue(p.BrandID, out Brand? brand))
                    p.AssignedBrand = brand;
            }
        }

        private static Product ReadProduct(NpgsqlDataReader r)
        {
            return new Product(
                productID: r.GetString(0),
                sku: r.GetString(1),
                barcode: r.GetString(2),
                productName: r.GetString(3),
                shortName: r.GetString(4),
                productImage: r.IsDBNull(5) ? Array.Empty<byte>() : (byte[])r[5],
                description: r.GetString(6),
                categoryID: r.GetString(7),
                brandID: r.GetString(8),
                productType: r.GetString(9),
                baseUnit: r.GetString(10),
                packSizeLabel: r.GetString(11),
                storageType: r.GetString(12),
                isWeightedItem: r.GetBoolean(13),
                allowDecimalQuantity: r.GetBoolean(14),
                trackExpiry: r.GetBoolean(15),
                trackBatchLot: r.GetBoolean(16),
                shelfLifeDays: r.IsDBNull(17) ? null : r.GetInt32(17),
                lastPurchaseCostPrice: r.GetDecimal(18),
                averageCostPrice: r.GetDecimal(19),
                sellingPrice: r.GetDecimal(20),
                mrp: r.GetDecimal(21),
                minSellingPrice: r.GetDecimal(22),
                wholesalePrice: r.GetDecimal(23),
                taxCategory: r.GetString(24),
                hsCode: r.GetString(25),
                vatPercent: r.GetDecimal(26),
                isTaxInclusive: r.GetBoolean(27),
                allowDiscount: r.GetBoolean(28),
                maxDiscountPercent: r.GetDecimal(29),
                allowPriceOverrideAtPOS: r.GetBoolean(30),
                defaultSupplierID: r.GetString(31),
                reorderLevel: r.GetDecimal(32),
                reorderQuantity: r.GetDecimal(33),
                minStockLevel: r.GetDecimal(34),
                maxStockLevel: r.GetDecimal(35),
                allowReturn: r.GetBoolean(36),
                returnWindowDays: r.GetInt32(37),
                status: r.GetString(38),
                isActive: r.GetBoolean(39),
                isAvailableForSale: r.GetBoolean(40),
                isLoyaltyEligible: r.GetBoolean(41),
                isAgeRestricted: r.GetBoolean(42),
                minAgeRequired: r.IsDBNull(43) ? null : r.GetInt32(43),
                notes: r.GetString(44),
                createdBy: r.GetString(45),
                createdAt: r.GetDateTime(46),
                updatedBy: r.GetString(47),
                updatedAt: r.GetDateTime(48));
        }

        private static void BindParameters(NpgsqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@ProductID", p.ProductID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@SKU", p.SKU.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Barcode", UserController.DbNullIfWhiteSpace(p.Barcode));
            cmd.Parameters.AddWithValue("@ProductName", p.ProductName.Trim());
            cmd.Parameters.AddWithValue("@ShortName", UserController.DbNullIfWhiteSpace(p.ShortName));
            cmd.Parameters.AddWithValue("@ProductImage", (p.ProductImage == null || p.ProductImage.Length == 0) ? DBNull.Value : p.ProductImage);
            cmd.Parameters.AddWithValue("@Description", UserController.DbNullIfWhiteSpace(p.Description));
            cmd.Parameters.AddWithValue("@CategoryID", p.CategoryID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@BrandID", string.IsNullOrWhiteSpace(p.BrandID) ? DBNull.Value : p.BrandID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@ProductType", AllowedProductTypes.FirstOrDefault(t => string.Equals(t, p.ProductType, StringComparison.OrdinalIgnoreCase)) ?? "Standard");
            cmd.Parameters.AddWithValue("@BaseUnit", AllowedBaseUnits.FirstOrDefault(u => string.Equals(u, p.BaseUnit, StringComparison.OrdinalIgnoreCase)) ?? "PCS");
            cmd.Parameters.AddWithValue("@PackSizeLabel", UserController.DbNullIfWhiteSpace(p.PackSizeLabel));
            cmd.Parameters.AddWithValue("@StorageType", AllowedStorageTypes.FirstOrDefault(s => string.Equals(s, p.StorageType, StringComparison.OrdinalIgnoreCase)) ?? "Ambient");
            cmd.Parameters.AddWithValue("@IsWeightedItem", p.IsWeightedItem);
            cmd.Parameters.AddWithValue("@AllowDecimalQuantity", p.AllowDecimalQuantity || p.IsWeightedItem);
            cmd.Parameters.AddWithValue("@TrackExpiry", p.TrackExpiry);
            cmd.Parameters.AddWithValue("@TrackBatchLot", p.TrackBatchLot);
            cmd.Parameters.AddWithValue("@ShelfLifeDays", p.ShelfLifeDays.HasValue ? p.ShelfLifeDays.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastPurchaseCostPrice", p.LastPurchaseCostPrice);
            cmd.Parameters.AddWithValue("@AverageCostPrice", p.AverageCostPrice);
            cmd.Parameters.AddWithValue("@SellingPrice", p.SellingPrice);
            cmd.Parameters.AddWithValue("@MRP", p.MRP);
            cmd.Parameters.AddWithValue("@MinSellingPrice", p.MinSellingPrice);
            cmd.Parameters.AddWithValue("@WholesalePrice", p.WholesalePrice);
            cmd.Parameters.AddWithValue("@TaxCategory", AllowedTaxCategories.FirstOrDefault(t => string.Equals(t, p.TaxCategory, StringComparison.OrdinalIgnoreCase)) ?? "Standard VAT");
            cmd.Parameters.AddWithValue("@HSCode", UserController.DbNullIfWhiteSpace(p.HSCode));
            cmd.Parameters.AddWithValue("@VatPercent", p.VatPercent);
            cmd.Parameters.AddWithValue("@IsTaxInclusive", p.IsTaxInclusive);
            cmd.Parameters.AddWithValue("@AllowDiscount", p.AllowDiscount);
            cmd.Parameters.AddWithValue("@MaxDiscountPercent", p.MaxDiscountPercent);
            cmd.Parameters.AddWithValue("@AllowPriceOverrideAtPOS", p.AllowPriceOverrideAtPOS);
            cmd.Parameters.AddWithValue("@DefaultSupplierID", string.IsNullOrWhiteSpace(p.DefaultSupplierID) ? DBNull.Value : p.DefaultSupplierID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@ReorderLevel", p.ReorderLevel);
            cmd.Parameters.AddWithValue("@ReorderQuantity", p.ReorderQuantity);
            cmd.Parameters.AddWithValue("@MinStockLevel", p.MinStockLevel);
            cmd.Parameters.AddWithValue("@MaxStockLevel", p.MaxStockLevel);
            cmd.Parameters.AddWithValue("@AllowReturn", p.AllowReturn);
            cmd.Parameters.AddWithValue("@ReturnWindowDays", p.ReturnWindowDays);
            cmd.Parameters.AddWithValue("@Status", AllowedStatuses.FirstOrDefault(s => string.Equals(s, p.Status, StringComparison.OrdinalIgnoreCase)) ?? "Active");
            cmd.Parameters.AddWithValue("@IsActive", p.IsActive);
            cmd.Parameters.AddWithValue("@IsAvailableForSale", p.IsAvailableForSale);
            cmd.Parameters.AddWithValue("@IsLoyaltyEligible", p.IsLoyaltyEligible);
            cmd.Parameters.AddWithValue("@IsAgeRestricted", p.IsAgeRestricted);
            cmd.Parameters.AddWithValue("@MinAgeRequired", p.IsAgeRestricted && p.MinAgeRequired.HasValue ? p.MinAgeRequired.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", UserController.DbNullIfWhiteSpace(p.Notes));
            cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrWhiteSpace(p.CreatedBy) ? "System" : p.CreatedBy.Trim());
            cmd.Parameters.AddWithValue("@UpdatedBy", string.IsNullOrWhiteSpace(p.UpdatedBy) ? "System" : p.UpdatedBy.Trim());
        }

        private static bool ExistsWithExclude(string sqlNoEx, string sqlWithEx, string? val, string? excludeId)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            EnsureTablesCreated();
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
                if (pex.ConstraintName.Contains("SKU", StringComparison.OrdinalIgnoreCase))
                    return "SKU already exists.";
                if (pex.ConstraintName.Contains("Barcode", StringComparison.OrdinalIgnoreCase))
                    return "Barcode already exists.";
                return "Product ID already exists.";
            }
            return pex.MessageText;
        }
    }
}
