using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class DashboardForm : Form
    {
        private readonly BookService books = new BookService(new BookRepository());
        private readonly BookCopyService copies = new BookCopyService(new BookCopyRepository(), new BookRepository());
        private readonly MemberService members = new MemberService(new MemberRepository());
        private readonly LoanService loans = new LoanService();
        private readonly FineService fines = new FineService();
        private readonly Action<string> navigate;
        private readonly bool embedded;
        private const string Unavailable = "\u2014";
        private const int ChartDays = 7;
        private int[] borrowingsPerDay;

        public DashboardForm() : this(false, null) { }
        public DashboardForm(bool embedded) : this(embedded, null) { }
        public DashboardForm(bool embedded, Action<string> navigate)
        {
            this.embedded = embedded; this.navigate = navigate;
            InitializeComponent();
            ConfigureDashboard();
        }

        private void ConfigureDashboard()
        {
            Text = "Bonga LMS";
            lblWelcomeMessage.Text = "Welcome, " + UserSession.DisplayName + "     " + UserSession.Role + "     " + DateTime.Now.ToString("MMMM dd, yyyy  hh:mm tt");
            if (embedded) pnlHeader.Visible = false;
            lblChartLegend.Text = "Gold bars: borrowings per day";
            btnQuickAddBook.Enabled = UserSession.HasPermission("BOOK_CREATE");
            btnQuickViewBooks.Enabled = UserSession.HasPermission("BOOK_VIEW");
            btnQuickBorrow.Enabled = UserSession.HasPermission("LOAN_CREATE");
            btnQuickReturn.Enabled = UserSession.HasPermission("LOAN_RETURN");
            ConfigureGrid(dgvPopular);
            ConfigureGrid(dgvRecent);
            ConfigureGrid(dgvOverdue);
            LoadDashboardData();
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 36;
            grid.Font = AppTheme.FontSmall;
            grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.FontSmall;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        }

        private void btnQuickAddBook_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasPermission("BOOK_CREATE"))
            {
                MessageBox.Show("You are not authorized to add books.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NavigateOrOpen("Add Books", () =>
            {
                using (BooksForm form = new BooksForm())
                {
                    form.Shown += (s, args) => form.ShowAddBook();
                    form.ShowDialog(this);
                }
                LoadDashboardData();
            });
        }

        private void btnQuickViewBooks_Click(object sender, EventArgs e) { NavigateOrOpen("Search Books", () => { using (BooksForm form = new BooksForm()) form.ShowDialog(this); }); }
        private void btnQuickBorrow_Click(object sender, EventArgs e) { NavigateOrOpen("Borrowing", () => { using (LoansForm form = new LoansForm()) form.ShowDialog(this); }); }
        private void btnQuickReturn_Click(object sender, EventArgs e) { NavigateOrOpen("Return Book", () => { using (ReturnBookForm form = new ReturnBookForm()) form.ShowDialog(this); }); }

        private void NavigateOrOpen(string page, Action legacyAction)
        {
            if (embedded && navigate != null) navigate(page); else legacyAction();
        }

        private static bool Is(string value, string expected)
        {
            return string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsOpenOverdue(Loan loan)
        {
            return (Is(loan.Status, "Active") || Is(loan.Status, "Overdue")) && loan.DueDate.Date < DateTime.Today;
        }

        private void SetMetric(StatCard card, Exception error, Func<string> value, string name)
        {
            if (error == null)
            {
                try { card.Value = value(); dataTip.SetToolTip(card, "Loaded from the database: " + name + "."); return; }
                catch (Exception ex) { error = ex; }
            }
            card.Value = Unavailable;
            dataTip.SetToolTip(card, error is UnauthorizedAccessException ? name + " unavailable: " + error.Message : name + " database query failed: " + error.Message);
        }

        private void LoadDashboardData()
        {
            Exception bookError = null, copyError = null, memberError = null, loanError = null, fineError = null;
            List<Book> bookData = null; List<BookCopy> copyData = null; List<Member> memberData = null; List<Loan> loanData = null; FineSummary fineData = null;
            try { bookData = books.GetAll(); } catch (Exception ex) { bookError = ex; }
            try { copyData = copies.GetAll(); } catch (Exception ex) { copyError = ex; }
            try { memberData = members.GetAll(); } catch (Exception ex) { memberError = ex; }
            try { loanData = loans.GetAll(); } catch (Exception ex) { loanError = ex; }
            try { fineData = fines.GetSummary(); } catch (Exception ex) { fineError = ex; }

            SetMetric(statTotalBooks, bookError, () => bookData.Count.ToString("N0"), "Total books");
            SetMetric(statAvailableBooks, copyError, () => copyData.Count(x => Is(x.AvailabilityStatus, "Available")).ToString("N0"), "Available book copies");
            SetMetric(statBorrowedBooks, copyError, () => copyData.Count(x => Is(x.AvailabilityStatus, "Borrowed")).ToString("N0"), "Borrowed book copies");
            SetMetric(statOverdueBooks, loanError, () => loanData.Count(IsOpenOverdue).ToString("N0"), "Overdue loans");
            SetMetric(statTotalMembers, memberError, () => memberData.Count.ToString("N0"), "Total members");
            SetMetric(statUnpaidFines, fineError, () => "?" + fineData.OutstandingBalance.ToString("N2"), "Unpaid fines");

            FillPopular(loanData, loanError);
            FillRecent(loanData, loanError);
            FillOverdue(loanData, loanError);
            FillChartData(loanData);
        }

        private void ShowRows(DataGridView grid, Label empty, bool hasRows, string emptyText)
        {
            grid.Visible = hasRows;
            empty.Text = emptyText;
            empty.Visible = !hasRows;
        }

        private static string UnavailableText(Exception error)
        {
            return error is UnauthorizedAccessException ? "Not available for your account." : "Data could not be loaded.";
        }

        private void FillPopular(List<Loan> loanData, Exception error)
        {
            dgvPopular.Rows.Clear();
            if (error == null)
                foreach (var item in loanData.GroupBy(x => x.BookTitle).OrderByDescending(x => x.Count()).Take(5))
                    dgvPopular.Rows.Add(item.Key, item.Count());
            ShowRows(dgvPopular, lblPopularEmpty, dgvPopular.Rows.Count > 0, error != null ? UnavailableText(error) : "No borrowing records yet.");
        }

        private void FillRecent(List<Loan> loanData, Exception error)
        {
            dgvRecent.Rows.Clear();
            if (error == null)
                foreach (Loan loan in loanData.OrderByDescending(x => x.BorrowDate).Take(8))
                    dgvRecent.Rows.Add(loan.BorrowDate.ToString("yyyy-MM-dd"), loan.MemberName, loan.BookTitle, loan.Status);
            ShowRows(dgvRecent, lblRecentEmpty, dgvRecent.Rows.Count > 0, error != null ? UnavailableText(error) : "No transactions yet.");
        }

        private void FillOverdue(List<Loan> loanData, Exception error)
        {
            dgvOverdue.Rows.Clear();
            if (error == null)
                foreach (Loan loan in loanData.Where(IsOpenOverdue).OrderBy(x => x.DueDate).Take(8))
                    dgvOverdue.Rows.Add(loan.MemberName, loan.BookTitle, loan.DueDate.ToString("yyyy-MM-dd"), (DateTime.Today - loan.DueDate.Date).Days);
            ShowRows(dgvOverdue, lblOverdueEmpty, dgvOverdue.Rows.Count > 0, error != null ? UnavailableText(error) : "No overdue loans.");
        }

        private void FillChartData(List<Loan> loanData)
        {
            if (loanData == null) { borrowingsPerDay = null; pnlChart.Invalidate(); return; }
            int[] counts = new int[ChartDays];
            DateTime start = DateTime.Today.AddDays(-(ChartDays - 1));
            foreach (Loan loan in loanData)
            {
                int index = (loan.BorrowDate.Date - start).Days;
                if (index >= 0 && index < ChartDays) counts[index]++;
            }
            borrowingsPerDay = counts;
            pnlChart.Invalidate();
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = pnlChart.DisplayRectangle;
            Rectangle area = new Rectangle(bounds.Left + 28, bounds.Top + 48, Math.Max(1, bounds.Width - 56), Math.Max(1, bounds.Height - 48 - 38));
            TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            if (borrowingsPerDay == null)
            {
                TextRenderer.DrawText(e.Graphics, "Chart data could not be loaded.", AppTheme.FontBody, area, AppTheme.TextMuted, center);
                return;
            }
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int max = Math.Max(1, borrowingsPerDay.Max());
            int labelHeight = 20;
            int plotHeight = Math.Max(1, area.Height - labelHeight - 18);
            int baseline = area.Top + 18 + plotHeight;
            int slot = area.Width / ChartDays;
            int barWidth = Math.Max(8, Math.Min(48, slot - 16));
            using (Pen axis = new Pen(AppTheme.Border))
                e.Graphics.DrawLine(axis, area.Left, baseline, area.Right, baseline);
            for (int i = 0; i < ChartDays; i++)
            {
                int barHeight = (int)Math.Round(plotHeight * (borrowingsPerDay[i] / (double)max));
                int left = area.Left + i * slot + (slot - barWidth) / 2;
                Rectangle bar = new Rectangle(left, baseline - barHeight, barWidth, barHeight);
                if (barHeight > 0)
                    using (GraphicsPath path = AppTheme.CreateRoundedPath(bar, Math.Min(6, barHeight)))
                    using (SolidBrush brush = new SolidBrush(AppTheme.Gold))
                        e.Graphics.FillPath(brush, path);
                Rectangle valueRect = new Rectangle(left - 10, baseline - barHeight - 18, barWidth + 20, 16);
                TextRenderer.DrawText(e.Graphics, borrowingsPerDay[i].ToString(), AppTheme.FontSmall, valueRect, AppTheme.Navy, center);
                Rectangle dayRect = new Rectangle(area.Left + i * slot, baseline + 2, slot, labelHeight);
                TextRenderer.DrawText(e.Graphics, DateTime.Today.AddDays(i - (ChartDays - 1)).ToString("MMM dd"), AppTheme.FontSmall, dayRect, AppTheme.TextMuted, center);
            }
        }
    }
}
