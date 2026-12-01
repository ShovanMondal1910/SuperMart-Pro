using SuperMart_Pro.Controllers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Role
{
    public partial class RoleManagementGUI : Form
    {
        private bool _isLoadingData;

        private sealed class RoleComboItem
        {
            public string RoleID { get; init; } = string.Empty;
            public string RoleName { get; init; } = string.Empty;
            public string DisplayText => $"{RoleName} ({RoleID})";
            public override string ToString() => DisplayText;
        }

        private sealed class SubRoleGridRow
        {
            public string SubRoleID { get; init; } = string.Empty;
            public string SubRoleName { get; init; } = string.Empty;
            public string RoleID { get; init; } = string.Empty;
            public string ParentRole { get; init; } = string.Empty;
            public string Permissions { get; init; } = string.Empty;
            public bool IsDefault { get; init; }
            public bool IsActive { get; init; }
            public Models.SubRole Source { get; init; } = new();
        }

        public RoleManagementGUI()
        {
            InitializeComponent();
            PreventMouseWheelValueChange(HierarchyLevelnumericUpDown, roleScrollPanel);
            PreventMouseWheelValueChange(ParentRolecomboBox, subRoleScrollPanel);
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

        private void RoleManagementGUI_Load(object? sender, EventArgs e)
        {
            LoadRoleAndSubRoleData();
            ClearRoleFields();
            ClearSubRoleFields();
        }

        public void LoadRoleAndSubRoleData(string? keyword = null)
        {
            _isLoadingData = true;
            try
            {
                LoadParentRoleComboBox();

                List<Models.Role> roles = string.IsNullOrWhiteSpace(keyword)
                    ? RoleController.GetAllRoles()
                    : RoleController.SearchRoles(keyword);

                rolesDataGridView.DataSource = null;
                rolesDataGridView.DataSource = roles;

                SetColumnHeader(rolesDataGridView, "RoleID", "Role ID");
                SetColumnHeader(rolesDataGridView, "RoleName", "Role Name");
                SetColumnHeader(rolesDataGridView, "HierarchyLevel", "Level");
                SetColumnHeader(rolesDataGridView, "IsSystemRole", "System");
                SetColumnHeader(rolesDataGridView, "IsActive", "Active");

                SetColumnVisible(rolesDataGridView, "CreatedBy", false);
                SetColumnVisible(rolesDataGridView, "CreatedAt", false);
                SetColumnVisible(rolesDataGridView, "UpdatedBy", false);
                SetColumnVisible(rolesDataGridView, "UpdatedAt", false);

                rolesDataGridView.ClearSelection();

                string? filterRoleID = filterBySelectedRolecheckBox.Checked ? GetSelectedRoleIDFromEditorOrGrid() : null;
                LoadSubRoleDirectory(keyword, filterRoleID);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void LoadParentRoleComboBox()
        {
            string? selectedRoleID = ParentRolecomboBox.SelectedValue?.ToString();
            List<Models.Role> allRoles = RoleController.GetAllRoles();

            var items = allRoles
                .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                .ToList();

            ParentRolecomboBox.DataSource = null;
            ParentRolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
            ParentRolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
            ParentRolecomboBox.DataSource = items;

            if (!string.IsNullOrWhiteSpace(selectedRoleID) &&
                items.Any(i => string.Equals(i.RoleID, selectedRoleID, StringComparison.OrdinalIgnoreCase)))
            {
                ParentRolecomboBox.SelectedValue = items.First(i =>
                    string.Equals(i.RoleID, selectedRoleID, StringComparison.OrdinalIgnoreCase)).RoleID;
            }
            else
            {
                ParentRolecomboBox.SelectedIndex = -1;
            }
        }

        private void LoadSubRoleDirectory(string? keyword = null, string? roleID = null)
        {
            List<Models.SubRole> subRoles = string.IsNullOrWhiteSpace(keyword)
                ? RoleController.GetAllSubRoles(roleID)
                : RoleController.SearchSubRoles(keyword, roleID);

            var rows = subRoles.Select(sr => new SubRoleGridRow
            {
                SubRoleID = sr.SubRoleID,
                SubRoleName = sr.SubRoleName,
                RoleID = sr.RoleID,
                ParentRole = sr.RoleName,
                Permissions = FormatPermissions(sr),
                IsDefault = sr.IsDefault,
                IsActive = sr.IsActive,
                Source = sr
            }).ToList();

            subRolesDataGridView.DataSource = null;
            subRolesDataGridView.DataSource = rows;

            SetColumnHeader(subRolesDataGridView, "SubRoleID", "Sub-Role ID");
            SetColumnHeader(subRolesDataGridView, "SubRoleName", "Sub-Role Name");
            SetColumnHeader(subRolesDataGridView, "RoleID", "Role ID");
            SetColumnHeader(subRolesDataGridView, "ParentRole", "Parent Role");
            SetColumnHeader(subRolesDataGridView, "Permissions", "Permissions");
            SetColumnHeader(subRolesDataGridView, "IsDefault", "Default");
            SetColumnHeader(subRolesDataGridView, "IsActive", "Active");
            SetColumnVisible(subRolesDataGridView, "Source", false);

            if (subRolesDataGridView.Columns["Permissions"] != null)
                subRolesDataGridView.Columns["Permissions"]!.FillWeight = 180;
            if (subRolesDataGridView.Columns["IsDefault"] != null)
                subRolesDataGridView.Columns["IsDefault"]!.FillWeight = 55;
            if (subRolesDataGridView.Columns["IsActive"] != null)
                subRolesDataGridView.Columns["IsActive"]!.FillWeight = 55;

            subRolesDataGridView.ClearSelection();

            subRolesDirectoryLabel.Text = string.IsNullOrWhiteSpace(roleID)
                ? "Sub-Roles Directory"
                : $"Sub-Roles Directory (Filtered by Role ID: {roleID})";
        }

        private string? GetSelectedRoleIDFromEditorOrGrid()
        {
            if (rolesDataGridView.SelectedRows.Count > 0 &&
                rolesDataGridView.SelectedRows[0].DataBoundItem is Models.Role selectedRole)
            {
                return selectedRole.RoleID;
            }

            return string.IsNullOrWhiteSpace(RoleIDtextBox.Text) ? null : RoleIDtextBox.Text.Trim();
        }

        private static void SetColumnHeader(DataGridView grid, string colName, string headerText)
        {
            if (grid.Columns[colName] != null)
                grid.Columns[colName]!.HeaderText = headerText;
        }

        private static void SetColumnVisible(DataGridView grid, string colName, bool visible)
        {
            if (grid.Columns[colName] != null)
                grid.Columns[colName]!.Visible = visible;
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

        private void rolesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;

            if (rolesDataGridView.SelectedRows.Count > 0 &&
                rolesDataGridView.SelectedRows[0].DataBoundItem is Models.Role role)
            {
                PopulateRoleEditor(role);

                if (filterBySelectedRolecheckBox.Checked)
                {
                    _isLoadingData = true;
                    try
                    {
                        LoadSubRoleDirectory(searchTextBox.Text.Trim(), role.RoleID);
                    }
                    finally
                    {
                        _isLoadingData = false;
                    }
                }
            }
            else
            {
                ClearRoleInputsOnly();
            }
        }

        private void rolesDataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingData || e.RowIndex < 0) return;
            editorTabControl.SelectedTab = roleTabPage;
        }

        private void subRolesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;

            if (subRolesDataGridView.SelectedRows.Count > 0 &&
                subRolesDataGridView.SelectedRows[0].DataBoundItem is SubRoleGridRow row)
            {
                PopulateSubRoleEditor(row.Source);
            }
            else
            {
                ClearSubRoleInputsOnly();
            }
        }

        private void subRolesDataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingData || e.RowIndex < 0) return;
            editorTabControl.SelectedTab = subRoleTabPage;
        }

        private void PopulateRoleEditor(Models.Role role)
        {
            RoleIDtextBox.Text = role.RoleID;
            RoleNametextBox.Text = role.RoleName;
            HierarchyLevelnumericUpDown.Value = Math.Clamp(role.HierarchyLevel, (int)HierarchyLevelnumericUpDown.Minimum, (int)HierarchyLevelnumericUpDown.Maximum);
            RoleIsActivecheckBox.Checked = role.IsActive;
            RoleIsSystemcheckBox.Checked = role.IsSystemRole;

            string createdBy = string.IsNullOrWhiteSpace(role.CreatedBy) ? "System" : role.CreatedBy;
            string updatedBy = string.IsNullOrWhiteSpace(role.UpdatedBy) ? "System" : role.UpdatedBy;
            roleAuditInfoLabel.Text = $"Created by {createdBy} ({role.CreatedAt:g}) | Last updated by {updatedBy} ({role.UpdatedAt:g})";

            SetFieldError(RoleNameErrorlabel, string.Empty);
        }

        private void PopulateSubRoleEditor(Models.SubRole subRole)
        {
            RoleComboItem? match = ParentRolecomboBox.Items.OfType<RoleComboItem>()
                .FirstOrDefault(i => string.Equals(i.RoleID, subRole.RoleID, StringComparison.OrdinalIgnoreCase));
            if (match != null)
                ParentRolecomboBox.SelectedValue = match.RoleID;
            else
                ParentRolecomboBox.SelectedIndex = -1;

            SubRoleIDtextBox.Text = subRole.SubRoleID;
            SubRoleNametextBox.Text = subRole.SubRoleName;
            SubRoleIsActivecheckBox.Checked = subRole.IsActive;
            SubRoleIsDefaultcheckBox.Checked = subRole.IsDefault;

            CanManageUserscheckBox.Checked = subRole.CanManageUsers;
            CanManageRolescheckBox.Checked = subRole.CanManageRoles;
            CanManageBranchescheckBox.Checked = subRole.CanManageBranches;
            CanManageStaffcheckBox.Checked = subRole.CanManageStaff;
            CanManageProductscheckBox.Checked = subRole.CanManageProducts;
            CanManageInventorycheckBox.Checked = subRole.CanManageInventory;
            CanManageStockcheckBox.Checked = subRole.CanManageStock;
            CanManageSupplierscheckBox.Checked = subRole.CanManageSuppliers;
            CanManageCustomerscheckBox.Checked = subRole.CanManageCustomers;
            CanApprovePurchasescheckBox.Checked = subRole.CanApprovePurchases;
            CanManageExpensescheckBox.Checked = subRole.CanManageExpenses;
            CanApproveExpensescheckBox.Checked = subRole.CanApproveExpenses;
            CanProcessSalescheckBox.Checked = subRole.CanProcessSales;
            CanProcessReturnscheckBox.Checked = subRole.CanProcessReturns;
            CanApplyDiscountscheckBox.Checked = subRole.CanApplyDiscounts;
            CanVoidTransactionscheckBox.Checked = subRole.CanVoidTransactions;
            CanCloseRegistercheckBox.Checked = subRole.CanCloseRegister;
            CanViewBranchReportscheckBox.Checked = subRole.CanViewBranchReports;
            CanViewReportscheckBox.Checked = subRole.CanViewReports;
            CanExportDatacheckBox.Checked = subRole.CanExportData;

            string createdBy = string.IsNullOrWhiteSpace(subRole.CreatedBy) ? "System" : subRole.CreatedBy;
            string updatedBy = string.IsNullOrWhiteSpace(subRole.UpdatedBy) ? "System" : subRole.UpdatedBy;
            subRoleAuditInfoLabel.Text = $"Created by {createdBy} ({subRole.CreatedAt:g}) | Last updated by {updatedBy} ({subRole.UpdatedAt:g})";

            SetFieldError(ParentRoleErrorlabel, string.Empty);
            SetFieldError(SubRoleNameErrorlabel, string.Empty);
        }

        private void UpdateRolebutton_Click(object? sender, EventArgs e)
        {
            string roleID = RoleIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(roleID))
            {
                MessageBox.Show("Please select a role from the Roles Directory to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateRoleInputs(roleID))
                return;

            var role = new Models.Role(
                roleID: roleID,
                roleName: RoleNametextBox.Text.Trim(),
                hierarchyLevel: (int)HierarchyLevelnumericUpDown.Value,
                isSystemRole: RoleIsSystemcheckBox.Checked,
                isActive: RoleIsActivecheckBox.Checked
            );

            if (RoleController.UpdateRole(role, out string errorMessage))
            {
                MessageBox.Show("Role updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
                ClearRoleFields();
            }
            else
            {
                MessageBox.Show($"Failed to update role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRolebutton_Click(object? sender, EventArgs e)
        {
            string roleID = RoleIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(roleID))
            {
                MessageBox.Show("Please select a role from the Roles Directory to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (RoleIsSystemcheckBox.Checked)
            {
                MessageBox.Show("System roles cannot be deleted. Uncheck 'System Role' or deactivate it instead.", "Protected Role", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Role '{roleID}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (RoleController.DeleteRole(roleID, out string errorMessage))
            {
                MessageBox.Show("Role deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
                ClearRoleFields();
            }
            else
            {
                MessageBox.Show($"Failed to delete role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSubRolebutton_Click(object? sender, EventArgs e)
        {
            string subRoleID = SubRoleIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(subRoleID))
            {
                MessageBox.Show("Please select a sub-role from the Sub-Roles Directory to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateSubRoleInputs(subRoleID))
                return;

            var parentItem = (RoleComboItem)ParentRolecomboBox.SelectedItem!;
            var subRole = new Models.SubRole(
                subRoleID: subRoleID,
                roleID: parentItem.RoleID,
                subRoleName: SubRoleNametextBox.Text.Trim(),
                isDefault: SubRoleIsDefaultcheckBox.Checked,
                isActive: SubRoleIsActivecheckBox.Checked,
                roleName: parentItem.RoleName,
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

            if (RoleController.UpdateSubRole(subRole, out string errorMessage))
            {
                MessageBox.Show("Sub-Role updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
                ClearSubRoleFields();
            }
            else
            {
                MessageBox.Show($"Failed to update sub-role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSubRolebutton_Click(object? sender, EventArgs e)
        {
            string subRoleID = SubRoleIDtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(subRoleID))
            {
                MessageBox.Show("Please select a sub-role from the Sub-Roles Directory to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Sub-Role '{subRoleID}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (RoleController.DeleteSubRole(subRoleID, out string errorMessage))
            {
                MessageBox.Show("Sub-Role deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
                ClearSubRoleFields();
            }
            else
            {
                MessageBox.Show($"Failed to delete sub-role: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateRoleInputs(string currentRoleID)
        {
            SetFieldError(RoleNameErrorlabel, string.Empty);

            string roleName = RoleNametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(roleName))
            {
                SetFieldError(RoleNameErrorlabel, "* Role Name is required.");
                RoleNametextBox.Focus();
                return false;
            }

            if (RoleController.IsRoleNameExists(roleName, excludeRoleID: currentRoleID))
            {
                SetFieldError(RoleNameErrorlabel, "* Role Name already exists.");
                RoleNametextBox.Focus();
                return false;
            }

            return true;
        }

        private bool ValidateSubRoleInputs(string currentSubRoleID)
        {
            SetFieldError(ParentRoleErrorlabel, string.Empty);
            SetFieldError(SubRoleNameErrorlabel, string.Empty);

            bool isValid = true;
            Control? firstInvalid = null;

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalid ??= input;
                isValid = false;
            }

            string? parentRoleID = (ParentRolecomboBox.SelectedItem as RoleComboItem)?.RoleID;
            if (string.IsNullOrWhiteSpace(parentRoleID))
                FlagInvalid(ParentRolecomboBox, ParentRoleErrorlabel, "* Please select a valid Parent Role.");

            string subRoleName = SubRoleNametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(subRoleName))
                FlagInvalid(SubRoleNametextBox, SubRoleNameErrorlabel, "* Sub-Role Name is required.");
            else if (!string.IsNullOrWhiteSpace(parentRoleID) &&
                     RoleController.IsSubRoleNameExistsForRole(parentRoleID, subRoleName, excludeSubRoleID: currentSubRoleID))
                FlagInvalid(SubRoleNametextBox, SubRoleNameErrorlabel, "* Sub-Role Name already exists for this Role.");

            if (!isValid && firstInvalid != null)
            {
                subRoleScrollPanel.ScrollControlIntoView(firstInvalid);
                firstInvalid.Focus();
            }

            return isValid;
        }

        private void ClearRolebutton_Click(object? sender, EventArgs e)
        {
            ClearRoleFields();
        }

        private void ClearSubRolebutton_Click(object? sender, EventArgs e)
        {
            ClearSubRoleFields();
        }

        private void searchButton_Click(object? sender, EventArgs e)
        {
            LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
        }

        private void searchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
        }

        private void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                searchButton_Click(sender, e);
            }
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            searchTextBox.Clear();
            filterBySelectedRolecheckBox.Checked = false;
            LoadRoleAndSubRoleData();
        }

        private void filterBySelectedRolecheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;

            _isLoadingData = true;
            try
            {
                string? roleID = filterBySelectedRolecheckBox.Checked ? GetSelectedRoleIDFromEditorOrGrid() : null;
                LoadSubRoleDirectory(searchTextBox.Text.Trim(), roleID);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void addNewButton_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddRoleGUI();
            addForm.ShowDialog(this);
            LoadRoleAndSubRoleData(searchTextBox.Text.Trim());
        }

        private void ClearRoleFields()
        {
            _isLoadingData = true;
            try
            {
                rolesDataGridView.ClearSelection();
            }
            finally
            {
                _isLoadingData = false;
            }

            ClearRoleInputsOnly();
        }

        private void ClearRoleInputsOnly()
        {
            RoleIDtextBox.Clear();
            RoleNametextBox.Clear();
            HierarchyLevelnumericUpDown.Value = HierarchyLevelnumericUpDown.Minimum;
            RoleIsActivecheckBox.Checked = true;
            RoleIsSystemcheckBox.Checked = false;
            roleAuditInfoLabel.Text = string.Empty;
            SetFieldError(RoleNameErrorlabel, string.Empty);
        }

        private void ClearSubRoleFields()
        {
            _isLoadingData = true;
            try
            {
                subRolesDataGridView.ClearSelection();
            }
            finally
            {
                _isLoadingData = false;
            }

            ClearSubRoleInputsOnly();
        }

        private void ClearSubRoleInputsOnly()
        {
            ParentRolecomboBox.SelectedIndex = -1;
            SubRoleIDtextBox.Clear();
            SubRoleNametextBox.Clear();
            SubRoleIsActivecheckBox.Checked = true;
            SubRoleIsDefaultcheckBox.Checked = false;
            ClearPermissionCheckBoxes();
            subRoleAuditInfoLabel.Text = string.Empty;
            SetFieldError(ParentRoleErrorlabel, string.Empty);
            SetFieldError(SubRoleNameErrorlabel, string.Empty);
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
    }
}
