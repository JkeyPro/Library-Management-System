using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class BorrowReturnForm : Form
    {
        private readonly bool returnMode;
        private readonly ComboBox cmbBooks = new ComboBox();
        private readonly ComboBox cmbMembers = new ComboBox();
        private readonly DateTimePicker dtpDueDate = new DateTimePicker();
        private readonly DataGridView grid = new DataGridView();
        private readonly Button actionButton = new Button();
        private readonly LoanService loanService = new LoanService();

        public BorrowReturnForm(bool returnMode)
        {
            this.returnMode = returnMode;
            Text = returnMode ? "Return Books" : "Borrow Books";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            Size = new Size(850, 520);
            BuildForm();
            LoadData();
        }

        private void BuildForm()
        {
            Label bookLabel = new Label { Text = "Book", Location = new Point(20, 20), AutoSize = true };
            cmbBooks.Location = new Point(20, 45); cmbBooks.Width = 350; cmbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            Label memberLabel = new Label { Text = "Member", Location = new Point(400, 20), AutoSize = true };
            cmbMembers.Location = new Point(400, 45); cmbMembers.Width = 350; cmbMembers.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpDueDate.Location = new Point(20, 85); dtpDueDate.Width = 180; dtpDueDate.Value = DateTime.Today.AddDays(TemporaryLibraryData.LoanPeriodDays);
            actionButton.Text = returnMode ? "Return Selected Book" : "Borrow Book";
            actionButton.Location = new Point(220, 83); actionButton.Width = 180; actionButton.Click += ActionButton_Click;
            grid.Location = new Point(20, 130); grid.Size = new Size(790, 330); grid.ReadOnly = true; grid.AllowUserToAddRows = false;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.AutoGenerateColumns = true;
            Controls.AddRange(new Control[] { bookLabel, cmbBooks, memberLabel, cmbMembers, dtpDueDate, actionButton, grid });
        }

        private void LoadData()
        {
            cmbBooks.Items.Clear(); cmbMembers.Items.Clear();
            var books = returnMode ? TemporaryLibraryData.Loans.Where(x => !x.ReturnDate.HasValue).Select(x => x.Book).Distinct().ToList() : TemporaryLibraryData.Books.Where(x => !x.IsBorrowed).ToList();
            foreach (BookRecord book in books) cmbBooks.Items.Add(book.ISBN + " - " + book.Title);
            foreach (MemberRecord member in TemporaryLibraryData.Members.Where(x => x.Status == "Active")) cmbMembers.Items.Add(member.MemberNumber + " - " + member.Name);
            cmbBooks.SelectedIndex = cmbBooks.Items.Count == 0 ? -1 : 0;
            cmbMembers.SelectedIndex = cmbMembers.Items.Count == 0 ? -1 : 0;
            grid.DataSource = TemporaryLibraryData.Loans.Where(x => !x.ReturnDate.HasValue).Select(x => new { x.LoanId, Member = x.Member.Name, Book = x.Book.Title, Borrowed = x.BorrowDate, Due = x.DueDate }).ToList();
        }

        private void ActionButton_Click(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedIndex < 0 || (!returnMode && cmbMembers.SelectedIndex < 0))
            { MessageBox.Show("Add the required books and active members first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (returnMode)
            {
                BookRecord book = TemporaryLibraryData.Loans.Where(x => !x.ReturnDate.HasValue).Select(x => x.Book).Distinct().ToList()[cmbBooks.SelectedIndex];
                LoanRecord loan = TemporaryLibraryData.Loans.First(x => x.Book == book && !x.ReturnDate.HasValue);
                try
                {
                    loanService.Return(loan.LoanId);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Return Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Book returned successfully (temporary).");
            }
            else
            {
                BookRecord book = TemporaryLibraryData.Books.Where(x => !x.IsBorrowed).ToList()[cmbBooks.SelectedIndex];
                MemberRecord member = TemporaryLibraryData.Members.Where(x => x.Status == "Active").ToList()[cmbMembers.SelectedIndex];
                try
                {
                    loanService.Borrow(book.ISBN, member.MemberNumber, dtpDueDate.Value.Date);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Borrow Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Book borrowed successfully (temporary).");
            }
            LoadData();
        }
    }
}
