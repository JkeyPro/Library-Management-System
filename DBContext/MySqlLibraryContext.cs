using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class MySqlLibraryContext
    {
        private const string ConnectionName = "LibraryConnection";

        public MySqlConnection CreateConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException("The LibraryConnection connection string is missing from App.config.");

            return new MySqlConnection(settings.ConnectionString);
        }

        public bool CanConnect(out string errorMessage)
        {
            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (Exception exception)
            {
                errorMessage = exception.Message;
                return false;
            }
        }
    }
}
