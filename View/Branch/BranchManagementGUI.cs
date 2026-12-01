using SuperMart_Pro.Controllers;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Branch
{
    public partial class BranchManagementGUI : Form
    {
        public BranchManagementGUI()
        {
            InitializeComponent();
            PreventMouseWheelValueChange(DefaultVatPercentnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(TerminalCountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(BranchTypecomboBox, leftScrollPanel);
        }

        private static void PreventMouseWheelValueChange(Control control, ScrollableControl scrollHost)
        {
            control.MouseWheel += (_, e) =>
            {
                if (control is ComboBox combo && combo.DroppedDown) return;

                if (e is HandledMouseEventArgs handled)
                    handled.Handled = true;

                if (scrollHost.VerticalScroll.Visible)
                {
                    int current = -scrollHost.AutoScrollPosition.Y;
                    int next = Math.Clamp(current - e.Delta / 3, 0, scrollHost.VerticalScroll.Maximum);
                    scrollHost.AutoScrollPosition = new System.Drawing.Point(-scrollHost.AutoScrollPosition.X, next);
                }
            };
        }

        private void BranchManagementGUI_Load(object? sender, EventArgs e)
        {
            LoadBranchData();
            ClearFields();
        }

        /// <summary>
        /// Loads branch records into DataGridView.
        /// </summary>
        public void LoadBranchData(string? keyword = null)
        {
            List<Models.Branch> branches = string.IsNullOrWhiteSpace(keyword)
                ? BranchController.GetAllBranches()
                : BranchController.SearchBranches(keyword);

            branchesDataGridView.DataSource = null;
            branchesDataGridView.DataSource = branches;

            SetColumnHeader("BranchID", "Branch ID");
            SetColumnHeader("BranchCode", "Code");
            SetColumnHeader("BranchName", "Branch Name");
            SetColumnHeader("BranchType", "Type");
            SetColumnHeader("City", "City");
            SetColumnHeader("BranchPhone", "Phone");
            SetColumnHeader("BranchEmail", "Email");
            SetColumnHeader("IsActive", "Active");
            SetColumnHeader("ManagerID", "Manager ID");
            SetColumnHeader("TerminalCount", "Terminals");

            // Keep directory scannable; full 25-field details load in the left panel on row selection
            SetColumnVisible("BranchAddress", false);
            SetColumnVisible("Region", false);
            SetColumnVisible("Country", false);
            SetColumnVisible("BranchZip", false);
            SetColumnVisible("ParentBranchID", false);
            SetColumnVisible("TaxRegistrationNumber", false);
            SetColumnVisible("DefaultVatPercent", false);
            SetColumnVisible("CurrencyCode", false);
            SetColumnVisible("ReceiptHeader", false);
            SetColumnVisible("ReceiptFooter", false);
            SetColumnVisible("OpeningDate", false);
            SetColumnVisible("ClosingDate", false);
            SetColumnVisible("OpeningTime", false);
            SetColumnVisible("ClosingTime", false);
            SetColumnVisible("Notes", false);
            SetColumnVisible("CreatedBy", false);
            SetColumnVisible("CreatedAt", false);
            SetColumnVisible("UpdatedBy", false);
            SetColumnVisible("UpdatedAt", false);

            branchesDataGridView.ClearSelection();
        }

        private void SetColumnHeader(string colName, string headerText)
        {
            if (branchesDataGridView.Columns[colName] != null)
                branchesDataGridView.Columns[colName]!.HeaderText = headerText;
        }

        private void SetColumnVisible(string colName, bool visible)
        {
            if (branchesDataGridView.Columns[colName] != null)
                branchesDataGridView.Columns[colName]!.Visible = visible;
        }

        /// <summary>
        /// Populates all Branch fields (BranchID read-only + 24 updatable fields + read-only audit info) when selecting a row.
        /// </summary>
        private void branchesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (branchesDataGridView.SelectedRows.Count > 0 &&
                branchesDataGridView.SelectedRows[0].DataBoundItem is Models.Branch branch)
            {
                // Identity & Classification (BranchID is immutable PK)
                BranchIDtextBox.Text = branch.BranchID;
                BranchIDtextBox.ReadOnly = true;
                BranchCodetextBox.Text = branch.BranchCode;
                BranchNametextBox.Text = branch.BranchName;
                BranchTypecomboBox.SelectedItem = branch.BranchType;

                // Location
                BranchAddressrichTextBox.Text = branch.BranchAddress;
                CitytextBox.Text = branch.City;
                RegiontextBox.Text = branch.Region;
                CountrytextBox.Text = branch.Country;
                BranchZiptextBox.Text = branch.BranchZip;

                // Contact
                BranchPhonetextBox.Text = branch.BranchPhone;
                BranchEmailtextBox.Text = branch.BranchEmail;

                // Status & Hierarchy
                IsActivecheckBox.Checked = branch.IsActive;
                ManagerIDtextBox.Text = branch.ManagerID;
                ParentBranchIDtextBox.Text = branch.ParentBranchID;

                // POS, Tax & Receipt
                TaxRegistrationNumbertextBox.Text = branch.TaxRegistrationNumber;
                DefaultVatPercentnumericUpDown.Value = Math.Clamp(branch.DefaultVatPercent, DefaultVatPercentnumericUpDown.Minimum, DefaultVatPercentnumericUpDown.Maximum);
                CurrencyCodetextBox.Text = branch.CurrencyCode;
                ReceiptHeaderrichTextBox.Text = branch.ReceiptHeader;
                ReceiptFooterrichTextBox.Text = branch.ReceiptFooter;

                // Operations & Capacity
                SetNullableDatePicker(OpeningDatedateTimePicker, branch.OpeningDate, DateTime.Today);
                SetNullableDatePicker(ClosingDatedateTimePicker, branch.ClosingDate, DateTime.Today);
                SetNullableTimePicker(OpeningTimedateTimePicker, branch.OpeningTime, new TimeSpan(9, 0, 0));
                SetNullableTimePicker(ClosingTimedateTimePicker, branch.ClosingTime, new TimeSpan(22, 0, 0));
                TerminalCountnumericUpDown.Value = Math.Clamp(branch.TerminalCount, (int)TerminalCountnumericUpDown.Minimum, (int)TerminalCountnumericUpDown.Maximum);
                NotesrichTextBox.Text = branch.Notes;

                // Read-only Audit Info
                string createdBy = string.IsNullOrWhiteSpace(branch.CreatedBy) ? "System" : branch.CreatedBy;
                string updatedBy = string.IsNullOrWhiteSpace(branch.UpdatedBy) ? "System" : branch.UpdatedBy;
                auditInfoLabel.Text = $"Created by {createdBy} ({branch.CreatedAt:g}) | Last updated by {updatedBy} ({branch.UpdatedAt:g})";

                ClearErrorLabels();
            }
            else
            {
                ClearInputsOnly();
            }
        }

        private void Updatebutton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BranchIDtextBox.Text))
            {
                MessageBox.Show("Please select a branch from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            var branch = new Models.Branch(
                // Immutable PK
                branchID: BranchIDtextBox.Text.Trim(),

                // Identity & Classification
                branchCode: BranchCodetextBox.Text.Trim(),
                branchName: BranchNametextBox.Text.Trim(),
                branchType: BranchTypecomboBox.SelectedItem?.ToString() ?? string.Empty,

                // Location
                branchAddress: BranchAddressrichTextBox.Text.Trim(),
                city: CitytextBox.Text.Trim(),
                region: RegiontextBox.Text.Trim(),
                country: CountrytextBox.Text.Trim(),
                branchZip: BranchZiptextBox.Text.Trim(),

                // Contact
                branchPhone: BranchPhonetextBox.Text.Trim(),
                branchEmail: BranchEmailtextBox.Text.Trim(),

                // Status & Hierarchy
                isActive: IsActivecheckBox.Checked,
                managerID: ManagerIDtextBox.Text.Trim(),
                parentBranchID: ParentBranchIDtextBox.Text.Trim(),

                // POS, Tax & Receipt
                taxRegistrationNumber: TaxRegistrationNumbertextBox.Text.Trim(),
                defaultVatPercent: DefaultVatPercentnumericUpDown.Value,
                currencyCode: CurrencyCodetextBox.Text.Trim().ToUpperInvariant(),
                receiptHeader: ReceiptHeaderrichTextBox.Text.Trim(),
                receiptFooter: ReceiptFooterrichTextBox.Text.Trim(),

                // Operations & Capacity
                openingDate: OpeningDatedateTimePicker.Checked ? OpeningDatedateTimePicker.Value.Date : null,
                closingDate: ClosingDatedateTimePicker.Checked ? ClosingDatedateTimePicker.Value.Date : null,
                openingTime: OpeningTimedateTimePicker.Checked ? OpeningTimedateTimePicker.Value.TimeOfDay : null,
                closingTime: ClosingTimedateTimePicker.Checked ? ClosingTimedateTimePicker.Value.TimeOfDay : null,
                terminalCount: (int)TerminalCountnumericUpDown.Value,
                notes: NotesrichTextBox.Text.Trim()
            );

            if (BranchController.UpdateBranch(branch, out string errorMessage))
            {
                MessageBox.Show("Branch updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBranchData(searchTextBox.Text.Trim());
                ClearFields();
            }
            else
            {
                MessageBox.Show($"Failed to update branch: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Deletebutton_Click(object? sender, EventArgs e)
        {
            string branchId = BranchIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(branchId))
            {
                MessageBox.Show("Please select a branch from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Are you sure you want to delete Branch '{branchId}'?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                if (BranchController.DeleteBranch(branchId, out string errorMessage))
                {
                    MessageBox.Show("Branch deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBranchData(searchTextBox.Text.Trim());
                    ClearFields();
                }
                else
                {
                    MessageBox.Show($"Failed to delete branch: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Clearbutton_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void searchButton_Click(object? sender, EventArgs e)
        {
            LoadBranchData(searchTextBox.Text.Trim());
        }

        private void searchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadBranchData(searchTextBox.Text.Trim());
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadBranchData();
        }

        private void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                searchButton_Click(sender, e);
            }
        }

        private void ClearFields()
        {
            branchesDataGridView.ClearSelection();
            ClearInputsOnly();
        }

        private void ClearInputsOnly()
        {
            BranchIDtextBox.Clear();
            BranchIDtextBox.ReadOnly = true;
            BranchCodetextBox.Clear();
            BranchNametextBox.Clear();
            BranchTypecomboBox.SelectedIndex = -1;

            BranchAddressrichTextBox.Clear();
            CitytextBox.Clear();
            RegiontextBox.Clear();
            CountrytextBox.Clear();
            BranchZiptextBox.Clear();

            BranchPhonetextBox.Clear();
            BranchEmailtextBox.Clear();

            IsActivecheckBox.Checked = true;
            ManagerIDtextBox.Clear();
            ParentBranchIDtextBox.Clear();

            TaxRegistrationNumbertextBox.Clear();
            DefaultVatPercentnumericUpDown.Value = 0m;
            CurrencyCodetextBox.Clear();
            ReceiptHeaderrichTextBox.Clear();
            ReceiptFooterrichTextBox.Clear();

            SetNullableDatePicker(OpeningDatedateTimePicker, null, DateTime.Today);
            SetNullableDatePicker(ClosingDatedateTimePicker, null, DateTime.Today);
            SetNullableTimePicker(OpeningTimedateTimePicker, null, new TimeSpan(9, 0, 0));
            SetNullableTimePicker(ClosingTimedateTimePicker, null, new TimeSpan(22, 0, 0));
            TerminalCountnumericUpDown.Value = 0;
            NotesrichTextBox.Clear();

            auditInfoLabel.Text = string.Empty;
            ClearErrorLabels();
        }

        private static void SetNullableDatePicker(DateTimePicker picker, DateTime? value, DateTime fallback)
        {
            picker.Checked = true;
            picker.Value = value?.Date ?? fallback;
            picker.Checked = value.HasValue;
        }

        private static void SetNullableTimePicker(DateTimePicker picker, TimeSpan? value, TimeSpan fallback)
        {
            picker.Checked = true;
            picker.Value = DateTime.Today.Add(value ?? fallback);
            picker.Checked = value.HasValue;
        }

        private static void SetFieldError(Label errorLabel, string message)
        {
            errorLabel.Text = message;
            errorLabel.Visible = !string.IsNullOrEmpty(message);
        }

        private void ClearErrorLabels()
        {
            SetFieldError(BranchIDErrorlabel, string.Empty);
            SetFieldError(BranchCodeErrorlabel, string.Empty);
            SetFieldError(BranchNameErrorlabel, string.Empty);
            SetFieldError(BranchTypeErrorlabel, string.Empty);
            SetFieldError(BranchAddressErrorlabel, string.Empty);
            SetFieldError(BranchZipErrorlabel, string.Empty);
            SetFieldError(BranchPhoneErrorlabel, string.Empty);
            SetFieldError(BranchEmailErrorlabel, string.Empty);
            SetFieldError(BranchManagerIDErrorlabel, string.Empty);
            SetFieldError(ParentBranchIDErrorlabel, string.Empty);
            SetFieldError(CurrencyCodeErrorlabel, string.Empty);
            SetFieldError(ClosingDateErrorlabel, string.Empty);
        }

        private bool ValidateInputs()
        {
            ClearErrorLabels();
            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            string currentID = BranchIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(currentID))
                FlagInvalid(BranchIDtextBox, BranchIDErrorlabel, "* Branch ID is required.");

            string branchCode = BranchCodetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(branchCode))
            {
                if (!Regex.IsMatch(branchCode, @"^[A-Za-z0-9\-_]{2,30}$"))
                    FlagInvalid(BranchCodetextBox, BranchCodeErrorlabel, "* Code must be 2-30 alphanumeric, '-', or '_' characters.");
                else if (BranchController.IsBranchCodeExists(branchCode, currentID))
                    FlagInvalid(BranchCodetextBox, BranchCodeErrorlabel, "* Branch Code already exists.");
            }

            if (string.IsNullOrWhiteSpace(BranchNametextBox.Text))
                FlagInvalid(BranchNametextBox, BranchNameErrorlabel, "* Branch Name is required.");

            if (BranchTypecomboBox.SelectedIndex == -1)
                FlagInvalid(BranchTypecomboBox, BranchTypeErrorlabel, "* Branch Type is required.");

            string address = BranchAddressrichTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
                FlagInvalid(BranchAddressrichTextBox, BranchAddressErrorlabel, "* Branch Address is required.");
            else if (BranchController.IsAddressExists(address, currentID))
                FlagInvalid(BranchAddressrichTextBox, BranchAddressErrorlabel, "* Branch Address already exists.");

            string zip = BranchZiptextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(zip))
                FlagInvalid(BranchZiptextBox, BranchZipErrorlabel, "* Branch Zip is required.");
            else if (!Regex.IsMatch(zip, @"^[A-Za-z0-9\s\-]{2,20}$"))
                FlagInvalid(BranchZiptextBox, BranchZipErrorlabel, "* Invalid Branch Zip.");

            string phone = BranchPhonetextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
                FlagInvalid(BranchPhonetextBox, BranchPhoneErrorlabel, "* Branch Phone is required.");
            else if (!Regex.IsMatch(phone, @"^\+?[0-9\s\-]{7,15}$"))
                FlagInvalid(BranchPhonetextBox, BranchPhoneErrorlabel, "* Invalid Branch Phone.");
            else if (BranchController.IsPhoneExists(phone, currentID))
                FlagInvalid(BranchPhonetextBox, BranchPhoneErrorlabel, "* Branch Phone already exists.");

            string email = BranchEmailtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                FlagInvalid(BranchEmailtextBox, BranchEmailErrorlabel, "* Branch Email is required.");
            else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                FlagInvalid(BranchEmailtextBox, BranchEmailErrorlabel, "* Invalid Branch Email.");
            else if (BranchController.IsEmailExists(email, currentID))
                FlagInvalid(BranchEmailtextBox, BranchEmailErrorlabel, "* Branch Email already exists.");

            string mgrID = ManagerIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(mgrID) && BranchController.IsManagerIDExists(mgrID, currentID))
                FlagInvalid(ManagerIDtextBox, BranchManagerIDErrorlabel, "* Manager ID already assigned.");

            string parentBranchID = ParentBranchIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(parentBranchID))
            {
                if (string.Equals(parentBranchID, currentID, StringComparison.OrdinalIgnoreCase))
                    FlagInvalid(ParentBranchIDtextBox, ParentBranchIDErrorlabel, "* Parent Branch ID cannot match Branch ID.");
                else if (!BranchController.IsBranchIDExists(parentBranchID))
                    FlagInvalid(ParentBranchIDtextBox, ParentBranchIDErrorlabel, "* Parent Branch ID does not exist.");
            }

            string currencyCode = CurrencyCodetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(currencyCode) && !Regex.IsMatch(currencyCode, @"^[A-Za-z]{3}$"))
                FlagInvalid(CurrencyCodetextBox, CurrencyCodeErrorlabel, "* Must be a 3-letter ISO code (e.g., USD, BDT).");

            if (OpeningDatedateTimePicker.Checked &&
                ClosingDatedateTimePicker.Checked &&
                ClosingDatedateTimePicker.Value.Date < OpeningDatedateTimePicker.Value.Date)
            {
                FlagInvalid(ClosingDatedateTimePicker, ClosingDateErrorlabel, "* Closing Date cannot be before Opening Date.");
            }

            if (!isValid && firstInvalidControl != null)
            {
                leftScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }
    }
}
