namespace SuperMart_Pro.View.Admin
{
    partial class AddAdminGUI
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
            mainScrollPanel = new Panel();
            contentLayoutPanel = new TableLayoutPanel();
            leftColumnPanel = new TableLayoutPanel();
            rightColumnPanel = new TableLayoutPanel();
            genderFlowPanel = new FlowLayoutPanel();
            photoLayoutPanel = new TableLayoutPanel();
            branchIdLayoutPanel = new TableLayoutPanel();
            permissionsFlowPanel = new FlowLayoutPanel();
            bottomButtonTable = new TableLayoutPanel();
            buttonsFlowPanel = new FlowLayoutPanel();

            UserIDlabel = new Label();
            UserIDtextBox = new TextBox();
            FullNamelabel = new Label();
            FullNametextBox = new TextBox();
            DateOfBirthlabel = new Label();
            DateOfBirthdatePicker = new DateTimePicker();
            Genderlabel = new Label();
            MaleradioButton = new RadioButton();
            FemaleradioButton = new RadioButton();
            Photolabel = new Label();
            PhotopictureBox = new PictureBox();
            BrowsePhotobutton = new Button();
            PhoneNumberlabel = new Label();
            PhoneNumbertextBox = new TextBox();
            Emaillabel = new Label();
            EmailtextBox = new TextBox();
            Addresslabel = new Label();
            AddressrichTextBox = new RichTextBox();

            Usernamelabel = new Label();
            UsernametextBox = new TextBox();
            Passwordlabel = new Label();
            PasswordtextBox = new TextBox();
            IsActivecheckBox = new CheckBox();
            BranchIDlabel = new Label();
            BranchIDtextBox = new TextBox();
            BranchIDsearchbutton = new Button();
            BranchNamelabel = new Label();
            BranchNametextBox = new TextBox();
            FirstSecurityQuestionlabel = new Label();
            FirstSecurityQuestioncomboBox = new ComboBox();
            FirstSecurityAnswerlabel = new Label();
            FirstSecurityAnswertextBox = new TextBox();
            SecondSecurityQuestionlalabel = new Label();
            SecondSecurityQuestioncomboBox = new ComboBox();
            SecondSecurityAnswerlabel = new Label();
            SecondSecurityAnswertextBox = new TextBox();
            AdminIDlabel = new Label();
            AdminIDtextBox = new TextBox();
            AdminTypelabel = new Label();
            AdminTypecomboBox = new ComboBox();

            CanManageUserscheckBox = new CheckBox();
            CanManageBranchescheckBox = new CheckBox();
            CanViewReportscheckBox = new CheckBox();

            Savebutton = new Button();
            Clearbutton = new Button();
            Cancelbutton = new Button();

            ((System.ComponentModel.ISupportInitialize)PhotopictureBox).BeginInit();
            rootLayoutPanel.SuspendLayout();
            mainScrollPanel.SuspendLayout();
            contentLayoutPanel.SuspendLayout();
            leftColumnPanel.SuspendLayout();
            rightColumnPanel.SuspendLayout();
            genderFlowPanel.SuspendLayout();
            photoLayoutPanel.SuspendLayout();
            branchIdLayoutPanel.SuspendLayout();
            permissionsFlowPanel.SuspendLayout();
            bottomButtonTable.SuspendLayout();
            buttonsFlowPanel.SuspendLayout();
            SuspendLayout();

            // 
            // rootLayoutPanel
            // 
            rootLayoutPanel.ColumnCount = 1;
            rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayoutPanel.Controls.Add(mainScrollPanel, 0, 0);
            rootLayoutPanel.Controls.Add(bottomButtonTable, 0, 1);
            rootLayoutPanel.Dock = DockStyle.Fill;
            rootLayoutPanel.Location = new Point(0, 0);
            rootLayoutPanel.Name = "rootLayoutPanel";
            rootLayoutPanel.RowCount = 2;
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            rootLayoutPanel.Size = new Size(1280, 760);
            rootLayoutPanel.TabIndex = 0;

            // 
            // mainScrollPanel
            // 
            mainScrollPanel.AutoScroll = true;
            mainScrollPanel.Controls.Add(contentLayoutPanel);
            mainScrollPanel.Dock = DockStyle.Fill;
            mainScrollPanel.Location = new Point(0, 0);
            mainScrollPanel.Margin = new Padding(0);
            mainScrollPanel.Name = "mainScrollPanel";
            mainScrollPanel.Padding = new Padding(28, 20, 28, 16);
            mainScrollPanel.Size = new Size(1280, 686);
            mainScrollPanel.TabIndex = 0;

            // 
            // contentLayoutPanel
            // 
            contentLayoutPanel.AutoSize = true;
            contentLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentLayoutPanel.ColumnCount = 2;
            contentLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayoutPanel.Controls.Add(leftColumnPanel, 0, 0);
            contentLayoutPanel.Controls.Add(rightColumnPanel, 1, 0);
            contentLayoutPanel.Controls.Add(permissionsFlowPanel, 0, 1);
            contentLayoutPanel.SetColumnSpan(permissionsFlowPanel, 2);
            contentLayoutPanel.Dock = DockStyle.Top;
            contentLayoutPanel.Location = new Point(28, 20);
            contentLayoutPanel.Name = "contentLayoutPanel";
            contentLayoutPanel.RowCount = 2;
            contentLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            contentLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            contentLayoutPanel.Size = new Size(1224, 640);
            contentLayoutPanel.TabIndex = 0;

            // 
            // leftColumnPanel
            // 
            leftColumnPanel.AutoSize = true;
            leftColumnPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            leftColumnPanel.ColumnCount = 2;
            leftColumnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            leftColumnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftColumnPanel.Controls.Add(UserIDlabel, 0, 0);
            leftColumnPanel.Controls.Add(UserIDtextBox, 1, 0);
            leftColumnPanel.Controls.Add(FullNamelabel, 0, 1);
            leftColumnPanel.Controls.Add(FullNametextBox, 1, 1);
            leftColumnPanel.Controls.Add(DateOfBirthlabel, 0, 2);
            leftColumnPanel.Controls.Add(DateOfBirthdatePicker, 1, 2);
            leftColumnPanel.Controls.Add(Genderlabel, 0, 3);
            leftColumnPanel.Controls.Add(genderFlowPanel, 1, 3);
            leftColumnPanel.Controls.Add(Photolabel, 0, 4);
            leftColumnPanel.Controls.Add(photoLayoutPanel, 1, 4);
            leftColumnPanel.Controls.Add(PhoneNumberlabel, 0, 5);
            leftColumnPanel.Controls.Add(PhoneNumbertextBox, 1, 5);
            leftColumnPanel.Controls.Add(Emaillabel, 0, 6);
            leftColumnPanel.Controls.Add(EmailtextBox, 1, 6);
            leftColumnPanel.Controls.Add(Addresslabel, 0, 7);
            leftColumnPanel.Controls.Add(AddressrichTextBox, 1, 7);
            leftColumnPanel.Dock = DockStyle.Top;
            leftColumnPanel.Location = new Point(0, 0);
            leftColumnPanel.Margin = new Padding(0, 0, 18, 0);
            leftColumnPanel.Name = "leftColumnPanel";
            leftColumnPanel.RowCount = 8;
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftColumnPanel.Size = new Size(594, 560);
            leftColumnPanel.TabIndex = 0;

            // 
            // rightColumnPanel
            // 
            rightColumnPanel.AutoSize = true;
            rightColumnPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rightColumnPanel.ColumnCount = 2;
            rightColumnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 225F));
            rightColumnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rightColumnPanel.Controls.Add(Usernamelabel, 0, 0);
            rightColumnPanel.Controls.Add(UsernametextBox, 1, 0);
            rightColumnPanel.Controls.Add(Passwordlabel, 0, 1);
            rightColumnPanel.Controls.Add(PasswordtextBox, 1, 1);
            rightColumnPanel.Controls.Add(IsActivecheckBox, 1, 2);
            rightColumnPanel.Controls.Add(BranchIDlabel, 0, 3);
            rightColumnPanel.Controls.Add(branchIdLayoutPanel, 1, 3);
            rightColumnPanel.Controls.Add(BranchNamelabel, 0, 4);
            rightColumnPanel.Controls.Add(BranchNametextBox, 1, 4);
            rightColumnPanel.Controls.Add(FirstSecurityQuestionlabel, 0, 5);
            rightColumnPanel.Controls.Add(FirstSecurityQuestioncomboBox, 1, 5);
            rightColumnPanel.Controls.Add(FirstSecurityAnswerlabel, 0, 6);
            rightColumnPanel.Controls.Add(FirstSecurityAnswertextBox, 1, 6);
            rightColumnPanel.Controls.Add(SecondSecurityQuestionlalabel, 0, 7);
            rightColumnPanel.Controls.Add(SecondSecurityQuestioncomboBox, 1, 7);
            rightColumnPanel.Controls.Add(SecondSecurityAnswerlabel, 0, 8);
            rightColumnPanel.Controls.Add(SecondSecurityAnswertextBox, 1, 8);
            rightColumnPanel.Controls.Add(AdminIDlabel, 0, 9);
            rightColumnPanel.Controls.Add(AdminIDtextBox, 1, 9);
            rightColumnPanel.Controls.Add(AdminTypelabel, 0, 10);
            rightColumnPanel.Controls.Add(AdminTypecomboBox, 1, 10);
            rightColumnPanel.Dock = DockStyle.Top;
            rightColumnPanel.Location = new Point(612, 0);
            rightColumnPanel.Margin = new Padding(18, 0, 0, 0);
            rightColumnPanel.Name = "rightColumnPanel";
            rightColumnPanel.RowCount = 11;
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rightColumnPanel.Size = new Size(612, 560);
            rightColumnPanel.TabIndex = 1;

            // --- Left Column Controls ---

            UserIDlabel.Anchor = AnchorStyles.Right;
            UserIDlabel.AutoSize = true;
            UserIDlabel.Margin = new Padding(4, 10, 8, 10);
            UserIDlabel.Name = "UserIDlabel";
            UserIDlabel.TabIndex = 0;
            UserIDlabel.Text = "User ID :";

            UserIDtextBox.Dock = DockStyle.Fill;
            UserIDtextBox.Margin = new Padding(4, 8, 4, 8);
            UserIDtextBox.Name = "UserIDtextBox";
            UserIDtextBox.TabIndex = 1;

            FullNamelabel.Anchor = AnchorStyles.Right;
            FullNamelabel.AutoSize = true;
            FullNamelabel.Margin = new Padding(4, 10, 8, 10);
            FullNamelabel.Name = "FullNamelabel";
            FullNamelabel.TabIndex = 2;
            FullNamelabel.Text = "Full Name :";

            FullNametextBox.Dock = DockStyle.Fill;
            FullNametextBox.Margin = new Padding(4, 8, 4, 8);
            FullNametextBox.Name = "FullNametextBox";
            FullNametextBox.TabIndex = 3;

            DateOfBirthlabel.Anchor = AnchorStyles.Right;
            DateOfBirthlabel.AutoSize = true;
            DateOfBirthlabel.Margin = new Padding(4, 10, 8, 10);
            DateOfBirthlabel.Name = "DateOfBirthlabel";
            DateOfBirthlabel.TabIndex = 4;
            DateOfBirthlabel.Text = "Date of Birth :";

            DateOfBirthdatePicker.Dock = DockStyle.Fill;
            DateOfBirthdatePicker.Format = DateTimePickerFormat.Short;
            DateOfBirthdatePicker.Margin = new Padding(4, 8, 4, 8);
            DateOfBirthdatePicker.Name = "DateOfBirthdatePicker";
            DateOfBirthdatePicker.TabIndex = 5;

            Genderlabel.Anchor = AnchorStyles.Right;
            Genderlabel.AutoSize = true;
            Genderlabel.Margin = new Padding(4, 10, 8, 10);
            Genderlabel.Name = "Genderlabel";
            Genderlabel.TabIndex = 6;
            Genderlabel.Text = "Gender :";

            genderFlowPanel.AutoSize = true;
            genderFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            genderFlowPanel.Controls.Add(MaleradioButton);
            genderFlowPanel.Controls.Add(FemaleradioButton);
            genderFlowPanel.Dock = DockStyle.Fill;
            genderFlowPanel.Margin = new Padding(4, 6, 4, 6);
            genderFlowPanel.Name = "genderFlowPanel";
            genderFlowPanel.TabIndex = 7;

            MaleradioButton.AutoSize = true;
            MaleradioButton.Margin = new Padding(0, 4, 24, 4);
            MaleradioButton.Name = "MaleradioButton";
            MaleradioButton.TabIndex = 0;
            MaleradioButton.TabStop = true;
            MaleradioButton.Text = "Male";
            MaleradioButton.UseVisualStyleBackColor = true;

            FemaleradioButton.AutoSize = true;
            FemaleradioButton.Margin = new Padding(0, 4, 4, 4);
            FemaleradioButton.Name = "FemaleradioButton";
            FemaleradioButton.TabIndex = 1;
            FemaleradioButton.TabStop = true;
            FemaleradioButton.Text = "Female";
            FemaleradioButton.UseVisualStyleBackColor = true;

            Photolabel.Anchor = AnchorStyles.Right;
            Photolabel.AutoSize = true;
            Photolabel.Margin = new Padding(4, 10, 8, 10);
            Photolabel.Name = "Photolabel";
            Photolabel.TabIndex = 8;
            Photolabel.Text = "Photo :";

            photoLayoutPanel.AutoSize = true;
            photoLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            photoLayoutPanel.ColumnCount = 2;
            photoLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            photoLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            photoLayoutPanel.Controls.Add(PhotopictureBox, 0, 0);
            photoLayoutPanel.Controls.Add(BrowsePhotobutton, 1, 0);
            photoLayoutPanel.Dock = DockStyle.Fill;
            photoLayoutPanel.Margin = new Padding(4, 8, 4, 8);
            photoLayoutPanel.Name = "photoLayoutPanel";
            photoLayoutPanel.RowCount = 1;
            photoLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            photoLayoutPanel.TabIndex = 9;

            PhotopictureBox.BorderStyle = BorderStyle.FixedSingle;
            PhotopictureBox.Margin = new Padding(0, 0, 16, 0);
            PhotopictureBox.Name = "PhotopictureBox";
            PhotopictureBox.Size = new Size(156, 175);
            PhotopictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            PhotopictureBox.TabIndex = 0;
            PhotopictureBox.TabStop = false;

            BrowsePhotobutton.Anchor = AnchorStyles.Left;
            BrowsePhotobutton.AutoSize = true;
            BrowsePhotobutton.MinimumSize = new Size(96, 34);
            BrowsePhotobutton.Name = "BrowsePhotobutton";
            BrowsePhotobutton.TabIndex = 1;
            BrowsePhotobutton.Text = "Browse";
            BrowsePhotobutton.UseVisualStyleBackColor = true;
            BrowsePhotobutton.Click += BrowsePhotobutton_Click;

            PhoneNumberlabel.Anchor = AnchorStyles.Right;
            PhoneNumberlabel.AutoSize = true;
            PhoneNumberlabel.Margin = new Padding(4, 10, 8, 10);
            PhoneNumberlabel.Name = "PhoneNumberlabel";
            PhoneNumberlabel.TabIndex = 10;
            PhoneNumberlabel.Text = "Phone Number :";

            PhoneNumbertextBox.Dock = DockStyle.Fill;
            PhoneNumbertextBox.Margin = new Padding(4, 8, 4, 8);
            PhoneNumbertextBox.Name = "PhoneNumbertextBox";
            PhoneNumbertextBox.TabIndex = 11;

            Emaillabel.Anchor = AnchorStyles.Right;
            Emaillabel.AutoSize = true;
            Emaillabel.Margin = new Padding(4, 10, 8, 10);
            Emaillabel.Name = "Emaillabel";
            Emaillabel.TabIndex = 12;
            Emaillabel.Text = "Email :";

            EmailtextBox.Dock = DockStyle.Fill;
            EmailtextBox.Margin = new Padding(4, 8, 4, 8);
            EmailtextBox.Name = "EmailtextBox";
            EmailtextBox.TabIndex = 13;

            Addresslabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Addresslabel.AutoSize = true;
            Addresslabel.Margin = new Padding(4, 12, 8, 10);
            Addresslabel.Name = "Addresslabel";
            Addresslabel.TabIndex = 14;
            Addresslabel.Text = "Address :";

            AddressrichTextBox.Dock = DockStyle.Fill;
            AddressrichTextBox.Margin = new Padding(4, 8, 4, 8);
            AddressrichTextBox.MinimumSize = new Size(0, 82);
            AddressrichTextBox.Name = "AddressrichTextBox";
            AddressrichTextBox.Size = new Size(413, 82);
            AddressrichTextBox.TabIndex = 15;
            AddressrichTextBox.Text = "";

            // --- Right Column Controls ---

            Usernamelabel.Anchor = AnchorStyles.Right;
            Usernamelabel.AutoSize = true;
            Usernamelabel.Margin = new Padding(4, 10, 8, 10);
            Usernamelabel.Name = "Usernamelabel";
            Usernamelabel.TabIndex = 0;
            Usernamelabel.Text = "Username :";

            UsernametextBox.Dock = DockStyle.Fill;
            UsernametextBox.Margin = new Padding(4, 8, 4, 8);
            UsernametextBox.Name = "UsernametextBox";
            UsernametextBox.TabIndex = 1;

            Passwordlabel.Anchor = AnchorStyles.Right;
            Passwordlabel.AutoSize = true;
            Passwordlabel.Margin = new Padding(4, 10, 8, 10);
            Passwordlabel.Name = "Passwordlabel";
            Passwordlabel.TabIndex = 2;
            Passwordlabel.Text = "Password :";

            PasswordtextBox.Dock = DockStyle.Fill;
            PasswordtextBox.Margin = new Padding(4, 8, 4, 8);
            PasswordtextBox.Name = "PasswordtextBox";
            PasswordtextBox.PasswordChar = '*';
            PasswordtextBox.TabIndex = 3;

            IsActivecheckBox.Anchor = AnchorStyles.Left;
            IsActivecheckBox.AutoSize = true;
            IsActivecheckBox.Margin = new Padding(4, 8, 4, 8);
            IsActivecheckBox.Name = "IsActivecheckBox";
            IsActivecheckBox.TabIndex = 4;
            IsActivecheckBox.Text = "Is Active";
            IsActivecheckBox.UseVisualStyleBackColor = true;

            BranchIDlabel.Anchor = AnchorStyles.Right;
            BranchIDlabel.AutoSize = true;
            BranchIDlabel.Margin = new Padding(4, 10, 8, 10);
            BranchIDlabel.Name = "BranchIDlabel";
            BranchIDlabel.TabIndex = 5;
            BranchIDlabel.Text = "Branch ID :";

            branchIdLayoutPanel.AutoSize = true;
            branchIdLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            branchIdLayoutPanel.ColumnCount = 2;
            branchIdLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            branchIdLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            branchIdLayoutPanel.Controls.Add(BranchIDtextBox, 0, 0);
            branchIdLayoutPanel.Controls.Add(BranchIDsearchbutton, 1, 0);
            branchIdLayoutPanel.Dock = DockStyle.Fill;
            branchIdLayoutPanel.Margin = new Padding(4, 6, 4, 6);
            branchIdLayoutPanel.Name = "branchIdLayoutPanel";
            branchIdLayoutPanel.RowCount = 1;
            branchIdLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            branchIdLayoutPanel.TabIndex = 6;

            BranchIDtextBox.Dock = DockStyle.Fill;
            BranchIDtextBox.Margin = new Padding(0, 2, 8, 2);
            BranchIDtextBox.Name = "BranchIDtextBox";
            BranchIDtextBox.TabIndex = 0;

            BranchIDsearchbutton.AutoSize = true;
            BranchIDsearchbutton.Margin = new Padding(0, 1, 0, 1);
            BranchIDsearchbutton.MinimumSize = new Size(84, 30);
            BranchIDsearchbutton.Name = "BranchIDsearchbutton";
            BranchIDsearchbutton.TabIndex = 1;
            BranchIDsearchbutton.Text = "Search";
            BranchIDsearchbutton.UseVisualStyleBackColor = true;
            BranchIDsearchbutton.Click += BranchIDsearchbutton_Click;

            BranchNamelabel.Anchor = AnchorStyles.Right;
            BranchNamelabel.AutoSize = true;
            BranchNamelabel.Margin = new Padding(4, 10, 8, 10);
            BranchNamelabel.Name = "BranchNamelabel";
            BranchNamelabel.TabIndex = 7;
            BranchNamelabel.Text = "Branch Name :";

            BranchNametextBox.Dock = DockStyle.Fill;
            BranchNametextBox.Margin = new Padding(4, 8, 4, 8);
            BranchNametextBox.Name = "BranchNametextBox";
            BranchNametextBox.ReadOnly = true;
            BranchNametextBox.TabIndex = 8;

            FirstSecurityQuestionlabel.Anchor = AnchorStyles.Right;
            FirstSecurityQuestionlabel.AutoSize = true;
            FirstSecurityQuestionlabel.Margin = new Padding(4, 10, 8, 10);
            FirstSecurityQuestionlabel.Name = "FirstSecurityQuestionlabel";
            FirstSecurityQuestionlabel.TabIndex = 9;
            FirstSecurityQuestionlabel.Text = "First Security Question :";

            FirstSecurityQuestioncomboBox.Dock = DockStyle.Fill;
            FirstSecurityQuestioncomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FirstSecurityQuestioncomboBox.FormattingEnabled = true;
            FirstSecurityQuestioncomboBox.Items.AddRange(new object[]
            {
                "What was the name of your first school?",
                "In which city or village were you born?",
                "What is the name of your childhood best friend?",
                "What was your first pet’s name?",
                "What is your favorite teacher’s name?",
                "What was the model of your first mobile phone?",
                "What is your mother’s middle name?",
                "What is the name of the street you grew up on?",
                "What is your favorite book or movie from childhood?",
                "What was your dream job as a child?"
            });
            FirstSecurityQuestioncomboBox.Margin = new Padding(4, 8, 4, 8);
            FirstSecurityQuestioncomboBox.Name = "FirstSecurityQuestioncomboBox";
            FirstSecurityQuestioncomboBox.TabIndex = 10;

            FirstSecurityAnswerlabel.Anchor = AnchorStyles.Right;
            FirstSecurityAnswerlabel.AutoSize = true;
            FirstSecurityAnswerlabel.Margin = new Padding(4, 10, 8, 10);
            FirstSecurityAnswerlabel.Name = "FirstSecurityAnswerlabel";
            FirstSecurityAnswerlabel.TabIndex = 11;
            FirstSecurityAnswerlabel.Text = "First Security Answer :";

            FirstSecurityAnswertextBox.Dock = DockStyle.Fill;
            FirstSecurityAnswertextBox.Margin = new Padding(4, 8, 4, 8);
            FirstSecurityAnswertextBox.Name = "FirstSecurityAnswertextBox";
            FirstSecurityAnswertextBox.TabIndex = 12;

            SecondSecurityQuestionlalabel.Anchor = AnchorStyles.Right;
            SecondSecurityQuestionlalabel.AutoSize = true;
            SecondSecurityQuestionlalabel.Margin = new Padding(4, 10, 8, 10);
            SecondSecurityQuestionlalabel.Name = "SecondSecurityQuestionlalabel";
            SecondSecurityQuestionlalabel.TabIndex = 13;
            SecondSecurityQuestionlalabel.Text = "Second Security Question :";

            SecondSecurityQuestioncomboBox.Dock = DockStyle.Fill;
            SecondSecurityQuestioncomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SecondSecurityQuestioncomboBox.FormattingEnabled = true;
            SecondSecurityQuestioncomboBox.Items.AddRange(new object[]
            {
                "What was the name of your first school?",
                "In which city or village were you born?",
                "What is the name of your childhood best friend?",
                "What was your first pet’s name?",
                "What is your favorite teacher’s name?",
                "What was the model of your first mobile phone?",
                "What is your mother’s middle name?",
                "What is the name of the street you grew up on?",
                "What is your favorite book or movie from childhood?",
                "What was your dream job as a child?"
            });
            SecondSecurityQuestioncomboBox.Margin = new Padding(4, 8, 4, 8);
            SecondSecurityQuestioncomboBox.Name = "SecondSecurityQuestioncomboBox";
            SecondSecurityQuestioncomboBox.TabIndex = 14;

            SecondSecurityAnswerlabel.Anchor = AnchorStyles.Right;
            SecondSecurityAnswerlabel.AutoSize = true;
            SecondSecurityAnswerlabel.Margin = new Padding(4, 10, 8, 10);
            SecondSecurityAnswerlabel.Name = "SecondSecurityAnswerlabel";
            SecondSecurityAnswerlabel.TabIndex = 15;
            SecondSecurityAnswerlabel.Text = "Second Security Answer :";

            SecondSecurityAnswertextBox.Dock = DockStyle.Fill;
            SecondSecurityAnswertextBox.Margin = new Padding(4, 8, 4, 8);
            SecondSecurityAnswertextBox.Name = "SecondSecurityAnswertextBox";
            SecondSecurityAnswertextBox.TabIndex = 16;

            AdminIDlabel.Anchor = AnchorStyles.Right;
            AdminIDlabel.AutoSize = true;
            AdminIDlabel.Margin = new Padding(4, 10, 8, 10);
            AdminIDlabel.Name = "AdminIDlabel";
            AdminIDlabel.TabIndex = 17;
            AdminIDlabel.Text = "Admin ID :";

            AdminIDtextBox.Dock = DockStyle.Fill;
            AdminIDtextBox.Margin = new Padding(4, 8, 4, 8);
            AdminIDtextBox.Name = "AdminIDtextBox";
            AdminIDtextBox.TabIndex = 18;

            AdminTypelabel.Anchor = AnchorStyles.Right;
            AdminTypelabel.AutoSize = true;
            AdminTypelabel.Margin = new Padding(4, 10, 8, 10);
            AdminTypelabel.Name = "AdminTypelabel";
            AdminTypelabel.TabIndex = 19;
            AdminTypelabel.Text = "Admin Type :";

            AdminTypecomboBox.Dock = DockStyle.Fill;
            AdminTypecomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AdminTypecomboBox.FormattingEnabled = true;
            AdminTypecomboBox.Items.AddRange(new object[] { "Super Admin", "Branch Admin" });
            AdminTypecomboBox.Margin = new Padding(4, 8, 4, 8);
            AdminTypecomboBox.Name = "AdminTypecomboBox";
            AdminTypecomboBox.TabIndex = 20;

            // 
            // permissionsFlowPanel
            // 
            permissionsFlowPanel.Anchor = AnchorStyles.None;
            permissionsFlowPanel.AutoSize = true;
            permissionsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            permissionsFlowPanel.Controls.Add(CanManageUserscheckBox);
            permissionsFlowPanel.Controls.Add(CanManageBranchescheckBox);
            permissionsFlowPanel.Controls.Add(CanViewReportscheckBox);
            permissionsFlowPanel.Margin = new Padding(8, 22, 8, 10);
            permissionsFlowPanel.Name = "permissionsFlowPanel";
            permissionsFlowPanel.TabIndex = 2;

            CanManageUserscheckBox.AutoSize = true;
            CanManageUserscheckBox.Margin = new Padding(12, 4, 24, 4);
            CanManageUserscheckBox.Name = "CanManageUserscheckBox";
            CanManageUserscheckBox.TabIndex = 0;
            CanManageUserscheckBox.Text = "Can Manage Users";
            CanManageUserscheckBox.UseVisualStyleBackColor = true;

            CanManageBranchescheckBox.AutoSize = true;
            CanManageBranchescheckBox.Margin = new Padding(12, 4, 24, 4);
            CanManageBranchescheckBox.Name = "CanManageBranchescheckBox";
            CanManageBranchescheckBox.TabIndex = 1;
            CanManageBranchescheckBox.Text = "Can Manage Branches";
            CanManageBranchescheckBox.UseVisualStyleBackColor = true;

            CanViewReportscheckBox.AutoSize = true;
            CanViewReportscheckBox.Margin = new Padding(12, 4, 12, 4);
            CanViewReportscheckBox.Name = "CanViewReportscheckBox";
            CanViewReportscheckBox.TabIndex = 2;
            CanViewReportscheckBox.Text = "Can View Reports";
            CanViewReportscheckBox.UseVisualStyleBackColor = true;

            // 
            // bottomButtonTable
            // 
            bottomButtonTable.BackColor = SystemColors.ControlLight;
            bottomButtonTable.ColumnCount = 1;
            bottomButtonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomButtonTable.Controls.Add(buttonsFlowPanel, 0, 0);
            bottomButtonTable.Dock = DockStyle.Fill;
            bottomButtonTable.Location = new Point(0, 686);
            bottomButtonTable.Margin = new Padding(0);
            bottomButtonTable.Name = "bottomButtonTable";
            bottomButtonTable.RowCount = 1;
            bottomButtonTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bottomButtonTable.Size = new Size(1280, 74);
            bottomButtonTable.TabIndex = 1;

            // 
            // buttonsFlowPanel
            // 
            buttonsFlowPanel.Anchor = AnchorStyles.None;
            buttonsFlowPanel.AutoSize = true;
            buttonsFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonsFlowPanel.Controls.Add(Savebutton);
            buttonsFlowPanel.Controls.Add(Clearbutton);
            buttonsFlowPanel.Controls.Add(Cancelbutton);
            buttonsFlowPanel.Name = "buttonsFlowPanel";
            buttonsFlowPanel.TabIndex = 0;

            Savebutton.BackColor = Color.OliveDrab;
            Savebutton.ForeColor = Color.White;
            Savebutton.Margin = new Padding(10, 4, 10, 4);
            Savebutton.Name = "Savebutton";
            Savebutton.Size = new Size(134, 42);
            Savebutton.TabIndex = 0;
            Savebutton.Text = "Save";
            Savebutton.UseVisualStyleBackColor = false;
            Savebutton.Click += Savebutton_Click;

            Clearbutton.BackColor = Color.Tan;
            Clearbutton.Margin = new Padding(10, 4, 10, 4);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(134, 42);
            Clearbutton.TabIndex = 1;
            Clearbutton.Text = "Clear";
            Clearbutton.UseVisualStyleBackColor = false;
            Clearbutton.Click += Clearbutton_Click;

            Cancelbutton.BackColor = Color.Red;
            Cancelbutton.ForeColor = Color.White;
            Cancelbutton.Margin = new Padding(10, 4, 10, 4);
            Cancelbutton.Name = "Cancelbutton";
            Cancelbutton.Size = new Size(134, 42);
            Cancelbutton.TabIndex = 2;
            Cancelbutton.Text = "Cancel";
            Cancelbutton.UseVisualStyleBackColor = false;
            Cancelbutton.Click += Cancelbutton_Click;

            // 
            // AddAdminGUI
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(rootLayoutPanel);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(1024, 650);
            Name = "AddAdminGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Admin";
            WindowState = FormWindowState.Maximized;

            ((System.ComponentModel.ISupportInitialize)PhotopictureBox).EndInit();
            rootLayoutPanel.ResumeLayout(false);
            mainScrollPanel.ResumeLayout(false);
            mainScrollPanel.PerformLayout();
            contentLayoutPanel.ResumeLayout(false);
            contentLayoutPanel.PerformLayout();
            leftColumnPanel.ResumeLayout(false);
            leftColumnPanel.PerformLayout();
            rightColumnPanel.ResumeLayout(false);
            rightColumnPanel.PerformLayout();
            genderFlowPanel.ResumeLayout(false);
            genderFlowPanel.PerformLayout();
            photoLayoutPanel.ResumeLayout(false);
            photoLayoutPanel.PerformLayout();
            branchIdLayoutPanel.ResumeLayout(false);
            branchIdLayoutPanel.PerformLayout();
            permissionsFlowPanel.ResumeLayout(false);
            permissionsFlowPanel.PerformLayout();
            bottomButtonTable.ResumeLayout(false);
            bottomButtonTable.PerformLayout();
            buttonsFlowPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayoutPanel;
        private Panel mainScrollPanel;
        private TableLayoutPanel contentLayoutPanel;
        private TableLayoutPanel leftColumnPanel;
        private TableLayoutPanel rightColumnPanel;
        private FlowLayoutPanel genderFlowPanel;
        private TableLayoutPanel photoLayoutPanel;
        private TableLayoutPanel branchIdLayoutPanel;
        private FlowLayoutPanel permissionsFlowPanel;
        private TableLayoutPanel bottomButtonTable;
        private FlowLayoutPanel buttonsFlowPanel;

        private Label UserIDlabel;
        private TextBox UserIDtextBox;
        private Label FullNamelabel;
        private TextBox FullNametextBox;
        private Label DateOfBirthlabel;
        private DateTimePicker DateOfBirthdatePicker;
        private Label Genderlabel;
        private Label Photolabel;
        private PictureBox PhotopictureBox;
        private Button BrowsePhotobutton;
        private Label PhoneNumberlabel;
        private TextBox PhoneNumbertextBox;
        private Label Emaillabel;
        private TextBox EmailtextBox;
        private Label Addresslabel;
        private Label Usernamelabel;
        private TextBox UsernametextBox;
        private Label Passwordlabel;
        private TextBox PasswordtextBox;
        private CheckBox IsActivecheckBox;
        private Label BranchIDlabel;
        private TextBox BranchIDtextBox;
        private Label BranchNamelabel;
        private TextBox BranchNametextBox;
        private Label AdminIDlabel;
        private TextBox AdminIDtextBox;
        private Label AdminTypelabel;
        private ComboBox AdminTypecomboBox;
        private CheckBox CanManageUserscheckBox;
        private CheckBox CanManageBranchescheckBox;
        private CheckBox CanViewReportscheckBox;
        private Button Savebutton;
        private Button Clearbutton;
        private Button Cancelbutton;
        private Button BranchIDsearchbutton;
        private Label SecondSecurityAnswerlabel;
        private TextBox SecondSecurityAnswertextBox;
        private ComboBox SecondSecurityQuestioncomboBox;
        private Label SecondSecurityQuestionlalabel;
        private Label FirstSecurityAnswerlabel;
        private TextBox FirstSecurityAnswertextBox;
        private ComboBox FirstSecurityQuestioncomboBox;
        private Label FirstSecurityQuestionlabel;
        private RadioButton MaleradioButton;
        private RadioButton FemaleradioButton;
        private RichTextBox AddressrichTextBox;
    }
}
