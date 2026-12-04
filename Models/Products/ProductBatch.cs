using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a specific stock lot/batch within a branch or warehouse,
    /// enabling FEFO (First Expired, First Out) tracking, expiry alerts, and lot recalls.
    /// </summary>
    public class ProductBatch
    {
        private string _batchID = string.Empty;
        private string _productID = string.Empty;
        private string _branchID = string.Empty;
        private string _assignedWarehouseCode = string.Empty;
        private string _batchNumber = string.Empty;
        private string _supplierID = string.Empty;
        private string _purchaseOrderReference = string.Empty;
        private DateTime? _manufactureDate;
        private DateTime? _expiryDate;
        private decimal _initialQuantity;
        private decimal _quantityRemaining;
        private decimal _unitCostPrice;
        private string _batchStatus = "Active";
        private string _notes = string.Empty;

        private string _receivedByUserID = string.Empty;
        private DateTime _receivedAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public ProductBatch() { }

        public ProductBatch(
            string batchID,
            string productID,
            string branchID,
            string batchNumber,
            string assignedWarehouseCode = "",
            string supplierID = "",
            string purchaseOrderReference = "",
            DateTime? manufactureDate = null,
            DateTime? expiryDate = null,
            decimal initialQuantity = 0m,
            decimal quantityRemaining = 0m,
            decimal unitCostPrice = 0m,
            string batchStatus = "Active",
            string notes = "",
            string receivedByUserID = "",
            DateTime receivedAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _batchID = batchID ?? string.Empty;
            _productID = productID ?? string.Empty;
            _branchID = branchID ?? string.Empty;
            _assignedWarehouseCode = assignedWarehouseCode ?? string.Empty;
            _batchNumber = batchNumber ?? string.Empty;
            _supplierID = supplierID ?? string.Empty;
            _purchaseOrderReference = purchaseOrderReference ?? string.Empty;
            _manufactureDate = manufactureDate;
            _expiryDate = expiryDate;
            InitialQuantity = initialQuantity;
            QuantityRemaining = quantityRemaining;
            UnitCostPrice = unitCostPrice;
            BatchStatus = batchStatus;
            _notes = notes ?? string.Empty;
            _receivedByUserID = receivedByUserID ?? string.Empty;
            _receivedAt = receivedAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        public string BatchID
        {
            get => _batchID;
            set => _batchID = value ?? string.Empty;
        }

        public string ProductID
        {
            get => _productID;
            set => _productID = value ?? string.Empty;
        }

        public string BranchID
        {
            get => _branchID;
            set => _branchID = value ?? string.Empty;
        }

        public string AssignedWarehouseCode
        {
            get => _assignedWarehouseCode;
            set => _assignedWarehouseCode = value ?? string.Empty;
        }

        public string BatchNumber
        {
            get => _batchNumber;
            set => _batchNumber = value ?? string.Empty;
        }

        public string SupplierID
        {
            get => _supplierID;
            set => _supplierID = value ?? string.Empty;
        }

        public string PurchaseOrderReference
        {
            get => _purchaseOrderReference;
            set => _purchaseOrderReference = value ?? string.Empty;
        }

        public DateTime? ManufactureDate
        {
            get => _manufactureDate;
            set => _manufactureDate = value;
        }

        public DateTime? ExpiryDate
        {
            get => _expiryDate;
            set => _expiryDate = value;
        }

        public decimal InitialQuantity
        {
            get => _initialQuantity;
            set => _initialQuantity = value < 0m ? 0m : value;
        }

        public decimal QuantityRemaining
        {
            get => _quantityRemaining;
            set => _quantityRemaining = value < 0m ? 0m : value;
        }

        public decimal UnitCostPrice
        {
            get => _unitCostPrice;
            set => _unitCostPrice = value < 0m ? 0m : value;
        }

        public string BatchStatus
        {
            get => _batchStatus;
            set => _batchStatus = string.IsNullOrWhiteSpace(value) ? "Active" : value.Trim();
        }

        public string Notes
        {
            get => _notes;
            set => _notes = value ?? string.Empty;
        }

        public string ReceivedByUserID
        {
            get => _receivedByUserID;
            set => _receivedByUserID = value ?? string.Empty;
        }

        public DateTime ReceivedAt
        {
            get => _receivedAt;
            set => _receivedAt = value;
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

        public bool IsExpired(DateTime? asOf = null) =>
            _expiryDate.HasValue && (asOf ?? DateTime.Today).Date >= _expiryDate.Value.Date;

        public int? DaysUntilExpiry(DateTime? asOf = null) =>
            _expiryDate.HasValue
                ? (_expiryDate.Value.Date - (asOf ?? DateTime.Today).Date).Days
                : null;
    }
}
