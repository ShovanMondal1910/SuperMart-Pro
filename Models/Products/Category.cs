using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a hierarchical product category (e.g., Beverages -> Soft Drinks)
    /// carrying default VAT, storage, expiry, and return policies for child products.
    /// </summary>
    public class Category
    {
        private string _categoryID = string.Empty;
        private string _categoryCode = string.Empty;
        private string _categoryName = string.Empty;
        private string _parentCategoryID = string.Empty;
        private Category? _parentCategory;
        private decimal _defaultVatPercent;
        private string _defaultStorageType = "Ambient";
        private bool _defaultTrackExpiry;
        private bool _defaultAllowReturn = true;
        private int _defaultReturnWindowDays = 7;
        private int _displayOrder;
        private string _description = string.Empty;
        private bool _isActive = true;

        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public Category() { }

        public Category(
            string categoryID,
            string categoryName,
            string categoryCode = "",
            string parentCategoryID = "",
            decimal defaultVatPercent = 0m,
            string defaultStorageType = "Ambient",
            bool defaultTrackExpiry = false,
            bool defaultAllowReturn = true,
            int defaultReturnWindowDays = 7,
            int displayOrder = 0,
            string description = "",
            bool isActive = true,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default,
            Category? parentCategory = null)
        {
            _categoryID = categoryID ?? string.Empty;
            _categoryCode = categoryCode ?? string.Empty;
            _categoryName = categoryName ?? string.Empty;
            _parentCategoryID = parentCategoryID ?? string.Empty;
            _parentCategory = parentCategory;
            DefaultVatPercent = defaultVatPercent;
            DefaultStorageType = defaultStorageType;
            _defaultTrackExpiry = defaultTrackExpiry;
            _defaultAllowReturn = defaultAllowReturn;
            DefaultReturnWindowDays = defaultReturnWindowDays;
            DisplayOrder = displayOrder;
            _description = description ?? string.Empty;
            _isActive = isActive;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        public string CategoryID
        {
            get => _categoryID;
            set => _categoryID = value ?? string.Empty;
        }

        public string CategoryCode
        {
            get => _categoryCode;
            set => _categoryCode = value ?? string.Empty;
        }

        public string CategoryName
        {
            get => _categoryName;
            set => _categoryName = value ?? string.Empty;
        }

        public string ParentCategoryID
        {
            get => _parentCategoryID;
            set => _parentCategoryID = value ?? string.Empty;
        }

        public Category? ParentCategory
        {
            get => _parentCategory;
            set
            {
                _parentCategory = value;
                if (value != null && !string.IsNullOrWhiteSpace(value.CategoryID))
                    _parentCategoryID = value.CategoryID;
            }
        }

        public decimal DefaultVatPercent
        {
            get => _defaultVatPercent;
            set => _defaultVatPercent = value < 0m ? 0m : (value > 100m ? 100m : value);
        }

        public string DefaultStorageType
        {
            get => _defaultStorageType;
            set => _defaultStorageType = string.IsNullOrWhiteSpace(value) ? "Ambient" : value.Trim();
        }

        public bool DefaultTrackExpiry
        {
            get => _defaultTrackExpiry;
            set => _defaultTrackExpiry = value;
        }

        public bool DefaultAllowReturn
        {
            get => _defaultAllowReturn;
            set => _defaultAllowReturn = value;
        }

        public int DefaultReturnWindowDays
        {
            get => _defaultReturnWindowDays;
            set => _defaultReturnWindowDays = value < 0 ? 0 : value;
        }

        public int DisplayOrder
        {
            get => _displayOrder;
            set => _displayOrder = value < 0 ? 0 : value;
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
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

        public bool IsRootCategory => string.IsNullOrWhiteSpace(_parentCategoryID);

        public override string ToString() =>
            string.IsNullOrWhiteSpace(_categoryCode)
                ? _categoryName
                : $"{_categoryName} ({_categoryCode})";
    }
}
