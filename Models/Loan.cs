using System;

namespace LibraryManagementSystem.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsReturned
        {
            get { return ReturnDate.HasValue; }
        }

        public bool IsOverdue
        {
            get { return !IsReturned && DueDate.Date < DateTime.Today; }
        }
    }
}
