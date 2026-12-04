namespace SuperMart_Pro.View.Accountant
{
    partial class AccountantManagerGUI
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
            mainSplitContainer = new System.Windows.Forms.SplitContainer();
            leftPanel = new System.Windows.Forms.Panel();
            AccountantDataGridView = new System.Windows.Forms.DataGridView();
            colAccountantID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBranchID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCostCenter = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            labelIsActive = new System.Windows.Forms.Label();
            IsActivecheckBox = new System.Windows.Forms.CheckBox();
            labelEmergencyName = new System.Windows.Forms.Label();
            EmergencyContactNametextBox = new System.Windows.Forms.TextBox();
            labelEmergencyPhone = new System.Windows.Forms.Label();
            EmergencyContactPhonetextBox = new System.Windows.Forms.TextBox();
            labelJoiningDate = new System.Windows.Forms.Label();
            JoiningDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelTerminationDate = new System.Windows.Forms.Label();
            TerminationDatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            labelReportsToAdmin = new System.Windows.Forms.Label();
            ReportsToAdmincomboBox = new System.Windows.Forms.ComboBox();
            labelCostCenter = new System.Windows.Forms.Label();
            AssignedCostCenterCodetextBox = new System.Windows.Forms.TextBox();
            labelCertID = new System.Windows.Forms.Label();
            CertificationIDtextBox = new System.Windows.Forms.TextBox();
            labelLedgerScope = new System.Windows.Forms.Label();
            FiscalLedgerScopecomboBox = new System.Windows.Forms.ComboBox();
            labelMaxExpense = new System.Windows.Forms.Label();
            MaxExpenseEntryAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxJournal = new System.Windows.Forms.Label();
            MaxJournalAdjustmentAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxPayout = new System.Windows.Forms.Label();
            MaxSupplierPayoutAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelMaxPettyCash = new System.Windows.Forms.Label();
            MaxPettyCashReconciliationAmountnumericUpDown = new System.Windows.Forms.NumericUpDown();
            labelResetPassword = new System.Windows.Forms.Label();
            ResetPasswordtextBox = new System.Windows.Forms.TextBox();
            labelConfirmResetPassword = new System.Windows.Forms.Label();
            ConfirmResetPasswordtextBox = new System.Windows.Forms.TextBox();
            labelPermissions = new System.Windows.Forms.Label();
            permissionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            CanManageExpensescheckBox = new System.Windows.Forms.CheckBox();
            CanApproveExpensescheckBox = new System.Windows.Forms.CheckBox();
            CanViewBranchReportscheckBox = new System.Windows.Forms.CheckBox();
            CanViewReportscheckBox = new System.Windows.Forms.CheckBox();
            CanExportDatacheckBox = new System.Windows.Forms.CheckBox();
            CanAuditCashRegisterscheckBox = new System.Windows.Forms.CheckBox();
            CanManageTaxCompliancecheckBox = new System.Windows.Forms.CheckBox();
            CanReconcileSupplierscheckBox = new System.Windows.Forms.CheckBox();
            labelNotes = new System.Windows.Forms.Label();
            NotestextBox = new System.Windows.Forms.TextBox();
            Section3Restrictionlabel = new System.Windows.Forms.Label();
            section1GroupBox = new System.Windows.Forms.GroupBox();
            section1Table = new System.Windows.Forms.TableLayoutPanel();
            labelAccountantID = new System.Windows.Forms.Label();
            AccountantIDtextBox = new System.Windows.Forms.TextBox();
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
            ((System.ComponentModel.ISupportInitialize)AccountantDataGridView).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)MaxExpenseEntryAmountnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxJournalAdjustmentAmountnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxSupplierPayoutAmountnumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MaxPettyCashReconciliationAmountnumericUpDown).BeginInit();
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
            leftPanel.Controls.Add(AccountantDataGridView);
            leftPanel.Controls.Add(StatusSummarylabel);
            leftPanel.Controls.Add(searchPanel);
            leftPanel.Controls.Add(leftHeaderPanel);
            leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            leftPanel.Padding = new System.Windows.Forms.Padding(12);

            leftHeaderPanel.Controls.Add(AddNewbutton);
            leftHeaderPanel.Controls.Add(DirectoryTitlelabel);
            leftHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            leftHeaderPanel.Size = new System.Drawing.Size(516, 44);

            DirectoryTitlelabel.AutoSize = true;
            DirectoryTitlelabel.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            DirectoryTitlelabel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            DirectoryTitlelabel.Location = new System.Drawing.Point(2, 8);
            DirectoryTitlelabel.Text = "Accountant Directory";

            AddNewbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            AddNewbutton.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            AddNewbutton.FlatAppearance.BorderSize = 0;
            AddNewbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            AddNewbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            AddNewbutton.ForeColor = System.Drawing.Color.White;
            AddNewbutton.Location = new System.Drawing.Point(364, 5);
            AddNewbutton.Size = new System.Drawing.Size(150, 34);
            AddNewbutton.Text = "+ Add Accountant";
            AddNewbutton.UseVisualStyleBackColor = false;

            searchPanel.Controls.Add(ActiveOnlycheckBox);
            searchPanel.Controls.Add(ClearSearchbutton);
            searchPanel.Controls.Add(Searchbutton);
            searchPanel.Controls.Add(SearchtextBox);
            searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            searchPanel.Size = new System.Drawing.Size(516, 66);

            SearchtextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SearchtextBox.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            SearchtextBox.Location = new System.Drawing.Point(2, 6);
            SearchtextBox.PlaceholderText = "Search by ID, Name, Username, Cost Center, Cert ID...";
            SearchtextBox.Size = new System.Drawing.Size(344, 24);

            Searchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Searchbutton.BackColor = System.Drawing.Color.FromArgb(24, 49, 83);
            Searchbutton.FlatAppearance.BorderSize = 0;
            Searchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Searchbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Searchbutton.ForeColor = System.Drawing.Color.White;
            Searchbutton.Location = new System.Drawing.Point(354, 4);
            Searchbutton.Size = new System.Drawing.Size(78, 28);
            Searchbutton.Text = "Search";
            Searchbutton.UseVisualStyleBackColor = false;

            ClearSearchbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ClearSearchbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            ClearSearchbutton.FlatAppearance.BorderSize = 0;
            ClearSearchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearSearchbutton.Font = new System.Drawing.Font("Times New Roman", 9F);
            ClearSearchbutton.ForeColor = System.Drawing.Color.FromArgb(40, 50, 65);
            ClearSearchbutton.Location = new System.Drawing.Point(438, 4);
            ClearSearchbutton.Size = new System.Drawing.Size(76, 28);
            ClearSearchbutton.Text = "Clear";
            ClearSearchbutton.UseVisualStyleBackColor = false;

            ActiveOnlycheckBox.AutoSize = true;
            ActiveOnlycheckBox.Font = new System.Drawing.Font("Times New Roman", 9F);
            ActiveOnlycheckBox.Location = new System.Drawing.Point(2, 39);
            ActiveOnlycheckBox.Text = "Active Accountants Only";
            ActiveOnlycheckBox.UseVisualStyleBackColor = true;

            StatusSummarylabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            StatusSummarylabel.Font = new System.Drawing.Font("Times New Roman", 9F);
            StatusSummarylabel.ForeColor = System.Drawing.Color.FromArgb(80, 95, 110);
            StatusSummarylabel.Size = new System.Drawing.Size(516, 26);
            StatusSummarylabel.Text = "0 records loaded.";
            StatusSummarylabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            AccountantDataGridView.AllowUserToAddRows = false;
            AccountantDataGridView.AllowUserToDeleteRows = false;
            AccountantDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            AccountantDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 250, 252);
            AccountantDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            AccountantDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AccountantDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colAccountantID,
                colFullName,
                colUsername,
                colBranchID,
                colCostCenter,
                colIsActive
            });
            AccountantDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            AccountantDataGridView.MultiSelect = false;
            AccountantDataGridView.ReadOnly = true;
            AccountantDataGridView.RowHeadersVisible = false;
            AccountantDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            colAccountantID.DataPropertyName = "AccountantID";
            colAccountantID.FillWeight = 85F;
            colAccountantID.HeaderText = "Accountant ID";
            colAccountantID.Name = "colAccountantID";
            colAccountantID.ReadOnly = true;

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

            colCostCenter.DataPropertyName = "AssignedCostCenterCode";
            colCostCenter.FillWeight = 80F;
            colCostCenter.HeaderText = "Cost Center";
            colCostCenter.Name = "colCostCenter";
            colCostCenter.ReadOnly = true;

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
            rightPanel.Padding = new System.Windows.Forms.Padding(12);

            actingAdminPanel.BackColor = System.Drawing.Color.White;
            actingAdminPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            actingAdminPanel.Controls.Add(Reloadbutton);
            actingAdminPanel.Controls.Add(ActingAdminRolelabel);
            actingAdminPanel.Controls.Add(ActingAdmincomboBox);
            actingAdminPanel.Controls.Add(labelActingAdmin);
            actingAdminPanel.Dock = System.Windows.Forms.DockStyle.Top;
            actingAdminPanel.Size = new System.Drawing.Size(790, 56);

            labelActingAdmin.AutoSize = true;
            labelActingAdmin.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            labelActingAdmin.Location = new System.Drawing.Point(12, 18);
            labelActingAdmin.Text = "Acting Admin:";

            ActingAdmincomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ActingAdmincomboBox.Font = new System.Drawing.Font("Times New Roman", 9.5F);
            ActingAdmincomboBox.Location = new System.Drawing.Point(118, 14);
            ActingAdmincomboBox.Size = new System.Drawing.Size(290, 24);

            ActingAdminRolelabel.AutoSize = true;
            ActingAdminRolelabel.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            ActingAdminRolelabel.Location = new System.Drawing.Point(420, 18);
            ActingAdminRolelabel.Text = "Privilege: None";

            Reloadbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Reloadbutton.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            Reloadbutton.FlatAppearance.BorderSize = 0;
            Reloadbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Reloadbutton.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            Reloadbutton.Location = new System.Drawing.Point(680, 12);
            Reloadbutton.Size = new System.Drawing.Size(96, 30);
            Reloadbutton.Text = "Refresh All";
            Reloadbutton.UseVisualStyleBackColor = false;

            actionFooterPanel.BackColor = System.Drawing.Color.White;
            actionFooterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            actionFooterPanel.Controls.Add(ClearSelectionbutton);
            actionFooterPanel.Controls.Add(Deletebutton);
            actionFooterPanel.Controls.Add(Savebutton);
            actionFooterPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            actionFooterPanel.Size = new System.Drawing.Size(790, 56);

            Savebutton.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            Savebutton.FlatAppearance.BorderSize = 0;
            Savebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Savebutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            Savebutton.ForeColor = System.Drawing.Color.White;
            Savebutton.Location = new System.Drawing.Point(14, 10);
            Savebutton.Size = new System.Drawing.Size(160, 35);
            Savebutton.Text = "Save Changes";
            Savebutton.UseVisualStyleBackColor = false;

            Deletebutton.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            Deletebutton.FlatAppearance.BorderSize = 0;
            Deletebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Deletebutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            Deletebutton.ForeColor = System.Drawing.Color.White;
            Deletebutton.Location = new System.Drawing.Point(186, 10);
            Deletebutton.Size = new System.Drawing.Size(160, 35);
            Deletebutton.Text = "Delete Accountant";
            Deletebutton.UseVisualStyleBackColor = false;

            ClearSelectionbutton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ClearSelectionbutton.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            ClearSelectionbutton.FlatAppearance.BorderSize = 0;
            ClearSelectionbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ClearSelectionbutton.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            ClearSelectionbutton.ForeColor = System.Drawing.Color.White;
            ClearSelectionbutton.Location = new System.Drawing.Point(640, 10);
            ClearSelectionbutton.Size = new System.Drawing.Size(134, 35);
            ClearSelectionbutton.Text = "Clear Form";
            ClearSelectionbutton.UseVisualStyleBackColor = false;

            DetailscrollPanel.AutoScroll = true;
            DetailscrollPanel.Controls.Add(section4GroupBox);
            DetailscrollPanel.Controls.Add(section3GroupBox);
            DetailscrollPanel.Controls.Add(section1GroupBox);
            DetailscrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            DetailscrollPanel.Padding = new System.Windows.Forms.Padding(4, 8, 8, 8);

            // section1GroupBox
            section1GroupBox.BackColor = System.Drawing.Color.White;
            section1GroupBox.Controls.Add(section1Table);
            section1GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section1GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section1GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section1GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section1GroupBox.Size = new System.Drawing.Size(760, 240);
            section1GroupBox.Text = "Section 1: Identity && Account Summary (Read-Only)";

            section1Table.ColumnCount = 4;
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            section1Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section1Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section1Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section1Table.RowCount = 5;
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section1Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));

            labelAccountantID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelAccountantID.Text = "Accountant ID";
            labelAccountantID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelAccountantID, 0, 0);
            AccountantIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AccountantIDtextBox.ReadOnly = true;
            AccountantIDtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(AccountantIDtextBox, 1, 0);

            labelUserID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelUserID.Text = "User ID";
            labelUserID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelUserID, 2, 0);
            UserIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            UserIDtextBox.ReadOnly = true;
            UserIDtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(UserIDtextBox, 3, 0);

            labelUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            labelUsername.Text = "Username";
            labelUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelUsername, 0, 1);
            UsernametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            UsernametextBox.ReadOnly = true;
            UsernametextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(UsernametextBox, 1, 1);

            labelFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelFullName.Text = "Full Name";
            labelFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelFullName, 2, 1);
            FullNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            FullNametextBox.ReadOnly = true;
            FullNametextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(FullNametextBox, 3, 1);

            labelBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            labelBranch.Text = "Branch";
            labelBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelBranch, 0, 2);
            BranchtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            BranchtextBox.ReadOnly = true;
            BranchtextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(BranchtextBox, 1, 2);

            labelRole.Dock = System.Windows.Forms.DockStyle.Fill;
            labelRole.Text = "Role";
            labelRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelRole, 2, 2);
            RoletextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            RoletextBox.ReadOnly = true;
            RoletextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(RoletextBox, 3, 2);

            labelSubRole.Dock = System.Windows.Forms.DockStyle.Fill;
            labelSubRole.Text = "Sub-Role";
            labelSubRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelSubRole, 0, 3);
            SubRoletextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            SubRoletextBox.ReadOnly = true;
            SubRoletextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(SubRoletextBox, 1, 3);

            labelContactInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            labelContactInfo.Text = "Phone / Email";
            labelContactInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(labelContactInfo, 2, 3);
            ContactInfotextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ContactInfotextBox.ReadOnly = true;
            ContactInfotextBox.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            section1Table.Controls.Add(ContactInfotextBox, 3, 3);

            CreatedUpdatedlabel.Dock = System.Windows.Forms.DockStyle.Fill;
            CreatedUpdatedlabel.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125);
            CreatedUpdatedlabel.Text = "Audit metadata will appear when an accountant record is selected.";
            CreatedUpdatedlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section1Table.Controls.Add(CreatedUpdatedlabel, 0, 4);
            section1Table.SetColumnSpan(CreatedUpdatedlabel, 4);

            // section3GroupBox
            section3GroupBox.BackColor = System.Drawing.Color.White;
            section3GroupBox.Controls.Add(section3Table);
            section3GroupBox.Controls.Add(Section3Restrictionlabel);
            section3GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section3GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section3GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section3GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section3GroupBox.Size = new System.Drawing.Size(760, 660);
            section3GroupBox.Text = "Section 3: Finance Governance, Authority Limits && Accounting Rights (SuperAdmin Only)";

            Section3Restrictionlabel.Dock = System.Windows.Forms.DockStyle.Top;
            Section3Restrictionlabel.Font = new System.Drawing.Font("Times New Roman", 8.8F, System.Drawing.FontStyle.Italic);
            Section3Restrictionlabel.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            Section3Restrictionlabel.Size = new System.Drawing.Size(736, 22);
            Section3Restrictionlabel.Text = "Read-only for standard Admins; select a SuperAdmin to modify Section 3.";

            section3Table.ColumnCount = 4;
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            section3Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section3Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section3Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section3Table.RowCount = 12;
            section3Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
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

            labelDesignation.Dock = System.Windows.Forms.DockStyle.Fill;
            labelDesignation.Text = "Designation";
            labelDesignation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelDesignation, 0, 0);
            DesignationcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            DesignationcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            section3Table.Controls.Add(DesignationcomboBox, 1, 0);

            labelDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
            labelDepartment.Text = "Department";
            labelDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelDepartment, 2, 0);
            DepartmenttextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            DepartmenttextBox.MaxLength = 100;
            section3Table.Controls.Add(DepartmenttextBox, 3, 0);

            labelNationalID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelNationalID.Text = "National ID";
            labelNationalID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelNationalID, 0, 1);
            NationalIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            NationalIDtextBox.MaxLength = 50;
            section3Table.Controls.Add(NationalIDtextBox, 1, 1);

            labelEmploymentType.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmploymentType.Text = "Employment Type";
            labelEmploymentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelEmploymentType, 2, 1);
            EmploymentTypecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmploymentTypecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            EmploymentTypecomboBox.Items.AddRange(new object[] { "Full-Time", "Part-Time", "Contract", "Probation" });
            section3Table.Controls.Add(EmploymentTypecomboBox, 3, 1);

            labelMonthlySalary.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMonthlySalary.Text = "Monthly Salary";
            labelMonthlySalary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelMonthlySalary, 0, 2);
            MonthlySalarynumericUpDown.DecimalPlaces = 2;
            MonthlySalarynumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MonthlySalarynumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MonthlySalarynumericUpDown.ThousandsSeparator = true;
            section3Table.Controls.Add(MonthlySalarynumericUpDown, 1, 2);

            labelIsActive.Dock = System.Windows.Forms.DockStyle.Fill;
            labelIsActive.Text = "Account Status";
            labelIsActive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelIsActive, 2, 2);
            IsActivecheckBox.AutoSize = true;
            IsActivecheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            IsActivecheckBox.Text = "Is Active";
            section3Table.Controls.Add(IsActivecheckBox, 3, 2);

            labelEmergencyName.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmergencyName.Text = "Emergency Name";
            labelEmergencyName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelEmergencyName, 0, 3);
            EmergencyContactNametextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmergencyContactNametextBox.MaxLength = 150;
            section3Table.Controls.Add(EmergencyContactNametextBox, 1, 3);

            labelEmergencyPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            labelEmergencyPhone.Text = "Emergency Phone";
            labelEmergencyPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelEmergencyPhone, 2, 3);
            EmergencyContactPhonetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            EmergencyContactPhonetextBox.MaxLength = 25;
            section3Table.Controls.Add(EmergencyContactPhonetextBox, 3, 3);

            labelJoiningDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelJoiningDate.Text = "Joining Date";
            labelJoiningDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelJoiningDate, 0, 4);
            JoiningDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            JoiningDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            JoiningDatedateTimePicker.ShowCheckBox = true;
            section3Table.Controls.Add(JoiningDatedateTimePicker, 1, 4);

            labelTerminationDate.Dock = System.Windows.Forms.DockStyle.Fill;
            labelTerminationDate.Text = "Termination Date";
            labelTerminationDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelTerminationDate, 2, 4);
            TerminationDatedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            TerminationDatedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            TerminationDatedateTimePicker.ShowCheckBox = true;
            section3Table.Controls.Add(TerminationDatedateTimePicker, 3, 4);

            labelReportsToAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            labelReportsToAdmin.Text = "Reports To Admin";
            labelReportsToAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelReportsToAdmin, 0, 5);
            ReportsToAdmincomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ReportsToAdmincomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            section3Table.Controls.Add(ReportsToAdmincomboBox, 1, 5);

            labelCostCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            labelCostCenter.Text = "Cost Center Code";
            labelCostCenter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelCostCenter, 2, 5);
            AssignedCostCenterCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            AssignedCostCenterCodetextBox.MaxLength = 50;
            section3Table.Controls.Add(AssignedCostCenterCodetextBox, 3, 5);

            labelCertID.Dock = System.Windows.Forms.DockStyle.Fill;
            labelCertID.Text = "Certification ID";
            labelCertID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelCertID, 0, 6);
            CertificationIDtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            CertificationIDtextBox.MaxLength = 80;
            section3Table.Controls.Add(CertificationIDtextBox, 1, 6);

            labelLedgerScope.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLedgerScope.Text = "Fiscal Ledger Scope";
            labelLedgerScope.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelLedgerScope, 2, 6);
            FiscalLedgerScopecomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            FiscalLedgerScopecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            FiscalLedgerScopecomboBox.Items.AddRange(new object[] { "Branch Only", "Multi-Branch", "Enterprise" });
            section3Table.Controls.Add(FiscalLedgerScopecomboBox, 3, 6);

            labelMaxExpense.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxExpense.Text = "Max Expense Entry";
            labelMaxExpense.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelMaxExpense, 0, 7);
            MaxExpenseEntryAmountnumericUpDown.DecimalPlaces = 2;
            MaxExpenseEntryAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxExpenseEntryAmountnumericUpDown.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            MaxExpenseEntryAmountnumericUpDown.ThousandsSeparator = true;
            section3Table.Controls.Add(MaxExpenseEntryAmountnumericUpDown, 1, 7);

            labelMaxJournal.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxJournal.Text = "Max Journal Adj.";
            labelMaxJournal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelMaxJournal, 2, 7);
            MaxJournalAdjustmentAmountnumericUpDown.DecimalPlaces = 2;
            MaxJournalAdjustmentAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxJournalAdjustmentAmountnumericUpDown.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            MaxJournalAdjustmentAmountnumericUpDown.ThousandsSeparator = true;
            section3Table.Controls.Add(MaxJournalAdjustmentAmountnumericUpDown, 3, 7);

            labelMaxPayout.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxPayout.Text = "Max Supplier Payout";
            labelMaxPayout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelMaxPayout, 0, 8);
            MaxSupplierPayoutAmountnumericUpDown.DecimalPlaces = 2;
            MaxSupplierPayoutAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxSupplierPayoutAmountnumericUpDown.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            MaxSupplierPayoutAmountnumericUpDown.ThousandsSeparator = true;
            section3Table.Controls.Add(MaxSupplierPayoutAmountnumericUpDown, 1, 8);

            labelMaxPettyCash.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMaxPettyCash.Text = "Max Petty Cash Audit";
            labelMaxPettyCash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelMaxPettyCash, 2, 8);
            MaxPettyCashReconciliationAmountnumericUpDown.DecimalPlaces = 2;
            MaxPettyCashReconciliationAmountnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            MaxPettyCashReconciliationAmountnumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MaxPettyCashReconciliationAmountnumericUpDown.ThousandsSeparator = true;
            section3Table.Controls.Add(MaxPettyCashReconciliationAmountnumericUpDown, 3, 8);

            labelResetPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelResetPassword.Text = "Reset Password";
            labelResetPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelResetPassword, 0, 9);
            ResetPasswordtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ResetPasswordtextBox.PlaceholderText = "Leave blank to keep";
            ResetPasswordtextBox.UseSystemPasswordChar = true;
            section3Table.Controls.Add(ResetPasswordtextBox, 1, 9);

            labelConfirmResetPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelConfirmResetPassword.Text = "Confirm Password";
            labelConfirmResetPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section3Table.Controls.Add(labelConfirmResetPassword, 2, 9);
            ConfirmResetPasswordtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            ConfirmResetPasswordtextBox.PlaceholderText = "Repeat new password";
            ConfirmResetPasswordtextBox.UseSystemPasswordChar = true;
            section3Table.Controls.Add(ConfirmResetPasswordtextBox, 3, 9);

            labelPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPermissions.Text = "Finance Rights";
            labelPermissions.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            section3Table.Controls.Add(labelPermissions, 0, 10);

            permissionsPanel.Controls.Add(CanManageExpensescheckBox);
            permissionsPanel.Controls.Add(CanApproveExpensescheckBox);
            permissionsPanel.Controls.Add(CanViewBranchReportscheckBox);
            permissionsPanel.Controls.Add(CanViewReportscheckBox);
            permissionsPanel.Controls.Add(CanExportDatacheckBox);
            permissionsPanel.Controls.Add(CanAuditCashRegisterscheckBox);
            permissionsPanel.Controls.Add(CanManageTaxCompliancecheckBox);
            permissionsPanel.Controls.Add(CanReconcileSupplierscheckBox);
            permissionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            section3Table.Controls.Add(permissionsPanel, 1, 10);
            section3Table.SetColumnSpan(permissionsPanel, 3);

            CanManageExpensescheckBox.AutoSize = true;
            CanManageExpensescheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageExpensescheckBox.Text = "Manage Expenses";
            CanApproveExpensescheckBox.AutoSize = true;
            CanApproveExpensescheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanApproveExpensescheckBox.Text = "Approve Expenses";
            CanViewBranchReportscheckBox.AutoSize = true;
            CanViewBranchReportscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanViewBranchReportscheckBox.Text = "View Branch Reports";
            CanViewReportscheckBox.AutoSize = true;
            CanViewReportscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanViewReportscheckBox.Text = "View Reports";
            CanExportDatacheckBox.AutoSize = true;
            CanExportDatacheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanExportDatacheckBox.Text = "Export Data";
            CanAuditCashRegisterscheckBox.AutoSize = true;
            CanAuditCashRegisterscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanAuditCashRegisterscheckBox.Text = "Audit Registers";
            CanManageTaxCompliancecheckBox.AutoSize = true;
            CanManageTaxCompliancecheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanManageTaxCompliancecheckBox.Text = "Tax && VAT Compliance";
            CanReconcileSupplierscheckBox.AutoSize = true;
            CanReconcileSupplierscheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            CanReconcileSupplierscheckBox.Text = "Reconcile Suppliers";

            labelNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            labelNotes.Text = "Notes";
            labelNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            section3Table.Controls.Add(labelNotes, 0, 11);
            NotestextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            NotestextBox.Multiline = true;
            NotestextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            section3Table.Controls.Add(NotestextBox, 1, 11);
            section3Table.SetColumnSpan(NotestextBox, 3);

            // section4GroupBox
            section4GroupBox.BackColor = System.Drawing.Color.White;
            section4GroupBox.Controls.Add(section4Table);
            section4GroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            section4GroupBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            section4GroupBox.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            section4GroupBox.Padding = new System.Windows.Forms.Padding(12);
            section4GroupBox.Size = new System.Drawing.Size(760, 275);
            section4GroupBox.Text = "Section 4: Security, Finance PIN, Shift && Lockout Controls (Admin)";

            section4Table.ColumnCount = 4;
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            section4Table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            section4Table.Dock = System.Windows.Forms.DockStyle.Fill;
            section4Table.Font = new System.Drawing.Font("Times New Roman", 9.2F);
            section4Table.RowCount = 6;
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            section4Table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));

            label2FAEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            label2FAEnabled.Text = "2FA Enabled";
            label2FAEnabled.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(label2FAEnabled, 0, 0);
            TwoFactorEnabledcheckBox.AutoSize = true;
            TwoFactorEnabledcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            TwoFactorEnabledcheckBox.Text = "Require 2FA";
            section4Table.Controls.Add(TwoFactorEnabledcheckBox, 1, 0);

            label2FAMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            label2FAMethod.Text = "2FA Method";
            label2FAMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(label2FAMethod, 2, 0);
            TwoFactorMethodcomboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            TwoFactorMethodcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            TwoFactorMethodcomboBox.Items.AddRange(new object[] { "None", "Email", "SMS", "Authenticator" });
            section4Table.Controls.Add(TwoFactorMethodcomboBox, 3, 0);

            labelPinCode.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPinCode.Text = "Finance PIN";
            labelPinCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelPinCode, 0, 1);
            PinCodetextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            PinCodetextBox.MaxLength = 12;
            PinCodetextBox.PlaceholderText = "Leave blank to keep";
            PinCodetextBox.UseSystemPasswordChar = true;
            section4Table.Controls.Add(PinCodetextBox, 1, 1);

            labelMustChangePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            labelMustChangePassword.Text = "Password Policy";
            labelMustChangePassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelMustChangePassword, 2, 1);
            MustChangePasswordcheckBox.AutoSize = true;
            MustChangePasswordcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            MustChangePasswordcheckBox.Text = "Must Change on Login";
            section4Table.Controls.Add(MustChangePasswordcheckBox, 3, 1);

            labelPasswordChangedAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPasswordChangedAt.Text = "Password Changed";
            labelPasswordChangedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelPasswordChangedAt, 0, 2);
            PasswordChangedAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            PasswordChangedAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            PasswordChangedAtdateTimePicker.ShowCheckBox = true;
            section4Table.Controls.Add(PasswordChangedAtdateTimePicker, 1, 2);

            labelPasswordExpiresAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelPasswordExpiresAt.Text = "Password Expires";
            labelPasswordExpiresAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelPasswordExpiresAt, 2, 2);
            PasswordExpiresAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            PasswordExpiresAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            PasswordExpiresAtdateTimePicker.ShowCheckBox = true;
            section4Table.Controls.Add(PasswordExpiresAtdateTimePicker, 3, 2);

            labelFailedAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            labelFailedAttempts.Text = "Failed Logins";
            labelFailedAttempts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelFailedAttempts, 0, 3);
            FailedLoginAttemptsnumericUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            FailedLoginAttemptsnumericUpDown.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            section4Table.Controls.Add(FailedLoginAttemptsnumericUpDown, 1, 3);

            labelIsLockedOut.Dock = System.Windows.Forms.DockStyle.Fill;
            labelIsLockedOut.Text = "Lock Status";
            labelIsLockedOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelIsLockedOut, 2, 3);
            IsLockedOutcheckBox.AutoSize = true;
            IsLockedOutcheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            IsLockedOutcheckBox.Text = "Account Locked Out";
            section4Table.Controls.Add(IsLockedOutcheckBox, 3, 3);

            labelLockoutEndAt.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLockoutEndAt.Text = "Lockout End";
            labelLockoutEndAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelLockoutEndAt, 0, 4);
            LockoutEndAtdateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            LockoutEndAtdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            LockoutEndAtdateTimePicker.ShowCheckBox = true;
            section4Table.Controls.Add(LockoutEndAtdateTimePicker, 1, 4);

            labelLastLoginIP.Dock = System.Windows.Forms.DockStyle.Fill;
            labelLastLoginIP.Text = "Last Login IP";
            labelLastLoginIP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelLastLoginIP, 2, 4);
            LastLoginIPtextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            LastLoginIPtextBox.MaxLength = 64;
            section4Table.Controls.Add(LastLoginIPtextBox, 3, 4);

            labelShiftStart.Dock = System.Windows.Forms.DockStyle.Fill;
            labelShiftStart.Text = "Shift Start";
            labelShiftStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelShiftStart, 0, 5);
            ShiftStartTimedateTimePicker.CustomFormat = "HH:mm";
            ShiftStartTimedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            ShiftStartTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            ShiftStartTimedateTimePicker.ShowCheckBox = true;
            ShiftStartTimedateTimePicker.ShowUpDown = true;
            section4Table.Controls.Add(ShiftStartTimedateTimePicker, 1, 5);

            labelShiftEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            labelShiftEnd.Text = "Shift End";
            labelShiftEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            section4Table.Controls.Add(labelShiftEnd, 2, 5);
            ShiftEndTimedateTimePicker.CustomFormat = "HH:mm";
            ShiftEndTimedateTimePicker.Dock = System.Windows.Forms.DockStyle.Fill;
            ShiftEndTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            ShiftEndTimedateTimePicker.ShowCheckBox = true;
            ShiftEndTimedateTimePicker.ShowUpDown = true;
            section4Table.Controls.Add(ShiftEndTimedateTimePicker, 3, 5);

            // AccountantManagerGUI
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1360, 820);
            Controls.Add(mainSplitContainer);
            Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1080, 680);
            Name = "AccountantManagerGUI";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Accountant Manager - SuperMart Pro";

            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)AccountantDataGridView).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)MaxExpenseEntryAmountnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxJournalAdjustmentAmountnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxSupplierPayoutAmountnumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)MaxPettyCashReconciliationAmountnumericUpDown).EndInit();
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
        private System.Windows.Forms.DataGridView AccountantDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccountantID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranchID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostCenter;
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
        private System.Windows.Forms.Label labelAccountantID;
        private System.Windows.Forms.TextBox AccountantIDtextBox;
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
        private System.Windows.Forms.Label labelReportsToAdmin;
        private System.Windows.Forms.ComboBox ReportsToAdmincomboBox;
        private System.Windows.Forms.Label labelCostCenter;
        private System.Windows.Forms.TextBox AssignedCostCenterCodetextBox;
        private System.Windows.Forms.Label labelCertID;
        private System.Windows.Forms.TextBox CertificationIDtextBox;
        private System.Windows.Forms.Label labelLedgerScope;
        private System.Windows.Forms.ComboBox FiscalLedgerScopecomboBox;
        private System.Windows.Forms.Label labelMaxExpense;
        private System.Windows.Forms.NumericUpDown MaxExpenseEntryAmountnumericUpDown;
        private System.Windows.Forms.Label labelMaxJournal;
        private System.Windows.Forms.NumericUpDown MaxJournalAdjustmentAmountnumericUpDown;
        private System.Windows.Forms.Label labelMaxPayout;
        private System.Windows.Forms.NumericUpDown MaxSupplierPayoutAmountnumericUpDown;
        private System.Windows.Forms.Label labelMaxPettyCash;
        private System.Windows.Forms.NumericUpDown MaxPettyCashReconciliationAmountnumericUpDown;
        private System.Windows.Forms.Label labelResetPassword;
        private System.Windows.Forms.TextBox ResetPasswordtextBox;
        private System.Windows.Forms.Label labelConfirmResetPassword;
        private System.Windows.Forms.TextBox ConfirmResetPasswordtextBox;
        private System.Windows.Forms.Label labelPermissions;
        private System.Windows.Forms.FlowLayoutPanel permissionsPanel;
        private System.Windows.Forms.CheckBox CanManageExpensescheckBox;
        private System.Windows.Forms.CheckBox CanApproveExpensescheckBox;
        private System.Windows.Forms.CheckBox CanViewBranchReportscheckBox;
        private System.Windows.Forms.CheckBox CanViewReportscheckBox;
        private System.Windows.Forms.CheckBox CanExportDatacheckBox;
        private System.Windows.Forms.CheckBox CanAuditCashRegisterscheckBox;
        private System.Windows.Forms.CheckBox CanManageTaxCompliancecheckBox;
        private System.Windows.Forms.CheckBox CanReconcileSupplierscheckBox;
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
