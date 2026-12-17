using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class UserEditDialog : Form
    {
        private readonly UserManagementService userService;
        private readonly User originalUser;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtEmail;
        public User EditedUser { get; private set; }

        public UserEditDialog(UserManagementService userService, User user)
        {
            if (userService == null) throw new ArgumentNullException("userService");
            if (user == null) throw new ArgumentNullException("user");
            this.userService = userService;
            originalUser = user;
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = "Edit User";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 330);
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 9.5F);
            Label title = new Label { Text = "Edit User", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Label role = new Label { Text = "Role: " + originalUser.RoleName + "  |  Status: " + originalUser.Status, Location = new Point(26, 55), AutoSize = true, ForeColor = Color.FromArgb(105, 112, 123) };
            Controls.Add(title);
            Controls.Add(role);
            txtFullName = AddField("Full Name *", 24, 88, originalUser.DisplayName);
            txtUsername = AddField("Username *", 24, 145, originalUser.Username);
            txtEmail = AddField("Email", 24, 202, originalUser.Email);
            txtUsername.Enabled = originalUser.UserId != UserSession.CurrentUserId;

            Button cancel = new Button { Text = "Cancel", Location = new Point(214, 270), Size = new Size(96, 36), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 77), FlatStyle = FlatStyle.Flat };
            Button save = new Button { Text = "Save Changes", Location = new Point(318, 270), Size = new Size(118, 36), BackColor = Color.FromArgb(197, 160, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.Click += save_Click;
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private TextBox AddField(string caption, int x, int y, string value)
        {
            Label label = new Label { Text = caption, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            TextBox textBox = new TextBox { Text = value ?? string.Empty, Location = new Point(x, y + 22), Size = new Size(412, 26), BackColor = Color.White };
            Controls.Add(label);
            Controls.Add(textBox);
            return textBox;
        }

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                EditedUser = new User
                {
                    UserId = originalUser.UserId,
                    RoleId = originalUser.RoleId,
                    RoleName = originalUser.RoleName,
                    Status = originalUser.Status,
                    DisplayName = txtFullName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };
                userService.UpdateUser(EditedUser);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
