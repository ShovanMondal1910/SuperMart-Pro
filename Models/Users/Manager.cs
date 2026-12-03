using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a branch/department manager backed by PostgreSQL "UserRoles" and "SubRoles",
    /// including HR details, branch supervision scope, approval limits, security controls, and operational flags.
    /// Granular role permissions are resolved from <see cref="AssignedSubRole"/> alongside manager operational capabilities.
    /// </summary>
    public class Manager : User
    {
        // Manager Identity & HR Classification
        private string _managerID = string.Empty;
        private string _designation = string.Empty;
        private string _department = string.Empty;
        private string _nationalID = string.Empty;
        private string _employmentType = "Full-Time";
        private decimal _monthlySalary;
        private string _emergencyContactName = string.Empty;
        private string _emergencyContactPhone = string.Empty;
        private DateTime? _joiningDate;
        private DateTime? _terminationDate;

        // Role, Sub-Role & Branch Supervision Scope
        private Role? _assignedRole;
        private SubRole? _assignedSubRole;
        private string _reportsToAdminID = string.Empty;
        private List<string> _supervisedBranchIDs = new List<string>();

        // Operational & POS Approval Limits
        private decimal _maxDiscountPercent;
        private decimal _maxRefundApprovalAmount;
        private decimal _maxPurchaseApprovalAmount;
        private decimal _maxExpenseApprovalAmount;
        private decimal _maxCashDrawerVariance;

        // Security, Override & Shift Access Controls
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

        // Manager Operational Capabilities
        private bool _canManageStaff;
        private bool _canManageInventory;
        private bool _canApprovePurchases;
        private bool _canViewBranchReports;
        private bool _canOverridePrices;
        private bool _canVoidTransactions;
        private bool _canCloseRegister;
        private bool _canApproveExpenses;

        // Notes & Audit Info
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private string _updatedBy = string.Empty;

        public Manager()
        {
            RoleName = "Manager";
        }

        public Manager(
            string managerID,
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
            string roleName = "Manager",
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
            string emergencyContactName = "",
            string emergencyContactPhone = "",
            DateTime? joiningDate = null,
            DateTime? terminationDate = null,
            string reportsToAdminID = "",
            IEnumerable<string>? supervisedBranchIDs = null,
            decimal maxDiscountPercent = 0m,
            decimal maxRefundApprovalAmount = 0m,
            decimal maxPurchaseApprovalAmount = 0m,
            decimal maxExpenseApprovalAmount = 0m,
            decimal maxCashDrawerVariance = 0m,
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
            bool canManageStaff = false,
            bool canManageInventory = false,
            bool canApprovePurchases = false,
            bool canViewBranchReports = false,
            bool canOverridePrices = false,
            bool canVoidTransactions = false,
            bool canCloseRegister = false,
            bool canApproveExpenses = false,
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
                string.IsNullOrWhiteSpace(roleName) ? "Manager" : roleName,
                createdAt,
                updatedAt)
        {
            _managerID = managerID ?? string.Empty;
            _designation = designation ?? string.Empty;
            _department = department ?? string.Empty;
            _nationalID = nationalID ?? string.Empty;
            _employmentType = string.IsNullOrWhiteSpace(employmentType) ? "Full-Time" : employmentType.Trim();
            MonthlySalary = monthlySalary;
            _emergencyContactName = emergencyContactName ?? string.Empty;
            _emergencyContactPhone = emergencyContactPhone ?? string.Empty;
            _joiningDate = joiningDate;
            _terminationDate = terminationDate;

            _reportsToAdminID = reportsToAdminID ?? string.Empty;
            _supervisedBranchIDs = NormalizeBranchIDs(supervisedBranchIDs);

            MaxDiscountPercent = maxDiscountPercent;
            MaxRefundApprovalAmount = maxRefundApprovalAmount;
            MaxPurchaseApprovalAmount = maxPurchaseApprovalAmount;
            MaxExpenseApprovalAmount = maxExpenseApprovalAmount;
            MaxCashDrawerVariance = maxCashDrawerVariance;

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

            _canManageStaff = canManageStaff;
            _canManageInventory = canManageInventory;
            _canApprovePurchases = canApprovePurchases;
            _canViewBranchReports = canViewBranchReports;
            _canOverridePrices = canOverridePrices;
            _canVoidTransactions = canVoidTransactions;
            _canCloseRegister = canCloseRegister;
            _canApproveExpenses = canApproveExpenses;

            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _updatedBy = updatedBy ?? string.Empty;

            if (assignedRole != null)
                ApplyRole(assignedRole);
            if (assignedSubRole != null)
                ApplySubRole(assignedSubRole);
        }

        // Identity & HR Properties
        /// <summary>Primary identifier for the Manager record (also referenced by "Branches"."ManagerID").</summary>
        public string ManagerID
        {
            get => _managerID;
            set => _managerID = value ?? string.Empty;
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

        // Role, Sub-Role & Branch Supervision Properties
        /// <summary>Foreign key referencing "SubRoles"."SubRoleID" (synced with <see cref="User.SubRole"/>).</summary>
        public string SubRoleID
        {
            get => SubRole;
            set => SubRole = value ?? string.Empty;
        }

        /// <summary>Optional <see cref="Admin.AdminID"/> of the supervising administrator.</summary>
        public string ReportsToAdminID
        {
            get => _reportsToAdminID;
            set => _reportsToAdminID = value ?? string.Empty;
        }

        /// <summary>Additional branch IDs supervised by this manager alongside primary <see cref="User.BranchID"/>.</summary>
        public List<string> SupervisedBranchIDs
        {
            get => _supervisedBranchIDs;
            set => _supervisedBranchIDs = NormalizeBranchIDs(value);
        }

        /// <summary>Optional loaded <see cref="Models.Role"/> linked to this manager.</summary>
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

        /// <summary>Loaded <see cref="Models.SubRole"/> backing this manager's granular permissions.</summary>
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

        // Operational & POS Approval Limit Properties
        public decimal MaxDiscountPercent
        {
            get => _maxDiscountPercent;
            set => _maxDiscountPercent = Math.Clamp(value, 0m, 100m);
        }

        public decimal MaxRefundApprovalAmount
        {
            get => _maxRefundApprovalAmount;
            set => _maxRefundApprovalAmount = Math.Max(0m, value);
        }

        public decimal MaxPurchaseApprovalAmount
        {
            get => _maxPurchaseApprovalAmount;
            set => _maxPurchaseApprovalAmount = Math.Max(0m, value);
        }

        public decimal MaxExpenseApprovalAmount
        {
            get => _maxExpenseApprovalAmount;
            set => _maxExpenseApprovalAmount = Math.Max(0m, value);
        }

        public decimal MaxCashDrawerVariance
        {
            get => _maxCashDrawerVariance;
            set => _maxCashDrawerVariance = Math.Max(0m, value);
        }

        // Security, Override & Shift Properties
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

        /// <summary>Hashed POS manager override PIN for register approvals.</summary>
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

        // Manager Operational Capability Properties
        public bool CanManageStaff
        {
            get => _canManageStaff;
            set => _canManageStaff = value;
        }

        public bool CanManageInventory
        {
            get => _canManageInventory;
            set => _canManageInventory = value;
        }

        public bool CanApprovePurchases
        {
            get => _canApprovePurchases;
            set => _canApprovePurchases = value;
        }

        public bool CanViewBranchReports
        {
            get => _canViewBranchReports;
            set => _canViewBranchReports = value;
        }

        public bool CanOverridePrices
        {
            get => _canOverridePrices;
            set => _canOverridePrices = value;
        }

        public bool CanVoidTransactions
        {
            get => _canVoidTransactions;
            set => _canVoidTransactions = value;
        }

        public bool CanCloseRegister
        {
            get => _canCloseRegister;
            set => _canCloseRegister = value;
        }

        public bool CanApproveExpenses
        {
            get => _canApproveExpenses;
            set => _canApproveExpenses = value;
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

        /// <summary>Synchronizes parent RoleID and RoleName from a loaded <see cref="Models.Role"/>.</summary>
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

        /// <summary>Links <see cref="AssignedSubRole"/> and synchronizes SubRoleID, RoleID, and RoleName.</summary>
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

        /// <summary>
        /// Evaluates whether this active, unlocked manager holds the named permission,
        /// combining <see cref="AssignedSubRole"/> permissions with manager operational flags.
        /// </summary>
        public bool HasPermission(string permissionName)
        {
            if (!IsActive || IsCurrentlyLockedOut() || string.IsNullOrWhiteSpace(permissionName))
                return false;

            SubRole? subRole = _assignedSubRole != null && _assignedSubRole.IsActive ? _assignedSubRole : null;

            return permissionName.Trim() switch
            {
                nameof(Models.SubRole.CanManageUsers) => subRole?.CanManageUsers ?? false,
                nameof(Models.SubRole.CanManageRoles) => subRole?.CanManageRoles ?? false,
                nameof(Models.SubRole.CanManageBranches) => subRole?.CanManageBranches ?? false,
                nameof(Models.SubRole.CanManageStaff) => _canManageStaff || (subRole?.CanManageStaff ?? false),
                nameof(Models.SubRole.CanManageProducts) => subRole?.CanManageProducts ?? false,
                nameof(Models.SubRole.CanManageInventory) => _canManageInventory || (subRole?.CanManageInventory ?? false),
                nameof(Models.SubRole.CanManageStock) => subRole?.CanManageStock ?? false,
                nameof(Models.SubRole.CanManageSuppliers) => subRole?.CanManageSuppliers ?? false,
                nameof(Models.SubRole.CanManageCustomers) => subRole?.CanManageCustomers ?? false,
                nameof(Models.SubRole.CanApprovePurchases) => _canApprovePurchases || (subRole?.CanApprovePurchases ?? false),
                nameof(Models.SubRole.CanManageExpenses) => subRole?.CanManageExpenses ?? false,
                nameof(Models.SubRole.CanApproveExpenses) => _canApproveExpenses || (subRole?.CanApproveExpenses ?? false),
                nameof(Models.SubRole.CanProcessSales) => subRole?.CanProcessSales ?? false,
                nameof(Models.SubRole.CanProcessReturns) => subRole?.CanProcessReturns ?? false,
                nameof(Models.SubRole.CanApplyDiscounts) => subRole?.CanApplyDiscounts ?? false,
                nameof(Models.SubRole.CanVoidTransactions) => _canVoidTransactions || (subRole?.CanVoidTransactions ?? false),
                nameof(Models.SubRole.CanCloseRegister) => _canCloseRegister || (subRole?.CanCloseRegister ?? false),
                nameof(Models.SubRole.CanViewBranchReports) => _canViewBranchReports || (subRole?.CanViewBranchReports ?? false),
                nameof(Models.SubRole.CanViewReports) => subRole?.CanViewReports ?? false,
                nameof(Models.SubRole.CanExportData) => subRole?.CanExportData ?? false,
                nameof(CanOverridePrices) => _canOverridePrices,
                _ => false
            };
        }

        /// <summary>Determines whether this manager is authorized to supervise the given branch ID.</summary>
        public bool CanManageBranch(string branchID)
        {
            if (!IsActive || IsCurrentlyLockedOut() || string.IsNullOrWhiteSpace(branchID))
                return false;

            string normalized = branchID.Trim();
            if (string.Equals(BranchID?.Trim(), normalized, StringComparison.OrdinalIgnoreCase))
                return true;

            return _supervisedBranchIDs.Any(id => string.Equals(id, normalized, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Determines whether this manager can authorize a requested amount within a configured limit.</summary>
        public bool IsWithinApprovalLimit(decimal amount, decimal configuredLimit)
        {
            if (!IsActive || IsCurrentlyLockedOut() || amount < 0m)
                return false;

            return amount <= configuredLimit;
        }

        /// <summary>Checks whether the manager account is currently locked out at the given timestamp.</summary>
        public bool IsCurrentlyLockedOut(DateTime? asOf = null)
        {
            if (!_isLockedOut)
                return false;

            if (!_lockoutEndAt.HasValue)
                return true;

            return (asOf ?? DateTime.Now) < _lockoutEndAt.Value;
        }

        /// <summary>Checks whether the manager password has expired at the given timestamp.</summary>
        public bool IsPasswordExpired(DateTime? asOf = null)
        {
            return _passwordExpiresAt.HasValue && (asOf ?? DateTime.Now) >= _passwordExpiresAt.Value;
        }

        private static List<string> NormalizeBranchIDs(IEnumerable<string>? branchIDs)
        {
            if (branchIDs == null)
                return new List<string>();

            return branchIDs
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
