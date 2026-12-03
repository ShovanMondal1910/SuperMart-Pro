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

namespace SuperMart_Pro.View.Manager
{
    public partial class AddManagerGUI : Form
    {
        private static readonly string[] SecurityQuestions =
        {
            "What was the name of your first school?",
            "What is your mother's maiden name?",
            "What was the name of your first pet?",
            "In what city were you born?",
            "What was your childhood nickname?",
            "What was the make of your first car?",
            "What is your favorite food?",
            "What is the name of the street you grew up on?"
        };

        private bool _isBindingLookups;
        private bool _isUpdatingSecurityQuestions;
        private bool _isResettingForm;
        private readonly System.Windows.Forms.Timer _managerIdCheckTimer;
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

        public AddManagerGUI()
        {
            InitializeComponent();
            AttachMouseWheelGuards();

            _managerIdCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _managerIdCheckTimer.Tick += ManagerIdCheckTimer_Tick;

            _userIdCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _userIdCheckTimer.Tick += UserIdCheckTimer_Tick;

            _usernameCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _usernameCheckTimer.Tick += UsernameCheckTimer_Tick;

            RolecomboBox.SelectedIndexChanged += RolecomboBox_SelectedIndexChanged;
            ManagerIDtextBox.TextChanged += ManagerIDtextBox_TextChanged;
            UserIDtextBox.TextChanged += UserIDtextBox_TextChanged;
            UsernametextBox.TextChanged += UsernametextBox_TextChanged;
            PasswordtextBox.TextChanged += PasswordFields_TextChanged;
            ConfirmPasswordtextBox.TextChanged += PasswordFields_TextChanged;
            SecurityQuestion1comboBox.SelectedIndexChanged += SecurityQuestion1comboBox_SelectedIndexChanged;
            SecurityQuestion2comboBox.SelectedIndexChanged += SecurityQuestion2comboBox_SelectedIndexChanged;

            Load += AddManagerGUI_Load;
            Resize += (_, _) => AdjustDesktopMargins();
            FormClosed += (_, _) =>
            {
                _managerIdCheckTimer.Dispose();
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
            PreventMouseWheelValueChange(TwoFactorMethodcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(MaxDiscountPercentnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxRefundApprovalAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxPurchaseApprovalAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxExpenseApprovalAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxCashDrawerVariancenumericUpDown, mainScrollPanel);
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

        private void AddManagerGUI_Load(object? sender, EventArgs e)
        {
            ManagerController.EnsureTablesCreated();
            LoadLookupData();
            ResetDefaults();
            AdjustDesktopMargins();
        }

        private void AdjustDesktopMargins()
        {
            int width = mainScrollPanel.ClientSize.Width;
            if (width <= 0)
                return;

            int sidePadding = width > 2048 ? Math.Max(32, (width - 1920) / 2) : 28;
            mainScrollPanel.Padding = new Padding(sidePadding, 18, sidePadding, 18);
        }

        private void LoadLookupData()
        {
            _isBindingLookups = true;
            try
            {
                List<Models.Role> activeRoles = RoleController.GetAllRoles(activeOnly: true);
                Models.Role? managerRoleEntity = activeRoles.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));

                // Managers cannot assign Admin/SuperAdmin or higher-hierarchy roles.
                List<RoleComboItem> roleItems = activeRoles
                    .Where(r => !IsRestrictedAdminRoleName(r.RoleName) &&
                                (managerRoleEntity == null || r.HierarchyLevel >= managerRoleEntity.HierarchyLevel))
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                RolecomboBox.DataSource = null;
                RolecomboBox.Items.Clear();
                RolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                RolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                RolecomboBox.DataSource = roleItems;

                RoleComboItem? managerRole = roleItems.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));
                if (managerRole != null)
                    RolecomboBox.SelectedValue = managerRole.RoleID;
                else if (roleItems.Count > 0)
                    RolecomboBox.SelectedIndex = 0;
                else
                    RolecomboBox.SelectedIndex = -1;

                LoadManagerDesignations(activeRoles);
                LoadSubRolesForSelectedRole();
                LoadBranches();
                LoadReportingAdmins();
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private static bool IsRestrictedAdminRoleName(string? roleName)
        {
            return string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(roleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(roleName, "Super Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void LoadManagerDesignations(List<Models.Role>? cachedActiveRoles = null)
        {
            List<Models.Role> activeRoles = cachedActiveRoles ?? RoleController.GetAllRoles(activeOnly: true);
            Models.Role? managerRole = activeRoles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));

            List<Models.SubRole> managerSubRoles = managerRole != null
                ? RoleController.GetAllSubRoles(managerRole.RoleID, activeOnly: true)
                : RoleController.GetAllSubRoles(activeOnly: true)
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
            SubRolecomboBox.SelectedIndex = -1;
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

            SupervisedBranchescheckedListBox.Items.Clear();
            foreach (BranchComboItem item in branchItems)
                SupervisedBranchescheckedListBox.Items.Add(item, false);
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

        private void GenerateAndSetManagerID()
        {
            ManagerIDtextBox.Text = ManagerIDGenarator.GenerateManagerID();
        }

        private void GenerateAndSetUserID()
        {
            UserIDtextBox.Text = UserIDGenarator.GenerateUserID();
        }

        private void ManagerIDtextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm)
                return;

            _managerIdCheckTimer.Stop();
            string managerID = ManagerIDtextBox.Text.Trim();
            if (string.IsNullOrEmpty(managerID))
            {
                SetFieldError(ManagerIDErrorlabel, string.Empty);
                return;
            }

            if (!UserController.IsValidID(managerID))
            {
                SetFieldError(ManagerIDErrorlabel, "* Manager ID must be 2-50 alphanumeric, '-', or '_' characters.");
                return;
            }

            _managerIdCheckTimer.Start();
        }

        private void ManagerIdCheckTimer_Tick(object? sender, EventArgs e)
        {
            _managerIdCheckTimer.Stop();
            string managerID = ManagerIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(managerID) || !UserController.IsValidID(managerID))
                return;

            if (ManagerController.IsManagerIDExists(managerID))
                SetFieldError(ManagerIDErrorlabel, "* Manager ID already exists.");
            else
                SetFieldSuccess(ManagerIDErrorlabel, "\u2713 Manager ID is available.");
        }

        private void UserIDtextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm)
                return;

            _userIdCheckTimer.Stop();
            string userID = UserIDtextBox.Text.Trim();
            if (string.IsNullOrEmpty(userID))
            {
                SetFieldError(UserIDErrorlabel, string.Empty);
                return;
            }

            if (!UserController.IsValidID(userID))
            {
                SetFieldError(UserIDErrorlabel, "* User ID must be 2-50 alphanumeric, '-', or '_' characters.");
                return;
            }

            _userIdCheckTimer.Start();
        }

        private void UserIdCheckTimer_Tick(object? sender, EventArgs e)
        {
            _userIdCheckTimer.Stop();
            string userID = UserIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(userID) || !UserController.IsValidID(userID))
                return;

            if (UserController.IsUserIDExists(userID))
                SetFieldError(UserIDErrorlabel, "* User ID already exists.");
            else
                SetFieldSuccess(UserIDErrorlabel, "\u2713 User ID is available.");
        }

        private void UsernametextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm)
                return;

            _usernameCheckTimer.Stop();
            string username = UsernametextBox.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                SetFieldError(UsernameErrorlabel, string.Empty);
                return;
            }

            if (!UserController.IsValidUsername(username))
            {
                SetFieldError(UsernameErrorlabel, "* Username must be 4-50 characters (letters, digits, '.', '_', or '-').");
                return;
            }

            _usernameCheckTimer.Start();
        }

        private void UsernameCheckTimer_Tick(object? sender, EventArgs e)
        {
            _usernameCheckTimer.Stop();
            string username = UsernametextBox.Text.Trim();
            if (string.IsNullOrEmpty(username) || !UserController.IsValidUsername(username))
                return;

            if (UserController.IsUsernameExists(username))
                SetFieldError(UsernameErrorlabel, "* Username is already taken.");
            else
                SetFieldSuccess(UsernameErrorlabel, "\u2713 Username is available.");
        }

        private void PasswordFields_TextChanged(object? sender, EventArgs e)
        {
            if (_isResettingForm)
                return;

            UpdatePasswordLiveFeedback();
        }

        private void UpdatePasswordLiveFeedback()
        {
            string password = PasswordtextBox.Text;
            string confirmPassword = ConfirmPasswordtextBox.Text;
            string username = UsernametextBox.Text.Trim();

            if (string.IsNullOrEmpty(password))
                SetFieldError(PasswordErrorlabel, string.Empty);
            else if (!UserController.IsStrongPassword(password))
                SetFieldError(PasswordErrorlabel, "* Password must be 8-100 chars with uppercase, lowercase, and digit.");
            else if (!string.IsNullOrWhiteSpace(username) && string.Equals(password, username, StringComparison.OrdinalIgnoreCase))
                SetFieldError(PasswordErrorlabel, "* Password cannot be the same as Username.");
            else
                SetFieldSuccess(PasswordErrorlabel, "\u2713 Strong password.");

            if (string.IsNullOrEmpty(confirmPassword))
                SetFieldError(ConfirmPasswordErrorlabel, string.Empty);
            else if (string.Equals(password, confirmPassword, StringComparison.Ordinal))
                SetFieldSuccess(ConfirmPasswordErrorlabel, "\u2713 Passwords match.");
            else
                SetFieldError(ConfirmPasswordErrorlabel, "* Passwords do not match.");
        }

        private void SecurityQuestion1comboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingSecurityQuestions || _isResettingForm)
                return;

            SyncSecurityQuestionOptions(SecurityQuestion1comboBox, SecurityQuestion2comboBox);
            SetFieldError(SecurityQuestion1Errorlabel, string.Empty);
        }

        private void SecurityQuestion2comboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingSecurityQuestions || _isResettingForm)
                return;

            SyncSecurityQuestionOptions(SecurityQuestion2comboBox, SecurityQuestion1comboBox);
            SetFieldError(SecurityQuestion2Errorlabel, string.Empty);
        }

        private void SyncSecurityQuestionOptions(ComboBox changedCombo, ComboBox otherCombo)
        {
            _isUpdatingSecurityQuestions = true;
            try
            {
                string? selectedInChanged = changedCombo.SelectedItem?.ToString();
                string? selectedInOther = otherCombo.SelectedItem?.ToString();

                otherCombo.Items.Clear();
                foreach (string question in SecurityQuestions)
                {
                    if (!string.IsNullOrWhiteSpace(selectedInChanged) &&
                        string.Equals(question, selectedInChanged, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    otherCombo.Items.Add(question);
                }

                if (!string.IsNullOrWhiteSpace(selectedInOther) &&
                    !string.Equals(selectedInOther, selectedInChanged, StringComparison.OrdinalIgnoreCase))
                {
                    otherCombo.SelectedItem = selectedInOther;
                }
                else
                {
                    otherCombo.SelectedIndex = -1;
                }
            }
            finally
            {
                _isUpdatingSecurityQuestions = false;
            }
        }

        private void ResetSecurityQuestionDropdowns()
        {
            _isUpdatingSecurityQuestions = true;
            try
            {
                SecurityQuestion1comboBox.Items.Clear();
                SecurityQuestion2comboBox.Items.Clear();
                foreach (string question in SecurityQuestions)
                {
                    SecurityQuestion1comboBox.Items.Add(question);
                    SecurityQuestion2comboBox.Items.Add(question);
                }
                SecurityQuestion1comboBox.SelectedIndex = -1;
                SecurityQuestion2comboBox.SelectedIndex = -1;
            }
            finally
            {
                _isUpdatingSecurityQuestions = false;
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

            string designation = (DesignationcomboBox.SelectedItem as SubRoleComboItem)?.SubRoleName
                ?? string.Empty;
            string department = DepartmentcomboBox.SelectedItem?.ToString() ?? string.Empty;
            string employmentType = EmploymentTypecomboBox.SelectedItem?.ToString() ?? "Full-Time";
            string reportsToAdminID = (ReportsToAdmincomboBox.SelectedItem as AdminComboItem)?.AdminID ?? string.Empty;

            List<string> supervisedBranches = SupervisedBranchescheckedListBox.CheckedItems
                .OfType<BranchComboItem>()
                .Select(b => b.BranchID)
                .ToList();

            if (!supervisedBranches.Any(id => string.Equals(id, selectedBranch.BranchID, StringComparison.OrdinalIgnoreCase)))
                supervisedBranches.Add(selectedBranch.BranchID);

            string passwordHash = PasswordHasher.HashPassword(PasswordtextBox.Text);
            string securityAnswer1Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer1textBox.Text);
            string securityAnswer2Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer2textBox.Text);
            string pinHash = string.IsNullOrWhiteSpace(PinPasswordtextBox.Text)
                ? string.Empty
                : PinHasher.HashPin(PinPasswordtextBox.Text);

            var manager = new Models.Manager(
                managerID: ManagerIDtextBox.Text.Trim().ToUpperInvariant(),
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
                supervisedBranchIDs: supervisedBranches,
                maxDiscountPercent: MaxDiscountPercentnumericUpDown.Value,
                maxRefundApprovalAmount: MaxRefundApprovalAmountnumericUpDown.Value,
                maxPurchaseApprovalAmount: MaxPurchaseApprovalAmountnumericUpDown.Value,
                maxExpenseApprovalAmount: MaxExpenseApprovalAmountnumericUpDown.Value,
                maxCashDrawerVariance: MaxCashDrawerVariancenumericUpDown.Value,
                twoFactorEnabled: TwoFactorEnabledcheckBox.Checked,
                twoFactorMethod: TwoFactorEnabledcheckBox.Checked
                    ? (TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "None")
                    : "None",
                pinHash: pinHash,
                mustChangePassword: MustChangePasswordcheckBox.Checked,
                passwordExpiresAt: PasswordExpiresAtdateTimePicker.Checked ? PasswordExpiresAtdateTimePicker.Value.Date : null,
                shiftStartTime: ShiftStartTimedateTimePicker.Checked ? ShiftStartTimedateTimePicker.Value.TimeOfDay : null,
                shiftEndTime: ShiftEndTimedateTimePicker.Checked ? ShiftEndTimedateTimePicker.Value.TimeOfDay : null,
                canManageStaff: CanManageStaffcheckBox.Checked,
                canManageInventory: CanManageInventorycheckBox.Checked,
                canApprovePurchases: CanApprovePurchasescheckBox.Checked,
                canViewBranchReports: CanViewBranchReportscheckBox.Checked,
                canOverridePrices: CanOverridePricescheckBox.Checked,
                canVoidTransactions: CanVoidTransactionscheckBox.Checked,
                canCloseRegister: CanCloseRegistercheckBox.Checked,
                canApproveExpenses: CanApproveExpensescheckBox.Checked,
                notes: NotesrichTextBox.Text.Trim()
            );

            if (ManagerController.AddManager(manager, out string errorMessage))
            {
                MessageBox.Show(
                    $"Manager \"{manager.FullName}\" saved successfully (Manager ID: {manager.ManagerID}, User ID: {manager.UserID}).",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadLookupData();
                ResetDefaults();
                FullNametextBox.Focus();
            }
            else
            {
                MessageBox.Show($"Failed to save manager: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

            void FlagInvalid(Control input, Label errorLabel, string message)
            {
                SetFieldError(errorLabel, message);
                firstInvalidControl ??= input;
                isValid = false;
            }

            // Identity & Personal Info
            string managerID = ManagerIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(managerID))
                FlagInvalid(ManagerIDtextBox, ManagerIDErrorlabel, "* Manager ID is required.");
            else if (!UserController.IsValidID(managerID))
                FlagInvalid(ManagerIDtextBox, ManagerIDErrorlabel, "* Manager ID must be 2-50 alphanumeric, '-', or '_' characters.");
            else if (ManagerController.IsManagerIDExists(managerID))
                FlagInvalid(ManagerIDtextBox, ManagerIDErrorlabel, "* Manager ID already exists.");
            else
                SetFieldSuccess(ManagerIDErrorlabel, "\u2713 Manager ID is available.");

            string userID = UserIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(userID))
                FlagInvalid(UserIDtextBox, UserIDErrorlabel, "* User ID is required.");
            else if (!UserController.IsValidID(userID))
                FlagInvalid(UserIDtextBox, UserIDErrorlabel, "* User ID must be 2-50 alphanumeric, '-', or '_' characters.");
            else if (UserController.IsUserIDExists(userID))
                FlagInvalid(UserIDtextBox, UserIDErrorlabel, "* User ID already exists.");
            else
                SetFieldSuccess(UserIDErrorlabel, "\u2713 User ID is available.");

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

            // Contact & Address
            string phone = PhoneNumbertextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number is required.");
            else if (!UserController.IsValidPhoneNumber(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Invalid Phone Number (7-15 digits).");
            else if (UserController.IsPhoneNumberExists(phone))
                FlagInvalid(PhoneNumbertextBox, PhoneNumberErrorlabel, "* Phone Number already exists.");

            string email = EmailtextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email is required.");
            else if (!UserController.IsValidEmail(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Invalid Email address.");
            else if (UserController.IsEmailExists(email))
                FlagInvalid(EmailtextBox, EmailErrorlabel, "* Email already exists.");

            string address = AddressrichTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
                FlagInvalid(AddressrichTextBox, AddressErrorlabel, "* Address is required.");
            else if (address.Length is < 5 or > 255)
                FlagInvalid(AddressrichTextBox, AddressErrorlabel, "* Address must be between 5 and 255 characters.");

            // HR & Employment Details
            string nationalID = NationalIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nationalID))
            {
                if (!ManagerController.IsValidNationalID(nationalID))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID must be 5-50 alphanumeric, '-', or '_' characters.");
                else if (ManagerController.IsNationalIDExists(nationalID))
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

            // Account & Recovery
            string username = UsernametextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
                FlagInvalid(UsernametextBox, UsernameErrorlabel, "* Username is required.");
            else if (!UserController.IsValidUsername(username))
                FlagInvalid(UsernametextBox, UsernameErrorlabel, "* Username must be 4-50 characters (letters, digits, '.', '_', '-').");
            else if (UserController.IsUsernameExists(username))
                FlagInvalid(UsernametextBox, UsernameErrorlabel, "* Username already exists.");
            else
                SetFieldSuccess(UsernameErrorlabel, "\u2713 Username is available.");

            string password = PasswordtextBox.Text;
            if (string.IsNullOrEmpty(password))
                FlagInvalid(PasswordtextBox, PasswordErrorlabel, "* Password is required.");
            else if (!UserController.IsStrongPassword(password))
                FlagInvalid(PasswordtextBox, PasswordErrorlabel, "* Password must be 8-100 chars with uppercase, lowercase, and digit.");
            else if (!string.IsNullOrWhiteSpace(username) && string.Equals(password, username, StringComparison.OrdinalIgnoreCase))
                FlagInvalid(PasswordtextBox, PasswordErrorlabel, "* Password cannot be the same as Username.");
            else
                SetFieldSuccess(PasswordErrorlabel, "\u2713 Strong password.");

            string confirmPassword = ConfirmPasswordtextBox.Text;
            if (string.IsNullOrEmpty(confirmPassword))
                FlagInvalid(ConfirmPasswordtextBox, ConfirmPasswordErrorlabel, "* Confirm Password is required.");
            else if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
                FlagInvalid(ConfirmPasswordtextBox, ConfirmPasswordErrorlabel, "* Passwords do not match.");
            else
                SetFieldSuccess(ConfirmPasswordErrorlabel, "\u2713 Passwords match.");

            string? securityQuestion1 = SecurityQuestion1comboBox.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(securityQuestion1))
                FlagInvalid(SecurityQuestion1comboBox, SecurityQuestion1Errorlabel, "* Security Question 1 is required.");

            string answer1 = SecurityAnswer1textBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(answer1))
                FlagInvalid(SecurityAnswer1textBox, SecurityAnswer1Errorlabel, "* Security Answer 1 is required.");
            else if (answer1.Length < 2)
                FlagInvalid(SecurityAnswer1textBox, SecurityAnswer1Errorlabel, "* Security Answer 1 must be at least 2 characters.");

            string? securityQuestion2 = SecurityQuestion2comboBox.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(securityQuestion2))
                FlagInvalid(SecurityQuestion2comboBox, SecurityQuestion2Errorlabel, "* Security Question 2 is required.");
            else if (!string.IsNullOrWhiteSpace(securityQuestion1) &&
                     string.Equals(securityQuestion1, securityQuestion2, StringComparison.OrdinalIgnoreCase))
                FlagInvalid(SecurityQuestion2comboBox, SecurityQuestion2Errorlabel, "* Security Question 2 must differ from Question 1.");

            string answer2 = SecurityAnswer2textBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(answer2))
                FlagInvalid(SecurityAnswer2textBox, SecurityAnswer2Errorlabel, "* Security Answer 2 is required.");
            else if (answer2.Length < 2)
                FlagInvalid(SecurityAnswer2textBox, SecurityAnswer2Errorlabel, "* Security Answer 2 must be at least 2 characters.");

            // Role, Sub-Role & Supervision Scope
            if (RolecomboBox.SelectedItem is not RoleComboItem selectedRole)
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Please select a valid Role.");
            else if (IsRestrictedAdminRoleName(selectedRole.RoleName))
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Managers cannot assign Admin roles.");

            if (SubRolecomboBox.SelectedItem is not SubRoleComboItem)
                FlagInvalid(SubRolecomboBox, SubRoleErrorlabel, "* Please select a valid Sub-Role.");

            if (BranchcomboBox.SelectedItem is not BranchComboItem)
                FlagInvalid(BranchcomboBox, BranchErrorlabel, "* Please select a Primary Branch.");

            // Security, Override & Shift Controls
            if (TwoFactorEnabledcheckBox.Checked)
            {
                string method = TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "None";
                if (string.Equals(method, "None", StringComparison.OrdinalIgnoreCase))
                    FlagInvalid(TwoFactorMethodcomboBox, TwoFactorMethodErrorlabel, "* Select Email, SMS, or Authenticator for 2FA.");
            }

            string pin = PinPasswordtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(pin) && !Regex.IsMatch(pin, @"^\d{4,12}$"))
                FlagInvalid(PinPasswordtextBox, PinErrorlabel, "* Override PIN must be 4-12 digits.");

            if (PasswordExpiresAtdateTimePicker.Checked &&
                PasswordExpiresAtdateTimePicker.Value.Date <= DateTime.Today)
            {
                FlagInvalid(PasswordExpiresAtdateTimePicker, PasswordExpiresAtErrorlabel, "* Password expiration date must be in the future.");
            }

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
            _managerIdCheckTimer.Stop();
            _userIdCheckTimer.Stop();
            _usernameCheckTimer.Stop();
            try
            {
                ClearErrorLabels();

                // Identity & Personal Info
                GenerateAndSetManagerID();
                GenerateAndSetUserID();
                FullNametextBox.Clear();
                DateOfBirthdateTimePicker.Value = DateTime.Today.AddYears(-25);
                GendercomboBox.SelectedIndex = -1;
                ClearPhotobutton_Click(this, EventArgs.Empty);

                // Contact & Address
                PhoneNumbertextBox.Clear();
                EmailtextBox.Clear();
                AddressrichTextBox.Clear();

                // HR & Employment Details
                DesignationcomboBox.SelectedIndex = -1;
                DepartmentcomboBox.SelectedIndex = -1;
                NationalIDtextBox.Clear();
                EmploymentTypecomboBox.SelectedItem = "Full-Time";
                MonthlySalarynumericUpDown.Value = 0m;
                EmergencyContactNametextBox.Clear();
                EmergencyContactPhonetextBox.Clear();
                SetPickerDefault(JoiningDatedateTimePicker, DateTime.Today);
                SetPickerDefault(TerminationDatedateTimePicker, DateTime.Today);

                // Account & Recovery
                UsernametextBox.Clear();
                PasswordtextBox.Clear();
                ConfirmPasswordtextBox.Clear();
                ResetSecurityQuestionDropdowns();
                SecurityAnswer1textBox.Clear();
                SecurityAnswer2textBox.Clear();

                // Role, Sub-Role & Supervision Scope
                int managerIndex = RolecomboBox.Items.OfType<RoleComboItem>()
                    .ToList()
                    .FindIndex(r => string.Equals(r.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));
                if (managerIndex >= 0)
                    RolecomboBox.SelectedIndex = managerIndex;
                else
                    RolecomboBox.SelectedIndex = RolecomboBox.Items.Count > 0 ? 0 : -1;

                SubRolecomboBox.SelectedIndex = -1;
                BranchcomboBox.SelectedIndex = -1;
                if (ReportsToAdmincomboBox.Items.Count > 0)
                    ReportsToAdmincomboBox.SelectedIndex = 0;
                IsActivecheckBox.Checked = true;
                for (int i = 0; i < SupervisedBranchescheckedListBox.Items.Count; i++)
                    SupervisedBranchescheckedListBox.SetItemChecked(i, false);

                // Operational & POS Approval Limits
                MaxDiscountPercentnumericUpDown.Value = 0m;
                MaxRefundApprovalAmountnumericUpDown.Value = 0m;
                MaxPurchaseApprovalAmountnumericUpDown.Value = 0m;
                MaxExpenseApprovalAmountnumericUpDown.Value = 0m;
                MaxCashDrawerVariancenumericUpDown.Value = 0m;

                // Security, Override & Shift Controls
                TwoFactorEnabledcheckBox.Checked = false;
                TwoFactorMethodcomboBox.SelectedItem = "None";
                TwoFactorMethodcomboBox.Enabled = false;
                PinPasswordtextBox.Clear();
                MustChangePasswordcheckBox.Checked = false;
                SetPickerDefault(PasswordExpiresAtdateTimePicker, DateTime.Today.AddMonths(3));
                SetPickerDefault(ShiftStartTimedateTimePicker, DateTime.Today.AddHours(9));
                SetPickerDefault(ShiftEndTimedateTimePicker, DateTime.Today.AddHours(18));

                // Manager Operational Capabilities
                CanManageStaffcheckBox.Checked = false;
                CanManageInventorycheckBox.Checked = false;
                CanApprovePurchasescheckBox.Checked = false;
                CanViewBranchReportscheckBox.Checked = false;
                CanOverridePricescheckBox.Checked = false;
                CanVoidTransactionscheckBox.Checked = false;
                CanCloseRegistercheckBox.Checked = false;
                CanApproveExpensescheckBox.Checked = false;

                // Notes
                NotesrichTextBox.Clear();
            }
            finally
            {
                _isResettingForm = false;
            }
        }

        private static void SetPickerDefault(DateTimePicker picker, DateTime value)
        {
            picker.Checked = true;
            picker.Value = value;
            picker.Checked = false;
        }

        private static void SetFieldError(Label errorLabel, string message)
        {
            errorLabel.ForeColor = Color.Firebrick;
            errorLabel.Text = message;
            errorLabel.Visible = !string.IsNullOrEmpty(message);
        }

        private static void SetFieldSuccess(Label statusLabel, string message)
        {
            statusLabel.ForeColor = Color.ForestGreen;
            statusLabel.Text = message;
            statusLabel.Visible = !string.IsNullOrEmpty(message);
        }

        private void ClearErrorLabels()
        {
            SetFieldError(ManagerIDErrorlabel, string.Empty);
            SetFieldError(UserIDErrorlabel, string.Empty);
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
            SetFieldError(UsernameErrorlabel, string.Empty);
            SetFieldError(PasswordErrorlabel, string.Empty);
            SetFieldError(ConfirmPasswordErrorlabel, string.Empty);
            SetFieldError(SecurityQuestion1Errorlabel, string.Empty);
            SetFieldError(SecurityAnswer1Errorlabel, string.Empty);
            SetFieldError(SecurityQuestion2Errorlabel, string.Empty);
            SetFieldError(SecurityAnswer2Errorlabel, string.Empty);
            SetFieldError(RoleErrorlabel, string.Empty);
            SetFieldError(SubRoleErrorlabel, string.Empty);
            SetFieldError(BranchErrorlabel, string.Empty);
            SetFieldError(TwoFactorMethodErrorlabel, string.Empty);
            SetFieldError(PinErrorlabel, string.Empty);
            SetFieldError(PasswordExpiresAtErrorlabel, string.Empty);
            SetFieldError(ShiftHoursErrorlabel, string.Empty);
        }
    }
}
