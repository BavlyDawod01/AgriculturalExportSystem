using Microsoft.Data.SqlClient;

namespace AgriculturalExportSystem.Database
{
    public static class DBConnection
    {
        
        private static readonly string ConnectionString =
            "Data Source=LAPTOP-751BQES3;Initial Catalog=AgriculturalExportDB;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>Returns an open-ready SQL connection using the configured connection string.</summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Tests the database connection.
        /// Returns true if connection succeeds, false otherwise.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tests connection and returns a detailed error message if it fails.
        /// Returns null if connection succeeds.
        /// </summary>
        public static string? GetConnectionError()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return null;
            }
            catch (SqlException ex)
            {
                return "SQL Server Error " + ex.Number + ": " + ex.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}