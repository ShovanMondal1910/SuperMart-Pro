using System;

namespace SuperMart_Pro.Models
{
    /// <summary>
    /// Represents a product brand / manufacturer in the catalog.
    /// </summary>
    public class Brand
    {
        private string _brandID = string.Empty;
        private string _brandCode = string.Empty;
        private string _brandName = string.Empty;
        private string _manufacturerName = string.Empty;
        private string _countryOfOrigin = string.Empty;
        private string _website = string.Empty;
        private byte[] _logo = Array.Empty<byte>();
        private string _description = string.Empty;
        private bool _isActive = true;

        private string _createdBy = string.Empty;
        private DateTime _createdAt;
        private string _updatedBy = string.Empty;
        private DateTime _updatedAt;

        public Brand() { }

        public Brand(
            string brandID,
            string brandName,
            string brandCode = "",
            string manufacturerName = "",
            string countryOfOrigin = "",
            string website = "",
            byte[]? logo = null,
            string description = "",
            bool isActive = true,
            string createdBy = "",
            DateTime createdAt = default,
            string updatedBy = "",
            DateTime updatedAt = default)
        {
            _brandID = brandID ?? string.Empty;
            _brandCode = brandCode ?? string.Empty;
            _brandName = brandName ?? string.Empty;
            _manufacturerName = manufacturerName ?? string.Empty;
            _countryOfOrigin = countryOfOrigin ?? string.Empty;
            _website = website ?? string.Empty;
            _logo = logo ?? Array.Empty<byte>();
            _description = description ?? string.Empty;
            _isActive = isActive;
            _createdBy = createdBy ?? string.Empty;
            _createdAt = createdAt;
            _updatedBy = updatedBy ?? string.Empty;
            _updatedAt = updatedAt;
        }

        public string BrandID
        {
            get => _brandID;
            set => _brandID = value ?? string.Empty;
        }

        public string BrandCode
        {
            get => _brandCode;
            set => _brandCode = value ?? string.Empty;
        }

        public string BrandName
        {
            get => _brandName;
            set => _brandName = value ?? string.Empty;
        }

        public string ManufacturerName
        {
            get => _manufacturerName;
            set => _manufacturerName = value ?? string.Empty;
        }

        public string CountryOfOrigin
        {
            get => _countryOfOrigin;
            set => _countryOfOrigin = value ?? string.Empty;
        }

        public string Website
        {
            get => _website;
            set => _website = value ?? string.Empty;
        }

        public byte[] Logo
        {
            get => _logo;
            set => _logo = value ?? Array.Empty<byte>();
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

        public override string ToString() =>
            string.IsNullOrWhiteSpace(_brandCode)
                ? _brandName
                : $"{_brandName} ({_brandCode})";
    }
}
