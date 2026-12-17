using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class CreateUserDialog : Form
    {
        private readonly UserManagementService userService;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private ComboBox cmbRole;
        private ComboBox cmbStatus;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        public CreateUserDialog(UserManagementService userService)
        {
            if (userService == null) throw new ArgumentNullException("userService");
            this.userService = userService;
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = "Create User";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 540);
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 9.5F);

            Label title = new Label { Text = "Create User", Location = new Point(24, 18), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Controls.Add(title);
            txtUsername = AddField("Username *", 24, 62);
            txtFullName = AddField("Full Name *", 24, 119);
            txtEmail = AddField("Email", 24, 176);

            AddLabel("Role *", 24, 233);
            cmbRole = new ComboBox { Location = new Point(24, 255), Size = new Size(432, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Admin", "Librarian" });
            cmbRole.SelectedIndex = 1;
            Controls.Add(cmbRole);

            AddLabel("Account Status", 24, 290);
            cmbStatus = new ComboBox { Location = new Point(24, 312), Size = new Size(432, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0;
            Controls.Add(cmbStatus);

            txtPassword = AddField("Password * (minimum 12 characters)", 24, 347);
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword = AddField("Confirm Password *", 24, 404);
            txtConfirmPassword.UseSystemPasswordChar = true;

            Button cancel = new Button { Text = "Cancel", Location = new Point(252, 476), Size = new Size(96, 36), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 77), FlatStyle = FlatStyle.Flat };
            Button create = new Button { Text = "Create User", Location = new Point(360, 476), Size = new Size(96, 36), BackColor = Color.FromArgb(197, 160, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            create.Click += create_Click;
            Controls.Add(cancel);
            Controls.Add(create);
            AcceptButton = create;
            CancelButton = cancel;
        }

        private Label AddLabel(string caption, int x, int y)
        {
            Label label = new Label { Text = caption, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Controls.Add(label);
            return label;
        }

        private TextBox AddField(string caption, int x, int y)
        {
            AddLabel(caption, x, y);
            TextBox textBox = new TextBox { Location = new Point(x, y + 22), Size = new Size(432, 26), BackColor = Color.White };
            Controls.Add(textBox);
            return textBox;
        }

        private void create_Click(object sender, EventArgs e)
        {
            try
            {
                User user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    DisplayName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    RoleName = Convert.ToString(cmbRole.SelectedItem),
                    Status = Convert.ToString(cmbStatus.SelectedItem)
                };
                int userId = userService.CreateUser(user, txtPassword.Text, txtConfirmPassword.Text);
                if (!string.Equals(user.Status, "Active", StringComparison.OrdinalIgnoreCase)) userService.Deactivate(userId);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Create User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
