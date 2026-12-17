using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class UserRepository : IUserRepository
    {
        private readonly MySqlLibraryContext context;

        public UserRepository() : this(new MySqlLibraryContext()) { }
        public UserRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public UserCredential FindByUsername(string username)
        {
            const string sql = "SELECT u.user_id, u.role_id, u.username, u.password_hash, u.display_name, u.email, u.status, u.created_at, r.role_name FROM users u INNER JOIN roles r ON r.role_id=u.role_id WHERE u.username=@username LIMIT 1";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    return reader.Read() ? Map(reader) : null;
            }
        }

        public User GetById(int userId)
        {
            UserCredential credential = FindById(userId);
            if (credential == null) return null;
            credential.User.Permissions = GetPermissions(userId);
            return credential.User;
        }

        public List<User> GetUsers(string searchTerm, string roleName, string status)
        {
            const string sql = @"SELECT u.user_id, u.role_id, u.username, u.display_name, u.email, u.status,
                    u.created_at, r.role_name
                FROM users u
                INNER JOIN roles r ON r.role_id = u.role_id
                WHERE (@search = '' OR u.username LIKE @search_like OR u.display_name LIKE @search_like)
                  AND (@role_name = '' OR r.role_name = @role_name)
                  AND (@status = '' OR u.status = @status)
                ORDER BY u.created_at DESC, u.user_id DESC";
            List<User> users = new List<User>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                string search = (searchTerm ?? string.Empty).Trim();
                command.Parameters.AddWithValue("@search", search);
                command.Parameters.AddWithValue("@search_like", "%" + search + "%");
                command.Parameters.AddWithValue("@role_name", (roleName ?? string.Empty).Trim());
                command.Parameters.AddWithValue("@status", (status ?? string.Empty).Trim());
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) users.Add(MapUser(reader));
            }
            return users;
        }

        public List<string> GetPermissions(int userId)
        {
            const string sql = "SELECT p.permission_code FROM role_permissions rp INNER JOIN permissions p ON p.permission_id=rp.permission_id INNER JOIN users u ON u.role_id=rp.role_id INNER JOIN roles r ON r.role_id=u.role_id WHERE u.user_id=@user_id AND r.is_active=1 ORDER BY p.permission_code";
            List<string> permissions = new List<string>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) permissions.Add(Convert.ToString(reader["permission_code"]));
            }
            return permissions;
        }

        public int CountUsers()
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM users", connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Create(User user, string passwordHash)
        {
            const string sql = "INSERT INTO users (role_id, username, password_hash, display_name, email, status) SELECT role_id, @username, @password_hash, @display_name, @email, @status FROM roles WHERE role_name=@role_name AND is_active=1";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@role_name", user.RoleName);
                command.Parameters.AddWithValue("@username", user.Username);
                command.Parameters.AddWithValue("@password_hash", passwordHash);
                command.Parameters.AddWithValue("@display_name", user.DisplayName);
                command.Parameters.AddWithValue("@email", NullValue(user.Email));
                command.Parameters.AddWithValue("@status", user.Status);
                connection.Open();
                try
                {
                    if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The selected role could not be found or is inactive.");
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("The username or email is already in use.", ex);
                }
            }
        }

        public void CreateFirstAdmin(User user, string passwordHash)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int roleId;
                        using (MySqlCommand role = new MySqlCommand("SELECT role_id FROM roles WHERE role_name='Admin' AND is_active=1 FOR UPDATE", connection, transaction))
                        {
                            object value = role.ExecuteScalar();
                            if (value == null) throw new InvalidOperationException("The active Admin role could not be found.");
                            roleId = Convert.ToInt32(value);
                        }

                        int userCount;
                        using (MySqlCommand count = new MySqlCommand("SELECT COUNT(*) FROM users", connection, transaction))
                            userCount = Convert.ToInt32(count.ExecuteScalar());

                        if (userCount != 0)
                            throw new InvalidOperationException("The first administrator can only be created before any user account exists.");

                        using (MySqlCommand insert = new MySqlCommand("INSERT INTO users (role_id, username, password_hash, display_name, email, status) VALUES (@role_id, @username, @password_hash, @display_name, @email, 'Active')", connection, transaction))
                        {
                            insert.Parameters.AddWithValue("@role_id", roleId);
                            insert.Parameters.AddWithValue("@username", user.Username);
                            insert.Parameters.AddWithValue("@password_hash", passwordHash);
                            insert.Parameters.AddWithValue("@display_name", user.DisplayName);
                            insert.Parameters.AddWithValue("@email", NullValue(user.Email));
                            insert.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch (MySqlException ex) when (ex.Number == 1062)
                    {
                        transaction.Rollback();
                        throw new InvalidOperationException("The username or email is already in use.", ex);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Update(User user)
        {
            const string sql = @"UPDATE users u
                INNER JOIN roles r ON r.role_name=@role_name AND r.is_active=1
                SET u.role_id=r.role_id, u.username=@username, u.display_name=@display_name, u.email=@email, u.status=@status
                WHERE u.user_id=@user_id";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@role_name", user.RoleName);
                command.Parameters.AddWithValue("@username", user.Username.Trim());
                command.Parameters.AddWithValue("@display_name", user.DisplayName.Trim());
                command.Parameters.AddWithValue("@email", NullValue(user.Email));
                command.Parameters.AddWithValue("@status", user.Status);
                command.Parameters.AddWithValue("@user_id", user.UserId);
                connection.Open();
                try
                {
                    if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The user could not be found.");
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("The username or email is already in use.", ex);
                }
            }
        }

        public void ResetPassword(int userId, string passwordHash)
        {
            const string sql = "UPDATE users SET password_hash=@password_hash WHERE user_id=@user_id";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@password_hash", passwordHash);
                command.Parameters.AddWithValue("@user_id", userId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The user could not be found.");
            }
        }

        public void UpdateLastLogin(int userId)
        {
            Execute("UPDATE users SET last_login_at=UTC_TIMESTAMP() WHERE user_id=@user_id", userId, "The user could not be updated.");
        }

        public void UpdateStatus(int userId, string status)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("UPDATE users SET status=@status WHERE user_id=@user_id", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@user_id", userId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The user could not be found.");
            }
        }

        public void RecordActivity(int userId, string actionCode, string entityName, int entityId, string description)
        {
            const string sql = @"INSERT INTO activity_logs
                (user_id, action_code, entity_name, entity_id, description)
                VALUES (@user_id, @action_code, @entity_name, @entity_id, @description)";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@action_code", actionCode);
                command.Parameters.AddWithValue("@entity_name", entityName);
                command.Parameters.AddWithValue("@entity_id", entityId.ToString());
                command.Parameters.AddWithValue("@description", description);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private UserCredential FindById(int userId)
        {
            const string sql = "SELECT u.user_id, u.role_id, u.username, u.password_hash, u.display_name, u.email, u.status, u.created_at, r.role_name FROM users u INNER JOIN roles r ON r.role_id=u.role_id WHERE u.user_id=@user_id";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader()) return reader.Read() ? Map(reader) : null;
            }
        }

        private static UserCredential Map(MySqlDataReader reader)
        {
            return new UserCredential
            {
                User = new User
                {
                    UserId = Convert.ToInt32(reader["user_id"]), RoleId = Convert.ToInt32(reader["role_id"]),
                    Username = Convert.ToString(reader["username"]),
                    DisplayName = Convert.ToString(reader["display_name"]), Email = reader["email"] == DBNull.Value ? string.Empty : Convert.ToString(reader["email"]),
                    Status = Convert.ToString(reader["status"]), RoleName = Convert.ToString(reader["role_name"]),
                    CreatedAt = reader["created_at"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["created_at"])
                },
                PasswordHash = Convert.ToString(reader["password_hash"])
            };
        }

        private static User MapUser(MySqlDataReader reader)
        {
            return new User
            {
                UserId = Convert.ToInt32(reader["user_id"]),
                RoleId = Convert.ToInt32(reader["role_id"]),
                Username = Convert.ToString(reader["username"]),
                DisplayName = Convert.ToString(reader["display_name"]),
                Email = reader["email"] == DBNull.Value ? string.Empty : Convert.ToString(reader["email"]),
                Status = Convert.ToString(reader["status"]),
                RoleName = Convert.ToString(reader["role_name"]),
                CreatedAt = reader["created_at"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["created_at"])
            };
        }

        public string GetDeleteBlockReason(int userId)
        {
            const string sql = @"SELECT
                (SELECT COUNT(*) FROM activity_logs WHERE user_id=@user_id) AS activity_count,
                (SELECT COUNT(*) FROM loans WHERE processed_by_user_id=@user_id) AS loan_count,
                (SELECT COUNT(*) FROM returns WHERE returned_by_user_id=@user_id) AS return_count,
                (SELECT COUNT(*) FROM payments WHERE received_by_user_id=@user_id) AS payment_count,
                (SELECT COUNT(*) FROM inventory_audits WHERE performed_by_user_id=@user_id) AS audit_count,
                (SELECT COUNT(*) FROM book_condition_history WHERE recorded_by_user_id=@user_id) AS condition_count,
                (SELECT COUNT(*) FROM notifications WHERE user_id=@user_id) AS notification_count,
                (SELECT COUNT(*) FROM system_settings WHERE updated_by_user_id=@user_id) AS setting_count";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return "The account could not be checked for historical references.";
                    string[] labels = { "activity logs", "loan records", "return records", "payment records", "inventory audits", "condition history", "notifications", "system settings" };
                    string[] columns = { "activity_count", "loan_count", "return_count", "payment_count", "audit_count", "condition_count", "notification_count", "setting_count" };
                    for (int index = 0; index < columns.Length; index++)
                        if (Convert.ToInt64(reader[columns[index]]) > 0)
                            return "This account has historical references in " + labels[index] + " and must be deactivated instead.";
                }
            }
            return string.Empty;
        }

        public void Delete(int userId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand check = new MySqlCommand(@"SELECT
                            (SELECT COUNT(*) FROM activity_logs WHERE user_id=@user_id) +
                            (SELECT COUNT(*) FROM loans WHERE processed_by_user_id=@user_id) +
                            (SELECT COUNT(*) FROM returns WHERE returned_by_user_id=@user_id) +
                            (SELECT COUNT(*) FROM payments WHERE received_by_user_id=@user_id) +
                            (SELECT COUNT(*) FROM inventory_audits WHERE performed_by_user_id=@user_id) +
                            (SELECT COUNT(*) FROM book_condition_history WHERE recorded_by_user_id=@user_id) +
                            (SELECT COUNT(*) FROM notifications WHERE user_id=@user_id) +
                            (SELECT COUNT(*) FROM system_settings WHERE updated_by_user_id=@user_id)", connection, transaction))
                        {
                            check.Parameters.AddWithValue("@user_id", userId);
                            if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("This account has historical references and must be deactivated instead.");
                        }
                        using (MySqlCommand delete = new MySqlCommand("DELETE FROM users WHERE user_id=@user_id", connection, transaction))
                        {
                            delete.Parameters.AddWithValue("@user_id", userId);
                            if (delete.ExecuteNonQuery() == 0) throw new InvalidOperationException("The user could not be found.");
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

        private static object NullValue(string value) { return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim(); }

        private void Execute(string sql, int userId, string error)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", userId); connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException(error);
            }
        }
    }
}
