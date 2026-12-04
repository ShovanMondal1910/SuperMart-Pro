namespace SuperMart_Pro.View.Product
{
    partial class StockAuditLedgerGUI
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
            System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();

            headerPanel = new System.Windows.Forms.Panel();
            titleLabel = new System.Windows.Forms.Label();
            subtitleLabel = new System.Windows.Forms.Label();
            ExportCsvbutton = new System.Windows.Forms.Button();
            Refreshbutton = new System.Windows.Forms.Button();
            Closebutton = new System.Windows.Forms.Button();

            filterPanel = new System.Windows.Forms.Panel();
            filterTable = new System.Windows.Forms.TableLayoutPanel();
            lblBranch = new System.Windows.Forms.Label();
            BranchcomboBox = new System.Windows.Forms.ComboBox();
            lblType = new System.Windows.Forms.Label();
            MovementTypecomboBox = new System.Windows.Forms.ComboBox();
            lblFrom = new System.Windows.Forms.Label();
            FromDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            lblTo = new System.Windows.Forms.Label();
            ToDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            lblSearch = new System.Windows.Forms.Label();
            SearchtextBox = new System.Windows.Forms.TextBox();
            ResetFilterbutton = new System.Windows.Forms.Button();

            gridHostPanel = new System.Windows.Forms.Panel();
            LedgerDataGridView = new System.Windows.Forms.DataGridView();
            colMovID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMovAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBranch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSKU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colQtyDelta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBefore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colAfter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUnitCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colValueDelta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colRefNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colActor = new System.Windows.Forms.DataGridViewTextBoxColumn();

            footerSummaryPanel = new System.Windows.Forms.Panel();
            footerSummaryTable = new System.Windows.Forms.TableLayoutPanel();
            lblCountSummary = new System.Windows.Forms.Label();
            lblInflowSummary = new System.Windows.Forms.Label();
            lblOutflowSummary = new System.Windows.Forms.Label();
            lblNetValueSummary = new System.Windows.Forms.Label();

            headerPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            filterTable.SuspendLayout();
            gridHostPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LedgerDataGridView).BeginInit();
            footerSummaryPanel.SuspendLayout();
            footerSummaryTable.SuspendLayout();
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

            altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            // headerPanel
            headerPanel.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            headerPanel.Controls.Add(Closebutton);
            headerPanel.Controls.Add(Refreshbutton);
            headerPanel.Controls.Add(ExportCsvbutton);
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new System.Drawing.Size(1380, 70);

            titleLabel.AutoSize = true;
            titleLabel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            titleLabel.ForeColor = System.Drawing.Color.White;
            titleLabel.Location = new System.Drawing.Point(20, 10);
            titleLabel.Name = "titleLabel";
            titleLabel.Text = "Stock Movement Audit Ledger (Read-Only)";

            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(204, 219, 238);
            subtitleLabel.Location = new System.Drawing.Point(22, 42);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Text = "Immutable inventory && COGS audit log for Accountants, Store Managers, and Admins.";

            ExportCsvbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ExportCsvbutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            ExportCsvbutton.FlatAppearance.BorderSize = 0;
            ExportCsvbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ExportCsvbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            ExportCsvbutton.ForeColor = System.Drawing.Color.White;
            ExportCsvbutton.Location = new System.Drawing.Point(1042, 17);
            ExportCsvbutton.Name = "ExportCsvbutton";
            ExportCsvbutton.Size = new System.Drawing.Size(120, 34);
            ExportCsvbutton.Text = "Export CSV";
            ExportCsvbutton.UseVisualStyleBackColor = false;

            Refreshbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Refreshbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            Refreshbutton.FlatAppearance.BorderSize = 0;
            Refreshbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Refreshbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            Refreshbutton.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            Refreshbutton.Location = new System.Drawing.Point(1170, 17);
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
            Closebutton.Location = new System.Drawing.Point(1268, 17);
            Closebutton.Name = "Closebutton";
            Closebutton.Size = new System.Drawing.Size(92, 34);
            Closebutton.Text = "Close";
            Closebutton.UseVisualStyleBackColor = false;

            // filterPanel
            filterPanel.BackColor = System.Drawing.Color.White;
            filterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            filterPanel.Controls.Add(filterTable);
            filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            filterPanel.Name = "filterPanel";
            filterPanel.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            filterPanel.Size = new System.Drawing.Size(1380, 84);

            filterTable.ColumnCount = 7;
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            filterTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            filterTable.Controls.Add(lblBranch, 0, 0);
            filterTable.Controls.Add(BranchcomboBox, 1, 0);
            filterTable.Controls.Add(lblType, 2, 0);
            filterTable.Controls.Add(MovementTypecomboBox, 3, 0);
            filterTable.Controls.Add(lblFrom, 4, 0);
            filterTable.Controls.Add(FromDatedateTimePicker, 5, 0);
            filterTable.Controls.Add(lblSearch, 0, 1);
            filterTable.Controls.Add(SearchtextBox, 1, 1);
            filterTable.SetColumnSpan(SearchtextBox, 3);
            filterTable.Controls.Add(lblTo, 4, 1);
            filterTable.Controls.Add(ToDatedateTimePicker, 5, 1);
            filterTable.Controls.Add(ResetFilterbutton, 6, 0);
            filterTable.SetRowSpan(ResetFilterbutton, 2);
            filterTable.Dock = System.Windows.Forms.DockStyle.Fill;
            filterTable.Name = "filterTable";
            filterTable.RowCount = 2;
            filterTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            filterTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));

            lblBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBranch.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblBranch.Name = "lblBranch";
            lblBranch.Text = "Branch:";
            lblBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BranchcomboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BranchcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            BranchcomboBox.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            BranchcomboBox.Name = "BranchcomboBox";

            lblType.Dock = System.Windows.Forms.DockStyle.Fill;
            lblType.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblType.Name = "lblType";
            lblType.Text = "Movement:";
            lblType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MovementTypecomboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            MovementTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            MovementTypecomboBox.Items.AddRange(new object[] {
                "All Movement Types", "PurchaseReceive", "POSSale", "CustomerReturn",
                "TransferOut", "TransferIn", "StockAdjustment",
                "DamagedWriteOff", "ExpiredWriteOff", "CycleCount"
            });
            MovementTypecomboBox.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            MovementTypecomboBox.Name = "MovementTypecomboBox";

            lblFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            lblFrom.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "From Date:";
            lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            FromDatedateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            FromDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            FromDatedateTimePicker.Name = "FromDatedateTimePicker";
            FromDatedateTimePicker.ShowCheckBox = true;

            lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSearch.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search:";
            lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            SearchtextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SearchtextBox.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            SearchtextBox.Name = "SearchtextBox";
            SearchtextBox.PlaceholderText = "Movement ID, Product, SKU, Reference #, Reason, Staff...";

            ResetFilterbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            ResetFilterbutton.Dock = System.Windows.Forms.DockStyle.Fill;
            ResetFilterbutton.FlatAppearance.BorderSize = 0;
            ResetFilterbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ResetFilterbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            ResetFilterbutton.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            ResetFilterbutton.Margin = new System.Windows.Forms.Padding(12, 16, 0, 16);
            ResetFilterbutton.Name = "ResetFilterbutton";
            ResetFilterbutton.Text = "Reset Filters";
            ResetFilterbutton.UseVisualStyleBackColor = false;

            lblTo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTo.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            lblTo.Name = "lblTo";
            lblTo.Text = "To Date:";
            lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ToDatedateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ToDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            ToDatedateTimePicker.Name = "ToDatedateTimePicker";
            ToDatedateTimePicker.ShowCheckBox = true;

            // footerSummaryPanel
            footerSummaryPanel.BackColor = System.Drawing.Color.White;
            footerSummaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            footerSummaryPanel.Controls.Add(footerSummaryTable);
            footerSummaryPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            footerSummaryPanel.Name = "footerSummaryPanel";
            footerSummaryPanel.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            footerSummaryPanel.Size = new System.Drawing.Size(1380, 44);

            footerSummaryTable.ColumnCount = 4;
            footerSummaryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            footerSummaryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            footerSummaryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            footerSummaryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            footerSummaryTable.Controls.Add(lblCountSummary, 0, 0);
            footerSummaryTable.Controls.Add(lblInflowSummary, 1, 0);
            footerSummaryTable.Controls.Add(lblOutflowSummary, 2, 0);
            footerSummaryTable.Controls.Add(lblNetValueSummary, 3, 0);
            footerSummaryTable.Dock = System.Windows.Forms.DockStyle.Fill;
            footerSummaryTable.Name = "footerSummaryTable";
            footerSummaryTable.RowCount = 1;
            footerSummaryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            lblCountSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCountSummary.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            lblCountSummary.Name = "lblCountSummary";
            lblCountSummary.Text = "Movements: 0";
            lblCountSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            lblInflowSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            lblInflowSummary.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            lblInflowSummary.ForeColor = System.Drawing.Color.FromArgb(20, 120, 60);
            lblInflowSummary.Name = "lblInflowSummary";
            lblInflowSummary.Text = "Total Inflow Qty: +0";
            lblInflowSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            lblOutflowSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOutflowSummary.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            lblOutflowSummary.ForeColor = System.Drawing.Color.FromArgb(200, 35, 51);
            lblOutflowSummary.Name = "lblOutflowSummary";
            lblOutflowSummary.Text = "Total Outflow Qty: 0";
            lblOutflowSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            lblNetValueSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNetValueSummary.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            lblNetValueSummary.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            lblNetValueSummary.Name = "lblNetValueSummary";
            lblNetValueSummary.Text = "Net Cost Value Impact: 0.00";
            lblNetValueSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // gridHostPanel
            gridHostPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            gridHostPanel.Controls.Add(LedgerDataGridView);
            gridHostPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            gridHostPanel.Name = "gridHostPanel";
            gridHostPanel.Padding = new System.Windows.Forms.Padding(12);

            LedgerDataGridView.AllowUserToAddRows = false;
            LedgerDataGridView.AllowUserToDeleteRows = false;
            LedgerDataGridView.AlternatingRowsDefaultCellStyle = altStyle;
            LedgerDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            LedgerDataGridView.BackgroundColor = System.Drawing.Color.White;
            LedgerDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            LedgerDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            LedgerDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            LedgerDataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            LedgerDataGridView.ColumnHeadersHeight = 34;
            LedgerDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            LedgerDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colMovID, colMovAt, colBranch, colSKU, colProduct, colType,
                colQtyDelta, colBefore, colAfter, colUnitCost, colValueDelta,
                colRefNo, colReason, colActor
            });
            LedgerDataGridView.DefaultCellStyle = rowStyle;
            LedgerDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            LedgerDataGridView.EnableHeadersVisualStyles = false;
            LedgerDataGridView.GridColor = System.Drawing.Color.FromArgb(229, 234, 240);
            LedgerDataGridView.MultiSelect = false;
            LedgerDataGridView.Name = "LedgerDataGridView";
            LedgerDataGridView.ReadOnly = true;
            LedgerDataGridView.RowHeadersVisible = false;
            LedgerDataGridView.RowTemplate.Height = 30;
            LedgerDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            colMovID.DataPropertyName = "MovementID";
            colMovID.FillWeight = 82F;
            colMovID.HeaderText = "Movement ID";
            colMovID.Name = "colMovID";
            colMovAt.DataPropertyName = "MovementAt";
            colMovAt.FillWeight = 98F;
            colMovAt.HeaderText = "Timestamp";
            colMovAt.Name = "colMovAt";
            colBranch.DataPropertyName = "BranchID";
            colBranch.FillWeight = 58F;
            colBranch.HeaderText = "Branch";
            colBranch.Name = "colBranch";
            colSKU.DataPropertyName = "SKU";
            colSKU.FillWeight = 78F;
            colSKU.HeaderText = "SKU";
            colSKU.Name = "colSKU";
            colProduct.DataPropertyName = "ProductName";
            colProduct.FillWeight = 122F;
            colProduct.HeaderText = "Product";
            colProduct.Name = "colProduct";
            colType.DataPropertyName = "MovementType";
            colType.FillWeight = 92F;
            colType.HeaderText = "Type";
            colType.Name = "colType";
            colQtyDelta.DataPropertyName = "QuantityDelta";
            colQtyDelta.FillWeight = 66F;
            colQtyDelta.HeaderText = "Delta Qty";
            colQtyDelta.Name = "colQtyDelta";
            colBefore.DataPropertyName = "BalanceBefore";
            colBefore.FillWeight = 56F;
            colBefore.HeaderText = "Before";
            colBefore.Name = "colBefore";
            colAfter.DataPropertyName = "BalanceAfter";
            colAfter.FillWeight = 56F;
            colAfter.HeaderText = "After";
            colAfter.Name = "colAfter";
            colUnitCost.DataPropertyName = "UnitCostPrice";
            colUnitCost.FillWeight = 68F;
            colUnitCost.HeaderText = "Unit Cost";
            colUnitCost.Name = "colUnitCost";
            colValueDelta.DataPropertyName = "TotalValueDelta";
            colValueDelta.FillWeight = 88F;
            colValueDelta.HeaderText = "Value Impact";
            colValueDelta.Name = "colValueDelta";
            colRefNo.DataPropertyName = "ReferenceNumber";
            colRefNo.FillWeight = 82F;
            colRefNo.HeaderText = "Reference #";
            colRefNo.Name = "colRefNo";
            colReason.DataPropertyName = "Reason";
            colReason.FillWeight = 108F;
            colReason.HeaderText = "Reason";
            colReason.Name = "colReason";
            colActor.DataPropertyName = "PerformedByUserID";
            colActor.FillWeight = 76F;
            colActor.HeaderText = "Staff ID";
            colActor.Name = "colActor";

            // StockAuditLedgerGUI
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1380, 780);
            Controls.Add(gridHostPanel);
            Controls.Add(filterPanel);
            Controls.Add(footerSummaryPanel);
            Controls.Add(headerPanel);
            Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1120, 640);
            Name = "StockAuditLedgerGUI";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Stock Movement Audit Ledger - SuperMart Pro";

            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterTable.ResumeLayout(false);
            filterTable.PerformLayout();
            gridHostPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)LedgerDataGridView).EndInit();
            footerSummaryPanel.ResumeLayout(false);
            footerSummaryTable.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Button ExportCsvbutton;
        private System.Windows.Forms.Button Refreshbutton;
        private System.Windows.Forms.Button Closebutton;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.TableLayoutPanel filterTable;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox BranchcomboBox;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox MovementTypecomboBox;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker FromDatedateTimePicker;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker ToDatedateTimePicker;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox SearchtextBox;
        private System.Windows.Forms.Button ResetFilterbutton;
        private System.Windows.Forms.Panel gridHostPanel;
        private System.Windows.Forms.DataGridView LedgerDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQtyDelta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBefore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAfter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValueDelta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActor;
        private System.Windows.Forms.Panel footerSummaryPanel;
        private System.Windows.Forms.TableLayoutPanel footerSummaryTable;
        private System.Windows.Forms.Label lblCountSummary;
        private System.Windows.Forms.Label lblInflowSummary;
        private System.Windows.Forms.Label lblOutflowSummary;
        private System.Windows.Forms.Label lblNetValueSummary;
    }
}
