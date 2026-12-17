using System;

namespace LibraryManagementSystem.Models
{
    public class FineRecord
    {
        public int PenaltyId { get; set; }
        public int LoanId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string MemberNumber { get; set; }
        public string BookTitle { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int DaysOverdue { get; set; }
        public decimal FineAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal WaivedAmount { get; set; }
        public string Status { get; set; }

        public decimal RemainingBalance { get { return Math.Max(0M, FineAmount - AmountPaid - WaivedAmount); } }
        public string DisplayStatus
        {
            get
            {
                if (string.Equals(Status, "Open", StringComparison.OrdinalIgnoreCase)) return "Unpaid";
                if (string.Equals(Status, "PartiallyPaid", StringComparison.OrdinalIgnoreCase)) return "Partially Paid";
                return Status ?? string.Empty;
            }
        }
    }
}
