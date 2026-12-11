using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class BookRepository : IBookRepository
    {
        private readonly MySqlLibraryContext context;

        public BookRepository()
        {
            context = new MySqlLibraryContext();
        }

        public void Add(Book book)
        {
            Validate(book);
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO books
                    (isbn, title, category_id, author_id, publisher_id, publication_year, edition, description, is_borrowed)
                    VALUES (@isbn, @title, @category_id, @author_id, @publisher_id, @publication_year, @edition, @description, @is_borrowed)";
                AddParameters(command, book);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Book> GetAll()
        {
            List<Book> books = new List<Book>();
            const string sql = @"SELECT b.book_id, b.isbn, b.title, b.category_id, b.author_id, b.publisher_id,
                    b.publication_year, b.edition, b.description, b.is_borrowed,
                    c.category_name, CONCAT(a.first_name, ' ', a.last_name) AS author_name, p.publisher_name
                    FROM books b
                    LEFT JOIN categories c ON c.category_id = b.category_id
                    LEFT JOIN authors a ON a.author_id = b.author_id
                    LEFT JOIN publishers p ON p.publisher_id = b.publisher_id
                    ORDER BY b.book_id";

            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        books.Add(Map(reader));
                }
            }
            return books;
        }

        public Book GetById(int bookId)
        {
            foreach (Book book in GetAll())
            {
                if (book.BookId == bookId)
                    return book;
            }
            return null;
        }

        public void Update(Book book)
        {
            Validate(book);
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"UPDATE books SET isbn=@isbn, title=@title, category_id=@category_id,
                    author_id=@author_id, publisher_id=@publisher_id, publication_year=@publication_year,
                    edition=@edition, description=@description, is_borrowed=@is_borrowed WHERE book_id=@book_id";
                AddParameters(command, book);
                command.Parameters.AddWithValue("@book_id", book.BookId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("The book could not be found in the database.");
            }
        }

        public void Delete(int bookId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("DELETE FROM books WHERE book_id=@book_id", connection))
            {
                command.Parameters.AddWithValue("@book_id", bookId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("The book could not be found in the database.");
            }
        }

        private static void AddParameters(MySqlCommand command, Book book)
        {
            command.Parameters.AddWithValue("@isbn", book.ISBN);
            command.Parameters.AddWithValue("@title", book.Title);
            command.Parameters.AddWithValue("@category_id", (object)book.CategoryId ?? DBNull.Value);
            command.Parameters.AddWithValue("@author_id", (object)book.AuthorId ?? DBNull.Value);
            command.Parameters.AddWithValue("@publisher_id", (object)book.PublisherId ?? DBNull.Value);
            command.Parameters.AddWithValue("@publication_year", (object)book.PublicationYear ?? DBNull.Value);
            command.Parameters.AddWithValue("@edition", (object)book.Edition ?? DBNull.Value);
            command.Parameters.AddWithValue("@description", (object)book.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@is_borrowed", book.IsBorrowed);
        }

        private static Book Map(IDataRecord record)
        {
            return new Book
            {
                BookId = Convert.ToInt32(record["book_id"]),
                ISBN = Convert.ToString(record["isbn"]),
                Title = Convert.ToString(record["title"]),
                CategoryId = record["category_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["category_id"]),
                AuthorId = record["author_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["author_id"]),
                PublisherId = record["publisher_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["publisher_id"]),
                Category = record["category_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["category_name"]),
                Author = record["author_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["author_name"]),
                Publisher = record["publisher_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["publisher_name"]),
                PublicationYear = record["publication_year"] == DBNull.Value ? string.Empty : Convert.ToString(record["publication_year"]),
                Edition = record["edition"] == DBNull.Value ? string.Empty : Convert.ToString(record["edition"]),
                Description = record["description"] == DBNull.Value ? string.Empty : Convert.ToString(record["description"]),
                IsBorrowed = Convert.ToBoolean(record["is_borrowed"])
            };
        }

        private static void Validate(Book book)
        {
            if (book == null) throw new ArgumentNullException("book");
            if (string.IsNullOrWhiteSpace(book.ISBN)) throw new ArgumentException("ISBN is required.");
            if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Book title is required.");
        }
    }
}
