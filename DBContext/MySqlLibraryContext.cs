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
            string environmentConnection = Environment.GetEnvironmentVariable("BONGA_LMS_CONNECTION_STRING");
            if (!string.IsNullOrWhiteSpace(environmentConnection))
                return new MySqlConnection(environmentConnection);

            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException("The LibraryConnection connection string is missing. Set BONGA_LMS_CONNECTION_STRING for local development.");

            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder(settings.ConnectionString);
            if (string.IsNullOrWhiteSpace(builder.UserID) || string.IsNullOrWhiteSpace(builder.Password) || builder.UserID.IndexOf("SET_VIA", StringComparison.OrdinalIgnoreCase) >= 0)
                throw new ConfigurationErrorsException("Database credentials are not configured. Set BONGA_LMS_CONNECTION_STRING for local development.");

            return new MySqlConnection(settings.ConnectionString);
        }

        public bool CanConnect(out string errorMessage)
        {
            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand("SELECT DATABASE();", connection))
                    {
                        object database = command.ExecuteScalar();
                        string databaseName = Convert.ToString(database);

                        if (!string.Equals(databaseName, "bonga_lms", StringComparison.OrdinalIgnoreCase))
                        {
                            errorMessage = "The connection succeeded, but the active database is not 'bonga_lms'.";
                            return false;
                        }

                        errorMessage = string.Empty;
                        return true;
                    }
                }
            }
            catch (MySqlException exception)
            {
                errorMessage = "Unable to connect to the Bonga_LMS MySQL database. " + exception.Message;
                return false;
            }
            catch (ConfigurationErrorsException exception)
            {
                errorMessage = exception.Message;
                return false;
            }
            catch (Exception exception)
            {
                errorMessage = "The database connection test failed. " + exception.Message;
                return false;
            }
        }
    }
}
