using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class CategoryService
    {
        public List<Category> GetAll() { return TemporaryLibraryData.Categories.ToList(); }

        public List<Category> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            term = term.Trim().ToLower();
            return GetAll().Where(x => (x.CategoryName ?? string.Empty).ToLower().Contains(term) ||
                                       (x.Description ?? string.Empty).ToLower().Contains(term)).ToList();
        }

        public void Add(Category category)
        {
            Validate(category);
            if (TemporaryLibraryData.Categories.Any(x => x.CategoryName.Equals(category.CategoryName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("This category already exists.");
            TemporaryLibraryData.Categories.Add(category);
        }

        public void Update(Category category)
        {
            Validate(category);
            Category existing = TemporaryLibraryData.Categories.FirstOrDefault(x => x.CategoryId == category.CategoryId);
            if (existing == null) throw new InvalidOperationException("The category could not be found.");
            existing.CategoryName = category.CategoryName; existing.Description = category.Description; existing.Status = category.Status;
        }

        public void Delete(int categoryId)
        {
            Category existing = TemporaryLibraryData.Categories.FirstOrDefault(x => x.CategoryId == categoryId);
            if (existing == null) throw new InvalidOperationException("The category could not be found.");
            TemporaryLibraryData.Categories.Remove(existing);
        }

        private static void Validate(Category category)
        {
            if (category == null) throw new ArgumentNullException("category");
            if (string.IsNullOrWhiteSpace(category.CategoryName)) throw new ArgumentException("Category name is required.");
        }
    }
}
