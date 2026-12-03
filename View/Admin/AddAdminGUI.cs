using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Admin
{
    public partial class AddAdminGUI : Form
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

        public AddAdminGUI()
        {
            InitializeComponent();
            AttachMouseWheelGuards();

            _userIdCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _userIdCheckTimer.Tick += UserIdCheckTimer_Tick;

            _usernameCheckTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _usernameCheckTimer.Tick += UsernameCheckTimer_Tick;

            RolecomboBox.SelectedIndexChanged += RolecomboBox_SelectedIndexChanged;
            UserIDtextBox.TextChanged += UserIDtextBox_TextChanged;
            UsernametextBox.TextChanged += UsernametextBox_TextChanged;
            PasswordtextBox.TextChanged += PasswordFields_TextChanged;
            ConfirmPasswordtextBox.TextChanged += PasswordFields_TextChanged;
            SecurityQuestion1comboBox.SelectedIndexChanged += SecurityQuestion1comboBox_SelectedIndexChanged;
            SecurityQuestion2comboBox.SelectedIndexChanged += SecurityQuestion2comboBox_SelectedIndexChanged;

            Load += AddAdminGUI_Load;
            Resize += (_, _) => AdjustDesktopMargins();
            FormClosed += (_, _) =>
            {
                _userIdCheckTimer.Dispose();
                _usernameCheckTimer.Dispose();
            };
        }

        private void AttachMouseWheelGuards()
        {
            PreventMouseWheelValueChange(GendercomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(DesignationcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(DepartmentcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(SecurityQuestion1comboBox, mainScrollPanel);
            PreventMouseWheelValueChange(SecurityQuestion2comboBox, mainScrollPanel);
            PreventMouseWheelValueChange(RolecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(SubRolecomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(BranchcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(TwoFactorMethodcomboBox, mainScrollPanel);
            PreventMouseWheelValueChange(MaxDiscountPercentnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxRefundApprovalAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxPurchaseApprovalAmountnumericUpDown, mainScrollPanel);
            PreventMouseWheelValueChange(MaxExpenseApprovalAmountnumericUpDown, mainScrollPanel);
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

        private void AddAdminGUI_Load(object? sender, EventArgs e)
        {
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
                List<RoleComboItem> roleItems = activeRoles
                    .Select(r => new RoleComboItem { RoleID = r.RoleID, RoleName = r.RoleName })
                    .ToList();

                RolecomboBox.DataSource = null;
                RolecomboBox.Items.Clear();
                RolecomboBox.DisplayMember = nameof(RoleComboItem.DisplayText);
                RolecomboBox.ValueMember = nameof(RoleComboItem.RoleID);
                RolecomboBox.DataSource = roleItems;

                RoleComboItem? adminRole = roleItems.FirstOrDefault(r =>
                    string.Equals(r.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));
                if (adminRole != null)
                    RolecomboBox.SelectedValue = adminRole.RoleID;
                else if (roleItems.Count > 0)
                    RolecomboBox.SelectedIndex = 0;
                else
                    RolecomboBox.SelectedIndex = -1;

                LoadAdminDesignations(activeRoles);
                LoadSubRolesForSelectedRole();
                LoadBranches();
            }
            finally
            {
                _isBindingLookups = false;
            }
        }

        private void LoadAdminDesignations(List<Models.Role>? cachedActiveRoles = null)
        {
            List<Models.Role> activeRoles = cachedActiveRoles ?? RoleController.GetAllRoles(activeOnly: true);
            Models.Role? adminRole = activeRoles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));

            List<Models.SubRole> adminSubRoles = adminRole != null
                ? RoleController.GetAllSubRoles(adminRole.RoleID, activeOnly: true)
                : RoleController.GetAllSubRoles(activeOnly: true)
                    .Where(sr => string.Equals(sr.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var items = adminSubRoles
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

            AssignedBranchescheckedListBox.Items.Clear();
            foreach (BranchComboItem item in branchItems)
                AssignedBranchescheckedListBox.Items.Add(item, false);
        }

        private void RolecomboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingLookups)
                return;

            LoadSubRolesForSelectedRole();
        }

        private void GenerateAndSetAdminID()
        {
            AdminIDtextBox.Text = AdminIDGenarator.GenerateAdminID();
        }

        private void GenerateAndSetUserID()
        {
            UserIDtextBox.Text = UserIDGenarator.GenerateUserID();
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
                Title = "Select Admin Photo",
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

        private void CanAccessAllBranchescheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            AssignedBranchescheckedListBox.Enabled = !CanAccessAllBranchescheckBox.Checked;
        }

        private void IsSuperAdmincheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (IsSuperAdmincheckBox.Checked)
                CanAccessAllBranchescheckBox.Checked = true;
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
                ?? DesignationcomboBox.Text.Trim();
            string department = DepartmentcomboBox.SelectedItem?.ToString() ?? string.Empty;

            List<string> assignedBranches = CanAccessAllBranchescheckBox.Checked
                ? new List<string>()
                : AssignedBranchescheckedListBox.CheckedItems
                    .OfType<BranchComboItem>()
                    .Select(b => b.BranchID)
                    .ToList();

            if (!CanAccessAllBranchescheckBox.Checked &&
                !assignedBranches.Any(id => string.Equals(id, selectedBranch.BranchID, StringComparison.OrdinalIgnoreCase)))
            {
                assignedBranches.Add(selectedBranch.BranchID);
            }

            string passwordHash = PasswordHasher.HashPassword(PasswordtextBox.Text);
            string securityAnswer1Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer1textBox.Text);
            string securityAnswer2Hash = SecurityAnswerHasher.HashAnswer(SecurityAnswer2textBox.Text);
            string pinHash = string.IsNullOrWhiteSpace(PinPasswordtextBox.Text)
                ? string.Empty
                : PinHasher.HashPin(PinPasswordtextBox.Text);

            DateTime? joiningDate = JoiningDatedateTimePicker.Checked ? JoiningDatedateTimePicker.Value.Date : null;
            DateTime? terminationDate = TerminationDatedateTimePicker.Checked ? TerminationDatedateTimePicker.Value.Date : null;
            DateTime? passwordExpiresAt = PasswordExpiresAtdateTimePicker.Checked ? PasswordExpiresAtdateTimePicker.Value.Date : null;
            TimeSpan? shiftStartTime = ShiftStartTimedateTimePicker.Checked ? ShiftStartTimedateTimePicker.Value.TimeOfDay : null;
            TimeSpan? shiftEndTime = ShiftEndTimedateTimePicker.Checked ? ShiftEndTimedateTimePicker.Value.TimeOfDay : null;

            var admin = new Models.Admin(
                adminID: AdminIDtextBox.Text.Trim().ToUpperInvariant(),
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
                isSuperAdmin: IsSuperAdmincheckBox.Checked,
                designation: designation,
                department: department,
                nationalID: NationalIDtextBox.Text.Trim(),
                emergencyContactName: EmergencyContactNametextBox.Text.Trim(),
                emergencyContactPhone: EmergencyContactPhonetextBox.Text.Trim(),
                joiningDate: joiningDate,
                terminationDate: terminationDate,
                canAccessAllBranches: CanAccessAllBranchescheckBox.Checked,
                assignedBranchIDs: assignedBranches,
                maxDiscountPercent: MaxDiscountPercentnumericUpDown.Value,
                maxRefundApprovalAmount: MaxRefundApprovalAmountnumericUpDown.Value,
                maxPurchaseApprovalAmount: MaxPurchaseApprovalAmountnumericUpDown.Value,
                maxExpenseApprovalAmount: MaxExpenseApprovalAmountnumericUpDown.Value,
                requiresDualApprovalAboveLimit: RequiresDualApprovalAboveLimitcheckBox.Checked,
                twoFactorEnabled: TwoFactorEnabledcheckBox.Checked,
                twoFactorMethod: TwoFactorEnabledcheckBox.Checked
                    ? (TwoFactorMethodcomboBox.SelectedItem?.ToString() ?? "None")
                    : "None",
                pinHash: pinHash,
                mustChangePassword: MustChangePasswordcheckBox.Checked,
                passwordExpiresAt: passwordExpiresAt,
                allowedIPRange: AllowedIPRangetextBox.Text.Trim(),
                shiftStartTime: shiftStartTime,
                shiftEndTime: shiftEndTime,
                canManageSystemSettings: CanManageSystemSettingscheckBox.Checked,
                canViewAuditLogs: CanViewAuditLogscheckBox.Checked,
                canManageBackups: CanManageBackupscheckBox.Checked,
                canManageTaxAndPromotions: CanManageTaxAndPromotionscheckBox.Checked,
                canOverridePrices: CanOverridePricescheckBox.Checked,
                notes: NotesrichTextBox.Text.Trim()
            );

            if (AdminController.AddAdmin(admin, out string errorMessage))
            {
                MessageBox.Show(
                    $"Admin \"{admin.FullName}\" saved successfully (Admin ID: {admin.AdminID}, User ID: {admin.UserID}).",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadLookupData();
                ResetDefaults();
                FullNametextBox.Focus();
            }
            else
            {
                MessageBox.Show($"Failed to save admin: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string adminID = AdminIDtextBox.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(adminID))
                FlagInvalid(AdminIDtextBox, AdminIDErrorlabel, "* Admin ID is required.");
            else if (!UserController.IsValidID(adminID))
                FlagInvalid(AdminIDtextBox, AdminIDErrorlabel, "* Admin ID must be 2-50 alphanumeric, '-', or '_' characters.");
            else if (AdminController.IsAdminIDExists(adminID))
                FlagInvalid(AdminIDtextBox, AdminIDErrorlabel, "* Admin ID already exists.");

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
                FlagInvalid(DateOfBirthdateTimePicker, DateOfBirthErrorlabel, "* Admin must be between 18 and 100 years old.");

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

            // HR & Emergency Details
            string nationalID = NationalIDtextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nationalID))
            {
                if (!AdminController.IsValidNationalID(nationalID))
                    FlagInvalid(NationalIDtextBox, NationalIDErrorlabel, "* National ID must be 5-50 alphanumeric, '-', or '_' characters.");
                else if (AdminController.IsNationalIDExists(nationalID))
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

            // Role, Sub-Role & Branch Scope
            if (RolecomboBox.SelectedItem is not RoleComboItem)
                FlagInvalid(RolecomboBox, RoleErrorlabel, "* Please select a valid Role.");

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
            if (!string.IsNullOrWhiteSpace(pin) && !AdminController.IsValidPin(pin))
                FlagInvalid(PinPasswordtextBox, PinErrorlabel, "* Override PIN must be 4-12 digits.");

            if (PasswordExpiresAtdateTimePicker.Checked &&
                PasswordExpiresAtdateTimePicker.Value.Date <= DateTime.Today)
            {
                FlagInvalid(PasswordExpiresAtdateTimePicker, PasswordExpiresAtErrorlabel, "* Password expiration date must be in the future.");
            }

            string allowedIpRange = AllowedIPRangetextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(allowedIpRange) && !AdminController.IsValidAllowedIpRange(allowedIpRange))
                FlagInvalid(AllowedIPRangetextBox, AllowedIPRangeErrorlabel, "* Enter valid IP/CIDR entries separated by commas (e.g., 192.168.1.0/24).");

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
            _userIdCheckTimer.Stop();
            _usernameCheckTimer.Stop();
            try
            {
                ClearErrorLabels();

                // Identity & Personal Info
                GenerateAndSetAdminID();
                GenerateAndSetUserID();
                FullNametextBox.Clear();
                DateOfBirthdateTimePicker.Value = DateTime.Today.AddYears(-25);
                GendercomboBox.SelectedIndex = -1;
                ClearPhotobutton_Click(this, EventArgs.Empty);

                // Contact & Address
                PhoneNumbertextBox.Clear();
                EmailtextBox.Clear();
                AddressrichTextBox.Clear();

                // HR & Emergency Details
                DesignationcomboBox.SelectedIndex = -1;
                DepartmentcomboBox.SelectedIndex = -1;
                NationalIDtextBox.Clear();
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

                // Role, Sub-Role & Branch Scope
                int adminIndex = RolecomboBox.Items.OfType<RoleComboItem>()
                    .ToList()
                    .FindIndex(r => string.Equals(r.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));
                if (adminIndex >= 0)
                    RolecomboBox.SelectedIndex = adminIndex;
                else
                    RolecomboBox.SelectedIndex = RolecomboBox.Items.Count > 0 ? 0 : -1;

                SubRolecomboBox.SelectedIndex = -1;
                BranchcomboBox.SelectedIndex = -1;
                IsActivecheckBox.Checked = true;
                IsSuperAdmincheckBox.Checked = false;
                CanAccessAllBranchescheckBox.Checked = false;
                for (int i = 0; i < AssignedBranchescheckedListBox.Items.Count; i++)
                    AssignedBranchescheckedListBox.SetItemChecked(i, false);
                AssignedBranchescheckedListBox.Enabled = true;

                // Financial & Operational Limits
                MaxDiscountPercentnumericUpDown.Value = 0m;
                MaxRefundApprovalAmountnumericUpDown.Value = 0m;
                MaxPurchaseApprovalAmountnumericUpDown.Value = 0m;
                MaxExpenseApprovalAmountnumericUpDown.Value = 0m;
                RequiresDualApprovalAboveLimitcheckBox.Checked = true;

                // Security, Override & Shift
                TwoFactorEnabledcheckBox.Checked = false;
                TwoFactorMethodcomboBox.SelectedItem = "None";
                TwoFactorMethodcomboBox.Enabled = false;
                PinPasswordtextBox.Clear();
                MustChangePasswordcheckBox.Checked = false;
                SetPickerDefault(PasswordExpiresAtdateTimePicker, DateTime.Today.AddMonths(3));
                AllowedIPRangetextBox.Clear();
                SetPickerDefault(ShiftStartTimedateTimePicker, DateTime.Today.AddHours(9));
                SetPickerDefault(ShiftEndTimedateTimePicker, DateTime.Today.AddHours(18));

                // Governance Permissions
                CanManageSystemSettingscheckBox.Checked = false;
                CanViewAuditLogscheckBox.Checked = false;
                CanManageBackupscheckBox.Checked = false;
                CanManageTaxAndPromotionscheckBox.Checked = false;
                CanOverridePricescheckBox.Checked = false;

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
            SetFieldError(AdminIDErrorlabel, string.Empty);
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
            SetFieldError(AllowedIPRangeErrorlabel, string.Empty);
            SetFieldError(ShiftHoursErrorlabel, string.Empty);
        }
    }
}
