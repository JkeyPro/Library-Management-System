using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IFineRepository
    {
        FineSummary GetSummary();
        List<FineRecord> GetFines();
        List<PaymentRecord> GetPayments();
        List<OverdueMemberRecord> GetOverdueMembers();
        PaymentRecord RecordPayment(int penaltyId, decimal amount, string paymentMethod, string reference, string notes, int receivedByUserId);
    }
}
