namespace SuperMart_Pro.View.InventoryStaff
{
    partial class InventoryStaffManagerGUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            mainSplitContainer = new System.Windows.Forms.SplitContainer();
            leftPanel = new System.Windows.Forms.Panel();
            InventoryStaffDataGridView = new System.Windows.Forms.DataGridView();
            colStaffID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBranchID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colWarehouse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colIsActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            searchPanel = new System.Windows.Forms.Panel();
            ActiveOnlycheckBox = new System.Windows.Forms.CheckBox();
            ClearSearchbutton = new System.Windows.Forms.Button();
            Searchbutton = new System.Windows.Forms.Button();
            SearchtextBox = new System.Windows.Forms.TextBox();
            leftHeaderPanel = new System.Windows.Forms.Panel();
            AddNewbutton = new System.Windows.Forms.Button();
            DirectoryTitlelabel = new System.Windows.Forms.Label();
            StatusSummarylabel = new System.Windows.Forms.Label();
            rightPanel = new System.Windows.Forms.Panel();
            actionFooterPanel = new System.Windows.Forms.Panel();
            ClearSelectionbutton = new System.Windows.Forms.Button();
            Deletebutton = new System.Windows.Forms.Button();
            Savebutton = new System.Windows.Forms.Button();
            DetailscrollPanel = new System.Windows.Forms.Panel();
            section4GroupBox = new System.Windows.Forms.GroupBox();
            section4Table = new System.Windows.Forms.TableLayoutPanel();
            label2FAEnabled = new System.Windows.Forms.Label();
            TwoFactorEnabledcheckBox = new System.Windows.Forms.CheckBox();
            label2FAMethod = new System.Windows.Forms.Label();
            TwoFactorMethodcomboBox = new System.Windows.Forms.ComboBox();
            labelPinCode = new System.Windows.Forms.Label();
            PinCodetextBox = new System.Windows.Forms.TextBox();
            labelMustChangePassword = new System.Windows.Forms.Label();
            MustChangePasswordcheckBox = new System.Windows.Forms.CheckBox();
            labelPasswordChangedAt = new System.Windows.Forms.Label();
            PasswordChangedAtdateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelPasswordExpiresAt = new System.Windows.Forms.Label();
            PasswordExpiresAtdateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelFailedAttempts = new System.Windows.Forms.Label();
            FailedLoginAttemptsnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelIsLockedOut = new System.Windows.Forms.Label();
            IsLockedOutcheckBox = new System.Windows.Forms.CheckBox();
            labelLockoutEndAt = new System.Windows.Forms.Label();
            LockoutEndAtdateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelLastLoginIP = new System.Windows.Forms.Label();
            LastLoginIPtextBox = new System.Windows.Forms.TextBox();
            labelShiftStart = new System.Windows.Forms.Label();
            ShiftStartTimedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelShiftEnd = new System.Windows.Forms.Label();
            ShiftEndTimedateTimePicker = new System.Windows.Forms.DateTimePicker();
            section3GroupBox = new System.Windows.Forms.GroupBox();
            section3Table = new System.Windows.Forms.TableLayoutPanel();
            labelDesignation = new System.Windows.Forms.Label();
            DesignationcomboBox = new System.Windows.Forms.ComboBox();
            labelDepartment = new System.Windows.Forms.Label();
            DepartmenttextBox = new System.Windows.Forms.TextBox();
            labelNationalID = new System.Windows.Forms.Label();
            NationalIDtextBox = new System.Windows.Forms.TextBox();
            labelEmploymentType = new System.Windows.Forms.Label();
            EmploymentTypecomboBox = new System.Windows.Forms.ComboBox();
            labelMonthlySalary = new System.Windows.Forms.Label();
            MonthlySalarynumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelEmergencyName = new System.Windows.Forms.Label();
            EmergencyContactNametextBox = new System.Windows.Forms.TextBox();
            labelEmergencyPhone = new System.Windows.Forms.Label();
            EmergencyContactPhonetextBox = new System.Windows.Forms.TextBox();
            labelJoiningDate = new System.Windows.Forms.Label();
            JoiningDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelTerminationDate = new System.Windows.Forms.Label();
            TerminationDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelReportsToManager = new System.Windows.Forms.Label();
            ReportsToManagercomboBox = new System.Windows.Forms.ComboBox();
            labelWarehouseCode = new System.Windows.Forms.Label();
            AssignedWarehouseCodetextBox = new System.Windows.Forms.TextBox();
            labelZone = new System.Windows.Forms.Label();
            AssignedZonetextBox = new System.Windows.Forms.TextBox();
            labelMaxStockAdjust = new System.Windows.Forms.Label();
            MaxStockAdjustmentValuenumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxWriteOff = new System.Windows.Forms.Label();
            MaxWriteOffAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxPurchaseReceive = new System.Windows.Forms.Label();
            MaxPurchaseReceiveAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelResetPassword = new System.Windows.Forms.Label();
            ResetPasswordtextBox = new System.Windows.Forms.TextBox();
            labelConfirmResetPassword = new System.Windows.Forms.Label();
            ConfirmResetPasswordtextBox = new System.Windows.Forms.TextBox();
            labelIsActive = new System.Windows.Forms.Label();
            IsActivecheckBox = new System.Windows.Forms.CheckBox();
            labelPermissions = new System.Windows.Forms.Label();
            permissionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            CanManageProductscheckBox = new System.Windows.Forms.CheckBox();
            CanManageInventorycheckBox = new System.Windows.Forms.CheckBox();
            CanManageStockcheckBox = new System.Windows.Forms.CheckBox();
            CanManageSupplierscheckBox = new System.Windows.Forms.CheckBox();
            CanReceiveShipmentscheckBox = new System.Windows.Forms.CheckBox();
            CanTransferStockcheckBox = new System.Windows.Forms.CheckBox();
            CanAdjustStockcheckBox = new System.Windows.Forms.CheckBox();
            CanWriteOffDamagedcheckBox = new System.Windows.Forms.CheckBox();
            labelNotes = new System.Windows.Forms.Label();
            NotestextBox = new System.Windows.Forms.TextBox();
            Section3Restrictionlabel = new System.Windows.Forms.Label();
            section1GroupBox = new System.Windows.Forms.GroupBox();
            section1Table = new System.Windows.Forms.TableLayoutPanel();
            labelStaffID = new System.Windows.Forms.Label();
            InventoryStaffIDtextBox = new System.Windows.Forms.TextBox();
            labelUserID = new System.Windows.Forms.Label();
            UserIDtextBox = new System.Windows.Forms.TextBox();
            labelUsername = new System.Windows.Forms.Label();
            UsernametextBox = new System.Windows.Forms.TextBox();
            labelFullName = new System.Windows.Forms.Label();
            FullNametextBox = new System.Windows.Forms.TextBox();
            labelBranch = new System.Windows.Forms.Label();
            BranchtextBox = new System.Windows.Forms.TextBox();
            labelRole = new System.Windows.Forms.Label();
            RoletextBox = new System.Windows.Forms.TextBox();
            labelSubRole = new System.Windows.Forms.Label();
            SubRoletextBox = new System.Windows.Forms.TextBox();
            labelContactInfo = new System.Windows.Forms.Label();
            ContactInfotextBox = new System.Windows.Forms.TextBox();
            CreatedUpdatedlabel = new System.Windows.Forms.Label();
            actingAdminPanel = new System.Windows.Forms.Panel();
            Reloadbutton = new System.Windows.Forms.Button();
            ActingAdminRolelabel = new System.Windows.Forms.Label();
            ActingAdmincomboBox = new System.Windows.Forms.ComboBox();
            labelActingAdmin = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)InventoryStaffDataGridView).BeginInit();
            searchPanel.SuspendLayout();
            leftHeaderPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            actionFooterPanel.SuspendLayout();
            DetailscrollPanel.SuspendLayout();
            section4GroupBox.SuspendLayout();
            section4Table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FailedLoginAttemptsnumericUpDown).BeginInit();
            section3GroupBox.SuspendLayout();
            section3Table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MonthlySalarynumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxStockAdjustmentValuenumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxWriteOffAmountnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxPurchaseReceiveAmountnumericUpDown).BeginInit();
            permissionsPanel.SuspendLayout();
            section1GroupBox.SuspendLayout();
            section1Table.SuspendLayout();
            actingAdminPanel.SuspendLayout();
            SuspendLayout();

            // mainSplitContainer
            mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            mainSplitContainer.Location = new System.Drawing.Point(0, 0);
            mainSplitContainer.Name = "mainSplitContainer";
            mainSplitContainer.Panel1.Controls.Add(leftPanel);
            mainSplitContainer.Panel1MinSize = 420;
            mainSplitContainer.Panel2.Controls.Add(rightPanel);
            mainSplitContainer.Panel2MinSize = 560;
            mainSplitContainer.Size = new System.Drawing.Size(1360, 820);
            mainSplitContainer.SplitterDistance = 540;
            mainSplitContainer.SplitterWidth = 6;
            mainSplitContainer.TabIndex = 0;

            // leftPanel
            leftPanel.BackColor = System.Drawing.Color.White;
            leftPanel.Controls.Add(InventoryStaffDataGridView);
            leftPanel.Controls.Add(StatusSummarylabel);
            leftPanel.Controls.Add(searchPanel);
            leftPanel.Controls.Add(leftHeaderPanel);
            leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            leftPanel.Location = new System.Drawing.Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new System.Windows.Forms.Padding(12);
            leftPanel.Size = new System.Drawing.Size(540, 820);
            leftPanel.TabIndex = 0;

            // leftHeaderPanel
            leftHeaderPanel.Controls.Add(AddNewbutton);
            leftHeaderPanel.Controls.Add(DirectoryTitlelabel);
            leftHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            leftHeaderPanel.Location = new System.Drawing.Point(12, 12);
            leftHeaderPanel.Name = "leftHeaderPanel";
            leftHeaderPanel.Size = new System.Drawing.Size(516, 44);
            leftHeaderPanel.TabIndex = 0;

            DirectoryTitlelabel.AutoSize = true;
            DirectoryTitlelabel.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            DirectoryTitlelabel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            DirectoryTitlelabel.Location = new System.Drawing.Point(2, 8);
            DirectoryTitlelabel.Name = "DirectoryTitlelabel";
            DirectoryTitlelabel.Size = new System.Drawing.Size(232, 25);
            DirectoryTitlelabel.TabIndex = 0;
            DirectoryTitlelabel.Text = "Inventory Staff Directory";

            AddNewbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            AddNewbutton.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            AddNewbutton.FlatAppearance.BorderSize = 0;
            AddNewbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            AddNewbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            AddNewbutton.ForeColor = System.Drawing.Color.White;
            AddNewbutton.Location = new System.Drawing.Point(374, 5);
            AddNewbutton.Name = "AddNewbutton";
            AddNewbutton.Size = new System.Drawing.Size(140, 34);
            AddNewbutton.TabIndex = 1;
            AddNewbutton.Text = "+ Add Staff";
            AddNewbutton.UseVisualStyleBackColor = false;

            // searchPanel
            searchPanel.Controls.Add(ActiveOnlycheckBox);
            searchPanel.Controls.Add(ClearSearchbutton);
            searchPanel.Controls.Add(Searchbutton);
            searchPanel.Controls.Add(SearchtextBox);
            searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            searchPanel.Location = new System.Drawing.Point(12, 56);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new System.Drawing.Size(516, 66);
            searchPanel.TabIndex = 1;

            SearchtextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SearchtextBox.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            SearchtextBox.Location = new System.Drawing.Point(2, 6);
            SearchtextBox.Name = "SearchtextBox";
            SearchtextBox.PlaceholderText = "Search by Staff ID, Name, Username, Warehouse, Zone...";
            SearchtextBox.Size = new System.Drawing.Size(344, 24);
            SearchtextBox.TabIndex = 0;

            Searchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Searchbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            Searchbutton.FlatAppearance.BorderSize = 0;
            Searchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Searchbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Searchbutton.ForeColor = System.Drawing.Color.White;
            Searchbutton.Location = new System.Drawing.Point(354, 4);
            Searchbutton.Name = "Searchbutton";
            Searchbutton.Size = new System.Drawing.Size(78, 28);
            Searchbutton.TabIndex = 1;
            Searchbutton.Text = "Search";
            Searchbutton.UseVisualStyleBackColor = false;

            ClearSearchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ClearSearchbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            ClearSearchbutton.FlatAppearance.BorderSize = 0;
            ClearSearchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearSearchbutton.Font = new System.Drawing.Font("Times New Roman", 9F);
            ClearSearchbutton.ForeColor = System.Drawing.Color.FromArgb(40, 50, 65);
            ClearSearchbutton.Location = new System.Drawing.Point(438, 4);
            ClearSearchbutton.Name = "ClearSearchbutton";
            ClearSearchbutton.Size = new System.Drawing.Size(76, 28);
            ClearSearchbutton.TabIndex = 2;
            ClearSearchbutton.Text = "Clear";
            ClearSearchbutton.UseVisualStyleBackColor = false;

            ActiveOnlycheckBox.AutoSize = true;
            ActiveOnlycheckBox.Font = new System.Drawing.Font("Times New Roman", 9F);
            ActiveOnlycheckBox.Location = new System.Drawing.Point(2, 39);
            ActiveOnlycheckBox.Name = "ActiveOnlycheckBox";
            ActiveOnlycheckBox.Size = new System.Drawing.Size(134, 19);
            ActiveOnlycheckBox.TabIndex = 3;
            ActiveOnlycheckBox.Text = "Active Staff Only";
            ActiveOnlycheckBox.UseVisualStyleBackColor = true;

            // StatusSummarylabel
            StatusSummarylabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            StatusSummarylabel.Font = new System.Drawing.Font("Times New Roman", 9F);
            StatusSummarylabel.ForeColor = System.Drawing.Color.FromArgb(80, 95, 110);
            StatusSummarylabel.Location = new System.Drawing.Point(12, 782);
            StatusSummarylabel.Name = "StatusSummarylabel";
            StatusSummarylabel.Size = new System.Drawing.Size(516, 26);
            StatusSummarylabel.TabIndex = 2;
            StatusSummarylabel.Text = "0 records loaded.";
            StatusSummarylabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // InventoryStaffDataGridView
            InventoryStaffDataGridView.AllowUserToAddRows = false;
            InventoryStaffDataGridView.AllowUserToDeleteRows = false;
            InventoryStaffDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            InventoryStaffDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 250, 252);
            InventoryStaffDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            InventoryStaffDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            InventoryStaffDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colStaffID,
                colFullName,
                colUsername,
                colBranchID,
                colWarehouse,
                colIsActive
            });
            InventoryStaffDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            InventoryStaffDataGridView.Location = new System.Drawing.Point(12, 122);
            InventoryStaffDataGridView.MultiSelect = false;
            InventoryStaffDataGridView.Name = "InventoryStaffDataGridView";
            InventoryStaffDataGridView.ReadOnly = true;
            InventoryStaffDataGridView.RowHeadersVisible = false;
            InventoryStaffDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            InventoryStaffDataGridView.Size = new System.Drawing.Size(516, 660);
            InventoryStaffDataGridView.TabIndex = 3;

            colStaffID.DataPropertyName = "InventoryStaffID";
            colStaffID.FillWeight = 85F;
            colStaffID.HeaderText = "Staff ID";
            colStaffID.Name = "colStaffID";
            colStaffID.ReadOnly = true;

            colFullName.DataPropertyName = "FullName";
            colFullName.FillWeight = 120F;
            colFullName.HeaderText = "Full Name";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;

            colUsername.DataPropertyName = "Username";
            colUsername.FillWeight = 95F;
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;

            colBranchID.DataPropertyName = "BranchID";
            colBranchID.FillWeight = 75F;
            colBranchID.HeaderText = "Branch";
            colBranchID.Name = "colBranchID";
            colBranchID.ReadOnly = true;

            colWarehouse.DataPropertyName = "AssignedWarehouseCode";
            colWarehouse.FillWeight = 80F;
            colWarehouse.HeaderText = "Warehouse";
            colWarehouse.Name = "colWarehouse";
            colWarehouse.ReadOnly = true;

            colIsActive.DataPropertyName = "IsActive";
            colIsActive.FillWeight = 55F;
            colIsActive.HeaderText = "Active";
            colIsActive.Name = "colIsActive";
            colIsActive.ReadOnly = true;

            // rightPanel
            rightPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            rightPanel.Controls.Add(DetailscrollPanel);
            rightPanel.Controls.Add(actionFooterPanel);
            rightPanel.Controls.Add(actingAdminPanel);
            rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            rightPanel.Location = new System.Drawing.Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new System.Windows.Forms.Padding(12);
            rightPanel.Size = new System.Drawing.Size(814, 820);
            rightPanel.TabIndex = 0;

            // actingAdminPanel
            actingAdminPanel.BackColor = System.Drawing.Color.White;
            actingAdminPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            actingAdminPanel.Controls.Add(Reloadbutton);
            actingAdminPanel.Controls.Add(ActingAdminRolelabel);
            actingAdminPanel.Controls.Add(ActingAdmincomboBox);
            actingAdminPanel.Controls.Add(labelActingAdmin);
            actingAdminPanel.Dock = System.Windows.Forms.DockStyle.Top;
            actingAdminPanel.Location = new System.Drawing.Point(12, 12);
            actingAdminPanel.Name = "actingAdminPanel";
            actingAdminPanel.Size = new System.Drawing.Size(790, 56);
            actingAdminPanel.TabIndex = 0;

            labelActingAdmin.AutoSize = true;
            labelActingAdmin.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            labelActingAdmin.Location = new System.Drawing.Point(12, 18);
            labelActingAdmin.Name = "labelActingAdmin";
            labelActingAdmin.Size = new System.Drawing.Size(100, 17);
            labelActingAdmin.TabIndex = 0;
            labelActingAdmin.Text = "Acting Admin:";

            ActingAdmincomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ActingAdmincomboBox.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            ActingAdmincomboBox.FormattingEnabled = true;
            ActingAdmincomboBox.Location = new System.Drawing.Point(118, 14);
            ActingAdmincomboBox.Name = "ActingAdmincomboBox";
            ActingAdmincomboBox.Size = new System.Drawing.Size(290, 24);
            ActingAdmincomboBox.TabIndex = 1;

            ActingAdminRolelabel.AutoSize = true;
            ActingAdminRolelabel.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            ActingAdminRolelabel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            ActingAdminRolelabel.Location = new System.Drawing.Point(420, 18);
            ActingAdminRolelabel.Name = "ActingAdminRolelabel";
            ActingAdminRolelabel.Size = new System.Drawing.Size(140, 15);
            ActingAdminRolelabel.TabIndex = 2;
            ActingAdminRolelabel.Text = "Privilege: None";

            Reloadbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Reloadbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            Reloadbutton.FlatAppearance.BorderSize = 0;
            Reloadbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Reloadbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Reloadbutton.Location = new System.Drawing.Point(680, 12);
            Reloadbutton.Name = "Reloadbutton";
            Reloadbutton.Size = new System.Drawing.Size(96, 30);
            Reloadbutton.TabIndex = 3;
            Reloadbutton.Text = "Refresh All";
            Reloadbutton.UseVisualStyleBackColor = false;

            // actionFooterPanel
            actionFooterPanel.BackColor = System.Drawing.Color.White;
            actionFooterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            actionFooterPanel.Controls.Add(ClearSelectionbutton);
            actionFooterPanel.Controls.Add(Deletebutton);
            actionFooterPanel.Controls.Add(Savebutton);
            actionFooterPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            actionFooterPanel.Location = new System.Drawing.Point(12, 752);
            actionFooterPanel.Name = "actionFooterPanel";
            actionFooterPanel.Size = new System.Drawing.Size(790, 56);
            actionFooterPanel.TabIndex = 1;

            Savebutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            Savebutton.FlatAppearance.BorderSize = 0;
            Savebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Savebutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            Savebutton.ForeColor = System.Drawing.Color.White;
            Savebutton.Location = new System.Drawing.Point(14, 10);
            Savebutton.Name = "Savebutton";
            Savebutton.Size = new System.Drawing.Size(160, 35);
            Savebutton.TabIndex = 0;
            Savebutton.Text = "Save Changes";
            Savebutton.UseVisualStyleBackColor = false;

            Deletebutton.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            Deletebutton.FlatAppearance.BorderSize = 0;
            Deletebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Deletebutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            Deletebutton.ForeColor = System.Drawing.Color.White;
            Deletebutton.Location = new System.Drawing.Point(186, 10);
            Deletebutton.Name = "Deletebutton";
            Deletebutton.Size = new System.Drawing.Size(150, 35);
            Deletebutton.TabIndex = 1;
            Deletebutton.Text = "Delete Staff";
            Deletebutton.UseVisualStyleBackColor = false;

            ClearSelectionbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ClearSelectionbutton.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            ClearSelectionbutton.FlatAppearance.BorderSize = 0;
            ClearSelectionbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearSelectionbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            ClearSelectionbutton.ForeColor = System.Drawing.Color.White;
            ClearSelectionbutton.Location = new System.Drawing.Point(640, 10);
            ClearSelectionbutton.Name = "ClearSelectionbutton";
            ClearSelectionbutton.Size = new System.Drawing.Size(134, 35);
            ClearSelectionbutton.TabIndex = 2;
            ClearSelectionbutton.Text = "Clear Form";
            ClearSelectionbutton.UseVisualStyleBackColor = false;

            // DetailscrollPanel
            DetailscrollPanel.AutoScroll = true;
            DetailscrollPanel.Controls.Add(section4GroupBox);
            DetailscrollPanel.Controls.Add(section3GroupBox);
            DetailscrollPanel.Controls.Add(section1GroupBox);
            DetailscrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            DetailscrollPanel.Location = new System.Drawing.Point(12, 68);
            DetailscrollPanel.Name = "DetailscrollPanel";
            DetailscrollPanel.Padding = new System.Windows.Forms.Padding(4, 8, 8, 8);
            DetailscrollPanel.Size = new System.Drawing.Size(790, 684);
            DetailscrollPanel.TabIndex = 2;

            // section1GroupBox (Docked Top, added last or bottom-to-top in Dock=Top)
            section1GroupBox.BackColor = System.Drawing.Color.White;
            section1GroupBox.Controls.Add(section1Table);
            section1GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section1GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section1GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section1GroupBox.Location = new System.Drawing.Point(4, 8);
            section1GroupBox.Name = "section1GroupBox";
            section1GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section1GroupBox.Size = new System.Drawing.Size(760, 240);
            section1GroupBox.TabIndex = 0;
            section1GroupBox.TabStop = false;
            section1GroupBox.Text = "Section 1: Identity && Account Summary (Read-Only)";

            section1Table.ColumnCount = 4;
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section1Table.Controls.Add(labelStaffID, 0, 0);
            section1Table.Controls.Add(InventoryStaffIDtextBox, 1, 0);
            section1Table.Controls.Add(labelUserID, 2, 0);
            section1Table.Controls.Add(UserIDtextBox, 3, 0);
            section1Table.Controls.Add(labelUsername, 0, 1);
            section1Table.Controls.Add(UsernametextBox, 1, 1);
            section1Table.Controls.Add(labelFullName, 2, 1);
            section1Table.Controls.Add(FullNametextBox, 3, 1);
            section1Table.Controls.Add(labelBranch, 0, 2);
            section1Table.Controls.Add(BranchtextBox, 1, 2);
            section1Table.Controls.Add(labelRole, 2, 2);
            section1Table.Controls.Add(RoletextBox, 3, 2);
            section1Table.Controls.Add(labelSubRole, 0, 3);
            section1Table.Controls.Add(SubRoletextBox, 1, 3);
            section1Table.Controls.Add(labelContactInfo, 2, 3);
            section1Table.Controls.Add(ContactInfotextBox, 3, 3);
            section1Table.Controls.Add(CreatedUpdatedlabel, 0, 4);
            section1Table.SetColumnSpan(CreatedUpdatedlabel, 4);
            section1Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section1Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section1Table.Location = new System.Drawing.Point(12, 25);
            section1Table.Name = "section1Table";
            section1Table.RowCount = 5;
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            section1Table.Size = new System.Drawing.Size(736, 203);
            section1Table.TabIndex = 0;

            labelStaffID.AutoSize = true;
            labelStaffID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelStaffID.Text = "Staff ID";
            labelStaffID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            InventoryStaffIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            InventoryStaffIDtextBox.ReadOnly = true;
            InventoryStaffIDtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelUserID.AutoSize = true;
            labelUserID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelUserID.Text = "User ID";
            labelUserID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            UserIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            UserIDtextBox.ReadOnly = true;
            UserIDtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelUsername.AutoSize = true;
            labelUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            labelUsername.Text = "Username";
            labelUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            UsernametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            UsernametextBox.ReadOnly = true;
            UsernametextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelFullName.AutoSize = true;
            labelFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelFullName.Text = "Full Name";
            labelFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            FullNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            FullNametextBox.ReadOnly = true;
            FullNametextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelBranch.AutoSize = true;
            labelBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBranch.Text = "Branch";
            labelBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BranchtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchtextBox.ReadOnly = true;
            BranchtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelRole.AutoSize = true;
            labelRole.Dock = System.Windows.Forms.DockStyle.Fill;
            labelRole.Text = "Role";
            labelRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            RoletextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            RoletextBox.ReadOnly = true;
            RoletextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelSubRole.AutoSize = true;
            labelSubRole.Dock = System.Windows.Forms.DockStyle.Fill;
            labelSubRole.Text = "Sub-Role";
            labelSubRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            SubRoletextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            SubRoletextBox.ReadOnly = true;
            SubRoletextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            labelContactInfo.AutoSize = true;
            labelContactInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            labelContactInfo.Text = "Phone / Email";
            labelContactInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ContactInfotextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ContactInfotextBox.ReadOnly = true;
            ContactInfotextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);

            CreatedUpdatedlabel.AutoSize = true;
            CreatedUpdatedlabel.Dock = System.Windows.Forms.DockStyle.Fill;
            CreatedUpdatedlabel.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125);
            CreatedUpdatedlabel.Text = "Audit metadata will appear when a staff record is selected.";
            CreatedUpdatedlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // section3GroupBox
            section3GroupBox.BackColor = System.Drawing.Color.White;
            section3GroupBox.Controls.Add(section3Table);
            section3GroupBox.Controls.Add(Section3Restrictionlabel);
            section3GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section3GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section3GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section3GroupBox.Location = new System.Drawing.Point(4, 248);
            section3GroupBox.Name = "section3GroupBox";
            section3GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section3GroupBox.Size = new System.Drawing.Size(760, 620);
            section3GroupBox.TabIndex = 1;
            section3GroupBox.TabStop = false;
            section3GroupBox.Text = "Section 3: HR, Warehouse Assignment, Limits && Inventory Permissions (SuperAdmin Only)";

            Section3Restrictionlabel.Dock = System.Windows.Forms.DockStyle.Top;
            Section3Restrictionlabel.Font = new System.Drawing.Font("Times New Roman", 8.8F, System.Drawing.FontStyle.Italic);
            Section3Restrictionlabel.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            Section3Restrictionlabel.Location = new System.Drawing.Point(12, 25);
            Section3Restrictionlabel.Name = "Section3Restrictionlabel";
            Section3Restrictionlabel.Size = new System.Drawing.Size(736, 22);
            Section3Restrictionlabel.TabIndex = 0;
            Section3Restrictionlabel.Text = "Read-only for standard Admins; select a SuperAdmin to modify Section 3.";

            section3Table.ColumnCount = 4;
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section3Table.Controls.Add(labelDesignation, 0, 0);
            section3Table.Controls.Add(DesignationcomboBox, 1, 0);
            section3Table.Controls.Add(labelDepartment, 2, 0);
            section3Table.Controls.Add(DepartmenttextBox, 3, 0);
            section3Table.Controls.Add(labelNationalID, 0, 1);
            section3Table.Controls.Add(NationalIDtextBox, 1, 1);
            section3Table.Controls.Add(labelEmploymentType, 2, 1);
            section3Table.Controls.Add(EmploymentTypecomboBox, 3, 1);
            section3Table.Controls.Add(labelMonthlySalary, 0, 2);
            section3Table.Controls.Add(MonthlySalarynumericUpDown, 1, 2);
            section3Table.Controls.Add(labelIsActive, 2, 2);
            section3Table.Controls.Add(IsActivecheckBox, 3, 2);
            section3Table.Controls.Add(labelEmergencyName, 0, 3);
            section3Table.Controls.Add(EmergencyContactNametextBox, 1, 3);
            section3Table.Controls.Add(labelEmergencyPhone, 2, 3);
            section3Table.Controls.Add(EmergencyContactPhonetextBox, 3, 3);
            section3Table.Controls.Add(labelJoiningDate, 0, 4);
            section3Table.Controls.Add(JoiningDatedateTimePicker, 1, 4);
            section3Table.Controls.Add(labelTerminationDate, 2, 4);
            section3Table.Controls.Add(TerminationDatedateTimePicker, 3, 4);
            section3Table.Controls.Add(labelReportsToManager, 0, 5);
            section3Table.Controls.Add(ReportsToManagercomboBox, 1, 5);
            section3Table.Controls.Add(labelWarehouseCode, 2, 5);
            section3Table.Controls.Add(AssignedWarehouseCodetextBox, 3, 5);
            section3Table.Controls.Add(labelZone, 0, 6);
            section3Table.Controls.Add(AssignedZonetextBox, 1, 6);
            section3Table.Controls.Add(labelMaxStockAdjust, 2, 6);
            section3Table.Controls.Add(MaxStockAdjustmentValuenumericUpDown, 3, 6);
            section3Table.Controls.Add(labelMaxWriteOff, 0, 7);
            section3Table.Controls.Add(MaxWriteOffAmountnumericUpDown, 1, 7);
            section3Table.Controls.Add(labelMaxPurchaseReceive, 2, 7);
            section3Table.Controls.Add(MaxPurchaseReceiveAmountnumericUpDown, 3, 7);
            section3Table.Controls.Add(labelResetPassword, 0, 8);
            section3Table.Controls.Add(ResetPasswordtextBox, 1, 8);
            section3Table.Controls.Add(labelConfirmResetPassword, 2, 8);
            section3Table.Controls.Add(ConfirmResetPasswordtextBox, 3, 8);
            section3Table.Controls.Add(labelPermissions, 0, 9);
            section3Table.Controls.Add(permissionsPanel, 1, 9);
            section3Table.SetColumnSpan(permissionsPanel, 3);
            section3Table.Controls.Add(labelNotes, 0, 10);
            section3Table.Controls.Add(NotestextBox, 1, 10);
            section3Table.SetColumnSpan(NotestextBox, 3);
            section3Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section3Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section3Table.Location = new System.Drawing.Point(12, 47);
            section3Table.Name = "section3Table";
            section3Table.RowCount = 11;
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            section3Table.Size = new System.Drawing.Size(736, 561);
            section3Table.TabIndex = 1;

            labelDesignation.AutoSize = true;
            labelDesignation.Dock = System.Windows.Forms.DockStyle.Fill;
            labelDesignation.Text = "Designation";
            labelDesignation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            DesignationcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            DesignationcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;

            labelDepartment.AutoSize = true;
            labelDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
            labelDepartment.Text = "Department";
            labelDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            DepartmenttextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            DepartmenttextBox.MaxLength = 100;

            labelNationalID.AutoSize = true;
            labelNationalID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelNationalID.Text = "National ID";
            labelNationalID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            NationalIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            NationalIDtextBox.MaxLength = 50;

            labelEmploymentType.AutoSize = true;
            labelEmploymentType.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmploymentType.Text = "Employment Type";
            labelEmploymentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            EmploymentTypecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmploymentTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            EmploymentTypecomboBox.Items.AddRange(new object[] { "Full-Time", "Part-Time", "Contract", "Probation" });

            labelMonthlySalary.AutoSize = true;
            labelMonthlySalary.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMonthlySalary.Text = "Monthly Salary";
            labelMonthlySalary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MonthlySalarynumericUpDown.DecimalPlaces = 2;
            MonthlySalarynumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MonthlySalarynumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MonthlySalarynumericUpDown.ThousandsSeparator = true;

            labelIsActive.AutoSize = true;
            labelIsActive.Dock = System.Windows.Forms.DockStyle.Fill;
            labelIsActive.Text = "Account Status";
            labelIsActive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            IsActivecheckBox.AutoSize = true;
            IsActivecheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            IsActivecheckBox.Text = "Is Active";
            IsActivecheckBox.UseVisualStyleBackColor = true;

            labelEmergencyName.AutoSize = true;
            labelEmergencyName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmergencyName.Text = "Emergency Name";
            labelEmergencyName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            EmergencyContactNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmergencyContactNametextBox.MaxLength = 150;

            labelEmergencyPhone.AutoSize = true;
            labelEmergencyPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmergencyPhone.Text = "Emergency Phone";
            labelEmergencyPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            EmergencyContactPhonetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmergencyContactPhonetextBox.MaxLength = 25;

            labelJoiningDate.AutoSize = true;
            labelJoiningDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelJoiningDate.Text = "Joining Date";
            labelJoiningDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            JoiningDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            JoiningDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            JoiningDatedateTimePicker.ShowCheckBox = true;

            labelTerminationDate.AutoSize = true;
            labelTerminationDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelTerminationDate.Text = "Termination Date";
            labelTerminationDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            TerminationDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            TerminationDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            TerminationDatedateTimePicker.ShowCheckBox = true;

            labelReportsToManager.AutoSize = true;
            labelReportsToManager.Dock = System.Windows.Forms.DockStyle.Fill;
            labelReportsToManager.Text = "Reports To Manager";
            labelReportsToManager.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ReportsToManagercomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ReportsToManagercomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            labelWarehouseCode.AutoSize = true;
            labelWarehouseCode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelWarehouseCode.Text = "Warehouse Code";
            labelWarehouseCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            AssignedWarehouseCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AssignedWarehouseCodetextBox.MaxLength = 50;

            labelZone.AutoSize = true;
            labelZone.Dock = System.Windows.Forms.DockStyle.Fill;
            labelZone.Text = "Assigned Zone";
            labelZone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            AssignedZonetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AssignedZonetextBox.MaxLength = 100;

            labelMaxStockAdjust.AutoSize = true;
            labelMaxStockAdjust.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxStockAdjust.Text = "Max Stock Adj.";
            labelMaxStockAdjust.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MaxStockAdjustmentValuenumericUpDown.DecimalPlaces = 2;
            MaxStockAdjustmentValuenumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxStockAdjustmentValuenumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MaxStockAdjustmentValuenumericUpDown.ThousandsSeparator = true;

            labelMaxWriteOff.AutoSize = true;
            labelMaxWriteOff.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxWriteOff.Text = "Max Write-Off";
            labelMaxWriteOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MaxWriteOffAmountnumericUpDown.DecimalPlaces = 2;
            MaxWriteOffAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxWriteOffAmountnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MaxWriteOffAmountnumericUpDown.ThousandsSeparator = true;

            labelMaxPurchaseReceive.AutoSize = true;
            labelMaxPurchaseReceive.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxPurchaseReceive.Text = "Max PO Receive";
            labelMaxPurchaseReceive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MaxPurchaseReceiveAmountnumericUpDown.DecimalPlaces = 2;
            MaxPurchaseReceiveAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxPurchaseReceiveAmountnumericUpDown.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            MaxPurchaseReceiveAmountnumericUpDown.ThousandsSeparator = true;

            labelResetPassword.AutoSize = true;
            labelResetPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelResetPassword.Text = "Reset Password";
            labelResetPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ResetPasswordtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ResetPasswordtextBox.PlaceholderText = "Leave blank to keep";
            ResetPasswordtextBox.UseSystemPasswordChar = true;

            labelConfirmResetPassword.AutoSize = true;
            labelConfirmResetPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelConfirmResetPassword.Text = "Confirm Password";
            labelConfirmResetPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ConfirmResetPasswordtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ConfirmResetPasswordtextBox.PlaceholderText = "Repeat new password";
            ConfirmResetPasswordtextBox.UseSystemPasswordChar = true;

            labelPermissions.AutoSize = true;
            labelPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPermissions.Text = "Inventory Rights";
            labelPermissions.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            permissionsPanel.Controls.Add(CanManageProductscheckBox);
            permissionsPanel.Controls.Add(CanManageInventorycheckBox);
            permissionsPanel.Controls.Add(CanManageStockcheckBox);
            permissionsPanel.Controls.Add(CanManageSupplierscheckBox);
            permissionsPanel.Controls.Add(CanReceiveShipmentscheckBox);
            permissionsPanel.Controls.Add(CanTransferStockcheckBox);
            permissionsPanel.Controls.Add(CanAdjustStockcheckBox);
            permissionsPanel.Controls.Add(CanWriteOffDamagedcheckBox);
            permissionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            permissionsPanel.Padding = new System.Windows.Forms.Padding(2);

            CanManageProductscheckBox.AutoSize = true;
            CanManageProductscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageProductscheckBox.Text = "Manage Products";
            CanManageProductscheckBox.UseVisualStyleBackColor = true;

            CanManageInventorycheckBox.AutoSize = true;
            CanManageInventorycheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageInventorycheckBox.Text = "Manage Inventory";
            CanManageInventorycheckBox.UseVisualStyleBackColor = true;

            CanManageStockcheckBox.AutoSize = true;
            CanManageStockcheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageStockcheckBox.Text = "Manage Stock";
            CanManageStockcheckBox.UseVisualStyleBackColor = true;

            CanManageSupplierscheckBox.AutoSize = true;
            CanManageSupplierscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageSupplierscheckBox.Text = "Manage Suppliers";
            CanManageSupplierscheckBox.UseVisualStyleBackColor = true;

            CanReceiveShipmentscheckBox.AutoSize = true;
            CanReceiveShipmentscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanReceiveShipmentscheckBox.Text = "Receive Shipments";
            CanReceiveShipmentscheckBox.UseVisualStyleBackColor = true;

            CanTransferStockcheckBox.AutoSize = true;
            CanTransferStockcheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanTransferStockcheckBox.Text = "Transfer Stock";
            CanTransferStockcheckBox.UseVisualStyleBackColor = true;

            CanAdjustStockcheckBox.AutoSize = true;
            CanAdjustStockcheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanAdjustStockcheckBox.Text = "Adjust Stock";
            CanAdjustStockcheckBox.UseVisualStyleBackColor = true;

            CanWriteOffDamagedcheckBox.AutoSize = true;
            CanWriteOffDamagedcheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanWriteOffDamagedcheckBox.Text = "Write Off Damaged";
            CanWriteOffDamagedcheckBox.UseVisualStyleBackColor = true;

            labelNotes.AutoSize = true;
            labelNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            labelNotes.Text = "Notes";
            labelNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            NotestextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            NotestextBox.Multiline = true;
            NotestextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // section4GroupBox
            section4GroupBox.BackColor = System.Drawing.Color.White;
            section4GroupBox.Controls.Add(section4Table);
            section4GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section4GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section4GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section4GroupBox.Location = new System.Drawing.Point(4, 868);
            section4GroupBox.Name = "section4GroupBox";
            section4GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section4GroupBox.Size = new System.Drawing.Size(760, 275);
            section4GroupBox.TabIndex = 2;
            section4GroupBox.TabStop = false;
            section4GroupBox.Text = "Section 4: Security, Scanner PIN, Shift && Lockout Controls (Admin)";

            section4Table.ColumnCount = 4;
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section4Table.Controls.Add(label2FAEnabled, 0, 0);
            section4Table.Controls.Add(TwoFactorEnabledcheckBox, 1, 0);
            section4Table.Controls.Add(label2FAMethod, 2, 0);
            section4Table.Controls.Add(TwoFactorMethodcomboBox, 3, 0);
            section4Table.Controls.Add(labelPinCode, 0, 1);
            section4Table.Controls.Add(PinCodetextBox, 1, 1);
            section4Table.Controls.Add(labelMustChangePassword, 2, 1);
            section4Table.Controls.Add(MustChangePasswordcheckBox, 3, 1);
            section4Table.Controls.Add(labelPasswordChangedAt, 0, 2);
            section4Table.Controls.Add(PasswordChangedAtdateTimePicker, 1, 2);
            section4Table.Controls.Add(labelPasswordExpiresAt, 2, 2);
            section4Table.Controls.Add(PasswordExpiresAtdateTimePicker, 3, 2);
            section4Table.Controls.Add(labelFailedAttempts, 0, 3);
            section4Table.Controls.Add(FailedLoginAttemptsnumericUpDown, 1, 3);
            section4Table.Controls.Add(labelIsLockedOut, 2, 3);
            section4Table.Controls.Add(IsLockedOutcheckBox, 3, 3);
            section4Table.Controls.Add(labelLockoutEndAt, 0, 4);
            section4Table.Controls.Add(LockoutEndAtdateTimePicker, 1, 4);
            section4Table.Controls.Add(labelLastLoginIP, 2, 4);
            section4Table.Controls.Add(LastLoginIPtextBox, 3, 4);
            section4Table.Controls.Add(labelShiftStart, 0, 5);
            section4Table.Controls.Add(ShiftStartTimedateTimePicker, 1, 5);
            section4Table.Controls.Add(labelShiftEnd, 2, 5);
            section4Table.Controls.Add(ShiftEndTimedateTimePicker, 3, 5);
            section4Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section4Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section4Table.Location = new System.Drawing.Point(12, 25);
            section4Table.Name = "section4Table";
            section4Table.RowCount = 6;
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.Size = new System.Drawing.Size(736, 238);
            section4Table.TabIndex = 0;

            label2FAEnabled.AutoSize = true;
            label2FAEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            label2FAEnabled.Text = "2FA Enabled";
            label2FAEnabled.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            TwoFactorEnabledcheckBox.AutoSize = true;
            TwoFactorEnabledcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            TwoFactorEnabledcheckBox.Text = "Require 2FA";
            TwoFactorEnabledcheckBox.UseVisualStyleBackColor = true;

            label2FAMethod.AutoSize = true;
            label2FAMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            label2FAMethod.Text = "2FA Method";
            label2FAMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            TwoFactorMethodcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            TwoFactorMethodcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            TwoFactorMethodcomboBox.Items.AddRange(new object[] { "None", "Email", "SMS", "Authenticator" });

            labelPinCode.AutoSize = true;
            labelPinCode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPinCode.Text = "Scanner PIN";
            labelPinCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            PinCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            PinCodetextBox.MaxLength = 12;
            PinCodetextBox.PlaceholderText = "Leave blank to keep";
            PinCodetextBox.UseSystemPasswordChar = true;

            labelMustChangePassword.AutoSize = true;
            labelMustChangePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMustChangePassword.Text = "Password Policy";
            labelMustChangePassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MustChangePasswordcheckBox.AutoSize = true;
            MustChangePasswordcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            MustChangePasswordcheckBox.Text = "Must Change on Login";
            MustChangePasswordcheckBox.UseVisualStyleBackColor = true;

            labelPasswordChangedAt.AutoSize = true;
            labelPasswordChangedAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPasswordChangedAt.Text = "Password Changed";
            labelPasswordChangedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            PasswordChangedAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            PasswordChangedAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            PasswordChangedAtdateTimePicker.ShowCheckBox = true;

            labelPasswordExpiresAt.AutoSize = true;
            labelPasswordExpiresAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPasswordExpiresAt.Text = "Password Expires";
            labelPasswordExpiresAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            PasswordExpiresAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            PasswordExpiresAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            PasswordExpiresAtdateTimePicker.ShowCheckBox = true;

            labelFailedAttempts.AutoSize = true;
            labelFailedAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            labelFailedAttempts.Text = "Failed Logins";
            labelFailedAttempts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            FailedLoginAttemptsnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            FailedLoginAttemptsnumericUpDown.Maximum = new decimal(new int[] { 100, 0, 0, 0 });

            labelIsLockedOut.AutoSize = true;
            labelIsLockedOut.Dock = System.Windows.Forms.DockStyle.Fill;
            labelIsLockedOut.Text = "Lock Status";
            labelIsLockedOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            IsLockedOutcheckBox.AutoSize = true;
            IsLockedOutcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            IsLockedOutcheckBox.Text = "Account Locked Out";
            IsLockedOutcheckBox.UseVisualStyleBackColor = true;

            labelLockoutEndAt.AutoSize = true;
            labelLockoutEndAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLockoutEndAt.Text = "Lockout End";
            labelLockoutEndAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            LockoutEndAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            LockoutEndAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            LockoutEndAtdateTimePicker.ShowCheckBox = true;

            labelLastLoginIP.AutoSize = true;
            labelLastLoginIP.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLastLoginIP.Text = "Last Login IP";
            labelLastLoginIP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            LastLoginIPtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            LastLoginIPtextBox.MaxLength = 64;

            labelShiftStart.AutoSize = true;
            labelShiftStart.Dock = System.Windows.Forms.DockStyle.Fill;
            labelShiftStart.Text = "Shift Start";
            labelShiftStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ShiftStartTimedateTimePicker.CustomFormat = "HH:mm";
            ShiftStartTimedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            ShiftStartTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            ShiftStartTimedateTimePicker.ShowCheckBox = true;
            ShiftStartTimedateTimePicker.ShowUpDown = true;

            labelShiftEnd.AutoSize = true;
            labelShiftEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            labelShiftEnd.Text = "Shift End";
            labelShiftEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            ShiftEndTimedateTimePicker.CustomFormat = "HH:mm";
            ShiftEndTimedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            ShiftEndTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            ShiftEndTimedateTimePicker.ShowCheckBox = true;
            ShiftEndTimedateTimePicker.ShowUpDown = true;

            // InventoryStaffManagerGUI
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1360, 820);
            Controls.Add(mainSplitContainer);
            Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1080, 680);
            Name = "InventoryStaffManagerGUI";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Inventory Staff Manager - SuperMart Pro";
            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)InventoryStaffDataGridView).EndInit();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            leftHeaderPanel.ResumeLayout(false);
            leftHeaderPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            actionFooterPanel.ResumeLayout(false);
            DetailscrollPanel.ResumeLayout(false);
            section4GroupBox.ResumeLayout(false);
            section4Table.ResumeLayout(false);
            section4Table.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FailedLoginAttemptsnumericUpDown).EndInit();
            section3GroupBox.ResumeLayout(false);
            section3Table.ResumeLayout(false);
            section3Table.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MonthlySalarynumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxStockAdjustmentValuenumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxWriteOffAmountnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxPurchaseReceiveAmountnumericUpDown).EndInit();
            permissionsPanel.ResumeLayout(false);
            permissionsPanel.PerformLayout();
            section1GroupBox.ResumeLayout(false);
            section1Table.ResumeLayout(false);
            section1Table.PerformLayout();
            actingAdminPanel.ResumeLayout(false);
            actingAdminPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel leftHeaderPanel;
        private System.Windows.Forms.Label DirectoryTitlelabel;
        private System.Windows.Forms.Button AddNewbutton;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.TextBox SearchtextBox;
        private System.Windows.Forms.Button Searchbutton;
        private System.Windows.Forms.Button ClearSearchbutton;
        private System.Windows.Forms.CheckBox ActiveOnlycheckBox;
        private System.Windows.Forms.Label StatusSummarylabel;
        private System.Windows.Forms.DataGridView InventoryStaffDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStaffID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranchID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWarehouse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsActive;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel actingAdminPanel;
        private System.Windows.Forms.Label labelActingAdmin;
        private System.Windows.Forms.ComboBox ActingAdmincomboBox;
        private System.Windows.Forms.Label ActingAdminRolelabel;
        private System.Windows.Forms.Button Reloadbutton;
        private System.Windows.Forms.Panel actionFooterPanel;
        private System.Windows.Forms.Button Savebutton;
        private System.Windows.Forms.Button Deletebutton;
        private System.Windows.Forms.Button ClearSelectionbutton;
        private System.Windows.Forms.Panel DetailscrollPanel;
        private System.Windows.Forms.GroupBox section1GroupBox;
        private System.Windows.Forms.TableLayoutPanel section1Table;
        private System.Windows.Forms.Label labelStaffID;
        private System.Windows.Forms.TextBox InventoryStaffIDtextBox;
        private System.Windows.Forms.Label labelUserID;
        private System.Windows.Forms.TextBox UserIDtextBox;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox UsernametextBox;
        private System.Windows.Forms.Label labelFullName;
        private System.Windows.Forms.TextBox FullNametextBox;
        private System.Windows.Forms.Label labelBranch;
        private System.Windows.Forms.TextBox BranchtextBox;
        private System.Windows.Forms.Label labelRole;
        private System.Windows.Forms.TextBox RoletextBox;
        private System.Windows.Forms.Label labelSubRole;
        private System.Windows.Forms.TextBox SubRoletextBox;
        private System.Windows.Forms.Label labelContactInfo;
        private System.Windows.Forms.TextBox ContactInfotextBox;
        private System.Windows.Forms.Label CreatedUpdatedlabel;
        private System.Windows.Forms.GroupBox section3GroupBox;
        private System.Windows.Forms.Label Section3Restrictionlabel;
        private System.Windows.Forms.TableLayoutPanel section3Table;
        private System.Windows.Forms.Label labelDesignation;
        private System.Windows.Forms.ComboBox DesignationcomboBox;
        private System.Windows.Forms.Label labelDepartment;
        private System.Windows.Forms.TextBox DepartmenttextBox;
        private System.Windows.Forms.Label labelNationalID;
        private System.Windows.Forms.TextBox NationalIDtextBox;
        private System.Windows.Forms.Label labelEmploymentType;
        private System.Windows.Forms.ComboBox EmploymentTypecomboBox;
        private System.Windows.Forms.Label labelMonthlySalary;
        private System.Windows.Forms.NumericUpDown MonthlySalarynumericUpDown;
        private System.Windows.Forms.Label labelIsActive;
        private System.Windows.Forms.CheckBox IsActivecheckBox;
        private System.Windows.Forms.Label labelEmergencyName;
        private System.Windows.Forms.TextBox EmergencyContactNametextBox;
        private System.Windows.Forms.Label labelEmergencyPhone;
        private System.Windows.Forms.TextBox EmergencyContactPhonetextBox;
        private System.Windows.Forms.Label labelJoiningDate;
        private System.Windows.Forms.DateTimePicker JoiningDatedateTimePicker;
        private System.Windows.Forms.Label labelTerminationDate;
        private System.Windows.Forms.DateTimePicker TerminationDatedateTimePicker;
        private System.Windows.Forms.Label labelReportsToManager;
        private System.Windows.Forms.ComboBox ReportsToManagercomboBox;
        private System.Windows.Forms.Label labelWarehouseCode;
        private System.Windows.Forms.TextBox AssignedWarehouseCodetextBox;
        private System.Windows.Forms.Label labelZone;
        private System.Windows.Forms.TextBox AssignedZonetextBox;
        private System.Windows.Forms.Label labelMaxStockAdjust;
        private System.Windows.Forms.NumericUpDown MaxStockAdjustmentValuenumericUpDown;
        private System.Windows.Forms.Label labelMaxWriteOff;
        private System.Windows.Forms.NumericUpDown MaxWriteOffAmountnumericUpDown;
        private System.Windows.Forms.Label labelMaxPurchaseReceive;
        private System.Windows.Forms.NumericUpDown MaxPurchaseReceiveAmountnumericUpDown;
        private System.Windows.Forms.Label labelResetPassword;
        private System.Windows.Forms.TextBox ResetPasswordtextBox;
        private System.Windows.Forms.Label labelConfirmResetPassword;
        private System.Windows.Forms.TextBox ConfirmResetPasswordtextBox;
        private System.Windows.Forms.Label labelPermissions;
        private System.Windows.Forms.FlowLayoutPanel permissionsPanel;
        private System.Windows.Forms.CheckBox CanManageProductscheckBox;
        private System.Windows.Forms.CheckBox CanManageInventorycheckBox;
        private System.Windows.Forms.CheckBox CanManageStockcheckBox;
        private System.Windows.Forms.CheckBox CanManageSupplierscheckBox;
        private System.Windows.Forms.CheckBox CanReceiveShipmentscheckBox;
        private System.Windows.Forms.CheckBox CanTransferStockcheckBox;
        private System.Windows.Forms.CheckBox CanAdjustStockcheckBox;
        private System.Windows.Forms.CheckBox CanWriteOffDamagedcheckBox;
        private System.Windows.Forms.Label labelNotes;
        private System.Windows.Forms.TextBox NotestextBox;
        private System.Windows.Forms.GroupBox section4GroupBox;
        private System.Windows.Forms.TableLayoutPanel section4Table;
        private System.Windows.Forms.Label label2FAEnabled;
        private System.Windows.Forms.CheckBox TwoFactorEnabledcheckBox;
        private System.Windows.Forms.Label label2FAMethod;
        private System.Windows.Forms.ComboBox TwoFactorMethodcomboBox;
        private System.Windows.Forms.Label labelPinCode;
        private System.Windows.Forms.TextBox PinCodetextBox;
        private System.Windows.Forms.Label labelMustChangePassword;
        private System.Windows.Forms.CheckBox MustChangePasswordcheckBox;
        private System.Windows.Forms.Label labelPasswordChangedAt;
        private System.Windows.Forms.DateTimePicker PasswordChangedAtdateTimePicker;
        private System.Windows.Forms.Label labelPasswordExpiresAt;
        private System.Windows.Forms.DateTimePicker PasswordExpiresAtdateTimePicker;
        private System.Windows.Forms.Label labelFailedAttempts;
        private System.Windows.Forms.NumericUpDown FailedLoginAttemptsnumericUpDown;
        private System.Windows.Forms.Label labelIsLockedOut;
        private System.Windows.Forms.CheckBox IsLockedOutcheckBox;
        private System.Windows.Forms.Label labelLockoutEndAt;
        private System.Windows.Forms.DateTimePicker LockoutEndAtdateTimePicker;
        private System.Windows.Forms.Label labelLastLoginIP;
        private System.Windows.Forms.TextBox LastLoginIPtextBox;
        private System.Windows.Forms.Label labelShiftStart;
        private System.Windows.Forms.DateTimePicker ShiftStartTimedateTimePicker;
        private System.Windows.Forms.Label labelShiftEnd;
        private System.Windows.Forms.DateTimePicker ShiftEndTimedateTimePicker;
    }
}
