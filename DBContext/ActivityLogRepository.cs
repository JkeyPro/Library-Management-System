using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly MySqlLibraryContext context;
        public ActivityLogRepository() : this(new MySqlLibraryContext()) { }
        public ActivityLogRepository(MySqlLibraryContext context) { this.context = context ?? throw new ArgumentNullException("context"); }

        public List<ActivityLog> Search(string text, DateTime? from, DateTime? through, string action, int offset, int pageSize)
        {
            List<ActivityLog> rows = new List<ActivityLog>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(BuildSql("SELECT al.activity_log_id,al.user_id,al.action_code,al.entity_name,al.entity_id,al.description,al.created_at,u.username,u.display_name,r.role_name", text, from, through, action) + " ORDER BY al.created_at DESC,al.activity_log_id DESC LIMIT @limit OFFSET @offset", connection))
            {
                AddFilters(command, text, from, through, action); command.Parameters.AddWithValue("@limit", pageSize); command.Parameters.AddWithValue("@offset", offset); connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader()) while (reader.Read()) rows.Add(Map(reader));
            }
            return rows;
        }

        public int Count(string text, DateTime? from, DateTime? through, string action)
        {
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(BuildSql("SELECT COUNT(*)", text, from, through, action), connection))
            { AddFilters(command, text, from, through, action); connection.Open(); return Convert.ToInt32(command.ExecuteScalar()); }
        }

        public List<string> GetActionCodes()
        {
            List<string> actions = new List<string>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand("SELECT DISTINCT action_code FROM activity_logs ORDER BY action_code", connection))
            { connection.Open(); using (MySqlDataReader reader = command.ExecuteReader()) while (reader.Read()) actions.Add(Convert.ToString(reader[0])); }
            return actions;
        }

        private static string BuildSql(string select, string text, DateTime? from, DateTime? through, string action)
        {
            string sql = select + " FROM activity_logs al LEFT JOIN users u ON u.user_id=al.user_id LEFT JOIN roles r ON r.role_id=u.role_id";
            List<string> where = new List<string>();
            if (!string.IsNullOrWhiteSpace(text)) where.Add("(al.action_code LIKE @search OR al.entity_name LIKE @search OR al.entity_id LIKE @search OR al.description LIKE @search OR u.username LIKE @search OR u.display_name LIKE @search OR CAST(al.activity_log_id AS CHAR) LIKE @search)");
            if (from.HasValue) where.Add("al.created_at >= @from");
            if (through.HasValue) where.Add("al.created_at < @through");
            if (!string.IsNullOrWhiteSpace(action) && action != "All actions") where.Add("al.action_code=@action");
            if (where.Count > 0) sql += " WHERE " + string.Join(" AND ", where);
            return sql;
        }
        private static void AddFilters(MySqlCommand c, string text, DateTime? from, DateTime? through, string action)
        {
            if (!string.IsNullOrWhiteSpace(text)) c.Parameters.AddWithValue("@search", "%" + text.Trim() + "%");
            if (from.HasValue) c.Parameters.AddWithValue("@from", from.Value.Date);
            if (through.HasValue) c.Parameters.AddWithValue("@through", through.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(action) && action != "All actions") c.Parameters.AddWithValue("@action", action);
        }
        private static ActivityLog Map(IDataRecord r)
        {
            return new ActivityLog { ActivityLogId=Convert.ToInt64(r["activity_log_id"]), UserId=r["user_id"]==DBNull.Value?(int?)null:Convert.ToInt32(r["user_id"]), ActionCode=Convert.ToString(r["action_code"]), EntityName=r["entity_name"]==DBNull.Value?string.Empty:Convert.ToString(r["entity_name"]), EntityId=r["entity_id"]==DBNull.Value?string.Empty:Convert.ToString(r["entity_id"]), Description=r["description"]==DBNull.Value?string.Empty:Convert.ToString(r["description"]), CreatedAt=Convert.ToDateTime(r["created_at"]), Username=r["username"]==DBNull.Value?"(deleted user)":Convert.ToString(r["username"]), DisplayName=r["display_name"]==DBNull.Value?string.Empty:Convert.ToString(r["display_name"]), RoleName=r["role_name"]==DBNull.Value?string.Empty:Convert.ToString(r["role_name"]) };
        }

        public static void Insert(MySqlConnection connection, MySqlTransaction transaction, int? userId, string action, string entity, string entityId, string description)
        {
            const string sql = "INSERT INTO activity_logs (user_id,action_code,entity_name,entity_id,description) VALUES (@user_id,@action,@entity,@entity_id,@description)";
            using (MySqlCommand command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@action", action); command.Parameters.AddWithValue("@entity", string.IsNullOrWhiteSpace(entity) ? (object)DBNull.Value : entity);
                command.Parameters.AddWithValue("@entity_id", string.IsNullOrWhiteSpace(entityId) ? (object)DBNull.Value : entityId);
                command.Parameters.AddWithValue("@description", description ?? string.Empty); command.ExecuteNonQuery();
            }
        }
    }
}
