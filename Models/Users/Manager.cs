using System;

namespace SuperMart_Pro.Models
{
    internal class Manager : User
    {
        private string _managerID = string.Empty;
        private bool _canManageStaff;
        private bool _canManageInventory;
        private bool _canApprovePurchases;
        private bool _canViewBranchReports;

        public Manager()
        {
            RoleID = "R-002";
            RoleName = "Manager";
        }

        public Manager(string managerID, string userID, string fullName, DateTime dateOfBirth,
            string gender, byte[] photo, string phoneNumber, string email, string address, string username,
            string passwordHash, bool isActive, string branchID, string securityQuestion1, string securityAnswer1, string securityQuestion2, string securityAnswer2,
            DateTime? lastLogin, DateTime? lastLogout, bool canManageStaff, bool canManageInventory, bool canApprovePurchases,
            bool canViewBranchReports, string subRole = "")
            : base(userID, fullName, dateOfBirth, gender, photo, phoneNumber, email, address,
                   username, passwordHash, "R-002", isActive, branchID, securityQuestion1, securityAnswer1, securityQuestion2, securityAnswer2,
                   lastLogin, lastLogout, subRole, "Manager")
        {
            _managerID = managerID;
            _canManageStaff = canManageStaff;
            _canManageInventory = canManageInventory;
            _canApprovePurchases = canApprovePurchases;
            _canViewBranchReports = canViewBranchReports;
        }

        public string ManagerID
        {
            get { return _managerID; }
            set { _managerID = value; }
        }

        public bool CanManageStaff
        {
            get { return _canManageStaff; }
            set { _canManageStaff = value; }
        }

        public bool CanManageInventory
        {
            get { return _canManageInventory; }
            set { _canManageInventory = value; }
        }

        public bool CanApprovePurchases
        {
            get { return _canApprovePurchases; }
            set { _canApprovePurchases = value; }
        }

        public bool CanViewBranchReports
        {
            get { return _canViewBranchReports; }
            set { _canViewBranchReports = value; }
        }
    }
}
