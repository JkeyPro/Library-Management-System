using System;

namespace LibraryManagementSystem.Models
{
    public class PaymentRecord
    {
        public int PaymentId { get; set; }
        public string PaymentReference { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Notes { get; set; }
        public string ReceivedBy { get; set; }
        public string FineIds { get; set; }

        public string DisplayMethod
        {
            get { return string.Equals(PaymentMethod, "BankTransfer", StringComparison.OrdinalIgnoreCase) ? "GCash" : PaymentMethod; }
        }
    }
}
