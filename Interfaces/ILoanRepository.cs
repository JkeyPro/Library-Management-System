using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface ILoanRepository
    {
        void Add(Loan loan);
        List<Loan> GetAll();
        Loan GetById(int loanId);
        void ReturnBook(int loanId, System.DateTime returnDate);
    }
}
