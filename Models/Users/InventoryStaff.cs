using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a warehouse / store inventory staff member backed by PostgreSQL
    /// "UserRoles" and "SubRoles", including HR details, supervisor link,
    /// warehouse/zone assignment, stock adjustment limits, security controls,
    /// and inventory operational capabilities.
    /// </summary>
    public class InventoryStaff : User
    {
        // Identity & HR Classification
        private string _inventoryStaffID = string.Empty;
        private string _designation = string.Empty;
        private string _department = string.Empty;
        private string _nationalID = string.Empty;
        private string _employmentType = "Full-Time";
        private decimal _monthlySalary;
        private string _emergencyContactName = string.Empty;
        private string _emergencyContactPhone = string.Empty;
        private DateTime? _joiningDate;
        private DateTime? _terminationDate;

        // Role, Sub-Role & Warehouse Supervision
        private Role? _assignedRole;
        private SubRole? _assignedSubRole;
        private string _reportsToManagerID = string.Empty;
        private string _assignedWarehouseCode = string.Empty;
        private string _assignedZone = string.Empty;

        // Inventory & Stock Limits
        private decimal _maxStockAdjustmentValue;
        private decimal _maxWriteOffAmount;
        private decimal _maxPurchaseReceiveAmount;

        // Security, Scanner PIN & Shift Controls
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

        // Inventory Operational Capabilities
        private bool _canManageProducts;
        private bool _canManageInventory = true;
        private bool _canManageStock = true;
        private bool _canManageSuppliers;
        private bool _canReceiveShipments = true;
        private bool _canTransferStock;
        private bool _canAdjustStock;
        private bool _canWriteOffDamaged;

        // Notes & Audit Info
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private string _updatedBy = string.Empty;

        public InventoryStaff()
        {
            RoleName = "InventoryStaff";
        }

        public InventoryStaff(
            string inventoryStaffID,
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
            string roleName = "InventoryStaff",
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
            string reportsToManagerID = "",
            string assignedWarehouseCode = "",
            string assignedZone = "",
            decimal maxStockAdjustmentValue = 0m,
            decimal maxWriteOffAmount = 0m,
            decimal maxPurchaseReceiveAmount = 0m,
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
            bool canManageProducts = false,
            bool canManageInventory = true,
            bool canManageStock = true,
            bool canManageSuppliers = false,
            bool canReceiveShipments = true,
            bool canTransferStock = false,
            bool canAdjustStock = false,
            bool canWriteOffDamaged = false,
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
                string.IsNullOrWhiteSpace(roleName) ? "InventoryStaff" : roleName,
                createdAt,
                updatedAt)
        {
            _inventoryStaffID = inventoryStaffID ?? string.Empty;
            _designation = designation ?? string.Empty;
            _department = department ?? string.Empty;
            _nationalID = nationalID ?? string.Empty;
            _employmentType = string.IsNullOrWhiteSpace(employmentType) ? "Full-Time" : employmentType.Trim();
            MonthlySalary = monthlySalary;
            _emergencyContactName = emergencyContactName ?? string.Empty;
            _emergencyContactPhone = emergencyContactPhone ?? string.Empty;
            _joiningDate = joiningDate;
            _terminationDate = terminationDate;

            _reportsToManagerID = reportsToManagerID ?? string.Empty;
            _assignedWarehouseCode = assignedWarehouseCode ?? string.Empty;
            _assignedZone = assignedZone ?? string.Empty;

            MaxStockAdjustmentValue = maxStockAdjustmentValue;
            MaxWriteOffAmount = maxWriteOffAmount;
            MaxPurchaseReceiveAmount = maxPurchaseReceiveAmount;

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

            _canManageProducts = canManageProducts;
            _canManageInventory = canManageInventory;
            _canManageStock = canManageStock;
            _canManageSuppliers = canManageSuppliers;
            _canReceiveShipments = canReceiveShipments;
            _canTransferStock = canTransferStock;
            _canAdjustStock = canAdjustStock;
            _canWriteOffDamaged = canWriteOffDamaged;

            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _updatedBy = updatedBy ?? string.Empty;

            if (assignedRole != null)
                ApplyRole(assignedRole);
            if (assignedSubRole != null)
                ApplySubRole(assignedSubRole);
        }

        // Identity & HR Properties
        public string InventoryStaffID
        {
            get => _inventoryStaffID;
            set => _inventoryStaffID = value ?? string.Empty;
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

        // Role, Sub-Role & Warehouse Supervision Properties
        public string SubRoleID
        {
            get => SubRole;
            set => SubRole = value ?? string.Empty;
        }

        public string ReportsToManagerID
        {
            get => _reportsToManagerID;
            set => _reportsToManagerID = value ?? string.Empty;
        }

        public string AssignedWarehouseCode
        {
            get => _assignedWarehouseCode;
            set => _assignedWarehouseCode = value ?? string.Empty;
        }

        public string AssignedZone
        {
            get => _assignedZone;
            set => _assignedZone = value ?? string.Empty;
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

        // Inventory & Stock Limit Properties
        public decimal MaxStockAdjustmentValue
        {
            get => _maxStockAdjustmentValue;
            set => _maxStockAdjustmentValue = Math.Max(0m, value);
        }

        public decimal MaxWriteOffAmount
        {
            get => _maxWriteOffAmount;
            set => _maxWriteOffAmount = Math.Max(0m, value);
        }

        public decimal MaxPurchaseReceiveAmount
        {
            get => _maxPurchaseReceiveAmount;
            set => _maxPurchaseReceiveAmount = Math.Max(0m, value);
        }

        // Security, Scanner PIN & Shift Properties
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

        // Inventory Operational Capabilities
        public bool CanManageProducts
        {
            get => _canManageProducts;
            set => _canManageProducts = value;
        }

        public bool CanManageInventory
        {
            get => _canManageInventory;
            set => _canManageInventory = value;
        }

        public bool CanManageStock
        {
            get => _canManageStock;
            set => _canManageStock = value;
        }

        public bool CanManageSuppliers
        {
            get => _canManageSuppliers;
            set => _canManageSuppliers = value;
        }

        public bool CanReceiveShipments
        {
            get => _canReceiveShipments;
            set => _canReceiveShipments = value;
        }

        public bool CanTransferStock
        {
            get => _canTransferStock;
            set => _canTransferStock = value;
        }

        public bool CanAdjustStock
        {
            get => _canAdjustStock;
            set => _canAdjustStock = value;
        }

        public bool CanWriteOffDamaged
        {
            get => _canWriteOffDamaged;
            set => _canWriteOffDamaged = value;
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
                nameof(Models.SubRole.CanManageProducts) => _canManageProducts || (subRole?.CanManageProducts ?? false),
                nameof(Models.SubRole.CanManageInventory) => _canManageInventory || (subRole?.CanManageInventory ?? false),
                nameof(Models.SubRole.CanManageStock) => _canManageStock || (subRole?.CanManageStock ?? false),
                nameof(Models.SubRole.CanManageSuppliers) => _canManageSuppliers || (subRole?.CanManageSuppliers ?? false),
                nameof(CanReceiveShipments) => _canReceiveShipments,
                nameof(CanTransferStock) => _canTransferStock,
                nameof(CanAdjustStock) => _canAdjustStock,
                nameof(CanWriteOffDamaged) => _canWriteOffDamaged,
                _ => false
            };
        }

        public bool IsWithinLimit(decimal amount, decimal configuredLimit)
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
