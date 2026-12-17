using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class BookService
    {
        private readonly IBookRepository repository;

        public BookService(IBookRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            this.repository = repository;
        }

        public Book GetById(int bookId)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            return repository.GetById(bookId);
        }

        public List<Book> GetAll()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return repository.GetAll();
        }

        public List<Book> Search(string searchTerm)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return repository.Search(searchTerm.Trim());
        }

        public void Add(Book book)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(book);
            repository.Add(book);
        }

        public void Add(Book book, int initialCopyCount)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(book);
            if (initialCopyCount < 0 || initialCopyCount > 1000)
                throw new ArgumentException("The number of copies must be between 0 and 1,000.");

            repository.Add(book, initialCopyCount);
        }

        public void Update(Book book)
        {
            AuthorizationGuard.Require("BOOK_UPDATE");
            Validate(book);
            if (book.BookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            repository.Update(book);
        }

        public void Deactivate(int bookId)
        {
            AuthorizationGuard.Require("BOOK_DELETE");
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            repository.Deactivate(bookId);
        }

        public List<Category> GetCategories()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return repository.GetCategories();
        }

        public List<Author> GetAuthors()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return repository.GetAuthors();
        }

        public List<Publisher> GetPublishers()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return repository.GetPublishers();
        }

        private static void Validate(Book book)
        {
            if (book == null)
                throw new ArgumentNullException("book");
            if (string.IsNullOrWhiteSpace(book.ISBN))
                throw new ArgumentException("ISBN is required.");
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Book title is required.");

            if (!string.IsNullOrWhiteSpace(book.PublicationYear))
            {
                int publicationYear;
                if (!int.TryParse(book.PublicationYear.Trim(), out publicationYear) || publicationYear < 1000 || publicationYear > 9999)
                    throw new ArgumentException("Publication year must be a valid four-digit year.");
            }

            if (!book.CategoryId.HasValue || book.CategoryId.Value <= 0)
                throw new ArgumentException("A category is required.");

            List<int> authorIds = book.AuthorIds == null
                ? new List<int>()
                : book.AuthorIds.Where(authorId => authorId > 0).Distinct().ToList();
            if (authorIds.Count == 0 && book.AuthorId.HasValue && book.AuthorId.Value > 0)
                authorIds.Add(book.AuthorId.Value);
            if (authorIds.Count == 0)
                throw new ArgumentException("An author is required.");
        }
    }
}
