using System;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class FirstAdminSetupForm : Form
    {
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtDisplayName = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly TextBox txtConfirmPassword = new TextBox();
        private readonly CheckBox chkShowPassword = new CheckBox();
        private readonly Button btnCreateAdmin = new Button();
        private readonly Button btnBackToLogin = new Button();
        private readonly AuthenticationService authenticationService = new AuthenticationService(new UserRepository());

        public FirstAdminSetupForm()
        {
            Text = "Bonga LMS - First Admin Setup";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 430);
            MinimumSize = new Size(480, 430);
            AutoScaleMode = AutoScaleMode.Font;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 10F);

            Label title = CreateLabel("First Admin Setup", 35, 25, true);
            Label description = CreateLabel("Create the first database administrator account.", 37, 65, false);
            AddField("Username", txtUsername, 105);
            AddField("Display Name", txtDisplayName, 155);
            AddField("Email", txtEmail, 205);
            AddField("Password", txtPassword, 255);
            AddField("Confirm Password", txtConfirmPassword, 305);

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
            chkShowPassword.Text = "Show passwords";
            chkShowPassword.Location = new Point(35, 345);
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            btnCreateAdmin.Text = "Create Admin";
            btnCreateAdmin.Location = new Point(315, 340);
            btnCreateAdmin.Size = new Size(130, 35);
            btnCreateAdmin.BackColor = Color.FromArgb(197, 160, 74);
            btnCreateAdmin.ForeColor = Color.White;
            btnCreateAdmin.FlatStyle = FlatStyle.Flat;
            btnCreateAdmin.FlatAppearance.BorderSize = 0;
            btnCreateAdmin.Click += btnCreateAdmin_Click;

            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.Location = new Point(35, 385);
            btnBackToLogin.Size = new Size(130, 30);
            btnBackToLogin.BackColor = Color.White;
            btnBackToLogin.ForeColor = Color.FromArgb(23, 43, 77);
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.FlatAppearance.BorderColor = Color.FromArgb(218, 220, 224);
            btnBackToLogin.Click += btnBackToLogin_Click;

            Controls.AddRange(new Control[] { title, description, chkShowPassword, btnCreateAdmin, btnBackToLogin });
            Load += FirstAdminSetupForm_Load;
            UiTheme.Apply(this);
            btnCreateAdmin.BackColor = UiTheme.Gold;
            btnCreateAdmin.ForeColor = Color.White;
            btnBackToLogin.BackColor = Color.White;
            btnBackToLogin.ForeColor = UiTheme.PrimaryText;
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private Label CreateLabel(string text, int x, int y, bool title)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(23, 43, 77),
                Font = new Font("Segoe UI", title ? 17F : 9.5F, title ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private void AddField(string labelText, TextBox textBox, int y)
        {
            Controls.Add(CreateLabel(labelText, 35, y, false));
            textBox.Location = new Point(165, y - 4);
            textBox.Width = 275;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(textBox);
        }

        private void FirstAdminSetupForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (authenticationService.GetUserCount() != 0)
                {
                    MessageBox.Show("First Admin Setup is no longer available because a user account already exists.", "Setup Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("The database connection or user-count query could not be completed. First Admin Setup is unavailable until the database configuration is corrected.\n\n" + exception.Message, "Setup Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtDisplayName.Text))
            {
                ShowValidation("Username and display name are required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowValidation("Email is required.");
                return;
            }
            try
            {
                new MailAddress(txtEmail.Text.Trim());
            }
            catch (FormatException)
            {
                ShowValidation("Please enter a valid email address.");
                return;
            }
            if (txtPassword.Text.Length < 12)
            {
                ShowValidation("Password must contain at least 12 characters.");
                return;
            }
            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                ShowValidation("Passwords do not match.");
                return;
            }

            try
            {
                authenticationService.CreateFirstAdmin(txtUsername.Text, txtPassword.Text, txtDisplayName.Text, txtEmail.Text);
                MessageBox.Show("The first Admin account was created successfully. You may now sign in.", "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The Admin account could not be created.\n\n" + exception.Message, "Setup Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
