namespace SuperMart_Pro.View.Product
{
    partial class ProductManagerGUI
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            mainSplitContainer = new System.Windows.Forms.SplitContainer();
            leftPanel = new System.Windows.Forms.Panel();
            ProductDataGridView = new System.Windows.Forms.DataGridView();
            colProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            searchPanel = new System.Windows.Forms.Panel();
            ActiveOnlycheckBox = new System.Windows.Forms.CheckBox();
            ClearSearchbutton = new System.Windows.Forms.Button();
            Searchbutton = new System.Windows.Forms.Button();
            SearchtextBox = new System.Windows.Forms.TextBox();
            leftHeaderPanel = new System.Windows.Forms.Panel();
            AddNewbutton = new System.Windows.Forms.Button();
            DirectoryTitlelabel = new System.Windows.Forms.Label();
            StatusSummarylabel = new System.Windows.Forms.Label();

            rightPanel = new System.Windows.Forms.Panel();
            rightTopBar = new System.Windows.Forms.Panel();
            SelectedProductTitlelabel = new System.Windows.Forms.Label();
            CategoryBrandbutton = new System.Windows.Forms.Button();
            Reloadbutton = new System.Windows.Forms.Button();
            detailsTabControl = new System.Windows.Forms.TabControl();

            // Tab 1: Profile & Pricing
            tabProfile = new System.Windows.Forms.TabPage();
            profileActionFooter = new System.Windows.Forms.Panel();
            SaveProductbutton = new System.Windows.Forms.Button();
            DeleteProductbutton = new System.Windows.Forms.Button();
            profileScrollPanel = new System.Windows.Forms.Panel();
            profileTable = new System.Windows.Forms.TableLayoutPanel();
            labelProdID = new System.Windows.Forms.Label();
            ProductIDtextBox = new System.Windows.Forms.TextBox();
            labelSKU = new System.Windows.Forms.Label();
            SKUtextBox = new System.Windows.Forms.TextBox();
            labelBarcode = new System.Windows.Forms.Label();
            BarcodetextBox = new System.Windows.Forms.TextBox();
            labelProdName = new System.Windows.Forms.Label();
            ProductNametextBox = new System.Windows.Forms.TextBox();
            labelShortName = new System.Windows.Forms.Label();
            ShortNametextBox = new System.Windows.Forms.TextBox();
            labelCategory = new System.Windows.Forms.Label();
            CategorycomboBox = new System.Windows.Forms.ComboBox();
            labelBrand = new System.Windows.Forms.Label();
            BrandcomboBox = new System.Windows.Forms.ComboBox();
            labelProdType = new System.Windows.Forms.Label();
            ProductTypecomboBox = new System.Windows.Forms.ComboBox();
            labelBaseUnit = new System.Windows.Forms.Label();
            BaseUnitcomboBox = new System.Windows.Forms.ComboBox();
            labelPackSize = new System.Windows.Forms.Label();
            PackSizeLabeltextBox = new System.Windows.Forms.TextBox();
            labelStorage = new System.Windows.Forms.Label();
            StorageTypecomboBox = new System.Windows.Forms.ComboBox();
            labelLastCost = new System.Windows.Forms.Label();
            LastCostnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelAvgCost = new System.Windows.Forms.Label();
            AvgCostnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelSellPrice = new System.Windows.Forms.Label();
            SellingPricenumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMRP = new System.Windows.Forms.Label();
            MRPnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMinPrice = new System.Windows.Forms.Label();
            MinPricenumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelWholesale = new System.Windows.Forms.Label();
            WholesalePricenumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelTaxCat = new System.Windows.Forms.Label();
            TaxCategorycomboBox = new System.Windows.Forms.ComboBox();
            labelHSCode = new System.Windows.Forms.Label();
            HSCodetextBox = new System.Windows.Forms.TextBox();
            labelVatPct = new System.Windows.Forms.Label();
            VatPercentnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxDisc = new System.Windows.Forms.Label();
            MaxDiscountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelReorderLvl = new System.Windows.Forms.Label();
            ReorderLevelnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelReorderQty = new System.Windows.Forms.Label();
            ReorderQtynumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelStatus = new System.Windows.Forms.Label();
            StatuscomboBox = new System.Windows.Forms.ComboBox();
            labelSupplier = new System.Windows.Forms.Label();
            DefaultSuppliertextBox = new System.Windows.Forms.TextBox();
            labelFlags = new System.Windows.Forms.Label();
            profileFlagsPanel = new System.Windows.Forms.FlowLayoutPanel();
            IsActivecheckBox = new System.Windows.Forms.CheckBox();
            IsAvailableForSalecheckBox = new System.Windows.Forms.CheckBox();
            IsTaxInclusivecheckBox = new System.Windows.Forms.CheckBox();
            AllowDiscountcheckBox = new System.Windows.Forms.CheckBox();
            AllowPriceOverridecheckBox = new System.Windows.Forms.CheckBox();
            TrackExpirycheckBox = new System.Windows.Forms.CheckBox();
            TrackBatchLotcheckBox = new System.Windows.Forms.CheckBox();
            IsWeightedcheckBox = new System.Windows.Forms.CheckBox();
            IsLoyaltyEligiblecheckBox = new System.Windows.Forms.CheckBox();
            AllowReturncheckBox = new System.Windows.Forms.CheckBox();
            labelNotes = new System.Windows.Forms.Label();
            NotestextBox = new System.Windows.Forms.TextBox();

            // Tab 2: Branch Stock & Batches
            tabInventory = new System.Windows.Forms.TabPage();
            invScrollPanel = new System.Windows.Forms.Panel();
            branchSettingsGroup = new System.Windows.Forms.GroupBox();
            branchSettingsTable = new System.Windows.Forms.TableLayoutPanel();
            labelInvBranch = new System.Windows.Forms.Label();
            BranchcomboBox = new System.Windows.Forms.ComboBox();
            labelAisle = new System.Windows.Forms.Label();
            AisletextBox = new System.Windows.Forms.TextBox();
            labelBin = new System.Windows.Forms.Label();
            BinCodetextBox = new System.Windows.Forms.TextBox();
            labelBranchPrice = new System.Windows.Forms.Label();
            BranchPriceOverridenumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelBranchReorder = new System.Windows.Forms.Label();
            BranchReordernumericUpDown = new System.Windows.Forms.NumericUpDown();
            BranchAvailablecheckBox = new System.Windows.Forms.CheckBox();
            SaveBranchSettingsbutton = new System.Windows.Forms.Button();

            receiveBatchGroup = new System.Windows.Forms.GroupBox();
            receiveBatchTable = new System.Windows.Forms.TableLayoutPanel();
            labelBatchNo = new System.Windows.Forms.Label();
            BatchNumbertextBox = new System.Windows.Forms.TextBox();
            labelWhCode = new System.Windows.Forms.Label();
            WarehouseCodetextBox = new System.Windows.Forms.TextBox();
            labelRecQty = new System.Windows.Forms.Label();
            ReceiveQtynumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelBatchCost = new System.Windows.Forms.Label();
            BatchCostnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMfgDate = new System.Windows.Forms.Label();
            MfgDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelExpDate = new System.Windows.Forms.Label();
            ExpDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelPORef = new System.Windows.Forms.Label();
            POReferencetextBox = new System.Windows.Forms.TextBox();
            ReceiveBatchbutton = new System.Windows.Forms.Button();

            adjustGroup = new System.Windows.Forms.GroupBox();
            adjustTable = new System.Windows.Forms.TableLayoutPanel();
            labelAdjType = new System.Windows.Forms.Label();
            MovementTypecomboBox = new System.Windows.Forms.ComboBox();
            labelAdjQty = new System.Windows.Forms.Label();
            AdjustQtynumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelAdjReason = new System.Windows.Forms.Label();
            AdjustReasontextBox = new System.Windows.Forms.TextBox();
            AdjustReftextBox = new System.Windows.Forms.TextBox();
            RecordAdjustmentbutton = new System.Windows.Forms.Button();

            BranchInventoryDataGridView = new System.Windows.Forms.DataGridView();
            BatchesDataGridView = new System.Windows.Forms.DataGridView();

            // Tab 3: Barcodes & Stock Ledger
            tabBarcodesLedger = new System.Windows.Forms.TabPage();
            barcodesGroup = new System.Windows.Forms.GroupBox();
            barcodeInputBar = new System.Windows.Forms.Panel();
            ExtraBarcodetextBox = new System.Windows.Forms.TextBox();
            ExtraBarcodeTypecomboBox = new System.Windows.Forms.ComboBox();
            PackUnittextBox = new System.Windows.Forms.TextBox();
            UnitMultipliernumericUpDown = new System.Windows.Forms.NumericUpDown();
            PackPriceOverridenumericUpDown = new System.Windows.Forms.NumericUpDown();
            AddBarcodebutton = new System.Windows.Forms.Button();
            RemoveBarcodebutton = new System.Windows.Forms.Button();
            SaveBarcodesbutton = new System.Windows.Forms.Button();
            BarcodesDataGridView = new System.Windows.Forms.DataGridView();
            ledgerGroup = new System.Windows.Forms.GroupBox();
            MovementsDataGridView = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProductDataGridView).BeginInit();
            searchPanel.SuspendLayout();
            leftHeaderPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            rightTopBar.SuspendLayout();
            detailsTabControl.SuspendLayout();
            tabProfile.SuspendLayout();
            profileActionFooter.SuspendLayout();
            profileScrollPanel.SuspendLayout();
            profileTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LastCostnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AvgCostnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SellingPricenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MRPnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MinPricenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)WholesalePricenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)VatPercentnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxDiscountnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReorderLevelnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReorderQtynumericUpDown).BeginInit();
            profileFlagsPanel.SuspendLayout();
            tabInventory.SuspendLayout();
            invScrollPanel.SuspendLayout();
            branchSettingsGroup.SuspendLayout();
            branchSettingsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BranchPriceOverridenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BranchReordernumericUpDown).BeginInit();
            receiveBatchGroup.SuspendLayout();
            receiveBatchTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ReceiveQtynumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BatchCostnumericUpDown).BeginInit();
            adjustGroup.SuspendLayout();
            adjustTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AdjustQtynumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BranchInventoryDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BatchesDataGridView).BeginInit();
            tabBarcodesLedger.SuspendLayout();
            barcodesGroup.SuspendLayout();
            barcodeInputBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UnitMultipliernumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PackPriceOverridenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BarcodesDataGridView).BeginInit();
            ledgerGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MovementsDataGridView).BeginInit();
            SuspendLayout();

            mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            mainSplitContainer.Panel1.Controls.Add(leftPanel);
            mainSplitContainer.Panel1MinSize = 440;
            mainSplitContainer.Panel2.Controls.Add(rightPanel);
            mainSplitContainer.Panel2MinSize = 620;
            mainSplitContainer.Size = new System.Drawing.Size(1400, 840);
            mainSplitContainer.SplitterDistance = 560;

            leftPanel.BackColor = System.Drawing.Color.White;
            leftPanel.Controls.Add(ProductDataGridView);
            leftPanel.Controls.Add(StatusSummarylabel);
            leftPanel.Controls.Add(searchPanel);
            leftPanel.Controls.Add(leftHeaderPanel);
            leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            leftPanel.Padding = new System.Windows.Forms.Padding(12);

            leftHeaderPanel.Controls.Add(AddNewbutton);
            leftHeaderPanel.Controls.Add(DirectoryTitlelabel);
            leftHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            leftHeaderPanel.Size = new System.Drawing.Size(536, 44);

            DirectoryTitlelabel.AutoSize = true;
            DirectoryTitlelabel.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            DirectoryTitlelabel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            DirectoryTitlelabel.Location = new System.Drawing.Point(2, 8);
            DirectoryTitlelabel.Text = "Product Catalog Directory";

            AddNewbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            AddNewbutton.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            AddNewbutton.FlatAppearance.BorderSize = 0;
            AddNewbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            AddNewbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            AddNewbutton.ForeColor = System.Drawing.Color.White;
            AddNewbutton.Location = new System.Drawing.Point(392, 5);
            AddNewbutton.Size = new System.Drawing.Size(142, 34);
            AddNewbutton.Text = "+ Add Product";
            AddNewbutton.UseVisualStyleBackColor = false;

            searchPanel.Controls.Add(ActiveOnlycheckBox);
            searchPanel.Controls.Add(ClearSearchbutton);
            searchPanel.Controls.Add(Searchbutton);
            searchPanel.Controls.Add(SearchtextBox);
            searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            searchPanel.Size = new System.Drawing.Size(536, 66);

            SearchtextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SearchtextBox.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            SearchtextBox.Location = new System.Drawing.Point(2, 6);
            SearchtextBox.PlaceholderText = "Search Product ID, SKU, Barcode, Name, Category, Brand...";
            SearchtextBox.Size = new System.Drawing.Size(364, 24);

            Searchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Searchbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            Searchbutton.FlatAppearance.BorderSize = 0;
            Searchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Searchbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Searchbutton.ForeColor = System.Drawing.Color.White;
            Searchbutton.Location = new System.Drawing.Point(374, 4);
            Searchbutton.Size = new System.Drawing.Size(78, 28);
            Searchbutton.Text = "Search";
            Searchbutton.UseVisualStyleBackColor = false;

            ClearSearchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ClearSearchbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            ClearSearchbutton.FlatAppearance.BorderSize = 0;
            ClearSearchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearSearchbutton.Font = new System.Drawing.Font("Times New Roman", 9F);
            ClearSearchbutton.Location = new System.Drawing.Point(458, 4);
            ClearSearchbutton.Size = new System.Drawing.Size(76, 28);
            ClearSearchbutton.Text = "Clear";
            ClearSearchbutton.UseVisualStyleBackColor = false;

            ActiveOnlycheckBox.AutoSize = true;
            ActiveOnlycheckBox.Font = new System.Drawing.Font("Times New Roman", 9F);
            ActiveOnlycheckBox.Location = new System.Drawing.Point(2, 39);
            ActiveOnlycheckBox.Text = "Active Products Only";

            StatusSummarylabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            StatusSummarylabel.Font = new System.Drawing.Font("Times New Roman", 9F);
            StatusSummarylabel.ForeColor = System.Drawing.Color.FromArgb(80, 95, 110);
            StatusSummarylabel.Size = new System.Drawing.Size(536, 26);
            StatusSummarylabel.Text = "0 products loaded.";
            StatusSummarylabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ProductDataGridView.AllowUserToAddRows = false;
            ProductDataGridView.AllowUserToDeleteRows = false;
            ProductDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            ProductDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 250, 252);
            ProductDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colProductID, colSKU, colBarcode, colProductName, colUnit, colPrice, colActive
            });
            ProductDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            ProductDataGridView.MultiSelect = false;
            ProductDataGridView.ReadOnly = true;
            ProductDataGridView.RowHeadersVisible = false;
            ProductDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            colProductID.DataPropertyName = "ProductID";
            colProductID.FillWeight = 80F;
            colProductID.HeaderText = "Product ID";
            colProductID.ReadOnly = true;
            colSKU.DataPropertyName = "SKU";
            colSKU.FillWeight = 85F;
            colSKU.HeaderText = "SKU";
            colSKU.ReadOnly = true;
            colBarcode.DataPropertyName = "Barcode";
            colBarcode.FillWeight = 90F;
            colBarcode.HeaderText = "Barcode";
            colBarcode.ReadOnly = true;
            colProductName.DataPropertyName = "ProductName";
            colProductName.FillWeight = 140F;
            colProductName.HeaderText = "Product Name";
            colProductName.ReadOnly = true;
            colUnit.DataPropertyName = "BaseUnit";
            colUnit.FillWeight = 45F;
            colUnit.HeaderText = "Unit";
            colUnit.ReadOnly = true;
            colPrice.DataPropertyName = "SellingPrice";
            colPrice.FillWeight = 65F;
            colPrice.HeaderText = "Price";
            colPrice.ReadOnly = true;
            colActive.DataPropertyName = "IsActive";
            colActive.FillWeight = 48F;
            colActive.HeaderText = "Active";
            colActive.ReadOnly = true;

            // rightPanel
            rightPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            rightPanel.Controls.Add(detailsTabControl);
            rightPanel.Controls.Add(rightTopBar);
            rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            rightPanel.Padding = new System.Windows.Forms.Padding(12);

            rightTopBar.BackColor = System.Drawing.Color.White;
            rightTopBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rightTopBar.Controls.Add(Reloadbutton);
            rightTopBar.Controls.Add(CategoryBrandbutton);
            rightTopBar.Controls.Add(SelectedProductTitlelabel);
            rightTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            rightTopBar.Size = new System.Drawing.Size(810, 52);

            SelectedProductTitlelabel.AutoSize = true;
            SelectedProductTitlelabel.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
            SelectedProductTitlelabel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            SelectedProductTitlelabel.Location = new System.Drawing.Point(12, 15);
            SelectedProductTitlelabel.Text = "Select a Product from the catalog";

            CategoryBrandbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            CategoryBrandbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            CategoryBrandbutton.FlatAppearance.BorderSize = 0;
            CategoryBrandbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            CategoryBrandbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            CategoryBrandbutton.ForeColor = System.Drawing.Color.White;
            CategoryBrandbutton.Location = new System.Drawing.Point(524, 10);
            CategoryBrandbutton.Size = new System.Drawing.Size(172, 32);
            CategoryBrandbutton.Text = "Categories && Brands";
            CategoryBrandbutton.UseVisualStyleBackColor = false;

            Reloadbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Reloadbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            Reloadbutton.FlatAppearance.BorderSize = 0;
            Reloadbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Reloadbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Reloadbutton.Location = new System.Drawing.Point(704, 10);
            Reloadbutton.Size = new System.Drawing.Size(92, 32);
            Reloadbutton.Text = "Refresh";
            Reloadbutton.UseVisualStyleBackColor = false;

            detailsTabControl.Controls.Add(tabProfile);
            detailsTabControl.Controls.Add(tabInventory);
            detailsTabControl.Controls.Add(tabBarcodesLedger);
            detailsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            detailsTabControl.Font = new System.Drawing.Font("Times New Roman", 9.5F);

            // Tab 1: Profile & Pricing
            tabProfile.BackColor = System.Drawing.Color.White;
            tabProfile.Controls.Add(profileScrollPanel);
            tabProfile.Controls.Add(profileActionFooter);
            tabProfile.Text = "Product Profile && Pricing";

            profileActionFooter.BackColor = System.Drawing.Color.White;
            profileActionFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            profileActionFooter.Controls.Add(DeleteProductbutton);
            profileActionFooter.Controls.Add(SaveProductbutton);
            profileActionFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            profileActionFooter.Size = new System.Drawing.Size(802, 54);

            SaveProductbutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            SaveProductbutton.FlatAppearance.BorderSize = 0;
            SaveProductbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            SaveProductbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            SaveProductbutton.ForeColor = System.Drawing.Color.White;
            SaveProductbutton.Location = new System.Drawing.Point(14, 10);
            SaveProductbutton.Size = new System.Drawing.Size(170, 34);
            SaveProductbutton.Text = "Save Product Changes";
            SaveProductbutton.UseVisualStyleBackColor = false;

            DeleteProductbutton.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            DeleteProductbutton.FlatAppearance.BorderSize = 0;
            DeleteProductbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            DeleteProductbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            DeleteProductbutton.ForeColor = System.Drawing.Color.White;
            DeleteProductbutton.Location = new System.Drawing.Point(196, 10);
            DeleteProductbutton.Size = new System.Drawing.Size(150, 34);
            DeleteProductbutton.Text = "Delete Product";
            DeleteProductbutton.UseVisualStyleBackColor = false;

            profileScrollPanel.AutoScroll = true;
            profileScrollPanel.Controls.Add(profileTable);
            profileScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            profileScrollPanel.Padding = new System.Windows.Forms.Padding(12);

            profileTable.AutoSize = true;
            profileTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            profileTable.ColumnCount = 4;
            profileTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            profileTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            profileTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            profileTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            profileTable.Dock = System.Windows.Forms.DockStyle.Top;
            profileTable.RowCount = 15;
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            profileTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));

            labelProdID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelProdID.Text = "Product ID";
            labelProdID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelProdID, 0, 0);
            ProductIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ProductIDtextBox.ReadOnly = true;
            ProductIDtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            profileTable.Controls.Add(ProductIDtextBox, 1, 0);

            labelSKU.Dock = System.Windows.Forms.DockStyle.Fill;
            labelSKU.Text = "SKU *";
            labelSKU.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelSKU, 2, 0);
            SKUtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(SKUtextBox, 3, 0);

            labelBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBarcode.Text = "Barcode";
            labelBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelBarcode, 0, 1);
            BarcodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(BarcodetextBox, 1, 1);

            labelShortName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelShortName.Text = "Receipt Name";
            labelShortName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelShortName, 2, 1);
            ShortNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ShortNametextBox.MaxLength = 40;
            profileTable.Controls.Add(ShortNametextBox, 3, 1);

            labelProdName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelProdName.Text = "Product Name *";
            labelProdName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelProdName, 0, 2);
            ProductNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(ProductNametextBox, 1, 2);
            profileTable.SetColumnSpan(ProductNametextBox, 3);

            labelCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            labelCategory.Text = "Category *";
            labelCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelCategory, 0, 3);
            CategorycomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            CategorycomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            profileTable.Controls.Add(CategorycomboBox, 1, 3);

            labelBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBrand.Text = "Brand";
            labelBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelBrand, 2, 3);
            BrandcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BrandcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            profileTable.Controls.Add(BrandcomboBox, 3, 3);

            labelProdType.Dock = System.Windows.Forms.DockStyle.Fill;
            labelProdType.Text = "Product Type";
            labelProdType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelProdType, 0, 4);
            ProductTypecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ProductTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ProductTypecomboBox.Items.AddRange(new object[] { "Standard", "Weighted/Bulk", "Pack/Bundle", "Perishable", "NonStock/Service" });
            profileTable.Controls.Add(ProductTypecomboBox, 1, 4);

            labelBaseUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBaseUnit.Text = "Base Unit";
            labelBaseUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelBaseUnit, 2, 4);
            BaseUnitcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BaseUnitcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            BaseUnitcomboBox.Items.AddRange(new object[] { "PCS", "KG", "G", "L", "ML", "PACK", "BOX", "CARTON" });
            profileTable.Controls.Add(BaseUnitcomboBox, 3, 4);

            labelPackSize.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPackSize.Text = "Pack Size";
            labelPackSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelPackSize, 0, 5);
            PackSizeLabeltextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(PackSizeLabeltextBox, 1, 5);

            labelStorage.Dock = System.Windows.Forms.DockStyle.Fill;
            labelStorage.Text = "Storage Type";
            labelStorage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelStorage, 2, 5);
            StorageTypecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            StorageTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            StorageTypecomboBox.Items.AddRange(new object[] { "Ambient", "Chilled", "Frozen", "Fragile / Hazmat" });
            profileTable.Controls.Add(StorageTypecomboBox, 3, 5);

            labelLastCost.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLastCost.Text = "Last Cost";
            labelLastCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelLastCost, 0, 6);
            LastCostnumericUpDown.DecimalPlaces = 2;
            LastCostnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            LastCostnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(LastCostnumericUpDown, 1, 6);

            labelAvgCost.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAvgCost.Text = "Average Cost";
            labelAvgCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelAvgCost, 2, 6);
            AvgCostnumericUpDown.DecimalPlaces = 2;
            AvgCostnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            AvgCostnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(AvgCostnumericUpDown, 3, 6);

            labelSellPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            labelSellPrice.Text = "Selling Price *";
            labelSellPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelSellPrice, 0, 7);
            SellingPricenumericUpDown.DecimalPlaces = 2;
            SellingPricenumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            SellingPricenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(SellingPricenumericUpDown, 1, 7);

            labelMRP.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMRP.Text = "MRP";
            labelMRP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelMRP, 2, 7);
            MRPnumericUpDown.DecimalPlaces = 2;
            MRPnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MRPnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(MRPnumericUpDown, 3, 7);

            labelMinPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMinPrice.Text = "Min Selling Price";
            labelMinPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelMinPrice, 0, 8);
            MinPricenumericUpDown.DecimalPlaces = 2;
            MinPricenumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MinPricenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(MinPricenumericUpDown, 1, 8);

            labelWholesale.Dock = System.Windows.Forms.DockStyle.Fill;
            labelWholesale.Text = "Wholesale Price";
            labelWholesale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelWholesale, 2, 8);
            WholesalePricenumericUpDown.DecimalPlaces = 2;
            WholesalePricenumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            WholesalePricenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            profileTable.Controls.Add(WholesalePricenumericUpDown, 3, 8);

            labelTaxCat.Dock = System.Windows.Forms.DockStyle.Fill;
            labelTaxCat.Text = "Tax Category";
            labelTaxCat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelTaxCat, 0, 9);
            TaxCategorycomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            TaxCategorycomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            TaxCategorycomboBox.Items.AddRange(new object[] { "Standard VAT", "Reduced VAT", "Zero-Rated", "Exempt" });
            profileTable.Controls.Add(TaxCategorycomboBox, 1, 9);

            labelHSCode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelHSCode.Text = "HS Code";
            labelHSCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelHSCode, 2, 9);
            HSCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(HSCodetextBox, 3, 9);

            labelVatPct.Dock = System.Windows.Forms.DockStyle.Fill;
            labelVatPct.Text = "VAT %";
            labelVatPct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelVatPct, 0, 10);
            VatPercentnumericUpDown.DecimalPlaces = 2;
            VatPercentnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            VatPercentnumericUpDown.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            profileTable.Controls.Add(VatPercentnumericUpDown, 1, 10);

            labelMaxDisc.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxDisc.Text = "Max Discount %";
            labelMaxDisc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelMaxDisc, 2, 10);
            MaxDiscountnumericUpDown.DecimalPlaces = 2;
            MaxDiscountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxDiscountnumericUpDown.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            profileTable.Controls.Add(MaxDiscountnumericUpDown, 3, 10);

            labelReorderLvl.Dock = System.Windows.Forms.DockStyle.Fill;
            labelReorderLvl.Text = "Reorder Level";
            labelReorderLvl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelReorderLvl, 0, 11);
            ReorderLevelnumericUpDown.DecimalPlaces = 3;
            ReorderLevelnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            ReorderLevelnumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            profileTable.Controls.Add(ReorderLevelnumericUpDown, 1, 11);

            labelReorderQty.Dock = System.Windows.Forms.DockStyle.Fill;
            labelReorderQty.Text = "Reorder Qty";
            labelReorderQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelReorderQty, 2, 11);
            ReorderQtynumericUpDown.DecimalPlaces = 3;
            ReorderQtynumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            ReorderQtynumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            profileTable.Controls.Add(ReorderQtynumericUpDown, 3, 11);

            labelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            labelStatus.Text = "Status";
            labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelStatus, 0, 12);
            StatuscomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            StatuscomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            StatuscomboBox.Items.AddRange(new object[] { "Active", "Inactive", "Discontinued", "Seasonal" });
            profileTable.Controls.Add(StatuscomboBox, 1, 12);

            labelSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
            labelSupplier.Text = "Default Supplier";
            labelSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            profileTable.Controls.Add(labelSupplier, 2, 12);
            DefaultSuppliertextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            profileTable.Controls.Add(DefaultSuppliertextBox, 3, 12);

            labelFlags.Dock = System.Windows.Forms.DockStyle.Fill;
            labelFlags.Text = "Catalog Rules";
            labelFlags.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            profileTable.Controls.Add(labelFlags, 0, 13);
            profileFlagsPanel.Controls.Add(IsActivecheckBox);
            profileFlagsPanel.Controls.Add(IsAvailableForSalecheckBox);
            profileFlagsPanel.Controls.Add(IsTaxInclusivecheckBox);
            profileFlagsPanel.Controls.Add(AllowDiscountcheckBox);
            profileFlagsPanel.Controls.Add(AllowPriceOverridecheckBox);
            profileFlagsPanel.Controls.Add(TrackExpirycheckBox);
            profileFlagsPanel.Controls.Add(TrackBatchLotcheckBox);
            profileFlagsPanel.Controls.Add(IsWeightedcheckBox);
            profileFlagsPanel.Controls.Add(IsLoyaltyEligiblecheckBox);
            profileFlagsPanel.Controls.Add(AllowReturncheckBox);
            profileFlagsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            IsActivecheckBox.AutoSize = true;
            IsActivecheckBox.Text = "Active";
            IsAvailableForSalecheckBox.AutoSize = true;
            IsAvailableForSalecheckBox.Text = "Available at POS";
            IsTaxInclusivecheckBox.AutoSize = true;
            IsTaxInclusivecheckBox.Text = "Tax Inclusive";
            AllowDiscountcheckBox.AutoSize = true;
            AllowDiscountcheckBox.Text = "Allow Discount";
            AllowPriceOverridecheckBox.AutoSize = true;
            AllowPriceOverridecheckBox.Text = "POS Price Override";
            TrackExpirycheckBox.AutoSize = true;
            TrackExpirycheckBox.Text = "Track Expiry";
            TrackBatchLotcheckBox.AutoSize = true;
            TrackBatchLotcheckBox.Text = "Track Batch/Lot";
            IsWeightedcheckBox.AutoSize = true;
            IsWeightedcheckBox.Text = "Weighted";
            IsLoyaltyEligiblecheckBox.AutoSize = true;
            IsLoyaltyEligiblecheckBox.Text = "Loyalty Eligible";
            AllowReturncheckBox.AutoSize = true;
            AllowReturncheckBox.Text = "Allow Return";
            profileTable.Controls.Add(profileFlagsPanel, 1, 13);
            profileTable.SetColumnSpan(profileFlagsPanel, 3);

            labelNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            labelNotes.Text = "Notes";
            labelNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            profileTable.Controls.Add(labelNotes, 0, 14);
            NotestextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            NotestextBox.Multiline = true;
            NotestextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            profileTable.Controls.Add(NotestextBox, 1, 14);
            profileTable.SetColumnSpan(NotestextBox, 3);

            // Tab 2: Branch Stock & Batches
            tabInventory.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            tabInventory.Controls.Add(invScrollPanel);
            tabInventory.Text = "Branch Stock && Batches";

            invScrollPanel.AutoScroll = true;
            invScrollPanel.Controls.Add(BatchesDataGridView);
            invScrollPanel.Controls.Add(BranchInventoryDataGridView);
            invScrollPanel.Controls.Add(adjustGroup);
            invScrollPanel.Controls.Add(receiveBatchGroup);
            invScrollPanel.Controls.Add(branchSettingsGroup);
            invScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            invScrollPanel.Padding = new System.Windows.Forms.Padding(10);

            branchSettingsGroup.BackColor = System.Drawing.Color.White;
            branchSettingsGroup.Controls.Add(branchSettingsTable);
            branchSettingsGroup.Dock = System.Windows.Forms.DockStyle.Top;
            branchSettingsGroup.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            branchSettingsGroup.Padding = new System.Windows.Forms.Padding(10);
            branchSettingsGroup.Size = new System.Drawing.Size(760, 145);
            branchSettingsGroup.Text = "Branch Location, Reorder && Price Override";

            branchSettingsTable.ColumnCount = 4;
            branchSettingsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            branchSettingsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            branchSettingsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            branchSettingsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            branchSettingsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            branchSettingsTable.Font = new System.Drawing.Font("Times New Roman", 9F);
            branchSettingsTable.RowCount = 3;
            branchSettingsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            branchSettingsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            branchSettingsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));

            labelInvBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            labelInvBranch.Text = "Branch *";
            labelInvBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            branchSettingsTable.Controls.Add(labelInvBranch, 0, 0);
            BranchcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            branchSettingsTable.Controls.Add(BranchcomboBox, 1, 0);

            labelAisle.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAisle.Text = "Aisle / Bin";
            labelAisle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            branchSettingsTable.Controls.Add(labelAisle, 2, 0);
            AisletextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AisletextBox.PlaceholderText = "Aisle-4";
            branchSettingsTable.Controls.Add(AisletextBox, 3, 0);

            labelBin.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBin.Text = "Bin Code";
            labelBin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            branchSettingsTable.Controls.Add(labelBin, 0, 1);
            BinCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BinCodetextBox.PlaceholderText = "Rack-B2";
            branchSettingsTable.Controls.Add(BinCodetextBox, 1, 1);

            labelBranchPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBranchPrice.Text = "Price Override";
            labelBranchPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            branchSettingsTable.Controls.Add(labelBranchPrice, 2, 1);
            BranchPriceOverridenumericUpDown.DecimalPlaces = 2;
            BranchPriceOverridenumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchPriceOverridenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            branchSettingsTable.Controls.Add(BranchPriceOverridenumericUpDown, 3, 1);

            labelBranchReorder.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBranchReorder.Text = "Branch Reorder";
            labelBranchReorder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            branchSettingsTable.Controls.Add(labelBranchReorder, 0, 2);
            BranchReordernumericUpDown.DecimalPlaces = 3;
            BranchReordernumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchReordernumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            branchSettingsTable.Controls.Add(BranchReordernumericUpDown, 1, 2);

            BranchAvailablecheckBox.AutoSize = true;
            BranchAvailablecheckBox.Checked = true;
            BranchAvailablecheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            BranchAvailablecheckBox.Text = "Available in Branch";
            branchSettingsTable.Controls.Add(BranchAvailablecheckBox, 2, 2);

            SaveBranchSettingsbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            SaveBranchSettingsbutton.FlatAppearance.BorderSize = 0;
            SaveBranchSettingsbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            SaveBranchSettingsbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            SaveBranchSettingsbutton.ForeColor = System.Drawing.Color.White;
            SaveBranchSettingsbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            SaveBranchSettingsbutton.Text = "Save Branch Settings";
            SaveBranchSettingsbutton.UseVisualStyleBackColor = false;
            branchSettingsTable.Controls.Add(SaveBranchSettingsbutton, 3, 2);

            receiveBatchGroup.BackColor = System.Drawing.Color.White;
            receiveBatchGroup.Controls.Add(receiveBatchTable);
            receiveBatchGroup.Dock = System.Windows.Forms.DockStyle.Top;
            receiveBatchGroup.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            receiveBatchGroup.Padding = new System.Windows.Forms.Padding(10);
            receiveBatchGroup.Size = new System.Drawing.Size(760, 175);
            receiveBatchGroup.Text = "Receive Stock Batch (PO / GRN + Weighted Cost Update)";

            receiveBatchTable.ColumnCount = 4;
            receiveBatchTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            receiveBatchTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            receiveBatchTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            receiveBatchTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            receiveBatchTable.Dock = System.Windows.Forms.DockStyle.Fill;
            receiveBatchTable.Font = new System.Drawing.Font("Times New Roman", 9F);
            receiveBatchTable.RowCount = 4;
            receiveBatchTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            receiveBatchTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            receiveBatchTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            receiveBatchTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));

            labelBatchNo.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBatchNo.Text = "Batch Number *";
            labelBatchNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelBatchNo, 0, 0);
            BatchNumbertextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BatchNumbertextBox.PlaceholderText = "LOT-2026-001";
            receiveBatchTable.Controls.Add(BatchNumbertextBox, 1, 0);

            labelWhCode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelWhCode.Text = "Warehouse Code";
            labelWhCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelWhCode, 2, 0);
            WarehouseCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            WarehouseCodetextBox.PlaceholderText = "WH-GZP-01";
            receiveBatchTable.Controls.Add(WarehouseCodetextBox, 3, 0);

            labelRecQty.Dock = System.Windows.Forms.DockStyle.Fill;
            labelRecQty.Text = "Quantity *";
            labelRecQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelRecQty, 0, 1);
            ReceiveQtynumericUpDown.DecimalPlaces = 3;
            ReceiveQtynumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            ReceiveQtynumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            receiveBatchTable.Controls.Add(ReceiveQtynumericUpDown, 1, 1);

            labelBatchCost.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBatchCost.Text = "Unit Cost";
            labelBatchCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelBatchCost, 2, 1);
            BatchCostnumericUpDown.DecimalPlaces = 2;
            BatchCostnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            BatchCostnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            receiveBatchTable.Controls.Add(BatchCostnumericUpDown, 3, 1);

            labelMfgDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMfgDate.Text = "Mfg Date";
            labelMfgDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelMfgDate, 0, 2);
            MfgDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            MfgDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            MfgDatedateTimePicker.ShowCheckBox = true;
            receiveBatchTable.Controls.Add(MfgDatedateTimePicker, 1, 2);

            labelExpDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelExpDate.Text = "Expiry Date";
            labelExpDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelExpDate, 2, 2);
            ExpDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            ExpDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            ExpDatedateTimePicker.ShowCheckBox = true;
            receiveBatchTable.Controls.Add(ExpDatedateTimePicker, 3, 2);

            labelPORef.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPORef.Text = "PO / GRN Ref";
            labelPORef.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            receiveBatchTable.Controls.Add(labelPORef, 0, 3);
            POReferencetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            receiveBatchTable.Controls.Add(POReferencetextBox, 1, 3);
            ReceiveBatchbutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            ReceiveBatchbutton.FlatAppearance.BorderSize = 0;
            ReceiveBatchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ReceiveBatchbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            ReceiveBatchbutton.ForeColor = System.Drawing.Color.White;
            ReceiveBatchbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            ReceiveBatchbutton.Text = "+ Receive Batch into Stock";
            ReceiveBatchbutton.UseVisualStyleBackColor = false;
            receiveBatchTable.Controls.Add(ReceiveBatchbutton, 3, 3);

            adjustGroup.BackColor = System.Drawing.Color.White;
            adjustGroup.Controls.Add(adjustTable);
            adjustGroup.Dock = System.Windows.Forms.DockStyle.Top;
            adjustGroup.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            adjustGroup.Padding = new System.Windows.Forms.Padding(10);
            adjustGroup.Size = new System.Drawing.Size(760, 118);
            adjustGroup.Text = "Stock Adjustment / Damaged Write-Off";

            adjustTable.ColumnCount = 4;
            adjustTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            adjustTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            adjustTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            adjustTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            adjustTable.Dock = System.Windows.Forms.DockStyle.Fill;
            adjustTable.Font = new System.Drawing.Font("Times New Roman", 9F);
            adjustTable.RowCount = 2;
            adjustTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            adjustTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));

            labelAdjType.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAdjType.Text = "Movement Type";
            labelAdjType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            adjustTable.Controls.Add(labelAdjType, 0, 0);
            MovementTypecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            MovementTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            MovementTypecomboBox.Items.AddRange(new object[] { "StockAdjustment", "DamagedWriteOff", "ExpiredWriteOff", "CycleCount" });
            adjustTable.Controls.Add(MovementTypecomboBox, 1, 0);

            labelAdjQty.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAdjQty.Text = "Qty Delta (+/-)";
            labelAdjQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            adjustTable.Controls.Add(labelAdjQty, 2, 0);
            AdjustQtynumericUpDown.DecimalPlaces = 3;
            AdjustQtynumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            AdjustQtynumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            AdjustQtynumericUpDown.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            adjustTable.Controls.Add(AdjustQtynumericUpDown, 3, 0);

            labelAdjReason.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAdjReason.Text = "Reason / Ref";
            labelAdjReason.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            adjustTable.Controls.Add(labelAdjReason, 0, 1);
            AdjustReasontextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AdjustReasontextBox.PlaceholderText = "Reason for adjustment or write-off";
            adjustTable.Controls.Add(AdjustReasontextBox, 1, 1);
            AdjustReftextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AdjustReftextBox.PlaceholderText = "Optional Ref #";
            adjustTable.Controls.Add(AdjustReftextBox, 2, 1);
            RecordAdjustmentbutton.BackColor = System.Drawing.Color.FromArgb(180, 83, 9);
            RecordAdjustmentbutton.FlatAppearance.BorderSize = 0;
            RecordAdjustmentbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            RecordAdjustmentbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            RecordAdjustmentbutton.ForeColor = System.Drawing.Color.White;
            RecordAdjustmentbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            RecordAdjustmentbutton.Text = "Post Stock Adjustment";
            RecordAdjustmentbutton.UseVisualStyleBackColor = false;
            adjustTable.Controls.Add(RecordAdjustmentbutton, 3, 1);

            BranchInventoryDataGridView.AllowUserToAddRows = false;
            BranchInventoryDataGridView.AllowUserToDeleteRows = false;
            BranchInventoryDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            BranchInventoryDataGridView.Dock = System.Windows.Forms.DockStyle.Top;
            BranchInventoryDataGridView.Height = 140;
            BranchInventoryDataGridView.ReadOnly = true;
            BranchInventoryDataGridView.RowHeadersVisible = false;

            BatchesDataGridView.AllowUserToAddRows = false;
            BatchesDataGridView.AllowUserToDeleteRows = false;
            BatchesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            BatchesDataGridView.Dock = System.Windows.Forms.DockStyle.Top;
            BatchesDataGridView.Height = 170;
            BatchesDataGridView.ReadOnly = true;
            BatchesDataGridView.RowHeadersVisible = false;

            // Tab 3: Barcodes & Ledger
            tabBarcodesLedger.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            tabBarcodesLedger.Controls.Add(ledgerGroup);
            tabBarcodesLedger.Controls.Add(barcodesGroup);
            tabBarcodesLedger.Text = "Multi-Pack Barcodes && Ledger";

            barcodesGroup.BackColor = System.Drawing.Color.White;
            barcodesGroup.Controls.Add(BarcodesDataGridView);
            barcodesGroup.Controls.Add(barcodeInputBar);
            barcodesGroup.Dock = System.Windows.Forms.DockStyle.Top;
            barcodesGroup.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            barcodesGroup.Padding = new System.Windows.Forms.Padding(10);
            barcodesGroup.Size = new System.Drawing.Size(790, 235);
            barcodesGroup.Text = "Additional Pack / Case Barcodes";

            barcodeInputBar.Controls.Add(SaveBarcodesbutton);
            barcodeInputBar.Controls.Add(RemoveBarcodebutton);
            barcodeInputBar.Controls.Add(AddBarcodebutton);
            barcodeInputBar.Controls.Add(PackPriceOverridenumericUpDown);
            barcodeInputBar.Controls.Add(UnitMultipliernumericUpDown);
            barcodeInputBar.Controls.Add(PackUnittextBox);
            barcodeInputBar.Controls.Add(ExtraBarcodeTypecomboBox);
            barcodeInputBar.Controls.Add(ExtraBarcodetextBox);
            barcodeInputBar.Dock = System.Windows.Forms.DockStyle.Top;
            barcodeInputBar.Font = new System.Drawing.Font("Times New Roman", 9F);
            barcodeInputBar.Size = new System.Drawing.Size(770, 42);

            ExtraBarcodetextBox.Location = new System.Drawing.Point(2, 8);
            ExtraBarcodetextBox.PlaceholderText = "Pack Barcode";
            ExtraBarcodetextBox.Size = new System.Drawing.Size(145, 23);

            ExtraBarcodeTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ExtraBarcodeTypecomboBox.Items.AddRange(new object[] { "EAN-13", "UPC-A", "Code128", "QR", "Internal" });
            ExtraBarcodeTypecomboBox.Location = new System.Drawing.Point(153, 8);
            ExtraBarcodeTypecomboBox.Size = new System.Drawing.Size(88, 23);

            PackUnittextBox.Location = new System.Drawing.Point(247, 8);
            PackUnittextBox.PlaceholderText = "PACK/BOX";
            PackUnittextBox.Size = new System.Drawing.Size(74, 23);

            UnitMultipliernumericUpDown.DecimalPlaces = 3;
            UnitMultipliernumericUpDown.Location = new System.Drawing.Point(327, 8);
            UnitMultipliernumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            UnitMultipliernumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            UnitMultipliernumericUpDown.Size = new System.Drawing.Size(76, 23);
            UnitMultipliernumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });

            PackPriceOverridenumericUpDown.DecimalPlaces = 2;
            PackPriceOverridenumericUpDown.Location = new System.Drawing.Point(409, 8);
            PackPriceOverridenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            PackPriceOverridenumericUpDown.Size = new System.Drawing.Size(86, 23);

            AddBarcodebutton.Location = new System.Drawing.Point(502, 6);
            AddBarcodebutton.Size = new System.Drawing.Size(68, 28);
            AddBarcodebutton.Text = "+ Add";

            RemoveBarcodebutton.Location = new System.Drawing.Point(576, 6);
            RemoveBarcodebutton.Size = new System.Drawing.Size(78, 28);
            RemoveBarcodebutton.Text = "Remove";

            SaveBarcodesbutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            SaveBarcodesbutton.FlatAppearance.BorderSize = 0;
            SaveBarcodesbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            SaveBarcodesbutton.ForeColor = System.Drawing.Color.White;
            SaveBarcodesbutton.Location = new System.Drawing.Point(660, 6);
            SaveBarcodesbutton.Size = new System.Drawing.Size(102, 28);
            SaveBarcodesbutton.Text = "Save Barcodes";
            SaveBarcodesbutton.UseVisualStyleBackColor = false;

            BarcodesDataGridView.AllowUserToAddRows = false;
            BarcodesDataGridView.AllowUserToDeleteRows = false;
            BarcodesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            BarcodesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            BarcodesDataGridView.ReadOnly = true;
            BarcodesDataGridView.RowHeadersVisible = false;
            BarcodesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            ledgerGroup.BackColor = System.Drawing.Color.White;
            ledgerGroup.Controls.Add(MovementsDataGridView);
            ledgerGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            ledgerGroup.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            ledgerGroup.Padding = new System.Windows.Forms.Padding(10);
            ledgerGroup.Text = "Stock Movement Audit Ledger";

            MovementsDataGridView.AllowUserToAddRows = false;
            MovementsDataGridView.AllowUserToDeleteRows = false;
            MovementsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            MovementsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            MovementsDataGridView.ReadOnly = true;
            MovementsDataGridView.RowHeadersVisible = false;

            // ProductManagerGUI
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1400, 840);
            Controls.Add(mainSplitContainer);
            Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1120, 700);
            Name = "ProductManagerGUI";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Product & Inventory Manager - SuperMart Pro";

            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ProductDataGridView).EndInit();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            leftHeaderPanel.ResumeLayout(false);
            leftHeaderPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightTopBar.ResumeLayout(false);
            rightTopBar.PerformLayout();
            detailsTabControl.ResumeLayout(false);
            tabProfile.ResumeLayout(false);
            profileActionFooter.ResumeLayout(false);
            profileScrollPanel.ResumeLayout(false);
            profileScrollPanel.PerformLayout();
            profileTable.ResumeLayout(false);
            profileTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LastCostnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)AvgCostnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)SellingPricenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MRPnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MinPricenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)WholesalePricenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)VatPercentnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxDiscountnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReorderLevelnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReorderQtynumericUpDown).EndInit();
            profileFlagsPanel.ResumeLayout(false);
            profileFlagsPanel.PerformLayout();
            tabInventory.ResumeLayout(false);
            invScrollPanel.ResumeLayout(false);
            branchSettingsGroup.ResumeLayout(false);
            branchSettingsTable.ResumeLayout(false);
            branchSettingsTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BranchPriceOverridenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BranchReordernumericUpDown).EndInit();
            receiveBatchGroup.ResumeLayout(false);
            receiveBatchTable.ResumeLayout(false);
            receiveBatchTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ReceiveQtynumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BatchCostnumericUpDown).EndInit();
            adjustGroup.ResumeLayout(false);
            adjustTable.ResumeLayout(false);
            adjustTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AdjustQtynumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BranchInventoryDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)BatchesDataGridView).EndInit();
            tabBarcodesLedger.ResumeLayout(false);
            barcodesGroup.ResumeLayout(false);
            barcodeInputBar.ResumeLayout(false);
            barcodeInputBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UnitMultipliernumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)PackPriceOverridenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BarcodesDataGridView).EndInit();
            ledgerGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MovementsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel leftHeaderPanel;
        private System.Windows.Forms.Label DirectoryTitlelabel;
        private System.Windows.Forms.Button AddNewbutton;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.TextBox SearchtextBox;
        private System.Windows.Forms.Button Searchbutton;
        private System.Windows.Forms.Button ClearSearchbutton;
        private System.Windows.Forms.CheckBox ActiveOnlycheckBox;
        private System.Windows.Forms.Label StatusSummarylabel;
        private System.Windows.Forms.DataGridView ProductDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel rightTopBar;
        private System.Windows.Forms.Label SelectedProductTitlelabel;
        private System.Windows.Forms.Button CategoryBrandbutton;
        private System.Windows.Forms.Button Reloadbutton;
        private System.Windows.Forms.TabControl detailsTabControl;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.Panel profileActionFooter;
        private System.Windows.Forms.Button SaveProductbutton;
        private System.Windows.Forms.Button DeleteProductbutton;
        private System.Windows.Forms.Panel profileScrollPanel;
        private System.Windows.Forms.TableLayoutPanel profileTable;
        private System.Windows.Forms.Label labelProdID;
        private System.Windows.Forms.TextBox ProductIDtextBox;
        private System.Windows.Forms.Label labelSKU;
        private System.Windows.Forms.TextBox SKUtextBox;
        private System.Windows.Forms.Label labelBarcode;
        private System.Windows.Forms.TextBox BarcodetextBox;
        private System.Windows.Forms.Label labelShortName;
        private System.Windows.Forms.TextBox ShortNametextBox;
        private System.Windows.Forms.Label labelProdName;
        private System.Windows.Forms.TextBox ProductNametextBox;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.ComboBox CategorycomboBox;
        private System.Windows.Forms.Label labelBrand;
        private System.Windows.Forms.ComboBox BrandcomboBox;
        private System.Windows.Forms.Label labelProdType;
        private System.Windows.Forms.ComboBox ProductTypecomboBox;
        private System.Windows.Forms.Label labelBaseUnit;
        private System.Windows.Forms.ComboBox BaseUnitcomboBox;
        private System.Windows.Forms.Label labelPackSize;
        private System.Windows.Forms.TextBox PackSizeLabeltextBox;
        private System.Windows.Forms.Label labelStorage;
        private System.Windows.Forms.ComboBox StorageTypecomboBox;
        private System.Windows.Forms.Label labelLastCost;
        private System.Windows.Forms.NumericUpDown LastCostnumericUpDown;
        private System.Windows.Forms.Label labelAvgCost;
        private System.Windows.Forms.NumericUpDown AvgCostnumericUpDown;
        private System.Windows.Forms.Label labelSellPrice;
        private System.Windows.Forms.NumericUpDown SellingPricenumericUpDown;
        private System.Windows.Forms.Label labelMRP;
        private System.Windows.Forms.NumericUpDown MRPnumericUpDown;
        private System.Windows.Forms.Label labelMinPrice;
        private System.Windows.Forms.NumericUpDown MinPricenumericUpDown;
        private System.Windows.Forms.Label labelWholesale;
        private System.Windows.Forms.NumericUpDown WholesalePricenumericUpDown;
        private System.Windows.Forms.Label labelTaxCat;
        private System.Windows.Forms.ComboBox TaxCategorycomboBox;
        private System.Windows.Forms.Label labelHSCode;
        private System.Windows.Forms.TextBox HSCodetextBox;
        private System.Windows.Forms.Label labelVatPct;
        private System.Windows.Forms.NumericUpDown VatPercentnumericUpDown;
        private System.Windows.Forms.Label labelMaxDisc;
        private System.Windows.Forms.NumericUpDown MaxDiscountnumericUpDown;
        private System.Windows.Forms.Label labelReorderLvl;
        private System.Windows.Forms.NumericUpDown ReorderLevelnumericUpDown;
        private System.Windows.Forms.Label labelReorderQty;
        private System.Windows.Forms.NumericUpDown ReorderQtynumericUpDown;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox StatuscomboBox;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.TextBox DefaultSuppliertextBox;
        private System.Windows.Forms.Label labelFlags;
        private System.Windows.Forms.FlowLayoutPanel profileFlagsPanel;
        private System.Windows.Forms.CheckBox IsActivecheckBox;
        private System.Windows.Forms.CheckBox IsAvailableForSalecheckBox;
        private System.Windows.Forms.CheckBox IsTaxInclusivecheckBox;
        private System.Windows.Forms.CheckBox AllowDiscountcheckBox;
        private System.Windows.Forms.CheckBox AllowPriceOverridecheckBox;
        private System.Windows.Forms.CheckBox TrackExpirycheckBox;
        private System.Windows.Forms.CheckBox TrackBatchLotcheckBox;
        private System.Windows.Forms.CheckBox IsWeightedcheckBox;
        private System.Windows.Forms.CheckBox IsLoyaltyEligiblecheckBox;
        private System.Windows.Forms.CheckBox AllowReturncheckBox;
        private System.Windows.Forms.Label labelNotes;
        private System.Windows.Forms.TextBox NotestextBox;
        private System.Windows.Forms.TabPage tabInventory;
        private System.Windows.Forms.Panel invScrollPanel;
        private System.Windows.Forms.GroupBox branchSettingsGroup;
        private System.Windows.Forms.TableLayoutPanel branchSettingsTable;
        private System.Windows.Forms.Label labelInvBranch;
        private System.Windows.Forms.ComboBox BranchcomboBox;
        private System.Windows.Forms.Label labelAisle;
        private System.Windows.Forms.TextBox AisletextBox;
        private System.Windows.Forms.Label labelBin;
        private System.Windows.Forms.TextBox BinCodetextBox;
        private System.Windows.Forms.Label labelBranchPrice;
        private System.Windows.Forms.NumericUpDown BranchPriceOverridenumericUpDown;
        private System.Windows.Forms.Label labelBranchReorder;
        private System.Windows.Forms.NumericUpDown BranchReordernumericUpDown;
        private System.Windows.Forms.CheckBox BranchAvailablecheckBox;
        private System.Windows.Forms.Button SaveBranchSettingsbutton;
        private System.Windows.Forms.GroupBox receiveBatchGroup;
        private System.Windows.Forms.TableLayoutPanel receiveBatchTable;
        private System.Windows.Forms.Label labelBatchNo;
        private System.Windows.Forms.TextBox BatchNumbertextBox;
        private System.Windows.Forms.Label labelWhCode;
        private System.Windows.Forms.TextBox WarehouseCodetextBox;
        private System.Windows.Forms.Label labelRecQty;
        private System.Windows.Forms.NumericUpDown ReceiveQtynumericUpDown;
        private System.Windows.Forms.Label labelBatchCost;
        private System.Windows.Forms.NumericUpDown BatchCostnumericUpDown;
        private System.Windows.Forms.Label labelMfgDate;
        private System.Windows.Forms.DateTimePicker MfgDatedateTimePicker;
        private System.Windows.Forms.Label labelExpDate;
        private System.Windows.Forms.DateTimePicker ExpDatedateTimePicker;
        private System.Windows.Forms.Label labelPORef;
        private System.Windows.Forms.TextBox POReferencetextBox;
        private System.Windows.Forms.Button ReceiveBatchbutton;
        private System.Windows.Forms.GroupBox adjustGroup;
        private System.Windows.Forms.TableLayoutPanel adjustTable;
        private System.Windows.Forms.Label labelAdjType;
        private System.Windows.Forms.ComboBox MovementTypecomboBox;
        private System.Windows.Forms.Label labelAdjQty;
        private System.Windows.Forms.NumericUpDown AdjustQtynumericUpDown;
        private System.Windows.Forms.Label labelAdjReason;
        private System.Windows.Forms.TextBox AdjustReasontextBox;
        private System.Windows.Forms.TextBox AdjustReftextBox;
        private System.Windows.Forms.Button RecordAdjustmentbutton;
        private System.Windows.Forms.DataGridView BranchInventoryDataGridView;
        private System.Windows.Forms.DataGridView BatchesDataGridView;
        private System.Windows.Forms.TabPage tabBarcodesLedger;
        private System.Windows.Forms.GroupBox barcodesGroup;
        private System.Windows.Forms.Panel barcodeInputBar;
        private System.Windows.Forms.TextBox ExtraBarcodetextBox;
        private System.Windows.Forms.ComboBox ExtraBarcodeTypecomboBox;
        private System.Windows.Forms.TextBox PackUnittextBox;
        private System.Windows.Forms.NumericUpDown UnitMultipliernumericUpDown;
        private System.Windows.Forms.NumericUpDown PackPriceOverridenumericUpDown;
        private System.Windows.Forms.Button AddBarcodebutton;
        private System.Windows.Forms.Button RemoveBarcodebutton;
        private System.Windows.Forms.Button SaveBarcodesbutton;
        private System.Windows.Forms.DataGridView BarcodesDataGridView;
        private System.Windows.Forms.GroupBox ledgerGroup;
        private System.Windows.Forms.DataGridView MovementsDataGridView;
    }
}
