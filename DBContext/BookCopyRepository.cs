using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly MySqlLibraryContext context;

        public BookCopyRepository()
            : this(new MySqlLibraryContext())
        {
        }

        public BookCopyRepository(MySqlLibraryContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            this.context = context;
        }

        public List<BookCopy> GetAll()
        {
            return QueryCopies(null, null);
        }

        public BookCopy GetById(int bookCopyId)
        {
            List<BookCopy> copies = QueryCopies("bc.book_copy_id = @book_copy_id", command => command.Parameters.AddWithValue("@book_copy_id", bookCopyId));
            return copies.Count == 0 ? null : copies[0];
        }

        public List<BookCopy> GetByBookId(int bookId)
        {
            return QueryCopies("bc.book_id = @book_id", command => command.Parameters.AddWithValue("@book_id", bookId));
        }

        public List<BookCopy> Search(string searchTerm)
        {
            const string filter = @"(
                bc.accession_number LIKE @search OR
                b.title LIKE @search OR
                bc.condition_code LIKE @search OR
                bc.availability_status LIKE @search OR
                bc.shelf_location LIKE @search)";

            return QueryCopies(filter, command => command.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }

        public BookCopySummary GetSummary(int bookId)
        {
            const string sql = @"SELECT
                    COUNT(*) AS total_copies,
                    COALESCE(SUM(CASE WHEN availability_status = 'Available' THEN 1 ELSE 0 END), 0) AS available_copies,
                    COALESCE(SUM(CASE WHEN availability_status = 'Borrowed' THEN 1 ELSE 0 END), 0) AS borrowed_copies,
                    COALESCE(SUM(CASE WHEN condition_code = 'Damaged' OR availability_status = 'Maintenance' THEN 1 ELSE 0 END), 0) AS damaged_copies,
                    COALESCE(SUM(CASE WHEN condition_code = 'Lost' OR availability_status = 'Lost' THEN 1 ELSE 0 END), 0) AS lost_copies
                FROM book_copies
                WHERE book_id = @book_id";

            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@book_id", bookId);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookCopySummary
                        {
                            TotalCopies = Convert.ToInt32(reader["total_copies"]),
                            AvailableCopies = Convert.ToInt32(reader["available_copies"]),
                            BorrowedCopies = Convert.ToInt32(reader["borrowed_copies"]),
                            DamagedCopies = Convert.ToInt32(reader["damaged_copies"]),
                            LostCopies = Convert.ToInt32(reader["lost_copies"])
                        };
                    }
                }
            }

            return new BookCopySummary();
        }

        public void Add(BookCopy bookCopy)
        {
            Validate(bookCopy);

            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO book_copies
                    (book_id, accession_number, condition_code, availability_status,
                     acquisition_date, shelf_location, notes)
                    VALUES (@book_id, @accession_number, @condition_code, @availability_status,
                            @acquisition_date, @shelf_location, @notes)";
                AddParameters(command, bookCopy);
                connection.Open();
                ExecuteWithDuplicateHandling(command);
            }
        }

        public int AddCopies(int bookId, int count)
        {
            if (bookId <= 0)
                throw new ArgumentException("A valid book ID is required.");
            if (count < 1 || count > 1000)
                throw new ArgumentException("The number of copies must be between 1 and 1,000.");

            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                bool sequenceLockAcquired = false;
                try
                {
                    using (MySqlCommand lockCommand = new MySqlCommand("SELECT GET_LOCK('bonga_lms.book_copy_number_sequence', 15)", connection))
                    {
                        object lockResult = lockCommand.ExecuteScalar();
                        sequenceLockAcquired = lockResult != null && lockResult != DBNull.Value && Convert.ToInt32(lockResult) == 1;
                    }
                    if (!sequenceLockAcquired)
                        throw new InvalidOperationException("The copy number sequence is busy. Please try again.");

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            using (MySqlCommand bookCommand = new MySqlCommand("SELECT status FROM books WHERE book_id = @book_id FOR UPDATE", connection, transaction))
                            {
                                bookCommand.Parameters.AddWithValue("@book_id", bookId);
                                object bookStatus = bookCommand.ExecuteScalar();
                                if (bookStatus == null || bookStatus == DBNull.Value)
                                    throw new InvalidOperationException("The selected book could not be found.");
                                if (!string.Equals(Convert.ToString(bookStatus), "Active", StringComparison.OrdinalIgnoreCase))
                                    throw new InvalidOperationException("Physical copies can only be added to an active book title.");
                            }

                            int nextNumber;
                            using (MySqlCommand nextCommand = new MySqlCommand(@"SELECT COALESCE(MAX(CAST(SUBSTRING(accession_number, 6) AS UNSIGNED)), 0)
                                    FROM book_copies
                                    WHERE accession_number REGEXP '^COPY-[0-9]+$'", connection, transaction))
                            {
                                nextNumber = Convert.ToInt32(nextCommand.ExecuteScalar()) + 1;
                            }

                            for (int index = 0; index < count; index++)
                            {
                                using (MySqlCommand insert = new MySqlCommand(@"INSERT INTO book_copies
                                        (book_id, accession_number, condition_code, availability_status, acquisition_date)
                                        VALUES (@book_id, @accession_number, 'Good', 'Available', CURRENT_DATE())", connection, transaction))
                                {
                                    insert.Parameters.AddWithValue("@book_id", bookId);
                                    insert.Parameters.AddWithValue("@accession_number", string.Format(CultureInfo.InvariantCulture, "COPY-{0:000}", nextNumber + index));
                                    insert.ExecuteNonQuery();
                                }
                            }

                            ActivityLogRepository.Insert(connection, transaction, UserSession.CurrentUserId, "BOOK_COPIES_CREATED", "books", bookId.ToString(CultureInfo.InvariantCulture), "Added " + count.ToString(CultureInfo.InvariantCulture) + " physical book cop" + (count == 1 ? "y." : "ies."));
                            transaction.Commit();
                            return count;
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

        public void Update(BookCopy bookCopy, int? recordedByUserId)
        {
            Validate(bookCopy);

            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string previousCondition;
                        string previousAvailability;
                        int previousBookId;
                        string previousAccessionNumber;
                        using (MySqlCommand conditionCommand = connection.CreateCommand())
                        {
                            conditionCommand.Transaction = transaction;
                            conditionCommand.CommandText = "SELECT book_id, accession_number, condition_code, availability_status FROM book_copies WHERE book_copy_id = @book_copy_id FOR UPDATE";
                            conditionCommand.Parameters.AddWithValue("@book_copy_id", bookCopy.BookCopyId);
                            using (MySqlDataReader reader = conditionCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("The book copy could not be found in the database.");
                                previousBookId = Convert.ToInt32(reader["book_id"]);
                                previousAccessionNumber = Convert.ToString(reader["accession_number"]);
                                previousCondition = Convert.ToString(reader["condition_code"]);
                                previousAvailability = Convert.ToString(reader["availability_status"]);
                            }
                            if (string.IsNullOrWhiteSpace(previousCondition))
                                throw new InvalidOperationException("The book copy could not be found in the database.");
                            if (previousBookId != bookCopy.BookId)
                                throw new InvalidOperationException("A physical copy cannot be reassigned to another book title.");
                            if (!string.Equals(previousAccessionNumber, bookCopy.AccessionNumber, StringComparison.OrdinalIgnoreCase))
                                throw new InvalidOperationException("A physical copy number cannot be changed after it is generated.");
                            if (string.Equals(previousAvailability, "Borrowed", StringComparison.OrdinalIgnoreCase) && !string.Equals(bookCopy.AvailabilityStatus, "Borrowed", StringComparison.OrdinalIgnoreCase))
                                throw new InvalidOperationException("A borrowed copy's availability can only be changed by processing its return.");
                            if (!string.Equals(previousAvailability, "Borrowed", StringComparison.OrdinalIgnoreCase) && string.Equals(bookCopy.AvailabilityStatus, "Borrowed", StringComparison.OrdinalIgnoreCase))
                                throw new InvalidOperationException("A copy can only become Borrowed through the borrowing workflow.");
                        }

                        using (MySqlCommand command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = @"UPDATE book_copies SET
                                book_id = @book_id,
                                accession_number = @accession_number,
                                condition_code = @condition_code,
                                availability_status = @availability_status,
                                acquisition_date = @acquisition_date,
                                shelf_location = @shelf_location,
                                notes = @notes
                                WHERE book_copy_id = @book_copy_id";
                            AddParameters(command, bookCopy);
                            command.Parameters.AddWithValue("@book_copy_id", bookCopy.BookCopyId);
                            ExecuteWithDuplicateHandling(command);
                        }

                        if (!string.Equals(previousCondition, bookCopy.ConditionCode, StringComparison.OrdinalIgnoreCase))
                        {
                            if (!recordedByUserId.HasValue || recordedByUserId.Value <= 0)
                                throw new InvalidOperationException("A valid authenticated user is required to record a condition change.");

                            using (MySqlCommand historyCommand = connection.CreateCommand())
                            {
                                historyCommand.Transaction = transaction;
                                historyCommand.CommandText = @"INSERT INTO book_condition_history
                                    (book_copy_id, condition_code, recorded_by_user_id, notes)
                                    VALUES (@book_copy_id, @condition_code, @recorded_by_user_id, @notes)";
                                historyCommand.Parameters.AddWithValue("@book_copy_id", bookCopy.BookCopyId);
                                historyCommand.Parameters.AddWithValue("@condition_code", bookCopy.ConditionCode.Trim());
                                historyCommand.Parameters.AddWithValue("@recorded_by_user_id", recordedByUserId.Value);
                                historyCommand.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(bookCopy.Notes) ? (object)DBNull.Value : bookCopy.Notes.Trim());
                                historyCommand.ExecuteNonQuery();
                            }
                        }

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

        public void Deactivate(int bookCopyId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"UPDATE book_copies bc
                        SET bc.availability_status = 'Retired'
                        WHERE bc.book_copy_id = @book_copy_id
                          AND bc.availability_status <> 'Borrowed'";
                    command.Parameters.AddWithValue("@book_copy_id", bookCopyId);
                    if (command.ExecuteNonQuery() == 0)
                    {
                        BookCopy existing = GetById(bookCopyId);
                        if (existing == null)
                            throw new InvalidOperationException("The book copy could not be found in the database.");
                        if (string.Equals(existing.AvailabilityStatus, "Borrowed", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("A borrowed book copy cannot be retired.");
                        throw new InvalidOperationException("The book copy could not be retired.");
                    }
                }
            }
        }

        private List<BookCopy> QueryCopies(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = @"SELECT bc.book_copy_id, bc.book_id, b.title AS book_title,
                    bc.accession_number, bc.condition_code, bc.availability_status,
                    bc.acquisition_date, bc.shelf_location, bc.notes
                FROM book_copies bc
                INNER JOIN books b ON b.book_id = bc.book_id";

            if (!string.IsNullOrWhiteSpace(filter))
                sql += " WHERE " + filter;

            sql += " ORDER BY b.title, bc.accession_number";

            List<BookCopy> copies = new List<BookCopy>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                if (addParameters != null)
                    addParameters(command);

                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        copies.Add(Map(reader));
                }
            }

            return copies;
        }

        private static void AddParameters(MySqlCommand command, BookCopy bookCopy)
        {
            command.Parameters.AddWithValue("@book_id", bookCopy.BookId);
            command.Parameters.AddWithValue("@accession_number", bookCopy.AccessionNumber.Trim());
            command.Parameters.AddWithValue("@condition_code", bookCopy.ConditionCode.Trim());
            command.Parameters.AddWithValue("@availability_status", bookCopy.AvailabilityStatus.Trim());
            command.Parameters.AddWithValue("@acquisition_date", bookCopy.AcquisitionDate.HasValue ? (object)bookCopy.AcquisitionDate.Value.Date : DBNull.Value);
            command.Parameters.AddWithValue("@shelf_location", string.IsNullOrWhiteSpace(bookCopy.ShelfLocation) ? (object)DBNull.Value : bookCopy.ShelfLocation.Trim());
            command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(bookCopy.Notes) ? (object)DBNull.Value : bookCopy.Notes.Trim());
        }

        private static BookCopy Map(IDataRecord record)
        {
            return new BookCopy
            {
                BookCopyId = Convert.ToInt32(record["book_copy_id"]),
                BookId = Convert.ToInt32(record["book_id"]),
                BookTitle = Convert.ToString(record["book_title"]),
                AccessionNumber = Convert.ToString(record["accession_number"]),
                ConditionCode = Convert.ToString(record["condition_code"]),
                AvailabilityStatus = Convert.ToString(record["availability_status"]),
                AcquisitionDate = record["acquisition_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(record["acquisition_date"]),
                ShelfLocation = record["shelf_location"] == DBNull.Value ? string.Empty : Convert.ToString(record["shelf_location"]),
                Notes = record["notes"] == DBNull.Value ? string.Empty : Convert.ToString(record["notes"])
            };
        }

        private static void ExecuteWithDuplicateHandling(MySqlCommand command)
        {
            try
            {
                if (command.ExecuteNonQuery() == 0 && command.CommandText.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The book copy could not be found in the database.");
            }
            catch (MySqlException exception) when (exception.Number == 1062)
            {
                throw new InvalidOperationException("The accession number already exists.", exception);
            }
        }

        private static void Validate(BookCopy bookCopy)
        {
            if (bookCopy == null) throw new ArgumentNullException("bookCopy");
            if (bookCopy.BookId <= 0) throw new ArgumentException("A valid book title is required.");
            if (string.IsNullOrWhiteSpace(bookCopy.AccessionNumber)) throw new ArgumentException("Accession number is required.");
            if (string.IsNullOrWhiteSpace(bookCopy.ConditionCode)) throw new ArgumentException("Condition is required.");
            if (string.IsNullOrWhiteSpace(bookCopy.AvailabilityStatus)) throw new ArgumentException("Availability status is required.");
        }
    }
}
