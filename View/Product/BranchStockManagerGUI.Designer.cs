namespace SuperMart_Pro.View.Product
{
    partial class BranchStockManagerGUI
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            headerPanel = new System.Windows.Forms.Panel();
            titleLabel = new System.Windows.Forms.Label();
            subtitleLabel = new System.Windows.Forms.Label();
            OpenAuditLedgerbutton = new System.Windows.Forms.Button();
            OpenProductCatalogbutton = new System.Windows.Forms.Button();
            Refreshbutton = new System.Windows.Forms.Button();
            Closebutton = new System.Windows.Forms.Button();

            kpiPanel = new System.Windows.Forms.Panel();
            kpiTable = new System.Windows.Forms.TableLayoutPanel();
            cardTotalSkus = new System.Windows.Forms.Panel();
            lblTotalSkusTitle = new System.Windows.Forms.Label();
            lblTotalSkusValue = new System.Windows.Forms.Label();
            cardLowStock = new System.Windows.Forms.Panel();
            lblLowStockTitle = new System.Windows.Forms.Label();
            lblLowStockValue = new System.Windows.Forms.Label();
            cardExpiring = new System.Windows.Forms.Panel();
            lblExpiringTitle = new System.Windows.Forms.Label();
            lblExpiringValue = new System.Windows.Forms.Label();
            cardStockValue = new System.Windows.Forms.Panel();
            lblStockValueTitle = new System.Windows.Forms.Label();
            lblStockValueTotal = new System.Windows.Forms.Label();

            filterPanel = new System.Windows.Forms.Panel();
            filterTable = new System.Windows.Forms.TableLayoutPanel();
            lblFilterBranch = new System.Windows.Forms.Label();
            BranchcomboBox = new System.Windows.Forms.ComboBox();
            lblFilterSearch = new System.Windows.Forms.Label();
            SearchtextBox = new System.Windows.Forms.TextBox();
            lblExpiryFilter = new System.Windows.Forms.Label();
            ExpiryFiltercomboBox = new System.Windows.Forms.ComboBox();
            LowStockOnlycheckBox = new System.Windows.Forms.CheckBox();
            ClearFilterbutton = new System.Windows.Forms.Button();

            dashboardTabs = new System.Windows.Forms.TabControl();
            tabBranchStock = new System.Windows.Forms.TabPage();
            BranchStockDataGridView = new System.Windows.Forms.DataGridView();
            colStkBranch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkProdID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkOnHand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkReserved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkCostValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkAisle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStkBin = new System.Windows.Forms.DataGridViewTextBoxColumn();

            branchEditorPanel = new System.Windows.Forms.Panel();
            branchEditorTable = new System.Windows.Forms.TableLayoutPanel();
            lblSelectedSku = new System.Windows.Forms.Label();
            lblAisleEdit = new System.Windows.Forms.Label();
            AisletextBox = new System.Windows.Forms.TextBox();
            lblBinEdit = new System.Windows.Forms.Label();
            BinCodetextBox = new System.Windows.Forms.TextBox();
            lblPriceEdit = new System.Windows.Forms.Label();
            BranchPriceOverridenumericUpDown = new System.Windows.Forms.NumericUpDown();
            lblReorderEdit = new System.Windows.Forms.Label();
            BranchReordernumericUpDown = new System.Windows.Forms.NumericUpDown();
            BranchAvailablecheckBox = new System.Windows.Forms.CheckBox();
            SaveBranchSettingsbutton = new System.Windows.Forms.Button();

            tabBatches = new System.Windows.Forms.TabPage();
            BatchAlertDataGridView = new System.Windows.Forms.DataGridView();
            colBatID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatBranch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatProdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatWarehouse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatExpiry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatDaysLeft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatRemaining = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBatStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            batchActionPanel = new System.Windows.Forms.Panel();
            batchActionTable = new System.Windows.Forms.TableLayoutPanel();
            lblSelectedBatch = new System.Windows.Forms.Label();
            MarkActivebutton = new System.Windows.Forms.Button();
            Quarantinebutton = new System.Windows.Forms.Button();
            MarkExpiredbutton = new System.Windows.Forms.Button();
            MarkRecalledbutton = new System.Windows.Forms.Button();

            headerPanel.SuspendLayout();
            kpiPanel.SuspendLayout();
            kpiTable.SuspendLayout();
            cardTotalSkus.SuspendLayout();
            cardLowStock.SuspendLayout();
            cardExpiring.SuspendLayout();
            cardStockValue.SuspendLayout();
            filterPanel.SuspendLayout();
            filterTable.SuspendLayout();
            dashboardTabs.SuspendLayout();
            tabBranchStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BranchStockDataGridView).BeginInit();
            branchEditorPanel.SuspendLayout();
            branchEditorTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BranchPriceOverridenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BranchReordernumericUpDown).BeginInit();
            tabBatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BatchAlertDataGridView).BeginInit();
            batchActionPanel.SuspendLayout();
            batchActionTable.SuspendLayout();
            SuspendLayout();

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            headerStyle.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;

            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            rowStyle.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 49, 83);

            // Header
            headerPanel.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            headerPanel.Controls.Add(Closebutton);
            headerPanel.Controls.Add(Refreshbutton);
            headerPanel.Controls.Add(OpenProductCatalogbutton);
            headerPanel.Controls.Add(OpenAuditLedgerbutton);
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new System.Drawing.Size(1360, 70);

            titleLabel.AutoSize = true;
            titleLabel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            titleLabel.ForeColor = System.Drawing.Color.White;
            titleLabel.Location = new System.Drawing.Point(20, 10);
            titleLabel.Name = "titleLabel";
            titleLabel.Text = "Branch Stock && Expiry Dashboard";

            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(204, 219, 238);
            subtitleLabel.Location = new System.Drawing.Point(22, 42);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Text = "Monitor branch-level stock, low-stock reorder alerts, shelf locations, and expiring FEFO batches.";

            OpenAuditLedgerbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            OpenAuditLedgerbutton.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            OpenAuditLedgerbutton.FlatAppearance.BorderSize = 0;
            OpenAuditLedgerbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            OpenAuditLedgerbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            OpenAuditLedgerbutton.ForeColor = System.Drawing.Color.White;
            OpenAuditLedgerbutton.Location = new System.Drawing.Point(858, 17);
            OpenAuditLedgerbutton.Name = "OpenAuditLedgerbutton";
            OpenAuditLedgerbutton.Size = new System.Drawing.Size(142, 34);
            OpenAuditLedgerbutton.Text = "Stock Audit Ledger";
            OpenAuditLedgerbutton.UseVisualStyleBackColor = false;

            OpenProductCatalogbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            OpenProductCatalogbutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            OpenProductCatalogbutton.FlatAppearance.BorderSize = 0;
            OpenProductCatalogbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            OpenProductCatalogbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            OpenProductCatalogbutton.ForeColor = System.Drawing.Color.White;
            OpenProductCatalogbutton.Location = new System.Drawing.Point(1008, 17);
            OpenProductCatalogbutton.Name = "OpenProductCatalogbutton";
            OpenProductCatalogbutton.Size = new System.Drawing.Size(132, 34);
            OpenProductCatalogbutton.Text = "Product Catalog";
            OpenProductCatalogbutton.UseVisualStyleBackColor = false;

            Refreshbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Refreshbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            Refreshbutton.FlatAppearance.BorderSize = 0;
            Refreshbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Refreshbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            Refreshbutton.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            Refreshbutton.Location = new System.Drawing.Point(1148, 17);
            Refreshbutton.Name = "Refreshbutton";
            Refreshbutton.Size = new System.Drawing.Size(90, 34);
            Refreshbutton.Text = "Refresh";
            Refreshbutton.UseVisualStyleBackColor = false;

            Closebutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Closebutton.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            Closebutton.FlatAppearance.BorderSize = 0;
            Closebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Closebutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            Closebutton.ForeColor = System.Drawing.Color.White;
            Closebutton.Location = new System.Drawing.Point(1246, 17);
            Closebutton.Name = "Closebutton";
            Closebutton.Size = new System.Drawing.Size(94, 34);
            Closebutton.Text = "Close";
            Closebutton.UseVisualStyleBackColor = false;

            // KPI Cards
            kpiPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            kpiPanel.Controls.Add(kpiTable);
            kpiPanel.Dock = System.Windows.Forms.DockStyle.Top;
            kpiPanel.Name = "kpiPanel";
            kpiPanel.Padding = new System.Windows.Forms.Padding(14, 10, 14, 6);
            kpiPanel.Size = new System.Drawing.Size(1360, 88);

            kpiTable.ColumnCount = 4;
            kpiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            kpiTable.Controls.Add(cardTotalSkus, 0, 0);
            kpiTable.Controls.Add(cardLowStock, 1, 0);
            kpiTable.Controls.Add(cardExpiring, 2, 0);
            kpiTable.Controls.Add(cardStockValue, 3, 0);
            kpiTable.Dock = System.Windows.Forms.DockStyle.Fill;
            kpiTable.Name = "kpiTable";
            kpiTable.RowCount = 1;
            kpiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            cardTotalSkus.BackColor = System.Drawing.Color.White;
            cardTotalSkus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardTotalSkus.Controls.Add(lblTotalSkusValue);
            cardTotalSkus.Controls.Add(lblTotalSkusTitle);
            cardTotalSkus.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalSkus.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardTotalSkus.Name = "cardTotalSkus";
            lblTotalSkusTitle.AutoSize = true;
            lblTotalSkusTitle.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblTotalSkusTitle.ForeColor = System.Drawing.Color.FromArgb(90, 105, 120);
            lblTotalSkusTitle.Location = new System.Drawing.Point(12, 8);
            lblTotalSkusTitle.Name = "lblTotalSkusTitle";
            lblTotalSkusTitle.Text = "Branch Stock Records";
            lblTotalSkusValue.AutoSize = true;
            lblTotalSkusValue.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            lblTotalSkusValue.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            lblTotalSkusValue.Location = new System.Drawing.Point(12, 30);
            lblTotalSkusValue.Name = "lblTotalSkusValue";
            lblTotalSkusValue.Text = "0";

            cardLowStock.BackColor = System.Drawing.Color.White;
            cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardLowStock.Controls.Add(lblLowStockValue);
            cardLowStock.Controls.Add(lblLowStockTitle);
            cardLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            cardLowStock.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            cardLowStock.Name = "cardLowStock";
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(90, 105, 120);
            lblLowStockTitle.Location = new System.Drawing.Point(12, 8);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Text = "Low Stock Alerts";
            lblLowStockValue.AutoSize = true;
            lblLowStockValue.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            lblLowStockValue.ForeColor = System.Drawing.Color.FromArgb(200, 35, 51);
            lblLowStockValue.Location = new System.Drawing.Point(12, 30);
            lblLowStockValue.Name = "lblLowStockValue";
            lblLowStockValue.Text = "0";

            cardExpiring.BackColor = System.Drawing.Color.White;
            cardExpiring.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardExpiring.Controls.Add(lblExpiringValue);
            cardExpiring.Controls.Add(lblExpiringTitle);
            cardExpiring.Dock = System.Windows.Forms.DockStyle.Fill;
            cardExpiring.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            cardExpiring.Name = "cardExpiring";
            lblExpiringTitle.AutoSize = true;
            lblExpiringTitle.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblExpiringTitle.ForeColor = System.Drawing.Color.FromArgb(90, 105, 120);
            lblExpiringTitle.Location = new System.Drawing.Point(12, 8);
            lblExpiringTitle.Name = "lblExpiringTitle";
            lblExpiringTitle.Text = "Batches Shown / Expiring";
            lblExpiringValue.AutoSize = true;
            lblExpiringValue.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            lblExpiringValue.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            lblExpiringValue.Location = new System.Drawing.Point(12, 30);
            lblExpiringValue.Name = "lblExpiringValue";
            lblExpiringValue.Text = "0";

            cardStockValue.BackColor = System.Drawing.Color.White;
            cardStockValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardStockValue.Controls.Add(lblStockValueTotal);
            cardStockValue.Controls.Add(lblStockValueTitle);
            cardStockValue.Dock = System.Windows.Forms.DockStyle.Fill;
            cardStockValue.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            cardStockValue.Name = "cardStockValue";
            lblStockValueTitle.AutoSize = true;
            lblStockValueTitle.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblStockValueTitle.ForeColor = System.Drawing.Color.FromArgb(90, 105, 120);
            lblStockValueTitle.Location = new System.Drawing.Point(12, 8);
            lblStockValueTitle.Name = "lblStockValueTitle";
            lblStockValueTitle.Text = "Total Stock Cost Value";
            lblStockValueTotal.AutoSize = true;
            lblStockValueTotal.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            lblStockValueTotal.ForeColor = System.Drawing.Color.FromArgb(20, 120, 60);
            lblStockValueTotal.Location = new System.Drawing.Point(12, 30);
            lblStockValueTotal.Name = "lblStockValueTotal";
            lblStockValueTotal.Text = "0.00";

            // Filter Bar
            filterPanel.BackColor = System.Drawing.Color.White;
            filterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            filterPanel.Controls.Add(filterTable);
            filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            filterPanel.Name = "filterPanel";
            filterPanel.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            filterPanel.Size = new System.Drawing.Size(1360, 54);

            filterTable.ColumnCount = 8;
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            filterTable.Controls.Add(lblFilterBranch, 0, 0);
            filterTable.Controls.Add(BranchcomboBox, 1, 0);
            filterTable.Controls.Add(lblFilterSearch, 2, 0);
            filterTable.Controls.Add(SearchtextBox, 3, 0);
            filterTable.Controls.Add(lblExpiryFilter, 4, 0);
            filterTable.Controls.Add(ExpiryFiltercomboBox, 5, 0);
            filterTable.Controls.Add(LowStockOnlycheckBox, 6, 0);
            filterTable.Controls.Add(ClearFilterbutton, 7, 0);
            filterTable.Dock = System.Windows.Forms.DockStyle.Fill;
            filterTable.Name = "filterTable";
            filterTable.RowCount = 1;
            filterTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            lblFilterBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblFilterBranch.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblFilterBranch.Name = "lblFilterBranch";
            lblFilterBranch.Text = "Branch:";
            lblFilterBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BranchcomboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BranchcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            BranchcomboBox.Margin = new System.Windows.Forms.Padding(0, 3, 10, 3);
            BranchcomboBox.Name = "BranchcomboBox";

            lblFilterSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblFilterSearch.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblFilterSearch.Name = "lblFilterSearch";
            lblFilterSearch.Text = "Search:";
            lblFilterSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            SearchtextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SearchtextBox.Margin = new System.Windows.Forms.Padding(0, 3, 10, 3);
            SearchtextBox.Name = "SearchtextBox";
            SearchtextBox.PlaceholderText = "SKU, Barcode, Product, Category, Batch, Aisle...";

            lblExpiryFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            lblExpiryFilter.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblExpiryFilter.Name = "lblExpiryFilter";
            lblExpiryFilter.Text = "Expiry Scope:";
            lblExpiryFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ExpiryFiltercomboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ExpiryFiltercomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ExpiryFiltercomboBox.Items.AddRange(new object[] { "All Active Batches", "Expired / <= 7 Days", "<= 15 Days", "<= 30 Days", "<= 60 Days", "All Batches (Incl. Closed)" });
            ExpiryFiltercomboBox.Margin = new System.Windows.Forms.Padding(0, 3, 10, 3);
            ExpiryFiltercomboBox.Name = "ExpiryFiltercomboBox";

            LowStockOnlycheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LowStockOnlycheckBox.AutoSize = true;
            LowStockOnlycheckBox.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            LowStockOnlycheckBox.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            LowStockOnlycheckBox.Name = "LowStockOnlycheckBox";
            LowStockOnlycheckBox.Text = "Low Stock Only";

            ClearFilterbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            ClearFilterbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            ClearFilterbutton.FlatAppearance.BorderSize = 0;
            ClearFilterbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearFilterbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            ClearFilterbutton.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            ClearFilterbutton.Name = "ClearFilterbutton";
            ClearFilterbutton.Text = "Reset Filters";
            ClearFilterbutton.UseVisualStyleBackColor = false;

            // Tabs
            dashboardTabs.Controls.Add(tabBranchStock);
            dashboardTabs.Controls.Add(tabBatches);
            dashboardTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardTabs.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            dashboardTabs.Name = "dashboardTabs";
            dashboardTabs.Padding = new System.Drawing.Point(16, 6);

            // Tab 1: Branch Stock Levels
            tabBranchStock.BackColor = System.Drawing.Color.White;
            tabBranchStock.Controls.Add(BranchStockDataGridView);
            tabBranchStock.Controls.Add(branchEditorPanel);
            tabBranchStock.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            tabBranchStock.Name = "tabBranchStock";
            tabBranchStock.Padding = new System.Windows.Forms.Padding(10);
            tabBranchStock.Text = "Branch Stock Levels";

            BranchStockDataGridView.AllowUserToAddRows = false;
            BranchStockDataGridView.AllowUserToDeleteRows = false;
            BranchStockDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            BranchStockDataGridView.BackgroundColor = System.Drawing.Color.White;
            BranchStockDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            BranchStockDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            BranchStockDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            BranchStockDataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            BranchStockDataGridView.ColumnHeadersHeight = 34;
            BranchStockDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            BranchStockDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colStkBranch, colStkProdID, colStkSKU, colStkName, colStkCategory, colStkUnit,
                colStkOnHand, colStkReserved, colStkAvailable, colStkReorder, colStkPrice, colStkCostValue,
                colStkAisle, colStkBin
            });
            BranchStockDataGridView.DefaultCellStyle = rowStyle;
            BranchStockDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchStockDataGridView.EnableHeadersVisualStyles = false;
            BranchStockDataGridView.GridColor = System.Drawing.Color.FromArgb(229, 234, 240);
            BranchStockDataGridView.MultiSelect = false;
            BranchStockDataGridView.Name = "BranchStockDataGridView";
            BranchStockDataGridView.ReadOnly = true;
            BranchStockDataGridView.RowHeadersVisible = false;
            BranchStockDataGridView.RowTemplate.Height = 30;
            BranchStockDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            colStkBranch.DataPropertyName = "BranchID";
            colStkBranch.FillWeight = 65F;
            colStkBranch.HeaderText = "Branch";
            colStkBranch.Name = "colStkBranch";
            colStkProdID.DataPropertyName = "ProductID";
            colStkProdID.FillWeight = 78F;
            colStkProdID.HeaderText = "Product ID";
            colStkProdID.Name = "colStkProdID";
            colStkSKU.DataPropertyName = "SKU";
            colStkSKU.FillWeight = 82F;
            colStkSKU.HeaderText = "SKU";
            colStkSKU.Name = "colStkSKU";
            colStkName.DataPropertyName = "ProductName";
            colStkName.FillWeight = 140F;
            colStkName.HeaderText = "Product Name";
            colStkName.Name = "colStkName";
            colStkCategory.DataPropertyName = "CategoryName";
            colStkCategory.FillWeight = 85F;
            colStkCategory.HeaderText = "Category";
            colStkCategory.Name = "colStkCategory";
            colStkUnit.DataPropertyName = "BaseUnit";
            colStkUnit.FillWeight = 45F;
            colStkUnit.HeaderText = "Unit";
            colStkUnit.Name = "colStkUnit";
            colStkOnHand.DataPropertyName = "StockQuantity";
            colStkOnHand.FillWeight = 62F;
            colStkOnHand.HeaderText = "On Hand";
            colStkOnHand.Name = "colStkOnHand";
            colStkReserved.DataPropertyName = "ReservedQuantity";
            colStkReserved.FillWeight = 62F;
            colStkReserved.HeaderText = "Reserved";
            colStkReserved.Name = "colStkReserved";
            colStkAvailable.DataPropertyName = "AvailableForSaleQuantity";
            colStkAvailable.FillWeight = 65F;
            colStkAvailable.HeaderText = "Available";
            colStkAvailable.Name = "colStkAvailable";
            colStkReorder.DataPropertyName = "EffectiveReorderLevel";
            colStkReorder.FillWeight = 62F;
            colStkReorder.HeaderText = "Reorder";
            colStkReorder.Name = "colStkReorder";
            colStkPrice.DataPropertyName = "EffectiveSellingPrice";
            colStkPrice.FillWeight = 65F;
            colStkPrice.HeaderText = "Sell Price";
            colStkPrice.Name = "colStkPrice";
            colStkCostValue.DataPropertyName = "StockCostValue";
            colStkCostValue.FillWeight = 72F;
            colStkCostValue.HeaderText = "Cost Value";
            colStkCostValue.Name = "colStkCostValue";
            colStkAisle.DataPropertyName = "AisleLocation";
            colStkAisle.FillWeight = 65F;
            colStkAisle.HeaderText = "Aisle";
            colStkAisle.Name = "colStkAisle";
            colStkBin.DataPropertyName = "BinCode";
            colStkBin.FillWeight = 60F;
            colStkBin.HeaderText = "Bin";
            colStkBin.Name = "colStkBin";

            branchEditorPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            branchEditorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            branchEditorPanel.Controls.Add(branchEditorTable);
            branchEditorPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            branchEditorPanel.Name = "branchEditorPanel";
            branchEditorPanel.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            branchEditorPanel.Size = new System.Drawing.Size(1332, 76);

            branchEditorTable.ColumnCount = 11;
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            branchEditorTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 158F));
            branchEditorTable.Controls.Add(lblSelectedSku, 0, 0);
            branchEditorTable.Controls.Add(lblAisleEdit, 1, 0);
            branchEditorTable.Controls.Add(AisletextBox, 2, 0);
            branchEditorTable.Controls.Add(lblBinEdit, 3, 0);
            branchEditorTable.Controls.Add(BinCodetextBox, 4, 0);
            branchEditorTable.Controls.Add(lblPriceEdit, 5, 0);
            branchEditorTable.Controls.Add(BranchPriceOverridenumericUpDown, 6, 0);
            branchEditorTable.Controls.Add(lblReorderEdit, 7, 0);
            branchEditorTable.Controls.Add(BranchReordernumericUpDown, 8, 0);
            branchEditorTable.Controls.Add(BranchAvailablecheckBox, 9, 0);
            branchEditorTable.Controls.Add(SaveBranchSettingsbutton, 10, 0);
            branchEditorTable.Dock = System.Windows.Forms.DockStyle.Fill;
            branchEditorTable.Name = "branchEditorTable";
            branchEditorTable.RowCount = 1;
            branchEditorTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            lblSelectedSku.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSelectedSku.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblSelectedSku.Name = "lblSelectedSku";
            lblSelectedSku.Text = "Select a branch row to edit shelf/price";
            lblSelectedSku.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            lblAisleEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAisleEdit.Name = "lblAisleEdit";
            lblAisleEdit.Text = "Aisle:";
            lblAisleEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            AisletextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            AisletextBox.Name = "AisletextBox";

            lblBinEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBinEdit.Name = "lblBinEdit";
            lblBinEdit.Text = "Bin:";
            lblBinEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            BinCodetextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BinCodetextBox.Name = "BinCodetextBox";

            lblPriceEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            lblPriceEdit.Name = "lblPriceEdit";
            lblPriceEdit.Text = "Price Override:";
            lblPriceEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            BranchPriceOverridenumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BranchPriceOverridenumericUpDown.DecimalPlaces = 2;
            BranchPriceOverridenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            BranchPriceOverridenumericUpDown.Name = "BranchPriceOverridenumericUpDown";

            lblReorderEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            lblReorderEdit.Name = "lblReorderEdit";
            lblReorderEdit.Text = "Reorder Lvl:";
            lblReorderEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            BranchReordernumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BranchReordernumericUpDown.DecimalPlaces = 3;
            BranchReordernumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            BranchReordernumericUpDown.Name = "BranchReordernumericUpDown";

            BranchAvailablecheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BranchAvailablecheckBox.AutoSize = true;
            BranchAvailablecheckBox.Checked = true;
            BranchAvailablecheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            BranchAvailablecheckBox.Name = "BranchAvailablecheckBox";
            BranchAvailablecheckBox.Text = "Sellable";

            SaveBranchSettingsbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            SaveBranchSettingsbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            SaveBranchSettingsbutton.FlatAppearance.BorderSize = 0;
            SaveBranchSettingsbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            SaveBranchSettingsbutton.Font = new System.Drawing.Font("Times New Roman", 9.2F, System.Drawing.FontStyle.Bold);
            SaveBranchSettingsbutton.ForeColor = System.Drawing.Color.White;
            SaveBranchSettingsbutton.Margin = new System.Windows.Forms.Padding(6, 10, 0, 10);
            SaveBranchSettingsbutton.Name = "SaveBranchSettingsbutton";
            SaveBranchSettingsbutton.Text = "Save Shelf Settings";
            SaveBranchSettingsbutton.UseVisualStyleBackColor = false;

            // Tab 2: Batches
            tabBatches.BackColor = System.Drawing.Color.White;
            tabBatches.Controls.Add(BatchAlertDataGridView);
            tabBatches.Controls.Add(batchActionPanel);
            tabBatches.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            tabBatches.Name = "tabBatches";
            tabBatches.Padding = new System.Windows.Forms.Padding(10);
            tabBatches.Text = "Expiring && Active Batches (FEFO)";

            BatchAlertDataGridView.AllowUserToAddRows = false;
            BatchAlertDataGridView.AllowUserToDeleteRows = false;
            BatchAlertDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            BatchAlertDataGridView.BackgroundColor = System.Drawing.Color.White;
            BatchAlertDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            BatchAlertDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            BatchAlertDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            BatchAlertDataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            BatchAlertDataGridView.ColumnHeadersHeight = 34;
            BatchAlertDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            BatchAlertDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colBatID, colBatBranch, colBatSKU, colBatProdName, colBatNumber, colBatWarehouse,
                colBatExpiry, colBatDaysLeft, colBatRemaining, colBatCost, colBatStatus
            });
            BatchAlertDataGridView.DefaultCellStyle = rowStyle;
            BatchAlertDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            BatchAlertDataGridView.EnableHeadersVisualStyles = false;
            BatchAlertDataGridView.GridColor = System.Drawing.Color.FromArgb(229, 234, 240);
            BatchAlertDataGridView.MultiSelect = false;
            BatchAlertDataGridView.Name = "BatchAlertDataGridView";
            BatchAlertDataGridView.ReadOnly = true;
            BatchAlertDataGridView.RowHeadersVisible = false;
            BatchAlertDataGridView.RowTemplate.Height = 30;
            BatchAlertDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            colBatID.DataPropertyName = "BatchID";
            colBatID.FillWeight = 78F;
            colBatID.HeaderText = "Batch ID";
            colBatID.Name = "colBatID";
            colBatBranch.DataPropertyName = "BranchID";
            colBatBranch.FillWeight = 62F;
            colBatBranch.HeaderText = "Branch";
            colBatBranch.Name = "colBatBranch";
            colBatSKU.DataPropertyName = "SKU";
            colBatSKU.FillWeight = 80F;
            colBatSKU.HeaderText = "SKU";
            colBatSKU.Name = "colBatSKU";
            colBatProdName.DataPropertyName = "ProductName";
            colBatProdName.FillWeight = 135F;
            colBatProdName.HeaderText = "Product Name";
            colBatProdName.Name = "colBatProdName";
            colBatNumber.DataPropertyName = "BatchNumber";
            colBatNumber.FillWeight = 90F;
            colBatNumber.HeaderText = "Batch / Lot #";
            colBatNumber.Name = "colBatNumber";
            colBatWarehouse.DataPropertyName = "AssignedWarehouseCode";
            colBatWarehouse.FillWeight = 78F;
            colBatWarehouse.HeaderText = "Warehouse";
            colBatWarehouse.Name = "colBatWarehouse";
            colBatExpiry.DataPropertyName = "ExpiryDate";
            colBatExpiry.FillWeight = 80F;
            colBatExpiry.HeaderText = "Expiry Date";
            colBatExpiry.Name = "colBatExpiry";
            colBatDaysLeft.DataPropertyName = "DaysUntilExpiry";
            colBatDaysLeft.FillWeight = 62F;
            colBatDaysLeft.HeaderText = "Days Left";
            colBatDaysLeft.Name = "colBatDaysLeft";
            colBatRemaining.DataPropertyName = "QuantityRemaining";
            colBatRemaining.FillWeight = 68F;
            colBatRemaining.HeaderText = "Remaining";
            colBatRemaining.Name = "colBatRemaining";
            colBatCost.DataPropertyName = "UnitCostPrice";
            colBatCost.FillWeight = 64F;
            colBatCost.HeaderText = "Unit Cost";
            colBatCost.Name = "colBatCost";
            colBatStatus.DataPropertyName = "BatchStatus";
            colBatStatus.FillWeight = 70F;
            colBatStatus.HeaderText = "Status";
            colBatStatus.Name = "colBatStatus";

            batchActionPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            batchActionPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            batchActionPanel.Controls.Add(batchActionTable);
            batchActionPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            batchActionPanel.Name = "batchActionPanel";
            batchActionPanel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            batchActionPanel.Size = new System.Drawing.Size(1332, 56);

            batchActionTable.ColumnCount = 5;
            batchActionTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            batchActionTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            batchActionTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            batchActionTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            batchActionTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            batchActionTable.Controls.Add(lblSelectedBatch, 0, 0);
            batchActionTable.Controls.Add(MarkActivebutton, 1, 0);
            batchActionTable.Controls.Add(Quarantinebutton, 2, 0);
            batchActionTable.Controls.Add(MarkExpiredbutton, 3, 0);
            batchActionTable.Controls.Add(MarkRecalledbutton, 4, 0);
            batchActionTable.Dock = System.Windows.Forms.DockStyle.Fill;
            batchActionTable.Name = "batchActionTable";
            batchActionTable.RowCount = 1;
            batchActionTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            lblSelectedBatch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSelectedBatch.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblSelectedBatch.Name = "lblSelectedBatch";
            lblSelectedBatch.Text = "Select a batch row to update status:";
            lblSelectedBatch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            MarkActivebutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            MarkActivebutton.Dock = System.Windows.Forms.DockStyle.Fill;
            MarkActivebutton.FlatAppearance.BorderSize = 0;
            MarkActivebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MarkActivebutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            MarkActivebutton.ForeColor = System.Drawing.Color.White;
            MarkActivebutton.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            MarkActivebutton.Name = "MarkActivebutton";
            MarkActivebutton.Text = "Set Active";
            MarkActivebutton.UseVisualStyleBackColor = false;

            Quarantinebutton.BackColor = System.Drawing.Color.FromArgb(180, 83, 9);
            Quarantinebutton.Dock = System.Windows.Forms.DockStyle.Fill;
            Quarantinebutton.FlatAppearance.BorderSize = 0;
            Quarantinebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Quarantinebutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Quarantinebutton.ForeColor = System.Drawing.Color.White;
            Quarantinebutton.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            Quarantinebutton.Name = "Quarantinebutton";
            Quarantinebutton.Text = "Quarantine";
            Quarantinebutton.UseVisualStyleBackColor = false;

            MarkExpiredbutton.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            MarkExpiredbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            MarkExpiredbutton.FlatAppearance.BorderSize = 0;
            MarkExpiredbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MarkExpiredbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            MarkExpiredbutton.ForeColor = System.Drawing.Color.White;
            MarkExpiredbutton.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            MarkExpiredbutton.Name = "MarkExpiredbutton";
            MarkExpiredbutton.Text = "Mark Expired";
            MarkExpiredbutton.UseVisualStyleBackColor = false;

            MarkRecalledbutton.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            MarkRecalledbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            MarkRecalledbutton.FlatAppearance.BorderSize = 0;
            MarkRecalledbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MarkRecalledbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            MarkRecalledbutton.ForeColor = System.Drawing.Color.White;
            MarkRecalledbutton.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            MarkRecalledbutton.Name = "MarkRecalledbutton";
            MarkRecalledbutton.Text = "Mark Recalled";
            MarkRecalledbutton.UseVisualStyleBackColor = false;

            // BranchStockManagerGUI
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1360, 820);
            Controls.Add(dashboardTabs);
            Controls.Add(filterPanel);
            Controls.Add(kpiPanel);
            Controls.Add(headerPanel);
            Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1120, 680);
            Name = "BranchStockManagerGUI";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Branch Stock & Expiry Dashboard - SuperMart Pro";

            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            kpiPanel.ResumeLayout(false);
            kpiTable.ResumeLayout(false);
            cardTotalSkus.ResumeLayout(false);
            cardTotalSkus.PerformLayout();
            cardLowStock.ResumeLayout(false);
            cardLowStock.PerformLayout();
            cardExpiring.ResumeLayout(false);
            cardExpiring.PerformLayout();
            cardStockValue.ResumeLayout(false);
            cardStockValue.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterTable.ResumeLayout(false);
            filterTable.PerformLayout();
            dashboardTabs.ResumeLayout(false);
            tabBranchStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)BranchStockDataGridView).EndInit();
            branchEditorPanel.ResumeLayout(false);
            branchEditorTable.ResumeLayout(false);
            branchEditorTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BranchPriceOverridenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BranchReordernumericUpDown).EndInit();
            tabBatches.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)BatchAlertDataGridView).EndInit();
            batchActionPanel.ResumeLayout(false);
            batchActionTable.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Button OpenAuditLedgerbutton;
        private System.Windows.Forms.Button OpenProductCatalogbutton;
        private System.Windows.Forms.Button Refreshbutton;
        private System.Windows.Forms.Button Closebutton;
        private System.Windows.Forms.Panel kpiPanel;
        private System.Windows.Forms.TableLayoutPanel kpiTable;
        private System.Windows.Forms.Panel cardTotalSkus;
        private System.Windows.Forms.Label lblTotalSkusTitle;
        private System.Windows.Forms.Label lblTotalSkusValue;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Panel cardExpiring;
        private System.Windows.Forms.Label lblExpiringTitle;
        private System.Windows.Forms.Label lblExpiringValue;
        private System.Windows.Forms.Panel cardStockValue;
        private System.Windows.Forms.Label lblStockValueTitle;
        private System.Windows.Forms.Label lblStockValueTotal;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.TableLayoutPanel filterTable;
        private System.Windows.Forms.Label lblFilterBranch;
        private System.Windows.Forms.ComboBox BranchcomboBox;
        private System.Windows.Forms.Label lblFilterSearch;
        private System.Windows.Forms.TextBox SearchtextBox;
        private System.Windows.Forms.Label lblExpiryFilter;
        private System.Windows.Forms.ComboBox ExpiryFiltercomboBox;
        private System.Windows.Forms.CheckBox LowStockOnlycheckBox;
        private System.Windows.Forms.Button ClearFilterbutton;
        private System.Windows.Forms.TabControl dashboardTabs;
        private System.Windows.Forms.TabPage tabBranchStock;
        private System.Windows.Forms.DataGridView BranchStockDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkBranch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkProdID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkOnHand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkReserved;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkReorder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkCostValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkAisle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStkBin;
        private System.Windows.Forms.Panel branchEditorPanel;
        private System.Windows.Forms.TableLayoutPanel branchEditorTable;
        private System.Windows.Forms.Label lblSelectedSku;
        private System.Windows.Forms.Label lblAisleEdit;
        private System.Windows.Forms.TextBox AisletextBox;
        private System.Windows.Forms.Label lblBinEdit;
        private System.Windows.Forms.TextBox BinCodetextBox;
        private System.Windows.Forms.Label lblPriceEdit;
        private System.Windows.Forms.NumericUpDown BranchPriceOverridenumericUpDown;
        private System.Windows.Forms.Label lblReorderEdit;
        private System.Windows.Forms.NumericUpDown BranchReordernumericUpDown;
        private System.Windows.Forms.CheckBox BranchAvailablecheckBox;
        private System.Windows.Forms.Button SaveBranchSettingsbutton;
        private System.Windows.Forms.TabPage tabBatches;
        private System.Windows.Forms.DataGridView BatchAlertDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatBranch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatProdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatWarehouse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatExpiry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatDaysLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatRemaining;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatStatus;
        private System.Windows.Forms.Panel batchActionPanel;
        private System.Windows.Forms.TableLayoutPanel batchActionTable;
        private System.Windows.Forms.Label lblSelectedBatch;
        private System.Windows.Forms.Button MarkActivebutton;
        private System.Windows.Forms.Button Quarantinebutton;
        private System.Windows.Forms.Button MarkExpiredbutton;
        private System.Windows.Forms.Button MarkRecalledbutton;
    }
}
