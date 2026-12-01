using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Role
{
    public partial class AddRoleGUI : Form
    {
        private bool _isBindingRoles;

        private sealed class RoleComboItem
        {
            public string RoleID { get; init; } = string.Empty;
            public string RoleName { get; init; } = string.Empty;
            public string DisplayText => $"{RoleName} ({RoleID})";
            public override string ToString() => DisplayText;
        }

        public AddRoleGUI()
        {
            InitializeComponent();
            GenerateAndSetRoleID();
            GenerateAndSetSubRoleID();
            PreventMouseWheelValueChange(HierarchyLevelnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(ParentRolecomboBox, mainScrollPanel);
            Load += AddRoleGUI_Load;
            Resize += (_, _) => AdjustDesktopMargins();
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
                    scrollHost.AutoScrollPosition = new Point(-scrollHost.AutoScrollPosition.X, next);
                }
            };
        }

        private void AddRoleGUI_Load(object? sender, EventArgs e)
        {
            ConfigurePreviewGrids();
            LoadRolesAndSubRoles();
            AdjustDesktopMargins();
        }

        private void AdjustDesktopMargins()
        {
            int width = mainScrollPanel.ClientSize.Width;
            if (width <= 0) return;

            int sidePadding = width > 2048 ? Math.Max(32, (width - 1920) / 2) : 28;
            mainScrollPanel.Padding = new Padding(sidePadding, 18, sidePadding, 18);
        }

        private void ConfigurePreviewGrids()
        {
            StyleGrid(RolesdataGridView);
            StyleGrid(SubRolesdataGridView);
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 28, 44);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10.5F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
        }

        private void LoadRolesAndSubRoles(string? selectRoleID = null)
        {
            string? previousSelectedRoleID = selectRoleID ?? GetSelectedParentRoleID();

            List<Models.Role> roles = RoleController.GetAllRoles();
            _isBindingRoles = true;
            try
            {
                var comboItems = roles
                    .Where(r => r.IsActive)
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                ParentRolecomboBox.DataSource = null;
                ParentRolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                ParentRolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                ParentRolecomboBox.DataSource = comboItems;

                if (!string.IsNullOrWhiteSpace(previousSelectedRoleID) &&
                    comboItems.Any(item => string.Equals(item.RoleID, previousSelectedRoleID, StringComparison.OrdinalIgnoreCase)))
                {
                    ParentRolecomboBox.SelectedValue = comboItems.First(item =>
                        string.Equals(item.RoleID, previousSelectedRoleID, StringComparison.OrdinalIgnoreCase)).RoleID;
                }
                else if (comboItems.Count > 0)
                {
                    ParentRolecomboBox.SelectedIndex = 0;
                }
                else
                {
                    ParentRolecomboBox.SelectedIndex = -1;
                }

                RolesdataGridView.DataSource = roles.Select(r => new
                {
                    r.RoleID,
                    r.RoleName,
                    Level = r.HierarchyLevel,
                    System = r.IsSystemRole,
                    Active = r.IsActive
                }).ToList();

                if (RolesdataGridView.Columns.Contains("RoleID"))
                    RolesdataGridView.Columns["RoleID"]!.FillWeight = 55;
                if (RolesdataGridView.Columns.Contains("Level"))
                    RolesdataGridView.Columns["Level"]!.FillWeight = 45;
                if (RolesdataGridView.Columns.Contains("System"))
                    RolesdataGridView.Columns["System"]!.FillWeight = 50;
                if (RolesdataGridView.Columns.Contains("Active"))
                    RolesdataGridView.Columns["Active"]!.FillWeight = 45;

                int maxLevel = roles.Count > 0 ? roles.Max(r => r.HierarchyLevel) : 0;
                HierarchyLevelnumericUpDown.Value = Math.Clamp(maxLevel + 1, (int)HierarchyLevelnumericUpDown.Minimum, (int)HierarchyLevelnumericUpDown.Maximum);

                if (string.IsNullOrWhiteSpace(RoleIDtextBox.Text))
                    GenerateAndSetRoleID();
                if (string.IsNullOrWhiteSpace(SubRoleIDtextBox.Text))
                    GenerateAndSetSubRoleID();
            }
            finally
            {
                _isBindingRoles = false;
            }

            LoadSubRolesGrid(GetSelectedParentRoleID());
        }

        private void LoadSubRolesGrid(string? roleID)
        {
            List<Models.SubRole> subRoles = RoleController.GetAllSubRoles(roleID);
            SubRolesdataGridView.DataSource = subRoles.Select(sr => new
            {
                sr.SubRoleID,
                sr.SubRoleName,
                ParentRole = sr.RoleName,
                Permissions = FormatPermissions(sr),
                Default = sr.IsDefault,
                Active = sr.IsActive
            }).ToList();

            if (SubRolesdataGridView.Columns.Contains("Default"))
                SubRolesdataGridView.Columns["Default"]!.FillWeight = 45;
            if (SubRolesdataGridView.Columns.Contains("Active"))
                SubRolesdataGridView.Columns["Active"]!.FillWeight = 45;
            if (SubRolesdataGridView.Columns.Contains("Permissions"))
                SubRolesdataGridView.Columns["Permissions"]!.FillWeight = 170;

            string? selectedRoleName = (ParentRolecomboBox.SelectedItem as RoleComboItem)?.RoleName;
            subRolesGridTitleLabel.Text = string.IsNullOrWhiteSpace(selectedRoleName)
                ? "Sub-Roles"
                : $"Sub-Roles for {selectedRoleName}";
        }

        private static string FormatPermissions(Models.SubRole sr)
        {
            var granted = new List<string>();
            if (sr.CanManageUsers) granted.Add("Users");
            if (sr.CanManageRoles) granted.Add("Roles");
            if (sr.CanManageBranches) granted.Add("Branches");
            if (sr.CanManageStaff) granted.Add("Staff");
            if (sr.CanManageProducts) granted.Add("Products");
            if (sr.CanManageInventory) granted.Add("Inventory");
            if (sr.CanManageStock) granted.Add("Stock");
            if (sr.CanManageSuppliers) granted.Add("Suppliers");
            if (sr.CanManageCustomers) granted.Add("Customers");
            if (sr.CanApprovePurchases) granted.Add("ApprovePurchases");
            if (sr.CanManageExpenses) granted.Add("Expenses");
            if (sr.CanApproveExpenses) granted.Add("ApproveExpenses");
            if (sr.CanProcessSales) granted.Add("Sales");
            if (sr.CanProcessReturns) granted.Add("Returns");
            if (sr.CanApplyDiscounts) granted.Add("Discounts");
            if (sr.CanVoidTransactions) granted.Add("Void");
            if (sr.CanCloseRegister) granted.Add("CloseRegister");
            if (sr.CanViewBranchReports) granted.Add("BranchReports");
            if (sr.CanViewReports) granted.Add("Reports");
            if (sr.CanExportData) granted.Add("Export");

            return granted.Count == 0 ? "None" : string.Join(", ", granted);
        }

        private string? GetSelectedParentRoleID()
        {
            if (ParentRolecomboBox.SelectedItem is RoleComboItem item)
                return item.RoleID;

            return null;
        }

        private void SaveRolebutton_Click(object? sender, EventArgs e)
        {
            if (!ValidateRoleInputs())
                return;

            var role = new Models.Role(
                roleID: RoleIDtextBox.Text.Trim().ToUpperInvariant(),
                roleName: RoleNametextBox.Text.Trim(),
                hierarchyLevel: (int)HierarchyLevelnumericUpDown.Value,
                isSystemRole: RoleIsSystemcheckBox.Checked,
                isActive: RoleIsActivecheckBox.Checked
            );

            if (RoleController.AddRole(role, out string errorMessage))
            {
                MessageBox.Show(
                    $"Role \"{role.RoleName}\" saved successfully (Role ID: {role.RoleID}).",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearRoleFields();
                LoadRolesAndSubRoles(role.RoleID);
            }
            else
            {
                MessageBox.Show($"Failed to save role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSubRolebutton_Click(object? sender, EventArgs e)
        {
            if (!ValidateSubRoleInputs())
                return;

            string roleID = GetSelectedParentRoleID()!;
            string roleName = (ParentRolecomboBox.SelectedItem as RoleComboItem)?.RoleName ?? string.Empty;

            var subRole = new Models.SubRole(
                subRoleID: SubRoleIDtextBox.Text.Trim().ToUpperInvariant(),
                roleID: roleID,
                subRoleName: SubRoleNametextBox.Text.Trim(),
                isDefault: SubRoleIsDefaultcheckBox.Checked,
                isActive: SubRoleIsActivecheckBox.Checked,
                roleName: roleName,
                canManageUsers: CanManageUserscheckBox.Checked,
                canManageRoles: CanManageRolescheckBox.Checked,
                canManageBranches: CanManageBranchescheckBox.Checked,
                canManageStaff: CanManageStaffcheckBox.Checked,
                canManageProducts: CanManageProductscheckBox.Checked,
                canManageInventory: CanManageInventorycheckBox.Checked,
                canManageStock: CanManageStockcheckBox.Checked,
                canManageSuppliers: CanManageSupplierscheckBox.Checked,
                canManageCustomers: CanManageCustomerscheckBox.Checked,
                canApprovePurchases: CanApprovePurchasescheckBox.Checked,
                canManageExpenses: CanManageExpensescheckBox.Checked,
                canApproveExpenses: CanApproveExpensescheckBox.Checked,
                canProcessSales: CanProcessSalescheckBox.Checked,
                canProcessReturns: CanProcessReturnscheckBox.Checked,
                canApplyDiscounts: CanApplyDiscountscheckBox.Checked,
                canVoidTransactions: CanVoidTransactionscheckBox.Checked,
                canCloseRegister: CanCloseRegistercheckBox.Checked,
                canViewBranchReports: CanViewBranchReportscheckBox.Checked,
                canViewReports: CanViewReportscheckBox.Checked,
                canExportData: CanExportDatacheckBox.Checked
            );

            if (RoleController.AddSubRole(subRole, out string errorMessage))
            {
                MessageBox.Show(
                    $"Sub-Role \"{subRole.SubRoleName}\" ({subRole.SubRoleID}) saved under \"{roleName}\".",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearSubRoleFields(keepSelectedParentRole: true);
                LoadSubRolesGrid(roleID);
            }
            else
            {
                MessageBox.Show($"Failed to save sub-role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateRoleInputs()
        {
            SetFieldError(RoleIDErrorlabel, string.Empty);
            SetFieldError(RoleNameErrorlabel, string.Empty);

            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            string roleID = RoleIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(roleID))
                FlagInvalid(RoleIDtextBox, RoleIDErrorlabel, "* Role ID is required.");
            else if (!Regex.IsMatch(roleID, @"^[A-Za-z0-9\-_]{2,50}$"))
                FlagInvalid(RoleIDtextBox, RoleIDErrorlabel, "* Role ID must be 2-50 alphanumeric, '-', or '_' characters.");
            else if (RoleController.IsRoleIDExists(roleID))
                FlagInvalid(RoleIDtextBox, RoleIDErrorlabel, "* Role ID already exists.");

            string roleName = RoleNametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(roleName))
                FlagInvalid(RoleNametextBox, RoleNameErrorlabel, "* Role Name is required.");
            else if (RoleController.IsRoleNameExists(roleName))
                FlagInvalid(RoleNametextBox, RoleNameErrorlabel, "* Role Name already exists.");

            if (!isValid && firstInvalidControl != null)
            {
                mainScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private bool ValidateSubRoleInputs()
        {
            SetFieldError(ParentRoleErrorlabel, string.Empty);
            SetFieldError(SubRoleIDErrorlabel, string.Empty);
            SetFieldError(SubRoleNameErrorlabel, string.Empty);

            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            string? parentRoleID = GetSelectedParentRoleID();
            if (string.IsNullOrWhiteSpace(parentRoleID))
            {
                FlagInvalid(ParentRolecomboBox, ParentRoleErrorlabel, "* Please select a valid Parent Role.");
            }

            string subRoleID = SubRoleIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(subRoleID))
            {
                FlagInvalid(SubRoleIDtextBox, SubRoleIDErrorlabel, "* Sub-Role ID is required.");
            }
            else if (!Regex.IsMatch(subRoleID, @"^[A-Za-z0-9\-_]{2,50}$"))
            {
                FlagInvalid(SubRoleIDtextBox, SubRoleIDErrorlabel, "* ID must be 2-50 alphanumeric, '-', or '_' characters.");
            }
            else if (RoleController.IsSubRoleIDExists(subRoleID))
            {
                FlagInvalid(SubRoleIDtextBox, SubRoleIDErrorlabel, "* Sub-Role ID already exists.");
            }

            string subRoleName = SubRoleNametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(subRoleName))
            {
                FlagInvalid(SubRoleNametextBox, SubRoleNameErrorlabel, "* Sub-Role Name is required.");
            }
            else if (!string.IsNullOrWhiteSpace(parentRoleID) && RoleController.IsSubRoleNameExistsForRole(parentRoleID, subRoleName))
            {
                FlagInvalid(SubRoleNametextBox, SubRoleNameErrorlabel, "* Sub-Role Name already exists for this Role.");
            }

            if (!isValid && firstInvalidControl != null)
            {
                mainScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private void ParentRolecomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingRoles)
                return;

            LoadSubRolesGrid(GetSelectedParentRoleID());
        }

        private void RolesdataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isBindingRoles || e.RowIndex < 0)
                return;

            string? roleID = RolesdataGridView.Rows[e.RowIndex].Cells["RoleID"]?.Value?.ToString();
            if (!string.IsNullOrWhiteSpace(roleID))
            {
                RoleComboItem? match = ParentRolecomboBox.Items.OfType<RoleComboItem>()
                    .FirstOrDefault(item => string.Equals(item.RoleID, roleID, StringComparison.OrdinalIgnoreCase));

                if (match != null)
                    ParentRolecomboBox.SelectedValue = match.RoleID;

                LoadSubRolesGrid(roleID);
            }
        }

        private void ClearRolebutton_Click(object? sender, EventArgs e)
        {
            ClearRoleFields();
        }

        private void ClearSubRolebutton_Click(object? sender, EventArgs e)
        {
            ClearSubRoleFields(keepSelectedParentRole: true);
        }

        private void Refreshbutton_Click(object? sender, EventArgs e)
        {
            GenerateAndSetRoleID();
            GenerateAndSetSubRoleID();
            LoadRolesAndSubRoles();
        }

        private void ClearAllbutton_Click(object? sender, EventArgs e)
        {
            ClearRoleFields();
            ClearSubRoleFields(keepSelectedParentRole: false);
        }

        private void Cancelbutton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ClearRoleFields()
        {
            SetFieldError(RoleIDErrorlabel, string.Empty);
            SetFieldError(RoleNameErrorlabel, string.Empty);
            GenerateAndSetRoleID();
            RoleNametextBox.Clear();
            RoleIsActivecheckBox.Checked = true;
            RoleIsSystemcheckBox.Checked = false;
            RoleNametextBox.Focus();
        }

        private void ClearSubRoleFields(bool keepSelectedParentRole)
        {
            SetFieldError(ParentRoleErrorlabel, string.Empty);
            SetFieldError(SubRoleIDErrorlabel, string.Empty);
            SetFieldError(SubRoleNameErrorlabel, string.Empty);

            if (!keepSelectedParentRole && ParentRolecomboBox.Items.Count > 0)
                ParentRolecomboBox.SelectedIndex = 0;

            GenerateAndSetSubRoleID();
            SubRoleNametextBox.Clear();
            SubRoleIsActivecheckBox.Checked = true;
            SubRoleIsDefaultcheckBox.Checked = false;
            ClearPermissionCheckBoxes();
            SubRoleNametextBox.Focus();
        }

        private void GenerateAndSetRoleID()
        {
            RoleIDtextBox.Text = RoleIDGenarator.GenerateRoleID();
        }

        private void GenerateAndSetSubRoleID()
        {
            SubRoleIDtextBox.Text = RoleIDGenarator.GenerateSubRoleID();
        }

        private void ClearPermissionCheckBoxes()
        {
            CanManageUserscheckBox.Checked = false;
            CanManageRolescheckBox.Checked = false;
            CanManageBranchescheckBox.Checked = false;
            CanManageStaffcheckBox.Checked = false;
            CanManageProductscheckBox.Checked = false;
            CanManageInventorycheckBox.Checked = false;
            CanManageStockcheckBox.Checked = false;
            CanManageSupplierscheckBox.Checked = false;
            CanManageCustomerscheckBox.Checked = false;
            CanApprovePurchasescheckBox.Checked = false;
            CanManageExpensescheckBox.Checked = false;
            CanApproveExpensescheckBox.Checked = false;
            CanProcessSalescheckBox.Checked = false;
            CanProcessReturnscheckBox.Checked = false;
            CanApplyDiscountscheckBox.Checked = false;
            CanVoidTransactionscheckBox.Checked = false;
            CanCloseRegistercheckBox.Checked = false;
            CanViewBranchReportscheckBox.Checked = false;
            CanViewReportscheckBox.Checked = false;
            CanExportDatacheckBox.Checked = false;
        }

        private static void SetFieldError(Label errorLabel, string message)
        {
            errorLabel.Text = message;
            errorLabel.Visible = !string.IsNullOrEmpty(message);
        }

        private void HierarchyLevelnumericUpDown_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
