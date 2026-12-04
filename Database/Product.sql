-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Product Catalog & Branch Inventory
-- Source Models: Models/Products/{Category, Brand, Product, ProductBarcode,
--                BranchProductInventory, ProductBatch, StockMovement}.cs
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/User.sql
-- =============================================================================

DO $$
BEGIN
    CREATE EXTENSION IF NOT EXISTS pg_trgm;
EXCEPTION
    WHEN insufficient_privilege OR undefined_file THEN
        RAISE NOTICE 'Skipping pg_trgm extension creation (insufficient privilege or unavailable).';
END $$;

-- -----------------------------------------------------------------------------
-- 1. Categories (Hierarchical Catalog Classification & Default Tax/Storage)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "Categories" (
    "CategoryID"              VARCHAR(50)   NOT NULL,
    "CategoryCode"            VARCHAR(30)   NULL,
    "CategoryName"            VARCHAR(100)  NOT NULL,
    "ParentCategoryID"        VARCHAR(50)   NULL,
    "DefaultVatPercent"       NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
    "DefaultStorageType"      VARCHAR(30)   NOT NULL DEFAULT 'Ambient',
    "DefaultTrackExpiry"      BOOLEAN       NOT NULL DEFAULT FALSE,
    "DefaultAllowReturn"      BOOLEAN       NOT NULL DEFAULT TRUE,
    "DefaultReturnWindowDays" INTEGER       NOT NULL DEFAULT 7,
    "DisplayOrder"            INTEGER       NOT NULL DEFAULT 0,
    "Description"             TEXT          NULL,
    "IsActive"                BOOLEAN       NOT NULL DEFAULT TRUE,
    "CreatedBy"               VARCHAR(50)   NOT NULL DEFAULT 'System',
    "CreatedAt"               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"               VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedAt"               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_Categories" PRIMARY KEY ("CategoryID"),
    CONSTRAINT "FK_Categories_ParentCategoryID"
        FOREIGN KEY ("ParentCategoryID") REFERENCES "Categories" ("CategoryID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "CK_Categories_ID_Format"
        CHECK ("CategoryID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Categories_Vat_Range"
        CHECK ("DefaultVatPercent" >= 0.00 AND "DefaultVatPercent" <= 100.00),
    CONSTRAINT "CK_Categories_StorageType_Valid"
        CHECK ("DefaultStorageType" IN ('Ambient', 'Chilled', 'Frozen', 'Fragile / Hazmat')),
    CONSTRAINT "CK_Categories_ReturnWindow_NonNegative"
        CHECK ("DefaultReturnWindowDays" >= 0),
    CONSTRAINT "CK_Categories_NoSelfParent"
        CHECK ("ParentCategoryID" IS NULL OR LOWER("ParentCategoryID") <> LOWER("CategoryID"))
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Categories_CategoryID_Lower"
    ON "Categories" (LOWER("CategoryID"));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Categories_Name_Parent_Lower"
    ON "Categories" (LOWER("CategoryName"), COALESCE(LOWER("ParentCategoryID"), ''));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Categories_Code_Lower"
    ON "Categories" (LOWER("CategoryCode"))
    WHERE "CategoryCode" IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 2. Brands (Manufacturer & Brand Master)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "Brands" (
    "BrandID"          VARCHAR(50)  NOT NULL,
    "BrandCode"        VARCHAR(30)  NULL,
    "BrandName"        VARCHAR(120) NOT NULL,
    "ManufacturerName" VARCHAR(150) NULL,
    "CountryOfOrigin"  VARCHAR(80)  NULL,
    "Website"          VARCHAR(200) NULL,
    "Logo"             BYTEA        NULL,
    "Description"      TEXT         NULL,
    "IsActive"         BOOLEAN      NOT NULL DEFAULT TRUE,
    "CreatedBy"        VARCHAR(50)  NOT NULL DEFAULT 'System',
    "CreatedAt"        TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"        VARCHAR(50)  NOT NULL DEFAULT 'System',
    "UpdatedAt"        TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_Brands" PRIMARY KEY ("BrandID"),
    CONSTRAINT "CK_Brands_ID_Format"
        CHECK ("BrandID" ~ '^[A-Za-z0-9\-_]{2,50}$')
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Brands_BrandID_Lower"
    ON "Brands" (LOWER("BrandID"));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Brands_BrandName_Lower"
    ON "Brands" (LOWER("BrandName"));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Brands_BrandCode_Lower"
    ON "Brands" (LOWER("BrandCode"))
    WHERE "BrandCode" IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 3. Products (Master SKU Catalog)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "Products" (
    "ProductID"               VARCHAR(50)   NOT NULL,
    "SKU"                     VARCHAR(60)   NOT NULL,
    "Barcode"                 VARCHAR(64)   NULL,
    "ProductName"             VARCHAR(180)  NOT NULL,
    "ShortName"               VARCHAR(40)   NULL,
    "ProductImage"            BYTEA         NULL,
    "Description"             TEXT          NULL,
    "CategoryID"              VARCHAR(50)   NOT NULL,
    "BrandID"                 VARCHAR(50)   NULL,
    "ProductType"             VARCHAR(30)   NOT NULL DEFAULT 'Standard',
    "BaseUnit"                VARCHAR(20)   NOT NULL DEFAULT 'PCS',
    "PackSizeLabel"           VARCHAR(60)   NULL,
    "StorageType"             VARCHAR(30)   NOT NULL DEFAULT 'Ambient',
    "IsWeightedItem"          BOOLEAN       NOT NULL DEFAULT FALSE,
    "AllowDecimalQuantity"    BOOLEAN       NOT NULL DEFAULT FALSE,
    "TrackExpiry"             BOOLEAN       NOT NULL DEFAULT FALSE,
    "TrackBatchLot"           BOOLEAN       NOT NULL DEFAULT FALSE,
    "ShelfLifeDays"           INTEGER       NULL,
    "LastPurchaseCostPrice"   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "AverageCostPrice"        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "SellingPrice"            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MRP"                     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MinSellingPrice"         NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "WholesalePrice"          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "TaxCategory"             VARCHAR(30)   NOT NULL DEFAULT 'Standard VAT',
    "HSCode"                  VARCHAR(30)   NULL,
    "VatPercent"              NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
    "IsTaxInclusive"          BOOLEAN       NOT NULL DEFAULT TRUE,
    "AllowDiscount"           BOOLEAN       NOT NULL DEFAULT TRUE,
    "MaxDiscountPercent"      NUMERIC(5,2)  NOT NULL DEFAULT 100.00,
    "AllowPriceOverrideAtPOS" BOOLEAN       NOT NULL DEFAULT FALSE,
    "DefaultSupplierID"       VARCHAR(50)   NULL,
    "ReorderLevel"            NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "ReorderQuantity"         NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "MinStockLevel"           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "MaxStockLevel"           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "AllowReturn"             BOOLEAN       NOT NULL DEFAULT TRUE,
    "ReturnWindowDays"        INTEGER       NOT NULL DEFAULT 7,
    "Status"                  VARCHAR(25)   NOT NULL DEFAULT 'Active',
    "IsActive"                BOOLEAN       NOT NULL DEFAULT TRUE,
    "IsAvailableForSale"      BOOLEAN       NOT NULL DEFAULT TRUE,
    "IsLoyaltyEligible"       BOOLEAN       NOT NULL DEFAULT TRUE,
    "IsAgeRestricted"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "MinAgeRequired"          INTEGER       NULL,
    "Notes"                   TEXT          NULL,
    "CreatedBy"               VARCHAR(50)   NOT NULL DEFAULT 'System',
    "CreatedAt"               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"               VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedAt"               TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_Products" PRIMARY KEY ("ProductID"),
    CONSTRAINT "FK_Products_CategoryID"
        FOREIGN KEY ("CategoryID") REFERENCES "Categories" ("CategoryID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "FK_Products_BrandID"
        FOREIGN KEY ("BrandID") REFERENCES "Brands" ("BrandID")
        ON UPDATE CASCADE ON DELETE SET NULL,

    CONSTRAINT "CK_Products_ID_Format"
        CHECK ("ProductID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Products_SKU_Format"
        CHECK ("SKU" ~ '^[A-Za-z0-9\-_]{2,60}$'),
    CONSTRAINT "CK_Products_ProductType_Valid"
        CHECK ("ProductType" IN ('Standard', 'Weighted/Bulk', 'Pack/Bundle', 'Perishable', 'NonStock/Service')),
    CONSTRAINT "CK_Products_BaseUnit_Valid"
        CHECK ("BaseUnit" IN ('PCS', 'KG', 'G', 'L', 'ML', 'PACK', 'BOX', 'CARTON')),
    CONSTRAINT "CK_Products_StorageType_Valid"
        CHECK ("StorageType" IN ('Ambient', 'Chilled', 'Frozen', 'Fragile / Hazmat')),
    CONSTRAINT "CK_Products_TaxCategory_Valid"
        CHECK ("TaxCategory" IN ('Standard VAT', 'Reduced VAT', 'Zero-Rated', 'Exempt')),
    CONSTRAINT "CK_Products_Status_Valid"
        CHECK ("Status" IN ('Active', 'Inactive', 'Discontinued', 'Seasonal')),
    CONSTRAINT "CK_Products_Prices_NonNegative"
        CHECK (
            "LastPurchaseCostPrice" >= 0.00 AND
            "AverageCostPrice" >= 0.00 AND
            "SellingPrice" >= 0.00 AND
            "MRP" >= 0.00 AND
            "MinSellingPrice" >= 0.00 AND
            "WholesalePrice" >= 0.00
        ),
    CONSTRAINT "CK_Products_Rates_Range"
        CHECK (
            "VatPercent" >= 0.00 AND "VatPercent" <= 100.00 AND
            "MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00
        ),
    CONSTRAINT "CK_Products_StockPolicy_NonNegative"
        CHECK (
            "ReorderLevel" >= 0.000 AND
            "ReorderQuantity" >= 0.000 AND
            "MinStockLevel" >= 0.000 AND
            "MaxStockLevel" >= 0.000 AND
            "ReturnWindowDays" >= 0
        ),
    CONSTRAINT "CK_Products_ShelfLife_NonNegative"
        CHECK ("ShelfLifeDays" IS NULL OR "ShelfLifeDays" >= 0),
    CONSTRAINT "CK_Products_MinAge_Valid"
        CHECK ("MinAgeRequired" IS NULL OR ("MinAgeRequired" >= 0 AND "MinAgeRequired" <= 100))
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Products_ProductID_Lower"
    ON "Products" (LOWER("ProductID"));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Products_SKU_Lower"
    ON "Products" (LOWER("SKU"));
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Products_Barcode_Lower"
    ON "Products" (LOWER("Barcode"))
    WHERE "Barcode" IS NOT NULL;
CREATE INDEX IF NOT EXISTS "IX_Products_CategoryID"
    ON "Products" ("CategoryID");
CREATE INDEX IF NOT EXISTS "IX_Products_BrandID"
    ON "Products" ("BrandID")
    WHERE "BrandID" IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 4. ProductBarcodes (Secondary / Multi-Pack Barcodes)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "ProductBarcodes" (
    "ProductBarcodeID"         VARCHAR(50)   NOT NULL,
    "ProductID"                VARCHAR(50)   NOT NULL,
    "Barcode"                  VARCHAR(64)   NOT NULL,
    "BarcodeType"              VARCHAR(30)   NOT NULL DEFAULT 'EAN-13',
    "PackUnitName"             VARCHAR(20)   NOT NULL DEFAULT 'PCS',
    "UnitMultiplier"           NUMERIC(12,3) NOT NULL DEFAULT 1.000,
    "PackSellingPriceOverride" NUMERIC(14,2) NULL,
    "IsPrimary"                BOOLEAN       NOT NULL DEFAULT FALSE,
    "IsActive"                 BOOLEAN       NOT NULL DEFAULT TRUE,
    "CreatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',
    "CreatedAt"                TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedAt"                TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_ProductBarcodes" PRIMARY KEY ("ProductBarcodeID"),
    CONSTRAINT "FK_ProductBarcodes_ProductID"
        FOREIGN KEY ("ProductID") REFERENCES "Products" ("ProductID")
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT "CK_ProductBarcodes_Multiplier_Positive"
        CHECK ("UnitMultiplier" > 0.000),
    CONSTRAINT "CK_ProductBarcodes_Price_NonNegative"
        CHECK ("PackSellingPriceOverride" IS NULL OR "PackSellingPriceOverride" >= 0.00)
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_ProductBarcodes_Barcode_Lower"
    ON "ProductBarcodes" (LOWER("Barcode"));
CREATE INDEX IF NOT EXISTS "IX_ProductBarcodes_ProductID"
    ON "ProductBarcodes" ("ProductID");

-- -----------------------------------------------------------------------------
-- 5. BranchProductInventory (Per-Branch Stock, Shelf Location & Price Override)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "BranchProductInventory" (
    "BranchInventoryID"          VARCHAR(50)   NOT NULL,
    "BranchID"                   VARCHAR(50)   NOT NULL,
    "ProductID"                  VARCHAR(50)   NOT NULL,
    "StockQuantity"              NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "ReservedQuantity"           NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "DamagedQuantity"            NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "BranchReorderLevel"         NUMERIC(14,3) NULL,
    "BranchMaxStockLevel"        NUMERIC(14,3) NULL,
    "BranchSellingPriceOverride" NUMERIC(14,2) NULL,
    "AisleLocation"              VARCHAR(60)   NULL,
    "BinCode"                    VARCHAR(60)   NULL,
    "IsAvailableInBranch"        BOOLEAN       NOT NULL DEFAULT TRUE,
    "LastRestockedAt"            TIMESTAMP     NULL,
    "LastCountedAt"              TIMESTAMP     NULL,
    "LastSoldAt"                 TIMESTAMP     NULL,
    "CreatedBy"                  VARCHAR(50)   NOT NULL DEFAULT 'System',
    "CreatedAt"                  TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"                  VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedAt"                  TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_BranchProductInventory" PRIMARY KEY ("BranchInventoryID"),
    CONSTRAINT "UQ_BranchProductInventory_Branch_Product" UNIQUE ("BranchID", "ProductID"),
    CONSTRAINT "FK_BranchProductInventory_BranchID"
        FOREIGN KEY ("BranchID") REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT "FK_BranchProductInventory_ProductID"
        FOREIGN KEY ("ProductID") REFERENCES "Products" ("ProductID")
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT "CK_BranchProductInventory_Quantities_NonNegative"
        CHECK (
            "StockQuantity" >= 0.000 AND
            "ReservedQuantity" >= 0.000 AND
            "DamagedQuantity" >= 0.000
        ),
    CONSTRAINT "CK_BranchProductInventory_OverridePrice_NonNegative"
        CHECK ("BranchSellingPriceOverride" IS NULL OR "BranchSellingPriceOverride" >= 0.00)
);

CREATE INDEX IF NOT EXISTS "IX_BranchProductInventory_ProductID"
    ON "BranchProductInventory" ("ProductID");
CREATE INDEX IF NOT EXISTS "IX_BranchProductInventory_BranchID"
    ON "BranchProductInventory" ("BranchID");

-- -----------------------------------------------------------------------------
-- 6. ProductBatches (FEFO Expiry & Lot Tracking)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "ProductBatches" (
    "BatchID"                VARCHAR(50)   NOT NULL,
    "ProductID"              VARCHAR(50)   NOT NULL,
    "BranchID"               VARCHAR(50)   NOT NULL,
    "AssignedWarehouseCode"  VARCHAR(50)   NULL,
    "BatchNumber"            VARCHAR(80)   NOT NULL,
    "SupplierID"             VARCHAR(50)   NULL,
    "PurchaseOrderReference" VARCHAR(80)   NULL,
    "ManufactureDate"        DATE          NULL,
    "ExpiryDate"             DATE          NULL,
    "InitialQuantity"        NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "QuantityRemaining"      NUMERIC(14,3) NOT NULL DEFAULT 0.000,
    "UnitCostPrice"          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "BatchStatus"            VARCHAR(30)   NOT NULL DEFAULT 'Active',
    "Notes"                  TEXT          NULL,
    "ReceivedByUserID"       VARCHAR(50)   NULL,
    "ReceivedAt"             TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"              VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedAt"              TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_ProductBatches" PRIMARY KEY ("BatchID"),
    CONSTRAINT "FK_ProductBatches_ProductID"
        FOREIGN KEY ("ProductID") REFERENCES "Products" ("ProductID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "FK_ProductBatches_BranchID"
        FOREIGN KEY ("BranchID") REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "FK_ProductBatches_ReceivedByUserID"
        FOREIGN KEY ("ReceivedByUserID") REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT "CK_ProductBatches_Quantities_Valid"
        CHECK (
            "InitialQuantity" >= 0.000 AND
            "QuantityRemaining" >= 0.000 AND
            "QuantityRemaining" <= "InitialQuantity" AND
            "UnitCostPrice" >= 0.00
        ),
    CONSTRAINT "CK_ProductBatches_Dates_Order"
        CHECK ("ExpiryDate" IS NULL OR "ManufactureDate" IS NULL OR "ExpiryDate" >= "ManufactureDate"),
    CONSTRAINT "CK_ProductBatches_Status_Valid"
        CHECK ("BatchStatus" IN ('Active', 'Quarantined', 'Expired', 'Depleted', 'Recalled'))
);

CREATE INDEX IF NOT EXISTS "IX_ProductBatches_Product_Branch_Expiry"
    ON "ProductBatches" ("ProductID", "BranchID", "ExpiryDate");

-- -----------------------------------------------------------------------------
-- 7. StockMovements (Immutable Inventory & COGS Audit Ledger)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "StockMovements" (
    "MovementID"        VARCHAR(50)   NOT NULL,
    "ProductID"         VARCHAR(50)   NOT NULL,
    "BranchID"          VARCHAR(50)   NOT NULL,
    "BatchID"           VARCHAR(50)   NULL,
    "MovementType"      VARCHAR(40)   NOT NULL,
    "QuantityDelta"     NUMERIC(14,3) NOT NULL,
    "BalanceBefore"     NUMERIC(14,3) NOT NULL,
    "BalanceAfter"      NUMERIC(14,3) NOT NULL,
    "UnitCostPrice"     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "TotalValueDelta"   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "ReferenceNumber"   VARCHAR(80)   NULL,
    "Reason"            VARCHAR(200)  NULL,
    "PerformedByUserID" VARCHAR(50)   NULL,
    "ApprovedByUserID"  VARCHAR(50)   NULL,
    "MovementAt"        TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Notes"             TEXT          NULL,

    CONSTRAINT "PK_StockMovements" PRIMARY KEY ("MovementID"),
    CONSTRAINT "FK_StockMovements_ProductID"
        FOREIGN KEY ("ProductID") REFERENCES "Products" ("ProductID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "FK_StockMovements_BranchID"
        FOREIGN KEY ("BranchID") REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT "FK_StockMovements_BatchID"
        FOREIGN KEY ("BatchID") REFERENCES "ProductBatches" ("BatchID")
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT "FK_StockMovements_PerformedByUserID"
        FOREIGN KEY ("PerformedByUserID") REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT "FK_StockMovements_ApprovedByUserID"
        FOREIGN KEY ("ApprovedByUserID") REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT "CK_StockMovements_Type_Valid"
        CHECK ("MovementType" IN (
            'PurchaseReceive', 'POSSale', 'CustomerReturn',
            'TransferOut', 'TransferIn', 'StockAdjustment',
            'DamagedWriteOff', 'ExpiredWriteOff', 'CycleCount'
        )),
    CONSTRAINT "CK_StockMovements_Balances_NonNegative"
        CHECK ("BalanceBefore" >= 0.000 AND "BalanceAfter" >= 0.000 AND "UnitCostPrice" >= 0.00)
);

CREATE INDEX IF NOT EXISTS "IX_StockMovements_Product_Branch_Date"
    ON "StockMovements" ("ProductID", "BranchID", "MovementAt" DESC);

-- -----------------------------------------------------------------------------
-- Normalization Trigger for Products
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_product_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."ProductID"         := UPPER(TRIM(NEW."ProductID"));
    NEW."SKU"               := UPPER(TRIM(NEW."SKU"));
    NEW."Barcode"           := NULLIF(TRIM(NEW."Barcode"), '');
    NEW."ProductName"       := TRIM(NEW."ProductName");
    NEW."ShortName"         := NULLIF(TRIM(NEW."ShortName"), '');
    NEW."BaseUnit"          := COALESCE(NULLIF(UPPER(TRIM(NEW."BaseUnit")), ''), 'PCS');
    NEW."HSCode"            := NULLIF(TRIM(NEW."HSCode"), '');
    NEW."DefaultSupplierID" := NULLIF(UPPER(TRIM(NEW."DefaultSupplierID")), '');
    NEW."Notes"             := NULLIF(TRIM(NEW."Notes"), '');
    NEW."UpdatedAt"         := CURRENT_TIMESTAMP;

    IF NEW."IsWeightedItem" = TRUE THEN
        NEW."AllowDecimalQuantity" := TRUE;
    END IF;

    IF TG_OP = 'INSERT' THEN
        NEW."CreatedBy" := COALESCE(NULLIF(TRIM(NEW."CreatedBy"), ''), 'System');
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), NEW."CreatedBy");
        NEW."CreatedAt" := COALESCE(NEW."CreatedAt", CURRENT_TIMESTAMP);
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."CreatedBy" := OLD."CreatedBy";
        NEW."CreatedAt" := OLD."CreatedAt";
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), 'System');
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS "TR_Products_BeforeWrite" ON "Products";
CREATE TRIGGER "TR_Products_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Products"
    FOR EACH ROW
    EXECUTE FUNCTION fn_product_before_write();

-- -----------------------------------------------------------------------------
-- Reporting Views
-- -----------------------------------------------------------------------------
DROP VIEW IF EXISTS "vw_BranchProductStock";
DROP VIEW IF EXISTS "vw_ActiveProducts";

CREATE VIEW "vw_ActiveProducts" AS
SELECT
    p."ProductID",
    p."SKU",
    p."Barcode",
    p."ProductName",
    p."ShortName",
    c."CategoryID",
    c."CategoryName",
    b."BrandID",
    b."BrandName",
    p."ProductType",
    p."BaseUnit",
    p."PackSizeLabel",
    p."StorageType",
    p."LastPurchaseCostPrice",
    p."AverageCostPrice",
    p."SellingPrice",
    p."MRP",
    p."TaxCategory",
    p."HSCode",
    p."VatPercent",
    p."IsTaxInclusive",
    p."ReorderLevel",
    p."Status",
    p."IsAvailableForSale",
    p."IsLoyaltyEligible",
    p."IsAgeRestricted",
    p."CreatedAt",
    p."UpdatedAt"
FROM "Products" p
INNER JOIN "Categories" c ON c."CategoryID" = p."CategoryID"
LEFT  JOIN "Brands"     b ON b."BrandID" = p."BrandID"
WHERE p."IsActive" = TRUE
ORDER BY p."ProductName" ASC;

CREATE VIEW "vw_BranchProductStock" AS
SELECT
    bi."BranchInventoryID",
    bi."BranchID",
    br."BranchName",
    p."ProductID",
    p."SKU",
    p."Barcode",
    p."ProductName",
    p."BaseUnit",
    bi."StockQuantity",
    bi."ReservedQuantity",
    GREATEST(0.000, bi."StockQuantity" - bi."ReservedQuantity") AS "AvailableForSaleQuantity",
    bi."DamagedQuantity",
    COALESCE(bi."BranchSellingPriceOverride", p."SellingPrice") AS "EffectiveSellingPrice",
    COALESCE(bi."BranchReorderLevel", p."ReorderLevel") AS "EffectiveReorderLevel",
    bi."AisleLocation",
    bi."BinCode",
    bi."IsAvailableInBranch",
    bi."LastRestockedAt",
    bi."UpdatedAt"
FROM "BranchProductInventory" bi
INNER JOIN "Branches" br ON br."BranchID" = bi."BranchID"
INNER JOIN "Products" p  ON p."ProductID" = bi."ProductID"
WHERE p."IsActive" = TRUE;
