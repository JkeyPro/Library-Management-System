using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService authenticationService = new AuthenticationService(new UserRepository());
        private readonly Button firstAdminSetup = new Button();
        private PictureBox loginLogo;

        public LoginForm()
        {
            InitializeComponent();
            ApplyLoginTheme();
        }

        private static readonly Color Navy = AppTheme.Navy;
        private static readonly Color Gold = AppTheme.Gold;
        private static readonly Color Border = AppTheme.Border;
        private static readonly Color SecondaryText = AppTheme.TextMuted;
        private static readonly Color WarmOffWhite = AppTheme.Cream;

        private void ApplyLoginTheme()
        {
            BackColor = Navy;
            Font = AppTheme.FontBody;
            Text = "Bonga LMS - Sign in";
            pnlLoginPanel.BackColor = Navy;
            pnlLoginPanel.CardColor = Color.White;
            pnlLoginPanel.BorderColor = Border;
            pnlLoginPanel.CornerRadius = 16;
            pnlLoginPanel.ShadowSize = 14;
            pnlLoginPanel.ShowShadow = true;
            pnlLoginPanel.Size = new Size(560, 620);
            pnlLoginPanel.Padding = new Padding(AppTheme.ShadowSize);
            pnlLoginPanel.Location = new Point(
                Math.Max(24, (ClientSize.Width - pnlLoginPanel.Width) / 2),
                Math.Max(24, (ClientSize.Height - pnlLoginPanel.Height) / 2));

            foreach (Control c in new Control[] { lblTitle, lblSubtitle, lblUsername, lblPassword, chkShowPassword, lblFooter })
                c.BackColor = Color.White;

            lblTitle.Text = string.Empty;
            lblTitle.Visible = false;

            loginLogo = new PictureBox
            {
                Name = "picLoginLogo",
                BackColor = Color.White,
                Size = new Size(132, 132),
                Location = new Point(214, 18),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            using (Stream logoStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Bonga_LMS.Resources.bonga-library-logo.png"))
            {
                if (logoStream != null)
                {
                    using (Image source = Image.FromStream(logoStream))
                        loginLogo.Image = new Bitmap(source);
                }
            }
            pnlLoginPanel.Controls.Add(loginLogo);
            loginLogo.BringToFront();

            lblSubtitle.Text = "Library Management System  \u2022  Secure access";
            lblSubtitle.AutoSize = false;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblSubtitle.ForeColor = SecondaryText;
            lblSubtitle.Location = new Point(40, 158);
            lblSubtitle.Size = new Size(480, 34);

            lblUsername.Text = "Username";
            lblUsername.Font = AppTheme.FontBodyBold;
            lblUsername.ForeColor = Navy;
            lblUsername.Location = new Point(50, 212);

            txtUsername.BackColor = WarmOffWhite;
            txtUsername.ForeColor = Navy;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(50, 238);
            txtUsername.Size = new Size(460, 34);
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblPassword.Text = "Password";
            lblPassword.Font = AppTheme.FontBodyBold;
            lblPassword.ForeColor = Navy;
            lblPassword.Location = new Point(50, 292);

            txtPassword.BackColor = WarmOffWhite;
            txtPassword.ForeColor = Navy;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(50, 318);
            txtPassword.Size = new Size(460, 34);
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            chkShowPassword.Text = "Show password";
            chkShowPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkShowPassword.ForeColor = SecondaryText;
            chkShowPassword.Location = new Point(50, 362);

            btnLogin.Text = "Login";
            btnLogin.ButtonStyle = ThemedButtonStyle.Primary;
            btnLogin.Location = new Point(50, 408);
            btnLogin.Size = new Size(220, 44);

            btnExit.Text = "Exit";
            btnExit.ButtonStyle = ThemedButtonStyle.Secondary;
            btnExit.Location = new Point(290, 408);
            btnExit.Size = new Size(220, 44);

            lblFooter.Text = "Read  \u2022  Learn  \u2022  Grow";
            lblFooter.AutoSize = false;
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblFooter.ForeColor = SecondaryText;
            lblFooter.Location = new Point(50, 574);
            lblFooter.Size = new Size(460, 24);

            lblSubtitle.ForeColor = Color.FromArgb(75, 85, 105);
            chkShowPassword.ForeColor = Color.FromArgb(75, 85, 105);
            lblFooter.ForeColor = Color.FromArgb(75, 85, 105);

            firstAdminSetup.Text = "First Admin Setup";
            firstAdminSetup.Font = AppTheme.FontSmall;
            firstAdminSetup.BackColor = Color.White;
            firstAdminSetup.ForeColor = Navy;
            firstAdminSetup.FlatStyle = FlatStyle.Flat;
            firstAdminSetup.FlatAppearance.BorderColor = Border;
            firstAdminSetup.FlatAppearance.BorderSize = 1;
            firstAdminSetup.FlatAppearance.MouseOverBackColor = AppTheme.GoldSoft;
            firstAdminSetup.UseVisualStyleBackColor = false;
            firstAdminSetup.Cursor = Cursors.Hand;
            firstAdminSetup.Location = new Point(50, 468);
            firstAdminSetup.Size = new Size(220, 32);
            firstAdminSetup.Click += firstAdminSetup_Click;
            pnlLoginPanel.Controls.Add(firstAdminSetup);

            Resize += LoginForm_Resize;
            CenterLoginPanel();
        }

        private void firstAdminSetup_Click(object sender, EventArgs e)
        {
            try
            {
                using (FirstAdminSetupForm setupForm = new FirstAdminSetupForm())
                {
                    setupForm.ShowDialog(this);
                    if (setupForm.DialogResult == DialogResult.OK)
                    {
                        txtUsername.Clear();
                        txtPassword.Clear();
                        txtUsername.Focus();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("First Admin Setup could not be opened.\n\n" + exception.Message, "Setup Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            firstAdminSetup.Visible = false;
            try
            {
                firstAdminSetup.Visible = authenticationService.GetUserCount() == 0;
            }
            catch (Exception exception)
            {
                firstAdminSetup.Visible = false;
                MessageBox.Show(
                    "The database connection or user-count query could not be completed. First Admin Setup has been disabled until the database configuration is corrected.\n\n" + exception.Message,
                    "Database Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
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

            string errorMessage;
            try
            {
                if (!authenticationService.Login(txtUsername.Text, txtPassword.Text, out errorMessage))
                {
                    MessageBox.Show(errorMessage, "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Sign-in could not be completed. Please verify the database connection.", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(UserSession.Role, "Librarian", StringComparison.OrdinalIgnoreCase))
            {
                string unsupportedRole = UserSession.Role;
                authenticationService.Logout();
                MessageBox.Show(
                    "Your account has an unsupported role and cannot open a dashboard: " + unsupportedRole,
                    "Sign-in failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Hide();
            try
            {
                using (MainShellForm shell = new MainShellForm())
                    shell.ShowDialog(this);
            }
            finally
            {
                if (UserSession.IsAuthenticated) authenticationService.Logout();
                txtPassword.Clear();
                Show();
                Activate();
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
