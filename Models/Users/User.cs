using System;

namespace SuperMart_Pro.Models
{
    public class User
    {
        private string _userID = string.Empty;

        // Personal Info
        private string _fullName = string.Empty;
        private DateTime _dateOfBirth;
        private string _gender = string.Empty;
        private byte[] _photo = Array.Empty<byte>();

        // Contact Info
        private string _phoneNumber = string.Empty;
        private string _email = string.Empty;
        private string _address = string.Empty;

        // Account & Database-Driven Role Info
        private string _username = string.Empty;
        private string _passwordHash = string.Empty;
        private string _roleID = string.Empty;
        private string _roleName = string.Empty;
        private string _subRole = string.Empty;
        private bool _isActive = true;
        private string _branchID = string.Empty;

        // Security Info
        private string _securityQuestion1 = string.Empty;
        private string _securityAnswer1 = string.Empty;
        private string _securityQuestion2 = string.Empty;
        private string _securityAnswer2 = string.Empty;

        // Session & Audit Info
        private DateTime? _lastLogin;
        private DateTime? _lastLogout;
        private DateTime _createdAt;
        private DateTime _updatedAt;

        public User() { }

        public User(
            string userID,
            string fullName,
            DateTime dateOfBirth,
            string gender,
            byte[] photo,
            string phoneNumber,
            string email,
            string address,
            string username,
            string passwordHash,
            string roleID,
            bool isActive,
            string branchID,
            string securityQuestion1,
            string securityAnswer1,
            string securityQuestion2,
            string securityAnswer2,
            DateTime? lastLogin = null,
            DateTime? lastLogout = null,
            string subRole = "",
            string roleName = "",
            DateTime createdAt = default,
            DateTime updatedAt = default)
        {
            _userID = userID;
            _fullName = fullName;
            _dateOfBirth = dateOfBirth;
            _gender = gender;
            _photo = photo ?? Array.Empty<byte>();
            _phoneNumber = phoneNumber;
            _email = email;
            _address = address;
            _username = username;
            _passwordHash = passwordHash;
            _roleID = roleID ?? string.Empty;
            _roleName = roleName;
            _subRole = subRole;
            _isActive = isActive;
            _branchID = branchID;
            _securityQuestion1 = securityQuestion1;
            _securityAnswer1 = securityAnswer1;
            _securityQuestion2 = securityQuestion2;
            _securityAnswer2 = securityAnswer2;
            _lastLogin = lastLogin;
            _lastLogout = lastLogout;
            _createdAt = createdAt;
            _updatedAt = updatedAt;
        }

        public string UserID
        {
            get => _userID;
            set => _userID = value;
        }

        public string FullName
        {
            get => _fullName;
            set => _fullName = value;
        }

        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set => _dateOfBirth = value;
        }

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - _dateOfBirth.Year;
                if (_dateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public string Gender
        {
            get => _gender;
            set => _gender = value;
        }

        public byte[] Photo
        {
            get => _photo;
            set => _photo = value;
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }

        public string Email
        {
            get => _email;
            set => _email = value;
        }

        public string Address
        {
            get => _address;
            set => _address = value;
        }

        public string Username
        {
            get => _username;
            set => _username = value;
        }

        public string PasswordHash
        {
            get => _passwordHash;
            set => _passwordHash = value;
        }

        /// <summary>Foreign key referencing "UserRoles"."RoleID" in PostgreSQL.</summary>
        public string RoleID
        {
            get => _roleID;
            set => _roleID = value ?? string.Empty;
        }

        /// <summary>Display/lookup role name from "UserRoles"."RoleName".</summary>
        public string RoleName
        {
            get => _roleName;
            set => _roleName = value;
        }

        /// <summary>Foreign key referencing "SubRoles"."SubRoleID" in PostgreSQL.</summary>
        public string SubRole
        {
            get => _subRole;
            set => _subRole = value;
        }

        public bool IsActive
        {
            get => _isActive;
            set => _isActive = value;
        }

        public string BranchID
        {
            get => _branchID;
            set => _branchID = value;
        }

        public string SecurityQuestion1
        {
            get => _securityQuestion1;
            set => _securityQuestion1 = value;
        }

        public string SecurityAnswer1
        {
            get => _securityAnswer1;
            set => _securityAnswer1 = value;
        }

        public string SecurityQuestion2
        {
            get => _securityQuestion2;
            set => _securityQuestion2 = value;
        }

        public string SecurityAnswer2
        {
            get => _securityAnswer2;
            set => _securityAnswer2 = value;
        }

        public DateTime? LastLogin
        {
            get => _lastLogin;
            set => _lastLogin = value;
        }

        public DateTime? LastLogout
        {
            get => _lastLogout;
            set => _lastLogout = value;
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = value;
        }

        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set => _updatedAt = value;
        }
    }
}
