using SuperMart_Pro.Controllers;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Accountant
{
    public partial class AccountantManagerGUI : Form
    {
        private List<Models.Accountant> _allAccountants = new();
        private List<Models.Admin> _activeAdmins = new();
        private Models.Accountant? _selectedAccountant;
        private bool _isLoadingSelection;

        private sealed class AdminComboItem
        {
            public Models.Admin? Admin { get; init; }
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class SupervisorAdminItem
        {
            public string AdminID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public AccountantManagerGUI()
        {
            InitializeComponent();
            AttachEventHandlers();
            AttachMouseWheelGuards();
        }

        private void AttachEventHandlers()
        {
            Load += AccountantManagerGUI_Load;
            AddNewbutton.Click += AddNewbutton_Click;
            Searchbutton.Click += Searchbutton_Click;
            ClearSearchbutton.Click += ClearSearchbutton_Click;
            ActiveOnlycheckBox.CheckedChanged += (_, _) => LoadDirectory(SearchtextBox.Text);
            SearchtextBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadDirectory(SearchtextBox.Text);
                }
            };
            AccountantDataGridView.SelectionChanged += AccountantDataGridView_SelectionChanged;
            ActingAdmincomboBox.SelectedIndexChanged += ActingAdmincomboBox_SelectedIndexChanged;
            Reloadbutton.Click += (_, _) => RefreshAll();
            Savebutton.Click += Savebutton_Click;
            Deletebutton.Click += Deletebutton_Click;
            ClearSelectionbutton.Click += (_, _) => ClearEditor();
            TwoFactorEnabledcheckBox.CheckedChanged += (_, _) =>
            {
                if (!_isLoadingSelection)
                    UpdateTwoFactorMethodState();
            };
        }

        private void AttachMouseWheelGuards()
        {
            foreach (NumericUpDown nud in new[]
            {
                MonthlySalarynumericUpDown,
                MaxExpenseEntryAmountnumericUpDown,
                MaxJournalAdjustmentAmountnumericUpDown,
                MaxSupplierPayoutAmountnumericUpDown,
                MaxPettyCashReconciliationAmountnumericUpDown,
                FailedLoginAttemptsnumericUpDown
            })
            {
                nud.MouseWheel += (s, e) =>
                {
                    if (e is HandledMouseEventArgs h) h.Handled = true;
                };
            }
        }

        private void AccountantManagerGUI_Load(object? sender, EventArgs e)
        {
            AccountantController.EnsureTablesCreated();
            LoadActingAdmins();
            LoadDesignations();
            LoadSupervisorAdmins();
            RefreshAll();
            UpdateTwoFactorMethodState();
            ApplyRoleAccessState();
        }

        private void RefreshAll()
        {
            string? selectedId = _selectedAccountant?.AccountantID;
            LoadActingAdmins();
            LoadDesignations();
            LoadSupervisorAdmins();
            LoadDirectory(SearchtextBox.Text, selectedId);
        }

        private void LoadActingAdmins()
        {
            string? previousAdminId = (ActingAdmincomboBox.SelectedItem as AdminComboItem)?.Admin?.AdminID;
            _activeAdmins = AdminController.GetAllAdmins(activeOnly: true);

            var items = new List<AdminComboItem>
            {
                new AdminComboItem { Admin = null, DisplayText = "-- Select Acting Admin --" }
            };

            foreach (Models.Admin admin in _activeAdmins)
            {
                string tier = admin.IsSuperAdmin ? "SuperAdmin" : "Admin";
                items.Add(new AdminComboItem
                {
                    Admin = admin,
                    DisplayText = $"{admin.FullName} ({admin.AdminID} - {tier})"
                });
            }

            ActingAdmincomboBox.DataSource = null;
            ActingAdmincomboBox.DataSource = items;

            if (!string.IsNullOrWhiteSpace(previousAdminId))
            {
                int idx = items.FindIndex(i => string.Equals(i.Admin?.AdminID, previousAdminId, StringComparison.OrdinalIgnoreCase));
                ActingAdmincomboBox.SelectedIndex = idx >= 0 ? idx : (items.Count > 1 ? 1 : 0);
            }
            else if (items.Count > 1)
            {
                int superIdx = items.FindIndex(i => i.Admin != null && i.Admin.IsSuperAdmin);
                ActingAdmincomboBox.SelectedIndex = superIdx >= 0 ? superIdx : 1;
            }
            else
            {
                ActingAdmincomboBox.SelectedIndex = 0;
            }
        }

        private void LoadDesignations()
        {
            string current = DesignationcomboBox.Text;
            var items = RoleController.GetAllSubRoles(activeOnly: true)
                .Where(sr => string.Equals(sr.RoleName, "Accountant", StringComparison.OrdinalIgnoreCase))
                .Select(sr => sr.SubRoleName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();

            DesignationcomboBox.Items.Clear();
            foreach (string name in items)
                DesignationcomboBox.Items.Add(name);

            DesignationcomboBox.Text = current;
        }

        private void LoadSupervisorAdmins()
        {
            string? currentId = (ReportsToAdmincomboBox.SelectedItem as SupervisorAdminItem)?.AdminID;
            var items = new List<SupervisorAdminItem>
            {
                new SupervisorAdminItem { AdminID = string.Empty, DisplayText = "(None)" }
            };

            foreach (Models.Admin admin in _activeAdmins)
            {
                items.Add(new SupervisorAdminItem
                {
                    AdminID = admin.AdminID,
                    DisplayText = $"{admin.FullName} ({admin.AdminID})"
                });
            }

            ReportsToAdmincomboBox.DataSource = null;
            ReportsToAdmincomboBox.DisplayMember = nameof(SupervisorAdminItem.DisplayText);
            ReportsToAdmincomboBox.ValueMember = nameof(SupervisorAdminItem.AdminID);
            ReportsToAdmincomboBox.DataSource = items;

            if (!string.IsNullOrWhiteSpace(currentId))
                SelectSupervisorCombo(currentId);
            else
                ReportsToAdmincomboBox.SelectedIndex = 0;
        }

        private void LoadDirectory(string? keyword = null, string? reselectId = null)
        {
            _allAccountants = string.IsNullOrWhiteSpace(keyword)
                ? AccountantController.GetAllAccountants(activeOnly: ActiveOnlycheckBox.Checked)
                : AccountantController.SearchAccountants(keyword.Trim());

            if (ActiveOnlycheckBox.Checked && !string.IsNullOrWhiteSpace(keyword))
                _allAccountants = _allAccountants.Where(a => a.IsActive).ToList();

            AccountantDataGridView.AutoGenerateColumns = false;
            AccountantDataGridView.DataSource = null;
            AccountantDataGridView.DataSource = _allAccountants;

            int activeCount = _allAccountants.Count(a => a.IsActive);
            StatusSummarylabel.Text = $"{_allAccountants.Count} accountant record(s) loaded ({activeCount} active).";

            if (_allAccountants.Count == 0)
            {
                ClearEditor();
                return;
            }

            int targetIndex = 0;
            if (!string.IsNullOrWhiteSpace(reselectId))
            {
                int found = _allAccountants.FindIndex(a =>
                    string.Equals(a.AccountantID, reselectId, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) targetIndex = found;
            }

            if (targetIndex < AccountantDataGridView.Rows.Count)
            {
                AccountantDataGridView.ClearSelection();
                AccountantDataGridView.Rows[targetIndex].Selected = true;
                AccountantDataGridView.CurrentCell = AccountantDataGridView.Rows[targetIndex].Cells[0];
            }
        }

        private Models.Admin? GetActingAdmin()
        {
            return (ActingAdmincomboBox.SelectedItem as AdminComboItem)?.Admin;
        }

        private void ActingAdmincomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyRoleAccessState();
        }

        private void ApplyRoleAccessState()
        {
            Models.Admin? actingAdmin = GetActingAdmin();
            bool hasAdmin = actingAdmin != null;
            bool isSuperAdmin = actingAdmin?.IsSuperAdmin ?? false;
            bool hasSelection = _selectedAccountant != null;

            if (!hasAdmin)
            {
                ActingAdminRolelabel.Text = "Privilege: Read-Only (Select Admin)";
                ActingAdminRolelabel.ForeColor = Color.FromArgb(180, 35, 24);
            }
            else if (isSuperAdmin)
            {
                ActingAdminRolelabel.Text = "Privilege: SuperAdmin (Sections 3 & 4 + Delete)";
                ActingAdminRolelabel.ForeColor = Color.FromArgb(20, 120, 60);
            }
            else
            {
                ActingAdminRolelabel.Text = "Privilege: Standard Admin (Section 4 Only)";
                ActingAdminRolelabel.ForeColor = Color.FromArgb(13, 110, 253);
            }

            bool canEditSection3 = hasAdmin && isSuperAdmin && hasSelection;
            bool canEditSection4 = hasAdmin && hasSelection;

            foreach (Control ctrl in section3Table.Controls)
            {
                if (ctrl is Label) continue;
                ctrl.Enabled = canEditSection3;
            }

            foreach (Control ctrl in section4Table.Controls)
            {
                if (ctrl is Label) continue;
                ctrl.Enabled = canEditSection4;
            }

            Section3Restrictionlabel.Text = isSuperAdmin
                ? "SuperAdmin access active: Section 3 governance fields and finance limits are unlocked."
                : "Read-only for standard Admins; select a SuperAdmin to modify Section 3.";
            Section3Restrictionlabel.ForeColor = isSuperAdmin
                ? Color.FromArgb(20, 120, 60)
                : Color.FromArgb(180, 83, 9);

            Savebutton.Enabled = hasAdmin && hasSelection;
            Deletebutton.Enabled = canEditSection3;
            UpdateTwoFactorMethodState();
        }

        private void UpdateTwoFactorMethodState()
        {
            bool enabled = TwoFactorEnabledcheckBox.Checked && TwoFactorEnabledcheckBox.Enabled;
            TwoFactorMethodcomboBox.Enabled = enabled;
            if (!TwoFactorEnabledcheckBox.Checked && TwoFactorMethodcomboBox.Items.Count > 0)
                TwoFactorMethodcomboBox.SelectedItem = "None";
            else if (TwoFactorEnabledcheckBox.Checked && string.Equals(TwoFactorMethodcomboBox.Text, "None", StringComparison.OrdinalIgnoreCase))
                TwoFactorMethodcomboBox.SelectedItem = "Authenticator";
        }

        private void AccountantDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (AccountantDataGridView.CurrentRow?.DataBoundItem is not Models.Accountant acc)
                return;

            BindSelectedAccountant(acc);
        }

        private void BindSelectedAccountant(Models.Accountant acc)
        {
            _isLoadingSelection = true;
            try
            {
                _selectedAccountant = acc;

                AccountantIDtextBox.Text = acc.AccountantID;
                UserIDtextBox.Text = acc.UserID;
                UsernametextBox.Text = acc.Username;
                FullNametextBox.Text = acc.FullName;
                BranchtextBox.Text = acc.BranchID;
                RoletextBox.Text = string.IsNullOrWhiteSpace(acc.RoleName) ? acc.RoleID : $"{acc.RoleName} ({acc.RoleID})";
                SubRoletextBox.Text = acc.AssignedSubRole?.SubRoleName ?? acc.SubRoleID;
                ContactInfotextBox.Text = $"{acc.PhoneNumber} | {acc.Email}";
                CreatedUpdatedlabel.Text =
                    $"Created: {acc.CreatedAt:yyyy-MM-dd HH:mm} by {acc.CreatedBy}   |   Updated: {acc.UpdatedAt:yyyy-MM-dd HH:mm} by {acc.UpdatedBy}";

                DesignationcomboBox.Text = acc.Designation;
                DepartmenttextBox.Text = acc.Department;
                NationalIDtextBox.Text = acc.NationalID;
                EmploymentTypecomboBox.SelectedItem = EmploymentTypecomboBox.Items.Cast<string>()
                    .FirstOrDefault(x => string.Equals(x, acc.EmploymentType, StringComparison.OrdinalIgnoreCase))
                    ?? "Full-Time";
                MonthlySalarynumericUpDown.Value = ClampNumeric(MonthlySalarynumericUpDown, acc.MonthlySalary);
                IsActivecheckBox.Checked = acc.IsActive;
                EmergencyContactNametextBox.Text = acc.EmergencyContactName;
                EmergencyContactPhonetextBox.Text = acc.EmergencyContactPhone;
                SetDatePicker(JoiningDatedateTimePicker, acc.JoiningDate);
                SetDatePicker(TerminationDatedateTimePicker, acc.TerminationDate);
                SelectSupervisorCombo(acc.ReportsToAdminID);
                AssignedCostCenterCodetextBox.Text = acc.AssignedCostCenterCode;
                CertificationIDtextBox.Text = acc.CertificationID;
                FiscalLedgerScopecomboBox.SelectedItem = FiscalLedgerScopecomboBox.Items.Cast<string>()
                    .FirstOrDefault(x => string.Equals(x, acc.FiscalLedgerScope, StringComparison.OrdinalIgnoreCase))
                    ?? "Branch Only";

                MaxExpenseEntryAmountnumericUpDown.Value = ClampNumeric(MaxExpenseEntryAmountnumericUpDown, acc.MaxExpenseEntryAmount);
                MaxJournalAdjustmentAmountnumericUpDown.Value = ClampNumeric(MaxJournalAdjustmentAmountnumericUpDown, acc.MaxJournalAdjustmentAmount);
                MaxSupplierPayoutAmountnumericUpDown.Value = ClampNumeric(MaxSupplierPayoutAmountnumericUpDown, acc.MaxSupplierPayoutAmount);
                MaxPettyCashReconciliationAmountnumericUpDown.Value = ClampNumeric(MaxPettyCashReconciliationAmountnumericUpDown, acc.MaxPettyCashReconciliationAmount);
                ResetPasswordtextBox.Clear();
                ConfirmResetPasswordtextBox.Clear();

                CanManageExpensescheckBox.Checked = acc.CanManageExpenses;
                CanApproveExpensescheckBox.Checked = acc.CanApproveExpenses;
                CanViewBranchReportscheckBox.Checked = acc.CanViewBranchReports;
                CanViewReportscheckBox.Checked = acc.CanViewReports;
                CanExportDatacheckBox.Checked = acc.CanExportData;
                CanAuditCashRegisterscheckBox.Checked = acc.CanAuditCashRegisters;
                CanManageTaxCompliancecheckBox.Checked = acc.CanManageTaxCompliance;
                CanReconcileSupplierscheckBox.Checked = acc.CanReconcileSuppliers;
                NotestextBox.Text = acc.Notes;

                TwoFactorEnabledcheckBox.Checked = acc.TwoFactorEnabled;
                TwoFactorMethodcomboBox.SelectedItem = TwoFactorMethodcomboBox.Items.Cast<string>()
                    .FirstOrDefault(x => string.Equals(x, acc.TwoFactorMethod, StringComparison.OrdinalIgnoreCase))
                    ?? "None";
                PinCodetextBox.Clear();
                MustChangePasswordcheckBox.Checked = acc.MustChangePassword;
                SetDatePicker(PasswordChangedAtdateTimePicker, acc.PasswordChangedAt);
                SetDatePicker(PasswordExpiresAtdateTimePicker, acc.PasswordExpiresAt);
                FailedLoginAttemptsnumericUpDown.Value = ClampNumeric(FailedLoginAttemptsnumericUpDown, acc.FailedLoginAttempts);
                IsLockedOutcheckBox.Checked = acc.IsLockedOut;
                SetDatePicker(LockoutEndAtdateTimePicker, acc.LockoutEndAt);
                LastLoginIPtextBox.Text = acc.LastLoginIP;
                SetTimePicker(ShiftStartTimedateTimePicker, acc.ShiftStartTime);
                SetTimePicker(ShiftEndTimedateTimePicker, acc.ShiftEndTime);
            }
            finally
            {
                _isLoadingSelection = false;
                ApplyRoleAccessState();
            }
        }

        private void ClearEditor()
        {
            _selectedAccountant = null;
            AccountantDataGridView.ClearSelection();

            AccountantIDtextBox.Clear();
            UserIDtextBox.Clear();
            UsernametextBox.Clear();
            FullNametextBox.Clear();
            BranchtextBox.Clear();
            RoletextBox.Clear();
            SubRoletextBox.Clear();
            ContactInfotextBox.Clear();
            CreatedUpdatedlabel.Text = "Audit metadata will appear when an accountant record is selected.";

            DesignationcomboBox.Text = string.Empty;
            DepartmenttextBox.Clear();
            NationalIDtextBox.Clear();
            EmploymentTypecomboBox.SelectedIndex = 0;
            MonthlySalarynumericUpDown.Value = 0m;
            IsActivecheckBox.Checked = true;
            EmergencyContactNametextBox.Clear();
            EmergencyContactPhonetextBox.Clear();
            JoiningDatedateTimePicker.Checked = false;
            TerminationDatedateTimePicker.Checked = false;
            if (ReportsToAdmincomboBox.Items.Count > 0) ReportsToAdmincomboBox.SelectedIndex = 0;
            AssignedCostCenterCodetextBox.Clear();
            CertificationIDtextBox.Clear();
            FiscalLedgerScopecomboBox.SelectedIndex = 0;
            MaxExpenseEntryAmountnumericUpDown.Value = 0m;
            MaxJournalAdjustmentAmountnumericUpDown.Value = 0m;
            MaxSupplierPayoutAmountnumericUpDown.Value = 0m;
            MaxPettyCashReconciliationAmountnumericUpDown.Value = 0m;
            ResetPasswordtextBox.Clear();
            ConfirmResetPasswordtextBox.Clear();

            CanManageExpensescheckBox.Checked = true;
            CanApproveExpensescheckBox.Checked = false;
            CanViewBranchReportscheckBox.Checked = true;
            CanViewReportscheckBox.Checked = true;
            CanExportDatacheckBox.Checked = true;
            CanAuditCashRegisterscheckBox.Checked = true;
            CanManageTaxCompliancecheckBox.Checked = false;
            CanReconcileSupplierscheckBox.Checked = true;
            NotestextBox.Clear();

            TwoFactorEnabledcheckBox.Checked = false;
            TwoFactorMethodcomboBox.SelectedIndex = 0;
            PinCodetextBox.Clear();
            MustChangePasswordcheckBox.Checked = false;
            PasswordChangedAtdateTimePicker.Checked = false;
            PasswordExpiresAtdateTimePicker.Checked = false;
            FailedLoginAttemptsnumericUpDown.Value = 0;
            IsLockedOutcheckBox.Checked = false;
            LockoutEndAtdateTimePicker.Checked = false;
            LastLoginIPtextBox.Clear();
            ShiftStartTimedateTimePicker.Checked = false;
            ShiftEndTimedateTimePicker.Checked = false;

            ApplyRoleAccessState();
        }

        private void Savebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedAccountant == null)
            {
                MessageBox.Show("Please select an Accountant from the directory first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Models.Admin? actingAdmin = GetActingAdmin();
            if (actingAdmin == null)
            {
                MessageBox.Show("Please select an Acting Admin before saving changes.", "Admin Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isSuperAdmin = actingAdmin.IsSuperAdmin;
            Models.Accountant updated = CloneAccountant(_selectedAccountant);
            updated.UpdatedBy = actingAdmin.AdminID;
            updated.UpdatedAt = DateTime.Now;

            bool updatePassword = false;

            if (isSuperAdmin)
            {
                string nationalId = NationalIDtextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(nationalId) && !AccountantController.IsValidNationalID(nationalId))
                {
                    MessageBox.Show("National ID format is invalid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    NationalIDtextBox.Focus();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(nationalId) && AccountantController.IsNationalIDExists(nationalId, updated.AccountantID))
                {
                    MessageBox.Show("Another Accountant already has this National ID.", "Duplicate National ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    NationalIDtextBox.Focus();
                    return;
                }

                string costCenter = AssignedCostCenterCodetextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(costCenter) && !AccountantController.IsValidCostCenterCode(costCenter))
                {
                    MessageBox.Show("Cost Center Code may contain only letters, digits, hyphens, and underscores.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    AssignedCostCenterCodetextBox.Focus();
                    return;
                }

                string certId = CertificationIDtextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(certId) && AccountantController.IsCertificationIDExists(certId, updated.AccountantID))
                {
                    MessageBox.Show("Another Accountant already has this Certification ID.", "Duplicate Certification ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CertificationIDtextBox.Focus();
                    return;
                }

                string emergencyPhone = EmergencyContactPhonetextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(emergencyPhone) && !UserController.IsValidPhoneNumber(emergencyPhone))
                {
                    MessageBox.Show("Emergency phone number format is invalid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    EmergencyContactPhonetextBox.Focus();
                    return;
                }

                DateTime? joiningDate = JoiningDatedateTimePicker.Checked ? JoiningDatedateTimePicker.Value.Date : null;
                DateTime? terminationDate = TerminationDatedateTimePicker.Checked ? TerminationDatedateTimePicker.Value.Date : null;
                if (joiningDate.HasValue && terminationDate.HasValue && terminationDate.Value < joiningDate.Value)
                {
                    MessageBox.Show("Termination date cannot be earlier than joining date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(ResetPasswordtextBox.Text) || !string.IsNullOrEmpty(ConfirmResetPasswordtextBox.Text))
                {
                    if (ResetPasswordtextBox.Text != ConfirmResetPasswordtextBox.Text)
                    {
                        MessageBox.Show("Reset password and confirmation do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ConfirmResetPasswordtextBox.Focus();
                        return;
                    }

                    if (!UserController.IsStrongPassword(ResetPasswordtextBox.Text))
                    {
                        MessageBox.Show("Reset password does not meet password strength requirements.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ResetPasswordtextBox.Focus();
                        return;
                    }

                    updated.PasswordHash = PasswordHasher.HashPassword(ResetPasswordtextBox.Text);
                    updated.PasswordChangedAt = DateTime.Now;
                    updatePassword = true;
                }

                updated.Designation = DesignationcomboBox.Text.Trim();
                updated.Department = DepartmenttextBox.Text.Trim();
                updated.NationalID = nationalId;
                updated.EmploymentType = EmploymentTypecomboBox.SelectedItem?.ToString() ?? "Full-Time";
                updated.MonthlySalary = MonthlySalarynumericUpDown.Value;
                updated.IsActive = IsActivecheckBox.Checked;
                updated.EmergencyContactName = EmergencyContactNametextBox.Text.Trim();
                updated.EmergencyContactPhone = emergencyPhone;
                updated.JoiningDate = joiningDate;
                updated.TerminationDate = terminationDate;
                updated.ReportsToAdminID = (ReportsToAdmincomboBox.SelectedItem as SupervisorAdminItem)?.AdminID ?? string.Empty;
                updated.AssignedCostCenterCode = costCenter;
                updated.CertificationID = certId;
                updated.FiscalLedgerScope = FiscalLedgerScopecomboBox.SelectedItem?.ToString() ?? "Branch Only";

                updated.MaxExpenseEntryAmount = MaxExpenseEntryAmountnumericUpDown.Value;
                updated.MaxJournalAdjustmentAmount = MaxJournalAdjustmentAmountnumericUpDown.Value;
                updated.MaxSupplierPayoutAmount = MaxSupplierPayoutAmountnumericUpDown.Value;
                updated.MaxPettyCashReconciliationAmount = MaxPettyCashReconciliationAmountnumericUpDown.Value;

                updated.CanManageExpenses = CanManageExpensescheckBox.Checked;
                updated.CanApproveExpenses = CanApproveExpensescheckBox.Checked;
                updated.CanViewBranchReports = CanViewBranchReportscheckBox.Checked;
                updated.CanViewReports = CanViewReportscheckBox.Checked;
                updated.CanExportData = CanExportDatacheckBox.Checked;
                updated.CanAuditCashRegisters = CanAuditCashRegisterscheckBox.Checked;
                updated.CanManageTaxCompliance = CanManageTaxCompliancecheckBox.Checked;
                updated.CanReconcileSuppliers = CanReconcileSupplierscheckBox.Checked;
                updated.Notes = NotestextBox.Text.Trim();
            }

            string twoFactorMethod = TwoFactorEnabledcheckBox.Checked
                ? (TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "Authenticator")
                : "None";

            if (TwoFactorEnabledcheckBox.Checked && string.Equals(twoFactorMethod, "None", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please choose Email, SMS, or Authenticator when 2FA is enabled.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TwoFactorEnabledcheckBox.Checked && string.Equals(twoFactorMethod, "SMS", StringComparison.OrdinalIgnoreCase) &&
                !UserController.IsValidPhoneNumber(updated.PhoneNumber))
            {
                MessageBox.Show("Cannot enable SMS 2FA because this Accountant account does not have a valid Phone Number.", "Contact Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TwoFactorEnabledcheckBox.Checked && string.Equals(twoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                !UserController.IsValidEmail(updated.Email))
            {
                MessageBox.Show("Cannot enable Email 2FA because this Accountant account does not have a valid Email address.", "Contact Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PinCodetextBox.Text))
            {
                if (!PinCodetextBox.Text.All(char.IsDigit) || PinCodetextBox.Text.Length < 4 || PinCodetextBox.Text.Length > 12)
                {
                    MessageBox.Show("Finance PIN must be 4 to 12 digits.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    PinCodetextBox.Focus();
                    return;
                }
                updated.PinHash = PinHasher.HashPin(PinCodetextBox.Text.Trim());
            }

            updated.TwoFactorEnabled = TwoFactorEnabledcheckBox.Checked;
            updated.TwoFactorMethod = twoFactorMethod;
            updated.MustChangePassword = MustChangePasswordcheckBox.Checked;
            if (!updatePassword)
                updated.PasswordChangedAt = PasswordChangedAtdateTimePicker.Checked ? PasswordChangedAtdateTimePicker.Value : null;
            updated.PasswordExpiresAt = PasswordExpiresAtdateTimePicker.Checked ? PasswordExpiresAtdateTimePicker.Value : null;
            updated.FailedLoginAttempts = (int)FailedLoginAttemptsnumericUpDown.Value;
            updated.IsLockedOut = IsLockedOutcheckBox.Checked;
            updated.LockoutEndAt = LockoutEndAtdateTimePicker.Checked ? LockoutEndAtdateTimePicker.Value : null;
            updated.LastLoginIP = LastLoginIPtextBox.Text.Trim();
            updated.ShiftStartTime = ShiftStartTimedateTimePicker.Checked ? ShiftStartTimedateTimePicker.Value.TimeOfDay : null;
            updated.ShiftEndTime = ShiftEndTimedateTimePicker.Checked ? ShiftEndTimedateTimePicker.Value.TimeOfDay : null;

            if (!AccountantController.UpdateAccountant(updated, out string errorMessage, updatePassword))
            {
                MessageBox.Show($"Failed to update Accountant:\n{errorMessage}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Accountant {updated.AccountantID} updated successfully.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDirectory(SearchtextBox.Text, updated.AccountantID);
        }

        private void Deletebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedAccountant == null)
                return;

            Models.Admin? actingAdmin = GetActingAdmin();
            if (actingAdmin == null || !actingAdmin.IsSuperAdmin)
            {
                MessageBox.Show("Only a SuperAdmin can permanently delete an Accountant account.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Accountant '{_selectedAccountant.FullName}' ({_selectedAccountant.AccountantID}) and linked User '{_selectedAccountant.UserID}'?",
                "Confirm Permanent Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (!AccountantController.DeleteAccountant(_selectedAccountant.AccountantID, out string errorMessage))
            {
                MessageBox.Show($"Delete failed:\n{errorMessage}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Accountant deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDirectory(SearchtextBox.Text);
        }

        private void AddNewbutton_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddAccountantGUI();
            addForm.ShowDialog(this);
            RefreshAll();
        }

        private void Searchbutton_Click(object? sender, EventArgs e)
        {
            LoadDirectory(SearchtextBox.Text);
        }

        private void ClearSearchbutton_Click(object? sender, EventArgs e)
        {
            SearchtextBox.Clear();
            LoadDirectory();
        }

        private void SelectSupervisorCombo(string? adminID)
        {
            var items = ReportsToAdmincomboBox.DataSource as List<SupervisorAdminItem>;
            if (items == null) return;
            int idx = string.IsNullOrWhiteSpace(adminID)
                ? 0
                : items.FindIndex(a => string.Equals(a.AdminID, adminID, StringComparison.OrdinalIgnoreCase));
            ReportsToAdmincomboBox.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private static void SetDatePicker(DateTimePicker picker, DateTime? value)
        {
            if (value.HasValue)
            {
                picker.Value = value.Value < picker.MinDate ? picker.MinDate : (value.Value > picker.MaxDate ? picker.MaxDate : value.Value);
                picker.Checked = true;
            }
            else
            {
                picker.Checked = false;
            }
        }

        private static void SetTimePicker(DateTimePicker picker, TimeSpan? value)
        {
            if (value.HasValue)
            {
                picker.Value = DateTime.Today.Add(value.Value);
                picker.Checked = true;
            }
            else
            {
                picker.Checked = false;
            }
        }

        private static decimal ClampNumeric(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum) return nud.Minimum;
            if (value > nud.Maximum) return nud.Maximum;
            return value;
        }

        private static Models.Accountant CloneAccountant(Models.Accountant src)
        {
            return new Models.Accountant(
                accountantID: src.AccountantID,
                userID: src.UserID,
                fullName: src.FullName,
                dateOfBirth: src.DateOfBirth,
                gender: src.Gender,
                photo: src.Photo,
                phoneNumber: src.PhoneNumber,
                email: src.Email,
                address: src.Address,
                username: src.Username,
                passwordHash: src.PasswordHash,
                roleID: src.RoleID,
                isActive: src.IsActive,
                branchID: src.BranchID,
                securityQuestion1: src.SecurityQuestion1,
                securityAnswer1: src.SecurityAnswer1,
                securityQuestion2: src.SecurityQuestion2,
                securityAnswer2: src.SecurityAnswer2,
                subRoleID: src.SubRoleID,
                roleName: src.RoleName,
                lastLogin: src.LastLogin,
                lastLogout: src.LastLogout,
                createdBy: src.CreatedBy,
                createdAt: src.CreatedAt,
                updatedBy: src.UpdatedBy,
                updatedAt: src.UpdatedAt,
                assignedSubRole: src.AssignedSubRole,
                assignedRole: src.AssignedRole,
                designation: src.Designation,
                department: src.Department,
                nationalID: src.NationalID,
                employmentType: src.EmploymentType,
                monthlySalary: src.MonthlySalary,
                emergencyContactName: src.EmergencyContactName,
                emergencyContactPhone: src.EmergencyContactPhone,
                joiningDate: src.JoiningDate,
                terminationDate: src.TerminationDate,
                reportsToAdminID: src.ReportsToAdminID,
                assignedCostCenterCode: src.AssignedCostCenterCode,
                certificationID: src.CertificationID,
                fiscalLedgerScope: src.FiscalLedgerScope,
                maxExpenseEntryAmount: src.MaxExpenseEntryAmount,
                maxJournalAdjustmentAmount: src.MaxJournalAdjustmentAmount,
                maxSupplierPayoutAmount: src.MaxSupplierPayoutAmount,
                maxPettyCashReconciliationAmount: src.MaxPettyCashReconciliationAmount,
                twoFactorEnabled: src.TwoFactorEnabled,
                twoFactorMethod: src.TwoFactorMethod,
                pinHash: src.PinHash,
                mustChangePassword: src.MustChangePassword,
                passwordChangedAt: src.PasswordChangedAt,
                passwordExpiresAt: src.PasswordExpiresAt,
                failedLoginAttempts: src.FailedLoginAttempts,
                isLockedOut: src.IsLockedOut,
                lockoutEndAt: src.LockoutEndAt,
                lastLoginIP: src.LastLoginIP,
                shiftStartTime: src.ShiftStartTime,
                shiftEndTime: src.ShiftEndTime,
                canManageExpenses: src.CanManageExpenses,
                canApproveExpenses: src.CanApproveExpenses,
                canViewBranchReports: src.CanViewBranchReports,
                canViewReports: src.CanViewReports,
                canExportData: src.CanExportData,
                canAuditCashRegisters: src.CanAuditCashRegisters,
                canManageTaxCompliance: src.CanManageTaxCompliance,
                canReconcileSuppliers: src.CanReconcileSuppliers,
                notes: src.Notes);
        }
    }
}
