using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem
{
    public class ReportsForm : Form
    {
        private readonly BookRepository bookRepository = new BookRepository();
        private readonly MemberRepository memberRepository = new MemberRepository();
        private readonly LoanRepository loanRepository = new LoanRepository();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();
        private readonly Button refresh = new Button();
        private readonly Panel toolbar = new Panel();

        public ReportsForm()
        {
            Text = "Library Reports"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(850, 520);
            FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimizeBox = true;
            toolbar.Dock = DockStyle.None; toolbar.Height = 48; toolbar.BackColor = Color.White; toolbar.Padding = new Padding(12, 8, 12, 8);
            refresh.Text = "Refresh"; refresh.Dock = DockStyle.Left; refresh.Width = 100; refresh.Click += (s, e) => LoadReport();
            summary.Dock = DockStyle.Fill; summary.AutoSize = false; summary.TextAlign = ContentAlignment.MiddleLeft; summary.Padding = new Padding(16, 0, 0, 0);
            toolbar.Controls.Add(summary); toolbar.Controls.Add(refresh);
            grid.Name = "dgvReports"; grid.Dock = DockStyle.None; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.RowHeadersVisible = false;
            grid.ColumnHeadersHeight = 36; grid.EnableHeadersVisualStyles = false;
            Controls.Add(grid); Controls.Add(toolbar); LoadReport();
            UiTheme.Apply(this);
            MinimumSize = new Size(650, 400);
            Resize += (s, e) => LayoutReport();
            LayoutReport();
        }

        private void LayoutReport()
        {
            toolbar.SetBounds(0, 0, ClientSize.Width, 48);
            grid.SetBounds(0, 48, ClientSize.Width, Math.Max(1, ClientSize.Height - 48));
            toolbar.BringToFront();
            grid.BringToFront();
        }

        private void LoadReport()
        {
            try
            {
                List<Book> books = bookRepository.GetAll();
                List<Member> members = memberRepository.GetAll();
                List<Loan> loans = loanRepository.GetAll();
                int activeLoans = loans.Count(loan => !loan.IsReturned);
                int overdue = loans.Count(loan => loan.IsOverdue);

                summary.Text = "Books: " + books.Count + " | Members: " + members.Count + " | Active loans: " + activeLoans + " | Overdue: " + overdue;
                grid.DataSource = loans.Select(loan => new
                {
                    loan.LoanId,
                    Member = loan.MemberName,
                    Book = loan.BookTitle,
                    loan.BorrowDate,
                    loan.DueDate,
                    BookCondition = loan.IsReturned ? loan.ReturnCondition : "Not returned",
                    loan.Status
                }).ToList();
            }
            catch (Exception exception)
            {
                summary.Text = "Report data unavailable.";
                grid.DataSource = null;
                MessageBox.Show("The report could not be loaded from the database.\r\n\r\n" + exception.Message, "Library Reports", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
