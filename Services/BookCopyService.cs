using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class BookCopyService
    {
        private static readonly HashSet<string> ValidConditions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Good", "Fair", "Damaged", "Lost"
        };

        private static readonly HashSet<string> ValidStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Available", "Borrowed", "Lost", "Maintenance", "Retired"
        };

        private readonly IBookCopyRepository repository;
        private readonly IBookRepository bookRepository;

        public BookCopyService(IBookCopyRepository repository, IBookRepository bookRepository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");
            if (bookRepository == null)
                throw new ArgumentNullException("bookRepository");

            this.repository = repository;
            this.bookRepository = bookRepository;
        }

        public List<BookCopy> GetAll()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return repository.GetAll();
        }

        public BookCopy GetById(int bookCopyId)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (bookCopyId <= 0)
                throw new ArgumentException("A valid book copy ID is required.");

            return repository.GetById(bookCopyId);
        }

        public List<BookCopy> GetByBookId(int bookId)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            return repository.GetByBookId(bookId);
        }

        public List<BookCopy> Search(string searchTerm)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return repository.Search(searchTerm.Trim());
        }

        public BookCopySummary GetSummary(int bookId)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            return repository.GetSummary(bookId);
        }

        public List<Book> GetBookTitles()
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            return bookRepository.GetAll();
        }

        public void Add(BookCopy bookCopy)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(bookCopy);
            repository.Add(bookCopy);
        }

        public int AddCopies(int bookId, int count)
        {
            if (!UserSession.HasPermission("BOOK_CREATE") && !UserSession.HasPermission("BOOK_UPDATE"))
                throw new UnauthorizedAccessException("You are not authorized to add physical book copies.");
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");
            if (count < 1 || count > 1000)
                throw new ArgumentException("The number of copies must be between 1 and 1,000.");

            return repository.AddCopies(bookId, count);
        }

        public void Update(BookCopy bookCopy, int? recordedByUserId)
        {
            AuthorizationGuard.Require("BOOK_UPDATE");
            Validate(bookCopy);
            if (bookCopy.BookCopyId <= 0)
                throw new ArgumentException("A valid book copy ID is required.");

            BookCopy existing = repository.GetById(bookCopy.BookCopyId);
            if (existing == null)
                throw new InvalidOperationException("The book copy could not be found.");

            bool conditionChanged = !string.Equals(existing.ConditionCode, bookCopy.ConditionCode, StringComparison.OrdinalIgnoreCase);
            if (conditionChanged && (!recordedByUserId.HasValue || recordedByUserId.Value <= 0))
                throw new InvalidOperationException("A valid authenticated user is required to record a condition change.");

            repository.Update(bookCopy, recordedByUserId);
        }

        public void Deactivate(int bookCopyId)
        {
            AuthorizationGuard.Require("BOOK_DELETE");
            if (bookCopyId <= 0)
                throw new ArgumentException("A valid book copy ID is required.");

            repository.Deactivate(bookCopyId);
        }

        private static void Validate(BookCopy bookCopy)
        {
            if (bookCopy == null)
                throw new ArgumentNullException("bookCopy");
            if (bookCopy.BookId <= 0)
                throw new ArgumentException("A valid book title is required.");
            if (string.IsNullOrWhiteSpace(bookCopy.AccessionNumber))
                throw new ArgumentException("Accession number is required.");
            if (string.IsNullOrWhiteSpace(bookCopy.ConditionCode) || !ValidConditions.Contains(bookCopy.ConditionCode.Trim()))
                throw new ArgumentException("Condition must be Good, Fair, Damaged, or Lost.");
            if (string.IsNullOrWhiteSpace(bookCopy.AvailabilityStatus) || !ValidStatuses.Contains(bookCopy.AvailabilityStatus.Trim()))
                throw new ArgumentException("Availability status is invalid.");

            string condition = bookCopy.ConditionCode.Trim();
            string status = bookCopy.AvailabilityStatus.Trim();
            bool borrowableCondition = string.Equals(condition, "Good", StringComparison.OrdinalIgnoreCase) || string.Equals(condition, "Fair", StringComparison.OrdinalIgnoreCase);
            if (string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase) && !borrowableCondition)
                throw new ArgumentException("Only Good or Fair copies can be Available.");
            if (string.Equals(status, "Borrowed", StringComparison.OrdinalIgnoreCase) && !borrowableCondition)
                throw new ArgumentException("Only Good or Fair copies can be Borrowed.");
            if (string.Equals(condition, "Damaged", StringComparison.OrdinalIgnoreCase) && !string.Equals(status, "Maintenance", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Damaged copies must be in Maintenance.");
            if (string.Equals(condition, "Lost", StringComparison.OrdinalIgnoreCase) && !string.Equals(status, "Lost", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Lost copies must have Lost availability status.");
        }
    }
}
