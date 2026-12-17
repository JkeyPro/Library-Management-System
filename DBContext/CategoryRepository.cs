using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MySqlLibraryContext context;

        public CategoryRepository() : this(new MySqlLibraryContext()) { }

        public CategoryRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<Category> GetAll() { return Query(null, null); }

        public Category GetById(int categoryId)
        {
            List<Category> result = Query("category_id = @category_id", c => c.Parameters.AddWithValue("@category_id", categoryId));
            return result.Count == 0 ? null : result[0];
        }

        public List<Category> Search(string searchTerm)
        {
            const string filter = "(category_name LIKE @search OR description LIKE @search OR status LIKE @search)";
            return Query(filter, c => c.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }

        public void Add(Category category)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "INSERT INTO categories (category_name, description, status) VALUES (@name, @description, @status)";
                AddParameters(command, category);
                connection.Open();
                Execute(command);
            }
        }

        public void Update(Category category)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE categories SET category_name=@name, description=@description, status=@status WHERE category_id=@category_id";
                AddParameters(command, category);
                command.Parameters.AddWithValue("@category_id", category.CategoryId);
                connection.Open();
                if (Execute(command) == 0) throw new InvalidOperationException("The category could not be found in the database.");
            }
        }

        public void Deactivate(int categoryId)
        {
            EnsureNotReferenced(categoryId);
            DeactivateRecord("categories", "category_id", categoryId);
        }

        private void EnsureNotReferenced(int categoryId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM books WHERE category_id=@category_id", connection))
            {
                command.Parameters.AddWithValue("@category_id", categoryId);
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This category is referenced by book records and cannot be deactivated.");
            }
        }

        private List<Category> Query(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = "SELECT category_id, category_name, description, status FROM categories";
            if (!string.IsNullOrWhiteSpace(filter)) sql += " WHERE " + filter;
            sql += " ORDER BY category_name";
            return QueryRecords(sql, addParameters, r => new Category
            {
                CategoryId = Convert.ToInt32(r["category_id"]),
                CategoryName = Convert.ToString(r["category_name"]),
                Description = r["description"] == DBNull.Value ? string.Empty : Convert.ToString(r["description"]),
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

        private static void AddParameters(MySqlCommand command, Category category)
        {
            command.Parameters.AddWithValue("@name", category.CategoryName.Trim());
            command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(category.Description) ? (object)DBNull.Value : category.Description.Trim());
            command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(category.Status) ? "Active" : category.Status.Trim());
        }

        private static int Execute(MySqlCommand command)
        {
            try { return command.ExecuteNonQuery(); }
            catch (MySqlException ex) when (ex.Number == 1062) { throw new InvalidOperationException("This category name already exists.", ex); }
        }

        private void DeactivateRecord(string table, string key, int id)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("UPDATE " + table + " SET status='Inactive' WHERE " + key + "=@id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The category could not be found in the database.");
            }
        }
    }
}
