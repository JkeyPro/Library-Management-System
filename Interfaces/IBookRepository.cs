using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookRepository
    {
        void Add(Book book);
        List<Book> GetAll();
        Book GetById(int bookId);
        void Update(Book book);
        void Delete(int bookId);
    }
}
