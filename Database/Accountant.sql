-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Finance & Accounting Team
-- Source Model : Models/Users/Accountant.cs (SuperMart_Pro.Models.Accountant)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql,
--                Database/User.sql, Database/Admin.sql
-- =============================================================================

DO $$
BEGIN
    CREATE EXTENSION IF NOT EXISTS pg_trgm;
EXCEPTION
    WHEN insufficient_privilege OR undefined_file THEN
        RAISE NOTICE 'Skipping pg_trgm extension creation (insufficient privilege or unavailable).';
END $$;

CREATE TABLE IF NOT EXISTS "Accountants" (
    "AccountantID"                       VARCHAR(50)   NOT NULL,
    "UserID"                             VARCHAR(50)   NOT NULL,
    "Designation"                        VARCHAR(100)  NULL,
    "Department"                         VARCHAR(100)  NULL,
    "NationalID"                         VARCHAR(50)   NULL,
    "EmploymentType"                     VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
    "MonthlySalary"                      NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "EmergencyContactName"               VARCHAR(150)  NULL,
    "EmergencyContactPhone"              VARCHAR(25)   NULL,
    "JoiningDate"                        DATE          NULL,
    "TerminationDate"                    DATE          NULL,
    "ReportsToAdminID"                   VARCHAR(50)   NULL,
    "AssignedCostCenterCode"             VARCHAR(50)   NULL,
    "CertificationID"                    VARCHAR(80)   NULL,
    "FiscalLedgerScope"                  VARCHAR(40)   NOT NULL DEFAULT 'Branch Only',
    "MaxExpenseEntryAmount"              NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxJournalAdjustmentAmount"         NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxSupplierPayoutAmount"            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxPettyCashReconciliationAmount"   NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "TwoFactorEnabled"                   BOOLEAN       NOT NULL DEFAULT FALSE,
    "TwoFactorMethod"                    VARCHAR(30)   NOT NULL DEFAULT 'None',
    "PinHash"                            VARCHAR(255)  NULL,
    "MustChangePassword"                 BOOLEAN       NOT NULL DEFAULT FALSE,
    "PasswordChangedAt"                  TIMESTAMP     NULL,
    "PasswordExpiresAt"                  TIMESTAMP     NULL,
    "FailedLoginAttempts"                INTEGER       NOT NULL DEFAULT 0,
    "IsLockedOut"                        BOOLEAN       NOT NULL DEFAULT FALSE,
    "LockoutEndAt"                       TIMESTAMP     NULL,
    "LastLoginIP"                        VARCHAR(64)   NULL,
    "ShiftStartTime"                     TIME          NULL,
    "ShiftEndTime"                       TIME          NULL,
    "CanManageExpenses"                  BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanApproveExpenses"                 BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanViewBranchReports"               BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanViewReports"                     BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanExportData"                      BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanAuditCashRegisters"              BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanManageTaxCompliance"             BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanReconcileSuppliers"              BOOLEAN       NOT NULL DEFAULT TRUE,
    "Notes"                              TEXT          NULL,
    "CreatedBy"                          VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedBy"                          VARCHAR(50)   NOT NULL DEFAULT 'System',

    CONSTRAINT "PK_Accountants"        PRIMARY KEY ("AccountantID"),
    CONSTRAINT "UQ_Accountants_UserID" UNIQUE ("UserID"),

    CONSTRAINT "FK_Accountants_UserID"
        FOREIGN KEY ("UserID") REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE ON DELETE CASCADE,

    CONSTRAINT "FK_Accountants_ReportsToAdminID"
        FOREIGN KEY ("ReportsToAdminID") REFERENCES "Admins" ("AdminID")
        ON UPDATE CASCADE ON DELETE SET NULL,

    CONSTRAINT "CK_Accountants_ID_Format"
        CHECK ("AccountantID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Accountants_NationalID_Format"
        CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$'),
    CONSTRAINT "CK_Accountants_CostCenterCode_Format"
        CHECK ("AssignedCostCenterCode" IS NULL OR "AssignedCostCenterCode" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Accountants_EmploymentType_Valid"
        CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation')),
    CONSTRAINT "CK_Accountants_LedgerScope_Valid"
        CHECK ("FiscalLedgerScope" IN ('Branch Only', 'Multi-Branch', 'Enterprise')),
    CONSTRAINT "CK_Accountants_Salary_NonNegative"
        CHECK ("MonthlySalary" >= 0.00),
    CONSTRAINT "CK_Accountants_EmergencyPhone_Format"
        CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_Accountants_EmploymentDates_Order"
        CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate"),
    CONSTRAINT "CK_Accountants_Limits_NonNegative"
        CHECK (
            "MaxExpenseEntryAmount" >= 0.00 AND
            "MaxJournalAdjustmentAmount" >= 0.00 AND
            "MaxSupplierPayoutAmount" >= 0.00 AND
            "MaxPettyCashReconciliationAmount" >= 0.00
        ),
    CONSTRAINT "CK_Accountants_TwoFactorMethod_Valid"
        CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator')),
    CONSTRAINT "CK_Accountants_TwoFactorEnabled_RequiresMethod"
        CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None'),
    CONSTRAINT "CK_Accountants_FailedLoginAttempts_NonNegative"
        CHECK ("FailedLoginAttempts" >= 0),
    CONSTRAINT "CK_Accountants_ShiftTimes_Paired"
        CHECK (
            ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
            ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
        )
);

DROP VIEW IF EXISTS "vw_ActiveAccountants";

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Accountants_AccountantID_Lower"
    ON "Accountants" (LOWER("AccountantID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Accountants_UserID_Lower"
    ON "Accountants" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Accountants_NationalID_Lower"
    ON "Accountants" (LOWER("NationalID"))
    WHERE "NationalID" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Accountants_CertificationID_Lower"
    ON "Accountants" (LOWER("CertificationID"))
    WHERE "CertificationID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Accountants_ReportsToAdminID"
    ON "Accountants" ("ReportsToAdminID")
    WHERE "ReportsToAdminID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Accountants_CostCenterCode"
    ON "Accountants" ("AssignedCostCenterCode")
    WHERE "AssignedCostCenterCode" IS NOT NULL;

CREATE OR REPLACE FUNCTION fn_accountant_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."AccountantID"           := UPPER(TRIM(NEW."AccountantID"));
    NEW."UserID"                 := UPPER(TRIM(NEW."UserID"));
    NEW."Designation"            := NULLIF(TRIM(NEW."Designation"), '');
    NEW."Department"             := NULLIF(TRIM(NEW."Department"), '');
    NEW."NationalID"             := NULLIF(TRIM(NEW."NationalID"), '');
    NEW."EmploymentType"         := COALESCE(NULLIF(TRIM(NEW."EmploymentType"), ''), 'Full-Time');
    NEW."EmergencyContactName"   := NULLIF(TRIM(NEW."EmergencyContactName"), '');
    NEW."EmergencyContactPhone"  := NULLIF(TRIM(NEW."EmergencyContactPhone"), '');
    NEW."ReportsToAdminID"       := NULLIF(UPPER(TRIM(NEW."ReportsToAdminID")), '');
    NEW."AssignedCostCenterCode" := NULLIF(UPPER(TRIM(NEW."AssignedCostCenterCode")), '');
    NEW."CertificationID"        := NULLIF(UPPER(TRIM(NEW."CertificationID")), '');
    NEW."FiscalLedgerScope"      := COALESCE(NULLIF(TRIM(NEW."FiscalLedgerScope"), ''), 'Branch Only');
    NEW."TwoFactorMethod"        := COALESCE(NULLIF(TRIM(NEW."TwoFactorMethod"), ''), 'None');
    NEW."PinHash"                := NULLIF(TRIM(NEW."PinHash"), '');
    NEW."LastLoginIP"            := NULLIF(TRIM(NEW."LastLoginIP"), '');
    NEW."Notes"                  := NULLIF(TRIM(NEW."Notes"), '');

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

DROP TRIGGER IF EXISTS "TR_Accountants_BeforeWrite" ON "Accountants";
CREATE TRIGGER "TR_Accountants_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Accountants"
    FOR EACH ROW
    EXECUTE FUNCTION fn_accountant_before_write();

CREATE VIEW "vw_ActiveAccountants" AS
SELECT
    a."AccountantID",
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
    a."EmploymentType",
    a."MonthlySalary",
    a."ReportsToAdminID",
    au."FullName" AS "ReportsToAdminName",
    u."BranchID",
    b."BranchName",
    a."AssignedCostCenterCode",
    a."CertificationID",
    a."FiscalLedgerScope",
    a."MaxExpenseEntryAmount",
    a."MaxJournalAdjustmentAmount",
    a."MaxSupplierPayoutAmount",
    a."MaxPettyCashReconciliationAmount",
    a."TwoFactorEnabled",
    a."TwoFactorMethod",
    a."IsLockedOut",
    u."CreatedAt",
    u."UpdatedAt"
FROM "Accountants" a
INNER JOIN "Users"     u  ON u."UserID" = a."UserID"
LEFT  JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT  JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT  JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
LEFT  JOIN "Admins"    ad ON ad."AdminID" = a."ReportsToAdminID"
LEFT  JOIN "Users"     au ON au."UserID" = ad."UserID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, a."AccountantID" ASC;
