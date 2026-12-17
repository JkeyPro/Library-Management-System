using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly MySqlLibraryContext context;
        public AuthorRepository() : this(new MySqlLibraryContext()) { }
        public AuthorRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<Author> GetAll() { return Query(null, null); }
        public Author GetById(int authorId)
        {
            List<Author> result = Query("author_id=@author_id", c => c.Parameters.AddWithValue("@author_id", authorId));
            return result.Count == 0 ? null : result[0];
        }
        public List<Author> Search(string searchTerm)
        {
            const string filter = "(first_name LIKE @search OR middle_name LIKE @search OR last_name LIKE @search OR biography LIKE @search OR status LIKE @search)";
            return Query(filter, c => c.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }
        public int Add(Author author)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "INSERT INTO authors (first_name, middle_name, last_name, biography, status) VALUES (@first_name, @middle_name, @last_name, @biography, @status); SELECT LAST_INSERT_ID();";
                AddParameters(command, author);
                connection.Open();
                try { return Convert.ToInt32(command.ExecuteScalar()); }
                catch (MySqlException ex) when (ex.Number == 1062) { throw new InvalidOperationException("This author record conflicts with an existing database record.", ex); }
            }
        }
        public void Update(Author author)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE authors SET first_name=@first_name, middle_name=@middle_name, last_name=@last_name, biography=@biography, status=@status WHERE author_id=@author_id";
                AddParameters(command, author);
                command.Parameters.AddWithValue("@author_id", author.AuthorId);
                connection.Open();
                if (Execute(command) == 0) throw new InvalidOperationException("The author could not be found in the database.");
            }
        }
        public void Deactivate(int authorId)
        {
            EnsureNotReferenced(authorId);
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("UPDATE authors SET status='Inactive' WHERE author_id=@id", connection))
            {
                command.Parameters.AddWithValue("@id", authorId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The author could not be found in the database.");
            }
        }

        private void EnsureNotReferenced(int authorId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM book_authors WHERE author_id=@author_id", connection))
            {
                command.Parameters.AddWithValue("@author_id", authorId);
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This author is referenced by book records and cannot be deactivated.");
            }
        }

        private List<Author> Query(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = "SELECT author_id, first_name, middle_name, last_name, biography, status FROM authors";
            if (!string.IsNullOrWhiteSpace(filter)) sql += " WHERE " + filter;
            sql += " ORDER BY last_name, first_name";
            return QueryRecords(sql, addParameters, r => new Author
            {
                AuthorId = Convert.ToInt32(r["author_id"]),
                FirstName = Convert.ToString(r["first_name"]),
                MiddleName = r["middle_name"] == DBNull.Value ? string.Empty : Convert.ToString(r["middle_name"]),
                LastName = Convert.ToString(r["last_name"]),
                Biography = r["biography"] == DBNull.Value ? string.Empty : Convert.ToString(r["biography"]),
                Status = Convert.ToString(r["status"])
            });
        }

        private List<T> QueryRecords<T>(string sql, Action<MySqlCommand> addParameters, Func<IDataRecord, T> map)
        {
            List<T> records = new List<T>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                if (addParameters != null) addParameters(command);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) records.Add(map(reader));
            }
            return records;
        }

        private static void AddParameters(MySqlCommand command, Author author)
        {
            command.Parameters.AddWithValue("@first_name", author.FirstName.Trim());
            command.Parameters.AddWithValue("@middle_name", string.IsNullOrWhiteSpace(author.MiddleName) ? (object)DBNull.Value : author.MiddleName.Trim());
            command.Parameters.AddWithValue("@last_name", author.LastName.Trim());
            command.Parameters.AddWithValue("@biography", string.IsNullOrWhiteSpace(author.Biography) ? (object)DBNull.Value : author.Biography.Trim());
            command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(author.Status) ? "Active" : author.Status.Trim());
        }

        private static int Execute(MySqlCommand command)
        {
            try { return command.ExecuteNonQuery(); }
            catch (MySqlException ex) when (ex.Number == 1062) { throw new InvalidOperationException("This author record conflicts with an existing database record.", ex); }
        }
    }
}
