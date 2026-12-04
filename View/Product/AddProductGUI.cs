using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Product
{
    public partial class AddProductGUI : Form
    {
        private bool _isBindingLookups;
        private bool _isResettingForm;
        private readonly System.Windows.Forms.Timer _productIdTimer;
        private readonly System.Windows.Forms.Timer _skuTimer;
        private readonly System.Windows.Forms.Timer _barcodeTimer;

        private sealed class BrandComboItem
        {
            public string BrandID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public AddProductGUI()
        {
            InitializeComponent();
            AttachMouseWheelGuards();

            _productIdTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _productIdTimer.Tick += (_, _) => CheckProductID();

            _skuTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _skuTimer.Tick += (_, _) => CheckSKU();

            _barcodeTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _barcodeTimer.Tick += (_, _) => CheckBarcode();

            Load += AddProductGUI_Load;
            GenerateProductIDbutton.Click += (_, _) => ProductIDtextBox.Text = ProductIDGenarator.GenerateProductID();
            GenerateSKUbutton.Click += (_, _) => GenerateSuggestedSKU();
            ManageMetaButton.Click += ManageMetaButton_Click;
            BrowseImagebutton.Click += BrowseImagebutton_Click;
            ClearImagebutton.Click += (_, _) => ClearProductImage();

            ProductIDtextBox.TextChanged += (_, _) => { if (!_isResettingForm) { _productIdTimer.Stop(); _productIdTimer.Start(); } };
            SKUtextBox.TextChanged += (_, _) => { if (!_isResettingForm) { _skuTimer.Stop(); _skuTimer.Start(); } };
            BarcodetextBox.TextChanged += (_, _) => { if (!_isResettingForm) { _barcodeTimer.Stop(); _barcodeTimer.Start(); } };

            CategorycomboBox.SelectedIndexChanged += CategorycomboBox_SelectedIndexChanged;
            IsWeightedItemcheckBox.CheckedChanged += (_, _) =>
            {
                if (IsWeightedItemcheckBox.Checked)
                    AllowDecimalQuantitycheckBox.Checked = true;
                AllowDecimalQuantitycheckBox.Enabled = !IsWeightedItemcheckBox.Checked;
            };
            IsAgeRestrictedcheckBox.CheckedChanged += (_, _) => MinAgenumericUpDown.Enabled = IsAgeRestrictedcheckBox.Checked;
            AllowDiscountcheckBox.CheckedChanged += (_, _) => MaxDiscountnumericUpDown.Enabled = AllowDiscountcheckBox.Checked;

            LastPurchaseCostnumericUpDown.ValueChanged += (_, _) => UpdateMarginPreview();
            AverageCostnumericUpDown.ValueChanged += (_, _) => UpdateMarginPreview();
            SellingPricenumericUpDown.ValueChanged += (_, _) => UpdateMarginPreview();
            VatPercentnumericUpDown.ValueChanged += (_, _) => UpdateMarginPreview();
            TaxCategorycomboBox.SelectedIndexChanged += (_, _) => UpdateMarginPreview();
            IsTaxInclusivecheckBox.CheckedChanged += (_, _) => UpdateMarginPreview();

            Savebutton.Click += Savebutton_Click;
            Clearbutton.Click += (_, _) => { LoadLookupData(); ResetDefaults(); };
            Cancelbutton.Click += (_, _) => Close();
            FormClosed += (_, _) =>
            {
                _productIdTimer.Dispose();
                _skuTimer.Dispose();
                _barcodeTimer.Dispose();
            };
        }

        private void AttachMouseWheelGuards()
        {
            foreach (Control ctrl in new Control[]
            {
                CategorycomboBox, BrandcomboBox, ProductTypecomboBox, BaseUnitcomboBox,
                StorageTypecomboBox, ShelfLifeDaysnumericUpDown, LastPurchaseCostnumericUpDown,
                AverageCostnumericUpDown, SellingPricenumericUpDown, MRPnumericUpDown,
                MinSellingPricenumericUpDown, WholesalePricenumericUpDown, TaxCategorycomboBox,
                VatPercentnumericUpDown, MaxDiscountnumericUpDown, ReorderLevelnumericUpDown,
                ReorderQtynumericUpDown, MinStocknumericUpDown, MaxStocknumericUpDown,
                ReturnWindownumericUpDown, StatuscomboBox, MinAgenumericUpDown
            })
            {
                ctrl.MouseWheel += (_, e) =>
                {
                    if (ctrl is ComboBox cb && cb.DroppedDown) return;
                    if (e is HandledMouseEventArgs h) h.Handled = true;
                    if (mainScrollPanel.VerticalScroll.Visible)
                    {
                        int cur = -mainScrollPanel.AutoScrollPosition.Y;
                        int next = Math.Clamp(cur - e.Delta / 3, 0, mainScrollPanel.VerticalScroll.Maximum);
                        mainScrollPanel.AutoScrollPosition = new Point(-mainScrollPanel.AutoScrollPosition.X, next);
                    }
                };
            }
        }

        private void AddProductGUI_Load(object? sender, EventArgs e)
        {
            ProductController.EnsureTablesCreated();
            LoadLookupData();
            ResetDefaults();
        }

        private void LoadLookupData()
        {
            _isBindingLookups = true;
            try
            {
                string? prevCatId = (CategorycomboBox.SelectedItem as Category)?.CategoryID;
                List<Category> cats = CategoryController.GetAllCategories(activeOnly: true);
                CategorycomboBox.DataSource = null;
                CategorycomboBox.DisplayMember = nameof(Category.CategoryName);
                CategorycomboBox.ValueMember = nameof(Category.CategoryID);
                CategorycomboBox.DataSource = cats;
                if (!string.IsNullOrWhiteSpace(prevCatId))
                    CategorycomboBox.SelectedValue = prevCatId;
                else
                    CategorycomboBox.SelectedIndex = cats.Count > 0 ? 0 : -1;

                string? prevBrandId = (BrandcomboBox.SelectedItem as BrandComboItem)?.BrandID;
                var brandItems = new List<BrandComboItem> { new() { BrandID = string.Empty, DisplayText = "(No Brand / Unbranded)" } };
                foreach (Brand b in BrandController.GetAllBrands(activeOnly: true))
                    brandItems.Add(new BrandComboItem { BrandID = b.BrandID, DisplayText = b.BrandName });

                BrandcomboBox.DataSource = null;
                BrandcomboBox.DisplayMember = nameof(BrandComboItem.DisplayText);
                BrandcomboBox.ValueMember = nameof(BrandComboItem.BrandID);
                BrandcomboBox.DataSource = brandItems;
                int bIdx = string.IsNullOrWhiteSpace(prevBrandId)
                    ? 0
                    : brandItems.FindIndex(x => string.Equals(x.BrandID, prevBrandId, StringComparison.OrdinalIgnoreCase));
                BrandcomboBox.SelectedIndex = bIdx >= 0 ? bIdx : 0;
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private void CategorycomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingLookups || CategorycomboBox.SelectedItem is not Category cat)
                return;

            VatPercentnumericUpDown.Value = Math.Clamp(cat.DefaultVatPercent, 0m, 100m);
            StorageTypecomboBox.SelectedItem = StorageTypecomboBox.Items.Cast<string>()
                .FirstOrDefault(s => string.Equals(s, cat.DefaultStorageType, StringComparison.OrdinalIgnoreCase)) ?? "Ambient";
            TrackExpirycheckBox.Checked = cat.DefaultTrackExpiry;
            AllowReturncheckBox.Checked = cat.DefaultAllowReturn;
            ReturnWindownumericUpDown.Value = Math.Clamp(cat.DefaultReturnWindowDays, 0, 365);
        }

        private void ManageMetaButton_Click(object? sender, EventArgs e)
        {
            using var frm = new CategoryBrandManagerGUI();
            frm.ShowDialog(this);
            LoadLookupData();
        }

        private void GenerateSuggestedSKU()
        {
            string prefix = "SKU";
            if (CategorycomboBox.SelectedItem is Category cat && !string.IsNullOrWhiteSpace(cat.CategoryCode))
                prefix = cat.CategoryCode.Trim().ToUpperInvariant();
            string suffix = RandomNumberGenerator.GetInt32(10000, 100000).ToString();
            SKUtextBox.Text = $"{prefix}-{suffix}";
        }

        private void CheckProductID()
        {
            _productIdTimer.Stop();
            string id = ProductIDtextBox.Text.Trim();
            if (string.IsNullOrEmpty(id)) { ProductIDStatuslabel.Text = string.Empty; return; }
            if (!UserController.IsValidID(id)) { SetStatus(ProductIDStatuslabel, "* 2-50 valid chars required.", Color.FromArgb(200, 35, 51)); return; }
            if (ProductController.IsProductIDExists(id)) { SetStatus(ProductIDStatuslabel, "* Product ID already exists.", Color.FromArgb(200, 35, 51)); return; }
            SetStatus(ProductIDStatuslabel, "✓ Product ID available.", Color.FromArgb(20, 120, 60));
        }

        private void CheckSKU()
        {
            _skuTimer.Stop();
            string sku = SKUtextBox.Text.Trim();
            if (string.IsNullOrEmpty(sku)) { SKUStatuslabel.Text = string.Empty; return; }
            if (!ProductController.IsValidSKU(sku)) { SetStatus(SKUStatuslabel, "* SKU must be 2-60 valid chars.", Color.FromArgb(200, 35, 51)); return; }
            if (ProductController.IsSKUExists(sku)) { SetStatus(SKUStatuslabel, "* SKU already exists.", Color.FromArgb(200, 35, 51)); return; }
            SetStatus(SKUStatuslabel, "✓ SKU available.", Color.FromArgb(20, 120, 60));
        }

        private void CheckBarcode()
        {
            _barcodeTimer.Stop();
            string bc = BarcodetextBox.Text.Trim();
            if (string.IsNullOrEmpty(bc)) { BarcodeStatuslabel.Text = string.Empty; return; }
            if (!ProductController.IsValidBarcode(bc)) { SetStatus(BarcodeStatuslabel, "* Barcode must be 3-64 valid chars.", Color.FromArgb(200, 35, 51)); return; }
            if (ProductController.IsBarcodeExists(bc)) { SetStatus(BarcodeStatuslabel, "* Barcode already assigned.", Color.FromArgb(200, 35, 51)); return; }
            SetStatus(BarcodeStatuslabel, "✓ Barcode available.", Color.FromArgb(20, 120, 60));
        }

        private void UpdateMarginPreview()
        {
            decimal cost = AverageCostnumericUpDown.Value > 0m ? AverageCostnumericUpDown.Value : LastPurchaseCostnumericUpDown.Value;
            decimal sell = SellingPricenumericUpDown.Value;
            string taxCat = TaxCategorycomboBox.SelectedItem?.ToString() ?? "Standard VAT";
            decimal vat = (taxCat == "Zero-Rated" || taxCat == "Exempt") ? 0m : VatPercentnumericUpDown.Value;
            decimal netSell = (IsTaxInclusivecheckBox.Checked && vat > 0m) ? sell / (1m + vat / 100m) : sell;
            decimal marginPct = netSell > 0m ? Math.Round(((netSell - cost) / netSell) * 100m, 2) : 0m;
            MarginPreviewlabel.Text = $"Net Selling: {netSell:N2}   |   Gross Margin: {marginPct:N2}%";
            MarginPreviewlabel.ForeColor = marginPct < 0m ? Color.FromArgb(200, 35, 51) : Color.FromArgb(20, 120, 60);
        }

        private void BrowseImagebutton_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Title = "Select Product Image", Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (new FileInfo(dlg.FileName).Length > UserController.MaxPhotoBytes)
            {
                MessageBox.Show("Image cannot exceed 5 MB.", "Image Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var stream = File.OpenRead(dlg.FileName);
            using var img = Image.FromStream(stream);
            ClearProductImage();
            ProductPictureBox.Image = new Bitmap(img);
        }

        private void ClearProductImage()
        {
            Image? prev = ProductPictureBox.Image;
            ProductPictureBox.Image = null;
            prev?.Dispose();
        }

        private void Savebutton_Click(object? sender, EventArgs e)
        {
            ProductNameErrorlabel.Text = string.Empty;
            CategoryErrorlabel.Text = string.Empty;
            PricingErrorlabel.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(ProductNametextBox.Text))
            {
                ProductNameErrorlabel.Text = "* Product Name is required.";
                ProductNametextBox.Focus();
                return;
            }

            if (CategorycomboBox.SelectedItem is not Category selectedCat)
            {
                CategoryErrorlabel.Text = "* Select or create a Category first.";
                CategorycomboBox.Focus();
                return;
            }

            byte[] imgBytes = Array.Empty<byte>();
            if (ProductPictureBox.Image != null)
            {
                using var ms = new MemoryStream();
                ProductPictureBox.Image.Save(ms, ImageFormat.Png);
                imgBytes = ms.ToArray();
            }

            var product = new Models.Product(
                productID: ProductIDtextBox.Text.Trim().ToUpperInvariant(),
                sku: SKUtextBox.Text.Trim().ToUpperInvariant(),
                productName: ProductNametextBox.Text.Trim(),
                categoryID: selectedCat.CategoryID,
                barcode: BarcodetextBox.Text.Trim(),
                shortName: ShortNametextBox.Text.Trim(),
                productImage: imgBytes,
                description: DescriptionrichTextBox.Text.Trim(),
                brandID: (BrandcomboBox.SelectedItem as BrandComboItem)?.BrandID ?? string.Empty,
                productType: ProductTypecomboBox.SelectedItem?.ToString() ?? "Standard",
                baseUnit: BaseUnitcomboBox.SelectedItem?.ToString() ?? "PCS",
                packSizeLabel: PackSizeLabeltextBox.Text.Trim(),
                storageType: StorageTypecomboBox.SelectedItem?.ToString() ?? "Ambient",
                isWeightedItem: IsWeightedItemcheckBox.Checked,
                allowDecimalQuantity: AllowDecimalQuantitycheckBox.Checked,
                trackExpiry: TrackExpirycheckBox.Checked,
                trackBatchLot: TrackBatchLotcheckBox.Checked,
                shelfLifeDays: ShelfLifeDaysnumericUpDown.Value > 0 ? (int)ShelfLifeDaysnumericUpDown.Value : null,
                lastPurchaseCostPrice: LastPurchaseCostnumericUpDown.Value,
                averageCostPrice: AverageCostnumericUpDown.Value > 0m ? AverageCostnumericUpDown.Value : LastPurchaseCostnumericUpDown.Value,
                sellingPrice: SellingPricenumericUpDown.Value,
                mrp: MRPnumericUpDown.Value,
                minSellingPrice: MinSellingPricenumericUpDown.Value,
                wholesalePrice: WholesalePricenumericUpDown.Value,
                taxCategory: TaxCategorycomboBox.SelectedItem?.ToString() ?? "Standard VAT",
                hsCode: HSCodetextBox.Text.Trim(),
                vatPercent: VatPercentnumericUpDown.Value,
                isTaxInclusive: IsTaxInclusivecheckBox.Checked,
                allowDiscount: AllowDiscountcheckBox.Checked,
                maxDiscountPercent: MaxDiscountnumericUpDown.Value,
                allowPriceOverrideAtPOS: AllowPriceOverridecheckBox.Checked,
                defaultSupplierID: DefaultSupplierIDtextBox.Text.Trim().ToUpperInvariant(),
                reorderLevel: ReorderLevelnumericUpDown.Value,
                reorderQuantity: ReorderQtynumericUpDown.Value,
                minStockLevel: MinStocknumericUpDown.Value,
                maxStockLevel: MaxStocknumericUpDown.Value,
                allowReturn: AllowReturncheckBox.Checked,
                returnWindowDays: (int)ReturnWindownumericUpDown.Value,
                status: StatuscomboBox.SelectedItem?.ToString() ?? "Active",
                isActive: IsActivecheckBox.Checked,
                isAvailableForSale: IsAvailableForSalecheckBox.Checked,
                isLoyaltyEligible: IsLoyaltyEligiblecheckBox.Checked,
                isAgeRestricted: IsAgeRestrictedcheckBox.Checked,
                minAgeRequired: IsAgeRestrictedcheckBox.Checked ? (int)MinAgenumericUpDown.Value : null,
                notes: NotesrichTextBox.Text.Trim(),
                createdBy: "System",
                updatedBy: "System");

            if (!ProductController.AddProduct(product, out string err))
            {
                PricingErrorlabel.Text = err;
                MessageBox.Show($"Could not save Product:\n{err}", "Validation / Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Product '{product.ProductName}' ({product.ProductID}) saved successfully.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetDefaults();
        }

        private void ResetDefaults()
        {
            _isResettingForm = true;
            _productIdTimer.Stop();
            _skuTimer.Stop();
            _barcodeTimer.Stop();
            try
            {
                ProductIDStatuslabel.Text = string.Empty;
                SKUStatuslabel.Text = string.Empty;
                BarcodeStatuslabel.Text = string.Empty;
                ProductNameErrorlabel.Text = string.Empty;
                CategoryErrorlabel.Text = string.Empty;
                PricingErrorlabel.Text = string.Empty;

                ProductIDtextBox.Text = ProductIDGenarator.GenerateProductID();
                GenerateSuggestedSKU();
                BarcodetextBox.Clear();
                ProductNametextBox.Clear();
                ShortNametextBox.Clear();
                ClearProductImage();
                DescriptionrichTextBox.Clear();

                ProductTypecomboBox.SelectedItem = "Standard";
                BaseUnitcomboBox.SelectedItem = "PCS";
                PackSizeLabeltextBox.Clear();
                StorageTypecomboBox.SelectedItem = "Ambient";
                ShelfLifeDaysnumericUpDown.Value = 0;
                IsWeightedItemcheckBox.Checked = false;
                AllowDecimalQuantitycheckBox.Enabled = true;
                AllowDecimalQuantitycheckBox.Checked = false;
                TrackExpirycheckBox.Checked = false;
                TrackBatchLotcheckBox.Checked = false;

                LastPurchaseCostnumericUpDown.Value = 0m;
                AverageCostnumericUpDown.Value = 0m;
                SellingPricenumericUpDown.Value = 0m;
                MRPnumericUpDown.Value = 0m;
                MinSellingPricenumericUpDown.Value = 0m;
                WholesalePricenumericUpDown.Value = 0m;
                TaxCategorycomboBox.SelectedItem = "Standard VAT";
                HSCodetextBox.Clear();
                VatPercentnumericUpDown.Value = 0m;
                IsTaxInclusivecheckBox.Checked = true;
                AllowDiscountcheckBox.Checked = true;
                MaxDiscountnumericUpDown.Value = 100m;
                AllowPriceOverridecheckBox.Checked = false;

                DefaultSupplierIDtextBox.Clear();
                ReorderLevelnumericUpDown.Value = 0m;
                ReorderQtynumericUpDown.Value = 0m;
                MinStocknumericUpDown.Value = 0m;
                MaxStocknumericUpDown.Value = 0m;
                AllowReturncheckBox.Checked = true;
                ReturnWindownumericUpDown.Value = 7;
                StatuscomboBox.SelectedItem = "Active";
                IsActivecheckBox.Checked = true;
                IsAvailableForSalecheckBox.Checked = true;
                IsLoyaltyEligiblecheckBox.Checked = true;
                IsAgeRestrictedcheckBox.Checked = false;
                MinAgenumericUpDown.Value = 18;
                NotesrichTextBox.Clear();

                if (CategorycomboBox.SelectedItem is Category cat)
                    CategorycomboBox_SelectedIndexChanged(CategorycomboBox, EventArgs.Empty);
                UpdateMarginPreview();
            }
            finally
            {
                _isResettingForm = false;
            }
        }

        private static void SetStatus(Label lbl, string msg, Color color)
        {
            lbl.ForeColor = color;
            lbl.Text = msg;
        }
    }
}
