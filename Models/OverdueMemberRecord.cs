using System;

namespace LibraryManagementSystem.Models
{
    public class OverdueMemberRecord
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string MemberNumber { get; set; }
        public int UnpaidFines { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? OldestDueDate { get; set; }
    }
}
