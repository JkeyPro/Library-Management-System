using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class FinesPaymentsForm : Form
    {
        private readonly FineService fineService = new FineService();
        private readonly List<FineRecord> fines = new List<FineRecord>();
        private readonly List<PaymentRecord> payments = new List<PaymentRecord>();
        private readonly List<OverdueMemberRecord> overdueMembers = new List<OverdueMemberRecord>();
        private readonly Color navy = UiTheme.Navy;
        private readonly Color gold = UiTheme.Gold;
        private readonly Color surface = UiTheme.WarmOffWhite;
        private TabControl tabs;
        private DataGridView finesGrid, paymentsGrid, overdueGrid;
        private TextBox fineSearch, paymentSearch, overdueSearch;
        private ComboBox fineStatus;
        private Label finePageInfo;
        private Button finePrevious, fineNext;
        private int finePage;
        private const int FinePageSize = 10;
        private StatCard totalFinesCard, collectedCard, outstandingCard, unpaidMembersCard;
        private bool recordingPayment;

        public FinesPaymentsForm()
        {
            BuildLayout();
            Load += (s, e) => ReloadData();
        }

        private void BuildLayout()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor = surface;
            Font = new Font("Segoe UI", 9F);
            AutoScaleMode = AutoScaleMode.Font;
            MinimumSize = new Size(900, 620);

            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), BackColor = surface, ColumnCount = 1, RowCount = 3 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            Panel heading = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Label title = new Label { Text = "Fines & Payments", AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = navy };
            Label subtitle = new Label { Text = "Manage overdue fines, record payments, and track balances.", AutoSize = true, Location = new Point(2, 39), Font = new Font("Segoe UI", 9.5F), ForeColor = UiTheme.SecondaryText };
            heading.Controls.Add(subtitle); heading.Controls.Add(title); root.Controls.Add(heading, 0, 0);

            FlowLayoutPanel summary = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 6) };
            totalFinesCard = CreateSummaryCard("Total Fines", "₱0.00", gold);
            collectedCard = CreateSummaryCard("Collected Payments", "₱0.00", UiTheme.Success);
            outstandingCard = CreateSummaryCard("Outstanding Balance", "₱0.00", UiTheme.Danger);
            unpaidMembersCard = CreateSummaryCard("Unpaid Members", "0", navy);
            summary.Controls.Add(totalFinesCard); summary.Controls.Add(collectedCard); summary.Controls.Add(outstandingCard); summary.Controls.Add(unpaidMembersCard);
            summary.Resize += (s, e) => ResizeSummary(summary);
            root.Controls.Add(summary, 0, 1);

            tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6), Font = new Font("Segoe UI", 9.5F) };
            TabPage finesTab = new TabPage("Fines") { BackColor = Color.White, Padding = new Padding(10) };
            TabPage paymentsTab = new TabPage("Payments History") { BackColor = Color.White, Padding = new Padding(10) };
            TabPage overdueTab = new TabPage("Overdue Members") { BackColor = Color.White, Padding = new Padding(10) };
            BuildFinesTab(finesTab); BuildPaymentsTab(paymentsTab); BuildOverdueTab(overdueTab);
            tabs.TabPages.Add(finesTab); tabs.TabPages.Add(paymentsTab); tabs.TabPages.Add(overdueTab);
            root.Controls.Add(tabs, 0, 2);
        }

        private StatCard CreateSummaryCard(string caption, string value, Color accent)
        {
            return new StatCard { Caption = caption, Value = value, IconName = "reports", AccentColor = accent, Width = 230, Height = 72, Margin = new Padding(0, 0, 12, 0), BackColor = surface };
        }

        private void ResizeSummary(FlowLayoutPanel summary)
        {
            int width = Math.Max(180, (summary.ClientSize.Width - 36) / 4);
            foreach (Control card in summary.Controls) card.Width = width;
        }

        private void BuildFinesTab(TabPage page)
        {
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White, Padding = new Padding(0, 7, 0, 7) };
            fineSearch = new TextBox { Width = 300, Height = 30, Location = new Point(0, 8), Font = new Font("Segoe UI", 9F), BorderStyle = BorderStyle.FixedSingle };
            SetCue(fineSearch, "Search member, book, or fine ID...");
            fineStatus = new ComboBox { Width = 145, Height = 30, Location = new Point(310, 8), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Standard };
            fineStatus.Items.AddRange(new object[] { "All Statuses", "Unpaid", "Partially Paid", "Paid", "Waived", "Cancelled" }); fineStatus.SelectedIndex = 0;
            Button refresh = ThemedButton("Refresh", ThemedButtonStyle.Secondary, 88); refresh.Location = new Point(465, 7);
            fineSearch.TextChanged += (s, e) => { finePage = 0; RenderFines(); }; fineStatus.SelectedIndexChanged += (s, e) => { finePage = 0; RenderFines(); }; refresh.Click += (s, e) => ReloadData();
            toolbar.Controls.Add(fineSearch); toolbar.Controls.Add(fineStatus); toolbar.Controls.Add(refresh); page.Controls.Add(toolbar);

            finesGrid = CreateGrid();
            AddTextColumn(finesGrid, "FineId", "Fine ID", 66); AddTextColumn(finesGrid, "Member", "Member Name", 105); AddTextColumn(finesGrid, "Book", "Book Title", 120);
            AddTextColumn(finesGrid, "Due", "Due Date", 75); AddTextColumn(finesGrid, "Returned", "Return Date", 75); AddTextColumn(finesGrid, "Days", "Days Overdue", 62);
            AddTextColumn(finesGrid, "Amount", "Fine Amount", 78); AddTextColumn(finesGrid, "Paid", "Amount Paid", 78); AddTextColumn(finesGrid, "Balance", "Balance", 78); AddTextColumn(finesGrid, "Status", "Status", 82);
            AddButtonColumn(finesGrid, "ViewAction", "View", "View", 44); AddButtonColumn(finesGrid, "CollectAction", "Collect", "Collect", 60);
            finesGrid.CellClick += FinesGrid_CellClick; page.Controls.Add(finesGrid);

            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 38, BackColor = Color.White };
            finePageInfo = new Label { AutoSize = true, Location = new Point(4, 11), ForeColor = UiTheme.SecondaryText };
            finePrevious = ThemedButton("‹", ThemedButtonStyle.Secondary, 36); finePrevious.Location = new Point(0, 4); finePrevious.Visible = false;
            fineNext = ThemedButton("›", ThemedButtonStyle.Secondary, 36); fineNext.Location = new Point(0, 4); fineNext.Visible = false;
            footer.Controls.Add(finePageInfo); footer.Controls.Add(finePrevious); footer.Controls.Add(fineNext); footer.Resize += (s, e) => { fineNext.Left = footer.ClientSize.Width - fineNext.Width; finePrevious.Left = fineNext.Left - finePrevious.Width - 5; };
            finePrevious.Click += (s, e) => { if (finePage > 0) { finePage--; RenderFines(); } }; fineNext.Click += (s, e) => { finePage++; RenderFines(); };
            page.Controls.Add(footer);
        }

        private void BuildPaymentsTab(TabPage page)
        {
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White, Padding = new Padding(0, 7, 0, 7) };
            paymentSearch = new TextBox { Width = 320, Height = 30, Location = new Point(0, 8), Font = new Font("Segoe UI", 9F), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = UiTheme.PrimaryText }; SetCue(paymentSearch, "Search reference, member, or payment method..."); paymentSearch.TextChanged += (s, e) => RenderPayments(); toolbar.Controls.Add(paymentSearch); page.Controls.Add(toolbar);
            paymentsGrid = CreateGrid(); AddTextColumn(paymentsGrid, "PaymentId", "Payment ID", 68); AddTextColumn(paymentsGrid, "Reference", "Transaction No.", 120); AddTextColumn(paymentsGrid, "Member", "Member Name", 120); AddTextColumn(paymentsGrid, "Amount", "Amount", 90); AddTextColumn(paymentsGrid, "Method", "Method", 85); AddTextColumn(paymentsGrid, "Date", "Payment Date", 125); AddTextColumn(paymentsGrid, "ReceivedBy", "Received By", 100); AddTextColumn(paymentsGrid, "FineIds", "Fine ID", 70); AddButtonColumn(paymentsGrid, "PrintAction", "Receipt", "Print", 60); paymentsGrid.CellClick += PaymentsGrid_CellClick; page.Controls.Add(paymentsGrid);
        }

        private void BuildOverdueTab(TabPage page)
        {
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White, Padding = new Padding(0, 7, 0, 7) };
            overdueSearch = new TextBox { Width = 320, Height = 30, Location = new Point(0, 8), Font = new Font("Segoe UI", 9F), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = UiTheme.PrimaryText }; SetCue(overdueSearch, "Search overdue members..."); overdueSearch.TextChanged += (s, e) => RenderOverdue(); toolbar.Controls.Add(overdueSearch); page.Controls.Add(toolbar);
            overdueGrid = CreateGrid(); AddTextColumn(overdueGrid, "Member", "Member Name", 150); AddTextColumn(overdueGrid, "MemberNo", "Member ID", 90); AddTextColumn(overdueGrid, "Fines", "Unpaid Fines", 90); AddTextColumn(overdueGrid, "Balance", "Outstanding Balance", 120); AddTextColumn(overdueGrid, "OldestDue", "Oldest Due Date", 120); overdueGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) tabs.SelectedIndex = 0; }; page.Controls.Add(overdueGrid);
        }

        private DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, GridColor = UiTheme.Border, AllowUserToAddRows = false, ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None, RowTemplate = { Height = 34 }, EnableHeadersVisualStyles = false };
            grid.ColumnHeadersHeight = 38; grid.ColumnHeadersDefaultCellStyle.BackColor = navy; grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F); grid.DefaultCellStyle.ForeColor = UiTheme.PrimaryText; grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198); grid.DefaultCellStyle.SelectionForeColor = navy; grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252); grid.CellFormatting += Grid_CellFormatting; return grid;
        }

        private static void AddTextColumn(DataGridView grid, string name, string header, float weight) { grid.Columns.Add(new DataGridViewTextBoxColumn { Name = name, HeaderText = header, FillWeight = weight, MinimumWidth = 50 }); }
        private static void AddButtonColumn(DataGridView grid, string name, string header, string text, float weight) { grid.Columns.Add(new DataGridViewButtonColumn { Name = name, HeaderText = header, Text = text, UseColumnTextForButtonValue = true, FillWeight = weight, FlatStyle = FlatStyle.Flat, MinimumWidth = 50 }); }
        private static Button ThemedButton(string text, ThemedButtonStyle style, int width) { return new ThemedButton { Text = text, ButtonStyle = style, Size = new Size(width, 32), Margin = new Padding(3) }; }
        private static void SetCue(TextBox box, string cue) { box.Tag = cue; box.ForeColor = UiTheme.SecondaryText; box.Text = cue; box.GotFocus += (s, e) => { if (box.Text == cue) { box.Text = string.Empty; box.ForeColor = UiTheme.PrimaryText; } }; box.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(box.Text)) { box.Text = cue; box.ForeColor = UiTheme.SecondaryText; } }; }
        private static string SearchValue(TextBox box) { string value = box.Text ?? string.Empty; return value == Convert.ToString(box.Tag) ? string.Empty : value.Trim(); }

        private void ReloadData()
        {
            try
            {
                FineSummary summary = fineService.GetSummary(); totalFinesCard.Value = summary.TotalFines.ToString("C2"); collectedCard.Value = summary.CollectedPayments.ToString("C2"); outstandingCard.Value = summary.OutstandingBalance.ToString("C2"); unpaidMembersCard.Value = summary.UnpaidMembers.ToString("N0");
                fines.Clear(); fines.AddRange(fineService.GetFines()); payments.Clear(); payments.AddRange(fineService.GetPayments()); overdueMembers.Clear(); overdueMembers.AddRange(fineService.GetOverdueMembers()); finePage = 0; RenderFines(); RenderPayments(); RenderOverdue();
            }
            catch (Exception exception) { MessageBox.Show("Fines & Payments could not be loaded.\r\n\r\n" + exception.Message, "Fines & Payments", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void RenderFines()
        {
            if (finesGrid == null) return;
            string search = SearchValue(fineSearch); string status = Convert.ToString(fineStatus.SelectedItem);
            List<FineRecord> filtered = fines.Where(f => (search.Length == 0 || f.MemberName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || f.BookTitle.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || ("FINE-" + f.PenaltyId.ToString("D4")).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) && (status == "All Statuses" || f.DisplayStatus == status)).ToList();
            int pages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)FinePageSize)); finePage = Math.Max(0, Math.Min(finePage, pages - 1)); List<FineRecord> rows = filtered.Skip(finePage * FinePageSize).Take(FinePageSize).ToList(); finesGrid.Rows.Clear();
            foreach (FineRecord fine in rows) { int row = finesGrid.Rows.Add("FINE-" + fine.PenaltyId.ToString("D4"), fine.MemberName, fine.BookTitle, fine.DueDate.ToString("MMM dd, yyyy"), fine.ReturnDate.HasValue ? fine.ReturnDate.Value.ToString("MMM dd, yyyy") : "—", fine.DaysOverdue, fine.FineAmount.ToString("C2"), fine.AmountPaid.ToString("C2"), fine.RemainingBalance.ToString("C2"), fine.DisplayStatus, "View", fine.RemainingBalance > 0M && UserSession.HasPermission("PAYMENT_CREATE") ? "Collect" : string.Empty); finesGrid.Rows[row].Tag = fine; }
            finePageInfo.Text = filtered.Count == 0 ? "No fine records" : "Showing " + (finePage * FinePageSize + 1) + " to " + Math.Min((finePage + 1) * FinePageSize, filtered.Count) + " of " + filtered.Count + " records"; finePrevious.Visible = finePage > 0; fineNext.Visible = finePage + 1 < pages;
        }

        private void RenderPayments()
        {
            if (paymentsGrid == null) return; string search = SearchValue(paymentSearch); paymentsGrid.Rows.Clear(); foreach (PaymentRecord payment in payments.Where(p => search.Length == 0 || p.PaymentReference.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || p.MemberName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || p.DisplayMethod.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)) paymentsGrid.Rows.Add(payment.PaymentId, payment.PaymentReference, payment.MemberName, payment.Amount.ToString("C2"), payment.DisplayMethod, payment.PaymentDate.ToString("yyyy-MM-dd HH:mm"), payment.ReceivedBy, payment.FineIds, "Print");
        }

        private void RenderOverdue()
        {
            if (overdueGrid == null) return; string search = SearchValue(overdueSearch); overdueGrid.Rows.Clear(); foreach (OverdueMemberRecord member in overdueMembers.Where(m => search.Length == 0 || m.MemberName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || m.MemberNumber.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)) overdueGrid.Rows.Add(member.MemberName, member.MemberNumber, member.UnpaidFines, member.OutstandingBalance.ToString("C2"), member.OldestDueDate.HasValue ? member.OldestDueDate.Value.ToString("yyyy-MM-dd") : "—");
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = sender as DataGridView; if (grid == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid == finesGrid && grid.Columns[e.ColumnIndex].Name == "Status") { string status = Convert.ToString(e.Value); e.CellStyle.ForeColor = status == "Paid" ? UiTheme.Success : (status == "Unpaid" ? UiTheme.Danger : gold); e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); }
            if (grid == finesGrid && grid.Columns[e.ColumnIndex].Name == "CollectAction" && grid.Rows[e.RowIndex].Tag is FineRecord && ((FineRecord)grid.Rows[e.RowIndex].Tag).RemainingBalance <= 0M) { e.Value = string.Empty; e.FormattingApplied = true; }
        }

        private void FinesGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; FineRecord fine = finesGrid.Rows[e.RowIndex].Tag as FineRecord; if (fine == null) return; string column = finesGrid.Columns[e.ColumnIndex].Name; if (column == "ViewAction") { MessageBox.Show("Fine ID: FINE-" + fine.PenaltyId.ToString("D4") + "\r\nMember: " + fine.MemberName + "\r\nBook: " + fine.BookTitle + "\r\nFine amount: " + fine.FineAmount.ToString("C2") + "\r\nPaid: " + fine.AmountPaid.ToString("C2") + "\r\nBalance: " + fine.RemainingBalance.ToString("C2"), "Fine Details", MessageBoxButtons.OK, MessageBoxIcon.Information); } else if (column == "CollectAction" && fine.RemainingBalance > 0M) OpenPaymentDialog(fine); }

        private void OpenPaymentDialog(FineRecord fine)
        {
            using (CollectPaymentDialog dialog = new CollectPaymentDialog(fine))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || recordingPayment) return;
                recordingPayment = true;
                try { PaymentRecord payment = fineService.RecordPayment(fine.PenaltyId, dialog.PaymentAmount, dialog.PaymentMethod, dialog.ReferenceNumber, dialog.Remarks); ReloadData(); PrintReceipt(payment, fine); }
                catch (Exception exception) { MessageBox.Show("Payment could not be recorded.\r\n\r\n" + exception.Message, "Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                finally { recordingPayment = false; }
            }
        }

        private void PaymentsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || paymentsGrid.Columns[e.ColumnIndex].Name != "PrintAction") return; PaymentRecord payment = payments.FirstOrDefault(p => p.PaymentId == Convert.ToInt32(paymentsGrid.Rows[e.RowIndex].Cells["PaymentId"].Value)); if (payment != null) PrintReceipt(payment, null);
        }

        private void PrintReceipt(PaymentRecord payment, FineRecord fine)
        {
            using (PrintDocument document = new PrintDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                document.DocumentName = "Payment Receipt " + payment.PaymentReference;
                document.PrintPage += (s, e) =>
                {
                    using (Font title = new Font("Segoe UI", 16F, FontStyle.Bold)) using (Font body = new Font("Segoe UI", 10F))
                    {
                        float y = 45; e.Graphics.DrawString("Bonga LMS", title, Brushes.Navy, 60, y); y += 35; e.Graphics.DrawString("PAYMENT RECEIPT", new Font("Segoe UI", 12F, FontStyle.Bold), Brushes.Black, 60, y); y += 35;
                        string[] lines = { "Transaction: " + payment.PaymentReference, "Date: " + payment.PaymentDate.ToString("yyyy-MM-dd HH:mm"), "Member: " + payment.MemberName, "Fine: " + (fine == null ? payment.FineIds : "FINE-" + fine.PenaltyId.ToString("D4")), "Amount: " + payment.Amount.ToString("C2"), "Method: " + payment.DisplayMethod, "Received by: " + payment.ReceivedBy, "Remarks: " + (payment.Notes ?? string.Empty) };
                        foreach (string line in lines) { e.Graphics.DrawString(line, body, Brushes.Black, 60, y); y += 25; }
                        e.Graphics.DrawString("Thank you.", body, Brushes.Black, 60, y + 15);
                    }
                };
                preview.Document = document; preview.Width = 820; preview.Height = 650; preview.ShowDialog(this);
            }
        }
    }

    internal sealed class CollectPaymentDialog : Form
    {
        private readonly NumericUpDown amount;
        private readonly ComboBox method;
        private readonly TextBox reference;
        private readonly TextBox remarks;
        private readonly Label remaining;
        private readonly FineRecord fine;

        public decimal PaymentAmount { get { return amount.Value; } }
        public string PaymentMethod { get { return Convert.ToString(method.SelectedItem); } }
        public string ReferenceNumber { get { return reference.Text.Trim(); } }
        public string Remarks { get { return remarks.Text.Trim(); } }

        public CollectPaymentDialog(FineRecord fine)
        {
            this.fine = fine;
            Text = "Collect Fine Payment"; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ClientSize = new Size(500, 570); BackColor = Color.White; Font = new Font("Segoe UI", 9.5F); AutoScaleMode = AutoScaleMode.Font;
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 10, BackColor = Color.White }; root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); for (int i = 0; i < 10; i++) root.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 7 ? 68 : 42)); Controls.Add(root);
            Label heading = new Label { Text = "Collect Fine Payment", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = UiTheme.Navy, TextAlign = ContentAlignment.MiddleLeft }; root.Controls.Add(heading, 0, 0); root.SetColumnSpan(heading, 2);
            AddInfo(root, "Member", fine.MemberName, 1); AddInfo(root, "Fine ID", "FINE-" + fine.PenaltyId.ToString("D4"), 2); AddInfo(root, "Fine Amount", fine.FineAmount.ToString("C2"), 3); AddInfo(root, "Amount Paid", fine.AmountPaid.ToString("C2"), 4); AddInfo(root, "Outstanding", fine.RemainingBalance.ToString("C2"), 5);
            root.Controls.Add(new Label { Text = "Payment Amount *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.Navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, 0, 6); amount = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Minimum = 0.01M, Maximum = Math.Max(0.01M, fine.RemainingBalance), Increment = 1M, Value = Math.Min(1M, Math.Max(0.01M, fine.RemainingBalance)), ThousandsSeparator = true, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = UiTheme.PrimaryText, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 0, 5) }; amount.ValueChanged += (s, e) => UpdateBalance(); root.Controls.Add(amount, 1, 6);
            root.Controls.Add(new Label { Text = "Payment Method *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.Navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, 0, 7); method = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Standard, BackColor = Color.White, ForeColor = UiTheme.PrimaryText, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 0, 5) }; method.Items.AddRange(new object[] { "Cash", "GCash", "Other" }); method.SelectedIndex = 0; root.Controls.Add(method, 1, 7);
            root.Controls.Add(new Label { Text = "Reference Number", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.Navy }, 0, 8); reference = new TextBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = UiTheme.PrimaryText, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 0, 5) }; root.Controls.Add(reference, 1, 8);
            root.Controls.Add(new Label { Text = "Remarks", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, ForeColor = UiTheme.Navy, Padding = new Padding(0, 7, 0, 0) }, 0, 9); remarks = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = UiTheme.PrimaryText, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 0, 5) }; root.Controls.Add(remarks, 1, 9);
            remaining = new Label { Text = string.Empty, Dock = DockStyle.Bottom, Height = 30, ForeColor = UiTheme.Success, Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight }; Controls.Add(remaining);
            FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 20, 5), BackColor = Color.White }; Button record = new ThemedButton { Text = "Record Payment", ButtonStyle = ThemedButtonStyle.Primary, Size = new Size(145, 34), IconName = "reports" }; Button cancel = new ThemedButton { Text = "Cancel", ButtonStyle = ThemedButtonStyle.Secondary, Size = new Size(90, 34) }; record.Click += (s, e) => { if (PaymentAmount <= 0M) { MessageBox.Show("Enter a payment amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } DialogResult = DialogResult.OK; Close(); }; cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); }; buttons.Controls.Add(record); buttons.Controls.Add(cancel); Controls.Add(buttons); UpdateBalance();
        }

        private void AddInfo(TableLayoutPanel root, string label, string value, int row) { root.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.SecondaryText }, 0, row); root.Controls.Add(new Label { Text = value, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = UiTheme.Navy, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }, 1, row); }
        private void UpdateBalance() { if (remaining != null) remaining.Text = "Remaining balance after payment: " + Math.Max(0M, fine.RemainingBalance - PaymentAmount).ToString("C2"); }
    }
}
