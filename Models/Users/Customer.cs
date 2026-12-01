using System;
using System.Collections.Generic;

namespace SuperMart_Pro.Models
{
    internal class Customer : User
    {
        private string _customerID = string.Empty;
        private decimal _loyaltyPoints = 0m;
        private decimal _totalSpent = 0m;
        private decimal _dueAmount = 0m;
        private DateTime? _lastPurchaseDate;
        private ICollection<Sale> _sale;

        public Customer()
        {
            RoleID = 10;
            RoleName = "Customer";
            SubRole = "Regular";
            _sale = new HashSet<Sale>();
        }

        public Customer(
            string customerID, string userID, string fullName, DateTime dateOfBirth, string gender, byte[] photo,
            string phoneNumber, string email, string address, string username, string passwordHash,
            bool isActive, string branchID, string securityQuestion1, string securityAnswer1, string securityQuestion2, string securityAnswer2,
            DateTime? lastLogin, DateTime? lastLogout, decimal loyaltyPoints, decimal totalSpent, decimal dueAmount,
            string subRole = "")
            : base(userID, fullName, dateOfBirth, gender, photo, phoneNumber, email, address,
                   username, passwordHash, 10, isActive, branchID, securityQuestion1, securityAnswer1, securityQuestion2, securityAnswer2,
                   lastLogin, lastLogout, subRole, "Customer")
        {
            _customerID = customerID;
            _loyaltyPoints = loyaltyPoints;
            _totalSpent = totalSpent;
            _dueAmount = dueAmount;
            if (string.IsNullOrWhiteSpace(SubRole))
            {
                UpdateCustomerTier();
            }
            _sale = new HashSet<Sale>();
        }

        public string CustomerID
        {
            get { return _customerID; }
            set { _customerID = value; }
        }

        public decimal LoyaltyPoints
        {
            get { return _loyaltyPoints; }
            set
            {
                _loyaltyPoints = value;
                UpdateCustomerTier();
            }
        }

        public decimal TotalSpent
        {
            get { return _totalSpent; }
            set { _totalSpent = value; }
        }

        public decimal DueAmount
        {
            get { return _dueAmount; }
            set { _dueAmount = value; }
        }

        public DateTime? LastPurchaseDate
        {
            get { return _lastPurchaseDate; }
            set { _lastPurchaseDate = value; }
        }

        public virtual ICollection<Sale> Sale
        {
            get { return _sale; }
            set { _sale = value; }
        }

        private void UpdateCustomerTier()
        {
            if (_loyaltyPoints >= 2000)
            {
                SubRole = "VIP";
            }
            else if (_loyaltyPoints >= 1000)
            {
                SubRole = "Premium";
            }
            else
            {
                SubRole = "Regular";
            }
        }
    }
}
