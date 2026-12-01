namespace SuperMart_Pro.View.Branch
{
    partial class BranchManagementGUI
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
            rootLayoutPanel = new TableLayoutPanel();
            headerPanel = new Panel();
            headerTitleLabel = new Label();
            headerSubtitleLabel = new Label();
            mainSplitContainer = new SplitContainer();
            leftScrollPanel = new Panel();
            formCardPanel = new Panel();
            formTable = new TableLayoutPanel();
            lblSectionIdentity = new Label();
            BranchIDlabel = new Label();
            BranchIDtextBox = new TextBox();
            BranchIDErrorlabel = new Label();
            BranchCodelabel = new Label();
            BranchCodetextBox = new TextBox();
            BranchCodeErrorlabel = new Label();
            BranchNamelabel = new Label();
            BranchNametextBox = new TextBox();
            BranchNameErrorlabel = new Label();
            BranchTypelabel = new Label();
            BranchTypecomboBox = new ComboBox();
            BranchTypeErrorlabel = new Label();
            lblSectionLocation = new Label();
            BranchAddresslabel = new Label();
            BranchAddressrichTextBox = new RichTextBox();
            BranchAddressErrorlabel = new Label();
            Citylabel = new Label();
            CitytextBox = new TextBox();
            Regionlabel = new Label();
            RegiontextBox = new TextBox();
            Countrylabel = new Label();
            CountrytextBox = new TextBox();
            BranchZiplabel = new Label();
            BranchZiptextBox = new TextBox();
            BranchZipErrorlabel = new Label();
            lblSectionContact = new Label();
            BranchPhonelabel = new Label();
            BranchPhonetextBox = new TextBox();
            BranchPhoneErrorlabel = new Label();
            BranchEmaillabel = new Label();
            BranchEmailtextBox = new TextBox();
            BranchEmailErrorlabel = new Label();
            lblSectionStatus = new Label();
            IsActivecheckBox = new CheckBox();
            ManagerIDlabel = new Label();
            ManagerIDtextBox = new TextBox();
            BranchManagerIDErrorlabel = new Label();
            ParentBranchIDlabel = new Label();
            ParentBranchIDtextBox = new TextBox();
            ParentBranchIDErrorlabel = new Label();
            lblSectionPos = new Label();
            TaxRegistrationNumberlabel = new Label();
            TaxRegistrationNumbertextBox = new TextBox();
            DefaultVatPercentlabel = new Label();
            DefaultVatPercentnumericUpDown = new NumericUpDown();
            CurrencyCodelabel = new Label();
            CurrencyCodetextBox = new TextBox();
            CurrencyCodeErrorlabel = new Label();
            ReceiptHeaderlabel = new Label();
            ReceiptHeaderrichTextBox = new RichTextBox();
            ReceiptFooterlabel = new Label();
            ReceiptFooterrichTextBox = new RichTextBox();
            lblSectionOperations = new Label();
            OpeningDatelabel = new Label();
            datesRowTable = new TableLayoutPanel();
            OpeningDatedateTimePicker = new DateTimePicker();
            ClosingDatelabel = new Label();
            ClosingDatedateTimePicker = new DateTimePicker();
            ClosingDateErrorlabel = new Label();
            OpeningTimelabel = new Label();
            timesRowTable = new TableLayoutPanel();
            OpeningTimedateTimePicker = new DateTimePicker();
            ClosingTimelabel = new Label();
            ClosingTimedateTimePicker = new DateTimePicker();
            TerminalCountlabel = new Label();
            TerminalCountnumericUpDown = new NumericUpDown();
            Noteslabel = new Label();
            NotesrichTextBox = new RichTextBox();
            auditInfoLabel = new Label();
            leftButtonsPanel = new TableLayoutPanel();
            leftButtonsFlowPanel = new FlowLayoutPanel();
            Updatebutton = new Button();
            Deletebutton = new Button();
            Clearbutton = new Button();
            rightPanel = new Panel();
            rightCardPanel = new Panel();
            branchesDataGridView = new DataGridView();
            topSearchPanel = new TableLayoutPanel();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            searchButton = new Button();
            refreshButton = new Button();
            rootLayoutPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            leftScrollPanel.SuspendLayout();
            formCardPanel.SuspendLayout();
            formTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DefaultVatPercentnumericUpDown).BeginInit();
            datesRowTable.SuspendLayout();
            timesRowTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TerminalCountnumericUpDown).BeginInit();
            leftButtonsPanel.SuspendLayout();
            leftButtonsFlowPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            rightCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)branchesDataGridView).BeginInit();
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
            headerTitleLabel.Size = new Size(209, 25);
            headerTitleLabel.TabIndex = 0;
            headerTitleLabel.Text = "Branch Management";
            // 
            // headerSubtitleLabel
            // 
            headerSubtitleLabel.AutoSize = true;
            headerSubtitleLabel.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headerSubtitleLabel.ForeColor = Color.FromArgb(180, 195, 215);
            headerSubtitleLabel.Location = new Point(25, 35);
            headerSubtitleLabel.Name = "headerSubtitleLabel";
            headerSubtitleLabel.Size = new Size(428, 16);
            headerSubtitleLabel.TabIndex = 1;
            headerSubtitleLabel.Text = "Select a branch from the directory to inspect, update, or remove its details";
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
            mainSplitContainer.Panel1.Controls.Add(leftScrollPanel);
            mainSplitContainer.Panel1.Controls.Add(leftButtonsPanel);
            mainSplitContainer.Panel1MinSize = 460;
            // 
            // mainSplitContainer.Panel2
            // 
            mainSplitContainer.Panel2.Controls.Add(rightPanel);
            mainSplitContainer.Panel2MinSize = 480;
            mainSplitContainer.Size = new Size(1433, 706);
            mainSplitContainer.SplitterDistance = 560;
            mainSplitContainer.SplitterWidth = 6;
            mainSplitContainer.TabIndex = 1;
            // 
            // leftScrollPanel
            // 
            leftScrollPanel.AutoScroll = true;
            leftScrollPanel.BackColor = Color.FromArgb(240, 243, 248);
            leftScrollPanel.Controls.Add(formCardPanel);
            leftScrollPanel.Dock = DockStyle.Fill;
            leftScrollPanel.Location = new Point(0, 0);
            leftScrollPanel.Name = "leftScrollPanel";
            leftScrollPanel.Padding = new Padding(14, 14, 10, 14);
            leftScrollPanel.Size = new Size(560, 648);
            leftScrollPanel.TabIndex = 0;
            // 
            // formCardPanel
            // 
            formCardPanel.AutoSize = true;
            formCardPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formCardPanel.BackColor = Color.White;
            formCardPanel.BorderStyle = BorderStyle.FixedSingle;
            formCardPanel.Controls.Add(formTable);
            formCardPanel.Dock = DockStyle.Top;
            formCardPanel.Location = new Point(14, 14);
            formCardPanel.Name = "formCardPanel";
            formCardPanel.Padding = new Padding(16, 14, 16, 14);
            formCardPanel.Size = new Size(519, 1314);
            formCardPanel.TabIndex = 0;
            // 
            // formTable
            // 
            formTable.AutoSize = true;
            formTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formTable.ColumnCount = 2;
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formTable.Controls.Add(lblSectionIdentity, 0, 0);
            formTable.Controls.Add(BranchIDlabel, 0, 1);
            formTable.Controls.Add(BranchIDtextBox, 1, 1);
            formTable.Controls.Add(BranchIDErrorlabel, 1, 2);
            formTable.Controls.Add(BranchCodelabel, 0, 3);
            formTable.Controls.Add(BranchCodetextBox, 1, 3);
            formTable.Controls.Add(BranchCodeErrorlabel, 1, 4);
            formTable.Controls.Add(BranchNamelabel, 0, 5);
            formTable.Controls.Add(BranchNametextBox, 1, 5);
            formTable.Controls.Add(BranchNameErrorlabel, 1, 6);
            formTable.Controls.Add(BranchTypelabel, 0, 7);
            formTable.Controls.Add(BranchTypecomboBox, 1, 7);
            formTable.Controls.Add(BranchTypeErrorlabel, 1, 8);
            formTable.Controls.Add(lblSectionLocation, 0, 9);
            formTable.Controls.Add(BranchAddresslabel, 0, 10);
            formTable.Controls.Add(BranchAddressrichTextBox, 1, 10);
            formTable.Controls.Add(BranchAddressErrorlabel, 1, 11);
            formTable.Controls.Add(Citylabel, 0, 12);
            formTable.Controls.Add(CitytextBox, 1, 12);
            formTable.Controls.Add(Regionlabel, 0, 13);
            formTable.Controls.Add(RegiontextBox, 1, 13);
            formTable.Controls.Add(Countrylabel, 0, 14);
            formTable.Controls.Add(CountrytextBox, 1, 14);
            formTable.Controls.Add(BranchZiplabel, 0, 15);
            formTable.Controls.Add(BranchZiptextBox, 1, 15);
            formTable.Controls.Add(BranchZipErrorlabel, 1, 16);
            formTable.Controls.Add(lblSectionContact, 0, 17);
            formTable.Controls.Add(BranchPhonelabel, 0, 18);
            formTable.Controls.Add(BranchPhonetextBox, 1, 18);
            formTable.Controls.Add(BranchPhoneErrorlabel, 1, 19);
            formTable.Controls.Add(BranchEmaillabel, 0, 20);
            formTable.Controls.Add(BranchEmailtextBox, 1, 20);
            formTable.Controls.Add(BranchEmailErrorlabel, 1, 21);
            formTable.Controls.Add(lblSectionStatus, 0, 22);
            formTable.Controls.Add(IsActivecheckBox, 1, 23);
            formTable.Controls.Add(ManagerIDlabel, 0, 24);
            formTable.Controls.Add(ManagerIDtextBox, 1, 24);
            formTable.Controls.Add(BranchManagerIDErrorlabel, 1, 25);
            formTable.Controls.Add(ParentBranchIDlabel, 0, 26);
            formTable.Controls.Add(ParentBranchIDtextBox, 1, 26);
            formTable.Controls.Add(ParentBranchIDErrorlabel, 1, 27);
            formTable.Controls.Add(lblSectionPos, 0, 28);
            formTable.Controls.Add(TaxRegistrationNumberlabel, 0, 29);
            formTable.Controls.Add(TaxRegistrationNumbertextBox, 1, 29);
            formTable.Controls.Add(DefaultVatPercentlabel, 0, 30);
            formTable.Controls.Add(DefaultVatPercentnumericUpDown, 1, 30);
            formTable.Controls.Add(CurrencyCodelabel, 0, 31);
            formTable.Controls.Add(CurrencyCodetextBox, 1, 31);
            formTable.Controls.Add(CurrencyCodeErrorlabel, 1, 32);
            formTable.Controls.Add(ReceiptHeaderlabel, 0, 33);
            formTable.Controls.Add(ReceiptHeaderrichTextBox, 1, 33);
            formTable.Controls.Add(ReceiptFooterlabel, 0, 34);
            formTable.Controls.Add(ReceiptFooterrichTextBox, 1, 34);
            formTable.Controls.Add(lblSectionOperations, 0, 35);
            formTable.Controls.Add(OpeningDatelabel, 0, 36);
            formTable.Controls.Add(datesRowTable, 1, 36);
            formTable.Controls.Add(ClosingDateErrorlabel, 1, 37);
            formTable.Controls.Add(OpeningTimelabel, 0, 38);
            formTable.Controls.Add(timesRowTable, 1, 38);
            formTable.Controls.Add(TerminalCountlabel, 0, 39);
            formTable.Controls.Add(TerminalCountnumericUpDown, 1, 39);
            formTable.Controls.Add(Noteslabel, 0, 40);
            formTable.Controls.Add(NotesrichTextBox, 1, 40);
            formTable.Controls.Add(auditInfoLabel, 0, 41);
            formTable.Dock = DockStyle.Top;
            formTable.Location = new Point(16, 14);
            formTable.Name = "formTable";
            formTable.RowCount = 42;
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.RowStyles.Add(new RowStyle());
            formTable.Size = new Size(485, 1284);
            formTable.TabIndex = 0;
            // 
            // lblSectionIdentity
            // 
            lblSectionIdentity.AutoSize = true;
            formTable.SetColumnSpan(lblSectionIdentity, 2);
            lblSectionIdentity.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionIdentity.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionIdentity.Location = new Point(4, 2);
            lblSectionIdentity.Margin = new Padding(4, 2, 4, 6);
            lblSectionIdentity.Name = "lblSectionIdentity";
            lblSectionIdentity.Size = new Size(159, 19);
            lblSectionIdentity.TabIndex = 0;
            lblSectionIdentity.Text = "Identity & Classification";
            // 
            // BranchIDlabel
            // 
            BranchIDlabel.Anchor = AnchorStyles.Right;
            BranchIDlabel.AutoSize = true;
            BranchIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchIDlabel.Location = new Point(63, 34);
            BranchIDlabel.Margin = new Padding(2, 6, 8, 4);
            BranchIDlabel.Name = "BranchIDlabel";
            BranchIDlabel.Size = new Size(79, 19);
            BranchIDlabel.TabIndex = 1;
            BranchIDlabel.Text = "Branch ID :";
            // 
            // BranchIDtextBox
            // 
            BranchIDtextBox.BackColor = Color.FromArgb(245, 247, 250);
            BranchIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchIDtextBox.Dock = DockStyle.Fill;
            BranchIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchIDtextBox.Location = new Point(154, 31);
            BranchIDtextBox.Margin = new Padding(4, 4, 4, 3);
            BranchIDtextBox.Name = "BranchIDtextBox";
            BranchIDtextBox.ReadOnly = true;
            BranchIDtextBox.Size = new Size(327, 25);
            BranchIDtextBox.TabIndex = 1;
            // 
            // BranchIDErrorlabel
            // 
            BranchIDErrorlabel.Anchor = AnchorStyles.Left;
            BranchIDErrorlabel.AutoSize = true;
            BranchIDErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchIDErrorlabel.ForeColor = Color.Firebrick;
            BranchIDErrorlabel.Location = new Point(154, 59);
            BranchIDErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchIDErrorlabel.Name = "BranchIDErrorlabel";
            BranchIDErrorlabel.Size = new Size(0, 15);
            BranchIDErrorlabel.TabIndex = 2;
            BranchIDErrorlabel.Visible = false;
            // 
            // BranchCodelabel
            // 
            BranchCodelabel.Anchor = AnchorStyles.Right;
            BranchCodelabel.AutoSize = true;
            BranchCodelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchCodelabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchCodelabel.Location = new Point(45, 84);
            BranchCodelabel.Margin = new Padding(2, 6, 8, 4);
            BranchCodelabel.Name = "BranchCodelabel";
            BranchCodelabel.Size = new Size(97, 19);
            BranchCodelabel.TabIndex = 3;
            BranchCodelabel.Text = "Branch Code :";
            // 
            // BranchCodetextBox
            // 
            BranchCodetextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchCodetextBox.CharacterCasing = CharacterCasing.Upper;
            BranchCodetextBox.Dock = DockStyle.Fill;
            BranchCodetextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchCodetextBox.Location = new Point(154, 81);
            BranchCodetextBox.Margin = new Padding(4, 4, 4, 3);
            BranchCodetextBox.MaxLength = 30;
            BranchCodetextBox.Name = "BranchCodetextBox";
            BranchCodetextBox.Size = new Size(327, 25);
            BranchCodetextBox.TabIndex = 2;
            // 
            // BranchCodeErrorlabel
            // 
            BranchCodeErrorlabel.Anchor = AnchorStyles.Left;
            BranchCodeErrorlabel.AutoSize = true;
            BranchCodeErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchCodeErrorlabel.ForeColor = Color.Firebrick;
            BranchCodeErrorlabel.Location = new Point(154, 109);
            BranchCodeErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchCodeErrorlabel.Name = "BranchCodeErrorlabel";
            BranchCodeErrorlabel.Size = new Size(0, 15);
            BranchCodeErrorlabel.TabIndex = 4;
            BranchCodeErrorlabel.Visible = false;
            // 
            // BranchNamelabel
            // 
            BranchNamelabel.Anchor = AnchorStyles.Right;
            BranchNamelabel.AutoSize = true;
            BranchNamelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchNamelabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchNamelabel.Location = new Point(30, 134);
            BranchNamelabel.Margin = new Padding(2, 6, 8, 4);
            BranchNamelabel.Name = "BranchNamelabel";
            BranchNamelabel.Size = new Size(112, 19);
            BranchNamelabel.TabIndex = 5;
            BranchNamelabel.Text = "Branch Name * :";
            // 
            // BranchNametextBox
            // 
            BranchNametextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchNametextBox.Dock = DockStyle.Fill;
            BranchNametextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchNametextBox.Location = new Point(154, 131);
            BranchNametextBox.Margin = new Padding(4, 4, 4, 3);
            BranchNametextBox.MaxLength = 100;
            BranchNametextBox.Name = "BranchNametextBox";
            BranchNametextBox.Size = new Size(327, 25);
            BranchNametextBox.TabIndex = 3;
            // 
            // BranchNameErrorlabel
            // 
            BranchNameErrorlabel.Anchor = AnchorStyles.Left;
            BranchNameErrorlabel.AutoSize = true;
            BranchNameErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchNameErrorlabel.ForeColor = Color.Firebrick;
            BranchNameErrorlabel.Location = new Point(154, 159);
            BranchNameErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchNameErrorlabel.Name = "BranchNameErrorlabel";
            BranchNameErrorlabel.Size = new Size(0, 15);
            BranchNameErrorlabel.TabIndex = 6;
            BranchNameErrorlabel.Visible = false;
            // 
            // BranchTypelabel
            // 
            BranchTypelabel.Anchor = AnchorStyles.Right;
            BranchTypelabel.AutoSize = true;
            BranchTypelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchTypelabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchTypelabel.Location = new Point(37, 184);
            BranchTypelabel.Margin = new Padding(2, 6, 8, 4);
            BranchTypelabel.Name = "BranchTypelabel";
            BranchTypelabel.Size = new Size(105, 19);
            BranchTypelabel.TabIndex = 7;
            BranchTypelabel.Text = "Branch Type * :";
            // 
            // BranchTypecomboBox
            // 
            BranchTypecomboBox.Dock = DockStyle.Fill;
            BranchTypecomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            BranchTypecomboBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchTypecomboBox.FormattingEnabled = true;
            BranchTypecomboBox.Items.AddRange(new object[] { "Main", "Sub", "Warehouse", "Outlet", "HeadOffice", "Franchise", "Express", "DarkStore" });
            BranchTypecomboBox.Location = new Point(154, 181);
            BranchTypecomboBox.Margin = new Padding(4, 4, 4, 3);
            BranchTypecomboBox.Name = "BranchTypecomboBox";
            BranchTypecomboBox.Size = new Size(327, 25);
            BranchTypecomboBox.TabIndex = 4;
            // 
            // BranchTypeErrorlabel
            // 
            BranchTypeErrorlabel.Anchor = AnchorStyles.Left;
            BranchTypeErrorlabel.AutoSize = true;
            BranchTypeErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchTypeErrorlabel.ForeColor = Color.Firebrick;
            BranchTypeErrorlabel.Location = new Point(154, 209);
            BranchTypeErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchTypeErrorlabel.Name = "BranchTypeErrorlabel";
            BranchTypeErrorlabel.Size = new Size(0, 15);
            BranchTypeErrorlabel.TabIndex = 8;
            BranchTypeErrorlabel.Visible = false;
            // 
            // lblSectionLocation
            // 
            lblSectionLocation.AutoSize = true;
            formTable.SetColumnSpan(lblSectionLocation, 2);
            lblSectionLocation.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionLocation.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionLocation.Location = new Point(4, 241);
            lblSectionLocation.Margin = new Padding(4, 14, 4, 6);
            lblSectionLocation.Name = "lblSectionLocation";
            lblSectionLocation.Size = new Size(67, 19);
            lblSectionLocation.TabIndex = 9;
            lblSectionLocation.Text = "Location";
            // 
            // BranchAddresslabel
            // 
            BranchAddresslabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BranchAddresslabel.AutoSize = true;
            BranchAddresslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchAddresslabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchAddresslabel.Location = new Point(17, 274);
            BranchAddresslabel.Margin = new Padding(2, 8, 8, 4);
            BranchAddresslabel.Name = "BranchAddresslabel";
            BranchAddresslabel.Size = new Size(125, 19);
            BranchAddresslabel.TabIndex = 10;
            BranchAddresslabel.Text = "Branch Address * :";
            // 
            // BranchAddressrichTextBox
            // 
            BranchAddressrichTextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchAddressrichTextBox.Dock = DockStyle.Fill;
            BranchAddressrichTextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchAddressrichTextBox.Location = new Point(154, 270);
            BranchAddressrichTextBox.Margin = new Padding(4, 4, 4, 3);
            BranchAddressrichTextBox.MaxLength = 255;
            BranchAddressrichTextBox.MinimumSize = new Size(0, 50);
            BranchAddressrichTextBox.Name = "BranchAddressrichTextBox";
            BranchAddressrichTextBox.Size = new Size(327, 50);
            BranchAddressrichTextBox.TabIndex = 5;
            BranchAddressrichTextBox.Text = "";
            // 
            // BranchAddressErrorlabel
            // 
            BranchAddressErrorlabel.Anchor = AnchorStyles.Left;
            BranchAddressErrorlabel.AutoSize = true;
            BranchAddressErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchAddressErrorlabel.ForeColor = Color.Firebrick;
            BranchAddressErrorlabel.Location = new Point(154, 323);
            BranchAddressErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchAddressErrorlabel.Name = "BranchAddressErrorlabel";
            BranchAddressErrorlabel.Size = new Size(0, 15);
            BranchAddressErrorlabel.TabIndex = 11;
            BranchAddressErrorlabel.Visible = false;
            // 
            // Citylabel
            // 
            Citylabel.Anchor = AnchorStyles.Right;
            Citylabel.AutoSize = true;
            Citylabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Citylabel.ForeColor = Color.FromArgb(40, 48, 60);
            Citylabel.Location = new Point(101, 348);
            Citylabel.Margin = new Padding(2, 6, 8, 4);
            Citylabel.Name = "Citylabel";
            Citylabel.Size = new Size(41, 19);
            Citylabel.TabIndex = 12;
            Citylabel.Text = "City :";
            // 
            // CitytextBox
            // 
            CitytextBox.BorderStyle = BorderStyle.FixedSingle;
            CitytextBox.Dock = DockStyle.Fill;
            CitytextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CitytextBox.Location = new Point(154, 345);
            CitytextBox.Margin = new Padding(4, 4, 4, 3);
            CitytextBox.MaxLength = 100;
            CitytextBox.Name = "CitytextBox";
            CitytextBox.Size = new Size(327, 25);
            CitytextBox.TabIndex = 6;
            // 
            // Regionlabel
            // 
            Regionlabel.Anchor = AnchorStyles.Right;
            Regionlabel.AutoSize = true;
            Regionlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Regionlabel.ForeColor = Color.FromArgb(40, 48, 60);
            Regionlabel.Location = new Point(84, 380);
            Regionlabel.Margin = new Padding(2, 6, 8, 4);
            Regionlabel.Name = "Regionlabel";
            Regionlabel.Size = new Size(58, 19);
            Regionlabel.TabIndex = 13;
            Regionlabel.Text = "Region :";
            // 
            // RegiontextBox
            // 
            RegiontextBox.BorderStyle = BorderStyle.FixedSingle;
            RegiontextBox.Dock = DockStyle.Fill;
            RegiontextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiontextBox.Location = new Point(154, 377);
            RegiontextBox.Margin = new Padding(4, 4, 4, 3);
            RegiontextBox.MaxLength = 100;
            RegiontextBox.Name = "RegiontextBox";
            RegiontextBox.Size = new Size(327, 25);
            RegiontextBox.TabIndex = 7;
            // 
            // Countrylabel
            // 
            Countrylabel.Anchor = AnchorStyles.Right;
            Countrylabel.AutoSize = true;
            Countrylabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Countrylabel.ForeColor = Color.FromArgb(40, 48, 60);
            Countrylabel.Location = new Point(77, 412);
            Countrylabel.Margin = new Padding(2, 6, 8, 4);
            Countrylabel.Name = "Countrylabel";
            Countrylabel.Size = new Size(65, 19);
            Countrylabel.TabIndex = 14;
            Countrylabel.Text = "Country :";
            // 
            // CountrytextBox
            // 
            CountrytextBox.BorderStyle = BorderStyle.FixedSingle;
            CountrytextBox.Dock = DockStyle.Fill;
            CountrytextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CountrytextBox.Location = new Point(154, 409);
            CountrytextBox.Margin = new Padding(4, 4, 4, 3);
            CountrytextBox.MaxLength = 100;
            CountrytextBox.Name = "CountrytextBox";
            CountrytextBox.Size = new Size(327, 25);
            CountrytextBox.TabIndex = 8;
            // 
            // BranchZiplabel
            // 
            BranchZiplabel.Anchor = AnchorStyles.Right;
            BranchZiplabel.AutoSize = true;
            BranchZiplabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchZiplabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchZiplabel.Location = new Point(47, 444);
            BranchZiplabel.Margin = new Padding(2, 6, 8, 4);
            BranchZiplabel.Name = "BranchZiplabel";
            BranchZiplabel.Size = new Size(95, 19);
            BranchZiplabel.TabIndex = 15;
            BranchZiplabel.Text = "Branch Zip * :";
            // 
            // BranchZiptextBox
            // 
            BranchZiptextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchZiptextBox.Dock = DockStyle.Fill;
            BranchZiptextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchZiptextBox.Location = new Point(154, 441);
            BranchZiptextBox.Margin = new Padding(4, 4, 4, 3);
            BranchZiptextBox.MaxLength = 20;
            BranchZiptextBox.Name = "BranchZiptextBox";
            BranchZiptextBox.Size = new Size(327, 25);
            BranchZiptextBox.TabIndex = 9;
            // 
            // BranchZipErrorlabel
            // 
            BranchZipErrorlabel.Anchor = AnchorStyles.Left;
            BranchZipErrorlabel.AutoSize = true;
            BranchZipErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchZipErrorlabel.ForeColor = Color.Firebrick;
            BranchZipErrorlabel.Location = new Point(154, 469);
            BranchZipErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchZipErrorlabel.Name = "BranchZipErrorlabel";
            BranchZipErrorlabel.Size = new Size(0, 15);
            BranchZipErrorlabel.TabIndex = 16;
            BranchZipErrorlabel.Visible = false;
            // 
            // lblSectionContact
            // 
            lblSectionContact.AutoSize = true;
            formTable.SetColumnSpan(lblSectionContact, 2);
            lblSectionContact.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionContact.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionContact.Location = new Point(4, 501);
            lblSectionContact.Margin = new Padding(4, 14, 4, 6);
            lblSectionContact.Name = "lblSectionContact";
            lblSectionContact.Size = new Size(61, 19);
            lblSectionContact.TabIndex = 17;
            lblSectionContact.Text = "Contact";
            // 
            // BranchPhonelabel
            // 
            BranchPhonelabel.Anchor = AnchorStyles.Right;
            BranchPhonelabel.AutoSize = true;
            BranchPhonelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchPhonelabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchPhonelabel.Location = new Point(29, 533);
            BranchPhonelabel.Margin = new Padding(2, 6, 8, 4);
            BranchPhonelabel.Name = "BranchPhonelabel";
            BranchPhonelabel.Size = new Size(113, 19);
            BranchPhonelabel.TabIndex = 18;
            BranchPhonelabel.Text = "Branch Phone * :";
            // 
            // BranchPhonetextBox
            // 
            BranchPhonetextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchPhonetextBox.Dock = DockStyle.Fill;
            BranchPhonetextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchPhonetextBox.Location = new Point(154, 530);
            BranchPhonetextBox.Margin = new Padding(4, 4, 4, 3);
            BranchPhonetextBox.MaxLength = 20;
            BranchPhonetextBox.Name = "BranchPhonetextBox";
            BranchPhonetextBox.Size = new Size(327, 25);
            BranchPhonetextBox.TabIndex = 10;
            // 
            // BranchPhoneErrorlabel
            // 
            BranchPhoneErrorlabel.Anchor = AnchorStyles.Left;
            BranchPhoneErrorlabel.AutoSize = true;
            BranchPhoneErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchPhoneErrorlabel.ForeColor = Color.Firebrick;
            BranchPhoneErrorlabel.Location = new Point(154, 558);
            BranchPhoneErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchPhoneErrorlabel.Name = "BranchPhoneErrorlabel";
            BranchPhoneErrorlabel.Size = new Size(0, 15);
            BranchPhoneErrorlabel.TabIndex = 19;
            BranchPhoneErrorlabel.Visible = false;
            // 
            // BranchEmaillabel
            // 
            BranchEmaillabel.Anchor = AnchorStyles.Right;
            BranchEmaillabel.AutoSize = true;
            BranchEmaillabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchEmaillabel.ForeColor = Color.FromArgb(40, 48, 60);
            BranchEmaillabel.Location = new Point(34, 583);
            BranchEmaillabel.Margin = new Padding(2, 6, 8, 4);
            BranchEmaillabel.Name = "BranchEmaillabel";
            BranchEmaillabel.Size = new Size(108, 19);
            BranchEmaillabel.TabIndex = 20;
            BranchEmaillabel.Text = "Branch Email * :";
            // 
            // BranchEmailtextBox
            // 
            BranchEmailtextBox.BorderStyle = BorderStyle.FixedSingle;
            BranchEmailtextBox.Dock = DockStyle.Fill;
            BranchEmailtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchEmailtextBox.Location = new Point(154, 580);
            BranchEmailtextBox.Margin = new Padding(4, 4, 4, 3);
            BranchEmailtextBox.MaxLength = 100;
            BranchEmailtextBox.Name = "BranchEmailtextBox";
            BranchEmailtextBox.Size = new Size(327, 25);
            BranchEmailtextBox.TabIndex = 11;
            // 
            // BranchEmailErrorlabel
            // 
            BranchEmailErrorlabel.Anchor = AnchorStyles.Left;
            BranchEmailErrorlabel.AutoSize = true;
            BranchEmailErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchEmailErrorlabel.ForeColor = Color.Firebrick;
            BranchEmailErrorlabel.Location = new Point(154, 608);
            BranchEmailErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchEmailErrorlabel.Name = "BranchEmailErrorlabel";
            BranchEmailErrorlabel.Size = new Size(0, 15);
            BranchEmailErrorlabel.TabIndex = 21;
            BranchEmailErrorlabel.Visible = false;
            // 
            // lblSectionStatus
            // 
            lblSectionStatus.AutoSize = true;
            formTable.SetColumnSpan(lblSectionStatus, 2);
            lblSectionStatus.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionStatus.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionStatus.Location = new Point(4, 640);
            lblSectionStatus.Margin = new Padding(4, 14, 4, 6);
            lblSectionStatus.Name = "lblSectionStatus";
            lblSectionStatus.Size = new Size(126, 19);
            lblSectionStatus.TabIndex = 22;
            lblSectionStatus.Text = "Status & Hierarchy";
            // 
            // IsActivecheckBox
            // 
            IsActivecheckBox.Anchor = AnchorStyles.Left;
            IsActivecheckBox.AutoSize = true;
            IsActivecheckBox.Checked = true;
            IsActivecheckBox.CheckState = CheckState.Checked;
            IsActivecheckBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IsActivecheckBox.Location = new Point(154, 669);
            IsActivecheckBox.Margin = new Padding(4);
            IsActivecheckBox.Name = "IsActivecheckBox";
            IsActivecheckBox.Size = new Size(126, 23);
            IsActivecheckBox.TabIndex = 12;
            IsActivecheckBox.Text = "Branch is Active";
            IsActivecheckBox.UseVisualStyleBackColor = true;
            // 
            // ManagerIDlabel
            // 
            ManagerIDlabel.Anchor = AnchorStyles.Right;
            ManagerIDlabel.AutoSize = true;
            ManagerIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ManagerIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            ManagerIDlabel.Location = new Point(52, 703);
            ManagerIDlabel.Margin = new Padding(2, 6, 8, 4);
            ManagerIDlabel.Name = "ManagerIDlabel";
            ManagerIDlabel.Size = new Size(90, 19);
            ManagerIDlabel.TabIndex = 23;
            ManagerIDlabel.Text = "Manager ID :";
            // 
            // ManagerIDtextBox
            // 
            ManagerIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            ManagerIDtextBox.Dock = DockStyle.Fill;
            ManagerIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ManagerIDtextBox.Location = new Point(154, 700);
            ManagerIDtextBox.Margin = new Padding(4, 4, 4, 3);
            ManagerIDtextBox.MaxLength = 50;
            ManagerIDtextBox.Name = "ManagerIDtextBox";
            ManagerIDtextBox.Size = new Size(327, 25);
            ManagerIDtextBox.TabIndex = 13;
            // 
            // BranchManagerIDErrorlabel
            // 
            BranchManagerIDErrorlabel.Anchor = AnchorStyles.Left;
            BranchManagerIDErrorlabel.AutoSize = true;
            BranchManagerIDErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BranchManagerIDErrorlabel.ForeColor = Color.Firebrick;
            BranchManagerIDErrorlabel.Location = new Point(154, 728);
            BranchManagerIDErrorlabel.Margin = new Padding(4, 0, 4, 3);
            BranchManagerIDErrorlabel.Name = "BranchManagerIDErrorlabel";
            BranchManagerIDErrorlabel.Size = new Size(0, 15);
            BranchManagerIDErrorlabel.TabIndex = 24;
            BranchManagerIDErrorlabel.Visible = false;
            // 
            // ParentBranchIDlabel
            // 
            ParentBranchIDlabel.Anchor = AnchorStyles.Right;
            ParentBranchIDlabel.AutoSize = true;
            ParentBranchIDlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentBranchIDlabel.ForeColor = Color.FromArgb(40, 48, 60);
            ParentBranchIDlabel.Location = new Point(20, 753);
            ParentBranchIDlabel.Margin = new Padding(2, 6, 8, 4);
            ParentBranchIDlabel.Name = "ParentBranchIDlabel";
            ParentBranchIDlabel.Size = new Size(122, 19);
            ParentBranchIDlabel.TabIndex = 25;
            ParentBranchIDlabel.Text = "Parent Branch ID :";
            // 
            // ParentBranchIDtextBox
            // 
            ParentBranchIDtextBox.BorderStyle = BorderStyle.FixedSingle;
            ParentBranchIDtextBox.Dock = DockStyle.Fill;
            ParentBranchIDtextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentBranchIDtextBox.Location = new Point(154, 750);
            ParentBranchIDtextBox.Margin = new Padding(4, 4, 4, 3);
            ParentBranchIDtextBox.MaxLength = 50;
            ParentBranchIDtextBox.Name = "ParentBranchIDtextBox";
            ParentBranchIDtextBox.Size = new Size(327, 25);
            ParentBranchIDtextBox.TabIndex = 14;
            // 
            // ParentBranchIDErrorlabel
            // 
            ParentBranchIDErrorlabel.Anchor = AnchorStyles.Left;
            ParentBranchIDErrorlabel.AutoSize = true;
            ParentBranchIDErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ParentBranchIDErrorlabel.ForeColor = Color.Firebrick;
            ParentBranchIDErrorlabel.Location = new Point(154, 778);
            ParentBranchIDErrorlabel.Margin = new Padding(4, 0, 4, 3);
            ParentBranchIDErrorlabel.Name = "ParentBranchIDErrorlabel";
            ParentBranchIDErrorlabel.Size = new Size(0, 15);
            ParentBranchIDErrorlabel.TabIndex = 26;
            ParentBranchIDErrorlabel.Visible = false;
            // 
            // lblSectionPos
            // 
            lblSectionPos.AutoSize = true;
            formTable.SetColumnSpan(lblSectionPos, 2);
            lblSectionPos.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionPos.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionPos.Location = new Point(4, 810);
            lblSectionPos.Margin = new Padding(4, 14, 4, 6);
            lblSectionPos.Name = "lblSectionPos";
            lblSectionPos.Size = new Size(132, 19);
            lblSectionPos.TabIndex = 27;
            lblSectionPos.Text = "POS, Tax & Receipt";
            // 
            // TaxRegistrationNumberlabel
            // 
            TaxRegistrationNumberlabel.Anchor = AnchorStyles.Right;
            TaxRegistrationNumberlabel.AutoSize = true;
            TaxRegistrationNumberlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaxRegistrationNumberlabel.ForeColor = Color.FromArgb(40, 48, 60);
            TaxRegistrationNumberlabel.Location = new Point(18, 842);
            TaxRegistrationNumberlabel.Margin = new Padding(2, 6, 8, 4);
            TaxRegistrationNumberlabel.Name = "TaxRegistrationNumberlabel";
            TaxRegistrationNumberlabel.Size = new Size(124, 19);
            TaxRegistrationNumberlabel.TabIndex = 28;
            TaxRegistrationNumberlabel.Text = "Tax Reg. Number :";
            // 
            // TaxRegistrationNumbertextBox
            // 
            TaxRegistrationNumbertextBox.BorderStyle = BorderStyle.FixedSingle;
            TaxRegistrationNumbertextBox.Dock = DockStyle.Fill;
            TaxRegistrationNumbertextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaxRegistrationNumbertextBox.Location = new Point(154, 839);
            TaxRegistrationNumbertextBox.Margin = new Padding(4, 4, 4, 3);
            TaxRegistrationNumbertextBox.MaxLength = 50;
            TaxRegistrationNumbertextBox.Name = "TaxRegistrationNumbertextBox";
            TaxRegistrationNumbertextBox.Size = new Size(327, 25);
            TaxRegistrationNumbertextBox.TabIndex = 15;
            // 
            // DefaultVatPercentlabel
            // 
            DefaultVatPercentlabel.Anchor = AnchorStyles.Right;
            DefaultVatPercentlabel.AutoSize = true;
            DefaultVatPercentlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DefaultVatPercentlabel.ForeColor = Color.FromArgb(40, 48, 60);
            DefaultVatPercentlabel.Location = new Point(25, 874);
            DefaultVatPercentlabel.Margin = new Padding(2, 6, 8, 4);
            DefaultVatPercentlabel.Name = "DefaultVatPercentlabel";
            DefaultVatPercentlabel.Size = new Size(117, 19);
            DefaultVatPercentlabel.TabIndex = 29;
            DefaultVatPercentlabel.Text = "Default VAT (%) :";
            // 
            // DefaultVatPercentnumericUpDown
            // 
            DefaultVatPercentnumericUpDown.DecimalPlaces = 2;
            DefaultVatPercentnumericUpDown.Dock = DockStyle.Fill;
            DefaultVatPercentnumericUpDown.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DefaultVatPercentnumericUpDown.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            DefaultVatPercentnumericUpDown.Location = new Point(154, 871);
            DefaultVatPercentnumericUpDown.Margin = new Padding(4, 4, 4, 3);
            DefaultVatPercentnumericUpDown.Name = "DefaultVatPercentnumericUpDown";
            DefaultVatPercentnumericUpDown.Size = new Size(327, 25);
            DefaultVatPercentnumericUpDown.TabIndex = 16;
            // 
            // CurrencyCodelabel
            // 
            CurrencyCodelabel.Anchor = AnchorStyles.Right;
            CurrencyCodelabel.AutoSize = true;
            CurrencyCodelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CurrencyCodelabel.ForeColor = Color.FromArgb(40, 48, 60);
            CurrencyCodelabel.Location = new Point(32, 906);
            CurrencyCodelabel.Margin = new Padding(2, 6, 8, 4);
            CurrencyCodelabel.Name = "CurrencyCodelabel";
            CurrencyCodelabel.Size = new Size(110, 19);
            CurrencyCodelabel.TabIndex = 30;
            CurrencyCodelabel.Text = "Currency Code :";
            // 
            // CurrencyCodetextBox
            // 
            CurrencyCodetextBox.BorderStyle = BorderStyle.FixedSingle;
            CurrencyCodetextBox.CharacterCasing = CharacterCasing.Upper;
            CurrencyCodetextBox.Dock = DockStyle.Fill;
            CurrencyCodetextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CurrencyCodetextBox.Location = new Point(154, 903);
            CurrencyCodetextBox.Margin = new Padding(4, 4, 4, 3);
            CurrencyCodetextBox.MaxLength = 3;
            CurrencyCodetextBox.Name = "CurrencyCodetextBox";
            CurrencyCodetextBox.PlaceholderText = "e.g. USD, BDT";
            CurrencyCodetextBox.Size = new Size(327, 25);
            CurrencyCodetextBox.TabIndex = 17;
            // 
            // CurrencyCodeErrorlabel
            // 
            CurrencyCodeErrorlabel.Anchor = AnchorStyles.Left;
            CurrencyCodeErrorlabel.AutoSize = true;
            CurrencyCodeErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CurrencyCodeErrorlabel.ForeColor = Color.Firebrick;
            CurrencyCodeErrorlabel.Location = new Point(154, 931);
            CurrencyCodeErrorlabel.Margin = new Padding(4, 0, 4, 3);
            CurrencyCodeErrorlabel.Name = "CurrencyCodeErrorlabel";
            CurrencyCodeErrorlabel.Size = new Size(0, 15);
            CurrencyCodeErrorlabel.TabIndex = 31;
            CurrencyCodeErrorlabel.Visible = false;
            // 
            // ReceiptHeaderlabel
            // 
            ReceiptHeaderlabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ReceiptHeaderlabel.AutoSize = true;
            ReceiptHeaderlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReceiptHeaderlabel.ForeColor = Color.FromArgb(40, 48, 60);
            ReceiptHeaderlabel.Location = new Point(31, 957);
            ReceiptHeaderlabel.Margin = new Padding(2, 8, 8, 4);
            ReceiptHeaderlabel.Name = "ReceiptHeaderlabel";
            ReceiptHeaderlabel.Size = new Size(111, 19);
            ReceiptHeaderlabel.TabIndex = 32;
            ReceiptHeaderlabel.Text = "Receipt Header :";
            // 
            // ReceiptHeaderrichTextBox
            // 
            ReceiptHeaderrichTextBox.BorderStyle = BorderStyle.FixedSingle;
            ReceiptHeaderrichTextBox.Dock = DockStyle.Fill;
            ReceiptHeaderrichTextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReceiptHeaderrichTextBox.Location = new Point(154, 953);
            ReceiptHeaderrichTextBox.Margin = new Padding(4, 4, 4, 3);
            ReceiptHeaderrichTextBox.MinimumSize = new Size(0, 42);
            ReceiptHeaderrichTextBox.Name = "ReceiptHeaderrichTextBox";
            ReceiptHeaderrichTextBox.Size = new Size(327, 42);
            ReceiptHeaderrichTextBox.TabIndex = 18;
            ReceiptHeaderrichTextBox.Text = "";
            // 
            // ReceiptFooterlabel
            // 
            ReceiptFooterlabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ReceiptFooterlabel.AutoSize = true;
            ReceiptFooterlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReceiptFooterlabel.ForeColor = Color.FromArgb(40, 48, 60);
            ReceiptFooterlabel.Location = new Point(35, 1006);
            ReceiptFooterlabel.Margin = new Padding(2, 8, 8, 4);
            ReceiptFooterlabel.Name = "ReceiptFooterlabel";
            ReceiptFooterlabel.Size = new Size(107, 19);
            ReceiptFooterlabel.TabIndex = 33;
            ReceiptFooterlabel.Text = "Receipt Footer :";
            // 
            // ReceiptFooterrichTextBox
            // 
            ReceiptFooterrichTextBox.BorderStyle = BorderStyle.FixedSingle;
            ReceiptFooterrichTextBox.Dock = DockStyle.Fill;
            ReceiptFooterrichTextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReceiptFooterrichTextBox.Location = new Point(154, 1002);
            ReceiptFooterrichTextBox.Margin = new Padding(4, 4, 4, 3);
            ReceiptFooterrichTextBox.MinimumSize = new Size(0, 42);
            ReceiptFooterrichTextBox.Name = "ReceiptFooterrichTextBox";
            ReceiptFooterrichTextBox.Size = new Size(327, 42);
            ReceiptFooterrichTextBox.TabIndex = 19;
            ReceiptFooterrichTextBox.Text = "";
            // 
            // lblSectionOperations
            // 
            lblSectionOperations.AutoSize = true;
            formTable.SetColumnSpan(lblSectionOperations, 2);
            lblSectionOperations.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionOperations.ForeColor = Color.FromArgb(20, 28, 44);
            lblSectionOperations.Location = new Point(4, 1061);
            lblSectionOperations.Margin = new Padding(4, 14, 4, 6);
            lblSectionOperations.Name = "lblSectionOperations";
            lblSectionOperations.Size = new Size(150, 19);
            lblSectionOperations.TabIndex = 34;
            lblSectionOperations.Text = "Operations & Capacity";
            // 
            // OpeningDatelabel
            // 
            OpeningDatelabel.Anchor = AnchorStyles.Right;
            OpeningDatelabel.AutoSize = true;
            OpeningDatelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningDatelabel.ForeColor = Color.FromArgb(40, 48, 60);
            OpeningDatelabel.Location = new Point(12, 1093);
            OpeningDatelabel.Margin = new Padding(2, 6, 8, 4);
            OpeningDatelabel.Name = "OpeningDatelabel";
            OpeningDatelabel.Size = new Size(130, 19);
            OpeningDatelabel.TabIndex = 35;
            OpeningDatelabel.Text = "Open / Close Date :";
            // 
            // datesRowTable
            // 
            datesRowTable.AutoSize = true;
            datesRowTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            datesRowTable.ColumnCount = 3;
            datesRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            datesRowTable.ColumnStyles.Add(new ColumnStyle());
            datesRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            datesRowTable.Controls.Add(OpeningDatedateTimePicker, 0, 0);
            datesRowTable.Controls.Add(ClosingDatelabel, 1, 0);
            datesRowTable.Controls.Add(ClosingDatedateTimePicker, 2, 0);
            datesRowTable.Dock = DockStyle.Fill;
            datesRowTable.Location = new Point(154, 1090);
            datesRowTable.Margin = new Padding(4, 4, 4, 3);
            datesRowTable.Name = "datesRowTable";
            datesRowTable.RowCount = 1;
            datesRowTable.RowStyles.Add(new RowStyle());
            datesRowTable.Size = new Size(327, 25);
            datesRowTable.TabIndex = 36;
            // 
            // OpeningDatedateTimePicker
            // 
            OpeningDatedateTimePicker.Checked = false;
            OpeningDatedateTimePicker.Dock = DockStyle.Fill;
            OpeningDatedateTimePicker.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningDatedateTimePicker.Format = DateTimePickerFormat.Short;
            OpeningDatedateTimePicker.Location = new Point(0, 0);
            OpeningDatedateTimePicker.Margin = new Padding(0);
            OpeningDatedateTimePicker.Name = "OpeningDatedateTimePicker";
            OpeningDatedateTimePicker.ShowCheckBox = true;
            OpeningDatedateTimePicker.Size = new Size(148, 24);
            OpeningDatedateTimePicker.TabIndex = 20;
            // 
            // ClosingDatelabel
            // 
            ClosingDatelabel.Anchor = AnchorStyles.None;
            ClosingDatelabel.AutoSize = true;
            ClosingDatelabel.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClosingDatelabel.Location = new Point(154, 4);
            ClosingDatelabel.Margin = new Padding(6, 4, 6, 4);
            ClosingDatelabel.Name = "ClosingDatelabel";
            ClosingDatelabel.Size = new Size(19, 17);
            ClosingDatelabel.TabIndex = 21;
            ClosingDatelabel.Text = "to";
            // 
            // ClosingDatedateTimePicker
            // 
            ClosingDatedateTimePicker.Checked = false;
            ClosingDatedateTimePicker.Dock = DockStyle.Fill;
            ClosingDatedateTimePicker.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClosingDatedateTimePicker.Format = DateTimePickerFormat.Short;
            ClosingDatedateTimePicker.Location = new Point(179, 0);
            ClosingDatedateTimePicker.Margin = new Padding(0);
            ClosingDatedateTimePicker.Name = "ClosingDatedateTimePicker";
            ClosingDatedateTimePicker.ShowCheckBox = true;
            ClosingDatedateTimePicker.Size = new Size(148, 24);
            ClosingDatedateTimePicker.TabIndex = 21;
            // 
            // ClosingDateErrorlabel
            // 
            ClosingDateErrorlabel.Anchor = AnchorStyles.Left;
            ClosingDateErrorlabel.AutoSize = true;
            ClosingDateErrorlabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClosingDateErrorlabel.ForeColor = Color.Firebrick;
            ClosingDateErrorlabel.Location = new Point(154, 1118);
            ClosingDateErrorlabel.Margin = new Padding(4, 0, 4, 3);
            ClosingDateErrorlabel.Name = "ClosingDateErrorlabel";
            ClosingDateErrorlabel.Size = new Size(0, 15);
            ClosingDateErrorlabel.TabIndex = 37;
            ClosingDateErrorlabel.Visible = false;
            // 
            // OpeningTimelabel
            // 
            OpeningTimelabel.Anchor = AnchorStyles.Right;
            OpeningTimelabel.AutoSize = true;
            OpeningTimelabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningTimelabel.ForeColor = Color.FromArgb(40, 48, 60);
            OpeningTimelabel.Location = new Point(12, 1143);
            OpeningTimelabel.Margin = new Padding(2, 6, 8, 4);
            OpeningTimelabel.Name = "OpeningTimelabel";
            OpeningTimelabel.Size = new Size(130, 19);
            OpeningTimelabel.TabIndex = 38;
            OpeningTimelabel.Text = "Open / Close Time :";
            // 
            // timesRowTable
            // 
            timesRowTable.AutoSize = true;
            timesRowTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            timesRowTable.ColumnCount = 3;
            timesRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            timesRowTable.ColumnStyles.Add(new ColumnStyle());
            timesRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            timesRowTable.Controls.Add(OpeningTimedateTimePicker, 0, 0);
            timesRowTable.Controls.Add(ClosingTimelabel, 1, 0);
            timesRowTable.Controls.Add(ClosingTimedateTimePicker, 2, 0);
            timesRowTable.Dock = DockStyle.Fill;
            timesRowTable.Location = new Point(154, 1140);
            timesRowTable.Margin = new Padding(4, 4, 4, 3);
            timesRowTable.Name = "timesRowTable";
            timesRowTable.RowCount = 1;
            timesRowTable.RowStyles.Add(new RowStyle());
            timesRowTable.Size = new Size(327, 25);
            timesRowTable.TabIndex = 39;
            // 
            // OpeningTimedateTimePicker
            // 
            OpeningTimedateTimePicker.Checked = false;
            OpeningTimedateTimePicker.Dock = DockStyle.Fill;
            OpeningTimedateTimePicker.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningTimedateTimePicker.Format = DateTimePickerFormat.Time;
            OpeningTimedateTimePicker.Location = new Point(0, 0);
            OpeningTimedateTimePicker.Margin = new Padding(0);
            OpeningTimedateTimePicker.Name = "OpeningTimedateTimePicker";
            OpeningTimedateTimePicker.ShowCheckBox = true;
            OpeningTimedateTimePicker.ShowUpDown = true;
            OpeningTimedateTimePicker.Size = new Size(148, 24);
            OpeningTimedateTimePicker.TabIndex = 22;
            // 
            // ClosingTimelabel
            // 
            ClosingTimelabel.Anchor = AnchorStyles.None;
            ClosingTimelabel.AutoSize = true;
            ClosingTimelabel.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClosingTimelabel.Location = new Point(154, 4);
            ClosingTimelabel.Margin = new Padding(6, 4, 6, 4);
            ClosingTimelabel.Name = "ClosingTimelabel";
            ClosingTimelabel.Size = new Size(19, 17);
            ClosingTimelabel.TabIndex = 23;
            ClosingTimelabel.Text = "to";
            // 
            // ClosingTimedateTimePicker
            // 
            ClosingTimedateTimePicker.Checked = false;
            ClosingTimedateTimePicker.Dock = DockStyle.Fill;
            ClosingTimedateTimePicker.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClosingTimedateTimePicker.Format = DateTimePickerFormat.Time;
            ClosingTimedateTimePicker.Location = new Point(179, 0);
            ClosingTimedateTimePicker.Margin = new Padding(0);
            ClosingTimedateTimePicker.Name = "ClosingTimedateTimePicker";
            ClosingTimedateTimePicker.ShowCheckBox = true;
            ClosingTimedateTimePicker.ShowUpDown = true;
            ClosingTimedateTimePicker.Size = new Size(148, 24);
            ClosingTimedateTimePicker.TabIndex = 23;
            // 
            // TerminalCountlabel
            // 
            TerminalCountlabel.Anchor = AnchorStyles.Right;
            TerminalCountlabel.AutoSize = true;
            TerminalCountlabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TerminalCountlabel.ForeColor = Color.FromArgb(40, 48, 60);
            TerminalCountlabel.Location = new Point(34, 1175);
            TerminalCountlabel.Margin = new Padding(2, 6, 8, 4);
            TerminalCountlabel.Name = "TerminalCountlabel";
            TerminalCountlabel.Size = new Size(108, 19);
            TerminalCountlabel.TabIndex = 40;
            TerminalCountlabel.Text = "Terminal Count :";
            // 
            // TerminalCountnumericUpDown
            // 
            TerminalCountnumericUpDown.Dock = DockStyle.Fill;
            TerminalCountnumericUpDown.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TerminalCountnumericUpDown.Location = new Point(154, 1172);
            TerminalCountnumericUpDown.Margin = new Padding(4, 4, 4, 3);
            TerminalCountnumericUpDown.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            TerminalCountnumericUpDown.Name = "TerminalCountnumericUpDown";
            TerminalCountnumericUpDown.Size = new Size(327, 25);
            TerminalCountnumericUpDown.TabIndex = 24;
            // 
            // Noteslabel
            // 
            Noteslabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Noteslabel.AutoSize = true;
            Noteslabel.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Noteslabel.ForeColor = Color.FromArgb(40, 48, 60);
            Noteslabel.Location = new Point(89, 1208);
            Noteslabel.Margin = new Padding(2, 8, 8, 4);
            Noteslabel.Name = "Noteslabel";
            Noteslabel.Size = new Size(53, 19);
            Noteslabel.TabIndex = 41;
            Noteslabel.Text = "Notes :";
            // 
            // NotesrichTextBox
            // 
            NotesrichTextBox.BorderStyle = BorderStyle.FixedSingle;
            NotesrichTextBox.Dock = DockStyle.Fill;
            NotesrichTextBox.Font = new Font("Times New Roman", 11.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NotesrichTextBox.Location = new Point(154, 1204);
            NotesrichTextBox.Margin = new Padding(4, 4, 4, 3);
            NotesrichTextBox.MinimumSize = new Size(0, 48);
            NotesrichTextBox.Name = "NotesrichTextBox";
            NotesrichTextBox.Size = new Size(327, 48);
            NotesrichTextBox.TabIndex = 25;
            NotesrichTextBox.Text = "";
            // 
            // auditInfoLabel
            // 
            auditInfoLabel.AutoSize = true;
            formTable.SetColumnSpan(auditInfoLabel, 2);
            auditInfoLabel.Font = new Font("Times New Roman", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            auditInfoLabel.ForeColor = Color.FromArgb(110, 120, 135);
            auditInfoLabel.Location = new Point(4, 1267);
            auditInfoLabel.Margin = new Padding(4, 12, 4, 2);
            auditInfoLabel.Name = "auditInfoLabel";
            auditInfoLabel.Size = new Size(0, 15);
            auditInfoLabel.TabIndex = 42;
            // 
            // leftButtonsPanel
            // 
            leftButtonsPanel.BackColor = Color.White;
            leftButtonsPanel.ColumnCount = 1;
            leftButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftButtonsPanel.Controls.Add(leftButtonsFlowPanel, 0, 0);
            leftButtonsPanel.Dock = DockStyle.Bottom;
            leftButtonsPanel.Location = new Point(0, 648);
            leftButtonsPanel.Name = "leftButtonsPanel";
            leftButtonsPanel.RowCount = 1;
            leftButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            leftButtonsPanel.Size = new Size(560, 58);
            leftButtonsPanel.TabIndex = 1;
            // 
            // leftButtonsFlowPanel
            // 
            leftButtonsFlowPanel.Anchor = AnchorStyles.None;
            leftButtonsFlowPanel.AutoSize = true;
            leftButtonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            leftButtonsFlowPanel.Controls.Add(Updatebutton);
            leftButtonsFlowPanel.Controls.Add(Deletebutton);
            leftButtonsFlowPanel.Controls.Add(Clearbutton);
            leftButtonsFlowPanel.Location = new Point(64, 10);
            leftButtonsFlowPanel.Name = "leftButtonsFlowPanel";
            leftButtonsFlowPanel.Size = new Size(432, 37);
            leftButtonsFlowPanel.TabIndex = 0;
            // 
            // Updatebutton
            // 
            Updatebutton.BackColor = Color.RoyalBlue;
            Updatebutton.Cursor = Cursors.Hand;
            Updatebutton.FlatAppearance.BorderSize = 0;
            Updatebutton.FlatStyle = FlatStyle.Flat;
            Updatebutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            Updatebutton.ForeColor = Color.White;
            Updatebutton.Location = new Point(8, 4);
            Updatebutton.Margin = new Padding(8, 4, 8, 4);
            Updatebutton.Name = "Updatebutton";
            Updatebutton.Size = new Size(128, 27);
            Updatebutton.TabIndex = 26;
            Updatebutton.Text = "Update";
            Updatebutton.UseVisualStyleBackColor = false;
            Updatebutton.Click += Updatebutton_Click;
            // 
            // Deletebutton
            // 
            Deletebutton.BackColor = Color.Crimson;
            Deletebutton.Cursor = Cursors.Hand;
            Deletebutton.FlatAppearance.BorderSize = 0;
            Deletebutton.FlatStyle = FlatStyle.Flat;
            Deletebutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            Deletebutton.ForeColor = Color.White;
            Deletebutton.Location = new Point(152, 4);
            Deletebutton.Margin = new Padding(8, 4, 8, 4);
            Deletebutton.Name = "Deletebutton";
            Deletebutton.Size = new Size(128, 29);
            Deletebutton.TabIndex = 27;
            Deletebutton.Text = "Delete";
            Deletebutton.UseVisualStyleBackColor = false;
            Deletebutton.Click += Deletebutton_Click;
            // 
            // Clearbutton
            // 
            Clearbutton.BackColor = Color.DarkGoldenrod;
            Clearbutton.Cursor = Cursors.Hand;
            Clearbutton.FlatAppearance.BorderSize = 0;
            Clearbutton.FlatStyle = FlatStyle.Flat;
            Clearbutton.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            Clearbutton.ForeColor = Color.White;
            Clearbutton.Location = new Point(296, 4);
            Clearbutton.Margin = new Padding(8, 4, 8, 4);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(128, 29);
            Clearbutton.TabIndex = 28;
            Clearbutton.Text = "Clear";
            Clearbutton.UseVisualStyleBackColor = false;
            Clearbutton.Click += Clearbutton_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.FromArgb(240, 243, 248);
            rightPanel.Controls.Add(rightCardPanel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(8, 14, 14, 14);
            rightPanel.Size = new Size(867, 706);
            rightPanel.TabIndex = 0;
            // 
            // rightCardPanel
            // 
            rightCardPanel.BackColor = Color.White;
            rightCardPanel.BorderStyle = BorderStyle.FixedSingle;
            rightCardPanel.Controls.Add(branchesDataGridView);
            rightCardPanel.Controls.Add(topSearchPanel);
            rightCardPanel.Dock = DockStyle.Fill;
            rightCardPanel.Location = new Point(8, 14);
            rightCardPanel.Name = "rightCardPanel";
            rightCardPanel.Padding = new Padding(12);
            rightCardPanel.Size = new Size(845, 678);
            rightCardPanel.TabIndex = 0;
            // 
            // branchesDataGridView
            // 
            branchesDataGridView.AllowUserToAddRows = false;
            branchesDataGridView.AllowUserToDeleteRows = false;
            branchesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            branchesDataGridView.BackgroundColor = Color.White;
            branchesDataGridView.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 11.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(20, 28, 44);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            branchesDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            branchesDataGridView.ColumnHeadersHeight = 36;
            branchesDataGridView.Dock = DockStyle.Fill;
            branchesDataGridView.EnableHeadersVisualStyles = false;
            branchesDataGridView.Location = new Point(12, 62);
            branchesDataGridView.MultiSelect = false;
            branchesDataGridView.Name = "branchesDataGridView";
            branchesDataGridView.ReadOnly = true;
            branchesDataGridView.RowHeadersWidth = 28;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 11F);
            branchesDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
            branchesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            branchesDataGridView.Size = new Size(819, 602);
            branchesDataGridView.TabIndex = 1;
            branchesDataGridView.SelectionChanged += branchesDataGridView_SelectionChanged;
            // 
            // topSearchPanel
            // 
            topSearchPanel.ColumnCount = 4;
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.ColumnStyles.Add(new ColumnStyle());
            topSearchPanel.Controls.Add(searchLabel, 0, 0);
            topSearchPanel.Controls.Add(searchTextBox, 1, 0);
            topSearchPanel.Controls.Add(searchButton, 2, 0);
            topSearchPanel.Controls.Add(refreshButton, 3, 0);
            topSearchPanel.Dock = DockStyle.Top;
            topSearchPanel.Location = new Point(12, 12);
            topSearchPanel.Margin = new Padding(0, 0, 0, 10);
            topSearchPanel.Name = "topSearchPanel";
            topSearchPanel.Padding = new Padding(0, 0, 0, 10);
            topSearchPanel.RowCount = 1;
            topSearchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topSearchPanel.Size = new Size(819, 50);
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
            searchTextBox.PlaceholderText = "Search by ID, code, name, city, phone, email, or manager...";
            searchTextBox.Size = new Size(531, 25);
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
            searchButton.Location = new Point(619, 4);
            searchButton.Margin = new Padding(4, 2, 4, 2);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(96, 32);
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
            refreshButton.Location = new Point(723, 4);
            refreshButton.Margin = new Padding(4, 2, 0, 2);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(96, 32);
            refreshButton.TabIndex = 3;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;
            // 
            // BranchManagementGUI
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1433, 768);
            Controls.Add(rootLayoutPanel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1100, 680);
            Name = "BranchManagementGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SuperMart Pro - Branch Management";
            WindowState = FormWindowState.Maximized;
            Load += BranchManagementGUI_Load;
            rootLayoutPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            leftScrollPanel.ResumeLayout(false);
            leftScrollPanel.PerformLayout();
            formCardPanel.ResumeLayout(false);
            formCardPanel.PerformLayout();
            formTable.ResumeLayout(false);
            formTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DefaultVatPercentnumericUpDown).EndInit();
            datesRowTable.ResumeLayout(false);
            datesRowTable.PerformLayout();
            timesRowTable.ResumeLayout(false);
            timesRowTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TerminalCountnumericUpDown).EndInit();
            leftButtonsPanel.ResumeLayout(false);
            leftButtonsPanel.PerformLayout();
            leftButtonsFlowPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            rightCardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)branchesDataGridView).EndInit();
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
        private Panel leftScrollPanel;
        private Panel formCardPanel;
        private TableLayoutPanel formTable;
        private Label lblSectionIdentity;
        private Label lblSectionLocation;
        private Label lblSectionContact;
        private Label lblSectionStatus;
        private Label lblSectionPos;
        private Label lblSectionOperations;
        private TableLayoutPanel datesRowTable;
        private TableLayoutPanel timesRowTable;
        private TableLayoutPanel leftButtonsPanel;
        private FlowLayoutPanel leftButtonsFlowPanel;
        private Label BranchIDlabel;
        private TextBox BranchIDtextBox;
        private Label BranchIDErrorlabel;
        private Label BranchCodelabel;
        private TextBox BranchCodetextBox;
        private Label BranchCodeErrorlabel;
        private Label BranchNamelabel;
        private TextBox BranchNametextBox;
        private Label BranchNameErrorlabel;
        private Label BranchTypelabel;
        private ComboBox BranchTypecomboBox;
        private Label BranchTypeErrorlabel;
        private Label BranchAddresslabel;
        private RichTextBox BranchAddressrichTextBox;
        private Label BranchAddressErrorlabel;
        private Label Citylabel;
        private TextBox CitytextBox;
        private Label Regionlabel;
        private TextBox RegiontextBox;
        private Label Countrylabel;
        private TextBox CountrytextBox;
        private Label BranchZiplabel;
        private TextBox BranchZiptextBox;
        private Label BranchZipErrorlabel;
        private Label BranchPhonelabel;
        private TextBox BranchPhonetextBox;
        private Label BranchPhoneErrorlabel;
        private Label BranchEmaillabel;
        private TextBox BranchEmailtextBox;
        private Label BranchEmailErrorlabel;
        private CheckBox IsActivecheckBox;
        private Label ManagerIDlabel;
        private TextBox ManagerIDtextBox;
        private Label BranchManagerIDErrorlabel;
        private Label ParentBranchIDlabel;
        private TextBox ParentBranchIDtextBox;
        private Label ParentBranchIDErrorlabel;
        private Label TaxRegistrationNumberlabel;
        private TextBox TaxRegistrationNumbertextBox;
        private Label DefaultVatPercentlabel;
        private NumericUpDown DefaultVatPercentnumericUpDown;
        private Label CurrencyCodelabel;
        private TextBox CurrencyCodetextBox;
        private Label CurrencyCodeErrorlabel;
        private Label ReceiptHeaderlabel;
        private RichTextBox ReceiptHeaderrichTextBox;
        private Label ReceiptFooterlabel;
        private RichTextBox ReceiptFooterrichTextBox;
        private Label OpeningDatelabel;
        private DateTimePicker OpeningDatedateTimePicker;
        private Label ClosingDatelabel;
        private DateTimePicker ClosingDatedateTimePicker;
        private Label ClosingDateErrorlabel;
        private Label OpeningTimelabel;
        private DateTimePicker OpeningTimedateTimePicker;
        private Label ClosingTimelabel;
        private DateTimePicker ClosingTimedateTimePicker;
        private Label TerminalCountlabel;
        private NumericUpDown TerminalCountnumericUpDown;
        private Label Noteslabel;
        private RichTextBox NotesrichTextBox;
        private Label auditInfoLabel;
        private Button Updatebutton;
        private Button Deletebutton;
        private Button Clearbutton;
        private Panel rightPanel;
        private Panel rightCardPanel;
        private TableLayoutPanel topSearchPanel;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Button searchButton;
        private Button refreshButton;
        private DataGridView branchesDataGridView;
    }
}
