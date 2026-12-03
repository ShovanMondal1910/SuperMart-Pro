using Npgsql;
using SuperMart_Pro.Database;
using SuperMart_Pro.Models;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SuperMart_Pro.Controllers
{
    public static class UserController
    {
        private static bool _tableEnsured;

        public const int MaxPhotoBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly HashSet<string> AllowedGenders = new(StringComparer.OrdinalIgnoreCase)
        {
            "Male", "Female", "Other", "Prefer not to say"
        };

        public static void EnsureTableCreated()
        {
            if (_tableEnsured) return;

            RoleController.EnsureTablesCreated();
            BranchController.EnsureTableCreated();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                const string query = @"
                    CREATE TABLE IF NOT EXISTS ""Users"" (
                        ""UserID""            VARCHAR(50)  PRIMARY KEY,
                        ""FullName""          VARCHAR(150) NOT NULL,
                        ""DateOfBirth""       DATE         NOT NULL,
                        ""Gender""            VARCHAR(30)  NOT NULL,
                        ""Photo""             BYTEA        NULL,
                        ""PhoneNumber""       VARCHAR(25)  NOT NULL,
                        ""Email""             VARCHAR(150) NOT NULL,
                        ""Address""           VARCHAR(255) NOT NULL,
                        ""Username""          VARCHAR(80)  NOT NULL,
                        ""PasswordHash""      VARCHAR(255) NOT NULL,
                        ""RoleID""            VARCHAR(50)  NOT NULL REFERENCES ""UserRoles"" (""RoleID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""RoleName""          VARCHAR(50)  NOT NULL,
                        ""SubRoleID""         VARCHAR(50)  NULL REFERENCES ""SubRoles"" (""SubRoleID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""IsActive""          BOOLEAN      NOT NULL DEFAULT TRUE,
                        ""BranchID""          VARCHAR(50)  NOT NULL REFERENCES ""Branches"" (""BranchID"") ON UPDATE CASCADE ON DELETE RESTRICT,
                        ""SecurityQuestion1"" VARCHAR(200) NOT NULL,
                        ""SecurityAnswer1""   VARCHAR(255) NOT NULL,
                        ""SecurityQuestion2"" VARCHAR(200) NOT NULL,
                        ""SecurityAnswer2""   VARCHAR(255) NOT NULL,
                        ""LastLogin""         TIMESTAMP    NULL,
                        ""LastLogout""        TIMESTAMP    NULL,
                        ""CreatedAt""         TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        ""UpdatedAt""         TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Users_UserID_Lower""
                        ON ""Users"" (LOWER(""UserID""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Users_Username_Lower""
                        ON ""Users"" (LOWER(""Username""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Users_Email_Lower""
                        ON ""Users"" (LOWER(""Email""));
                    CREATE UNIQUE INDEX IF NOT EXISTS ""UX_Users_PhoneNumber_Lower""
                        ON ""Users"" (LOWER(""PhoneNumber""));";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                _tableEnsured = true;
            }
            catch
            {
            }
        }

        internal static object DbNullIfWhiteSpace(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        public static bool IsValidID(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^[A-Za-z0-9\-_]{2,50}$");

        public static bool IsValidFullName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string trimmed = value.Trim();
            return trimmed.Length is >= 2 and <= 150 &&
                   Regex.IsMatch(trimmed, @"^[\p{L}\s.'\-]{2,150}$");
        }

        public static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Date.Year;
            if (birthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }

        public static bool IsValidPhoneNumber(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string trimmed = value.Trim();
            if (!Regex.IsMatch(trimmed, @"^\+?[0-9\s\-]{7,20}$"))
                return false;

            int digitCount = trimmed.Count(char.IsDigit);
            return digitCount is >= 7 and <= 15;
        }

        public static bool IsValidEmail(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string trimmed = value.Trim();
            return trimmed.Length <= 150 &&
                   Regex.IsMatch(trimmed, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidUsername(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            Regex.IsMatch(value.Trim(), @"^[A-Za-z0-9._\-]{4,50}$");

        public static bool IsStrongPassword(string? password) =>
            !string.IsNullOrEmpty(password) &&
            password.Length is >= 8 and <= 100 &&
            password.Any(char.IsUpper) &&
            password.Any(char.IsLower) &&
            password.Any(char.IsDigit);

        /// <summary>
        /// Validates all core <see cref="User"/> fields before persistence.
        /// </summary>
        public static bool ValidateUser(User? user, out string errorMessage, bool requirePasswordHash = true)
        {
            errorMessage = string.Empty;
            if (user == null)
            {
                errorMessage = "User data cannot be null.";
                return false;
            }

            if (!IsValidID(user.UserID))
            {
                errorMessage = "User ID must be 2-50 alphanumeric, '-', or '_' characters.";
                return false;
            }

            if (!IsValidFullName(user.FullName))
            {
                errorMessage = "Full Name must be 2-150 valid name characters (letters, spaces, '.', ''', '-').";
                return false;
            }

            if (user.DateOfBirth == default || user.DateOfBirth.Date > DateTime.Today)
            {
                errorMessage = "Please provide a valid Date of Birth.";
                return false;
            }

            int age = CalculateAge(user.DateOfBirth);
            if (age < 18 || age > 100)
            {
                errorMessage = "User must be between 18 and 100 years old.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Gender) || !AllowedGenders.Contains(user.Gender.Trim()))
            {
                errorMessage = "Please select a valid Gender.";
                return false;
            }

            if (user.Photo != null && user.Photo.Length > MaxPhotoBytes)
            {
                errorMessage = "Photo size cannot exceed 5 MB.";
                return false;
            }

            if (!IsValidPhoneNumber(user.PhoneNumber))
            {
                errorMessage = "Please provide a valid Phone Number (7-15 digits).";
                return false;
            }

            if (!IsValidEmail(user.Email))
            {
                errorMessage = "Please provide a valid Email address.";
                return false;
            }

            string address = user.Address?.Trim() ?? string.Empty;
            if (address.Length is < 5 or > 255)
            {
                errorMessage = "Address must be between 5 and 255 characters.";
                return false;
            }

            if (!IsValidUsername(user.Username))
            {
                errorMessage = "Username must be 4-50 characters (letters, digits, '.', '_', or '-').";
                return false;
            }

            if (requirePasswordHash && string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                errorMessage = "Password is required.";
                return false;
            }

            if (!IsValidID(user.RoleID))
            {
                errorMessage = "Valid Role is required.";
                return false;
            }

            if (!IsValidID(user.BranchID))
            {
                errorMessage = "Valid Primary Branch is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.SecurityQuestion1) ||
                string.IsNullOrWhiteSpace(user.SecurityAnswer1) ||
                string.IsNullOrWhiteSpace(user.SecurityQuestion2) ||
                string.IsNullOrWhiteSpace(user.SecurityAnswer2))
            {
                errorMessage = "Both security questions and answers are required.";
                return false;
            }

            if (string.Equals(user.SecurityQuestion1.Trim(), user.SecurityQuestion2.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Security Question 1 and Security Question 2 must be different.";
                return false;
            }

            if (!SecurityAnswerHasher.IsHashed(user.SecurityAnswer1) && user.SecurityAnswer1.Trim().Length < 2)
            {
                errorMessage = "Security Answer 1 must be at least 2 characters.";
                return false;
            }

            if (!SecurityAnswerHasher.IsHashed(user.SecurityAnswer2) && user.SecurityAnswer2.Trim().Length < 2)
            {
                errorMessage = "Security Answer 2 must be at least 2 characters.";
                return false;
            }

            return true;
        }

        public static bool AddUser(User user, out string errorMessage)
        {
            errorMessage = string.Empty;
            EnsureTableCreated();

            if (!ValidateUser(user, out errorMessage, requirePasswordHash: true))
                return false;

            if (IsUserIDExists(user.UserID))
            {
                errorMessage = "User ID already exists.";
                return false;
            }

            if (IsUsernameExists(user.Username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (IsEmailExists(user.Email))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (IsPhoneNumberExists(user.PhoneNumber))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                return InsertUser(user, conn, null) > 0;
            }
            catch (PostgresException pex)
            {
                errorMessage = MapPostgresError(pex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        internal static int InsertUser(User user, NpgsqlConnection conn, NpgsqlTransaction? tx)
        {
            EnsureCredentialHashes(user, hashPasswordIfPlaintext: true);

            const string query = @"
                INSERT INTO ""Users""
                (""UserID"", ""FullName"", ""DateOfBirth"", ""Gender"", ""Photo"",
                 ""PhoneNumber"", ""Email"", ""Address"",
                 ""Username"", ""PasswordHash"", ""RoleID"", ""RoleName"", ""SubRoleID"",
                 ""IsActive"", ""BranchID"",
                 ""SecurityQuestion1"", ""SecurityAnswer1"", ""SecurityQuestion2"", ""SecurityAnswer2"",
                 ""LastLogin"", ""LastLogout"", ""CreatedAt"", ""UpdatedAt"")
                VALUES
                (@UserID, @FullName, @DateOfBirth, @Gender, @Photo,
                 @PhoneNumber, @Email, @Address,
                 @Username, @PasswordHash, @RoleID, @RoleName, @SubRoleID,
                 @IsActive, @BranchID,
                 @SecurityQuestion1, @SecurityAnswer1, @SecurityQuestion2, @SecurityAnswer2,
                 @LastLogin, @LastLogout, @CreatedAt, @UpdatedAt);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            DateTime now = DateTime.Now;
            DateTime createdAt = user.CreatedAt == default ? now : user.CreatedAt;
            DateTime updatedAt = user.UpdatedAt == default ? createdAt : user.UpdatedAt;

            cmd.Parameters.AddWithValue("@UserID", user.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@FullName", user.FullName.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth.Date);
            cmd.Parameters.AddWithValue("@Gender", user.Gender.Trim());
            cmd.Parameters.AddWithValue("@Photo", user.Photo != null && user.Photo.Length > 0 ? user.Photo : DBNull.Value);
            cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber.Trim());
            cmd.Parameters.AddWithValue("@Email", user.Email.Trim());
            cmd.Parameters.AddWithValue("@Address", user.Address.Trim());
            cmd.Parameters.AddWithValue("@Username", user.Username.Trim());
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@RoleID", user.RoleID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@RoleName", string.IsNullOrWhiteSpace(user.RoleName) ? "User" : user.RoleName.Trim());
            cmd.Parameters.AddWithValue("@SubRoleID", DbNullIfWhiteSpace(user.SubRole?.ToUpperInvariant()));
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@BranchID", user.BranchID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@SecurityQuestion1", user.SecurityQuestion1.Trim());
            cmd.Parameters.AddWithValue("@SecurityAnswer1", user.SecurityAnswer1);
            cmd.Parameters.AddWithValue("@SecurityQuestion2", user.SecurityQuestion2.Trim());
            cmd.Parameters.AddWithValue("@SecurityAnswer2", user.SecurityAnswer2);
            cmd.Parameters.AddWithValue("@LastLogin", user.LastLogin.HasValue ? user.LastLogin.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@LastLogout", user.LastLogout.HasValue ? user.LastLogout.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
            cmd.Parameters.AddWithValue("@UpdatedAt", updatedAt);

            user.UserID = user.UserID.Trim().ToUpperInvariant();
            user.CreatedAt = createdAt;
            user.UpdatedAt = updatedAt;

            return cmd.ExecuteNonQuery();
        }

        private static void EnsureCredentialHashes(User user, bool hashPasswordIfPlaintext)
        {
            if (hashPasswordIfPlaintext &&
                !string.IsNullOrEmpty(user.PasswordHash) &&
                !PasswordHasher.IsHashed(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.HashPassword(user.PasswordHash);
            }

            if (!string.IsNullOrWhiteSpace(user.SecurityAnswer1) &&
                !SecurityAnswerHasher.IsHashed(user.SecurityAnswer1))
            {
                user.SecurityAnswer1 = SecurityAnswerHasher.HashAnswer(user.SecurityAnswer1);
            }

            if (!string.IsNullOrWhiteSpace(user.SecurityAnswer2) &&
                !SecurityAnswerHasher.IsHashed(user.SecurityAnswer2))
            {
                user.SecurityAnswer2 = SecurityAnswerHasher.HashAnswer(user.SecurityAnswer2);
            }
        }

        public static bool UpdateUser(User user, out string errorMessage, bool updatePassword = false)
        {
            errorMessage = string.Empty;
            EnsureTableCreated();

            if (!ValidateUser(user, out errorMessage, requirePasswordHash: updatePassword))
                return false;

            string normalizedId = user.UserID.Trim().ToUpperInvariant();

            if (IsUsernameExists(user.Username, excludeUserID: normalizedId))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            if (IsEmailExists(user.Email, excludeUserID: normalizedId))
            {
                errorMessage = "Email address already exists.";
                return false;
            }

            if (IsPhoneNumberExists(user.PhoneNumber, excludeUserID: normalizedId))
            {
                errorMessage = "Phone number already exists.";
                return false;
            }

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                return UpdateUser(user, conn, null, updatePassword) > 0;
            }
            catch (PostgresException pex)
            {
                errorMessage = MapPostgresError(pex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        internal static int UpdateUser(User user, NpgsqlConnection conn, NpgsqlTransaction? tx, bool updatePassword)
        {
            EnsureCredentialHashes(user, hashPasswordIfPlaintext: updatePassword);

            string passwordClause = updatePassword ? @"""PasswordHash"" = @PasswordHash," : string.Empty;
            string query = $@"
                UPDATE ""Users""
                SET ""FullName""          = @FullName,
                    ""DateOfBirth""       = @DateOfBirth,
                    ""Gender""            = @Gender,
                    ""Photo""             = @Photo,
                    ""PhoneNumber""       = @PhoneNumber,
                    ""Email""             = @Email,
                    ""Address""           = @Address,
                    ""Username""          = @Username,
                    {passwordClause}
                    ""RoleID""            = @RoleID,
                    ""RoleName""          = @RoleName,
                    ""SubRoleID""         = @SubRoleID,
                    ""IsActive""          = @IsActive,
                    ""BranchID""          = @BranchID,
                    ""SecurityQuestion1"" = @SecurityQuestion1,
                    ""SecurityAnswer1""   = @SecurityAnswer1,
                    ""SecurityQuestion2"" = @SecurityQuestion2,
                    ""SecurityAnswer2""   = @SecurityAnswer2,
                    ""UpdatedAt""         = @UpdatedAt
                WHERE LOWER(""UserID"") = LOWER(@UserID);";

            using var cmd = new NpgsqlCommand(query, conn, tx);
            DateTime updatedAt = DateTime.Now;

            cmd.Parameters.AddWithValue("@UserID", user.UserID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@FullName", user.FullName.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth.Date);
            cmd.Parameters.AddWithValue("@Gender", user.Gender.Trim());
            cmd.Parameters.AddWithValue("@Photo", user.Photo != null && user.Photo.Length > 0 ? user.Photo : DBNull.Value);
            cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber.Trim());
            cmd.Parameters.AddWithValue("@Email", user.Email.Trim());
            cmd.Parameters.AddWithValue("@Address", user.Address.Trim());
            cmd.Parameters.AddWithValue("@Username", user.Username.Trim());
            if (updatePassword)
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@RoleID", user.RoleID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@RoleName", string.IsNullOrWhiteSpace(user.RoleName) ? "User" : user.RoleName.Trim());
            cmd.Parameters.AddWithValue("@SubRoleID", DbNullIfWhiteSpace(user.SubRole?.ToUpperInvariant()));
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@BranchID", user.BranchID.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@SecurityQuestion1", user.SecurityQuestion1.Trim());
            cmd.Parameters.AddWithValue("@SecurityAnswer1", user.SecurityAnswer1);
            cmd.Parameters.AddWithValue("@SecurityQuestion2", user.SecurityQuestion2.Trim());
            cmd.Parameters.AddWithValue("@SecurityAnswer2", user.SecurityAnswer2);
            cmd.Parameters.AddWithValue("@UpdatedAt", updatedAt);

            user.UpdatedAt = updatedAt;
            return cmd.ExecuteNonQuery();
        }

        public static bool DeleteUser(string userID, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(userID))
            {
                errorMessage = "User ID is required.";
                return false;
            }

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();
                const string query = @"DELETE FROM ""Users"" WHERE LOWER(""UserID"") = LOWER(@UserID);";
                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID.Trim());
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                errorMessage = "Cannot delete this user because related records depend on it.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private const string SelectAllUserColumns = @"
            u.""UserID"", u.""FullName"", u.""DateOfBirth"", u.""Gender"", u.""Photo"",
            u.""PhoneNumber"", u.""Email"", u.""Address"",
            u.""Username"", u.""PasswordHash"", u.""RoleID"", u.""RoleName"", u.""SubRoleID"",
            u.""IsActive"", u.""BranchID"",
            u.""SecurityQuestion1"", u.""SecurityAnswer1"", u.""SecurityQuestion2"", u.""SecurityAnswer2"",
            u.""LastLogin"", u.""LastLogout"", u.""CreatedAt"", u.""UpdatedAt""";

        private static User ReadUser(NpgsqlDataReader reader)
        {
            return new User(
                userID: reader.GetString(0),
                fullName: reader.GetString(1),
                dateOfBirth: reader.GetDateTime(2),
                gender: reader.GetString(3),
                photo: reader.IsDBNull(4) ? Array.Empty<byte>() : (byte[])reader[4],
                phoneNumber: reader.GetString(5),
                email: reader.GetString(6),
                address: reader.GetString(7),
                username: reader.GetString(8),
                passwordHash: reader.GetString(9),
                roleID: reader.GetString(10),
                roleName: reader.GetString(11),
                subRole: reader.IsDBNull(12) ? string.Empty : reader.GetString(12),
                isActive: reader.GetBoolean(13),
                branchID: reader.GetString(14),
                securityQuestion1: reader.GetString(15),
                securityAnswer1: reader.GetString(16),
                securityQuestion2: reader.GetString(17),
                securityAnswer2: reader.GetString(18),
                lastLogin: reader.IsDBNull(19) ? null : reader.GetDateTime(19),
                lastLogout: reader.IsDBNull(20) ? null : reader.GetDateTime(20),
                createdAt: reader.IsDBNull(21) ? DateTime.Now : reader.GetDateTime(21),
                updatedAt: reader.IsDBNull(22) ? DateTime.Now : reader.GetDateTime(22)
            );
        }

        public static List<User> GetAllUsers(bool activeOnly = false)
        {
            EnsureTableCreated();
            var list = new List<User>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string whereClause = activeOnly ? @"WHERE u.""IsActive"" = TRUE" : string.Empty;
                string query = $@"
                    SELECT {SelectAllUserColumns}
                    FROM ""Users"" u
                    {whereClause}
                    ORDER BY u.""CreatedAt"" DESC, u.""UserID"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(ReadUser(reader));
            }
            catch
            {
            }

            return list;
        }

        public static User? GetUserById(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                return null;

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllUserColumns}
                    FROM ""Users"" u
                    WHERE LOWER(u.""UserID"") = LOWER(@UserID)
                    LIMIT 1;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID.Trim());
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return ReadUser(reader);
            }
            catch
            {
            }

            return null;
        }

        public static List<User> SearchUsers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllUsers();

            EnsureTableCreated();
            var list = new List<User>();

            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllUserColumns}
                    FROM ""Users"" u
                    WHERE u.""UserID"" ILIKE @kw
                       OR u.""FullName"" ILIKE @kw
                       OR u.""Username"" ILIKE @kw
                       OR u.""Email"" ILIKE @kw
                       OR u.""PhoneNumber"" ILIKE @kw
                       OR u.""RoleName"" ILIKE @kw
                    ORDER BY u.""CreatedAt"" DESC, u.""UserID"" ASC;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(ReadUser(reader));
            }
            catch
            {
            }

            return list;
        }

        private static bool IsColumnValueExists(string columnName, string? value, string? excludeUserID = null)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = string.IsNullOrWhiteSpace(excludeUserID)
                    ? $@"SELECT COUNT(*) FROM ""Users"" WHERE LOWER(""{columnName}"") = LOWER(@val);"
                    : $@"SELECT COUNT(*) FROM ""Users"" WHERE LOWER(""{columnName}"") = LOWER(@val) AND LOWER(""UserID"") <> LOWER(@excludeID);";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@val", value.Trim());
                if (!string.IsNullOrWhiteSpace(excludeUserID))
                    cmd.Parameters.AddWithValue("@excludeID", excludeUserID.Trim());

                long count = Convert.ToInt64(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsUserIDExists(string userID) =>
            IsColumnValueExists("UserID", userID);

        public static bool IsUsernameExists(string username, string? excludeUserID = null) =>
            IsColumnValueExists("Username", username, excludeUserID);

        public static bool IsEmailExists(string email, string? excludeUserID = null) =>
            IsColumnValueExists("Email", email, excludeUserID);

        public static bool IsPhoneNumberExists(string phoneNumber, string? excludeUserID = null) =>
            IsColumnValueExists("PhoneNumber", phoneNumber, excludeUserID);

        public static bool AuthenticateUser(string usernameOrEmail, string password, out User? user, out string errorMessage)
        {
            user = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Username/Email and password are required.";
                return false;
            }

            EnsureTableCreated();
            try
            {
                using var conn = Connection.GetConnection();
                conn.Open();

                string query = $@"
                    SELECT {SelectAllUserColumns}
                    FROM ""Users"" u
                    WHERE LOWER(u.""Username"") = LOWER(@login)
                       OR LOWER(u.""Email"") = LOWER(@login)
                    LIMIT 1;";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", usernameOrEmail.Trim());
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    errorMessage = "Invalid username/email or password.";
                    return false;
                }

                User candidate = ReadUser(reader);
                if (!candidate.IsActive)
                {
                    errorMessage = "This account is inactive.";
                    return false;
                }

                if (!PasswordHasher.VerifyPassword(password, candidate.PasswordHash))
                {
                    errorMessage = "Invalid username/email or password.";
                    return false;
                }

                user = candidate;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool VerifySecurityAnswers(User? user, string answer1, string answer2)
        {
            if (user == null)
                return false;

            return SecurityAnswerHasher.VerifyAnswer(answer1, user.SecurityAnswer1) &&
                   SecurityAnswerHasher.VerifyAnswer(answer2, user.SecurityAnswer2);
        }

        internal static string MapPostgresError(PostgresException pex)
        {
            if (pex.SqlState == "23505")
            {
                string? c = pex.ConstraintName;
                if (c != null)
                {
                    if (c.Contains("Username", StringComparison.OrdinalIgnoreCase))
                        return "Username already exists.";
                    if (c.Contains("Email", StringComparison.OrdinalIgnoreCase))
                        return "Email address already exists.";
                    if (c.Contains("PhoneNumber", StringComparison.OrdinalIgnoreCase))
                        return "Phone number already exists.";
                    if (c.Contains("UserID", StringComparison.OrdinalIgnoreCase) || c.Contains("Users_pkey", StringComparison.OrdinalIgnoreCase))
                        return "User ID already exists.";
                }
                return "A user with a duplicate unique field already exists.";
            }

            if (pex.SqlState == "23503")
            {
                string? c = pex.ConstraintName;
                if (c != null)
                {
                    if (c.Contains("RoleID", StringComparison.OrdinalIgnoreCase))
                        return "Selected Role does not exist.";
                    if (c.Contains("SubRoleID", StringComparison.OrdinalIgnoreCase))
                        return "Selected Sub-Role does not exist.";
                    if (c.Contains("BranchID", StringComparison.OrdinalIgnoreCase))
                        return "Selected Branch does not exist.";
                }
                return "Selected Role, Sub-Role, or Branch reference does not exist.";
            }

            return pex.MessageText;
        }
    }
}
