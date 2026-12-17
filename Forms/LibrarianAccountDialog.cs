using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class LibrarianAccountDialog : Form
    {
        private readonly UserManagementService userService;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        public LibrarianAccountDialog(UserManagementService userService)
        {
            if (userService == null) throw new ArgumentNullException("userService");
            this.userService = userService;
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = "Create Librarian Account";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 365);
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 9.5F);

            Label title = new Label { Text = "Create Librarian Account", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Label role = new Label { Text = "Role: Librarian (assigned automatically)", Location = new Point(26, 55), AutoSize = true, ForeColor = Color.FromArgb(105, 112, 123) };
            Controls.Add(title);
            Controls.Add(role);
            txtFullName = AddField("Full Name *", 24, 88, false);
            txtUsername = AddField("Username *", 24, 145, false);
            txtPassword = AddField("Password *", 24, 202, true);
            txtConfirmPassword = AddField("Confirm Password *", 24, 259, true);

            Button cancel = new Button { Text = "Cancel", Location = new Point(248, 310), Size = new Size(86, 36), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 77), FlatStyle = FlatStyle.Flat };
            Button save = new Button { Text = "Create", Location = new Point(342, 310), Size = new Size(94, 36), BackColor = Color.FromArgb(197, 160, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.Click += save_Click;
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private TextBox AddField(string caption, int x, int y, bool password)
        {
            Label label = new Label { Text = caption, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            TextBox textBox = new TextBox { Location = new Point(x, y + 22), Size = new Size(412, 26), UseSystemPasswordChar = password, BackColor = Color.White };
            Controls.Add(label);
            Controls.Add(textBox);
            return textBox;
        }

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                userService.CreateLibrarian(txtFullName.Text, txtUsername.Text, txtPassword.Text, txtConfirmPassword.Text);
                MessageBox.Show("The Librarian account was created successfully.", "User Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Create Librarian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
