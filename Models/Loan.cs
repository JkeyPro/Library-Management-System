using System;

namespace LibraryManagementSystem.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public int BookCopyId { get; set; }
        public int MemberId { get; set; }
        public int ProcessedByUserId { get; set; }
        public string MemberNumber { get; set; }
        public string MemberName { get; set; }
        public string BookTitle { get; set; }
        public string ISBN { get; set; }
        public string AccessionNumber { get; set; }
        public string StaffUsername { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string ReturnCondition { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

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
