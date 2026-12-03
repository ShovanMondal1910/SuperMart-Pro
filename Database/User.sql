-- =============================================================================
-- SuperMart Pro - PostgreSQL Schema for Users
-- Source Model : Models/Users/User.cs (SuperMart_Pro.Models.User)
-- Database     : SuperMartPro (PostgreSQL / Npgsql)
-- Prerequisites: Database/Branch.sql, Database/Role.sql, Database/SubRole.sql
-- Description  : Creates/migrates the "Users" table with string "UserID" PK,
--                FK references to "UserRoles", "SubRoles", and "Branches",
--                strict data integrity constraints, indexing, audit trigger,
--                management view, and column comments.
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
-- 2. Main Table Definition: "Users"
-- =============================================================================
CREATE TABLE IF NOT EXISTS "Users" (
    -- Identity & Personal Info
    "UserID"            VARCHAR(50)  NOT NULL,
    "FullName"          VARCHAR(150) NOT NULL,
    "DateOfBirth"       DATE         NOT NULL,
    "Gender"            VARCHAR(30)  NOT NULL,
    "Photo"             BYTEA        NULL,

    -- Contact Info
    "PhoneNumber"       VARCHAR(25)  NOT NULL,
    "Email"             VARCHAR(150) NOT NULL,
    "Address"           VARCHAR(255) NOT NULL,

    -- Account & Role Assignment
    "Username"          VARCHAR(80)  NOT NULL,
    "PasswordHash"      VARCHAR(255) NOT NULL,
    "RoleID"            VARCHAR(50)  NOT NULL,
    "RoleName"          VARCHAR(50)  NOT NULL,
    "SubRoleID"         VARCHAR(50)  NULL,
    "IsActive"          BOOLEAN      NOT NULL DEFAULT TRUE,
    "BranchID"          VARCHAR(50)  NOT NULL,

    -- Security Recovery Info (Answers stored as salted PBKDF2-SHA256 hashes)
    "SecurityQuestion1" VARCHAR(200) NOT NULL,
    "SecurityAnswer1"   VARCHAR(255) NOT NULL,
    "SecurityQuestion2" VARCHAR(200) NOT NULL,
    "SecurityAnswer2"   VARCHAR(255) NOT NULL,

    -- Session & Audit Info
    "LastLogin"         TIMESTAMP    NULL,
    "LastLogout"        TIMESTAMP    NULL,
    "CreatedAt"         TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt"         TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Primary Key
    CONSTRAINT "PK_Users" PRIMARY KEY ("UserID"),

    -- Foreign Keys
    CONSTRAINT "FK_Users_RoleID"
        FOREIGN KEY ("RoleID")
        REFERENCES "UserRoles" ("RoleID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    CONSTRAINT "FK_Users_SubRoleID"
        FOREIGN KEY ("SubRoleID")
        REFERENCES "SubRoles" ("SubRoleID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    CONSTRAINT "FK_Users_BranchID"
        FOREIGN KEY ("BranchID")
        REFERENCES "Branches" ("BranchID")
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    -- Domain & Business Rule Check Constraints
    CONSTRAINT "CK_Users_UserID_Format"
        CHECK ("UserID" ~ '^[A-Za-z0-9\-_]{2,50}$'),
    CONSTRAINT "CK_Users_FullName_NotEmpty"
        CHECK (LENGTH(TRIM("FullName")) >= 2),
    CONSTRAINT "CK_Users_DateOfBirth_Valid"
        CHECK ("DateOfBirth" <= CURRENT_DATE),
    CONSTRAINT "CK_Users_Gender_Valid"
        CHECK ("Gender" IN ('Male', 'Female', 'Other', 'Prefer not to say')),
    CONSTRAINT "CK_Users_PhoneNumber_Format"
        CHECK ("PhoneNumber" ~ '^\+?[0-9\s\-]{7,20}$'),
    CONSTRAINT "CK_Users_Email_Format"
        CHECK ("Email" ~ '^[^@\s]+@[^@\s]+\.[^@\s]+$'),
    CONSTRAINT "CK_Users_Address_NotEmpty"
        CHECK (LENGTH(TRIM("Address")) >= 5),
    CONSTRAINT "CK_Users_Username_Format"
        CHECK ("Username" ~ '^[A-Za-z0-9._\-]{4,50}$'),
    CONSTRAINT "CK_Users_SecurityQuestions_Distinct"
        CHECK (LOWER(TRIM("SecurityQuestion1")) <> LOWER(TRIM("SecurityQuestion2"))),
    CONSTRAINT "CK_Users_AuditDates_Order"
        CHECK ("UpdatedAt" >= "CreatedAt")
);

-- =============================================================================
-- 3. Idempotent Migration (if "Users" already existed from EnsureTableCreated)
-- =============================================================================
DROP VIEW IF EXISTS "vw_ActiveAdmins";
DROP VIEW IF EXISTS "vw_ActiveUsers";

UPDATE "Users"
SET
    "UserID"            = UPPER(TRIM("UserID")),
    "FullName"          = TRIM("FullName"),
    "Gender"            = TRIM("Gender"),
    "PhoneNumber"       = TRIM("PhoneNumber"),
    "Email"             = TRIM("Email"),
    "Address"           = TRIM("Address"),
    "Username"          = TRIM("Username"),
    "RoleID"            = UPPER(TRIM("RoleID")),
    "RoleName"          = TRIM("RoleName"),
    "SubRoleID"         = UPPER(NULLIF(TRIM("SubRoleID"), '')),
    "BranchID"          = UPPER(TRIM("BranchID")),
    "SecurityQuestion1" = TRIM("SecurityQuestion1"),
    "SecurityQuestion2" = TRIM("SecurityQuestion2"),
    "CreatedAt"         = COALESCE("CreatedAt", CURRENT_TIMESTAMP),
    "UpdatedAt"         = GREATEST(COALESCE("UpdatedAt", CURRENT_TIMESTAMP), COALESCE("CreatedAt", CURRENT_TIMESTAMP))
WHERE "UserID" <> UPPER(TRIM("UserID"))
   OR "RoleID" <> UPPER(TRIM("RoleID"))
   OR "BranchID" <> UPPER(TRIM("BranchID"))
   OR "SubRoleID" = ''
   OR "CreatedAt" IS NULL
   OR "UpdatedAt" IS NULL
   OR "UpdatedAt" < "CreatedAt";

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Users_RoleID') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "FK_Users_RoleID"
            FOREIGN KEY ("RoleID") REFERENCES "UserRoles" ("RoleID")
            ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Users_SubRoleID') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "FK_Users_SubRoleID"
            FOREIGN KEY ("SubRoleID") REFERENCES "SubRoles" ("SubRoleID")
            ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Users_BranchID') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "FK_Users_BranchID"
            FOREIGN KEY ("BranchID") REFERENCES "Branches" ("BranchID")
            ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_UserID_Format') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_UserID_Format"
            CHECK ("UserID" ~ '^[A-Za-z0-9\-_]{2,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_FullName_NotEmpty') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_FullName_NotEmpty"
            CHECK (LENGTH(TRIM("FullName")) >= 2);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_DateOfBirth_Valid') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_DateOfBirth_Valid"
            CHECK ("DateOfBirth" <= CURRENT_DATE);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_Gender_Valid') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_Gender_Valid"
            CHECK ("Gender" IN ('Male', 'Female', 'Other', 'Prefer not to say'));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_PhoneNumber_Format') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_PhoneNumber_Format"
            CHECK ("PhoneNumber" ~ '^\+?[0-9\s\-]{7,20}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_Email_Format') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_Email_Format"
            CHECK ("Email" ~ '^[^@\s]+@[^@\s]+\.[^@\s]+$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_Address_NotEmpty') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_Address_NotEmpty"
            CHECK (LENGTH(TRIM("Address")) >= 5);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_Username_Format') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_Username_Format"
            CHECK ("Username" ~ '^[A-Za-z0-9._\-]{4,50}$');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_SecurityQuestions_Distinct') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_SecurityQuestions_Distinct"
            CHECK (LOWER(TRIM("SecurityQuestion1")) <> LOWER(TRIM("SecurityQuestion2")));
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Users_AuditDates_Order') THEN
        ALTER TABLE "Users"
            ADD CONSTRAINT "CK_Users_AuditDates_Order"
            CHECK ("UpdatedAt" >= "CreatedAt");
    END IF;
END $$;

-- =============================================================================
-- 4. Indexing Strategy
-- =============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_UserID_Lower"
    ON "Users" (LOWER("UserID"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_Username_Lower"
    ON "Users" (LOWER("Username"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_Email_Lower"
    ON "Users" (LOWER("Email"));

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_PhoneNumber_Lower"
    ON "Users" (LOWER("PhoneNumber"));

CREATE INDEX IF NOT EXISTS "IX_Users_RoleID_IsActive"
    ON "Users" ("RoleID", "IsActive", "UserID");

CREATE INDEX IF NOT EXISTS "IX_Users_BranchID_IsActive"
    ON "Users" ("BranchID", "IsActive", "UserID");

CREATE INDEX IF NOT EXISTS "IX_Users_SubRoleID"
    ON "Users" ("SubRoleID")
    WHERE "SubRoleID" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_Users_CreatedAt_UserID"
    ON "Users" ("CreatedAt" DESC, "UserID" ASC);

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm') THEN
        CREATE INDEX IF NOT EXISTS "IX_Users_UserID_Trgm"
            ON "Users" USING GIN ("UserID" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Users_FullName_Trgm"
            ON "Users" USING GIN ("FullName" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Users_Username_Trgm"
            ON "Users" USING GIN ("Username" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Users_Email_Trgm"
            ON "Users" USING GIN ("Email" gin_trgm_ops);
        CREATE INDEX IF NOT EXISTS "IX_Users_PhoneNumber_Trgm"
            ON "Users" USING GIN ("PhoneNumber" gin_trgm_ops);
    END IF;
END $$;

-- =============================================================================
-- 5. Data Integrity & Audit Trigger
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_users_before_write()
RETURNS TRIGGER AS $$
BEGIN
    NEW."UserID"            := UPPER(TRIM(NEW."UserID"));
    NEW."FullName"          := TRIM(NEW."FullName");
    NEW."Gender"            := TRIM(NEW."Gender");
    NEW."PhoneNumber"       := TRIM(NEW."PhoneNumber");
    NEW."Email"             := TRIM(NEW."Email");
    NEW."Address"           := TRIM(NEW."Address");
    NEW."Username"          := TRIM(NEW."Username");
    NEW."RoleID"            := UPPER(TRIM(NEW."RoleID"));
    NEW."RoleName"          := TRIM(NEW."RoleName");
    NEW."SubRoleID"         := UPPER(NULLIF(TRIM(NEW."SubRoleID"), ''));
    NEW."BranchID"          := UPPER(TRIM(NEW."BranchID"));
    NEW."SecurityQuestion1" := TRIM(NEW."SecurityQuestion1");
    NEW."SecurityQuestion2" := TRIM(NEW."SecurityQuestion2");

    IF TG_OP = 'INSERT' THEN
        NEW."CreatedAt" := COALESCE(NEW."CreatedAt", CURRENT_TIMESTAMP);
        NEW."UpdatedAt" := GREATEST(COALESCE(NEW."UpdatedAt", CURRENT_TIMESTAMP), NEW."CreatedAt");
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."CreatedAt" := OLD."CreatedAt";
        NEW."UpdatedAt" := GREATEST(CURRENT_TIMESTAMP, OLD."CreatedAt");
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS "TR_Users_BeforeWrite" ON "Users";
CREATE TRIGGER "TR_Users_BeforeWrite"
    BEFORE INSERT OR UPDATE ON "Users"
    FOR EACH ROW
    EXECUTE FUNCTION fn_users_before_write();

-- =============================================================================
-- 6. Management View (Active Users with Role, Sub-Role & Primary Branch)
-- =============================================================================
CREATE VIEW "vw_ActiveUsers" AS
SELECT
    u."UserID",
    u."FullName",
    u."DateOfBirth",
    u."Gender",
    u."PhoneNumber",
    u."Email",
    u."Username",
    u."RoleID",
    COALESCE(ur."RoleName", u."RoleName") AS "RoleName",
    u."SubRoleID",
    sr."SubRoleName",
    u."BranchID",
    b."BranchName",
    u."LastLogin",
    u."LastLogout",
    u."CreatedAt",
    u."UpdatedAt"
FROM "Users" u
LEFT JOIN "UserRoles" ur ON ur."RoleID" = u."RoleID"
LEFT JOIN "SubRoles"  sr ON sr."SubRoleID" = u."SubRoleID"
LEFT JOIN "Branches"  b  ON b."BranchID" = u."BranchID"
WHERE u."IsActive" = TRUE
ORDER BY u."CreatedAt" DESC, u."UserID" ASC;

-- =============================================================================
-- 7. Metadata Documentation (PostgreSQL Comments)
-- =============================================================================
COMMENT ON TABLE "Users" IS 'Base user account, identity, contact, role assignment, and recovery records for SuperMart Pro.';
COMMENT ON COLUMN "Users"."UserID" IS 'Primary string identifier (e.g., USR-123456 generated by UserIDGenarator).';
COMMENT ON COLUMN "Users"."PasswordHash" IS 'Salted PBKDF2-SHA256 password hash produced by Utilities.PasswordHasher.';
COMMENT ON COLUMN "Users"."SubRoleID" IS 'Foreign key referencing SubRoles.SubRoleID.';
COMMENT ON COLUMN "Users"."SecurityAnswer1" IS 'Salted PBKDF2-SHA256 hash produced by Utilities.SecurityAnswerHasher.';
COMMENT ON COLUMN "Users"."SecurityAnswer2" IS 'Salted PBKDF2-SHA256 hash produced by Utilities.SecurityAnswerHasher.';
