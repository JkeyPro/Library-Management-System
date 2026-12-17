using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category GetById(int categoryId);
        List<Category> Search(string searchTerm);
        void Add(Category category);
        void Update(Category category);
        void Deactivate(int categoryId);
    }
}
