-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Inventory & Warehouse Staff
-- Source Model : Models/Users/InventoryStaff.cs (SuperMart_Pro.Models.InventoryStaff)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql,
--                Database/User.sql, Database/Admin.sql, Database/Manager.sql
-- =============================================================================

DO $$
BEGIN
    CREATE EXTENSION IF NOT EXISTS pg_trgm;
EXCEPTION
    WHEN insufficient_privilege OR undefined_file THEN
        RAISE NOTICE 'Skipping pg_trgm extension creation (insufficient privilege or unavailable).';
END $$;

CREATE TABLE IF NOT EXISTS "InventoryStaff" (
    "InventoryStaffID"         VARCHAR(50)   NOT NULL,
    "UserID"                   VARCHAR(50)   NOT NULL,
    "Designation"              VARCHAR(100)  NULL,
    "Department"               VARCHAR(100)  NULL,
    "NationalID"               VARCHAR(50)   NULL,
    "EmploymentType"           VARCHAR(40)   NOT NULL DEFAULT 'Full-Time',
    "MonthlySalary"            NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "EmergencyContactName"     VARCHAR(150)  NULL,
    "EmergencyContactPhone"    VARCHAR(25)   NULL,
    "JoiningDate"              DATE          NULL,
    "TerminationDate"          DATE          NULL,
    "ReportsToManagerID"       VARCHAR(50)   NULL,
    "AssignedWarehouseCode"    VARCHAR(50)   NULL,
    "AssignedZone"             VARCHAR(100)  NULL,
    "MaxStockAdjustmentValue"  NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxWriteOffAmount"        NUMERIC(14,2) NOT NULL DEFAULT 0.00,
    "MaxPurchaseReceiveAmount" NUMERIC(14,2) NOT NULL DEFAULT 0.00,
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
    "CanManageProducts"        BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanManageInventory"       BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanManageStock"           BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanManageSuppliers"       BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanReceiveShipments"      BOOLEAN       NOT NULL DEFAULT TRUE,
    "CanTransferStock"         BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanAdjustStock"           BOOLEAN       NOT NULL DEFAULT FALSE,
    "CanWriteOffDamaged"       BOOLEAN       NOT NULL DEFAULT FALSE,
    "Notes"                    TEXT          NULL,
    "CreatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',
    "UpdatedBy"                VARCHAR(50)   NOT NULL DEFAULT 'System',

    CONSTRAINT "PK_InventoryStaff"        PRIMARY KEY ("InventoryStaffID"),
    CONSTRAINT "UQ_InventoryStaff_UserID" UNIQUE ("UserID"),

    CONSTRAINT "FK_InventoryStaff_UserID"
        FOREIGN KEY ("UserID") REFERENCES "Users" ("UserID")
        ON UPDATE CASCADE ON DELETE CASCADE,

    CONSTRAINT "FK_InventoryStaff_ReportsToManagerID"
        FOREIGN KEY ("ReportsToManagerID") REFERENCES "Managers" ("ManagerID")
        ON UPDATE CASCADE ON DELETE SET NULL,

    CONSTRAINT "CK_InventoryStaff_ID_Format"
        CHECK ("InventoryStaffID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_InventoryStaff_NationalID_Format"
        CHECK ("NationalID" IS NULL OR "NationalID" ~ '^[A-Za-z0-9\-_]{5,50}$'),
    CONSTRAINT "CK_InventoryStaff_WarehouseCode_Format"
        CHECK ("AssignedWarehouseCode" IS NULL OR "AssignedWarehouseCode" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_InventoryStaff_EmploymentType_Valid"
        CHECK ("EmploymentType" IN ('Full-Time', 'Part-Time', 'Contract', 'Probation')),
    CONSTRAINT "CK_InventoryStaff_Salary_NonNegative"
        CHECK ("MonthlySalary" >= 0.00),
    CONSTRAINT "CK_InventoryStaff_EmergencyPhone_Format"
        CHECK ("EmergencyContactPhone" IS NULL OR "EmergencyContactPhone" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_InventoryStaff_EmploymentDates_Order"
        CHECK ("TerminationDate" IS NULL OR "JoiningDate" IS NULL OR "TerminationDate" >= "JoiningDate"),
    CONSTRAINT "CK_InventoryStaff_Limits_NonNegative"
        CHECK (
            "MaxStockAdjustmentValue" >= 0.00 AND
            "MaxWriteOffAmount" >= 0.00 AND
            "MaxPurchaseReceiveAmount" >= 0.00
        ),
    CONSTRAINT "CK_InventoryStaff_TwoFactorMethod_Valid"
        CHECK ("TwoFactorMethod" IN ('None', 'Email', 'SMS', 'Authenticator')),
    CONSTRAINT "CK_InventoryStaff_TwoFactorEnabled_RequiresMethod"
        CHECK (NOT "TwoFactorEnabled" OR "TwoFactorMethod" <> 'None'),
    CONSTRAINT "CK_InventoryStaff_FailedLoginAttempts_NonNegative"
        CHECK ("FailedLoginAttempts" >= 0),
    CONSTRAINT "CK_InventoryStaff_ShiftTimes_Paired"
        CHECK (
            ("ShiftStartTime" IS NULL) = ("ShiftEndTime" IS NULL) AND
            ("ShiftStartTime" IS NULL OR "ShiftStartTime" <> "ShiftEndTime")
        )
);

DROP VIEW IF EXISTS "vw_ActiveInventoryStaff";

CREATE UNIQUE INDEX IF NOT EXISTS "UX_InventoryStaff_InventoryStaffID_Lower"
    ON "InventoryStaff" (LOWER("InventoryStaffID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_InventoryStaff_UserID_Lower"
    ON "InventoryStaff" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_InventoryStaff_NationalID_Lower"
    ON "InventoryStaff" (LOWER("NationalID"))
    WHERE "NationalID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_InventoryStaff_ReportsToManagerID"
    ON "InventoryStaff" ("ReportsToManagerID")
    WHERE "ReportsToManagerID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_InventoryStaff_AssignedWarehouseCode"
    ON "InventoryStaff" ("AssignedWarehouseCode")
    WHERE "AssignedWarehouseCode" IS NOT NULL;

CREATE OR REPLACE FUNCTION fn_inventory_staff_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."InventoryStaffID"      := UPPER(TRIM(NEW."InventoryStaffID"));
    NEW."UserID"                := UPPER(TRIM(NEW."UserID"));
    NEW."Designation"           := NULLIF(TRIM(NEW."Designation"), '');
    NEW."Department"            := NULLIF(TRIM(NEW."Department"), '');
    NEW."NationalID"            := NULLIF(TRIM(NEW."NationalID"), '');
    NEW."EmploymentType"        := COALESCE(NULLIF(TRIM(NEW."EmploymentType"), ''), 'Full-Time');
    NEW."EmergencyContactName"  := NULLIF(TRIM(NEW."EmergencyContactName"), '');
    NEW."EmergencyContactPhone" := NULLIF(TRIM(NEW."EmergencyContactPhone"), '');
    NEW."ReportsToManagerID"    := NULLIF(UPPER(TRIM(NEW."ReportsToManagerID")), '');
    NEW."AssignedWarehouseCode" := NULLIF(UPPER(TRIM(NEW."AssignedWarehouseCode")), '');
    NEW."AssignedZone"          := NULLIF(TRIM(NEW."AssignedZone"), '');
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

DROP TRIGGER IF EXISTS "TR_InventoryStaff_BeforeWrite" ON "InventoryStaff";
CREATE TRIGGER "TR_InventoryStaff_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "InventoryStaff"
    FOR EACH ROW
    EXECUTE FUNCTION fn_inventory_staff_before_write();

CREATE VIEW "vw_ActiveInventoryStaff" AS
SELECT
    i."InventoryStaffID",
    i."UserID",
    u."FullName",
    u."Username",
    u."Email",
    u."PhoneNumber",
    u."RoleID",
    COALESCE(ur."RoleName", u."RoleName") AS "RoleName",
    u."SubRoleID",
    sr."SubRoleName",
    i."Designation",
    i."Department",
    i."EmploymentType",
    i."MonthlySalary",
    i."ReportsToManagerID",
    mu."FullName" AS "ReportsToManagerName",
    u."BranchID",
    b."BranchName",
    i."AssignedWarehouseCode",
    i."AssignedZone",
    i."MaxStockAdjustmentValue",
    i."MaxWriteOffAmount",
    i."MaxPurchaseReceiveAmount",
    i."TwoFactorEnabled",
    i."TwoFactorMethod",
    i."IsLockedOut",
    u."CreatedAt",
    u."UpdatedAt"
FROM "InventoryStaff" i
INNER JOIN "Users"     u  ON u."UserID" = i."UserID"
LEFT  JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT  JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT  JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
LEFT  JOIN "Managers"  m  ON m."ManagerID" = i."ReportsToManagerID"
LEFT  JOIN "Users"     mu ON mu."UserID" = m."UserID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, i."InventoryStaffID" ASC;
