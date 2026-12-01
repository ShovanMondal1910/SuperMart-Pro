using System;

namespace SuperMart_Pro.Models
{
    public class Role
    {
        // Identity & Classification
        private string _roleID = string.Empty;
        private string _roleName = string.Empty;
        private int _hierarchyLevel = 100;
        private bool _isSystemRole;
        private bool _isActive = true;

        // Audit Info
        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public Role() { }

        public Role(
            string roleID,
            string roleName,
            int hierarchyLevel = 100,
            bool isSystemRole = false,
            bool isActive = true,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _roleID = roleID ?? string.Empty;
            _roleName = roleName ?? string.Empty;
            _hierarchyLevel = hierarchyLevel;
            _isSystemRole = isSystemRole;
            _isActive = isActive;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        /// <summary>Primary key in PostgreSQL table "UserRoles"."RoleID".</summary>
        public string RoleID
        {
            get => _roleID;
            set => _roleID = value ?? string.Empty;
        }

        /// <summary>Unique role name in "UserRoles"."RoleName" (e.g., Admin, Manager, Cashier).</summary>
        public string RoleName
        {
            get => _roleName;
            set => _roleName = value ?? string.Empty;
        }

        public int HierarchyLevel
        {
            get => _hierarchyLevel;
            set => _hierarchyLevel = value;
        }

        public bool IsSystemRole
        {
            get => _isSystemRole;
            set => _isSystemRole = value;
        }

        public bool IsActive
        {
            get => _isActive;
            set => _isActive = value;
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
