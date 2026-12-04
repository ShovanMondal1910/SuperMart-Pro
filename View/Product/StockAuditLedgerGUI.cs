using SuperMart_Pro.Controllers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Product
{
    public partial class StockAuditLedgerGUI : Form
    {
        private List<StockAuditLedgerRow> _rows = new();
        private bool _isBinding;

        private sealed class BranchFilterItem
        {
            public string BranchID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public StockAuditLedgerGUI()
        {
            InitializeComponent();

            Load += StockAuditLedgerGUI_Load;
            Refreshbutton.Click += (_, _) => LoadLedger();
            Closebutton.Click += (_, _) => Close();
            ExportCsvbutton.Click += ExportCsvbutton_Click;

            BranchcomboBox.SelectedIndexChanged += (_, _) => { if (!_isBinding) LoadLedger(); };
            MovementTypecomboBox.SelectedIndexChanged += (_, _) => { if (!_isBinding) LoadLedger(); };
            FromDatedateTimePicker.ValueChanged += (_, _) => { if (!_isBinding) LoadLedger(); };
            ToDatedateTimePicker.ValueChanged += (_, _) => { if (!_isBinding) LoadLedger(); };
            SearchtextBox.TextChanged += (_, _) => { if (!_isBinding) LoadLedger(); };
            ResetFilterbutton.Click += (_, _) => ResetFilters();

            LedgerDataGridView.CellFormatting += LedgerDataGridView_CellFormatting;
        }

        private void StockAuditLedgerGUI_Load(object? sender, EventArgs e)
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
                MovementTypecomboBox.SelectedIndex = 0;
                FromDatedateTimePicker.Checked = false;
                ToDatedateTimePicker.Checked = false;
            }
            finally
            {
                _isBinding = false;
            }

            LoadLedger();
        }

        private void ResetFilters()
        {
            _isBinding = true;
            try
            {
                if (BranchcomboBox.Items.Count > 0) BranchcomboBox.SelectedIndex = 0;
                if (MovementTypecomboBox.Items.Count > 0) MovementTypecomboBox.SelectedIndex = 0;
                FromDatedateTimePicker.Checked = false;
                ToDatedateTimePicker.Checked = false;
                SearchtextBox.Clear();
            }
            finally
            {
                _isBinding = false;
            }
            LoadLedger();
        }

        private void LoadLedger()
        {
            string? branchId = (BranchcomboBox.SelectedItem as BranchFilterItem)?.BranchID;
            string? mType = MovementTypecomboBox.SelectedIndex > 0 ? MovementTypecomboBox.SelectedItem?.ToString() : null;
            DateTime? from = FromDatedateTimePicker.Checked ? FromDatedateTimePicker.Value.Date : null;
            DateTime? to = ToDatedateTimePicker.Checked ? ToDatedateTimePicker.Value.Date : null;
            string keyword = SearchtextBox.Text.Trim();

            _rows = InventoryController.GetAuditLedger(
                string.IsNullOrWhiteSpace(branchId) ? null : branchId,
                mType,
                from,
                to,
                keyword,
                limit: 500);

            LedgerDataGridView.AutoGenerateColumns = false;
            LedgerDataGridView.DataSource = null;
            LedgerDataGridView.DataSource = _rows;

            decimal inflow = _rows.Where(r => r.QuantityDelta > 0m).Sum(r => r.QuantityDelta);
            decimal outflow = _rows.Where(r => r.QuantityDelta < 0m).Sum(r => r.QuantityDelta);
            decimal netVal = _rows.Sum(r => r.TotalValueDelta);

            lblCountSummary.Text = $"Movements: {_rows.Count}";
            lblInflowSummary.Text = $"Total Inflow Qty: +{inflow:0.###}";
            lblOutflowSummary.Text = $"Total Outflow Qty: {outflow:0.###}";
            lblNetValueSummary.Text = $"Net Cost Value Impact: {netVal:N2}";
        }

        private void LedgerDataGridView_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _rows.Count) return;
            StockAuditLedgerRow row = _rows[e.RowIndex];
            string colName = LedgerDataGridView.Columns[e.ColumnIndex].Name;
            if (colName == "colQtyDelta" || colName == "colValueDelta")
            {
                if (row.QuantityDelta > 0m)
                    e.CellStyle!.ForeColor = Color.FromArgb(20, 120, 60);
                else if (row.QuantityDelta < 0m)
                    e.CellStyle!.ForeColor = Color.FromArgb(200, 35, 51);
            }
        }

        private void ExportCsvbutton_Click(object? sender, EventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("There are no rows to export.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Export Stock Audit Ledger",
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"StockAuditLedger_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("MovementID,MovementAt,BranchID,BranchName,ProductID,SKU,ProductName,BatchID,MovementType,QuantityDelta,BalanceBefore,BalanceAfter,UnitCostPrice,TotalValueDelta,ReferenceNumber,Reason,PerformedByUserID,PerformedByName");
            foreach (StockAuditLedgerRow r in _rows)
            {
                sb.AppendLine(string.Join(",",
                    Csv(r.MovementID),
                    Csv(r.MovementAt.ToString("yyyy-MM-dd HH:mm:ss")),
                    Csv(r.BranchID),
                    Csv(r.BranchName),
                    Csv(r.ProductID),
                    Csv(r.SKU),
                    Csv(r.ProductName),
                    Csv(r.BatchID),
                    Csv(r.MovementType),
                    r.QuantityDelta.ToString("0.###"),
                    r.BalanceBefore.ToString("0.###"),
                    r.BalanceAfter.ToString("0.###"),
                    r.UnitCostPrice.ToString("0.00"),
                    r.TotalValueDelta.ToString("0.00"),
                    Csv(r.ReferenceNumber),
                    Csv(r.Reason),
                    Csv(r.PerformedByUserID),
                    Csv(r.PerformedByName)));
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Exported {_rows.Count} movement row(s) to:\n{dlg.FileName}", "Export Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Csv(string? value)
        {
            string s = (value ?? string.Empty).Replace("\"", "\"\"");
            return $"\"{s}\"";
        }
    }
}
