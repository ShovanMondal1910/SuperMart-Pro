using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Accountant
{
    public partial class AddAccountantGUI : Form
    {
        private static readonly string[] SecurityQuestions =
        {
            "What is the name of your first school?",
            "What is your mother's maiden name?",
            "What was the name of your first pet?",
            "In what city were you born?",
            "What is your favorite book or movie?",
            "What is your childhood nickname?",
            "What is your favorite food?",
            "What is the name of the street you grew up on?"
        };

        private bool _isBindingLookups;
        private bool _isUpdatingSecurityQuestions;
        private bool _isResettingForm;
        private readonly System.Windows.Forms.Timer _accountantIdCheckTimer;
        private readonly System.Windows.Forms.Timer _userIdCheckTimer;
        private readonly System.Windows.Forms.Timer _usernameCheckTimer;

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

        public AddAccountantGUI()
        {
            InitializeComponent();
            AttachMouseWheelGuards();

            _accountantIdCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _accountantIdCheckTimer.Tick += AccountantIdCheckTimer_Tick;

            _userIdCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _userIdCheckTimer.Tick += UserIdCheckTimer_Tick;

            _usernameCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _usernameCheckTimer.Tick += UsernameCheckTimer_Tick;

            GenerateAccountantIDbutton.Click += (_, _) => GenerateAndSetAccountantID();
            GenerateUserIDbutton.Click += (_, _) => GenerateAndSetUserID();
            BrowsePhotobutton.Click += BrowsePhotobutton_Click;
            ClearPhotobutton.Click += ClearPhotobutton_Click;
            TwoFactorEnabledcheckBox.CheckedChanged += TwoFactorEnabledcheckBox_CheckedChanged;
            Savebutton.Click += Savebutton_Click;
            Clearbutton.Click += Clearbutton_Click;
            Cancelbutton.Click += Cancelbutton_Click;

            RolecomboBox.SelectedIndexChanged += RolecomboBox_SelectedIndexChanged;
            AccountantIDtextBox.TextChanged += AccountantIDtextBox_TextChanged;
            UserIDtextBox.TextChanged += UserIDtextBox_TextChanged;
            UsernametextBox.TextChanged += UsernametextBox_TextChanged;
            PasswordtextBox.TextChanged += PasswordFields_TextChanged;
            ConfirmPasswordtextBox.TextChanged += PasswordFields_TextChanged;
            SecurityQuestion1comboBox.SelectedIndexChanged += SecurityQuestion1comboBox_SelectedIndexChanged;
            SecurityQuestion2comboBox.SelectedIndexChanged += SecurityQuestion2comboBox_SelectedIndexChanged;

            Load += AddAccountantGUI_Load;
            Resize += (_, _) => AdjustDesktopMargins();
            FormClosed += (_, _) =>
            {
                _accountantIdCheckTimer.Dispose();
                _userIdCheckTimer.Dispose();
                _usernameCheckTimer.Dispose();
            };
        }

        private void AttachMouseWheelGuards()
        {
            PreventMouseWheelValueChange(GendercomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(DesignationcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(DepartmentcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(EmploymentTypecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(MonthlySalarynumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(SecurityQuestion1comboBox, mainScrollPanel);
            PreventMouseWheelValueChange(SecurityQuestion2comboBox, mainScrollPanel);
            PreventMouseWheelValueChange(RolecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(SubRolecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(BranchcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(ReportsToAdmincomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(FiscalLedgerScopecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(TwoFactorMethodcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(MaxExpenseEntryAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxJournalAdjustmentAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxSupplierPayoutAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxPettyCashReconciliationAmountnumericUpDown, mainScrollPanel);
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

        private void AddAccountantGUI_Load(object? sender, EventArgs e)
        {
            AccountantController.EnsureTablesCreated();
            LoadLookupData();
            ResetDefaults();
            AdjustDesktopMargins();
        }

        private void AdjustDesktopMargins()
        {
            int width = mainScrollPanel.ClientSize.Width;
            if (width <= 0)
                return;

            int sidePadding = width > 2048 ? Math.Max(32, (width - 1920) / 2) : 24;
            mainScrollPanel.Padding = new Padding(sidePadding, 16, sidePadding, 16);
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
                List<Models.Role> activeRoles = RoleController.GetAllRoles(activeOnly: true);
                Models.Role? accRoleEntity = activeRoles.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Accountant", StringComparison.OrdinalIgnoreCase));

                List<RoleComboItem> roleItems = activeRoles
                    .Where(r => !IsRestrictedHigherRoleName(r.RoleName) &&
                                (accRoleEntity == null || r.HierarchyLevel >= accRoleEntity.HierarchyLevel))
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                RolecomboBox.DataSource = null;
                RolecomboBox.Items.Clear();
                RolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                RolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                RolecomboBox.DataSource = roleItems;

                RoleComboItem? accRole = roleItems.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Accountant", StringComparison.OrdinalIgnoreCase));
                if (accRole != null)
                    RolecomboBox.SelectedValue = accRole.RoleID;
                else if (roleItems.Count > 0)
                    RolecomboBox.SelectedIndex = 0;
                else
                    RolecomboBox.SelectedIndex = -1;

                LoadDesignations(activeRoles);
                LoadSubRolesForSelectedRole();
                LoadBranches();
                LoadReportingAdmins();
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private void LoadDesignations(List<Models.Role>? cachedActiveRoles = null)
        {
            List<Models.Role> activeRoles = cachedActiveRoles ?? RoleController.GetAllRoles(activeOnly: true);
            Models.Role? accRole = activeRoles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Accountant", StringComparison.OrdinalIgnoreCase));

            List<Models.SubRole> subRoles = accRole != null
                ? RoleController.GetAllSubRoles(accRole.RoleID, activeOnly: true)
                : RoleController.GetAllSubRoles(activeOnly: true)
                    .Where(sr => string.Equals(sr.RoleName, "Accountant", StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var items = subRoles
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

        private void LoadSubRolesForSelectedRole()
        {
            string? selectedRoleID = (RolecomboBox.SelectedItem as RoleComboItem)?.RoleID;
            List<Models.SubRole> subRoles = string.IsNullOrWhiteSpace(selectedRoleID)
                ? new List<Models.SubRole>()
                : RoleController.GetAllSubRoles(selectedRoleID, activeOnly: true);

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
            SubRolecomboBox.SelectedIndex = items.Count > 0 ? 0 : -1;
        }

        private void LoadBranches()
        {
            List<BranchComboItem> branchItems = BranchController.GetAllBranches()
                .Where(b => b.IsActive)
                .Select(b => new BranchComboItem { BranchID = b.BranchID, BranchName = b.BranchName })
                .ToList();

            BranchcomboBox.DataSource = null;
            BranchcomboBox.DisplayMember = nameof(BranchComboItem.DisplayText);
            BranchcomboBox.ValueMember = nameof(BranchComboItem.BranchID);
            BranchcomboBox.DataSource = branchItems;
            BranchcomboBox.SelectedIndex = -1;
        }

        private void LoadReportingAdmins()
        {
            var items = new List<AdminComboItem>
            {
                new AdminComboItem { AdminID = string.Empty, DisplayText = "(None)" }
            };

            foreach (Models.Admin admin in AdminController.GetAllAdmins(activeOnly: true))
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
            LoadSubRolesForSelectedRole();
        }

        private void AccountantIDtextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm) return;
            _accountantIdCheckTimer.Stop();
            _accountantIdCheckTimer.Start();
        }

        private void AccountantIdCheckTimer_Tick(object? sender, EventArgs e)
        {
            _accountantIdCheckTimer.Stop();
            string id = AccountantIDtextBox.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                SetFieldStatus(AccountantIDErrorlabel, string.Empty, Color.FromArgb(200, 35, 51));
                return;
            }
            if (!UserController.IsValidID(id))
            {
                SetFieldStatus(AccountantIDErrorlabel, "* Accountant ID must be 2-50 alphanumeric, '-', or '_' characters.", Color.FromArgb(200, 35, 51));
                return;
            }
            if (AccountantController.IsAccountantIDExists(id))
            {
                SetFieldStatus(AccountantIDErrorlabel, "* This Accountant ID is already in use.", Color.FromArgb(200, 35, 51));
                return;
            }
            SetFieldStatus(AccountantIDErrorlabel, "✓ Accountant ID is available.", Color.FromArgb(20, 120, 60));
        }

        private void UserIDtextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm) return;
            _userIdCheckTimer.Stop();
            _userIdCheckTimer.Start();
        }

        private void UserIdCheckTimer_Tick(object? sender, EventArgs e)
        {
            _userIdCheckTimer.Stop();
            string userId = UserIDtextBox.Text.Trim();
            if (string.IsNullOrEmpty(userId))
            {
                SetFieldStatus(UserIDErrorlabel, string.Empty, Color.FromArgb(200, 35, 51));
                return;
            }
            if (!UserController.IsValidID(userId))
            {
                SetFieldStatus(UserIDErrorlabel, "* User ID must be 2-50 alphanumeric, '-', or '_' characters.", Color.FromArgb(200, 35, 51));
                return;
            }
            if (UserController.IsUserIDExists(userId))
            {
                SetFieldStatus(UserIDErrorlabel, "* This User ID is already in use.", Color.FromArgb(200, 35, 51));
                return;
            }
            SetFieldStatus(UserIDErrorlabel, "✓ User ID is available.", Color.FromArgb(20, 120, 60));
        }

        private void UsernametextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm) return;
            _usernameCheckTimer.Stop();
            _usernameCheckTimer.Start();
        }

        private void UsernameCheckTimer_Tick(object? sender, EventArgs e)
        {
            _usernameCheckTimer.Stop();
            string username = UsernametextBox.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                SetFieldStatus(UsernameErrorlabel, string.Empty, Color.FromArgb(200, 35, 51));
                return;
            }
            if (!UserController.IsValidUsername(username))
            {
                SetFieldStatus(UsernameErrorlabel, "* Username must be 3-50 valid characters.", Color.FromArgb(200, 35, 51));
                return;
            }
            if (UserController.IsUsernameExists(username))
            {
                SetFieldStatus(UsernameErrorlabel, "* Username already exists.", Color.FromArgb(200, 35, 51));
                return;
            }
            SetFieldStatus(UsernameErrorlabel, "✓ Username is available.", Color.FromArgb(20, 120, 60));
        }

        private void PasswordFields_TextChanged(object? sender, EventArgs e)
        {
            string password = PasswordtextBox.Text;
            string confirm = ConfirmPasswordtextBox.Text;

            if (string.IsNullOrEmpty(password))
            {
                PasswordStrengthlabel.Text = string.Empty;
            }
            else if (UserController.IsStrongPassword(password))
            {
                PasswordStrengthlabel.ForeColor = Color.FromArgb(20, 120, 60);
                PasswordStrengthlabel.Text = "✓ Strong password";
            }
            else
            {
                PasswordStrengthlabel.ForeColor = Color.FromArgb(180, 83, 9);
                PasswordStrengthlabel.Text = "Needs 8+ chars with upper, lower, digit, and special char.";
            }

            if (string.IsNullOrEmpty(confirm))
            {
                PasswordMatchlabel.Text = string.Empty;
            }
            else if (string.Equals(password, confirm, StringComparison.Ordinal))
            {
                PasswordMatchlabel.ForeColor = Color.FromArgb(20, 120, 60);
                PasswordMatchlabel.Text = "✓ Passwords match";
            }
            else
            {
                PasswordMatchlabel.ForeColor = Color.FromArgb(200, 35, 51);
                PasswordMatchlabel.Text = "* Passwords do not match";
            }
        }

        private void ResetSecurityQuestionDropdowns()
        {
            _isUpdatingSecurityQuestions = true;
            try
            {
                SecurityQuestion1comboBox.DataSource = null;
                SecurityQuestion1comboBox.Items.Clear();
                SecurityQuestion1comboBox.Items.AddRange(SecurityQuestions);
                SecurityQuestion1comboBox.SelectedIndex = -1;

                SecurityQuestion2comboBox.DataSource = null;
                SecurityQuestion2comboBox.Items.Clear();
                SecurityQuestion2comboBox.Items.AddRange(SecurityQuestions);
                SecurityQuestion2comboBox.SelectedIndex = -1;
            }
            finally
            {
                _isUpdatingSecurityQuestions = false;
            }
        }

        private void SecurityQuestion1comboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingSecurityQuestions) return;
            _isUpdatingSecurityQuestions = true;
            try
            {
                string? q1 = SecurityQuestion1comboBox.SelectedItem?.ToString();
                string? q2 = SecurityQuestion2comboBox.SelectedItem?.ToString();
                SecurityQuestion2comboBox.Items.Clear();
                foreach (string q in SecurityQuestions)
                {
                    if (!string.Equals(q, q1, StringComparison.Ordinal))
                        SecurityQuestion2comboBox.Items.Add(q);
                }
                if (!string.IsNullOrWhiteSpace(q2) && !string.Equals(q2, q1, StringComparison.Ordinal))
                    SecurityQuestion2comboBox.SelectedItem = q2;
                else
                    SecurityQuestion2comboBox.SelectedIndex = -1;
            }
            finally
            {
                _isUpdatingSecurityQuestions = false;
            }
        }

        private void SecurityQuestion2comboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingSecurityQuestions) return;
            _isUpdatingSecurityQuestions = true;
            try
            {
                string? q2 = SecurityQuestion2comboBox.SelectedItem?.ToString();
                string? q1 = SecurityQuestion1comboBox.SelectedItem?.ToString();
                SecurityQuestion1comboBox.Items.Clear();
                foreach (string q in SecurityQuestions)
                {
                    if (!string.Equals(q, q2, StringComparison.Ordinal))
                        SecurityQuestion1comboBox.Items.Add(q);
                }
                if (!string.IsNullOrWhiteSpace(q1) && !string.Equals(q1, q2, StringComparison.Ordinal))
                    SecurityQuestion1comboBox.SelectedItem = q1;
                else
                    SecurityQuestion1comboBox.SelectedIndex = -1;
            }
            finally
            {
                _isUpdatingSecurityQuestions = false;
            }
        }

        private void GenerateAndSetAccountantID()
        {
            AccountantIDtextBox.Text = AccountantIDGenarator.GenerateAccountantID();
        }

        private void GenerateAndSetUserID()
        {
            UserIDtextBox.Text = UserIDGenarator.GenerateUserID();
        }

        private void BrowsePhotobutton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Profile Photo",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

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

        private void TwoFactorEnabledcheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            TwoFactorMethodcomboBox.Enabled = TwoFactorEnabledcheckBox.Checked;
            if (!TwoFactorEnabledcheckBox.Checked)
            {
                TwoFactorMethodcomboBox.SelectedItem = "None";
                SetFieldError(TwoFactorMethodErrorlabel, string.Empty);
            }
        }

        private void Savebutton_Click(object? sender, EventArgs e)
        {
            byte[] photoBytes = GetPhotoBytes();
            if (!ValidateInputs(photoBytes))
                return;

            var selectedRole = (RoleComboItem)RolecomboBox.SelectedItem!;
            var selectedSubRole = (SubRoleComboItem)SubRolecomboBox.SelectedItem!;
            var selectedBranch = (BranchComboItem)BranchcomboBox.SelectedItem!;

            string designation = (DesignationcomboBox.SelectedItem as SubRoleComboItem)?.SubRoleName ?? string.Empty;
            string department = DepartmentcomboBox.SelectedItem?.ToString() ?? "Finance & Accounts";
            string employmentType = EmploymentTypecomboBox.SelectedItem?.ToString() ?? "Full-Time";
            string reportsToAdminID = (ReportsToAdmincomboBox.SelectedItem as AdminComboItem)?.AdminID ?? string.Empty;
            string ledgerScope = FiscalLedgerScopecomboBox.SelectedItem?.ToString() ?? "Branch Only";

            string passwordHash = PasswordHasher.HashPassword(PasswordtextBox.Text);
            string securityAnswer1Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer1textBox.Text);
            string securityAnswer2Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer2textBox.Text);
            string pinHash = string.IsNullOrWhiteSpace(PinPasswordtextBox.Text)
                ? string.Empty
                : PinHasher.HashPin(PinPasswordtextBox.Text);

            var accountant = new Models.Accountant(
                accountantID: AccountantIDtextBox.Text.Trim().ToUpperInvariant(),
                userID: UserIDtextBox.Text.Trim().ToUpperInvariant(),
                fullName: FullNametextBox.Text.Trim(),
                dateOfBirth: DateOfBirthdateTimePicker.Value.Date,
                gender: GendercomboBox.SelectedItem?.ToString() ?? string.Empty,
                photo: photoBytes,
                phoneNumber: PhoneNumbertextBox.Text.Trim(),
                email: EmailtextBox.Text.Trim(),
                address: AddressrichTextBox.Text.Trim(),
                username: UsernametextBox.Text.Trim(),
                passwordHash: passwordHash,
                roleID: selectedRole.RoleID,
                isActive: IsActivecheckBox.Checked,
                branchID: selectedBranch.BranchID,
                securityQuestion1: SecurityQuestion1comboBox.SelectedItem?.ToString() ?? string.Empty,
                securityAnswer1: securityAnswer1Hash,
                securityQuestion2: SecurityQuestion2comboBox.SelectedItem?.ToString() ?? string.Empty,
                securityAnswer2: securityAnswer2Hash,
                subRoleID: selectedSubRole.SubRoleID,
                roleName: selectedRole.RoleName,
                designation: designation,
                department: department,
                nationalID: NationalIDtextBox.Text.Trim(),
                employmentType: employmentType,
                monthlySalary: MonthlySalarynumericUpDown.Value,
                emergencyContactName: EmergencyContactNametextBox.Text.Trim(),
                emergencyContactPhone: EmergencyContactPhonetextBox.Text.Trim(),
                joiningDate: JoiningDatedateTimePicker.Checked ? JoiningDatedateTimePicker.Value.Date : null,
                terminationDate: TerminationDatedateTimePicker.Checked ? TerminationDatedateTimePicker.Value.Date : null,
                reportsToAdminID: reportsToAdminID,
                assignedCostCenterCode: AssignedCostCenterCodetextBox.Text.Trim().ToUpperInvariant(),
                certificationID: CertificationIDtextBox.Text.Trim().ToUpperInvariant(),
                fiscalLedgerScope: ledgerScope,
                maxExpenseEntryAmount: MaxExpenseEntryAmountnumericUpDown.Value,
                maxJournalAdjustmentAmount: MaxJournalAdjustmentAmountnumericUpDown.Value,
                maxSupplierPayoutAmount: MaxSupplierPayoutAmountnumericUpDown.Value,
                maxPettyCashReconciliationAmount: MaxPettyCashReconciliationAmountnumericUpDown.Value,
                twoFactorEnabled: TwoFactorEnabledcheckBox.Checked,
                twoFactorMethod: TwoFactorEnabledcheckBox.Checked
                    ? (TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "None")
                    : "None",
                pinHash: pinHash,
                mustChangePassword: MustChangePasswordcheckBox.Checked,
                passwordChangedAt: DateTime.Now,
                passwordExpiresAt: PasswordExpiresAtdateTimePicker.Checked ? PasswordExpiresAtdateTimePicker.Value : null,
                shiftStartTime: ShiftStartTimedateTimePicker.Checked ? ShiftStartTimedateTimePicker.Value.TimeOfDay : null,
                shiftEndTime: ShiftEndTimedateTimePicker.Checked ? ShiftEndTimedateTimePicker.Value.TimeOfDay : null,
                canManageExpenses: CanManageExpensescheckBox.Checked,
                canApproveExpenses: CanApproveExpensescheckBox.Checked,
                canViewBranchReports: CanViewBranchReportscheckBox.Checked,
                canViewReports: CanViewReportscheckBox.Checked,
                canExportData: CanExportDatacheckBox.Checked,
                canAuditCashRegisters: CanAuditCashRegisterscheckBox.Checked,
                canManageTaxCompliance: CanManageTaxCompliancecheckBox.Checked,
                canReconcileSuppliers: CanReconcileSupplierscheckBox.Checked,
                notes: NotesrichTextBox.Text.Trim(),
                createdBy: "System",
                updatedBy: "System");

            if (!AccountantController.AddAccountant(accountant, out string errorMessage))
            {
                MessageBox.Show($"Could not save Accountant:\n{errorMessage}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Accountant '{accountant.FullName}' ({accountant.AccountantID}) has been created successfully.",
                "Accountant Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadLookupData();
            ResetDefaults();
        }

        private byte[] GetPhotoBytes()
        {
            if (PhotopictureBox.Image == null)
                return Array.Empty<byte>();
            using var ms = new MemoryStream();
            PhotopictureBox.Image.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }

        private bool ValidateInputs(byte[] photoBytes)
        {
            ClearErrorLabels();
            bool isValid = true;
            Control? firstInvalidControl = null;

            void FlagInvalid(Control ctrl, Label label, string message)
            {
                isValid = false;
                firstInvalidControl ??= ctrl;
                SetFieldError(label, message);
            }

            string accountantID = AccountantIDtextBox.Text.Trim();
            if (!UserController.IsValidID(accountantID))
                FlagInvalid(AccountantIDtextBox, AccountantIDErrorlabel, "* Valid Accountant ID (2-50 chars) is required.");
            else if (AccountantController.IsAccountantIDExists(accountantID))
                FlagInvalid(AccountantIDtextBox, AccountantIDErrorlabel, "* Accountant ID already exists.");

            string userID = UserIDtextBox.Text.Trim();
            if (!UserController.IsValidID(userID))
                FlagInvalid(UserIDtextBox, UserIDErrorlabel, "* Valid User ID (2-50 chars) is required.");
            else if (UserController.IsUserIDExists(userID))
                FlagInvalid(UserIDtextBox, UserIDErrorlabel, "* User ID already exists.");

            if (!UserController.IsValidFullName(FullNametextBox.Text))
                FlagInvalid(FullNametextBox, FullNameErrorlabel, "* Full Name must be 2-150 valid characters.");

            int age = UserController.CalculateAge(DateOfBirthdateTimePicker.Value.Date);
            if (age < 18 || age > 100)
                FlagInvalid(DateOfBirthdateTimePicker, DOBErrorlabel, "* Age must be between 18 and 100 years.");

            if (GendercomboBox.SelectedIndex < 0)
                FlagInvalid(GendercomboBox, GenderErrorlabel, "* Please select Gender.");

            if (photoBytes.Length > UserController.MaxPhotoBytes)
                FlagInvalid(BrowsePhotobutton, PhotoErrorlabel, "* Photo exceeds 5 MB limit.");

            string phone = PhoneNumbertextBox.Text.Trim();
            if (!UserController.IsValidPhoneNumber(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneErrorlabel, "* Valid phone number (7-15 digits) is required.");
            else if (UserController.IsPhoneNumberExists(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneErrorlabel, "* Phone number already exists.");

            string email = EmailtextBox.Text.Trim();
            if (!UserController.IsValidEmail(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Valid email address is required.");
            else if (UserController.IsEmailExists(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email already exists.");

            if (string.IsNullOrWhiteSpace(AddressrichTextBox.Text) || AddressrichTextBox.Text.Trim().Length < 5)
                FlagInvalid(AddressrichTextBox, AddressErrorlabel, "* Please enter a valid address (at least 5 characters).");

            string nationalId = NationalIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nationalId))
            {
                if (!AccountantController.IsValidNationalID(nationalId))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID must be 5-50 valid chars.");
                else if (AccountantController.IsNationalIDExists(nationalId))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID already exists.");
            }

            if (!string.IsNullOrWhiteSpace(EmergencyContactNametextBox.Text) &&
                !UserController.IsValidFullName(EmergencyContactNametextBox.Text))
                FlagInvalid(EmergencyContactNametextBox, EmergencyContactNameErrorlabel, "* Invalid Emergency Contact Name.");

            if (!string.IsNullOrWhiteSpace(EmergencyContactPhonetextBox.Text) &&
                !UserController.IsValidPhoneNumber(EmergencyContactPhonetextBox.Text))
                FlagInvalid(EmergencyContactPhonetextBox, EmergencyContactPhoneErrorlabel, "* Invalid Emergency Contact Phone.");

            if (JoiningDatedateTimePicker.Checked && TerminationDatedateTimePicker.Checked &&
                TerminationDatedateTimePicker.Value.Date < JoiningDatedateTimePicker.Value.Date)
                FlagInvalid(TerminationDatedateTimePicker, EmploymentDatesErrorlabel, "* Termination Date cannot precede Joining Date.");

            string username = UsernametextBox.Text.Trim();
            if (!UserController.IsValidUsername(username))
                FlagInvalid(UsernametextBox, UsernameErrorlabel, "* Username must be 3-50 valid characters.");
            else if (UserController.IsUsernameExists(username))
                FlagInvalid(UsernametextBox, UsernameErrorlabel, "* Username already exists.");

            if (!UserController.IsStrongPassword(PasswordtextBox.Text))
                FlagInvalid(PasswordtextBox, PasswordErrorlabel, "* Password does not meet complexity rules.");

            if (!string.Equals(PasswordtextBox.Text, ConfirmPasswordtextBox.Text, StringComparison.Ordinal))
                FlagInvalid(ConfirmPasswordtextBox, ConfirmPasswordErrorlabel, "* Passwords do not match.");

            if (SecurityQuestion1comboBox.SelectedIndex < 0)
                FlagInvalid(SecurityQuestion1comboBox, SecurityQuestion1Errorlabel, "* Select Security Question 1.");
            if (string.IsNullOrWhiteSpace(SecurityAnswer1textBox.Text))
                FlagInvalid(SecurityAnswer1textBox, SecurityAnswer1Errorlabel, "* Answer 1 is required.");
            if (SecurityQuestion2comboBox.SelectedIndex < 0)
                FlagInvalid(SecurityQuestion2comboBox, SecurityQuestion2Errorlabel, "* Select Security Question 2.");
            if (string.IsNullOrWhiteSpace(SecurityAnswer2textBox.Text))
                FlagInvalid(SecurityAnswer2textBox, SecurityAnswer2Errorlabel, "* Answer 2 is required.");

            if (RolecomboBox.SelectedItem is not RoleComboItem selectedRole)
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Select a valid Role.");
            else if (IsRestrictedHigherRoleName(selectedRole.RoleName))
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Accountant cannot be assigned Admin or Manager roles.");

            if (SubRolecomboBox.SelectedItem is not SubRoleComboItem)
                FlagInvalid(SubRolecomboBox, SubRoleErrorlabel, "* Select a valid Sub-Role.");

            if (BranchcomboBox.SelectedItem is not BranchComboItem)
                FlagInvalid(BranchcomboBox, BranchErrorlabel, "* Select a Primary Branch.");

            string costCenter = AssignedCostCenterCodetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(costCenter) && !AccountantController.IsValidCostCenterCode(costCenter))
                FlagInvalid(AssignedCostCenterCodetextBox, CostCenterErrorlabel, "* Cost Center Code must be 2-50 valid chars.");

            string certId = CertificationIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(certId))
            {
                if (certId.Length > 80)
                    FlagInvalid(CertificationIDtextBox, CertificationIDErrorlabel, "* Certification ID cannot exceed 80 characters.");
                else if (AccountantController.IsCertificationIDExists(certId))
                    FlagInvalid(CertificationIDtextBox, CertificationIDErrorlabel, "* Certification ID already exists.");
            }

            if (TwoFactorEnabledcheckBox.Checked)
            {
                string method = TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "None";
                if (string.Equals(method, "None", StringComparison.OrdinalIgnoreCase))
                    FlagInvalid(TwoFactorMethodcomboBox, TwoFactorMethodErrorlabel, "* Select Email, SMS, or Authenticator for 2FA.");
            }

            string pin = PinPasswordtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(pin) && !Regex.IsMatch(pin, @"^\d{4,12}$"))
                FlagInvalid(PinPasswordtextBox, PinErrorlabel, "* Finance PIN must be 4-12 digits.");

            if (PasswordExpiresAtdateTimePicker.Checked && PasswordExpiresAtdateTimePicker.Value.Date <= DateTime.Today)
                FlagInvalid(PasswordExpiresAtdateTimePicker, PasswordExpiresAtErrorlabel, "* Password expiration must be in the future.");

            if (ShiftStartTimedateTimePicker.Checked != ShiftEndTimedateTimePicker.Checked)
                FlagInvalid(ShiftStartTimedateTimePicker, ShiftHoursErrorlabel, "* Provide both Shift Start and End times, or uncheck both.");
            else if (ShiftStartTimedateTimePicker.Checked &&
                     ShiftStartTimedateTimePicker.Value.TimeOfDay == ShiftEndTimedateTimePicker.Value.TimeOfDay)
                FlagInvalid(ShiftEndTimedateTimePicker, ShiftHoursErrorlabel, "* Shift Start and End times cannot be identical.");

            if (!isValid && firstInvalidControl != null)
            {
                mainScrollPanel.ScrollControlIntoView(firstInvalidControl);
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private void Clearbutton_Click(object? sender, EventArgs e)
        {
            LoadLookupData();
            ResetDefaults();
            FullNametextBox.Focus();
        }

        private void Cancelbutton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ResetDefaults()
        {
            _isResettingForm = true;
            _accountantIdCheckTimer.Stop();
            _userIdCheckTimer.Stop();
            _usernameCheckTimer.Stop();
            try
            {
                ClearErrorLabels();
                GenerateAndSetAccountantID();
                GenerateAndSetUserID();

                FullNametextBox.Clear();
                DateOfBirthdateTimePicker.Value = DateTime.Today.AddYears(-26);
                GendercomboBox.SelectedIndex = -1;
                ClearPhotobutton_Click(this, EventArgs.Empty);

                PhoneNumbertextBox.Clear();
                EmailtextBox.Clear();
                AddressrichTextBox.Clear();

                DesignationcomboBox.SelectedIndex = -1;
                DepartmentcomboBox.SelectedItem = "Finance & Accounts";
                NationalIDtextBox.Clear();
                EmploymentTypecomboBox.SelectedItem = "Full-Time";
                MonthlySalarynumericUpDown.Value = 0m;
                EmergencyContactNametextBox.Clear();
                EmergencyContactPhonetextBox.Clear();
                SetPickerDefault(JoiningDatedateTimePicker, DateTime.Today);
                SetPickerDefault(TerminationDatedateTimePicker, DateTime.Today);

                UsernametextBox.Clear();
                PasswordtextBox.Clear();
                ConfirmPasswordtextBox.Clear();
                ResetSecurityQuestionDropdowns();
                SecurityAnswer1textBox.Clear();
                SecurityAnswer2textBox.Clear();

                BranchcomboBox.SelectedIndex = -1;
                if (ReportsToAdmincomboBox.Items.Count > 0)
                    ReportsToAdmincomboBox.SelectedIndex = 0;
                AssignedCostCenterCodetextBox.Clear();
                CertificationIDtextBox.Clear();
                FiscalLedgerScopecomboBox.SelectedItem = "Branch Only";

                MaxExpenseEntryAmountnumericUpDown.Value = 0m;
                MaxJournalAdjustmentAmountnumericUpDown.Value = 0m;
                MaxSupplierPayoutAmountnumericUpDown.Value = 0m;
                MaxPettyCashReconciliationAmountnumericUpDown.Value = 0m;

                TwoFactorEnabledcheckBox.Checked = false;
                TwoFactorMethodcomboBox.SelectedItem = "None";
                TwoFactorMethodcomboBox.Enabled = false;
                PinPasswordtextBox.Clear();
                IsActivecheckBox.Checked = true;
                MustChangePasswordcheckBox.Checked = false;
                SetPickerDefault(PasswordExpiresAtdateTimePicker, DateTime.Today.AddDays(90));
                SetTimePickerDefault(ShiftStartTimedateTimePicker, new TimeSpan(9, 0, 0));
                SetTimePickerDefault(ShiftEndTimedateTimePicker, new TimeSpan(18, 0, 0));

                CanManageExpensescheckBox.Checked = true;
                CanApproveExpensescheckBox.Checked = false;
                CanViewBranchReportscheckBox.Checked = true;
                CanViewReportscheckBox.Checked = true;
                CanExportDatacheckBox.Checked = true;
                CanAuditCashRegisterscheckBox.Checked = true;
                CanManageTaxCompliancecheckBox.Checked = false;
                CanReconcileSupplierscheckBox.Checked = true;
                NotesrichTextBox.Clear();
            }
            finally
            {
                _isResettingForm = false;
            }
        }

        private void ClearErrorLabels()
        {
            foreach (Label lbl in new[]
            {
                AccountantIDErrorlabel, UserIDErrorlabel, FullNameErrorlabel, DOBErrorlabel, GenderErrorlabel, PhotoErrorlabel,
                PhoneErrorlabel, EmailErrorlabel, AddressErrorlabel, NationalIDErrorlabel,
                EmergencyContactNameErrorlabel, EmergencyContactPhoneErrorlabel, EmploymentDatesErrorlabel,
                UsernameErrorlabel, PasswordErrorlabel, ConfirmPasswordErrorlabel,
                SecurityQuestion1Errorlabel, SecurityAnswer1Errorlabel, SecurityQuestion2Errorlabel, SecurityAnswer2Errorlabel,
                RoleErrorlabel, SubRoleErrorlabel, BranchErrorlabel, CostCenterErrorlabel, CertificationIDErrorlabel,
                TwoFactorMethodErrorlabel, PinErrorlabel, PasswordExpiresAtErrorlabel, ShiftHoursErrorlabel
            })
            {
                lbl.Text = string.Empty;
            }
            PasswordStrengthlabel.Text = string.Empty;
            PasswordMatchlabel.Text = string.Empty;
        }

        private static void SetFieldError(Label label, string message)
        {
            label.ForeColor = Color.FromArgb(200, 35, 51);
            label.Text = message;
        }

        private static void SetFieldStatus(Label label, string message, Color color)
        {
            label.ForeColor = color;
            label.Text = message;
        }

        private static void SetPickerDefault(DateTimePicker picker, DateTime defaultDate)
        {
            picker.Value = defaultDate;
            picker.Checked = false;
        }

        private static void SetTimePickerDefault(DateTimePicker picker, TimeSpan time)
        {
            picker.Value = DateTime.Today.Add(time);
            picker.Checked = false;
        }
    }
}
