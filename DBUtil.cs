using System;
using System.Data.SqlClient;

namespace Com.Wipro.NGO.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            // Update with your SQL Server details
            string serverName = "localhost\\SQLEXPRESS";
            string databaseName = "NGODonationDB";

            // Windows Authentication
            string connectionString = $"Server={serverName};Database={databaseName};Integrated Security=True;";

            SqlConnection connection = new SqlConnection(connectionString);
            return connection;
        }
    }
}