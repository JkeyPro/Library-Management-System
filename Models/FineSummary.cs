namespace LibraryManagementSystem.Models
{
    public class FineSummary
    {
        public decimal TotalFines { get; set; }
        public decimal CollectedPayments { get; set; }
        public decimal OutstandingBalance { get; set; }
        public int UnpaidMembers { get; set; }
    }
}
