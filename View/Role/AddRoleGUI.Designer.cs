namespace SuperMart_Pro.View.Role
{
    partial class AddRoleGUI
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            rootLayoutPanel = new TableLayoutPanel();
            headerPanel = new Panel();
            headerTitleLabel = new Label();
            mainScrollPanel = new Panel();
            formCardPanel = new Panel();
            cardStackLayoutPanel = new TableLayoutPanel();
            contentLayoutPanel = new TableLayoutPanel();
            leftColumnTable = new TableLayoutPanel();
            lblSectionRole = new Label();
            RoleIDlabel = new Label();
            RoleIDtextBox = new TextBox();
            RoleIDErrorlabel = new Label();
            RoleNamelabel = new Label();
            RoleNametextBox = new TextBox();
            RoleNameErrorlabel = new Label();
            HierarchyLevellabel = new Label();
            HierarchyLevelnumericUpDown = new NumericUpDown();
            RoleOptionslabel = new Label();
            roleOptionsFlowPanel = new FlowLayoutPanel();
            RoleIsActivecheckBox = new CheckBox();
            RoleIsSystemcheckBox = new CheckBox();
            roleButtonsFlowPanel = new FlowLayoutPanel();
            SaveRolebutton = new Button();
            ClearRolebutton = new Button();
            rightColumnTable = new TableLayoutPanel();
            lblSectionSubRole = new Label();
            ParentRolelabel = new Label();
            ParentRolecomboBox = new ComboBox();
            ParentRoleErrorlabel = new Label();
            SubRoleIDlabel = new Label();
            SubRoleIDtextBox = new TextBox();
            SubRoleIDErrorlabel = new Label();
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
            subRoleButtonsFlowPanel = new FlowLayoutPanel();
            SaveSubRolebutton = new Button();
            ClearSubRolebutton = new Button();
            previewSeparatorPanel = new Panel();
            previewHeaderLabel = new Label();
            previewGridsLayoutPanel = new TableLayoutPanel();
            rolesGridPanel = new TableLayoutPanel();
            rolesGridTitleLabel = new Label();
            RolesdataGridView = new DataGridView();
            subRolesGridPanel = new TableLayoutPanel();
            subRolesGridTitleLabel = new Label();
            SubRolesdataGridView = new DataGridView();
            bottomSeparatorPanel = new Panel();
            bottomButtonTable = new TableLayoutPanel();
            buttonsFlowPanel = new FlowLayoutPanel();
            Refreshbutton = new Button();
            ClearAllbutton = new Button();
            Cancelbutton = new Button();
            rootLayoutPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            mainScrollPanel.SuspendLayout();
            formCardPanel.SuspendLayout();
            cardStackLayoutPanel.SuspendLayout();
            contentLayoutPanel.SuspendLayout();
            leftColumnTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HierarchyLevelnumericUpDown).BeginInit();
            roleOptionsFlowPanel.SuspendLayout();
            roleButtonsFlowPanel.SuspendLayout();
            rightColumnTable.SuspendLayout();
            subRoleOptionsFlowPanel.SuspendLayout();
            subRolePermissionsTable.SuspendLayout();
            subRoleButtonsFlowPanel.SuspendLayout();
            previewGridsLayoutPanel.SuspendLayout();
            rolesGridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RolesdataGridView).BeginInit();
            subRolesGridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SubRolesdataGridView).BeginInit();
            bottomButtonTable.SuspendLayout();
            buttonsFlowPanel.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayoutPanel
            // 
            rootLayoutPanel.BackColor = Color.FromArgb(240, 243, 248);
            rootLayoutPanel.ColumnCount = 1;
            rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayoutPanel.Controls.Add(headerPanel, 0, 0);
            rootLayoutPanel.Controls.Add(mainScrollPanel, 0, 1);
            rootLayoutPanel.Controls.Add(bottomSeparatorPanel, 0, 2);
            rootLayoutPanel.Controls.Add(bottomButtonTable, 0, 3);
            rootLayoutPanel.Dock = DockStyle.Fill;
            rootLayoutPanel.Location = new Point(0, 0);
            rootLayoutPanel.Margin = new Padding(0);
            rootLayoutPanel.Name = "rootLayoutPanel";
            rootLayoutPanel.RowCount = 4;
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            rootLayoutPanel.Size = new Size(1373, 843);
            rootLayoutPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(20, 28, 44);
            headerPanel.Controls.Add(headerTitleLabel);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(28, 8, 28, 8);
            headerPanel.Size = new Size(1373, 64);
            headerPanel.TabIndex = 0;
            // 
            // headerTitleLabel
            // 
            headerTitleLabel.Dock = DockStyle.Fill;
            headerTitleLabel.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerTitleLabel.ForeColor = Color.White;
            headerTitleLabel.Location = new Point(28, 8);
            headerTitleLabel.Name = "headerTitleLabel";
            headerTitleLabel.Size = new Size(1317, 48);
            headerTitleLabel.TabIndex = 0;
            headerTitleLabel.Text = "Add Role & Sub-Role";
            headerTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mainScrollPanel
            // 
            mainScrollPanel.AutoScroll = true;
            mainScrollPanel.BackColor = Color.FromArgb(240, 243, 248);
            mainScrollPanel.Controls.Add(formCardPanel);
            mainScrollPanel.Dock = DockStyle.Fill;
            mainScrollPanel.Location = new Point(0, 64);
            mainScrollPanel.Margin = new Padding(0);
            mainScrollPanel.Name = "mainScrollPanel";
            mainScrollPanel.Padding = new Padding(28, 18, 28, 18);
            mainScrollPanel.Size = new Size(1373, 710);
            mainScrollPanel.TabIndex = 1;
            // 
            // formCardPanel
            // 
            formCardPanel.AutoSize = true;
            formCardPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formCardPanel.BackColor = Color.White;
            formCardPanel.BorderStyle = BorderStyle.FixedSingle;
            formCardPanel.Controls.Add(cardStackLayoutPanel);
            formCardPanel.Dock = DockStyle.Top;
            formCardPanel.Location = new Point(28, 18);
            formCardPanel.Margin = new Padding(0);
            formCardPanel.Name = "formCardPanel";
            formCardPanel.Padding = new Padding(22, 18, 22, 18);
            formCardPanel.Size = new Size(1300, 861);
            formCardPanel.TabIndex = 0;
            // 
            // cardStackLayoutPanel
            // 
            cardStackLayoutPanel.AutoSize = true;
            cardStackLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStackLayoutPanel.ColumnCount = 1;
            cardStackLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStackLayoutPanel.Controls.Add(contentLayoutPanel, 0, 0);
            cardStackLayoutPanel.Controls.Add(previewSeparatorPanel, 0, 1);
            cardStackLayoutPanel.Controls.Add(previewHeaderLabel, 0, 2);
            cardStackLayoutPanel.Controls.Add(previewGridsLayoutPanel, 0, 3);
            cardStackLayoutPanel.Dock = DockStyle.Top;
            cardStackLayoutPanel.Location = new Point(22, 18);
            cardStackLayoutPanel.Margin = new Padding(0);
            cardStackLayoutPanel.Name = "cardStackLayoutPanel";
            cardStackLayoutPanel.RowCount = 4;
            cardStackLayoutPanel.RowStyles.Add(new RowStyle());
            cardStackLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            cardStackLayoutPanel.RowStyles.Add(new RowStyle());
            cardStackLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            cardStackLayoutPanel.Size = new Size(1254, 823);
            cardStackLayoutPanel.TabIndex = 0;
            // 
            // contentLayoutPanel
            // 
            contentLayoutPanel.AutoSize = true;
            contentLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentLayoutPanel.ColumnCount = 2;
            contentLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayoutPanel.Controls.Add(leftColumnTable, 0, 0);
            contentLayoutPanel.Controls.Add(rightColumnTable, 1, 0);
            contentLayoutPanel.Dock = DockStyle.Top;
            contentLayoutPanel.Location = new Point(0, 0);
            contentLayoutPanel.Margin = new Padding(0);
            contentLayoutPanel.Name = "contentLayoutPanel";
            contentLayoutPanel.RowCount = 1;
            contentLayoutPanel.RowStyles.Add(new RowStyle());
            contentLayoutPanel.Size = new Size(1254, 526);
            contentLayoutPanel.TabIndex = 0;
            // 
            // leftColumnTable
            // 
            leftColumnTable.AutoSize = true;
            leftColumnTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            leftColumnTable.ColumnCount = 2;
            leftColumnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            leftColumnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftColumnTable.Controls.Add(lblSectionRole, 0, 0);
            leftColumnTable.Controls.Add(RoleIDlabel, 0, 1);
            leftColumnTable.Controls.Add(RoleIDtextBox, 1, 1);
            leftColumnTable.Controls.Add(RoleIDErrorlabel, 1, 2);
            leftColumnTable.Controls.Add(RoleNamelabel, 0, 3);
            leftColumnTable.Controls.Add(RoleNametextBox, 1, 3);
            leftColumnTable.Controls.Add(RoleNameErrorlabel, 1, 4);
            leftColumnTable.Controls.Add(HierarchyLevellabel, 0, 5);
            leftColumnTable.Controls.Add(HierarchyLevelnumericUpDown, 1, 5);
            leftColumnTable.Controls.Add(RoleOptionslabel, 0, 6);
            leftColumnTable.Controls.Add(roleOptionsFlowPanel, 1, 6);
            leftColumnTable.Controls.Add(roleButtonsFlowPanel, 1, 7);
            leftColumnTable.Dock = DockStyle.Top;
            leftColumnTable.Location = new Point(0, 0);
            leftColumnTable.Margin = new Padding(0, 0, 18, 0);
            leftColumnTable.Name = "leftColumnTable";
            leftColumnTable.RowCount = 8;
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.RowStyles.Add(new RowStyle());
            leftColumnTable.Size = new Size(609, 336);
            leftColumnTable.TabIndex = 0;
            // 
            // lblSectionRole
            // 
            lblSectionRole.AutoSize = true;
            leftColumnTable.SetColumnSpan(lblSectionRole, 2);
            lblSectionRole.Font = new Font("Times New Roman", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionRole.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionRole.Location = new Point(4, 2);
            lblSectionRole.Margin = new Padding(4, 2, 4, 8);
            lblSectionRole.Name = "lblSectionRole";
            lblSectionRole.Size = new Size(114, 19);
            lblSectionRole.TabIndex = 0;
            lblSectionRole.Text = "Add New Role";
            // 
            // RoleIDlabel
            // 
            RoleIDlabel.Anchor = AnchorStyles.Right;
            RoleIDlabel.AutoSize = true;
            RoleIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleIDlabel.Location = new Point(76, 37);
            RoleIDlabel.Margin = new Padding(2, 6, 8, 4);
            RoleIDlabel.Name = "RoleIDlabel";
            RoleIDlabel.Size = new Size(76, 19);
            RoleIDlabel.TabIndex = 1;
            RoleIDlabel.Text = "Role ID * :";
            // 
            // RoleIDtextBox
            // 
            RoleIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            RoleIDtextBox.CharacterCasing = CharacterCasing.Upper;
            RoleIDtextBox.Dock = DockStyle.Fill;
            RoleIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleIDtextBox.Location = new Point(164, 34);
            RoleIDtextBox.Margin = new Padding(4, 5, 4, 3);
            RoleIDtextBox.MaxLength = 50;
            RoleIDtextBox.Name = "RoleIDtextBox";
            RoleIDtextBox.PlaceholderText = "6-digit ID, e.g., 482915";
            RoleIDtextBox.Size = new Size(441, 25);
            RoleIDtextBox.TabIndex = 1;
            // 
            // RoleIDErrorlabel
            // 
            RoleIDErrorlabel.AutoSize = true;
            RoleIDErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RoleIDErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            RoleIDErrorlabel.Location = new Point(164, 62);
            RoleIDErrorlabel.Margin = new Padding(4, 0, 4, 4);
            RoleIDErrorlabel.Name = "RoleIDErrorlabel";
            RoleIDErrorlabel.Size = new Size(0, 15);
            RoleIDErrorlabel.TabIndex = 2;
            RoleIDErrorlabel.Visible = false;
            // 
            // RoleNamelabel
            // 
            RoleNamelabel.Anchor = AnchorStyles.Right;
            RoleNamelabel.AutoSize = true;
            RoleNamelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleNamelabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleNamelabel.Location = new Point(55, 89);
            RoleNamelabel.Margin = new Padding(2, 6, 8, 4);
            RoleNamelabel.Name = "RoleNamelabel";
            RoleNamelabel.Size = new Size(97, 19);
            RoleNamelabel.TabIndex = 3;
            RoleNamelabel.Text = "Role Name * :";
            // 
            // RoleNametextBox
            // 
            RoleNametextBox.BorderStyle = BorderStyle.FixedSingle;
            RoleNametextBox.Dock = DockStyle.Fill;
            RoleNametextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleNametextBox.Location = new Point(164, 86);
            RoleNametextBox.Margin = new Padding(4, 5, 4, 3);
            RoleNametextBox.MaxLength = 50;
            RoleNametextBox.Name = "RoleNametextBox";
            RoleNametextBox.PlaceholderText = "e.g., Supervisor";
            RoleNametextBox.Size = new Size(441, 25);
            RoleNametextBox.TabIndex = 2;
            // 
            // RoleNameErrorlabel
            // 
            RoleNameErrorlabel.AutoSize = true;
            RoleNameErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RoleNameErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            RoleNameErrorlabel.Location = new Point(164, 114);
            RoleNameErrorlabel.Margin = new Padding(4, 0, 4, 4);
            RoleNameErrorlabel.Name = "RoleNameErrorlabel";
            RoleNameErrorlabel.Size = new Size(0, 15);
            RoleNameErrorlabel.TabIndex = 4;
            RoleNameErrorlabel.Visible = false;
            // 
            // HierarchyLevellabel
            // 
            HierarchyLevellabel.Anchor = AnchorStyles.Right;
            HierarchyLevellabel.AutoSize = true;
            HierarchyLevellabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HierarchyLevellabel.ForeColor = Color.FromArgb(40, 48, 60);
            HierarchyLevellabel.Location = new Point(28, 142);
            HierarchyLevellabel.Margin = new Padding(2, 6, 8, 4);
            HierarchyLevellabel.Name = "HierarchyLevellabel";
            HierarchyLevellabel.Size = new Size(124, 19);
            HierarchyLevellabel.TabIndex = 5;
            HierarchyLevellabel.Text = "Hierarchy Level * :";
            // 
            // HierarchyLevelnumericUpDown
            // 
            HierarchyLevelnumericUpDown.Dock = DockStyle.Fill;
            HierarchyLevelnumericUpDown.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HierarchyLevelnumericUpDown.Location = new Point(164, 138);
            HierarchyLevelnumericUpDown.Margin = new Padding(4, 5, 4, 5);
            HierarchyLevelnumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            HierarchyLevelnumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            HierarchyLevelnumericUpDown.Name = "HierarchyLevelnumericUpDown";
            HierarchyLevelnumericUpDown.Size = new Size(441, 25);
            HierarchyLevelnumericUpDown.TabIndex = 3;
            HierarchyLevelnumericUpDown.Value = new decimal(new int[] { 4, 0, 0, 0 });
            HierarchyLevelnumericUpDown.ValueChanged += HierarchyLevelnumericUpDown_ValueChanged;
            // 
            // RoleOptionslabel
            // 
            RoleOptionslabel.Anchor = AnchorStyles.Right;
            RoleOptionslabel.AutoSize = true;
            RoleOptionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleOptionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            RoleOptionslabel.Location = new Point(59, 179);
            RoleOptionslabel.Margin = new Padding(2, 6, 8, 4);
            RoleOptionslabel.Name = "RoleOptionslabel";
            RoleOptionslabel.Size = new Size(93, 19);
            RoleOptionslabel.TabIndex = 6;
            RoleOptionslabel.Text = "Status & Flags :";
            // 
            // roleOptionsFlowPanel
            // 
            roleOptionsFlowPanel.AutoSize = true;
            roleOptionsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleOptionsFlowPanel.Controls.Add(RoleIsActivecheckBox);
            roleOptionsFlowPanel.Controls.Add(RoleIsSystemcheckBox);
            roleOptionsFlowPanel.Dock = DockStyle.Fill;
            roleOptionsFlowPanel.Location = new Point(164, 172);
            roleOptionsFlowPanel.Margin = new Padding(4);
            roleOptionsFlowPanel.Name = "roleOptionsFlowPanel";
            roleOptionsFlowPanel.Size = new Size(441, 31);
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
            // roleButtonsFlowPanel
            // 
            roleButtonsFlowPanel.AutoSize = true;
            roleButtonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roleButtonsFlowPanel.Controls.Add(SaveRolebutton);
            roleButtonsFlowPanel.Controls.Add(ClearRolebutton);
            roleButtonsFlowPanel.Dock = DockStyle.Fill;
            roleButtonsFlowPanel.Location = new Point(164, 217);
            roleButtonsFlowPanel.Margin = new Padding(4, 10, 4, 4);
            roleButtonsFlowPanel.Name = "roleButtonsFlowPanel";
            roleButtonsFlowPanel.Size = new Size(441, 115);
            roleButtonsFlowPanel.TabIndex = 6;
            // 
            // SaveRolebutton
            // 
            SaveRolebutton.BackColor = Color.FromArgb(95, 138, 35);
            SaveRolebutton.Cursor = Cursors.Hand;
            SaveRolebutton.FlatAppearance.BorderSize = 0;
            SaveRolebutton.FlatStyle = FlatStyle.Flat;
            SaveRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveRolebutton.ForeColor = Color.White;
            SaveRolebutton.Location = new Point(0, 2);
            SaveRolebutton.Margin = new Padding(0, 2, 10, 2);
            SaveRolebutton.Name = "SaveRolebutton";
            SaveRolebutton.Size = new Size(138, 38);
            SaveRolebutton.TabIndex = 6;
            SaveRolebutton.Text = "Save Role";
            SaveRolebutton.UseVisualStyleBackColor = false;
            SaveRolebutton.Click += SaveRolebutton_Click;
            // 
            // ClearRolebutton
            // 
            ClearRolebutton.BackColor = Color.FromArgb(210, 180, 140);
            ClearRolebutton.Cursor = Cursors.Hand;
            ClearRolebutton.FlatAppearance.BorderSize = 0;
            ClearRolebutton.FlatStyle = FlatStyle.Flat;
            ClearRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClearRolebutton.ForeColor = Color.FromArgb(30, 30, 30);
            ClearRolebutton.Location = new Point(148, 2);
            ClearRolebutton.Margin = new Padding(0, 2, 10, 2);
            ClearRolebutton.Name = "ClearRolebutton";
            ClearRolebutton.Size = new Size(118, 38);
            ClearRolebutton.TabIndex = 7;
            ClearRolebutton.Text = "Clear Role";
            ClearRolebutton.UseVisualStyleBackColor = false;
            ClearRolebutton.Click += ClearRolebutton_Click;
            // 
            // rightColumnTable
            // 
            rightColumnTable.AutoSize = true;
            rightColumnTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rightColumnTable.ColumnCount = 2;
            rightColumnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            rightColumnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rightColumnTable.Controls.Add(lblSectionSubRole, 0, 0);
            rightColumnTable.Controls.Add(ParentRolelabel, 0, 1);
            rightColumnTable.Controls.Add(ParentRolecomboBox, 1, 1);
            rightColumnTable.Controls.Add(ParentRoleErrorlabel, 1, 2);
            rightColumnTable.Controls.Add(SubRoleIDlabel, 0, 3);
            rightColumnTable.Controls.Add(SubRoleIDtextBox, 1, 3);
            rightColumnTable.Controls.Add(SubRoleIDErrorlabel, 1, 4);
            rightColumnTable.Controls.Add(SubRoleNamelabel, 0, 5);
            rightColumnTable.Controls.Add(SubRoleNametextBox, 1, 5);
            rightColumnTable.Controls.Add(SubRoleNameErrorlabel, 1, 6);
            rightColumnTable.Controls.Add(SubRoleOptionslabel, 0, 7);
            rightColumnTable.Controls.Add(subRoleOptionsFlowPanel, 1, 7);
            rightColumnTable.Controls.Add(SubRolePermissionslabel, 0, 8);
            rightColumnTable.Controls.Add(subRolePermissionsTable, 1, 8);
            rightColumnTable.Controls.Add(subRoleButtonsFlowPanel, 1, 9);
            rightColumnTable.Dock = DockStyle.Top;
            rightColumnTable.Location = new Point(645, 0);
            rightColumnTable.Margin = new Padding(18, 0, 0, 0);
            rightColumnTable.Name = "rightColumnTable";
            rightColumnTable.RowCount = 10;
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.RowStyles.Add(new RowStyle());
            rightColumnTable.Size = new Size(609, 526);
            rightColumnTable.TabIndex = 1;
            // 
            // lblSectionSubRole
            // 
            lblSectionSubRole.AutoSize = true;
            rightColumnTable.SetColumnSpan(lblSectionSubRole, 2);
            lblSectionSubRole.Font = new Font("Times New Roman", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionSubRole.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionSubRole.Location = new Point(4, 2);
            lblSectionSubRole.Margin = new Padding(4, 2, 4, 8);
            lblSectionSubRole.Name = "lblSectionSubRole";
            lblSectionSubRole.Size = new Size(147, 19);
            lblSectionSubRole.TabIndex = 0;
            lblSectionSubRole.Text = "Add New Sub-Role";
            // 
            // ParentRolelabel
            // 
            ParentRolelabel.Anchor = AnchorStyles.Right;
            ParentRolelabel.AutoSize = true;
            ParentRolelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentRolelabel.ForeColor = Color.FromArgb(40, 48, 60);
            ParentRolelabel.Location = new Point(53, 36);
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
            ParentRolecomboBox.Location = new Point(164, 34);
            ParentRolecomboBox.Margin = new Padding(4, 5, 4, 3);
            ParentRolecomboBox.Name = "ParentRolecomboBox";
            ParentRolecomboBox.Size = new Size(441, 25);
            ParentRolecomboBox.TabIndex = 8;
            ParentRolecomboBox.SelectedIndexChanged += ParentRolecomboBox_SelectedIndexChanged;
            // 
            // ParentRoleErrorlabel
            // 
            ParentRoleErrorlabel.AutoSize = true;
            ParentRoleErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            ParentRoleErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            ParentRoleErrorlabel.Location = new Point(164, 60);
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
            SubRoleIDlabel.Location = new Point(46, 87);
            SubRoleIDlabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleIDlabel.Name = "SubRoleIDlabel";
            SubRoleIDlabel.Size = new Size(106, 19);
            SubRoleIDlabel.TabIndex = 3;
            SubRoleIDlabel.Text = "Sub-Role ID * :";
            // 
            // SubRoleIDtextBox
            // 
            SubRoleIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            SubRoleIDtextBox.CharacterCasing = CharacterCasing.Upper;
            SubRoleIDtextBox.Dock = DockStyle.Fill;
            SubRoleIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleIDtextBox.Location = new Point(164, 84);
            SubRoleIDtextBox.Margin = new Padding(4, 5, 4, 3);
            SubRoleIDtextBox.MaxLength = 50;
            SubRoleIDtextBox.Name = "SubRoleIDtextBox";
            SubRoleIDtextBox.PlaceholderText = "6-digit ID, e.g., 739104";
            SubRoleIDtextBox.Size = new Size(441, 25);
            SubRoleIDtextBox.TabIndex = 9;
            // 
            // SubRoleIDErrorlabel
            // 
            SubRoleIDErrorlabel.AutoSize = true;
            SubRoleIDErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            SubRoleIDErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            SubRoleIDErrorlabel.Location = new Point(164, 112);
            SubRoleIDErrorlabel.Margin = new Padding(4, 0, 4, 4);
            SubRoleIDErrorlabel.Name = "SubRoleIDErrorlabel";
            SubRoleIDErrorlabel.Size = new Size(0, 15);
            SubRoleIDErrorlabel.TabIndex = 4;
            SubRoleIDErrorlabel.Visible = false;
            // 
            // SubRoleNamelabel
            // 
            SubRoleNamelabel.Anchor = AnchorStyles.Right;
            SubRoleNamelabel.AutoSize = true;
            SubRoleNamelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleNamelabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleNamelabel.Location = new Point(25, 139);
            SubRoleNamelabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleNamelabel.Name = "SubRoleNamelabel";
            SubRoleNamelabel.Size = new Size(127, 19);
            SubRoleNamelabel.TabIndex = 5;
            SubRoleNamelabel.Text = "Sub-Role Name * :";
            // 
            // SubRoleNametextBox
            // 
            SubRoleNametextBox.BorderStyle = BorderStyle.FixedSingle;
            SubRoleNametextBox.Dock = DockStyle.Fill;
            SubRoleNametextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleNametextBox.Location = new Point(164, 136);
            SubRoleNametextBox.Margin = new Padding(4, 5, 4, 3);
            SubRoleNametextBox.MaxLength = 100;
            SubRoleNametextBox.Name = "SubRoleNametextBox";
            SubRoleNametextBox.PlaceholderText = "e.g., Shift Supervisor";
            SubRoleNametextBox.Size = new Size(441, 25);
            SubRoleNametextBox.TabIndex = 10;
            // 
            // SubRoleNameErrorlabel
            // 
            SubRoleNameErrorlabel.AutoSize = true;
            SubRoleNameErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            SubRoleNameErrorlabel.ForeColor = Color.FromArgb(190, 35, 35);
            SubRoleNameErrorlabel.Location = new Point(164, 164);
            SubRoleNameErrorlabel.Margin = new Padding(4, 0, 4, 4);
            SubRoleNameErrorlabel.Name = "SubRoleNameErrorlabel";
            SubRoleNameErrorlabel.Size = new Size(0, 15);
            SubRoleNameErrorlabel.TabIndex = 6;
            SubRoleNameErrorlabel.Visible = false;
            // 
            // SubRoleOptionslabel
            // 
            SubRoleOptionslabel.Anchor = AnchorStyles.Right;
            SubRoleOptionslabel.AutoSize = true;
            SubRoleOptionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRoleOptionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRoleOptionslabel.Location = new Point(59, 194);
            SubRoleOptionslabel.Margin = new Padding(2, 6, 8, 4);
            SubRoleOptionslabel.Name = "SubRoleOptionslabel";
            SubRoleOptionslabel.Size = new Size(93, 19);
            SubRoleOptionslabel.TabIndex = 7;
            SubRoleOptionslabel.Text = "Status & Flags :";
            // 
            // subRoleOptionsFlowPanel
            // 
            subRoleOptionsFlowPanel.AutoSize = true;
            subRoleOptionsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleOptionsFlowPanel.Controls.Add(SubRoleIsActivecheckBox);
            subRoleOptionsFlowPanel.Controls.Add(SubRoleIsDefaultcheckBox);
            subRoleOptionsFlowPanel.Dock = DockStyle.Fill;
            subRoleOptionsFlowPanel.Location = new Point(164, 187);
            subRoleOptionsFlowPanel.Margin = new Padding(4);
            subRoleOptionsFlowPanel.Name = "subRoleOptionsFlowPanel";
            subRoleOptionsFlowPanel.Size = new Size(441, 31);
            subRoleOptionsFlowPanel.TabIndex = 11;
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
            SubRoleIsActivecheckBox.TabIndex = 11;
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
            SubRoleIsDefaultcheckBox.TabIndex = 12;
            SubRoleIsDefaultcheckBox.Text = "Default for Selected Role";
            SubRoleIsDefaultcheckBox.UseVisualStyleBackColor = true;
            // 
            // SubRolePermissionslabel
            // 
            SubRolePermissionslabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SubRolePermissionslabel.AutoSize = true;
            SubRolePermissionslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubRolePermissionslabel.ForeColor = Color.FromArgb(40, 48, 60);
            SubRolePermissionslabel.Location = new Point(65, 230);
            SubRolePermissionslabel.Margin = new Padding(2, 8, 8, 4);
            SubRolePermissionslabel.Name = "SubRolePermissionslabel";
            SubRolePermissionslabel.Size = new Size(87, 19);
            SubRolePermissionslabel.TabIndex = 8;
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
            subRolePermissionsTable.Location = new Point(164, 226);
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
            subRolePermissionsTable.Size = new Size(441, 240);
            subRolePermissionsTable.TabIndex = 13;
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
            CanManageRolescheckBox.Location = new Point(220, 2);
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
            CanManageStaffcheckBox.Location = new Point(220, 26);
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
            CanManageInventorycheckBox.Location = new Point(220, 50);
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
            CanManageSupplierscheckBox.Location = new Point(220, 74);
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
            CanApprovePurchasescheckBox.Location = new Point(220, 98);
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
            CanApproveExpensescheckBox.Location = new Point(220, 122);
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
            CanProcessReturnscheckBox.Location = new Point(220, 146);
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
            CanVoidTransactionscheckBox.Location = new Point(220, 170);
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
            CanViewBranchReportscheckBox.Location = new Point(220, 194);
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
            CanExportDatacheckBox.Location = new Point(220, 218);
            CanExportDatacheckBox.Margin = new Padding(0, 2, 4, 2);
            CanExportDatacheckBox.Name = "CanExportDatacheckBox";
            CanExportDatacheckBox.Size = new Size(94, 20);
            CanExportDatacheckBox.TabIndex = 19;
            CanExportDatacheckBox.Text = "Export Data";
            CanExportDatacheckBox.UseVisualStyleBackColor = true;
            // 
            // subRoleButtonsFlowPanel
            // 
            subRoleButtonsFlowPanel.AutoSize = true;
            subRoleButtonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subRoleButtonsFlowPanel.Controls.Add(SaveSubRolebutton);
            subRoleButtonsFlowPanel.Controls.Add(ClearSubRolebutton);
            subRoleButtonsFlowPanel.Dock = DockStyle.Fill;
            subRoleButtonsFlowPanel.Location = new Point(164, 480);
            subRoleButtonsFlowPanel.Margin = new Padding(4, 10, 4, 4);
            subRoleButtonsFlowPanel.Name = "subRoleButtonsFlowPanel";
            subRoleButtonsFlowPanel.Size = new Size(441, 42);
            subRoleButtonsFlowPanel.TabIndex = 14;
            // 
            // SaveSubRolebutton
            // 
            SaveSubRolebutton.BackColor = Color.FromArgb(95, 138, 35);
            SaveSubRolebutton.Cursor = Cursors.Hand;
            SaveSubRolebutton.FlatAppearance.BorderSize = 0;
            SaveSubRolebutton.FlatStyle = FlatStyle.Flat;
            SaveSubRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveSubRolebutton.ForeColor = Color.White;
            SaveSubRolebutton.Location = new Point(0, 2);
            SaveSubRolebutton.Margin = new Padding(0, 2, 10, 2);
            SaveSubRolebutton.Name = "SaveSubRolebutton";
            SaveSubRolebutton.Size = new Size(150, 38);
            SaveSubRolebutton.TabIndex = 14;
            SaveSubRolebutton.Text = "Save Sub-Role";
            SaveSubRolebutton.UseVisualStyleBackColor = false;
            SaveSubRolebutton.Click += SaveSubRolebutton_Click;
            // 
            // ClearSubRolebutton
            // 
            ClearSubRolebutton.BackColor = Color.FromArgb(210, 180, 140);
            ClearSubRolebutton.Cursor = Cursors.Hand;
            ClearSubRolebutton.FlatAppearance.BorderSize = 0;
            ClearSubRolebutton.FlatStyle = FlatStyle.Flat;
            ClearSubRolebutton.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClearSubRolebutton.ForeColor = Color.FromArgb(30, 30, 30);
            ClearSubRolebutton.Location = new Point(160, 2);
            ClearSubRolebutton.Margin = new Padding(0, 2, 10, 2);
            ClearSubRolebutton.Name = "ClearSubRolebutton";
            ClearSubRolebutton.Size = new Size(140, 38);
            ClearSubRolebutton.TabIndex = 15;
            ClearSubRolebutton.Text = "Clear Sub-Role";
            ClearSubRolebutton.UseVisualStyleBackColor = false;
            ClearSubRolebutton.Click += ClearSubRolebutton_Click;
            // 
            // previewSeparatorPanel
            // 
            previewSeparatorPanel.BackColor = Color.FromArgb(225, 230, 238);
            previewSeparatorPanel.Dock = DockStyle.Top;
            previewSeparatorPanel.Location = new Point(0, 536);
            previewSeparatorPanel.Margin = new Padding(0, 10, 0, 8);
            previewSeparatorPanel.Name = "previewSeparatorPanel";
            previewSeparatorPanel.Size = new Size(1254, 1);
            previewSeparatorPanel.TabIndex = 1;
            // 
            // previewHeaderLabel
            // 
            previewHeaderLabel.AutoSize = true;
            previewHeaderLabel.Font = new Font("Times New Roman", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            previewHeaderLabel.ForeColor = Color.FromArgb(20, 28, 44);
            previewHeaderLabel.Location = new Point(4, 546);
            previewHeaderLabel.Margin = new Padding(4, 0, 4, 8);
            previewHeaderLabel.Name = "previewHeaderLabel";
            previewHeaderLabel.Size = new Size(200, 19);
            previewHeaderLabel.TabIndex = 2;
            previewHeaderLabel.Text = "Existing Roles & Sub-Roles";
            // 
            // previewGridsLayoutPanel
            // 
            previewGridsLayoutPanel.ColumnCount = 2;
            previewGridsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            previewGridsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            previewGridsLayoutPanel.Controls.Add(rolesGridPanel, 0, 0);
            previewGridsLayoutPanel.Controls.Add(subRolesGridPanel, 1, 0);
            previewGridsLayoutPanel.Dock = DockStyle.Fill;
            previewGridsLayoutPanel.Location = new Point(0, 573);
            previewGridsLayoutPanel.Margin = new Padding(0);
            previewGridsLayoutPanel.Name = "previewGridsLayoutPanel";
            previewGridsLayoutPanel.RowCount = 1;
            previewGridsLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            previewGridsLayoutPanel.Size = new Size(1254, 250);
            previewGridsLayoutPanel.TabIndex = 3;
            // 
            // rolesGridPanel
            // 
            rolesGridPanel.ColumnCount = 1;
            rolesGridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rolesGridPanel.Controls.Add(rolesGridTitleLabel, 0, 0);
            rolesGridPanel.Controls.Add(RolesdataGridView, 0, 1);
            rolesGridPanel.Dock = DockStyle.Fill;
            rolesGridPanel.Location = new Point(0, 0);
            rolesGridPanel.Margin = new Padding(0, 0, 12, 0);
            rolesGridPanel.Name = "rolesGridPanel";
            rolesGridPanel.RowCount = 2;
            rolesGridPanel.RowStyles.Add(new RowStyle());
            rolesGridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rolesGridPanel.Size = new Size(552, 250);
            rolesGridPanel.TabIndex = 0;
            // 
            // rolesGridTitleLabel
            // 
            rolesGridTitleLabel.AutoSize = true;
            rolesGridTitleLabel.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rolesGridTitleLabel.ForeColor = Color.FromArgb(40, 48, 60);
            rolesGridTitleLabel.Location = new Point(2, 0);
            rolesGridTitleLabel.Margin = new Padding(2, 0, 2, 6);
            rolesGridTitleLabel.Name = "rolesGridTitleLabel";
            rolesGridTitleLabel.Size = new Size(272, 17);
            rolesGridTitleLabel.TabIndex = 0;
            rolesGridTitleLabel.Text = "Roles (click a row to select Parent Role)";
            // 
            // RolesdataGridView
            // 
            RolesdataGridView.AllowUserToAddRows = false;
            RolesdataGridView.AllowUserToDeleteRows = false;
            RolesdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            RolesdataGridView.BackgroundColor = Color.White;
            RolesdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            RolesdataGridView.Dock = DockStyle.Fill;
            RolesdataGridView.Location = new Point(3, 26);
            RolesdataGridView.MultiSelect = false;
            RolesdataGridView.Name = "RolesdataGridView";
            RolesdataGridView.ReadOnly = true;
            RolesdataGridView.RowHeadersVisible = false;
            RolesdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            RolesdataGridView.Size = new Size(546, 221);
            RolesdataGridView.TabIndex = 16;
            RolesdataGridView.CellClick += RolesdataGridView_CellClick;
            // 
            // subRolesGridPanel
            // 
            subRolesGridPanel.ColumnCount = 1;
            subRolesGridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subRolesGridPanel.Controls.Add(subRolesGridTitleLabel, 0, 0);
            subRolesGridPanel.Controls.Add(SubRolesdataGridView, 0, 1);
            subRolesGridPanel.Dock = DockStyle.Fill;
            subRolesGridPanel.Location = new Point(576, 0);
            subRolesGridPanel.Margin = new Padding(12, 0, 0, 0);
            subRolesGridPanel.Name = "subRolesGridPanel";
            subRolesGridPanel.RowCount = 2;
            subRolesGridPanel.RowStyles.Add(new RowStyle());
            subRolesGridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subRolesGridPanel.Size = new Size(678, 250);
            subRolesGridPanel.TabIndex = 1;
            // 
            // subRolesGridTitleLabel
            // 
            subRolesGridTitleLabel.AutoSize = true;
            subRolesGridTitleLabel.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            subRolesGridTitleLabel.ForeColor = Color.FromArgb(40, 48, 60);
            subRolesGridTitleLabel.Location = new Point(2, 0);
            subRolesGridTitleLabel.Margin = new Padding(2, 0, 2, 6);
            subRolesGridTitleLabel.Name = "subRolesGridTitleLabel";
            subRolesGridTitleLabel.Size = new Size(75, 17);
            subRolesGridTitleLabel.TabIndex = 0;
            subRolesGridTitleLabel.Text = "Sub-Roles";
            // 
            // SubRolesdataGridView
            // 
            SubRolesdataGridView.AllowUserToAddRows = false;
            SubRolesdataGridView.AllowUserToDeleteRows = false;
            SubRolesdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubRolesdataGridView.BackgroundColor = Color.White;
            SubRolesdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            SubRolesdataGridView.Dock = DockStyle.Fill;
            SubRolesdataGridView.Location = new Point(3, 26);
            SubRolesdataGridView.MultiSelect = false;
            SubRolesdataGridView.Name = "SubRolesdataGridView";
            SubRolesdataGridView.ReadOnly = true;
            SubRolesdataGridView.RowHeadersVisible = false;
            SubRolesdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SubRolesdataGridView.Size = new Size(672, 221);
            SubRolesdataGridView.TabIndex = 17;
            // 
            // bottomSeparatorPanel
            // 
            bottomSeparatorPanel.BackColor = Color.FromArgb(215, 222, 232);
            bottomSeparatorPanel.Dock = DockStyle.Fill;
            bottomSeparatorPanel.Location = new Point(0, 774);
            bottomSeparatorPanel.Margin = new Padding(0);
            bottomSeparatorPanel.Name = "bottomSeparatorPanel";
            bottomSeparatorPanel.Size = new Size(1373, 1);
            bottomSeparatorPanel.TabIndex = 2;
            // 
            // bottomButtonTable
            // 
            bottomButtonTable.BackColor = Color.White;
            bottomButtonTable.ColumnCount = 1;
            bottomButtonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomButtonTable.Controls.Add(buttonsFlowPanel, 0, 0);
            bottomButtonTable.Dock = DockStyle.Fill;
            bottomButtonTable.Location = new Point(0, 775);
            bottomButtonTable.Margin = new Padding(0);
            bottomButtonTable.Name = "bottomButtonTable";
            bottomButtonTable.RowCount = 1;
            bottomButtonTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bottomButtonTable.Size = new Size(1373, 68);
            bottomButtonTable.TabIndex = 3;
            // 
            // buttonsFlowPanel
            // 
            buttonsFlowPanel.Anchor = AnchorStyles.None;
            buttonsFlowPanel.AutoSize = true;
            buttonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonsFlowPanel.Controls.Add(Refreshbutton);
            buttonsFlowPanel.Controls.Add(ClearAllbutton);
            buttonsFlowPanel.Controls.Add(Cancelbutton);
            buttonsFlowPanel.Location = new Point(446, 9);
            buttonsFlowPanel.Name = "buttonsFlowPanel";
            buttonsFlowPanel.Size = new Size(480, 50);
            buttonsFlowPanel.TabIndex = 0;
            // 
            // Refreshbutton
            // 
            Refreshbutton.BackColor = Color.FromArgb(45, 95, 165);
            Refreshbutton.Cursor = Cursors.Hand;
            Refreshbutton.FlatAppearance.BorderSize = 0;
            Refreshbutton.FlatStyle = FlatStyle.Flat;
            Refreshbutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Refreshbutton.ForeColor = Color.White;
            Refreshbutton.Location = new Point(10, 4);
            Refreshbutton.Margin = new Padding(10, 4, 10, 4);
            Refreshbutton.Name = "Refreshbutton";
            Refreshbutton.Size = new Size(140, 42);
            Refreshbutton.TabIndex = 18;
            Refreshbutton.Text = "Refresh";
            Refreshbutton.UseVisualStyleBackColor = false;
            Refreshbutton.Click += Refreshbutton_Click;
            // 
            // ClearAllbutton
            // 
            ClearAllbutton.BackColor = Color.FromArgb(210, 180, 140);
            ClearAllbutton.Cursor = Cursors.Hand;
            ClearAllbutton.FlatAppearance.BorderSize = 0;
            ClearAllbutton.FlatStyle = FlatStyle.Flat;
            ClearAllbutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClearAllbutton.ForeColor = Color.FromArgb(30, 30, 30);
            ClearAllbutton.Location = new Point(170, 4);
            ClearAllbutton.Margin = new Padding(10, 4, 10, 4);
            ClearAllbutton.Name = "ClearAllbutton";
            ClearAllbutton.Size = new Size(140, 42);
            ClearAllbutton.TabIndex = 19;
            ClearAllbutton.Text = "Clear All";
            ClearAllbutton.UseVisualStyleBackColor = false;
            ClearAllbutton.Click += ClearAllbutton_Click;
            // 
            // Cancelbutton
            // 
            Cancelbutton.BackColor = Color.FromArgb(210, 45, 45);
            Cancelbutton.Cursor = Cursors.Hand;
            Cancelbutton.FlatAppearance.BorderSize = 0;
            Cancelbutton.FlatStyle = FlatStyle.Flat;
            Cancelbutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Cancelbutton.ForeColor = Color.White;
            Cancelbutton.Location = new Point(330, 4);
            Cancelbutton.Margin = new Padding(10, 4, 10, 4);
            Cancelbutton.Name = "Cancelbutton";
            Cancelbutton.Size = new Size(140, 42);
            Cancelbutton.TabIndex = 20;
            Cancelbutton.Text = "Close";
            Cancelbutton.UseVisualStyleBackColor = false;
            Cancelbutton.Click += Cancelbutton_Click;
            // 
            // AddRoleGUI
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1373, 843);
            Controls.Add(rootLayoutPanel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(1024, 650);
            Name = "AddRoleGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Role & Sub-Role";
            WindowState = FormWindowState.Maximized;
            rootLayoutPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            mainScrollPanel.ResumeLayout(false);
            mainScrollPanel.PerformLayout();
            formCardPanel.ResumeLayout(false);
            formCardPanel.PerformLayout();
            cardStackLayoutPanel.ResumeLayout(false);
            cardStackLayoutPanel.PerformLayout();
            contentLayoutPanel.ResumeLayout(false);
            contentLayoutPanel.PerformLayout();
            leftColumnTable.ResumeLayout(false);
            leftColumnTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HierarchyLevelnumericUpDown).EndInit();
            roleOptionsFlowPanel.ResumeLayout(false);
            roleOptionsFlowPanel.PerformLayout();
            roleButtonsFlowPanel.ResumeLayout(false);
            rightColumnTable.ResumeLayout(false);
            rightColumnTable.PerformLayout();
            subRoleOptionsFlowPanel.ResumeLayout(false);
            subRoleOptionsFlowPanel.PerformLayout();
            subRolePermissionsTable.ResumeLayout(false);
            subRolePermissionsTable.PerformLayout();
            subRoleButtonsFlowPanel.ResumeLayout(false);
            previewGridsLayoutPanel.ResumeLayout(false);
            rolesGridPanel.ResumeLayout(false);
            rolesGridPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RolesdataGridView).EndInit();
            subRolesGridPanel.ResumeLayout(false);
            subRolesGridPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SubRolesdataGridView).EndInit();
            bottomButtonTable.ResumeLayout(false);
            bottomButtonTable.PerformLayout();
            buttonsFlowPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayoutPanel;
        private Panel headerPanel;
        private Label headerTitleLabel;
        private Panel mainScrollPanel;
        private Panel formCardPanel;
        private TableLayoutPanel cardStackLayoutPanel;
        private TableLayoutPanel contentLayoutPanel;
        private TableLayoutPanel leftColumnTable;
        private TableLayoutPanel rightColumnTable;

        private Label lblSectionRole;
        private Label RoleIDlabel;
        private TextBox RoleIDtextBox;
        private Label RoleIDErrorlabel;
        private Label RoleNamelabel;
        private TextBox RoleNametextBox;
        private Label RoleNameErrorlabel;
        private Label HierarchyLevellabel;
        private NumericUpDown HierarchyLevelnumericUpDown;
        private Label RoleOptionslabel;
        private FlowLayoutPanel roleOptionsFlowPanel;
        private CheckBox RoleIsActivecheckBox;
        private CheckBox RoleIsSystemcheckBox;
        private FlowLayoutPanel roleButtonsFlowPanel;
        private Button SaveRolebutton;
        private Button ClearRolebutton;

        private Label lblSectionSubRole;
        private Label ParentRolelabel;
        private ComboBox ParentRolecomboBox;
        private Label ParentRoleErrorlabel;
        private Label SubRoleIDlabel;
        private TextBox SubRoleIDtextBox;
        private Label SubRoleIDErrorlabel;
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
        private FlowLayoutPanel subRoleButtonsFlowPanel;
        private Button SaveSubRolebutton;
        private Button ClearSubRolebutton;

        private Panel previewSeparatorPanel;
        private Label previewHeaderLabel;
        private TableLayoutPanel previewGridsLayoutPanel;
        private TableLayoutPanel rolesGridPanel;
        private Label rolesGridTitleLabel;
        private DataGridView RolesdataGridView;
        private TableLayoutPanel subRolesGridPanel;
        private Label subRolesGridTitleLabel;
        private DataGridView SubRolesdataGridView;

        private Panel bottomSeparatorPanel;
        private TableLayoutPanel bottomButtonTable;
        private FlowLayoutPanel buttonsFlowPanel;
        private Button Refreshbutton;
        private Button ClearAllbutton;
        private Button Cancelbutton;
    }
}
