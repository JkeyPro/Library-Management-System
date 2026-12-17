using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository repository;

        public CategoryService(ICategoryRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public List<Category> GetAll() { AuthorizationGuard.Require("BOOK_VIEW"); return repository.GetAll(); }

        public List<Category> Search(string term)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            return repository.Search(term.Trim());
        }

        public void Add(Category category)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(category);
            repository.Add(category);
        }

        public void Update(Category category)
        {
            AuthorizationGuard.Require("BOOK_UPDATE");
            Validate(category);
            if (category.CategoryId <= 0) throw new ArgumentException("A valid category ID is required.");
            repository.Update(category);
        }

        public void Deactivate(int categoryId)
        {
            AuthorizationGuard.Require("BOOK_DELETE");
            if (categoryId <= 0) throw new ArgumentException("A valid category ID is required.");
            repository.Deactivate(categoryId);
        }

        private static void Validate(Category category)
        {
            if (category == null) throw new ArgumentNullException("category");
            if (string.IsNullOrWhiteSpace(category.CategoryName)) throw new ArgumentException("Category name is required.");
        }
    }
}
