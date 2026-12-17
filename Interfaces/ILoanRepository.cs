using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface ILoanRepository
    {
        List<Loan> GetAll();
        Loan GetById(int loanId);
        List<Loan> Search(string searchTerm, string status);
        List<BookCopy> GetAvailableCopies(string searchTerm);
        List<Member> GetEligibleMembers(string searchTerm);
        decimal GetUnpaidFineBalance(int memberId);
        void Issue(Loan loan);
        void ReturnBook(int loanId, System.DateTime returnDate, string conditionCode, string notes, int returnedByUserId);
    }
}
