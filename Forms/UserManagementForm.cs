using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class UserManagementForm : Form
    {
        private readonly UserManagementService userService = new UserManagementService(new UserRepository());
        private readonly List<User> users = new List<User>();
        private User selectedUser;

        public UserManagementForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            ApplyThemeDetails();
            pnlEditor.Visible = false;
            LayoutUserManagementPanels();
        }

        private void UserManagementForm_Resize(object sender, EventArgs e) { LayoutUserManagementPanels(); }

        private void LayoutUserManagementPanels()
        {
            if (pnlHeader == null || pnlStats == null || pnlUsersList == null || pnlEditor == null)
                return;

            int margin = 24;
            int headerHeight = 110;
            int statsHeight = 92;
            int listWidth = Math.Max(500, ClientSize.Width - margin * 2);
            int contentTop = headerHeight + statsHeight + 20;
            int contentHeight = Math.Max(480, ClientSize.Height - contentTop - margin);

            pnlHeader.Dock = DockStyle.None;
            pnlStats.Dock = DockStyle.None;
            pnlHeader.SetBounds(0, 0, ClientSize.Width, headerHeight);
            pnlStats.SetBounds(margin, headerHeight, Math.Max(500, ClientSize.Width - margin * 2), statsHeight);
            pnlUsersList.SetBounds(margin, contentTop, listWidth, contentHeight);
            pnlEditor.SetBounds(ClientSize.Width, contentTop, 0, contentHeight);

            int statWidth = pnlStats.ClientSize.Width / 4;
            Label[] captions = { lblTotalCaption, lblActiveCaption, lblAdminCaption, lblLibrarianCaption };
            Label[] values = { lblTotalValue, lblActiveValue, lblAdminValue, lblLibrarianValue };
            for (int index = 0; index < captions.Length; index++)
            {
                int x = 34 + index * statWidth;
                captions[index].Location = new Point(x, 16);
                values[index].Location = new Point(x, 39);
            }
        }

        private void ApplyThemeDetails()
        {
            Text = "Bonga LMS - User Management";
            BackColor = AppTheme.Cream;
            pnlHeader.BackColor = AppTheme.Cream;
            pnlHeader.Height = 110;
            lblTitle.Text = "User Management";
            lblTitle.Font = AppTheme.FontTitle;
            lblTitle.ForeColor = AppTheme.Navy;
            lblTitle.Location = new Point(24, 16);
            lblSubtitle.Text = "Manage system users and their accounts";
            lblSubtitle.Font = AppTheme.FontBody;
            lblSubtitle.ForeColor = AppTheme.TextMuted;
            lblSubtitle.Location = new Point(28, 66);
            lblWelcome.ForeColor = AppTheme.GoldDark;
            lblWelcome.Font = AppTheme.FontBodyBold;

            pnlStats.Height = 92;
            pnlUsersList.Padding = new Padding(14);
            pnlEditor.Padding = new Padding(14);

            lblListTitle.Font = AppTheme.FontHeading;
            lblListTitle.ForeColor = AppTheme.Navy;
            lblEditorTitle.Font = AppTheme.FontHeading;
            lblEditorTitle.ForeColor = AppTheme.Navy;
            foreach (Label label in new[] { lblUsername, lblFullName, lblEmail, lblRole, lblPassword, lblConfirmPassword, lblAccountStatus })
            {
                label.Font = AppTheme.FontSmall;
                label.ForeColor = AppTheme.TextMuted;
            }

            ConfigureUserGrid();
            pnlStats.BorderStyle = BorderStyle.None;
            pnlUsersList.BorderStyle = BorderStyle.None;
            pnlStats.Paint += CardPanel_Paint;
            pnlUsersList.Paint += CardPanel_Paint;
            StyleActionButton(btnSearch, AppTheme.Navy, Color.White, false);
            StyleActionButton(btnRefresh, Color.White, AppTheme.Navy, true);
            StyleActionButton(btnAddUser, AppTheme.Gold, AppTheme.Navy, false);
            StyleActionButton(btnEdit, AppTheme.Gold, AppTheme.Navy, false);
            StyleActionButton(btnDeactivate, AppTheme.Danger, Color.White, false);
            StyleActionButton(btnReactivate, AppTheme.Success, Color.White, false);
            StyleActionButton(btnSaveUser, AppTheme.Gold, AppTheme.Navy, false);
            StyleActionButton(btnUpdateUser, AppTheme.Gold, AppTheme.Navy, false);
            StyleActionButton(btnResetPassword, Color.White, AppTheme.Navy, true);
            StyleActionButton(btnClearFields, Color.White, AppTheme.Navy, true);

            dgvUsers.CellFormatting += dgvUsers_CellFormatting;
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbRole.Items.AddRange(new object[] { "All roles", "Admin", "Librarian" });
            cmbStatus.Items.AddRange(new object[] { "All statuses", "Active", "Inactive", "Suspended" });
            cmbRole.SelectedIndex = 0; cmbStatus.SelectedIndex = 0;
            SetEditMode(false);
            RestoreDesignerControlOrder();
            Resize += UserManagementForm_Resize;
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvUsers.Columns["EditUser"].Index) return;
            User user = dgvUsers.Rows[e.RowIndex].Tag as User;
            if (user == null) return;
            using (UserEditDialog dialog = new UserEditDialog(userService, user))
                if (dialog.ShowDialog(this) == DialogResult.OK) LoadUsers();
        }

        private void RestoreDesignerControlOrder()
        {
            pnlHeader.BringToFront();
            pnlStats.BringToFront();
            pnlUsersList.BringToFront();
            pnlEditor.BringToFront();

            foreach (Control control in new Control[]
            {
                lblListTitle, txtSearch, cmbRole, cmbStatus, btnSearch, btnRefresh, btnAddUser,
                dgvUsers, btnEdit, btnDeactivate, btnReactivate,
                lblEditorTitle, lblUsername, txtUsername, lblFullName, txtFullName,
                lblEmail, txtEmail, lblRole, cmbEditRole, lblAccountStatus, cmbEditStatus,
                lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword,
                btnSaveUser, btnUpdateUser, btnResetPassword, btnClearFields
            })
                control.BringToFront();
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;
            using (Pen shadow = new Pen(Color.FromArgb(220, 225, 233), 2))
            using (Pen border = new Pen(AppTheme.Border, 1))
            {
                e.Graphics.DrawLine(shadow, 3, panel.Height - 2, panel.Width - 3, panel.Height - 2);
                e.Graphics.DrawLine(shadow, panel.Width - 2, 3, panel.Width - 2, panel.Height - 2);
                e.Graphics.DrawRectangle(border, 1, 1, Math.Max(0, panel.Width - 4), Math.Max(0, panel.Height - 4));
            }
        }

        private void ConfigureUserGrid()
        {
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.GridColor = Color.FromArgb(231, 235, 241);
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Navy;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Navy;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = AppTheme.FontSmall;
            dgvUsers.ColumnHeadersHeight = 38;
            dgvUsers.RowTemplate.Height = 34;
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = AppTheme.TextPrimary;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 241, 250);
            dgvUsers.DefaultCellStyle.SelectionForeColor = AppTheme.Navy;
            dgvUsers.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
        }

        private static void StyleActionButton(Button button, Color backColor, Color foreColor, bool bordered)
        {
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = AppTheme.FontSmall;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = bordered ? 1 : 0;
            button.FlatAppearance.BorderColor = AppTheme.Border;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            try
            {
                UserSession.RequirePermission("USER_MANAGE");
                if (!string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase)) throw new UnauthorizedAccessException("Only Admin users may manage system users.");
                LoadUsers();
            }
            catch (Exception exception) { DisplayError("Load User Management", exception); Close(); }
        }

        private void LoadUsers()
        {
            users.Clear();
            users.AddRange(userService.GetUsers(txtSearch.Text.Trim(), SelectedFilter(cmbRole), SelectedFilter(cmbStatus)));
            RenderUsers();
            List<User> allUsers = userService.GetUsers(string.Empty, string.Empty, string.Empty);
            lblTotalValue.Text = allUsers.Count.ToString();
            lblActiveValue.Text = allUsers.Count(user => user.Status == "Active").ToString();
            lblAdminValue.Text = allUsers.Count(user => user.RoleName == "Admin").ToString();
            lblLibrarianValue.Text = allUsers.Count(user => user.RoleName == "Librarian").ToString();
        }

        private static string SelectedFilter(ComboBox comboBox) { return comboBox.SelectedIndex < 0 || comboBox.SelectedIndex == 0 ? string.Empty : Convert.ToString(comboBox.SelectedItem); }

        private void RenderUsers()
        {
            dgvUsers.Rows.Clear();
            foreach (User user in users)
            {
                int row = dgvUsers.Rows.Add(user.UserId, user.Username, user.DisplayName, user.Email, user.RoleName, user.Status, user.CreatedAt.HasValue ? user.CreatedAt.Value.ToLocalTime().ToString("yyyy-MM-dd") : string.Empty);
                dgvUsers.Rows[row].Tag = user;
            }
            selectedUser = null; ClearFields(false); UpdateActions();
        }

        private User GetSelectedUser() { return dgvUsers.SelectedRows.Count == 0 ? null : dgvUsers.SelectedRows[0].Tag as User; }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            selectedUser = GetSelectedUser();
            if (selectedUser != null) PopulateFields(selectedUser);
            UpdateActions();
        }

        private void PopulateFields(User user)
        {
            txtUsername.Text = user.Username; txtFullName.Text = user.DisplayName; txtEmail.Text = user.Email;
            cmbEditRole.SelectedItem = user.RoleName; cmbEditStatus.SelectedItem = user.Status;
            txtPassword.Clear(); txtConfirmPassword.Clear(); SetEditMode(true);
        }

        private void UpdateActions()
        {
            bool hasUser = selectedUser != null;
            btnEdit.Enabled = hasUser;
            btnDeactivate.Enabled = hasUser && selectedUser.UserId != UserSession.CurrentUserId && selectedUser.Status == "Active";
            btnReactivate.Enabled = hasUser && selectedUser.UserId != UserSession.CurrentUserId && selectedUser.Status != "Active";
            btnResetPassword.Enabled = hasUser && selectedUser.UserId != UserSession.CurrentUserId;
        }

        private void btnSearch_Click(object sender, EventArgs e) { RunDatabaseAction("Search Users", LoadUsers); }
        private void txtSearch_TextChanged(object sender, EventArgs e) { RunDatabaseAction("Search Users", LoadUsers); }
        private void btnRefresh_Click(object sender, EventArgs e) { RunDatabaseAction("Refresh Users", LoadUsers); }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (CreateUserDialog dialog = new CreateUserDialog(userService))
                if (dialog.ShowDialog(this) == DialogResult.OK) LoadUsers();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { btnSearch_Click(sender, EventArgs.Empty); e.SuppressKeyPress = true; } }
        private void btnEdit_Click(object sender, EventArgs e) { if (selectedUser != null) { PopulateFields(selectedUser); txtFullName.Focus(); } }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            try
            {
                User user = ReadUser(0); int userId = userService.CreateUser(user, txtPassword.Text, txtConfirmPassword.Text);
                if (user.Status != "Active") userService.Deactivate(userId);
                MessageBox.Show("User created successfully.", "User Management", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadUsers();
            }
            catch (Exception exception) { DisplayError("Save User", exception); }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;
            try
            {
                userService.UpdateUser(ReadUser(selectedUser.UserId), txtPassword.Text, txtConfirmPassword.Text);
                MessageBox.Show("User updated successfully.", "User Management", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadUsers();
            }
            catch (Exception exception) { DisplayError("Update User", exception); }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;
            if (string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtConfirmPassword.Text)) { MessageBox.Show("Enter and confirm the new password first.", "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Reset the password for " + selectedUser.Username + "?", "Confirm Password Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                userService.ResetPassword(selectedUser.UserId, txtPassword.Text, txtConfirmPassword.Text); txtPassword.Clear(); txtConfirmPassword.Clear();
                MessageBox.Show("Password reset successfully.", "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) { DisplayError("Reset Password", exception); }
        }

        private void ChangeStatus(string status)
        {
            if (selectedUser == null) return;
            string action = status == "Active" ? "reactivate" : "deactivate";
            if (MessageBox.Show("Are you sure you want to " + action + " " + selectedUser.Username + "?", "Confirm Account Status", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { if (status == "Active") userService.Reactivate(selectedUser.UserId); else userService.Deactivate(selectedUser.UserId); LoadUsers(); }
            catch (Exception exception) { DisplayError("Change Account Status", exception); }
        }

        private void btnDeactivate_Click(object sender, EventArgs e) { ChangeStatus("Inactive"); }
        private void btnReactivate_Click(object sender, EventArgs e) { ChangeStatus("Active"); }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            selectedUser = null; dgvUsers.ClearSelection(); ClearFields(true); SetEditMode(false); UpdateActions();
        }

        private void ClearFields(bool resetStatus)
        {
            txtUsername.Clear(); txtFullName.Clear(); txtEmail.Clear(); txtPassword.Clear(); txtConfirmPassword.Clear();
            if (resetStatus) { cmbEditRole.SelectedIndex = 1; cmbEditStatus.SelectedIndex = 0; }
        }

        private User ReadUser(int userId)
        {
            string role = Convert.ToString(cmbEditRole.SelectedItem); string status = Convert.ToString(cmbEditStatus.SelectedItem);
            if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Select a role.");
            if (string.IsNullOrWhiteSpace(status)) throw new ArgumentException("Select an account status.");
            return new User { UserId = userId, Username = txtUsername.Text.Trim(), DisplayName = txtFullName.Text.Trim(), Email = txtEmail.Text.Trim(), RoleName = role, Status = status };
        }

        private void SetEditMode(bool editing)
        {
            btnSaveUser.Visible = !editing; btnUpdateUser.Visible = editing; lblEditorTitle.Text = editing ? "Edit User" : "Add User";
            if (!editing && cmbEditRole.SelectedIndex < 0) cmbEditRole.SelectedIndex = 1;
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvUsers.Columns["AccountStatus"].Index) return;
            e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Active" ? Color.FromArgb(36, 128, 75) : Color.FromArgb(180, 65, 65);
            e.CellStyle.Font = new Font(dgvUsers.Font, FontStyle.Bold);
        }

        private void RunDatabaseAction(string operation, Action action) { try { action(); } catch (Exception exception) { DisplayError(operation, exception); } }
        private void DisplayError(string operation, Exception exception) { MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
