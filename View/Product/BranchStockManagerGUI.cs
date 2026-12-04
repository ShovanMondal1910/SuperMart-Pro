using SuperMart_Pro.Controllers;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Product
{
    public partial class BranchStockManagerGUI : Form
    {
        private List<BranchStockViewRow> _stockRows = new();
        private List<BatchAlertViewRow> _batchRows = new();
        private BranchStockViewRow? _selectedStockRow;
        private BatchAlertViewRow? _selectedBatchRow;
        private bool _isBinding;

        private sealed class BranchFilterItem
        {
            public string BranchID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public BranchStockManagerGUI()
        {
            InitializeComponent();

            Load += BranchStockManagerGUI_Load;
            Refreshbutton.Click += (_, _) => LoadDashboardData();
            Closebutton.Click += (_, _) => Close();
            OpenProductCatalogbutton.Click += (_, _) => { using var f = new ProductManagerGUI(); f.ShowDialog(this); LoadDashboardData(); };
            OpenAuditLedgerbutton.Click += (_, _) => { using var f = new StockAuditLedgerGUI(); f.ShowDialog(this); };

            BranchcomboBox.SelectedIndexChanged += (_, _) => { if (!_isBinding) LoadDashboardData(); };
            SearchtextBox.TextChanged += (_, _) => { if (!_isBinding) LoadDashboardData(); };
            LowStockOnlycheckBox.CheckedChanged += (_, _) => { if (!_isBinding) LoadDashboardData(); };
            ExpiryFiltercomboBox.SelectedIndexChanged += (_, _) => { if (!_isBinding) LoadDashboardData(); };
            ClearFilterbutton.Click += (_, _) => ResetFilters();

            BranchStockDataGridView.SelectionChanged += BranchStockDataGridView_SelectionChanged;
            BranchStockDataGridView.CellFormatting += BranchStockDataGridView_CellFormatting;
            SaveBranchSettingsbutton.Click += SaveBranchSettingsbutton_Click;

            BatchAlertDataGridView.SelectionChanged += BatchAlertDataGridView_SelectionChanged;
            BatchAlertDataGridView.CellFormatting += BatchAlertDataGridView_CellFormatting;
            MarkActivebutton.Click += (_, _) => ChangeSelectedBatchStatus("Active");
            Quarantinebutton.Click += (_, _) => ChangeSelectedBatchStatus("Quarantined");
            MarkExpiredbutton.Click += (_, _) => ChangeSelectedBatchStatus("Expired");
            MarkRecalledbutton.Click += (_, _) => ChangeSelectedBatchStatus("Recalled");
        }

        private void BranchStockManagerGUI_Load(object? sender, EventArgs e)
        {
            InventoryController.EnsureTablesCreated();
            _isBinding = true;
            try
            {
                var branches = new List<BranchFilterItem> { new() { BranchID = string.Empty, DisplayText = "All Branches" } };
                foreach (Models.Branch b in BranchController.GetAllBranches().Where(b => b.IsActive))
                    branches.Add(new BranchFilterItem { BranchID = b.BranchID, DisplayText = $"{b.BranchName} ({b.BranchID})" });

                BranchcomboBox.DataSource = branches;
                BranchcomboBox.SelectedIndex = 0;
                ExpiryFiltercomboBox.SelectedIndex = 0;
            }
            finally
            {
                _isBinding = false;
            }

            LoadDashboardData();
        }

        private void ResetFilters()
        {
            _isBinding = true;
            try
            {
                if (BranchcomboBox.Items.Count > 0) BranchcomboBox.SelectedIndex = 0;
                SearchtextBox.Clear();
                LowStockOnlycheckBox.Checked = false;
                ExpiryFiltercomboBox.SelectedIndex = 0;
            }
            finally
            {
                _isBinding = false;
            }
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            string? branchId = (BranchcomboBox.SelectedItem as BranchFilterItem)?.BranchID;
            string keyword = SearchtextBox.Text.Trim();

            _stockRows = InventoryController.GetBranchStockReport(
                string.IsNullOrWhiteSpace(branchId) ? null : branchId,
                keyword,
                LowStockOnlycheckBox.Checked);

            BranchStockDataGridView.AutoGenerateColumns = false;
            BranchStockDataGridView.DataSource = null;
            BranchStockDataGridView.DataSource = _stockRows;

            int? expDays = ExpiryFiltercomboBox.SelectedIndex switch
            {
                1 => 7,
                2 => 15,
                3 => 30,
                4 => 60,
                _ => null
            };
            bool activeBatchesOnly = ExpiryFiltercomboBox.SelectedIndex != 5;

            _batchRows = InventoryController.GetBatchAlerts(
                string.IsNullOrWhiteSpace(branchId) ? null : branchId,
                expDays,
                keyword,
                activeBatchesOnly);

            BatchAlertDataGridView.AutoGenerateColumns = false;
            BatchAlertDataGridView.DataSource = null;
            BatchAlertDataGridView.DataSource = _batchRows;

            // Update KPI Cards
            lblTotalSkusValue.Text = _stockRows.Count.ToString();
            lblLowStockValue.Text = _stockRows.Count(r => r.IsLowStock).ToString();
            int expiringSoonCount = _batchRows.Count(b => b.DaysUntilExpiry.HasValue && b.DaysUntilExpiry.Value <= 30 && b.QuantityRemaining > 0m);
            lblExpiringValue.Text = $"{_batchRows.Count} ({expiringSoonCount} <=30d)";
            decimal totalValue = _stockRows.Sum(r => r.StockCostValue);
            lblStockValueTotal.Text = totalValue.ToString("N2");

            if (_stockRows.Count == 0)
            {
                _selectedStockRow = null;
                lblSelectedSku.Text = "No matching branch stock rows";
                SaveBranchSettingsbutton.Enabled = false;
            }

            if (_batchRows.Count == 0)
            {
                _selectedBatchRow = null;
                lblSelectedBatch.Text = "No matching batches";
            }
        }

        private void BranchStockDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (BranchStockDataGridView.CurrentRow?.DataBoundItem is not BranchStockViewRow row)
                return;

            _selectedStockRow = row;
            lblSelectedSku.Text = $"{row.BranchID}  |  {row.SKU} - {row.ProductName}";
            AisletextBox.Text = row.AisleLocation;
            BinCodetextBox.Text = row.BinCode;
            BranchPriceOverridenumericUpDown.Value = Clamp(BranchPriceOverridenumericUpDown, row.EffectiveSellingPrice);
            BranchReordernumericUpDown.Value = Clamp(BranchReordernumericUpDown, row.EffectiveReorderLevel);
            BranchAvailablecheckBox.Checked = row.IsAvailableInBranch;
            SaveBranchSettingsbutton.Enabled = true;
        }

        private void SaveBranchSettingsbutton_Click(object? sender, EventArgs e)
        {
            if (_selectedStockRow == null) return;

            var inv = new BranchProductInventory
            {
                BranchInventoryID = _selectedStockRow.BranchInventoryID,
                BranchID = _selectedStockRow.BranchID,
                ProductID = _selectedStockRow.ProductID,
                StockQuantity = _selectedStockRow.StockQuantity,
                ReservedQuantity = _selectedStockRow.ReservedQuantity,
                DamagedQuantity = _selectedStockRow.DamagedQuantity,
                AisleLocation = AisletextBox.Text.Trim(),
                BinCode = BinCodetextBox.Text.Trim(),
                BranchSellingPriceOverride = BranchPriceOverridenumericUpDown.Value > 0m ? BranchPriceOverridenumericUpDown.Value : null,
                BranchReorderLevel = BranchReordernumericUpDown.Value > 0m ? BranchReordernumericUpDown.Value : null,
                IsAvailableInBranch = BranchAvailablecheckBox.Checked,
                UpdatedBy = "System"
            };

            if (!InventoryController.UpsertBranchInventorySettings(inv, out string err))
            {
                MessageBox.Show(err, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Saved shelf & price settings for {_selectedStockRow.SKU} at {_selectedStockRow.BranchID}.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDashboardData();
        }

        private void BatchAlertDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (BatchAlertDataGridView.CurrentRow?.DataBoundItem is not BatchAlertViewRow batch)
                return;

            _selectedBatchRow = batch;
            string expText = batch.ExpiryDate.HasValue ? batch.ExpiryDate.Value.ToString("yyyy-MM-dd") : "N/A";
            lblSelectedBatch.Text = $"{batch.BatchID} ({batch.BatchNumber}) | {batch.SKU} | Exp: {expText} | Status: {batch.BatchStatus}";
        }

        private void ChangeSelectedBatchStatus(string newStatus)
        {
            if (_selectedBatchRow == null)
            {
                MessageBox.Show("Select a batch row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!InventoryController.UpdateBatchStatus(_selectedBatchRow.BatchID, newStatus, "System", out string err))
            {
                MessageBox.Show(err, "Status Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Batch {_selectedBatchRow.BatchID} status updated to {newStatus}.", "Updated",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDashboardData();
        }

        private void BranchStockDataGridView_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _stockRows.Count) return;
            BranchStockViewRow row = _stockRows[e.RowIndex];
            if (row.IsLowStock)
                e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
        }

        private void BatchAlertDataGridView_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _batchRows.Count) return;
            BatchAlertViewRow batch = _batchRows[e.RowIndex];
            if (batch.DaysUntilExpiry.HasValue && batch.DaysUntilExpiry.Value <= 0)
                e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
            else if (batch.DaysUntilExpiry.HasValue && batch.DaysUntilExpiry.Value <= 15)
                e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199);
        }

        private static decimal Clamp(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum) return nud.Minimum;
            if (value > nud.Maximum) return nud.Maximum;
            return value;
        }
    }
}
