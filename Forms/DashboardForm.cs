using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            ApplyModernTheme();
        }

        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color NavyLight = Color.FromArgb(36, 61, 101);
        private static readonly Color Gold = Color.FromArgb(197, 160, 74);
        private static readonly Color GoldLight = Color.FromArgb(224, 194, 119);
        private static readonly Color Canvas = Color.FromArgb(247, 245, 240);
        private static readonly Color Ink = Color.FromArgb(23, 43, 77);
        private static readonly Color Muted = Color.FromArgb(105, 112, 123);
        private static readonly Color Border = Color.FromArgb(218, 220, 224);

        private void ApplyModernTheme()
        {
            SuspendLayout();

            BackColor = Canvas;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            Text = "Library Management System - Bonga_LMS";
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            pnlSidebar.BackColor = Navy;
            pnlSidebar.Width = 244;
            pnlSidebar.Padding = new Padding(12, 0, 12, 0);

            lblSidebarTitle.Text = "BONGA LMS";
            lblSidebarTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSidebarTitle.ForeColor = GoldLight;
            lblSidebarTitle.Location = new Point(20, 22);
            lblSidebarTitle.Size = new Size(196, 34);

            pnlMain.BackColor = Canvas;
            pnlMain.Padding = new Padding(24, 20, 24, 24);
            pnlHeader.BackColor = Navy;
            pnlHeader.Location = new Point(24, 20);
            pnlHeader.Size = new Size(936, 106);

            lblTitle.Text = "Dashboard";
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 17);

            lblSubtitle.Text = "Library Management Overview";
            lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(204, 218, 238);
            lblSubtitle.Location = new Point(26, 62);

            lblWelcomeMessage.Text = "Welcome back, Admin  •  Library overview";
            lblWelcomeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblWelcomeMessage.ForeColor = GoldLight;
            lblWelcomeMessage.AutoSize = false;
            lblWelcomeMessage.TextAlign = ContentAlignment.MiddleRight;
            lblWelcomeMessage.Location = new Point(570, 36);
            lblWelcomeMessage.Size = new Size(335, 30);

            pnlStatistics.BackColor = Canvas;
            pnlStatistics.Location = new Point(24, 146);
            pnlStatistics.Size = new Size(936, 136);

            StyleStatCard(pnlStatCard1, lblStat1Value, lblStat1Title, "\u25A3  Total Books", Gold);
            StyleStatCard(pnlStatCard2, lblStat2Value, lblStat2Title, "\u25CF  Total Members", NavyLight);
            StyleStatCard(pnlStatCard3, lblStat3Value, lblStat3Title, "\u21C4  Borrowed Books", Gold);
            StyleStatCard(pnlStatCard4, lblStat4Value, lblStat4Title, "\u26A0  Overdue Books", NavyLight);

            pnlRecentActivity.Location = new Point(24, 306);
            pnlRecentActivity.Size = new Size(450, 220);
            pnlPopularBooks.Location = new Point(510, 306);
            pnlPopularBooks.Size = new Size(450, 220);
            StyleContentPanel(pnlRecentActivity, lblRecentActivityTitle, lblRecentActivityEmpty,
                "\u25A4  Recent Activity", "No recent activity to display.");
            StyleContentPanel(pnlPopularBooks, lblPopularBooksTitle, lblPopularBooksEmpty,
                "\u2605  Popular Books", "No popular books to display.");

            var navigation = new Dictionary<Button, string>
            {
                { btnDashboard, "\u2302  Dashboard" },
                { btnBooks, "\u25A4  Books" },
                { btnCategories, "\u25A6  Book Categories" },
                { btnAuthors, "\u25CF  Authors" },
                { btnPublishers, "\u25A5  Publishers" },
                { btnMembers, "\u263B  Members" },
                { btnBorrowBooks, "\u2197  Borrow Books" },
                { btnReturnBooks, "\u2199  Return Books" },
                { btnReports, "\u25A5  Reports" },
                { btnSettings, "\u2699  Settings" }
            };

            btnFinesPayments.Visible = false;
            btnReservations.Visible = false;
            btnUserManagement.Visible = false;

            int navigationY = 76;
            foreach (var item in navigation)
            {
                StyleNavigationButton(item.Key, item.Value, item.Key == btnDashboard);
                item.Key.Location = new Point(18, navigationY);
                navigationY += 44;
            }

            btnLogout.Text = "\u21E5  Logout";
            btnLogout.Location = new Point(18, 704);
            btnLogout.Size = new Size(200, 42);
            btnLogout.BackColor = NavyLight;
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = Gold;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            Resize += DashboardForm_Resize;
            LayoutDashboard();

            ResumeLayout(true);
        }

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            if (pnlMain == null || pnlHeader == null || pnlStatistics == null)
                return;

            int contentWidth = Math.Max(936, pnlMain.ClientSize.Width - 48);
            int cardGap = 18;
            int cardWidth = (contentWidth - (cardGap * 3)) / 4;

            pnlHeader.Location = new Point(24, 20);
            pnlHeader.Size = new Size(contentWidth, 106);
            lblWelcomeMessage.Location = new Point(Math.Max(570, contentWidth - 365), 36);

            pnlStatistics.Location = new Point(24, 146);
            pnlStatistics.Size = new Size(contentWidth, 136);

            Panel[] cards = { pnlStatCard1, pnlStatCard2, pnlStatCard3, pnlStatCard4 };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(i * (cardWidth + cardGap), 0);
                cards[i].Size = new Size(cardWidth, 124);
            }

            int lowerGap = 18;
            int lowerWidth = (contentWidth - lowerGap) / 2;
            pnlRecentActivity.Location = new Point(24, 306);
            pnlRecentActivity.Size = new Size(lowerWidth, 220);
            pnlPopularBooks.Location = new Point(24 + lowerWidth + lowerGap, 306);
            pnlPopularBooks.Size = new Size(lowerWidth, 220);
        }

        private void StyleNavigationButton(Button button, string text, bool active)
        {
            button.Text = text;
            button.Location = new Point(18, button == btnDashboard ? 76 : button.Location.Y + 10);
            button.Size = new Size(200, 38);
            button.Margin = new Padding(0, 0, 0, 6);
            button.Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(13, 0, 4, 0);
            button.ForeColor = Color.White;
            button.BackColor = active ? NavyLight : Navy;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Tag = active;
            button.MouseEnter += NavigationButton_MouseEnter;
            button.MouseLeave += NavigationButton_MouseLeave;
            button.Paint += NavigationButton_Paint;
        }

        private void NavigationButton_Paint(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is bool && (bool)button.Tag)
            {
                using (Brush brush = new SolidBrush(Gold))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, button.Height);
            }
        }

        private void NavigationButton_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && !(button.Tag is bool && (bool)button.Tag))
                button.BackColor = NavyLight;
        }

        private void NavigationButton_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && !(button.Tag is bool && (bool)button.Tag))
                button.BackColor = Navy;
        }

        private void StyleStatCard(Panel card, Label value, Label title, string titleText, Color accent)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Size = new Size(222, 124);
            card.Padding = new Padding(16, 12, 10, 10);
            card.Tag = accent;
            card.Paint += StatCard_Paint;
            card.Controls.SetChildIndex(value, 0);
            card.Controls.SetChildIndex(title, 1);
            value.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            value.ForeColor = accent;
            value.Location = new Point(16, 14);
            title.Text = titleText;
            title.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            title.ForeColor = Muted;
            title.Location = new Point(17, 84);
        }

        private void StatCard_Paint(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            if (card == null)
                return;

            Color accent = card.Tag is Color ? (Color)card.Tag : Gold;
            using (Pen borderPen = new Pen(Border))
            using (Brush accentBrush = new SolidBrush(accent))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.FillRectangle(accentBrush, 0, 0, 5, card.Height);
            }
        }

        private void StyleContentPanel(Panel panel, Label title, Label empty, string titleText, string emptyText)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Paint += ContentPanel_Paint;
            title.Text = titleText;
            title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            title.ForeColor = Ink;
            title.Location = new Point(18, 16);
            empty.Text = emptyText;
            empty.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            empty.ForeColor = Muted;
            empty.Location = new Point(18, 103);
        }

        private void ContentPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
                return;

            using (Pen pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Form is ready, dashboard content is displayed by default
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            // Dashboard button clicked - display dashboard view
            ShowDashboardContent();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            BooksForm booksForm = new BooksForm();
            booksForm.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoriesForm categoriesForm = new CategoriesForm();
            categoriesForm.ShowDialog();
        }

        private void btnAuthors_Click(object sender, EventArgs e)
        {
            AuthorsForm authorsForm = new AuthorsForm();
            authorsForm.ShowDialog();
        }

        private void btnPublishers_Click(object sender, EventArgs e)
        {
            PublishersForm publishersForm = new PublishersForm();
            publishersForm.ShowDialog();
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            MembersForm membersForm = new MembersForm();
            membersForm.ShowDialog();
        }

        private void btnBorrowBooks_Click(object sender, EventArgs e)
        {
            new BorrowReturnForm(false).ShowDialog();
        }

        private void btnReturnBooks_Click(object sender, EventArgs e)
        {
            new BorrowReturnForm(true).ShowDialog();
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reservations module is not yet available.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFinesPayments_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fines and Payments module is not yet available.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("User Management module is not yet available.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            new SettingsForm().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Close this form and return to login
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }
         
        private void ShowDashboardContent()
        {
            // Dashboard content is always visible by default
            MessageBox.Show("Displaying Dashboard view.", "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
