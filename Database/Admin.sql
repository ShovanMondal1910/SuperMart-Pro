-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Administrators & Branch Scope
-- Source Model : Models/Users/Admin.cs (SuperMart_Pro.Models.Admin)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql,
--                Database/User.sql
-- Description  : Creates/migrates the "Admins" and "AdminBranches" tables with
--                FK to "Users" and "Branches", strict domain constraints,
--                indexing, normalization/audit trigger, management view, and
--                comments.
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
-- 2. Main Table Definition: "Admins"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "Admins" (
    -- Identity & Base User Link
    "AdminID"                        VARCHAR(50)   NOT NULL,
    "UserID"                         VARCHAR(50)   NOT NULL,

    -- HR & Emergency Details
    "Designation"                    VARCHAR(100)  NULL,
    "Department"                     VARCHAR(100)  NULL,
    "NationalID"                     VARCHAR(50)   NULL,
    "EmergencyContactName"           VARCHAR(150)  NULL,
    "EmergencyContactPhone"          VARCHAR(25)   NULL,
    "JoiningDate"                    DATE          NULL,
    "TerminationDate"                DATE          NULL,

    -- Privilege & Multi-Branch Scope
    "IsSuperAdmin"                   BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanAccessAllBranches"           BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Financial & Operational Approval Limits
    "MaxDiscountPercent"             NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
    "MaxRefundApprovalAmount"        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxPurchaseApprovalAmount"      NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxExpenseApprovalAmount"       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "RequiresDualApprovalAboveLimit" BOOLEAN       NOT NULL DEFAULT TRUE,

    -- Security, Override & Shift Access Controls
    "TwoFactorEnabled"               BOOLEAN       NOT NULL DEFAULT FALSE,
    "TwoFactorMethod"                VARCHAR(30)   NOT NULL DEFAULT 'None',
    "PinHash"                        VARCHAR(255)  NULL,
    "MustChangePassword"             BOOLEAN       NOT NULL DEFAULT FALSE,
    "PasswordChangedAt"              TIMESTAMP     NULL,
    "PasswordExpiresAt"              TIMESTAMP     NULL,
    "FailedLoginAttempts"            INTEGER       NOT NULL DEFAULT 0,
    "IsLockedOut"                    BOOLEAN       NOT NULL DEFAULT FALSE,
    "LockoutEndAt"                   TIMESTAMP     NULL,
    "LastLoginIP"                    VARCHAR(64)   NULL,
    "AllowedIPRange"                 VARCHAR(255)  NULL,
    "ShiftStartTime"                 TIME          NULL,
    "ShiftEndTime"                   TIME          NULL,

    -- Extended Admin Governance Permissions
    "CanManageSystemSettings"        BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanViewAuditLogs"               BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageBackups"               BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageTaxAndPromotions"      BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanOverridePrices"              BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Notes & Admin Audit Info
    "Notes"                          TEXT          NULL,
    "CreatedBy"                      VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedBy"                      VARCHAR(50)   NOT NULL DEFAULT 'System',

    -- Primary Key & Unique Constraints
    CONSTRAINT "PK_Admins"        PRIMARY KEY ("AdminID"),
    CONSTRAINT "UQ_Admins_UserID" UNIQUE ("UserID"),

    -- Foreign Key to Base User Record
    CONSTRAINT "FK_Admins_UserID"
        FOREIGN KEY ("UserID")
        REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_Admins_AdminID_Format"
        CHECK ("AdminID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Admins_NationalID_Format"
        CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$'),
    CONSTRAINT "CK_Admins_EmergencyPhone_Format"
        CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_Admins_EmploymentDates_Order"
        CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate"),
    CONSTRAINT "CK_Admins_MaxDiscountPercent_Range"
        CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00),
    CONSTRAINT "CK_Admins_ApprovalLimits_NonNegative"
        CHECK (
            "MaxRefundApprovalAmount" >= 0.00 AND
            "MaxPurchaseApprovalAmount" >= 0.00 AND
            "MaxExpenseApprovalAmount" >= 0.00
        ),
    CONSTRAINT "CK_Admins_TwoFactorMethod_Valid"
        CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator')),
    CONSTRAINT "CK_Admins_TwoFactorEnabled_RequiresMethod"
        CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None'),
    CONSTRAINT "CK_Admins_FailedLoginAttempts_NonNegative"
        CHECK ("FailedLoginAttempts" >= 0),
    CONSTRAINT "CK_Admins_ShiftTimes_Paired"
        CHECK (
            ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
            ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
        )
);

-- =============================================================================
-- 3. Multi-Branch Scope Junction Table: "AdminBranches"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "AdminBranches" (
    "AdminID"  VARCHAR(50) NOT NULL,
    "BranchID" VARCHAR(50) NOT NULL,

    CONSTRAINT "PK_AdminBranches" PRIMARY KEY ("AdminID", "BranchID"),

    CONSTRAINT "FK_AdminBranches_AdminID"
        FOREIGN KEY ("AdminID")
        REFERENCES "Admins" ("AdminID")
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT "FK_AdminBranches_BranchID"
        FOREIGN KEY ("BranchID")
        REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

-- =============================================================================
-- 4. Idempotent Migration (if "Admins" already existed from EnsureTablesCreated)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveAdmins";

UPDATE "Admins"
SET
    "AdminID"               = UPPER(TRIM("AdminID")),
    "UserID"                = UPPER(TRIM("UserID")),
    "Designation"           = NULLIF(TRIM("Designation"), ''),
    "Department"            = NULLIF(TRIM("Department"), ''),
    "NationalID"            = NULLIF(TRIM("NationalID"), ''),
    "EmergencyContactName"  = NULLIF(TRIM("EmergencyContactName"), ''),
    "EmergencyContactPhone" = NULLIF(TRIM("EmergencyContactPhone"), ''),
    "CanAccessAllBranches"  = ("CanAccessAllBranches" OR "IsSuperAdmin"),
    "TwoFactorMethod"       = COALESCE(NULLIF(TRIM("TwoFactorMethod"), ''), 'None'),
    "PinHash"               = NULLIF(TRIM("PinHash"), ''),
    "LastLoginIP"           = NULLIF(TRIM("LastLoginIP"), ''),
    "AllowedIPRange"        = NULLIF(TRIM("AllowedIPRange"), ''),
    "Notes"                 = NULLIF(TRIM("Notes"), ''),
    "CreatedBy"             = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "UpdatedBy"             = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System')
WHERE "AdminID" <> UPPER(TRIM("AdminID"))
   OR "UserID" <> UPPER(TRIM("UserID"))
   OR "Designation" = ''
   OR "Department" = ''
   OR "NationalID" = ''
   OR "EmergencyContactName" = ''
   OR "EmergencyContactPhone" = ''
   OR "PinHash" = ''
   OR "LastLoginIP" = ''
   OR "AllowedIPRange" = ''
   OR "Notes" = ''
   OR ("IsSuperAdmin" = TRUE AND "CanAccessAllBranches" = FALSE)
   OR "TwoFactorMethod" IS NULL OR "TwoFactorMethod" = ''
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = '';

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Admins_UserID') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "FK_Admins_UserID"
            FOREIGN KEY ("UserID") REFERENCES "Users" ("UserID")
            ON UPDATE CASCADE ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_AdminID_Format') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_AdminID_Format"
            CHECK ("AdminID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_NationalID_Format') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_NationalID_Format"
            CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_EmergencyPhone_Format') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_EmergencyPhone_Format"
            CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_EmploymentDates_Order') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_EmploymentDates_Order"
            CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_MaxDiscountPercent_Range') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_MaxDiscountPercent_Range"
            CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_ApprovalLimits_NonNegative') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_ApprovalLimits_NonNegative"
            CHECK (
                "MaxRefundApprovalAmount" >= 0.00 AND
                "MaxPurchaseApprovalAmount" >= 0.00 AND
                "MaxExpenseApprovalAmount" >= 0.00
            );
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_TwoFactorMethod_Valid') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_TwoFactorMethod_Valid"
            CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_TwoFactorEnabled_RequiresMethod') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_TwoFactorEnabled_RequiresMethod"
            CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_FailedLoginAttempts_NonNegative') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_FailedLoginAttempts_NonNegative"
            CHECK ("FailedLoginAttempts" >= 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Admins_ShiftTimes_Paired') THEN
        ALTER TABLE "Admins"
            ADD CONSTRAINT "CK_Admins_ShiftTimes_Paired"
            CHECK (
                ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
                ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
            );
    END IF;
END $$;

-- =============================================================================
-- 5. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Admins_AdminID_Lower"
    ON "Admins" (LOWER("AdminID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Admins_UserID_Lower"
    ON "Admins" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Admins_NationalID_Lower"
    ON "Admins" (LOWER("NationalID"))
    WHERE "NationalID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Admins_Department"
    ON "Admins" ("Department")
    WHERE "Department" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Admins_Designation"
    ON "Admins" ("Designation")
    WHERE "Designation" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Admins_IsSuperAdmin"
    ON "Admins" ("IsSuperAdmin");

CREATE INDEX IF NOT EXISTS "IX_AdminBranches_BranchID"
    ON "AdminBranches" ("BranchID");

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm') THEN
        CREATE INDEX IF NOT EXISTS "IX_Admins_AdminID_Trgm"
            ON "Admins" USING GIN ("AdminID" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Admins_Designation_Trgm"
            ON "Admins" USING GIN ("Designation" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Admins_Department_Trgm"
            ON "Admins" USING GIN ("Department" gin_trgm_ops);
    END IF;
END $$;

-- =============================================================================
-- 6. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_admins_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."AdminID"               := UPPER(TRIM(NEW."AdminID"));
    NEW."UserID"                := UPPER(TRIM(NEW."UserID"));
    NEW."Designation"           := NULLIF(TRIM(NEW."Designation"), '');
    NEW."Department"            := NULLIF(TRIM(NEW."Department"), '');
    NEW."NationalID"            := NULLIF(TRIM(NEW."NationalID"), '');
    NEW."EmergencyContactName"  := NULLIF(TRIM(NEW."EmergencyContactName"), '');
    NEW."EmergencyContactPhone" := NULLIF(TRIM(NEW."EmergencyContactPhone"), '');
    NEW."CanAccessAllBranches"  := (NEW."CanAccessAllBranches" OR NEW."IsSuperAdmin");
    NEW."TwoFactorMethod"       := COALESCE(NULLIF(TRIM(NEW."TwoFactorMethod"), ''), 'None');
    NEW."PinHash"               := NULLIF(TRIM(NEW."PinHash"), '');
    NEW."LastLoginIP"           := NULLIF(TRIM(NEW."LastLoginIP"), '');
    NEW."AllowedIPRange"        := NULLIF(TRIM(NEW."AllowedIPRange"), '');
    NEW."Notes"                 := NULLIF(TRIM(NEW."Notes"), '');

    IF TG_OP = 'INSERT' THEN
        NEW."CreatedBy" := COALESCE(NULLIF(TRIM(NEW."CreatedBy"), ''), 'System');
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), NEW."CreatedBy");
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."CreatedBy" := OLD."CreatedBy";
        NEW."UpdatedBy" := COALESCE(NULLIF(TRIM(NEW."UpdatedBy"), ''), 'System');
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS "TR_Admins_BeforeWrite" ON "Admins";
CREATE TRIGGER "TR_Admins_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Admins"
    FOR EACH ROW
    EXECUTE FUNCTION fn_admins_before_write();

-- =============================================================================
-- 7. Management View (Active Admins with User, Role, Sub-Role & Branch Scope)
-- =============================================================================
CREATE VIEW "vw_ActiveAdmins" AS
SELECT
    a."AdminID",
    a."UserID",
    u."FullName",
    u."Username",
    u."Email",
    u."PhoneNumber",
    u."RoleID",
    COALESCE(ur."RoleName", u."RoleName") AS "RoleName",
    u."SubRoleID",
    sr."SubRoleName",
    a."Designation",
    a."Department",
    a."IsSuperAdmin",
    a."CanAccessAllBranches",
    u."BranchID" AS "PrimaryBranchID",
    b."BranchName" AS "PrimaryBranchName",
    COALESCE(
        (
            SELECT STRING_AGG(ab."BranchID", ', ' ORDER BY ab."BranchID")
            FROM "AdminBranches" ab
            WHERE ab."AdminID" = a."AdminID"
        ),
        ''
    ) AS "AssignedBranchIDs",
    a."MaxDiscountPercent",
    a."MaxRefundApprovalAmount",
    a."MaxPurchaseApprovalAmount",
    a."MaxExpenseApprovalAmount",
    a."TwoFactorEnabled",
    a."TwoFactorMethod",
    a."IsLockedOut",
    u."CreatedAt",
    u."UpdatedAt"
FROM "Admins" a
INNER JOIN "Users"     u  ON u."UserID" = a."UserID"
LEFT  JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT  JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT  JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, a."AdminID" ASC;

-- =============================================================================
-- 8. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "Admins" IS 'Administrator profiles extending Users with HR details, multi-branch scope, approval limits, security controls, and governance flags.';
COMMENT ON TABLE "AdminBranches" IS 'Junction table mapping explicit branch access for Admins without global branch access.';
COMMENT ON COLUMN "Admins"."AdminID" IS 'Primary string identifier (e.g., ADM-123456 generated by AdminIDGenarator).';
COMMENT ON COLUMN "Admins"."UserID" IS 'One-to-one FK referencing Users.UserID.';
COMMENT ON COLUMN "Admins"."PinHash" IS 'Salted PBKDF2-SHA256 hash of POS supervisor override PIN produced by Utilities.PinHasher.';
