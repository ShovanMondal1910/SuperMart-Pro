using System;

namespace SuperMart_Pro.Models
{
    internal class Cashier : User
    {
        private string _cashierID = string.Empty;
        private bool _canProcessSales;
        private bool _canProcessReturns;
        private bool _canManageStock;

        public Cashier()
        {
            RoleID = "R-003";
            RoleName = "Cashier";
        }

        public Cashier(string cashierID, string userID, string fullName, DateTime dateOfBirth,
            string gender, byte[] photo, string phoneNumber, string email, string address, string username,
            string passwordHash, bool isActive, string branchID, string securityQuestion1, string securityAnswer1, string securityQuestion2, string securityAnswer2,
            DateTime? lastLogin, DateTime? lastLogout, bool canProcessSales, bool canProcessReturns, bool canManageStock, string subRole = "")
            : base(userID, fullName, dateOfBirth, gender, photo, phoneNumber, email, address,
                   username, passwordHash, "R-003", isActive, branchID, securityQuestion1, securityAnswer1, securityQuestion2, securityAnswer2,
                   lastLogin, lastLogout, subRole, "Cashier")
        {
            _cashierID = cashierID;
            _canProcessSales = canProcessSales;
            _canProcessReturns = canProcessReturns;
            _canManageStock = canManageStock;
        }

        public string CashierID
        {
            get { return _cashierID; }
            set { _cashierID = value; }
        }

        public bool CanProcessSales
        {
            get { return _canProcessSales; }
            set { _canProcessSales = value; }
        }

        public bool CanProcessReturns
        {
            get { return _canProcessReturns; }
            set { _canProcessReturns = value; }
        }

        public bool CanManageStock
        {
            get { return _canManageStock; }
            set { _canManageStock = value; }
        }
    }
}
