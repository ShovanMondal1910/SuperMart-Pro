using SuperMart_Pro.Controllers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Cashier
{
    public partial class CashierManagerGUI : Form
    {
        private readonly Models.Admin? _lockedSessionAdmin;
        private Models.Admin? _actingAdmin;
        private Models.Cashier? _selectedCashier;
        private bool _isLoadingData;
        private bool _isBindingLookups;

        private sealed class ActingAdminComboItem
        {
            public string AdminID { get; init; } = string.Empty;
            public bool IsSuperAdmin { get; init; }
            public string DisplayText { get; init; } = string.Empty;
            public Models.Admin? Source { get; init; }
            public override string ToString() => DisplayText;
        }

        private sealed class RoleComboItem
        {
            public string RoleID { get; init; } = string.Empty;
            public string RoleName { get; init; } = string.Empty;
            public string DisplayText => $"{RoleName} ({RoleID})";
            public override string ToString() => DisplayText;
        }

        private sealed class SubRoleComboItem
        {
            public string SubRoleID { get; init; } = string.Empty;
            public string SubRoleName { get; init; } = string.Empty;
            public string DisplayText => SubRoleName;
            public override string ToString() => DisplayText;
        }

        private sealed class BranchComboItem
        {
            public string BranchID { get; init; } = string.Empty;
            public string BranchName { get; init; } = string.Empty;
            public string DisplayText => $"{BranchName} ({BranchID})";
            public override string ToString() => DisplayText;
        }

        private sealed class ManagerComboItem
        {
            public string ManagerID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class CashierGridRow
        {
            public string CashierID { get; init; } = string.Empty;
            public string UserID { get; init; } = string.Empty;
            public string FullName { get; init; } = string.Empty;
            public string Username { get; init; } = string.Empty;
            public string RoleName { get; init; } = string.Empty;
            public string Designation { get; init; } = string.Empty;
            public string BranchID { get; init; } = string.Empty;
            public string AssignedTerminalCode { get; init; } = string.Empty;
            public string ReportsToManagerID { get; init; } = string.Empty;
            public bool IsActive { get; init; }
            public bool IsLockedOut { get; init; }
            public Models.Cashier Source { get; init; } = new();
        }

        public CashierManagerGUI() : this(null)
        {
        }

        public CashierManagerGUI(Models.Admin? actingAdmin)
        {
            _lockedSessionAdmin = actingAdmin;
            _actingAdmin = actingAdmin;

            InitializeComponent();
            AttachMouseWheelGuards();

            RolecomboBox.SelectedIndexChanged += RolecomboBox_SelectedIndexChanged;
            ActingAdmincomboBox.SelectedIndexChanged += ActingAdmincomboBox_SelectedIndexChanged;
        }

        private void AttachMouseWheelGuards()
        {
            PreventMouseWheelValueChange(RolecomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(SubRolecomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(BranchcomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(ReportsToManagercomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(GendercomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(DesignationcomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(DepartmentcomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(EmploymentTypecomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(OpeningFloatAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxDiscountPercentnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxRefundAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxCashTransactionAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MonthlySalarynumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(HourlyRatenumericUpDown, leftScrollPanel);
        }

        private static void PreventMouseWheelValueChange(Control control, ScrollableControl scrollHost)
        {
            control.MouseWheel += (_, e) =>
            {
                if (control is ComboBox combo && combo.DroppedDown)
                    return;

                if (e is HandledMouseEventArgs handled)
                    handled.Handled = true;

                if (scrollHost.VerticalScroll.Visible)
                {
                    int current = -scrollHost.AutoScrollPosition.Y;
                    int next = Math.Clamp(current - e.Delta / 3, 0, scrollHost.VerticalScroll.Maximum);
                    scrollHost.AutoScrollPosition = new Point(-scrollHost.AutoScrollPosition.X, next);
                }
            };
        }

        private void CashierManagerGUI_Load(object? sender, EventArgs e)
        {
            CashierController.EnsureTablesCreated();
            LoadLookupData();
            LoadCashierDirectory();
            ClearFields();
        }

        private static bool IsRestrictedHigherRoleName(string? roleName) =>
            string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Super Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Manager", StringComparison.OrdinalIgnoreCase);

        private void LoadLookupData()
        {
            _isBindingLookups = true;
            try
            {
                List<Models.Role> roles = RoleController.GetAllRoles();
                Models.Role? cashierRole = roles.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Cashier", StringComparison.OrdinalIgnoreCase));

                List<RoleComboItem> roleItems = roles
                    .Where(r => !IsRestrictedHigherRoleName(r.RoleName) &&
                                (cashierRole == null || r.HierarchyLevel >= cashierRole.HierarchyLevel))
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                RolecomboBox.DataSource = null;
                RolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                RolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                RolecomboBox.DataSource = roleItems;
                RolecomboBox.SelectedIndex = -1;

                LoadCashierDesignations(roles);

                List<BranchComboItem> branchItems = BranchController.GetAllBranches()
                    .Select(b => new BranchComboItem { BranchID = b.BranchID, BranchName = b.BranchName })
                    .ToList();

                BranchcomboBox.DataSource = null;
                BranchcomboBox.DisplayMember = nameof(BranchComboItem.DisplayText);
                BranchcomboBox.ValueMember = nameof(BranchComboItem.BranchID);
                BranchcomboBox.DataSource = branchItems;
                BranchcomboBox.SelectedIndex = -1;

                LoadReportingManagers();
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private void LoadCashierDesignations(List<Models.Role>? cachedRoles = null)
        {
            List<Models.Role> roles = cachedRoles ?? RoleController.GetAllRoles();
            Models.Role? cashierRole = roles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Cashier", StringComparison.OrdinalIgnoreCase));

            List<Models.SubRole> cashierSubRoles = cashierRole != null
                ? RoleController.GetAllSubRoles(cashierRole.RoleID)
                : RoleController.GetAllSubRoles()
                    .Where(sr => string.Equals(sr.RoleName, "Cashier", StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var items = cashierSubRoles
                .Select(sr => new SubRoleComboItem
                {
                    SubRoleID = sr.SubRoleID,
                    SubRoleName = sr.SubRoleName
                })
                .ToList();

            DesignationcomboBox.DataSource = null;
            DesignationcomboBox.DisplayMember = nameof(SubRoleComboItem.DisplayText);
            DesignationcomboBox.ValueMember = nameof(SubRoleComboItem.SubRoleID);
            DesignationcomboBox.DataSource = items;
            DesignationcomboBox.SelectedIndex = -1;
        }

        private void LoadSubRolesForRole(string? roleID)
        {
            List<Models.SubRole> subRoles = string.IsNullOrWhiteSpace(roleID)
                ? new List<Models.SubRole>()
                : RoleController.GetAllSubRoles(roleID);

            var items = subRoles
                .Select(sr => new SubRoleComboItem
                {
                    SubRoleID = sr.SubRoleID,
                    SubRoleName = sr.SubRoleName
                })
                .ToList();

            SubRolecomboBox.DataSource = null;
            SubRolecomboBox.DisplayMember = nameof(SubRoleComboItem.DisplayText);
            SubRolecomboBox.ValueMember = nameof(SubRoleComboItem.SubRoleID);
            SubRolecomboBox.DataSource = items;
            SubRolecomboBox.SelectedIndex = -1;
        }

        private void LoadReportingManagers(List<Models.Manager>? cachedManagers = null)
        {
            List<Models.Manager> managers = cachedManagers ?? ManagerController.GetAllManagers(activeOnly: true);
            var items = new List<ManagerComboItem>
            {
                new ManagerComboItem { ManagerID = string.Empty, DisplayText = "(None)" }
            };

            foreach (Models.Manager manager in managers.Where(m => m.IsActive))
            {
                items.Add(new ManagerComboItem
                {
                    ManagerID = manager.ManagerID,
                    DisplayText = $"{manager.FullName} ({manager.ManagerID})"
                });
            }

            ReportsToManagercomboBox.DataSource = null;
            ReportsToManagercomboBox.DisplayMember = nameof(ManagerComboItem.DisplayText);
            ReportsToManagercomboBox.ValueMember = nameof(ManagerComboItem.ManagerID);
            ReportsToManagercomboBox.DataSource = items;
            ReportsToManagercomboBox.SelectedIndex = 0;
        }

        private void RolecomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingLookups)
                return;

            string? selectedRoleID = (RolecomboBox.SelectedItem as RoleComboItem)?.RoleID;
            LoadSubRolesForRole(selectedRoleID);
        }

        public void LoadCashierDirectory(string? keyword = null, string? selectCashierID = null)
        {
            _isLoadingData = true;
            try
            {
                List<Models.Admin> allAdmins = AdminController.GetAllAdmins();
                BindActingAdminSelector(allAdmins);

                List<Models.Cashier> cashiers = string.IsNullOrWhiteSpace(keyword)
                    ? CashierController.GetAllCashiers()
                    : CashierController.SearchCashiers(keyword);

                var rows = cashiers.Select(c => new CashierGridRow
                {
                    CashierID = c.CashierID,
                    UserID = c.UserID,
                    FullName = c.FullName,
                    Username = c.Username,
                    RoleName = c.RoleName,
                    Designation = c.Designation,
                    BranchID = c.BranchID,
                    AssignedTerminalCode = c.AssignedTerminalCode,
                    ReportsToManagerID = c.ReportsToManagerID,
                    IsActive = c.IsActive,
                    IsLockedOut = c.IsLockedOut,
                    Source = c
                }).ToList();

                cashiersDataGridView.DataSource = null;
                cashiersDataGridView.DataSource = rows;

                SetColumnHeader("CashierID", "Cashier ID");
                SetColumnHeader("UserID", "User ID");
                SetColumnHeader("FullName", "Full Name");
                SetColumnHeader("Username", "Username");
                SetColumnHeader("RoleName", "Role");
                SetColumnHeader("Designation", "Designation");
                SetColumnHeader("BranchID", "Branch");
                SetColumnHeader("AssignedTerminalCode", "Terminal");
                SetColumnHeader("ReportsToManagerID", "Manager");
                SetColumnHeader("IsActive", "Active");
                SetColumnHeader("IsLockedOut", "Locked");
                SetColumnVisible("Source", false);

                if (!string.IsNullOrWhiteSpace(selectCashierID))
                {
                    DataGridViewRow? match = cashiersDataGridView.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.DataBoundItem is CashierGridRow row &&
                                             string.Equals(row.CashierID, selectCashierID, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        match.Selected = true;
                        PopulateCashierEditor(((CashierGridRow)match.DataBoundItem!).Source);
                        return;
                    }
                }

                cashiersDataGridView.ClearSelection();
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void BindActingAdminSelector(List<Models.Admin> allAdmins)
        {
            string? previousAdminID = _actingAdmin?.AdminID;
            bool? previousSuperFlag = _actingAdmin?.IsSuperAdmin;

            _isBindingLookups = true;
            try
            {
                var items = new List<ActingAdminComboItem>();
                if (_lockedSessionAdmin != null)
                {
                    items.Add(new ActingAdminComboItem
                    {
                        AdminID = _lockedSessionAdmin.AdminID,
                        IsSuperAdmin = _lockedSessionAdmin.IsSuperAdmin,
                        DisplayText = $"{(_lockedSessionAdmin.IsSuperAdmin ? "[SuperAdmin]" : "[Admin]")} {_lockedSessionAdmin.FullName} ({_lockedSessionAdmin.AdminID})",
                        Source = _lockedSessionAdmin
                    });
                    ActingAdmincomboBox.Enabled = false;
                }
                else
                {
                    foreach (Models.Admin admin in allAdmins.Where(a => a.IsActive))
                    {
                        items.Add(new ActingAdminComboItem
                        {
                            AdminID = admin.AdminID,
                            IsSuperAdmin = admin.IsSuperAdmin,
                            DisplayText = $"{(admin.IsSuperAdmin ? "[SuperAdmin]" : "[Admin]")} {admin.FullName} ({admin.AdminID})",
                            Source = admin
                        });
                    }

                    // Mode preview fallbacks when launching standalone before login wiring
                    items.Add(new ActingAdminComboItem
                    {
                        AdminID = "PREVIEW-SUPER",
                        IsSuperAdmin = true,
                        DisplayText = "Mode: SuperAdmin (Edits Sections 3 & 4)",
                        Source = new Models.Admin { AdminID = "PREVIEW-SUPER", FullName = "SuperAdmin Session", IsSuperAdmin = true, IsActive = true }
                    });
                    items.Add(new ActingAdminComboItem
                    {
                        AdminID = "PREVIEW-ADMIN",
                        IsSuperAdmin = false,
                        DisplayText = "Mode: Standard Admin (Edits Section 4 Only)",
                        Source = new Models.Admin { AdminID = "PREVIEW-ADMIN", FullName = "Standard Admin Session", IsSuperAdmin = false, IsActive = true }
                    });

                    ActingAdmincomboBox.Enabled = true;
                }

                ActingAdmincomboBox.DataSource = null;
                ActingAdmincomboBox.DisplayMember = nameof(ActingAdminComboItem.DisplayText);
                ActingAdmincomboBox.ValueMember = nameof(ActingAdminComboItem.AdminID);
                ActingAdmincomboBox.DataSource = items;

                ActingAdminComboItem? match = null;
                if (!string.IsNullOrWhiteSpace(previousAdminID))
                    match = items.FirstOrDefault(i => string.Equals(i.AdminID, previousAdminID, StringComparison.OrdinalIgnoreCase));
                if (match == null && previousSuperFlag.HasValue)
                    match = items.FirstOrDefault(i => i.IsSuperAdmin == previousSuperFlag.Value);
                match ??= items.FirstOrDefault();

                if (match != null)
                {
                    ActingAdmincomboBox.SelectedItem = match;
                    _actingAdmin = match.Source;
                }
            }
            finally
            {
                _isBindingLookups = false;
            }

            ApplyEditorAccessRules();
        }

        private void ActingAdmincomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingLookups)
                return;

            _actingAdmin = (ActingAdmincomboBox.SelectedItem as ActingAdminComboItem)?.Source;
            ApplyEditorAccessRules();
            ClearErrorLabels();
        }

        /// <summary>
        /// Enforces role-based edit boundaries:
        /// - SuperAdmin (IsSuperAdmin == true): can edit BOTH Section 3 (when not editing self UserID) AND Section 4.
        /// - Standard Admin (IsSuperAdmin == false): can edit ONLY Section 4 (HR & Operational Profile).
        /// - Section 1 (Identity/Audit) and Section 2 (Personal Secrets) are never editable here.
        /// </summary>
        private void ApplyEditorAccessRules()
        {
            bool hasSelection = _selectedCashier != null;
            bool isActingSuperAdmin = _actingAdmin?.IsSuperAdmin ?? false;
            bool isSelfTarget = _actingAdmin != null &&
                                _selectedCashier != null &&
                                !string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                                string.Equals(_actingAdmin.UserID, _selectedCashier.UserID, StringComparison.OrdinalIgnoreCase);

            bool canEditSection3 = hasSelection && isActingSuperAdmin && !isSelfTarget;
            bool canEditSection4 = hasSelection;

            SetContainerControlsEditable(section3Table, canEditSection3, section3HeaderTable);
            SetContainerControlsEditable(section4Table, canEditSection4, section4HeaderTable);

            if (!hasSelection)
            {
                section3AccessLabel.Text = "Select a cashier";
                section3AccessLabel.ForeColor = Color.FromArgb(100, 112, 128);
                section4AccessLabel.Text = "Select a cashier";
                section4AccessLabel.ForeColor = Color.FromArgb(100, 112, 128);
            }
            else if (isActingSuperAdmin)
            {
                section3AccessLabel.Text = isSelfTarget
                    ? "Locked (Self-Escalation Blocked)"
                    : "Editable (SuperAdmin)";
                section3AccessLabel.ForeColor = isSelfTarget ? Color.Firebrick : Color.ForestGreen;

                section4AccessLabel.Text = "Editable (SuperAdmin)";
                section4AccessLabel.ForeColor = Color.ForestGreen;
            }
            else
            {
                section3AccessLabel.Text = "Locked (SuperAdmin Only)";
                section3AccessLabel.ForeColor = Color.Firebrick;

                section4AccessLabel.Text = "Editable (Standard Admin)";
                section4AccessLabel.ForeColor = Color.ForestGreen;
            }

            Updatebutton.Enabled = canEditSection3 || canEditSection4;
            Deletebutton.Enabled = hasSelection && isActingSuperAdmin && !isSelfTarget;

            headerSubtitleLabel.Text = isActingSuperAdmin
                ? "SuperAdmin Mode: Sections 3 & 4 are editable (Role boundaries & 2FA protection enforced)"
                : "Standard Admin Mode: Only Section 4 (HR & Operational Profile) is editable (2FA contact protection enforced)";
        }

        private static void SetContainerControlsEditable(Control container, bool editable, Control? exemptHeader)
        {
            foreach (Control child in container.Controls)
            {
                if (ReferenceEquals(child, exemptHeader))
                    continue;

                if (child is Label)
                    continue;

                child.Enabled = editable;
            }
        }

        private void cashiersDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData)
                return;

            if (cashiersDataGridView.SelectedRows.Count > 0 &&
                cashiersDataGridView.SelectedRows[0].DataBoundItem is CashierGridRow row)
            {
                PopulateCashierEditor(row.Source);
            }
            else
            {
                ClearInputsOnly();
            }
        }

        private void PopulateCashierEditor(Models.Cashier cashier)
        {
            _selectedCashier = cashier;
            _isBindingLookups = true;
            try
            {
                // Section 1: Immutable Identity & Telemetry
                CashierIDtextBox.Text = cashier.CashierID;
                UserIDtextBox.Text = cashier.UserID;
                UsernametextBox.Text = cashier.Username;
                TwoFactorStatuslabel.Text = cashier.TwoFactorEnabled
                    ? $"Enabled ({cashier.TwoFactorMethod})"
                    : "Disabled";

                string createdBy = string.IsNullOrWhiteSpace(cashier.CreatedBy) ? "System" : cashier.CreatedBy;
                string updatedBy = string.IsNullOrWhiteSpace(cashier.UpdatedBy) ? "System" : cashier.UpdatedBy;
                string lastLogin = cashier.LastLogin.HasValue ? cashier.LastLogin.Value.ToString("g") : "Never";
                string lastIp = string.IsNullOrWhiteSpace(cashier.LastLoginIP) ? "N/A" : cashier.LastLoginIP;
                auditInfoLabel.Text =
                    $"Created: {createdBy} ({cashier.CreatedAt:g}) | Updated: {updatedBy} ({cashier.UpdatedAt:g}) | " +
                    $"Last Login: {lastLogin} ({lastIp}) | Failed Logins: {cashier.FailedLoginAttempts}";

                // Section 3: POS Privilege & Policy Controls
                SelectComboByValue(RolecomboBox, cashier.RoleID);
                LoadSubRolesForRole(cashier.RoleID);
                SelectComboByValue(SubRolecomboBox, cashier.SubRoleID);
                SelectComboByValue(BranchcomboBox, cashier.BranchID);
                SelectReportsToManager(cashier.ReportsToManagerID);
                AssignedTerminalCodetextBox.Text = cashier.AssignedTerminalCode;

                OpeningFloatAmountnumericUpDown.Value = Math.Clamp(cashier.OpeningFloatAmount, OpeningFloatAmountnumericUpDown.Minimum, OpeningFloatAmountnumericUpDown.Maximum);
                MaxDiscountPercentnumericUpDown.Value = Math.Clamp(cashier.MaxDiscountPercent, MaxDiscountPercentnumericUpDown.Minimum, MaxDiscountPercentnumericUpDown.Maximum);
                MaxRefundAmountnumericUpDown.Value = Math.Clamp(cashier.MaxRefundAmount, MaxRefundAmountnumericUpDown.Minimum, MaxRefundAmountnumericUpDown.Maximum);
                MaxCashTransactionAmountnumericUpDown.Value = Math.Clamp(cashier.MaxCashTransactionAmount, MaxCashTransactionAmountnumericUpDown.Minimum, MaxCashTransactionAmountnumericUpDown.Maximum);

                CanProcessSalescheckBox.Checked = cashier.CanProcessSales;
                CanProcessReturnscheckBox.Checked = cashier.CanProcessReturns;
                CanApplyDiscountscheckBox.Checked = cashier.CanApplyDiscounts;
                CanVoidTransactionscheckBox.Checked = cashier.CanVoidTransactions;
                CanOpenCashDrawercheckBox.Checked = cashier.CanOpenCashDrawer;
                CanCloseRegistercheckBox.Checked = cashier.CanCloseRegister;
                CanManageStockcheckBox.Checked = cashier.CanManageStock;
                CanManageCustomerscheckBox.Checked = cashier.CanManageCustomers;

                IsActivecheckBox.Checked = cashier.IsActive;
                IsLockedOutcheckBox.Checked = cashier.IsLockedOut;
                MustChangePasswordcheckBox.Checked = cashier.MustChangePassword;
                SetNullableDatePicker(LockoutEndAtdateTimePicker, cashier.LockoutEndAt, DateTime.Today.AddDays(1));
                SetNullableDatePicker(PasswordExpiresAtdateTimePicker, cashier.PasswordExpiresAt, DateTime.Today.AddMonths(3));
                SetNullableTimePicker(ShiftStartTimedateTimePicker, cashier.ShiftStartTime, new TimeSpan(9, 0, 0));
                SetNullableTimePicker(ShiftEndTimedateTimePicker, cashier.ShiftEndTime, new TimeSpan(18, 0, 0));

                // Section 4: HR & Operational Profile
                FullNametextBox.Text = cashier.FullName;
                DateOfBirthdateTimePicker.Value = cashier.DateOfBirth == default
                    ? DateTime.Today.AddYears(-22)
                    : MathDateClamp(cashier.DateOfBirth, DateOfBirthdateTimePicker.MinDate, DateOfBirthdateTimePicker.MaxDate);
                GendercomboBox.SelectedItem = string.IsNullOrWhiteSpace(cashier.Gender) ? null : cashier.Gender;
                SetPhotoFromBytes(cashier.Photo);

                PhoneNumbertextBox.Text = cashier.PhoneNumber;
                EmailtextBox.Text = cashier.Email;
                AddressrichTextBox.Text = cashier.Address;

                SelectDesignation(cashier.Designation);
                DepartmentcomboBox.SelectedItem = string.IsNullOrWhiteSpace(cashier.Department) ? null : cashier.Department;
                NationalIDtextBox.Text = cashier.NationalID;
                EmploymentTypecomboBox.SelectedItem = string.IsNullOrWhiteSpace(cashier.EmploymentType) ? "Full-Time" : cashier.EmploymentType;
                MonthlySalarynumericUpDown.Value = Math.Clamp(cashier.MonthlySalary, MonthlySalarynumericUpDown.Minimum, MonthlySalarynumericUpDown.Maximum);
                HourlyRatenumericUpDown.Value = Math.Clamp(cashier.HourlyRate, HourlyRatenumericUpDown.Minimum, HourlyRatenumericUpDown.Maximum);
                EmergencyContactNametextBox.Text = cashier.EmergencyContactName;
                EmergencyContactPhonetextBox.Text = cashier.EmergencyContactPhone;
                SetNullableDatePicker(JoiningDatedateTimePicker, cashier.JoiningDate, DateTime.Today);
                SetNullableDatePicker(TerminationDatedateTimePicker, cashier.TerminationDate, DateTime.Today);
                NotesrichTextBox.Text = cashier.Notes;

                ClearErrorLabels();
            }
            finally
            {
                _isBindingLookups = false;
            }

            ApplyEditorAccessRules();
        }

        private static DateTime MathDateClamp(DateTime value, DateTime min, DateTime max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static void SelectComboByValue(ComboBox combo, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                return;
            }

            combo.SelectedValue = value;
            if (combo.SelectedIndex == -1)
            {
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    if (combo.Items[i] is RoleComboItem r && string.Equals(r.RoleID, value, StringComparison.OrdinalIgnoreCase) ||
                        combo.Items[i] is SubRoleComboItem sr && string.Equals(sr.SubRoleID, value, StringComparison.OrdinalIgnoreCase) ||
                        combo.Items[i] is BranchComboItem b && string.Equals(b.BranchID, value, StringComparison.OrdinalIgnoreCase))
                    {
                        combo.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void SelectReportsToManager(string managerID)
        {
            if (ReportsToManagercomboBox.Items.Count == 0)
                return;

            if (string.IsNullOrWhiteSpace(managerID))
            {
                ReportsToManagercomboBox.SelectedIndex = 0;
                return;
            }

            for (int i = 0; i < ReportsToManagercomboBox.Items.Count; i++)
            {
                if (ReportsToManagercomboBox.Items[i] is ManagerComboItem item &&
                    string.Equals(item.ManagerID, managerID, StringComparison.OrdinalIgnoreCase))
                {
                    ReportsToManagercomboBox.SelectedIndex = i;
                    return;
                }
            }

            ReportsToManagercomboBox.SelectedIndex = 0;
        }

        private void SelectDesignation(string designation)
        {
            if (string.IsNullOrWhiteSpace(designation))
            {
                DesignationcomboBox.SelectedIndex = -1;
                return;
            }

            SubRoleComboItem? match = DesignationcomboBox.Items
                .OfType<SubRoleComboItem>()
                .FirstOrDefault(i => string.Equals(i.SubRoleName, designation.Trim(), StringComparison.OrdinalIgnoreCase));

            DesignationcomboBox.SelectedItem = match;
        }

        private void SetPhotoFromBytes(byte[]? photoBytes)
        {
            Image? previous = PhotopictureBox.Image;
            PhotopictureBox.Image = null;
            previous?.Dispose();

            if (photoBytes == null || photoBytes.Length == 0)
                return;

            try
            {
                using var ms = new MemoryStream(photoBytes);
                using var loaded = Image.FromStream(ms);
                PhotopictureBox.Image = new Bitmap(loaded);
            }
            catch
            {
                PhotopictureBox.Image = null;
            }
        }

        private void Updatebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedCashier == null)
            {
                MessageBox.Show("Please select a cashier from the directory to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isActingSuperAdmin = _actingAdmin?.IsSuperAdmin ?? false;
            bool isSelfTarget = _actingAdmin != null &&
                                !string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                                string.Equals(_actingAdmin.UserID, _selectedCashier.UserID, StringComparison.OrdinalIgnoreCase);

            bool applySection3 = isActingSuperAdmin && !isSelfTarget;
            bool applySection4 = true;

            ClearErrorLabels();
            byte[] photoBytes = GetPhotoBytes();

            bool section3Valid = !applySection3 || ValidateSection3Inputs(clearErrorsFirst: false);
            bool section4Valid = ValidateSection4Inputs(photoBytes, isActingSuperAdmin, clearErrorsFirst: false);
            if (!section3Valid || !section4Valid)
                return;

            if (isActingSuperAdmin && !isSelfTarget && _selectedCashier.TwoFactorEnabled)
            {
                bool smsPhoneChanged = string.Equals(_selectedCashier.TwoFactorMethod, "SMS", StringComparison.OrdinalIgnoreCase) &&
                                       !string.Equals(PhoneNumbertextBox.Text.Trim(), _selectedCashier.PhoneNumber.Trim(), StringComparison.OrdinalIgnoreCase);
                bool emailChanged = string.Equals(_selectedCashier.TwoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                                    !string.Equals(EmailtextBox.Text.Trim(), _selectedCashier.Email.Trim(), StringComparison.OrdinalIgnoreCase);

                if (smsPhoneChanged || emailChanged)
                {
                    DialogResult confirm = MessageBox.Show(
                        $"This cashier uses {_selectedCashier.TwoFactorMethod} for 2FA. Changing their {(_selectedCashier.TwoFactorMethod == "SMS" ? "Phone Number" : "Email")} will redirect 2FA codes. Continue?",
                        "Confirm 2FA Contact Change",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes)
                        return;
                }
            }

            Models.Cashier updated = BuildUpdatedCashier(_selectedCashier, applySection3, applySection4, photoBytes);
            SaveUpdatedCashier(updated);
        }

        private Models.Cashier BuildUpdatedCashier(Models.Cashier existing, bool applySection3, bool applySection4, byte[] photoBytes)
        {
            string roleID = existing.RoleID;
            string roleName = existing.RoleName;
            string subRoleID = existing.SubRoleID;
            string branchID = existing.BranchID;
            string reportsToManagerID = existing.ReportsToManagerID;
            string assignedTerminalCode = existing.AssignedTerminalCode;
            decimal openingFloat = existing.OpeningFloatAmount;
            decimal maxDiscount = existing.MaxDiscountPercent;
            decimal maxRefund = existing.MaxRefundAmount;
            decimal maxCashTxn = existing.MaxCashTransactionAmount;
            bool canProcessSales = existing.CanProcessSales;
            bool canProcessReturns = existing.CanProcessReturns;
            bool canApplyDiscounts = existing.CanApplyDiscounts;
            bool canVoidTransactions = existing.CanVoidTransactions;
            bool canOpenCashDrawer = existing.CanOpenCashDrawer;
            bool canCloseRegister = existing.CanCloseRegister;
            bool canManageStock = existing.CanManageStock;
            bool canManageCustomers = existing.CanManageCustomers;
            bool isActive = existing.IsActive;
            bool isLockedOut = existing.IsLockedOut;
            DateTime? lockoutEndAt = existing.LockoutEndAt;
            int failedAttempts = existing.FailedLoginAttempts;
            bool mustChangePassword = existing.MustChangePassword;
            DateTime? passwordExpiresAt = existing.PasswordExpiresAt;
            TimeSpan? shiftStartTime = existing.ShiftStartTime;
            TimeSpan? shiftEndTime = existing.ShiftEndTime;

            if (applySection3)
            {
                var selectedRole = (RoleComboItem)RolecomboBox.SelectedItem!;
                var selectedSubRole = (SubRoleComboItem)SubRolecomboBox.SelectedItem!;
                var selectedBranch = (BranchComboItem)BranchcomboBox.SelectedItem!;

                roleID = selectedRole.RoleID;
                roleName = selectedRole.RoleName;
                subRoleID = selectedSubRole.SubRoleID;
                branchID = selectedBranch.BranchID;
                reportsToManagerID = (ReportsToManagercomboBox.SelectedItem as ManagerComboItem)?.ManagerID ?? string.Empty;
                assignedTerminalCode = AssignedTerminalCodetextBox.Text.Trim().ToUpperInvariant();

                openingFloat = OpeningFloatAmountnumericUpDown.Value;
                maxDiscount = MaxDiscountPercentnumericUpDown.Value;
                maxRefund = MaxRefundAmountnumericUpDown.Value;
                maxCashTxn = MaxCashTransactionAmountnumericUpDown.Value;

                canProcessSales = CanProcessSalescheckBox.Checked;
                canProcessReturns = CanProcessReturnscheckBox.Checked;
                canApplyDiscounts = CanApplyDiscountscheckBox.Checked;
                canVoidTransactions = CanVoidTransactionscheckBox.Checked;
                canOpenCashDrawer = CanOpenCashDrawercheckBox.Checked;
                canCloseRegister = CanCloseRegistercheckBox.Checked;
                canManageStock = CanManageStockcheckBox.Checked;
                canManageCustomers = CanManageCustomerscheckBox.Checked;

                isActive = IsActivecheckBox.Checked;
                isLockedOut = IsLockedOutcheckBox.Checked;
                lockoutEndAt = isLockedOut && LockoutEndAtdateTimePicker.Checked
                    ? LockoutEndAtdateTimePicker.Value.Date
                    : null;
                failedAttempts = isLockedOut ? existing.FailedLoginAttempts : 0;
                mustChangePassword = MustChangePasswordcheckBox.Checked;
                passwordExpiresAt = PasswordExpiresAtdateTimePicker.Checked ? PasswordExpiresAtdateTimePicker.Value.Date : null;
                shiftStartTime = ShiftStartTimedateTimePicker.Checked ? ShiftStartTimedateTimePicker.Value.TimeOfDay : null;
                shiftEndTime = ShiftEndTimedateTimePicker.Checked ? ShiftEndTimedateTimePicker.Value.TimeOfDay : null;
            }

            string fullName = applySection4 ? FullNametextBox.Text.Trim() : existing.FullName;
            DateTime dateOfBirth = applySection4 ? DateOfBirthdateTimePicker.Value.Date : existing.DateOfBirth;
            string gender = applySection4 ? (GendercomboBox.SelectedItem?.ToString() ?? string.Empty) : existing.Gender;
            byte[] photo = applySection4 ? photoBytes : existing.Photo;
            string phoneNumber = applySection4 ? PhoneNumbertextBox.Text.Trim() : existing.PhoneNumber;
            string email = applySection4 ? EmailtextBox.Text.Trim() : existing.Email;
            string address = applySection4 ? AddressrichTextBox.Text.Trim() : existing.Address;
            string designation = applySection4
                ? ((DesignationcomboBox.SelectedItem as SubRoleComboItem)?.SubRoleName ?? existing.Designation)
                : existing.Designation;
            string department = applySection4
                ? (DepartmentcomboBox.SelectedItem?.ToString() ?? existing.Department)
                : existing.Department;
            string nationalID = applySection4 ? NationalIDtextBox.Text.Trim() : existing.NationalID;
            string employmentType = applySection4
                ? (EmploymentTypecomboBox.SelectedItem?.ToString() ?? existing.EmploymentType)
                : existing.EmploymentType;
            decimal monthlySalary = applySection4 ? MonthlySalarynumericUpDown.Value : existing.MonthlySalary;
            decimal hourlyRate = applySection4 ? HourlyRatenumericUpDown.Value : existing.HourlyRate;
            string emergencyName = applySection4 ? EmergencyContactNametextBox.Text.Trim() : existing.EmergencyContactName;
            string emergencyPhone = applySection4 ? EmergencyContactPhonetextBox.Text.Trim() : existing.EmergencyContactPhone;
            DateTime? joiningDate = applySection4
                ? (JoiningDatedateTimePicker.Checked ? JoiningDatedateTimePicker.Value.Date : null)
                : existing.JoiningDate;
            DateTime? terminationDate = applySection4
                ? (TerminationDatedateTimePicker.Checked ? TerminationDatedateTimePicker.Value.Date : null)
                : existing.TerminationDate;
            string notes = applySection4 ? NotesrichTextBox.Text.Trim() : existing.Notes;

            return new Models.Cashier(
                cashierID: existing.CashierID,
                userID: existing.UserID,
                fullName: fullName,
                dateOfBirth: dateOfBirth,
                gender: gender,
                photo: photo,
                phoneNumber: phoneNumber,
                email: email,
                address: address,
                username: existing.Username,
                passwordHash: existing.PasswordHash,
                roleID: roleID,
                isActive: isActive,
                branchID: branchID,
                securityQuestion1: existing.SecurityQuestion1,
                securityAnswer1: existing.SecurityAnswer1,
                securityQuestion2: existing.SecurityQuestion2,
                securityAnswer2: existing.SecurityAnswer2,
                subRoleID: subRoleID,
                roleName: roleName,
                lastLogin: existing.LastLogin,
                lastLogout: existing.LastLogout,
                createdBy: existing.CreatedBy,
                createdAt: existing.CreatedAt,
                updatedBy: string.IsNullOrWhiteSpace(_actingAdmin?.AdminID) ? "System" : _actingAdmin.AdminID,
                updatedAt: DateTime.Now,
                designation: designation,
                department: department,
                nationalID: nationalID,
                employmentType: employmentType,
                monthlySalary: monthlySalary,
                hourlyRate: hourlyRate,
                emergencyContactName: emergencyName,
                emergencyContactPhone: emergencyPhone,
                joiningDate: joiningDate,
                terminationDate: terminationDate,
                reportsToManagerID: reportsToManagerID,
                assignedTerminalCode: assignedTerminalCode,
                openingFloatAmount: openingFloat,
                maxDiscountPercent: maxDiscount,
                maxRefundAmount: maxRefund,
                maxCashTransactionAmount: maxCashTxn,
                twoFactorEnabled: existing.TwoFactorEnabled,
                twoFactorMethod: existing.TwoFactorMethod,
                pinHash: existing.PinHash,
                mustChangePassword: mustChangePassword,
                passwordChangedAt: existing.PasswordChangedAt,
                passwordExpiresAt: passwordExpiresAt,
                failedLoginAttempts: failedAttempts,
                isLockedOut: isLockedOut,
                lockoutEndAt: lockoutEndAt,
                lastLoginIP: existing.LastLoginIP,
                shiftStartTime: shiftStartTime,
                shiftEndTime: shiftEndTime,
                canProcessSales: canProcessSales,
                canProcessReturns: canProcessReturns,
                canApplyDiscounts: canApplyDiscounts,
                canVoidTransactions: canVoidTransactions,
                canOpenCashDrawer: canOpenCashDrawer,
                canCloseRegister: canCloseRegister,
                canManageStock: canManageStock,
                canManageCustomers: canManageCustomers,
                notes: notes
            );
        }

        private void SaveUpdatedCashier(Models.Cashier updated)
        {
            if (CashierController.UpdateCashier(updated, out string errorMessage, updatePassword: false))
            {
                MessageBox.Show($"Cashier \"{updated.FullName}\" ({updated.CashierID}) updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCashierDirectory(searchTextBox.Text.Trim(), selectCashierID: updated.CashierID);
            }
            else
            {
                MessageBox.Show($"Failed to update cashier: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateSection3Inputs(bool clearErrorsFirst = true)
        {
            if (clearErrorsFirst)
                ClearErrorLabels();

            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            if (RolecomboBox.SelectedItem is not RoleComboItem selectedRole)
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Please select a valid Role.");
            else if (IsRestrictedHigherRoleName(selectedRole.RoleName))
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Cashiers cannot be assigned Admin or Manager roles.");

            if (SubRolecomboBox.SelectedItem is not SubRoleComboItem)
                FlagInvalid(SubRolecomboBox, SubRoleErrorlabel, "* Please select a valid Sub-Role.");

            if (BranchcomboBox.SelectedItem is not BranchComboItem)
                FlagInvalid(BranchcomboBox, BranchErrorlabel, "* Please select a Primary Branch.");

            string terminalCode = AssignedTerminalCodetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(terminalCode) && !CashierController.IsValidTerminalCode(terminalCode))
                FlagInvalid(AssignedTerminalCodetextBox, AssignedTerminalCodeErrorlabel, "* Terminal Code must be 2-50 alphanumeric, '-', or '_' characters.");

            if (ShiftStartTimedateTimePicker.Checked != ShiftEndTimedateTimePicker.Checked)
            {
                FlagInvalid(ShiftStartTimedateTimePicker, ShiftHoursErrorlabel, "* Provide both Shift Start and Shift End times, or uncheck both.");
            }
            else if (ShiftStartTimedateTimePicker.Checked &&
                     ShiftStartTimedateTimePicker.Value.TimeOfDay == ShiftEndTimedateTimePicker.Value.TimeOfDay)
            {
                FlagInvalid(ShiftEndTimedateTimePicker, ShiftHoursErrorlabel, "* Shift Start and Shift End times cannot be identical.");
            }

            if (!isValid && firstInvalidControl != null)
            {
                leftScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private bool ValidateSection4Inputs(byte[] photoBytes, bool isActingSuperAdmin, bool clearErrorsFirst = true)
        {
            if (clearErrorsFirst)
                ClearErrorLabels();

            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            string fullName = FullNametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
                FlagInvalid(FullNametextBox, FullNameErrorlabel, "* Full Name is required.");
            else if (!UserController.IsValidFullName(fullName))
                FlagInvalid(FullNametextBox, FullNameErrorlabel, "* Full Name must be 2-150 valid name characters.");

            DateTime dob = DateOfBirthdateTimePicker.Value.Date;
            int age = UserController.CalculateAge(dob);
            if (dob > DateTime.Today || age < 18 || age > 100)
                FlagInvalid(DateOfBirthdateTimePicker, DateOfBirthErrorlabel, "* Cashier must be between 18 and 100 years old.");

            if (GendercomboBox.SelectedIndex == -1)
                FlagInvalid(GendercomboBox, GenderErrorlabel, "* Gender is required.");

            if (photoBytes.Length > UserController.MaxPhotoBytes)
                FlagInvalid(BrowsePhotobutton, PhotoErrorlabel, "* Photo size cannot exceed 5 MB.");

            string phone = PhoneNumbertextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number is required.");
            else if (!UserController.IsValidPhoneNumber(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Invalid Phone Number (7-15 digits).");
            else if (UserController.IsPhoneNumberExists(phone, excludeUserID: _selectedCashier!.UserID))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number already exists.");
            else if (!isActingSuperAdmin &&
                     _selectedCashier.TwoFactorEnabled &&
                     string.Equals(_selectedCashier.TwoFactorMethod, "SMS", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(phone, _selectedCashier.PhoneNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Cannot change SMS 2FA phone number without SuperAdmin review.");
            }

            string email = EmailtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email is required.");
            else if (!UserController.IsValidEmail(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Invalid Email address.");
            else if (UserController.IsEmailExists(email, excludeUserID: _selectedCashier!.UserID))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email already exists.");
            else if (!isActingSuperAdmin &&
                     _selectedCashier.TwoFactorEnabled &&
                     string.Equals(_selectedCashier.TwoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(email, _selectedCashier.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Cannot change Email 2FA address without SuperAdmin review.");
            }

            string address = AddressrichTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
                FlagInvalid(AddressrichTextBox, AddressErrorlabel, "* Address is required.");
            else if (address.Length is < 5 or > 255)
                FlagInvalid(AddressrichTextBox, AddressErrorlabel, "* Address must be between 5 and 255 characters.");

            string nationalID = NationalIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nationalID))
            {
                if (!CashierController.IsValidNationalID(nationalID))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID must be 5-50 alphanumeric, '-', or '_' characters.");
                else if (CashierController.IsNationalIDExists(nationalID, excludeCashierID: _selectedCashier!.CashierID))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID already exists.");
            }

            string emergencyName = EmergencyContactNametextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(emergencyName) && !UserController.IsValidFullName(emergencyName))
                FlagInvalid(EmergencyContactNametextBox, EmergencyContactNameErrorlabel, "* Emergency Contact Name must be 2-150 valid name characters.");

            string emergencyPhone = EmergencyContactPhonetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(emergencyPhone) && !UserController.IsValidPhoneNumber(emergencyPhone))
                FlagInvalid(EmergencyContactPhonetextBox, EmergencyContactPhoneErrorlabel, "* Invalid Emergency Phone (7-15 digits).");

            if (JoiningDatedateTimePicker.Checked &&
                TerminationDatedateTimePicker.Checked &&
                TerminationDatedateTimePicker.Value.Date < JoiningDatedateTimePicker.Value.Date)
            {
                FlagInvalid(TerminationDatedateTimePicker, TerminationDateErrorlabel, "* Termination Date cannot be before Joining Date.");
            }

            if (!isValid && firstInvalidControl != null)
            {
                leftScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private void Deletebutton_Click(object? sender, EventArgs e)
        {
            if (_selectedCashier == null)
            {
                MessageBox.Show("Please select a cashier from the directory to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(_actingAdmin?.IsSuperAdmin ?? false))
            {
                MessageBox.Show("Only a SuperAdmin can delete a cashier account.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                string.Equals(_actingAdmin.UserID, _selectedCashier.UserID, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You cannot delete your own active account.", "Self-Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Cashier \"{_selectedCashier.FullName}\" ({_selectedCashier.CashierID})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (CashierController.DeleteCashier(_selectedCashier.CashierID, out string errorMessage))
            {
                MessageBox.Show("Cashier deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCashierDirectory(searchTextBox.Text.Trim());
                ClearFields();
            }
            else
            {
                MessageBox.Show($"Failed to delete cashier: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Clearbutton_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void AddNewbutton_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddCashierGUI();
            addForm.ShowDialog(this);
            LoadLookupData();
            LoadCashierDirectory(searchTextBox.Text.Trim());
        }

        private void searchButton_Click(object? sender, EventArgs e)
        {
            LoadCashierDirectory(searchTextBox.Text.Trim());
        }

        private void searchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadCashierDirectory(searchTextBox.Text.Trim());
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadLookupData();
            LoadCashierDirectory();
            ClearFields();
        }

        private void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                searchButton_Click(sender, e);
            }
        }

        private void BrowsePhotobutton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Cashier Photo",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var info = new FileInfo(dialog.FileName);
                if (info.Length > UserController.MaxPhotoBytes)
                {
                    SetFieldError(PhotoErrorlabel, "* Selected image exceeds the 5 MB size limit.");
                    return;
                }

                SetFieldError(PhotoErrorlabel, string.Empty);
                using var stream = File.OpenRead(dialog.FileName);
                using var loadedImage = Image.FromStream(stream);
                Image? previous = PhotopictureBox.Image;
                PhotopictureBox.Image = new Bitmap(loadedImage);
                previous?.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load selected image: {ex.Message}", "Invalid Image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearPhotobutton_Click(object? sender, EventArgs e)
        {
            SetFieldError(PhotoErrorlabel, string.Empty);
            Image? previous = PhotopictureBox.Image;
            PhotopictureBox.Image = null;
            previous?.Dispose();
        }

        private byte[] GetPhotoBytes()
        {
            if (PhotopictureBox.Image == null)
                return Array.Empty<byte>();

            using var ms = new MemoryStream();
            PhotopictureBox.Image.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }

        private void ClearFields()
        {
            cashiersDataGridView.ClearSelection();
            ClearInputsOnly();
        }

        private void ClearInputsOnly()
        {
            _selectedCashier = null;
            _isBindingLookups = true;
            try
            {
                CashierIDtextBox.Clear();
                UserIDtextBox.Clear();
                UsernametextBox.Clear();
                TwoFactorStatuslabel.Text = "-";
                auditInfoLabel.Text = "Audit & Session Telemetry: -";

                RolecomboBox.SelectedIndex = -1;
                LoadSubRolesForRole(null);
                BranchcomboBox.SelectedIndex = -1;
                if (ReportsToManagercomboBox.Items.Count > 0)
                    ReportsToManagercomboBox.SelectedIndex = 0;
                AssignedTerminalCodetextBox.Clear();

                OpeningFloatAmountnumericUpDown.Value = 0m;
                MaxDiscountPercentnumericUpDown.Value = 0m;
                MaxRefundAmountnumericUpDown.Value = 0m;
                MaxCashTransactionAmountnumericUpDown.Value = 0m;

                CanProcessSalescheckBox.Checked = true;
                CanProcessReturnscheckBox.Checked = false;
                CanApplyDiscountscheckBox.Checked = false;
                CanVoidTransactionscheckBox.Checked = false;
                CanOpenCashDrawercheckBox.Checked = true;
                CanCloseRegistercheckBox.Checked = false;
                CanManageStockcheckBox.Checked = false;
                CanManageCustomerscheckBox.Checked = false;

                IsActivecheckBox.Checked = true;
                IsLockedOutcheckBox.Checked = false;
                MustChangePasswordcheckBox.Checked = false;
                SetNullableDatePicker(LockoutEndAtdateTimePicker, null, DateTime.Today.AddDays(1));
                SetNullableDatePicker(PasswordExpiresAtdateTimePicker, null, DateTime.Today.AddMonths(3));
                SetNullableTimePicker(ShiftStartTimedateTimePicker, null, new TimeSpan(9, 0, 0));
                SetNullableTimePicker(ShiftEndTimedateTimePicker, null, new TimeSpan(18, 0, 0));

                FullNametextBox.Clear();
                DateOfBirthdateTimePicker.Value = DateTime.Today.AddYears(-22);
                GendercomboBox.SelectedIndex = -1;
                ClearPhotobutton_Click(this, EventArgs.Empty);
                PhoneNumbertextBox.Clear();
                EmailtextBox.Clear();
                AddressrichTextBox.Clear();
                DesignationcomboBox.SelectedIndex = -1;
                DepartmentcomboBox.SelectedIndex = -1;
                NationalIDtextBox.Clear();
                EmploymentTypecomboBox.SelectedItem = "Full-Time";
                MonthlySalarynumericUpDown.Value = 0m;
                HourlyRatenumericUpDown.Value = 0m;
                EmergencyContactNametextBox.Clear();
                EmergencyContactPhonetextBox.Clear();
                SetNullableDatePicker(JoiningDatedateTimePicker, null, DateTime.Today);
                SetNullableDatePicker(TerminationDatedateTimePicker, null, DateTime.Today);
                NotesrichTextBox.Clear();

                ClearErrorLabels();
            }
            finally
            {
                _isBindingLookups = false;
            }

            ApplyEditorAccessRules();
        }

        private static void SetNullableDatePicker(DateTimePicker picker, DateTime? value, DateTime fallback)
        {
            picker.Checked = true;
            picker.Value = value ?? fallback;
            picker.Checked = value.HasValue;
        }

        private static void SetNullableTimePicker(DateTimePicker picker, TimeSpan? value, TimeSpan fallback)
        {
            picker.Checked = true;
            picker.Value = DateTime.Today.Add(value ?? fallback);
            picker.Checked = value.HasValue;
        }

        private void SetColumnHeader(string colName, string headerText)
        {
            if (cashiersDataGridView.Columns[colName] != null)
                cashiersDataGridView.Columns[colName]!.HeaderText = headerText;
        }

        private void SetColumnVisible(string colName, bool visible)
        {
            if (cashiersDataGridView.Columns[colName] != null)
                cashiersDataGridView.Columns[colName]!.Visible = visible;
        }

        private static void SetFieldError(Label errorLabel, string message)
        {
            errorLabel.Text = message;
            errorLabel.Visible = !string.IsNullOrEmpty(message);
        }

        private void ClearErrorLabels()
        {
            SetFieldError(RoleErrorlabel, string.Empty);
            SetFieldError(SubRoleErrorlabel, string.Empty);
            SetFieldError(BranchErrorlabel, string.Empty);
            SetFieldError(AssignedTerminalCodeErrorlabel, string.Empty);
            SetFieldError(ShiftHoursErrorlabel, string.Empty);
            SetFieldError(FullNameErrorlabel, string.Empty);
            SetFieldError(DateOfBirthErrorlabel, string.Empty);
            SetFieldError(GenderErrorlabel, string.Empty);
            SetFieldError(PhotoErrorlabel, string.Empty);
            SetFieldError(PhoneNumberErrorlabel, string.Empty);
            SetFieldError(EmailErrorlabel, string.Empty);
            SetFieldError(AddressErrorlabel, string.Empty);
            SetFieldError(NationalIDErrorlabel, string.Empty);
            SetFieldError(EmergencyContactNameErrorlabel, string.Empty);
            SetFieldError(EmergencyContactPhoneErrorlabel, string.Empty);
            SetFieldError(TerminationDateErrorlabel, string.Empty);
        }
    }
}
