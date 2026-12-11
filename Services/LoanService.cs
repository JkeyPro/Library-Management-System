using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class LoanService
    {
        public List<Loan> GetAll()
        {
            return TemporaryLibraryData.Loans.Select(x => new Loan
            {
                LoanId = x.LoanId,
                BookId = TemporaryLibraryData.Books.IndexOf(x.Book) + 1,
                MemberId = TemporaryLibraryData.Members.IndexOf(x.Member) + 1,
                BorrowDate = x.BorrowDate,
                DueDate = x.DueDate,
                ReturnDate = x.ReturnDate
            }).ToList();
        }

        public void Borrow(string isbn, string memberNumber, DateTime dueDate)
        {
            BookRecord book = TemporaryLibraryData.Books.FirstOrDefault(x => x.ISBN == isbn);
            MemberRecord member = TemporaryLibraryData.Members.FirstOrDefault(x => x.MemberNumber == memberNumber);
            if (book == null) throw new InvalidOperationException("The book could not be found.");
            if (member == null) throw new InvalidOperationException("The member could not be found.");
            if (member.Status != "Active") throw new InvalidOperationException("Only active members can borrow books.");
            if (book.IsBorrowed) throw new InvalidOperationException("This book is already borrowed.");
            if (dueDate.Date < DateTime.Today) throw new ArgumentException("The due date cannot be in the past.");

            book.IsBorrowed = true;
            TemporaryLibraryData.Loans.Add(new LoanRecord
            {
                LoanId = TemporaryLibraryData.NextLoanId(), Book = book, Member = member,
                BorrowDate = DateTime.Today, DueDate = dueDate.Date
            });
        }

        public void Return(int loanId)
        {
            LoanRecord loan = TemporaryLibraryData.Loans.FirstOrDefault(x => x.LoanId == loanId);
            if (loan == null) throw new InvalidOperationException("The loan could not be found.");
            if (loan.ReturnDate.HasValue) throw new InvalidOperationException("This loan has already been returned.");
            loan.ReturnDate = DateTime.Today;
            loan.Book.IsBorrowed = false;
        }
    }
}
