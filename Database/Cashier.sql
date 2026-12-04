-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for POS Cashiers
-- Source Model : Models/Users/Cashier.cs (SuperMart_Pro.Models.Cashier)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql,
--                Database/User.sql, Database/Admin.sql, Database/Manager.sql
-- Description  : Creates/migrates the "Cashiers" table with FK to "Users" and
--                "Managers", strict domain constraints, indexing,
--                normalization/audit trigger, management view, and comments.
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
-- 2. Main Table Definition: "Cashiers"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "Cashiers" (
    -- Identity & Base User Link
    "CashierID"                VARCHAR(50)   NOT NULL,
    "UserID"                   VARCHAR(50)   NOT NULL,

    -- HR & Employment Details
    "Designation"              VARCHAR(100)  NULL,
    "Department"               VARCHAR(100)  NULL,
    "NationalID"               VARCHAR(50)   NULL,
    "EmploymentType"           VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
    "MonthlySalary"            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "HourlyRate"               NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    "EmergencyContactName"     VARCHAR(150)  NULL,
    "EmergencyContactPhone"    VARCHAR(25)   NULL,
    "JoiningDate"              DATE          NULL,
    "TerminationDate"          DATE          NULL,

    -- Supervision & POS Terminal Assignment
    "ReportsToManagerID"       VARCHAR(50)   NULL,
    "AssignedTerminalCode"     VARCHAR(50)   NULL,

    -- POS Register & Transaction Limits
    "OpeningFloatAmount"       NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxDiscountPercent"       NUMERIC(5,2)  NOT NULL DEFAULT 0.00,
    "MaxRefundAmount"          NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxCashTransactionAmount" NUMERIC(14,2) NOT NULL DEFAULT 0.00,

    -- Security, Quick POS PIN & Shift Controls
    "TwoFactorEnabled"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "TwoFactorMethod"          VARCHAR(30)   NOT NULL DEFAULT 'None',
    "PinHash"                  VARCHAR(255)  NULL,
    "MustChangePassword"       BOOLEAN       NOT NULL DEFAULT FALSE,
    "PasswordChangedAt"        TIMESTAMP     NULL,
    "PasswordExpiresAt"        TIMESTAMP     NULL,
    "FailedLoginAttempts"      INTEGER       NOT NULL DEFAULT 0,
    "IsLockedOut"              BOOLEAN       NOT NULL DEFAULT FALSE,
    "LockoutEndAt"             TIMESTAMP     NULL,
    "LastLoginIP"              VARCHAR(64)   NULL,
    "ShiftStartTime"           TIME          NULL,
    "ShiftEndTime"             TIME          NULL,

    -- Cashier POS Capabilities
    "CanProcessSales"          BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanProcessReturns"        BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanApplyDiscounts"        BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanVoidTransactions"      BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanOpenCashDrawer"        BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanCloseRegister"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageStock"           BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageCustomers"       BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Notes & Audit Info
    "Notes"                    TEXT          NULL,
    "CreatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',

    -- Primary Key & Unique Constraints
    CONSTRAINT "PK_Cashiers"        PRIMARY KEY ("CashierID"),
    CONSTRAINT "UQ_Cashiers_UserID" UNIQUE ("UserID"),

    -- Foreign Keys
    CONSTRAINT "FK_Cashiers_UserID"
        FOREIGN KEY ("UserID")
        REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT "FK_Cashiers_ReportsToManagerID"
        FOREIGN KEY ("ReportsToManagerID")
        REFERENCES "Managers" ("ManagerID")
        ON UPDATE CASCADE
        ON DELETE SET NULL,

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_Cashiers_CashierID_Format"
        CHECK ("CashierID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Cashiers_NationalID_Format"
        CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$'),
    CONSTRAINT "CK_Cashiers_TerminalCode_Format"
        CHECK ("AssignedTerminalCode" IS NULL OR "AssignedTerminalCode" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Cashiers_EmploymentType_Valid"
        CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation')),
    CONSTRAINT "CK_Cashiers_Compensation_NonNegative"
        CHECK ("MonthlySalary" >= 0.00 AND "HourlyRate" >= 0.00),
    CONSTRAINT "CK_Cashiers_EmergencyPhone_Format"
        CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_Cashiers_EmploymentDates_Order"
        CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate"),
    CONSTRAINT "CK_Cashiers_MaxDiscountPercent_Range"
        CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00),
    CONSTRAINT "CK_Cashiers_PosLimits_NonNegative"
        CHECK (
            "OpeningFloatAmount" >= 0.00 AND
            "MaxRefundAmount" >= 0.00 AND
            "MaxCashTransactionAmount" >= 0.00
        ),
    CONSTRAINT "CK_Cashiers_TwoFactorMethod_Valid"
        CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator')),
    CONSTRAINT "CK_Cashiers_TwoFactorEnabled_RequiresMethod"
        CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None'),
    CONSTRAINT "CK_Cashiers_FailedLoginAttempts_NonNegative"
        CHECK ("FailedLoginAttempts" >= 0),
    CONSTRAINT "CK_Cashiers_ShiftTimes_Paired"
        CHECK (
            ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
            ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
        )
);

-- =============================================================================
-- 3. Idempotent Migration (if "Cashiers" already existed from EnsureTablesCreated)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveCashiers";

UPDATE "Cashiers"
SET
    "CashierID"             = UPPER(TRIM("CashierID")),
    "UserID"                = UPPER(TRIM("UserID")),
    "Designation"           = NULLIF(TRIM("Designation"), ''),
    "Department"            = NULLIF(TRIM("Department"), ''),
    "NationalID"            = NULLIF(TRIM("NationalID"), ''),
    "EmploymentType"        = COALESCE(NULLIF(TRIM("EmploymentType"), ''), 'Full-Time'),
    "EmergencyContactName"  = NULLIF(TRIM("EmergencyContactName"), ''),
    "EmergencyContactPhone" = NULLIF(TRIM("EmergencyContactPhone"), ''),
    "ReportsToManagerID"    = NULLIF(UPPER(TRIM("ReportsToManagerID")), ''),
    "AssignedTerminalCode"  = NULLIF(UPPER(TRIM("AssignedTerminalCode")), ''),
    "TwoFactorMethod"       = COALESCE(NULLIF(TRIM("TwoFactorMethod"), ''), 'None'),
    "PinHash"               = NULLIF(TRIM("PinHash"), ''),
    "LastLoginIP"           = NULLIF(TRIM("LastLoginIP"), ''),
    "Notes"                 = NULLIF(TRIM("Notes"), ''),
    "CreatedBy"             = COALESCE(NULLIF(TRIM("CreatedBy"), ''), 'System'),
    "UpdatedBy"             = COALESCE(NULLIF(TRIM("UpdatedBy"), ''), 'System')
WHERE "CashierID" <> UPPER(TRIM("CashierID"))
   OR "UserID" <> UPPER(TRIM("UserID"))
   OR "Designation" = ''
   OR "Department" = ''
   OR "NationalID" = ''
   OR "EmploymentType" IS NULL OR "EmploymentType" = ''
   OR "EmergencyContactName" = ''
   OR "EmergencyContactPhone" = ''
   OR "ReportsToManagerID" = ''
   OR ("ReportsToManagerID" IS NOT NULL AND "ReportsToManagerID" <> UPPER(TRIM("ReportsToManagerID")))
   OR "AssignedTerminalCode" = ''
   OR ("AssignedTerminalCode" IS NOT NULL AND "AssignedTerminalCode" <> UPPER(TRIM("AssignedTerminalCode")))
   OR "PinHash" = ''
   OR "LastLoginIP" = ''
   OR "Notes" = ''
   OR "TwoFactorMethod" IS NULL OR "TwoFactorMethod" = ''
   OR "CreatedBy" IS NULL OR "CreatedBy" = ''
   OR "UpdatedBy" IS NULL OR "UpdatedBy" = '';

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Cashiers_UserID') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "FK_Cashiers_UserID"
            FOREIGN KEY ("UserID") REFERENCES "Users" ("UserID")
            ON UPDATE CASCADE ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Cashiers_ReportsToManagerID') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "FK_Cashiers_ReportsToManagerID"
            FOREIGN KEY ("ReportsToManagerID") REFERENCES "Managers" ("ManagerID")
            ON UPDATE CASCADE ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_CashierID_Format') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_CashierID_Format"
            CHECK ("CashierID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_NationalID_Format') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_NationalID_Format"
            CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_TerminalCode_Format') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_TerminalCode_Format"
            CHECK ("AssignedTerminalCode" IS NULL OR "AssignedTerminalCode" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_EmploymentType_Valid') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_EmploymentType_Valid"
            CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_Compensation_NonNegative') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_Compensation_NonNegative"
            CHECK ("MonthlySalary" >= 0.00 AND "HourlyRate" >= 0.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_EmergencyPhone_Format') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_EmergencyPhone_Format"
            CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_EmploymentDates_Order') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_EmploymentDates_Order"
            CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate");
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_MaxDiscountPercent_Range') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_MaxDiscountPercent_Range"
            CHECK ("MaxDiscountPercent" >= 0.00 AND "MaxDiscountPercent" <= 100.00);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_PosLimits_NonNegative') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_PosLimits_NonNegative"
            CHECK (
                "OpeningFloatAmount" >= 0.00 AND
                "MaxRefundAmount" >= 0.00 AND
                "MaxCashTransactionAmount" >= 0.00
            );
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_TwoFactorMethod_Valid') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_TwoFactorMethod_Valid"
            CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_TwoFactorEnabled_RequiresMethod') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_TwoFactorEnabled_RequiresMethod"
            CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_FailedLoginAttempts_NonNegative') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_FailedLoginAttempts_NonNegative"
            CHECK ("FailedLoginAttempts" >= 0);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Cashiers_ShiftTimes_Paired') THEN
        ALTER TABLE "Cashiers"
            ADD CONSTRAINT "CK_Cashiers_ShiftTimes_Paired"
            CHECK (
                ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
                ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
            );
    END IF;
END $$;

-- =============================================================================
-- 4. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Cashiers_CashierID_Lower"
    ON "Cashiers" (LOWER("CashierID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Cashiers_UserID_Lower"
    ON "Cashiers" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Cashiers_NationalID_Lower"
    ON "Cashiers" (LOWER("NationalID"))
    WHERE "NationalID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Cashiers_ReportsToManagerID"
    ON "Cashiers" ("ReportsToManagerID")
    WHERE "ReportsToManagerID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Cashiers_AssignedTerminalCode"
    ON "Cashiers" ("AssignedTerminalCode")
    WHERE "AssignedTerminalCode" IS NOT NULL;

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm') THEN
        CREATE INDEX IF NOT EXISTS "IX_Cashiers_CashierID_Trgm"
            ON "Cashiers" USING GIN ("CashierID" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Cashiers_TerminalCode_Trgm"
            ON "Cashiers" USING GIN ("AssignedTerminalCode" gin_trgm_ops);
    END IF;
END $$;

-- =============================================================================
-- 5. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_cashiers_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."CashierID"             := UPPER(TRIM(NEW."CashierID"));
    NEW."UserID"                := UPPER(TRIM(NEW."UserID"));
    NEW."Designation"           := NULLIF(TRIM(NEW."Designation"), '');
    NEW."Department"            := NULLIF(TRIM(NEW."Department"), '');
    NEW."NationalID"            := NULLIF(TRIM(NEW."NationalID"), '');
    NEW."EmploymentType"        := COALESCE(NULLIF(TRIM(NEW."EmploymentType"), ''), 'Full-Time');
    NEW."EmergencyContactName"  := NULLIF(TRIM(NEW."EmergencyContactName"), '');
    NEW."EmergencyContactPhone" := NULLIF(TRIM(NEW."EmergencyContactPhone"), '');
    NEW."ReportsToManagerID"    := NULLIF(UPPER(TRIM(NEW."ReportsToManagerID")), '');
    NEW."AssignedTerminalCode"  := NULLIF(UPPER(TRIM(NEW."AssignedTerminalCode")), '');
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

DROP TRIGGER IF EXISTS "TR_Cashiers_BeforeWrite" ON "Cashiers";
CREATE TRIGGER "TR_Cashiers_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Cashiers"
    FOR EACH ROW
    EXECUTE FUNCTION fn_cashiers_before_write();

-- =============================================================================
-- 6. Management View (Active Cashiers with User, Role, Sub-Role & Manager)
-- =============================================================================
CREATE VIEW "vw_ActiveCashiers" AS
SELECT
    c."CashierID",
    c."UserID",
    u."FullName",
    u."Username",
    u."Email",
    u."PhoneNumber",
    u."RoleID",
    COALESCE(ur."RoleName", u."RoleName") AS "RoleName",
    u."SubRoleID",
    sr."SubRoleName",
    c."Designation",
    c."Department",
    c."EmploymentType",
    c."MonthlySalary",
    c."HourlyRate",
    c."ReportsToManagerID",
    mu."FullName" AS "ReportsToManagerName",
    u."BranchID",
    b."BranchName",
    c."AssignedTerminalCode",
    c."OpeningFloatAmount",
    c."MaxDiscountPercent",
    c."MaxRefundAmount",
    c."MaxCashTransactionAmount",
    c."TwoFactorEnabled",
    c."TwoFactorMethod",
    c."IsLockedOut",
    c."CanProcessSales",
    c."CanProcessReturns",
    c."CanApplyDiscounts",
    c."CanVoidTransactions",
    c."CanOpenCashDrawer",
    c."CanCloseRegister",
    c."CanManageStock",
    c."CanManageCustomers",
    u."CreatedAt",
    u."UpdatedAt"
FROM "Cashiers" c
INNER JOIN "Users"     u  ON u."UserID" = c."UserID"
LEFT  JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT  JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT  JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
LEFT  JOIN "Managers"  m  ON m."ManagerID" = c."ReportsToManagerID"
LEFT  JOIN "Users"     mu ON mu."UserID" = m."UserID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, c."CashierID" ASC;

-- =============================================================================
-- 7. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "Cashiers" IS 'POS cashier profiles extending Users with HR details, supervisor manager link, terminal assignment, POS limits, quick PIN/2FA controls, and POS capabilities.';
COMMENT ON COLUMN "Cashiers"."CashierID" IS 'Primary string identifier (e.g., CSH-123456 generated by CashierIDGenarator).';
COMMENT ON COLUMN "Cashiers"."UserID" IS 'One-to-one FK referencing Users.UserID.';
COMMENT ON COLUMN "Cashiers"."ReportsToManagerID" IS 'Optional FK referencing Managers.ManagerID of the supervising store manager.';
COMMENT ON COLUMN "Cashiers"."PinHash" IS 'Salted PBKDF2-SHA256 hash of quick POS lock/unlock PIN produced by Utilities.PinHasher.';
