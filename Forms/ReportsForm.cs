using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public class ReportsForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();

        public ReportsForm()
        {
            Text = "Library Reports (Temporary)"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(850, 520);
            FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimizeBox = true;
            Button refresh = new Button { Text = "Refresh", Location = new Point(20, 15), Width = 100 };
            refresh.Click += (s, e) => LoadReport();
            summary.Location = new Point(140, 18); summary.AutoSize = true;
            grid.Location = new Point(20, 55); grid.Size = new Size(790, 400); grid.ReadOnly = true; grid.AllowUserToAddRows = false;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.AddRange(new Control[] { refresh, summary, grid }); LoadReport();
        }

        private void LoadReport()
        {
            int overdue = TemporaryLibraryData.Loans.Count(x => !x.ReturnDate.HasValue && x.DueDate.Date < DateTime.Today);
            summary.Text = "Books: " + TemporaryLibraryData.Books.Count + " | Members: " + TemporaryLibraryData.Members.Count + " | Active loans: " + TemporaryLibraryData.Loans.Count(x => !x.ReturnDate.HasValue) + " | Overdue: " + overdue;
            grid.DataSource = TemporaryLibraryData.Loans.Select(x => new { x.LoanId, Member = x.Member.Name, Book = x.Book.Title, x.BorrowDate, x.DueDate, Returned = x.ReturnDate.HasValue ? x.ReturnDate.Value.ToShortDateString() : "Not returned" }).ToList();
        }
    }
}
