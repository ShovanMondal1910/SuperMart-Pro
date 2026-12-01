namespace SuperMart_Pro.View.Role
{
    partial class RoleManagementGUI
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            rootLayoutPanel = new TableLayoutPanel();
            headerPanel = new Panel();
            headerTitleLabel = new Label();
            headerSubtitleLabel = new Label();
            mainSplitContainer = new SplitContainer();
            editorTabControl = new TabControl();
            roleTabPage = new TabPage();
            roleScrollPanel = new Panel();
            roleCardPanel = new Panel();
            roleFormTable = new TableLayoutPanel();
            lblSectionRole = new Label();
            RoleIDlabel = new Label();
            RoleIDtextBox = new TextBox();
            RoleNamelabel = new Label();
            RoleNametextBox = new TextBox();
            RoleNameErrorlabel = new Label();
            HierarchyLevellabel = new Label();
            HierarchyLevelnumericUpDown = new NumericUpDown();
            RoleOptionslabel = new Label();
            roleOptionsFlowPanel = new FlowLayoutPanel();
            RoleIsActivecheckBox = new CheckBox();
            RoleIsSystemcheckBox = new CheckBox();
            roleAuditInfoLabel = new Label();
            roleButtonsPanel = new TableLayoutPanel();
            roleButtonsFlowPanel = new FlowLayoutPanel();
            UpdateRolebutton = new Button();
            DeleteRolebutton = new Button();
            ClearRolebutton = new Button();
            subRoleTabPage = new TabPage();
            subRoleScrollPanel = new Panel();
            subRoleCardPanel = new Panel();
            subRoleFormTable = new TableLayoutPanel();
            lblSectionSubRole = new Label();
            ParentRolelabel = new Label();
            ParentRolecomboBox = new ComboBox();
            ParentRoleErrorlabel = new Label();
            SubRoleIDlabel = new Label();
            SubRoleIDtextBox = new TextBox();
            SubRoleNamelabel = new Label();
            SubRoleNametextBox = new TextBox();
            SubRoleNameErrorlabel = new Label();
            SubRoleOptionslabel = new Label();
            subRoleOptionsFlowPanel = new FlowLayoutPanel();
            SubRoleIsActivecheckBox = new CheckBox();
            SubRoleIsDefaultcheckBox = new CheckBox();
            SubRolePermissionslabel = new Label();
            subRolePermissionsTable = new TableLayoutPanel();
            CanManageUserscheckBox = new CheckBox();
            CanManageRolescheckBox = new CheckBox();
            CanManageBranchescheckBox = new CheckBox();
            CanManageStaffcheckBox = new CheckBox();
            CanManageProductscheckBox = new CheckBox();
            CanManageInventorycheckBox = new CheckBox();
            CanManageStockcheckBox = new CheckBox();
            CanManageSupplierscheckBox = new CheckBox();
            CanManageCustomerscheckBox = new CheckBox();
            CanApprovePurchasescheckBox = new CheckBox();
            CanManageExpensescheckBox = new CheckBox();
            CanApproveExpensescheckBox = new CheckBox();
            CanProcessSalescheckBox = new CheckBox();
            CanProcessReturnscheckBox = new CheckBox();
            CanApplyDiscountscheckBox = new CheckBox();
            CanVoidTransactionscheckBox = new CheckBox();
            CanCloseRegistercheckBox = new CheckBox();
            CanViewBranchReportscheckBox = new CheckBox();
            CanViewReportscheckBox = new CheckBox();
            CanExportDatacheckBox = new CheckBox();
            subRoleAuditInfoLabel = new Label();
            subRoleButtonsPanel = new TableLayoutPanel();
            subRoleButtonsFlowPanel = new FlowLayoutPanel();
            UpdateSubRolebutton = new Button();
            DeleteSubRolebutton = new Button();
            ClearSubRolebutton = new Button();
            rightPanel = new Panel();
            rightCardPanel = new Panel();
            gridsSplitContainer = new SplitContainer();
            rolesDataGridView = new DataGridView();
            rolesGridHeaderPanel = new TableLayoutPanel();
            rolesDirectoryLabel = new Label();
            filterBySelectedRolecheckBox = new CheckBox();
            subRolesDataGridView = new DataGridView();
            subRolesDirectoryLabel = new Label();
            topSearchPanel = new TableLayoutPanel();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            searchButton = new Button();
            refreshButton = new Button();
            addNewButton = new Button();
            rootLayoutPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            editorTabControl.SuspendLayout();
            roleTabPage.SuspendLayout();
            roleScrollPanel.SuspendLayout();
            roleCardPanel.SuspendLayout();
            roleFormTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HierarchyLevelnumericUpDown).BeginInit();
            roleOptionsFlowPanel.SuspendLayout();
            roleButtonsPanel.SuspendLayout();
            roleButtonsFlowPanel.SuspendLayout();
            subRoleTabPage.SuspendLayout();
            subRoleScrollPanel.SuspendLayout();
            subRoleCardPanel.SuspendLayout();
            subRoleFormTable.SuspendLayout();
            subRoleOptionsFlowPanel.SuspendLayout();
            subRolePermissionsTable.SuspendLayout();
            subRoleButtonsPanel.SuspendLayout();
            subRoleButtonsFlowPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            rightCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridsSplitContainer).BeginInit();
            gridsSplitContainer.Panel1.SuspendLayout();
            gridsSplitContainer.Panel2.SuspendLayout();
            gridsSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rolesDataGridView).BeginInit();
            rolesGridHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)subRolesDataGridView).BeginInit();
            topSearchPanel.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayoutPanel
            // 
            rootLayoutPanel.BackColor = Color.FromArgb(240, 243, 248);
            rootLayoutPanel.ColumnCount = 1;
            rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayoutPanel.Controls.Add(headerPanel, 0, 0);
            rootLayoutPanel.Controls.Add(mainSplitContainer, 0, 1);
            rootLayoutPanel.Dock = DockStyle.Fill;
            rootLayoutPanel.Location = new Point(0, 0);
            rootLayoutPanel.Margin = new Padding(0);
            rootLayoutPanel.Name = "rootLayoutPanel";
            rootLayoutPanel.RowCount = 2;
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayoutPanel.Size = new Size(1433, 768);
            rootLayoutPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(20, 28, 44);
            headerPanel.Controls.Add(headerTitleLabel);
            headerPanel.Controls.Add(headerSubtitleLabel);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(24, 8, 24, 8);
            headerPanel.Size = new Size(1433, 62);
            headerPanel.TabIndex = 0;
            // 
            // headerTitleLabel
            // 
            headerTitleLabel.AutoSize = true;
            headerTitleLabel.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerTitleLabel.ForeColor = Color.White;
            headerTitleLabel.Location = new Point(24, 8);
            headerTitleLabel.Name = "headerTitleLabel";
            headerTitleLabel.Size = new Size(279, 25);
            headerTitleLabel.TabIndex = 0;
            headerTitleLabel.Text = "Role & Sub-Role Management";
            // 
            // headerSubtitleLabel
            // 
            headerSubtitleLabel.AutoSize = true;
            headerSubtitleLabel.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headerSubtitleLabel.ForeColor = Color.FromArgb(180, 195, 215);
            headerSubtitleLabel.Location = new Point(25, 35);
            headerSubtitleLabel.Name = "headerSubtitleLabel";
            headerSubtitleLabel.Size = new Size(571, 16);
            headerSubtitleLabel.TabIndex = 1;
            headerSubtitleLabel.Text = "Select a role or sub-role from the directory to inspect, update, or remove its details and permissions";
            // 
            // mainSplitContainer
            // 
            mainSplitContainer.BackColor = Color.FromArgb(240, 243, 248);
            mainSplitContainer.Dock = DockStyle.Fill;
            mainSplitContainer.FixedPanel = FixedPanel.Panel1;
            mainSplitContainer.Location = new Point(0, 62);
            mainSplitContainer.Margin = new Padding(0);
            mainSplitContainer.Name = "mainSplitContainer";
            // 
            // mainSplitContainer.Panel1
            // 
            mainSplitContainer.Panel1.Controls.Add(editorTabControl);
            mainSplitContainer.Panel1MinSize = 480;
            // 
            // mainSplitContainer.Panel2
            // 
            mainSplitContainer.Panel2.Controls.Add(rightPanel);
            mainSplitContainer.Panel2MinSize = 480;
            mainSplitContainer.Size = new Size(1433, 706);
            mainSplitContainer.SplitterDistance = 585;
            mainSplitContainer.SplitterWidth = 6;
            mainSplitContainer.TabIndex = 1;
            // 
            // editorTabControl
            // 
            editorTabControl.Controls.Add(roleTabPage);
            editorTabControl.Controls.Add(subRoleTabPage);
            editorTabControl.Dock = DockStyle.Fill;
            editorTabControl.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editorTabControl.Location = new Point(0, 0);
            editorTabControl.Name = "editorTabControl";
            editorTabControl.Padding = new Point(14, 6);
            editorTabControl.SelectedIndex = 0;
            editorTabControl.Size = new Size(585, 706);
            editorTabControl.TabIndex = 0;
            // 
            // roleTabPage
            // 
            roleTabPage.BackColor = Color.FromArgb(240, 243, 248);
            roleTabPage.Controls.Add(roleScrollPanel);
            roleTabPage.Controls.Add(roleButtonsPanel);
            roleTabPage.Location = new Point(4, 32);
            roleTabPage.Name = "roleTabPage";
            roleTabPage.Size = new Size(577, 670);
            roleTabPage.TabIndex = 0;
            roleTabPage.Text = "Manage Role";
            // 
            // roleScrollPanel
            // 
            roleScrollPanel.AutoScroll = true;
            roleScrollPanel.BackColor = Color.FromArgb(240, 243, 248);
            roleScrollPanel.Controls.Add(roleCardPanel);
            roleScrollPanel.Dock = DockStyle.Fill;
            roleScrollPanel.Location = new Point(0, 0);
            roleScrollPanel.Name = "roleScrollPanel";
            roleScrollPanel.Padding = new Padding(14, 14, 10, 14);
            roleScrollPanel.Size = new Size(577, 612);
            roleScrollPanel.TabIndex = 0;
            // 
            // roleCardPanel
            // 
            roleCardPanel.AutoSize = true;
            roleCardPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleCardPanel.BackColor = Color.White;
            roleCardPanel.BorderStyle = BorderStyle.FixedSingle;
            roleCardPanel.Controls.Add(roleFormTable);
            roleCardPanel.Dock = DockStyle.Top;
            roleCardPanel.Location = new Point(14, 14);
            roleCardPanel.Name = "roleCardPanel";
            roleCardPanel.Padding = new Padding(16, 14, 16, 14);
            roleCardPanel.Size = new Size(553, 280);
            roleCardPanel.TabIndex = 0;
            // 
            // roleFormTable
            // 
            roleFormTable.AutoSize = true;
            roleFormTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleFormTable.ColumnCount = 2;
            roleFormTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            roleFormTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            roleFormTable.Controls.Add(lblSectionRole, 0, 0);
            roleFormTable.Controls.Add(RoleIDlabel, 0, 1);
            roleFormTable.Controls.Add(RoleIDtextBox, 1, 1);
            roleFormTable.Controls.Add(RoleNamelabel, 0, 2);
            roleFormTable.Controls.Add(RoleNametextBox, 1, 2);
            roleFormTable.Controls.Add(RoleNameErrorlabel, 1, 3);
            roleFormTable.Controls.Add(HierarchyLevellabel, 0, 4);
            roleFormTable.Controls.Add(HierarchyLevelnumericUpDown, 1, 4);
            roleFormTable.Controls.Add(RoleOptionslabel, 0, 5);
            roleFormTable.Controls.Add(roleOptionsFlowPanel, 1, 5);
            roleFormTable.Controls.Add(roleAuditInfoLabel, 0, 6);
            roleFormTable.Dock = DockStyle.Top;
            roleFormTable.Location = new Point(16, 14);
            roleFormTable.Name = "roleFormTable";
            roleFormTable.RowCount = 7;
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.RowStyles.Add(new RowStyle());
            roleFormTable.Size = new Size(519, 219);
            roleFormTable.TabIndex = 0;
            // 
            // lblSectionRole
            // 
            lblSectionRole.AutoSize = true;
            roleFormTable.SetColumnSpan(lblSectionRole, 2);
            lblSectionRole.Font = new Font("Times New Roman", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionRole.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionRole.Location = new Point(4, 2);
            lblSectionRole.Margin = new Padding(4, 2, 4, 8);
            lblSectionRole.Name = "lblSectionRole";
            lblSectionRole.Size = new Size(101, 19);
            lblSectionRole.TabIndex = 0;
            lblSectionRole.Text = "Role Details";
            // 
            // RoleIDlabel
            // 
            RoleIDlabel.Anchor = AnchorStyles.Right;
            RoleIDlabel.AutoSize = true;
            RoleIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleIDlabel.Location = new Point(78, 38);
            RoleIDlabel.Margin = new Padding(2, 6, 8, 4);
            RoleIDlabel.Name = "RoleIDlabel";
            RoleIDlabel.Size = new Size(64, 19);
            RoleIDlabel.TabIndex = 1;
            RoleIDlabel.Text = "Role ID :";
            // 
            // RoleIDtextBox
            // 
            RoleIDtextBox.BackColor = Color.FromArgb(245, 247, 250);
            RoleIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            RoleIDtextBox.Dock = DockStyle.Fill;
            RoleIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RoleIDtextBox.Location = new Point(154, 34);
            RoleIDtextBox.Margin = new Padding(4, 5, 4, 5);
            RoleIDtextBox.Name = "RoleIDtextBox";
            RoleIDtextBox.ReadOnly = true;
            RoleIDtextBox.Size = new Size(361, 25);
            RoleIDtextBox.TabIndex = 1;
            // 
            // RoleNamelabel
            // 
            RoleNamelabel.Anchor = AnchorStyles.Right;
            RoleNamelabel.AutoSize = true;
            RoleNamelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleNamelabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleNamelabel.Location = new Point(45, 72);
            RoleNamelabel.Margin = new Padding(2, 6, 8, 4);
            RoleNamelabel.Name = "RoleNamelabel";
            RoleNamelabel.Size = new Size(97, 19);
            RoleNamelabel.TabIndex = 2;
            RoleNamelabel.Text = "Role Name * :";
            // 
            // RoleNametextBox
            // 
            RoleNametextBox.BorderStyle = BorderStyle.FixedSingle;
            RoleNametextBox.Dock = DockStyle.Fill;
            RoleNametextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleNametextBox.Location = new Point(154, 69);
            RoleNametextBox.Margin = new Padding(4, 5, 4, 3);
            RoleNametextBox.MaxLength = 50;
            RoleNametextBox.Name = "RoleNametextBox";
            RoleNametextBox.Size = new Size(361, 25);
            RoleNametextBox.TabIndex = 2;
            // 
            // RoleNameErrorlabel
            // 
            RoleNameErrorlabel.AutoSize = true;
            RoleNameErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RoleNameErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            RoleNameErrorlabel.Location = new Point(154, 97);
            RoleNameErrorlabel.Margin = new Padding(4, 0, 4, 4);
            RoleNameErrorlabel.Name = "RoleNameErrorlabel";
            RoleNameErrorlabel.Size = new Size(0, 15);
            RoleNameErrorlabel.TabIndex = 3;
            RoleNameErrorlabel.Visible = false;
            // 
            // HierarchyLevellabel
            // 
            HierarchyLevellabel.Anchor = AnchorStyles.Right;
            HierarchyLevellabel.AutoSize = true;
            HierarchyLevellabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HierarchyLevellabel.ForeColor = Color.FromArgb(40, 48, 60);
            HierarchyLevellabel.Location = new Point(18, 125);
            HierarchyLevellabel.Margin = new Padding(2, 6, 8, 4);
            HierarchyLevellabel.Name = "HierarchyLevellabel";
            HierarchyLevellabel.Size = new Size(124, 19);
            HierarchyLevellabel.TabIndex = 4;
            HierarchyLevellabel.Text = "Hierarchy Level * :";
            // 
            // HierarchyLevelnumericUpDown
            // 
            HierarchyLevelnumericUpDown.Dock = DockStyle.Fill;
            HierarchyLevelnumericUpDown.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HierarchyLevelnumericUpDown.Location = new Point(154, 121);
            HierarchyLevelnumericUpDown.Margin = new Padding(4, 5, 4, 5);
            HierarchyLevelnumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            HierarchyLevelnumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            HierarchyLevelnumericUpDown.Name = "HierarchyLevelnumericUpDown";
            HierarchyLevelnumericUpDown.Size = new Size(361, 25);
            HierarchyLevelnumericUpDown.TabIndex = 3;
            HierarchyLevelnumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // RoleOptionslabel
            // 
            RoleOptionslabel.Anchor = AnchorStyles.Right;
            RoleOptionslabel.AutoSize = true;
            RoleOptionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleOptionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleOptionslabel.Location = new Point(49, 162);
            RoleOptionslabel.Margin = new Padding(2, 6, 8, 4);
            RoleOptionslabel.Name = "RoleOptionslabel";
            RoleOptionslabel.Size = new Size(93, 19);
            RoleOptionslabel.TabIndex = 5;
            RoleOptionslabel.Text = "Status & Flags :";
            // 
            // roleOptionsFlowPanel
            // 
            roleOptionsFlowPanel.AutoSize = true;
            roleOptionsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleOptionsFlowPanel.Controls.Add(RoleIsActivecheckBox);
            roleOptionsFlowPanel.Controls.Add(RoleIsSystemcheckBox);
            roleOptionsFlowPanel.Dock = DockStyle.Fill;
            roleOptionsFlowPanel.Location = new Point(154, 155);
            roleOptionsFlowPanel.Margin = new Padding(4);
            roleOptionsFlowPanel.Name = "roleOptionsFlowPanel";
            roleOptionsFlowPanel.Size = new Size(361, 31);
            roleOptionsFlowPanel.TabIndex = 4;
            // 
            // RoleIsActivecheckBox
            // 
            RoleIsActivecheckBox.AutoSize = true;
            RoleIsActivecheckBox.Checked = true;
            RoleIsActivecheckBox.CheckState = CheckState.Checked;
            RoleIsActivecheckBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleIsActivecheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            RoleIsActivecheckBox.Location = new Point(0, 4);
            RoleIsActivecheckBox.Margin = new Padding(0, 4, 18, 4);
            RoleIsActivecheckBox.Name = "RoleIsActivecheckBox";
            RoleIsActivecheckBox.Size = new Size(67, 23);
            RoleIsActivecheckBox.TabIndex = 4;
            RoleIsActivecheckBox.Text = "Active";
            RoleIsActivecheckBox.UseVisualStyleBackColor = true;
            // 
            // RoleIsSystemcheckBox
            // 
            RoleIsSystemcheckBox.AutoSize = true;
            RoleIsSystemcheckBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleIsSystemcheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            RoleIsSystemcheckBox.Location = new Point(85, 4);
            RoleIsSystemcheckBox.Margin = new Padding(0, 4, 4, 4);
            RoleIsSystemcheckBox.Name = "RoleIsSystemcheckBox";
            RoleIsSystemcheckBox.Size = new Size(104, 23);
            RoleIsSystemcheckBox.TabIndex = 5;
            RoleIsSystemcheckBox.Text = "System Role";
            RoleIsSystemcheckBox.UseVisualStyleBackColor = true;
            // 
            // roleAuditInfoLabel
            // 
            roleAuditInfoLabel.AutoSize = true;
            roleFormTable.SetColumnSpan(roleAuditInfoLabel, 2);
            roleAuditInfoLabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            roleAuditInfoLabel.ForeColor = Color.FromArgb(110, 120, 135);
            roleAuditInfoLabel.Location = new Point(4, 202);
            roleAuditInfoLabel.Margin = new Padding(4, 12, 4, 2);
            roleAuditInfoLabel.Name = "roleAuditInfoLabel";
            roleAuditInfoLabel.Size = new Size(0, 15);
            roleAuditInfoLabel.TabIndex = 6;
            // 
            // roleButtonsPanel
            // 
            roleButtonsPanel.BackColor = Color.White;
            roleButtonsPanel.ColumnCount = 1;
            roleButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            roleButtonsPanel.Controls.Add(roleButtonsFlowPanel, 0, 0);
            roleButtonsPanel.Dock = DockStyle.Bottom;
            roleButtonsPanel.Location = new Point(0, 612);
            roleButtonsPanel.Name = "roleButtonsPanel";
            roleButtonsPanel.RowCount = 1;
            roleButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            roleButtonsPanel.Size = new Size(577, 58);
            roleButtonsPanel.TabIndex = 1;
            // 
            // roleButtonsFlowPanel
            // 
            roleButtonsFlowPanel.Anchor = AnchorStyles.None;
            roleButtonsFlowPanel.AutoSize = true;
            roleButtonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleButtonsFlowPanel.Controls.Add(UpdateRolebutton);
            roleButtonsFlowPanel.Controls.Add(DeleteRolebutton);
            roleButtonsFlowPanel.Controls.Add(ClearRolebutton);
            roleButtonsFlowPanel.Location = new Point(71, 8);
            roleButtonsFlowPanel.Name = "roleButtonsFlowPanel";
            roleButtonsFlowPanel.Size = new Size(434, 42);
            roleButtonsFlowPanel.TabIndex = 0;
            // 
            // UpdateRolebutton
            // 
            UpdateRolebutton.BackColor = Color.RoyalBlue;
            UpdateRolebutton.Cursor = Cursors.Hand;
            UpdateRolebutton.FlatAppearance.BorderSize = 0;
            UpdateRolebutton.FlatStyle = FlatStyle.Flat;
            UpdateRolebutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            UpdateRolebutton.ForeColor = Color.White;
            UpdateRolebutton.Location = new Point(8, 4);
            UpdateRolebutton.Margin = new Padding(8, 4, 8, 4);
            UpdateRolebutton.Name = "UpdateRolebutton";
            UpdateRolebutton.Size = new Size(134, 34);
            UpdateRolebutton.TabIndex = 6;
            UpdateRolebutton.Text = "Update Role";
            UpdateRolebutton.UseVisualStyleBackColor = false;
            UpdateRolebutton.Click += UpdateRolebutton_Click;
            // 
            // DeleteRolebutton
            // 
            DeleteRolebutton.BackColor = Color.Crimson;
            DeleteRolebutton.Cursor = Cursors.Hand;
            DeleteRolebutton.FlatAppearance.BorderSize = 0;
            DeleteRolebutton.FlatStyle = FlatStyle.Flat;
            DeleteRolebutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            DeleteRolebutton.ForeColor = Color.White;
            DeleteRolebutton.Location = new Point(158, 4);
            DeleteRolebutton.Margin = new Padding(8, 4, 8, 4);
            DeleteRolebutton.Name = "DeleteRolebutton";
            DeleteRolebutton.Size = new Size(134, 34);
            DeleteRolebutton.TabIndex = 7;
            DeleteRolebutton.Text = "Delete Role";
            DeleteRolebutton.UseVisualStyleBackColor = false;
            DeleteRolebutton.Click += DeleteRolebutton_Click;
            // 
            // ClearRolebutton
            // 
            ClearRolebutton.BackColor = Color.DarkGoldenrod;
            ClearRolebutton.Cursor = Cursors.Hand;
            ClearRolebutton.FlatAppearance.BorderSize = 0;
            ClearRolebutton.FlatStyle = FlatStyle.Flat;
            ClearRolebutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            ClearRolebutton.ForeColor = Color.White;
            ClearRolebutton.Location = new Point(308, 4);
            ClearRolebutton.Margin = new Padding(8, 4, 8, 4);
            ClearRolebutton.Name = "ClearRolebutton";
            ClearRolebutton.Size = new Size(118, 34);
            ClearRolebutton.TabIndex = 8;
            ClearRolebutton.Text = "Clear";
            ClearRolebutton.UseVisualStyleBackColor = false;
            ClearRolebutton.Click += ClearRolebutton_Click;
            // 
            // subRoleTabPage
            // 
            subRoleTabPage.BackColor = Color.FromArgb(240, 243, 248);
            subRoleTabPage.Controls.Add(subRoleScrollPanel);
            subRoleTabPage.Controls.Add(subRoleButtonsPanel);
            subRoleTabPage.Location = new Point(4, 32);
            subRoleTabPage.Name = "subRoleTabPage";
            subRoleTabPage.Size = new Size(577, 670);
            subRoleTabPage.TabIndex = 1;
            subRoleTabPage.Text = "Manage Sub-Role";
            // 
            // subRoleScrollPanel
            // 
            subRoleScrollPanel.AutoScroll = true;
            subRoleScrollPanel.BackColor = Color.FromArgb(240, 243, 248);
            subRoleScrollPanel.Controls.Add(subRoleCardPanel);
            subRoleScrollPanel.Dock = DockStyle.Fill;
            subRoleScrollPanel.Location = new Point(0, 0);
            subRoleScrollPanel.Name = "subRoleScrollPanel";
            subRoleScrollPanel.Padding = new Padding(14, 14, 10, 14);
            subRoleScrollPanel.Size = new Size(577, 612);
            subRoleScrollPanel.TabIndex = 0;
            // 
            // subRoleCardPanel
            // 
            subRoleCardPanel.AutoSize = true;
            subRoleCardPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleCardPanel.BackColor = Color.White;
            subRoleCardPanel.BorderStyle = BorderStyle.FixedSingle;
            subRoleCardPanel.Controls.Add(subRoleFormTable);
            subRoleCardPanel.Dock = DockStyle.Top;
            subRoleCardPanel.Location = new Point(14, 14);
            subRoleCardPanel.Name = "subRoleCardPanel";
            subRoleCardPanel.Padding = new Padding(16, 14, 16, 14);
            subRoleCardPanel.Size = new Size(553, 512);
            subRoleCardPanel.TabIndex = 0;
            // 
            // subRoleFormTable
            // 
            subRoleFormTable.AutoSize = true;
            subRoleFormTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleFormTable.ColumnCount = 2;
            subRoleFormTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            subRoleFormTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subRoleFormTable.Controls.Add(lblSectionSubRole, 0, 0);
            subRoleFormTable.Controls.Add(ParentRolelabel, 0, 1);
            subRoleFormTable.Controls.Add(ParentRolecomboBox, 1, 1);
            subRoleFormTable.Controls.Add(ParentRoleErrorlabel, 1, 2);
            subRoleFormTable.Controls.Add(SubRoleIDlabel, 0, 3);
            subRoleFormTable.Controls.Add(SubRoleIDtextBox, 1, 3);
            subRoleFormTable.Controls.Add(SubRoleNamelabel, 0, 4);
            subRoleFormTable.Controls.Add(SubRoleNametextBox, 1, 4);
            subRoleFormTable.Controls.Add(SubRoleNameErrorlabel, 1, 5);
            subRoleFormTable.Controls.Add(SubRoleOptionslabel, 0, 6);
            subRoleFormTable.Controls.Add(subRoleOptionsFlowPanel, 1, 6);
            subRoleFormTable.Controls.Add(SubRolePermissionslabel, 0, 7);
            subRoleFormTable.Controls.Add(subRolePermissionsTable, 1, 7);
            subRoleFormTable.Controls.Add(subRoleAuditInfoLabel, 0, 8);
            subRoleFormTable.Dock = DockStyle.Top;
            subRoleFormTable.Location = new Point(16, 14);
            subRoleFormTable.Name = "subRoleFormTable";
            subRoleFormTable.RowCount = 9;
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.RowStyles.Add(new RowStyle());
            subRoleFormTable.Size = new Size(519, 482);
            subRoleFormTable.TabIndex = 0;
            // 
            // lblSectionSubRole
            // 
            lblSectionSubRole.AutoSize = true;
            subRoleFormTable.SetColumnSpan(lblSectionSubRole, 2);
            lblSectionSubRole.Font = new Font("Times New Roman", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionSubRole.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionSubRole.Location = new Point(4, 2);
            lblSectionSubRole.Margin = new Padding(4, 2, 4, 8);
            lblSectionSubRole.Name = "lblSectionSubRole";
            lblSectionSubRole.Size = new Size(234, 19);
            lblSectionSubRole.TabIndex = 0;
            lblSectionSubRole.Text = "Sub-Role Details & Permissions";
            // 
            // ParentRolelabel
            // 
            ParentRolelabel.Anchor = AnchorStyles.Right;
            ParentRolelabel.AutoSize = true;
            ParentRolelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentRolelabel.ForeColor = Color.FromArgb(40, 48, 60);
            ParentRolelabel.Location = new Point(43, 36);
            ParentRolelabel.Margin = new Padding(2, 6, 8, 4);
            ParentRolelabel.Name = "ParentRolelabel";
            ParentRolelabel.Size = new Size(99, 19);
            ParentRolelabel.TabIndex = 1;
            ParentRolelabel.Text = "Parent Role * :";
            // 
            // ParentRolecomboBox
            // 
            ParentRolecomboBox.Dock = DockStyle.Fill;
            ParentRolecomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            ParentRolecomboBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentRolecomboBox.FormattingEnabled = true;
            ParentRolecomboBox.Location = new Point(154, 34);
            ParentRolecomboBox.Margin = new Padding(4, 5, 4, 3);
            ParentRolecomboBox.Name = "ParentRolecomboBox";
            ParentRolecomboBox.Size = new Size(361, 25);
            ParentRolecomboBox.TabIndex = 1;
            // 
            // ParentRoleErrorlabel
            // 
            ParentRoleErrorlabel.AutoSize = true;
            ParentRoleErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            ParentRoleErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            ParentRoleErrorlabel.Location = new Point(154, 60);
            ParentRoleErrorlabel.Margin = new Padding(4, 0, 4, 4);
            ParentRoleErrorlabel.Name = "ParentRoleErrorlabel";
            ParentRoleErrorlabel.Size = new Size(0, 15);
            ParentRoleErrorlabel.TabIndex = 2;
            ParentRoleErrorlabel.Visible = false;
            // 
            // SubRoleIDlabel
            // 
            SubRoleIDlabel.Anchor = AnchorStyles.Right;
            SubRoleIDlabel.AutoSize = true;
            SubRoleIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleIDlabel.Location = new Point(48, 88);
            SubRoleIDlabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleIDlabel.Name = "SubRoleIDlabel";
            SubRoleIDlabel.Size = new Size(94, 19);
            SubRoleIDlabel.TabIndex = 3;
            SubRoleIDlabel.Text = "Sub-Role ID :";
            // 
            // SubRoleIDtextBox
            // 
            SubRoleIDtextBox.BackColor = Color.FromArgb(245, 247, 250);
            SubRoleIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            SubRoleIDtextBox.Dock = DockStyle.Fill;
            SubRoleIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SubRoleIDtextBox.Location = new Point(154, 84);
            SubRoleIDtextBox.Margin = new Padding(4, 5, 4, 5);
            SubRoleIDtextBox.Name = "SubRoleIDtextBox";
            SubRoleIDtextBox.ReadOnly = true;
            SubRoleIDtextBox.Size = new Size(361, 25);
            SubRoleIDtextBox.TabIndex = 2;
            // 
            // SubRoleNamelabel
            // 
            SubRoleNamelabel.Anchor = AnchorStyles.Right;
            SubRoleNamelabel.AutoSize = true;
            SubRoleNamelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleNamelabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleNamelabel.Location = new Point(15, 122);
            SubRoleNamelabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleNamelabel.Name = "SubRoleNamelabel";
            SubRoleNamelabel.Size = new Size(127, 19);
            SubRoleNamelabel.TabIndex = 4;
            SubRoleNamelabel.Text = "Sub-Role Name * :";
            // 
            // SubRoleNametextBox
            // 
            SubRoleNametextBox.BorderStyle = BorderStyle.FixedSingle;
            SubRoleNametextBox.Dock = DockStyle.Fill;
            SubRoleNametextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleNametextBox.Location = new Point(154, 119);
            SubRoleNametextBox.Margin = new Padding(4, 5, 4, 3);
            SubRoleNametextBox.MaxLength = 100;
            SubRoleNametextBox.Name = "SubRoleNametextBox";
            SubRoleNametextBox.Size = new Size(361, 25);
            SubRoleNametextBox.TabIndex = 3;
            // 
            // SubRoleNameErrorlabel
            // 
            SubRoleNameErrorlabel.AutoSize = true;
            SubRoleNameErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            SubRoleNameErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            SubRoleNameErrorlabel.Location = new Point(154, 147);
            SubRoleNameErrorlabel.Margin = new Padding(4, 0, 4, 4);
            SubRoleNameErrorlabel.Name = "SubRoleNameErrorlabel";
            SubRoleNameErrorlabel.Size = new Size(0, 15);
            SubRoleNameErrorlabel.TabIndex = 5;
            SubRoleNameErrorlabel.Visible = false;
            // 
            // SubRoleOptionslabel
            // 
            SubRoleOptionslabel.Anchor = AnchorStyles.Right;
            SubRoleOptionslabel.AutoSize = true;
            SubRoleOptionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleOptionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleOptionslabel.Location = new Point(49, 177);
            SubRoleOptionslabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleOptionslabel.Name = "SubRoleOptionslabel";
            SubRoleOptionslabel.Size = new Size(93, 19);
            SubRoleOptionslabel.TabIndex = 6;
            SubRoleOptionslabel.Text = "Status & Flags :";
            // 
            // subRoleOptionsFlowPanel
            // 
            subRoleOptionsFlowPanel.AutoSize = true;
            subRoleOptionsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleOptionsFlowPanel.Controls.Add(SubRoleIsActivecheckBox);
            subRoleOptionsFlowPanel.Controls.Add(SubRoleIsDefaultcheckBox);
            subRoleOptionsFlowPanel.Dock = DockStyle.Fill;
            subRoleOptionsFlowPanel.Location = new Point(154, 170);
            subRoleOptionsFlowPanel.Margin = new Padding(4);
            subRoleOptionsFlowPanel.Name = "subRoleOptionsFlowPanel";
            subRoleOptionsFlowPanel.Size = new Size(361, 31);
            subRoleOptionsFlowPanel.TabIndex = 4;
            // 
            // SubRoleIsActivecheckBox
            // 
            SubRoleIsActivecheckBox.AutoSize = true;
            SubRoleIsActivecheckBox.Checked = true;
            SubRoleIsActivecheckBox.CheckState = CheckState.Checked;
            SubRoleIsActivecheckBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleIsActivecheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleIsActivecheckBox.Location = new Point(0, 4);
            SubRoleIsActivecheckBox.Margin = new Padding(0, 4, 18, 4);
            SubRoleIsActivecheckBox.Name = "SubRoleIsActivecheckBox";
            SubRoleIsActivecheckBox.Size = new Size(67, 23);
            SubRoleIsActivecheckBox.TabIndex = 4;
            SubRoleIsActivecheckBox.Text = "Active";
            SubRoleIsActivecheckBox.UseVisualStyleBackColor = true;
            // 
            // SubRoleIsDefaultcheckBox
            // 
            SubRoleIsDefaultcheckBox.AutoSize = true;
            SubRoleIsDefaultcheckBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleIsDefaultcheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleIsDefaultcheckBox.Location = new Point(85, 4);
            SubRoleIsDefaultcheckBox.Margin = new Padding(0, 4, 4, 4);
            SubRoleIsDefaultcheckBox.Name = "SubRoleIsDefaultcheckBox";
            SubRoleIsDefaultcheckBox.Size = new Size(180, 23);
            SubRoleIsDefaultcheckBox.TabIndex = 5;
            SubRoleIsDefaultcheckBox.Text = "Default for Selected Role";
            SubRoleIsDefaultcheckBox.UseVisualStyleBackColor = true;
            // 
            // SubRolePermissionslabel
            // 
            SubRolePermissionslabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SubRolePermissionslabel.AutoSize = true;
            SubRolePermissionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRolePermissionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRolePermissionslabel.Location = new Point(55, 213);
            SubRolePermissionslabel.Margin = new Padding(2, 8, 8, 4);
            SubRolePermissionslabel.Name = "SubRolePermissionslabel";
            SubRolePermissionslabel.Size = new Size(87, 19);
            SubRolePermissionslabel.TabIndex = 7;
            SubRolePermissionslabel.Text = "Permissions :";
            // 
            // subRolePermissionsTable
            // 
            subRolePermissionsTable.AutoSize = true;
            subRolePermissionsTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRolePermissionsTable.ColumnCount = 2;
            subRolePermissionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRolePermissionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRolePermissionsTable.Controls.Add(CanManageUserscheckBox, 0, 0);
            subRolePermissionsTable.Controls.Add(CanManageRolescheckBox, 1, 0);
            subRolePermissionsTable.Controls.Add(CanManageBranchescheckBox, 0, 1);
            subRolePermissionsTable.Controls.Add(CanManageStaffcheckBox, 1, 1);
            subRolePermissionsTable.Controls.Add(CanManageProductscheckBox, 0, 2);
            subRolePermissionsTable.Controls.Add(CanManageInventorycheckBox, 1, 2);
            subRolePermissionsTable.Controls.Add(CanManageStockcheckBox, 0, 3);
            subRolePermissionsTable.Controls.Add(CanManageSupplierscheckBox, 1, 3);
            subRolePermissionsTable.Controls.Add(CanManageCustomerscheckBox, 0, 4);
            subRolePermissionsTable.Controls.Add(CanApprovePurchasescheckBox, 1, 4);
            subRolePermissionsTable.Controls.Add(CanManageExpensescheckBox, 0, 5);
            subRolePermissionsTable.Controls.Add(CanApproveExpensescheckBox, 1, 5);
            subRolePermissionsTable.Controls.Add(CanProcessSalescheckBox, 0, 6);
            subRolePermissionsTable.Controls.Add(CanProcessReturnscheckBox, 1, 6);
            subRolePermissionsTable.Controls.Add(CanApplyDiscountscheckBox, 0, 7);
            subRolePermissionsTable.Controls.Add(CanVoidTransactionscheckBox, 1, 7);
            subRolePermissionsTable.Controls.Add(CanCloseRegistercheckBox, 0, 8);
            subRolePermissionsTable.Controls.Add(CanViewBranchReportscheckBox, 1, 8);
            subRolePermissionsTable.Controls.Add(CanViewReportscheckBox, 0, 9);
            subRolePermissionsTable.Controls.Add(CanExportDatacheckBox, 1, 9);
            subRolePermissionsTable.Dock = DockStyle.Fill;
            subRolePermissionsTable.Location = new Point(154, 209);
            subRolePermissionsTable.Margin = new Padding(4);
            subRolePermissionsTable.Name = "subRolePermissionsTable";
            subRolePermissionsTable.RowCount = 10;
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.RowStyles.Add(new RowStyle());
            subRolePermissionsTable.Size = new Size(361, 240);
            subRolePermissionsTable.TabIndex = 6;
            // 
            // CanManageUserscheckBox
            // 
            CanManageUserscheckBox.AutoSize = true;
            CanManageUserscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageUserscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageUserscheckBox.Location = new Point(0, 2);
            CanManageUserscheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageUserscheckBox.Name = "CanManageUserscheckBox";
            CanManageUserscheckBox.Size = new Size(106, 20);
            CanManageUserscheckBox.TabIndex = 0;
            CanManageUserscheckBox.Text = "Manage Users";
            CanManageUserscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageRolescheckBox
            // 
            CanManageRolescheckBox.AutoSize = true;
            CanManageRolescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageRolescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageRolescheckBox.Location = new Point(180, 2);
            CanManageRolescheckBox.Margin = new Padding(0, 2, 4, 2);
            CanManageRolescheckBox.Name = "CanManageRolescheckBox";
            CanManageRolescheckBox.Size = new Size(105, 20);
            CanManageRolescheckBox.TabIndex = 1;
            CanManageRolescheckBox.Text = "Manage Roles";
            CanManageRolescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageBranchescheckBox
            // 
            CanManageBranchescheckBox.AutoSize = true;
            CanManageBranchescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageBranchescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageBranchescheckBox.Location = new Point(0, 26);
            CanManageBranchescheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageBranchescheckBox.Name = "CanManageBranchescheckBox";
            CanManageBranchescheckBox.Size = new Size(126, 20);
            CanManageBranchescheckBox.TabIndex = 2;
            CanManageBranchescheckBox.Text = "Manage Branches";
            CanManageBranchescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageStaffcheckBox
            // 
            CanManageStaffcheckBox.AutoSize = true;
            CanManageStaffcheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageStaffcheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageStaffcheckBox.Location = new Point(180, 26);
            CanManageStaffcheckBox.Margin = new Padding(0, 2, 4, 2);
            CanManageStaffcheckBox.Name = "CanManageStaffcheckBox";
            CanManageStaffcheckBox.Size = new Size(102, 20);
            CanManageStaffcheckBox.TabIndex = 3;
            CanManageStaffcheckBox.Text = "Manage Staff";
            CanManageStaffcheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageProductscheckBox
            // 
            CanManageProductscheckBox.AutoSize = true;
            CanManageProductscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageProductscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageProductscheckBox.Location = new Point(0, 50);
            CanManageProductscheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageProductscheckBox.Name = "CanManageProductscheckBox";
            CanManageProductscheckBox.Size = new Size(125, 20);
            CanManageProductscheckBox.TabIndex = 4;
            CanManageProductscheckBox.Text = "Manage Products";
            CanManageProductscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageInventorycheckBox
            // 
            CanManageInventorycheckBox.AutoSize = true;
            CanManageInventorycheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageInventorycheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageInventorycheckBox.Location = new Point(180, 50);
            CanManageInventorycheckBox.Margin = new Padding(0, 2, 4, 2);
            CanManageInventorycheckBox.Name = "CanManageInventorycheckBox";
            CanManageInventorycheckBox.Size = new Size(129, 20);
            CanManageInventorycheckBox.TabIndex = 5;
            CanManageInventorycheckBox.Text = "Manage Inventory";
            CanManageInventorycheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageStockcheckBox
            // 
            CanManageStockcheckBox.AutoSize = true;
            CanManageStockcheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageStockcheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageStockcheckBox.Location = new Point(0, 74);
            CanManageStockcheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageStockcheckBox.Name = "CanManageStockcheckBox";
            CanManageStockcheckBox.Size = new Size(107, 20);
            CanManageStockcheckBox.TabIndex = 6;
            CanManageStockcheckBox.Text = "Manage Stock";
            CanManageStockcheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageSupplierscheckBox
            // 
            CanManageSupplierscheckBox.AutoSize = true;
            CanManageSupplierscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageSupplierscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageSupplierscheckBox.Location = new Point(180, 74);
            CanManageSupplierscheckBox.Margin = new Padding(0, 2, 4, 2);
            CanManageSupplierscheckBox.Name = "CanManageSupplierscheckBox";
            CanManageSupplierscheckBox.Size = new Size(126, 20);
            CanManageSupplierscheckBox.TabIndex = 7;
            CanManageSupplierscheckBox.Text = "Manage Suppliers";
            CanManageSupplierscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageCustomerscheckBox
            // 
            CanManageCustomerscheckBox.AutoSize = true;
            CanManageCustomerscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageCustomerscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageCustomerscheckBox.Location = new Point(0, 98);
            CanManageCustomerscheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageCustomerscheckBox.Name = "CanManageCustomerscheckBox";
            CanManageCustomerscheckBox.Size = new Size(135, 20);
            CanManageCustomerscheckBox.TabIndex = 8;
            CanManageCustomerscheckBox.Text = "Manage Customers";
            CanManageCustomerscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanApprovePurchasescheckBox
            // 
            CanApprovePurchasescheckBox.AutoSize = true;
            CanApprovePurchasescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanApprovePurchasescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanApprovePurchasescheckBox.Location = new Point(180, 98);
            CanApprovePurchasescheckBox.Margin = new Padding(0, 2, 4, 2);
            CanApprovePurchasescheckBox.Name = "CanApprovePurchasescheckBox";
            CanApprovePurchasescheckBox.Size = new Size(136, 20);
            CanApprovePurchasescheckBox.TabIndex = 9;
            CanApprovePurchasescheckBox.Text = "Approve Purchases";
            CanApprovePurchasescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanManageExpensescheckBox
            // 
            CanManageExpensescheckBox.AutoSize = true;
            CanManageExpensescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanManageExpensescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanManageExpensescheckBox.Location = new Point(0, 122);
            CanManageExpensescheckBox.Margin = new Padding(0, 2, 10, 2);
            CanManageExpensescheckBox.Name = "CanManageExpensescheckBox";
            CanManageExpensescheckBox.Size = new Size(127, 20);
            CanManageExpensescheckBox.TabIndex = 10;
            CanManageExpensescheckBox.Text = "Manage Expenses";
            CanManageExpensescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanApproveExpensescheckBox
            // 
            CanApproveExpensescheckBox.AutoSize = true;
            CanApproveExpensescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanApproveExpensescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanApproveExpensescheckBox.Location = new Point(180, 122);
            CanApproveExpensescheckBox.Margin = new Padding(0, 2, 4, 2);
            CanApproveExpensescheckBox.Name = "CanApproveExpensescheckBox";
            CanApproveExpensescheckBox.Size = new Size(131, 20);
            CanApproveExpensescheckBox.TabIndex = 11;
            CanApproveExpensescheckBox.Text = "Approve Expenses";
            CanApproveExpensescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanProcessSalescheckBox
            // 
            CanProcessSalescheckBox.AutoSize = true;
            CanProcessSalescheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanProcessSalescheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanProcessSalescheckBox.Location = new Point(0, 146);
            CanProcessSalescheckBox.Margin = new Padding(0, 2, 10, 2);
            CanProcessSalescheckBox.Name = "CanProcessSalescheckBox";
            CanProcessSalescheckBox.Size = new Size(104, 20);
            CanProcessSalescheckBox.TabIndex = 12;
            CanProcessSalescheckBox.Text = "Process Sales";
            CanProcessSalescheckBox.UseVisualStyleBackColor = true;
            // 
            // CanProcessReturnscheckBox
            // 
            CanProcessReturnscheckBox.AutoSize = true;
            CanProcessReturnscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanProcessReturnscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanProcessReturnscheckBox.Location = new Point(180, 146);
            CanProcessReturnscheckBox.Margin = new Padding(0, 2, 4, 2);
            CanProcessReturnscheckBox.Name = "CanProcessReturnscheckBox";
            CanProcessReturnscheckBox.Size = new Size(119, 20);
            CanProcessReturnscheckBox.TabIndex = 13;
            CanProcessReturnscheckBox.Text = "Process Returns";
            CanProcessReturnscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanApplyDiscountscheckBox
            // 
            CanApplyDiscountscheckBox.AutoSize = true;
            CanApplyDiscountscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanApplyDiscountscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanApplyDiscountscheckBox.Location = new Point(0, 170);
            CanApplyDiscountscheckBox.Margin = new Padding(0, 2, 10, 2);
            CanApplyDiscountscheckBox.Name = "CanApplyDiscountscheckBox";
            CanApplyDiscountscheckBox.Size = new Size(120, 20);
            CanApplyDiscountscheckBox.TabIndex = 14;
            CanApplyDiscountscheckBox.Text = "Apply Discounts";
            CanApplyDiscountscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanVoidTransactionscheckBox
            // 
            CanVoidTransactionscheckBox.AutoSize = true;
            CanVoidTransactionscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanVoidTransactionscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanVoidTransactionscheckBox.Location = new Point(180, 170);
            CanVoidTransactionscheckBox.Margin = new Padding(0, 2, 4, 2);
            CanVoidTransactionscheckBox.Name = "CanVoidTransactionscheckBox";
            CanVoidTransactionscheckBox.Size = new Size(127, 20);
            CanVoidTransactionscheckBox.TabIndex = 15;
            CanVoidTransactionscheckBox.Text = "Void Transactions";
            CanVoidTransactionscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanCloseRegistercheckBox
            // 
            CanCloseRegistercheckBox.AutoSize = true;
            CanCloseRegistercheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanCloseRegistercheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanCloseRegistercheckBox.Location = new Point(0, 194);
            CanCloseRegistercheckBox.Margin = new Padding(0, 2, 10, 2);
            CanCloseRegistercheckBox.Name = "CanCloseRegistercheckBox";
            CanCloseRegistercheckBox.Size = new Size(107, 20);
            CanCloseRegistercheckBox.TabIndex = 16;
            CanCloseRegistercheckBox.Text = "Close Register";
            CanCloseRegistercheckBox.UseVisualStyleBackColor = true;
            // 
            // CanViewBranchReportscheckBox
            // 
            CanViewBranchReportscheckBox.AutoSize = true;
            CanViewBranchReportscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanViewBranchReportscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanViewBranchReportscheckBox.Location = new Point(180, 194);
            CanViewBranchReportscheckBox.Margin = new Padding(0, 2, 4, 2);
            CanViewBranchReportscheckBox.Name = "CanViewBranchReportscheckBox";
            CanViewBranchReportscheckBox.Size = new Size(146, 20);
            CanViewBranchReportscheckBox.TabIndex = 17;
            CanViewBranchReportscheckBox.Text = "View Branch Reports";
            CanViewBranchReportscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanViewReportscheckBox
            // 
            CanViewReportscheckBox.AutoSize = true;
            CanViewReportscheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanViewReportscheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanViewReportscheckBox.Location = new Point(0, 218);
            CanViewReportscheckBox.Margin = new Padding(0, 2, 10, 2);
            CanViewReportscheckBox.Name = "CanViewReportscheckBox";
            CanViewReportscheckBox.Size = new Size(148, 20);
            CanViewReportscheckBox.TabIndex = 18;
            CanViewReportscheckBox.Text = "View System Reports";
            CanViewReportscheckBox.UseVisualStyleBackColor = true;
            // 
            // CanExportDatacheckBox
            // 
            CanExportDatacheckBox.AutoSize = true;
            CanExportDatacheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CanExportDatacheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            CanExportDatacheckBox.Location = new Point(180, 218);
            CanExportDatacheckBox.Margin = new Padding(0, 2, 4, 2);
            CanExportDatacheckBox.Name = "CanExportDatacheckBox";
            CanExportDatacheckBox.Size = new Size(94, 20);
            CanExportDatacheckBox.TabIndex = 19;
            CanExportDatacheckBox.Text = "Export Data";
            CanExportDatacheckBox.UseVisualStyleBackColor = true;
            // 
            // subRoleAuditInfoLabel
            // 
            subRoleAuditInfoLabel.AutoSize = true;
            subRoleFormTable.SetColumnSpan(subRoleAuditInfoLabel, 2);
            subRoleAuditInfoLabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            subRoleAuditInfoLabel.ForeColor = Color.FromArgb(110, 120, 135);
            subRoleAuditInfoLabel.Location = new Point(4, 465);
            subRoleAuditInfoLabel.Margin = new Padding(4, 12, 4, 2);
            subRoleAuditInfoLabel.Name = "subRoleAuditInfoLabel";
            subRoleAuditInfoLabel.Size = new Size(0, 15);
            subRoleAuditInfoLabel.TabIndex = 8;
            // 
            // subRoleButtonsPanel
            // 
            subRoleButtonsPanel.BackColor = Color.White;
            subRoleButtonsPanel.ColumnCount = 1;
            subRoleButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subRoleButtonsPanel.Controls.Add(subRoleButtonsFlowPanel, 0, 0);
            subRoleButtonsPanel.Dock = DockStyle.Bottom;
            subRoleButtonsPanel.Location = new Point(0, 612);
            subRoleButtonsPanel.Name = "subRoleButtonsPanel";
            subRoleButtonsPanel.RowCount = 1;
            subRoleButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subRoleButtonsPanel.Size = new Size(577, 58);
            subRoleButtonsPanel.TabIndex = 1;
            // 
            // subRoleButtonsFlowPanel
            // 
            subRoleButtonsFlowPanel.Anchor = AnchorStyles.None;
            subRoleButtonsFlowPanel.AutoSize = true;
            subRoleButtonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleButtonsFlowPanel.Controls.Add(UpdateSubRolebutton);
            subRoleButtonsFlowPanel.Controls.Add(DeleteSubRolebutton);
            subRoleButtonsFlowPanel.Controls.Add(ClearSubRolebutton);
            subRoleButtonsFlowPanel.Location = new Point(62, 8);
            subRoleButtonsFlowPanel.Name = "subRoleButtonsFlowPanel";
            subRoleButtonsFlowPanel.Size = new Size(452, 42);
            subRoleButtonsFlowPanel.TabIndex = 0;
            // 
            // UpdateSubRolebutton
            // 
            UpdateSubRolebutton.BackColor = Color.RoyalBlue;
            UpdateSubRolebutton.Cursor = Cursors.Hand;
            UpdateSubRolebutton.FlatAppearance.BorderSize = 0;
            UpdateSubRolebutton.FlatStyle = FlatStyle.Flat;
            UpdateSubRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            UpdateSubRolebutton.ForeColor = Color.White;
            UpdateSubRolebutton.Location = new Point(6, 4);
            UpdateSubRolebutton.Margin = new Padding(6, 4, 6, 4);
            UpdateSubRolebutton.Name = "UpdateSubRolebutton";
            UpdateSubRolebutton.Size = new Size(156, 34);
            UpdateSubRolebutton.TabIndex = 7;
            UpdateSubRolebutton.Text = "Update Sub-Role";
            UpdateSubRolebutton.UseVisualStyleBackColor = false;
            UpdateSubRolebutton.Click += UpdateSubRolebutton_Click;
            // 
            // DeleteSubRolebutton
            // 
            DeleteSubRolebutton.BackColor = Color.Crimson;
            DeleteSubRolebutton.Cursor = Cursors.Hand;
            DeleteSubRolebutton.FlatAppearance.BorderSize = 0;
            DeleteSubRolebutton.FlatStyle = FlatStyle.Flat;
            DeleteSubRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            DeleteSubRolebutton.ForeColor = Color.White;
            DeleteSubRolebutton.Location = new Point(174, 4);
            DeleteSubRolebutton.Margin = new Padding(6, 4, 6, 4);
            DeleteSubRolebutton.Name = "DeleteSubRolebutton";
            DeleteSubRolebutton.Size = new Size(150, 34);
            DeleteSubRolebutton.TabIndex = 8;
            DeleteSubRolebutton.Text = "Delete Sub-Role";
            DeleteSubRolebutton.UseVisualStyleBackColor = false;
            DeleteSubRolebutton.Click += DeleteSubRolebutton_Click;
            // 
            // ClearSubRolebutton
            // 
            ClearSubRolebutton.BackColor = Color.DarkGoldenrod;
            ClearSubRolebutton.Cursor = Cursors.Hand;
            ClearSubRolebutton.FlatAppearance.BorderSize = 0;
            ClearSubRolebutton.FlatStyle = FlatStyle.Flat;
            ClearSubRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            ClearSubRolebutton.ForeColor = Color.White;
            ClearSubRolebutton.Location = new Point(336, 4);
            ClearSubRolebutton.Margin = new Padding(6, 4, 6, 4);
            ClearSubRolebutton.Name = "ClearSubRolebutton";
            ClearSubRolebutton.Size = new Size(110, 34);
            ClearSubRolebutton.TabIndex = 9;
            ClearSubRolebutton.Text = "Clear";
            ClearSubRolebutton.UseVisualStyleBackColor = false;
            ClearSubRolebutton.Click += ClearSubRolebutton_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.FromArgb(240, 243, 248);
            rightPanel.Controls.Add(rightCardPanel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(8, 14, 14, 14);
            rightPanel.Size = new Size(842, 706);
            rightPanel.TabIndex = 0;
            // 
            // rightCardPanel
            // 
            rightCardPanel.BackColor = Color.White;
            rightCardPanel.BorderStyle = BorderStyle.FixedSingle;
            rightCardPanel.Controls.Add(gridsSplitContainer);
            rightCardPanel.Controls.Add(topSearchPanel);
            rightCardPanel.Dock = DockStyle.Fill;
            rightCardPanel.Location = new Point(8, 14);
            rightCardPanel.Name = "rightCardPanel";
            rightCardPanel.Padding = new Padding(12);
            rightCardPanel.Size = new Size(820, 678);
            rightCardPanel.TabIndex = 0;
            // 
            // gridsSplitContainer
            // 
            gridsSplitContainer.Dock = DockStyle.Fill;
            gridsSplitContainer.Location = new Point(12, 62);
            gridsSplitContainer.Name = "gridsSplitContainer";
            gridsSplitContainer.Orientation = Orientation.Horizontal;
            // 
            // gridsSplitContainer.Panel1
            // 
            gridsSplitContainer.Panel1.Controls.Add(rolesDataGridView);
            gridsSplitContainer.Panel1.Controls.Add(rolesGridHeaderPanel);
            gridsSplitContainer.Panel1MinSize = 150;
            // 
            // gridsSplitContainer.Panel2
            // 
            gridsSplitContainer.Panel2.Controls.Add(subRolesDataGridView);
            gridsSplitContainer.Panel2.Controls.Add(subRolesDirectoryLabel);
            gridsSplitContainer.Panel2MinSize = 180;
            gridsSplitContainer.Size = new Size(794, 602);
            gridsSplitContainer.SplitterDistance = 260;
            gridsSplitContainer.SplitterWidth = 8;
            gridsSplitContainer.TabIndex = 1;
            // 
            // rolesDataGridView
            // 
            rolesDataGridView.AllowUserToAddRows = false;
            rolesDataGridView.AllowUserToDeleteRows = false;
            rolesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            rolesDataGridView.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            rolesDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            rolesDataGridView.ColumnHeadersHeight = 34;
            rolesDataGridView.Dock = DockStyle.Fill;
            rolesDataGridView.EnableHeadersVisualStyles = false;
            rolesDataGridView.Location = new Point(0, 30);
            rolesDataGridView.MultiSelect = false;
            rolesDataGridView.Name = "rolesDataGridView";
            rolesDataGridView.ReadOnly = true;
            rolesDataGridView.RowHeadersWidth = 28;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 11F);
            rolesDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
            rolesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            rolesDataGridView.Size = new Size(794, 230);
            rolesDataGridView.TabIndex = 1;
            rolesDataGridView.CellClick += rolesDataGridView_CellClick;
            rolesDataGridView.SelectionChanged += rolesDataGridView_SelectionChanged;
            // 
            // rolesGridHeaderPanel
            // 
            rolesGridHeaderPanel.ColumnCount = 2;
            rolesGridHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rolesGridHeaderPanel.ColumnStyles.Add(new ColumnStyle());
            rolesGridHeaderPanel.Controls.Add(rolesDirectoryLabel, 0, 0);
            rolesGridHeaderPanel.Controls.Add(filterBySelectedRolecheckBox, 1, 0);
            rolesGridHeaderPanel.Dock = DockStyle.Top;
            rolesGridHeaderPanel.Location = new Point(0, 0);
            rolesGridHeaderPanel.Name = "rolesGridHeaderPanel";
            rolesGridHeaderPanel.RowCount = 1;
            rolesGridHeaderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rolesGridHeaderPanel.Size = new Size(794, 30);
            rolesGridHeaderPanel.TabIndex = 0;
            // 
            // rolesDirectoryLabel
            // 
            rolesDirectoryLabel.Anchor = AnchorStyles.Left;
            rolesDirectoryLabel.AutoSize = true;
            rolesDirectoryLabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rolesDirectoryLabel.ForeColor = Color.FromArgb(20, 28, 44);
            rolesDirectoryLabel.Location = new Point(3, 5);
            rolesDirectoryLabel.Name = "rolesDirectoryLabel";
            rolesDirectoryLabel.Size = new Size(116, 19);
            rolesDirectoryLabel.TabIndex = 0;
            rolesDirectoryLabel.Text = "Roles Directory";
            // 
            // filterBySelectedRolecheckBox
            // 
            filterBySelectedRolecheckBox.Anchor = AnchorStyles.Right;
            filterBySelectedRolecheckBox.AutoSize = true;
            filterBySelectedRolecheckBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filterBySelectedRolecheckBox.ForeColor = Color.FromArgb(40, 48, 60);
            filterBySelectedRolecheckBox.Location = new Point(576, 5);
            filterBySelectedRolecheckBox.Name = "filterBySelectedRolecheckBox";
            filterBySelectedRolecheckBox.Size = new Size(215, 20);
            filterBySelectedRolecheckBox.TabIndex = 1;
            filterBySelectedRolecheckBox.Text = "Filter Sub-Roles by Selected Role";
            filterBySelectedRolecheckBox.UseVisualStyleBackColor = true;
            filterBySelectedRolecheckBox.CheckedChanged += filterBySelectedRolecheckBox_CheckedChanged;
            // 
            // subRolesDataGridView
            // 
            subRolesDataGridView.AllowUserToAddRows = false;
            subRolesDataGridView.AllowUserToDeleteRows = false;
            subRolesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            subRolesDataGridView.BackgroundColor = Color.White;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle3.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            subRolesDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            subRolesDataGridView.ColumnHeadersHeight = 34;
            subRolesDataGridView.Dock = DockStyle.Fill;
            subRolesDataGridView.EnableHeadersVisualStyles = false;
            subRolesDataGridView.Location = new Point(0, 28);
            subRolesDataGridView.MultiSelect = false;
            subRolesDataGridView.Name = "subRolesDataGridView";
            subRolesDataGridView.ReadOnly = true;
            subRolesDataGridView.RowHeadersWidth = 28;
            dataGridViewCellStyle4.Font = new Font("Times New Roman", 11F);
            subRolesDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            subRolesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            subRolesDataGridView.Size = new Size(794, 306);
            subRolesDataGridView.TabIndex = 1;
            subRolesDataGridView.CellClick += subRolesDataGridView_CellClick;
            subRolesDataGridView.SelectionChanged += subRolesDataGridView_SelectionChanged;
            // 
            // subRolesDirectoryLabel
            // 
            subRolesDirectoryLabel.Dock = DockStyle.Top;
            subRolesDirectoryLabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            subRolesDirectoryLabel.ForeColor = Color.FromArgb(20, 28, 44);
            subRolesDirectoryLabel.Location = new Point(0, 0);
            subRolesDirectoryLabel.Name = "subRolesDirectoryLabel";
            subRolesDirectoryLabel.Size = new Size(794, 28);
            subRolesDirectoryLabel.TabIndex = 0;
            subRolesDirectoryLabel.Text = "Sub-Roles Directory";
            subRolesDirectoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // topSearchPanel
            // 
            topSearchPanel.ColumnCount = 5;
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.Controls.Add(searchLabel, 0, 0);
            topSearchPanel.Controls.Add(searchTextBox, 1, 0);
            topSearchPanel.Controls.Add(searchButton, 2, 0);
            topSearchPanel.Controls.Add(refreshButton, 3, 0);
            topSearchPanel.Controls.Add(addNewButton, 4, 0);
            topSearchPanel.Dock = DockStyle.Top;
            topSearchPanel.Location = new Point(12, 12);
            topSearchPanel.Margin = new Padding(0, 0, 0, 10);
            topSearchPanel.Name = "topSearchPanel";
            topSearchPanel.Padding = new Padding(0, 0, 0, 10);
            topSearchPanel.RowCount = 1;
            topSearchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topSearchPanel.Size = new Size(794, 50);
            topSearchPanel.TabIndex = 0;
            // 
            // searchLabel
            // 
            searchLabel.Anchor = AnchorStyles.Left;
            searchLabel.AutoSize = true;
            searchLabel.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(20, 28, 44);
            searchLabel.Location = new Point(0, 10);
            searchLabel.Margin = new Padding(0, 4, 8, 4);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(64, 19);
            searchLabel.TabIndex = 0;
            searchLabel.Text = "Search :";
            // 
            // searchTextBox
            // 
            searchTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            searchTextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchTextBox.Location = new Point(76, 7);
            searchTextBox.Margin = new Padding(4, 4, 8, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search by Role ID, Role Name, Sub-Role ID, or Sub-Role Name...";
            searchTextBox.Size = new Size(400, 25);
            searchTextBox.TabIndex = 1;
            searchTextBox.TextChanged += searchTextBox_TextChanged;
            searchTextBox.KeyDown += searchTextBox_KeyDown;
            // 
            // searchButton
            // 
            searchButton.Anchor = AnchorStyles.None;
            searchButton.BackColor = Color.DarkCyan;
            searchButton.Cursor = Cursors.Hand;
            searchButton.FlatAppearance.BorderSize = 0;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            searchButton.ForeColor = Color.White;
            searchButton.Location = new Point(488, 4);
            searchButton.Margin = new Padding(4, 2, 4, 2);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(92, 32);
            searchButton.TabIndex = 2;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.Anchor = AnchorStyles.None;
            refreshButton.BackColor = Color.DimGray;
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.FlatAppearance.BorderSize = 0;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            refreshButton.ForeColor = Color.White;
            refreshButton.Location = new Point(588, 4);
            refreshButton.Margin = new Padding(4, 2, 4, 2);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(92, 32);
            refreshButton.TabIndex = 3;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;
            // 
            // addNewButton
            // 
            addNewButton.Anchor = AnchorStyles.None;
            addNewButton.BackColor = Color.FromArgb(95, 138, 35);
            addNewButton.Cursor = Cursors.Hand;
            addNewButton.FlatAppearance.BorderSize = 0;
            addNewButton.FlatStyle = FlatStyle.Flat;
            addNewButton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            addNewButton.ForeColor = Color.White;
            addNewButton.Location = new Point(688, 4);
            addNewButton.Margin = new Padding(4, 2, 0, 2);
            addNewButton.Name = "addNewButton";
            addNewButton.Size = new Size(106, 32);
            addNewButton.TabIndex = 4;
            addNewButton.Text = "+ Add New";
            addNewButton.UseVisualStyleBackColor = false;
            addNewButton.Click += addNewButton_Click;
            // 
            // RoleManagementGUI
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1433, 768);
            Controls.Add(rootLayoutPanel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1100, 680);
            Name = "RoleManagementGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SuperMart Pro - Role & Sub-Role Management";
            WindowState = FormWindowState.Maximized;
            Load += RoleManagementGUI_Load;
            rootLayoutPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            editorTabControl.ResumeLayout(false);
            roleTabPage.ResumeLayout(false);
            roleScrollPanel.ResumeLayout(false);
            roleScrollPanel.PerformLayout();
            roleCardPanel.ResumeLayout(false);
            roleCardPanel.PerformLayout();
            roleFormTable.ResumeLayout(false);
            roleFormTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HierarchyLevelnumericUpDown).EndInit();
            roleOptionsFlowPanel.ResumeLayout(false);
            roleOptionsFlowPanel.PerformLayout();
            roleButtonsPanel.ResumeLayout(false);
            roleButtonsPanel.PerformLayout();
            roleButtonsFlowPanel.ResumeLayout(false);
            subRoleTabPage.ResumeLayout(false);
            subRoleScrollPanel.ResumeLayout(false);
            subRoleScrollPanel.PerformLayout();
            subRoleCardPanel.ResumeLayout(false);
            subRoleCardPanel.PerformLayout();
            subRoleFormTable.ResumeLayout(false);
            subRoleFormTable.PerformLayout();
            subRoleOptionsFlowPanel.ResumeLayout(false);
            subRoleOptionsFlowPanel.PerformLayout();
            subRolePermissionsTable.ResumeLayout(false);
            subRolePermissionsTable.PerformLayout();
            subRoleButtonsPanel.ResumeLayout(false);
            subRoleButtonsPanel.PerformLayout();
            subRoleButtonsFlowPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            rightCardPanel.ResumeLayout(false);
            gridsSplitContainer.Panel1.ResumeLayout(false);
            gridsSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridsSplitContainer).EndInit();
            gridsSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)rolesDataGridView).EndInit();
            rolesGridHeaderPanel.ResumeLayout(false);
            rolesGridHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)subRolesDataGridView).EndInit();
            topSearchPanel.ResumeLayout(false);
            topSearchPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayoutPanel;
        private Panel headerPanel;
        private Label headerTitleLabel;
        private Label headerSubtitleLabel;
        private SplitContainer mainSplitContainer;
        private TabControl editorTabControl;
        private TabPage roleTabPage;
        private Panel roleScrollPanel;
        private Panel roleCardPanel;
        private TableLayoutPanel roleFormTable;
        private Label lblSectionRole;
        private Label RoleIDlabel;
        private TextBox RoleIDtextBox;
        private Label RoleNamelabel;
        private TextBox RoleNametextBox;
        private Label RoleNameErrorlabel;
        private Label HierarchyLevellabel;
        private NumericUpDown HierarchyLevelnumericUpDown;
        private Label RoleOptionslabel;
        private FlowLayoutPanel roleOptionsFlowPanel;
        private CheckBox RoleIsActivecheckBox;
        private CheckBox RoleIsSystemcheckBox;
        private Label roleAuditInfoLabel;
        private TableLayoutPanel roleButtonsPanel;
        private FlowLayoutPanel roleButtonsFlowPanel;
        private Button UpdateRolebutton;
        private Button DeleteRolebutton;
        private Button ClearRolebutton;

        private TabPage subRoleTabPage;
        private Panel subRoleScrollPanel;
        private Panel subRoleCardPanel;
        private TableLayoutPanel subRoleFormTable;
        private Label lblSectionSubRole;
        private Label ParentRolelabel;
        private ComboBox ParentRolecomboBox;
        private Label ParentRoleErrorlabel;
        private Label SubRoleIDlabel;
        private TextBox SubRoleIDtextBox;
        private Label SubRoleNamelabel;
        private TextBox SubRoleNametextBox;
        private Label SubRoleNameErrorlabel;
        private Label SubRoleOptionslabel;
        private FlowLayoutPanel subRoleOptionsFlowPanel;
        private CheckBox SubRoleIsActivecheckBox;
        private CheckBox SubRoleIsDefaultcheckBox;
        private Label SubRolePermissionslabel;
        private TableLayoutPanel subRolePermissionsTable;
        private CheckBox CanManageUserscheckBox;
        private CheckBox CanManageRolescheckBox;
        private CheckBox CanManageBranchescheckBox;
        private CheckBox CanManageStaffcheckBox;
        private CheckBox CanManageProductscheckBox;
        private CheckBox CanManageInventorycheckBox;
        private CheckBox CanManageStockcheckBox;
        private CheckBox CanManageSupplierscheckBox;
        private CheckBox CanManageCustomerscheckBox;
        private CheckBox CanApprovePurchasescheckBox;
        private CheckBox CanManageExpensescheckBox;
        private CheckBox CanApproveExpensescheckBox;
        private CheckBox CanProcessSalescheckBox;
        private CheckBox CanProcessReturnscheckBox;
        private CheckBox CanApplyDiscountscheckBox;
        private CheckBox CanVoidTransactionscheckBox;
        private CheckBox CanCloseRegistercheckBox;
        private CheckBox CanViewBranchReportscheckBox;
        private CheckBox CanViewReportscheckBox;
        private CheckBox CanExportDatacheckBox;
        private Label subRoleAuditInfoLabel;
        private TableLayoutPanel subRoleButtonsPanel;
        private FlowLayoutPanel subRoleButtonsFlowPanel;
        private Button UpdateSubRolebutton;
        private Button DeleteSubRolebutton;
        private Button ClearSubRolebutton;

        private Panel rightPanel;
        private Panel rightCardPanel;
        private TableLayoutPanel topSearchPanel;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Button searchButton;
        private Button refreshButton;
        private Button addNewButton;
        private SplitContainer gridsSplitContainer;
        private TableLayoutPanel rolesGridHeaderPanel;
        private Label rolesDirectoryLabel;
        private CheckBox filterBySelectedRolecheckBox;
        private DataGridView rolesDataGridView;
        private Label subRolesDirectoryLabel;
        private DataGridView subRolesDataGridView;
    }
}
