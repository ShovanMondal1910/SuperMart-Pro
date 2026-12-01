using System;
using System.Collections.Generic;
using System.Text;

namespace SuperMart_Pro.Models
{
    public class Branch
    {
        private string _branchID = string.Empty;
        private string _branchCode = string.Empty;
        private string _branchName = string.Empty;
        private string _branchType = string.Empty;
        
        // Location
        private string _branchAddress = string.Empty;
        private string _city = string.Empty;
        private string _region = string.Empty;
        private string _country = string.Empty;
        private string _branchZip = string.Empty;

        // Contact
        private string _branchPhone = string.Empty;
        private string _branchEmail = string.Empty;

        // Status & Hierarchy
        private bool _isActive;
        private string _managerID = string.Empty;
        private string _parentBranchID = string.Empty;

        // POS, Tax & Receipt
        private string _taxRegistrationNumber = string.Empty;
        private decimal _defaultVatPercent;
        private string _currencyCode = string.Empty;
        private string _receiptHeader = string.Empty;
        private string _receiptFooter = string.Empty;

        // Operations & Capacity
        private DateTime? _openingDate;
        private DateTime? _closingDate;
        private TimeSpan? _openingTime;
        private TimeSpan? _closingTime;
        private int _terminalCount;
        private string _notes = string.Empty;

        // Audit
        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public Branch() { }

        public Branch(string branchID, string branchName, string branchType, string branchAddress, string branchZip,
            string branchPhone, string branchEmail, bool isActive, string managerID,
            string createdBy = "", DateTime createdAt = default, string updatedBy = "", DateTime updatedAt = default,
            string branchCode = "", string city = "", string region = "", string country = "",
            string parentBranchID = "", string taxRegistrationNumber = "", decimal defaultVatPercent = 0m,
            string currencyCode = "", string receiptHeader = "", string receiptFooter = "",
            DateTime? openingDate = null, DateTime? closingDate = null,
            TimeSpan? openingTime = null, TimeSpan? closingTime = null,
            int terminalCount = 0, string notes = "")
        {
            _branchID = branchID;
            _branchCode = branchCode;
            _branchName = branchName;
            _branchType = branchType;
            _branchAddress = branchAddress;
            _city = city;
            _region = region;
            _country = country;
            _branchZip = branchZip;
            _branchPhone = branchPhone;
            _branchEmail = branchEmail;
            _isActive = isActive;
            _managerID = managerID;
            _parentBranchID = parentBranchID;
            _taxRegistrationNumber = taxRegistrationNumber;
            _defaultVatPercent = defaultVatPercent;
            _currencyCode = currencyCode;
            _receiptHeader = receiptHeader;
            _receiptFooter = receiptFooter;
            _openingDate = openingDate;
            _closingDate = closingDate;
            _openingTime = openingTime;
            _closingTime = closingTime;
            _terminalCount = terminalCount;
            _notes = notes;
            _createdBy = createdBy;
            _createdAt = createdAt;
            _updatedBy = updatedBy;
            _updatedAt = updatedAt;
        }

        public string BranchID
        {
            get { return _branchID; }
            set { _branchID = value; }
        }
        public string BranchCode
        {
            get { return _branchCode; }
            set { _branchCode = value; }
        }
        public string BranchName
        {
            get { return _branchName; }
            set { _branchName = value; }
        }
        public string BranchType
        {
            get { return _branchType; }
            set { _branchType = value; }
        }
        public string BranchAddress
        {
            get { return _branchAddress; }
            set { _branchAddress = value; }
        }
        public string City
        {
            get { return _city; }
            set { _city = value; }
        }
        public string Region
        {
            get { return _region; }
            set { _region = value; }
        }
        public string Country
        {
            get { return _country; }
            set { _country = value; }
        }
        public string BranchZip
        {
            get { return _branchZip; }
            set { _branchZip = value; }
        }
        public string BranchPhone
        {
            get { return _branchPhone; }
            set { _branchPhone = value; }
        }
        public string BranchEmail
        {
            get { return _branchEmail; }
            set { _branchEmail = value; }
        }
        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }
        public string ManagerID
        {
            get { return _managerID; }
            set { _managerID = value; }
        }
        public string ParentBranchID
        {
            get { return _parentBranchID; }
            set { _parentBranchID = value; }
        }
        public string TaxRegistrationNumber
        {
            get { return _taxRegistrationNumber; }
            set { _taxRegistrationNumber = value; }
        }
        public decimal DefaultVatPercent
        {
            get { return _defaultVatPercent; }
            set { _defaultVatPercent = value; }
        }
        public string CurrencyCode
        {
            get { return _currencyCode; }
            set { _currencyCode = value; }
        }
        public string ReceiptHeader
        {
            get { return _receiptHeader; }
            set { _receiptHeader = value; }
        }
        public string ReceiptFooter
        {
            get { return _receiptFooter; }
            set { _receiptFooter = value; }
        }
        public DateTime? OpeningDate
        {
            get { return _openingDate; }
            set { _openingDate = value; }
        }
        public DateTime? ClosingDate
        {
            get { return _closingDate; }
            set { _closingDate = value; }
        }
        public TimeSpan? OpeningTime
        {
            get { return _openingTime; }
            set { _openingTime = value; }
        }
        public TimeSpan? ClosingTime
        {
            get { return _closingTime; }
            set { _closingTime = value; }
        }
        public int TerminalCount
        {
            get { return _terminalCount; }
            set { _terminalCount = value; }
        }
        public string Notes
        {
            get { return _notes; }
            set { _notes = value; }
        }
        public string CreatedBy
        {
            get { return _createdBy; }
            set { _createdBy = value; }
        }
        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }
        public string UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }
        public DateTime UpdatedAt
        {
            get { return _updatedAt; }
            set { _updatedAt = value; }
        }
    }
}
