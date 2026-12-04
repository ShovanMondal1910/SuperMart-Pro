using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a POS cashier backed by PostgreSQL "UserRoles" and "SubRoles",
    /// including HR details, supervisor link, POS counter/terminal assignment,
    /// transaction/drawer limits, security controls, and POS capabilities.
    /// </summary>
    public class Cashier : User
    {
        // Cashier Identity & HR Classification
        private string _cashierID = string.Empty;
        private string _designation = string.Empty;
        private string _department = string.Empty;
        private string _nationalID = string.Empty;
        private string _employmentType = "Full-Time";
        private decimal _monthlySalary;
        private decimal _hourlyRate;
        private string _emergencyContactName = string.Empty;
        private string _emergencyContactPhone = string.Empty;
        private DateTime? _joiningDate;
        private DateTime? _terminationDate;

        // Role, Sub-Role & Supervision
        private Role? _assignedRole;
        private SubRole? _assignedSubRole;
        private string _reportsToManagerID = string.Empty;
        private string _assignedTerminalCode = string.Empty;

        // POS Register & Transaction Limits
        private decimal _openingFloatAmount;
        private decimal _maxDiscountPercent;
        private decimal _maxRefundAmount;
        private decimal _maxCashTransactionAmount;

        // Security, Quick POS PIN & Shift Controls
        private bool _twoFactorEnabled;
        private string _twoFactorMethod = "None";
        private string _pinHash = string.Empty;
        private bool _mustChangePassword;
        private DateTime? _passwordChangedAt;
        private DateTime? _passwordExpiresAt;
        private int _failedLoginAttempts;
        private bool _isLockedOut;
        private DateTime? _lockoutEndAt;
        private string _lastLoginIP = string.Empty;
        private TimeSpan? _shiftStartTime;
        private TimeSpan? _shiftEndTime;

        // Cashier POS Capabilities
        private bool _canProcessSales = true;
        private bool _canProcessReturns;
        private bool _canApplyDiscounts;
        private bool _canVoidTransactions;
        private bool _canOpenCashDrawer = true;
        private bool _canCloseRegister;
        private bool _canManageStock;
        private bool _canManageCustomers;

        // Notes & Audit Info
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private string _updatedBy = string.Empty;

        public Cashier()
        {
            RoleName = "Cashier";
        }

        public Cashier(
            string cashierID,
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
            string subRoleID = "",
            string roleName = "Cashier",
            DateTime? lastLogin = null,
            DateTime? lastLogout = null,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default,
            SubRole? assignedSubRole = null,
            Role? assignedRole = null,
            string designation = "",
            string department = "",
            string nationalID = "",
            string employmentType = "Full-Time",
            decimal monthlySalary = 0m,
            decimal hourlyRate = 0m,
            string emergencyContactName = "",
            string emergencyContactPhone = "",
            DateTime? joiningDate = null,
            DateTime? terminationDate = null,
            string reportsToManagerID = "",
            string assignedTerminalCode = "",
            decimal openingFloatAmount = 0m,
            decimal maxDiscountPercent = 0m,
            decimal maxRefundAmount = 0m,
            decimal maxCashTransactionAmount = 0m,
            bool twoFactorEnabled = false,
            string twoFactorMethod = "None",
            string pinHash = "",
            bool mustChangePassword = false,
            DateTime? passwordChangedAt = null,
            DateTime? passwordExpiresAt = null,
            int failedLoginAttempts = 0,
            bool isLockedOut = false,
            DateTime? lockoutEndAt = null,
            string lastLoginIP = "",
            TimeSpan? shiftStartTime = null,
            TimeSpan? shiftEndTime = null,
            bool canProcessSales = true,
            bool canProcessReturns = false,
            bool canApplyDiscounts = false,
            bool canVoidTransactions = false,
            bool canOpenCashDrawer = true,
            bool canCloseRegister = false,
            bool canManageStock = false,
            bool canManageCustomers = false,
            string notes = "")
            : base(
                userID,
                fullName,
                dateOfBirth,
                gender,
                photo,
                phoneNumber,
                email,
                address,
                username,
                passwordHash,
                roleID,
                isActive,
                branchID,
                securityQuestion1,
                securityAnswer1,
                securityQuestion2,
                securityAnswer2,
                lastLogin,
                lastLogout,
                subRoleID ?? string.Empty,
                string.IsNullOrWhiteSpace(roleName) ? "Cashier" : roleName,
                createdAt,
                updatedAt)
        {
            _cashierID = cashierID ?? string.Empty;
            _designation = designation ?? string.Empty;
            _department = department ?? string.Empty;
            _nationalID = nationalID ?? string.Empty;
            _employmentType = string.IsNullOrWhiteSpace(employmentType) ? "Full-Time" : employmentType.Trim();
            MonthlySalary = monthlySalary;
            HourlyRate = hourlyRate;
            _emergencyContactName = emergencyContactName ?? string.Empty;
            _emergencyContactPhone = emergencyContactPhone ?? string.Empty;
            _joiningDate = joiningDate;
            _terminationDate = terminationDate;

            _reportsToManagerID = reportsToManagerID ?? string.Empty;
            _assignedTerminalCode = assignedTerminalCode ?? string.Empty;

            OpeningFloatAmount = openingFloatAmount;
            MaxDiscountPercent = maxDiscountPercent;
            MaxRefundAmount = maxRefundAmount;
            MaxCashTransactionAmount = maxCashTransactionAmount;

            _twoFactorEnabled = twoFactorEnabled;
            _twoFactorMethod = string.IsNullOrWhiteSpace(twoFactorMethod) ? "None" : twoFactorMethod.Trim();
            _pinHash = pinHash ?? string.Empty;
            _mustChangePassword = mustChangePassword;
            _passwordChangedAt = passwordChangedAt;
            _passwordExpiresAt = passwordExpiresAt;
            FailedLoginAttempts = failedLoginAttempts;
            _isLockedOut = isLockedOut;
            _lockoutEndAt = lockoutEndAt;
            _lastLoginIP = lastLoginIP ?? string.Empty;
            _shiftStartTime = shiftStartTime;
            _shiftEndTime = shiftEndTime;

            _canProcessSales = canProcessSales;
            _canProcessReturns = canProcessReturns;
            _canApplyDiscounts = canApplyDiscounts;
            _canVoidTransactions = canVoidTransactions;
            _canOpenCashDrawer = canOpenCashDrawer;
            _canCloseRegister = canCloseRegister;
            _canManageStock = canManageStock;
            _canManageCustomers = canManageCustomers;

            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _updatedBy = updatedBy ?? string.Empty;

            if (assignedRole != null)
                ApplyRole(assignedRole);
            if (assignedSubRole != null)
                ApplySubRole(assignedSubRole);
        }

        // Identity & HR Properties
        public string CashierID
        {
            get => _cashierID;
            set => _cashierID = value ?? string.Empty;
        }

        public string Designation
        {
            get => _designation;
            set => _designation = value ?? string.Empty;
        }

        public string Department
        {
            get => _department;
            set => _department = value ?? string.Empty;
        }

        public string NationalID
        {
            get => _nationalID;
            set => _nationalID = value ?? string.Empty;
        }

        public string EmploymentType
        {
            get => _employmentType;
            set => _employmentType = string.IsNullOrWhiteSpace(value) ? "Full-Time" : value.Trim();
        }

        public decimal MonthlySalary
        {
            get => _monthlySalary;
            set => _monthlySalary = Math.Max(0m, value);
        }

        public decimal HourlyRate
        {
            get => _hourlyRate;
            set => _hourlyRate = Math.Max(0m, value);
        }

        public string EmergencyContactName
        {
            get => _emergencyContactName;
            set => _emergencyContactName = value ?? string.Empty;
        }

        public string EmergencyContactPhone
        {
            get => _emergencyContactPhone;
            set => _emergencyContactPhone = value ?? string.Empty;
        }

        public DateTime? JoiningDate
        {
            get => _joiningDate;
            set => _joiningDate = value;
        }

        public DateTime? TerminationDate
        {
            get => _terminationDate;
            set => _terminationDate = value;
        }

        // Role, Sub-Role & Supervision Properties
        public string SubRoleID
        {
            get => SubRole;
            set => SubRole = value ?? string.Empty;
        }

        /// <summary>Optional <see cref="Manager.ManagerID"/> of the supervising store manager.</summary>
        public string ReportsToManagerID
        {
            get => _reportsToManagerID;
            set => _reportsToManagerID = value ?? string.Empty;
        }

        /// <summary>Assigned POS terminal or counter code (e.g., POS-01).</summary>
        public string AssignedTerminalCode
        {
            get => _assignedTerminalCode;
            set => _assignedTerminalCode = value ?? string.Empty;
        }

        public Role? AssignedRole
        {
            get => _assignedRole;
            set
            {
                _assignedRole = value;
                if (value != null)
                    ApplyRole(value);
            }
        }

        public SubRole? AssignedSubRole
        {
            get => _assignedSubRole;
            set
            {
                _assignedSubRole = value;
                if (value != null)
                    ApplySubRole(value);
            }
        }

        // POS Register & Transaction Limit Properties
        public decimal OpeningFloatAmount
        {
            get => _openingFloatAmount;
            set => _openingFloatAmount = Math.Max(0m, value);
        }

        public decimal MaxDiscountPercent
        {
            get => _maxDiscountPercent;
            set => _maxDiscountPercent = Math.Clamp(value, 0m, 100m);
        }

        public decimal MaxRefundAmount
        {
            get => _maxRefundAmount;
            set => _maxRefundAmount = Math.Max(0m, value);
        }

        public decimal MaxCashTransactionAmount
        {
            get => _maxCashTransactionAmount;
            set => _maxCashTransactionAmount = Math.Max(0m, value);
        }

        // Security, Quick POS PIN & Shift Properties
        public bool TwoFactorEnabled
        {
            get => _twoFactorEnabled;
            set => _twoFactorEnabled = value;
        }

        public string TwoFactorMethod
        {
            get => _twoFactorMethod;
            set => _twoFactorMethod = string.IsNullOrWhiteSpace(value) ? "None" : value.Trim();
        }

        /// <summary>Hashed quick POS terminal lock/unlock PIN.</summary>
        public string PinHash
        {
            get => _pinHash;
            set => _pinHash = value ?? string.Empty;
        }

        public bool MustChangePassword
        {
            get => _mustChangePassword;
            set => _mustChangePassword = value;
        }

        public DateTime? PasswordChangedAt
        {
            get => _passwordChangedAt;
            set => _passwordChangedAt = value;
        }

        public DateTime? PasswordExpiresAt
        {
            get => _passwordExpiresAt;
            set => _passwordExpiresAt = value;
        }

        public int FailedLoginAttempts
        {
            get => _failedLoginAttempts;
            set => _failedLoginAttempts = Math.Max(0, value);
        }

        public bool IsLockedOut
        {
            get => _isLockedOut;
            set => _isLockedOut = value;
        }

        public DateTime? LockoutEndAt
        {
            get => _lockoutEndAt;
            set => _lockoutEndAt = value;
        }

        public string LastLoginIP
        {
            get => _lastLoginIP;
            set => _lastLoginIP = value ?? string.Empty;
        }

        public TimeSpan? ShiftStartTime
        {
            get => _shiftStartTime;
            set => _shiftStartTime = value;
        }

        public TimeSpan? ShiftEndTime
        {
            get => _shiftEndTime;
            set => _shiftEndTime = value;
        }

        // Cashier POS Capabilities
        public bool CanProcessSales
        {
            get => _canProcessSales;
            set => _canProcessSales = value;
        }

        public bool CanProcessReturns
        {
            get => _canProcessReturns;
            set => _canProcessReturns = value;
        }

        public bool CanApplyDiscounts
        {
            get => _canApplyDiscounts;
            set => _canApplyDiscounts = value;
        }

        public bool CanVoidTransactions
        {
            get => _canVoidTransactions;
            set => _canVoidTransactions = value;
        }

        public bool CanOpenCashDrawer
        {
            get => _canOpenCashDrawer;
            set => _canOpenCashDrawer = value;
        }

        public bool CanCloseRegister
        {
            get => _canCloseRegister;
            set => _canCloseRegister = value;
        }

        public bool CanManageStock
        {
            get => _canManageStock;
            set => _canManageStock = value;
        }

        public bool CanManageCustomers
        {
            get => _canManageCustomers;
            set => _canManageCustomers = value;
        }

        // Notes & Audit Properties
        public string Notes
        {
            get => _notes;
            set => _notes = value ?? string.Empty;
        }

        public string CreatedBy
        {
            get => _createdBy;
            set => _createdBy = value ?? string.Empty;
        }

        public string UpdatedBy
        {
            get => _updatedBy;
            set => _updatedBy = value ?? string.Empty;
        }

        public void ApplyRole(Role role)
        {
            if (role == null)
                throw new ArgumentNullException(nameof(role));

            _assignedRole = role;
            if (!string.IsNullOrWhiteSpace(role.RoleID))
                RoleID = role.RoleID;
            if (!string.IsNullOrWhiteSpace(role.RoleName))
                RoleName = role.RoleName;
        }

        public void ApplySubRole(SubRole subRole)
        {
            if (subRole == null)
                throw new ArgumentNullException(nameof(subRole));

            _assignedSubRole = subRole;
            SubRoleID = subRole.SubRoleID;

            if (!string.IsNullOrWhiteSpace(subRole.RoleID))
                RoleID = subRole.RoleID;
            if (!string.IsNullOrWhiteSpace(subRole.RoleName))
                RoleName = subRole.RoleName;
        }

        public bool HasPermission(string permissionName)
        {
            if (!IsActive || IsCurrentlyLockedOut() || string.IsNullOrWhiteSpace(permissionName))
                return false;

            SubRole? subRole = _assignedSubRole != null && _assignedSubRole.IsActive ? _assignedSubRole : null;

            return permissionName.Trim() switch
            {
                nameof(Models.SubRole.CanManageCustomers) => _canManageCustomers || (subRole?.CanManageCustomers ?? false),
                nameof(Models.SubRole.CanManageStock) => _canManageStock || (subRole?.CanManageStock ?? false),
                nameof(Models.SubRole.CanProcessSales) => _canProcessSales || (subRole?.CanProcessSales ?? false),
                nameof(Models.SubRole.CanProcessReturns) => _canProcessReturns || (subRole?.CanProcessReturns ?? false),
                nameof(Models.SubRole.CanApplyDiscounts) => _canApplyDiscounts || (subRole?.CanApplyDiscounts ?? false),
                nameof(Models.SubRole.CanVoidTransactions) => _canVoidTransactions || (subRole?.CanVoidTransactions ?? false),
                nameof(Models.SubRole.CanCloseRegister) => _canCloseRegister || (subRole?.CanCloseRegister ?? false),
                nameof(CanOpenCashDrawer) => _canOpenCashDrawer,
                _ => false
            };
        }

        public bool IsWithinTransactionLimit(decimal amount, decimal configuredLimit)
        {
            if (!IsActive || IsCurrentlyLockedOut() || amount < 0m)
                return false;

            return configuredLimit == 0m || amount <= configuredLimit;
        }

        public bool IsCurrentlyLockedOut(DateTime? asOf = null)
        {
            if (!_isLockedOut)
                return false;

            if (!_lockoutEndAt.HasValue)
                return true;

            return (asOf ?? DateTime.Now) < _lockoutEndAt.Value;
        }

        public bool IsPasswordExpired(DateTime? asOf = null)
        {
            return _passwordExpiresAt.HasValue && (asOf ?? DateTime.Now) >= _passwordExpiresAt.Value;
        }
    }
}
