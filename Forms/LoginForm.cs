using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            ApplyLoginTheme();
        }

        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color NavyLight = Color.FromArgb(36, 61, 101);
        private static readonly Color Gold = Color.FromArgb(197, 160, 74);
        private static readonly Color WarmOffWhite = Color.FromArgb(247, 245, 240);
        private static readonly Color Border = Color.FromArgb(218, 220, 224);
        private static readonly Color SecondaryText = Color.FromArgb(105, 112, 123);

        private void ApplyLoginTheme()
        {
            BackColor = Navy;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            Text = "Bonga LMS - Sign in";
            pnlLoginPanel.BackColor = Color.White;
            pnlLoginPanel.BorderStyle = BorderStyle.FixedSingle;
            pnlLoginPanel.Location = new Point(
                Math.Max(24, (ClientSize.Width - pnlLoginPanel.Width) / 2),
                Math.Max(24, (ClientSize.Height - pnlLoginPanel.Height) / 2));
            pnlLoginPanel.Paint += LoginPanel_Paint;

            lblTitle.Text = "BONGA LMS";
            lblTitle.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblTitle.ForeColor = Navy;
            lblTitle.Location = new Point(40, 28);

            lblSubtitle.Text = "Library Management System  •  Secure access";
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubtitle.ForeColor = SecondaryText;
            lblSubtitle.Location = new Point(42, 82);

            lblUsername.Text = "\u25CF  Username";
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Navy;
            lblUsername.Location = new Point(40, 136);

            txtUsername.BackColor = WarmOffWhite;
            txtUsername.ForeColor = Navy;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(40, 162);
            txtUsername.Size = new Size(420, 32);

            lblPassword.Text = "\u25A0  Password";
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Navy;
            lblPassword.Location = new Point(40, 208);

            txtPassword.BackColor = WarmOffWhite;
            txtPassword.ForeColor = Navy;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(40, 234);
            txtPassword.Size = new Size(420, 32);

            chkShowPassword.Text = "Show password";
            chkShowPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkShowPassword.ForeColor = SecondaryText;
            chkShowPassword.Location = new Point(40, 278);

            btnLogin.Text = "\u2192  Login";
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.BackColor = Gold;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Location = new Point(40, 326);
            btnLogin.Size = new Size(200, 46);

            btnExit.Text = "\u21E5  Exit";
            btnExit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnExit.BackColor = Color.White;
            btnExit.ForeColor = Navy;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Border;
            btnExit.FlatAppearance.BorderSize = 1;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Location = new Point(260, 326);
            btnExit.Size = new Size(200, 46);

            lblFooter.Text = "Read  •  Learn  •  Grow";
            lblFooter.AutoSize = false;
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblFooter.ForeColor = SecondaryText;
            lblFooter.Location = new Point(40, 438);
            lblFooter.Size = new Size(420, 24);

            Resize += LoginForm_Resize;
            CenterLoginPanel();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            if (pnlLoginPanel == null)
                return;

            pnlLoginPanel.Location = new Point(
                Math.Max(24, (ClientSize.Width - pnlLoginPanel.Width) / 2),
                Math.Max(24, (ClientSize.Height - pnlLoginPanel.Height) / 2));
        }

        private void LoginPanel_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, pnlLoginPanel.Width - 1, pnlLoginPanel.Height - 1);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Set default password visibility
            txtPassword.UseSystemPasswordChar = true;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Validate that username and password are not empty
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter your username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            MessageBox.Show(
                "Authentication will be available after the new database is configured.",
                "Sign-in not configured",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            using (var dashboardForm = new DashboardForm())
            {
                Hide();
                dashboardForm.ShowDialog();
                Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Close the application
            Application.Exit();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            // Allow login on Enter key
            if (e.KeyCode == Keys.Return)
            {
                btnLogin_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }
    }
}
