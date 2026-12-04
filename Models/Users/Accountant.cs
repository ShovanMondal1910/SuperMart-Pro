using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a finance / accounting team member backed by PostgreSQL
    /// "UserRoles" and "SubRoles", preserving separation of duties between
    /// financial accounting/auditing and physical inventory or POS cash handling.
    /// </summary>
    public class Accountant : User
    {
        // Identity & HR Classification
        private string _accountantID = string.Empty;
        private string _designation = string.Empty;
        private string _department = string.Empty;
        private string _nationalID = string.Empty;
        private string _employmentType = "Full-Time";
        private decimal _monthlySalary;
        private string _emergencyContactName = string.Empty;
        private string _emergencyContactPhone = string.Empty;
        private DateTime? _joiningDate;
        private DateTime? _terminationDate;

        // Role, Sub-Role & Finance Governance
        private Role? _assignedRole;
        private SubRole? _assignedSubRole;
        private string _reportsToAdminID = string.Empty;
        private string _assignedCostCenterCode = string.Empty;
        private string _certificationID = string.Empty;
        private string _fiscalLedgerScope = "Branch Only";

        // Financial & Accounting Authority Limits
        private decimal _maxExpenseEntryAmount;
        private decimal _maxJournalAdjustmentAmount;
        private decimal _maxSupplierPayoutAmount;
        private decimal _maxPettyCashReconciliationAmount;

        // Security, Vault PIN & Shift Controls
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

        // Accounting & Audit Capabilities (Separation of Duties)
        private bool _canManageExpenses = true;
        private bool _canApproveExpenses;
        private bool _canViewBranchReports = true;
        private bool _canViewReports = true;
        private bool _canExportData = true;
        private bool _canAuditCashRegisters = true;
        private bool _canManageTaxCompliance;
        private bool _canReconcileSuppliers = true;

        // Notes & Audit Info
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private string _updatedBy = string.Empty;

        public Accountant()
        {
            RoleName = "Accountant";
        }

        public Accountant(
            string accountantID,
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
            string roleName = "Accountant",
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
            string assignedCostCenterCode = "",
            string certificationID = "",
            string fiscalLedgerScope = "Branch Only",
            decimal maxExpenseEntryAmount = 0m,
            decimal maxJournalAdjustmentAmount = 0m,
            decimal maxSupplierPayoutAmount = 0m,
            decimal maxPettyCashReconciliationAmount = 0m,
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
            bool canManageExpenses = true,
            bool canApproveExpenses = false,
            bool canViewBranchReports = true,
            bool canViewReports = true,
            bool canExportData = true,
            bool canAuditCashRegisters = true,
            bool canManageTaxCompliance = false,
            bool canReconcileSuppliers = true,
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
                string.IsNullOrWhiteSpace(roleName) ? "Accountant" : roleName,
                createdAt,
                updatedAt)
        {
            _accountantID = accountantID ?? string.Empty;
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
            _assignedCostCenterCode = assignedCostCenterCode ?? string.Empty;
            _certificationID = certificationID ?? string.Empty;
            _fiscalLedgerScope = string.IsNullOrWhiteSpace(fiscalLedgerScope) ? "Branch Only" : fiscalLedgerScope.Trim();

            MaxExpenseEntryAmount = maxExpenseEntryAmount;
            MaxJournalAdjustmentAmount = maxJournalAdjustmentAmount;
            MaxSupplierPayoutAmount = maxSupplierPayoutAmount;
            MaxPettyCashReconciliationAmount = maxPettyCashReconciliationAmount;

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

            _canManageExpenses = canManageExpenses;
            _canApproveExpenses = canApproveExpenses;
            _canViewBranchReports = canViewBranchReports;
            _canViewReports = canViewReports;
            _canExportData = canExportData;
            _canAuditCashRegisters = canAuditCashRegisters;
            _canManageTaxCompliance = canManageTaxCompliance;
            _canReconcileSuppliers = canReconcileSuppliers;

            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _updatedBy = updatedBy ?? string.Empty;

            if (assignedRole != null)
                ApplyRole(assignedRole);
            if (assignedSubRole != null)
                ApplySubRole(assignedSubRole);
        }

        // Identity & HR Properties
        public string AccountantID
        {
            get => _accountantID;
            set => _accountantID = value ?? string.Empty;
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
            set => _monthlySalary = value < 0m ? 0m : value;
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

        public string SubRoleID
        {
            get => SubRole;
            set => SubRole = value ?? string.Empty;
        }

        // Role, Sub-Role & Finance Governance Properties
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

        public string ReportsToAdminID
        {
            get => _reportsToAdminID;
            set => _reportsToAdminID = value ?? string.Empty;
        }

        public string AssignedCostCenterCode
        {
            get => _assignedCostCenterCode;
            set => _assignedCostCenterCode = value ?? string.Empty;
        }

        public string CertificationID
        {
            get => _certificationID;
            set => _certificationID = value ?? string.Empty;
        }

        public string FiscalLedgerScope
        {
            get => _fiscalLedgerScope;
            set => _fiscalLedgerScope = string.IsNullOrWhiteSpace(value) ? "Branch Only" : value.Trim();
        }

        // Financial Authority Limit Properties
        public decimal MaxExpenseEntryAmount
        {
            get => _maxExpenseEntryAmount;
            set => _maxExpenseEntryAmount = value < 0m ? 0m : value;
        }

        public decimal MaxJournalAdjustmentAmount
        {
            get => _maxJournalAdjustmentAmount;
            set => _maxJournalAdjustmentAmount = value < 0m ? 0m : value;
        }

        public decimal MaxSupplierPayoutAmount
        {
            get => _maxSupplierPayoutAmount;
            set => _maxSupplierPayoutAmount = value < 0m ? 0m : value;
        }

        public decimal MaxPettyCashReconciliationAmount
        {
            get => _maxPettyCashReconciliationAmount;
            set => _maxPettyCashReconciliationAmount = value < 0m ? 0m : value;
        }

        // Security, Vault PIN & Shift Properties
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
            set => _failedLoginAttempts = value < 0 ? 0 : value;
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

        // Accounting Operational Capabilities
        public bool CanManageExpenses
        {
            get => _canManageExpenses;
            set => _canManageExpenses = value;
        }

        public bool CanApproveExpenses
        {
            get => _canApproveExpenses;
            set => _canApproveExpenses = value;
        }

        public bool CanViewBranchReports
        {
            get => _canViewBranchReports;
            set => _canViewBranchReports = value;
        }

        public bool CanViewReports
        {
            get => _canViewReports;
            set => _canViewReports = value;
        }

        public bool CanExportData
        {
            get => _canExportData;
            set => _canExportData = value;
        }

        public bool CanAuditCashRegisters
        {
            get => _canAuditCashRegisters;
            set => _canAuditCashRegisters = value;
        }

        public bool CanManageTaxCompliance
        {
            get => _canManageTaxCompliance;
            set => _canManageTaxCompliance = value;
        }

        public bool CanReconcileSuppliers
        {
            get => _canReconcileSuppliers;
            set => _canReconcileSuppliers = value;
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
                nameof(Models.SubRole.CanManageExpenses) => _canManageExpenses || (subRole?.CanManageExpenses ?? false),
                nameof(Models.SubRole.CanApproveExpenses) => _canApproveExpenses || (subRole?.CanApproveExpenses ?? false),
                nameof(Models.SubRole.CanViewBranchReports) => _canViewBranchReports || (subRole?.CanViewBranchReports ?? false),
                nameof(Models.SubRole.CanViewReports) => _canViewReports || (subRole?.CanViewReports ?? false),
                nameof(Models.SubRole.CanExportData) => _canExportData || (subRole?.CanExportData ?? false),
                nameof(CanAuditCashRegisters) => _canAuditCashRegisters,
                nameof(CanManageTaxCompliance) => _canManageTaxCompliance,
                nameof(CanReconcileSuppliers) => _canReconcileSuppliers,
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
