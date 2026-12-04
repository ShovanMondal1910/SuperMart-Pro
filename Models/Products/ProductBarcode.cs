using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents additional or pack-level barcodes linked to a master product
    /// (e.g., supplier EAN changes, 6-pack sleeve, or 24-unit carton multipliers).
    /// </summary>
    public class ProductBarcode
    {
        private string _productBarcodeID = string.Empty;
        private string _productID = string.Empty;
        private string _barcode = string.Empty;
        private string _barcodeType = "EAN-13";
        private string _packUnitName = "PCS";
        private decimal _unitMultiplier = 1m;
        private decimal? _packSellingPriceOverride;
        private bool _isPrimary;
        private bool _isActive = true;

        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public ProductBarcode() { }

        public ProductBarcode(
            string productBarcodeID,
            string productID,
            string barcode,
            string barcodeType = "EAN-13",
            string packUnitName = "PCS",
            decimal unitMultiplier = 1m,
            decimal? packSellingPriceOverride = null,
            bool isPrimary = false,
            bool isActive = true,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _productBarcodeID = productBarcodeID ?? string.Empty;
            _productID = productID ?? string.Empty;
            _barcode = barcode ?? string.Empty;
            BarcodeType = barcodeType;
            PackUnitName = packUnitName;
            UnitMultiplier = unitMultiplier;
            PackSellingPriceOverride = packSellingPriceOverride;
            _isPrimary = isPrimary;
            _isActive = isActive;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        public string ProductBarcodeID
        {
            get => _productBarcodeID;
            set => _productBarcodeID = value ?? string.Empty;
        }

        public string ProductID
        {
            get => _productID;
            set => _productID = value ?? string.Empty;
        }

        public string Barcode
        {
            get => _barcode;
            set => _barcode = value ?? string.Empty;
        }

        public string BarcodeType
        {
            get => _barcodeType;
            set => _barcodeType = string.IsNullOrWhiteSpace(value) ? "EAN-13" : value.Trim();
        }

        public string PackUnitName
        {
            get => _packUnitName;
            set => _packUnitName = string.IsNullOrWhiteSpace(value) ? "PCS" : value.Trim().ToUpperInvariant();
        }

        public decimal UnitMultiplier
        {
            get => _unitMultiplier;
            set => _unitMultiplier = value <= 0m ? 1m : value;
        }

        public decimal? PackSellingPriceOverride
        {
            get => _packSellingPriceOverride;
            set => _packSellingPriceOverride = value.HasValue && value.Value < 0m ? 0m : value;
        }

        public bool IsPrimary
        {
            get => _isPrimary;
            set => _isPrimary = value;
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
