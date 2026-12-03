using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents an administrative user backed by PostgreSQL "UserRoles" and "SubRoles",
    /// including HR details, multi-branch scope, approval limits, security controls, and governance flags.
    /// Granular role permissions are resolved directly from <see cref="AssignedSubRole"/>.
    /// </summary>
    public class Admin : User
    {
        // Admin Identity & HR Classification
        private string _adminID = string.Empty;
        private string _designation = string.Empty;
        private string _department = string.Empty;
        private string _nationalID = string.Empty;
        private string _emergencyContactName = string.Empty;
        private string _emergencyContactPhone = string.Empty;
        private DateTime? _joiningDate;
        private DateTime? _terminationDate;

        // Role, Sub-Role & Multi-Branch Scope
        private Role? _assignedRole;
        private SubRole? _assignedSubRole;
        private bool _isSuperAdmin;
        private bool _canAccessAllBranches;
        private List<string> _assignedBranchIDs = new List<string>();

        // Financial & Operational Approval Limits
        private decimal _maxDiscountPercent;
        private decimal _maxRefundApprovalAmount;
        private decimal _maxPurchaseApprovalAmount;
        private decimal _maxExpenseApprovalAmount;
        private bool _requiresDualApprovalAboveLimit = true;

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
        private string _allowedIPRange = string.Empty;
        private TimeSpan? _shiftStartTime;
        private TimeSpan? _shiftEndTime;

        // Extended Admin Governance Permissions
        private bool _canManageSystemSettings;
        private bool _canViewAuditLogs;
        private bool _canManageBackups;
        private bool _canManageTaxAndPromotions;
        private bool _canOverridePrices;

        // Notes & Admin Audit Info
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private string _updatedBy = string.Empty;

        public Admin()
        {
            RoleName = "Admin";
        }

        public Admin(
            string adminID,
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
            string roleName = "Admin",
            bool isSuperAdmin = false,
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
            string emergencyContactName = "",
            string emergencyContactPhone = "",
            DateTime? joiningDate = null,
            DateTime? terminationDate = null,
            bool canAccessAllBranches = false,
            IEnumerable<string>? assignedBranchIDs = null,
            decimal maxDiscountPercent = 0m,
            decimal maxRefundApprovalAmount = 0m,
            decimal maxPurchaseApprovalAmount = 0m,
            decimal maxExpenseApprovalAmount = 0m,
            bool requiresDualApprovalAboveLimit = true,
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
            string allowedIPRange = "",
            TimeSpan? shiftStartTime = null,
            TimeSpan? shiftEndTime = null,
            bool canManageSystemSettings = false,
            bool canViewAuditLogs = false,
            bool canManageBackups = false,
            bool canManageTaxAndPromotions = false,
            bool canOverridePrices = false,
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
                string.IsNullOrWhiteSpace(roleName) ? "Admin" : roleName,
                createdAt,
                updatedAt)
        {
            _adminID = adminID ?? string.Empty;
            _designation = designation ?? string.Empty;
            _department = department ?? string.Empty;
            _nationalID = nationalID ?? string.Empty;
            _emergencyContactName = emergencyContactName ?? string.Empty;
            _emergencyContactPhone = emergencyContactPhone ?? string.Empty;
            _joiningDate = joiningDate;
            _terminationDate = terminationDate;

            _isSuperAdmin = isSuperAdmin;
            _canAccessAllBranches = canAccessAllBranches || isSuperAdmin;
            _assignedBranchIDs = NormalizeBranchIDs(assignedBranchIDs);

            MaxDiscountPercent = maxDiscountPercent;
            MaxRefundApprovalAmount = maxRefundApprovalAmount;
            MaxPurchaseApprovalAmount = maxPurchaseApprovalAmount;
            MaxExpenseApprovalAmount = maxExpenseApprovalAmount;
            _requiresDualApprovalAboveLimit = requiresDualApprovalAboveLimit;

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
            _allowedIPRange = allowedIPRange ?? string.Empty;
            _shiftStartTime = shiftStartTime;
            _shiftEndTime = shiftEndTime;

            _canManageSystemSettings = canManageSystemSettings;
            _canViewAuditLogs = canViewAuditLogs;
            _canManageBackups = canManageBackups;
            _canManageTaxAndPromotions = canManageTaxAndPromotions;
            _canOverridePrices = canOverridePrices;

            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _updatedBy = updatedBy ?? string.Empty;

            if (assignedRole != null)
                ApplyRole(assignedRole);
            if (assignedSubRole != null)
                ApplySubRole(assignedSubRole);
        }

        // Identity & HR Properties
        /// <summary>Primary identifier for the Admin record.</summary>
        public string AdminID
        {
            get => _adminID;
            set => _adminID = value ?? string.Empty;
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

        // Role, Sub-Role & Scope Properties
        /// <summary>Foreign key referencing "SubRoles"."SubRoleID" (synced with <see cref="User.SubRole"/>).</summary>
        public string SubRoleID
        {
            get => SubRole;
            set => SubRole = value ?? string.Empty;
        }

        /// <summary>Indicates whether this administrator holds top-level unrestricted privileges.</summary>
        public bool IsSuperAdmin
        {
            get => _isSuperAdmin;
            set => _isSuperAdmin = value;
        }

        /// <summary>Indicates whether this admin can access and manage all branches across the enterprise.</summary>
        public bool CanAccessAllBranches
        {
            get => _canAccessAllBranches;
            set => _canAccessAllBranches = value;
        }

        /// <summary>Branch IDs explicitly assigned to this admin when not granted global branch access.</summary>
        public List<string> AssignedBranchIDs
        {
            get => _assignedBranchIDs;
            set => _assignedBranchIDs = NormalizeBranchIDs(value);
        }

        /// <summary>Optional loaded <see cref="Models.Role"/> linked to this administrator.</summary>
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

        /// <summary>Loaded <see cref="Models.SubRole"/> backing this administrator's granular permissions.</summary>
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

        // Approval Limit Properties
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

        public bool RequiresDualApprovalAboveLimit
        {
            get => _requiresDualApprovalAboveLimit;
            set => _requiresDualApprovalAboveLimit = value;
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

        /// <summary>Hashed POS supervisor override PIN for fast authorization on registers.</summary>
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

        public string AllowedIPRange
        {
            get => _allowedIPRange;
            set => _allowedIPRange = value ?? string.Empty;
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

        // Extended Admin Governance Permission Properties
        public bool CanManageSystemSettings
        {
            get => _canManageSystemSettings;
            set => _canManageSystemSettings = value;
        }

        public bool CanViewAuditLogs
        {
            get => _canViewAuditLogs;
            set => _canViewAuditLogs = value;
        }

        public bool CanManageBackups
        {
            get => _canManageBackups;
            set => _canManageBackups = value;
        }

        public bool CanManageTaxAndPromotions
        {
            get => _canManageTaxAndPromotions;
            set => _canManageTaxAndPromotions = value;
        }

        public bool CanOverridePrices
        {
            get => _canOverridePrices;
            set => _canOverridePrices = value;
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

        /// <summary>
        /// Links <see cref="AssignedSubRole"/> and synchronizes SubRoleID, RoleID, and RoleName.
        /// </summary>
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
        /// Evaluates whether this active, unlocked administrator holds the named permission,
        /// delegating base permissions directly to the active <see cref="AssignedSubRole"/>.
        /// </summary>
        public bool HasPermission(string permissionName)
        {
            if (!IsActive || IsCurrentlyLockedOut() || string.IsNullOrWhiteSpace(permissionName))
                return false;

            SubRole? subRole = _assignedSubRole != null && _assignedSubRole.IsActive ? _assignedSubRole : null;

            bool? granted = permissionName.Trim() switch
            {
                nameof(Models.SubRole.CanManageUsers) => subRole?.CanManageUsers ?? false,
                nameof(Models.SubRole.CanManageRoles) => subRole?.CanManageRoles ?? false,
                nameof(Models.SubRole.CanManageBranches) => subRole?.CanManageBranches ?? false,
                nameof(Models.SubRole.CanManageStaff) => subRole?.CanManageStaff ?? false,
                nameof(Models.SubRole.CanManageProducts) => subRole?.CanManageProducts ?? false,
                nameof(Models.SubRole.CanManageInventory) => subRole?.CanManageInventory ?? false,
                nameof(Models.SubRole.CanManageStock) => subRole?.CanManageStock ?? false,
                nameof(Models.SubRole.CanManageSuppliers) => subRole?.CanManageSuppliers ?? false,
                nameof(Models.SubRole.CanManageCustomers) => subRole?.CanManageCustomers ?? false,
                nameof(Models.SubRole.CanApprovePurchases) => subRole?.CanApprovePurchases ?? false,
                nameof(Models.SubRole.CanManageExpenses) => subRole?.CanManageExpenses ?? false,
                nameof(Models.SubRole.CanApproveExpenses) => subRole?.CanApproveExpenses ?? false,
                nameof(Models.SubRole.CanProcessSales) => subRole?.CanProcessSales ?? false,
                nameof(Models.SubRole.CanProcessReturns) => subRole?.CanProcessReturns ?? false,
                nameof(Models.SubRole.CanApplyDiscounts) => subRole?.CanApplyDiscounts ?? false,
                nameof(Models.SubRole.CanVoidTransactions) => subRole?.CanVoidTransactions ?? false,
                nameof(Models.SubRole.CanCloseRegister) => subRole?.CanCloseRegister ?? false,
                nameof(Models.SubRole.CanViewBranchReports) => subRole?.CanViewBranchReports ?? false,
                nameof(Models.SubRole.CanViewReports) => subRole?.CanViewReports ?? false,
                nameof(Models.SubRole.CanExportData) => subRole?.CanExportData ?? false,
                nameof(CanManageSystemSettings) => _canManageSystemSettings,
                nameof(CanViewAuditLogs) => _canViewAuditLogs,
                nameof(CanManageBackups) => _canManageBackups,
                nameof(CanManageTaxAndPromotions) => _canManageTaxAndPromotions,
                nameof(CanOverridePrices) => _canOverridePrices,
                _ => null
            };

            return granted.HasValue && (_isSuperAdmin || granted.Value);
        }

        /// <summary>Determines whether this administrator is authorized to operate on a given branch ID.</summary>
        public bool CanAccessBranch(string branchID)
        {
            if (!IsActive || IsCurrentlyLockedOut() || string.IsNullOrWhiteSpace(branchID))
                return false;

            if (_isSuperAdmin || _canAccessAllBranches)
                return true;

            string normalized = branchID.Trim();
            if (string.Equals(BranchID?.Trim(), normalized, StringComparison.OrdinalIgnoreCase))
                return true;

            return _assignedBranchIDs.Any(id => string.Equals(id, normalized, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Determines whether this administrator can authorize a requested amount within a configured limit.</summary>
        public bool IsWithinApprovalLimit(decimal amount, decimal configuredLimit)
        {
            if (!IsActive || IsCurrentlyLockedOut() || amount < 0m)
                return false;

            return _isSuperAdmin || amount <= configuredLimit;
        }

        /// <summary>Checks whether the admin account is currently locked out at the given timestamp.</summary>
        public bool IsCurrentlyLockedOut(DateTime? asOf = null)
        {
            if (!_isLockedOut)
                return false;

            if (!_lockoutEndAt.HasValue)
                return true;

            return (asOf ?? DateTime.Now) < _lockoutEndAt.Value;
        }

        /// <summary>Checks whether the admin password has expired at the given timestamp.</summary>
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
