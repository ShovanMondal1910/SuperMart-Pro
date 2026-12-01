-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Branches
-- Source Model : Models/Branch.cs (SuperMart_Pro.Models.Branch)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Description  : Creates/migrates the "BranchTypes" lookup table and "Branches"
--                table with strict data integrity (lookup FK, regex/range/date
--                checks, hierarchy cycle prevention, immutable audit history),
--                indexing (B-Tree, partial, functional, and pg_trgm GIN),
--                and management views/comments.
-- =============================================================================

-- 1. Optional Trigram Extension for fast ILIKE '%keyword%' search
DO $$
BEGIN
    CREATE EXTENSION IF NOT EXISTS pg_trgm;
EXCEPTION
    WHEN insufficient_privilege OR undefined_file THEN
        RAISE NOTICE 'Skipping pg_trgm extension creation (insufficient privilege or unavailable).';
END $$;

-- =============================================================================
-- 2. Lookup Table: "BranchTypes" (Referential Integrity for BranchType)
-- =============================================================================
CREATE TABLE IF NOT EXISTS "BranchTypes" (
    "TypeCode"     VARCHAR(50)  NOT NULL,
    "Description"  VARCHAR(255) NULL,
    "AllowsPOS"    BOOLEAN      NOT NULL DEFAULT TRUE,
    "IsActive"     BOOLEAN      NOT NULL DEFAULT TRUE,
    "CreatedAt"    TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "PK_BranchTypes" PRIMARY KEY ("TypeCode"),
    CONSTRAINT "CK_BranchTypes_TypeCode_NotEmpty" CHECK (LENGTH(TRIM("TypeCode")) > 0)
);

-- Seed core SuperMart Pro branch types + common retail extensions
INSERT INTO "BranchTypes" ("TypeCode", "Description", "AllowsPOS")
VALUES
    ('Main',        'Flagship or primary retail branch',                 TRUE),
    ('Sub',         'Standard subsidiary retail branch',                 TRUE),
    ('Warehouse',   'Inventory storage and distribution hub',            FALSE),
    ('Outlet',      'Smaller retail outlet / express store',             TRUE),
    ('HeadOffice',  'Corporate / administrative office without POS',     FALSE),
    ('Franchise',   'Partner-operated franchise retail branch',          TRUE),
    ('Express',     'Compact mini-mart or quick-service store',          TRUE),
    ('DarkStore',   'Online/delivery-only fulfillment branch',           FALSE)
ON CONFLICT ("TypeCode") DO NOTHING;

-- =============================================================================
-- 3. Main Table Definition: "Branches"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "Branches" (
    -- Identity & Classification
    "BranchID"              VARCHAR(50)    NOT NULL,
    "BranchCode"            VARCHAR(30)    NULL,
    "BranchName"            VARCHAR(100)   NOT NULL,
    "BranchType"            VARCHAR(50)    NULL,

    -- Location
    "BranchAddress"         VARCHAR(255)   NULL,
    "City"                  VARCHAR(100)   NULL,
    "Region"                VARCHAR(100)   NULL,
    "Country"               VARCHAR(100)   NULL,
    "BranchZip"             VARCHAR(20)    NULL,

    -- Contact
    "BranchPhone"           VARCHAR(20)    NULL,
    "BranchEmail"           VARCHAR(100)   NULL,

    -- Status & Hierarchy
    "IsActive"              BOOLEAN        NOT NULL DEFAULT TRUE,
    "ManagerID"             VARCHAR(50)    NULL,
    "ParentBranchID"        VARCHAR(50)    NULL,

    -- POS, Tax & Receipt
    "TaxRegistrationNumber" VARCHAR(50)    NULL,
    "DefaultVatPercent"     NUMERIC(5, 2)  NOT NULL DEFAULT 0.00,
    "CurrencyCode"          VARCHAR(10)    NULL,
    "ReceiptHeader"         TEXT           NULL,
    "ReceiptFooter"         TEXT           NULL,

    -- Operations & Capacity
    "OpeningDate"           DATE           NULL,
    "ClosingDate"           DATE           NULL,
    "OpeningTime"           TIME           NULL,
    "ClosingTime"           TIME           NULL,
    "TerminalCount"         INTEGER        NOT NULL DEFAULT 0,
    "Notes"                 TEXT           NULL,

    -- Audit
    "CreatedBy"             VARCHAR(50)    NOT NULL DEFAULT 'System',
    "CreatedAt"             TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"             VARCHAR(50)    NOT NULL DEFAULT 'System',
    "UpdatedAt"             TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Primary Key & Unique Constraints (names match BranchController error checks)
    CONSTRAINT "PK_Branches"               PRIMARY KEY ("BranchID"),
    CONSTRAINT "UQ_Branches_BranchAddress" UNIQUE ("BranchAddress"),
    CONSTRAINT "UQ_Branches_BranchPhone"   UNIQUE ("BranchPhone"),
    CONSTRAINT "UQ_Branches_BranchEmail"   UNIQUE ("BranchEmail"),
    CONSTRAINT "UQ_Branches_ManagerID"     UNIQUE ("ManagerID"),

    -- Foreign Keys (Referential Integrity)
    CONSTRAINT "FK_Branches_BranchType"
        FOREIGN KEY ("BranchType")
        REFERENCES "BranchTypes" ("TypeCode")
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    CONSTRAINT "FK_Branches_ParentBranch"
        FOREIGN KEY ("ParentBranchID")
        REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE
        ON DELETE SET NULL,

    -- Domain, Format & Business Rule Check Constraints
    CONSTRAINT "CK_Branches_BranchID_NotEmpty"
        CHECK (LENGTH(TRIM("BranchID")) > 0 AND "BranchID" = TRIM("BranchID")),
    CONSTRAINT "CK_Branches_BranchCode_Format"
        CHECK ("BranchCode" IS NULL OR "BranchCode" ~ '^[A-Za-z0-9\-_]{2,30}$'),
    CONSTRAINT "CK_Branches_BranchName_NotEmpty"
        CHECK (LENGTH(TRIM("BranchName")) > 0),
    CONSTRAINT "CK_Branches_BranchZip_Format"
        CHECK ("BranchZip" IS NULL OR "BranchZip" ~ '^[A-Za-z0-9\s\-]{2,20}$'),
    CONSTRAINT "CK_Branches_BranchPhone_Format"
        CHECK ("BranchPhone" IS NULL OR "BranchPhone" ~ '^\+?[0-9\s\-]{7,15}$'),
    CONSTRAINT "CK_Branches_BranchEmail_Format"
        CHECK ("BranchEmail" IS NULL OR "BranchEmail" ~ '^[^@\s]+@[^@\s]+\.[^@\s]+$'),
    CONSTRAINT "CK_Branches_VatPercent_Range"
        CHECK ("DefaultVatPercent" >= 0.00 AND "DefaultVatPercent" <= 100.00),
    CONSTRAINT "CK_Branches_CurrencyCode_Format"
        CHECK ("CurrencyCode" IS NULL OR "CurrencyCode" ~ '^[A-Z]{3}$'),
    CONSTRAINT "CK_Branches_TerminalCount_NonNegative"
        CHECK ("TerminalCount" >= 0),
    CONSTRAINT "CK_Branches_OperatingDates_Order"
        CHECK ("ClosingDate" IS NULL OR "OpeningDate" IS NULL OR "ClosingDate" >= "OpeningDate"),
    CONSTRAINT "CK_Branches_AuditDates_Order"
        CHECK ("UpdatedAt" >= "CreatedAt"),
    CONSTRAINT "CK_Branches_NoSelfParent"
        CHECK ("ParentBranchID" IS NULL OR "ParentBranchID" <> "BranchID")
);

-- =============================================================================
-- 4. Idempotent Migration (if "Branches" already existed from EnsureTableCreated)
-- =============================================================================
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "BranchCode"            VARCHAR(30)   NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "City"                  VARCHAR(100)  NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "Region"                VARCHAR(100)  NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "Country"               VARCHAR(100)  NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "ParentBranchID"        VARCHAR(50)   NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "TaxRegistrationNumber" VARCHAR(50)   NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "DefaultVatPercent"     NUMERIC(5, 2) NOT NULL DEFAULT 0.00;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "CurrencyCode"          VARCHAR(10)   NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "ReceiptHeader"         TEXT          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "ReceiptFooter"         TEXT          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "OpeningDate"           DATE          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "ClosingDate"           DATE          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "OpeningTime"           TIME          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "ClosingTime"           TIME          NULL;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "TerminalCount"         INTEGER       NOT NULL DEFAULT 0;
ALTER TABLE "Branches" ADD COLUMN IF NOT EXISTS "Notes"                 TEXT          NULL;

-- Ensure any existing BranchType values are registered in BranchTypes before adding FK
INSERT INTO "BranchTypes" ("TypeCode", "Description", "AllowsPOS")
SELECT DISTINCT TRIM("BranchType"), 'Migrated existing branch type', TRUE
FROM "Branches"
WHERE NULLIF(TRIM("BranchType"), '') IS NOT NULL
ON CONFLICT ("TypeCode") DO NOTHING;

-- Normalize blank strings in existing rows before enforcing stricter constraints
UPDATE "Branches"
SET
    "BranchID"              = TRIM("BranchID"),
    "BranchCode"            = NULLIF(TRIM("BranchCode"), ''),
    "BranchName"            = TRIM("BranchName"),
    "BranchType"            = NULLIF(TRIM("BranchType"), ''),
    "BranchAddress"         = NULLIF(TRIM("BranchAddress"), ''),
    "City"                  = NULLIF(TRIM("City"), ''),
    "Region"                = NULLIF(TRIM("Region"), ''),
    "Country"               = NULLIF(TRIM("Country"), ''),
    "BranchZip"             = NULLIF(TRIM("BranchZip"), ''),
    "BranchPhone"           = NULLIF(TRIM("BranchPhone"), ''),
    "BranchEmail"           = NULLIF(TRIM("BranchEmail"), ''),
    "ManagerID"             = NULLIF(TRIM("ManagerID"), ''),
    "ParentBranchID"        = NULLIF(TRIM("ParentBranchID"), ''),
    "TaxRegistrationNumber" = NULLIF(TRIM("TaxRegistrationNumber"), ''),
    "CurrencyCode"          = UPPER(NULLIF(TRIM("CurrencyCode"), '')),
    "CreatedBy"             = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "CreatedAt"             = COALESCE("CreatedAt", CURRENT_TIMESTAMP),
    "UpdatedBy"             = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System'),
    "UpdatedAt"             = GREATEST(COALESCE("UpdatedAt", CURRENT_TIMESTAMP), COALESCE("CreatedAt", CURRENT_TIMESTAMP))
WHERE "BranchID" <> TRIM("BranchID")
   OR "BranchName" <> TRIM("BranchName")
   OR "BranchCode" = ''
   OR "BranchType" = ''
   OR "BranchAddress" = ''
   OR "City" = ''
   OR "Region" = ''
   OR "Country" = ''
   OR "BranchZip" = ''
   OR "BranchPhone" = ''
   OR "BranchEmail" = ''
   OR "ManagerID" = ''
   OR "ParentBranchID" = ''
   OR "TaxRegistrationNumber" = ''
   OR "CurrencyCode" = ''
   OR ("CurrencyCode" IS NOT NULL AND "CurrencyCode" <> UPPER(TRIM("CurrencyCode")))
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = ''
   OR "CreatedAt" IS NULL
   OR "UpdatedAt" IS NULL
   OR "UpdatedAt" < "CreatedAt";

-- Drop superseded check constraint if upgrading from an earlier version of Branch.sql
ALTER TABLE "Branches" DROP CONSTRAINT IF EXISTS "CK_Branches_BranchType_Valid";

-- Add missing FK & Check constraints idempotently
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Branches_BranchType') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "FK_Branches_BranchType"
            FOREIGN KEY ("BranchType") REFERENCES "BranchTypes" ("TypeCode")
            ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Branches_ParentBranch') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "FK_Branches_ParentBranch"
            FOREIGN KEY ("ParentBranchID") REFERENCES "Branches" ("BranchID")
            ON UPDATE CASCADE ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchID_NotEmpty') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchID_NotEmpty"
            CHECK (LENGTH(TRIM("BranchID")) > 0 AND "BranchID" = TRIM("BranchID"));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchCode_Format') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchCode_Format"
            CHECK ("BranchCode" IS NULL OR "BranchCode" ~ '^[A-Za-z0-9\-_]{2,30}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchName_NotEmpty') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchName_NotEmpty"
            CHECK (LENGTH(TRIM("BranchName")) > 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchZip_Format') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchZip_Format"
            CHECK ("BranchZip" IS NULL OR "BranchZip" ~ '^[A-Za-z0-9\s\-]{2,20}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchPhone_Format') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchPhone_Format"
            CHECK ("BranchPhone" IS NULL OR "BranchPhone" ~ '^\+?[0-9\s\-]{7,15}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_BranchEmail_Format') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_BranchEmail_Format"
            CHECK ("BranchEmail" IS NULL OR "BranchEmail" ~ '^[^@\s]+@[^@\s]+\.[^@\s]+$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_VatPercent_Range') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_VatPercent_Range"
            CHECK ("DefaultVatPercent" >= 0.00 AND "DefaultVatPercent" <= 100.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_CurrencyCode_Format') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_CurrencyCode_Format"
            CHECK ("CurrencyCode" IS NULL OR "CurrencyCode" ~ '^[A-Z]{3}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_TerminalCount_NonNegative') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_TerminalCount_NonNegative"
            CHECK ("TerminalCount" >= 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_OperatingDates_Order') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_OperatingDates_Order"
            CHECK ("ClosingDate" IS NULL OR "OpeningDate" IS NULL OR "ClosingDate" >= "OpeningDate");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_AuditDates_Order') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_AuditDates_Order"
            CHECK ("UpdatedAt" >= "CreatedAt");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Branches_NoSelfParent') THEN
        ALTER TABLE "Branches"
            ADD CONSTRAINT "CK_Branches_NoSelfParent"
            CHECK ("ParentBranchID" IS NULL OR "ParentBranchID" <> "BranchID");
    END IF;
END $$;

-- =============================================================================
-- 5. Indexing Strategy
-- =============================================================================

-- 5a. Case-insensitive partial unique indexes
-- Matches BranchController's LOWER("Column") queries directly and prevents case duplicates
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Branches_BranchCode_Lower"
    ON "Branches" (LOWER("BranchCode"))
    WHERE "BranchCode" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Branches_BranchAddress_Lower"
    ON "Branches" (LOWER("BranchAddress"))
    WHERE "BranchAddress" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Branches_BranchPhone_Lower"
    ON "Branches" (LOWER("BranchPhone"))
    WHERE "BranchPhone" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Branches_BranchEmail_Lower"
    ON "Branches" (LOWER("BranchEmail"))
    WHERE "BranchEmail" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Branches_ManagerID_Lower"
    ON "Branches" (LOWER("ManagerID"))
    WHERE "ManagerID" IS NOT NULL;

-- 5b. Sorting & operational B-Tree indexes
-- Matches GetAllBranches(): ORDER BY "CreatedAt" DESC, "BranchID" ASC
CREATE INDEX IF NOT EXISTS "IX_Branches_CreatedAt_BranchID"
    ON "Branches" ("CreatedAt" DESC, "BranchID" ASC);

-- FK lookup & filtering by active state and branch type
CREATE INDEX IF NOT EXISTS "IX_Branches_BranchType"
    ON "Branches" ("BranchType");

CREATE INDEX IF NOT EXISTS "IX_Branches_IsActive_BranchType"
    ON "Branches" ("IsActive", "BranchType");

-- Partial covering index for active branch dropdowns and lookups
CREATE INDEX IF NOT EXISTS "IX_Branches_Active_Name"
    ON "Branches" ("BranchName", "BranchID")
    INCLUDE ("BranchCode", "BranchType", "City")
    WHERE "IsActive" = TRUE;

-- Hierarchy traversal (find child branches under a parent branch)
CREATE INDEX IF NOT EXISTS "IX_Branches_ParentBranchID"
    ON "Branches" ("ParentBranchID")
    WHERE "ParentBranchID" IS NOT NULL;

-- Geographic reporting & filtering
CREATE INDEX IF NOT EXISTS "IX_Branches_Location"
    ON "Branches" ("Country", "Region", "City", "BranchZip");

-- Tax registration lookup
CREATE INDEX IF NOT EXISTS "IX_Branches_TaxRegistrationNumber"
    ON "Branches" ("TaxRegistrationNumber")
    WHERE "TaxRegistrationNumber" IS NOT NULL;

-- 5c. Trigram GIN indexes for fast ILIKE '%keyword%' search (used by SearchBranches)
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm') THEN
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchID_Trgm"
            ON "Branches" USING GIN ("BranchID" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchCode_Trgm"
            ON "Branches" USING GIN ("BranchCode" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchName_Trgm"
            ON "Branches" USING GIN ("BranchName" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchAddress_Trgm"
            ON "Branches" USING GIN ("BranchAddress" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchPhone_Trgm"
            ON "Branches" USING GIN ("BranchPhone" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_BranchEmail_Trgm"
            ON "Branches" USING GIN ("BranchEmail" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Branches_City_Trgm"
            ON "Branches" USING GIN ("City" gin_trgm_ops);
    END IF;
END $$;

-- =============================================================================
-- 6. Data Integrity & Audit Trigger
--    - Trims/normalizes blank optional strings to NULL (prevents '' collisions
--      on UNIQUE constraints and FK errors on ParentBranchID / BranchType).
--    - Enforces immutable CreatedBy / CreatedAt on UPDATE.
--    - Prevents multi-level circular ParentBranchID hierarchies (A -> B -> A).
--    - Automatically maintains UpdatedAt on UPDATE.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_branches_before_write()
RETURNS TRIGGER AS $$
DECLARE
    v_has_cycle BOOLEAN := FALSE;
BEGIN
    -- Normalize text fields
    NEW."BranchID"              := TRIM(NEW."BranchID");
    NEW."BranchCode"            := UPPER(NULLIF(TRIM(NEW."BranchCode"), ''));
    NEW."BranchName"            := TRIM(NEW."BranchName");
    NEW."BranchType"            := NULLIF(TRIM(NEW."BranchType"), '');
    NEW."BranchAddress"         := NULLIF(TRIM(NEW."BranchAddress"), '');
    NEW."City"                  := NULLIF(TRIM(NEW."City"), '');
    NEW."Region"                := NULLIF(TRIM(NEW."Region"), '');
    NEW."Country"               := NULLIF(TRIM(NEW."Country"), '');
    NEW."BranchZip"             := NULLIF(TRIM(NEW."BranchZip"), '');
    NEW."BranchPhone"           := NULLIF(TRIM(NEW."BranchPhone"), '');
    NEW."BranchEmail"           := NULLIF(TRIM(NEW."BranchEmail"), '');
    NEW."ManagerID"             := NULLIF(TRIM(NEW."ManagerID"), '');
    NEW."ParentBranchID"        := NULLIF(TRIM(NEW."ParentBranchID"), '');
    NEW."TaxRegistrationNumber" := NULLIF(TRIM(NEW."TaxRegistrationNumber"), '');
    NEW."CurrencyCode"          := UPPER(NULLIF(TRIM(NEW."CurrencyCode"), ''));
    NEW."ReceiptHeader"         := NULLIF(TRIM(NEW."ReceiptHeader"), '');
    NEW."ReceiptFooter"         := NULLIF(TRIM(NEW."ReceiptFooter"), '');
    NEW."Notes"                 := NULLIF(TRIM(NEW."Notes"), '');

    -- Audit field defaults & immutability
    IF TG_OP = 'INSERT' THEN
        NEW."CreatedBy" := COALESCE(NULLIF(TRIM(NEW."CreatedBy"), ''), 'System');
        NEW."CreatedAt" := COALESCE(NEW."CreatedAt", CURRENT_TIMESTAMP);
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), NEW."CreatedBy");
        NEW."UpdatedAt" := GREATEST(COALESCE(NEW."UpdatedAt", CURRENT_TIMESTAMP), NEW."CreatedAt");
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."CreatedBy" := OLD."CreatedBy";
        NEW."CreatedAt" := OLD."CreatedAt";
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), 'System');
        NEW."UpdatedAt" := GREATEST(CURRENT_TIMESTAMP, OLD."CreatedAt");
    END IF;

    -- Prevent circular ParentBranchID chains (e.g., A -> B -> C -> A)
    IF NEW."ParentBranchID" IS NOT NULL
       AND (TG_OP = 'INSERT' OR NEW."ParentBranchID" IS DISTINCT FROM OLD."ParentBranchID") THEN
        IF NEW."ParentBranchID" = NEW."BranchID" THEN
            RAISE EXCEPTION 'Branch % cannot be its own parent.', NEW."BranchID"
                USING ERRCODE = '23514';
        END IF;

        WITH RECURSIVE ancestors AS (
            SELECT b."BranchID", b."ParentBranchID", 1 AS depth
            FROM "Branches" b
            WHERE b."BranchID" = NEW."ParentBranchID"
            UNION ALL
            SELECT p."BranchID", p."ParentBranchID", a.depth + 1
            FROM "Branches" p
            INNER JOIN ancestors a ON p."BranchID" = a."ParentBranchID"
            WHERE a.depth < 50
        )
        SELECT EXISTS (
            SELECT 1 FROM ancestors WHERE "BranchID" = NEW."BranchID"
        ) INTO v_has_cycle;

        IF v_has_cycle THEN
            RAISE EXCEPTION 'Circular branch hierarchy detected: assigning ParentBranchID % to % creates a cycle.',
                NEW."ParentBranchID", NEW."BranchID"
                USING ERRCODE = '23514';
        END IF;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS "TR_Branches_SetUpdatedAt" ON "Branches";
DROP TRIGGER IF EXISTS "TR_Branches_BeforeWrite" ON "Branches";
CREATE TRIGGER "TR_Branches_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Branches"
    FOR EACH ROW
    EXECUTE FUNCTION fn_branches_before_write();

-- =============================================================================
-- 7. Management View (Active Branches with Type & Parent Branch Metadata)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveBranches";
CREATE VIEW "vw_ActiveBranches" AS
SELECT
    b."BranchID",
    b."BranchCode",
    b."BranchName",
    b."BranchType",
    bt."AllowsPOS",
    b."BranchAddress",
    b."City",
    b."Region",
    b."Country",
    b."BranchZip",
    b."BranchPhone",
    b."BranchEmail",
    b."ManagerID",
    b."ParentBranchID",
    p."BranchName" AS "ParentBranchName",
    b."TaxRegistrationNumber",
    b."DefaultVatPercent",
    b."CurrencyCode",
    b."OpeningDate",
    b."OpeningTime",
    b."ClosingTime",
    b."TerminalCount",
    b."CreatedAt",
    b."UpdatedAt"
FROM "Branches" b
LEFT JOIN "BranchTypes" bt
    ON bt."TypeCode" = b."BranchType"
LEFT JOIN "Branches" p
    ON p."BranchID" = b."ParentBranchID"
WHERE b."IsActive" = TRUE;

-- =============================================================================
-- 8. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "BranchTypes" IS 'Lookup table of valid branch classifications and POS capability flags.';
COMMENT ON TABLE "Branches" IS 'Stores SuperMart Pro retail branches, warehouses, and outlets with hierarchy, tax/POS config, operating schedule, and audit fields.';
COMMENT ON COLUMN "Branches"."BranchID" IS 'Primary identifier (e.g., B-1234 generated by BranchIDGenarator).';
COMMENT ON COLUMN "Branches"."BranchCode" IS 'Optional normalized uppercase operational/POS code unique across non-empty branches.';
COMMENT ON COLUMN "Branches"."BranchType" IS 'FK to BranchTypes.TypeCode (e.g., Main, Sub, Warehouse, Outlet, HeadOffice, Franchise, Express, DarkStore).';
COMMENT ON COLUMN "Branches"."ParentBranchID" IS 'Self-referencing FK to parent branch; cycle-protected by TR_Branches_BeforeWrite.';
COMMENT ON COLUMN "Branches"."DefaultVatPercent" IS 'Default VAT/tax percentage for POS transactions (0.00 to 100.00).';
COMMENT ON COLUMN "Branches"."TerminalCount" IS 'Number of active POS billing terminals assigned to the branch.';
