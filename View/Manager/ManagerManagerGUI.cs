using SuperMart_Pro.Controllers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Manager
{
    public partial class ManagerManagerGUI : Form
    {
        private readonly Models.Admin? _lockedSessionAdmin;
        private Models.Admin? _actingAdmin;
        private Models.Manager? _selectedManager;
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

        private sealed class AdminComboItem
        {
            public string AdminID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private sealed class ManagerGridRow
        {
            public string ManagerID { get; init; } = string.Empty;
            public string UserID { get; init; } = string.Empty;
            public string FullName { get; init; } = string.Empty;
            public string Username { get; init; } = string.Empty;
            public string RoleName { get; init; } = string.Empty;
            public string Designation { get; init; } = string.Empty;
            public string Department { get; init; } = string.Empty;
            public string BranchID { get; init; } = string.Empty;
            public string EmploymentType { get; init; } = string.Empty;
            public string ReportsToAdminID { get; init; } = string.Empty;
            public bool IsActive { get; init; }
            public bool IsLockedOut { get; init; }
            public Models.Manager Source { get; init; } = new();
        }

        public ManagerManagerGUI() : this(null)
        {
        }

        public ManagerManagerGUI(Models.Admin? actingAdmin)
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
            PreventMouseWheelValueChange(ReportsToAdmincomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(GendercomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(DesignationcomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(DepartmentcomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(EmploymentTypecomboBox, leftScrollPanel);
            PreventMouseWheelValueChange(MaxDiscountPercentnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxRefundApprovalAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxPurchaseApprovalAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxExpenseApprovalAmountnumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MaxCashDrawerVariancenumericUpDown, leftScrollPanel);
            PreventMouseWheelValueChange(MonthlySalarynumericUpDown, leftScrollPanel);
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

        private void ManagerManagerGUI_Load(object? sender, EventArgs e)
        {
            ManagerController.EnsureTablesCreated();
            LoadLookupData();
            LoadManagerDirectory();
            ClearFields();
        }

        private static bool IsRestrictedAdminRoleName(string? roleName) =>
            string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, "Super Admin", StringComparison.OrdinalIgnoreCase);

        private void LoadLookupData()
        {
            _isBindingLookups = true;
            try
            {
                List<Models.Role> roles = RoleController.GetAllRoles();
                Models.Role? managerRole = roles.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));

                List<RoleComboItem> roleItems = roles
                    .Where(r => !IsRestrictedAdminRoleName(r.RoleName) &&
                                (managerRole == null || r.HierarchyLevel >= managerRole.HierarchyLevel))
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                RolecomboBox.DataSource = null;
                RolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                RolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                RolecomboBox.DataSource = roleItems;
                RolecomboBox.SelectedIndex = -1;

                LoadManagerDesignations(roles);

                List<BranchComboItem> branchItems = BranchController.GetAllBranches()
                    .Select(b => new BranchComboItem { BranchID = b.BranchID, BranchName = b.BranchName })
                    .ToList();

                BranchcomboBox.DataSource = null;
                BranchcomboBox.DisplayMember = nameof(BranchComboItem.DisplayText);
                BranchcomboBox.ValueMember = nameof(BranchComboItem.BranchID);
                BranchcomboBox.DataSource = branchItems;
                BranchcomboBox.SelectedIndex = -1;

                SupervisedBranchescheckedListBox.Items.Clear();
                foreach (BranchComboItem item in branchItems)
                    SupervisedBranchescheckedListBox.Items.Add(item, false);

                LoadReportingAdmins();
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private void LoadManagerDesignations(List<Models.Role>? cachedRoles = null)
        {
            List<Models.Role> roles = cachedRoles ?? RoleController.GetAllRoles();
            Models.Role? managerRole = roles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));

            List<Models.SubRole> managerSubRoles = managerRole != null
                ? RoleController.GetAllSubRoles(managerRole.RoleID)
                : RoleController.GetAllSubRoles()
                    .Where(sr => string.Equals(sr.RoleName, "Manager", StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var items = managerSubRoles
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

        private void LoadReportingAdmins(List<Models.Admin>? cachedAdmins = null)
        {
            List<Models.Admin> admins = cachedAdmins ?? AdminController.GetAllAdmins(activeOnly: true);
            var items = new List<AdminComboItem>
            {
                new AdminComboItem { AdminID = string.Empty, DisplayText = "(None)" }
            };

            foreach (Models.Admin admin in admins.Where(a => a.IsActive))
            {
                items.Add(new AdminComboItem
                {
                    AdminID = admin.AdminID,
                    DisplayText = $"{admin.FullName} ({admin.AdminID})"
                });
            }

            ReportsToAdmincomboBox.DataSource = null;
            ReportsToAdmincomboBox.DisplayMember = nameof(AdminComboItem.DisplayText);
            ReportsToAdmincomboBox.ValueMember = nameof(AdminComboItem.AdminID);
            ReportsToAdmincomboBox.DataSource = items;
            ReportsToAdmincomboBox.SelectedIndex = 0;
        }

        private void RolecomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingLookups)
                return;

            string? selectedRoleID = (RolecomboBox.SelectedItem as RoleComboItem)?.RoleID;
            LoadSubRolesForRole(selectedRoleID);
        }

        public void LoadManagerDirectory(string? keyword = null, string? selectManagerID = null)
        {
            _isLoadingData = true;
            try
            {
                List<Models.Admin> allAdmins = AdminController.GetAllAdmins();
                BindActingAdminSelector(allAdmins);

                List<Models.Manager> managers = string.IsNullOrWhiteSpace(keyword)
                    ? ManagerController.GetAllManagers()
                    : ManagerController.SearchManagers(keyword);

                var rows = managers.Select(m => new ManagerGridRow
                {
                    ManagerID = m.ManagerID,
                    UserID = m.UserID,
                    FullName = m.FullName,
                    Username = m.Username,
                    RoleName = m.RoleName,
                    Designation = m.Designation,
                    Department = m.Department,
                    BranchID = m.BranchID,
                    EmploymentType = m.EmploymentType,
                    ReportsToAdminID = m.ReportsToAdminID,
                    IsActive = m.IsActive,
                    IsLockedOut = m.IsLockedOut,
                    Source = m
                }).ToList();

                managersDataGridView.DataSource = null;
                managersDataGridView.DataSource = rows;

                SetColumnHeader("ManagerID", "Manager ID");
                SetColumnHeader("UserID", "User ID");
                SetColumnHeader("FullName", "Full Name");
                SetColumnHeader("Username", "Username");
                SetColumnHeader("RoleName", "Role");
                SetColumnHeader("Designation", "Designation");
                SetColumnHeader("Department", "Department");
                SetColumnHeader("BranchID", "Branch");
                SetColumnHeader("EmploymentType", "Employment");
                SetColumnHeader("ReportsToAdminID", "Reports To");
                SetColumnHeader("IsActive", "Active");
                SetColumnHeader("IsLockedOut", "Locked");
                SetColumnVisible("Source", false);

                if (!string.IsNullOrWhiteSpace(selectManagerID))
                {
                    DataGridViewRow? match = managersDataGridView.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.DataBoundItem is ManagerGridRow row &&
                                             string.Equals(row.ManagerID, selectManagerID, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        match.Selected = true;
                        PopulateManagerEditor(((ManagerGridRow)match.DataBoundItem!).Source);
                        return;
                    }
                }

                managersDataGridView.ClearSelection();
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
            bool hasSelection = _selectedManager != null;
            bool isActingSuperAdmin = _actingAdmin?.IsSuperAdmin ?? false;
            bool isSelfTarget = _actingAdmin != null &&
                                _selectedManager != null &&
                                !string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                                string.Equals(_actingAdmin.UserID, _selectedManager.UserID, StringComparison.OrdinalIgnoreCase);

            bool canEditSection3 = hasSelection && isActingSuperAdmin && !isSelfTarget;
            bool canEditSection4 = hasSelection;

            SetContainerControlsEditable(section3Table, canEditSection3, section3HeaderTable);
            SetContainerControlsEditable(section4Table, canEditSection4, section4HeaderTable);

            if (!hasSelection)
            {
                section3AccessLabel.Text = "Select a manager";
                section3AccessLabel.ForeColor = Color.FromArgb(100, 112, 128);
                section4AccessLabel.Text = "Select a manager";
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
                ? "SuperAdmin Mode: Sections 3 & 4 are editable (Role/Admin boundaries & 2FA protection enforced)"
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

        private void managersDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData)
                return;

            if (managersDataGridView.SelectedRows.Count > 0 &&
                managersDataGridView.SelectedRows[0].DataBoundItem is ManagerGridRow row)
            {
                PopulateManagerEditor(row.Source);
            }
            else
            {
                ClearInputsOnly();
            }
        }

        private void PopulateManagerEditor(Models.Manager manager)
        {
            _selectedManager = manager;
            _isBindingLookups = true;
            try
            {
                // Section 1: Immutable Identity & Telemetry
                ManagerIDtextBox.Text = manager.ManagerID;
                UserIDtextBox.Text = manager.UserID;
                UsernametextBox.Text = manager.Username;
                TwoFactorStatuslabel.Text = manager.TwoFactorEnabled
                    ? $"Enabled ({manager.TwoFactorMethod})"
                    : "Disabled";

                string createdBy = string.IsNullOrWhiteSpace(manager.CreatedBy) ? "System" : manager.CreatedBy;
                string updatedBy = string.IsNullOrWhiteSpace(manager.UpdatedBy) ? "System" : manager.UpdatedBy;
                string lastLogin = manager.LastLogin.HasValue ? manager.LastLogin.Value.ToString("g") : "Never";
                string lastIp = string.IsNullOrWhiteSpace(manager.LastLoginIP) ? "N/A" : manager.LastLoginIP;
                auditInfoLabel.Text =
                    $"Created: {createdBy} ({manager.CreatedAt:g}) | Updated: {updatedBy} ({manager.UpdatedAt:g}) | " +
                    $"Last Login: {lastLogin} ({lastIp}) | Failed Logins: {manager.FailedLoginAttempts}";

                // Section 3: Privilege, Supervision & Policy Controls
                SelectComboByValue(RolecomboBox, manager.RoleID);
                LoadSubRolesForRole(manager.RoleID);
                SelectComboByValue(SubRolecomboBox, manager.SubRoleID);
                SelectComboByValue(BranchcomboBox, manager.BranchID);
                SelectReportsToAdmin(manager.ReportsToAdminID);

                var supervisedSet = new HashSet<string>(manager.SupervisedBranchIDs, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < SupervisedBranchescheckedListBox.Items.Count; i++)
                {
                    if (SupervisedBranchescheckedListBox.Items[i] is BranchComboItem branchItem)
                        SupervisedBranchescheckedListBox.SetItemChecked(i, supervisedSet.Contains(branchItem.BranchID));
                }

                MaxDiscountPercentnumericUpDown.Value = Math.Clamp(manager.MaxDiscountPercent, MaxDiscountPercentnumericUpDown.Minimum, MaxDiscountPercentnumericUpDown.Maximum);
                MaxRefundApprovalAmountnumericUpDown.Value = Math.Clamp(manager.MaxRefundApprovalAmount, MaxRefundApprovalAmountnumericUpDown.Minimum, MaxRefundApprovalAmountnumericUpDown.Maximum);
                MaxPurchaseApprovalAmountnumericUpDown.Value = Math.Clamp(manager.MaxPurchaseApprovalAmount, MaxPurchaseApprovalAmountnumericUpDown.Minimum, MaxPurchaseApprovalAmountnumericUpDown.Maximum);
                MaxExpenseApprovalAmountnumericUpDown.Value = Math.Clamp(manager.MaxExpenseApprovalAmount, MaxExpenseApprovalAmountnumericUpDown.Minimum, MaxExpenseApprovalAmountnumericUpDown.Maximum);
                MaxCashDrawerVariancenumericUpDown.Value = Math.Clamp(manager.MaxCashDrawerVariance, MaxCashDrawerVariancenumericUpDown.Minimum, MaxCashDrawerVariancenumericUpDown.Maximum);

                CanManageStaffcheckBox.Checked = manager.CanManageStaff;
                CanManageInventorycheckBox.Checked = manager.CanManageInventory;
                CanApprovePurchasescheckBox.Checked = manager.CanApprovePurchases;
                CanViewBranchReportscheckBox.Checked = manager.CanViewBranchReports;
                CanOverridePricescheckBox.Checked = manager.CanOverridePrices;
                CanVoidTransactionscheckBox.Checked = manager.CanVoidTransactions;
                CanCloseRegistercheckBox.Checked = manager.CanCloseRegister;
                CanApproveExpensescheckBox.Checked = manager.CanApproveExpenses;

                IsActivecheckBox.Checked = manager.IsActive;
                IsLockedOutcheckBox.Checked = manager.IsLockedOut;
                MustChangePasswordcheckBox.Checked = manager.MustChangePassword;
                SetNullableDatePicker(LockoutEndAtdateTimePicker, manager.LockoutEndAt, DateTime.Today.AddDays(1));
                SetNullableDatePicker(PasswordExpiresAtdateTimePicker, manager.PasswordExpiresAt, DateTime.Today.AddMonths(3));
                SetNullableTimePicker(ShiftStartTimedateTimePicker, manager.ShiftStartTime, new TimeSpan(9, 0, 0));
                SetNullableTimePicker(ShiftEndTimedateTimePicker, manager.ShiftEndTime, new TimeSpan(18, 0, 0));

                // Section 4: HR, Compensation & Operational Profile
                FullNametextBox.Text = manager.FullName;
                DateOfBirthdateTimePicker.Value = manager.DateOfBirth == default
                    ? DateTime.Today.AddYears(-25)
                    : MathDateClamp(manager.DateOfBirth, DateOfBirthdateTimePicker.MinDate, DateOfBirthdateTimePicker.MaxDate);
                GendercomboBox.SelectedItem = string.IsNullOrWhiteSpace(manager.Gender) ? null : manager.Gender;
                SetPhotoFromBytes(manager.Photo);

                PhoneNumbertextBox.Text = manager.PhoneNumber;
                EmailtextBox.Text = manager.Email;
                AddressrichTextBox.Text = manager.Address;

                SelectDesignation(manager.Designation);
                DepartmentcomboBox.SelectedItem = string.IsNullOrWhiteSpace(manager.Department) ? null : manager.Department;
                NationalIDtextBox.Text = manager.NationalID;
                EmploymentTypecomboBox.SelectedItem = string.IsNullOrWhiteSpace(manager.EmploymentType) ? "Full-Time" : manager.EmploymentType;
                MonthlySalarynumericUpDown.Value = Math.Clamp(manager.MonthlySalary, MonthlySalarynumericUpDown.Minimum, MonthlySalarynumericUpDown.Maximum);
                EmergencyContactNametextBox.Text = manager.EmergencyContactName;
                EmergencyContactPhonetextBox.Text = manager.EmergencyContactPhone;
                SetNullableDatePicker(JoiningDatedateTimePicker, manager.JoiningDate, DateTime.Today);
                SetNullableDatePicker(TerminationDatedateTimePicker, manager.TerminationDate, DateTime.Today);
                NotesrichTextBox.Text = manager.Notes;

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

        private void SelectReportsToAdmin(string adminID)
        {
            if (ReportsToAdmincomboBox.Items.Count == 0)
                return;

            if (string.IsNullOrWhiteSpace(adminID))
            {
                ReportsToAdmincomboBox.SelectedIndex = 0;
                return;
            }

            for (int i = 0; i < ReportsToAdmincomboBox.Items.Count; i++)
            {
                if (ReportsToAdmincomboBox.Items[i] is AdminComboItem item &&
                    string.Equals(item.AdminID, adminID, StringComparison.OrdinalIgnoreCase))
                {
                    ReportsToAdmincomboBox.SelectedIndex = i;
                    return;
                }
            }

            ReportsToAdmincomboBox.SelectedIndex = 0;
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
            if (_selectedManager == null)
            {
                MessageBox.Show("Please select a manager from the directory to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isActingSuperAdmin = _actingAdmin?.IsSuperAdmin ?? false;
            bool isSelfTarget = _actingAdmin != null &&
                                !string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                                string.Equals(_actingAdmin.UserID, _selectedManager.UserID, StringComparison.OrdinalIgnoreCase);

            bool applySection3 = isActingSuperAdmin && !isSelfTarget;
            bool applySection4 = true;

            ClearErrorLabels();
            byte[] photoBytes = GetPhotoBytes();

            bool section3Valid = !applySection3 || ValidateSection3Inputs(clearErrorsFirst: false);
            bool section4Valid = ValidateSection4Inputs(photoBytes, isActingSuperAdmin, clearErrorsFirst: false);
            if (!section3Valid || !section4Valid)
                return;

            if (isActingSuperAdmin && !isSelfTarget && _selectedManager.TwoFactorEnabled)
            {
                bool smsPhoneChanged = string.Equals(_selectedManager.TwoFactorMethod, "SMS", StringComparison.OrdinalIgnoreCase) &&
                                       !string.Equals(PhoneNumbertextBox.Text.Trim(), _selectedManager.PhoneNumber.Trim(), StringComparison.OrdinalIgnoreCase);
                bool emailChanged = string.Equals(_selectedManager.TwoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                                    !string.Equals(EmailtextBox.Text.Trim(), _selectedManager.Email.Trim(), StringComparison.OrdinalIgnoreCase);

                if (smsPhoneChanged || emailChanged)
                {
                    DialogResult confirm = MessageBox.Show(
                        $"This manager uses {_selectedManager.TwoFactorMethod} for 2FA. Changing their {(_selectedManager.TwoFactorMethod == "SMS" ? "Phone Number" : "Email")} will redirect 2FA codes. Continue?",
                        "Confirm 2FA Contact Change",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes)
                        return;
                }
            }

            Models.Manager updated = BuildUpdatedManager(_selectedManager, applySection3, applySection4, photoBytes);
            SaveUpdatedManager(updated);
        }

        private Models.Manager BuildUpdatedManager(Models.Manager existing, bool applySection3, bool applySection4, byte[] photoBytes)
        {
            string roleID = existing.RoleID;
            string roleName = existing.RoleName;
            string subRoleID = existing.SubRoleID;
            string branchID = existing.BranchID;
            string reportsToAdminID = existing.ReportsToAdminID;
            List<string> supervisedBranches = existing.SupervisedBranchIDs.ToList();
            decimal maxDiscount = existing.MaxDiscountPercent;
            decimal maxRefund = existing.MaxRefundApprovalAmount;
            decimal maxPurchase = existing.MaxPurchaseApprovalAmount;
            decimal maxExpense = existing.MaxExpenseApprovalAmount;
            decimal maxCashVariance = existing.MaxCashDrawerVariance;
            bool canManageStaff = existing.CanManageStaff;
            bool canManageInventory = existing.CanManageInventory;
            bool canApprovePurchases = existing.CanApprovePurchases;
            bool canViewBranchReports = existing.CanViewBranchReports;
            bool canOverridePrices = existing.CanOverridePrices;
            bool canVoidTransactions = existing.CanVoidTransactions;
            bool canCloseRegister = existing.CanCloseRegister;
            bool canApproveExpenses = existing.CanApproveExpenses;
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
                reportsToAdminID = (ReportsToAdmincomboBox.SelectedItem as AdminComboItem)?.AdminID ?? string.Empty;

                supervisedBranches = SupervisedBranchescheckedListBox.CheckedItems
                    .OfType<BranchComboItem>()
                    .Select(b => b.BranchID)
                    .ToList();

                if (!supervisedBranches.Any(id => string.Equals(id, branchID, StringComparison.OrdinalIgnoreCase)))
                    supervisedBranches.Add(branchID);

                maxDiscount = MaxDiscountPercentnumericUpDown.Value;
                maxRefund = MaxRefundApprovalAmountnumericUpDown.Value;
                maxPurchase = MaxPurchaseApprovalAmountnumericUpDown.Value;
                maxExpense = MaxExpenseApprovalAmountnumericUpDown.Value;
                maxCashVariance = MaxCashDrawerVariancenumericUpDown.Value;

                canManageStaff = CanManageStaffcheckBox.Checked;
                canManageInventory = CanManageInventorycheckBox.Checked;
                canApprovePurchases = CanApprovePurchasescheckBox.Checked;
                canViewBranchReports = CanViewBranchReportscheckBox.Checked;
                canOverridePrices = CanOverridePricescheckBox.Checked;
                canVoidTransactions = CanVoidTransactionscheckBox.Checked;
                canCloseRegister = CanCloseRegistercheckBox.Checked;
                canApproveExpenses = CanApproveExpensescheckBox.Checked;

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
            string emergencyName = applySection4 ? EmergencyContactNametextBox.Text.Trim() : existing.EmergencyContactName;
            string emergencyPhone = applySection4 ? EmergencyContactPhonetextBox.Text.Trim() : existing.EmergencyContactPhone;
            DateTime? joiningDate = applySection4
                ? (JoiningDatedateTimePicker.Checked ? JoiningDatedateTimePicker.Value.Date : null)
                : existing.JoiningDate;
            DateTime? terminationDate = applySection4
                ? (TerminationDatedateTimePicker.Checked ? TerminationDatedateTimePicker.Value.Date : null)
                : existing.TerminationDate;
            string notes = applySection4 ? NotesrichTextBox.Text.Trim() : existing.Notes;

            return new Models.Manager(
                managerID: existing.ManagerID,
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
                emergencyContactName: emergencyName,
                emergencyContactPhone: emergencyPhone,
                joiningDate: joiningDate,
                terminationDate: terminationDate,
                reportsToAdminID: reportsToAdminID,
                supervisedBranchIDs: supervisedBranches,
                maxDiscountPercent: maxDiscount,
                maxRefundApprovalAmount: maxRefund,
                maxPurchaseApprovalAmount: maxPurchase,
                maxExpenseApprovalAmount: maxExpense,
                maxCashDrawerVariance: maxCashVariance,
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
                canManageStaff: canManageStaff,
                canManageInventory: canManageInventory,
                canApprovePurchases: canApprovePurchases,
                canViewBranchReports: canViewBranchReports,
                canOverridePrices: canOverridePrices,
                canVoidTransactions: canVoidTransactions,
                canCloseRegister: canCloseRegister,
                canApproveExpenses: canApproveExpenses,
                notes: notes
            );
        }

        private void SaveUpdatedManager(Models.Manager updated)
        {
            if (ManagerController.UpdateManager(updated, out string errorMessage, updatePassword: false))
            {
                MessageBox.Show($"Manager \"{updated.FullName}\" ({updated.ManagerID}) updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadManagerDirectory(searchTextBox.Text.Trim(), selectManagerID: updated.ManagerID);
            }
            else
            {
                MessageBox.Show($"Failed to update manager: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            else if (IsRestrictedAdminRoleName(selectedRole.RoleName))
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Managers cannot be assigned an Admin role.");

            if (SubRolecomboBox.SelectedItem is not SubRoleComboItem)
                FlagInvalid(SubRolecomboBox, SubRoleErrorlabel, "* Please select a valid Sub-Role.");

            if (BranchcomboBox.SelectedItem is not BranchComboItem)
                FlagInvalid(BranchcomboBox, BranchErrorlabel, "* Please select a Primary Branch.");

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
                FlagInvalid(DateOfBirthdateTimePicker, DateOfBirthErrorlabel, "* Manager must be between 18 and 100 years old.");

            if (GendercomboBox.SelectedIndex == -1)
                FlagInvalid(GendercomboBox, GenderErrorlabel, "* Gender is required.");

            if (photoBytes.Length > UserController.MaxPhotoBytes)
                FlagInvalid(BrowsePhotobutton, PhotoErrorlabel, "* Photo size cannot exceed 5 MB.");

            string phone = PhoneNumbertextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number is required.");
            else if (!UserController.IsValidPhoneNumber(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Invalid Phone Number (7-15 digits).");
            else if (UserController.IsPhoneNumberExists(phone, excludeUserID: _selectedManager!.UserID))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number already exists.");
            else if (!isActingSuperAdmin &&
                     _selectedManager.TwoFactorEnabled &&
                     string.Equals(_selectedManager.TwoFactorMethod, "SMS", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(phone, _selectedManager.PhoneNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Cannot change SMS 2FA phone number without SuperAdmin review.");
            }

            string email = EmailtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email is required.");
            else if (!UserController.IsValidEmail(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Invalid Email address.");
            else if (UserController.IsEmailExists(email, excludeUserID: _selectedManager!.UserID))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email already exists.");
            else if (!isActingSuperAdmin &&
                     _selectedManager.TwoFactorEnabled &&
                     string.Equals(_selectedManager.TwoFactorMethod, "Email", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(email, _selectedManager.Email.Trim(), StringComparison.OrdinalIgnoreCase))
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
                if (!ManagerController.IsValidNationalID(nationalID))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID must be 5-50 alphanumeric, '-', or '_' characters.");
                else if (ManagerController.IsNationalIDExists(nationalID, excludeManagerID: _selectedManager!.ManagerID))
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
            if (_selectedManager == null)
            {
                MessageBox.Show("Please select a manager from the directory to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(_actingAdmin?.IsSuperAdmin ?? false))
            {
                MessageBox.Show("Only a SuperAdmin can delete a manager account.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_actingAdmin.UserID) &&
                string.Equals(_actingAdmin.UserID, _selectedManager.UserID, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You cannot delete your own active account.", "Self-Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Manager \"{_selectedManager.FullName}\" ({_selectedManager.ManagerID})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (ManagerController.DeleteManager(_selectedManager.ManagerID, out string errorMessage))
            {
                MessageBox.Show("Manager deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadManagerDirectory(searchTextBox.Text.Trim());
                ClearFields();
            }
            else
            {
                MessageBox.Show($"Failed to delete manager: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Clearbutton_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void AddNewbutton_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddManagerGUI();
            addForm.ShowDialog(this);
            LoadLookupData();
            LoadManagerDirectory(searchTextBox.Text.Trim());
        }

        private void searchButton_Click(object? sender, EventArgs e)
        {
            LoadManagerDirectory(searchTextBox.Text.Trim());
        }

        private void searchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadManagerDirectory(searchTextBox.Text.Trim());
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadLookupData();
            LoadManagerDirectory();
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
                Title = "Select Manager Photo",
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
            managersDataGridView.ClearSelection();
            ClearInputsOnly();
        }

        private void ClearInputsOnly()
        {
            _selectedManager = null;
            _isBindingLookups = true;
            try
            {
                ManagerIDtextBox.Clear();
                UserIDtextBox.Clear();
                UsernametextBox.Clear();
                TwoFactorStatuslabel.Text = "-";
                auditInfoLabel.Text = "Audit & Session Telemetry: -";

                RolecomboBox.SelectedIndex = -1;
                LoadSubRolesForRole(null);
                BranchcomboBox.SelectedIndex = -1;
                if (ReportsToAdmincomboBox.Items.Count > 0)
                    ReportsToAdmincomboBox.SelectedIndex = 0;
                for (int i = 0; i < SupervisedBranchescheckedListBox.Items.Count; i++)
                    SupervisedBranchescheckedListBox.SetItemChecked(i, false);

                MaxDiscountPercentnumericUpDown.Value = 0m;
                MaxRefundApprovalAmountnumericUpDown.Value = 0m;
                MaxPurchaseApprovalAmountnumericUpDown.Value = 0m;
                MaxExpenseApprovalAmountnumericUpDown.Value = 0m;
                MaxCashDrawerVariancenumericUpDown.Value = 0m;

                CanManageStaffcheckBox.Checked = false;
                CanManageInventorycheckBox.Checked = false;
                CanApprovePurchasescheckBox.Checked = false;
                CanViewBranchReportscheckBox.Checked = false;
                CanOverridePricescheckBox.Checked = false;
                CanVoidTransactionscheckBox.Checked = false;
                CanCloseRegistercheckBox.Checked = false;
                CanApproveExpensescheckBox.Checked = false;

                IsActivecheckBox.Checked = true;
                IsLockedOutcheckBox.Checked = false;
                MustChangePasswordcheckBox.Checked = false;
                SetNullableDatePicker(LockoutEndAtdateTimePicker, null, DateTime.Today.AddDays(1));
                SetNullableDatePicker(PasswordExpiresAtdateTimePicker, null, DateTime.Today.AddMonths(3));
                SetNullableTimePicker(ShiftStartTimedateTimePicker, null, new TimeSpan(9, 0, 0));
                SetNullableTimePicker(ShiftEndTimedateTimePicker, null, new TimeSpan(18, 0, 0));

                FullNametextBox.Clear();
                DateOfBirthdateTimePicker.Value = DateTime.Today.AddYears(-25);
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
            if (managersDataGridView.Columns[colName] != null)
                managersDataGridView.Columns[colName]!.HeaderText = headerText;
        }

        private void SetColumnVisible(string colName, bool visible)
        {
            if (managersDataGridView.Columns[colName] != null)
                managersDataGridView.Columns[colName]!.Visible = visible;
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
