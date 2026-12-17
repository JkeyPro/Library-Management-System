using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class SettingsRepository : ISettingsRepository
    {
        private readonly MySqlLibraryContext context;

        public SettingsRepository() : this(new MySqlLibraryContext()) { }

        public SettingsRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<SystemSetting> GetAll()
        {
            const string sql = "SELECT setting_id, setting_key, setting_value, value_type, updated_by_user_id FROM system_settings ORDER BY setting_key";
            List<SystemSetting> settings = new List<SystemSetting>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) settings.Add(Map(reader));
            }
            return settings;
        }

        public SystemSetting GetByKey(string settingKey)
        {
            const string sql = "SELECT setting_id, setting_key, setting_value, value_type, updated_by_user_id FROM system_settings WHERE setting_key=@setting_key";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@setting_key", settingKey);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    return reader.Read() ? Map(reader) : null;
            }
        }

        public void Update(SystemSetting setting, int updatedByUserId)
        {
            UpdateSettings(new List<SystemSetting> { setting }, updatedByUserId);
        }

        public void UpdateSettings(IList<SystemSetting> settings, int updatedByUserId)
        {
            if (settings == null || settings.Count == 0) throw new ArgumentException("At least one setting is required.");
            const string sql = "UPDATE system_settings SET setting_value=@setting_value, updated_by_user_id=@updated_by_user_id WHERE setting_key=@setting_key";
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (SystemSetting setting in settings)
                        {
                            using (MySqlCommand command = new MySqlCommand(sql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@setting_value", setting.SettingValue.Trim());
                                command.Parameters.AddWithValue("@updated_by_user_id", updatedByUserId);
                                command.Parameters.AddWithValue("@setting_key", setting.SettingKey);
                                if (command.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The setting update did not affect exactly one database row.");
                            }
                        }
                        string changedKeys = string.Join(", ", System.Linq.Enumerable.Select(settings, setting => setting.SettingKey));
                        ActivityLogRepository.Insert(connection, transaction, updatedByUserId, "SETTINGS_UPDATED", "system_settings", "settings", "Updated system settings: " + changedKeys + ".");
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

        private static SystemSetting Map(MySqlDataReader reader)
        {
            return new SystemSetting
            {
                SettingId = Convert.ToInt32(reader["setting_id"]),
                SettingKey = Convert.ToString(reader["setting_key"]),
                SettingValue = Convert.ToString(reader["setting_value"]),
                ValueType = Convert.ToString(reader["value_type"]),
                UpdatedByUserId = reader["updated_by_user_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["updated_by_user_id"])
            };
        }
    }
}
