using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    /// <summary>Guided Borrow Book flow: select member, select copy, review, confirm, success.</summary>
    public class LoansForm : Form
    {
        private const string Dash = "\u2014";
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly LoanService loanService = new LoanService();

        private readonly TextBox txtMemberSearch = new TextBox();
        private readonly TextBox txtBookSearch = new TextBox();
        private readonly ThemedButton btnMemberSearch = new ThemedButton();
        private readonly ThemedButton btnBookSearch = new ThemedButton();
        private readonly DataGridView dgvMembers = new DataGridView();
        private readonly DataGridView dgvCopies = new DataGridView();

        private Label lblMId, lblMName, lblMEmail, lblMContact, lblMType, lblMStatus, lblMEligibility;
        private Label lblCTitle, lblCAuthor, lblCBarcode, lblCCondition, lblCAvailability;
        private Label lblRvMember, lblRvTitle, lblRvBarcode, lblRvBorrow, lblRvDue, lblRvDuration, lblRvLibrarian, lblHint;
        private Label lblSTxn, lblSMember, lblSTitle, lblSBarcode, lblSBorrow, lblSDue;
        private readonly ThemedButton btnConfirm = new ThemedButton();
        private readonly ThemedButton btnReset = new ThemedButton();
        private readonly ThemedButton btnAnother = new ThemedButton();
        private Panel successOverlay;
        private CardPanel successCard;

        private bool loadingMembers;
        private bool loadingCopies;
        private bool memberEligible;
        private DateTime? dueDate;

        public LoansForm()
        {
            Text = "Borrow Book";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1180, 720);
            MinimumSize = new Size(900, 600);
            BackColor = AppTheme.Cream;
            Font = AppTheme.FontBody;
            BuildForm();
            Load += LoansForm_Load;
        }

        private void BuildForm()
        {
            SuspendLayout();

            Panel header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = AppTheme.Cream };
            header.Controls.Add(new Label { Text = "Borrow Book", Font = AppTheme.FontTitle, ForeColor = AppTheme.Navy, BackColor = AppTheme.Cream, AutoSize = true, Location = new Point(22, 10) });
            header.Controls.Add(new Label { Text = "Select a member, choose an available copy, then review and confirm the loan.", Font = AppTheme.FontBody, ForeColor = AppTheme.TextMuted, BackColor = AppTheme.Cream, AutoSize = true, Location = new Point(25, 50) });

            TableLayoutPanel columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(18, 0, 4, 18) };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            columns.Controls.Add(BuildMemberCard(), 0, 0);
            columns.Controls.Add(BuildBookCard(), 1, 0);
            columns.Controls.Add(BuildReviewCard(), 2, 0);

            BuildSuccessOverlay();

            Controls.Add(columns);
            Controls.Add(successOverlay);
            Controls.Add(header);
            ResumeLayout(true);
        }

        private CardPanel BuildMemberCard()
        {
            Panel body;
            CardPanel card = CreateStepCard("1", "Select Member", "Search by member ID, name, or email.", out body);

            TableLayoutPanel layout = NewLayout(3);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 184F));
            layout.Controls.Add(BuildSearchRow(txtMemberSearch, btnMemberSearch, "Search member ID, name, or email..."), 0, 0);

            StyleGrid(dgvMembers);
            AddColumn(dgvMembers, "MemberNumber", "Member ID", 34);
            AddColumn(dgvMembers, "FullName", "Name", 42);
            AddColumn(dgvMembers, "MemberType", "Type", 24);
            AddColumn(dgvMembers, "Status", "Status", 24);
            dgvMembers.SelectionChanged += dgvMembers_SelectionChanged;
            dgvMembers.CellFormatting += BorrowGridCellFormatting;
            layout.Controls.Add(dgvMembers, 0, 1);

            TableLayoutPanel details = NewDetailTable(88);
            details.Padding = new Padding(0, 8, 0, 0);
            lblMId = AddRow(details, "Member ID", 24);
            lblMName = AddRow(details, "Name", 24);
            lblMEmail = AddRow(details, "Email", 24);
            lblMContact = AddRow(details, "Contact", 24);
            lblMType = AddRow(details, "Type", 24);
            lblMStatus = AddRow(details, "Status", 24);
            lblMEligibility = AddRow(details, "Eligibility", 32);
            layout.Controls.Add(details, 0, 2);

            body.Controls.Add(layout);
            txtMemberSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SearchMembers(); } };
            btnMemberSearch.Click += (s, e) => SearchMembers();
            return card;
        }

        private CardPanel BuildBookCard()
        {
            Panel body;
            CardPanel card = CreateStepCard("2", "Select Book", "Search by title, ISBN, or author.", out body);

            TableLayoutPanel layout = NewLayout(3);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142F));
            layout.Controls.Add(BuildSearchRow(txtBookSearch, btnBookSearch, "Search by title, ISBN, or author..."), 0, 0);

            StyleGrid(dgvCopies);
            AddColumn(dgvCopies, "BookTitle", "Book Title", 34);
            AddColumn(dgvCopies, "Author", "Author", 28);
            AddColumn(dgvCopies, "CopyNo", "Copy No.", 18);
            AddColumn(dgvCopies, "Condition", "Condition", 18);
            AddColumn(dgvCopies, "Availability", "Availability", 22);
            dgvCopies.SelectionChanged += dgvCopies_SelectionChanged;
            dgvCopies.CellFormatting += BorrowGridCellFormatting;
            layout.Controls.Add(dgvCopies, 0, 1);

            TableLayoutPanel details = NewDetailTable(88);
            details.Padding = new Padding(0, 8, 0, 0);
            lblCTitle = AddRow(details, "Book Title", 30);
            lblCAuthor = AddRow(details, "Author", 26);
            lblCBarcode = AddRow(details, "Copy No.", 24);
            lblCCondition = AddRow(details, "Condition", 24);
            lblCAvailability = AddRow(details, "Availability", 24);
            layout.Controls.Add(details, 0, 2);

            body.Controls.Add(layout);
            txtBookSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SearchCopies(); } };
            btnBookSearch.Click += (s, e) => SearchCopies();
            return card;
        }

        private CardPanel BuildReviewCard()
        {
            Panel body;
            CardPanel card = CreateStepCard("3", "Review & Confirm", "Check the borrowing details before confirming.", out body);

            TableLayoutPanel layout = NewLayout(3);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));

            TableLayoutPanel details = NewDetailTable(104);
            details.Padding = new Padding(0, 6, 0, 0);
            lblRvMember = AddRow(details, "Member", 40);
            lblRvTitle = AddRow(details, "Book Title", 50);
            lblRvBarcode = AddRow(details, "Copy No.", 34);
            lblRvBorrow = AddRow(details, "Borrow Date", 34);
            lblRvDue = AddRow(details, "Due Date", 34);
            lblRvDuration = AddRow(details, "Duration", 34);
            lblRvLibrarian = AddRow(details, "Librarian", 34);
            layout.Controls.Add(details, 0, 0);

            lblHint = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted, BackColor = Color.White, Margin = new Padding(0) };
            layout.Controls.Add(lblHint, 0, 1);

            Panel buttons = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0) };
            btnReset.Text = "Reset";
            btnReset.ButtonStyle = ThemedButtonStyle.Secondary;
            btnReset.Dock = DockStyle.Bottom;
            btnReset.Height = 40;
            btnReset.Click += (s, e) => ResetFlow();
            btnConfirm.Text = "Confirm Borrow";
            btnConfirm.ButtonStyle = ThemedButtonStyle.Primary;
            btnConfirm.Dock = DockStyle.Top;
            btnConfirm.Height = 46;
            btnConfirm.Enabled = false;
            btnConfirm.Click += btnConfirm_Click;
            buttons.Controls.Add(btnReset);
            buttons.Controls.Add(btnConfirm);
            layout.Controls.Add(buttons, 0, 2);

            body.Controls.Add(layout);
            return card;
        }

        private void BuildSuccessOverlay()
        {
            successOverlay = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Cream, Visible = false };
            successCard = new CardPanel { Size = new Size(520, 410), BackColor = AppTheme.Cream, CardColor = Color.White, CornerRadius = 14, ShowShadow = true, Padding = new Padding(26) };

            TableLayoutPanel layout = NewLayout(4);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.Controls.Add(new Label { Text = "\u2713  Borrowing Successful", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = AppTheme.Success, BackColor = Color.White, Margin = new Padding(0) }, 0, 0);
            layout.Controls.Add(new Label { Text = "The loan has been recorded and the copy is now marked as Borrowed.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted, BackColor = Color.White, Margin = new Padding(0) }, 0, 1);

            TableLayoutPanel details = NewDetailTable(120);
            details.Padding = new Padding(0, 10, 0, 0);
            lblSTxn = AddRow(details, "Transaction ID", 36);
            lblSMember = AddRow(details, "Member", 36);
            lblSTitle = AddRow(details, "Book Title", 48);
            lblSBarcode = AddRow(details, "Copy No.", 36);
            lblSBorrow = AddRow(details, "Borrow Date", 36);
            lblSDue = AddRow(details, "Due Date", 36);
            layout.Controls.Add(details, 0, 2);

            btnAnother.Text = "Borrow Another Book";
            btnAnother.ButtonStyle = ThemedButtonStyle.Primary;
            btnAnother.Dock = DockStyle.Fill;
            btnAnother.Click += (s, e) => ResetFlow();
            layout.Controls.Add(btnAnother, 0, 3);

            successCard.Controls.Add(layout);
            successOverlay.Controls.Add(successCard);
            successOverlay.Resize += (s, e) => CenterSuccessCard();
        }

        private void CenterSuccessCard()
        {
            if (successCard == null || successOverlay == null) return;
            successCard.Location = new Point(Math.Max(0, (successOverlay.ClientSize.Width - successCard.Width) / 2), Math.Max(0, (successOverlay.ClientSize.Height - successCard.Height) / 2));
        }

        private CardPanel CreateStepCard(string step, string heading, string hint, out Panel body)
        {
            CardPanel card = new CardPanel { Dock = DockStyle.Fill, BackColor = AppTheme.Cream, CardColor = Color.White, CornerRadius = 12, ShowShadow = true, Padding = new Padding(14), Margin = new Padding(0, 0, 14, 0) };
            body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            Panel stepHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = AppTheme.Navy, Padding = new Padding(12, 4, 12, 4) };
            Label title = new Label { Text = "Step " + step + "  \u2022  " + heading, Dock = DockStyle.Top, Height = 29, Font = AppTheme.FontHeading, ForeColor = Color.White, BackColor = AppTheme.Navy, TextAlign = ContentAlignment.MiddleLeft };
            Label sub = new Label { Text = hint, Dock = DockStyle.Fill, Font = AppTheme.FontSmall, ForeColor = Color.FromArgb(218, 224, 235), BackColor = AppTheme.Navy, TextAlign = ContentAlignment.MiddleLeft };
            Panel accent = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = AppTheme.Gold };
            stepHeader.Controls.Add(sub); stepHeader.Controls.Add(title); stepHeader.Controls.Add(accent);
            card.Controls.Add(body);
            card.Controls.Add(stepHeader);
            return card;
        }

        private static TableLayoutPanel NewLayout(int rows)
        {
            return new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows, BackColor = Color.White, Margin = new Padding(0), Padding = new Padding(0) };
        }

        private static TableLayoutPanel NewDetailTable(int captionWidth)
        {
            TableLayoutPanel table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 0, BackColor = Color.White, Margin = new Padding(0) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, captionWidth));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return table;
        }

        private static Label AddRow(TableLayoutPanel table, string caption, int height)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            table.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted, BackColor = Color.White, Margin = new Padding(0) }, 0, row);
            Label value = new Label { Text = Dash, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, BackColor = Color.White, AutoEllipsis = true, Margin = new Padding(0) };
            table.Controls.Add(value, 1, row);
            return value;
        }

        private Panel BuildSearchRow(TextBox box, ThemedButton button, string cue)
        {
            Panel row = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0) };
            box.Dock = DockStyle.Fill;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Color.FromArgb(248, 249, 252);
            box.ForeColor = AppTheme.TextPrimary;
            box.HandleCreated += (s, e) => SendMessage(box.Handle, EM_SETCUEBANNER, (IntPtr)1, cue);
            Panel boxHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 5, 8, 0) };
            boxHost.Controls.Add(box);

            button.Text = "Search";
            button.ButtonStyle = ThemedButtonStyle.Primary;
            button.Dock = DockStyle.Fill;
            Panel buttonHost = new Panel { Dock = DockStyle.Right, Width = 88, BackColor = Color.White, Padding = new Padding(0, 2, 0, 4) };
            buttonHost.Controls.Add(button);

            row.Controls.Add(boxHost);
            row.Controls.Add(buttonHost);
            return row;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(236, 238, 243);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.FontBodyBold;
            grid.RowTemplate.Height = 32;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = AppTheme.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198);
            grid.DefaultCellStyle.SelectionForeColor = AppTheme.Navy;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void AddColumn(DataGridView grid, string name, string header, float weight)
        {
            int index = grid.Columns.Add(name, header);
            grid.Columns[index].FillWeight = weight;
        }

        private void LoansForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadMembers();
                LoadCopies();
                ComputeDueDate();
                RefreshReview();
            }
            catch (Exception exception) { ShowError("Load Borrow Book", exception); }
        }

        private void ComputeDueDate()
        {
            try { dueDate = loanService.GetDefaultDueDate(DateTime.Today); }
            catch { dueDate = null; }
        }

        private void SearchMembers()
        {
            try { LoadMembers(); RefreshReview(); }
            catch (Exception exception) { ShowError("Search Members", exception); }
        }

        private void SearchCopies()
        {
            try { LoadCopies(); RefreshReview(); }
            catch (Exception exception) { ShowError("Search Books", exception); }
        }

        private void LoadMembers()
        {
            List<Member> members = loanService.GetEligibleMembers(txtMemberSearch.Text);
            loadingMembers = true;
            try
            {
                dgvMembers.Rows.Clear();
                foreach (Member member in members)
                {
                    int row = dgvMembers.Rows.Add(member.MemberNumber, member.FullName, member.MemberType ?? Dash, member.Status ?? Dash);
                    dgvMembers.Rows[row].Tag = member;
                }
                dgvMembers.ClearSelection();
            }
            finally { loadingMembers = false; }
            UpdateMemberDetails();
        }

        private void LoadCopies()
        {
            List<BookCopy> copies = loanService.GetAvailableCopies(txtBookSearch.Text);
            loadingCopies = true;
            try
            {
                dgvCopies.Rows.Clear();
                foreach (BookCopy copy in copies)
                {
                    int row = dgvCopies.Rows.Add(copy.BookTitle, string.IsNullOrWhiteSpace(copy.AuthorName) ? Dash : copy.AuthorName, copy.AccessionNumber, copy.ConditionCode ?? Dash, copy.AvailabilityStatus ?? Dash);
                    dgvCopies.Rows[row].Tag = copy;
                }
                dgvCopies.ClearSelection();
            }
            finally { loadingCopies = false; }
            UpdateCopyDetails();
        }

        private Member SelectedMember()
        {
            return dgvMembers.SelectedRows.Count > 0 ? dgvMembers.SelectedRows[0].Tag as Member : null;
        }

        private BookCopy SelectedCopy()
        {
            return dgvCopies.SelectedRows.Count > 0 ? dgvCopies.SelectedRows[0].Tag as BookCopy : null;
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingMembers) return;
            UpdateMemberDetails();
            RefreshReview();
        }

        private void dgvCopies_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingCopies) return;
            UpdateCopyDetails();
            RefreshReview();
        }

        private void UpdateMemberDetails()
        {
            Member member = SelectedMember();
            memberEligible = false;
            if (member == null)
            {
                lblMId.Text = lblMName.Text = lblMEmail.Text = lblMContact.Text = lblMType.Text = lblMStatus.Text = Dash;
                SetEligibility(dgvMembers.Rows.Count == 0 ? "No active member found." : "Select a member to continue.", AppTheme.TextMuted);
                return;
            }

            lblMId.Text = member.MemberNumber ?? Dash;
            lblMName.Text = member.FullName;
            lblMEmail.Text = string.IsNullOrWhiteSpace(member.Email) ? Dash : member.Email;
            lblMContact.Text = string.IsNullOrWhiteSpace(member.ContactNumber) ? Dash : member.ContactNumber;
            lblMType.Text = string.IsNullOrWhiteSpace(member.MemberType) ? Dash : member.MemberType;
            lblMStatus.Text = member.Status ?? Dash;

            if (!string.Equals(member.Status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                SetEligibility("Blocked: member is not Active.", AppTheme.Danger);
                return;
            }

            decimal fines;
            try { fines = loanService.GetUnpaidFineBalance(member.MemberId); }
            catch (Exception exception)
            {
                SetEligibility("Could not check unpaid fines.", AppTheme.Danger);
                ShowError("Check Fines", exception);
                return;
            }

            if (fines > 0)
            {
                SetEligibility("Blocked: unpaid fines of " + fines.ToString("C2") + ".", AppTheme.Danger);
                return;
            }

            memberEligible = true;
            SetEligibility("\u2713 Active, no unpaid fines.", AppTheme.Success);
        }

        private void SetEligibility(string text, Color color)
        {
            lblMEligibility.Text = text;
            lblMEligibility.ForeColor = color;
        }

        private void UpdateCopyDetails()
        {
            BookCopy copy = SelectedCopy();
            lblCTitle.Text = copy == null ? Dash : copy.BookTitle;
            lblCAuthor.Text = copy == null || string.IsNullOrWhiteSpace(copy.AuthorName) ? Dash : copy.AuthorName;
            lblCBarcode.Text = copy == null ? Dash : copy.AccessionNumber;
            lblCCondition.Text = copy == null ? Dash : (copy.ConditionCode ?? Dash);
            lblCAvailability.Text = copy == null ? Dash : (copy.AvailabilityStatus ?? Dash);
        }

        private void RefreshReview()
        {
            Member member = SelectedMember();
            BookCopy copy = SelectedCopy();
            string librarian = string.IsNullOrWhiteSpace(UserSession.DisplayName) ? UserSession.Username : UserSession.DisplayName;

            lblRvMember.Text = member == null ? Dash : member.FullName + "  (" + member.MemberNumber + ")";
            lblRvTitle.Text = copy == null ? Dash : copy.BookTitle;
            lblRvBarcode.Text = copy == null ? Dash : copy.AccessionNumber;
            lblRvBorrow.Text = DateTime.Today.ToString("MMM dd, yyyy");
            lblRvDue.Text = dueDate.HasValue ? dueDate.Value.ToString("MMM dd, yyyy") : "Unavailable";
            lblRvDuration.Text = dueDate.HasValue ? (int)(dueDate.Value.Date - DateTime.Today).TotalDays + " days" : Dash;
            lblRvLibrarian.Text = string.IsNullOrWhiteSpace(librarian) ? Dash : librarian;

            bool ready = member != null && memberEligible && copy != null && dueDate.HasValue;
            btnConfirm.Enabled = ready;
            if (ready) lblHint.Text = "Review the details, then click Confirm Borrow.";
            else if (member == null) lblHint.Text = "Select a member in Step 1.";
            else if (!memberEligible) lblHint.Text = "The selected member cannot borrow right now.";
            else if (copy == null) lblHint.Text = "Select an available copy in Step 2.";
            else lblHint.Text = "The due date could not be calculated. Check the loan period setting.";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            Member member = SelectedMember();
            BookCopy copy = SelectedCopy();
            if (member == null || copy == null || !memberEligible || !dueDate.HasValue) return;

            DateTime borrowDate = DateTime.Today;
            DateTime due = dueDate.Value;
            try
            {
                btnConfirm.Enabled = false;
                int loanId = loanService.Issue(member.MemberId, copy.BookCopyId, borrowDate, string.Empty);
                lblSTxn.Text = "LOAN-" + loanId.ToString("D6");
                lblSMember.Text = member.FullName + "  (" + member.MemberNumber + ")";
                lblSTitle.Text = copy.BookTitle;
                lblSBarcode.Text = copy.AccessionNumber;
                lblSBorrow.Text = borrowDate.ToString("MMM dd, yyyy");
                lblSDue.Text = due.ToString("MMM dd, yyyy");
                successOverlay.Visible = true;
                successOverlay.BringToFront();
                CenterSuccessCard();
            }
            catch (Exception exception)
            {
                ShowError("Confirm Borrow", exception);
                try { LoadCopies(); } catch { }
                RefreshReview();
            }
        }

        private void ResetFlow()
        {
            try
            {
                successOverlay.Visible = false;
                txtMemberSearch.Clear();
                txtBookSearch.Clear();
                LoadMembers();
                LoadCopies();
                ComputeDueDate();
                RefreshReview();
            }
            catch (Exception exception) { ShowError("Reset Borrow Book", exception); }
        }

        private void ShowError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BorrowGridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = sender as DataGridView;
            if (grid == null || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string column = grid.Columns[e.ColumnIndex].Name;
            string value = Convert.ToString(e.Value);
            if (column == "Status")
            {
                e.CellStyle.ForeColor = string.Equals(value, "Active", StringComparison.OrdinalIgnoreCase) ? AppTheme.Success : AppTheme.Danger;
                e.CellStyle.Font = AppTheme.FontBodyBold;
            }
            else if (column == "Availability")
            {
                e.CellStyle.ForeColor = string.Equals(value, "Available", StringComparison.OrdinalIgnoreCase) ? AppTheme.Success : AppTheme.Danger;
                e.CellStyle.Font = AppTheme.FontBodyBold;
            }
        }
    }
}
