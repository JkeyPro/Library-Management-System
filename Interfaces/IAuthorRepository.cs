using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IAuthorRepository
    {
        List<Author> GetAll();
        Author GetById(int authorId);
        List<Author> Search(string searchTerm);
        int Add(Author author);
        void Update(Author author);
        void Deactivate(int authorId);
    }
}
