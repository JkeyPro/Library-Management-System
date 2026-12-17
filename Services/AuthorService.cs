using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class AuthorService
    {
        private readonly IAuthorRepository repository;

        public AuthorService(IAuthorRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public List<Author> GetAll() { AuthorizationGuard.Require("BOOK_VIEW"); return repository.GetAll(); }

        public List<Author> Search(string term)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            return repository.Search(term.Trim());
        }

        public int Add(Author author)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(author);
            return repository.Add(author);
        }

        public void Update(Author author)
        {
            AuthorizationGuard.Require("BOOK_UPDATE");
            Validate(author);
            if (author.AuthorId <= 0) throw new ArgumentException("A valid author ID is required.");
            repository.Update(author);
        }

        public void Deactivate(int authorId)
        {
            AuthorizationGuard.Require("BOOK_DELETE");
            if (authorId <= 0) throw new ArgumentException("A valid author ID is required.");
            repository.Deactivate(authorId);
        }

        private static void Validate(Author author)
        {
            if (author == null) throw new ArgumentNullException("author");
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new ArgumentException("First name and last name are required.");
        }
    }
}
