
using Npgsql;

namespace HospitalManagementSystem.Data
{
    public class DatabaseConnection
    {
        public static NpgsqlConnection GetConnection()
        {
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = "localhost",
                Port = 5432,
                Database = "HospitalManagementDB",
                Username = "postgres",
                Password = Environment.GetEnvironmentVariable(
                    "DB_PASSWORD")
            };

            if (string.IsNullOrWhiteSpace(builder.Password))
            {
                throw new InvalidOperationException(
                    "Hospital database password is not configured.");
            }

            return new NpgsqlConnection(builder.ConnectionString);
        }

        public static void TestConnection()
        {
            using var connection = GetConnection();
            connection.Open();

            Console.WriteLine("PostgreSQL connection successful!");
            Console.WriteLine("Database: " + connection.Database);
        }
    }
}
