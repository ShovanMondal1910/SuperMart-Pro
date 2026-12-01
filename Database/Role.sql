-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for User Roles
-- Source Models: Models/Users/Role.cs, User.cs, Admin.cs, Manager.cs, Cashier.cs
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Description  : Creates/migrates the "UserRoles" table with string "RoleID",
--                strict data integrity, indexing, audit trigger, management
--                view, and comments.
-- Execution    : Run this script before Database/SubRole.sql.
-- =============================================================================

-- =============================================================================
-- 1. Main Table Definition: "UserRoles"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "UserRoles" (
    -- Identity & Classification
    "RoleID"          VARCHAR(50) NOT NULL,
    "RoleName"        VARCHAR(50) NOT NULL,
    "HierarchyLevel"  INTEGER     NOT NULL DEFAULT 100,
    "IsSystemRole"    BOOLEAN     NOT NULL DEFAULT FALSE,
    "IsActive"        BOOLEAN     NOT NULL DEFAULT TRUE,

    -- Audit
    "CreatedBy"       VARCHAR(50) NOT NULL DEFAULT 'System',
    "CreatedAt"       TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy"       VARCHAR(50) NOT NULL DEFAULT 'System',
    "UpdatedAt"       TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Primary Key & Unique Constraints
    CONSTRAINT "PK_UserRoles"          PRIMARY KEY ("RoleID"),
    CONSTRAINT "UQ_UserRoles_RoleName" UNIQUE ("RoleName"),

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_UserRoles_RoleID_Format"
        CHECK ("RoleID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_UserRoles_RoleName_NotEmpty"
        CHECK (LENGTH(TRIM("RoleName")) > 0 AND "RoleName" = TRIM("RoleName")),
    CONSTRAINT "CK_UserRoles_HierarchyLevel_Positive"
        CHECK ("HierarchyLevel" > 0),
    CONSTRAINT "CK_UserRoles_AuditDates_Order"
        CHECK ("UpdatedAt" >= "CreatedAt")
);

-- =============================================================================
-- 2. Idempotent Migration (if "UserRoles" already existed)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveUserRoles";
DROP VIEW IF EXISTS "vw_ActiveSubRoles";

ALTER TABLE "UserRoles" DROP COLUMN IF EXISTS "Description";
ALTER TABLE "UserRoles" DROP CONSTRAINT IF EXISTS "CK_UserRoles_RoleID_Positive";

-- Upgrade legacy INTEGER "RoleID" to VARCHAR(50) if upgrading an older schema
DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = current_schema()
          AND table_name = 'UserRoles'
          AND column_name = 'RoleID'
          AND data_type <> 'character varying'
    ) THEN
        IF EXISTS (
            SELECT 1 FROM information_schema.tables
            WHERE table_schema = current_schema() AND table_name = 'SubRoles'
        ) THEN
            ALTER TABLE "SubRoles" DROP CONSTRAINT IF EXISTS "FK_SubRoles_RoleID";
            ALTER TABLE "SubRoles" ALTER COLUMN "RoleID" TYPE VARCHAR(50) USING "RoleID"::TEXT;
        END IF;

        ALTER TABLE "UserRoles" ALTER COLUMN "RoleID" DROP IDENTITY IF EXISTS;
        ALTER TABLE "UserRoles" ALTER COLUMN "RoleID" TYPE VARCHAR(50) USING "RoleID"::TEXT;

        -- Map legacy numeric IDs 1/2/3 to R-001/R-002/R-003 when no collision exists
        UPDATE "UserRoles"
        SET "RoleID" = CASE "RoleID"
            WHEN '1' THEN 'R-001'
            WHEN '2' THEN 'R-002'
            WHEN '3' THEN 'R-003'
            ELSE "RoleID"
        END
        WHERE "RoleID" IN ('1', '2', '3')
          AND NOT EXISTS (
              SELECT 1 FROM "UserRoles" ur2
              WHERE ur2."RoleID" IN ('R-001', 'R-002', 'R-003')
          );

        IF EXISTS (
            SELECT 1 FROM information_schema.tables
            WHERE table_schema = current_schema() AND table_name = 'SubRoles'
        ) THEN
            UPDATE "SubRoles"
            SET "RoleID" = CASE "RoleID"
                WHEN '1' THEN 'R-001'
                WHEN '2' THEN 'R-002'
                WHEN '3' THEN 'R-003'
                ELSE "RoleID"
            END
            WHERE "RoleID" IN ('1', '2', '3');
        END IF;
    END IF;
END $$;

ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "HierarchyLevel" INTEGER     NOT NULL DEFAULT 100;
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "IsSystemRole"   BOOLEAN     NOT NULL DEFAULT FALSE;
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "IsActive"       BOOLEAN     NOT NULL DEFAULT TRUE;
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "CreatedBy"      VARCHAR(50) NOT NULL DEFAULT 'System';
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "CreatedAt"      TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP;
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "UpdatedBy"      VARCHAR(50) NOT NULL DEFAULT 'System';
ALTER TABLE "UserRoles" ADD COLUMN IF NOT EXISTS "UpdatedAt"      TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP;

-- Normalize existing rows before enforcing constraints
UPDATE "UserRoles"
SET
    "RoleID"    = UPPER(TRIM("RoleID")),
    "RoleName"  = TRIM("RoleName"),
    "CreatedBy" = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "CreatedAt" = COALESCE("CreatedAt", CURRENT_TIMESTAMP),
    "UpdatedBy" = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System'),
    "UpdatedAt" = GREATEST(COALESCE("UpdatedAt", CURRENT_TIMESTAMP), COALESCE("CreatedAt", CURRENT_TIMESTAMP))
WHERE "RoleID" <> UPPER(TRIM("RoleID"))
   OR "RoleName" <> TRIM("RoleName")
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = ''
   OR "CreatedAt" IS NULL
   OR "UpdatedAt" IS NULL
   OR "UpdatedAt" < "CreatedAt";

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'UQ_UserRoles_RoleName') THEN
        ALTER TABLE "UserRoles"
            ADD CONSTRAINT "UQ_UserRoles_RoleName" UNIQUE ("RoleName");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_UserRoles_RoleID_Format') THEN
        ALTER TABLE "UserRoles"
            ADD CONSTRAINT "CK_UserRoles_RoleID_Format"
            CHECK ("RoleID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_UserRoles_RoleName_NotEmpty') THEN
        ALTER TABLE "UserRoles"
            ADD CONSTRAINT "CK_UserRoles_RoleName_NotEmpty"
            CHECK (LENGTH(TRIM("RoleName")) > 0 AND "RoleName" = TRIM("RoleName"));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_UserRoles_HierarchyLevel_Positive') THEN
        ALTER TABLE "UserRoles"
            ADD CONSTRAINT "CK_UserRoles_HierarchyLevel_Positive"
            CHECK ("HierarchyLevel" > 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_UserRoles_AuditDates_Order') THEN
        ALTER TABLE "UserRoles"
            ADD CONSTRAINT "CK_UserRoles_AuditDates_Order"
            CHECK ("UpdatedAt" >= "CreatedAt");
    END IF;
END $$;

-- =============================================================================
-- 3. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_UserRoles_RoleID_Lower"
    ON "UserRoles" (LOWER("RoleID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_UserRoles_RoleName_Lower"
    ON "UserRoles" (LOWER("RoleName"));

CREATE INDEX IF NOT EXISTS "IX_UserRoles_IsActive_HierarchyLevel"
    ON "UserRoles" ("IsActive", "HierarchyLevel", "RoleID");

-- =============================================================================
-- 4. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_user_roles_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."RoleID"   := UPPER(TRIM(NEW."RoleID"));
    NEW."RoleName" := TRIM(NEW."RoleName");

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

DROP TRIGGER IF EXISTS "TR_UserRoles_BeforeWrite" ON "UserRoles";
CREATE TRIGGER "TR_UserRoles_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "UserRoles"
    FOR EACH ROW
    EXECUTE FUNCTION fn_user_roles_before_write();

-- =============================================================================
-- 5. Management View
-- =============================================================================
CREATE VIEW "vw_ActiveUserRoles" AS
SELECT
    "RoleID",
    "RoleName",
    "HierarchyLevel",
    "IsSystemRole",
    "CreatedAt",
    "UpdatedAt"
FROM "UserRoles"
WHERE "IsActive" = TRUE
ORDER BY "HierarchyLevel" ASC, "RoleID" ASC;

-- =============================================================================
-- 6. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "UserRoles" IS 'Master lookup table of primary user roles in SuperMart Pro.';
COMMENT ON COLUMN "UserRoles"."RoleID" IS 'Primary string identifier referenced by Users.RoleID and SubRoles.RoleID.';
COMMENT ON COLUMN "UserRoles"."RoleName" IS 'Unique human-readable role name.';
COMMENT ON COLUMN "UserRoles"."HierarchyLevel" IS 'Role precedence order (lower number = higher authority).';
COMMENT ON COLUMN "UserRoles"."IsSystemRole" IS 'TRUE for built-in core roles mapped directly to application classes.';
