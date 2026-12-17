using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookCopyRepository
    {
        List<BookCopy> GetAll();
        BookCopy GetById(int bookCopyId);
        List<BookCopy> GetByBookId(int bookId);
        List<BookCopy> Search(string searchTerm);
        BookCopySummary GetSummary(int bookId);
        void Add(BookCopy bookCopy);
        int AddCopies(int bookId, int count);
        void Update(BookCopy bookCopy, int? recordedByUserId);
        void Deactivate(int bookCopyId);
    }
}
