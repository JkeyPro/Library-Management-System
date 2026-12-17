using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class BookRepository : IBookRepository
    {
        private readonly MySqlLibraryContext context;

        public BookRepository()
            : this(new MySqlLibraryContext())
        {
        }

        public BookRepository(MySqlLibraryContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            this.context = context;
        }

        public List<Book> GetAll()
        {
            return QueryBooks(null, null);
        }

        public Book GetById(int bookId)
        {
            List<Book> books = QueryBooks("b.book_id = @book_id", command => command.Parameters.AddWithValue("@book_id", bookId));
            return books.Count == 0 ? null : books[0];
        }

        public List<Book> Search(string searchTerm)
        {
            const string filter = @"(
                    b.isbn LIKE @search OR
                    b.title LIKE @search OR
                    c.category_name LIKE @search OR
                    p.publisher_name LIKE @search OR
                    EXISTS (
                        SELECT 1
                        FROM book_authors search_ba
                        INNER JOIN authors search_a ON search_a.author_id = search_ba.author_id
                        WHERE search_ba.book_id = b.book_id
                          AND CONCAT_WS(' ', search_a.first_name, search_a.middle_name, search_a.last_name) LIKE @search
                    ))";

            return QueryBooks(filter, command => command.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }

        public void Add(Book book)
        {
            Add(book, 0);
        }

        public void Add(Book book, int initialCopyCount)
        {
            Validate(book);
            if (initialCopyCount < 0 || initialCopyCount > 1000)
                throw new ArgumentException("The number of copies must be between 0 and 1,000.");

            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                bool sequenceLockAcquired = false;
                try
                {
                    if (initialCopyCount > 0)
                    {
                        using (MySqlCommand lockCommand = new MySqlCommand("SELECT GET_LOCK('bonga_lms.book_copy_number_sequence', 15)", connection))
                        {
                            object lockResult = lockCommand.ExecuteScalar();
                            sequenceLockAcquired = lockResult != null && lockResult != DBNull.Value && Convert.ToInt32(lockResult) == 1;
                        }
                        if (!sequenceLockAcquired)
                            throw new InvalidOperationException("The copy number sequence is busy. Please try again.");
                    }

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int bookId;
                            using (MySqlCommand command = connection.CreateCommand())
                            {
                                command.Transaction = transaction;
                                command.CommandText = @"INSERT INTO books
                                    (category_id, publisher_id, isbn, title, publication_year, edition, description, status)
                                    VALUES (@category_id, @publisher_id, @isbn, @title, @publication_year, @edition, @description, 'Active');
                                    SELECT LAST_INSERT_ID();";
                                AddBookParameters(command, book);
                                bookId = Convert.ToInt32(command.ExecuteScalar());
                            }
                            book.BookId = bookId;

                            AddAuthorLinks(connection, transaction, bookId, GetAuthorIds(book));
                            if (initialCopyCount > 0)
                                AddGeneratedCopies(connection, transaction, bookId, initialCopyCount);
                            ActivityLogRepository.Insert(connection, transaction, UserSession.CurrentUserId, "BOOK_CREATED", "books", bookId.ToString(), "Created book '" + book.Title.Trim() + "' with " + initialCopyCount + " physical cop" + (initialCopyCount == 1 ? "y." : "ies."));
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                finally
                {
                    if (sequenceLockAcquired)
                    {
                        using (MySqlCommand releaseCommand = new MySqlCommand("SELECT RELEASE_LOCK('bonga_lms.book_copy_number_sequence')", connection))
                            releaseCommand.ExecuteScalar();
                    }
                }
            }
        }

        public void Update(Book book)
        {
            Validate(book);
            if (book.BookId <= 0)
                throw new ArgumentException("A valid book ID is required.");

            ExecuteInTransaction((connection, transaction) =>
            {
                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = @"UPDATE books SET
                        category_id = @category_id,
                        publisher_id = @publisher_id,
                        isbn = @isbn,
                        title = @title,
                        publication_year = @publication_year,
                        edition = @edition,
                        description = @description
                        WHERE book_id = @book_id";
                    AddBookParameters(command, book);
                    command.Parameters.AddWithValue("@book_id", book.BookId);
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("The book could not be found in the database.");
                }

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = "DELETE FROM book_authors WHERE book_id = @book_id";
                    command.Parameters.AddWithValue("@book_id", book.BookId);
                    command.ExecuteNonQuery();
                }

                AddAuthorLinks(connection, transaction, book.BookId, GetAuthorIds(book));
                ActivityLogRepository.Insert(connection, transaction, UserSession.CurrentUserId, "BOOK_UPDATED", "books", book.BookId.ToString(), "Updated book '" + book.Title.Trim() + "'.");
            });
        }

        public void Deactivate(int bookId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand command = new MySqlCommand("UPDATE books SET status = 'Inactive' WHERE book_id = @book_id", connection, transaction))
                        { command.Parameters.AddWithValue("@book_id", bookId); if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The book could not be found in the database."); }
                        ActivityLogRepository.Insert(connection, transaction, UserSession.CurrentUserId, "BOOK_DEACTIVATED", "books", bookId.ToString(), "Deactivated book record.");
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        public List<Category> GetCategories()
        {
            return QueryLookup<Category>(
                "SELECT category_id, category_name, description, status FROM categories WHERE status = 'Active' ORDER BY category_name",
                record => new Category
                {
                    CategoryId = Convert.ToInt32(record["category_id"]),
                    CategoryName = Convert.ToString(record["category_name"]),
                    Description = record["description"] == DBNull.Value ? string.Empty : Convert.ToString(record["description"]),
                    Status = Convert.ToString(record["status"])
                });
        }

        public List<Author> GetAuthors()
        {
            return QueryLookup<Author>(
                "SELECT author_id, first_name, middle_name, last_name, biography FROM authors WHERE status = 'Active' ORDER BY last_name, first_name",
                record => new Author
                {
                    AuthorId = Convert.ToInt32(record["author_id"]),
                    FirstName = Convert.ToString(record["first_name"]),
                    MiddleName = record["middle_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["middle_name"]),
                    LastName = Convert.ToString(record["last_name"]),
                    Biography = record["biography"] == DBNull.Value ? string.Empty : Convert.ToString(record["biography"])
                });
        }

        public List<Publisher> GetPublishers()
        {
            return QueryLookup<Publisher>(
                "SELECT publisher_id, publisher_name, contact_person, email, phone, address, website FROM publishers WHERE status = 'Active' ORDER BY publisher_name",
                record => new Publisher
                {
                    PublisherId = Convert.ToInt32(record["publisher_id"]),
                    PublisherName = Convert.ToString(record["publisher_name"]),
                    ContactPerson = record["contact_person"] == DBNull.Value ? string.Empty : Convert.ToString(record["contact_person"]),
                    Email = record["email"] == DBNull.Value ? string.Empty : Convert.ToString(record["email"]),
                    Phone = record["phone"] == DBNull.Value ? string.Empty : Convert.ToString(record["phone"]),
                    Address = record["address"] == DBNull.Value ? string.Empty : Convert.ToString(record["address"]),
                    Website = record["website"] == DBNull.Value ? string.Empty : Convert.ToString(record["website"])
                });
        }

        private List<Book> QueryBooks(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = @"SELECT b.book_id, b.category_id, b.publisher_id, b.isbn, b.title,
                    b.publication_year, b.edition, b.description, b.status,
                    (SELECT COUNT(*) FROM book_copies bc_total WHERE bc_total.book_id = b.book_id) AS total_copies,
                    (SELECT COUNT(*) FROM book_copies bc_available WHERE bc_available.book_id = b.book_id AND bc_available.availability_status = 'Available') AS available_copies,
                    (SELECT COUNT(*) FROM book_copies bc_borrowed WHERE bc_borrowed.book_id = b.book_id AND bc_borrowed.availability_status = 'Borrowed') AS borrowed_copies,
                    (SELECT COUNT(*) FROM book_copies bc_damaged WHERE bc_damaged.book_id = b.book_id AND (bc_damaged.condition_code = 'Damaged' OR bc_damaged.availability_status = 'Maintenance')) AS damaged_copies,
                    (SELECT COUNT(*) FROM book_copies bc_lost WHERE bc_lost.book_id = b.book_id AND (bc_lost.condition_code = 'Lost' OR bc_lost.availability_status = 'Lost')) AS lost_copies,
                    c.category_name,
                    p.publisher_name,
                    MIN(a.author_id) AS author_id,
                    GROUP_CONCAT(DISTINCT a.author_id ORDER BY ba.author_order SEPARATOR ',') AS author_ids,
                    GROUP_CONCAT(DISTINCT CONCAT_WS(' ', a.first_name, a.middle_name, a.last_name)
                        ORDER BY ba.author_order SEPARATOR ', ') AS author_name
                FROM books b
                INNER JOIN categories c ON c.category_id = b.category_id
                LEFT JOIN publishers p ON p.publisher_id = b.publisher_id
                LEFT JOIN book_authors ba ON ba.book_id = b.book_id
                LEFT JOIN authors a ON a.author_id = ba.author_id";

            if (!string.IsNullOrWhiteSpace(filter))
                sql += " WHERE " + filter;

            sql += @" GROUP BY b.book_id, b.category_id, b.publisher_id, b.isbn, b.title,
                    b.publication_year, b.edition, b.description, b.status,
                    c.category_name, p.publisher_name
                ORDER BY b.book_id";

            List<Book> books = new List<Book>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                if (addParameters != null)
                    addParameters(command);

                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        books.Add(MapBook(reader));
                }
            }

            return books;
        }

        private List<T> QueryLookup<T>(string sql, Func<IDataRecord, T> map)
        {
            List<T> records = new List<T>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        records.Add(map(reader));
                }
            }

            return records;
        }

        private void ExecuteInTransaction(Action<MySqlConnection, MySqlTransaction> operation)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        operation(connection, transaction);
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void AddBookParameters(MySqlCommand command, Book book)
        {
            int publicationYear;
            object publicationYearValue = DBNull.Value;
            if (int.TryParse(book.PublicationYear, out publicationYear))
                publicationYearValue = publicationYear;

            command.Parameters.AddWithValue("@category_id", book.CategoryId.Value);
            command.Parameters.AddWithValue("@publisher_id", (object)book.PublisherId ?? DBNull.Value);
            command.Parameters.AddWithValue("@isbn", book.ISBN.Trim());
            command.Parameters.AddWithValue("@title", book.Title.Trim());
            command.Parameters.AddWithValue("@publication_year", publicationYearValue);
            command.Parameters.AddWithValue("@edition", string.IsNullOrWhiteSpace(book.Edition) ? (object)DBNull.Value : book.Edition.Trim());
            command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(book.Description) ? (object)DBNull.Value : book.Description.Trim());
        }

        private static void AddAuthorLinks(MySqlConnection connection, MySqlTransaction transaction, int bookId, List<int> authorIds)
        {
            for (int index = 0; index < authorIds.Count; index++)
            {
                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = "INSERT INTO book_authors (book_id, author_id, author_order) VALUES (@book_id, @author_id, @author_order)";
                    command.Parameters.AddWithValue("@book_id", bookId);
                    command.Parameters.AddWithValue("@author_id", authorIds[index]);
                    command.Parameters.AddWithValue("@author_order", index + 1);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void AddGeneratedCopies(MySqlConnection connection, MySqlTransaction transaction, int bookId, int count)
        {
            int nextNumber;
            using (MySqlCommand nextCommand = new MySqlCommand(@"SELECT COALESCE(MAX(CAST(SUBSTRING(accession_number, 6) AS UNSIGNED)), 0)
                    FROM book_copies
                    WHERE accession_number REGEXP '^COPY-[0-9]+$'", connection, transaction))
            {
                nextNumber = Convert.ToInt32(nextCommand.ExecuteScalar()) + 1;
            }

            for (int index = 0; index < count; index++)
            {
                using (MySqlCommand copyCommand = new MySqlCommand(@"INSERT INTO book_copies
                        (book_id, accession_number, condition_code, availability_status, acquisition_date)
                        VALUES (@book_id, @accession_number, 'Good', 'Available', CURRENT_DATE())", connection, transaction))
                {
                    copyCommand.Parameters.AddWithValue("@book_id", bookId);
                    copyCommand.Parameters.AddWithValue("@accession_number", string.Format(System.Globalization.CultureInfo.InvariantCulture, "COPY-{0:000}", nextNumber + index));
                    copyCommand.ExecuteNonQuery();
                }
            }
        }

        private static List<int> GetAuthorIds(Book book)
        {
            List<int> authorIds = book.AuthorIds == null
                ? new List<int>()
                : book.AuthorIds.Where(authorId => authorId > 0).Distinct().ToList();
            if (authorIds.Count == 0 && book.AuthorId.HasValue && book.AuthorId.Value > 0)
                authorIds.Add(book.AuthorId.Value);
            if (authorIds.Count == 0)
                throw new ArgumentException("At least one author is required.");
            return authorIds;
        }

        private static Book MapBook(IDataRecord record)
        {
            Book book = new Book
            {
                BookId = Convert.ToInt32(record["book_id"]),
                CategoryId = Convert.ToInt32(record["category_id"]),
                AuthorId = record["author_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["author_id"]),
                PublisherId = record["publisher_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["publisher_id"]),
                ISBN = Convert.ToString(record["isbn"]),
                Title = Convert.ToString(record["title"]),
                Category = Convert.ToString(record["category_name"]),
                Author = record["author_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["author_name"]),
                Publisher = record["publisher_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["publisher_name"]),
                PublicationYear = record["publication_year"] == DBNull.Value ? string.Empty : Convert.ToString(record["publication_year"]),
                Edition = record["edition"] == DBNull.Value ? string.Empty : Convert.ToString(record["edition"]),
                Description = record["description"] == DBNull.Value ? string.Empty : Convert.ToString(record["description"]),
                Status = Convert.ToString(record["status"]),
                TotalCopies = Convert.ToInt32(record["total_copies"]),
                AvailableCopies = Convert.ToInt32(record["available_copies"]),
                BorrowedCopies = Convert.ToInt32(record["borrowed_copies"]),
                DamagedCopies = Convert.ToInt32(record["damaged_copies"]),
                LostCopies = Convert.ToInt32(record["lost_copies"])
            };
            book.IsBorrowed = book.BorrowedCopies > 0;
            string authorIds = record["author_ids"] == DBNull.Value ? string.Empty : Convert.ToString(record["author_ids"]);
            book.AuthorIds = authorIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(authorId => Convert.ToInt32(authorId))
                .ToList();
            return book;
        }

        private static void Validate(Book book)
        {
            if (book == null) throw new ArgumentNullException("book");
            if (string.IsNullOrWhiteSpace(book.ISBN)) throw new ArgumentException("ISBN is required by the database schema.");
            if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Book title is required.");
            if (!book.CategoryId.HasValue) throw new ArgumentException("Category is required.");
            if ((book.AuthorIds == null || book.AuthorIds.Count == 0) && !book.AuthorId.HasValue)
                throw new ArgumentException("Author is required.");
        }
    }
}
