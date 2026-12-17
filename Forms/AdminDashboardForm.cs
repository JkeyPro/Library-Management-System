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
    public partial class AdminDashboardForm : Form
    {
        private readonly BookRepository bookRepository = new BookRepository();
        private readonly MemberRepository memberRepository = new MemberRepository();
        private readonly LoanRepository loanRepository = new LoanRepository();
        private readonly ActivityLogService activityLogs = new ActivityLogService(new ActivityLogRepository());

        private static readonly Color Navy = UiTheme.Navy;
        private static readonly Color NavyLight = UiTheme.NavyLight;
        private static readonly Color Gold = UiTheme.Gold;
        private static readonly Color GoldLight = Color.FromArgb(238, 207, 132);
        private static readonly Color Canvas = UiTheme.WarmOffWhite;
        private static readonly Color Muted = UiTheme.SecondaryText;
        private readonly bool embedded;
        private readonly Action<string> navigate;

        public AdminDashboardForm() : this(false) { }

        public AdminDashboardForm(bool embedded) : this(embedded, null) { }

        public AdminDashboardForm(bool embedded, Action<string> navigate)
        {
            this.embedded = embedded;
            this.navigate = navigate;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = Canvas;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Bonga LMS - Admin Dashboard";
            MinimumSize = new Size(1050, 700);
            pnlSidebar.Visible = !embedded;
            pnlSidebar.BackColor = Navy;
            pnlHeader.BackColor = Navy;
            lblSidebarTitle.ForeColor = GoldLight;
            lblSidebarTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(204, 218, 238);
            lblWelcome.ForeColor = GoldLight;
            lblWelcome.Text = "Welcome back, " + UserSession.DisplayName;

            Button[] navigation = { btnDashboard, btnUsers, btnReports, btnSettings, btnActivity, btnBooks, btnLogout };
            foreach (Button button in navigation) StyleNavigationButton(button, button == btnDashboard);
            StyleStatCard(pnlBooksStat, lblBooksValue, lblBooksTitle, "Total Books", Gold);
            StyleStatCard(pnlMembersStat, lblMembersValue, lblMembersTitle, "Total Members", NavyLight);
            StyleStatCard(pnlBorrowedStat, lblBorrowedValue, lblBorrowedTitle, "Borrowed Books", Gold);
            StyleStatCard(pnlOverdueStat, lblOverdueValue, lblOverdueTitle, "Overdue Books", NavyLight);
            StyleSection(pnlRecent, lblRecentTitle, lblRecentBody, "Recent Activity");
            StyleSection(pnlPopular, lblPopularTitle, lblPopularBody, "Popular Books");
            StyleShortcut(pnlUsersShortcut, btnUsersShortcut, "USER MANAGEMENT", "Manage application accounts", Gold);
            StyleShortcut(pnlReportsShortcut, btnReportsShortcut, "REPORTS", "Review operational reports", NavyLight);
            StyleShortcut(pnlSettingsShortcut, btnSettingsShortcut, "SYSTEM SETTINGS", "Configure library settings", Gold);
            StyleShortcut(pnlActivityShortcut, btnActivityShortcut, "ACTIVITY LOGS", "Review audit history", NavyLight);
            StyleShortcut(pnlBooksShortcut, btnBooksShortcut, "VIEW BOOKS", "Browse the catalog", Gold);
            Resize += AdminDashboardForm_Resize;
            LayoutDashboard();
        }

        private void AdminDashboardForm_Resize(object sender, EventArgs e) { LayoutDashboard(); }

        private void LayoutDashboard()
        {
            if (pnlMain == null) return;
            int width = Math.Max(640, pnlMain.ClientSize.Width - pnlMain.Padding.Horizontal);
            int gap = 16;
            pnlHeader.Location = new Point(0, 0); pnlHeader.Size = new Size(width, 104);
            lblWelcome.Location = new Point(Math.Max(260, width - 300), 34);
            pnlStats.Location = new Point(0, 104); pnlStats.Size = new Size(width, 132);
            Panel[] stats = { pnlBooksStat, pnlMembersStat, pnlBorrowedStat, pnlOverdueStat };
            int statWidth = Math.Max(130, (width - gap * 3) / 4);
            for (int index = 0; index < stats.Length; index++) stats[index].SetBounds(index * (statWidth + gap), 18, statWidth, 105);

            pnlQuickNav.Location = new Point(0, 236);
            int columns = width >= 980 ? 5 : width >= 680 ? 3 : 2;
            int cardWidth = Math.Max(135, (width - gap * (columns - 1)) / columns);
            int rows = (int)Math.Ceiling(5D / columns);
            pnlQuickNav.Height = 38 + rows * 125 + Math.Max(0, rows - 1) * 12;
            Panel[] shortcuts = { pnlUsersShortcut, pnlReportsShortcut, pnlSettingsShortcut, pnlActivityShortcut, pnlBooksShortcut };
            for (int index = 0; index < shortcuts.Length; index++)
            {
                int row = index / columns; int column = index % columns;
                shortcuts[index].SetBounds(column * (cardWidth + gap), 32 + row * 137, cardWidth, 125);
                Button shortcut = shortcuts[index].Controls.OfType<Button>().FirstOrDefault();
                if (shortcut != null) shortcut.Width = Math.Max(110, cardWidth - 20);
                Label description = shortcuts[index].Controls.OfType<Label>().FirstOrDefault();
                if (description != null) description.Width = Math.Max(110, cardWidth - 20);
            }

            int contentTop = 236 + pnlQuickNav.Height + 16;
            int lowerWidth = Math.Max(280, (width - gap) / 2);
            pnlRecent.SetBounds(0, contentTop, lowerWidth, 180);
            pnlPopular.SetBounds(lowerWidth + gap, contentTop, lowerWidth, 180);
            pnlMain.AutoScrollMinSize = new Size(width, contentTop + 196);
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e) { LoadStatistics(); }

        private void LoadStatistics()
        {
            SetUnavailable();
            try
            {
                lblBooksValue.Text = bookRepository.GetAll().Count.ToString();
                lblMembersValue.Text = memberRepository.GetAll().Count.ToString();
                var loans = loanRepository.GetAll();
                lblBorrowedValue.Text = loans.Count(loan => !string.Equals(loan.Status, "Returned", StringComparison.OrdinalIgnoreCase)).ToString();
                lblOverdueValue.Text = loans.Count(loan => !string.Equals(loan.Status, "Returned", StringComparison.OrdinalIgnoreCase) && loan.DueDate.Date < DateTime.Today).ToString();
                List<ActivityLog> recent = activityLogs.Search(string.Empty, null, null, string.Empty, 0, 5);
                lblRecentBody.Text = recent.Count == 0 ? "No activity recorded yet." : string.Join(Environment.NewLine, recent.Select(item => item.CreatedAt.ToString("MMM dd, HH:mm") + "  " + item.Description).ToArray());
                lblPopularBody.Text = loans.Count == 0 ? "No borrowing records yet." : string.Join(Environment.NewLine, loans.GroupBy(loan => loan.BookTitle).OrderByDescending(group => group.Count()).Take(5).Select(group => group.Key + " (" + group.Count() + ")").ToArray());
            }
            catch (Exception) { SetUnavailable(); }
        }

        private void SetUnavailable()
        {
            lblBooksValue.Text = "N/A";
            lblMembersValue.Text = "N/A";
            lblBorrowedValue.Text = "N/A";
            lblOverdueValue.Text = "N/A";
            lblRecentBody.Text = "Data could not be loaded.";
            lblPopularBody.Text = "Data could not be loaded.";
        }

        private void StyleNavigationButton(Button button, bool active)
        {
            button.BackColor = active ? NavyLight : Navy;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 4, 0);
            button.Cursor = Cursors.Hand;
            button.Tag = active;
            button.MouseEnter += NavigationButton_MouseEnter;
            button.MouseLeave += NavigationButton_MouseLeave;
        }

        private void NavigationButton_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && !(button.Tag is bool && (bool)button.Tag)) button.BackColor = NavyLight;
        }

        private void NavigationButton_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && !(button.Tag is bool && (bool)button.Tag)) button.BackColor = Navy;
        }

        private void StyleStatCard(Panel panel, Label value, Label title, string text, Color accent)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Paint += (s, e) => { using (Brush brush = new SolidBrush(accent)) e.Graphics.FillRectangle(brush, 0, 0, 5, panel.Height); };
            value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            value.ForeColor = accent;
            title.Text = text;
            title.ForeColor = Muted;
        }

        private void StyleSection(Panel panel, Label title, Label body, string text)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            title.Text = text;
            title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            title.ForeColor = Navy;
            body.ForeColor = Muted;
        }

        private void StyleShortcut(Panel panel, Button button, string title, string description, Color accent)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            button.Text = title;
            button.ForeColor = accent;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Cursor = Cursors.Hand;
            if (panel.Controls.Count > 1) panel.Controls[1].Text = description;
            if (panel.Controls.Count > 1) panel.Controls[1].ForeColor = Muted;
        }

        private void btnDashboard_Click(object sender, EventArgs e) { LoadStatistics(); }
        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!CanAccess("USER_MANAGE")) return;
            if (embedded && navigate != null) navigate("User Management");
            else using (UserManagementForm form = new UserManagementForm()) form.ShowDialog(this);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (!CanAccess("REPORT_VIEW")) return;
            if (embedded && navigate != null) navigate("Reports");
            else using (ReportsForm form = new ReportsForm()) form.ShowDialog(this);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!CanAccess("SETTINGS_MANAGE")) return;
            if (embedded && navigate != null) navigate("Settings");
            else using (SettingsForm form = new SettingsForm()) form.ShowDialog(this);
        }

        private void btnActivity_Click(object sender, EventArgs e)
        {
            if (!CanAccess("ACTIVITY_LOG_VIEW")) return;
            if (embedded && navigate != null) navigate("Audit Logs");
            else using (ActivityLogsForm form = new ActivityLogsForm()) form.ShowDialog(this);
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            if (!CanAccess("BOOK_VIEW")) return;
            if (embedded && navigate != null) navigate("Books");
            else using (BooksForm form = new BooksForm()) form.ShowDialog(this);
        }

        private bool CanAccess(string permission)
        {
            try { UserSession.RequirePermission(permission); return true; }
            catch (UnauthorizedAccessException exception) { MessageBox.Show(exception.Message, "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        }

        private void ShowUnavailable(string title, string message, string permission)
        {
            if (!CanAccess(permission)) return;
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e) { UserSession.Clear(); Close(); }
    }
}
