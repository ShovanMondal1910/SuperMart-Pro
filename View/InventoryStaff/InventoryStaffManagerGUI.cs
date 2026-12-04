using SuperMart_Pro.Controllers;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.InventoryStaff
{
    public partial class InventoryStaffManagerGUI : Form
    {
        private List<Models.InventoryStaff> _allStaff = new();
        private List<Models.Admin> _activeAdmins = new();
        private Models.InventoryStaff? _selectedStaff;
        private bool _isLoadingSelection;

        private sealed class AdminComboItem
        {
            public Models.Admin? Admin { get; init; }
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class ManagerComboItem
        {
            public string ManagerID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public InventoryStaffManagerGUI()
        {
            InitializeComponent();
            AttachEventHandlers();
            AttachMouseWheelGuards();
        }

        private void AttachEventHandlers()
        {
            Load += InventoryStaffManagerGUI_Load;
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
            InventoryStaffDataGridView.SelectionChanged += InventoryStaffDataGridView_SelectionChanged;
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
                MaxStockAdjustmentValuenumericUpDown,
                MaxWriteOffAmountnumericUpDown,
                MaxPurchaseReceiveAmountnumericUpDown,
                FailedLoginAttemptsnumericUpDown
            })
            {
                nud.MouseWheel += (s, e) =>
                {
                    if (e is HandledMouseEventArgs h) h.Handled = true;
                };
            }
        }

        private void InventoryStaffManagerGUI_Load(object? sender, EventArgs e)
        {
            InventoryStaffController.EnsureTablesCreated();
            LoadActingAdmins();
            LoadDesignations();
            LoadReportingManagers();
            RefreshAll();
            UpdateTwoFactorMethodState();
            ApplyRoleAccessState();
        }

        private void RefreshAll()
        {
            string? selectedStaffId = _selectedStaff?.InventoryStaffID;
            LoadActingAdmins();
            LoadDesignations();
            LoadReportingManagers();
            LoadDirectory(SearchtextBox.Text, selectedStaffId);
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
                .Where(sr => string.Equals(sr.RoleName, "InventoryStaff", StringComparison.OrdinalIgnoreCase))
                .Select(sr => sr.SubRoleName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();

            DesignationcomboBox.Items.Clear();
            foreach (string name in items)
                DesignationcomboBox.Items.Add(name);

            DesignationcomboBox.Text = current;
        }

        private void LoadReportingManagers()
        {
            string? currentManagerId = (ReportsToManagercomboBox.SelectedItem as ManagerComboItem)?.ManagerID;
            var items = new List<ManagerComboItem>
            {
                new ManagerComboItem { ManagerID = string.Empty, DisplayText = "(None)" }
            };

            foreach (Models.Manager mgr in ManagerController.GetAllManagers(activeOnly: true))
            {
                items.Add(new ManagerComboItem
                {
                    ManagerID = mgr.ManagerID,
                    DisplayText = $"{mgr.FullName} ({mgr.ManagerID})"
                });
            }

            ReportsToManagercomboBox.DataSource = null;
            ReportsToManagercomboBox.DisplayMember = nameof(ManagerComboItem.DisplayText);
            ReportsToManagercomboBox.ValueMember = nameof(ManagerComboItem.ManagerID);
            ReportsToManagercomboBox.DataSource = items;

            if (!string.IsNullOrWhiteSpace(currentManagerId))
                SelectManagerCombo(currentManagerId);
            else
                ReportsToManagercomboBox.SelectedIndex = 0;
        }

        private void LoadDirectory(string? keyword = null, string? reselectStaffId = null)
        {
            _allStaff = string.IsNullOrWhiteSpace(keyword)
                ? InventoryStaffController.GetAllInventoryStaff(activeOnly: ActiveOnlycheckBox.Checked)
                : InventoryStaffController.SearchInventoryStaff(keyword.Trim());

            if (ActiveOnlycheckBox.Checked && !string.IsNullOrWhiteSpace(keyword))
                _allStaff = _allStaff.Where(s => s.IsActive).ToList();

            InventoryStaffDataGridView.AutoGenerateColumns = false;
            InventoryStaffDataGridView.DataSource = null;
            InventoryStaffDataGridView.DataSource = _allStaff;

            int activeCount = _allStaff.Count(s => s.IsActive);
            StatusSummarylabel.Text = $"{_allStaff.Count} staff record(s) loaded ({activeCount} active).";

            if (_allStaff.Count == 0)
            {
                ClearEditor();
                return;
            }

            int targetIndex = 0;
            if (!string.IsNullOrWhiteSpace(reselectStaffId))
            {
                int found = _allStaff.FindIndex(s =>
                    string.Equals(s.InventoryStaffID, reselectStaffId, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) targetIndex = found;
            }

            if (targetIndex < InventoryStaffDataGridView.Rows.Count)
            {
                InventoryStaffDataGridView.ClearSelection();
                InventoryStaffDataGridView.Rows[targetIndex].Selected = true;
                InventoryStaffDataGridView.CurrentCell = InventoryStaffDataGridView.Rows[targetIndex].Cells[0];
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
            bool hasSelection = _selectedStaff != null;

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
                ? "SuperAdmin access active: Section 3 fields and inventory permissions are unlocked."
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

        private void InventoryStaffDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (InventoryStaffDataGridView.CurrentRow?.DataBoundItem is not Models.InventoryStaff staff)
                return;

            BindSelectedStaff(staff);
        }

        private void BindSelectedStaff(Models.InventoryStaff staff)
        {
            _isLoadingSelection = true;
            try
            {
                _selectedStaff = staff;

                // Section 1 (Read-Only)
                InventoryStaffIDtextBox.Text = staff.InventoryStaffID;
                UserIDtextBox.Text = staff.UserID;
                UsernametextBox.Text = staff.Username;
                FullNametextBox.Text = staff.FullName;
                BranchtextBox.Text = staff.BranchID;
                RoletextBox.Text = string.IsNullOrWhiteSpace(staff.RoleName) ? staff.RoleID : $"{staff.RoleName} ({staff.RoleID})";
                SubRoletextBox.Text = staff.AssignedSubRole?.SubRoleName ?? staff.SubRoleID;
                ContactInfotextBox.Text = $"{staff.PhoneNumber} | {staff.Email}";
                CreatedUpdatedlabel.Text =
                    $"Created: {staff.CreatedAt:yyyy-MM-dd HH:mm} by {staff.CreatedBy}   |   Updated: {staff.UpdatedAt:yyyy-MM-dd HH:mm} by {staff.UpdatedBy}";

                // Section 3 (SuperAdmin)
                DesignationcomboBox.Text = staff.Designation;
                DepartmenttextBox.Text = staff.Department;
                NationalIDtextBox.Text = staff.NationalID;
                EmploymentTypecomboBox.SelectedItem = EmploymentTypecomboBox.Items.Cast<string>()
                    .FirstOrDefault(x => string.Equals(x, staff.EmploymentType, StringComparison.OrdinalIgnoreCase))
                    ?? "Full-Time";
                MonthlySalarynumericUpDown.Value = ClampNumeric(MonthlySalarynumericUpDown, staff.MonthlySalary);
                IsActivecheckBox.Checked = staff.IsActive;
                EmergencyContactNametextBox.Text = staff.EmergencyContactName;
                EmergencyContactPhonetextBox.Text = staff.EmergencyContactPhone;
                SetDatePicker(JoiningDatedateTimePicker, staff.JoiningDate);
                SetDatePicker(TerminationDatedateTimePicker, staff.TerminationDate);
                SelectManagerCombo(staff.ReportsToManagerID);
                AssignedWarehouseCodetextBox.Text = staff.AssignedWarehouseCode;
                AssignedZonetextBox.Text = staff.AssignedZone;
                MaxStockAdjustmentValuenumericUpDown.Value = ClampNumeric(MaxStockAdjustmentValuenumericUpDown, staff.MaxStockAdjustmentValue);
                MaxWriteOffAmountnumericUpDown.Value = ClampNumeric(MaxWriteOffAmountnumericUpDown, staff.MaxWriteOffAmount);
                MaxPurchaseReceiveAmountnumericUpDown.Value = ClampNumeric(MaxPurchaseReceiveAmountnumericUpDown, staff.MaxPurchaseReceiveAmount);
                ResetPasswordtextBox.Clear();
                ConfirmResetPasswordtextBox.Clear();

                CanManageProductscheckBox.Checked = staff.CanManageProducts;
                CanManageInventorycheckBox.Checked = staff.CanManageInventory;
                CanManageStockcheckBox.Checked = staff.CanManageStock;
                CanManageSupplierscheckBox.Checked = staff.CanManageSuppliers;
                CanReceiveShipmentscheckBox.Checked = staff.CanReceiveShipments;
                CanTransferStockcheckBox.Checked = staff.CanTransferStock;
                CanAdjustStockcheckBox.Checked = staff.CanAdjustStock;
                CanWriteOffDamagedcheckBox.Checked = staff.CanWriteOffDamaged;
                NotestextBox.Text = staff.Notes;

                // Section 4 (Admin + SuperAdmin)
                TwoFactorEnabledcheckBox.Checked = staff.TwoFactorEnabled;
                TwoFactorMethodcomboBox.SelectedItem = TwoFactorMethodcomboBox.Items.Cast<string>()
                    .FirstOrDefault(x => string.Equals(x, staff.TwoFactorMethod, StringComparison.OrdinalIgnoreCase))
                    ?? "None";
                PinCodetextBox.Clear();
                MustChangePasswordcheckBox.Checked = staff.MustChangePassword;
                SetDatePicker(PasswordChangedAtdateTimePicker, staff.PasswordChangedAt);
                SetDatePicker(PasswordExpiresAtdateTimePicker, staff.PasswordExpiresAt);
                FailedLoginAttemptsnumericUpDown.Value = ClampNumeric(FailedLoginAttemptsnumericUpDown, staff.FailedLoginAttempts);
                IsLockedOutcheckBox.Checked = staff.IsLockedOut;
                SetDatePicker(LockoutEndAtdateTimePicker, staff.LockoutEndAt);
                LastLoginIPtextBox.Text = staff.LastLoginIP;
                SetTimePicker(ShiftStartTimedateTimePicker, staff.ShiftStartTime);
                SetTimePicker(ShiftEndTimedateTimePicker, staff.ShiftEndTime);
            }
            finally
            {
                _isLoadingSelection = false;
                ApplyRoleAccessState();
            }
        }

        private void ClearEditor()
        {
            _selectedStaff = null;
            InventoryStaffDataGridView.ClearSelection();

            InventoryStaffIDtextBox.Clear();
            UserIDtextBox.Clear();
            UsernametextBox.Clear();
            FullNametextBox.Clear();
            BranchtextBox.Clear();
            RoletextBox.Clear();
            SubRoletextBox.Clear();
            ContactInfotextBox.Clear();
            CreatedUpdatedlabel.Text = "Audit metadata will appear when a staff record is selected.";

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
            if (ReportsToManagercomboBox.Items.Count > 0) ReportsToManagercomboBox.SelectedIndex = 0;
            AssignedWarehouseCodetextBox.Clear();
            AssignedZonetextBox.Clear();
            MaxStockAdjustmentValuenumericUpDown.Value = 0m;
            MaxWriteOffAmountnumericUpDown.Value = 0m;
            MaxPurchaseReceiveAmountnumericUpDown.Value = 0m;
            ResetPasswordtextBox.Clear();
            ConfirmResetPasswordtextBox.Clear();

            CanManageProductscheckBox.Checked = false;
            CanManageInventorycheckBox.Checked = true;
            CanManageStockcheckBox.Checked = true;
            CanManageSupplierscheckBox.Checked = false;
            CanReceiveShipmentscheckBox.Checked = true;
            CanTransferStockcheckBox.Checked = false;
            CanAdjustStockcheckBox.Checked = false;
            CanWriteOffDamagedcheckBox.Checked = false;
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
            if (_selectedStaff == null)
            {
                MessageBox.Show("Please select an inventory staff member from the directory first.", "No Selection",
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
            Models.InventoryStaff updated = CloneStaff(_selectedStaff);
            updated.UpdatedBy = actingAdmin.AdminID;
            updated.UpdatedAt = DateTime.Now;

            bool updatePassword = false;

            // Section 3 updates (SuperAdmin only)
            if (isSuperAdmin)
            {
                string nationalId = NationalIDtextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(nationalId) && !InventoryStaffController.IsValidNationalID(nationalId))
                {
                    MessageBox.Show("National ID format is invalid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    NationalIDtextBox.Focus();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(nationalId) && InventoryStaffController.IsNationalIDExists(nationalId, updated.InventoryStaffID))
                {
                    MessageBox.Show("Another inventory staff member already has this National ID.", "Duplicate National ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    NationalIDtextBox.Focus();
                    return;
                }

                string warehouseCode = AssignedWarehouseCodetextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(warehouseCode) && !InventoryStaffController.IsValidWarehouseCode(warehouseCode))
                {
                    MessageBox.Show("Warehouse Code may contain only letters, digits, hyphens, and underscores.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    AssignedWarehouseCodetextBox.Focus();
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
                updated.ReportsToManagerID = (ReportsToManagercomboBox.SelectedItem as ManagerComboItem)?.ManagerID ?? string.Empty;
                updated.AssignedWarehouseCode = warehouseCode;
                updated.AssignedZone = AssignedZonetextBox.Text.Trim();
                updated.MaxStockAdjustmentValue = MaxStockAdjustmentValuenumericUpDown.Value;
                updated.MaxWriteOffAmount = MaxWriteOffAmountnumericUpDown.Value;
                updated.MaxPurchaseReceiveAmount = MaxPurchaseReceiveAmountnumericUpDown.Value;

                updated.CanManageProducts = CanManageProductscheckBox.Checked;
                updated.CanManageInventory = CanManageInventorycheckBox.Checked;
                updated.CanManageStock = CanManageStockcheckBox.Checked;
                updated.CanManageSuppliers = CanManageSupplierscheckBox.Checked;
                updated.CanReceiveShipments = CanReceiveShipmentscheckBox.Checked;
                updated.CanTransferStock = CanTransferStockcheckBox.Checked;
                updated.CanAdjustStock = CanAdjustStockcheckBox.Checked;
                updated.CanWriteOffDamaged = CanWriteOffDamagedcheckBox.Checked;
                updated.Notes = NotestextBox.Text.Trim();
            }

            // Section 4 updates (Admin + SuperAdmin)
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
                MessageBox.Show("Cannot enable SMS 2FA because this staff account does not have a valid Phone Number.", "Contact Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TwoFactorEnabledcheckBox.Checked && string.Equals(twoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                !UserController.IsValidEmail(updated.Email))
            {
                MessageBox.Show("Cannot enable Email 2FA because this staff account does not have a valid Email address.", "Contact Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PinCodetextBox.Text))
            {
                if (!PinCodetextBox.Text.All(char.IsDigit) || PinCodetextBox.Text.Length < 4 || PinCodetextBox.Text.Length > 12)
                {
                    MessageBox.Show("Scanner PIN must be 4 to 12 digits.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (!InventoryStaffController.UpdateInventoryStaff(updated, out string errorMessage, updatePassword))
            {
                MessageBox.Show($"Failed to update Inventory Staff:\n{errorMessage}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Inventory Staff {updated.InventoryStaffID} updated successfully.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDirectory(SearchtextBox.Text, updated.InventoryStaffID);
        }

        private void Deletebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedStaff == null)
                return;

            Models.Admin? actingAdmin = GetActingAdmin();
            if (actingAdmin == null || !actingAdmin.IsSuperAdmin)
            {
                MessageBox.Show("Only a SuperAdmin can permanently delete an inventory staff account.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Inventory Staff '{_selectedStaff.FullName}' ({_selectedStaff.InventoryStaffID}) and linked User '{_selectedStaff.UserID}'?",
                "Confirm Permanent Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (!InventoryStaffController.DeleteInventoryStaff(_selectedStaff.InventoryStaffID, out string errorMessage))
            {
                MessageBox.Show($"Delete failed:\n{errorMessage}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Inventory Staff deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDirectory(SearchtextBox.Text);
        }

        private void AddNewbutton_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddInventoryStaffGUI();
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

        private void SelectManagerCombo(string? managerID)
        {
            var items = ReportsToManagercomboBox.DataSource as List<ManagerComboItem>;
            if (items == null) return;
            int idx = string.IsNullOrWhiteSpace(managerID)
                ? 0
                : items.FindIndex(m => string.Equals(m.ManagerID, managerID, StringComparison.OrdinalIgnoreCase));
            ReportsToManagercomboBox.SelectedIndex = idx >= 0 ? idx : 0;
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

        private static Models.InventoryStaff CloneStaff(Models.InventoryStaff src)
        {
            return new Models.InventoryStaff(
                inventoryStaffID: src.InventoryStaffID,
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
                reportsToManagerID: src.ReportsToManagerID,
                assignedWarehouseCode: src.AssignedWarehouseCode,
                assignedZone: src.AssignedZone,
                maxStockAdjustmentValue: src.MaxStockAdjustmentValue,
                maxWriteOffAmount: src.MaxWriteOffAmount,
                maxPurchaseReceiveAmount: src.MaxPurchaseReceiveAmount,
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
                canManageProducts: src.CanManageProducts,
                canManageInventory: src.CanManageInventory,
                canManageStock: src.CanManageStock,
                canManageSuppliers: src.CanManageSuppliers,
                canReceiveShipments: src.CanReceiveShipments,
                canTransferStock: src.CanTransferStock,
                canAdjustStock: src.CanAdjustStock,
                canWriteOffDamaged: src.CanWriteOffDamaged,
                notes: src.Notes);
        }
    }
}
