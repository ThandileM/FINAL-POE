using Microsoft.Data.SqlClient;


namespace CyberSecurityBot.Database
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;
            Database=CyberBot;
            Trusted_Connection=True;
            TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
}
}
