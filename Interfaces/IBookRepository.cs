using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book GetById(int bookId);
        List<Book> Search(string searchTerm);
        void Add(Book book);
        void Add(Book book, int initialCopyCount);
        void Update(Book book);
        void Deactivate(int bookId);
        List<Category> GetCategories();
        List<Author> GetAuthors();
        List<Publisher> GetPublishers();
    }
}
