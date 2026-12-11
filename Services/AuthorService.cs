using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class AuthorService
    {
        public List<Author> GetAll() { return TemporaryLibraryData.Authors.ToList(); }

        public List<Author> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            term = term.Trim().ToLower();
            return GetAll().Where(x => (x.FullName ?? string.Empty).ToLower().Contains(term) ||
                                       (x.Biography ?? string.Empty).ToLower().Contains(term)).ToList();
        }

        public void Add(Author author)
        {
            Validate(author);
            if (TemporaryLibraryData.Authors.Any(x => x.FullName.Equals(author.FullName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("This author already exists.");
            TemporaryLibraryData.Authors.Add(author);
        }

        public void Update(Author author)
        {
            Validate(author);
            Author existing = TemporaryLibraryData.Authors.FirstOrDefault(x => x.AuthorId == author.AuthorId);
            if (existing == null) throw new InvalidOperationException("The author could not be found.");
            existing.FirstName = author.FirstName; existing.MiddleName = author.MiddleName;
            existing.LastName = author.LastName; existing.Biography = author.Biography;
        }

        public void Delete(int authorId)
        {
            Author existing = TemporaryLibraryData.Authors.FirstOrDefault(x => x.AuthorId == authorId);
            if (existing == null) throw new InvalidOperationException("The author could not be found.");
            TemporaryLibraryData.Authors.Remove(existing);
        }

        private static void Validate(Author author)
        {
            if (author == null) throw new ArgumentNullException("author");
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new ArgumentException("First name and last name are required.");
        }
    }
}
