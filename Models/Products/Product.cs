using System;
using System.Collections.Generic;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a master product SKU in the SuperMart Pro catalog, covering identity,
    /// POS barcode scanning, category/brand classification, storage & perishable rules,
    /// cost/retail/tax pricing, inventory reorder policy, and compliance metadata.
    /// Per-branch quantities live in <see cref="BranchProductInventory"/> and expiry lots in <see cref="ProductBatch"/>.
    /// </summary>
    public class Product
    {
        // A. Identity & POS Scanning
        private string _productID = string.Empty;
        private string _sku = string.Empty;
        private string _barcode = string.Empty;
        private string _productName = string.Empty;
        private string _shortName = string.Empty;
        private byte[] _productImage = Array.Empty<byte>();
        private string _description = string.Empty;

        // B. Classification, Unit & Perishable / Storage Rules
        private string _categoryID = string.Empty;
        private string _brandID = string.Empty;
        private Category? _assignedCategory;
        private Brand? _assignedBrand;
        private string _productType = "Standard";
        private string _baseUnit = "PCS";
        private string _packSizeLabel = string.Empty;
        private string _storageType = "Ambient";
        private bool _isWeightedItem;
        private bool _allowDecimalQuantity;
        private bool _trackExpiry;
        private bool _trackBatchLot;
        private int? _shelfLifeDays;

        // C. Pricing, Margin, Costing & Tax
        private decimal _lastPurchaseCostPrice;
        private decimal _averageCostPrice;
        private decimal _sellingPrice;
        private decimal _mrp;
        private decimal _minSellingPrice;
        private decimal _wholesalePrice;
        private string _taxCategory = "Standard VAT";
        private string _hsCode = string.Empty;
        private decimal _vatPercent;
        private bool _isTaxInclusive = true;
        private bool _allowDiscount = true;
        private decimal _maxDiscountPercent = 100m;
        private bool _allowPriceOverrideAtPOS;

        // D. Reorder Policy, Supplier & Return Rules
        private string _defaultSupplierID = string.Empty;
        private decimal _reorderLevel;
        private decimal _reorderQuantity;
        private decimal _minStockLevel;
        private decimal _maxStockLevel;
        private bool _allowReturn = true;
        private int _returnWindowDays = 7;

        // E. Lifecycle, Loyalty, Compliance & Audit
        private string _status = "Active";
        private bool _isActive = true;
        private bool _isAvailableForSale = true;
        private bool _isLoyaltyEligible = true;
        private bool _isAgeRestricted;
        private int? _minAgeRequired;
        private string _notes = string.Empty;
        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        // Navigation collections
        private List<ProductBarcode> _additionalBarcodes = new();
        private List<BranchProductInventory> _branchInventories = new();
        private List<ProductBatch> _batches = new();

        public Product() { }

        public Product(
            string productID,
            string sku,
            string productName,
            string categoryID,
            string barcode = "",
            string shortName = "",
            byte[]? productImage = null,
            string description = "",
            string brandID = "",
            string productType = "Standard",
            string baseUnit = "PCS",
            string packSizeLabel = "",
            string storageType = "Ambient",
            bool isWeightedItem = false,
            bool allowDecimalQuantity = false,
            bool trackExpiry = false,
            bool trackBatchLot = false,
            int? shelfLifeDays = null,
            decimal lastPurchaseCostPrice = 0m,
            decimal averageCostPrice = 0m,
            decimal sellingPrice = 0m,
            decimal mrp = 0m,
            decimal minSellingPrice = 0m,
            decimal wholesalePrice = 0m,
            string taxCategory = "Standard VAT",
            string hsCode = "",
            decimal vatPercent = 0m,
            bool isTaxInclusive = true,
            bool allowDiscount = true,
            decimal maxDiscountPercent = 100m,
            bool allowPriceOverrideAtPOS = false,
            string defaultSupplierID = "",
            decimal reorderLevel = 0m,
            decimal reorderQuantity = 0m,
            decimal minStockLevel = 0m,
            decimal maxStockLevel = 0m,
            bool allowReturn = true,
            int returnWindowDays = 7,
            string status = "Active",
            bool isActive = true,
            bool isAvailableForSale = true,
            bool isLoyaltyEligible = true,
            bool isAgeRestricted = false,
            int? minAgeRequired = null,
            string notes = "",
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default,
            Category? assignedCategory = null,
            Brand? assignedBrand = null)
        {
            _productID = productID ?? string.Empty;
            _sku = sku ?? string.Empty;
            _barcode = barcode ?? string.Empty;
            _productName = productName ?? string.Empty;
            _shortName = shortName ?? string.Empty;
            _productImage = productImage ?? Array.Empty<byte>();
            _description = description ?? string.Empty;

            _categoryID = categoryID ?? string.Empty;
            _brandID = brandID ?? string.Empty;
            ProductType = productType;
            BaseUnit = baseUnit;
            _packSizeLabel = packSizeLabel ?? string.Empty;
            StorageType = storageType;
            _isWeightedItem = isWeightedItem;
            _allowDecimalQuantity = allowDecimalQuantity || isWeightedItem;
            _trackExpiry = trackExpiry;
            _trackBatchLot = trackBatchLot;
            ShelfLifeDays = shelfLifeDays;

            LastPurchaseCostPrice = lastPurchaseCostPrice;
            AverageCostPrice = averageCostPrice;
            SellingPrice = sellingPrice;
            MRP = mrp;
            MinSellingPrice = minSellingPrice;
            WholesalePrice = wholesalePrice;
            TaxCategory = taxCategory;
            _hsCode = hsCode ?? string.Empty;
            VatPercent = vatPercent;
            _isTaxInclusive = isTaxInclusive;
            _allowDiscount = allowDiscount;
            MaxDiscountPercent = maxDiscountPercent;
            _allowPriceOverrideAtPOS = allowPriceOverrideAtPOS;

            _defaultSupplierID = defaultSupplierID ?? string.Empty;
            ReorderLevel = reorderLevel;
            ReorderQuantity = reorderQuantity;
            MinStockLevel = minStockLevel;
            MaxStockLevel = maxStockLevel;
            _allowReturn = allowReturn;
            ReturnWindowDays = returnWindowDays;

            Status = status;
            _isActive = isActive;
            _isAvailableForSale = isAvailableForSale;
            _isLoyaltyEligible = isLoyaltyEligible;
            _isAgeRestricted = isAgeRestricted;
            MinAgeRequired = minAgeRequired;
            _notes = notes ?? string.Empty;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;

            if (assignedCategory != null)
                ApplyCategory(assignedCategory, inheritDefaults: false);
            if (assignedBrand != null)
                AssignedBrand = assignedBrand;
        }

        // Identity & POS Properties
        public string ProductID
        {
            get => _productID;
            set => _productID = value ?? string.Empty;
        }

        public string SKU
        {
            get => _sku;
            set => _sku = value ?? string.Empty;
        }

        public string Barcode
        {
            get => _barcode;
            set => _barcode = value ?? string.Empty;
        }

        public string ProductName
        {
            get => _productName;
            set => _productName = value ?? string.Empty;
        }

        public string ShortName
        {
            get => _shortName;
            set => _shortName = value ?? string.Empty;
        }

        public byte[] ProductImage
        {
            get => _productImage;
            set => _productImage = value ?? Array.Empty<byte>();
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        // Classification & Storage Properties
        public string CategoryID
        {
            get => _categoryID;
            set => _categoryID = value ?? string.Empty;
        }

        public string BrandID
        {
            get => _brandID;
            set => _brandID = value ?? string.Empty;
        }

        public Category? AssignedCategory
        {
            get => _assignedCategory;
            set
            {
                _assignedCategory = value;
                if (value != null && !string.IsNullOrWhiteSpace(value.CategoryID))
                    _categoryID = value.CategoryID;
            }
        }

        public Brand? AssignedBrand
        {
            get => _assignedBrand;
            set
            {
                _assignedBrand = value;
                if (value != null && !string.IsNullOrWhiteSpace(value.BrandID))
                    _brandID = value.BrandID;
            }
        }

        public string ProductType
        {
            get => _productType;
            set => _productType = string.IsNullOrWhiteSpace(value) ? "Standard" : value.Trim();
        }

        public string BaseUnit
        {
            get => _baseUnit;
            set => _baseUnit = string.IsNullOrWhiteSpace(value) ? "PCS" : value.Trim().ToUpperInvariant();
        }

        public string PackSizeLabel
        {
            get => _packSizeLabel;
            set => _packSizeLabel = value ?? string.Empty;
        }

        public string StorageType
        {
            get => _storageType;
            set => _storageType = string.IsNullOrWhiteSpace(value) ? "Ambient" : value.Trim();
        }

        public bool IsWeightedItem
        {
            get => _isWeightedItem;
            set
            {
                _isWeightedItem = value;
                if (value) _allowDecimalQuantity = true;
            }
        }

        public bool AllowDecimalQuantity
        {
            get => _allowDecimalQuantity;
            set => _allowDecimalQuantity = value || _isWeightedItem;
        }

        public bool TrackExpiry
        {
            get => _trackExpiry;
            set => _trackExpiry = value;
        }

        public bool TrackBatchLot
        {
            get => _trackBatchLot;
            set => _trackBatchLot = value;
        }

        public int? ShelfLifeDays
        {
            get => _shelfLifeDays;
            set => _shelfLifeDays = value.HasValue && value.Value < 0 ? 0 : value;
        }

        // Pricing, Costing & Tax Properties
        public decimal LastPurchaseCostPrice
        {
            get => _lastPurchaseCostPrice;
            set => _lastPurchaseCostPrice = value < 0m ? 0m : value;
        }

        public decimal AverageCostPrice
        {
            get => _averageCostPrice;
            set => _averageCostPrice = value < 0m ? 0m : value;
        }

        public decimal SellingPrice
        {
            get => _sellingPrice;
            set => _sellingPrice = value < 0m ? 0m : value;
        }

        public decimal MRP
        {
            get => _mrp;
            set => _mrp = value < 0m ? 0m : value;
        }

        public decimal MinSellingPrice
        {
            get => _minSellingPrice;
            set => _minSellingPrice = value < 0m ? 0m : value;
        }

        public decimal WholesalePrice
        {
            get => _wholesalePrice;
            set => _wholesalePrice = value < 0m ? 0m : value;
        }

        public string TaxCategory
        {
            get => _taxCategory;
            set => _taxCategory = string.IsNullOrWhiteSpace(value) ? "Standard VAT" : value.Trim();
        }

        public string HSCode
        {
            get => _hsCode;
            set => _hsCode = value ?? string.Empty;
        }

        public decimal VatPercent
        {
            get => _vatPercent;
            set => _vatPercent = value < 0m ? 0m : (value > 100m ? 100m : value);
        }

        public bool IsTaxInclusive
        {
            get => _isTaxInclusive;
            set => _isTaxInclusive = value;
        }

        public bool AllowDiscount
        {
            get => _allowDiscount;
            set => _allowDiscount = value;
        }

        public decimal MaxDiscountPercent
        {
            get => _maxDiscountPercent;
            set => _maxDiscountPercent = value < 0m ? 0m : (value > 100m ? 100m : value);
        }

        public bool AllowPriceOverrideAtPOS
        {
            get => _allowPriceOverrideAtPOS;
            set => _allowPriceOverrideAtPOS = value;
        }

        // Supplier, Stock Policy & Return Properties
        public string DefaultSupplierID
        {
            get => _defaultSupplierID;
            set => _defaultSupplierID = value ?? string.Empty;
        }

        public decimal ReorderLevel
        {
            get => _reorderLevel;
            set => _reorderLevel = value < 0m ? 0m : value;
        }

        public decimal ReorderQuantity
        {
            get => _reorderQuantity;
            set => _reorderQuantity = value < 0m ? 0m : value;
        }

        public decimal MinStockLevel
        {
            get => _minStockLevel;
            set => _minStockLevel = value < 0m ? 0m : value;
        }

        public decimal MaxStockLevel
        {
            get => _maxStockLevel;
            set => _maxStockLevel = value < 0m ? 0m : value;
        }

        public bool AllowReturn
        {
            get => _allowReturn;
            set => _allowReturn = value;
        }

        public int ReturnWindowDays
        {
            get => _returnWindowDays;
            set => _returnWindowDays = value < 0 ? 0 : value;
        }

        // Lifecycle & Compliance Properties
        public string Status
        {
            get => _status;
            set => _status = string.IsNullOrWhiteSpace(value) ? "Active" : value.Trim();
        }

        public bool IsActive
        {
            get => _isActive;
            set => _isActive = value;
        }

        public bool IsAvailableForSale
        {
            get => _isAvailableForSale;
            set => _isAvailableForSale = value;
        }

        public bool IsLoyaltyEligible
        {
            get => _isLoyaltyEligible;
            set => _isLoyaltyEligible = value;
        }

        public bool IsAgeRestricted
        {
            get => _isAgeRestricted;
            set => _isAgeRestricted = value;
        }

        public int? MinAgeRequired
        {
            get => _minAgeRequired;
            set => _minAgeRequired = value.HasValue && value.Value < 0 ? 0 : value;
        }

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

        public List<ProductBarcode> AdditionalBarcodes
        {
            get => _additionalBarcodes;
            set => _additionalBarcodes = value ?? new List<ProductBarcode>();
        }

        public List<BranchProductInventory> BranchInventories
        {
            get => _branchInventories;
            set => _branchInventories = value ?? new List<BranchProductInventory>();
        }

        public List<ProductBatch> Batches
        {
            get => _batches;
            set => _batches = value ?? new List<ProductBatch>();
        }

        public void ApplyCategory(Category category, bool inheritDefaults = true)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            _assignedCategory = category;
            if (!string.IsNullOrWhiteSpace(category.CategoryID))
                _categoryID = category.CategoryID;

            if (!inheritDefaults)
                return;

            VatPercent = category.DefaultVatPercent;
            StorageType = category.DefaultStorageType;
            TrackExpiry = category.DefaultTrackExpiry;
            AllowReturn = category.DefaultAllowReturn;
            ReturnWindowDays = category.DefaultReturnWindowDays;
        }

        public decimal GetEffectiveSellingPrice(BranchProductInventory? branchInventory = null)
        {
            if (branchInventory?.BranchSellingPriceOverride is decimal overridePrice && overridePrice > 0m)
                return overridePrice;

            return _sellingPrice;
        }

        public decimal GetEffectiveVatPercent()
        {
            if (string.Equals(_taxCategory, "Zero-Rated", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(_taxCategory, "Exempt", StringComparison.OrdinalIgnoreCase))
            {
                return 0m;
            }

            return _vatPercent;
        }

        public decimal CalculateTaxAmount(decimal unitPrice)
        {
            decimal rate = GetEffectiveVatPercent();
            if (rate <= 0m || unitPrice <= 0m)
                return 0m;

            return _isTaxInclusive
                ? Math.Round(unitPrice - (unitPrice / (1m + rate / 100m)), 2, MidpointRounding.AwayFromZero)
                : Math.Round(unitPrice * (rate / 100m), 2, MidpointRounding.AwayFromZero);
        }

        public decimal CalculateProfitMarginPercent()
        {
            decimal effectiveCost = _averageCostPrice > 0m ? _averageCostPrice : _lastPurchaseCostPrice;
            decimal netPrice = _isTaxInclusive && GetEffectiveVatPercent() > 0m
                ? _sellingPrice / (1m + GetEffectiveVatPercent() / 100m)
                : _sellingPrice;

            if (netPrice <= 0m)
                return 0m;

            return Math.Round(((netPrice - effectiveCost) / netPrice) * 100m, 2, MidpointRounding.AwayFromZero);
        }

        public override string ToString() =>
            string.IsNullOrWhiteSpace(_sku) ? _productName : $"{_productName} [{_sku}]";
    }
}
