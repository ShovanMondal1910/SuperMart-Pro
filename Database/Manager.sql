-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Store Managers & Branch Supervision
-- Source Model : Models/Users/Manager.cs (SuperMart_Pro.Models.Manager)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql,
--                Database/User.sql, Database/Admin.sql
-- Description  : Creates/migrates the "Managers" and "ManagerBranches" tables
--                with FK to "Users", "Admins", and "Branches", strict domain
--                constraints, indexing, normalization/audit trigger,
--                management view, and comments.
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
-- 2. Main Table Definition: "Managers"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "Managers" (
    -- Identity & Base User Link
    "ManagerID"                   VARCHAR(50)   NOT NULL,
    "UserID"                      VARCHAR(50)   NOT NULL,

    -- HR & Employment Details
    "Designation"                 VARCHAR(100)  NULL,
    "Department"                  VARCHAR(100)  NULL,
    "NationalID"                  VARCHAR(50)   NULL,
    "EmploymentType"              VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
    "MonthlySalary"               NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "EmergencyContactName"        VARCHAR(150)  NULL,
    "EmergencyContactPhone"       VARCHAR(25)   NULL,
    "JoiningDate"                 DATE          NULL,
    "TerminationDate"             DATE          NULL,

    -- Supervision Hierarchy
    "ReportsToAdminID"            VARCHAR(50)   NULL,

    -- Operational & POS Approval Limits
    "MaxDiscountPercent"          NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
    "MaxRefundApprovalAmount"     NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxPurchaseApprovalAmount"   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxExpenseApprovalAmount"    NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxCashDrawerVariance"       NUMERIC(14,2) NOT NULL DEFAULT 0.00,

    -- Security, Override & Shift Access Controls
    "TwoFactorEnabled"            BOOLEAN       NOT NULL DEFAULT FALSE,
    "TwoFactorMethod"             VARCHAR(30)   NOT NULL DEFAULT 'None',
    "PinHash"                     VARCHAR(255)  NULL,
    "MustChangePassword"          BOOLEAN       NOT NULL DEFAULT FALSE,
    "PasswordChangedAt"           TIMESTAMP     NULL,
    "PasswordExpiresAt"           TIMESTAMP     NULL,
    "FailedLoginAttempts"         INTEGER       NOT NULL DEFAULT 0,
    "IsLockedOut"                 BOOLEAN       NOT NULL DEFAULT FALSE,
    "LockoutEndAt"                TIMESTAMP     NULL,
    "LastLoginIP"                 VARCHAR(64)   NULL,
    "ShiftStartTime"              TIME          NULL,
    "ShiftEndTime"                TIME          NULL,

    -- Manager Operational Capabilities
    "CanManageStaff"              BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageInventory"          BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanApprovePurchases"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanViewBranchReports"        BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanOverridePrices"           BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanVoidTransactions"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanCloseRegister"            BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanApproveExpenses"          BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Notes & Audit Info
    "Notes"                       TEXT          NULL,
    "CreatedBy"                   VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedBy"                   VARCHAR(50)   NOT NULL DEFAULT 'System',

    -- Primary Key & Unique Constraints
    CONSTRAINT "PK_Managers"        PRIMARY KEY ("ManagerID"),
    CONSTRAINT "UQ_Managers_UserID" UNIQUE ("UserID"),

    -- Foreign Keys
    CONSTRAINT "FK_Managers_UserID"
        FOREIGN KEY ("UserID")
        REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT "FK_Managers_ReportsToAdminID"
        FOREIGN KEY ("ReportsToAdminID")
        REFERENCES "Admins" ("AdminID")
        ON UPDATE CASCADE
        ON DELETE SET NULL,

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_Managers_ManagerID_Format"
        CHECK ("ManagerID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Managers_NationalID_Format"
        CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$'),
    CONSTRAINT "CK_Managers_EmploymentType_Valid"
        CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation')),
    CONSTRAINT "CK_Managers_MonthlySalary_NonNegative"
        CHECK ("MonthlySalary" >= 0.00),
    CONSTRAINT "CK_Managers_EmergencyPhone_Format"
        CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_Managers_EmploymentDates_Order"
        CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate"),
    CONSTRAINT "CK_Managers_MaxDiscountPercent_Range"
        CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00),
    CONSTRAINT "CK_Managers_ApprovalLimits_NonNegative"
        CHECK (
            "MaxRefundApprovalAmount" >= 0.00 AND
            "MaxPurchaseApprovalAmount" >= 0.00 AND
            "MaxExpenseApprovalAmount" >= 0.00 AND
            "MaxCashDrawerVariance" >= 0.00
        ),
    CONSTRAINT "CK_Managers_TwoFactorMethod_Valid"
        CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator')),
    CONSTRAINT "CK_Managers_TwoFactorEnabled_RequiresMethod"
        CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None'),
    CONSTRAINT "CK_Managers_FailedLoginAttempts_NonNegative"
        CHECK ("FailedLoginAttempts" >= 0),
    CONSTRAINT "CK_Managers_ShiftTimes_Paired"
        CHECK (
            ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
            ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
        )
);

-- =============================================================================
-- 3. Supervised Branch Scope Junction Table: "ManagerBranches"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "ManagerBranches" (
    "ManagerID" VARCHAR(50) NOT NULL,
    "BranchID"  VARCHAR(50) NOT NULL,

    CONSTRAINT "PK_ManagerBranches" PRIMARY KEY ("ManagerID", "BranchID"),

    CONSTRAINT "FK_ManagerBranches_ManagerID"
        FOREIGN KEY ("ManagerID")
        REFERENCES "Managers" ("ManagerID")
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT "FK_ManagerBranches_BranchID"
        FOREIGN KEY ("BranchID")
        REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

-- =============================================================================
-- 4. Idempotent Migration (if "Managers" already existed from EnsureTablesCreated)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveManagers";

UPDATE "Managers"
SET
    "ManagerID"             = UPPER(TRIM("ManagerID")),
    "UserID"                = UPPER(TRIM("UserID")),
    "Designation"           = NULLIF(TRIM("Designation"), ''),
    "Department"            = NULLIF(TRIM("Department"), ''),
    "NationalID"            = NULLIF(TRIM("NationalID"), ''),
    "EmploymentType"        = COALESCE(NULLIF(TRIM("EmploymentType"), ''), 'Full-Time'),
    "EmergencyContactName"  = NULLIF(TRIM("EmergencyContactName"), ''),
    "EmergencyContactPhone" = NULLIF(TRIM("EmergencyContactPhone"), ''),
    "ReportsToAdminID"      = NULLIF(UPPER(TRIM("ReportsToAdminID")), ''),
    "TwoFactorMethod"       = COALESCE(NULLIF(TRIM("TwoFactorMethod"), ''), 'None'),
    "PinHash"               = NULLIF(TRIM("PinHash"), ''),
    "LastLoginIP"           = NULLIF(TRIM("LastLoginIP"), ''),
    "Notes"                 = NULLIF(TRIM("Notes"), ''),
    "CreatedBy"             = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "UpdatedBy"             = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System')
WHERE "ManagerID" <> UPPER(TRIM("ManagerID"))
   OR "UserID" <> UPPER(TRIM("UserID"))
   OR "Designation" = ''
   OR "Department" = ''
   OR "NationalID" = ''
   OR "EmploymentType" IS NULL OR "EmploymentType" = ''
   OR "EmergencyContactName" = ''
   OR "EmergencyContactPhone" = ''
   OR "ReportsToAdminID" = ''
   OR ("ReportsToAdminID" IS NOT NULL AND "ReportsToAdminID" <> UPPER(TRIM("ReportsToAdminID")))
   OR "PinHash" = ''
   OR "LastLoginIP" = ''
   OR "Notes" = ''
   OR "TwoFactorMethod" IS NULL OR "TwoFactorMethod" = ''
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = '';

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Managers_UserID') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "FK_Managers_UserID"
            FOREIGN KEY ("UserID") REFERENCES "Users" ("UserID")
            ON UPDATE CASCADE ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Managers_ReportsToAdminID') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "FK_Managers_ReportsToAdminID"
            FOREIGN KEY ("ReportsToAdminID") REFERENCES "Admins" ("AdminID")
            ON UPDATE CASCADE ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_ManagerID_Format') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_ManagerID_Format"
            CHECK ("ManagerID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_NationalID_Format') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_NationalID_Format"
            CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_EmploymentType_Valid') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_EmploymentType_Valid"
            CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_MonthlySalary_NonNegative') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_MonthlySalary_NonNegative"
            CHECK ("MonthlySalary" >= 0.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_EmergencyPhone_Format') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_EmergencyPhone_Format"
            CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_EmploymentDates_Order') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_EmploymentDates_Order"
            CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_MaxDiscountPercent_Range') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_MaxDiscountPercent_Range"
            CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_ApprovalLimits_NonNegative') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_ApprovalLimits_NonNegative"
            CHECK (
                "MaxRefundApprovalAmount" >= 0.00 AND
                "MaxPurchaseApprovalAmount" >= 0.00 AND
                "MaxExpenseApprovalAmount" >= 0.00 AND
                "MaxCashDrawerVariance" >= 0.00
            );
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_TwoFactorMethod_Valid') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_TwoFactorMethod_Valid"
            CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_TwoFactorEnabled_RequiresMethod') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_TwoFactorEnabled_RequiresMethod"
            CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_FailedLoginAttempts_NonNegative') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_FailedLoginAttempts_NonNegative"
            CHECK ("FailedLoginAttempts" >= 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Managers_ShiftTimes_Paired') THEN
        ALTER TABLE "Managers"
            ADD CONSTRAINT "CK_Managers_ShiftTimes_Paired"
            CHECK (
                ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
                ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
            );
    END IF;
END $$;

-- =============================================================================
-- 5. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Managers_ManagerID_Lower"
    ON "Managers" (LOWER("ManagerID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Managers_UserID_Lower"
    ON "Managers" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Managers_NationalID_Lower"
    ON "Managers" (LOWER("NationalID"))
    WHERE "NationalID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Managers_Department"
    ON "Managers" ("Department")
    WHERE "Department" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Managers_Designation"
    ON "Managers" ("Designation")
    WHERE "Designation" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Managers_ReportsToAdminID"
    ON "Managers" ("ReportsToAdminID")
    WHERE "ReportsToAdminID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_ManagerBranches_BranchID"
    ON "ManagerBranches" ("BranchID");

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm') THEN
        CREATE INDEX IF NOT EXISTS "IX_Managers_ManagerID_Trgm"
            ON "Managers" USING GIN ("ManagerID" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Managers_Designation_Trgm"
            ON "Managers" USING GIN ("Designation" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Managers_Department_Trgm"
            ON "Managers" USING GIN ("Department" gin_trgm_ops);
    END IF;
END $$;

-- =============================================================================
-- 6. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_managers_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."ManagerID"             := UPPER(TRIM(NEW."ManagerID"));
    NEW."UserID"                := UPPER(TRIM(NEW."UserID"));
    NEW."Designation"           := NULLIF(TRIM(NEW."Designation"), '');
    NEW."Department"            := NULLIF(TRIM(NEW."Department"), '');
    NEW."NationalID"            := NULLIF(TRIM(NEW."NationalID"), '');
    NEW."EmploymentType"        := COALESCE(NULLIF(TRIM(NEW."EmploymentType"), ''), 'Full-Time');
    NEW."EmergencyContactName"  := NULLIF(TRIM(NEW."EmergencyContactName"), '');
    NEW."EmergencyContactPhone" := NULLIF(TRIM(NEW."EmergencyContactPhone"), '');
    NEW."ReportsToAdminID"      := NULLIF(UPPER(TRIM(NEW."ReportsToAdminID")), '');
    NEW."TwoFactorMethod"       := COALESCE(NULLIF(TRIM(NEW."TwoFactorMethod"), ''), 'None');
    NEW."PinHash"               := NULLIF(TRIM(NEW."PinHash"), '');
    NEW."LastLoginIP"           := NULLIF(TRIM(NEW."LastLoginIP"), '');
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

DROP TRIGGER IF EXISTS "TR_Managers_BeforeWrite" ON "Managers";
CREATE TRIGGER "TR_Managers_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Managers"
    FOR EACH ROW
    EXECUTE FUNCTION fn_managers_before_write();

-- =============================================================================
-- 7. Management View (Active Managers with User, Role, Sub-Role & Branch Scope)
-- =============================================================================
CREATE VIEW "vw_ActiveManagers" AS
SELECT
    m."ManagerID",
    m."UserID",
    u."FullName",
    u."Username",
    u."Email",
    u."PhoneNumber",
    u."RoleID",
    COALESCE(ur."RoleName", u."RoleName") AS "RoleName",
    u."SubRoleID",
    sr."SubRoleName",
    m."Designation",
    m."Department",
    m."EmploymentType",
    m."MonthlySalary",
    m."ReportsToAdminID",
    au."FullName" AS "ReportsToAdminName",
    u."BranchID" AS "PrimaryBranchID",
    b."BranchName" AS "PrimaryBranchName",
    COALESCE(
        (
            SELECT STRING_AGG(mb."BranchID", ', ' ORDER BY mb."BranchID")
            FROM "ManagerBranches" mb
            WHERE mb."ManagerID" = m."ManagerID"
        ),
        ''
    ) AS "AssignedBranchIDs",
    m."MaxDiscountPercent",
    m."MaxRefundApprovalAmount",
    m."MaxPurchaseApprovalAmount",
    m."MaxExpenseApprovalAmount",
    m."MaxCashDrawerVariance",
    m."TwoFactorEnabled",
    m."TwoFactorMethod",
    m."IsLockedOut",
    m."CanManageStaff",
    m."CanManageInventory",
    m."CanApprovePurchases",
    m."CanViewBranchReports",
    m."CanOverridePrices",
    m."CanVoidTransactions",
    m."CanCloseRegister",
    m."CanApproveExpenses",
    u."CreatedAt",
    u."UpdatedAt"
FROM "Managers" m
INNER JOIN "Users"     u  ON u."UserID" = m."UserID"
LEFT  JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT  JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT  JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
LEFT  JOIN "Admins"    a  ON a."AdminID" = m."ReportsToAdminID"
LEFT  JOIN "Users"     au ON au."UserID" = a."UserID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, m."ManagerID" ASC;

-- =============================================================================
-- 8. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "Managers" IS 'Store manager profiles extending Users with HR details, employment/compensation, supervision hierarchy, POS approval limits, 2FA/PIN controls, and operational capabilities.';
COMMENT ON TABLE "ManagerBranches" IS 'Junction table mapping explicit branches supervised by each Manager.';
COMMENT ON COLUMN "Managers"."ManagerID" IS 'Primary string identifier (e.g., MGR-123456 generated by ManagerIDGenarator).';
COMMENT ON COLUMN "Managers"."UserID" IS 'One-to-one FK referencing Users.UserID.';
COMMENT ON COLUMN "Managers"."ReportsToAdminID" IS 'Optional FK referencing Admins.AdminID of the supervising administrator.';
COMMENT ON COLUMN "Managers"."PinHash" IS 'Salted PBKDF2-SHA256 hash of POS manager override PIN produced by Utilities.PinHasher.';
