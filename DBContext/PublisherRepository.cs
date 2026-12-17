using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly MySqlLibraryContext context;
        public PublisherRepository() : this(new MySqlLibraryContext()) { }
        public PublisherRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<Publisher> GetAll() { return Query(null, null); }
        public Publisher GetById(int publisherId)
        {
            List<Publisher> result = Query("publisher_id=@publisher_id", c => c.Parameters.AddWithValue("@publisher_id", publisherId));
            return result.Count == 0 ? null : result[0];
        }
        public List<Publisher> Search(string searchTerm)
        {
            const string filter = "(publisher_name LIKE @search OR contact_person LIKE @search OR email LIKE @search OR phone LIKE @search OR address LIKE @search OR website LIKE @search OR status LIKE @search)";
            return Query(filter, c => c.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }
        public int Add(Publisher publisher)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO publishers
                    (publisher_name, contact_person, email, phone, address, website, status)
                    VALUES (@publisher_name, @contact_person, @email, @phone, @address, @website, 'Active');
                    SELECT LAST_INSERT_ID();";
                AddParameters(command, publisher);
                connection.Open();
                try { return Convert.ToInt32(command.ExecuteScalar()); }
                catch (MySqlException ex) when (ex.Number == 1062) { throw new InvalidOperationException("This publisher name already exists.", ex); }
            }
        }
        public void Update(Publisher publisher)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"UPDATE publishers SET publisher_name=@publisher_name,
                    contact_person=@contact_person, email=@email, phone=@phone,
                    address=@address, website=@website, status=@status WHERE publisher_id=@publisher_id";
                AddParameters(command, publisher);
                command.Parameters.AddWithValue("@publisher_id", publisher.PublisherId);
                connection.Open();
                if (Execute(command) == 0) throw new InvalidOperationException("The publisher could not be found in the database.");
            }
        }
        public void Deactivate(int publisherId)
        {
            EnsureNotReferenced(publisherId);
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("UPDATE publishers SET status='Inactive' WHERE publisher_id=@id", connection))
            {
                command.Parameters.AddWithValue("@id", publisherId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The publisher could not be found in the database.");
            }
        }

        private void EnsureNotReferenced(int publisherId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM books WHERE publisher_id=@publisher_id", connection))
            {
                command.Parameters.AddWithValue("@publisher_id", publisherId);
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This publisher is referenced by book records and cannot be deactivated.");
            }
        }

        private List<Publisher> Query(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = "SELECT publisher_id, publisher_name, contact_person, email, phone, address, website, status FROM publishers";
            if (!string.IsNullOrWhiteSpace(filter)) sql += " WHERE " + filter;
            sql += " ORDER BY publisher_name";
            return QueryRecords(sql, addParameters, r => new Publisher
            {
                PublisherId = Convert.ToInt32(r["publisher_id"]),
                PublisherName = Convert.ToString(r["publisher_name"]),
                ContactPerson = r["contact_person"] == DBNull.Value ? string.Empty : Convert.ToString(r["contact_person"]),
                Email = r["email"] == DBNull.Value ? string.Empty : Convert.ToString(r["email"]),
                Phone = r["phone"] == DBNull.Value ? string.Empty : Convert.ToString(r["phone"]),
                Address = r["address"] == DBNull.Value ? string.Empty : Convert.ToString(r["address"]),
                Website = r["website"] == DBNull.Value ? string.Empty : Convert.ToString(r["website"]),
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

        private static void AddParameters(MySqlCommand command, Publisher publisher)
        {
            command.Parameters.AddWithValue("@publisher_name", publisher.PublisherName.Trim());
            command.Parameters.AddWithValue("@contact_person", string.IsNullOrWhiteSpace(publisher.ContactPerson) ? (object)DBNull.Value : publisher.ContactPerson.Trim());
            command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(publisher.Email) ? (object)DBNull.Value : publisher.Email.Trim());
            command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(publisher.Phone) ? (object)DBNull.Value : publisher.Phone.Trim());
            command.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(publisher.Address) ? (object)DBNull.Value : publisher.Address.Trim());
            command.Parameters.AddWithValue("@website", string.IsNullOrWhiteSpace(publisher.Website) ? (object)DBNull.Value : publisher.Website.Trim());
            command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(publisher.Status) ? "Active" : publisher.Status.Trim());
        }

        private static int Execute(MySqlCommand command)
        {
            try { return command.ExecuteNonQuery(); }
            catch (MySqlException ex) when (ex.Number == 1062) { throw new InvalidOperationException("This publisher name already exists.", ex); }
        }
    }
}
