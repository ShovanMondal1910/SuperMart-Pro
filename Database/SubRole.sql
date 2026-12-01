-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for User Sub-Roles
-- Source Model : Models/Users/SubRole.cs, Models/Users/User.cs
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisite : Database/Role.sql ("UserRoles" table must exist first)
-- Description  : Creates/migrates the "SubRoles" table with string "SubRoleID"
--                primary key, foreign key "RoleID" referencing "UserRoles"("RoleID"),
--                20 granular permission attributes, strict data integrity,
--                indexing, audit trigger, management view, and comments.
-- =============================================================================

-- =============================================================================
-- 1. Main Table Definition: "SubRoles"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "SubRoles" (
    -- Identity & Classification
    "SubRoleID"            VARCHAR(50)  NOT NULL,
    "RoleID"               VARCHAR(50)  NOT NULL,
    "SubRoleName"          VARCHAR(100) NOT NULL,
    "IsDefault"            BOOLEAN      NOT NULL DEFAULT FALSE,
    "IsActive"             BOOLEAN      NOT NULL DEFAULT TRUE,

    -- Permission Attributes
    "CanManageUsers"       BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageRoles"       BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageBranches"    BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageStaff"       BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageProducts"    BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageInventory"   BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageStock"       BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageSuppliers"   BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageCustomers"   BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanApprovePurchases"  BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanManageExpenses"    BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanApproveExpenses"   BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanProcessSales"      BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanProcessReturns"    BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanApplyDiscounts"    BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanVoidTransactions"  BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanCloseRegister"     BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanViewBranchReports" BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanViewReports"       BOOLEAN      NOT NULL DEFAULT FALSE,
    "CanExportData"        BOOLEAN      NOT NULL DEFAULT FALSE,

    -- Audit
    "CreatedBy"            VARCHAR(50)  NOT NULL DEFAULT 'System',
    "CreatedAt"            TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"            VARCHAR(50)  NOT NULL DEFAULT 'System',
    "UpdatedAt"            TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Primary Key & Unique Constraints
    CONSTRAINT "PK_SubRoles"                  PRIMARY KEY ("SubRoleID"),
    CONSTRAINT "UQ_SubRoles_RoleID_SubRoleName" UNIQUE ("RoleID", "SubRoleName"),

    -- Foreign Key (Referential Integrity to "UserRoles"."RoleID")
    CONSTRAINT "FK_SubRoles_RoleID"
        FOREIGN KEY ("RoleID")
        REFERENCES "UserRoles" ("RoleID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_SubRoles_SubRoleID_Format"
        CHECK ("SubRoleID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_SubRoles_SubRoleName_NotEmpty"
        CHECK (LENGTH(TRIM("SubRoleName")) > 0 AND "SubRoleName" = TRIM("SubRoleName")),
    CONSTRAINT "CK_SubRoles_AuditDates_Order"
        CHECK ("UpdatedAt" >= "CreatedAt")
);

-- =============================================================================
-- 2. Idempotent Migration (if "SubRoles" already existed)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveSubRoles";
ALTER TABLE "SubRoles" DROP COLUMN IF EXISTS "Description";

-- Rename legacy "SubRoleCode" column/constraints/index to "SubRoleID" if present
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = current_schema() AND table_name = 'SubRoles' AND column_name = 'SubRoleCode'
    ) AND NOT EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = current_schema() AND table_name = 'SubRoles' AND column_name = 'SubRoleID'
    ) THEN
        ALTER TABLE "SubRoles" RENAME COLUMN "SubRoleCode" TO "SubRoleID";
    END IF;
END $$;

ALTER TABLE "SubRoles" DROP CONSTRAINT IF EXISTS "CK_SubRoles_SubRoleCode_Format";
DROP INDEX IF EXISTS "UX_SubRoles_SubRoleCode_Lower";

-- Ensure "RoleID" is VARCHAR(50) if upgrading from INTEGER
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = current_schema()
          AND table_name = 'SubRoles'
          AND column_name = 'RoleID'
          AND data_type <> 'character varying'
    ) THEN
        ALTER TABLE "SubRoles" DROP CONSTRAINT IF EXISTS "FK_SubRoles_RoleID";
        ALTER TABLE "SubRoles" ALTER COLUMN "RoleID" TYPE VARCHAR(50) USING "RoleID"::TEXT;
        UPDATE "SubRoles"
        SET "RoleID" = CASE "RoleID"
            WHEN '1' THEN 'R-001'
            WHEN '2' THEN 'R-002'
            WHEN '3' THEN 'R-003'
            ELSE "RoleID"
        END
        WHERE "RoleID" IN ('1', '2', '3');
    END IF;
END $$;

ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "IsDefault"            BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "IsActive"             BOOLEAN     NOT NULL DEFAULT TRUE;

ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageUsers"       BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageRoles"       BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageBranches"    BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageStaff"       BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageProducts"    BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageInventory"   BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageStock"       BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageSuppliers"   BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageCustomers"   BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanApprovePurchases"  BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanManageExpenses"    BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanApproveExpenses"   BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanProcessSales"      BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanProcessReturns"    BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanApplyDiscounts"    BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanVoidTransactions"  BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanCloseRegister"     BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanViewBranchReports" BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanViewReports"       BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CanExportData"        BOOLEAN     NOT NULL DEFAULT FALSE;

ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CreatedBy"            VARCHAR(50) NOT NULL DEFAULT 'System';
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "CreatedAt"            TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP;
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "UpdatedBy"            VARCHAR(50) NOT NULL DEFAULT 'System';
ALTER TABLE "SubRoles" ADD COLUMN IF NOT EXISTS "UpdatedAt"            TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP;

-- Normalize existing rows before enforcing constraints
UPDATE "SubRoles"
SET
    "SubRoleID"   = UPPER(TRIM("SubRoleID")),
    "RoleID"      = UPPER(TRIM("RoleID")),
    "SubRoleName" = TRIM("SubRoleName"),
    "CreatedBy"   = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "CreatedAt"   = COALESCE("CreatedAt", CURRENT_TIMESTAMP),
    "UpdatedBy"   = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System'),
    "UpdatedAt"   = GREATEST(COALESCE("UpdatedAt", CURRENT_TIMESTAMP), COALESCE("CreatedAt", CURRENT_TIMESTAMP))
WHERE "SubRoleID" <> UPPER(TRIM("SubRoleID"))
   OR "RoleID" <> UPPER(TRIM("RoleID"))
   OR "SubRoleName" <> TRIM("SubRoleName")
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = ''
   OR "CreatedAt" IS NULL
   OR "UpdatedAt" IS NULL
   OR "UpdatedAt" < "CreatedAt";

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'UQ_SubRoles_RoleID_SubRoleName') THEN
        ALTER TABLE "SubRoles"
            ADD CONSTRAINT "UQ_SubRoles_RoleID_SubRoleName" UNIQUE ("RoleID", "SubRoleName");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_SubRoles_RoleID') THEN
        ALTER TABLE "SubRoles"
            ADD CONSTRAINT "FK_SubRoles_RoleID"
            FOREIGN KEY ("RoleID") REFERENCES "UserRoles" ("RoleID")
            ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_SubRoles_SubRoleID_Format') THEN
        ALTER TABLE "SubRoles"
            ADD CONSTRAINT "CK_SubRoles_SubRoleID_Format"
            CHECK ("SubRoleID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_SubRoles_SubRoleName_NotEmpty') THEN
        ALTER TABLE "SubRoles"
            ADD CONSTRAINT "CK_SubRoles_SubRoleName_NotEmpty"
            CHECK (LENGTH(TRIM("SubRoleName")) > 0 AND "SubRoleName" = TRIM("SubRoleName"));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_SubRoles_AuditDates_Order') THEN
        ALTER TABLE "SubRoles"
            ADD CONSTRAINT "CK_SubRoles_AuditDates_Order"
            CHECK ("UpdatedAt" >= "CreatedAt");
    END IF;
END $$;

-- =============================================================================
-- 3. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_SubRoles_SubRoleID_Lower"
    ON "SubRoles" (LOWER("SubRoleID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_SubRoles_RoleID_SubRoleName_Lower"
    ON "SubRoles" ("RoleID", LOWER("SubRoleName"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_SubRoles_OneDefaultPerRole"
    ON "SubRoles" ("RoleID")
    WHERE "IsDefault" = TRUE AND "IsActive" = TRUE;

CREATE INDEX IF NOT EXISTS "IX_SubRoles_RoleID_IsActive"
    ON "SubRoles" ("RoleID", "IsActive", "SubRoleID");

-- =============================================================================
-- 4. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_sub_roles_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."SubRoleID"   := UPPER(TRIM(NEW."SubRoleID"));
    NEW."RoleID"      := UPPER(TRIM(NEW."RoleID"));
    NEW."SubRoleName" := TRIM(NEW."SubRoleName");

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

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS "TR_SubRoles_BeforeWrite" ON "SubRoles";
CREATE TRIGGER "TR_SubRoles_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "SubRoles"
    FOR EACH ROW
    EXECUTE FUNCTION fn_sub_roles_before_write();

-- =============================================================================
-- 5. Management View (Active Sub-Roles with Parent Role & Permissions)
-- =============================================================================
CREATE VIEW "vw_ActiveSubRoles" AS
SELECT
    sr."SubRoleID",
    sr."SubRoleName",
    sr."RoleID",
    ur."RoleName",
    sr."IsDefault",
    sr."CanManageUsers",
    sr."CanManageRoles",
    sr."CanManageBranches",
    sr."CanManageStaff",
    sr."CanManageProducts",
    sr."CanManageInventory",
    sr."CanManageStock",
    sr."CanManageSuppliers",
    sr."CanManageCustomers",
    sr."CanApprovePurchases",
    sr."CanManageExpenses",
    sr."CanApproveExpenses",
    sr."CanProcessSales",
    sr."CanProcessReturns",
    sr."CanApplyDiscounts",
    sr."CanVoidTransactions",
    sr."CanCloseRegister",
    sr."CanViewBranchReports",
    sr."CanViewReports",
    sr."CanExportData",
    sr."CreatedAt",
    sr."UpdatedAt"
FROM "SubRoles" sr
INNER JOIN "UserRoles" ur
    ON ur."RoleID" = sr."RoleID"
WHERE sr."IsActive" = TRUE
  AND ur."IsActive" = TRUE
ORDER BY ur."HierarchyLevel" ASC, sr."IsDefault" DESC, sr."SubRoleName" ASC;

-- =============================================================================
-- 6. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "SubRoles" IS 'Sub-role specializations linked to parent roles in UserRoles via RoleID, including 20 granular permission flags.';
COMMENT ON COLUMN "SubRoles"."SubRoleID" IS 'Primary key string identifier referenced by Users.SubRole.';
COMMENT ON COLUMN "SubRoles"."RoleID" IS 'Foreign key referencing UserRoles.RoleID.';
COMMENT ON COLUMN "SubRoles"."SubRoleName" IS 'Display name for the sub-role, unique per RoleID.';
COMMENT ON COLUMN "SubRoles"."IsDefault" IS 'Indicates the default active sub-role for a given RoleID.';
COMMENT ON COLUMN "SubRoles"."CanManageUsers" IS 'Allows creating, updating, and managing user accounts.';
COMMENT ON COLUMN "SubRoles"."CanManageRoles" IS 'Allows creating, updating, and managing roles and sub-roles.';
COMMENT ON COLUMN "SubRoles"."CanManageBranches" IS 'Allows creating, updating, and configuring retail branches.';
COMMENT ON COLUMN "SubRoles"."CanManageStaff" IS 'Allows managing branch staff assignments and schedules.';
COMMENT ON COLUMN "SubRoles"."CanManageProducts" IS 'Allows creating, editing, pricing, and archiving products.';
COMMENT ON COLUMN "SubRoles"."CanManageInventory" IS 'Allows managing inventory records and stock transfers.';
COMMENT ON COLUMN "SubRoles"."CanManageStock" IS 'Allows adjusting and reconciling branch stock counts.';
COMMENT ON COLUMN "SubRoles"."CanManageSuppliers" IS 'Allows creating, updating, and managing suppliers.';
COMMENT ON COLUMN "SubRoles"."CanManageCustomers" IS 'Allows creating, updating, and managing customer profiles.';
COMMENT ON COLUMN "SubRoles"."CanApprovePurchases" IS 'Allows approving supplier purchase orders.';
COMMENT ON COLUMN "SubRoles"."CanManageExpenses" IS 'Allows recording and editing branch expenses.';
COMMENT ON COLUMN "SubRoles"."CanApproveExpenses" IS 'Allows approving or rejecting branch expenses.';
COMMENT ON COLUMN "SubRoles"."CanProcessSales" IS 'Allows processing POS sales and customer checkout.';
COMMENT ON COLUMN "SubRoles"."CanProcessReturns" IS 'Allows processing customer returns and refunds.';
COMMENT ON COLUMN "SubRoles"."CanApplyDiscounts" IS 'Allows applying manual discounts or price overrides at POS.';
COMMENT ON COLUMN "SubRoles"."CanVoidTransactions" IS 'Allows voiding or cancelling POS transactions.';
COMMENT ON COLUMN "SubRoles"."CanCloseRegister" IS 'Allows closing POS shifts and reconciling cash drawers.';
COMMENT ON COLUMN "SubRoles"."CanViewBranchReports" IS 'Allows viewing branch-level sales and operations reports.';
COMMENT ON COLUMN "SubRoles"."CanViewReports" IS 'Allows viewing global/system-wide reports and analytics.';
COMMENT ON COLUMN "SubRoles"."CanExportData" IS 'Allows exporting reports and operational data.';
