using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Tracks per-branch inventory levels, reserved quantities, damaged stock,
    /// aisle/bin shelf locations, and optional branch-specific pricing overrides.
    /// </summary>
    public class BranchProductInventory
    {
        private string _branchInventoryID = string.Empty;
        private string _branchID = string.Empty;
        private string _productID = string.Empty;
        private decimal _stockQuantity;
        private decimal _reservedQuantity;
        private decimal _damagedQuantity;
        private decimal? _branchReorderLevel;
        private decimal? _branchMaxStockLevel;
        private decimal? _branchSellingPriceOverride;
        private string _aisleLocation = string.Empty;
        private string _binCode = string.Empty;
        private bool _isAvailableInBranch = true;
        private DateTime? _lastRestockedAt;
        private DateTime? _lastCountedAt;
        private DateTime? _lastSoldAt;

        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public BranchProductInventory() { }

        public BranchProductInventory(
            string branchInventoryID,
            string branchID,
            string productID,
            decimal stockQuantity = 0m,
            decimal reservedQuantity = 0m,
            decimal damagedQuantity = 0m,
            decimal? branchReorderLevel = null,
            decimal? branchMaxStockLevel = null,
            decimal? branchSellingPriceOverride = null,
            string aisleLocation = "",
            string binCode = "",
            bool isAvailableInBranch = true,
            DateTime? lastRestockedAt = null,
            DateTime? lastCountedAt = null,
            DateTime? lastSoldAt = null,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _branchInventoryID = branchInventoryID ?? string.Empty;
            _branchID = branchID ?? string.Empty;
            _productID = productID ?? string.Empty;
            StockQuantity = stockQuantity;
            ReservedQuantity = reservedQuantity;
            DamagedQuantity = damagedQuantity;
            BranchReorderLevel = branchReorderLevel;
            BranchMaxStockLevel = branchMaxStockLevel;
            BranchSellingPriceOverride = branchSellingPriceOverride;
            _aisleLocation = aisleLocation ?? string.Empty;
            _binCode = binCode ?? string.Empty;
            _isAvailableInBranch = isAvailableInBranch;
            _lastRestockedAt = lastRestockedAt;
            _lastCountedAt = lastCountedAt;
            _lastSoldAt = lastSoldAt;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        public string BranchInventoryID
        {
            get => _branchInventoryID;
            set => _branchInventoryID = value ?? string.Empty;
        }

        public string BranchID
        {
            get => _branchID;
            set => _branchID = value ?? string.Empty;
        }

        public string ProductID
        {
            get => _productID;
            set => _productID = value ?? string.Empty;
        }

        public decimal StockQuantity
        {
            get => _stockQuantity;
            set => _stockQuantity = value < 0m ? 0m : value;
        }

        public decimal ReservedQuantity
        {
            get => _reservedQuantity;
            set => _reservedQuantity = value < 0m ? 0m : value;
        }

        public decimal DamagedQuantity
        {
            get => _damagedQuantity;
            set => _damagedQuantity = value < 0m ? 0m : value;
        }

        public decimal? BranchReorderLevel
        {
            get => _branchReorderLevel;
            set => _branchReorderLevel = value.HasValue && value.Value < 0m ? 0m : value;
        }

        public decimal? BranchMaxStockLevel
        {
            get => _branchMaxStockLevel;
            set => _branchMaxStockLevel = value.HasValue && value.Value < 0m ? 0m : value;
        }

        public decimal? BranchSellingPriceOverride
        {
            get => _branchSellingPriceOverride;
            set => _branchSellingPriceOverride = value.HasValue && value.Value < 0m ? 0m : value;
        }

        public string AisleLocation
        {
            get => _aisleLocation;
            set => _aisleLocation = value ?? string.Empty;
        }

        public string BinCode
        {
            get => _binCode;
            set => _binCode = value ?? string.Empty;
        }

        public bool IsAvailableInBranch
        {
            get => _isAvailableInBranch;
            set => _isAvailableInBranch = value;
        }

        public DateTime? LastRestockedAt
        {
            get => _lastRestockedAt;
            set => _lastRestockedAt = value;
        }

        public DateTime? LastCountedAt
        {
            get => _lastCountedAt;
            set => _lastCountedAt = value;
        }

        public DateTime? LastSoldAt
        {
            get => _lastSoldAt;
            set => _lastSoldAt = value;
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

        public decimal AvailableForSaleQuantity => Math.Max(0m, _stockQuantity - _reservedQuantity);

        public bool IsLowStock(decimal masterReorderLevel)
        {
            decimal threshold = _branchReorderLevel ?? masterReorderLevel;
            return threshold > 0m && AvailableForSaleQuantity <= threshold;
        }
    }
}
