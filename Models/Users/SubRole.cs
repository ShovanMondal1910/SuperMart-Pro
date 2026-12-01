using System;

namespace SuperMart_Pro.Models
{
    public class SubRole
    {
        // Identity & Classification
        private string _subRoleID = string.Empty;
        private string _roleID = string.Empty;
        private string _roleName = string.Empty;
        private string _subRoleName = string.Empty;
        private bool _isDefault;
        private bool _isActive = true;

        // Permission Attributes
        private bool _canManageUsers;
        private bool _canManageRoles;
        private bool _canManageBranches;
        private bool _canManageStaff;
        private bool _canManageProducts;
        private bool _canManageInventory;
        private bool _canManageStock;
        private bool _canManageSuppliers;
        private bool _canManageCustomers;
        private bool _canApprovePurchases;
        private bool _canManageExpenses;
        private bool _canApproveExpenses;
        private bool _canProcessSales;
        private bool _canProcessReturns;
        private bool _canApplyDiscounts;
        private bool _canVoidTransactions;
        private bool _canCloseRegister;
        private bool _canViewBranchReports;
        private bool _canViewReports;
        private bool _canExportData;

        // Audit Info
        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public SubRole() { }

        public SubRole(
            string subRoleID,
            string roleID,
            string subRoleName,
            bool isDefault = false,
            bool isActive = true,
            string roleName = "",
            bool canManageUsers = false,
            bool canManageRoles = false,
            bool canManageBranches = false,
            bool canManageStaff = false,
            bool canManageProducts = false,
            bool canManageInventory = false,
            bool canManageStock = false,
            bool canManageSuppliers = false,
            bool canManageCustomers = false,
            bool canApprovePurchases = false,
            bool canManageExpenses = false,
            bool canApproveExpenses = false,
            bool canProcessSales = false,
            bool canProcessReturns = false,
            bool canApplyDiscounts = false,
            bool canVoidTransactions = false,
            bool canCloseRegister = false,
            bool canViewBranchReports = false,
            bool canViewReports = false,
            bool canExportData = false,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _subRoleID = subRoleID ?? string.Empty;
            _roleID = roleID ?? string.Empty;
            _roleName = roleName ?? string.Empty;
            _subRoleName = subRoleName ?? string.Empty;
            _isDefault = isDefault;
            _isActive = isActive;
            _canManageUsers = canManageUsers;
            _canManageRoles = canManageRoles;
            _canManageBranches = canManageBranches;
            _canManageStaff = canManageStaff;
            _canManageProducts = canManageProducts;
            _canManageInventory = canManageInventory;
            _canManageStock = canManageStock;
            _canManageSuppliers = canManageSuppliers;
            _canManageCustomers = canManageCustomers;
            _canApprovePurchases = canApprovePurchases;
            _canManageExpenses = canManageExpenses;
            _canApproveExpenses = canApproveExpenses;
            _canProcessSales = canProcessSales;
            _canProcessReturns = canProcessReturns;
            _canApplyDiscounts = canApplyDiscounts;
            _canVoidTransactions = canVoidTransactions;
            _canCloseRegister = canCloseRegister;
            _canViewBranchReports = canViewBranchReports;
            _canViewReports = canViewReports;
            _canExportData = canExportData;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        /// <summary>Primary key in PostgreSQL table "SubRoles"."SubRoleID".</summary>
        public string SubRoleID
        {
            get => _subRoleID;
            set => _subRoleID = value ?? string.Empty;
        }

        /// <summary>Foreign key referencing "UserRoles"."RoleID" in PostgreSQL.</summary>
        public string RoleID
        {
            get => _roleID;
            set => _roleID = value ?? string.Empty;
        }

        /// <summary>Display/lookup parent role name from "UserRoles"."RoleName".</summary>
        public string RoleName
        {
            get => _roleName;
            set => _roleName = value ?? string.Empty;
        }

        public string SubRoleName
        {
            get => _subRoleName;
            set => _subRoleName = value ?? string.Empty;
        }

        public bool IsDefault
        {
            get => _isDefault;
            set => _isDefault = value;
        }

        public bool IsActive
        {
            get => _isActive;
            set => _isActive = value;
        }

        // Permission Properties
        public bool CanManageUsers
        {
            get => _canManageUsers;
            set => _canManageUsers = value;
        }

        public bool CanManageRoles
        {
            get => _canManageRoles;
            set => _canManageRoles = value;
        }

        public bool CanManageBranches
        {
            get => _canManageBranches;
            set => _canManageBranches = value;
        }

        public bool CanManageStaff
        {
            get => _canManageStaff;
            set => _canManageStaff = value;
        }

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

        public bool CanManageCustomers
        {
            get => _canManageCustomers;
            set => _canManageCustomers = value;
        }

        public bool CanApprovePurchases
        {
            get => _canApprovePurchases;
            set => _canApprovePurchases = value;
        }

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

        public bool CanCloseRegister
        {
            get => _canCloseRegister;
            set => _canCloseRegister = value;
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

        public string CreatedBy
        {
            get => _createdBy;
            set => _createdBy = value ?? string.Empty;
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = value;
        }

        public string UpdatedBy
        {
            get => _updatedBy;
            set => _updatedBy = value ?? string.Empty;
        }

        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set => _updatedAt = value;
        }
    }
}
