using System.Data.SqlClient;

namespace AlwaysAlone.Database
{
    internal class DbHelper
    {
        private static string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=AlwaysAloneDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}