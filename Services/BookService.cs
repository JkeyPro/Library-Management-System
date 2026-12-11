using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class BookService
    {
        public List<Book> GetAll()
        {
            return TemporaryLibraryData.Books.Select(ToModel).ToList();
        }

        public List<Book> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLower();
            return GetAll().Where(book =>
                (book.ISBN ?? string.Empty).ToLower().Contains(term) ||
                (book.Title ?? string.Empty).ToLower().Contains(term) ||
                (book.Author ?? string.Empty).ToLower().Contains(term) ||
                (book.Publisher ?? string.Empty).ToLower().Contains(term) ||
                (book.Category ?? string.Empty).ToLower().Contains(term)).ToList();
        }

        public void Add(Book book)
        {
            Validate(book);

            if (TemporaryLibraryData.Books.Any(item => string.Equals(item.ISBN, book.ISBN, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A book with this ISBN already exists.");

            TemporaryLibraryData.Books.Add(ToRecord(book));
        }

        public void Update(Book book)
        {
            Validate(book);

            BookRecord existing = TemporaryLibraryData.Books.FirstOrDefault(item => item.ISBN == book.ISBN);
            if (existing == null)
                throw new InvalidOperationException("The book could not be found.");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Publisher = book.Publisher;
            existing.IsBorrowed = book.IsBorrowed;
        }

        public void Update(string existingIsbn, Book book)
        {
            Validate(book);

            BookRecord existing = TemporaryLibraryData.Books.FirstOrDefault(item => item.ISBN == existingIsbn);
            if (existing == null)
                throw new InvalidOperationException("The book could not be found.");

            if (!string.Equals(existingIsbn, book.ISBN, StringComparison.OrdinalIgnoreCase) &&
                TemporaryLibraryData.Books.Any(item => string.Equals(item.ISBN, book.ISBN, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A book with this ISBN already exists.");

            BookRecord replacement = ToRecord(book);
            existing.ISBN = replacement.ISBN;
            existing.Title = replacement.Title;
            existing.Category = replacement.Category;
            existing.Author = replacement.Author;
            existing.Publisher = replacement.Publisher;
            existing.PublicationYear = replacement.PublicationYear;
            existing.Edition = replacement.Edition;
            existing.Description = replacement.Description;
        }

        public void Delete(string isbn)
        {
            BookRecord existing = TemporaryLibraryData.Books.FirstOrDefault(item => item.ISBN == isbn);
            if (existing == null)
                throw new InvalidOperationException("The book could not be found.");

            if (existing.IsBorrowed)
                throw new InvalidOperationException("A borrowed book cannot be deleted.");

            TemporaryLibraryData.Books.Remove(existing);
        }

        private static void Validate(Book book)
        {
            if (book == null)
                throw new ArgumentNullException("book");
            if (string.IsNullOrWhiteSpace(book.ISBN))
                throw new ArgumentException("ISBN is required.");
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Book title is required.");
        }

        private static Book ToModel(BookRecord record)
        {
            return new Book
            {
                ISBN = record.ISBN,
                Title = record.Title,
                Category = record.Category,
                Author = record.Author,
                Publisher = record.Publisher,
                PublicationYear = record.PublicationYear,
                Edition = record.Edition,
                Description = record.Description,
                IsBorrowed = record.IsBorrowed
            };
        }

        private static BookRecord ToRecord(Book book)
        {
            return new BookRecord
            {
                ISBN = book.ISBN.Trim(),
                Title = book.Title.Trim(),
                Category = book.Category,
                Author = book.Author,
                Publisher = book.Publisher,
                PublicationYear = book.PublicationYear,
                Edition = book.Edition,
                Description = book.Description,
                IsBorrowed = book.IsBorrowed
            };
        }
    }
}
