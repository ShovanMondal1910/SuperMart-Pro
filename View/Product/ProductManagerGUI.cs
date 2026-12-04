using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Product
{
    public partial class ProductManagerGUI : Form
    {
        private List<Models.Product> _products = new();
        private Models.Product? _selectedProduct;
        private List<ProductBarcode> _currentBarcodes = new();

        private sealed class BrandItem
        {
            public string BrandID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class BranchItem
        {
            public string BranchID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public ProductManagerGUI()
        {
            InitializeComponent();
            Load += ProductManagerGUI_Load;

            AddNewbutton.Click += (_, _) => { using var f = new AddProductGUI(); f.ShowDialog(this); RefreshAll(); };
            CategoryBrandbutton.Click += (_, _) => { using var f = new CategoryBrandManagerGUI(); f.ShowDialog(this); RefreshAll(); };
            Reloadbutton.Click += (_, _) => RefreshAll();

            Searchbutton.Click += (_, _) => LoadDirectory(SearchtextBox.Text);
            ClearSearchbutton.Click += (_, _) => { SearchtextBox.Clear(); LoadDirectory(); };
            ActiveOnlycheckBox.CheckedChanged += (_, _) => LoadDirectory(SearchtextBox.Text);
            SearchtextBox.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadDirectory(SearchtextBox.Text); } };
            ProductDataGridView.SelectionChanged += ProductDataGridView_SelectionChanged;

            SaveProductbutton.Click += SaveProductbutton_Click;
            DeleteProductbutton.Click += DeleteProductbutton_Click;

            BranchcomboBox.SelectedIndexChanged += (_, _) => BindSelectedBranchSettings();
            SaveBranchSettingsbutton.Click += SaveBranchSettingsbutton_Click;
            ReceiveBatchbutton.Click += ReceiveBatchbutton_Click;
            RecordAdjustmentbutton.Click += RecordAdjustmentbutton_Click;

            AddBarcodebutton.Click += AddBarcodebutton_Click;
            RemoveBarcodebutton.Click += RemoveBarcodebutton_Click;
            SaveBarcodesbutton.Click += SaveBarcodesbutton_Click;
        }

        private void ProductManagerGUI_Load(object? sender, EventArgs e)
        {
            ProductController.EnsureTablesCreated();
            InventoryController.EnsureTablesCreated();

            if (ExtraBarcodeTypecomboBox.Items.Count > 0) ExtraBarcodeTypecomboBox.SelectedIndex = 0;
            if (MovementTypecomboBox.Items.Count > 0) MovementTypecomboBox.SelectedIndex = 0;
            MfgDatedateTimePicker.Checked = false;
            ExpDatedateTimePicker.Checked = false;

            RefreshAll();
        }

        private void RefreshAll()
        {
            string? selectedId = _selectedProduct?.ProductID;
            LoadLookups();
            LoadDirectory(SearchtextBox.Text, selectedId);
        }

        private void LoadLookups()
        {
            CategorycomboBox.DataSource = null;
            CategorycomboBox.DisplayMember = nameof(Category.CategoryName);
            CategorycomboBox.ValueMember = nameof(Category.CategoryID);
            CategorycomboBox.DataSource = CategoryController.GetAllCategories();

            var brandItems = new List<BrandItem> { new() { BrandID = string.Empty, DisplayText = "(No Brand)" } };
            foreach (Brand b in BrandController.GetAllBrands())
                brandItems.Add(new BrandItem { BrandID = b.BrandID, DisplayText = b.BrandName });
            BrandcomboBox.DataSource = null;
            BrandcomboBox.DisplayMember = nameof(BrandItem.DisplayText);
            BrandcomboBox.ValueMember = nameof(BrandItem.BrandID);
            BrandcomboBox.DataSource = brandItems;

            var branches = BranchController.GetAllBranches()
                .Where(b => b.IsActive)
                .Select(b => new BranchItem { BranchID = b.BranchID, DisplayText = $"{b.BranchName} ({b.BranchID})" })
                .ToList();
            BranchcomboBox.DataSource = null;
            BranchcomboBox.DisplayMember = nameof(BranchItem.DisplayText);
            BranchcomboBox.ValueMember = nameof(BranchItem.BranchID);
            BranchcomboBox.DataSource = branches;
        }

        private void LoadDirectory(string? keyword = null, string? reselectProductId = null)
        {
            _products = string.IsNullOrWhiteSpace(keyword)
                ? ProductController.GetAllProducts(ActiveOnlycheckBox.Checked)
                : ProductController.SearchProducts(keyword.Trim(), ActiveOnlycheckBox.Checked);

            ProductDataGridView.AutoGenerateColumns = false;
            ProductDataGridView.DataSource = null;
            ProductDataGridView.DataSource = _products;

            int active = _products.Count(p => p.IsActive);
            StatusSummarylabel.Text = $"{_products.Count} product(s) loaded ({active} active).";

            if (_products.Count == 0)
            {
                _selectedProduct = null;
                SelectedProductTitlelabel.Text = "No products found";
                SaveProductbutton.Enabled = false;
                DeleteProductbutton.Enabled = false;
                return;
            }

            int idx = 0;
            if (!string.IsNullOrWhiteSpace(reselectProductId))
            {
                int found = _products.FindIndex(p => string.Equals(p.ProductID, reselectProductId, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) idx = found;
            }

            if (idx < ProductDataGridView.Rows.Count)
            {
                ProductDataGridView.ClearSelection();
                ProductDataGridView.Rows[idx].Selected = true;
                ProductDataGridView.CurrentCell = ProductDataGridView.Rows[idx].Cells[0];
            }
        }

        private void ProductDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (ProductDataGridView.CurrentRow?.DataBoundItem is not Models.Product product)
                return;
            BindSelectedProduct(product);
        }

        private void BindSelectedProduct(Models.Product p)
        {
            _selectedProduct = p;
            SelectedProductTitlelabel.Text = $"{p.ProductName}  [{p.SKU}]  ({p.ProductID})";
            SaveProductbutton.Enabled = true;
            DeleteProductbutton.Enabled = true;

            ProductIDtextBox.Text = p.ProductID;
            SKUtextBox.Text = p.SKU;
            BarcodetextBox.Text = p.Barcode;
            ShortNametextBox.Text = p.ShortName;
            ProductNametextBox.Text = p.ProductName;

            if (CategorycomboBox.DataSource is List<Category> cats)
            {
                int idx = cats.FindIndex(c => string.Equals(c.CategoryID, p.CategoryID, StringComparison.OrdinalIgnoreCase));
                CategorycomboBox.SelectedIndex = idx;
            }

            if (BrandcomboBox.DataSource is List<BrandItem> brands)
            {
                int idx = brands.FindIndex(b => string.Equals(b.BrandID, p.BrandID, StringComparison.OrdinalIgnoreCase));
                BrandcomboBox.SelectedIndex = idx >= 0 ? idx : 0;
            }

            SelectComboText(ProductTypecomboBox, p.ProductType, "Standard");
            SelectComboText(BaseUnitcomboBox, p.BaseUnit, "PCS");
            PackSizeLabeltextBox.Text = p.PackSizeLabel;
            SelectComboText(StorageTypecomboBox, p.StorageType, "Ambient");

            LastCostnumericUpDown.Value = Clamp(LastCostnumericUpDown, p.LastPurchaseCostPrice);
            AvgCostnumericUpDown.Value = Clamp(AvgCostnumericUpDown, p.AverageCostPrice);
            SellingPricenumericUpDown.Value = Clamp(SellingPricenumericUpDown, p.SellingPrice);
            MRPnumericUpDown.Value = Clamp(MRPnumericUpDown, p.MRP);
            MinPricenumericUpDown.Value = Clamp(MinPricenumericUpDown, p.MinSellingPrice);
            WholesalePricenumericUpDown.Value = Clamp(WholesalePricenumericUpDown, p.WholesalePrice);

            SelectComboText(TaxCategorycomboBox, p.TaxCategory, "Standard VAT");
            HSCodetextBox.Text = p.HSCode;
            VatPercentnumericUpDown.Value = Clamp(VatPercentnumericUpDown, p.VatPercent);
            MaxDiscountnumericUpDown.Value = Clamp(MaxDiscountnumericUpDown, p.MaxDiscountPercent);
            ReorderLevelnumericUpDown.Value = Clamp(ReorderLevelnumericUpDown, p.ReorderLevel);
            ReorderQtynumericUpDown.Value = Clamp(ReorderQtynumericUpDown, p.ReorderQuantity);
            SelectComboText(StatuscomboBox, p.Status, "Active");
            DefaultSuppliertextBox.Text = p.DefaultSupplierID;

            IsActivecheckBox.Checked = p.IsActive;
            IsAvailableForSalecheckBox.Checked = p.IsAvailableForSale;
            IsTaxInclusivecheckBox.Checked = p.IsTaxInclusive;
            AllowDiscountcheckBox.Checked = p.AllowDiscount;
            AllowPriceOverridecheckBox.Checked = p.AllowPriceOverrideAtPOS;
            TrackExpirycheckBox.Checked = p.TrackExpiry;
            TrackBatchLotcheckBox.Checked = p.TrackBatchLot;
            IsWeightedcheckBox.Checked = p.IsWeightedItem;
            IsLoyaltyEligiblecheckBox.Checked = p.IsLoyaltyEligible;
            AllowReturncheckBox.Checked = p.AllowReturn;
            NotestextBox.Text = p.Notes;

            RefreshInventoryAndBarcodes();
        }

        private void RefreshInventoryAndBarcodes()
        {
            if (_selectedProduct == null) return;

            var invList = InventoryController.GetBranchInventory(productID: _selectedProduct.ProductID);
            BranchInventoryDataGridView.DataSource = null;
            BranchInventoryDataGridView.DataSource = invList;
            ConfigureGridColumns(BranchInventoryDataGridView, new (string Prop, string Header, float Weight, string? Format)[]
            {
                ("BranchID", "Branch", 70F, null),
                ("StockQuantity", "On Hand", 72F, "N3"),
                ("ReservedQuantity", "Reserved", 72F, "N3"),
                ("AvailableForSaleQuantity", "Available", 76F, "N3"),
                ("BranchReorderLevel", "Reorder Lvl", 78F, "N3"),
                ("BranchSellingPriceOverride", "Price Override", 90F, "N2"),
                ("AisleLocation", "Aisle", 80F, null),
                ("BinCode", "Bin", 65F, null),
                ("IsAvailableInBranch", "Sellable", 62F, null)
            });
            BindSelectedBranchSettings(invList);

            var batches = InventoryController.GetBatches(productID: _selectedProduct.ProductID);
            BatchesDataGridView.DataSource = null;
            BatchesDataGridView.DataSource = batches;
            ConfigureGridColumns(BatchesDataGridView, new (string Prop, string Header, float Weight, string? Format)[]
            {
                ("BatchID", "Batch ID", 82F, null),
                ("BranchID", "Branch", 62F, null),
                ("BatchNumber", "Batch / Lot #", 95F, null),
                ("AssignedWarehouseCode", "Warehouse", 80F, null),
                ("ExpiryDate", "Expiry Date", 82F, "yyyy-MM-dd"),
                ("InitialQuantity", "Initial Qty", 72F, "N3"),
                ("QuantityRemaining", "Remaining", 75F, "N3"),
                ("UnitCostPrice", "Unit Cost", 72F, "N2"),
                ("BatchStatus", "Status", 72F, null)
            });

            _currentBarcodes = ProductController.GetProductBarcodes(_selectedProduct.ProductID);
            RefreshBarcodesGrid();

            var movements = InventoryController.GetStockMovements(productID: _selectedProduct.ProductID);
            MovementsDataGridView.DataSource = null;
            MovementsDataGridView.DataSource = movements;
            ConfigureGridColumns(MovementsDataGridView, new (string Prop, string Header, float Weight, string? Format)[]
            {
                ("MovementAt", "Timestamp", 105F, "yyyy-MM-dd HH:mm"),
                ("BranchID", "Branch", 62F, null),
                ("MovementType", "Type", 100F, null),
                ("QuantityDelta", "Delta", 58F, "+0.###;-0.###;0"),
                ("BalanceAfter", "After", 58F, "N3"),
                ("UnitCostPrice", "Unit Cost", 70F, "N2"),
                ("TotalValueDelta", "Value Impact", 86F, "N2"),
                ("ReferenceNumber", "Reference", 92F, null),
                ("Reason", "Reason", 130F, null)
            });
        }

        private void BindSelectedBranchSettings(List<BranchProductInventory>? cachedList = null)
        {
            if (_selectedProduct == null || BranchcomboBox.SelectedItem is not BranchItem branch)
                return;

            var list = cachedList ?? InventoryController.GetBranchInventory(branchID: branch.BranchID, productID: _selectedProduct.ProductID);
            BranchProductInventory? row = list.FirstOrDefault(x => string.Equals(x.BranchID, branch.BranchID, StringComparison.OrdinalIgnoreCase));

            AisletextBox.Text = row?.AisleLocation ?? string.Empty;
            BinCodetextBox.Text = row?.BinCode ?? string.Empty;
            BranchPriceOverridenumericUpDown.Value = Clamp(BranchPriceOverridenumericUpDown, row?.BranchSellingPriceOverride ?? 0m);
            BranchReordernumericUpDown.Value = Clamp(BranchReordernumericUpDown, row?.BranchReorderLevel ?? 0m);
            BranchAvailablecheckBox.Checked = row?.IsAvailableInBranch ?? true;
        }

        private void SaveProductbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            if (CategorycomboBox.SelectedItem is not Category cat)
            {
                MessageBox.Show("Please select a valid Category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updated = new Models.Product(
                productID: _selectedProduct.ProductID,
                sku: SKUtextBox.Text.Trim().ToUpperInvariant(),
                productName: ProductNametextBox.Text.Trim(),
                categoryID: cat.CategoryID,
                barcode: BarcodetextBox.Text.Trim(),
                shortName: ShortNametextBox.Text.Trim(),
                productImage: _selectedProduct.ProductImage,
                description: _selectedProduct.Description,
                brandID: (BrandcomboBox.SelectedItem as BrandItem)?.BrandID ?? string.Empty,
                productType: ProductTypecomboBox.SelectedItem?.ToString() ?? "Standard",
                baseUnit: BaseUnitcomboBox.SelectedItem?.ToString() ?? "PCS",
                packSizeLabel: PackSizeLabeltextBox.Text.Trim(),
                storageType: StorageTypecomboBox.SelectedItem?.ToString() ?? "Ambient",
                isWeightedItem: IsWeightedcheckBox.Checked,
                allowDecimalQuantity: _selectedProduct.AllowDecimalQuantity || IsWeightedcheckBox.Checked,
                trackExpiry: TrackExpirycheckBox.Checked,
                trackBatchLot: TrackBatchLotcheckBox.Checked,
                shelfLifeDays: _selectedProduct.ShelfLifeDays,
                lastPurchaseCostPrice: LastCostnumericUpDown.Value,
                averageCostPrice: AvgCostnumericUpDown.Value,
                sellingPrice: SellingPricenumericUpDown.Value,
                mrp: MRPnumericUpDown.Value,
                minSellingPrice: MinPricenumericUpDown.Value,
                wholesalePrice: WholesalePricenumericUpDown.Value,
                taxCategory: TaxCategorycomboBox.SelectedItem?.ToString() ?? "Standard VAT",
                hsCode: HSCodetextBox.Text.Trim(),
                vatPercent: VatPercentnumericUpDown.Value,
                isTaxInclusive: IsTaxInclusivecheckBox.Checked,
                allowDiscount: AllowDiscountcheckBox.Checked,
                maxDiscountPercent: MaxDiscountnumericUpDown.Value,
                allowPriceOverrideAtPOS: AllowPriceOverridecheckBox.Checked,
                defaultSupplierID: DefaultSuppliertextBox.Text.Trim().ToUpperInvariant(),
                reorderLevel: ReorderLevelnumericUpDown.Value,
                reorderQuantity: ReorderQtynumericUpDown.Value,
                minStockLevel: _selectedProduct.MinStockLevel,
                maxStockLevel: _selectedProduct.MaxStockLevel,
                allowReturn: AllowReturncheckBox.Checked,
                returnWindowDays: _selectedProduct.ReturnWindowDays,
                status: StatuscomboBox.SelectedItem?.ToString() ?? "Active",
                isActive: IsActivecheckBox.Checked,
                isAvailableForSale: IsAvailableForSalecheckBox.Checked,
                isLoyaltyEligible: IsLoyaltyEligiblecheckBox.Checked,
                isAgeRestricted: _selectedProduct.IsAgeRestricted,
                minAgeRequired: _selectedProduct.MinAgeRequired,
                notes: NotestextBox.Text.Trim(),
                createdBy: _selectedProduct.CreatedBy,
                createdAt: _selectedProduct.CreatedAt,
                updatedBy: "System");

            if (!ProductController.UpdateProduct(updated, out string err))
            {
                MessageBox.Show($"Update failed:\n{err}", "Validation / DB Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Product {updated.ProductID} updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDirectory(SearchtextBox.Text, updated.ProductID);
        }

        private void DeleteProductbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            if (MessageBox.Show($"Delete Product '{_selectedProduct.ProductName}' ({_selectedProduct.ProductID})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!ProductController.DeleteProduct(_selectedProduct.ProductID, out string err))
            {
                MessageBox.Show(err, "Cannot Delete Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadDirectory(SearchtextBox.Text);
        }

        private void SaveBranchSettingsbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null || BranchcomboBox.SelectedItem is not BranchItem branch)
            {
                MessageBox.Show("Select both a Product and a Branch.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inv = new BranchProductInventory
            {
                BranchID = branch.BranchID,
                ProductID = _selectedProduct.ProductID,
                AisleLocation = AisletextBox.Text.Trim(),
                BinCode = BinCodetextBox.Text.Trim(),
                BranchSellingPriceOverride = BranchPriceOverridenumericUpDown.Value > 0m ? BranchPriceOverridenumericUpDown.Value : null,
                BranchReorderLevel = BranchReordernumericUpDown.Value > 0m ? BranchReordernumericUpDown.Value : null,
                IsAvailableInBranch = BranchAvailablecheckBox.Checked,
                UpdatedBy = "System"
            };

            if (!InventoryController.UpsertBranchInventorySettings(inv, out string err))
            {
                MessageBox.Show(err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Branch settings saved for {branch.BranchID}.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshInventoryAndBarcodes();
        }

        private void ReceiveBatchbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null || BranchcomboBox.SelectedItem is not BranchItem branch)
            {
                MessageBox.Show("Select both a Product and a Branch.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var batch = new ProductBatch(
                batchID: ProductBatchIDGenarator.GenerateBatchID(),
                productID: _selectedProduct.ProductID,
                branchID: branch.BranchID,
                batchNumber: BatchNumbertextBox.Text.Trim(),
                assignedWarehouseCode: WarehouseCodetextBox.Text.Trim().ToUpperInvariant(),
                purchaseOrderReference: POReferencetextBox.Text.Trim(),
                manufactureDate: MfgDatedateTimePicker.Checked ? MfgDatedateTimePicker.Value.Date : null,
                expiryDate: ExpDatedateTimePicker.Checked ? ExpDatedateTimePicker.Value.Date : null,
                initialQuantity: ReceiveQtynumericUpDown.Value,
                quantityRemaining: ReceiveQtynumericUpDown.Value,
                unitCostPrice: BatchCostnumericUpDown.Value,
                receivedByUserID: string.Empty);

            if (!InventoryController.ReceiveStockBatch(batch, out string err))
            {
                MessageBox.Show(err, "Receiving Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Batch '{batch.BatchNumber}' received into {branch.BranchID}.", "Stock Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BatchNumbertextBox.Clear();
            ReceiveQtynumericUpDown.Value = 0m;
            LoadDirectory(SearchtextBox.Text, _selectedProduct.ProductID);
        }

        private void RecordAdjustmentbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null || BranchcomboBox.SelectedItem is not BranchItem branch)
            {
                MessageBox.Show("Select both a Product and a Branch.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mType = MovementTypecomboBox.SelectedItem?.ToString() ?? "StockAdjustment";
            decimal delta = AdjustQtynumericUpDown.Value;
            if ((mType == "DamagedWriteOff" || mType == "ExpiredWriteOff") && delta > 0m)
                delta = -delta;

            if (!InventoryController.RecordStockAdjustment(
                _selectedProduct.ProductID,
                branch.BranchID,
                delta,
                mType,
                AdjustReasontextBox.Text.Trim(),
                string.Empty,
                string.Empty,
                AdjustReftextBox.Text.Trim(),
                out string err))
            {
                MessageBox.Show(err, "Adjustment Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Stock adjustment posted to inventory & ledger.", "Posted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AdjustQtynumericUpDown.Value = 0m;
            AdjustReasontextBox.Clear();
            AdjustReftextBox.Clear();
            RefreshInventoryAndBarcodes();
        }

        private void AddBarcodebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            string code = ExtraBarcodetextBox.Text.Trim();
            if (!ProductController.IsValidBarcode(code))
            {
                MessageBox.Show("Enter a valid barcode (3-64 alphanumeric, '-', or '_' characters).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentBarcodes.Add(new ProductBarcode(
                productBarcodeID: ProductBarcodeIDGenarator.GenerateProductBarcodeID(),
                productID: _selectedProduct.ProductID,
                barcode: code,
                barcodeType: ExtraBarcodeTypecomboBox.SelectedItem?.ToString() ?? "EAN-13",
                packUnitName: string.IsNullOrWhiteSpace(PackUnittextBox.Text) ? "PACK" : PackUnittextBox.Text.Trim().ToUpperInvariant(),
                unitMultiplier: UnitMultipliernumericUpDown.Value,
                packSellingPriceOverride: PackPriceOverridenumericUpDown.Value > 0m ? PackPriceOverridenumericUpDown.Value : null));

            ExtraBarcodetextBox.Clear();
            RefreshBarcodesGrid();
        }

        private void RemoveBarcodebutton_Click(object? sender, EventArgs e)
        {
            if (BarcodesDataGridView.CurrentRow?.DataBoundItem is not ProductBarcode pb) return;
            _currentBarcodes.Remove(pb);
            RefreshBarcodesGrid();
        }

        private void SaveBarcodesbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            if (!ProductController.UpdateProduct(_selectedProduct, out string err, _currentBarcodes))
            {
                MessageBox.Show(err, "Save Barcodes Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Multi-pack barcodes saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshInventoryAndBarcodes();
        }

        private void RefreshBarcodesGrid()
        {
            BarcodesDataGridView.DataSource = null;
            BarcodesDataGridView.DataSource = _currentBarcodes.ToList();
            ConfigureGridColumns(BarcodesDataGridView, new (string Prop, string Header, float Weight, string? Format)[]
            {
                ("ProductBarcodeID", "Barcode ID", 85F, null),
                ("Barcode", "Barcode", 130F, null),
                ("BarcodeType", "Format", 72F, null),
                ("PackUnitName", "Pack Unit", 75F, null),
                ("UnitMultiplier", "Multiplier", 75F, "N3"),
                ("PackSellingPriceOverride", "Price Override", 95F, "N2"),
                ("IsPrimary", "Primary", 62F, null),
                ("IsActive", "Active", 60F, null)
            });
        }

        private static void ConfigureGridColumns(
            DataGridView grid,
            (string Prop, string Header, float Weight, string? Format)[] specs)
        {
            var lookup = specs
                .Select((s, idx) => new { s, idx })
                .ToDictionary(x => x.s.Prop, x => x, StringComparer.OrdinalIgnoreCase);

            foreach (DataGridViewColumn col in grid.Columns)
            {
                string key = string.IsNullOrWhiteSpace(col.DataPropertyName) ? col.Name : col.DataPropertyName;
                if (lookup.TryGetValue(key, out var item))
                {
                    col.Visible = true;
                    col.HeaderText = item.s.Header;
                    col.FillWeight = item.s.Weight;
                    col.DisplayIndex = item.idx;
                    if (!string.IsNullOrWhiteSpace(item.s.Format))
                    {
                        col.DefaultCellStyle.Format = item.s.Format;
                    }
                }
                else
                {
                    col.Visible = false;
                }
            }
        }

        private static void SelectComboText(ComboBox cb, string value, string fallback)
        {
            string? match = cb.Items.Cast<string>().FirstOrDefault(x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase));
            cb.SelectedItem = match ?? fallback;
        }

        private static decimal Clamp(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum) return nud.Minimum;
            if (value > nud.Maximum) return nud.Maximum;
            return value;
        }
    }
}
